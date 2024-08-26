/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TLeaderboard_Upsert
						
AUTHOR	:	Ignyte Software Inc © 2011 (DLG 4.0.8.0)
DATE	:	2/12/2024 10:19:04 AM

INPUTS	: 
		@Key uniqueidentifier  
		@TOfficialTournamentToGameTypeKey uniqueidentifier  
		@TUserKey uniqueidentifier  
		@Points int  
		@Position int  
		@DateLastUpdated datetime  
		@TStamp datetime  
		@DateCreated datetime  
		@CreatedBy varchar (50)  
		@LastUpdatedBy varchar (50) = null  
		@Source varchar (50)  

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will insert/Update 1 row in the table 'TLeaderboard' 

----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TLeaderboard_Upsert]
@Key uniqueidentifier , 
@TOfficialTournamentToGameTypeKey uniqueidentifier , 
@TUserKey uniqueidentifier , 
@Points int , 
@Position int , 
@DateLastUpdated datetime , 
@TStamp datetime , 
@DateCreated datetime , 
@CreatedBy varchar (50) , 
@LastUpdatedBy varchar (50) = null , 
@Source varchar (50) , 
@dlgErrorCode int OUTPUT

AS
SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
BEGIN TRAN

         
          -- create Table variable for columns default
          declare @____TEMP____TABLE___ table
          (
 	          column_name nvarchar(128),
 	          column_def nvarchar(4000)
          )
          insert into @____TEMP____TABLE___ SELECT column_name,column_default
          FROM INFORMATION_SCHEMA.COLUMNS (nolock) where table_Name ='TLeaderboard'
      
          --prepare temporary variable to iterate over default values.
          declare @___t nvarchar(4000)   
          declare @___s nvarchar(4000)

          --variables for substring calculation to remove starting and ending parentheses is exist
          declare @__i bigint
          declare @__j bigint
          declare @__len bigint
          
          declare @____temp_execution_result___ table /*temp table*/
          (result nvarchar (4000))

          ---declare this once in every insertion stored procedure
          declare @___GUIDTable Table
          (
          [Key] [uniqueidentifier] NOT NULL DEFAULT (newsequentialid())
          )
          
          --test if the passes parameter is null to get its default
          if @Key is null
          begin
            set @___t=(select column_def from @____TEMP____TABLE___ where column_name='Key')
            --trim default value from leading and ending parentheses.
            set @__i=charindex ('(',@___t);
            set @__len = len (@___t)
            set @__j = charindex (')',@___t,@__len);

            if @__i= 1 AND @__j =@__len
            begin
              set @___t=substring( @___t,2,@__len-2);
            end
            
          --the newsequentialid() can't be called outside table initializattion DDL
		      if lower (@___t) ='newsequentialid()' 
		      begin
              insert into @___GUIDTable ([key]) values(default)
              --for unique Identifier column use those lines
              set @Key = (select top (1) [key] from @___GUIDTable )
              delete @___GUIDTable --for other columns that miight come later 
			    end 
          else 
          begin     
            set @___t = 'select '+@___t      
            -- execute the default value expression
            insert into @____temp_execution_result___ execute sp_executesql @___t
            set @Key =  convert ( uniqueidentifier,(select result from @____temp_execution_result___));
            
            --clears temp table data to be ready for next insertion (for other procedure params)
            delete  from @____temp_execution_result___ 
          end
          
               

          end        
          --test if the passes parameter is null to get its default
          if @TOfficialTournamentToGameTypeKey is null
          begin
            set @___t=(select column_def from @____TEMP____TABLE___ where column_name='TOfficialTournamentToGameTypeKey')
            --trim default value from leading and ending parentheses.
            set @__i=charindex ('(',@___t);
            set @__len = len (@___t)
            set @__j = charindex (')',@___t,@__len);

            if @__i= 1 AND @__j =@__len
            begin
              set @___t=substring( @___t,2,@__len-2);
            end
            
          --the newsequentialid() can't be called outside table initializattion DDL
		      if lower (@___t) ='newsequentialid()' 
		      begin
              insert into @___GUIDTable ([key]) values(default)
              --for unique Identifier column use those lines
              set @TOfficialTournamentToGameTypeKey = (select top (1) [key] from @___GUIDTable )
              delete @___GUIDTable --for other columns that miight come later 
			    end 
          else 
          begin     
            set @___t = 'select '+@___t      
            -- execute the default value expression
            insert into @____temp_execution_result___ execute sp_executesql @___t
            set @TOfficialTournamentToGameTypeKey =  convert ( uniqueidentifier,(select result from @____temp_execution_result___));
            
            --clears temp table data to be ready for next insertion (for other procedure params)
            delete  from @____temp_execution_result___ 
          end
          
               

          end        
          --test if the passes parameter is null to get its default
          if @TUserKey is null
          begin
            set @___t=(select column_def from @____TEMP____TABLE___ where column_name='TUserKey')
            --trim default value from leading and ending parentheses.
            set @__i=charindex ('(',@___t);
            set @__len = len (@___t)
            set @__j = charindex (')',@___t,@__len);

            if @__i= 1 AND @__j =@__len
            begin
              set @___t=substring( @___t,2,@__len-2);
            end
            
          --the newsequentialid() can't be called outside table initializattion DDL
		      if lower (@___t) ='newsequentialid()' 
		      begin
              insert into @___GUIDTable ([key]) values(default)
              --for unique Identifier column use those lines
              set @TUserKey = (select top (1) [key] from @___GUIDTable )
              delete @___GUIDTable --for other columns that miight come later 
			    end 
          else 
          begin     
            set @___t = 'select '+@___t      
            -- execute the default value expression
            insert into @____temp_execution_result___ execute sp_executesql @___t
            set @TUserKey =  convert ( uniqueidentifier,(select result from @____temp_execution_result___));
            
            --clears temp table data to be ready for next insertion (for other procedure params)
            delete  from @____temp_execution_result___ 
          end
          
               

          end        
          --test if the passes parameter is null to get its default
          if @Points is null
          begin
            set @___t=(select column_def from @____TEMP____TABLE___ where column_name='Points')
            --trim default value from leading and ending parentheses.
            set @__i=charindex ('(',@___t);
            set @__len = len (@___t)
            set @__j = charindex (')',@___t,@__len);

            if @__i= 1 AND @__j =@__len
            begin
              set @___t=substring( @___t,2,@__len-2);
            end
            
          
            set @___t = 'select '+@___t      
            -- execute the default value expression
            insert into @____temp_execution_result___ execute sp_executesql @___t
            set @Points =  convert ( int,(select result from @____temp_execution_result___));
            
            --clears temp table data to be ready for next insertion (for other procedure params)
            delete  from @____temp_execution_result___ 
               

          end        
          --test if the passes parameter is null to get its default
          if @Position is null
          begin
            set @___t=(select column_def from @____TEMP____TABLE___ where column_name='Position')
            --trim default value from leading and ending parentheses.
            set @__i=charindex ('(',@___t);
            set @__len = len (@___t)
            set @__j = charindex (')',@___t,@__len);

            if @__i= 1 AND @__j =@__len
            begin
              set @___t=substring( @___t,2,@__len-2);
            end
            
          
            set @___t = 'select '+@___t      
            -- execute the default value expression
            insert into @____temp_execution_result___ execute sp_executesql @___t
            set @Position =  convert ( int,(select result from @____temp_execution_result___));
            
            --clears temp table data to be ready for next insertion (for other procedure params)
            delete  from @____temp_execution_result___ 
               

          end        
          --test if the passes parameter is null to get its default
          if @DateLastUpdated is null
          begin
            set @___t=(select column_def from @____TEMP____TABLE___ where column_name='DateLastUpdated')
            --trim default value from leading and ending parentheses.
            set @__i=charindex ('(',@___t);
            set @__len = len (@___t)
            set @__j = charindex (')',@___t,@__len);

            if @__i= 1 AND @__j =@__len
            begin
              set @___t=substring( @___t,2,@__len-2);
            end
            
          
            set @___t = 'select '+@___t      
            -- execute the default value expression
            insert into @____temp_execution_result___ execute sp_executesql @___t
            set @DateLastUpdated =  convert ( datetime,(select result from @____temp_execution_result___));
            
            --clears temp table data to be ready for next insertion (for other procedure params)
            delete  from @____temp_execution_result___ 
               

          end        
          --test if the passes parameter is null to get its default
          if @TStamp is null
          begin
            set @___t=(select column_def from @____TEMP____TABLE___ where column_name='TStamp')
            --trim default value from leading and ending parentheses.
            set @__i=charindex ('(',@___t);
            set @__len = len (@___t)
            set @__j = charindex (')',@___t,@__len);

            if @__i= 1 AND @__j =@__len
            begin
              set @___t=substring( @___t,2,@__len-2);
            end
            
          
            set @___t = 'select '+@___t      
            -- execute the default value expression
            insert into @____temp_execution_result___ execute sp_executesql @___t
            set @TStamp =  convert ( datetime,(select result from @____temp_execution_result___));
            
            --clears temp table data to be ready for next insertion (for other procedure params)
            delete  from @____temp_execution_result___ 
               

          end        
          --test if the passes parameter is null to get its default
          if @DateCreated is null
          begin
            set @___t=(select column_def from @____TEMP____TABLE___ where column_name='DateCreated')
            --trim default value from leading and ending parentheses.
            set @__i=charindex ('(',@___t);
            set @__len = len (@___t)
            set @__j = charindex (')',@___t,@__len);

            if @__i= 1 AND @__j =@__len
            begin
              set @___t=substring( @___t,2,@__len-2);
            end
            
          
            set @___t = 'select '+@___t      
            -- execute the default value expression
            insert into @____temp_execution_result___ execute sp_executesql @___t
            set @DateCreated =  convert ( datetime,(select result from @____temp_execution_result___));
            
            --clears temp table data to be ready for next insertion (for other procedure params)
            delete  from @____temp_execution_result___ 
               

          end        
          --test if the passes parameter is null to get its default
          if @CreatedBy is null
          begin
            set @___t=(select column_def from @____TEMP____TABLE___ where column_name='CreatedBy')
            --trim default value from leading and ending parentheses.
            set @__i=charindex ('(',@___t);
            set @__len = len (@___t)
            set @__j = charindex (')',@___t,@__len);

            if @__i= 1 AND @__j =@__len
            begin
              set @___t=substring( @___t,2,@__len-2);
            end
            
          
            set @___t = 'select '+@___t      
            -- execute the default value expression
            insert into @____temp_execution_result___ execute sp_executesql @___t
            set @CreatedBy =  convert ( varchar (50),(select result from @____temp_execution_result___));
            
            --clears temp table data to be ready for next insertion (for other procedure params)
            delete  from @____temp_execution_result___ 
               

          end        
          --test if the passes parameter is null to get its default
          if @LastUpdatedBy is null
          begin
            set @___t=(select column_def from @____TEMP____TABLE___ where column_name='LastUpdatedBy')
            --trim default value from leading and ending parentheses.
            set @__i=charindex ('(',@___t);
            set @__len = len (@___t)
            set @__j = charindex (')',@___t,@__len);

            if @__i= 1 AND @__j =@__len
            begin
              set @___t=substring( @___t,2,@__len-2);
            end
            
          
            set @___t = 'select '+@___t      
            -- execute the default value expression
            insert into @____temp_execution_result___ execute sp_executesql @___t
            set @LastUpdatedBy =  convert ( varchar (50),(select result from @____temp_execution_result___));
            
            --clears temp table data to be ready for next insertion (for other procedure params)
            delete  from @____temp_execution_result___ 
               

          end        
          --test if the passes parameter is null to get its default
          if @Source is null
          begin
            set @___t=(select column_def from @____TEMP____TABLE___ where column_name='Source')
            --trim default value from leading and ending parentheses.
            set @__i=charindex ('(',@___t);
            set @__len = len (@___t)
            set @__j = charindex (')',@___t,@__len);

            if @__i= 1 AND @__j =@__len
            begin
              set @___t=substring( @___t,2,@__len-2);
            end
            
          
            set @___t = 'select '+@___t      
            -- execute the default value expression
            insert into @____temp_execution_result___ execute sp_executesql @___t
            set @Source =  convert ( varchar (50),(select result from @____temp_execution_result___));
            
            --clears temp table data to be ready for next insertion (for other procedure params)
            delete  from @____temp_execution_result___ 
               

          end        
            


          
			IF EXISTS ( SELECT * FROM [dbo].TLeaderboard WITH (UPDLOCK) WHERE [Key] = @Key )
			    -- UPDATE a row in the table
				 UPDATE [dbo].[TLeaderboard]
				 SET
				 	[TOfficialTournamentToGameTypeKey] = @TOfficialTournamentToGameTypeKey ,
	[TUserKey] = @TUserKey ,
	[Points] = @Points ,
	[Position] = @Position ,
	[DateLastUpdated] = @DateLastUpdated ,
	[TStamp] = @TStamp ,
	[DateCreated] = @DateCreated ,
	[CreatedBy] = @CreatedBy ,
	[LastUpdatedBy] = @LastUpdatedBy ,
	[Source] = @Source
				 WHERE [Key] = @Key
			ELSE
			   -- INSERT a new row in the table
			    INSERT INTO [dbo].[TLeaderboard]( [Key],[TOfficialTournamentToGameTypeKey],[TUserKey],[Points],[Position],[DateLastUpdated],[TStamp],[DateCreated],[CreatedBy],[LastUpdatedBy],[Source] )
				VALUES ( @Key,@TOfficialTournamentToGameTypeKey,@TUserKey,@Points,@Position,@DateLastUpdated,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source )


          -- Get the Error Code for the statment just executed
          SET @dlgErrorCode = @@ERROR


COMMIT