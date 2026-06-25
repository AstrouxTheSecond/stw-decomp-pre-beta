using System;
using Cpp2IlInjected;

namespace System.Data
{
	/// <summary>Determines the serialization format for a <see cref="T:System.Data.DataSet" />.</summary>
	// Token: 0x02000036 RID: 54
	[Token(Token = "0x2000036")]
	public enum SerializationFormat
	{
		/// <summary>Serialize as XML content. The default.</summary>
		// Token: 0x040000AE RID: 174
		[Token(Token = "0x40000AE")]
		Xml,
		/// <summary>Serialize as binary content. Available in ADO.NET 2.0 only.</summary>
		// Token: 0x040000AF RID: 175
		[Token(Token = "0x40000AF")]
		Binary
	}
}
