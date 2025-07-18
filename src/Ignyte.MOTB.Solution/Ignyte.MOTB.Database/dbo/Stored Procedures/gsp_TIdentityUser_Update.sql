/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TIdentityUser_Update
						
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

DESCRIPTION : This stored procedure will update 1 row in the table 'TIdentityUser' 

----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TIdentityUser_Update]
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
-- UPDATE a row in the table
UPDATE [dbo].[TIdentityUser]
SET
	[Id] = @Id ,
	[TStateProvinceKey] = @TStateProvinceKey ,
	[TCountryKey] = @TCountryKey ,
	[Username] = @Username ,
	[Email] = @Email ,
	[EmailConfirmed] = @EmailConfirmed ,
	[TermsAccepted] = @TermsAccepted ,
	[FirstName] = @FirstName ,
	[LastName] = @LastName ,
	[PasswordHash] = @PasswordHash ,
	[SecurityStamp] = @SecurityStamp ,
	[PhoneNumber] = @PhoneNumber ,
	[PhoneNumberConfirmed] = @PhoneNumberConfirmed ,
	[TwoFactorEnabled] = @TwoFactorEnabled ,
	[LockoutEnd] = @LockoutEnd ,
	[LockoutEnabled] = @LockoutEnabled ,
	[AccessFailedCount] = @AccessFailedCount ,
	[StreetAddress1] = @StreetAddress1 ,
	[StreetAddress2] = @StreetAddress2 ,
	[City] = @City ,
	[ZipPostalCode] = @ZipPostalCode ,
	[FakeUser] = @FakeUser ,
	[DateLastAccessed] = @DateLastAccessed ,
	[DateJoined] = @DateJoined ,
	[TStamp] = @TStamp ,
	[DateCreated] = @DateCreated ,
	[CreatedBy] = @CreatedBy ,
	[LastUpdatedBy] = @LastUpdatedBy ,
	[Source] = @Source
WHERE
[Id] = @Id


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR