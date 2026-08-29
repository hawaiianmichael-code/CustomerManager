using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CustomerManager.Database.Migrations
{
    /// <inheritdoc />
    public partial class AddCustomerSearchProc : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
CREATE OR ALTER PROCEDURE dbo.Customer_Search
    @FirstName   NVARCHAR(100)  = NULL,
    @LastName    NVARCHAR(100)  = NULL,
    @Email       NVARCHAR(254)  = NULL,
    @Phone       NVARCHAR(20)   = NULL,
    @CompanyName NVARCHAR(200)  = NULL,
    @IsActive    BIT            = NULL,
    @PageNumber  INT            = 1,
    @PageSize    INT            = 50,
    @SortColumn  NVARCHAR(50)   = NULL,
    @SortDir     NVARCHAR(4)    = 'ASC'
AS
BEGIN
    SET NOCOUNT ON;

    IF @PageNumber < 1 SET @PageNumber = 1;
    IF @PageSize < 1 SET @PageSize = 50;
    IF @PageSize > 1000 SET @PageSize = 1000;

    IF @FirstName IS NOT NULL AND LTRIM(RTRIM(@FirstName)) = '' SET @FirstName = NULL;
    IF @LastName IS NOT NULL  AND LTRIM(RTRIM(@LastName))  = '' SET @LastName  = NULL;
    IF @Email IS NOT NULL     AND LTRIM(RTRIM(@Email))     = '' SET @Email     = NULL;
    IF @Phone IS NOT NULL     AND LTRIM(RTRIM(@Phone))     = '' SET @Phone     = NULL;
    IF @CompanyName IS NOT NULL AND LTRIM(RTRIM(@CompanyName)) = '' SET @CompanyName = NULL;

    DECLARE @FirstNamePattern   NVARCHAR(110) = NULL;
    DECLARE @LastNamePattern    NVARCHAR(110) = NULL;
    DECLARE @EmailPattern       NVARCHAR(274) = NULL;
    DECLARE @PhonePattern       NVARCHAR(40)  = NULL;
    DECLARE @CompanyNamePattern NVARCHAR(220) = NULL;
    DECLARE @Offset INT;

    IF @FirstName IS NOT NULL   SET @FirstNamePattern   = '%' + @FirstName   + '%';
    IF @LastName IS NOT NULL    SET @LastNamePattern    = '%' + @LastName    + '%';
    IF @Email IS NOT NULL       SET @EmailPattern       = '%' + @Email       + '%';
    IF @Phone IS NOT NULL       SET @PhonePattern       = '%' + @Phone       + '%';
    IF @CompanyName IS NOT NULL SET @CompanyNamePattern = '%' + @CompanyName + '%';

    SET @Offset = (@PageNumber - 1) * @PageSize;

    DECLARE @TotalCount INT;

    SELECT @TotalCount = COUNT(1)
    FROM dbo.Customer C
    WHERE
        (@FirstNamePattern   IS NULL OR C.FirstName   LIKE @FirstNamePattern)
        AND (@LastNamePattern IS NULL OR C.LastName    LIKE @LastNamePattern)
        AND (@EmailPattern    IS NULL OR C.Email       LIKE @EmailPattern)
        AND (@PhonePattern    IS NULL OR C.Phone       LIKE @PhonePattern)
        AND (@CompanyNamePattern IS NULL OR C.CompanyName LIKE @CompanyNamePattern)
        AND (@IsActive IS NULL OR C.IsActive = @IsActive);

    -- Build an ORDER BY clause, avoiding duplicate columns
    DECLARE @SortDirClean NVARCHAR(4) = UPPER(LTRIM(RTRIM(ISNULL(@SortDir, N'ASC'))));
    IF @SortDirClean NOT IN (N'ASC', N'DESC') SET @SortDirClean = N'ASC';

    DECLARE @OrderBy NVARCHAR(400) = N'C.LastName ' + @SortDirClean + N', C.FirstName ' + @SortDirClean + N', C.CustomerId ' + @SortDirClean;

    IF @SortColumn IS NOT NULL
    BEGIN
        DECLARE @colUpper NVARCHAR(50) = UPPER(LTRIM(RTRIM(@SortColumn)));
        IF @colUpper IN (
            N'CUSTOMERID', N'FIRSTNAME', N'LASTNAME', N'EMAIL', N'PHONE', N'COMPANYNAME', N'ISACTIVE', N'CREATEDAT', N'MODIFIEDAT'
        )
        BEGIN
            DECLARE @primary NVARCHAR(100) =
                CASE @colUpper
                    WHEN N'CUSTOMERID' THEN N'CustomerId'
                    WHEN N'FIRSTNAME' THEN N'FirstName'
                    WHEN N'LASTNAME' THEN N'LastName'
                    WHEN N'EMAIL' THEN N'Email'
                    WHEN N'PHONE' THEN N'Phone'
                    WHEN N'COMPANYNAME' THEN N'CompanyName'
                    WHEN N'ISACTIVE' THEN N'IsActive'
                    WHEN N'CREATEDAT' THEN N'CreatedAt'
                    WHEN N'MODIFIEDAT' THEN N'ModifiedAt'
                END;

            SET @OrderBy = N'C.' + @primary + N' ' + @SortDirClean;

            IF @primary <> N'LastName'    SET @OrderBy = @OrderBy + N', C.LastName ASC';
            IF @primary <> N'FirstName'   SET @OrderBy = @OrderBy + N', C.FirstName ASC';
            IF @primary <> N'CustomerId'  SET @OrderBy = @OrderBy + N', C.CustomerId ASC';
        END
    END

    -- Use dynamic SQL so the ORDER BY direction/columns can be injected safely via @OrderBy
    DECLARE @sql NVARCHAR(MAX);
    SET @sql = N'
SELECT
    C.CustomerId,
    C.FirstName,
    C.LastName,
    C.Email,
    C.Phone,
    C.CompanyName,
    C.IsActive,
    C.CreatedAt,
    C.ModifiedAt,
    @TotalCount AS TotalCount
FROM dbo.Customer C
WHERE
    (@FirstNamePattern   IS NULL OR C.FirstName   LIKE @FirstNamePattern)
    AND (@LastNamePattern IS NULL OR C.LastName    LIKE @LastNamePattern)
    AND (@EmailPattern    IS NULL OR C.Email       LIKE @EmailPattern)
    AND (@PhonePattern    IS NULL OR C.Phone       LIKE @PhonePattern)
    AND (@CompanyNamePattern IS NULL OR C.CompanyName LIKE @CompanyNamePattern)
    AND (@IsActive IS NULL OR C.IsActive = @IsActive)
ORDER BY ' + @OrderBy + N'
OFFSET @Offset ROWS
FETCH NEXT @PageSize ROWS ONLY;
';

    EXEC sp_executesql
        @sql,
        N'@FirstNamePattern NVARCHAR(110), @LastNamePattern NVARCHAR(110), @EmailPattern NVARCHAR(274), @PhonePattern NVARCHAR(40), @CompanyNamePattern NVARCHAR(220), @TotalCount INT OUTPUT, @Offset INT, @PageSize INT, @IsActive BIT',
        @FirstNamePattern = @FirstNamePattern,
        @LastNamePattern = @LastNamePattern,
        @EmailPattern = @EmailPattern,
        @PhonePattern = @PhonePattern,
        @CompanyNamePattern = @CompanyNamePattern,
        @TotalCount = @TotalCount OUTPUT,
        @Offset = @Offset,
        @PageSize = @PageSize,
        @IsActive = @IsActive;
END
");
    }

        /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("DROP PROCEDURE IF EXISTS dbo.Customer_Search;");
    }
    }
}
