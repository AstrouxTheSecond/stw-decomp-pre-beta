using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001AB RID: 427
	[Token(Token = "0x20001AB")]
	internal class Datatype_anyURI : Datatype_anySimpleType
	{
		// Token: 0x060010E3 RID: 4323 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60010E3")]
		[Address(RVA = "0x81D960", Offset = "0x81CD60", VA = "0x1081D960", Slot = "25")]
		internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType)
		{
			return null;
		}

		// Token: 0x170004A9 RID: 1193
		// (get) Token: 0x060010E4 RID: 4324 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170004A9")]
		internal override FacetsChecker FacetsChecker
		{
			[Token(Token = "0x60010E4")]
			[Address(RVA = "0x81EDD0", Offset = "0x81E1D0", VA = "0x1081EDD0", Slot = "18")]
			get
			{
				return null;
			}
		}

		// Token: 0x170004AA RID: 1194
		// (get) Token: 0x060010E5 RID: 4325 RVA: 0x000080D0 File Offset: 0x000062D0
		[Token(Token = "0x170004AA")]
		public override XmlTypeCode TypeCode
		{
			[Token(Token = "0x60010E5")]
			[Address(RVA = "0x81EE70", Offset = "0x81E270", VA = "0x1081EE70", Slot = "8")]
			get
			{
				return XmlTypeCode.None;
			}
		}

		// Token: 0x170004AB RID: 1195
		// (get) Token: 0x060010E6 RID: 4326 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170004AB")]
		public override Type ValueType
		{
			[Token(Token = "0x60010E6")]
			[Address(RVA = "0x81EE80", Offset = "0x81E280", VA = "0x1081EE80", Slot = "4")]
			get
			{
				return null;
			}
		}

		// Token: 0x170004AC RID: 1196
		// (get) Token: 0x060010E7 RID: 4327 RVA: 0x000080E8 File Offset: 0x000062E8
		[Token(Token = "0x170004AC")]
		internal override bool HasValueFacets
		{
			[Token(Token = "0x60010E7")]
			[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "11")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170004AD RID: 1197
		// (get) Token: 0x060010E8 RID: 4328 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170004AD")]
		internal override Type ListValueType
		{
			[Token(Token = "0x60010E8")]
			[Address(RVA = "0x81EE20", Offset = "0x81E220", VA = "0x1081EE20", Slot = "26")]
			get
			{
				return null;
			}
		}

		// Token: 0x170004AE RID: 1198
		// (get) Token: 0x060010E9 RID: 4329 RVA: 0x00008100 File Offset: 0x00006300
		[Token(Token = "0x170004AE")]
		internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet
		{
			[Token(Token = "0x60010E9")]
			[Address(RVA = "0x383DA0", Offset = "0x3831A0", VA = "0x10383DA0", Slot = "19")]
			get
			{
				return XmlSchemaWhiteSpace.Preserve;
			}
		}

		// Token: 0x170004AF RID: 1199
		// (get) Token: 0x060010EA RID: 4330 RVA: 0x00008118 File Offset: 0x00006318
		[Token(Token = "0x170004AF")]
		internal override RestrictionFlags ValidRestrictionFlags
		{
			[Token(Token = "0x60010EA")]
			[Address(RVA = "0x81D840", Offset = "0x81CC40", VA = "0x1081D840", Slot = "27")]
			get
			{
				return (RestrictionFlags)0;
			}
		}

		// Token: 0x060010EB RID: 4331 RVA: 0x00008130 File Offset: 0x00006330
		[Token(Token = "0x60010EB")]
		[Address(RVA = "0x81EAA0", Offset = "0x81DEA0", VA = "0x1081EAA0", Slot = "14")]
		internal override int Compare(object value1, object value2)
		{
			return 0;
		}

		// Token: 0x060010EC RID: 4332 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60010EC")]
		[Address(RVA = "0x81EB60", Offset = "0x81DF60", VA = "0x1081EB60", Slot = "16")]
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			return null;
		}

		// Token: 0x060010ED RID: 4333 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60010ED")]
		[Address(RVA = "0x81ED40", Offset = "0x81E140", VA = "0x1081ED40")]
		public Datatype_anyURI()
		{
		}

		// Token: 0x060010EE RID: 4334 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60010EE")]
		[Address(RVA = "0x81ECC0", Offset = "0x81E0C0", VA = "0x1081ECC0")]
		static Datatype_anyURI()
		{
		}

		// Token: 0x040008D1 RID: 2257
		[Token(Token = "0x40008D1")]
		private static readonly Type atomicValueType;

		// Token: 0x040008D2 RID: 2258
		[Token(Token = "0x40008D2")]
		private static readonly Type listValueType;
	}
}
