using System;
using Cpp2IlInjected;

namespace System.Data
{
	/// <summary>Indicates the schema serialization mode for a typed <see cref="T:System.Data.DataSet" />.</summary>
	// Token: 0x0200007A RID: 122
	[Token(Token = "0x200007A")]
	public enum SchemaSerializationMode
	{
		/// <summary>Includes schema serialization for a typed <see cref="T:System.Data.DataSet" />. The default.</summary>
		// Token: 0x04000280 RID: 640
		[Token(Token = "0x4000280")]
		IncludeSchema = 1,
		/// <summary>Skips schema serialization for a typed <see cref="T:System.Data.DataSet" />.</summary>
		// Token: 0x04000281 RID: 641
		[Token(Token = "0x4000281")]
		ExcludeSchema
	}
}
