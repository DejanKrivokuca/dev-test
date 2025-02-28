CREATE TABLE [dbo].[TFakeUser] (
    [Key]            UNIQUEIDENTIFIER CONSTRAINT [DF_TFakeUser_Key] DEFAULT (newsequentialid()) NOT NULL,
    [FirstName]      NVARCHAR (50)    NOT NULL,
    [LastName]       NVARCHAR (50)    NOT NULL,
    [Username]       NVARCHAR (50)    NOT NULL,
    [Email]          NVARCHAR (50)    NOT NULL,
    [StreetAddress1] NVARCHAR (150)   NOT NULL,
    [StreetAddress2] NVARCHAR (150)   NOT NULL,
    [City]           NVARCHAR (64)    NOT NULL,
    [ZipPostalCode]  NVARCHAR (16)    NOT NULL,
    [TStamp]         DATETIME2 (7)    CONSTRAINT [DF_TFakeUser_TStamp] DEFAULT (getdate()) NOT NULL,
    [DateCreated]    DATETIME2 (7)    CONSTRAINT [DF_TFakeUser_DateCreated] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]      VARCHAR (50)     CONSTRAINT [DF_TFakeUser_CreatedBy] DEFAULT (suser_sname()) NOT NULL,
    [LastUpdatedBy]  VARCHAR (50)     NULL,
    [Source]         VARCHAR (50)     CONSTRAINT [DF_TFakeUser_Source] DEFAULT (app_name()) NOT NULL,
    CONSTRAINT [PK_TFakeUser] PRIMARY KEY CLUSTERED ([Key] ASC) WITH (OPTIMIZE_FOR_SEQUENTIAL_KEY = ON)
);

