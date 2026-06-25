using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	/// <summary>Represents the <see langword="attributeGroup" /> element with the <see langword="ref" /> attribute from the XML Schema as specified by the World Wide Web Consortium (W3C). AttributesGroupRef is the reference for an attributeGroup, name property contains the attribute group being referenced. </summary>
	// Token: 0x02000215 RID: 533
	[Token(Token = "0x2000215")]
	public class XmlSchemaAttributeGroupRef : XmlSchemaAnnotated
	{
		/// <summary>Gets or sets the name of the referenced <see langword="attributeGroup" /> element.</summary>
		/// <returns>The name of the referenced attribute group. The value must be a QName.</returns>
		// Token: 0x170005CF RID: 1487
		// (get) Token: 0x0600153A RID: 5434 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600153B RID: 5435 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170005CF")]
		[Attribute(Name = "XmlAttributeAttribute", RVA = "0x4C0C0", Offset = "0x4B4C0")]
		public XmlQualifiedName RefName
		{
			[Token(Token = "0x600153A")]
			[Address(RVA = "0x1CA1B0", Offset = "0x1C95B0", VA = "0x101CA1B0")]
			get
			{
				return null;
			}
			[Token(Token = "0x600153B")]
			[Address(RVA = "0x4A33E0", Offset = "0x4A27E0", VA = "0x104A33E0")]
			set
			{
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaAttributeGroupRef" /> class.</summary>
		// Token: 0x0600153C RID: 5436 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600153C")]
		[Address(RVA = "0x4A3380", Offset = "0x4A2780", VA = "0x104A3380")]
		public XmlSchemaAttributeGroupRef()
		{
		}

		// Token: 0x04000BB4 RID: 2996
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000BB4")]
		private XmlQualifiedName refName;
	}
}
