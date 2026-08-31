CREATE OR ALTER PROCEDURE dbo.Customer_Update
	@CustomerId  INT,
	@FirstName   NVARCHAR(100) = NULL,
	@LastName    NVARCHAR(100) = NULL,
	@Email       NVARCHAR(254) = NULL,
	@Phone       NVARCHAR(20) = NULL,
	@CompanyName NVARCHAR(200) = NULL,
	@IsActive    BIT = NULL
AS
BEGIN
	SET NOCOUNT ON;

	BEGIN TRY
		UPDATE dbo.Customer
		SET
			FirstName = COALESCE(@FirstName, FirstName),
			LastName = COALESCE(@LastName, LastName),
			Email = COALESCE(@Email, Email),
			Phone = COALESCE(@Phone, Phone),
			CompanyName = COALESCE(@CompanyName, CompanyName),
			IsActive = COALESCE(@IsActive, IsActive),
			ModifiedAt = SYSUTCDATETIME()
		WHERE CustomerId = @CustomerId;

		SELECT @@ROWCOUNT AS AffectedRows;
	END TRY
	BEGIN CATCH
		DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
		RAISERROR(@ErrMsg, 16, 1);
	END CATCH
END
GO
