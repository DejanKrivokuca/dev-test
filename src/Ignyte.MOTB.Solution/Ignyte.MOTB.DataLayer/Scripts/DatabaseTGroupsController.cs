using Microsoft.Extensions.Logging;
using Ignyte.MOTB.DataAccess.SharedConstants;

namespace Ignyte.MOTB.DataLayer.Scripts;

/// <summary>
/// Database controller for managing system groups
/// Responsible for seeding and maintaining default system groups
/// </summary>
public class DatabaseTGroupsController
{
    #region Constants/Fields

    /// <summary>
    /// Keys for identifying different system groups
    /// </summary>
    public enum GroupKeys
    {
        SystemGroup
    }

    /// <summary>
    /// Master List of Default Groups
    /// Note: System groups have predefined IDs, admin user as leader, and are always Public, Official, Active, System
    /// </summary>
    private static readonly Dictionary<GroupKeys, Group> Groups = new Dictionary<GroupKeys, Group>
    {
        { GroupKeys.SystemGroup, new Group(
            "System Group",
            "SYS",
            EntityConstants.SystemGroups.SystemGroup, // Group Key
            EntityConstants.DefaultUsers.DefaultAdmin  // Admin user as leader
        )}
    };

    private const string SeederClassName = "DatabaseTGroupsController";
    private const string SystemAsSource = "System";

    #endregion

    #region Public methods

    /// <summary>
    /// Checks and writes groups in database from the master list.
    /// If the database does not have the required row, it is inserted.
    /// If the data of the row obtained by the key do not match, the row is overwritten.
    /// </summary>
    /// <param name="logger">Logger instance for tracking operations</param>
    /// <exception cref="Exception">Thrown when database operations fail</exception>
    public static void ForcePushGroupsToDataBase(ILogger logger)
    {
        logger.LogInformation("{Component} Starting force push of {GroupCount} groups to database",
            SeederClassName, Groups.Count);

        foreach (KeyValuePair<GroupKeys, Group> group in Groups)
        {
            try
            {
                CheckGroupToDataBase(group.Value);
            }
            catch (Exception ex)
            {
                if (ex is NonExistsGroupInDataBase)
                {
                    var missingGroupEx = ex as NonExistsGroupInDataBase;
                    logger.LogWarning("{Component} Group {GroupId} {GroupName} not found in database. Adding system group with leader {LeaderId}",
                        SeederClassName, missingGroupEx.Group.Key, missingGroupEx.Group.Name, missingGroupEx.Group.LeaderTIdentityUserId);

                    InsertGroupToDataBase(group.Value);

                    logger.LogInformation("{Component} Group {GroupId} {GroupName} successfully added to database with leader {LeaderId}",
                        SeederClassName, group.Value.Key, group.Value.Name, group.Value.LeaderTIdentityUserId);
                }
                else if (ex is IncorrectDataOfGroupInDataBase)
                {
                    var incorrectDataEx = ex as IncorrectDataOfGroupInDataBase;
                    logger.LogWarning("{Component} Group {GroupId} {GroupName} has incorrect data in database. Updating group with leader {LeaderId}",
                        SeederClassName, incorrectDataEx.Group.Key, incorrectDataEx.Group.Name, incorrectDataEx.Group.LeaderTIdentityUserId);

                    UpdateGroupInDataBase(group.Value);

                    logger.LogInformation("{Component} Group {GroupId} {GroupName} successfully updated in database with leader {LeaderId}",
                        SeederClassName, group.Value.Key, group.Value.Name, group.Value.LeaderTIdentityUserId);
                }
                else
                {
                    throw;
                }
            }
        }

        logger.LogInformation("{Component} Completed force push of groups to database", SeederClassName);
    }

