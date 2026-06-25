using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Data.Common
{
	// Token: 0x020000C1 RID: 193
	[Token(Token = "0x20000C1")]
	internal sealed class Int64Storage : DataStorage
	{
		// Token: 0x06000B00 RID: 2816 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000B00")]
		[Address(RVA = "0x7CCEE0", Offset = "0x7CC2E0", VA = "0x107CCEE0")]
		internal Int64Storage(DataColumn column)
		{
		}

		// Token: 0x06000B01 RID: 2817 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B01")]
		[Address(RVA = "0x7CBF50", Offset = "0x7CB350", VA = "0x107CBF50", Slot = "4")]
		public override object Aggregate(int[] records, AggregateType kind)
		{
			return null;
		}

		// Token: 0x06000B02 RID: 2818 RVA: 0x00006B54 File Offset: 0x00004D54
		[Token(Token = "0x6000B02")]
		[Address(RVA = "0x7CC7F0", Offset = "0x7CBBF0", VA = "0x107CC7F0", Slot = "5")]
		public override int Compare(int recordNo1, int recordNo2)
		{
			return 0;
		}

		// Token: 0x06000B03 RID: 2819 RVA: 0x00006B6C File Offset: 0x00004D6C
		[Token(Token = "0x6000B03")]
		[Address(RVA = "0x7CC700", Offset = "0x7CBB00", VA = "0x107CC700", Slot = "6")]
		public override int CompareValueTo(int recordNo, object value)
		{
			return 0;
		}

		// Token: 0x06000B04 RID: 2820 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B04")]
		[Address(RVA = "0x7CC970", Offset = "0x7CBD70", VA = "0x107CC970", Slot = "7")]
		public override object ConvertValue(object value)
		{
			return null;
		}

		// Token: 0x06000B05 RID: 2821 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000B05")]
		[Address(RVA = "0x7B8610", Offset = "0x7B7A10", VA = "0x107B8610", Slot = "8")]
		public override void Copy(int recordNo1, int recordNo2)
		{
		}

		// Token: 0x06000B06 RID: 2822 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B06")]
		[Address(RVA = "0x7CCBF0", Offset = "0x7CBFF0", VA = "0x107CCBF0", Slot = "9")]
		public override object Get(int record)
		{
			return null;
		}

		// Token: 0x06000B07 RID: 2823 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000B07")]
		[Address(RVA = "0x7CCDA0", Offset = "0x7CC1A0", VA = "0x107CCDA0", Slot = "12")]
		public override void Set(int record, object value)
		{
		}

		// Token: 0x06000B08 RID: 2824 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000B08")]
		[Address(RVA = "0x7CCC90", Offset = "0x7CC090", VA = "0x107CCC90", Slot = "13")]
		public override void SetCapacity(int capacity)
		{
		}

		// Token: 0x06000B09 RID: 2825 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B09")]
		[Address(RVA = "0x7CCA30", Offset = "0x7CBE30", VA = "0x107CCA30", Slot = "14")]
		public override object ConvertXmlToObject(string s)
		{
			return null;
		}

		// Token: 0x06000B0A RID: 2826 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B0A")]
		[Address(RVA = "0x7CC8F0", Offset = "0x7CBCF0", VA = "0x107CC8F0", Slot = "16")]
		public override string ConvertObjectToXml(object value)
		{
			return null;
		}

		// Token: 0x06000B0B RID: 2827 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B0B")]
		[Address(RVA = "0x7CCBB0", Offset = "0x7CBFB0", VA = "0x107CCBB0", Slot = "18")]
		protected override object GetEmptyStorage(int recordCount)
		{
			return null;
		}

		// Token: 0x06000B0C RID: 2828 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000B0C")]
		[Address(RVA = "0x7CCAA0", Offset = "0x7CBEA0", VA = "0x107CCAA0", Slot = "19")]
		protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex)
		{
		}

		// Token: 0x06000B0D RID: 2829 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000B0D")]
		[Address(RVA = "0x7CCD30", Offset = "0x7CC130", VA = "0x107CCD30", Slot = "20")]
		protected override void SetStorage(object store, BitArray nullbits)
		{
		}

		// Token: 0x0400044D RID: 1101
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400044D")]
		private long[] _values;
	}
}
