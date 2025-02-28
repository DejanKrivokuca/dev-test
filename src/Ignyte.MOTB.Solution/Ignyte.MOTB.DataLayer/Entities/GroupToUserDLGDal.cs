using Ignyte.MOTB.DataAccess;
using System.Data.Odbc;
using Microsoft.AspNetCore.Components.QuickGrid;
using Microsoft.IdentityModel.Tokens;
using System.Xml.Linq;
using static Azure.Core.HttpHeader;
using System.Security.Cryptography.X509Certificates;
using System;
using System.Diagnostics;
using Ignyte.MOTB.DataAccess.Groups.Models;
using Ignyte.MOTB.DataAccess.Groups.Query;
using Ignyte.MOTB.DataAccess.Groups;
using Microsoft.Extensions.Logging;
using static System.Runtime.InteropServices.JavaScript.JSType;
using Ignyte.MOTB.DataAccess.Tournaments;
using System.Diagnostics.Metrics;
using Ignyte.MOTB.DataAccess.GroupToUsers;
using Newtonsoft.Json;

namespace Ignyte.MOTB.DataLayer.Entities
{
    public class GroupToUserDLGDal : IGroupToUserDal
    {

        private ILogger<GroupToUserDLGDal> _logger;

        public GroupToUserDLGDal(ILogger<GroupToUserDLGDal> logger)
        {
            _logger = logger;
        }

        public List<GroupToUserDTO> Fetch()
        {
            throw new NotImplementedException();
        }

        public List<GroupToUserDTO> Fetch(string nameFilter)
        {
            throw new NotImplementedException();
        }

        public Task<List<GroupToUserDTO>> FetchAsync(string nameFilter)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public List<GroupToUserDTO> FetchByUserId(Guid userId)
        {
            var dbGroupsToUser = TGroupToUser.SelectAll();
            var groupUsers = dbGroupsToUser.Where(x => x.TIdentityUserId == userId).Select(a => new GroupToUserDTO()
            {
                Key = a.Key,
                TGroupKey = a.TGroupKey,
                TIdentityUserId = a.TIdentityUserId
            });

            return groupUsers.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="groupToUser"></param>
        /// <returns></returns>
        public async Task<GroupToUserDTO> InsertAsync(GroupToUserDTO groupToUser)
        {
            TransactionHelper.BeginTransaction();

            try
            {
                var dbIdentityUser =
                    await TIdentityUser.SelectOneAsync(new TIdentityUserPrimaryKey(groupToUser.TIdentityUserId));

                if (dbIdentityUser != null)
                {
                    var dbGroupUserInvitations =
                        await TGroupUserInvite.SelectAllAsync(builder => builder.Where(TGroupUserInviteFields.Email, Operator.Equal,
                            dbIdentityUser.Email));

                    if (dbGroupUserInvitations.Any())
                    {
                        var dateAccepted = DateTime.Now;
                        foreach (var dbGroupUserInvitation in dbGroupUserInvitations)
                        {
                            dbGroupUserInvitation.DateAccepted = dateAccepted;
                            dbGroupUserInvitation.IsAccepted = true;
                            dbGroupUserInvitation.TStamp = dateAccepted;
                            dbGroupUserInvitation.LastUpdatedBy = dbIdentityUser.Username;
                            await dbGroupUserInvitation.UpdateAsync();
                        }
                    }
                }

                var dbGroupToUser = new TGroupToUser()
                {
                    TGroupKey = groupToUser.TGroupKey,
                    TIdentityUserId = groupToUser.TIdentityUserId,
                    CreatedBy = groupToUser.CreatedBy,
                    Source = AppDomain.CurrentDomain.FriendlyName
                };


                await dbGroupToUser.InsertAsync(true);
                groupToUser.Key = dbGroupToUser.Key;

                TransactionHelper.CommitTransaction();
            }
            catch (Exception ex)
            {
                TransactionHelper.RollbackTransaction();
                _logger.LogError("Insert Async failed for {GroupToUserDTO} with: {ExceptionObject}", JsonConvert.SerializeObject(groupToUser), ex);
                throw ex;
            }

            return await Task.FromResult(groupToUser);
        }
    }
}
