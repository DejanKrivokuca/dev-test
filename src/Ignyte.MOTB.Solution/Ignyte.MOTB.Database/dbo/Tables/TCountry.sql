CREATE TABLE [dbo].[TCountry] (
    [Key]           UNIQUEIDENTIFIER CONSTRAINT [DF_TCountry_Key] DEFAULT (newsequentialid()) NOT NULL,
    [Code]          NCHAR (3)        NOT NULL,
    [Name]          NVARCHAR (100)   NOT NULL,
    [PhoneCode]     NCHAR (3)        NOT NULL,
    [TStamp]        DATETIME2 (7)    CONSTRAINT [DF_TCountry_TStamp] DEFAULT (getdate()) NOT NULL,
    [DateCreated]   DATETIME2 (7)    CONSTRAINT [DF_TCountry_DateCreated] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]     VARCHAR (50)     CONSTRAINT [DF_TCountry_CreatedBy] DEFAULT (suser_sname()) NOT NULL,
    [LastUpdatedBy] VARCHAR (50)     NULL,
    [Source]        VARCHAR (50)     CONSTRAINT [DF_TCountry_Source] DEFAULT (app_name()) NOT NULL,
    CONSTRAINT [PK_TCountry] PRIMARY KEY CLUSTERED ([Key] ASC),
    CONSTRAINT [UQ_TCountry_Code] UNIQUE NONCLUSTERED ([Code] ASC),
    CONSTRAINT [UQ_TCountry_Name] UNIQUE NONCLUSTERED ([Name] ASC)
);

