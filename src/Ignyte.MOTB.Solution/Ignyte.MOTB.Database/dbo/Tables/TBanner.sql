CREATE TABLE [dbo].[TBanner] (
    [Key]            UNIQUEIDENTIFIER CONSTRAINT [DF_TBanner_Key] DEFAULT (newsequentialid()) NOT NULL,
    [Title]          NVARCHAR (100)   NOT NULL,
    [Description]    NVARCHAR (500)   NOT NULL,
    [ImageUrl]       NVARCHAR (100)   NULL,
    [ButtonText]     NVARCHAR (100)   NULL,
    [ButtonUrl]      NVARCHAR (100)   NULL,
    [IsActive]       BIT              CONSTRAINT [DF_TBanner_IsActive] DEFAULT ((1)) NOT NULL,
    [ViewOrderIndex] INT              CONSTRAINT [DF_TBanner_ViewOrderIndex] DEFAULT ((1)) NOT NULL,
    [TStamp]         DATETIME2 (7)    CONSTRAINT [DF_TBanner_TStamp] DEFAULT (getdate()) NOT NULL,
    [DateCreated]    DATETIME2 (7)    CONSTRAINT [DF_TBanner_DateCreated] DEFAULT (getdate()) NOT NULL,
    [CreatedBy]      VARCHAR (50)     CONSTRAINT [DF_TBanner_CreatedBy] DEFAULT (suser_sname()) NOT NULL,
    [LastUpdatedBy]  VARCHAR (50)     NULL,
    [Source]         VARCHAR (50)     CONSTRAINT [DF_TBanner_Source] DEFAULT (app_name()) NOT NULL,
    [CSSClass]       VARCHAR (100)    NULL,
    CONSTRAINT [PK_TBanner] PRIMARY KEY CLUSTERED ([Key] ASC) WITH (OPTIMIZE_FOR_SEQUENTIAL_KEY = ON)
);

