using Ignyte.MOTB.DataAccess.UserRoles;
using Ignyte.MOTB.DataAccess.SharedConstants;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Identity;

namespace Ignyte.MOTB.DataLayer.Scripts
{
    public class DatabaseTIdentityUsersController
    {
        #region Constants and Fields

        /// <summary>
        /// Master List of Default Users
        /// Note: Passwords are pre-hashed for security - never store plaintext passwords in code
        /// </summary>
        private static readonly Dictionary<UserKeys, User> Users = new Dictionary<UserKeys, User>
        {
            { UserKeys.DefaultAdmin, new User(
                "admin",
                "Admin",
                "User",
                "admin@motb.com",
                EntityConstants.DefaultUsers.DefaultAdmin,
                RoleKeys.Administrator,
                "AQAAAAIAA9CQAAAAEKFaG5RblD9zU2L5y0TRcyejfgVd4IG5T6TrBX4aXNGzaNxEsvsvGP8LBj0N+uARJg=="
            )}
        };

        private const string SeederClassName = "DatabaseTIdentityUsersController";
        private const string SystemAsSource = "System";

        #endregion

        #region Public methods

        /// <summary>
        /// Checks and writes users in database from the master list.
        /// If the database does not have the required row, it is inserted.
        /// If the data of the row obtained by the key do not match, the row is overwritten.
        /// Also creates user-role relationships in TIdentityUserRole table.
        /// </summary>
        /// <param name="logger">Logger instance for tracking operations</param>
        /// <exception cref="Exception">Thrown when database operations fail</exception>
        public static void ForcePushUsersToDataBase(ILogger logger)
        {
            logger.LogInformation("{Component} Starting force push of {UserCount} users to database",
                SeederClassName, Users.Count);

            foreach (KeyValuePair<UserKeys, User> user in Users)
            {
                try
                {
                    CheckUserToDataBase(user.Value);
                }
                catch (Exception ex)
                {
                    if (ex is NonExistsUserInDataBase)
                    {
                        var missingUserEx = ex as NonExistsUserInDataBase;
                        logger.LogWarning("{Component} User {UserId} {Username} {UserEmail} not found in database. Adding user with role {UserRole}",
                            SeederClassName, missingUserEx.User.Id, missingUserEx.User.Username, missingUserEx.User.Email, missingUserEx.User.RoleKey);

                        InsertUserToDataBase(user.Value);

                        logger.LogInformation("{Component} User {UserId} {Username} {UserEmail} successfully added to database with role {UserRole}",
                            SeederClassName, user.Value.Id, user.Value.Username, user.Value.Email, user.Value.RoleKey);
                    }
                    else if (ex is IncorrectDataOfUserInDataBase)
                    {
                        var incorrectUserEx = ex as IncorrectDataOfUserInDataBase;
                        logger.LogWarning("{Component} User {UserId} has invalid data in database. Expected: {ExpectedEmail}, Found: {ActualEmail}. Starting update process",
                            SeederClassName, incorrectUserEx.TIdentityUser.Id, user.Value.Email, incorrectUserEx.TIdentityUser.Email);

                        // Update user with correct data instead of deleting to avoid foreign key constraint issues
                        UpdateUserInDataBase(user.Value, incorrectUserEx.TIdentityUser);

                        logger.LogInformation("{Component} User {UserId} {Username} {UserEmail} successfully updated in database with role {UserRole}",
                            SeederClassName, user.Value.Id, user.Value.Username, user.Value.Email, user.Value.RoleKey);
                    }
                    else if (ex is IncorrectUserRoleAssignment)
                    {
                        var roleEx = ex as IncorrectUserRoleAssignment;
                        logger.LogWarning("{Component} User {UserId} {Username} {UserEmail} has incorrect role assignment. Expected role: {ExpectedRoleId}. Fixing role assignment",
                            SeederClassName, user.Value.Id, user.Value.Username, user.Value.Email, roleEx.ExpectedRoleId);

                        // Delete existing incorrect role assignments
                        DeleteUserRolesForUser(user.Value.Id);

                        // Add correct role assignment
                        InsertUserRoleToDataBase(user.Value.Id, DatabaseUserRolesController.GetRoleByKey(user.Value.RoleKey).Id);

                        logger.LogInformation("{Component} User {UserId} {Username} {UserEmail} role assignment corrected to {UserRole}",
                            SeederClassName, user.Value.Id, user.Value.Username, user.Value.Email, user.Value.RoleKey);
                    }
                    else
                    {
                        throw;
                    }
                }
            }
        }

