using System;
using System.Xml.Serialization;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	/// <summary>The base class for all simple types and complex types.</summary>
	// Token: 0x0200025E RID: 606
	[Token(Token = "0x200025E")]
	public class XmlSchemaType : XmlSchemaAnnotated
	{
		/// <summary>Returns an <see cref="T:System.Xml.Schema.XmlSchemaSimpleType" /> that represents the built-in simple type of the simple type that is specified by the qualified name.</summary>
		/// <param name="qualifiedName">The <see cref="T:System.Xml.XmlQualifiedName" /> of the simple type.</param>
		/// <returns>The <see cref="T:System.Xml.Schema.XmlSchemaSimpleType" /> that represents the built-in simple type.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <see cref="T:System.Xml.XmlQualifiedName" /> parameter is <see langword="null" />.</exception>
		// Token: 0x0600174C RID: 5964 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600174C")]
		[Address(RVA = "0x27A550", Offset = "0x279950", VA = "0x1027A550")]
		public static XmlSchemaSimpleType GetBuiltInSimpleType(XmlQualifiedName qualifiedName)
		{
			return null;
		}

		/// <summary>Returns an <see cref="T:System.Xml.Schema.XmlSchemaSimpleType" /> that represents the built-in simple type of the specified simple type.</summary>
		/// <param name="typeCode">One of the <see cref="T:System.Xml.Schema.XmlTypeCode" /> values representing the simple type.</param>
		/// <returns>The <see cref="T:System.Xml.Schema.XmlSchemaSimpleType" /> that represents the built-in simple type.</returns>
		// Token: 0x0600174D RID: 5965 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600174D")]
		[Address(RVA = "0x27A500", Offset = "0x279900", VA = "0x1027A500")]
		public static XmlSchemaSimpleType GetBuiltInSimpleType(XmlTypeCode typeCode)
		{
			return null;
		}

		/// <summary>Returns an <see cref="T:System.Xml.Schema.XmlSchemaComplexType" /> that represents the built-in complex type of the complex type specified by qualified name.</summary>
		/// <param name="qualifiedName">The <see cref="T:System.Xml.XmlQualifiedName" /> of the complex type.</param>
		/// <returns>The <see cref="T:System.Xml.Schema.XmlSchemaComplexType" /> that represents the built-in complex type.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <see cref="T:System.Xml.XmlQualifiedName" /> parameter is <see langword="null" />.</exception>
		// Token: 0x0600174E RID: 5966 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600174E")]
		[Address(RVA = "0x27A330", Offset = "0x279730", VA = "0x1027A330")]
		public static XmlSchemaComplexType GetBuiltInComplexType(XmlQualifiedName qualifiedName)
		{
			return null;
		}

		/// <summary>Gets or sets the name of the type.</summary>
		/// <returns>The name of the type.</returns>
		// Token: 0x1700069C RID: 1692
		// (get) Token: 0x0600174F RID: 5967 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06001750 RID: 5968 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700069C")]
		[Attribute(Name = "XmlAttributeAttribute", RVA = "0x27F0", Offset = "0x1BF0")]
		public string Name
		{
			[Token(Token = "0x600174F")]
			[Address(RVA = "0x1CA1B0", Offset = "0x1C95B0", VA = "0x101CA1B0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001750")]
			[Address(RVA = "0x1CA1C0", Offset = "0x1C95C0", VA = "0x101CA1C0")]
			set
			{
			}
		}

		/// <summary>Gets or sets the final attribute of the type derivation that indicates if further derivations are allowed.</summary>
		/// <returns>One of the valid <see cref="T:System.Xml.Schema.XmlSchemaDerivationMethod" /> values. The default is <see cref="F:System.Xml.Schema.XmlSchemaDerivationMethod.None" />.</returns>
		// Token: 0x1700069D RID: 1693
		// (get) Token: 0x06001751 RID: 5969 RVA: 0x00009CD8 File Offset: 0x00007ED8
		// (set) Token: 0x06001752 RID: 5970 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700069D")]
		[Attribute(Name = "XmlAttributeAttribute", RVA = "0x28A0", Offset = "0x1CA0")]
		[Attribute(Name = "DefaultValueAttribute", RVA = "0x28A0", Offset = "0x1CA0")]
		public XmlSchemaDerivationMethod Final
		{
			[Token(Token = "0x6001751")]
			[Address(RVA = "0x1EC130", Offset = "0x1EB530", VA = "0x101EC130")]
			get
			{
				return XmlSchemaDerivationMethod.Empty;
			}
			[Token(Token = "0x6001752")]
			[Address(RVA = "0x2799B0", Offset = "0x278DB0", VA = "0x102799B0")]
			set
			{
			}
		}

		/// <summary>Gets the qualified name for the type built from the <see langword="Name" /> attribute of this type. This is a post-schema-compilation property.</summary>
		/// <returns>The <see cref="T:System.Xml.XmlQualifiedName" /> for the type built from the <see langword="Name" /> attribute of this type.</returns>
		// Token: 0x1700069E RID: 1694
		// (get) Token: 0x06001753 RID: 5971 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700069E")]
		[XmlIgnore]
		public XmlQualifiedName QualifiedName
		{
			[Token(Token = "0x6001753")]
			[Address(RVA = "0x27A860", Offset = "0x279C60", VA = "0x1027A860")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the post-compilation value of the <see cref="P:System.Xml.Schema.XmlSchemaType.Final" /> property.</summary>
		/// <returns>The post-compilation value of the <see cref="P:System.Xml.Schema.XmlSchemaType.Final" /> property. The default is the <see langword="finalDefault" /> attribute value of the <see langword="schema" /> element.</returns>
		// Token: 0x1700069F RID: 1695
		// (get) Token: 0x06001754 RID: 5972 RVA: 0x00009CF0 File Offset: 0x00007EF0
		[Token(Token = "0x1700069F")]
		[XmlIgnore]
		public XmlSchemaDerivationMethod FinalResolved
		{
			[Token(Token = "0x6001754")]
			[Address(RVA = "0x1EC0C0", Offset = "0x1EB4C0", VA = "0x101EC0C0")]
			get
			{
				return XmlSchemaDerivationMethod.Empty;
			}
		}

		/// <summary>Gets the post-compilation value for the base type of this schema type.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSchemaType" /> object representing the base type of this schema type.</returns>
		// Token: 0x170006A0 RID: 1696
		// (get) Token: 0x06001755 RID: 5973 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170006A0")]
		[XmlIgnore]
		public XmlSchemaType BaseXmlSchemaType
		{
			[Token(Token = "0x6001755")]
			[Address(RVA = "0x1CE970", Offset = "0x1CDD70", VA = "0x101CE970")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the post-compilation information on how this element was derived from its base type.</summary>
		/// <returns>One of the valid <see cref="T:System.Xml.Schema.XmlSchemaDerivationMethod" /> values.</returns>
		// Token: 0x170006A1 RID: 1697
		// (get) Token: 0x06001756 RID: 5974 RVA: 0x00009D08 File Offset: 0x00007F08
		[Token(Token = "0x170006A1")]
		[XmlIgnore]
		public XmlSchemaDerivationMethod DerivedBy
		{
			[Token(Token = "0x6001756")]
			[Address(RVA = "0x1CE980", Offset = "0x1CDD80", VA = "0x101CE980")]
			get
			{
				return XmlSchemaDerivationMethod.Empty;
			}
		}

		/// <summary>Gets the post-compilation value for the data type of the complex type.</summary>
		/// <returns>The <see cref="T:System.Xml.Schema.XmlSchemaDatatype" /> post-schema-compilation value.</returns>
		// Token: 0x170006A2 RID: 1698
		// (get) Token: 0x06001757 RID: 5975 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170006A2")]
		[XmlIgnore]
		public XmlSchemaDatatype Datatype
		{
			[Token(Token = "0x6001757")]
			[Address(RVA = "0x1F1F00", Offset = "0x1F1300", VA = "0x101F1F00")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets a value indicating if this type has a mixed content model. This property is only valid in a complex type.</summary>
		/// <returns>
		///     <see langword="true" /> if the type has a mixed content model; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x170006A3 RID: 1699
		// (get) Token: 0x06001758 RID: 5976 RVA: 0x00009D20 File Offset: 0x00007F20
		// (set) Token: 0x06001759 RID: 5977 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170006A3")]
		[XmlIgnore]
		public virtual bool IsMixed
		{
			[Token(Token = "0x6001758")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "14")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6001759")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "15")]
			set
			{
			}
		}

		/// <summary>Gets the <see cref="T:System.Xml.Schema.XmlTypeCode" /> of the type.</summary>
		/// <returns>One of the <see cref="T:System.Xml.Schema.XmlTypeCode" /> values.</returns>
		// Token: 0x170006A4 RID: 1700
		// (get) Token: 0x0600175A RID: 5978 RVA: 0x00009D38 File Offset: 0x00007F38
		[Token(Token = "0x170006A4")]
		[XmlIgnore]
		public XmlTypeCode TypeCode
		{
			[Token(Token = "0x600175A")]
			[Address(RVA = "0x27A880", Offset = "0x279C80", VA = "0x1027A880")]
			get
			{
				return XmlTypeCode.None;
			}
		}

		// Token: 0x170006A5 RID: 1701
		// (get) Token: 0x0600175B RID: 5979 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170006A5")]
		[XmlIgnore]
		internal XmlValueConverter ValueConverter
		{
			[Token(Token = "0x600175B")]
			[Address(RVA = "0x27A940", Offset = "0x279D40", VA = "0x1027A940")]
			get
			{
				return null;
			}
		}

		// Token: 0x170006A6 RID: 1702
		// (get) Token: 0x0600175C RID: 5980 RVA: 0x00009D50 File Offset: 0x00007F50
		[Token(Token = "0x170006A6")]
		internal XmlSchemaContentType SchemaContentType
		{
			[Token(Token = "0x600175C")]
			[Address(RVA = "0x1DD370", Offset = "0x1DC770", VA = "0x101DD370")]
			get
			{
				return XmlSchemaContentType.TextOnly;
			}
		}

		// Token: 0x0600175D RID: 5981 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600175D")]
		[Address(RVA = "0x27A820", Offset = "0x279C20", VA = "0x1027A820")]
		internal void SetQualifiedName(XmlQualifiedName value)
		{
		}

		// Token: 0x0600175E RID: 5982 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600175E")]
		[Address(RVA = "0x1DD470", Offset = "0x1DC870", VA = "0x101DD470")]
		internal void SetFinalResolved(XmlSchemaDerivationMethod value)
		{
		}

		// Token: 0x0600175F RID: 5983 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600175F")]
		[Address(RVA = "0x279A50", Offset = "0x278E50", VA = "0x10279A50")]
		internal void SetBaseSchemaType(XmlSchemaType value)
		{
		}

		// Token: 0x06001760 RID: 5984 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001760")]
		[Address(RVA = "0x1AC4C0", Offset = "0x1AB8C0", VA = "0x101AC4C0")]
		internal void SetDerivedBy(XmlSchemaDerivationMethod value)
		{
		}

		// Token: 0x06001761 RID: 5985 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001761")]
		[Address(RVA = "0x1CE990", Offset = "0x1CDD90", VA = "0x101CE990")]
		internal void SetDatatype(XmlSchemaDatatype value)
		{
		}

		// Token: 0x170006A7 RID: 1703
		// (get) Token: 0x06001762 RID: 5986 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06001763 RID: 5987 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170006A7")]
		internal SchemaElementDecl ElementDecl
		{
			[Token(Token = "0x6001762")]
			[Address(RVA = "0x27A840", Offset = "0x279C40", VA = "0x1027A840")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001763")]
			[Address(RVA = "0x27A9B0", Offset = "0x279DB0", VA = "0x1027A9B0")]
			set
			{
			}
		}

		// Token: 0x170006A8 RID: 1704
		// (get) Token: 0x06001764 RID: 5988 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06001765 RID: 5989 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170006A8")]
		[XmlIgnore]
		internal XmlSchemaType Redefined
		{
			[Token(Token = "0x6001764")]
			[Address(RVA = "0x1DD360", Offset = "0x1DC760", VA = "0x101DD360")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001765")]
			[Address(RVA = "0x1DD4C0", Offset = "0x1DC8C0", VA = "0x101DD4C0")]
			set
			{
			}
		}

		// Token: 0x06001766 RID: 5990 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001766")]
		[Address(RVA = "0x1DD4D0", Offset = "0x1DC8D0", VA = "0x101DD4D0")]
		internal void SetContentType(XmlSchemaContentType value)
		{
		}

		/// <summary>Returns a value indicating if the derived schema type specified is derived from the base schema type specified</summary>
		/// <param name="derivedType">The derived <see cref="T:System.Xml.Schema.XmlSchemaType" /> to test.</param>
		/// <param name="baseType">The base <see cref="T:System.Xml.Schema.XmlSchemaType" /> to test the derived <see cref="T:System.Xml.Schema.XmlSchemaType" /> against.</param>
		/// <param name="except">One of the <see cref="T:System.Xml.Schema.XmlSchemaDerivationMethod" /> values representing a type derivation method to exclude from testing.</param>
		/// <returns>
		///     <see langword="true" /> if the derived type is derived from the base type; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001767 RID: 5991 RVA: 0x00009D68 File Offset: 0x00007F68
		[Token(Token = "0x6001767")]
		[Address(RVA = "0x27A6C0", Offset = "0x279AC0", VA = "0x1027A6C0")]
		public static bool IsDerivedFrom(XmlSchemaType derivedType, XmlSchemaType baseType, XmlSchemaDerivationMethod except)
		{
			return default(bool);
		}

		// Token: 0x06001768 RID: 5992 RVA: 0x00009D80 File Offset: 0x00007F80
		[Token(Token = "0x6001768")]
		[Address(RVA = "0x27A600", Offset = "0x279A00", VA = "0x1027A600")]
		internal static bool IsDerivedFromDatatype(XmlSchemaDatatype derivedDataType, XmlSchemaDatatype baseDataType, XmlSchemaDerivationMethod except)
		{
			return default(bool);
		}

		// Token: 0x170006A9 RID: 1705
		// (get) Token: 0x06001769 RID: 5993 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600176A RID: 5994 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170006A9")]
		[XmlIgnore]
		internal override string NameAttribute
		{
			[Token(Token = "0x6001769")]
			[Address(RVA = "0x1CA1B0", Offset = "0x1C95B0", VA = "0x101CA1B0", Slot = "11")]
			get
			{
				return null;
			}
			[Token(Token = "0x600176A")]
			[Address(RVA = "0x1CA1C0", Offset = "0x1C95C0", VA = "0x101CA1C0", Slot = "12")]
			set
			{
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaType" /> class.</summary>
		// Token: 0x0600176B RID: 5995 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600176B")]
		[Address(RVA = "0x27A160", Offset = "0x279560", VA = "0x1027A160")]
		public XmlSchemaType()
		{
		}

		// Token: 0x04000C98 RID: 3224
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000C98")]
		private string name;

		// Token: 0x04000C99 RID: 3225
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000C99")]
		private XmlSchemaDerivationMethod final;

		// Token: 0x04000C9A RID: 3226
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000C9A")]
		private XmlSchemaDerivationMethod derivedBy;

		// Token: 0x04000C9B RID: 3227
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000C9B")]
		private XmlSchemaType baseSchemaType;

		// Token: 0x04000C9C RID: 3228
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000C9C")]
		private XmlSchemaDatatype datatype;

		// Token: 0x04000C9D RID: 3229
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000C9D")]
		private XmlSchemaDerivationMethod finalResolved;

		// Token: 0x04000C9E RID: 3230
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000C9E")]
		private SchemaElementDecl elementDecl;

		// Token: 0x04000C9F RID: 3231
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000C9F")]
		private XmlQualifiedName qname;

		// Token: 0x04000CA0 RID: 3232
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x4000CA0")]
		private XmlSchemaType redefined;

		// Token: 0x04000CA1 RID: 3233
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000CA1")]
		private XmlSchemaContentType contentType;
	}
}
