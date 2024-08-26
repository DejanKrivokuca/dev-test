CREATE TABLE [dbo].[TTraditionalEntry] (
    [Key]                              UNIQUEIDENTIFIER CONSTRAINT [DF_TTraditionalEntry_Key] DEFAULT (newsequentialid()) NOT NULL,
    [TIdentityUserId]                  UNIQUEIDENTIFIER NOT NULL,
    [TBracketKey]                      UNIQUEIDENTIFIER NOT NULL,
    [TOfficialTournamentToGameTypeKey] UNIQUEIDENTIFIER NULL,
    [TGroupToTournamentKey]            UNIQUEIDENTIFIER NULL,
    [Name]                             NVARCHAR (50)    NOT NULL,
    [DateTimeEntered]                  DATETIME2 (7)    NOT NULL,
    [DateTimeUpdated]                  DATETIME2 (7)    NOT NULL,
    [TStamp]                           DATETIME2 (7)    CONSTRAINT [DF_TTraditionalEntry_TStamp] DEFAULT (getdate()) NOT NULL,
    [DateCreated]                      DATETIME2 (7)    CONSTRAINT [DF_TTraditionalEntry_DateCreated] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]                        VARCHAR (50)     CONSTRAINT [DF_TTraditionalEntry_CreatedBy] DEFAULT (suser_sname()) NOT NULL,
    [LastUpdatedBy]                    VARCHAR (50)     NULL,
    [Source]                           VARCHAR (50)     CONSTRAINT [DF_TTraditionalEntry_Source] DEFAULT (app_name()) NOT NULL,
    CONSTRAINT [PK_TTraditionalEntry] PRIMARY KEY CLUSTERED ([Key] ASC),
    CONSTRAINT [FK_TTraditionalEntry_TBracket] FOREIGN KEY ([TBracketKey]) REFERENCES [dbo].[TBracket] ([Key]),
    CONSTRAINT [FK_TTraditionalEntry_TGroupToTournament] FOREIGN KEY ([TGroupToTournamentKey]) REFERENCES [dbo].[TGroupToTournament] ([Key]),
    CONSTRAINT [FK_TTraditionalEntry_TIdentityUser] FOREIGN KEY ([TIdentityUserId]) REFERENCES [dbo].[TIdentityUser] ([Id]),
    CONSTRAINT [FK_TTraditionalEntry_TOfficialTournamentToGameType] FOREIGN KEY ([TOfficialTournamentToGameTypeKey]) REFERENCES [dbo].[TOfficialTournamentToGameType] ([Key])
);



