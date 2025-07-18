/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TIdentityUser_Insert
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.14.3)
DATE	:	2025-07-08 15:42:20

INPUTS	: 
		@Id uniqueidentifier  
		@TStateProvinceKey uniqueidentifier  
		@TCountryKey uniqueidentifier  
		@Username varchar (256)  
		@Email varchar (256)  
		@EmailConfirmed bit  
		@TermsAccepted bit  
		@FirstName nvarchar(50)  
		@LastName nvarchar(50)  
		@PasswordHash text  
		@SecurityStamp varchar (38) = null  
		@PhoneNumber varchar (50) = null  
		@PhoneNumberConfirmed bit  
		@TwoFactorEnabled bit  
		@LockoutEnd datetime = null  
		@LockoutEnabled bit  
		@AccessFailedCount int  
		@StreetAddress1 nvarchar(150)  
		@StreetAddress2 nvarchar(150)  
		@City nvarchar(64)  
		@ZipPostalCode nvarchar(16)  
		@FakeUser bit  
		@DateLastAccessed datetime  
		@DateJoined datetime  
		@TStamp datetime  
		@DateCreated datetime  
		@CreatedBy varchar (50)  
		@LastUpdatedBy varchar (50) = null  
		@Source varchar (50)  

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will insert 1 row in the table 'TIdentityUser' 

----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TIdentityUser_Insert]
@Id uniqueidentifier , 
@TStateProvinceKey uniqueidentifier , 
@TCountryKey uniqueidentifier , 
@Username varchar (256) , 
@Email varchar (256) , 
@EmailConfirmed bit , 
@TermsAccepted bit , 
@FirstName nvarchar(50) , 
@LastName nvarchar(50) , 
@PasswordHash text , 
@SecurityStamp varchar (38) = null , 
@PhoneNumber varchar (50) = null , 
@PhoneNumberConfirmed bit , 
@TwoFactorEnabled bit , 
@LockoutEnd datetime = null , 
@LockoutEnabled bit , 
@AccessFailedCount int , 
@StreetAddress1 nvarchar(150) , 
@StreetAddress2 nvarchar(150) , 
@City nvarchar(64) , 
@ZipPostalCode nvarchar(16) , 
@FakeUser bit , 
@DateLastAccessed datetime , 
@DateJoined datetime , 
@TStamp datetime , 
@DateCreated datetime , 
@CreatedBy varchar (50) , 
@LastUpdatedBy varchar (50) = null , 
@Source varchar (50) , 
@dlgErrorCode int OUTPUT

AS

SET NOCOUNT ON

DECLARE @ShouldReturnValues AS BIT = 0


--Check all columns with defined default values to see if we need to return the generated values
IF (@Id IS NULL OR
@TermsAccepted IS NULL OR
@AccessFailedCount IS NULL OR
@StreetAddress2 IS NULL OR
@FakeUser IS NULL OR
@DateLastAccessed IS NULL OR
@DateJoined IS NULL OR
@TStamp IS NULL OR
@DateCreated IS NULL OR
@CreatedBy IS NULL OR
@Source IS NULL)
	SET @ShouldReturnValues = 1


--Set default values for all defaulted columns in the table except for newsquentialid()
--since t-sql does not support this in stored procedures
SET @TermsAccepted = ISNULL(@TermsAccepted, ((0)));
SET @AccessFailedCount = ISNULL(@AccessFailedCount, ((0)));
SET @StreetAddress2 = ISNULL(@StreetAddress2, (''));
SET @FakeUser = ISNULL(@FakeUser, ((0)));
SET @DateLastAccessed = ISNULL(@DateLastAccessed, (getdate()));
SET @DateJoined = ISNULL(@DateJoined, (getdate()));
SET @TStamp = ISNULL(@TStamp, (getdate()));
SET @DateCreated = ISNULL(@DateCreated, (getdate()));
SET @CreatedBy = ISNULL(@CreatedBy, (suser_sname()));
SET @Source = ISNULL(@Source, (app_name()));

