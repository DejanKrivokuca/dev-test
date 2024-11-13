//
// Enum		:	EnumTypeOperation.cs
// Author	:  	Ignyte Software © 2011 (DLG 5.0.12.0)
// Date		:	12/11/2024 16:07:37
//

using System.Collections;

namespace Ignyte.MOTB.DataLayer
{
	/// <summary>
	/// Enumeration of the types of operations
	/// </summary>
	public enum TypeOperation
	{
		Like,
		Less,
		Greater,
		Equal,
		NotEqual
	}
	
  public enum DMLOperation
    {
        Insert,
        Update,
        Delete,
		Upsert
    }
	
	/// <summary>
	/// This class returns a string that match the enum TypeOperation
	/// </summary>
	public static class OperationCollection
	{
		public static readonly Hashtable Operation = new Hashtable() { { 0, "Like" }, { 1, "<" }, { 2, ">" }, { 3, "=" }, { 4, "<>" } };
		public const string SEPARATOR = "\n";
	}
}

