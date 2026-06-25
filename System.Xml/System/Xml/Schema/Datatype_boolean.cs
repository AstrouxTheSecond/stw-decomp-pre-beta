using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x02000195 RID: 405
	[Token(Token = "0x2000195")]
	internal class Datatype_boolean : Datatype_anySimpleType
	{
		// Token: 0x06001072 RID: 4210 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001072")]
		[Address(RVA = "0x81F3E0", Offset = "0x81E7E0", VA = "0x1081F3E0", Slot = "25")]
		internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType)
		{
			return null;
		}

		// Token: 0x17000470 RID: 1136
		// (get) Token: 0x06001073 RID: 4211 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000470")]
		internal override FacetsChecker FacetsChecker
		{
			[Token(Token = "0x6001073")]
			[Address(RVA = "0x81F5F0", Offset = "0x81E9F0", VA = "0x1081F5F0", Slot = "18")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000471 RID: 1137
		// (get) Token: 0x06001074 RID: 4212 RVA: 0x00007CF8 File Offset: 0x00005EF8
		[Token(Token = "0x17000471")]
		public override XmlTypeCode TypeCode
		{
			[Token(Token = "0x6001074")]
			[Address(RVA = "0x40AF90", Offset = "0x40A390", VA = "0x1040AF90", Slot = "8")]
			get
			{
				return XmlTypeCode.None;
			}
		}

		// Token: 0x17000472 RID: 1138
		// (get) Token: 0x06001075 RID: 4213 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000472")]
		public override Type ValueType
		{
			[Token(Token = "0x6001075")]
			[Address(RVA = "0x81F6A0", Offset = "0x81EAA0", VA = "0x1081F6A0", Slot = "4")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000473 RID: 1139
		// (get) Token: 0x06001076 RID: 4214 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000473")]
		internal override Type ListValueType
		{
			[Token(Token = "0x6001076")]
			[Address(RVA = "0x81F640", Offset = "0x81EA40", VA = "0x1081F640", Slot = "26")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000474 RID: 1140
		// (get) Token: 0x06001077 RID: 4215 RVA: 0x00007D10 File Offset: 0x00005F10
		[Token(Token = "0x17000474")]
		internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet
		{
			[Token(Token = "0x6001077")]
			[Address(RVA = "0x383DA0", Offset = "0x3831A0", VA = "0x10383DA0", Slot = "19")]
			get
			{
				return XmlSchemaWhiteSpace.Preserve;
			}
		}

		// Token: 0x17000475 RID: 1141
		// (get) Token: 0x06001078 RID: 4216 RVA: 0x00007D28 File Offset: 0x00005F28
		[Token(Token = "0x17000475")]
		internal override RestrictionFlags ValidRestrictionFlags
		{
			[Token(Token = "0x6001078")]
			[Address(RVA = "0x81F690", Offset = "0x81EA90", VA = "0x1081F690", Slot = "27")]
			get
			{
				return (RestrictionFlags)0;
			}
		}

		// Token: 0x06001079 RID: 4217 RVA: 0x00007D40 File Offset: 0x00005F40
		[Token(Token = "0x6001079")]
		[Address(RVA = "0x81F370", Offset = "0x81E770", VA = "0x1081F370", Slot = "14")]
		internal override int Compare(object value1, object value2)
		{
			return 0;
		}

		// Token: 0x0600107A RID: 4218 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600107A")]
		[Address(RVA = "0x81F400", Offset = "0x81E800", VA = "0x1081F400", Slot = "16")]
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			return null;
		}

		// Token: 0x0600107B RID: 4219 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600107B")]
		[Address(RVA = "0x81F560", Offset = "0x81E960", VA = "0x1081F560")]
		public Datatype_boolean()
		{
		}

		// Token: 0x0600107C RID: 4220 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600107C")]
		[Address(RVA = "0x81F4E0", Offset = "0x81E8E0", VA = "0x1081F4E0")]
		static Datatype_boolean()
		{
		}

		// Token: 0x040008BF RID: 2239
		[Token(Token = "0x40008BF")]
		private static readonly Type atomicValueType;

		// Token: 0x040008C0 RID: 2240
		[Token(Token = "0x40008C0")]
		private static readonly Type listValueType;
	}
}
