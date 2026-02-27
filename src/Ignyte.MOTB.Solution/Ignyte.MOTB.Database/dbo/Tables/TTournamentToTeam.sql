CREATE TABLE [dbo].[TTournamentToTeam] (
    [Key]              UNIQUEIDENTIFIER CONSTRAINT [DF_TTournamentToTeam_Key] DEFAULT (newsequentialid()) NOT NULL,
    [TTournamentKey]   UNIQUEIDENTIFIER NOT NULL,
    [TTeamKey]         UNIQUEIDENTIFIER NOT NULL,
    [TConferenceKey]   UNIQUEIDENTIFIER NULL,
    [Conference]       NVARCHAR (50)    NOT NULL,
    [OverallRecord]    NVARCHAR (7)     NOT NULL,
    [ConferenceRecord] NVARCHAR (7)     NOT NULL,
    [Seed]             INT              NOT NULL,
    [FantasyValue]     INT              NOT NULL,
    [TStamp]           DATETIME2 (7)    CONSTRAINT [DF_TTournamentToTeam_TStamp] DEFAULT (getdate()) NOT NULL,
    [DateCreated]      DATETIME2 (7)    CONSTRAINT [DF_TTournamentToTeam_DateCreated] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]        VARCHAR (50)     CONSTRAINT [DF_TTournamentToTeam_CreatedBy] DEFAULT (suser_sname()) NOT NULL,
    [LastUpdatedBy]    VARCHAR (50)     NOT NULL,
    [Source]           VARCHAR (50)     CONSTRAINT [DF_TTournamentToTeam_Source] DEFAULT (app_name()) NOT NULL,
    CONSTRAINT [PK_TTournamentToTeam] PRIMARY KEY CLUSTERED ([Key] ASC) WITH (OPTIMIZE_FOR_SEQUENTIAL_KEY = ON),
    CONSTRAINT [FK_TTournamentToTeam_TConference] FOREIGN KEY ([TConferenceKey]) REFERENCES [dbo].[TConference] ([Key]),
    CONSTRAINT [FK_TTournamentToTeam_TTeam] FOREIGN KEY ([TTeamKey]) REFERENCES [dbo].[TTeam] ([Key]),
    CONSTRAINT [FK_TTournamentToTeam_TTournament] FOREIGN KEY ([TTournamentKey]) REFERENCES [dbo].[TTournament] ([Key]),
    CONSTRAINT [UQ_TTournamentToTeam_TTournamentKeyTTeamKey] UNIQUE NONCLUSTERED ([TTournamentKey] ASC, [TTeamKey] ASC)
);


GO
CREATE NONCLUSTERED INDEX [IDX_TTournamentToTeam_TConferenceKey]
    ON [dbo].[TTournamentToTeam]([TConferenceKey] ASC);