--Insert default value if the primary key column is using a default value of newsequentialid().
--Otherwise, we should just check @ShouldReturnValues = 1
IF (@Id IS NULL)
	INSERT INTO [dbo].[TIdentityUser]( [Id],[TStateProvinceKey],[TCountryKey],[Username],[Email],[EmailConfirmed],[TermsAccepted],[FirstName],[LastName],[PasswordHash],[SecurityStamp],[PhoneNumber],[PhoneNumberConfirmed],[TwoFactorEnabled],[LockoutEnd],[LockoutEnabled],[AccessFailedCount],[StreetAddress1],[StreetAddress2],[City],[ZipPostalCode],[FakeUser],[DateLastAccessed],[DateJoined],[TStamp],[DateCreated],[CreatedBy],[LastUpdatedBy],[Source] )
	OUTPUT inserted.*
	VALUES ( DEFAULT,@TStateProvinceKey,@TCountryKey,@Username,@Email,@EmailConfirmed,@TermsAccepted,@FirstName,@LastName,@PasswordHash,@SecurityStamp,@PhoneNumber,@PhoneNumberConfirmed,@TwoFactorEnabled,@LockoutEnd,@LockoutEnabled,@AccessFailedCount,@StreetAddress1,@StreetAddress2,@City,@ZipPostalCode,@FakeUser,@DateLastAccessed,@DateJoined,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source )
ELSE IF (@ShouldReturnValues = 1)
	INSERT INTO [dbo].[TIdentityUser]( [Id],[TStateProvinceKey],[TCountryKey],[Username],[Email],[EmailConfirmed],[TermsAccepted],[FirstName],[LastName],[PasswordHash],[SecurityStamp],[PhoneNumber],[PhoneNumberConfirmed],[TwoFactorEnabled],[LockoutEnd],[LockoutEnabled],[AccessFailedCount],[StreetAddress1],[StreetAddress2],[City],[ZipPostalCode],[FakeUser],[DateLastAccessed],[DateJoined],[TStamp],[DateCreated],[CreatedBy],[LastUpdatedBy],[Source] )
	OUTPUT inserted.*
	VALUES ( @Id,@TStateProvinceKey,@TCountryKey,@Username,@Email,@EmailConfirmed,@TermsAccepted,@FirstName,@LastName,@PasswordHash,@SecurityStamp,@PhoneNumber,@PhoneNumberConfirmed,@TwoFactorEnabled,@LockoutEnd,@LockoutEnabled,@AccessFailedCount,@StreetAddress1,@StreetAddress2,@City,@ZipPostalCode,@FakeUser,@DateLastAccessed,@DateJoined,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source )
ELSE
	INSERT INTO [dbo].[TIdentityUser]( [Id],[TStateProvinceKey],[TCountryKey],[Username],[Email],[EmailConfirmed],[TermsAccepted],[FirstName],[LastName],[PasswordHash],[SecurityStamp],[PhoneNumber],[PhoneNumberConfirmed],[TwoFactorEnabled],[LockoutEnd],[LockoutEnabled],[AccessFailedCount],[StreetAddress1],[StreetAddress2],[City],[ZipPostalCode],[FakeUser],[DateLastAccessed],[DateJoined],[TStamp],[DateCreated],[CreatedBy],[LastUpdatedBy],[Source] )
	VALUES ( @Id,@TStateProvinceKey,@TCountryKey,@Username,@Email,@EmailConfirmed,@TermsAccepted,@FirstName,@LastName,@PasswordHash,@SecurityStamp,@PhoneNumber,@PhoneNumberConfirmed,@TwoFactorEnabled,@LockoutEnd,@LockoutEnabled,@AccessFailedCount,@StreetAddress1,@StreetAddress2,@City,@ZipPostalCode,@FakeUser,@DateLastAccessed,@DateJoined,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source )


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR