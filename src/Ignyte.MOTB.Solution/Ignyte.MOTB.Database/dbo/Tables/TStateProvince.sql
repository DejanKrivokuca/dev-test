CREATE TABLE [dbo].[TStateProvince] (
    [Key]           UNIQUEIDENTIFIER CONSTRAINT [DF_TStateProvince_Key] DEFAULT (newsequentialid()) NOT NULL,
    [TCountryKey]   UNIQUEIDENTIFIER NOT NULL,
    [Code]          NCHAR (2)        CONSTRAINT [DF_TStateProvince_Code] DEFAULT ('') NOT NULL,
    [Name]          NVARCHAR (64)    NOT NULL,
    [TStamp]        DATETIME2 (7)    CONSTRAINT [DF_TStateProvince_TStamp] DEFAULT (getdate()) NOT NULL,
    [DateCreated]   DATETIME2 (7)    CONSTRAINT [DF_TStateProvince_DateCreated] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]     VARCHAR (50)     CONSTRAINT [DF_TStateProvince_CreatedBy] DEFAULT (suser_sname()) NOT NULL,
    [LastUpdatedBy] VARCHAR (50)     NULL,
    [Source]        VARCHAR (50)     CONSTRAINT [DF_TStateProvince_Source] DEFAULT (app_name()) NOT NULL,
    CONSTRAINT [PK_TStateProvince] PRIMARY KEY CLUSTERED ([Key] ASC),
    CONSTRAINT [FK_TStateProvince_TCountry] FOREIGN KEY ([TCountryKey]) REFERENCES [dbo].[TCountry] ([Key]),
    CONSTRAINT [UQ_TStateProvince_TCountryKeyCode] UNIQUE NONCLUSTERED ([TCountryKey] ASC, [Code] ASC),
    CONSTRAINT [UQ_TStateProvince_TCountryKeyName] UNIQUE NONCLUSTERED ([TCountryKey] ASC, [Name] ASC)
);

