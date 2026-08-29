using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using CustomerManage.Database.Data;
using CustomerManager.Server.Models;
using Microsoft.AspNetCore.Mvc;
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
                        Email = reader.GetString(reader.GetOrdinal("Email")),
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
    }
}