    /// <summary>
    /// Asynchronously checks and writes groups in database from the master list.
    /// If the database does not have the required row, it is inserted.
    /// If the data of the row obtained by the key do not match, the row is overwritten.
    /// </summary>
    /// <param name="logger">Logger instance for tracking operations</param>
    /// <returns>A task representing the asynchronous operation</returns>
    /// <exception cref="Exception">Thrown when database operations fail</exception>
    public static async Task ForcePushGroupsToDataBaseAsync(ILogger logger)
    {
        logger.LogInformation("{Component} Starting force push of {GroupCount} groups to database",
            SeederClassName, Groups.Count);

        foreach (KeyValuePair<GroupKeys, Group> group in Groups)
        {
            try
            {
                await CheckGroupToDataBaseAsync(group.Value);
            }
            catch (Exception ex)
            {
                if (ex is NonExistsGroupInDataBase)
                {
                    var missingGroupEx = ex as NonExistsGroupInDataBase;
                    logger.LogWarning("{Component} Group {GroupId} {GroupName} not found in database. Adding system group with leader {LeaderId}",
                        SeederClassName, missingGroupEx.Group.Key, missingGroupEx.Group.Name, missingGroupEx.Group.LeaderTIdentityUserId);

                    await InsertGroupToDataBaseAsync(group.Value);

                    logger.LogInformation("{Component} Group {GroupId} {GroupName} successfully added to database with leader {LeaderId}",
                        SeederClassName, group.Value.Key, group.Value.Name, group.Value.LeaderTIdentityUserId);
                }
                else if (ex is IncorrectDataOfGroupInDataBase)
                {
                    var incorrectDataEx = ex as IncorrectDataOfGroupInDataBase;
                    logger.LogWarning("{Component} Group {GroupId} {GroupName} has incorrect data in database. Updating group with leader {LeaderId}",
                        SeederClassName, incorrectDataEx.Group.Key, incorrectDataEx.Group.Name, incorrectDataEx.Group.LeaderTIdentityUserId);

                    await UpdateGroupInDataBaseAsync(group.Value);

                    logger.LogInformation("{Component} Group {GroupId} {GroupName} successfully updated in database with leader {LeaderId}",
                        SeederClassName, group.Value.Key, group.Value.Name, group.Value.LeaderTIdentityUserId);
                }
                else
                {
                    throw;
                }
            }
        }

        logger.LogInformation("{Component} Completed force push of groups to database", SeederClassName);
    }

    #endregion

    #region Internal methods

    /// <summary>
    /// Gets group by its key
    /// </summary>
    /// <param name="groupKey">The group key to search for</param>
    /// <returns>Group object if found</returns>
    /// <exception cref="KeyNotFoundException">Thrown when group key is not found</exception>
    internal static Group GetGroupByKey(GroupKeys groupKey)
    {
        if (!Groups.ContainsKey(groupKey))
        {
            throw new KeyNotFoundException($"Group key {groupKey} not found in Groups dictionary");
        }
        return Groups[groupKey];
    }

    /// <summary>
    /// Adds all groups to the database based on the master list.
    /// Creates group records with the specified leader assignments.
    /// </summary>
    /// <exception cref="Exception">Thrown when database insertion fails</exception>
    internal static void InsertGroupsToDataBase()
    {
        foreach (KeyValuePair<GroupKeys, Group> group in Groups)
        {
            InsertGroupToDataBase(group.Value);
        }
    }

    /// <summary>
    /// Asynchronously adds all groups to the database based on the master list.
    /// Creates group records with the specified leader assignments.
    /// </summary>
    /// <returns>A task representing the asynchronous operation</returns>
    /// <exception cref="Exception">Thrown when database insertion fails</exception>
    internal static async Task InsertGroupsToDataBaseAsync()
    {
        foreach (KeyValuePair<GroupKeys, Group> group in Groups)
        {
            await InsertGroupToDataBaseAsync(group.Value);
        }
    }

    /// <summary>
    /// Validates that all groups from the master list exist in the database with correct data.
    /// </summary>
    /// <exception cref="IncorrectDataOfGroupInDataBase">Thrown when group data doesn't match expected values</exception>
    /// <exception cref="NonExistsGroupInDataBase">Thrown when group doesn't exist in database</exception>
    internal static void CheckGroupsToDataBase()
    {
        foreach (KeyValuePair<GroupKeys, Group> group in Groups)
        {
            CheckGroupToDataBase(group.Value);
        }
    }

    /// <summary>
    /// Asynchronously validates that all groups from the master list exist in the database with correct data.
    /// </summary>
    /// <returns>A task representing the asynchronous validation operation</returns>
    /// <exception cref="IncorrectDataOfGroupInDataBase">Thrown when group data doesn't match expected values</exception>
    /// <exception cref="NonExistsGroupInDataBase">Thrown when group doesn't exist in database</exception>
    internal static async Task CheckGroupsToDataBaseAsync()
    {
        foreach (KeyValuePair<GroupKeys, Group> group in Groups)
        {
            await CheckGroupToDataBaseAsync(group.Value);
        }
    }

    #endregion

    #region Private methods

