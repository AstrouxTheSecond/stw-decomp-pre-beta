using System;
using System.Xml.Serialization;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	/// <summary>Represents the World Wide Web Consortium (W3C) <see langword="anyAttribute" /> element.</summary>
	// Token: 0x02000211 RID: 529
	[Token(Token = "0x2000211")]
	public class XmlSchemaAnyAttribute : XmlSchemaAnnotated
	{
		/// <summary>Gets or sets the namespaces containing the attributes that can be used.</summary>
		/// <returns>Namespaces for attributes that are available for use. The default is <see langword="##any" />.Optional.</returns>
		// Token: 0x170005B2 RID: 1458
		// (set) Token: 0x060014FC RID: 5372 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170005B2")]
		[Attribute(Name = "XmlAttributeAttribute", RVA = "0x4A280", Offset = "0x49680")]
		public string Namespace
		{
			[Token(Token = "0x60014FC")]
			[Address(RVA = "0x1CA1C0", Offset = "0x1C95C0", VA = "0x101CA1C0")]
			set
			{
			}
		}

		/// <summary>Gets or sets information about how an application or XML processor should handle the validation of XML documents for the attributes specified by the <see langword="anyAttribute" /> element.</summary>
		/// <returns>One of the <see cref="T:System.Xml.Schema.XmlSchemaContentProcessing" /> values. If no <see langword="processContents" /> attribute is specified, the default is <see langword="Strict" />.</returns>
		// Token: 0x170005B3 RID: 1459
		// (get) Token: 0x060014FD RID: 5373 RVA: 0x000095D0 File Offset: 0x000077D0
		// (set) Token: 0x060014FE RID: 5374 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170005B3")]
		[Attribute(Name = "XmlAttributeAttribute", RVA = "0x4A7F0", Offset = "0x49BF0")]
		[Attribute(Name = "DefaultValueAttribute", RVA = "0x4A7F0", Offset = "0x49BF0")]
		public XmlSchemaContentProcessing ProcessContents
		{
			[Token(Token = "0x60014FD")]
			[Address(RVA = "0x1EC130", Offset = "0x1EB530", VA = "0x101EC130")]
			get
			{
				return XmlSchemaContentProcessing.None;
			}
			[Token(Token = "0x60014FE")]
			[Address(RVA = "0x2799B0", Offset = "0x278DB0", VA = "0x102799B0")]
			set
			{
			}
		}

		// Token: 0x170005B4 RID: 1460
		// (get) Token: 0x060014FF RID: 5375 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170005B4")]
		[XmlIgnore]
		internal NamespaceList NamespaceList
		{
			[Token(Token = "0x60014FF")]
			[Address(RVA = "0x1CE980", Offset = "0x1CDD80", VA = "0x101CE980")]
			get
			{
				return null;
			}
		}

		// Token: 0x170005B5 RID: 1461
		// (get) Token: 0x06001500 RID: 5376 RVA: 0x000095E8 File Offset: 0x000077E8
		[Token(Token = "0x170005B5")]
		[XmlIgnore]
		internal XmlSchemaContentProcessing ProcessContentsCorrect
		{
			[Token(Token = "0x6001500")]
			[Address(RVA = "0x4A2E60", Offset = "0x4A2260", VA = "0x104A2E60")]
			get
			{
				return XmlSchemaContentProcessing.None;
			}
		}

		// Token: 0x06001501 RID: 5377 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001501")]
		[Address(RVA = "0x4A2CA0", Offset = "0x4A20A0", VA = "0x104A2CA0")]
		internal void BuildNamespaceList(string targetNamespace)
		{
		}

		// Token: 0x06001502 RID: 5378 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001502")]
		[Address(RVA = "0x4A2C20", Offset = "0x4A2020", VA = "0x104A2C20")]
		internal void BuildNamespaceListV1Compat(string targetNamespace)
		{
		}

		// Token: 0x06001503 RID: 5379 RVA: 0x00009600 File Offset: 0x00007800
		[Token(Token = "0x6001503")]
		[Address(RVA = "0x4A2BE0", Offset = "0x4A1FE0", VA = "0x104A2BE0")]
		internal bool Allows(XmlQualifiedName qname)
		{
			return default(bool);
		}

		// Token: 0x06001504 RID: 5380 RVA: 0x00009618 File Offset: 0x00007818
		[Token(Token = "0x6001504")]
		[Address(RVA = "0x4A2DA0", Offset = "0x4A21A0", VA = "0x104A2DA0")]
		internal static bool IsSubset(XmlSchemaAnyAttribute sub, XmlSchemaAnyAttribute super)
		{
			return default(bool);
		}

		// Token: 0x06001505 RID: 5381 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001505")]
		[Address(RVA = "0x4A2D10", Offset = "0x4A2110", VA = "0x104A2D10")]
		internal static XmlSchemaAnyAttribute Intersection(XmlSchemaAnyAttribute o1, XmlSchemaAnyAttribute o2, bool v1Compat)
		{
			return null;
		}

		// Token: 0x06001506 RID: 5382 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001506")]
		[Address(RVA = "0x4A2DD0", Offset = "0x4A21D0", VA = "0x104A2DD0")]
		internal static XmlSchemaAnyAttribute Union(XmlSchemaAnyAttribute o1, XmlSchemaAnyAttribute o2, bool v1Compat)
		{
			return null;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaAnyAttribute" /> class.</summary>
		// Token: 0x06001507 RID: 5383 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001507")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public XmlSchemaAnyAttribute()
		{
		}

		// Token: 0x04000B9C RID: 2972
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000B9C")]
		private string ns;

		// Token: 0x04000B9D RID: 2973
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000B9D")]
		private XmlSchemaContentProcessing processContents;

		// Token: 0x04000B9E RID: 2974
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000B9E")]
		private NamespaceList namespaceList;
	}
}
