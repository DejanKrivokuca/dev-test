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
    CONSTRAINT [PK_TRandomPickEntry] PRIMARY KEY CLUSTERED ([Key] ASC),
    CONSTRAINT [FK_TRandomPickEntry_TIdentityUser] FOREIGN KEY ([TIdentityUserId]) REFERENCES [dbo].[TIdentityUser] ([Id]),
    CONSTRAINT [FK_TRandomPickEntry_TOfficialTournamentToGameType] FOREIGN KEY ([TOfficialTournamentToGameTypeKey]) REFERENCES [dbo].[TOfficialTournamentToGameType] ([Key]),
    CONSTRAINT [FK_TRandomPickEntry_TTeam] FOREIGN KEY ([TTeamKey]) REFERENCES [dbo].[TTeam] ([Key])
);



