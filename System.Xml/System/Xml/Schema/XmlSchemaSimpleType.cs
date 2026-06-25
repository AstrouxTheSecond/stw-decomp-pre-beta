using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	/// <summary>Represents the <see langword="simpleType" /> element for simple content from XML Schema as specified by the World Wide Web Consortium (W3C). This class defines a simple type. Simple types can specify information and constraints for the value of attributes or elements with text-only content.</summary>
	// Token: 0x02000257 RID: 599
	[Token(Token = "0x2000257")]
	public class XmlSchemaSimpleType : XmlSchemaType
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaSimpleType" /> class.</summary>
		// Token: 0x0600172B RID: 5931 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600172B")]
		[Address(RVA = "0x27A160", Offset = "0x279560", VA = "0x1027A160")]
		public XmlSchemaSimpleType()
		{
		}

		/// <summary>Gets or sets one of <see cref="T:System.Xml.Schema.XmlSchemaSimpleTypeUnion" />, <see cref="T:System.Xml.Schema.XmlSchemaSimpleTypeList" />, or <see cref="T:System.Xml.Schema.XmlSchemaSimpleTypeRestriction" />.</summary>
		/// <returns>One of <see langword="XmlSchemaSimpleTypeUnion" />, <see langword="XmlSchemaSimpleTypeList" />, or <see langword="XmlSchemaSimpleTypeRestriction" />.</returns>
		// Token: 0x1700068F RID: 1679
		// (get) Token: 0x0600172C RID: 5932 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600172D RID: 5933 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700068F")]
		public XmlSchemaSimpleTypeContent Content
		{
			[Token(Token = "0x600172C")]
			[Address(RVA = "0x1DD420", Offset = "0x1DC820", VA = "0x101DD420")]
			get
			{
				return null;
			}
			[Token(Token = "0x600172D")]
			[Address(RVA = "0x1DD480", Offset = "0x1DC880", VA = "0x101DD480")]
			set
			{
			}
		}

		// Token: 0x0600172E RID: 5934 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600172E")]
		[Address(RVA = "0x27A080", Offset = "0x279480", VA = "0x1027A080", Slot = "13")]
		internal override XmlSchemaObject Clone()
		{
			return null;
		}

		// Token: 0x04000C8B RID: 3211
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x4000C8B")]
		private XmlSchemaSimpleTypeContent content;
	}
}
