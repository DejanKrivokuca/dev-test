using Ignyte.MOTB.DataAccess.SharedConstants;
using Ignyte.MOTB.DataAccess.UserRoles;
using Microsoft.Extensions.Logging;

namespace Ignyte.MOTB.DataLayer.Scripts
{
    public class DatabaseUserRolesController
    {
        /// <summary>
        /// Master List of Roles
        /// </summary>
        public static readonly Dictionary<RoleKeys, Role> Roles = new Dictionary<RoleKeys, Role>
        {
            { RoleKeys.Customer, new Role("Customer", EntityConstants.DefaultUserRoles.DefaultCustomerRole) },
            { RoleKeys.Administrator, new Role("Administrator", EntityConstants.DefaultUserRoles.DefaultAdminRole) }
        };

        static string logName = "DatabaseUserRolesController:";

        #region Public methods

        /// <summary>
        /// Returns Role by RoleKey
        /// </summary>
        /// <param name="roleKey"></param>
        /// <returns></returns>
        public static Role GetRoleByKey(RoleKeys roleKey)
        {
            return Roles[roleKey];
        }

        /// <summary>
        /// Checks and write user roles in database from the master list . 
        /// If the database does not have the required row, it is insert. 
        /// If the data of the row obtained by the key do not match, the row is overwritten.
        /// </summary>
        public static void ForcePushRolesToDataBase(ILogger logger)
        {
            foreach (KeyValuePair<RoleKeys, Role> role in Roles)
            { 
                try
                {
                    CheckRoleToDataBase(role.Value);
                }
                catch (Exception ex)
                {
                    if (ex is NonExistsRoleInDataBase)
                    {
                        logger.LogWarning($"{logName} Row {(ex as NonExistsRoleInDataBase).Role.Id} not found in database. Process to add row started");

                        InsertRoleToDataBase(role.Value);

                        logger.LogInformation($"{logName} Row {role.Value.Id} add to database");
                    }
                    else if (ex is IncorrectNameOfRoleInDataBase)
                    {
                        logger.LogWarning($"{logName} In database row by key {(ex as IncorrectNameOfRoleInDataBase).TIdentityRole.Id} рas an invalid name. Rewriting process started.");

                        // Delete row with incorrect name
                        TIdentityRole tIdentityRole = (ex as IncorrectNameOfRoleInDataBase).TIdentityRole;
                        TIdentityRole.Delete(new TIdentityRolePrimaryKey(tIdentityRole.Id));

                        logger.LogInformation($"{logName} Row {role.Value.Id} with incorrect name removed");

                        InsertRoleToDataBase(role.Value);

                        logger.LogInformation($"{logName} Row {role.Value.Id} add to database");
                    }
                    else
                    {
                        throw;
                    }
                }
            }
        }

        /// <summary>
        /// Async checks and write user roles in database from the master list . 
        /// If the database does not have the required row, it is insert. 
        /// If the data of the row obtained by the key do not match, the row is overwritten.
        /// </summary>
        public static async Task ForcePushRolesToDataBaseAsync(ILogger logger)
        {
            foreach (KeyValuePair<RoleKeys, Role> role in Roles)
            {
                try
                {
                    await CheckRoleToDataBaseAsync(role.Value);
                }
                catch (Exception ex)
                {
                    if (ex is NonExistsRoleInDataBase)
                    {
                        logger.LogWarning($"{logName} Row {(ex as NonExistsRoleInDataBase).Role.Id} not found in database. Process to add row started");

                        await InsertRoleToDataBaseAsync(role.Value);

                        logger.LogInformation($"{logName} Row {role.Value.Id} add to database");
                    }
                    else if (ex is IncorrectNameOfRoleInDataBase)
                    {
                        logger.LogWarning($"{logName} In database row by key {(ex as IncorrectNameOfRoleInDataBase).TIdentityRole.Id} рas an invalid name. Rewriting process started.");

                        // Delete row with incorrect name
                        TIdentityRole tIdentityRole = (ex as IncorrectNameOfRoleInDataBase).TIdentityRole;
                        TIdentityRole.Delete(new TIdentityRolePrimaryKey(tIdentityRole.Id));

                        logger.LogInformation($"{logName} Row {role.Value.Id} with incorrect name removed");

                        await InsertRoleToDataBaseAsync(role.Value);

                        logger.LogInformation($"{logName} Row {role.Value.Id} add to database");
                    }
                    else
                    {
                        throw;
                    }
                }
            }
        }

