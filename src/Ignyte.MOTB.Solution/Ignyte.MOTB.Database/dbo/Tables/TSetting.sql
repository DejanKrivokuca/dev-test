CREATE TABLE [dbo].[TSetting]
(
    [Key]           UNIQUEIDENTIFIER    CONSTRAINT [DF_TSetting_Key] DEFAULT (newsequentialid()) NOT NULL, 
    [Name]          NVARCHAR (50)       NOT NULL, 
    [Value]         NVARCHAR (50)       NOT NULL, 
    [Description]   NVARCHAR (100)      NULL, 
    [TStamp]        DATETIME2 (7)       CONSTRAINT [DF_TSetting_TStamp] DEFAULT (getdate()) NOT NULL, 
    [DateCreated]   DATETIME2 (7)       CONSTRAINT [DF_TSetting_DateCreated] DEFAULT (getdate()) NOT NULL, 
    [CreatedBy]     VARCHAR (50)        CONSTRAINT [DF_TSetting_CreatedBy] DEFAULT (suser_sname()) NOT NULL, 
    [LastUpdatedBy] VARCHAR (50)        NULL, 
    [Source]        VARCHAR (50)        CONSTRAINT [DF_TSetting_Source] DEFAULT (app_name()) NOT NULL,
    CONSTRAINT [PK_TSetting] PRIMARY KEY CLUSTERED ([Key] ASC),
    CONSTRAINT [UQ_TSetting_Name] UNIQUE NONCLUSTERED ([Name] ASC)
)
