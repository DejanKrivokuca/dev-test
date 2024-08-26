//
// Class	:	TOfficialTournamentToGameTypePrimaryKey.cs
// Author	:  	Ignyte Software Inc © 2011 (DLG 5.0.0.8)
// Date		:	8/12/2024 2:32:27 PM
//

using System.Collections.Specialized;

namespace Ignyte.MOTB.DataLayer
{
    public class TOfficialTournamentToGameTypePrimaryKey
    {

        #region Class Level Variables
        private Guid? _key = null;
        #endregion

        #region Constants

        #endregion

        #region Constructors / Destructors

        /// <summary>
        /// Constructor setting values for all fields
        /// </summary>
        public TOfficialTournamentToGameTypePrimaryKey(Guid? key)
        {


            this._key = key;

        }

        #endregion

        #region Properties


        /// <summary>
        /// This property is mapped to the "Key" field.  If null, the database will use the default value.
        /// </summary>
        public Guid? Key
        {
            get
            {
                return _key;
            }
            set
            {

                _key = value;
            }
        }

        //This property is related to the table name that exist in database
        public static string TableName
        {
            get
            {
                return "TOfficialTournamentToGameType";
            }
        }


        #endregion

        #region Methods (Public)

        /// <summary>
        /// Method to get the list of fields and their values
        /// </summary>
        ///
        /// <returns>Name value collection containing the fields and the values</returns>
        ///
        /// <remarks>
        ///
        /// <RevisionHistory>
        /// Author				Date			                    Description
        /// DLGenerator			8/12/2024 2:32:27 PM				Created function
        /// 
        /// </RevisionHistory>
        ///
        /// </remarks>
        ///
        public NameValueCollection GetKeysAndValues()
        {
            NameValueCollection nvc = new();

            nvc.Add("Key", _key.ToString());
            return nvc;

        }

        #endregion

        #region Methods (Private)

        #endregion

    }
}
