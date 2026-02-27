CREATE TABLE [dbo].[TGame] (
    [Key]                   UNIQUEIDENTIFIER CONSTRAINT [DF_TGame_Key] DEFAULT (newsequentialid()) NOT NULL,
    [TBracketKey]           UNIQUEIDENTIFIER NOT NULL,
    [Team1TTeamKey]         UNIQUEIDENTIFIER NULL,
    [Team1PreviousTGameKey] UNIQUEIDENTIFIER NULL,
    [Team2TTeamKey]         UNIQUEIDENTIFIER NULL,
    [Team2PreviousTGameKey] UNIQUEIDENTIFIER NULL,
    [WinnerTTeamKey]        UNIQUEIDENTIFIER NULL,
    [Team1Score]            INT              CONSTRAINT [DF_TGame_HomeTeamScore] DEFAULT ((0)) NOT NULL,
    [Team2Score]            INT              CONSTRAINT [DF_TGame_VisitorTeamScore] DEFAULT ((0)) NOT NULL,
    [DateTimeStart]         DATETIME2 (7)    NOT NULL,
    [RoundNumber]           INT              NOT NULL,
    [GameNumber]            INT              NOT NULL,
    [DataCollectorId]       NVARCHAR (50)    NULL,
    [TStamp]                DATETIME2 (7)    CONSTRAINT [DF_TGame_TStamp] DEFAULT (getdate()) NOT NULL,
    [DateCreated]           DATETIME2 (7)    CONSTRAINT [DF_TGame_DateCreated] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]             VARCHAR (50)     CONSTRAINT [DF_TGame_CreatedBy] DEFAULT (suser_sname()) NOT NULL,
    [LastUpdatedBy]         VARCHAR (50)     NULL,
    [Source]                VARCHAR (50)     CONSTRAINT [DF_TGame_Source] DEFAULT (app_name()) NOT NULL,
    [DateLastUpdated]       DATETIME         DEFAULT (getdate()) NULL,
    CONSTRAINT [PK_TGame] PRIMARY KEY CLUSTERED ([Key] ASC) WITH (OPTIMIZE_FOR_SEQUENTIAL_KEY = ON),
    CONSTRAINT [FK_TGame_TBracket] FOREIGN KEY ([TBracketKey]) REFERENCES [dbo].[TBracket] ([Key]),
    CONSTRAINT [FK_TGame_TGame] FOREIGN KEY ([Team1PreviousTGameKey]) REFERENCES [dbo].[TGame] ([Key]),
    CONSTRAINT [FK_TGame_TGame1] FOREIGN KEY ([Team2PreviousTGameKey]) REFERENCES [dbo].[TGame] ([Key]),
    CONSTRAINT [FK_TGame_TTeam] FOREIGN KEY ([Team1TTeamKey]) REFERENCES [dbo].[TTeam] ([Key]),
    CONSTRAINT [FK_TGame_TTeam1] FOREIGN KEY ([Team2TTeamKey]) REFERENCES [dbo].[TTeam] ([Key]),
    CONSTRAINT [FK_TGame_TTeam2] FOREIGN KEY ([WinnerTTeamKey]) REFERENCES [dbo].[TTeam] ([Key]),
    CONSTRAINT [UQ_TGame_RoundNumberGameNumber] UNIQUE NONCLUSTERED ([TBracketKey] ASC, [RoundNumber] ASC, [GameNumber] ASC)
);


GO
CREATE NONCLUSTERED INDEX [IDX_TGame_WinnerTTeamKey]
    ON [dbo].[TGame]([WinnerTTeamKey] ASC);


GO
CREATE NONCLUSTERED INDEX [IDX_TGame_Team2TTeamKey]
    ON [dbo].[TGame]([Team2TTeamKey] ASC);


GO
CREATE NONCLUSTERED INDEX [IDX_TGame_Team2PreviousTGameKey]
    ON [dbo].[TGame]([Team2PreviousTGameKey] ASC);


GO
CREATE NONCLUSTERED INDEX [IDX_TGame_Team1TTeamKey]
    ON [dbo].[TGame]([Team1TTeamKey] ASC);


GO
CREATE NONCLUSTERED INDEX [IDX_TGame_Team1PreviousTGameKey]
    ON [dbo].[TGame]([Team1PreviousTGameKey] ASC);