    /// <summary>
    /// Validates that a specific group exists in the database with correct data
    /// </summary>
    /// <param name="group">Group data to validate against database</param>
    /// <exception cref="IncorrectDataOfGroupInDataBase">Thrown when group data doesn't match</exception>
    /// <exception cref="NonExistsGroupInDataBase">Thrown when group doesn't exist</exception>
    private static void CheckGroupToDataBase(Group group)
    {
        if (TGroup.Exists(new TGroupPrimaryKey(group.Key)))
        {
            TGroup tGroupFromDataBase = TGroup.SelectOne(new TGroupPrimaryKey(group.Key))!;
            var tGroup = ConvertGroupToTGroup(group);

            if (!tGroupFromDataBase.Name!.Equals(tGroup.Name) ||
                !tGroupFromDataBase.ShortName!.Equals(tGroup.ShortName) ||
                !tGroupFromDataBase.LeaderTIdentityUserId.Equals(tGroup.LeaderTIdentityUserId) ||
                !tGroupFromDataBase.IsSystem.Equals(tGroup.IsSystem) ||
                !tGroupFromDataBase.IsOfficial.Equals(tGroup.IsOfficial) ||
                !tGroupFromDataBase.IsPublic.Equals(tGroup.IsPublic) ||
                !tGroupFromDataBase.IsActive.Equals(tGroup.IsActive))
            {
                throw new IncorrectDataOfGroupInDataBase(group);
            }
        }
        else
        {
            throw new NonExistsGroupInDataBase(group);
        }
    }

    /// <summary>
    /// Asynchronously validates that a specific group exists in the database with correct data
    /// </summary>
    /// <param name="group">Group data to validate against database</param>
    /// <returns>A task representing the asynchronous validation operation</returns>
    /// <exception cref="IncorrectDataOfGroupInDataBase">Thrown when group data doesn't match</exception>
    /// <exception cref="NonExistsGroupInDataBase">Thrown when group doesn't exist</exception>
    private static async Task CheckGroupToDataBaseAsync(Group group)
    {
        if (await TGroup.ExistsAsync(new TGroupPrimaryKey(group.Key)))
        {
            TGroup tGroupFromDataBase = (await TGroup.SelectOneAsync(new TGroupPrimaryKey(group.Key)))!;
            var tGroup = ConvertGroupToTGroup(group);

            if (!tGroupFromDataBase.Name!.Equals(tGroup.Name) ||
                !tGroupFromDataBase.ShortName!.Equals(tGroup.ShortName) ||
                !tGroupFromDataBase.LeaderTIdentityUserId.Equals(tGroup.LeaderTIdentityUserId) ||
                !tGroupFromDataBase.IsSystem.Equals(tGroup.IsSystem) ||
                !tGroupFromDataBase.IsOfficial.Equals(tGroup.IsOfficial) ||
                !tGroupFromDataBase.IsPublic.Equals(tGroup.IsPublic) ||
                !tGroupFromDataBase.IsActive.Equals(tGroup.IsActive))
            {
                throw new IncorrectDataOfGroupInDataBase(group);
            }
        }
        else
        {
            throw new NonExistsGroupInDataBase(group);
        }
    }

    /// <summary>
    /// Inserts a group into the database with all required foreign key relationships
    /// Creates TMessageBoard and TGroupToUser relationships as required by the application
    /// </summary>
    /// <param name="group">Group data to insert</param>
    /// <exception cref="Exception">Thrown when database insertion fails</exception>
    private static void InsertGroupToDataBase(Group group)
    {
        TransactionHelper.BeginTransaction();
        try
        {
            // Create MessageBoard for the group (required foreign key)
            var messageBoard = new TMessageBoard()
            {
                CreatedBy = SeederClassName,
                Source = SystemAsSource
            };
            messageBoard.Insert(true);

            // Create the group with MessageBoard reference
            var tGroup = ConvertGroupToTGroup(group);
            tGroup.TMessageBoardKey = messageBoard.Key!.Value;
            tGroup.Insert(true);

            // Create GroupToUser relationship (leader must be member of group)
            var groupToUser = new TGroupToUser()
            {
                TGroupKey = tGroup.Key!.Value,
                TIdentityUserId = group.LeaderTIdentityUserId,
                TStamp = DateTime.UtcNow,
                DateCreated = DateTime.UtcNow,
                CreatedBy = SeederClassName,
                Source = SystemAsSource
            };
            groupToUser.Insert(true);

            TransactionHelper.CommitTransaction();
        }
        catch (Exception)
        {
            TransactionHelper.RollbackTransaction();
            throw;
        }
    }

