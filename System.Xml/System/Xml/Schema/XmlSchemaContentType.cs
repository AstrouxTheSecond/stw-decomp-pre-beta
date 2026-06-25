using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	/// <summary>Enumerations for the content model of the complex type. This represents the content in the post-schema-validation information set (infoset).</summary>
	// Token: 0x02000222 RID: 546
	[Token(Token = "0x2000222")]
	public enum XmlSchemaContentType
	{
		/// <summary>Text-only content.</summary>
		// Token: 0x04000BE2 RID: 3042
		[Token(Token = "0x4000BE2")]
		TextOnly,
		/// <summary>Empty content.</summary>
		// Token: 0x04000BE3 RID: 3043
		[Token(Token = "0x4000BE3")]
		Empty,
		/// <summary>Element-only content.</summary>
		// Token: 0x04000BE4 RID: 3044
		[Token(Token = "0x4000BE4")]
		ElementOnly,
		/// <summary>Mixed content.</summary>
		// Token: 0x04000BE5 RID: 3045
		[Token(Token = "0x4000BE5")]
		Mixed
	}
}
