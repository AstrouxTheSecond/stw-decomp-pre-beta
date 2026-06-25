using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x0200018F RID: 399
	[Token(Token = "0x200018F")]
	internal class Datatype_List : Datatype_anySimpleType
	{
		// Token: 0x0600103D RID: 4157 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600103D")]
		[Address(RVA = "0x81CB30", Offset = "0x81BF30", VA = "0x1081CB30", Slot = "25")]
		internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType)
		{
			return null;
		}

		// Token: 0x0600103E RID: 4158 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600103E")]
		[Address(RVA = "0x81D6F0", Offset = "0x81CAF0", VA = "0x1081D6F0")]
		internal Datatype_List(DatatypeImplementation type, int minListSize)
		{
		}

		// Token: 0x0600103F RID: 4159 RVA: 0x00007AE8 File Offset: 0x00005CE8
		[Token(Token = "0x600103F")]
		[Address(RVA = "0x81C8C0", Offset = "0x81BCC0", VA = "0x1081C8C0", Slot = "14")]
		internal override int Compare(object value1, object value2)
		{
			return 0;
		}

		// Token: 0x17000454 RID: 1108
		// (get) Token: 0x06001040 RID: 4160 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000454")]
		public override Type ValueType
		{
			[Token(Token = "0x6001040")]
			[Address(RVA = "0x7FF490", Offset = "0x7FE890", VA = "0x107FF490", Slot = "4")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000455 RID: 1109
		// (get) Token: 0x06001041 RID: 4161 RVA: 0x00007B00 File Offset: 0x00005D00
		[Token(Token = "0x17000455")]
		public override XmlTokenizedType TokenizedType
		{
			[Token(Token = "0x6001041")]
			[Address(RVA = "0x1DD440", Offset = "0x1DC840", VA = "0x101DD440", Slot = "5")]
			get
			{
				return XmlTokenizedType.CDATA;
			}
		}

		// Token: 0x17000456 RID: 1110
		// (get) Token: 0x06001042 RID: 4162 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000456")]
		internal override Type ListValueType
		{
			[Token(Token = "0x6001042")]
			[Address(RVA = "0x81D7E0", Offset = "0x81CBE0", VA = "0x1081D7E0", Slot = "26")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000457 RID: 1111
		// (get) Token: 0x06001043 RID: 4163 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000457")]
		internal override FacetsChecker FacetsChecker
		{
			[Token(Token = "0x6001043")]
			[Address(RVA = "0x81D790", Offset = "0x81CB90", VA = "0x1081D790", Slot = "18")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000458 RID: 1112
		// (get) Token: 0x06001044 RID: 4164 RVA: 0x00007B18 File Offset: 0x00005D18
		[Token(Token = "0x17000458")]
		public override XmlTypeCode TypeCode
		{
			[Token(Token = "0x6001044")]
			[Address(RVA = "0x81D810", Offset = "0x81CC10", VA = "0x1081D810", Slot = "8")]
			get
			{
				return XmlTypeCode.None;
			}
		}

		// Token: 0x17000459 RID: 1113
		// (get) Token: 0x06001045 RID: 4165 RVA: 0x00007B30 File Offset: 0x00005D30
		[Token(Token = "0x17000459")]
		internal override RestrictionFlags ValidRestrictionFlags
		{
			[Token(Token = "0x6001045")]
			[Address(RVA = "0x81D840", Offset = "0x81CC40", VA = "0x1081D840", Slot = "27")]
			get
			{
				return (RestrictionFlags)0;
			}
		}

		// Token: 0x06001046 RID: 4166 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001046")]
		[Address(RVA = "0x81CDF0", Offset = "0x81C1F0", VA = "0x1081CDF0", Slot = "17")]
		internal override Exception TryParseValue(object value, XmlNameTable nameTable, IXmlNamespaceResolver namespaceResolver, out object typedValue)
		{
			return null;
		}

		// Token: 0x06001047 RID: 4167 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001047")]
		[Address(RVA = "0x81D330", Offset = "0x81C730", VA = "0x1081D330", Slot = "16")]
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			return null;
		}

		// Token: 0x040008B8 RID: 2232
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40008B8")]
		private DatatypeImplementation itemType;

		// Token: 0x040008B9 RID: 2233
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40008B9")]
		private int minListSize;
	}
}
