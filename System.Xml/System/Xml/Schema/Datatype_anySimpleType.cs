using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x02000191 RID: 401
	[Token(Token = "0x2000191")]
	internal class Datatype_anySimpleType : DatatypeImplementation
	{
		// Token: 0x06001056 RID: 4182 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001056")]
		[Address(RVA = "0x81E870", Offset = "0x81DC70", VA = "0x1081E870", Slot = "25")]
		internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType)
		{
			return null;
		}

		// Token: 0x17000460 RID: 1120
		// (get) Token: 0x06001057 RID: 4183 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000460")]
		internal override FacetsChecker FacetsChecker
		{
			[Token(Token = "0x6001057")]
			[Address(RVA = "0x81E9B0", Offset = "0x81DDB0", VA = "0x1081E9B0", Slot = "18")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000461 RID: 1121
		// (get) Token: 0x06001058 RID: 4184 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000461")]
		public override Type ValueType
		{
			[Token(Token = "0x6001058")]
			[Address(RVA = "0x81EA50", Offset = "0x81DE50", VA = "0x1081EA50", Slot = "4")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000462 RID: 1122
		// (get) Token: 0x06001059 RID: 4185 RVA: 0x00007BC0 File Offset: 0x00005DC0
		[Token(Token = "0x17000462")]
		public override XmlTypeCode TypeCode
		{
			[Token(Token = "0x6001059")]
			[Address(RVA = "0x3FB360", Offset = "0x3FA760", VA = "0x103FB360", Slot = "8")]
			get
			{
				return XmlTypeCode.None;
			}
		}

		// Token: 0x17000463 RID: 1123
		// (get) Token: 0x0600105A RID: 4186 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000463")]
		internal override Type ListValueType
		{
			[Token(Token = "0x600105A")]
			[Address(RVA = "0x81EA00", Offset = "0x81DE00", VA = "0x1081EA00", Slot = "26")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000464 RID: 1124
		// (get) Token: 0x0600105B RID: 4187 RVA: 0x00007BD8 File Offset: 0x00005DD8
		[Token(Token = "0x17000464")]
		public override XmlTokenizedType TokenizedType
		{
			[Token(Token = "0x600105B")]
			[Address(RVA = "0x1EFD10", Offset = "0x1EF110", VA = "0x101EFD10", Slot = "5")]
			get
			{
				return XmlTokenizedType.CDATA;
			}
		}

		// Token: 0x17000465 RID: 1125
		// (get) Token: 0x0600105C RID: 4188 RVA: 0x00007BF0 File Offset: 0x00005DF0
		[Token(Token = "0x17000465")]
		internal override RestrictionFlags ValidRestrictionFlags
		{
			[Token(Token = "0x600105C")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "27")]
			get
			{
				return (RestrictionFlags)0;
			}
		}

		// Token: 0x17000466 RID: 1126
		// (get) Token: 0x0600105D RID: 4189 RVA: 0x00007C08 File Offset: 0x00005E08
		[Token(Token = "0x17000466")]
		internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet
		{
			[Token(Token = "0x600105D")]
			[Address(RVA = "0x383DA0", Offset = "0x3831A0", VA = "0x10383DA0", Slot = "19")]
			get
			{
				return XmlSchemaWhiteSpace.Preserve;
			}
		}

		// Token: 0x0600105E RID: 4190 RVA: 0x00007C20 File Offset: 0x00005E20
		[Token(Token = "0x600105E")]
		[Address(RVA = "0x81E820", Offset = "0x81DC20", VA = "0x1081E820", Slot = "14")]
		internal override int Compare(object value1, object value2)
		{
			return 0;
		}

		// Token: 0x0600105F RID: 4191 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600105F")]
		[Address(RVA = "0x81E8C0", Offset = "0x81DCC0", VA = "0x1081E8C0", Slot = "16")]
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			return null;
		}

		// Token: 0x06001060 RID: 4192 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001060")]
		[Address(RVA = "0x81E960", Offset = "0x81DD60", VA = "0x1081E960")]
		public Datatype_anySimpleType()
		{
		}

		// Token: 0x06001061 RID: 4193 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001061")]
		[Address(RVA = "0x81E8E0", Offset = "0x81DCE0", VA = "0x1081E8E0")]
		static Datatype_anySimpleType()
		{
		}

		// Token: 0x040008BD RID: 2237
		[Token(Token = "0x40008BD")]
		private static readonly Type atomicValueType;

		// Token: 0x040008BE RID: 2238
		[Token(Token = "0x40008BE")]
		private static readonly Type listValueType;
	}
}
