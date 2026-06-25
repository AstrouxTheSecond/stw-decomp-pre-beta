using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x02000197 RID: 407
	[Token(Token = "0x2000197")]
	internal class Datatype_double : Datatype_anySimpleType
	{
		// Token: 0x06001088 RID: 4232 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001088")]
		[Address(RVA = "0x8210A0", Offset = "0x8204A0", VA = "0x108210A0", Slot = "25")]
		internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType)
		{
			return null;
		}

		// Token: 0x1700047C RID: 1148
		// (get) Token: 0x06001089 RID: 4233 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700047C")]
		internal override FacetsChecker FacetsChecker
		{
			[Token(Token = "0x6001089")]
			[Address(RVA = "0x821310", Offset = "0x820710", VA = "0x10821310", Slot = "18")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700047D RID: 1149
		// (get) Token: 0x0600108A RID: 4234 RVA: 0x00007DB8 File Offset: 0x00005FB8
		[Token(Token = "0x1700047D")]
		public override XmlTypeCode TypeCode
		{
			[Token(Token = "0x600108A")]
			[Address(RVA = "0x695FD0", Offset = "0x6953D0", VA = "0x10695FD0", Slot = "8")]
			get
			{
				return XmlTypeCode.None;
			}
		}

		// Token: 0x1700047E RID: 1150
		// (get) Token: 0x0600108B RID: 4235 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700047E")]
		public override Type ValueType
		{
			[Token(Token = "0x600108B")]
			[Address(RVA = "0x8213B0", Offset = "0x8207B0", VA = "0x108213B0", Slot = "4")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700047F RID: 1151
		// (get) Token: 0x0600108C RID: 4236 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700047F")]
		internal override Type ListValueType
		{
			[Token(Token = "0x600108C")]
			[Address(RVA = "0x821360", Offset = "0x820760", VA = "0x10821360", Slot = "26")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000480 RID: 1152
		// (get) Token: 0x0600108D RID: 4237 RVA: 0x00007DD0 File Offset: 0x00005FD0
		[Token(Token = "0x17000480")]
		internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet
		{
			[Token(Token = "0x600108D")]
			[Address(RVA = "0x383DA0", Offset = "0x3831A0", VA = "0x10383DA0", Slot = "19")]
			get
			{
				return XmlSchemaWhiteSpace.Preserve;
			}
		}

		// Token: 0x17000481 RID: 1153
		// (get) Token: 0x0600108E RID: 4238 RVA: 0x00007DE8 File Offset: 0x00005FE8
		[Token(Token = "0x17000481")]
		internal override RestrictionFlags ValidRestrictionFlags
		{
			[Token(Token = "0x600108E")]
			[Address(RVA = "0x820560", Offset = "0x81F960", VA = "0x10820560", Slot = "27")]
			get
			{
				return (RestrictionFlags)0;
			}
		}

		// Token: 0x0600108F RID: 4239 RVA: 0x00007E00 File Offset: 0x00006000
		[Token(Token = "0x600108F")]
		[Address(RVA = "0x821030", Offset = "0x820430", VA = "0x10821030", Slot = "14")]
		internal override int Compare(object value1, object value2)
		{
			return 0;
		}

		// Token: 0x06001090 RID: 4240 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001090")]
		[Address(RVA = "0x8210C0", Offset = "0x8204C0", VA = "0x108210C0", Slot = "16")]
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			return null;
		}

		// Token: 0x06001091 RID: 4241 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001091")]
		[Address(RVA = "0x821280", Offset = "0x820680", VA = "0x10821280")]
		public Datatype_double()
		{
		}

		// Token: 0x06001092 RID: 4242 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001092")]
		[Address(RVA = "0x821200", Offset = "0x820600", VA = "0x10821200")]
		static Datatype_double()
		{
		}

		// Token: 0x040008C3 RID: 2243
		[Token(Token = "0x40008C3")]
		private static readonly Type atomicValueType;

		// Token: 0x040008C4 RID: 2244
		[Token(Token = "0x40008C4")]
		private static readonly Type listValueType;
	}
}
