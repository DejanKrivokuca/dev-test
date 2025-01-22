CREATE TABLE [dbo].[TGroupUserInvite] (
    [Key]             UNIQUEIDENTIFIER CONSTRAINT [DF_TGroupUserInvite_Key] DEFAULT (newsequentialid()) NOT NULL,
    [Email]           VARCHAR (256)    NOT NULL,    
    [TIdentityUserId] UNIQUEIDENTIFIER NULL,    
    [TGroupKey]       UNIQUEIDENTIFIER NOT NULL,
    [InvitationDate]  DATETIME2 (7)    CONSTRAINT [DF_TGroupUserInvite_InvitationDate] DEFAULT (getdate()) NOT NULL,
    [IsAccepted]      BIT              CONSTRAINT [DF_TGroupUserInvite_IsAccepted] DEFAULT (0) NOT NULL,
    [DateAccepted]    DATETIME2 (7)    NULL,
    [TotalNumber]     INT              CONSTRAINT [DF_TGroupUserInvite_TotalNumber] DEFAULT (1) NOT NULL,
    [TStamp]          DATETIME2 (7)    CONSTRAINT [DF_TGroupUserInvite_TStamp] DEFAULT (getdate()) NOT NULL,
    [DateCreated]     DATETIME2 (7)    CONSTRAINT [DF_TGroupUserInvite_DateCreated] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]       VARCHAR (50)     CONSTRAINT [DF_TGroupUserInvite_CreatedBy] DEFAULT (suser_sname()) NOT NULL,
    [LastUpdatedBy]   VARCHAR (50)     NULL,
    [Source]          VARCHAR (50)     CONSTRAINT [DF_TGroupUserInvite_Source] DEFAULT (app_name()) NOT NULL,
    CONSTRAINT [PK_TGroupUserInvite] PRIMARY KEY CLUSTERED ([Key] ASC) WITH (OPTIMIZE_FOR_SEQUENTIAL_KEY = ON),
    CONSTRAINT [FK_TGroupUserInvite_TGroup] FOREIGN KEY ([TGroupKey]) REFERENCES [dbo].[TGroup] ([Key]),
    CONSTRAINT [FK_TGroupUserInvite_TIdentityUser] FOREIGN KEY ([TIdentityUserId]) REFERENCES [dbo].[TIdentityUser] ([Id])
);


GO
CREATE NONCLUSTERED INDEX [IDX_TGroupUserInvite_TIdentityUserId]
    ON [dbo].[TGroupUserInvite]([TIdentityUserId] ASC);


GO
CREATE NONCLUSTERED INDEX [IDX_TGroupUserInvite_TGroupKey]
    ON [dbo].[TGroupUserInvite]([TGroupKey] ASC);