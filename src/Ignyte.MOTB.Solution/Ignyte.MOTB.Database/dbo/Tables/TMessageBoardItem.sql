CREATE TABLE [dbo].[TMessageBoardItem] (
    [Key]              UNIQUEIDENTIFIER CONSTRAINT [DF_TMessageBoardItem_Key] DEFAULT (newsequentialid()) NOT NULL,
    [TMessageBoardKey] UNIQUEIDENTIFIER NOT NULL,
    [TIdentityUserId]  UNIQUEIDENTIFIER NOT NULL,
    [Message]          NVARCHAR (1000)  NOT NULL,
    [DateTimeSent]     DATETIME2 (7)    NOT NULL,
    [TStamp]           DATETIME2 (7)    CONSTRAINT [DF_TMessageBoardItem_TStamp] DEFAULT (getdate()) NOT NULL,
    [DateCreated]      DATETIME2 (7)    CONSTRAINT [DF_TMessageBoardItem_DateCreated] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]        VARCHAR (50)     CONSTRAINT [DF_TMessageBoardItem_CreatedBy] DEFAULT (suser_sname()) NOT NULL,
    [LastUpdatedBy]    VARCHAR (50)     NULL,
    [Source]           VARCHAR (50)     CONSTRAINT [DF_TMessageBoardItem_Source] DEFAULT (app_name()) NOT NULL,
    CONSTRAINT [PK_TMessageBoardItem] PRIMARY KEY CLUSTERED ([Key] ASC),
    CONSTRAINT [FK_TMessageBoardItem_TIdentityUser] FOREIGN KEY ([TIdentityUserId]) REFERENCES [dbo].[TIdentityUser] ([Id]),
    CONSTRAINT [FK_TMessageBoardItem_TMessageBoard] FOREIGN KEY ([TMessageBoardKey]) REFERENCES [dbo].[TMessageBoard] ([Key])
);



