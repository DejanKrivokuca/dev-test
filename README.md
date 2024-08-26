# MasterOfTheBracket

# Development
- Add **appsettings.development.json** to override any settings in the appsettings.json. This will help prevent secret keys from leaking.

# Business Layer Standards
- All CSLA business object files should also have a \*.dataportal.cs file where all server-side dataportal code lives. (Ex. Pretty much everything not tagged with [RunLocal])
- Structure the Business objects by PageDomain. If a business object/class is shared between multiple pages/objects place them in a Shared directory in the BusinessLayer project.
- If you need to create custom api endpoints, place the contract objects in a Contracts project following the request/response naming principal. (Ex. RegisterRequest and RegisterResponse)
- All CSLA commands should placed under a Commands directory.
- All custom CSLA business rules should be placed under a Rules directory.

# Blazor Standards
- All code behind should be placed in a \*.razor.cs file.
- All css should be placed in a \*.razor.css file. [See Blazor Style Isolation](https://learn.microsoft.com/en-us/aspnet/core/blazor/components/css-isolation?view=aspnetcore-7.0)
- All components with interactivity should use Auto mode, with the exception to this rule being the spinning wheel picker component as the server needs to calculate the random number without the ability for the front end to modify the data.

# Data Layer Standards
- All data layer variables should be named as follows. 
  * A singular object should be named dbTableNameSingular excluding the T prefix of the table name. (Ex. var dbUser = new TUser()).
  * A plural object should be named dbTableNamePlural excluding the T prefix of the table name. (Ex. var dbUsers = TUser.SelectAll()). 
- Any custom code you write on the datalayer should be placed in the inheriting class not the base class. (Ex. TUser NOT TUserBase). Otherwise your code will be overwritten when you regenerate the datalayer because DLG only places generated code in the base class.

# Database Standards
- If you write a custom stored procedure, prefix it with usp_ because the generated ones are prefixed gsp_.
- If you write a unique constraint, name it as follows: UQ_TableName_FieldNames. (Ex. UQ_TUser_Email)
- ALL tables should start with a capital T and should not be plural, ALWAYS singular. (Ex. TUser NOT TUsers)
- ALL views should start with a capital V.
- Each table should have a primary key named **Key** that defaults to "newsequentialid()" which should always be the first field in the table.
  - The generated TIdentityUser, TIdentityRole, etc are generated to follow the standards laid out by EF Core Identity. Columns should not be removed, only added.
- All foreign keys should be defined right after the primary key and should be named as follows: Table name appended with Key. (Ex. TRoleKey)
- The last 4 fields of every table should be our standard auditing columns.

# CSLA Standards
- Editable objects should be named with the relevant domain. (Ex. An editable user would be named User)
- ReadOnly objects should be named with the relevant domain and prefixed with ReadOnly. (Ex. A readonly user would be named ReadOnlyUser)
- Collection of objects should be plural versions of above. (Ex. A collection of users would be named Users)
- Business rules should be suffixed with Rule. (Ex. PasswordStrengthRule)
- Commands should be suffixed with Command. (Ex. EmailCommand)
- All data portal code should reference a shared IRepository interface when making calls the the database. This will be mocked on the Client project since the dataportal will always run on the server.
  -  Place these IRepository interface definitions in a shared project with no buisness logic. (Could also go in the Client project)
  -  Inject these on the dataportal Fetch, Update, etc calls on the dataportal code.
