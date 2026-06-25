using System;
using Cpp2IlInjected;

namespace System.Xml
{
	/// <summary>Specifies the type of node.</summary>
	// Token: 0x020000F7 RID: 247
	[Token(Token = "0x20000F7")]
	public enum XmlNodeType
	{
		/// <summary>This is returned by the <see cref="T:System.Xml.XmlReader" /> if a <see langword="Read" /> method has not been called.</summary>
		// Token: 0x0400063D RID: 1597
		[Token(Token = "0x400063D")]
		None,
		/// <summary>An element (for example, &lt;item&gt; ).</summary>
		// Token: 0x0400063E RID: 1598
		[Token(Token = "0x400063E")]
		Element,
		/// <summary>An attribute (for example, id='123' ).</summary>
		// Token: 0x0400063F RID: 1599
		[Token(Token = "0x400063F")]
		Attribute,
		/// <summary>The text content of a node.</summary>
		// Token: 0x04000640 RID: 1600
		[Token(Token = "0x4000640")]
		Text,
		/// <summary>A CDATA section (for example, &lt;![CDATA[my escaped text]]&gt; ).</summary>
		// Token: 0x04000641 RID: 1601
		[Token(Token = "0x4000641")]
		CDATA,
		/// <summary>A reference to an entity (for example, &amp;num; ).</summary>
		// Token: 0x04000642 RID: 1602
		[Token(Token = "0x4000642")]
		EntityReference,
		/// <summary>An entity declaration (for example, &lt;!ENTITY...&gt; ).</summary>
		// Token: 0x04000643 RID: 1603
		[Token(Token = "0x4000643")]
		Entity,
		/// <summary>A processing instruction (for example, &lt;?pi test?&gt; ).</summary>
		// Token: 0x04000644 RID: 1604
		[Token(Token = "0x4000644")]
		ProcessingInstruction,
		/// <summary>A comment (for example, &lt;!-- my comment --&gt; ).</summary>
		// Token: 0x04000645 RID: 1605
		[Token(Token = "0x4000645")]
		Comment,
		/// <summary>A document object that, as the root of the document tree, provides access to the entire XML document.</summary>
		// Token: 0x04000646 RID: 1606
		[Token(Token = "0x4000646")]
		Document,
		/// <summary>The document type declaration, indicated by the following tag (for example, &lt;!DOCTYPE...&gt; ).</summary>
		// Token: 0x04000647 RID: 1607
		[Token(Token = "0x4000647")]
		DocumentType,
		/// <summary>A document fragment.</summary>
		// Token: 0x04000648 RID: 1608
		[Token(Token = "0x4000648")]
		DocumentFragment,
		/// <summary>A notation in the document type declaration (for example, &lt;!NOTATION...&gt; ).</summary>
		// Token: 0x04000649 RID: 1609
		[Token(Token = "0x4000649")]
		Notation,
		/// <summary>White space between markup.</summary>
		// Token: 0x0400064A RID: 1610
		[Token(Token = "0x400064A")]
		Whitespace,
		/// <summary>White space between markup in a mixed content model or white space within the xml:space="preserve" scope.</summary>
		// Token: 0x0400064B RID: 1611
		[Token(Token = "0x400064B")]
		SignificantWhitespace,
		/// <summary>An end element tag (for example, &lt;/item&gt; ).</summary>
		// Token: 0x0400064C RID: 1612
		[Token(Token = "0x400064C")]
		EndElement,
		/// <summary>Returned when <see langword="XmlReader" /> gets to the end of the entity replacement as a result of a call to <see cref="M:System.Xml.XmlReader.ResolveEntity" />.</summary>
		// Token: 0x0400064D RID: 1613
		[Token(Token = "0x400064D")]
		EndEntity,
		/// <summary>The XML declaration (for example, &lt;?xml version='1.0'?&gt; ).</summary>
		// Token: 0x0400064E RID: 1614
		[Token(Token = "0x400064E")]
		XmlDeclaration
	}
}
