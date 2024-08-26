CREATE TABLE [dbo].[TBracket] (
    [Key]             UNIQUEIDENTIFIER CONSTRAINT [DF_TBracket_Key] DEFAULT (newsequentialid()) NOT NULL,
    [DateTimeCreated] DATETIME2 (7)    CONSTRAINT [DF_TBracket_DateTimeCreated] DEFAULT (getdate()) NOT NULL,
    [DateTimeUpdated] DATETIME2 (7)    CONSTRAINT [DF_TBracket_DateTimeUpdated] DEFAULT (getdate()) NOT NULL,
    [IsCompleted]     BIT              NOT NULL,
    [TStamp]          DATETIME2 (7)    CONSTRAINT [DF_TBracket_TStamp] DEFAULT (getdate()) NOT NULL,
    [DateCreated]     DATETIME2 (7)    CONSTRAINT [DF_TBracket_DateCreated] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]       VARCHAR (50)     CONSTRAINT [DF_TBracket_CreatedBy] DEFAULT (suser_sname()) NOT NULL,
    [LastUpdatedBy]   VARCHAR (50)     NULL,
    [Source]          VARCHAR (50)     CONSTRAINT [DF_TBracket_Source] DEFAULT (app_name()) NOT NULL,
    CONSTRAINT [PK_TBracket] PRIMARY KEY CLUSTERED ([Key] ASC)
);

