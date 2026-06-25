using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001AC RID: 428
	[Token(Token = "0x20001AC")]
	internal class Datatype_QName : Datatype_anySimpleType
	{
		// Token: 0x060010EF RID: 4335 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60010EF")]
		[Address(RVA = "0x81D960", Offset = "0x81CD60", VA = "0x1081D960", Slot = "25")]
		internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType)
		{
			return null;
		}

		// Token: 0x170004B0 RID: 1200
		// (get) Token: 0x060010F0 RID: 4336 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170004B0")]
		internal override FacetsChecker FacetsChecker
		{
			[Token(Token = "0x60010F0")]
			[Address(RVA = "0x81E640", Offset = "0x81DA40", VA = "0x1081E640", Slot = "18")]
			get
			{
				return null;
			}
		}

		// Token: 0x170004B1 RID: 1201
		// (get) Token: 0x060010F1 RID: 4337 RVA: 0x00008148 File Offset: 0x00006348
		[Token(Token = "0x170004B1")]
		public override XmlTypeCode TypeCode
		{
			[Token(Token = "0x60010F1")]
			[Address(RVA = "0x81E6E0", Offset = "0x81DAE0", VA = "0x1081E6E0", Slot = "8")]
			get
			{
				return XmlTypeCode.None;
			}
		}

		// Token: 0x170004B2 RID: 1202
		// (get) Token: 0x060010F2 RID: 4338 RVA: 0x00008160 File Offset: 0x00006360
		[Token(Token = "0x170004B2")]
		public override XmlTokenizedType TokenizedType
		{
			[Token(Token = "0x60010F2")]
			[Address(RVA = "0x3FB360", Offset = "0x3FA760", VA = "0x103FB360", Slot = "5")]
			get
			{
				return XmlTokenizedType.CDATA;
			}
		}

		// Token: 0x170004B3 RID: 1203
		// (get) Token: 0x060010F3 RID: 4339 RVA: 0x00008178 File Offset: 0x00006378
		[Token(Token = "0x170004B3")]
		internal override RestrictionFlags ValidRestrictionFlags
		{
			[Token(Token = "0x60010F3")]
			[Address(RVA = "0x81D840", Offset = "0x81CC40", VA = "0x1081D840", Slot = "27")]
			get
			{
				return (RestrictionFlags)0;
			}
		}

		// Token: 0x170004B4 RID: 1204
		// (get) Token: 0x060010F4 RID: 4340 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170004B4")]
		public override Type ValueType
		{
			[Token(Token = "0x60010F4")]
			[Address(RVA = "0x81E6F0", Offset = "0x81DAF0", VA = "0x1081E6F0", Slot = "4")]
			get
			{
				return null;
			}
		}

		// Token: 0x170004B5 RID: 1205
		// (get) Token: 0x060010F5 RID: 4341 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170004B5")]
		internal override Type ListValueType
		{
			[Token(Token = "0x60010F5")]
			[Address(RVA = "0x81E690", Offset = "0x81DA90", VA = "0x1081E690", Slot = "26")]
			get
			{
				return null;
			}
		}

		// Token: 0x170004B6 RID: 1206
		// (get) Token: 0x060010F6 RID: 4342 RVA: 0x00008190 File Offset: 0x00006390
		[Token(Token = "0x170004B6")]
		internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet
		{
			[Token(Token = "0x60010F6")]
			[Address(RVA = "0x383DA0", Offset = "0x3831A0", VA = "0x10383DA0", Slot = "19")]
			get
			{
				return XmlSchemaWhiteSpace.Preserve;
			}
		}

		// Token: 0x060010F7 RID: 4343 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60010F7")]
		[Address(RVA = "0x81E310", Offset = "0x81D710", VA = "0x1081E310", Slot = "16")]
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			return null;
		}

		// Token: 0x060010F8 RID: 4344 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60010F8")]
		[Address(RVA = "0x81E5B0", Offset = "0x81D9B0", VA = "0x1081E5B0")]
		public Datatype_QName()
		{
		}

		// Token: 0x060010F9 RID: 4345 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60010F9")]
		[Address(RVA = "0x81E530", Offset = "0x81D930", VA = "0x1081E530")]
		static Datatype_QName()
		{
		}

		// Token: 0x040008D3 RID: 2259
		[Token(Token = "0x40008D3")]
		private static readonly Type atomicValueType;

		// Token: 0x040008D4 RID: 2260
		[Token(Token = "0x40008D4")]
		private static readonly Type listValueType;
	}
}
