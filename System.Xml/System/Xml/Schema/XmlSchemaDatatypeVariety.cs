using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	/// <summary>Specifies the W3C XML schema data type variety of the type.</summary>
	// Token: 0x02000188 RID: 392
	[Token(Token = "0x2000188")]
	public enum XmlSchemaDatatypeVariety
	{
		/// <summary>A W3C XML schema atomic type.</summary>
		// Token: 0x04000836 RID: 2102
		[Token(Token = "0x4000836")]
		Atomic,
		/// <summary>A W3C XML schema list type.</summary>
		// Token: 0x04000837 RID: 2103
		[Token(Token = "0x4000837")]
		List,
		/// <summary>A W3C XML schema union type.</summary>
		// Token: 0x04000838 RID: 2104
		[Token(Token = "0x4000838")]
		Union
	}
}
