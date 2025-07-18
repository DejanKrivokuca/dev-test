//
// Class	:	TIdentityUserPrimaryKey.cs
// Author	:  	Ignyte Software © 2011 (DLG 5.0.14.3)
// Date		:	2025-07-08 15:42:21
//

using System;
using System.Collections.Specialized;

namespace Ignyte.MOTB.DataLayer
{
	public class TIdentityUserPrimaryKey
	{

	#region Class Level Variables
			private Guid?          	_id                      	= null;
	#endregion

	#region Constants

	#endregion

	#region Constructors / Destructors

		/// <summary>
		/// Constructor setting values for all fields
		/// </summary>
		public TIdentityUserPrimaryKey(Guid? id) 
		{
	
			
			this._id = id;

		}

		#endregion

	#region Properties

		
		/// <summary>
		/// This property is mapped to the "Id" field.  If null, the database will use the default value.
		/// </summary>
		public Guid? Id
		{
			get 
			{ 
				return _id;
			}
			set 
			{
			
				_id = value; 
			}
		}
      		
		//This property is related to the table name that exist in database
		public static string TableName
		{
			get 
			{ 
				  return "TIdentityUser";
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
		/// DLGenerator			2025-07-08 15:42:21				Created function
		/// 
		/// </RevisionHistory>
		///
		/// </remarks>
		///
		public NameValueCollection GetKeysAndValues() 
		{
			NameValueCollection nvc=new NameValueCollection();
			
			nvc.Add("Id",_id.ToString());
			return nvc;
			
		}

		#endregion	
		
	#region Methods (Private)

	#endregion

	}
}
