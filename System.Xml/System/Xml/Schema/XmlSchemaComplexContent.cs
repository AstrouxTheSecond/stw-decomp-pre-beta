using System;
using System.Xml.Serialization;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	/// <summary>Represents the <see langword="complexContent" /> element from XML Schema as specified by the World Wide Web Consortium (W3C). This class represents the complex content model for complex types. It contains extensions or restrictions on a complex type that has either only elements or mixed content.</summary>
	// Token: 0x0200021B RID: 539
	[Token(Token = "0x200021B")]
	public class XmlSchemaComplexContent : XmlSchemaContentModel
	{
		/// <summary>Gets or sets information that determines if the type has a mixed content model.</summary>
		/// <returns>If this property is <see langword="true" />, character data is allowed to appear between the child elements of the complex type (mixed content model). The default is <see langword="false" />.Optional.</returns>
		// Token: 0x170005E0 RID: 1504
		// (get) Token: 0x06001561 RID: 5473 RVA: 0x00009708 File Offset: 0x00007908
		// (set) Token: 0x06001562 RID: 5474 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170005E0")]
		[Attribute(Name = "XmlAttributeAttribute", RVA = "0x4CE60", Offset = "0x4C260")]
		public bool IsMixed
		{
			[Token(Token = "0x6001561")]
			[Address(RVA = "0x4262E0", Offset = "0x4256E0", VA = "0x104262E0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6001562")]
			[Address(RVA = "0x4A45F0", Offset = "0x4A39F0", VA = "0x104A45F0")]
			set
			{
			}
		}

		/// <summary>Gets or sets the content.</summary>
		/// <returns>One of either the <see cref="T:System.Xml.Schema.XmlSchemaComplexContentRestriction" /> or <see cref="T:System.Xml.Schema.XmlSchemaComplexContentExtension" /> classes.</returns>
		// Token: 0x170005E1 RID: 1505
		// (get) Token: 0x06001563 RID: 5475 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06001564 RID: 5476 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170005E1")]
		public override XmlSchemaContent Content
		{
			[Token(Token = "0x6001563")]
			[Address(RVA = "0x1CA1B0", Offset = "0x1C95B0", VA = "0x101CA1B0", Slot = "14")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001564")]
			[Address(RVA = "0x1CA1C0", Offset = "0x1C95C0", VA = "0x101CA1C0", Slot = "15")]
			set
			{
			}
		}

		// Token: 0x170005E2 RID: 1506
		// (get) Token: 0x06001565 RID: 5477 RVA: 0x00009720 File Offset: 0x00007920
		[Token(Token = "0x170005E2")]
		[XmlIgnore]
		internal bool HasMixedAttribute
		{
			[Token(Token = "0x6001565")]
			[Address(RVA = "0x4A45E0", Offset = "0x4A39E0", VA = "0x104A45E0")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaComplexContent" /> class.</summary>
		// Token: 0x06001566 RID: 5478 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001566")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public XmlSchemaComplexContent()
		{
		}

		// Token: 0x04000BC3 RID: 3011
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000BC3")]
		private XmlSchemaContent content;

		// Token: 0x04000BC4 RID: 3012
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000BC4")]
		private bool isMixed;

		// Token: 0x04000BC5 RID: 3013
		[FieldOffset(Offset = "0x31")]
		[Token(Token = "0x4000BC5")]
		private bool hasMixedAttribute;
	}
}
