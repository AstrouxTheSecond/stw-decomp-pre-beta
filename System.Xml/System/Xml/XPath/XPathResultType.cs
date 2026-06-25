using System;
using Cpp2IlInjected;

namespace System.Xml.XPath
{
	/// <summary>Specifies the return type of the XPath expression.</summary>
	// Token: 0x02000100 RID: 256
	[Token(Token = "0x2000100")]
	public enum XPathResultType
	{
		/// <summary>A numeric value.</summary>
		// Token: 0x04000666 RID: 1638
		[Token(Token = "0x4000666")]
		Number,
		/// <summary>A <see cref="T:System.String" /> value.</summary>
		// Token: 0x04000667 RID: 1639
		[Token(Token = "0x4000667")]
		String,
		/// <summary>A <see cref="T:System.Boolean" /><see langword="true" /> or <see langword="false" /> value.</summary>
		// Token: 0x04000668 RID: 1640
		[Token(Token = "0x4000668")]
		Boolean,
		/// <summary>A node collection.</summary>
		// Token: 0x04000669 RID: 1641
		[Token(Token = "0x4000669")]
		NodeSet,
		/// <summary>A tree fragment.</summary>
		// Token: 0x0400066A RID: 1642
		[Token(Token = "0x400066A")]
		Navigator = 1,
		/// <summary>Any of the XPath node types.</summary>
		// Token: 0x0400066B RID: 1643
		[Token(Token = "0x400066B")]
		Any = 5,
		/// <summary>The expression does not evaluate to the correct XPath type.</summary>
		// Token: 0x0400066C RID: 1644
		[Token(Token = "0x400066C")]
		Error
	}
}
