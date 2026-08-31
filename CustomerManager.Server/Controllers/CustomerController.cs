using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using CustomerManage.Database.Data;
using CustomerManager.Server.Models;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace CustomerManager.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomerController : ControllerBase
    {
        private readonly AppDbContext _db;

        public CustomerController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search(
            [FromQuery] string? firstName,
            [FromQuery] string? lastName,
            [FromQuery] string? email,
            [FromQuery] string? phone,
            [FromQuery] string? companyName,
            [FromQuery] bool? isActive,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 50,
            [FromQuery] string? sortColumn = null,
            [FromQuery] string? sortDirection = "ASC")
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 50;

            var conn = _db.Database.GetDbConnection();
            await conn.OpenAsync();
            try
            {
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "dbo.Customer_Search";
                cmd.CommandType = CommandType.StoredProcedure;

                DbParameter addParam(string name, object? value, DbType type, int? size = null)
                {
                    var p = cmd.CreateParameter();
                    p.ParameterName = name;
                    p.Value = value ?? DBNull.Value;
                    p.DbType = type;
                    if (size.HasValue) p.Size = size.Value;
                    cmd.Parameters.Add(p);
                    return p;
                }

                addParam("@FirstName", string.IsNullOrWhiteSpace(firstName) ? null : firstName, DbType.String, 100);
                addParam("@LastName", string.IsNullOrWhiteSpace(lastName) ? null : lastName, DbType.String, 100);
                addParam("@Email", string.IsNullOrWhiteSpace(email) ? null : email, DbType.String, 254);
                addParam("@Phone", string.IsNullOrWhiteSpace(phone) ? null : phone, DbType.String, 20);
                addParam("@CompanyName", string.IsNullOrWhiteSpace(companyName) ? null : companyName, DbType.String, 200);
                addParam("@IsActive", isActive.HasValue ? (object)isActive.Value : null, DbType.Boolean);
                addParam("@PageNumber", pageNumber, DbType.Int32);
                addParam("@PageSize", pageSize, DbType.Int32);
                addParam("@SortColumn", string.IsNullOrWhiteSpace(sortColumn) ? null : sortColumn, DbType.String, 50);
                addParam("@SortDirection", string.IsNullOrWhiteSpace(sortDirection) ? null : sortDirection, DbType.String, 10);

                var results = new List<CustomerDto>();
                int totalCount = 0;

                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    if (totalCount == 0)
                    {
                        var tcOrdinal = -1;
                        try { tcOrdinal = reader.GetOrdinal("TotalCount"); } catch { tcOrdinal = -1; }
                        if (tcOrdinal >= 0 && !await reader.IsDBNullAsync(tcOrdinal))
                        {
                            totalCount = reader.GetInt32(tcOrdinal);
                        }
                    }

                    var dto = new CustomerDto
                    {
                        CustomerId = reader.GetInt32(reader.GetOrdinal("CustomerId")),
                        FirstName = reader.GetString(reader.GetOrdinal("FirstName")),
                        LastName = reader.GetString(reader.GetOrdinal("LastName")),
                        Email = reader.IsDBNull(reader.GetOrdinal("Email")) ? null : reader.GetString(reader.GetOrdinal("Email")),
                        Phone = reader.IsDBNull(reader.GetOrdinal("Phone")) ? null : reader.GetString(reader.GetOrdinal("Phone")),
                        CompanyName = reader.IsDBNull(reader.GetOrdinal("CompanyName")) ? null : reader.GetString(reader.GetOrdinal("CompanyName")),
                        IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                        CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                        ModifiedAt = reader.IsDBNull(reader.GetOrdinal("ModifiedAt")) ? (DateTime?)null : reader.GetDateTime(reader.GetOrdinal("ModifiedAt"))
                    };

                    results.Add(dto);
                }

                return Ok(new { Data = results, TotalCount = totalCount });
            }
            finally
            {
                await conn.CloseAsync();
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var conn = _db.Database.GetDbConnection();
            await conn.OpenAsync();
            try
            {
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT CustomerId, FirstName, LastName, Email, Phone, CompanyName, IsActive, CreatedAt, ModifiedAt FROM dbo.Customer WHERE CustomerId = @Id";
                var p = cmd.CreateParameter();
                p.ParameterName = "@Id";
                p.Value = id;
                p.DbType = DbType.Int32;
                cmd.Parameters.Add(p);

                using var reader = await cmd.ExecuteReaderAsync();
                if (!await reader.ReadAsync()) return NotFound();

                var dto = new CustomerDto
                {
                    CustomerId = reader.GetInt32(reader.GetOrdinal("CustomerId")),
                    FirstName = reader.GetString(reader.GetOrdinal("FirstName")),
                    LastName = reader.GetString(reader.GetOrdinal("LastName")),
                    Email = reader.IsDBNull(reader.GetOrdinal("Email")) ? null : reader.GetString(reader.GetOrdinal("Email")),
                    Phone = reader.IsDBNull(reader.GetOrdinal("Phone")) ? null : reader.GetString(reader.GetOrdinal("Phone")),
                    CompanyName = reader.IsDBNull(reader.GetOrdinal("CompanyName")) ? null : reader.GetString(reader.GetOrdinal("CompanyName")),
                    IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                    CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                    ModifiedAt = reader.IsDBNull(reader.GetOrdinal("ModifiedAt")) ? (DateTime?)null : reader.GetDateTime(reader.GetOrdinal("ModifiedAt"))
                };

                return Ok(dto);
            }
            finally
            {
                await conn.CloseAsync();
            }
        }

        public class CustomerCreateDto
        {
            public string FirstName { get; set; } = string.Empty;
            public string LastName { get; set; } = string.Empty;
            public string? Email { get; set; }
            public string? Phone { get; set; }
            public string? CompanyName { get; set; }
            public bool IsActive { get; set; } = true;
        }

        public class CustomerUpdateDto
        {
            public int CustomerId { get; set; }
            public string? FirstName { get; set; }
            public string? LastName { get; set; }
            public string? Email { get; set; }
            public string? Phone { get; set; }
            public string? CompanyName { get; set; }
            public bool? IsActive { get; set; }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CustomerCreateDto dto)
        {
            // basic server-side validation & sanitization
            if (dto == null) return BadRequest("Request body is required.");

            dto.FirstName = dto.FirstName?.Trim();
            dto.LastName = dto.LastName?.Trim();
            dto.Email = string.IsNullOrWhiteSpace(dto.Email) ? null : dto.Email.Trim();
            dto.Phone = string.IsNullOrWhiteSpace(dto.Phone) ? null : dto.Phone.Trim();
            dto.CompanyName = string.IsNullOrWhiteSpace(dto.CompanyName) ? null : dto.CompanyName.Trim();

            if (string.IsNullOrWhiteSpace(dto.FirstName)) return BadRequest("FirstName is required.");
            if (string.IsNullOrWhiteSpace(dto.LastName)) return BadRequest("LastName is required.");

            const int maxName = 100, maxEmail = 254, maxPhone = 20, maxCompany = 200;
            if (dto.FirstName.Length > maxName) return BadRequest($"FirstName exceeds max length of {maxName}.");
            if (dto.LastName.Length > maxName) return BadRequest($"LastName exceeds max length of {maxName}.");
            if (dto.Email != null && dto.Email.Length > maxEmail) return BadRequest($"Email exceeds max length of {maxEmail}.");
            if (dto.Phone != null && dto.Phone.Length > maxPhone) return BadRequest($"Phone exceeds max length of {maxPhone}.");
            if (dto.CompanyName != null && dto.CompanyName.Length > maxCompany) return BadRequest($"CompanyName exceeds max length of {maxCompany}.");

            if (dto.Email != null)
            {
                var emailAttr = new EmailAddressAttribute();
                if (!emailAttr.IsValid(dto.Email)) return BadRequest("Email is not a valid email address.");
            }

            var conn = _db.Database.GetDbConnection();
            await conn.OpenAsync();
            try
            {
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "dbo.Customer_Insert";
                cmd.CommandType = CommandType.StoredProcedure;

                DbParameter addParam(string name, object? value, DbType type, int? size = null)
                {
                    var p = cmd.CreateParameter();
                    p.ParameterName = name;
                    p.Value = value ?? DBNull.Value;
                    p.DbType = type;
                    if (size.HasValue) p.Size = size.Value;
                    cmd.Parameters.Add(p);
                    return p;
                }

                addParam("@FirstName", dto.FirstName, DbType.String, 100);
                addParam("@LastName", dto.LastName, DbType.String, 100);
                addParam("@Email", dto.Email, DbType.String, 254);
                addParam("@Phone", dto.Phone, DbType.String, 20);
                addParam("@CompanyName", dto.CompanyName, DbType.String, 200);
                addParam("@IsActive", dto.IsActive, DbType.Boolean);

                using var reader = await cmd.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    var newId = reader.GetInt32(0);
                    return CreatedAtAction(nameof(Get), new { id = newId }, new { CustomerId = newId });
                }

                return StatusCode(500);
            }
            finally
            {
                await conn.CloseAsync();
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CustomerUpdateDto dto)
        {
            if (dto == null) return BadRequest("Request body is required.");
            if (id != dto.CustomerId) return BadRequest("Id mismatch");

            // sanitize optional inputs
            dto.FirstName = dto.FirstName == null ? null : dto.FirstName.Trim();
            dto.LastName = dto.LastName == null ? null : dto.LastName.Trim();
            dto.Email = dto.Email == null ? null : dto.Email.Trim();
            dto.Phone = dto.Phone == null ? null : dto.Phone.Trim();
            dto.CompanyName = dto.CompanyName == null ? null : dto.CompanyName.Trim();

            const int maxName = 100, maxEmail = 254, maxPhone = 20, maxCompany = 200;
            if (dto.FirstName != null && dto.FirstName.Length > maxName) return BadRequest($"FirstName exceeds max length of {maxName}.");
            if (dto.LastName != null && dto.LastName.Length > maxName) return BadRequest($"LastName exceeds max length of {maxName}.");
            if (dto.Email != null && dto.Email.Length > maxEmail) return BadRequest($"Email exceeds max length of {maxEmail}.");
            if (dto.Phone != null && dto.Phone.Length > maxPhone) return BadRequest($"Phone exceeds max length of {maxPhone}.");
            if (dto.CompanyName != null && dto.CompanyName.Length > maxCompany) return BadRequest($"CompanyName exceeds max length of {maxCompany}.");

            if (dto.Email != null)
            {
                var emailAttr = new EmailAddressAttribute();
                if (!emailAttr.IsValid(dto.Email)) return BadRequest("Email is not a valid email address.");
            }

            var conn = _db.Database.GetDbConnection();
            await conn.OpenAsync();
            try
            {
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "dbo.Customer_Update";
                cmd.CommandType = CommandType.StoredProcedure;

                DbParameter addParam(string name, object? value, DbType type, int? size = null)
                {
                    var p = cmd.CreateParameter();
                    p.ParameterName = name;
                    p.Value = value ?? DBNull.Value;
                    p.DbType = type;
                    if (size.HasValue) p.Size = size.Value;
                    cmd.Parameters.Add(p);
                    return p;
                }

                addParam("@CustomerId", id, DbType.Int32);
                addParam("@FirstName", dto.FirstName, DbType.String, 100);
                addParam("@LastName", dto.LastName, DbType.String, 100);
                addParam("@Email", dto.Email, DbType.String, 254);
                addParam("@Phone", dto.Phone, DbType.String, 20);
                addParam("@CompanyName", dto.CompanyName, DbType.String, 200);
                addParam("@IsActive", dto.IsActive.HasValue ? (object)dto.IsActive.Value : null, DbType.Boolean);

                using var reader = await cmd.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    var affected = reader.GetInt32(0);
                    if (affected == 0) return NotFound();
                    return Ok(new { Affected = affected });
                }

                return StatusCode(500);
            }
            finally
            {
                await conn.CloseAsync();
            }
        }
    }
}