        #endregion

        #region Internal methods

        /// <summary>
        /// Returns User by UserKey from the master list
        /// </summary>
        /// <param name="userKey">The user key to retrieve</param>
        /// <returns>User object containing user information</returns>
        /// <exception cref="KeyNotFoundException">Thrown when userKey is not found in the master list</exception>
        internal static User GetUserByKey(UserKeys userKey)
        {
            return Users[userKey];
        }

        /// <summary>
        /// Asynchronously checks and writes users in database from the master list.
        /// If the database does not have the required row, it is inserted.
        /// If the data of the row obtained by the key do not match, the row is overwritten.
        /// Also creates user-role relationships in TIdentityUserRole table.
        /// </summary>
        /// <param name="logger">Logger instance for tracking operations</param>
        /// <returns>A task representing the asynchronous operation</returns>
        /// <exception cref="Exception">Thrown when database operations fail</exception>
        internal static async Task ForcePushUsersToDataBaseAsync(ILogger logger)
        {
            logger.LogInformation("{Component} Starting async force push of {UserCount} users to database",
                SeederClassName, Users.Count);

            foreach (KeyValuePair<UserKeys, User> user in Users)
            {
                try
                {
                    await CheckUserToDataBaseAsync(user.Value);
                }
                catch (Exception ex)
                {
                    if (ex is NonExistsUserInDataBase)
                    {
                        var missingUserEx = ex as NonExistsUserInDataBase;
                        logger.LogWarning("{Component} User {UserId} {Username} {UserEmail} not found in database. Adding user with role {UserRole}",
                            SeederClassName, missingUserEx.User.Id, missingUserEx.User.Username, missingUserEx.User.Email, missingUserEx.User.RoleKey);

                        await InsertUserToDataBaseAsync(user.Value);

                        logger.LogInformation("{Component} User {UserId} {Username} {UserEmail} successfully added to database with role {UserRole}",
                            SeederClassName, user.Value.Id, user.Value.Username, user.Value.Email, user.Value.RoleKey);
                    }
                    else if (ex is IncorrectDataOfUserInDataBase)
                    {
                        var incorrectUserEx = ex as IncorrectDataOfUserInDataBase;
                        logger.LogWarning("{Component} User {UserId} has invalid data in database. Expected: {ExpectedEmail}, Found: {ActualEmail}. Starting update process",
                            SeederClassName, incorrectUserEx.TIdentityUser.Id, user.Value.Email, incorrectUserEx.TIdentityUser.Email);

                        // Update user with correct data instead of deleting to avoid foreign key constraint issues
                        await UpdateUserInDataBaseAsync(user.Value, incorrectUserEx.TIdentityUser);

                        logger.LogInformation("{Component} User {UserId} {Username} {UserEmail} successfully updated in database with role {UserRole}",
                            SeederClassName, user.Value.Id, user.Value.Username, user.Value.Email, user.Value.RoleKey);
                    }
                    else if (ex is IncorrectUserRoleAssignment)
                    {
                        var roleEx = ex as IncorrectUserRoleAssignment;
                        logger.LogWarning("{Component} User {UserId} {Username} {UserEmail} has incorrect role assignment. Expected role: {ExpectedRoleId}. Fixing role assignment",
                            SeederClassName, user.Value.Id, user.Value.Username, user.Value.Email, roleEx.ExpectedRoleId);

                        // Delete existing incorrect role assignments
                        await DeleteUserRolesForUserAsync(user.Value.Id);

                        // Add correct role assignment
                        await InsertUserRoleToDataBaseAsync(user.Value.Id, DatabaseUserRolesController.GetRoleByKey(user.Value.RoleKey).Id);

                        logger.LogInformation("{Component} User {UserId} {Username} {UserEmail} role assignment corrected to {UserRole}",
                            SeederClassName, user.Value.Id, user.Value.Username, user.Value.Email, user.Value.RoleKey);
                    }
                    else
                    {
                        throw;
                    }
                }
            }
        }

