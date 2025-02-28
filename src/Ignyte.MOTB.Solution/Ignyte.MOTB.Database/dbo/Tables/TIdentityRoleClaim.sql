CREATE TABLE [dbo].[TIdentityRoleClaim] (
    [Id]            UNIQUEIDENTIFIER CONSTRAINT [DF_TIdentityRoleClaim_Id] DEFAULT (newsequentialid()) NOT NULL,
    [RoleId]        UNIQUEIDENTIFIER NOT NULL,
    [ClaimType]     VARCHAR (256)    NOT NULL,
    [ClaimValue]    VARCHAR (256)    NOT NULL,
    [TStamp]        DATETIME2 (7)    CONSTRAINT [DF_TIdentityRoleClaim_TStamp] DEFAULT (getdate()) NOT NULL,
    [DateCreated]   DATETIME2 (7)    CONSTRAINT [DF_TIdentityRoleClaim_DateCreated] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]     VARCHAR (50)     CONSTRAINT [DF_TIdentityRoleClaim_CreatedBy] DEFAULT (suser_sname()) NOT NULL,
    [LastUpdatedBy] VARCHAR (50)     NULL,
    [Source]        VARCHAR (50)     CONSTRAINT [DF_TIdentityRoleClaim_Source] DEFAULT (app_name()) NOT NULL,
    CONSTRAINT [PK_IdentityRoleClaim] PRIMARY KEY CLUSTERED ([Id] ASC) WITH (OPTIMIZE_FOR_SEQUENTIAL_KEY = ON),
    CONSTRAINT [FK_TIdentityRoleClaim_TIdentityRole] FOREIGN KEY ([RoleId]) REFERENCES [dbo].[TIdentityRole] ([Id]) ON DELETE CASCADE ON UPDATE CASCADE,
    CONSTRAINT [UQ_TIdentityRoleClaim_RoleIdClaimTypeClaimValue] UNIQUE NONCLUSTERED ([RoleId] ASC, [ClaimType] ASC, [ClaimValue] ASC)
);

