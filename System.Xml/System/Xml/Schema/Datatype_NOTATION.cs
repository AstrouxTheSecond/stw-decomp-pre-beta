using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001B8 RID: 440
	[Token(Token = "0x20001B8")]
	internal class Datatype_NOTATION : Datatype_anySimpleType
	{
		// Token: 0x06001119 RID: 4377 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001119")]
		[Address(RVA = "0x81D960", Offset = "0x81CD60", VA = "0x1081D960", Slot = "25")]
		internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType)
		{
			return null;
		}

		// Token: 0x170004CA RID: 1226
		// (get) Token: 0x0600111A RID: 4378 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170004CA")]
		internal override FacetsChecker FacetsChecker
		{
			[Token(Token = "0x600111A")]
			[Address(RVA = "0x81DE40", Offset = "0x81D240", VA = "0x1081DE40", Slot = "18")]
			get
			{
				return null;
			}
		}

		// Token: 0x170004CB RID: 1227
		// (get) Token: 0x0600111B RID: 4379 RVA: 0x00008370 File Offset: 0x00006570
		[Token(Token = "0x170004CB")]
		public override XmlTypeCode TypeCode
		{
			[Token(Token = "0x600111B")]
			[Address(RVA = "0x404ED0", Offset = "0x4042D0", VA = "0x10404ED0", Slot = "8")]
			get
			{
				return XmlTypeCode.None;
			}
		}

		// Token: 0x170004CC RID: 1228
		// (get) Token: 0x0600111C RID: 4380 RVA: 0x00008388 File Offset: 0x00006588
		[Token(Token = "0x170004CC")]
		public override XmlTokenizedType TokenizedType
		{
			[Token(Token = "0x600111C")]
			[Address(RVA = "0x385D80", Offset = "0x385180", VA = "0x10385D80", Slot = "5")]
			get
			{
				return XmlTokenizedType.CDATA;
			}
		}

		// Token: 0x170004CD RID: 1229
		// (get) Token: 0x0600111D RID: 4381 RVA: 0x000083A0 File Offset: 0x000065A0
		[Token(Token = "0x170004CD")]
		internal override RestrictionFlags ValidRestrictionFlags
		{
			[Token(Token = "0x600111D")]
			[Address(RVA = "0x81D840", Offset = "0x81CC40", VA = "0x1081D840", Slot = "27")]
			get
			{
				return (RestrictionFlags)0;
			}
		}

		// Token: 0x170004CE RID: 1230
		// (get) Token: 0x0600111E RID: 4382 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170004CE")]
		public override Type ValueType
		{
			[Token(Token = "0x600111E")]
			[Address(RVA = "0x81DEE0", Offset = "0x81D2E0", VA = "0x1081DEE0", Slot = "4")]
			get
			{
				return null;
			}
		}

		// Token: 0x170004CF RID: 1231
		// (get) Token: 0x0600111F RID: 4383 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170004CF")]
		internal override Type ListValueType
		{
			[Token(Token = "0x600111F")]
			[Address(RVA = "0x81DE90", Offset = "0x81D290", VA = "0x1081DE90", Slot = "26")]
			get
			{
				return null;
			}
		}

		// Token: 0x170004D0 RID: 1232
		// (get) Token: 0x06001120 RID: 4384 RVA: 0x000083B8 File Offset: 0x000065B8
		[Token(Token = "0x170004D0")]
		internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet
		{
			[Token(Token = "0x6001120")]
			[Address(RVA = "0x383DA0", Offset = "0x3831A0", VA = "0x10383DA0", Slot = "19")]
			get
			{
				return XmlSchemaWhiteSpace.Preserve;
			}
		}

		// Token: 0x06001121 RID: 4385 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001121")]
		[Address(RVA = "0x81D980", Offset = "0x81CD80", VA = "0x1081D980", Slot = "16")]
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			return null;
		}

		// Token: 0x06001122 RID: 4386 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001122")]
		[Address(RVA = "0x81DBA0", Offset = "0x81CFA0", VA = "0x1081DBA0", Slot = "22")]
		internal override void VerifySchemaValid(XmlSchemaObjectTable notations, XmlSchemaObject caller)
		{
		}

		// Token: 0x06001123 RID: 4387 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001123")]
		[Address(RVA = "0x81DDB0", Offset = "0x81D1B0", VA = "0x1081DDB0")]
		public Datatype_NOTATION()
		{
		}

		// Token: 0x06001124 RID: 4388 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001124")]
		[Address(RVA = "0x81DD30", Offset = "0x81D130", VA = "0x1081DD30")]
		static Datatype_NOTATION()
		{
		}

		// Token: 0x040008D5 RID: 2261
		[Token(Token = "0x40008D5")]
		private static readonly Type atomicValueType;

		// Token: 0x040008D6 RID: 2262
		[Token(Token = "0x40008D6")]
		private static readonly Type listValueType;
	}
}
