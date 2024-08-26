CREATE TABLE [dbo].[TGroupToUser] (
    [Key]             UNIQUEIDENTIFIER CONSTRAINT [DF_TGroupToUser_Key] DEFAULT (newsequentialid()) NOT NULL,
    [TGroupKey]       UNIQUEIDENTIFIER NOT NULL,
    [TIdentityUserId] UNIQUEIDENTIFIER NOT NULL,
    [TStamp]          DATETIME2 (7)    CONSTRAINT [DF_TGroupToUser_TStamp] DEFAULT (getdate()) NOT NULL,
    [DateCreated]     DATETIME2 (7)    CONSTRAINT [DF_TGroupToUser_DateCreated] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]       VARCHAR (50)     CONSTRAINT [DF_TGroupToUser_CreatedBy] DEFAULT (suser_sname()) NOT NULL,
    [LastUpdatedBy]   VARCHAR (50)     NULL,
    [Source]          VARCHAR (50)     CONSTRAINT [DF_TGroupToUser_Source] DEFAULT (app_name()) NOT NULL,
    CONSTRAINT [PK_TGroupToUser] PRIMARY KEY CLUSTERED ([Key] ASC),
    CONSTRAINT [FK_TGroupToUser_TGroup] FOREIGN KEY ([TGroupKey]) REFERENCES [dbo].[TGroup] ([Key]),
    CONSTRAINT [FK_TGroupToUser_TIdentityUser] FOREIGN KEY ([TIdentityUserId]) REFERENCES [dbo].[TIdentityUser] ([Id]),
    CONSTRAINT [UQ_TGroupToUser_TGroupKeyTUserKey] UNIQUE NONCLUSTERED ([TGroupKey] ASC, [TIdentityUserId] ASC)
);



