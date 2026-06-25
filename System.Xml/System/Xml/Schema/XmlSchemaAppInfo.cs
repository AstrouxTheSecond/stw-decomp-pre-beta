using System;
using System.Xml.Serialization;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	/// <summary>Represents the World Wide Web Consortium (W3C) <see langword="appinfo" /> element.</summary>
	// Token: 0x02000212 RID: 530
	[Token(Token = "0x2000212")]
	public class XmlSchemaAppInfo : XmlSchemaObject
	{
		/// <summary>Gets or sets the source of the application information.</summary>
		/// <returns>A Uniform Resource Identifier (URI) reference. The default is <see langword="String.Empty" />.Optional.</returns>
		// Token: 0x170005B6 RID: 1462
		// (set) Token: 0x06001508 RID: 5384 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170005B6")]
		[Attribute(Name = "XmlAttributeAttribute", RVA = "0x4AA20", Offset = "0x49E20")]
		public string Source
		{
			[Token(Token = "0x6001508")]
			[Address(RVA = "0x1AC420", Offset = "0x1AB820", VA = "0x101AC420")]
			set
			{
			}
		}

		/// <summary>Gets or sets an array of <see cref="T:System.Xml.XmlNode" /> objects that represents the <see langword="appinfo" /> child nodes.</summary>
		/// <returns>An array of <see cref="T:System.Xml.XmlNode" /> objects that represents the <see langword="appinfo" /> child nodes.</returns>
		// Token: 0x170005B7 RID: 1463
		// (get) Token: 0x06001509 RID: 5385 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600150A RID: 5386 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170005B7")]
		[XmlText]
		[XmlAnyElement]
		public XmlNode[] Markup
		{
			[Token(Token = "0x6001509")]
			[Address(RVA = "0x1A90D0", Offset = "0x1A84D0", VA = "0x101A90D0")]
			get
			{
				return null;
			}
			[Token(Token = "0x600150A")]
			[Address(RVA = "0x1A9160", Offset = "0x1A8560", VA = "0x101A9160")]
			set
			{
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaAppInfo" /> class.</summary>
		// Token: 0x0600150B RID: 5387 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600150B")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public XmlSchemaAppInfo()
		{
		}

		// Token: 0x04000B9F RID: 2975
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000B9F")]
		private string source;

		// Token: 0x04000BA0 RID: 2976
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000BA0")]
		private XmlNode[] markup;
	}
}
