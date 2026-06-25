using System;
using System.Xml.Serialization;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	/// <summary>Represents the <see langword="list" /> element from XML Schema as specified by the World Wide Web Consortium (W3C). This class can be used to define a <see langword="simpleType" /> element as a list of values of a specified data type.</summary>
	// Token: 0x02000259 RID: 601
	[Token(Token = "0x2000259")]
	public class XmlSchemaSimpleTypeList : XmlSchemaSimpleTypeContent
	{
		/// <summary>Gets or sets the name of a built-in data type or <see langword="simpleType" /> element defined in this schema (or another schema indicated by the specified namespace).</summary>
		/// <returns>The type name of the simple type list.</returns>
		// Token: 0x17000690 RID: 1680
		// (get) Token: 0x06001730 RID: 5936 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06001731 RID: 5937 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000690")]
		[Attribute(Name = "XmlAttributeAttribute", RVA = "0x553B0", Offset = "0x547B0")]
		public XmlQualifiedName ItemTypeName
		{
			[Token(Token = "0x6001730")]
			[Address(RVA = "0x1CA1B0", Offset = "0x1C95B0", VA = "0x101CA1B0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001731")]
			[Address(RVA = "0x279C80", Offset = "0x279080", VA = "0x10279C80")]
			set
			{
			}
		}

		/// <summary>Gets or sets the <see langword="simpleType" /> element that is derived from the type specified by the base value.</summary>
		/// <returns>The item type for the simple type element.</returns>
		// Token: 0x17000691 RID: 1681
		// (get) Token: 0x06001732 RID: 5938 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06001733 RID: 5939 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000691")]
		public XmlSchemaSimpleType ItemType
		{
			[Token(Token = "0x6001732")]
			[Address(RVA = "0x1EC130", Offset = "0x1EB530", VA = "0x101EC130")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001733")]
			[Address(RVA = "0x2799B0", Offset = "0x278DB0", VA = "0x102799B0")]
			set
			{
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Xml.Schema.XmlSchemaSimpleType" /> representing the type of the <see langword="simpleType" /> element based on the <see cref="P:System.Xml.Schema.XmlSchemaSimpleTypeList.ItemType" /> and <see cref="P:System.Xml.Schema.XmlSchemaSimpleTypeList.ItemTypeName" /> values of the simple type.</summary>
		/// <returns>The <see cref="T:System.Xml.Schema.XmlSchemaSimpleType" /> representing the type of the <see langword="simpleType" /> element.</returns>
		// Token: 0x17000692 RID: 1682
		// (get) Token: 0x06001734 RID: 5940 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06001735 RID: 5941 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000692")]
		[XmlIgnore]
		public XmlSchemaSimpleType BaseItemType
		{
			[Token(Token = "0x6001734")]
			[Address(RVA = "0x1CE980", Offset = "0x1CDD80", VA = "0x101CE980")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001735")]
			[Address(RVA = "0x1AC4C0", Offset = "0x1AB8C0", VA = "0x101AC4C0")]
			set
			{
			}
		}

		// Token: 0x06001736 RID: 5942 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001736")]
		[Address(RVA = "0x279B80", Offset = "0x278F80", VA = "0x10279B80", Slot = "13")]
		internal override XmlSchemaObject Clone()
		{
			return null;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaSimpleTypeList" /> class.</summary>
		// Token: 0x06001737 RID: 5943 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001737")]
		[Address(RVA = "0x279C20", Offset = "0x279020", VA = "0x10279C20")]
		public XmlSchemaSimpleTypeList()
		{
		}

		// Token: 0x04000C8C RID: 3212
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000C8C")]
		private XmlQualifiedName itemTypeName;

		// Token: 0x04000C8D RID: 3213
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000C8D")]
		private XmlSchemaSimpleType itemType;

		// Token: 0x04000C8E RID: 3214
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000C8E")]
		private XmlSchemaSimpleType baseItemType;
	}
}
