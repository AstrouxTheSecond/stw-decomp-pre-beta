using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	/// <summary>Represents the <see langword="restriction" /> element for simple content from XML Schema as specified by the World Wide Web Consortium (W3C). This class can be used to derive simple types by restriction. Such derivations can be used to restrict the range of values for the element to a subset of the values specified in the inherited simple type.</summary>
	// Token: 0x02000256 RID: 598
	[Token(Token = "0x2000256")]
	public class XmlSchemaSimpleContentRestriction : XmlSchemaContent
	{
		/// <summary>Gets or sets the name of the built-in data type or simple type from which this type is derived.</summary>
		/// <returns>The name of the base type.</returns>
		// Token: 0x1700068A RID: 1674
		// (get) Token: 0x06001721 RID: 5921 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06001722 RID: 5922 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700068A")]
		[Attribute(Name = "XmlAttributeAttribute", RVA = "0x4D080", Offset = "0x4C480")]
		public XmlQualifiedName BaseTypeName
		{
			[Token(Token = "0x6001721")]
			[Address(RVA = "0x1CA1B0", Offset = "0x1C95B0", VA = "0x101CA1B0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001722")]
			[Address(RVA = "0x279AF0", Offset = "0x278EF0", VA = "0x10279AF0")]
			set
			{
			}
		}

		/// <summary>Gets or sets the simple type base value.</summary>
		/// <returns>The simple type base value.</returns>
		// Token: 0x1700068B RID: 1675
		// (get) Token: 0x06001723 RID: 5923 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06001724 RID: 5924 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700068B")]
		public XmlSchemaSimpleType BaseType
		{
			[Token(Token = "0x6001723")]
			[Address(RVA = "0x1EC130", Offset = "0x1EB530", VA = "0x101EC130")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001724")]
			[Address(RVA = "0x2799B0", Offset = "0x278DB0", VA = "0x102799B0")]
			set
			{
			}
		}

		/// <summary>Gets or sets an Xml Schema facet. </summary>
		/// <returns>One of the following facet classes:
		///     <see cref="T:System.Xml.Schema.XmlSchemaLengthFacet" />, <see cref="T:System.Xml.Schema.XmlSchemaMinLengthFacet" />, <see cref="T:System.Xml.Schema.XmlSchemaMaxLengthFacet" />, <see cref="T:System.Xml.Schema.XmlSchemaPatternFacet" />, <see cref="T:System.Xml.Schema.XmlSchemaEnumerationFacet" />, <see cref="T:System.Xml.Schema.XmlSchemaMaxInclusiveFacet" />, <see cref="T:System.Xml.Schema.XmlSchemaMaxExclusiveFacet" />, <see cref="T:System.Xml.Schema.XmlSchemaMinInclusiveFacet" />, <see cref="T:System.Xml.Schema.XmlSchemaMinExclusiveFacet" />, <see cref="T:System.Xml.Schema.XmlSchemaFractionDigitsFacet" />, <see cref="T:System.Xml.Schema.XmlSchemaTotalDigitsFacet" />, <see cref="T:System.Xml.Schema.XmlSchemaWhiteSpaceFacet" />.</returns>
		// Token: 0x1700068C RID: 1676
		// (get) Token: 0x06001725 RID: 5925 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700068C")]
		public XmlSchemaObjectCollection Facets
		{
			[Token(Token = "0x6001725")]
			[Address(RVA = "0x1CE980", Offset = "0x1CDD80", VA = "0x101CE980")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the <see cref="T:System.Xml.Schema.XmlSchemaAttribute" /> and <see cref="T:System.Xml.Schema.XmlSchemaAttributeGroupRef" /> collection of attributes for the simple type.</summary>
		/// <returns>The collection of attributes for a simple type.</returns>
		// Token: 0x1700068D RID: 1677
		// (get) Token: 0x06001726 RID: 5926 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700068D")]
		public XmlSchemaObjectCollection Attributes
		{
			[Token(Token = "0x6001726")]
			[Address(RVA = "0x1CE970", Offset = "0x1CDD70", VA = "0x101CE970")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets an <see cref="T:System.Xml.Schema.XmlSchemaAnyAttribute" /> to be used for the attribute value.</summary>
		/// <returns>The <see cref="T:System.Xml.Schema.XmlSchemaAnyAttribute" /> for the attribute value.Optional.</returns>
		// Token: 0x1700068E RID: 1678
		// (get) Token: 0x06001727 RID: 5927 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06001728 RID: 5928 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700068E")]
		[Attribute(Name = "XmlElementAttribute", RVA = "0x4C740", Offset = "0x4BB40")]
		public XmlSchemaAnyAttribute AnyAttribute
		{
			[Token(Token = "0x6001727")]
			[Address(RVA = "0x1F1F00", Offset = "0x1F1300", VA = "0x101F1F00")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001728")]
			[Address(RVA = "0x1CE990", Offset = "0x1CDD90", VA = "0x101CE990")]
			set
			{
			}
		}

		// Token: 0x06001729 RID: 5929 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001729")]
		[Address(RVA = "0x279A50", Offset = "0x278E50", VA = "0x10279A50")]
		internal void SetAttributes(XmlSchemaObjectCollection newAttributes)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaSimpleContentRestriction" /> class.</summary>
		// Token: 0x0600172A RID: 5930 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600172A")]
		[Address(RVA = "0x279A60", Offset = "0x278E60", VA = "0x10279A60")]
		public XmlSchemaSimpleContentRestriction()
		{
		}

		// Token: 0x04000C86 RID: 3206
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000C86")]
		private XmlQualifiedName baseTypeName;

		// Token: 0x04000C87 RID: 3207
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000C87")]
		private XmlSchemaSimpleType baseType;

		// Token: 0x04000C88 RID: 3208
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000C88")]
		private XmlSchemaObjectCollection facets;

		// Token: 0x04000C89 RID: 3209
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000C89")]
		private XmlSchemaObjectCollection attributes;

		// Token: 0x04000C8A RID: 3210
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000C8A")]
		private XmlSchemaAnyAttribute anyAttribute;
	}
}