        /// <summary>
        /// Adds all users to the database based on the master list.
        /// Creates both user records and their role assignments.
        /// </summary>
        /// <exception cref="Exception">Thrown when database insertion fails</exception>
        internal static void InsertUsersToDataBase()
        {
            foreach (KeyValuePair<UserKeys, User> user in Users)
            {
                InsertUserToDataBase(user.Value);
            }
        }

        /// <summary>
        /// Asynchronously adds all users to the database based on the master list.
        /// Creates both user records and their role assignments.
        /// </summary>
        /// <returns>A task representing the asynchronous operation</returns>
        /// <exception cref="Exception">Thrown when database insertion fails</exception>
        internal static async Task InsertUsersToDataBaseAsync()
        {
            foreach (KeyValuePair<UserKeys, User> user in Users)
            {
                await InsertUserToDataBaseAsync(user.Value);
            }
        }

        /// <summary>
        /// Validates that all users from the master list exist in the database with correct data.
        /// Also verifies that each user has the correct role assignment.
        /// </summary>
        /// <exception cref="IncorrectDataOfUserInDataBase">Thrown when user data doesn't match expected values</exception>
        /// <exception cref="NonExistsUserInDataBase">Thrown when user doesn't exist in database</exception>
        /// <exception cref="IncorrectUserRoleAssignment">Thrown when user doesn't have the expected role</exception>
        internal static void CheckUsersToDataBase()
        {
            foreach (KeyValuePair<UserKeys, User> user in Users)
            {
                CheckUserToDataBase(user.Value);
            }
        }

        /// <summary>
        /// Asynchronously validates that all users from the master list exist in the database with correct data.
        /// Also verifies that each user has the correct role assignment.
        /// </summary>
        /// <returns>A task representing the asynchronous validation operation</returns>
        /// <exception cref="IncorrectDataOfUserInDataBase">Thrown when user data doesn't match expected values</exception>
        /// <exception cref="NonExistsUserInDataBase">Thrown when user doesn't exist in database</exception>
        /// <exception cref="IncorrectUserRoleAssignment">Thrown when user doesn't have the expected role</exception>
        internal static async Task CheckUsersToDataBaseAsync()
        {
            foreach (KeyValuePair<UserKeys, User> user in Users)
            {
                await CheckUserToDataBaseAsync(user.Value);
            }
        }

        #endregion

        #region Private methods

        /// <summary>
        /// Creates a new TIdentityUser entity from User data with pre-hashed password
        /// </summary>
        /// <param name="user">User data to convert</param>
        /// <returns>Configured TIdentityUser entity ready for database insertion</returns>
        private static TIdentityUser GetNewTIdentityUser(User user)
        {
            var tIdentityUser = new TIdentityUser()
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                EmailConfirmed = true,
                TermsAccepted = true,
                FirstName = user.FirstName,
                LastName = user.LastName,
                SecurityStamp = Guid.NewGuid().ToString(),
                PhoneNumberConfirmed = false,
                TwoFactorEnabled = false,
                LockoutEnabled = false,
                AccessFailedCount = 0,
                FakeUser = false,
                DateJoined = DateTime.Now,
                DateCreated = DateTime.Now
            };