    /// <summary>
    /// Asynchronously inserts a group into the database with all required foreign key relationships
    /// Creates TMessageBoard and TGroupToUser relationships as required by the application
    /// </summary>
    /// <param name="group">Group data to insert</param>
    /// <returns>A task representing the asynchronous insertion operation</returns>
    /// <exception cref="Exception">Thrown when database insertion fails</exception>
    private static async Task InsertGroupToDataBaseAsync(Group group)
    {
        TransactionHelper.BeginTransaction();
        try
        {
            // Create MessageBoard for the group (required foreign key)
            var messageBoard = new TMessageBoard()
            {
                CreatedBy = SeederClassName,
                Source = SystemAsSource
            };
            await messageBoard.InsertAsync(true);

            // Create the group with MessageBoard reference
            var tGroup = ConvertGroupToTGroup(group);
            tGroup.TMessageBoardKey = messageBoard.Key!.Value;
            await tGroup.InsertAsync(true);

            // Create GroupToUser relationship (leader must be member of group)
            var groupToUser = new TGroupToUser()
            {
                TGroupKey = tGroup.Key!.Value,
                TIdentityUserId = group.LeaderTIdentityUserId,
                TStamp = DateTime.UtcNow,
                DateCreated = DateTime.UtcNow,
                CreatedBy = SeederClassName,
                Source = SystemAsSource
            };
            await groupToUser.InsertAsync(true);

            TransactionHelper.CommitTransaction();
        }
        catch (Exception)
        {
            TransactionHelper.RollbackTransaction();
            throw;
        }
    }

    /// <summary>
    /// Updates an existing group in the database
    /// </summary>
    /// <param name="group">Group data to update</param>
    /// <exception cref="Exception">Thrown when database update fails</exception>
    private static void UpdateGroupInDataBase(Group group)
    {
        TransactionHelper.BeginTransaction();
        try
        {
            var tGroup = TGroup.SelectOne(new TGroupPrimaryKey(group.Key))!;
            var expectedGroup = ConvertGroupToTGroup(group);

            tGroup.Name = expectedGroup.Name;
            tGroup.ShortName = expectedGroup.ShortName;
            tGroup.LeaderTIdentityUserId = expectedGroup.LeaderTIdentityUserId;
            tGroup.IsSystem = expectedGroup.IsSystem;
            tGroup.IsOfficial = expectedGroup.IsOfficial;
            tGroup.IsPublic = expectedGroup.IsPublic;
            tGroup.IsActive = expectedGroup.IsActive;
            tGroup.LastUpdatedBy = SeederClassName;

            tGroup.Update();

            TransactionHelper.CommitTransaction();
        }
        catch (Exception)
        {
            TransactionHelper.RollbackTransaction();
            throw;
        }
    }

    /// <summary>
    /// Asynchronously updates an existing group in the database
    /// </summary>
    /// <param name="group">Group data to update</param>
    /// <returns>A task representing the asynchronous update operation</returns>
    /// <exception cref="Exception">Thrown when database update fails</exception>
    private static async Task UpdateGroupInDataBaseAsync(Group group)
    {
        TransactionHelper.BeginTransaction();
        try
        {
            var tGroup = (await TGroup.SelectOneAsync(new TGroupPrimaryKey(group.Key)))!;
            var expectedGroup = ConvertGroupToTGroup(group);

            tGroup.Name = expectedGroup.Name;
            tGroup.ShortName = expectedGroup.ShortName;
            tGroup.LeaderTIdentityUserId = expectedGroup.LeaderTIdentityUserId;
            tGroup.IsSystem = expectedGroup.IsSystem;
            tGroup.IsOfficial = expectedGroup.IsOfficial;
            tGroup.IsPublic = expectedGroup.IsPublic;
            tGroup.IsActive = expectedGroup.IsActive;
            tGroup.LastUpdatedBy = SeederClassName;

            await tGroup.UpdateAsync();

            TransactionHelper.CommitTransaction();
        }
        catch (Exception)
        {
            TransactionHelper.RollbackTransaction();
            throw;
        }
    }

