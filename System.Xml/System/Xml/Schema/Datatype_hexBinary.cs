using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001A9 RID: 425
	[Token(Token = "0x20001A9")]
	internal class Datatype_hexBinary : Datatype_anySimpleType
	{
		// Token: 0x060010CD RID: 4301 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60010CD")]
		[Address(RVA = "0x81D960", Offset = "0x81CD60", VA = "0x1081D960", Slot = "25")]
		internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType)
		{
			return null;
		}

		// Token: 0x1700049D RID: 1181
		// (get) Token: 0x060010CE RID: 4302 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700049D")]
		internal override FacetsChecker FacetsChecker
		{
			[Token(Token = "0x60010CE")]
			[Address(RVA = "0x8224F0", Offset = "0x8218F0", VA = "0x108224F0", Slot = "18")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700049E RID: 1182
		// (get) Token: 0x060010CF RID: 4303 RVA: 0x00008010 File Offset: 0x00006210
		[Token(Token = "0x1700049E")]
		public override XmlTypeCode TypeCode
		{
			[Token(Token = "0x60010CF")]
			[Address(RVA = "0x822590", Offset = "0x821990", VA = "0x10822590", Slot = "8")]
			get
			{
				return XmlTypeCode.None;
			}
		}

		// Token: 0x1700049F RID: 1183
		// (get) Token: 0x060010D0 RID: 4304 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700049F")]
		public override Type ValueType
		{
			[Token(Token = "0x60010D0")]
			[Address(RVA = "0x8225A0", Offset = "0x8219A0", VA = "0x108225A0", Slot = "4")]
			get
			{
				return null;
			}
		}

		// Token: 0x170004A0 RID: 1184
		// (get) Token: 0x060010D1 RID: 4305 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170004A0")]
		internal override Type ListValueType
		{
			[Token(Token = "0x60010D1")]
			[Address(RVA = "0x822540", Offset = "0x821940", VA = "0x10822540", Slot = "26")]
			get
			{
				return null;
			}
		}

		// Token: 0x170004A1 RID: 1185
		// (get) Token: 0x060010D2 RID: 4306 RVA: 0x00008028 File Offset: 0x00006228
		[Token(Token = "0x170004A1")]
		internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet
		{
			[Token(Token = "0x60010D2")]
			[Address(RVA = "0x383DA0", Offset = "0x3831A0", VA = "0x10383DA0", Slot = "19")]
			get
			{
				return XmlSchemaWhiteSpace.Preserve;
			}
		}

		// Token: 0x170004A2 RID: 1186
		// (get) Token: 0x060010D3 RID: 4307 RVA: 0x00008040 File Offset: 0x00006240
		[Token(Token = "0x170004A2")]
		internal override RestrictionFlags ValidRestrictionFlags
		{
			[Token(Token = "0x60010D3")]
			[Address(RVA = "0x81D840", Offset = "0x81CC40", VA = "0x1081D840", Slot = "27")]
			get
			{
				return (RestrictionFlags)0;
			}
		}

		// Token: 0x060010D4 RID: 4308 RVA: 0x00008058 File Offset: 0x00006258
		[Token(Token = "0x60010D4")]
		[Address(RVA = "0x822150", Offset = "0x821550", VA = "0x10822150", Slot = "14")]
		internal override int Compare(object value1, object value2)
		{
			return 0;
		}

		// Token: 0x060010D5 RID: 4309 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60010D5")]
		[Address(RVA = "0x822220", Offset = "0x821620", VA = "0x10822220", Slot = "16")]
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			return null;
		}

		// Token: 0x060010D6 RID: 4310 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60010D6")]
		[Address(RVA = "0x822460", Offset = "0x821860", VA = "0x10822460")]
		public Datatype_hexBinary()
		{
		}

		// Token: 0x060010D7 RID: 4311 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60010D7")]
		[Address(RVA = "0x8223E0", Offset = "0x8217E0", VA = "0x108223E0")]
		static Datatype_hexBinary()
		{
		}

		// Token: 0x040008CD RID: 2253
		[Token(Token = "0x40008CD")]
		private static readonly Type atomicValueType;

		// Token: 0x040008CE RID: 2254
		[Token(Token = "0x40008CE")]
		private static readonly Type listValueType;
	}
}
