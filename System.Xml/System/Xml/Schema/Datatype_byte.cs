using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001BF RID: 447
	[Token(Token = "0x20001BF")]
	internal class Datatype_byte : Datatype_short
	{
		// Token: 0x170004E4 RID: 1252
		// (get) Token: 0x0600114A RID: 4426 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170004E4")]
		internal override FacetsChecker FacetsChecker
		{
			[Token(Token = "0x600114A")]
			[Address(RVA = "0x81FA00", Offset = "0x81EE00", VA = "0x1081FA00", Slot = "18")]
			get
			{
				return null;
			}
		}

		// Token: 0x170004E5 RID: 1253
		// (get) Token: 0x0600114B RID: 4427 RVA: 0x000084D8 File Offset: 0x000066D8
		[Token(Token = "0x170004E5")]
		public override XmlTypeCode TypeCode
		{
			[Token(Token = "0x600114B")]
			[Address(RVA = "0x44EF00", Offset = "0x44E300", VA = "0x1044EF00", Slot = "8")]
			get
			{
				return XmlTypeCode.None;
			}
		}

		// Token: 0x0600114C RID: 4428 RVA: 0x000084F0 File Offset: 0x000066F0
		[Token(Token = "0x600114C")]
		[Address(RVA = "0x81F6F0", Offset = "0x81EAF0", VA = "0x1081F6F0", Slot = "14")]
		internal override int Compare(object value1, object value2)
		{
			return 0;
		}

		// Token: 0x170004E6 RID: 1254
		// (get) Token: 0x0600114D RID: 4429 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170004E6")]
		public override Type ValueType
		{
			[Token(Token = "0x600114D")]
			[Address(RVA = "0x81FAA0", Offset = "0x81EEA0", VA = "0x1081FAA0", Slot = "4")]
			get
			{
				return null;
			}
		}

		// Token: 0x170004E7 RID: 1255
		// (get) Token: 0x0600114E RID: 4430 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170004E7")]
		internal override Type ListValueType
		{
			[Token(Token = "0x600114E")]
			[Address(RVA = "0x81FA50", Offset = "0x81EE50", VA = "0x1081FA50", Slot = "26")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600114F RID: 4431 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600114F")]
		[Address(RVA = "0x81F760", Offset = "0x81EB60", VA = "0x1081F760", Slot = "16")]
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			return null;
		}

		// Token: 0x06001150 RID: 4432 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001150")]
		[Address(RVA = "0x81F970", Offset = "0x81ED70", VA = "0x1081F970")]
		public Datatype_byte()
		{
		}

		// Token: 0x06001151 RID: 4433 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001151")]
		[Address(RVA = "0x81F890", Offset = "0x81EC90", VA = "0x1081F890")]
		static Datatype_byte()
		{
		}

		// Token: 0x040008E2 RID: 2274
		[Token(Token = "0x40008E2")]
		private static readonly Type atomicValueType;

		// Token: 0x040008E3 RID: 2275
		[Token(Token = "0x40008E3")]
		private static readonly Type listValueType;

		// Token: 0x040008E4 RID: 2276
		[Token(Token = "0x40008E4")]
		private static readonly FacetsChecker numeric10FacetsChecker;
	}
}
