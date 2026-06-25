using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	/// <summary>Represents the post-schema-validation infoset of a validated XML node.</summary>
	// Token: 0x02000243 RID: 579
	[Token(Token = "0x2000243")]
	public class XmlSchemaInfo : IXmlSchemaInfo
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaInfo" /> class.</summary>
		// Token: 0x06001667 RID: 5735 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001667")]
		[Address(RVA = "0x4B11B0", Offset = "0x4B05B0", VA = "0x104B11B0")]
		public XmlSchemaInfo()
		{
		}

		// Token: 0x06001668 RID: 5736 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001668")]
		[Address(RVA = "0x4B1160", Offset = "0x4B0560", VA = "0x104B1160")]
		internal XmlSchemaInfo(XmlSchemaValidity validity)
		{
		}

		/// <summary>Gets or sets the <see cref="T:System.Xml.Schema.XmlSchemaValidity" /> value of this validated XML node.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSchemaValidity" /> value.</returns>
		// Token: 0x17000647 RID: 1607
		// (get) Token: 0x06001669 RID: 5737 RVA: 0x000099F0 File Offset: 0x00007BF0
		// (set) Token: 0x0600166A RID: 5738 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000647")]
		public XmlSchemaValidity Validity
		{
			[Token(Token = "0x6001669")]
			[Address(RVA = "0x1A9B00", Offset = "0x1A8F00", VA = "0x101A9B00", Slot = "4")]
			get
			{
				return XmlSchemaValidity.NotKnown;
			}
			[Token(Token = "0x600166A")]
			[Address(RVA = "0x2B0E20", Offset = "0x2B0220", VA = "0x102B0E20")]
			set
			{
			}
		}

		/// <summary>Gets or sets a value indicating if this validated XML node was set as the result of a default being applied during XML Schema Definition Language (XSD) schema validation.</summary>
		/// <returns>A <see langword="bool" /> value.</returns>
		// Token: 0x17000648 RID: 1608
		// (get) Token: 0x0600166B RID: 5739 RVA: 0x00009A08 File Offset: 0x00007C08
		// (set) Token: 0x0600166C RID: 5740 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000648")]
		public bool IsDefault
		{
			[Token(Token = "0x600166B")]
			[Address(RVA = "0x1F1ED0", Offset = "0x1F12D0", VA = "0x101F1ED0", Slot = "5")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x600166C")]
			[Address(RVA = "0x394360", Offset = "0x393760", VA = "0x10394360")]
			set
			{
			}
		}

		/// <summary>Gets or sets a value indicating if the value for this validated XML node is nil.</summary>
		/// <returns>A <see langword="bool" /> value.</returns>
		// Token: 0x17000649 RID: 1609
		// (get) Token: 0x0600166D RID: 5741 RVA: 0x00009A20 File Offset: 0x00007C20
		// (set) Token: 0x0600166E RID: 5742 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000649")]
		public bool IsNil
		{
			[Token(Token = "0x600166D")]
			[Address(RVA = "0x2A2760", Offset = "0x2A1B60", VA = "0x102A2760", Slot = "6")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x600166E")]
			[Address(RVA = "0x4B1290", Offset = "0x4B0690", VA = "0x104B1290")]
			set
			{
			}
		}

		/// <summary>Gets or sets the dynamic schema type for this validated XML node.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSchemaSimpleType" /> object.</returns>
		// Token: 0x1700064A RID: 1610
		// (get) Token: 0x0600166F RID: 5743 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06001670 RID: 5744 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700064A")]
		public XmlSchemaSimpleType MemberType
		{
			[Token(Token = "0x600166F")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10", Slot = "7")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001670")]
			[Address(RVA = "0x211350", Offset = "0x210750", VA = "0x10211350")]
			set
			{
			}
		}

		/// <summary>Gets or sets the static XML Schema Definition Language (XSD) schema type of this validated XML node.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSchemaType" /> object.</returns>
		// Token: 0x1700064B RID: 1611
		// (get) Token: 0x06001671 RID: 5745 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06001672 RID: 5746 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700064B")]
		public XmlSchemaType SchemaType
		{
			[Token(Token = "0x6001671")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570", Slot = "8")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001672")]
			[Address(RVA = "0x4B12E0", Offset = "0x4B06E0", VA = "0x104B12E0")]
			set
			{
			}
		}

		/// <summary>Gets or sets the compiled <see cref="T:System.Xml.Schema.XmlSchemaElement" /> object that corresponds to this validated XML node.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSchemaElement" /> object.</returns>
		// Token: 0x1700064C RID: 1612
		// (get) Token: 0x06001673 RID: 5747 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06001674 RID: 5748 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700064C")]
		public XmlSchemaElement SchemaElement
		{
			[Token(Token = "0x6001673")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "9")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001674")]
			[Address(RVA = "0x4B12C0", Offset = "0x4B06C0", VA = "0x104B12C0")]
			set
			{
			}
		}

		/// <summary>Gets or sets the compiled <see cref="T:System.Xml.Schema.XmlSchemaAttribute" /> object that corresponds to this validated XML node.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSchemaAttribute" /> object.</returns>
		// Token: 0x1700064D RID: 1613
		// (get) Token: 0x06001675 RID: 5749 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06001676 RID: 5750 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700064D")]
		public XmlSchemaAttribute SchemaAttribute
		{
			[Token(Token = "0x6001675")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0", Slot = "10")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001676")]
			[Address(RVA = "0x4B12A0", Offset = "0x4B06A0", VA = "0x104B12A0")]
			set
			{
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Xml.Schema.XmlSchemaContentType" /> object that corresponds to the content type of this validated XML node.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSchemaContentType" /> object.</returns>
		// Token: 0x1700064E RID: 1614
		// (get) Token: 0x06001677 RID: 5751 RVA: 0x00009A38 File Offset: 0x00007C38
		[Token(Token = "0x1700064E")]
		public XmlSchemaContentType ContentType
		{
			[Token(Token = "0x6001677")]
			[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270")]
			get
			{
				return XmlSchemaContentType.TextOnly;
			}
		}

		// Token: 0x1700064F RID: 1615
		// (get) Token: 0x06001678 RID: 5752 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700064F")]
		internal XmlSchemaType XmlType
		{
			[Token(Token = "0x6001678")]
			[Address(RVA = "0x4B1270", Offset = "0x4B0670", VA = "0x104B1270")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000650 RID: 1616
		// (get) Token: 0x06001679 RID: 5753 RVA: 0x00009A50 File Offset: 0x00007C50
		[Token(Token = "0x17000650")]
		internal bool HasDefaultValue
		{
			[Token(Token = "0x6001679")]
			[Address(RVA = "0x4B1200", Offset = "0x4B0600", VA = "0x104B1200")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000651 RID: 1617
		// (get) Token: 0x0600167A RID: 5754 RVA: 0x00009A68 File Offset: 0x00007C68
		[Token(Token = "0x17000651")]
		internal bool IsUnionType
		{
			[Token(Token = "0x600167A")]
			[Address(RVA = "0x4B1230", Offset = "0x4B0630", VA = "0x104B1230")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x0600167B RID: 5755 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600167B")]
		[Address(RVA = "0x4B1120", Offset = "0x4B0520", VA = "0x104B1120")]
		internal void Clear()
		{
		}

		// Token: 0x04000C3D RID: 3133
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000C3D")]
		private bool isDefault;

		// Token: 0x04000C3E RID: 3134
		[FieldOffset(Offset = "0x9")]
		[Token(Token = "0x4000C3E")]
		private bool isNil;

		// Token: 0x04000C3F RID: 3135
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000C3F")]
		private XmlSchemaElement schemaElement;

		// Token: 0x04000C40 RID: 3136
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000C40")]
		private XmlSchemaAttribute schemaAttribute;

		// Token: 0x04000C41 RID: 3137
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000C41")]
		private XmlSchemaType schemaType;

		// Token: 0x04000C42 RID: 3138
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000C42")]
		private XmlSchemaSimpleType memberType;

		// Token: 0x04000C43 RID: 3139
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000C43")]
		private XmlSchemaValidity validity;

		// Token: 0x04000C44 RID: 3140
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000C44")]
		private XmlSchemaContentType contentType;
	}
}
