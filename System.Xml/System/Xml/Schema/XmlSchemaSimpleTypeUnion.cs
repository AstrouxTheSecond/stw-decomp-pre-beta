using System;
using System.Xml.Serialization;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	/// <summary>Represents the <see langword="union" /> element for simple types from XML Schema as specified by the World Wide Web Consortium (W3C). A <see langword="union" /> datatype can be used to specify the content of a <see langword="simpleType" />. The value of the <see langword="simpleType" /> element must be any one of a set of alternative datatypes specified in the union. Union types are always derived types and must comprise at least two alternative datatypes.</summary>
	// Token: 0x0200025B RID: 603
	[Token(Token = "0x200025B")]
	public class XmlSchemaSimpleTypeUnion : XmlSchemaSimpleTypeContent
	{
		/// <summary>Gets the collection of base types.</summary>
		/// <returns>The collection of simple type base values.</returns>
		// Token: 0x17000696 RID: 1686
		// (get) Token: 0x0600173F RID: 5951 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000696")]
		public XmlSchemaObjectCollection BaseTypes
		{
			[Token(Token = "0x600173F")]
			[Address(RVA = "0x1CA1B0", Offset = "0x1C95B0", VA = "0x101CA1B0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the array of qualified member names of built-in data types or <see langword="simpleType" /> elements defined in this schema (or another schema indicated by the specified namespace).</summary>
		/// <returns>An array that consists of a list of members of built-in data types or simple types.</returns>
		// Token: 0x17000697 RID: 1687
		// (get) Token: 0x06001740 RID: 5952 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06001741 RID: 5953 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000697")]
		[Attribute(Name = "XmlAttributeAttribute", RVA = "0x24E0", Offset = "0x18E0")]
		public XmlQualifiedName[] MemberTypes
		{
			[Token(Token = "0x6001740")]
			[Address(RVA = "0x1EC130", Offset = "0x1EB530", VA = "0x101EC130")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001741")]
			[Address(RVA = "0x2799B0", Offset = "0x278DB0", VA = "0x102799B0")]
			set
			{
			}
		}

		/// <summary>Gets an array of <see cref="T:System.Xml.Schema.XmlSchemaSimpleType" /> objects representing the type of the <see langword="simpleType" /> element based on the <see cref="P:System.Xml.Schema.XmlSchemaSimpleTypeUnion.BaseTypes" /> and <see cref="P:System.Xml.Schema.XmlSchemaSimpleTypeUnion.MemberTypes" /> values of the simple type.</summary>
		/// <returns>An array of <see cref="T:System.Xml.Schema.XmlSchemaSimpleType" /> objects representing the type of the <see langword="simpleType" /> element.</returns>
		// Token: 0x17000698 RID: 1688
		// (get) Token: 0x06001742 RID: 5954 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000698")]
		[XmlIgnore]
		public XmlSchemaSimpleType[] BaseMemberTypes
		{
			[Token(Token = "0x6001742")]
			[Address(RVA = "0x1CE980", Offset = "0x1CDD80", VA = "0x101CE980")]
			get
			{
				return null;
			}
		}

		// Token: 0x06001743 RID: 5955 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001743")]
		[Address(RVA = "0x1AC4C0", Offset = "0x1AB8C0", VA = "0x101AC4C0")]
		internal void SetBaseMemberTypes(XmlSchemaSimpleType[] baseMemberTypes)
		{
		}

		// Token: 0x06001744 RID: 5956 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001744")]
		[Address(RVA = "0x279EC0", Offset = "0x2792C0", VA = "0x10279EC0", Slot = "13")]
		internal override XmlSchemaObject Clone()
		{
			return null;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaSimpleTypeUnion" /> class.</summary>
		// Token: 0x06001745 RID: 5957 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001745")]
		[Address(RVA = "0x27A020", Offset = "0x279420", VA = "0x1027A020")]
		public XmlSchemaSimpleTypeUnion()
		{
		}

		// Token: 0x04000C92 RID: 3218
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000C92")]
		private XmlSchemaObjectCollection baseTypes;

		// Token: 0x04000C93 RID: 3219
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000C93")]
		private XmlQualifiedName[] memberTypes;

		// Token: 0x04000C94 RID: 3220
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000C94")]
		private XmlSchemaSimpleType[] baseMemberTypes;
	}
}