            // Use the pre-hashed password
            tIdentityUser.PasswordHash = user.PasswordHash;

            return tIdentityUser;
        }

        /// <summary>
        /// Inserts a user and their role assignment into the database
        /// </summary>
        /// <param name="user">User data to insert</param>
        /// <exception cref="Exception">Thrown when database insertion fails</exception>
        private static void InsertUserToDataBase(User user)
        {
            TIdentityUser tIdentityUser = GetNewTIdentityUser(user);
            tIdentityUser.Insert();

            // Create user-role relationship
            InsertUserRoleToDataBase(user.Id, DatabaseUserRolesController.GetRoleByKey(user.RoleKey).Id);
        }

        /// <summary>
        /// Asynchronously inserts a user and their role assignment into the database
        /// </summary>
        /// <param name="user">User data to insert</param>
        /// <returns>A task representing the asynchronous operation</returns>
        /// <exception cref="Exception">Thrown when database insertion fails</exception>
        private static async Task InsertUserToDataBaseAsync(User user)
        {
            TIdentityUser tIdentityUser = GetNewTIdentityUser(user);
            await tIdentityUser.InsertAsync();

            // Create user-role relationship
            await InsertUserRoleToDataBaseAsync(user.Id, DatabaseUserRolesController.GetRoleByKey(user.RoleKey).Id);
        }

        /// <summary>
        /// Updates an existing user in the database with correct data to avoid foreign key constraint issues
        /// </summary>
        /// <param name="user">Expected user data</param>
        /// <param name="existingUser">Existing user in database</param>
        /// <exception cref="Exception">Thrown when database update fails</exception>
        private static void UpdateUserInDataBase(User user, TIdentityUser existingUser)
        {
            // Update user properties with correct values
            existingUser.Username = user.Username;
            existingUser.Email = user.Email;
            existingUser.FirstName = user.FirstName;
            existingUser.LastName = user.LastName;
            existingUser.PasswordHash = user.PasswordHash;
            existingUser.EmailConfirmed = true;
            existingUser.TermsAccepted = true;
            existingUser.SecurityStamp = Guid.NewGuid().ToString();

            existingUser.Update();

            // Fix role assignments if needed
            var expectedRoleId = DatabaseUserRolesController.GetRoleByKey(user.RoleKey).Id;

            // Delete existing incorrect role assignments
            if (existingUser.Id.HasValue)
                DeleteUserRolesForUser(existingUser.Id.Value);

            // Create correct role assignment
            InsertUserRoleToDataBase(user.Id, expectedRoleId);
        }

        /// <summary>
        /// Asynchronously updates an existing user in the database with correct data to avoid foreign key constraint issues
        /// </summary>
        /// <param name="user">Expected user data</param>
        /// <param name="existingUser">Existing user in database</param>
        /// <returns>A task representing the asynchronous operation</returns>
        /// <exception cref="Exception">Thrown when database update fails</exception>
        private static async Task UpdateUserInDataBaseAsync(User user, TIdentityUser existingUser)
        {
            // Update user properties with correct values
            existingUser.Username = user.Username;
            existingUser.Email = user.Email;
            existingUser.FirstName = user.FirstName;
            existingUser.LastName = user.LastName;
            existingUser.PasswordHash = user.PasswordHash;
            existingUser.EmailConfirmed = true;
            existingUser.TermsAccepted = true;
            existingUser.SecurityStamp = Guid.NewGuid().ToString();

            await existingUser.UpdateAsync();

            // Fix role assignments if needed
            var expectedRoleId = DatabaseUserRolesController.GetRoleByKey(user.RoleKey).Id;

            // Delete existing incorrect role assignments
            if (existingUser.Id.HasValue)
                await DeleteUserRolesForUserAsync(existingUser.Id.Value);

            // Create correct role assignment
            await InsertUserRoleToDataBaseAsync(user.Id, expectedRoleId);
        }

