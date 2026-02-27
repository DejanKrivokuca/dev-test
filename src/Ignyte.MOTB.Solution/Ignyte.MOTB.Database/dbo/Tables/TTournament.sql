CREATE TABLE [dbo].[TTournament] (
    [Key]                 UNIQUEIDENTIFIER CONSTRAINT [DF_TTournament_Key] DEFAULT (newsequentialid()) NOT NULL,
    [TSportKey]           UNIQUEIDENTIFIER NOT NULL,
    [MasterTBracketKey]   UNIQUEIDENTIFIER NOT NULL,
    [TBracketSizeKey]     UNIQUEIDENTIFIER NOT NULL,
    [Name]                NVARCHAR (100)   NOT NULL,
    [Year]                INT              NOT NULL,
    [DateTimeStart]       DATETIME2 (7)    NOT NULL,
    [MaxEntriesPerPlayer] INT              CONSTRAINT [DF_TTournament_MaxEntriesPerPlayer] DEFAULT ((1)) NOT NULL,
    [IsPublished]         BIT              CONSTRAINT [DF_TTournament_IsPublished] DEFAULT ((0)) NOT NULL,
    [TStamp]              DATETIME2 (7)    CONSTRAINT [DF_TTournament_TStamp] DEFAULT (getdate()) NOT NULL,
    [DateCreated]         DATETIME2 (7)    CONSTRAINT [DF_TTournament_DateCreated] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]           VARCHAR (50)     CONSTRAINT [DF_TTournament_CreatedBy] DEFAULT (suser_sname()) NOT NULL,
    [LastUpdatedBy]       VARCHAR (50)     NULL,
    [Source]              VARCHAR (50)     CONSTRAINT [DF_TTournament_Source] DEFAULT (app_name()) NOT NULL,
    [DateTimeEnd]         DATETIME2 (7)    NULL,
    [EntryStartDateTime]  DATETIME2 (7)    NULL,
    [EntryEndDateTime]    DATETIME2 (7)    NULL,
    CONSTRAINT [PK_TTournament] PRIMARY KEY CLUSTERED ([Key] ASC) WITH (OPTIMIZE_FOR_SEQUENTIAL_KEY = ON),
    CONSTRAINT [FK_TTournament_TBracket] FOREIGN KEY ([MasterTBracketKey]) REFERENCES [dbo].[TBracket] ([Key]),
    CONSTRAINT [FK_TTournament_TBracketSize] FOREIGN KEY ([TBracketSizeKey]) REFERENCES [dbo].[TBracketSize] ([Key]),
    CONSTRAINT [FK_TTournament_TSport] FOREIGN KEY ([TSportKey]) REFERENCES [dbo].[TSport] ([Key]),
    CONSTRAINT [UQ_TTournament_YearName] UNIQUE NONCLUSTERED ([Year] ASC, [Name] ASC)
);


GO
CREATE NONCLUSTERED INDEX [IDX_TTournament_TSportKey]
    ON [dbo].[TTournament]([TSportKey] ASC);


GO
CREATE NONCLUSTERED INDEX [IDX_TTournament_TBracketSizeKey]
    ON [dbo].[TTournament]([TBracketSizeKey] ASC);


GO
CREATE NONCLUSTERED INDEX [IDX_TTournament_MasterTBracketKey]
    ON [dbo].[TTournament]([MasterTBracketKey] ASC);

