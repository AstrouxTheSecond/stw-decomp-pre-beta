using System;
using System.Collections;
using System.Numerics;
using Cpp2IlInjected;

namespace System.Data.Common
{
	// Token: 0x020000B5 RID: 181
	[Token(Token = "0x20000B5")]
	internal sealed class BigIntegerStorage : DataStorage
	{
		// Token: 0x06000A40 RID: 2624 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000A40")]
		[Address(RVA = "0x7B89B0", Offset = "0x7B7DB0", VA = "0x107B89B0")]
		internal BigIntegerStorage(DataColumn column)
		{
		}

		// Token: 0x06000A41 RID: 2625 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A41")]
		[Address(RVA = "0x7B73B0", Offset = "0x7B67B0", VA = "0x107B73B0", Slot = "4")]
		public override object Aggregate(int[] records, AggregateType kind)
		{
			return null;
		}

		// Token: 0x06000A42 RID: 2626 RVA: 0x0000680C File Offset: 0x00004A0C
		[Token(Token = "0x6000A42")]
		[Address(RVA = "0x7B7500", Offset = "0x7B6900", VA = "0x107B7500", Slot = "5")]
		public override int Compare(int recordNo1, int recordNo2)
		{
			return 0;
		}

		// Token: 0x06000A43 RID: 2627 RVA: 0x00006824 File Offset: 0x00004A24
		[Token(Token = "0x6000A43")]
		[Address(RVA = "0x7B7400", Offset = "0x7B6800", VA = "0x107B7400", Slot = "6")]
		public override int CompareValueTo(int recordNo, object value)
		{
			return 0;
		}

		// Token: 0x06000A44 RID: 2628 RVA: 0x0000683C File Offset: 0x00004A3C
		[Token(Token = "0x6000A44")]
		[Address(RVA = "0x7B7D90", Offset = "0x7B7190", VA = "0x107B7D90")]
		internal static BigInteger ConvertToBigInteger(object value, IFormatProvider formatProvider)
		{
			return default(BigInteger);
		}

		// Token: 0x06000A45 RID: 2629 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A45")]
		[Address(RVA = "0x7B75F0", Offset = "0x7B69F0", VA = "0x107B75F0")]
		internal static object ConvertFromBigInteger(BigInteger value, Type type, IFormatProvider formatProvider)
		{
			return null;
		}

		// Token: 0x06000A46 RID: 2630 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A46")]
		[Address(RVA = "0x7B83E0", Offset = "0x7B77E0", VA = "0x107B83E0", Slot = "7")]
		public override object ConvertValue(object value)
		{
			return null;
		}

		// Token: 0x06000A47 RID: 2631 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000A47")]
		[Address(RVA = "0x7B8610", Offset = "0x7B7A10", VA = "0x107B8610", Slot = "8")]
		public override void Copy(int recordNo1, int recordNo2)
		{
		}

		// Token: 0x06000A48 RID: 2632 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A48")]
		[Address(RVA = "0x7B86D0", Offset = "0x7B7AD0", VA = "0x107B86D0", Slot = "9")]
		public override object Get(int record)
		{
			return null;
		}

		// Token: 0x06000A49 RID: 2633 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000A49")]
		[Address(RVA = "0x7B88A0", Offset = "0x7B7CA0", VA = "0x107B88A0", Slot = "12")]
		public override void Set(int record, object value)
		{
		}

		// Token: 0x06000A4A RID: 2634 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000A4A")]
		[Address(RVA = "0x7B8790", Offset = "0x7B7B90", VA = "0x107B8790", Slot = "13")]
		public override void SetCapacity(int capacity)
		{
		}

		// Token: 0x06000A4B RID: 2635 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A4B")]
		[Address(RVA = "0x7B8460", Offset = "0x7B7860", VA = "0x107B8460", Slot = "14")]
		public override object ConvertXmlToObject(string s)
		{
			return null;
		}

		// Token: 0x06000A4C RID: 2636 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A4C")]
		[Address(RVA = "0x7B7CF0", Offset = "0x7B70F0", VA = "0x107B7CF0", Slot = "16")]
		public override string ConvertObjectToXml(object value)
		{
			return null;
		}

		// Token: 0x06000A4D RID: 2637 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A4D")]
		[Address(RVA = "0x7B8690", Offset = "0x7B7A90", VA = "0x107B8690", Slot = "18")]
		protected override object GetEmptyStorage(int recordCount)
		{
			return null;
		}

		// Token: 0x06000A4E RID: 2638 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000A4E")]
		[Address(RVA = "0x7B8500", Offset = "0x7B7900", VA = "0x107B8500", Slot = "19")]
		protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex)
		{
		}

		// Token: 0x06000A4F RID: 2639 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000A4F")]
		[Address(RVA = "0x7B8830", Offset = "0x7B7C30", VA = "0x107B8830", Slot = "20")]
		protected override void SetStorage(object store, BitArray nullbits)
		{
		}

		// Token: 0x04000408 RID: 1032
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000408")]
		private BigInteger[] _values;
	}
}
