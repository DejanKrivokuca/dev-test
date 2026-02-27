CREATE TABLE [dbo].[TTeam] (
    [Key]           UNIQUEIDENTIFIER CONSTRAINT [DF_TTeam_Key] DEFAULT (newsequentialid()) NOT NULL,
    [Name]          NVARCHAR (100)   NOT NULL,
    [ShortName]     NVARCHAR (25)    NOT NULL,
    [Icon]          NVARCHAR (100)   NULL,
    [DataCollectorId] NVARCHAR (50)  NULL,
    [TStamp]        DATETIME2 (7)    CONSTRAINT [DF_TTeam_TStamp] DEFAULT (getdate()) NOT NULL,
    [DateCreated]   DATETIME2 (7)    CONSTRAINT [DF_TTeam_DateCreated] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]     VARCHAR (50)     CONSTRAINT [DF_TTeam_CreatedBy] DEFAULT (suser_sname()) NOT NULL,
    [LastUpdatedBy] VARCHAR (50)     NULL,
    [Source]        VARCHAR (50)     CONSTRAINT [DF_TTeam_Source] DEFAULT (app_name()) NOT NULL,
    CONSTRAINT [PK_TTeam] PRIMARY KEY CLUSTERED ([Key] ASC) WITH (OPTIMIZE_FOR_SEQUENTIAL_KEY = ON)
);