        /// <summary>
        /// Creates a user-role relationship in the TIdentityUserRole table
        /// </summary>
        /// <param name="userId">The user's unique identifier</param>
        /// <param name="roleId">The role's unique identifier</param>
        /// <exception cref="Exception">Thrown when database insertion fails</exception>
        private static void InsertUserRoleToDataBase(Guid userId, Guid roleId)
        {
            var tIdentityUserRole = new TIdentityUserRole()
            {
                UserId = userId,
                RoleId = roleId,
                DateCreated = DateTime.Now
            };

            tIdentityUserRole.Insert();
        }

        /// <summary>
        /// Asynchronously creates a user-role relationship in the TIdentityUserRole table
        /// </summary>
        /// <param name="userId">The user's unique identifier</param>
        /// <param name="roleId">The role's unique identifier</param>
        /// <returns>A task representing the asynchronous operation</returns>
        /// <exception cref="Exception">Thrown when database insertion fails</exception>
        private static async Task InsertUserRoleToDataBaseAsync(Guid userId, Guid roleId)
        {
            var tIdentityUserRole = new TIdentityUserRole()
            {
                UserId = userId,
                RoleId = roleId,
                DateCreated = DateTime.Now
            };

            await tIdentityUserRole.InsertAsync();
        }

        /// <summary>
        /// Deletes all role assignments for a specific user
        /// </summary>
        /// <param name="userId">The user's unique identifier</param>
        /// <exception cref="Exception">Thrown when database deletion fails</exception>
        private static void DeleteUserRolesForUser(Guid userId)
        {
            var userRoles = TIdentityUserRole.SelectByField(TIdentityUserRoleFields.UserId, userId);
            if (userRoles != null)
            {
                foreach (TIdentityUserRole userRole in userRoles)
                {
                    if (userRole?.Id != null)
                    {
                        TIdentityUserRole.Delete(new TIdentityUserRolePrimaryKey(userRole.Id));
                    }
                }
            }
        }

        /// <summary>
        /// Asynchronously deletes all role assignments for a specific user
        /// </summary>
        /// <param name="userId">The user's unique identifier</param>
        /// <returns>A task representing the asynchronous operation</returns>
        /// <exception cref="Exception">Thrown when database deletion fails</exception>
        private static async Task DeleteUserRolesForUserAsync(Guid userId)
        {
            var userRoles = await TIdentityUserRole.SelectByFieldAsync(TIdentityUserRoleFields.UserId, userId);
            if (userRoles != null)
            {
                foreach (TIdentityUserRole userRole in userRoles)
                {
                    if (userRole?.Id != null)
                    {
                        await TIdentityUserRole.DeleteAsync(new TIdentityUserRolePrimaryKey(userRole.Id));
                    }
                }
            }
        }

        /// <summary>
        /// Validates that a user exists in database with correct data and role assignment
        /// </summary>
        /// <param name="user">User data to validate against database</param>
        /// <exception cref="IncorrectDataOfUserInDataBase">Thrown when user data doesn't match</exception>
        /// <exception cref="NonExistsUserInDataBase">Thrown when user doesn't exist</exception>
        /// <exception cref="IncorrectUserRoleAssignment">Thrown when user role is incorrect</exception>
        private static void CheckUserToDataBase(User user)
        {
            if (TIdentityUser.Exists(new TIdentityUserPrimaryKey(user.Id)))
            {
                TIdentityUser? tIdentityUser = TIdentityUser.SelectOne(new TIdentityUserPrimaryKey(user.Id));

                if (tIdentityUser != null &&
                    (tIdentityUser.Email != user.Email ||
                     tIdentityUser.Username != user.Username ||
                     tIdentityUser.FirstName != user.FirstName ||
                     tIdentityUser.LastName != user.LastName))
                {
                    throw new IncorrectDataOfUserInDataBase(tIdentityUser, user.Email);
                }

                // Check if user has correct role assignment
                CheckUserRoleAssignment(user.Id, DatabaseUserRolesController.GetRoleByKey(user.RoleKey).Id);
            }
            else
            {
                throw new NonExistsUserInDataBase(user);
            }
        }

