CREATE TABLE [dbo].[TIdentityUserClaim] (
    [Id]            UNIQUEIDENTIFIER CONSTRAINT [DF_TIdentityUserClaim_Id] DEFAULT (newsequentialid()) NOT NULL,
    [UserId]        UNIQUEIDENTIFIER NOT NULL,
    [ClaimType]     VARCHAR (256)    NOT NULL,
    [ClaimValue]    VARCHAR (256)    NOT NULL,
    [LastUpdatedBy] VARCHAR (50)     NULL,
    [Source]        VARCHAR (50)     CONSTRAINT [DF_TIdentityUserClaim_Source] DEFAULT (app_name()) NOT NULL,
    [TStamp]        DATETIME2 (7)    CONSTRAINT [DF_TIdentityUserClaim_TStamp] DEFAULT (getdate()) NOT NULL,
    [DateCreated]   DATETIME2 (7)    CONSTRAINT [DF_TIdentityUserClaim_DateCreated] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]     VARCHAR (50)     CONSTRAINT [DF_TIdentityUserClaim_CreatedBy] DEFAULT (suser_sname()) NOT NULL,
    CONSTRAINT [PK_IdentityUserClaim] PRIMARY KEY CLUSTERED ([Id] ASC) WITH (OPTIMIZE_FOR_SEQUENTIAL_KEY = ON),
    CONSTRAINT [FK_TIdentityUserClaim_TIdentityUser] FOREIGN KEY ([UserId]) REFERENCES [dbo].[TIdentityUser] ([Id]) ON DELETE CASCADE ON UPDATE CASCADE,
    CONSTRAINT [UQ_TIdentityUserClaim_UserIdClaimTypeClaimValue] UNIQUE NONCLUSTERED ([UserId] ASC, [ClaimType] ASC, [ClaimValue] ASC)
);

