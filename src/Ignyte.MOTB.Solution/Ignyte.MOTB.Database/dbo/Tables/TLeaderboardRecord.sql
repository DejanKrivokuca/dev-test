CREATE TABLE [dbo].[TLeaderboardRecord] (
    [Key]                              UNIQUEIDENTIFIER CONSTRAINT [DF_TLeaderboardRecord_Key] DEFAULT (newsequentialid()) NOT NULL,
    [TOfficialTournamentToGameTypeKey] UNIQUEIDENTIFIER NOT NULL,
    [TTraditionalEntryKey]             UNIQUEIDENTIFIER NULL,
    [TFantasyEntryKey]                 UNIQUEIDENTIFIER NULL,
    [TRandomPickEntryKey]              UNIQUEIDENTIFIER NULL,
    [TIdentityUserId]                  UNIQUEIDENTIFIER NOT NULL,
    [EntryName]                        NVARCHAR (50)    NOT NULL,
    [TournamentName]                   NVARCHAR (125)   NOT NULL,
    [Username]                         NVARCHAR (25)    NOT NULL,
    [Points]                           INT              NOT NULL,
    [Position]                         INT              NOT NULL,
    [DateLastUpdated]                  DATETIME2 (7)    NOT NULL,
    [TStamp]                           DATETIME2 (7)    CONSTRAINT [DF_TLeaderboardRecord_TStamp] DEFAULT (getdate()) NOT NULL,
    [DateCreated]                      DATETIME2 (7)    CONSTRAINT [DF_TLeaderboardRecord_DateCreated] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]                        VARCHAR (50)     CONSTRAINT [DF_TLeaderboardRecord_CreatedBy] DEFAULT (suser_sname()) NOT NULL,
    [LastUpdatedBy]                    VARCHAR (50)     NULL,
    [Source]                           VARCHAR (50)     CONSTRAINT [DF_TLeaderboardRecord_Source] DEFAULT (app_name()) NOT NULL,
    [PossiblePoints]                   INT              DEFAULT ((0)) NOT NULL,
    CONSTRAINT [PK_TLeaderboardRecord] PRIMARY KEY CLUSTERED ([Key] ASC) WITH (OPTIMIZE_FOR_SEQUENTIAL_KEY = ON),
    CONSTRAINT [FK_TLeaderboardRecord_TFantasyEntry] FOREIGN KEY ([TFantasyEntryKey]) REFERENCES [dbo].[TFantasyEntry] ([Key]),
    CONSTRAINT [FK_TLeaderboardRecord_TIdentityUser] FOREIGN KEY ([TIdentityUserId]) REFERENCES [dbo].[TIdentityUser] ([Id]),
    CONSTRAINT [FK_TLeaderboardRecord_TOfficialTournamentToGameType] FOREIGN KEY ([TOfficialTournamentToGameTypeKey]) REFERENCES [dbo].[TOfficialTournamentToGameType] ([Key]),
    CONSTRAINT [FK_TLeaderboardRecord_TTraditionalEntry] FOREIGN KEY ([TTraditionalEntryKey]) REFERENCES [dbo].[TTraditionalEntry] ([Key]),
    CONSTRAINT [FK_TLeaderboardRecord_TRandomPickEntry] FOREIGN KEY ([TRandomPickEntryKey]) REFERENCES [dbo].[TRandomPickEntry] ([Key])
);


GO
CREATE NONCLUSTERED INDEX [IDX_TLeaderboardRecord_TTraditionalEntryKey]
    ON [dbo].[TLeaderboardRecord]([TTraditionalEntryKey] ASC);


GO
CREATE NONCLUSTERED INDEX [IDX_TLeaderboardRecord_TOfficialTournamentToGameTypeKey]
    ON [dbo].[TLeaderboardRecord]([TOfficialTournamentToGameTypeKey] ASC);


GO
CREATE NONCLUSTERED INDEX [IDX_TLeaderboardRecord_TIdentityUserId]
    ON [dbo].[TLeaderboardRecord]([TIdentityUserId] ASC);


GO
CREATE NONCLUSTERED INDEX [IDX_TLeaderboardRecord_TFantasyEntryKey]
    ON [dbo].[TLeaderboardRecord]([TFantasyEntryKey] ASC);


GO
CREATE NONCLUSTERED INDEX [IDX_TLeaderboardRecord_TRandomPickEntryKey]
    ON [dbo].[TLeaderboardRecord]([TRandomPickEntryKey] ASC);
