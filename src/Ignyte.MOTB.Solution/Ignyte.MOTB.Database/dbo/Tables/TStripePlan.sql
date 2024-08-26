CREATE TABLE [dbo].[TStripePlan] (
    [Key]             UNIQUEIDENTIFIER CONSTRAINT [DF_TStripePlan_Key] DEFAULT (newsequentialid()) NOT NULL,
    [Name]            NVARCHAR (50)    NOT NULL,
    [Description]     NVARCHAR (500)   CONSTRAINT [DF_TStripePlan_Description] DEFAULT ('') NOT NULL,
    [StripeKey]       NVARCHAR (150)   NOT NULL,
    [IsSubscription]  BIT              NOT NULL,
    [IsSinglePayment] BIT              NOT NULL,
    [IsActive]        BIT              CONSTRAINT [DF_TStripePlan_IsActive] DEFAULT ((1)) NOT NULL,
    [TStamp]          DATETIME2 (7)    CONSTRAINT [DF_TStripePlan_TStamp] DEFAULT (getdate()) NOT NULL,
    [DateCreated]     DATETIME2 (7)    CONSTRAINT [DF_TStripePlan_DateCreated] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]       VARCHAR (50)     CONSTRAINT [DF_TStripePlan_CreatedBy] DEFAULT (suser_sname()) NOT NULL,
    [LastUpdatedBy]   VARCHAR (50)     NULL,
    [Source]          VARCHAR (50)     CONSTRAINT [DF_TStripePlan_Source] DEFAULT (app_name()) NOT NULL,
    CONSTRAINT [PK_TStripePlan] PRIMARY KEY CLUSTERED ([Key] ASC),
    CONSTRAINT [UQ_TStripePlan_Name] UNIQUE NONCLUSTERED ([Name] ASC),
    CONSTRAINT [UQ_TStripePlan_StripeKey] UNIQUE NONCLUSTERED ([StripeKey] ASC)
);

