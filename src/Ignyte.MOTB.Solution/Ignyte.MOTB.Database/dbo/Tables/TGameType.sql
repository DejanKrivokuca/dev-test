CREATE TABLE [dbo].[TGameType] (
    [Key]                  UNIQUEIDENTIFIER CONSTRAINT [DF_TGameType_Key] DEFAULT (newsequentialid()) NOT NULL,
    [Name]                 NVARCHAR (50)    NOT NULL,
    [IsPlayableOfficially] BIT              NOT NULL,
    [IsPlayableByGroup]    BIT              NOT NULL,
    [TStamp]               DATETIME2 (7)    CONSTRAINT [DF_TGameType_TStamp] DEFAULT (getdate()) NOT NULL,
    [DateCreated]          DATETIME2 (7)    CONSTRAINT [DF_TGameType_DateCreated] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]            VARCHAR (50)     CONSTRAINT [DF_TGameType_CreatedBy] DEFAULT (suser_sname()) NOT NULL,
    [LastUpdatedBy]        VARCHAR (50)     NULL,
    [Source]               VARCHAR (50)     CONSTRAINT [DF_TGameType_Source] DEFAULT (app_name()) NOT NULL,
    CONSTRAINT [PK_TGameType] PRIMARY KEY CLUSTERED ([Key] ASC),
    CONSTRAINT [UQ_TGameType_Name] UNIQUE NONCLUSTERED ([Name] ASC)
);

