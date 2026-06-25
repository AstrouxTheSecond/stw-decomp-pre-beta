using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	/// <summary>Represents the <see langword="restriction" /> element for simple types from XML Schema as specified by the World Wide Web Consortium (W3C). This class can be used restricting <see langword="simpleType" /> element.</summary>
	// Token: 0x0200025A RID: 602
	[Token(Token = "0x200025A")]
	public class XmlSchemaSimpleTypeRestriction : XmlSchemaSimpleTypeContent
	{
		/// <summary>Gets or sets the name of the qualified base type.</summary>
		/// <returns>The qualified name of the simple type restriction base type.</returns>
		// Token: 0x17000693 RID: 1683
		// (get) Token: 0x06001738 RID: 5944 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06001739 RID: 5945 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000693")]
		[Attribute(Name = "XmlAttributeAttribute", RVA = "0x4D080", Offset = "0x4C480")]
		public XmlQualifiedName BaseTypeName
		{
			[Token(Token = "0x6001738")]
			[Address(RVA = "0x1CA1B0", Offset = "0x1C95B0", VA = "0x101CA1B0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001739")]
			[Address(RVA = "0x279E30", Offset = "0x279230", VA = "0x10279E30")]
			set
			{
			}
		}

		/// <summary>Gets or sets information on the base type.</summary>
		/// <returns>The base type for the <see langword="simpleType" /> element.</returns>
		// Token: 0x17000694 RID: 1684
		// (get) Token: 0x0600173A RID: 5946 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600173B RID: 5947 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000694")]
		public XmlSchemaSimpleType BaseType
		{
			[Token(Token = "0x600173A")]
			[Address(RVA = "0x1EC130", Offset = "0x1EB530", VA = "0x101EC130")]
			get
			{
				return null;
			}
			[Token(Token = "0x600173B")]
			[Address(RVA = "0x2799B0", Offset = "0x278DB0", VA = "0x102799B0")]
			set
			{
			}
		}

		/// <summary>Gets or sets an Xml Schema facet. </summary>
		/// <returns>One of the following facet classes:
		///     <see cref="T:System.Xml.Schema.XmlSchemaLengthFacet" />, <see cref="T:System.Xml.Schema.XmlSchemaMinLengthFacet" />, <see cref="T:System.Xml.Schema.XmlSchemaMaxLengthFacet" />, <see cref="T:System.Xml.Schema.XmlSchemaPatternFacet" />, <see cref="T:System.Xml.Schema.XmlSchemaEnumerationFacet" />, <see cref="T:System.Xml.Schema.XmlSchemaMaxInclusiveFacet" />, <see cref="T:System.Xml.Schema.XmlSchemaMaxExclusiveFacet" />, <see cref="T:System.Xml.Schema.XmlSchemaMinInclusiveFacet" />, <see cref="T:System.Xml.Schema.XmlSchemaMinExclusiveFacet" />, <see cref="T:System.Xml.Schema.XmlSchemaFractionDigitsFacet" />, <see cref="T:System.Xml.Schema.XmlSchemaTotalDigitsFacet" />, <see cref="T:System.Xml.Schema.XmlSchemaWhiteSpaceFacet" />.</returns>
		// Token: 0x17000695 RID: 1685
		// (get) Token: 0x0600173C RID: 5948 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000695")]
		public XmlSchemaObjectCollection Facets
		{
			[Token(Token = "0x600173C")]
			[Address(RVA = "0x1CE980", Offset = "0x1CDD80", VA = "0x101CE980")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600173D RID: 5949 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600173D")]
		[Address(RVA = "0x279D10", Offset = "0x279110", VA = "0x10279D10", Slot = "13")]
		internal override XmlSchemaObject Clone()
		{
			return null;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaSimpleTypeRestriction" /> class.</summary>
		// Token: 0x0600173E RID: 5950 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600173E")]
		[Address(RVA = "0x279DB0", Offset = "0x2791B0", VA = "0x10279DB0")]
		public XmlSchemaSimpleTypeRestriction()
		{
		}

		// Token: 0x04000C8F RID: 3215
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000C8F")]
		private XmlQualifiedName baseTypeName;

		// Token: 0x04000C90 RID: 3216
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000C90")]
		private XmlSchemaSimpleType baseType;

		// Token: 0x04000C91 RID: 3217
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000C91")]
		private XmlSchemaObjectCollection facets;
	}
}