        /// <summary>
        /// Asynchronously validates that a user exists in database with correct data and role assignment
        /// </summary>
        /// <param name="user">User data to validate against database</param>
        /// <returns>A task representing the asynchronous validation operation</returns>
        /// <exception cref="IncorrectDataOfUserInDataBase">Thrown when user data doesn't match</exception>
        /// <exception cref="NonExistsUserInDataBase">Thrown when user doesn't exist</exception>
        /// <exception cref="IncorrectUserRoleAssignment">Thrown when user role is incorrect</exception>
        private static async Task CheckUserToDataBaseAsync(User user)
        {
            if (await TIdentityUser.ExistsAsync(new TIdentityUserPrimaryKey(user.Id)))
            {
                TIdentityUser? tIdentityUser = await TIdentityUser.SelectOneAsync(new TIdentityUserPrimaryKey(user.Id));

                if (tIdentityUser != null &&
                    (tIdentityUser.Email != user.Email ||
                     tIdentityUser.Username != user.Username ||
                     tIdentityUser.FirstName != user.FirstName ||
                     tIdentityUser.LastName != user.LastName))
                {
                    throw new IncorrectDataOfUserInDataBase(tIdentityUser, user.Email);
                }

                // Check if user has correct role assignment
                await CheckUserRoleAssignmentAsync(user.Id, DatabaseUserRolesController.GetRoleByKey(user.RoleKey).Id);
            }
            else
            {
                throw new NonExistsUserInDataBase(user);
            }
        }

        /// <summary>
        /// Validates that a user has the expected role assignment
        /// </summary>
        /// <param name="userId">The user's unique identifier</param>
        /// <param name="expectedRoleId">The expected role identifier</param>
        /// <exception cref="IncorrectUserRoleAssignment">Thrown when user doesn't have expected role</exception>
        private static void CheckUserRoleAssignment(Guid userId, Guid expectedRoleId)
        {
            var userRoles = TIdentityUserRole.SelectByField(TIdentityUserRoleFields.UserId, userId);
            bool hasCorrectRole = userRoles?.Any(ur => ur?.RoleId == expectedRoleId) ?? false;

            if (!hasCorrectRole)
            {
                throw new IncorrectUserRoleAssignment(userId, expectedRoleId);
            }
        }

        /// <summary>
        /// Asynchronously validates that a user has the expected role assignment
        /// </summary>
        /// <param name="userId">The user's unique identifier</param>
        /// <param name="expectedRoleId">The expected role identifier</param>
        /// <returns>A task representing the asynchronous validation operation</returns>
        /// <exception cref="IncorrectUserRoleAssignment">Thrown when user doesn't have expected role</exception>
        private static async Task CheckUserRoleAssignmentAsync(Guid userId, Guid expectedRoleId)
        {
            var userRoles = await TIdentityUserRole.SelectByFieldAsync(TIdentityUserRoleFields.UserId, userId);
            bool hasCorrectRole = userRoles?.Any(ur => ur?.RoleId == expectedRoleId) ?? false;

            if (!hasCorrectRole)
            {
                throw new IncorrectUserRoleAssignment(userId, expectedRoleId);
            }
        }

        #endregion

        #region Nested types

        /// <summary>
        /// Represents a user with basic information and role assignment
        /// </summary>
        internal struct User
        {
            /// <summary>
            /// Gets the username for login purposes
            /// </summary>
            public string Username { get; private set; }

            /// <summary>
            /// Gets the user's first name
            /// </summary>
            public string FirstName { get; private set; }

            /// <summary>
            /// Gets the user's last name
            /// </summary>
            public string LastName { get; private set; }

