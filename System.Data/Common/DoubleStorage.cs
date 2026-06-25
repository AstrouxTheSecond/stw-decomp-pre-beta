using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Data.Common
{
	// Token: 0x020000BE RID: 190
	[Token(Token = "0x20000BE")]
	internal sealed class DoubleStorage : DataStorage
	{
		// Token: 0x06000AD6 RID: 2774 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000AD6")]
		[Address(RVA = "0x7C9DB0", Offset = "0x7C91B0", VA = "0x107C9DB0")]
		internal DoubleStorage(DataColumn column)
		{
		}

		// Token: 0x06000AD7 RID: 2775 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000AD7")]
		[Address(RVA = "0x7C8E60", Offset = "0x7C8260", VA = "0x107C8E60", Slot = "4")]
		public override object Aggregate(int[] records, AggregateType kind)
		{
			return null;
		}

		// Token: 0x06000AD8 RID: 2776 RVA: 0x00006AC4 File Offset: 0x00004CC4
		[Token(Token = "0x6000AD8")]
		[Address(RVA = "0x7C9660", Offset = "0x7C8A60", VA = "0x107C9660", Slot = "5")]
		public override int Compare(int recordNo1, int recordNo2)
		{
			return 0;
		}

		// Token: 0x06000AD9 RID: 2777 RVA: 0x00006ADC File Offset: 0x00004CDC
		[Token(Token = "0x6000AD9")]
		[Address(RVA = "0x7C9560", Offset = "0x7C8960", VA = "0x107C9560", Slot = "6")]
		public override int CompareValueTo(int recordNo, object value)
		{
			return 0;
		}

		// Token: 0x06000ADA RID: 2778 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000ADA")]
		[Address(RVA = "0x7C97D0", Offset = "0x7C8BD0", VA = "0x107C97D0", Slot = "7")]
		public override object ConvertValue(object value)
		{
			return null;
		}

		// Token: 0x06000ADB RID: 2779 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000ADB")]
		[Address(RVA = "0x7C99F0", Offset = "0x7C8DF0", VA = "0x107C99F0", Slot = "8")]
		public override void Copy(int recordNo1, int recordNo2)
		{
		}

		// Token: 0x06000ADC RID: 2780 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000ADC")]
		[Address(RVA = "0x7C9AB0", Offset = "0x7C8EB0", VA = "0x107C9AB0", Slot = "9")]
		public override object Get(int record)
		{
			return null;
		}

		// Token: 0x06000ADD RID: 2781 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000ADD")]
		[Address(RVA = "0x7C9C70", Offset = "0x7C9070", VA = "0x107C9C70", Slot = "12")]
		public override void Set(int record, object value)
		{
		}

		// Token: 0x06000ADE RID: 2782 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000ADE")]
		[Address(RVA = "0x7C9B60", Offset = "0x7C8F60", VA = "0x107C9B60", Slot = "13")]
		public override void SetCapacity(int capacity)
		{
		}

		// Token: 0x06000ADF RID: 2783 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000ADF")]
		[Address(RVA = "0x7C9890", Offset = "0x7C8C90", VA = "0x107C9890", Slot = "14")]
		public override object ConvertXmlToObject(string s)
		{
			return null;
		}

		// Token: 0x06000AE0 RID: 2784 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000AE0")]
		[Address(RVA = "0x7C9740", Offset = "0x7C8B40", VA = "0x107C9740", Slot = "16")]
		public override string ConvertObjectToXml(object value)
		{
			return null;
		}

		// Token: 0x06000AE1 RID: 2785 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000AE1")]
		[Address(RVA = "0x7C9A70", Offset = "0x7C8E70", VA = "0x107C9A70", Slot = "18")]
		protected override object GetEmptyStorage(int recordCount)
		{
			return null;
		}

		// Token: 0x06000AE2 RID: 2786 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000AE2")]
		[Address(RVA = "0x7C9900", Offset = "0x7C8D00", VA = "0x107C9900", Slot = "19")]
		protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex)
		{
		}

		// Token: 0x06000AE3 RID: 2787 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000AE3")]
		[Address(RVA = "0x7C9C00", Offset = "0x7C9000", VA = "0x107C9C00", Slot = "20")]
		protected override void SetStorage(object store, BitArray nullbits)
		{
		}

		// Token: 0x0400044A RID: 1098
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400044A")]
		private double[] _values;
	}
}
