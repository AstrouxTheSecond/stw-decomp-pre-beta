using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	/// <summary>The <see cref="T:System.Xml.Schema.XmlSchemaDatatype" /> class is an abstract class for mapping XML Schema definition language (XSD) types to Common Language Runtime (CLR) types.</summary>
	// Token: 0x02000223 RID: 547
	[Token(Token = "0x2000223")]
	public abstract class XmlSchemaDatatype
	{
		/// <summary>When overridden in a derived class, gets the Common Language Runtime (CLR) type of the item.</summary>
		/// <returns>The Common Language Runtime (CLR) type of the item.</returns>
		// Token: 0x170005FD RID: 1533
		// (get) Token: 0x060015A5 RID: 5541
		[Token(Token = "0x170005FD")]
		public abstract Type ValueType { [Token(Token = "0x60015A5")] [Address(Slot = "4")] get; }

		/// <summary>When overridden in a derived class, gets the type for the <see langword="string" /> as specified in the World Wide Web Consortium (W3C) XML 1.0 specification.</summary>
		/// <returns>An <see cref="T:System.Xml.XmlTokenizedType" /> value for the <see langword="string" />.</returns>
		// Token: 0x170005FE RID: 1534
		// (get) Token: 0x060015A6 RID: 5542
		[Token(Token = "0x170005FE")]
		public abstract XmlTokenizedType TokenizedType { [Token(Token = "0x60015A6")] [Address(Slot = "5")] get; }

		/// <summary>When overridden in a derived class, validates the <see langword="string" /> specified against a built-in or user-defined simple type.</summary>
		/// <param name="s">The <see langword="string" /> to validate against the simple type.</param>
		/// <param name="nameTable">The <see cref="T:System.Xml.XmlNameTable" /> to use for atomization while parsing the <see langword="string" /> if this <see cref="T:System.Xml.Schema.XmlSchemaDatatype" /> object represents the xs:NCName type. </param>
		/// <param name="nsmgr">The <see cref="T:System.Xml.IXmlNamespaceResolver" /> object to use while parsing the <see langword="string" /> if this <see cref="T:System.Xml.Schema.XmlSchemaDatatype" /> object represents the xs:QName type.</param>
		/// <returns>An <see cref="T:System.Object" /> that can be cast safely to the type returned by the <see cref="P:System.Xml.Schema.XmlSchemaDatatype.ValueType" /> property.</returns>
		/// <exception cref="T:System.Xml.Schema.XmlSchemaValidationException">The input value is not a valid instance of this W3C XML Schema type.</exception>
		/// <exception cref="T:System.ArgumentNullException">The value to parse cannot be <see langword="null" />.</exception>
		// Token: 0x060015A7 RID: 5543
		[Token(Token = "0x60015A7")]
		[Address(Slot = "6")]
		public abstract object ParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr);

		/// <summary>Gets the <see cref="T:System.Xml.Schema.XmlSchemaDatatypeVariety" /> value for the simple type.</summary>
		/// <returns>The <see cref="T:System.Xml.Schema.XmlSchemaDatatypeVariety" /> value for the simple type.</returns>
		// Token: 0x170005FF RID: 1535
		// (get) Token: 0x060015A8 RID: 5544 RVA: 0x00009810 File Offset: 0x00007A10
		[Token(Token = "0x170005FF")]
		public virtual XmlSchemaDatatypeVariety Variety
		{
			[Token(Token = "0x60015A8")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "7")]
			get
			{
				return XmlSchemaDatatypeVariety.Atomic;
			}
		}

		/// <summary>Gets the <see cref="T:System.Xml.Schema.XmlTypeCode" /> value for the simple type.</summary>
		/// <returns>The <see cref="T:System.Xml.Schema.XmlTypeCode" /> value for the simple type.</returns>
		// Token: 0x17000600 RID: 1536
		// (get) Token: 0x060015A9 RID: 5545 RVA: 0x00009828 File Offset: 0x00007A28
		[Token(Token = "0x17000600")]
		public virtual XmlTypeCode TypeCode
		{
			[Token(Token = "0x60015A9")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "8")]
			get
			{
				return XmlTypeCode.None;
			}
		}

		/// <summary>The <see cref="M:System.Xml.Schema.XmlSchemaDatatype.IsDerivedFrom(System.Xml.Schema.XmlSchemaDatatype)" /> method always returns <see langword="false" />.</summary>
		/// <param name="datatype">The <see cref="T:System.Xml.Schema.XmlSchemaDatatype" />.</param>
		/// <returns>Always returns <see langword="false" />.</returns>
		// Token: 0x060015AA RID: 5546 RVA: 0x00009840 File Offset: 0x00007A40
		[Token(Token = "0x60015AA")]
		[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "9")]
		public virtual bool IsDerivedFrom(XmlSchemaDatatype datatype)
		{
			return default(bool);
		}

		// Token: 0x17000601 RID: 1537
		// (get) Token: 0x060015AB RID: 5547
		[Token(Token = "0x17000601")]
		internal abstract bool HasLexicalFacets { [Token(Token = "0x60015AB")] [Address(Slot = "10")] get; }

		// Token: 0x17000602 RID: 1538
		// (get) Token: 0x060015AC RID: 5548
		[Token(Token = "0x17000602")]
		internal abstract bool HasValueFacets { [Token(Token = "0x60015AC")] [Address(Slot = "11")] get; }

		// Token: 0x17000603 RID: 1539
		// (get) Token: 0x060015AD RID: 5549
		[Token(Token = "0x17000603")]
		internal abstract XmlValueConverter ValueConverter { [Token(Token = "0x60015AD")] [Address(Slot = "12")] get; }

		// Token: 0x17000604 RID: 1540
		// (get) Token: 0x060015AE RID: 5550
		[Token(Token = "0x17000604")]
		internal abstract RestrictionFacets Restriction { [Token(Token = "0x60015AE")] [Address(Slot = "13")] get; }

		// Token: 0x060015AF RID: 5551
		[Token(Token = "0x60015AF")]
		[Address(Slot = "14")]
		internal abstract int Compare(object value1, object value2);

		// Token: 0x060015B0 RID: 5552
		[Token(Token = "0x60015B0")]
		[Address(Slot = "15")]
		internal abstract object ParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, bool createAtomicValue);

		// Token: 0x060015B1 RID: 5553
		[Token(Token = "0x60015B1")]
		[Address(Slot = "16")]
		internal abstract Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue);

		// Token: 0x060015B2 RID: 5554
		[Token(Token = "0x60015B2")]
		[Address(Slot = "17")]
		internal abstract Exception TryParseValue(object value, XmlNameTable nameTable, IXmlNamespaceResolver namespaceResolver, out object typedValue);

		// Token: 0x17000605 RID: 1541
		// (get) Token: 0x060015B3 RID: 5555
		[Token(Token = "0x17000605")]
		internal abstract FacetsChecker FacetsChecker { [Token(Token = "0x60015B3")] [Address(Slot = "18")] get; }

		// Token: 0x17000606 RID: 1542
		// (get) Token: 0x060015B4 RID: 5556
		[Token(Token = "0x17000606")]
		internal abstract XmlSchemaWhiteSpace BuiltInWhitespaceFacet { [Token(Token = "0x60015B4")] [Address(Slot = "19")] get; }

		// Token: 0x060015B5 RID: 5557
		[Token(Token = "0x60015B5")]
		[Address(Slot = "20")]
		internal abstract XmlSchemaDatatype DeriveByRestriction(XmlSchemaObjectCollection facets, XmlNameTable nameTable, XmlSchemaType schemaType);

		// Token: 0x060015B6 RID: 5558
		[Token(Token = "0x60015B6")]
		[Address(Slot = "21")]
		internal abstract XmlSchemaDatatype DeriveByList(XmlSchemaType schemaType);

		// Token: 0x060015B7 RID: 5559
		[Token(Token = "0x60015B7")]
		[Address(Slot = "22")]
		internal abstract void VerifySchemaValid(XmlSchemaObjectTable notations, XmlSchemaObject caller);

		// Token: 0x060015B8 RID: 5560
		[Token(Token = "0x60015B8")]
		[Address(Slot = "23")]
		internal abstract bool IsEqual(object o1, object o2);

		// Token: 0x060015B9 RID: 5561
		[Token(Token = "0x60015B9")]
		[Address(Slot = "24")]
		internal abstract bool IsComparable(XmlSchemaDatatype dtype);

		// Token: 0x17000607 RID: 1543
		// (get) Token: 0x060015BA RID: 5562 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000607")]
		internal string TypeCodeString
		{
			[Token(Token = "0x60015BA")]
			[Address(RVA = "0x4A6D40", Offset = "0x4A6140", VA = "0x104A6D40")]
			get
			{
				return null;
			}
		}

		// Token: 0x060015BB RID: 5563 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60015BB")]
		[Address(RVA = "0x4A6960", Offset = "0x4A5D60", VA = "0x104A6960")]
		internal string TypeCodeToString(XmlTypeCode typeCode)
		{
			return null;
		}

		// Token: 0x060015BC RID: 5564 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60015BC")]
		[Address(RVA = "0x4A6430", Offset = "0x4A5830", VA = "0x104A6430")]
		internal static string ConcatenatedToString(object value)
		{
			return null;
		}

		// Token: 0x060015BD RID: 5565 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60015BD")]
		[Address(RVA = "0x4A6910", Offset = "0x4A5D10", VA = "0x104A6910")]
		internal static XmlSchemaDatatype FromXmlTokenizedType(XmlTokenizedType token)
		{
			return null;
		}

		// Token: 0x060015BE RID: 5566 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60015BE")]
		[Address(RVA = "0x4A68C0", Offset = "0x4A5CC0", VA = "0x104A68C0")]
		internal static XmlSchemaDatatype FromXmlTokenizedTypeXsd(XmlTokenizedType token)
		{
			return null;
		}

		// Token: 0x060015BF RID: 5567 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60015BF")]
		[Address(RVA = "0x4A6870", Offset = "0x4A5C70", VA = "0x104A6870")]
		internal static XmlSchemaDatatype FromXdrName(string name)
		{
			return null;
		}

		// Token: 0x060015C0 RID: 5568 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60015C0")]
		[Address(RVA = "0x4A6820", Offset = "0x4A5C20", VA = "0x104A6820")]
		internal static XmlSchemaDatatype DeriveByUnion(XmlSchemaSimpleType[] types, XmlSchemaType schemaType)
		{
			return null;
		}

		// Token: 0x060015C1 RID: 5569 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60015C1")]
		[Address(RVA = "0x4A6BE0", Offset = "0x4A5FE0", VA = "0x104A6BE0")]
		internal static string XdrCanonizeUri(string uri, XmlNameTable nameTable, SchemaNames schemaNames)
		{
			return null;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaDatatype" /> class.</summary>
		// Token: 0x060015C2 RID: 5570 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60015C2")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		protected XmlSchemaDatatype()
		{
		}
	}
}
