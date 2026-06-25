using System;
using System.Xml.Serialization;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	/// <summary>Represents the <see langword="documentation" /> element from XML Schema as specified by the World Wide Web Consortium (W3C). This class specifies information to be read or used by humans within an <see langword="annotation" />.</summary>
	// Token: 0x02000225 RID: 549
	[Token(Token = "0x2000225")]
	public class XmlSchemaDocumentation : XmlSchemaObject
	{
		/// <summary>Gets or sets the Uniform Resource Identifier (URI) source of the information.</summary>
		/// <returns>A URI reference. The default is <see langword="String.Empty" />.Optional.</returns>
		// Token: 0x17000608 RID: 1544
		// (set) Token: 0x060015C3 RID: 5571 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000608")]
		[Attribute(Name = "XmlAttributeAttribute", RVA = "0x4AA20", Offset = "0x49E20")]
		public string Source
		{
			[Token(Token = "0x60015C3")]
			[Address(RVA = "0x1AC420", Offset = "0x1AB820", VA = "0x101AC420")]
			set
			{
			}
		}

		/// <summary>Gets or sets the <see langword="xml:lang" /> attribute. This serves as an indicator of the language used in the contents.</summary>
		/// <returns>The <see langword="xml:lang" /> attribute.Optional.</returns>
		// Token: 0x17000609 RID: 1545
		// (set) Token: 0x060015C4 RID: 5572 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000609")]
		[Attribute(Name = "XmlAttributeAttribute", RVA = "0x4F710", Offset = "0x4EB10")]
		public string Language
		{
			[Token(Token = "0x60015C4")]
			[Address(RVA = "0x4A6E90", Offset = "0x4A6290", VA = "0x104A6E90")]
			set
			{
			}
		}

		/// <summary>Gets or sets an array of <see langword="XmlNodes" /> that represents the documentation child nodes.</summary>
		/// <returns>The array that represents the documentation child nodes.</returns>
		// Token: 0x1700060A RID: 1546
		// (set) Token: 0x060015C5 RID: 5573 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700060A")]
		[XmlAnyElement]
		[XmlText]
		public XmlNode[] Markup
		{
			[Token(Token = "0x60015C5")]
			[Address(RVA = "0x2C1E10", Offset = "0x2C1210", VA = "0x102C1E10")]
			set
			{
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaDocumentation" /> class.</summary>
		// Token: 0x060015C6 RID: 5574 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60015C6")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public XmlSchemaDocumentation()
		{
		}

		// Token: 0x060015C7 RID: 5575 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60015C7")]
		[Address(RVA = "0x4A6E10", Offset = "0x4A6210", VA = "0x104A6E10")]
		static XmlSchemaDocumentation()
		{
		}

		// Token: 0x04000BEF RID: 3055
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000BEF")]
		private string source;

		// Token: 0x04000BF0 RID: 3056
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000BF0")]
		private string language;

		// Token: 0x04000BF1 RID: 3057
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000BF1")]
		private XmlNode[] markup;

		// Token: 0x04000BF2 RID: 3058
		[Token(Token = "0x4000BF2")]
		private static XmlSchemaSimpleType languageType;
	}
}
