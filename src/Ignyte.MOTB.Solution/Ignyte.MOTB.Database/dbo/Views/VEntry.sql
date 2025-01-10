CREATE VIEW [dbo].[VEntry] AS
SELECT TE.[Key], TE.[TIdentityUserId], TE.[Name], 'TraditionalEntry' as [Type], TE.TOfficialTournamentToGameTypeKey, TE.TGroupToTournamentKey, TE.TBracketKey, CAST(NULL AS uniqueidentifier) as TTeamKey, TE.DateTimeEntered, TE.DateTimeUpdated, TE.TStamp, TE.DateCreated, TE.CreatedBy, TE.LastUpdatedBy, TE.Source
FROM [dbo].[TTraditionalEntry] as TE
UNION
SELECT FE.[Key], FE.[TIdentityUserId], FE.[Name], 'FantasyEntry' as [Type], FE.TOfficialTournamentToGameTypeKey, FE.TGroupToTournamentKey, CAST(NULL AS uniqueidentifier) as TBracketKey, CAST(NULL AS uniqueidentifier) as TTeamKey,	FE.DateTimeEntered, FE.DateTimeUpdated, FE.TStamp, FE.DateCreated, FE.CreatedBy, FE.LastUpdatedBy, FE.Source
FROM [dbo].[TFantasyEntry] aS FE
UNION
SELECT RPE.[Key], RPE.[TIdentityUserId], CAST(NULL as nvarchar(50)) as [Name], 'RandomPickEntry' as [Type], RPE.TOfficialTournamentToGameTypeKey, CAST(NULL AS uniqueidentifier) as TGroupToTournamentKey, CAST(NULL AS uniqueidentifier) as TBracketKey, RPE.TTeamKey, RPE.DateTimeEntered, CAST(NULL AS datetime2) as DateTimeUpdated, RPE.TStamp,	RPE.DateCreated, RPE.CreatedBy,	RPE.LastUpdatedBy, RPE.Source
FROM [dbo].[TRandomPickEntry]  as RPE