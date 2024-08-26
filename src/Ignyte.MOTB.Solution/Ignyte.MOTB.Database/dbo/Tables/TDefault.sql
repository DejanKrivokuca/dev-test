CREATE TABLE [dbo].[TDefault] (
    [Key]           UNIQUEIDENTIFIER CONSTRAINT [DF_TDefault_Key] DEFAULT (newsequentialid()) NOT NULL,
    [TStamp]        DATETIME2 (7)    CONSTRAINT [DF_TDefault_TStamp] DEFAULT (getdate()) NOT NULL,
    [DateCreated]   DATETIME2 (7)    CONSTRAINT [DF_TDefault_DateCreated] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]     VARCHAR (50)     CONSTRAINT [DF_TDefault_CreatedBy] DEFAULT (suser_sname()) NOT NULL,
    [LastUpdatedBy] VARCHAR (50)     NULL,
    [Source]        VARCHAR (50)     CONSTRAINT [DF_TDefault_Source] DEFAULT (app_name()) NOT NULL,
    CONSTRAINT [PK_TDefault] PRIMARY KEY CLUSTERED ([Key] ASC)
);

