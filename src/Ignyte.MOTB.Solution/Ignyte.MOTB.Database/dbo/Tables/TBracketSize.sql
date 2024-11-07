CREATE TABLE [dbo].[TBracketSize] (
    [Key]           UNIQUEIDENTIFIER CONSTRAINT [DF_TBracketSize_Key] DEFAULT (newsequentialid()) NOT NULL,
    [Size]          INT              NOT NULL,
    [TStamp]        DATETIME2 (7)    CONSTRAINT [DF_TBracketSize_TStamp] DEFAULT (getdate()) NOT NULL,
    [DateCreated]   DATETIME2 (7)    CONSTRAINT [DF_TBracketSize_DateCreated] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]     VARCHAR (50)     CONSTRAINT [DF_TBracketSize_CreatedBy] DEFAULT (suser_sname()) NOT NULL,
    [LastUpdatedBy] VARCHAR (50)     NULL,
    [Source]        VARCHAR (50)     CONSTRAINT [DF_TBracketSize_Source] DEFAULT (app_name()) NOT NULL,
    CONSTRAINT [PK_TBracketSize] PRIMARY KEY CLUSTERED ([Key] ASC)
);
