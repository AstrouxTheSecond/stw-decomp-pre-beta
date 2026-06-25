using System;
using Cpp2IlInjected;

namespace System.Xml.XPath
{
	/// <summary>Defines the XPath node types that can be returned from the <see cref="T:System.Xml.XPath.XPathNavigator" /> class.</summary>
	// Token: 0x02000105 RID: 261
	[Token(Token = "0x2000105")]
	public enum XPathNodeType
	{
		/// <summary>The root node of the XML document or node tree.</summary>
		// Token: 0x04000676 RID: 1654
		[Token(Token = "0x4000676")]
		Root,
		/// <summary>An element, such as &lt;element&gt;.</summary>
		// Token: 0x04000677 RID: 1655
		[Token(Token = "0x4000677")]
		Element,
		/// <summary>An attribute, such as id='123'.</summary>
		// Token: 0x04000678 RID: 1656
		[Token(Token = "0x4000678")]
		Attribute,
		/// <summary>A namespace, such as xmlns="namespace".</summary>
		// Token: 0x04000679 RID: 1657
		[Token(Token = "0x4000679")]
		Namespace,
		/// <summary>The text content of a node. Equivalent to the Document Object Model (DOM) Text and CDATA node types. Contains at least one character.</summary>
		// Token: 0x0400067A RID: 1658
		[Token(Token = "0x400067A")]
		Text,
		/// <summary>A node with white space characters and xml:space set to preserve.</summary>
		// Token: 0x0400067B RID: 1659
		[Token(Token = "0x400067B")]
		SignificantWhitespace,
		/// <summary>A node with only white space characters and no significant white space. White space characters are #x20, #x9, #xD, or #xA.</summary>
		// Token: 0x0400067C RID: 1660
		[Token(Token = "0x400067C")]
		Whitespace,
		/// <summary>A processing instruction, such as &lt;?pi test?&gt;. This does not include XML declarations, which are not visible to the <see cref="T:System.Xml.XPath.XPathNavigator" /> class. </summary>
		// Token: 0x0400067D RID: 1661
		[Token(Token = "0x400067D")]
		ProcessingInstruction,
		/// <summary>A comment, such as &lt;!-- my comment --&gt;</summary>
		// Token: 0x0400067E RID: 1662
		[Token(Token = "0x400067E")]
		Comment,
		/// <summary>Any of the <see cref="T:System.Xml.XPath.XPathNodeType" /> node types.</summary>
		// Token: 0x0400067F RID: 1663
		[Token(Token = "0x400067F")]
		All
	}
}
