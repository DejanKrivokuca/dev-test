CREATE TABLE [dbo].[TIdentityUserRole] (
    [Id]            UNIQUEIDENTIFIER CONSTRAINT [DF_TIdentityUserRole_Id] DEFAULT (newsequentialid()) NOT NULL,
    [UserId]        UNIQUEIDENTIFIER NOT NULL,
    [RoleId]        UNIQUEIDENTIFIER NOT NULL,
    [Source]        VARCHAR (50)     CONSTRAINT [DF_TIdentityUserRole_Source] DEFAULT (app_name()) NOT NULL,
    [TStamp]        DATETIME2 (7)    CONSTRAINT [DF_TIdentityUserRole_TStamp] DEFAULT (getdate()) NOT NULL,
    [DateCreated]   DATETIME2 (7)    CONSTRAINT [DF_TIdentityUserRole_DateCreated] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]     VARCHAR (50)     CONSTRAINT [DF_TIdentityUserRole_CreatedBy] DEFAULT (suser_sname()) NOT NULL,
    [LastUpdatedBy] VARCHAR (50)     NULL,
    CONSTRAINT [PK_TIdentityUserRole] PRIMARY KEY CLUSTERED ([Id] ASC) WITH (OPTIMIZE_FOR_SEQUENTIAL_KEY = ON),
    CONSTRAINT [FK_TIdentityUserRole_TIdentityRole] FOREIGN KEY ([RoleId]) REFERENCES [dbo].[TIdentityRole] ([Id]) ON DELETE CASCADE ON UPDATE CASCADE,
    CONSTRAINT [FK_TIdentityUserRole_TIdentityUser] FOREIGN KEY ([UserId]) REFERENCES [dbo].[TIdentityUser] ([Id]) ON DELETE CASCADE ON UPDATE CASCADE,
    CONSTRAINT [UQ_TIdentityUserRole_UserIdRoleId] UNIQUE NONCLUSTERED ([UserId] ASC, [RoleId] ASC)
);

