CREATE TABLE [dbo].[TIdentityRole] (
    [Id]            UNIQUEIDENTIFIER CONSTRAINT [DF_TIdentityRole_Id] DEFAULT (newsequentialid()) NOT NULL,
    [Name]          VARCHAR (50)     NOT NULL,
    [TStamp]        DATETIME2 (7)    CONSTRAINT [DF_TIdentityRole_TStamp] DEFAULT (getdate()) NOT NULL,
    [DateCreated]   DATETIME2 (7)    CONSTRAINT [DF_TIdentityRole_DateCreated] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]     VARCHAR (50)     CONSTRAINT [DF_TIdentityRole_CreatedBy] DEFAULT (suser_sname()) NOT NULL,
    [LastUpdatedBy] VARCHAR (50)     NULL,
    [Source]        VARCHAR (50)     CONSTRAINT [DF_TIdentityRole_Source] DEFAULT (app_name()) NOT NULL,
    CONSTRAINT [PK_IdentityRole] PRIMARY KEY CLUSTERED ([Id] ASC) WITH (OPTIMIZE_FOR_SEQUENTIAL_KEY = ON),
    CONSTRAINT [UQ_TIdentityRole_Name] UNIQUE NONCLUSTERED ([Name] ASC)
);

