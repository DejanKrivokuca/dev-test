CREATE TABLE [dbo].[TOfficialTournamentToGameType] (
    [Key]                  UNIQUEIDENTIFIER CONSTRAINT [DF_TOfficialTournamentToGameType_Key] DEFAULT (newsequentialid()) NOT NULL,
    [TTournamentKey]       UNIQUEIDENTIFIER NOT NULL,
    [TGameTypeKey]         UNIQUEIDENTIFIER NOT NULL,
    [TMessageBoard]        UNIQUEIDENTIFIER NOT NULL,
    [Prizepool]            DECIMAL (9, 2)   CONSTRAINT [DF_TOfficialTournamentToGameType_Prizepool] DEFAULT ((0.0)) NOT NULL,
    [FantasySalaryCup]     DECIMAL (9, 2)   CONSTRAINT [DF_TOfficialTournamentToGameType_FantasySalaryCup] DEFAULT ((0.0)) NOT NULL,
    [IsPlayableOfficially] BIT              NOT NULL,
    [IsPlayableByGroup]    BIT              NOT NULL,
    [TStamp]               DATETIME2 (7)    CONSTRAINT [DF_TOfficialTournamentToGameType_TStamp] DEFAULT (getdate()) NOT NULL,
    [DateCreated]          DATETIME2 (7)    CONSTRAINT [DF_TOfficialTournamentToGameType_DateCreated] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]            VARCHAR (50)     CONSTRAINT [DF_TOfficialTournamentToGameType_CreatedBy] DEFAULT (suser_sname()) NOT NULL,
    [LastUpdatedBy]        VARCHAR (50)     NULL,
    [Source]               VARCHAR (50)     CONSTRAINT [DF_TOfficialTournamentToGameType_Source] DEFAULT (app_name()) NOT NULL,
    [ShowTeamRecords]      BIT              DEFAULT ((1)) NOT NULL,
    [MaxSpinCount]         INT              CONSTRAINT [DF_TOfficialTournamentToGameType_MaxSpinCount] DEFAULT ((1)) NOT NULL,
    CONSTRAINT [PK_TOfficialTournamentToGameType] PRIMARY KEY CLUSTERED ([Key] ASC) WITH (OPTIMIZE_FOR_SEQUENTIAL_KEY = ON),
    CONSTRAINT [FK_TOfficialTournamentToGameType_TGameType] FOREIGN KEY ([TGameTypeKey]) REFERENCES [dbo].[TGameType] ([Key]),
    CONSTRAINT [FK_TOfficialTournamentToGameType_TMessageBoard] FOREIGN KEY ([TMessageBoard]) REFERENCES [dbo].[TMessageBoard] ([Key]),
    CONSTRAINT [FK_TOfficialTournamentToGameType_TTournament] FOREIGN KEY ([TTournamentKey]) REFERENCES [dbo].[TTournament] ([Key]),
    CONSTRAINT [UQ_TOfficialTournamentToGameType_TTournamentKeyTGameTypeKey] UNIQUE NONCLUSTERED ([TTournamentKey] ASC, [TGameTypeKey] ASC)
);


GO
CREATE NONCLUSTERED INDEX [IDX_TOfficialTournamentToGameType_TMessageBoard]
    ON [dbo].[TOfficialTournamentToGameType]([TMessageBoard] ASC);

