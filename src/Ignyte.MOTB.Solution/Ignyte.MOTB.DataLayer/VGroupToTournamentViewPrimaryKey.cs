//
// Class	:	VGroupToTournamentViewPrimaryKey.cs
// Author	:  	Ignyte Software © 2011 (DLG 5.0.14.3)
// Date		:	2025-09-19 21:49:36
//

using System;
using System.Collections.Specialized;

namespace Ignyte.MOTB.DataLayer
{
	public class VGroupToTournamentViewPrimaryKey
	{

	#region Class Level Variables
			private Guid           	_key                     	= Guid.Empty;
	#endregion

	#region Constants

	#endregion

	#region Constructors / Destructors

		/// <summary>
		/// Constructor setting values for all fields
		/// </summary>
		public VGroupToTournamentViewPrimaryKey(Guid key) 
		{
	
			
			this._key = key;

		}

		#endregion

	#region Properties

		
		/// <summary>
		/// This property is mapped to the "Key" field.  Mandatory.
		/// </summary>
		public Guid Key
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
				  return "VGroupToTournamentView";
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
		/// DLGenerator			2025-09-19 21:49:36				Created function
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
