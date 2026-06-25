using System;
using Cpp2IlInjected;

namespace System.Data
{
	/// <summary>Specifies how a <see cref="T:System.Data.DataColumn" /> is mapped.</summary>
	// Token: 0x02000066 RID: 102
	[Token(Token = "0x2000066")]
	public enum MappingType
	{
		/// <summary>The column is mapped to an XML element.</summary>
		// Token: 0x04000226 RID: 550
		[Token(Token = "0x4000226")]
		Element = 1,
		/// <summary>The column is mapped to an XML attribute.</summary>
		// Token: 0x04000227 RID: 551
		[Token(Token = "0x4000227")]
		Attribute,
		/// <summary>The column is mapped to an <see cref="T:System.Xml.XmlText" /> node.</summary>
		// Token: 0x04000228 RID: 552
		[Token(Token = "0x4000228")]
		SimpleContent,
		/// <summary>The column is mapped to an internal structure.</summary>
		// Token: 0x04000229 RID: 553
		[Token(Token = "0x4000229")]
		Hidden
	}
}
