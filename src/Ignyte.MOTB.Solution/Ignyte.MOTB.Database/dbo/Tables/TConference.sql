CREATE TABLE [dbo].[TConference] (
    [Key]           UNIQUEIDENTIFIER CONSTRAINT [DF_TConference_Key] DEFAULT (newsequentialid()) NOT NULL,
    [TSportKey]     UNIQUEIDENTIFIER NOT NULL,
    [Name]          NVARCHAR (100)   NOT NULL,
    [Abbreviation]  NVARCHAR (20)    NOT NULL,
    [Category]      NVARCHAR (20)    NOT NULL,
    [DataCollectorId] NVARCHAR (50)  NULL,
    [TStamp]        DATETIME2 (7)    CONSTRAINT [DF_TConference_TStamp] DEFAULT (getdate()) NOT NULL,
    [DateCreated]   DATETIME2 (7)    CONSTRAINT [DF_TConference_DateCreated] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]     VARCHAR (50)     CONSTRAINT [DF_TConference_CreatedBy] DEFAULT (suser_sname()) NOT NULL,
    [LastUpdatedBy] VARCHAR (50)     NULL,
    [Source]        VARCHAR (50)     CONSTRAINT [DF_TConference_Source] DEFAULT (app_name()) NOT NULL,
    CONSTRAINT [PK_TConference] PRIMARY KEY CLUSTERED ([Key] ASC) WITH (OPTIMIZE_FOR_SEQUENTIAL_KEY = ON),
    CONSTRAINT [FK_TConference_TSport] FOREIGN KEY ([TSportKey]) REFERENCES [dbo].[TSport] ([Key]),
    CONSTRAINT [UQ_TConference_TSportKeyName] UNIQUE NONCLUSTERED ([TSportKey] ASC, [Name] ASC)
);

