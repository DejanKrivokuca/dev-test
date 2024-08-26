CREATE TABLE [dbo].[TGroupToTournament] (
    [Key]                 UNIQUEIDENTIFIER CONSTRAINT [DF_TGroupToTournament_Key] DEFAULT (newsequentialid()) NOT NULL,
    [TGroupKey]           UNIQUEIDENTIFIER NOT NULL,
    [TTournamentKey]      UNIQUEIDENTIFIER NOT NULL,
    [TGameTypeKey]        UNIQUEIDENTIFIER NOT NULL,
    [TMessageBoard]       UNIQUEIDENTIFIER NOT NULL,
    [MaxEntriesPerPlayer] INT              CONSTRAINT [DF_TGroupToTournament_MaxEntriesPerPlayer] DEFAULT ((1)) NOT NULL,
    [IncludesPrizePool]   BIT              CONSTRAINT [DF_TGroupToTournament_IncludesPrizePool] DEFAULT ((0)) NOT NULL,
    [EntryPaymentMethod]  NVARCHAR (50)    CONSTRAINT [DF_TGroupToTournament_EntryPaymentMethod] DEFAULT ('') NOT NULL,
    [EntryPrice]          DECIMAL (9, 2)   NOT NULL,
    [TStamp]              DATETIME2 (7)    CONSTRAINT [DF_TGroupToTournament_TStamp] DEFAULT (getdate()) NOT NULL,
    [DateCreated]         DATETIME2 (7)    CONSTRAINT [DF_TGroupToTournament_DateCreated] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]           VARCHAR (50)     CONSTRAINT [DF_TGroupToTournament_CreatedBy] DEFAULT (suser_sname()) NOT NULL,
    [LastUpdatedBy]       VARCHAR (50)     NULL,
    [Source]              VARCHAR (50)     CONSTRAINT [DF_TGroupToTournament_Source] DEFAULT (app_name()) NOT NULL,
    CONSTRAINT [PK_TGroupToTournament] PRIMARY KEY CLUSTERED ([Key] ASC),
    CONSTRAINT [FK_TGroupToTournament_TGameType] FOREIGN KEY ([TGameTypeKey]) REFERENCES [dbo].[TGameType] ([Key]),
    CONSTRAINT [FK_TGroupToTournament_TGroup] FOREIGN KEY ([TGroupKey]) REFERENCES [dbo].[TGroup] ([Key]),
    CONSTRAINT [FK_TGroupToTournament_TMessageBoard] FOREIGN KEY ([TMessageBoard]) REFERENCES [dbo].[TMessageBoard] ([Key]),
    CONSTRAINT [FK_TGroupToTournament_TTournament] FOREIGN KEY ([TTournamentKey]) REFERENCES [dbo].[TTournament] ([Key]),
    CONSTRAINT [UQ_TGroupToTournament_TGroupKeyTTournamentKeyTGameTypeKey] UNIQUE NONCLUSTERED ([TGroupKey] ASC, [TTournamentKey] ASC, [TGameTypeKey] ASC)
);

