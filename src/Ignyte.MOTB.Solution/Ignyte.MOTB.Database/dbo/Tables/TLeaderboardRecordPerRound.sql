CREATE TABLE [dbo].[TLeaderboardRecordPerRound] (
    [Key]                   UNIQUEIDENTIFIER CONSTRAINT [DF_TLeaderboardRecordPerRound_Key] DEFAULT (newsequentialid()) NOT NULL,
    [TLeaderboardRecordKey] UNIQUEIDENTIFIER NOT NULL,
    [Round]                 INT              DEFAULT ((0)) NOT NULL,
    [Points]                INT              DEFAULT ((0)) NOT NULL,
    [Position]              INT              DEFAULT ((0)) NOT NULL,
    [PossiblePoints]        INT              DEFAULT ((0)) NOT NULL,
    [DateLastUpdated]       DATETIME2 (7)    NOT NULL,
    [TStamp]                DATETIME2 (7)    CONSTRAINT [DF_TLeaderboardRecordPerRound_TStamp] DEFAULT (getdate()) NOT NULL,
    [DateCreated]           DATETIME2 (7)    CONSTRAINT [DF_TLeaderboardRecordPerRound_DateCreated] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]             VARCHAR (50)     CONSTRAINT [DF_TLeaderboardRecordPerRound_CreatedBy] DEFAULT (suser_sname()) NOT NULL,
    [LastUpdatedBy]         VARCHAR (50)     NULL,
    [Source]                VARCHAR (50)     CONSTRAINT [DF_TLeaderboardRecordPerRound_Source] DEFAULT (app_name()) NOT NULL,
    CONSTRAINT [PK_TLeaderboardRecordPerRound] PRIMARY KEY CLUSTERED ([Key] ASC) WITH (OPTIMIZE_FOR_SEQUENTIAL_KEY = ON),
    CONSTRAINT [FK_TLeaderboardRecordPerRound_TLeaderboardRecord] FOREIGN KEY ([TLeaderboardRecordKey]) REFERENCES [dbo].[TLeaderboardRecord] ([Key])
);






GO
CREATE NONCLUSTERED INDEX [IDX_TLeaderboardRecordPerRound_TLeaderboardRecordKey]
    ON [dbo].[TLeaderboardRecordPerRound]([TLeaderboardRecordKey] ASC);

