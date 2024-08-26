CREATE TABLE [dbo].[TSport] (
    [Key]           UNIQUEIDENTIFIER CONSTRAINT [DF_TSport_Key] DEFAULT (newsequentialid()) NOT NULL,
    [Name]          NVARCHAR (50)    NOT NULL,
    [IsActive]      BIT              NOT NULL,
    [TStamp]        DATETIME2 (7)    CONSTRAINT [DF_TSport_TStamp] DEFAULT (getdate()) NOT NULL,
    [DateCreated]   DATETIME2 (7)    CONSTRAINT [DF_TSport_DateCreated] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]     VARCHAR (50)     CONSTRAINT [DF_TSport_CreatedBy] DEFAULT (suser_sname()) NOT NULL,
    [LastUpdatedBy] VARCHAR (50)     NULL,
    [Source]        VARCHAR (50)     CONSTRAINT [DF_TSport_Source] DEFAULT (app_name()) NOT NULL,
    CONSTRAINT [PK_TSport] PRIMARY KEY CLUSTERED ([Key] ASC),
    CONSTRAINT [UQ_TSport_Name] UNIQUE NONCLUSTERED ([Name] ASC)
);