            /// <summary>
            /// Gets the user's email address
            /// </summary>
            public string Email { get; private set; }

            /// <summary>
            /// Gets the user's unique identifier
            /// </summary>
            public Guid Id { get; private set; }

            /// <summary>
            /// Gets the user's assigned role key
            /// </summary>
            public RoleKeys RoleKey { get; private set; }

            /// <summary>
            /// Gets the pre-hashed password for security
            /// </summary>
            public string PasswordHash { get; private set; }

            /// <summary>
            /// Initializes a new user with all required information
            /// </summary>
            /// <param name="username">Username for login</param>
            /// <param name="firstName">User's first name</param>
            /// <param name="lastName">User's last name</param>
            /// <param name="email">User's email address</param>
            /// <param name="id">Unique user identifier</param>
            /// <param name="roleKey">User's role assignment</param>
            /// <param name="passwordHash">Pre-hashed password</param>
            public User(string username, string firstName, string lastName, string email, Guid id, RoleKeys roleKey, string passwordHash)
            {
                Username = username;
                FirstName = firstName;
                LastName = lastName;
                Email = email;
                Id = id;
                RoleKey = roleKey;
                PasswordHash = passwordHash;
            }
        }

        /// <summary>
        /// Enumeration of available default users in the system
        /// </summary>
        internal enum UserKeys
        {
            /// <summary>
            /// Default administrator user with full system access
            /// </summary>
            DefaultAdmin,

            /// <summary>
            /// Default customer user with limited access
            /// </summary>
            DefaultCustomer
        }

        /// <summary>
        /// Exception thrown when a user is expected to exist in the database but is not found
        /// </summary>
        internal class NonExistsUserInDataBase : Exception
        {
            /// <summary>
            /// Gets the user that was not found in the database
            /// </summary>
            internal User User;

            /// <summary>
            /// Initializes a new instance of the NonExistsUserInDataBase exception
            /// </summary>
            /// <param name="user">The user that was not found</param>
            internal NonExistsUserInDataBase(User user) :
                base($"User not found in database at index {user.Id}")
            {
                User = user;
            }
        }

        /// <summary>
        /// Exception thrown when user data in the database doesn't match expected values
        /// </summary>
        internal class IncorrectDataOfUserInDataBase : Exception
        {
            /// <summary>
            /// Gets the user entity that contains incorrect data
            /// </summary>
            internal TIdentityUser TIdentityUser;

            /// <summary>
            /// Initializes a new instance of the IncorrectDataOfUserInDataBase exception
            /// </summary>
            /// <param name="tIdentityUser">The user entity with incorrect data</param>
            /// <param name="expectedEmail">The email that was expected</param>
            internal IncorrectDataOfUserInDataBase(TIdentityUser tIdentityUser, string expectedEmail) :
                base($"Invalid user data (\"{tIdentityUser.Email}\") in database at index {tIdentityUser.Id}. Expected email \"{expectedEmail}\"")
            {
                TIdentityUser = tIdentityUser;
            }
        }

        /// <summary>
        /// Exception thrown when a user doesn't have the expected role assignment
        /// </summary>
        internal class IncorrectUserRoleAssignment : Exception
        {
            /// <summary>
            /// Gets the user identifier that has incorrect role assignment
            /// </summary>
            internal Guid UserId;

            /// <summary>
            /// Gets the role identifier that was expected
            /// </summary>
            internal Guid ExpectedRoleId;

            /// <summary>
            /// Initializes a new instance of the IncorrectUserRoleAssignment exception
            /// </summary>
            /// <param name="userId">The user identifier with incorrect role</param>
            /// <param name="expectedRoleId">The role identifier that was expected</param>
            internal IncorrectUserRoleAssignment(Guid userId, Guid expectedRoleId) :
                base($"User {userId} does not have the expected role {expectedRoleId}")
            {
                UserId = userId;
                ExpectedRoleId = expectedRoleId;
            }
        }

        #endregion
    }
}