CREATE TABLE [dbo].[TPaymentRecord] (
    [Key]                 UNIQUEIDENTIFIER CONSTRAINT [DF_TPaymentRecord_Key] DEFAULT (newsequentialid()) NOT NULL,
    [TIdentityUserId]     UNIQUEIDENTIFIER NOT NULL,
    [TGroupKey]           UNIQUEIDENTIFIER NOT NULL,
    [TTournamentKey]      UNIQUEIDENTIFIER NULL,
    [TGroupToTournamentKey] UNIQUEIDENTIFIER NULL,
    [TStripePlanKey]      UNIQUEIDENTIFIER NOT NULL,
    [PaymentType]         VARCHAR (20)     CONSTRAINT [DF_TPaymentRecord_PaymentType] DEFAULT ('Subscription') NOT NULL,
    [StripeId]            NVARCHAR (500)   NOT NULL,
    [StripeStatus]        NVARCHAR (150)   NOT NULL,
    [StripeAmount]        DECIMAL (9, 2)   CONSTRAINT [DF_TPaymentRecord_StripeAmount] DEFAULT ((0)) NOT NULL,
    [WasSuccess]          BIT              NOT NULL,
    [DateTimePurchased]   DATETIME2 (7)    CONSTRAINT [DF_TPaymentRecord_DateTimePurchased] DEFAULT (getdate()) NOT NULL,
    [SubscriptionValidTo] DATETIME2 (7)    NULL,
    [TStamp]              DATETIME2 (7)    CONSTRAINT [DF_TPaymentRecord_TStamp] DEFAULT (getdate()) NOT NULL,
    [DateCreated]         DATETIME2 (7)    CONSTRAINT [DF_TPaymentRecord_DateCreated] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]           VARCHAR (50)     CONSTRAINT [DF_TPaymentRecord_CreatedBy] DEFAULT (suser_sname()) NOT NULL,
    [LastUpdatedBy]       VARCHAR (50)     NULL,
    [Source]              VARCHAR (50)     CONSTRAINT [DF_TPaymentRecord_Source] DEFAULT (app_name()) NOT NULL,
    CONSTRAINT [PK_TPaymentRecord] PRIMARY KEY CLUSTERED ([Key] ASC) WITH (OPTIMIZE_FOR_SEQUENTIAL_KEY = ON),
    CONSTRAINT [CHK_TPaymentRecord_PaymentType_ValidValues] CHECK ([PaymentType]='OneTimeFee' OR [PaymentType]='Subscription'),
    CONSTRAINT [CHK_TPaymentRecord_TypeTournamentConsistency] CHECK ([PaymentType]='Subscription' AND [TTournamentKey] IS NULL OR [PaymentType]='OneTimeFee' AND [TTournamentKey] IS NOT NULL),
    CONSTRAINT [FK_TPaymentRecord_TGroup] FOREIGN KEY ([TGroupKey]) REFERENCES [dbo].[TGroup] ([Key]),
    CONSTRAINT [FK_TPaymentRecord_TIdentityUser] FOREIGN KEY ([TIdentityUserId]) REFERENCES [dbo].[TIdentityUser] ([Id]),
    CONSTRAINT [FK_TPaymentRecord_TStripePlan] FOREIGN KEY ([TStripePlanKey]) REFERENCES [dbo].[TStripePlan] ([Key]),
    CONSTRAINT [FK_TPaymentRecord_TTournament] FOREIGN KEY ([TTournamentKey]) REFERENCES [dbo].[TTournament] ([Key]),
    CONSTRAINT [FK_TPaymentRecord_TGroupToTournament] FOREIGN KEY ([TGroupToTournamentKey]) REFERENCES [dbo].[TGroupToTournament] ([Key])
);






GO
CREATE NONCLUSTERED INDEX [IDX_TPaymentRecord_TStripePlanKey]
    ON [dbo].[TPaymentRecord]([TStripePlanKey] ASC);


GO
CREATE NONCLUSTERED INDEX [IDX_TPaymentRecord_TIdentityUserId]
    ON [dbo].[TPaymentRecord]([TIdentityUserId] ASC);


GO
CREATE NONCLUSTERED INDEX [IDX_TPaymentRecord_TGroupKey]
    ON [dbo].[TPaymentRecord]([TGroupKey] ASC);

GO
CREATE NONCLUSTERED INDEX [IDX_TPaymentRecord_TTournamentKey]
    ON [dbo].[TPaymentRecord]([TTournamentKey] ASC);

GO
CREATE NONCLUSTERED INDEX [IDX_TPaymentRecord_PaymentType]
    ON [dbo].[TPaymentRecord]([PaymentType] ASC);

GO
CREATE NONCLUSTERED INDEX [IDX_TPaymentRecord_TGroupToTournamentKey]
    ON [dbo].[TPaymentRecord]([TGroupToTournamentKey] ASC);

GO
