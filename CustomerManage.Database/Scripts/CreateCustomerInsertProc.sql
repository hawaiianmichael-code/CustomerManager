CREATE OR ALTER PROCEDURE dbo.Customer_Insert
	@FirstName   NVARCHAR(100),
	@LastName    NVARCHAR(100),
	@Email       NVARCHAR(254)  = NULL,
	@Phone       NVARCHAR(20)   = NULL,
	@CompanyName NVARCHAR(200)  = NULL,
	@IsActive    BIT            = 1
AS
BEGIN
	SET NOCOUNT ON;

	BEGIN TRY
		INSERT INTO dbo.Customer (FirstName, LastName, Email, Phone, CompanyName, IsActive, CreatedAt)
		VALUES (@FirstName, @LastName, @Email, @Phone, @CompanyName, ISNULL(@IsActive, 1), SYSUTCDATETIME());

		DECLARE @NewId INT = SCOPE_IDENTITY();
		SELECT @NewId AS CustomerId;
	END TRY
	BEGIN CATCH
		DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
		RAISERROR(@ErrMsg, 16, 1);
	END CATCH
END
GO
