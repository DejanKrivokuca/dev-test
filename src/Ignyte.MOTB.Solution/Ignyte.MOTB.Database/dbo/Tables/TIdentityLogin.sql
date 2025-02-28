CREATE TABLE [dbo].[TIdentityLogin] (
    [Id]            UNIQUEIDENTIFIER CONSTRAINT [DF_TIdentityLogin_Id] DEFAULT (newsequentialid()) NOT NULL,
    [UserId]        UNIQUEIDENTIFIER NOT NULL,
    [LoginProvider] VARCHAR (128)    NOT NULL,
    [ProviderKey]   VARCHAR (128)    NOT NULL,
    [Name]          VARCHAR (256)    NOT NULL,
    [LastUpdatedBy] VARCHAR (50)     NULL,
    [Source]        VARCHAR (50)     CONSTRAINT [DF_TIdentityLogin_Source] DEFAULT (app_name()) NOT NULL,
    [TStamp]        DATETIME2 (7)    CONSTRAINT [DF_TIdentityLogin_TStamp] DEFAULT (getdate()) NOT NULL,
    [DateCreated]   DATETIME2 (7)    CONSTRAINT [DF_TIdentityLogin_DateCreated] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]     VARCHAR (50)     CONSTRAINT [DF_TIdentityLogin_CreatedBy] DEFAULT (suser_sname()) NOT NULL,
    CONSTRAINT [PK_IdentityLogin] PRIMARY KEY CLUSTERED ([Id] ASC) WITH (OPTIMIZE_FOR_SEQUENTIAL_KEY = ON),
    CONSTRAINT [FK_TIdentityLogin_TIdentityUser] FOREIGN KEY ([UserId]) REFERENCES [dbo].[TIdentityUser] ([Id]) ON DELETE CASCADE ON UPDATE CASCADE,
    CONSTRAINT [UQ_TIdentityLogin_LoginProviderProviderKey] UNIQUE NONCLUSTERED ([LoginProvider] ASC, [ProviderKey] ASC)
);




GO
CREATE NONCLUSTERED INDEX [IDX_TIdentityLogin_UserId]
    ON [dbo].[TIdentityLogin]([UserId] ASC);

