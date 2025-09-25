CREATE TABLE [dbo].[TGroup] (
    [Key]                       UNIQUEIDENTIFIER CONSTRAINT [DF_TGroup_Key] DEFAULT (newsequentialid()) NOT NULL,
    [LeaderTIdentityUserId]     UNIQUEIDENTIFIER NOT NULL,
    [SubscrptionTStripePlanKey] UNIQUEIDENTIFIER NULL,
    [TMessageBoardKey]          UNIQUEIDENTIFIER NOT NULL,
    [Name]                      NVARCHAR (50)    NOT NULL,
    [ShortName]                 NVARCHAR (20)    NOT NULL,
    [IsPublic]                  BIT              CONSTRAINT [DF_TGroup_IsPublic] DEFAULT ((1)) NOT NULL,
    [TournamentCredits]         INT              CONSTRAINT [DF_TGroup_TournamentCredits] DEFAULT ((0)) NOT NULL,
    [IsSubscriptionActive]      BIT              CONSTRAINT [DF_TGroup_IsSubscriptionActive] DEFAULT ((0)) NOT NULL,
    [IsExtendedSubscriptionActive]      BIT      CONSTRAINT [DF_TGroup_IsExtendedSubscriptionActive] DEFAULT ((0)) NOT NULL,
    [IsSubscriptionExpireNotificationActive]      BIT              CONSTRAINT [DF_TGroup_IsSubscriptionExpireNotificationActive] DEFAULT ((0)) NOT NULL,
    [IsOfficial]                BIT              CONSTRAINT [DF_TGroup_IsOfficial] DEFAULT ((0)) NOT NULL,
    [IsSystem]                  BIT              CONSTRAINT [DF_TGroup_IsSystem] DEFAULT ((0)) NOT NULL,
    [IsActive]                  BIT              CONSTRAINT [DF_TGroup_IsActive] DEFAULT ((1)) NOT NULL,
    [DateTimeLastViewed]        DATETIME2 (7)    CONSTRAINT [DF_TGroup_DateTimeLastLogin] DEFAULT (getdate()) NOT NULL,
    [TStamp]                    DATETIME2 (7)    CONSTRAINT [DF_TGroup_TStamp] DEFAULT (getdate()) NOT NULL,
    [DateCreated]               DATETIME2 (7)    CONSTRAINT [DF_TGroup_DateCreated] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]                 VARCHAR (50)     CONSTRAINT [DF_TGroup_CreatedBy] DEFAULT (suser_sname()) NOT NULL,
    [LastUpdatedBy]             VARCHAR (50)     NULL,
    [Source]                    VARCHAR (50)     CONSTRAINT [DF_TGroup_Source] DEFAULT (app_name()) NOT NULL,
    CONSTRAINT [PK_TGroup] PRIMARY KEY CLUSTERED ([Key] ASC) WITH (OPTIMIZE_FOR_SEQUENTIAL_KEY = ON),
    CONSTRAINT [FK_TGroup_TIdentityUser] FOREIGN KEY ([LeaderTIdentityUserId]) REFERENCES [dbo].[TIdentityUser] ([Id]),
    CONSTRAINT [FK_TGroup_TMessageBoard] FOREIGN KEY ([TMessageBoardKey]) REFERENCES [dbo].[TMessageBoard] ([Key]),
    CONSTRAINT [FK_TGroup_TStripePlan] FOREIGN KEY ([SubscrptionTStripePlanKey]) REFERENCES [dbo].[TStripePlan] ([Key]),
    CONSTRAINT [UQ_TGroup_Name] UNIQUE NONCLUSTERED ([Name] ASC),
    CONSTRAINT [UQ_TGroup_ShortName] UNIQUE NONCLUSTERED ([ShortName] ASC)
);


GO
CREATE NONCLUSTERED INDEX [IDX_TGroup_TMessageBoardKey]
    ON [dbo].[TGroup]([TMessageBoardKey] ASC);


GO
CREATE NONCLUSTERED INDEX [IDX_TGroup_SubscrptionTStripePlanKey]
    ON [dbo].[TGroup]([SubscrptionTStripePlanKey] ASC);


GO
CREATE NONCLUSTERED INDEX [IDX_TGroup_LeaderTIdentityUserId]
    ON [dbo].[TGroup]([LeaderTIdentityUserId] ASC);


GO
CREATE UNIQUE INDEX [UQ_TGroup_IsSystem_One]
    ON [dbo].[TGroup]([IsSystem])
    WHERE [IsSystem] = 1;
