CREATE TABLE [dbo].[TFantasyDraftedTeam] (
    [Key]              UNIQUEIDENTIFIER CONSTRAINT [DF_TFantasyDraftedTeam_Key] DEFAULT (newsequentialid()) NOT NULL,
    [TFantasyEntryKey] UNIQUEIDENTIFIER NOT NULL,
    [TTeamKey]         UNIQUEIDENTIFIER NOT NULL,
    [TStamp]           DATETIME2 (7)    CONSTRAINT [DF_TFantasyDraftedTeam_TStamp] DEFAULT (getdate()) NOT NULL,
    [DateCreated]      DATETIME2 (7)    CONSTRAINT [DF_TFantasyDraftedTeam_DateCreated] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]        VARCHAR (50)     CONSTRAINT [DF_TFantasyDraftedTeam_CreatedBy] DEFAULT (suser_sname()) NOT NULL,
    [LastUpdatedBy]    VARCHAR (50)     NULL,
    [Source]           VARCHAR (50)     CONSTRAINT [DF_TFantasyDraftedTeam_Source] DEFAULT (app_name()) NOT NULL,
    CONSTRAINT [PK_TFantasyDraftedTeam] PRIMARY KEY CLUSTERED ([Key] ASC),
    CONSTRAINT [FK_TFantasyDraftedTeam_TFantasyEntry] FOREIGN KEY ([TFantasyEntryKey]) REFERENCES [dbo].[TFantasyEntry] ([Key]),
    CONSTRAINT [FK_TFantasyDraftedTeam_TTeam] FOREIGN KEY ([TTeamKey]) REFERENCES [dbo].[TTeam] ([Key]),
    CONSTRAINT [UQ_TFantasyDraftedTeam_TFantasyEntryKeyTTeamKey] UNIQUE NONCLUSTERED ([TFantasyEntryKey] ASC, [TTeamKey] ASC)
);