    /// <summary>
    /// Converts a Group model to TGroup entity for database operations
    /// Note: TMessageBoardKey is set separately in Insert methods after MessageBoard creation
    /// System groups are configured as Public, Official, Active, and System (properties are hardcoded)
    /// </summary>
    /// <param name="group">Group model to convert</param>
    /// <returns>TGroup entity with populated data</returns>
    private static TGroup ConvertGroupToTGroup(Group group)
    {
        var tGroup = new TGroup()
        {
            Key = group.Key,
            Name = group.Name,
            ShortName = group.ShortName,
            LeaderTIdentityUserId = group.LeaderTIdentityUserId,
            IsSystem = group.IsSystem,    // Always true for System Groups
            IsOfficial = group.IsOfficial, // Always true for System Groups
            IsActive = group.IsActive,     // Always true for System Groups
            IsPublic = group.IsPublic,     // Always true for System Groups
            TournamentCredits = 0,
            IsSubscriptionActive = false,
            IsExtendedSubscriptionActive = false,
            IsSubscriptionExpireNotificationActive = false,
            DateCreated = DateTime.UtcNow,
            CreatedBy = SeederClassName,
            LastUpdatedBy = SeederClassName,
            Source = SystemAsSource
        };

        return tGroup;
    }

    #endregion

    #region Nested types

    /// <summary>
    /// Represents a group in the system
    /// </summary>
    internal class Group
    {
        /// <summary>
        /// Gets the group's display name
        /// </summary>
        public string Name { get; private set; }

        /// <summary>
        /// Gets the group's short name/abbreviation
        /// </summary>
        public string ShortName { get; private set; }

        /// <summary>
        /// Gets the group's unique identifier
        /// </summary>
        public Guid Key { get; private set; }

        /// <summary>
        /// Gets the ID of the user who leads this group
        /// </summary>
        public Guid LeaderTIdentityUserId { get; private set; }

        /// <summary>
        /// Gets whether this is a system group (always true for System Groups)
        /// </summary>
        public bool IsSystem => true;

        /// <summary>
        /// Gets whether this is an official group (always true for System Groups)
        /// </summary>
        public bool IsOfficial => true;

        /// <summary>
        /// Gets whether this group is public (always true for System Groups)
        /// </summary>
        public bool IsPublic => true;

        /// <summary>
        /// Gets whether this group is active (always true for System Groups)
        /// </summary>
        public bool IsActive => true;

        /// <summary>
        /// Initializes a new system group with all required information
        /// System groups are always Public, Official, Active, and System
        /// </summary>
        /// <param name="name">Display name for the group</param>
        /// <param name="shortName">Short name/abbreviation for the group</param>
        /// <param name="key">Unique identifier for the group</param>
        /// <param name="leaderTIdentityUserId">ID of the group leader</param>
        /// <exception cref="ArgumentException">Thrown when any parameter is invalid</exception>
        public Group(string name, string shortName, Guid key, Guid leaderTIdentityUserId)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Group name cannot be null or empty", nameof(name));
            if (string.IsNullOrWhiteSpace(shortName))
                throw new ArgumentException("Group short name cannot be null or empty", nameof(shortName));
            if (key == Guid.Empty)
                throw new ArgumentException("Group key cannot be empty", nameof(key));
            if (leaderTIdentityUserId == Guid.Empty)
                throw new ArgumentException("Leader user ID cannot be empty", nameof(leaderTIdentityUserId));

            Name = name;
            ShortName = shortName;
            Key = key;
            LeaderTIdentityUserId = leaderTIdentityUserId;
        }
    }

    /// <summary>
    /// Exception thrown when a group doesn't exist in the database
    /// </summary>
    internal class NonExistsGroupInDataBase : Exception
    {
        /// <summary>
        /// Gets the group that doesn't exist in the database
        /// </summary>
        internal Group Group;

        /// <summary>
        /// Initializes a new instance of the NonExistsGroupInDataBase exception
        /// </summary>
        /// <param name="group">The group that doesn't exist</param>
        internal NonExistsGroupInDataBase(Group group) :
            base($"Group {group.Key} '{group.Name}' does not exist in database")
        {
            Group = group;
        }
    }

    /// <summary>
    /// Exception thrown when a group exists but has incorrect data in the database
    /// </summary>
    internal class IncorrectDataOfGroupInDataBase : Exception
    {
        /// <summary>
        /// Gets the group with incorrect data in the database
        /// </summary>
        internal Group Group;

        /// <summary>
        /// Initializes a new instance of the IncorrectDataOfGroupInDataBase exception
        /// </summary>
        /// <param name="group">The group with incorrect data</param>
        internal IncorrectDataOfGroupInDataBase(Group group) :
            base($"Group {group.Key} '{group.Name}' exists in database but has incorrect data")
        {
            Group = group;
        }
    }

    #endregion
}