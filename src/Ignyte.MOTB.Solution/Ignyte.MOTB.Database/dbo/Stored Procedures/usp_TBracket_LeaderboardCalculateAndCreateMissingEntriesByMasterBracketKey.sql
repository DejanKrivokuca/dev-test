

/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : usp_TBracket_PointsCaluculationByPrimaryKey
						
AUTHOR	:	Jecmenic Igor
DATE	:	14/01/2025 2:49:18 PM

INPUTS	: 
		@Key uniqueidentifier 

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : Recalculate all points for master bracket key
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[usp_TBracket_LeaderboardCalculateAndCreateMissingEntriesByMasterBracketKey]
@masterBracketKey uniqueidentifier ,
@dlgErrorCode int OUTPUT
AS
begin
	declare @tournamentKey uniqueidentifier
	declare @tournamentName varchar(100)

	-- entries for master bracket
	set @tournamentKey =  (select top 1 [Key]  FROM [TTournament] as T
	where T.MasterTBracketKey = @masterBracketKey)
	set @tournamentName =  (select top 1 [Name]  FROM [TTournament] as T
	where T.MasterTBracketKey = @masterBracketKey)

	----- ********** Traditional entry points
	DECLARE TraditionalEntry_Cursor CURSOR
	FOR
	SELECT TE.[Key] FROM [TTraditionalEntry] as TE
	where TE.TGroupToTournamentKey in  (SELECT GT.[Key]  FROM [TGroupToTournament]  as GT where GT.TTournamentKey = @tournamentKey)

	declare @traditionalEntryKey uniqueidentifier
	declare @traditionalEntryExists integer

	OPEN TraditionalEntry_Cursor;
	FETCH NEXT
	FROM TraditionalEntry_Cursor
	INTO @traditionalEntryKey

	WHILE @@FETCH_STATUS = 0
	BEGIN
		-- Check if entry already exists
		set @traditionalEntryExists = (select count(*) from [TLeaderboardRecord] where [TTraditionalEntryKey] = @traditionalEntryKey)
		if( @traditionalEntryExists = 0 )
		begin
			INSERT INTO [TLeaderboardRecord]
					   ([Key]
					   ,[TOfficialTournamentToGameTypeKey]
					   ,[TTraditionalEntryKey]
					   ,[TFantasyEntryKey]
					   ,[TIdentityUserId]
					   ,[EntryName]
					   ,[TournamentName]
					   ,[Username]
					   ,[Points]
					   ,[Position]
					   ,[DateLastUpdated]
					   ,[TStamp]
					   ,[DateCreated]
					   ,[CreatedBy]
					   ,[LastUpdatedBy]
					   ,[Source]
					   ,[PossiblePoints])
			SELECT	NEWID(),
					TE.TOfficialTournamentToGameTypeKey, 
					TE.[Key], 
					null, 
					TE.TIdentityUserId, 
					TE.[Name], 
					@tournamentName, 
					IU.Username,
					0,
					0,
					GETDATE(),
					GETDATE(),
					GETDATE(),
					'admin',
					'admin',
					'SQL script',
					0
			FROM [TTraditionalEntry] as TE
			INNER JOIN [TIdentityUser] as IU on TE.TIdentityUserId =  IU.Id
			where TE.[Key] = @traditionalEntryKey
		end 

		FETCH NEXT
			FROM TraditionalEntry_Cursor
			INTO @traditionalEntryKey
	END;

	CLOSE TraditionalEntry_Cursor;

	DEALLOCATE TraditionalEntry_Cursor;

	----- ********** Fantasy entry points
	declare @fantasyEntryKey uniqueidentifier
	declare @fantasyEntryExists integer

	DECLARE FantasyEntry_Cursor CURSOR
	FOR
	SELECT FE.[Key] FROM [TFantasyEntry] as FE
	where FE.TGroupToTournamentKey in  (SELECT GT.[Key]  FROM [TGroupToTournament]  as GT where GT.TTournamentKey = @tournamentKey)

	OPEN FantasyEntry_Cursor;

	FETCH NEXT
	FROM FantasyEntry_Cursor
	INTO @fantasyEntryKey

	WHILE @@FETCH_STATUS = 0
	BEGIN
		-- Check if entry already exists
		set @fantasyEntryExists = (select count(*) from [TLeaderboardRecord] where [TFantasyEntryKey] = @fantasyEntryKey)
		if( @fantasyEntryExists = 0 )
		begin
			INSERT INTO [TLeaderboardRecord]
					   ([Key]
					   ,[TOfficialTournamentToGameTypeKey]
					   ,[TTraditionalEntryKey]
					   ,[TFantasyEntryKey]
					   ,[TIdentityUserId]
					   ,[EntryName]
					   ,[TournamentName]
					   ,[Username]
					   ,[Points]
					   ,[Position]
					   ,[DateLastUpdated]
					   ,[TStamp]
					   ,[DateCreated]
					   ,[CreatedBy]
					   ,[LastUpdatedBy]
					   ,[Source]
					   ,[PossiblePoints])
			SELECT	NEWID(),
					FE.TOfficialTournamentToGameTypeKey, 
					null, 
					FE.[Key], 
					FE.TIdentityUserId, 
					FE.[Name], 
					@tournamentName, 
					IU.Username,
					0,
					0,
					GETDATE(),
					GETDATE(),
					GETDATE(),
					'admin',
					'admin',
					'SQL script',
					0
			FROM TFantasyEntry as FE
			INNER JOIN [TIdentityUser] as IU on FE.TIdentityUserId =  IU.Id
			where FE.[Key] = @fantasyEntryKey
		end

		FETCH NEXT
			FROM FantasyEntry_Cursor
			INTO @fantasyEntryKey
	END;

	CLOSE FantasyEntry_Cursor;

	DEALLOCATE FantasyEntry_Cursor;

	----- ********** Random Pick entry
	declare @randomPickEntryKey uniqueidentifier
	declare @randomPickEntryExists integer

	DECLARE RandomPickEntry_Cursor CURSOR
	FOR
	SELECT RPE.[Key] FROM [TRandomPickEntry] as RPE
	where RPE.TGroupToTournamentKey in (SELECT GT.[Key] FROM [TGroupToTournament] as GT where GT.TTournamentKey = @tournamentKey)

	OPEN RandomPickEntry_Cursor;

	FETCH NEXT
	FROM RandomPickEntry_Cursor
	INTO @randomPickEntryKey

	WHILE @@FETCH_STATUS = 0
	BEGIN
		set @randomPickEntryExists = (select count(*) from [TLeaderboardRecord] where [TRandomPickEntryKey] = @randomPickEntryKey)
		if( @randomPickEntryExists = 0 )
		begin
			INSERT INTO [TLeaderboardRecord]
					   ([Key]
					   ,[TOfficialTournamentToGameTypeKey]
					   ,[TTraditionalEntryKey]
					   ,[TFantasyEntryKey]
					   ,[TRandomPickEntryKey]
					   ,[TIdentityUserId]
					   ,[EntryName]
					   ,[TournamentName]
					   ,[Username]
					   ,[Points]
					   ,[Position]
					   ,[DateLastUpdated]
					   ,[TStamp]
					   ,[DateCreated]
					   ,[CreatedBy]
					   ,[LastUpdatedBy]
					   ,[Source]
					   ,[PossiblePoints])
			SELECT  NEWID(),
					RPE.TOfficialTournamentToGameTypeKey,
					null,
					null,
					RPE.[Key],
					RPE.TIdentityUserId,
					RPE.[Name],
					@tournamentName,
					IU.Username,
					0,
					0,
					GETDATE(),
					GETDATE(),
					GETDATE(),
					'admin',
					'admin',
					'SQL script',
					0
			FROM TRandomPickEntry as RPE
			INNER JOIN [TIdentityUser] as IU on RPE.TIdentityUserId = IU.Id
			where RPE.[Key] = @randomPickEntryKey
		end

		FETCH NEXT
			FROM RandomPickEntry_Cursor
			INTO @randomPickEntryKey
	END;

	CLOSE RandomPickEntry_Cursor;

	DEALLOCATE RandomPickEntry_Cursor;

	-- Get the Error Code for the statment just executed
	SET @dlgErrorCode = @@ERROR
end