        /// <summary>
        /// Adds user roles to the database based on the master list.
        /// </summary>
        public static void InsertRolesToDataBase()
        {
            foreach (KeyValuePair<RoleKeys, Role> role in Roles)
            {
                InsertRoleToDataBase(role.Value);
            }
        }

        /// <summary>
        /// Async adds user roles to the database based on the master list.
        /// </summary>
        public static async Task InsertRolesToDataBaseAsync()
        {
            foreach (KeyValuePair<RoleKeys, Role> role in Roles)
            {
                await InsertRoleToDataBaseAsync(role.Value);
            }
        }

        /// <summary>
        /// Checking for user roles in the database according to the master list. If the check fails, an exception is thrown.
        /// </summary>
        /// <exception cref="IncorrectNameOfRoleInDataBase"></exception>
        /// <exception cref="NonExistsRoleInDataBase"></exception>
        public static void CheckRolesToDataBase()
        {
            foreach (KeyValuePair<RoleKeys, Role> role in Roles)
            {
                CheckRoleToDataBase(role.Value);
            }
        }

        /// <summary>
        /// Async checking for user roles in the database according to the master list. If the check fails, an exception is thrown
        /// </summary>
        /// <returns></returns>
        /// <exception cref="IncorrectNameOfRoleInDataBase"></exception>
        /// <exception cref="NonExistsRoleInDataBase"></exception>
        public static async Task CheckRolesToDataBaseAsync()
        {
            foreach (KeyValuePair<RoleKeys, Role> role in Roles)
            {
                await CheckRoleToDataBaseAsync(role.Value);
            }
        }

        #endregion

        #region Private methods

        static TIdentityRole GetNewTIdentityRole(Role role)
        {
            return new TIdentityRole()
            {
                Id = role.Id,
                Name = role.Name,
                DateCreated = DateTime.Now
            };
        }

        static void InsertRoleToDataBase(Role role)
        {
            TIdentityRole tIdentityRole = GetNewTIdentityRole(role);

            tIdentityRole.Insert();
        }        
        
        static async Task InsertRoleToDataBaseAsync(Role role)
        {
            TIdentityRole tIdentityRole = GetNewTIdentityRole(role);

            await tIdentityRole.InsertAsync();
        }

        static void CheckRoleToDataBase(Role role)
        {
            if (TIdentityRole.Exists(new TIdentityRolePrimaryKey(role.Id)))
            {
                TIdentityRole tIdentityRole = TIdentityRole.SelectOne(new TIdentityRolePrimaryKey(role.Id));

                if (tIdentityRole.Name != role.Name)
                {
                    throw new IncorrectNameOfRoleInDataBase(tIdentityRole, role.Name);
                }
            }
            else
            {
                throw new NonExistsRoleInDataBase(role);
            }
        }

        static async Task CheckRoleToDataBaseAsync(Role role)
        {
            if (await TIdentityRole.ExistsAsync(new TIdentityRolePrimaryKey(role.Id)))
            {
                TIdentityRole tIdentityRole = await TIdentityRole.SelectOneAsync(new TIdentityRolePrimaryKey(role.Id));

                if (tIdentityRole.Name != role.Name)
                {
                    throw new IncorrectNameOfRoleInDataBase(tIdentityRole, role.Name);
                }
            }
            else
            {
                throw new NonExistsRoleInDataBase(role);
            }
        }

        #endregion


        #region Sub objects

        public struct Role
        {
            public string Name { get; private set; }
            public Guid Id { get; private set; }

            public Role(string name, Guid id)
            {
                Name = name;
                Id = id;
            }
        }

        public class NonExistsRoleInDataBase : Exception
        {
            public Role Role;

            public NonExistsRoleInDataBase(Role role) : 
                base($"Role not found in database at index {role.Id}") 
            {
                Role = role;
            }
        }

        public class IncorrectNameOfRoleInDataBase : Exception
        {
            public TIdentityRole TIdentityRole;

            public IncorrectNameOfRoleInDataBase(TIdentityRole tIdentityRole, string expectedName) : 
                base($"Invalid role name (\"{tIdentityRole.Name}\") in database at index {tIdentityRole.Id}. Expected name \"{expectedName}\"") 
            { 
                TIdentityRole = tIdentityRole;
            }
        }

        #endregion
    }


}
