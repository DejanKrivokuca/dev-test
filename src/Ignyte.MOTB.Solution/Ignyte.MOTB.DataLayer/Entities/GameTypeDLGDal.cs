using Ignyte.MOTB.DataAccess;
using System.Data.Odbc;
using Microsoft.AspNetCore.Components.QuickGrid;
using Microsoft.IdentityModel.Tokens;
using System.Xml.Linq;
using static Azure.Core.HttpHeader;
using System.Security.Cryptography.X509Certificates;
using System;
using System.Diagnostics;
using Ignyte.MOTB.DataAccess.Games;
using Microsoft.Extensions.Logging;
using static System.Runtime.InteropServices.JavaScript.JSType;
using Ignyte.MOTB.DataAccess.Games;

namespace Ignyte.MOTB.DataLayer.Entities
{
    public class GameTypeDLGDal : IGameTypeDal
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task<List<GameTypeDTO>> FetchAsync()
        {

            var dbGameTypes = await TGameType.SelectAllAsync();
            var result = from r in dbGameTypes
                select new GameTypeDTO()
                {
                    Key = r.Key,
                    Name = r.Name,
                };
            return result.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public List<GameTypeDTO> Fetch()
        {
            var dbGameTypes = TGameType.SelectAll();
            var result = from r in dbGameTypes
                select new GameTypeDTO()
                {
                    Key = r.Key,
                    Name = r.Name,
                };
            return result.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="nameFilter"></param>
        /// <returns></returns>
        public async Task<List<GameTypeDTO>> FetchAsync(string nameFilter)
        {
            var dbGameTypes = await TGameType.SelectByFieldAsync("Name", nameFilter);
            var result = from r in dbGameTypes
                select new GameTypeDTO
                {
                    Key = r.Key,
                    Name = r.Name,
                };
            return result.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="nameFilter"></param>
        /// <returns></returns>
        public List<GameTypeDTO> Fetch(string nameFilter)
        {
            var dbGameTypes = TGameType.SelectByField("Name", nameFilter);
            var result = from r in dbGameTypes
                select new GameTypeDTO
                {
                    Key = r.Key,
                    Name = r.Name,
                };
            return result.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        /// <exception cref="DataNotFoundException"></exception>
        public async Task<GameTypeDTO> FetchAsync(Guid key)
        {
            var dbGameType = await TGameType.SelectOneAsync(new TGameTypePrimaryKey(key));
            if (dbGameType == null)
                throw new DataNotFoundException("Project");
            var result = 
                new GameTypeDTO
                {
                    Key = dbGameType.Key,
                    Name = dbGameType.Name,
                };

            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        /// <exception cref="DataNotFoundException"></exception>
        public GameTypeDTO Fetch(Guid key)
        {
            var dbGameType = TGameType.SelectOne(new TGameTypePrimaryKey(key));
            if (dbGameType == null)
                throw new DataNotFoundException("Project");
            var result = 
                new GameTypeDTO
                {
                    Key = dbGameType.Key,
                    Name = dbGameType.Name,
                };

            return result;
        }
    }
}
