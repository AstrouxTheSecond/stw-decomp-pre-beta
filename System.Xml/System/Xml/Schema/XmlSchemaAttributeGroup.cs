using System;
using System.Xml.Serialization;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	/// <summary>Represents the <see langword="attributeGroup" /> element from the XML Schema as specified by the World Wide Web Consortium (W3C). AttributesGroups provides a mechanism to group a set of attribute declarations so that they can be incorporated as a group into complex type definitions.</summary>
	// Token: 0x02000214 RID: 532
	[Token(Token = "0x2000214")]
	public class XmlSchemaAttributeGroup : XmlSchemaAnnotated
	{
		/// <summary>Gets or sets the name of the attribute group.</summary>
		/// <returns>The name of the attribute group.</returns>
		// Token: 0x170005C5 RID: 1477
		// (get) Token: 0x06001527 RID: 5415 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06001528 RID: 5416 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170005C5")]
		[Attribute(Name = "XmlAttributeAttribute", RVA = "0x27F0", Offset = "0x1BF0")]
		public string Name
		{
			[Token(Token = "0x6001527")]
			[Address(RVA = "0x1CA1B0", Offset = "0x1C95B0", VA = "0x101CA1B0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001528")]
			[Address(RVA = "0x1CA1C0", Offset = "0x1C95C0", VA = "0x101CA1C0")]
			set
			{
			}
		}

		/// <summary>Gets the collection of attributes for the attribute group. Contains <see langword="XmlSchemaAttribute" /> and <see langword="XmlSchemaAttributeGroupRef" /> elements.</summary>
		/// <returns>The collection of attributes for the attribute group.</returns>
		// Token: 0x170005C6 RID: 1478
		// (get) Token: 0x06001529 RID: 5417 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170005C6")]
		public XmlSchemaObjectCollection Attributes
		{
			[Token(Token = "0x6001529")]
			[Address(RVA = "0x1EC130", Offset = "0x1EB530", VA = "0x101EC130")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Xml.Schema.XmlSchemaAnyAttribute" /> component of the attribute group.</summary>
		/// <returns>The World Wide Web Consortium (W3C) <see langword="anyAttribute" /> element.</returns>
		// Token: 0x170005C7 RID: 1479
		// (get) Token: 0x0600152A RID: 5418 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600152B RID: 5419 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170005C7")]
		[Attribute(Name = "XmlElementAttribute", RVA = "0x4C740", Offset = "0x4BB40")]
		public XmlSchemaAnyAttribute AnyAttribute
		{
			[Token(Token = "0x600152A")]
			[Address(RVA = "0x1CE980", Offset = "0x1CDD80", VA = "0x101CE980")]
			get
			{
				return null;
			}
			[Token(Token = "0x600152B")]
			[Address(RVA = "0x1AC4C0", Offset = "0x1AB8C0", VA = "0x101AC4C0")]
			set
			{
			}
		}

		/// <summary>Gets the qualified name of the attribute group.</summary>
		/// <returns>The qualified name of the attribute group.</returns>
		// Token: 0x170005C8 RID: 1480
		// (get) Token: 0x0600152C RID: 5420 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170005C8")]
		[XmlIgnore]
		public XmlQualifiedName QualifiedName
		{
			[Token(Token = "0x600152C")]
			[Address(RVA = "0x1CE970", Offset = "0x1CDD70", VA = "0x101CE970")]
			get
			{
				return null;
			}
		}

		// Token: 0x170005C9 RID: 1481
		// (get) Token: 0x0600152D RID: 5421 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170005C9")]
		[XmlIgnore]
		internal XmlSchemaObjectTable AttributeUses
		{
			[Token(Token = "0x600152D")]
			[Address(RVA = "0x4A35E0", Offset = "0x4A29E0", VA = "0x104A35E0")]
			get
			{
				return null;
			}
		}

		// Token: 0x170005CA RID: 1482
		// (get) Token: 0x0600152E RID: 5422 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600152F RID: 5423 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170005CA")]
		[XmlIgnore]
		internal XmlSchemaAnyAttribute AttributeWildcard
		{
			[Token(Token = "0x600152E")]
			[Address(RVA = "0x1DD2D0", Offset = "0x1DC6D0", VA = "0x101DD2D0")]
			get
			{
				return null;
			}
			[Token(Token = "0x600152F")]
			[Address(RVA = "0x1DBE70", Offset = "0x1DB270", VA = "0x101DBE70")]
			set
			{
			}
		}

		/// <summary>Gets the redefined attribute group property from the XML Schema.</summary>
		/// <returns>The redefined attribute group property.</returns>
		// Token: 0x170005CB RID: 1483
		// (get) Token: 0x06001530 RID: 5424 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170005CB")]
		[XmlIgnore]
		public XmlSchemaAttributeGroup RedefinedAttributeGroup
		{
			[Token(Token = "0x6001530")]
			[Address(RVA = "0x1F1F00", Offset = "0x1F1300", VA = "0x101F1F00")]
			get
			{
				return null;
			}
		}

		// Token: 0x170005CC RID: 1484
		// (get) Token: 0x06001531 RID: 5425 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06001532 RID: 5426 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170005CC")]
		[XmlIgnore]
		internal XmlSchemaAttributeGroup Redefined
		{
			[Token(Token = "0x6001531")]
			[Address(RVA = "0x1F1F00", Offset = "0x1F1300", VA = "0x101F1F00")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001532")]
			[Address(RVA = "0x1CE990", Offset = "0x1CDD90", VA = "0x101CE990")]
			set
			{
			}
		}

		// Token: 0x170005CD RID: 1485
		// (get) Token: 0x06001533 RID: 5427 RVA: 0x00009660 File Offset: 0x00007860
		// (set) Token: 0x06001534 RID: 5428 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170005CD")]
		[XmlIgnore]
		internal int SelfReferenceCount
		{
			[Token(Token = "0x6001533")]
			[Address(RVA = "0x1DD2E0", Offset = "0x1DC6E0", VA = "0x101DD2E0")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6001534")]
			[Address(RVA = "0x1DBE50", Offset = "0x1DB250", VA = "0x101DBE50")]
			set
			{
			}
		}

		// Token: 0x170005CE RID: 1486
		// (get) Token: 0x06001535 RID: 5429 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06001536 RID: 5430 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170005CE")]
		[XmlIgnore]
		internal override string NameAttribute
		{
			[Token(Token = "0x6001535")]
			[Address(RVA = "0x1CA1B0", Offset = "0x1C95B0", VA = "0x101CA1B0", Slot = "11")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001536")]
			[Address(RVA = "0x1CA1C0", Offset = "0x1C95C0", VA = "0x101CA1C0", Slot = "12")]
			set
			{
			}
		}

		// Token: 0x06001537 RID: 5431 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001537")]
		[Address(RVA = "0x279A50", Offset = "0x278E50", VA = "0x10279A50")]
		internal void SetQualifiedName(XmlQualifiedName value)
		{
		}

		// Token: 0x06001538 RID: 5432 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001538")]
		[Address(RVA = "0x4A3470", Offset = "0x4A2870", VA = "0x104A3470", Slot = "13")]
		internal override XmlSchemaObject Clone()
		{
			return null;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaAttributeGroup" /> class.</summary>
		// Token: 0x06001539 RID: 5433 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001539")]
		[Address(RVA = "0x4A3560", Offset = "0x4A2960", VA = "0x104A3560")]
		public XmlSchemaAttributeGroup()
		{
		}

		// Token: 0x04000BAC RID: 2988
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000BAC")]
		private string name;

		// Token: 0x04000BAD RID: 2989
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000BAD")]
		private XmlSchemaObjectCollection attributes;

		// Token: 0x04000BAE RID: 2990
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000BAE")]
		private XmlSchemaAnyAttribute anyAttribute;

		// Token: 0x04000BAF RID: 2991
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000BAF")]
		private XmlQualifiedName qname;

		// Token: 0x04000BB0 RID: 2992
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000BB0")]
		private XmlSchemaAttributeGroup redefined;

		// Token: 0x04000BB1 RID: 2993
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000BB1")]
		private XmlSchemaObjectTable attributeUses;

		// Token: 0x04000BB2 RID: 2994
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000BB2")]
		private XmlSchemaAnyAttribute attributeWildcard;

		// Token: 0x04000BB3 RID: 2995
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000BB3")]
		private int selfReferenceCount;
	}
}
