CREATE TABLE [dbo].[TMessageBoard] (
    [Key]           UNIQUEIDENTIFIER CONSTRAINT [DF_TMessageBoard_Key] DEFAULT (newsequentialid()) NOT NULL,
    [TStamp]        DATETIME2 (7)    CONSTRAINT [DF_TMessageBoard_TStamp] DEFAULT (getdate()) NOT NULL,
    [DateCreated]   DATETIME2 (7)    CONSTRAINT [DF_TMessageBoard_DateCreated] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]     VARCHAR (50)     CONSTRAINT [DF_TMessageBoard_CreatedBy] DEFAULT (suser_sname()) NOT NULL,
    [LastUpdatedBy] VARCHAR (50)     NULL,
    [Source]        VARCHAR (50)     CONSTRAINT [DF_TMessageBoard_Source] DEFAULT (app_name()) NOT NULL,
    CONSTRAINT [PK_TMessageBoard] PRIMARY KEY CLUSTERED ([Key] ASC)
);

