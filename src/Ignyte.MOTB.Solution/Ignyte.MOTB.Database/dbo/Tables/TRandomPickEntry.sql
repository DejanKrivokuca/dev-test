CREATE TABLE [dbo].[TRandomPickEntry] (
    [Key]                              UNIQUEIDENTIFIER CONSTRAINT [DF_TRandomPickEntry_Key] DEFAULT (newsequentialid()) NOT NULL,
    [TIdentityUserId]                  UNIQUEIDENTIFIER NOT NULL,
    [TOfficialTournamentToGameTypeKey] UNIQUEIDENTIFIER NOT NULL,
    [TTeamKey]                         UNIQUEIDENTIFIER NOT NULL,
    [DateTimeEntered]                  DATETIME2 (7)    NOT NULL,
    [TStamp]                           DATETIME2 (7)    CONSTRAINT [DF_TRandomPickEntry_TStamp] DEFAULT (getdate()) NOT NULL,
    [DateCreated]                      DATETIME2 (7)    CONSTRAINT [DF_TRandomPickEntry_DateCreated] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]                        VARCHAR (50)     CONSTRAINT [DF_TRandomPickEntry_CreatedBy] DEFAULT (suser_sname()) NOT NULL,
    [LastUpdatedBy]                    VARCHAR (50)     NULL,
    [Source]                           VARCHAR (50)     CONSTRAINT [DF_TRandomPickEntry_Source] DEFAULT (app_name()) NOT NULL,
    [TGroupToTournamentKey]            UNIQUEIDENTIFIER NULL,
    [Name]                             NVARCHAR (50)    NOT NULL,
    [DateTimeUpdated]                  DATETIME2 (7)    NOT NULL,
    CONSTRAINT [PK_TRandomPickEntry] PRIMARY KEY CLUSTERED ([Key] ASC) WITH (OPTIMIZE_FOR_SEQUENTIAL_KEY = ON),
    CONSTRAINT [FK_TRandomPickEntry_TGroupToTournament] FOREIGN KEY ([TGroupToTournamentKey]) REFERENCES [dbo].[TGroupToTournament] ([Key]),
    CONSTRAINT [FK_TRandomPickEntry_TIdentityUser] FOREIGN KEY ([TIdentityUserId]) REFERENCES [dbo].[TIdentityUser] ([Id]),
    CONSTRAINT [FK_TRandomPickEntry_TOfficialTournamentToGameType] FOREIGN KEY ([TOfficialTournamentToGameTypeKey]) REFERENCES [dbo].[TOfficialTournamentToGameType] ([Key]),
    CONSTRAINT [FK_TRandomPickEntry_TTeam] FOREIGN KEY ([TTeamKey]) REFERENCES [dbo].[TTeam] ([Key])
);






GO
CREATE NONCLUSTERED INDEX [IDX_TRandomPickEntry_TTeamKey]
    ON [dbo].[TRandomPickEntry]([TTeamKey] ASC);


GO
CREATE NONCLUSTERED INDEX [IDX_TRandomPickEntry_TOfficialTournamentToGameTypeKey]
    ON [dbo].[TRandomPickEntry]([TOfficialTournamentToGameTypeKey] ASC);


GO
CREATE NONCLUSTERED INDEX [IDX_TRandomPickEntry_TIdentityUserId]
    ON [dbo].[TRandomPickEntry]([TIdentityUserId] ASC);


GO
CREATE NONCLUSTERED INDEX [IDX_TRandomPickEntry_TGroupToTournamentKey]
    ON [dbo].[TRandomPickEntry]([TGroupToTournamentKey] ASC);

