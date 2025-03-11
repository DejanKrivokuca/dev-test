//
// Class	:	TLeaderboardRecordPerRoundPrimaryKey.cs
// Author	:  	Ignyte Software © 2011 (DLG 5.0.14.3)
// Date		:	3/10/2025 9:41:38 AM
//

using System;
using System.Collections.Specialized;

namespace Ignyte.MOTB.DataLayer
{
	public class TLeaderboardRecordPerRoundPrimaryKey
	{

	#region Class Level Variables
			private Guid?          	_key                     	= null;
	#endregion

	#region Constants

	#endregion

	#region Constructors / Destructors

		/// <summary>
		/// Constructor setting values for all fields
		/// </summary>
		public TLeaderboardRecordPerRoundPrimaryKey(Guid? key) 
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
				  return "TLeaderboardRecordPerRound";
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
		/// DLGenerator			3/10/2025 9:41:38 AM				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public NameValueCollection GetKeysAndValues() 
		{
			NameValueCollection nvc=new NameValueCollection();
			
			nvc.Add("Key",_key.ToString());
			return nvc;
			
		}

		#endregion	
		
	#region Methods (Private)

	#endregion

	}
}
