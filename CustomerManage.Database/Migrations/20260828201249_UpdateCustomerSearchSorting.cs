using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CustomerManager.Database.Migrations
{
    /// <inheritdoc />
    public partial class UpdateCustomerSearchSorting : Migration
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
    @SortDirection NVARCHAR(10) = 'ASC'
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

    DECLARE 
        @FirstNamePattern   NVARCHAR(110) = NULL,
        @LastNamePattern    NVARCHAR(110) = NULL,
        @EmailPattern       NVARCHAR(274) = NULL,
        @PhonePattern       NVARCHAR(40)  = NULL,
        @CompanyNamePattern NVARCHAR(220) = NULL,
        @Offset INT,
        @TotalCount INT,
        @OrderBy NVARCHAR(400),
        @SortDirClean NVARCHAR(4);

    IF @FirstName IS NOT NULL   SET @FirstNamePattern   = '%' + @FirstName   + '%';
    IF @LastName IS NOT NULL    SET @LastNamePattern    = '%' + @LastName    + '%';
    IF @Email IS NOT NULL       SET @EmailPattern       = '%' + @Email       + '%';
    IF @Phone IS NOT NULL       SET @PhonePattern       = '%' + @Phone       + '%';
    IF @CompanyName IS NOT NULL SET @CompanyNamePattern = '%' + @CompanyName + '%';

    SET @Offset = (@PageNumber - 1) * @PageSize;

    SET @SortDirClean = CASE WHEN UPPER(ISNULL(@SortDirection, '')) = 'DESC' THEN 'DESC' ELSE 'ASC' END;

        IF @SortColumn IS NULL
    BEGIN
        SET @OrderBy = N'C.LastName ' + @SortDirClean + N', C.FirstName ' + @SortDirClean + N', C.CustomerId ' + @SortDirClean;
    END
    ELSE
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
        ELSE
        BEGIN
            SET @OrderBy = N'C.LastName ' + @SortDirClean + N', C.FirstName ' + @SortDirClean + N', C.CustomerId ' + @SortDirClean;
        END
    END

    SELECT @TotalCount = COUNT(1)
    FROM dbo.Customer C
    WHERE
        (@FirstNamePattern   IS NULL OR C.FirstName   LIKE @FirstNamePattern)
        AND (@LastNamePattern IS NULL OR C.LastName    LIKE @LastNamePattern)
        AND (@EmailPattern    IS NULL OR C.Email       LIKE @EmailPattern)
        AND (@PhonePattern    IS NULL OR C.Phone       LIKE @PhonePattern)
        AND (@CompanyNamePattern IS NULL OR C.CompanyName LIKE @CompanyNamePattern)
        AND (@IsActive IS NULL OR C.IsActive = @IsActive);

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
        @TotalCountParam AS TotalCount
    FROM dbo.Customer C
    WHERE
        (@FirstNamePatternParam   IS NULL OR C.FirstName   LIKE @FirstNamePatternParam)
        AND (@LastNamePatternParam IS NULL OR C.LastName    LIKE @LastNamePatternParam)
        AND (@EmailPatternParam    IS NULL OR C.Email       LIKE @EmailPatternParam)
        AND (@PhonePatternParam    IS NULL OR C.Phone       LIKE @PhonePatternParam)
        AND (@CompanyNamePatternParam IS NULL OR C.CompanyName LIKE @CompanyNamePatternParam)
        AND (@IsActiveParam IS NULL OR C.IsActive = @IsActiveParam)
    ORDER BY ' + @OrderBy + '
    OFFSET @OffsetParam ROWS
    FETCH NEXT @PageSizeParam ROWS ONLY;';

    EXEC sp_executesql
        @sql,
        N'@FirstNamePatternParam NVARCHAR(110), @LastNamePatternParam NVARCHAR(110), @EmailPatternParam NVARCHAR(274), @PhonePatternParam NVARCHAR(40), @CompanyNamePatternParam NVARCHAR(220), @IsActiveParam BIT, @OffsetParam INT, @PageSizeParam INT, @TotalCountParam INT',
        @FirstNamePatternParam = @FirstNamePattern,
        @LastNamePatternParam = @LastNamePattern,
        @EmailPatternParam = @EmailPattern,
        @PhonePatternParam = @PhonePattern,
        @CompanyNamePatternParam = @CompanyNamePattern,
        @IsActiveParam = @IsActive,
        @OffsetParam = @Offset,
        @PageSizeParam = @PageSize,
        @TotalCountParam = @TotalCount;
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
