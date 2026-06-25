using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001AA RID: 426
	[Token(Token = "0x20001AA")]
	internal class Datatype_base64Binary : Datatype_anySimpleType
	{
		// Token: 0x060010D8 RID: 4312 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60010D8")]
		[Address(RVA = "0x81D960", Offset = "0x81CD60", VA = "0x1081D960", Slot = "25")]
		internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType)
		{
			return null;
		}

		// Token: 0x170004A3 RID: 1187
		// (get) Token: 0x060010D9 RID: 4313 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170004A3")]
		internal override FacetsChecker FacetsChecker
		{
			[Token(Token = "0x60010D9")]
			[Address(RVA = "0x81F270", Offset = "0x81E670", VA = "0x1081F270", Slot = "18")]
			get
			{
				return null;
			}
		}

		// Token: 0x170004A4 RID: 1188
		// (get) Token: 0x060010DA RID: 4314 RVA: 0x00008070 File Offset: 0x00006270
		[Token(Token = "0x170004A4")]
		public override XmlTypeCode TypeCode
		{
			[Token(Token = "0x60010DA")]
			[Address(RVA = "0x81F310", Offset = "0x81E710", VA = "0x1081F310", Slot = "8")]
			get
			{
				return XmlTypeCode.None;
			}
		}

		// Token: 0x170004A5 RID: 1189
		// (get) Token: 0x060010DB RID: 4315 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170004A5")]
		public override Type ValueType
		{
			[Token(Token = "0x60010DB")]
			[Address(RVA = "0x81F320", Offset = "0x81E720", VA = "0x1081F320", Slot = "4")]
			get
			{
				return null;
			}
		}

		// Token: 0x170004A6 RID: 1190
		// (get) Token: 0x060010DC RID: 4316 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170004A6")]
		internal override Type ListValueType
		{
			[Token(Token = "0x60010DC")]
			[Address(RVA = "0x81F2C0", Offset = "0x81E6C0", VA = "0x1081F2C0", Slot = "26")]
			get
			{
				return null;
			}
		}

		// Token: 0x170004A7 RID: 1191
		// (get) Token: 0x060010DD RID: 4317 RVA: 0x00008088 File Offset: 0x00006288
		[Token(Token = "0x170004A7")]
		internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet
		{
			[Token(Token = "0x60010DD")]
			[Address(RVA = "0x383DA0", Offset = "0x3831A0", VA = "0x10383DA0", Slot = "19")]
			get
			{
				return XmlSchemaWhiteSpace.Preserve;
			}
		}

		// Token: 0x170004A8 RID: 1192
		// (get) Token: 0x060010DE RID: 4318 RVA: 0x000080A0 File Offset: 0x000062A0
		[Token(Token = "0x170004A8")]
		internal override RestrictionFlags ValidRestrictionFlags
		{
			[Token(Token = "0x60010DE")]
			[Address(RVA = "0x81D840", Offset = "0x81CC40", VA = "0x1081D840", Slot = "27")]
			get
			{
				return (RestrictionFlags)0;
			}
		}

		// Token: 0x060010DF RID: 4319 RVA: 0x000080B8 File Offset: 0x000062B8
		[Token(Token = "0x60010DF")]
		[Address(RVA = "0x81EED0", Offset = "0x81E2D0", VA = "0x1081EED0", Slot = "14")]
		internal override int Compare(object value1, object value2)
		{
			return 0;
		}

		// Token: 0x060010E0 RID: 4320 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60010E0")]
		[Address(RVA = "0x81EFA0", Offset = "0x81E3A0", VA = "0x1081EFA0", Slot = "16")]
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			return null;
		}

		// Token: 0x060010E1 RID: 4321 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60010E1")]
		[Address(RVA = "0x81F1E0", Offset = "0x81E5E0", VA = "0x1081F1E0")]
		public Datatype_base64Binary()
		{
		}

		// Token: 0x060010E2 RID: 4322 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60010E2")]
		[Address(RVA = "0x81F160", Offset = "0x81E560", VA = "0x1081F160")]
		static Datatype_base64Binary()
		{
		}

		// Token: 0x040008CF RID: 2255
		[Token(Token = "0x40008CF")]
		private static readonly Type atomicValueType;

		// Token: 0x040008D0 RID: 2256
		[Token(Token = "0x40008D0")]
		private static readonly Type listValueType;
	}
}
