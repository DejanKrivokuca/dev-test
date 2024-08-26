CREATE TABLE [dbo].[TFantasyEntry] (
    [Key]                              UNIQUEIDENTIFIER CONSTRAINT [DF_TFantasyEntry_Key] DEFAULT (newsequentialid()) NOT NULL,
    [TIdentityUserId]                  UNIQUEIDENTIFIER NOT NULL,
    [TOfficialTournamentToGameTypeKey] UNIQUEIDENTIFIER NULL,
    [TGroupToTournamentKey]            UNIQUEIDENTIFIER NULL,
    [Name]                             NVARCHAR (50)    NOT NULL,
    [DateTimeEntered]                  DATETIME2 (7)    NOT NULL,
    [DateTimeUpdated]                  DATETIME2 (7)    NOT NULL,
    [TStamp]                           DATETIME2 (7)    CONSTRAINT [DF_TFantasyEntry_TStamp] DEFAULT (getdate()) NOT NULL,
    [DateCreated]                      DATETIME2 (7)    CONSTRAINT [DF_TFantasyEntry_DateCreated] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]                        VARCHAR (50)     CONSTRAINT [DF_TFantasyEntry_CreatedBy] DEFAULT (suser_sname()) NOT NULL,
    [LastUpdatedBy]                    VARCHAR (50)     NULL,
    [Source]                           VARCHAR (50)     CONSTRAINT [DF_TFantasyEntry_Source] DEFAULT (app_name()) NOT NULL,
    CONSTRAINT [PK_TFantasyEntry] PRIMARY KEY CLUSTERED ([Key] ASC),
    CONSTRAINT [FK_TFantasyEntry_TGroupToTournament] FOREIGN KEY ([TGroupToTournamentKey]) REFERENCES [dbo].[TGroupToTournament] ([Key]),
    CONSTRAINT [FK_TFantasyEntry_TIdentityUser] FOREIGN KEY ([TIdentityUserId]) REFERENCES [dbo].[TIdentityUser] ([Id]),
    CONSTRAINT [FK_TFantasyEntry_TOfficialTournamentToGameType] FOREIGN KEY ([TOfficialTournamentToGameTypeKey]) REFERENCES [dbo].[TOfficialTournamentToGameType] ([Key])
);



