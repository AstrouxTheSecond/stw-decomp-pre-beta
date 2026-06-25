using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Data.Common
{
	// Token: 0x020000C0 RID: 192
	[Token(Token = "0x20000C0")]
	internal sealed class Int32Storage : DataStorage
	{
		// Token: 0x06000AF2 RID: 2802 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000AF2")]
		[Address(RVA = "0x7CBE60", Offset = "0x7CB260", VA = "0x107CBE60")]
		internal Int32Storage(DataColumn column)
		{
		}

		// Token: 0x06000AF3 RID: 2803 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000AF3")]
		[Address(RVA = "0x7CAEC0", Offset = "0x7CA2C0", VA = "0x107CAEC0", Slot = "4")]
		public override object Aggregate(int[] records, AggregateType kind)
		{
			return null;
		}

		// Token: 0x06000AF4 RID: 2804 RVA: 0x00006B24 File Offset: 0x00004D24
		[Token(Token = "0x6000AF4")]
		[Address(RVA = "0x7CB780", Offset = "0x7CAB80", VA = "0x107CB780", Slot = "5")]
		public override int Compare(int recordNo1, int recordNo2)
		{
			return 0;
		}

		// Token: 0x06000AF5 RID: 2805 RVA: 0x00006B3C File Offset: 0x00004D3C
		[Token(Token = "0x6000AF5")]
		[Address(RVA = "0x7CB6A0", Offset = "0x7CAAA0", VA = "0x107CB6A0", Slot = "6")]
		public override int CompareValueTo(int recordNo, object value)
		{
			return 0;
		}

		// Token: 0x06000AF6 RID: 2806 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000AF6")]
		[Address(RVA = "0x7CB8B0", Offset = "0x7CACB0", VA = "0x107CB8B0", Slot = "7")]
		public override object ConvertValue(object value)
		{
			return null;
		}

		// Token: 0x06000AF7 RID: 2807 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000AF7")]
		[Address(RVA = "0x7CBAC0", Offset = "0x7CAEC0", VA = "0x107CBAC0", Slot = "8")]
		public override void Copy(int recordNo1, int recordNo2)
		{
		}

		// Token: 0x06000AF8 RID: 2808 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000AF8")]
		[Address(RVA = "0x7CBB80", Offset = "0x7CAF80", VA = "0x107CBB80", Slot = "9")]
		public override object Get(int record)
		{
			return null;
		}

		// Token: 0x06000AF9 RID: 2809 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000AF9")]
		[Address(RVA = "0x7CBD20", Offset = "0x7CB120", VA = "0x107CBD20", Slot = "12")]
		public override void Set(int record, object value)
		{
		}

		// Token: 0x06000AFA RID: 2810 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000AFA")]
		[Address(RVA = "0x7CBC10", Offset = "0x7CB010", VA = "0x107CBC10", Slot = "13")]
		public override void SetCapacity(int capacity)
		{
		}

		// Token: 0x06000AFB RID: 2811 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000AFB")]
		[Address(RVA = "0x7CB960", Offset = "0x7CAD60", VA = "0x107CB960", Slot = "14")]
		public override object ConvertXmlToObject(string s)
		{
			return null;
		}

		// Token: 0x06000AFC RID: 2812 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000AFC")]
		[Address(RVA = "0x7CB830", Offset = "0x7CAC30", VA = "0x107CB830", Slot = "16")]
		public override string ConvertObjectToXml(object value)
		{
			return null;
		}

		// Token: 0x06000AFD RID: 2813 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000AFD")]
		[Address(RVA = "0x7CBB40", Offset = "0x7CAF40", VA = "0x107CBB40", Slot = "18")]
		protected override object GetEmptyStorage(int recordCount)
		{
			return null;
		}

		// Token: 0x06000AFE RID: 2814 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000AFE")]
		[Address(RVA = "0x7CB9D0", Offset = "0x7CADD0", VA = "0x107CB9D0", Slot = "19")]
		protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex)
		{
		}

		// Token: 0x06000AFF RID: 2815 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000AFF")]
		[Address(RVA = "0x7CBCB0", Offset = "0x7CB0B0", VA = "0x107CBCB0", Slot = "20")]
		protected override void SetStorage(object store, BitArray nullbits)
		{
		}

		// Token: 0x0400044C RID: 1100
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400044C")]
		private int[] _values;
	}
}
