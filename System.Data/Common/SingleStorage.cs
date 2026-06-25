using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Data.Common
{
	// Token: 0x020000D6 RID: 214
	[Token(Token = "0x20000D6")]
	internal sealed class SingleStorage : DataStorage
	{
		// Token: 0x06000C2B RID: 3115 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000C2B")]
		[Address(RVA = "0x7D20B0", Offset = "0x7D14B0", VA = "0x107D20B0")]
		public SingleStorage(DataColumn column)
		{
		}

		// Token: 0x06000C2C RID: 3116 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C2C")]
		[Address(RVA = "0x7D1140", Offset = "0x7D0540", VA = "0x107D1140", Slot = "4")]
		public override object Aggregate(int[] records, AggregateType kind)
		{
			return null;
		}

		// Token: 0x06000C2D RID: 3117 RVA: 0x0000722C File Offset: 0x0000542C
		[Token(Token = "0x6000C2D")]
		[Address(RVA = "0x7D1980", Offset = "0x7D0D80", VA = "0x107D1980", Slot = "5")]
		public override int Compare(int recordNo1, int recordNo2)
		{
			return 0;
		}

		// Token: 0x06000C2E RID: 3118 RVA: 0x00007244 File Offset: 0x00005444
		[Token(Token = "0x6000C2E")]
		[Address(RVA = "0x7D1880", Offset = "0x7D0C80", VA = "0x107D1880", Slot = "6")]
		public override int CompareValueTo(int recordNo, object value)
		{
			return 0;
		}

		// Token: 0x06000C2F RID: 3119 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C2F")]
		[Address(RVA = "0x7D1AF0", Offset = "0x7D0EF0", VA = "0x107D1AF0", Slot = "7")]
		public override object ConvertValue(object value)
		{
			return null;
		}

		// Token: 0x06000C30 RID: 3120 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000C30")]
		[Address(RVA = "0x7D1D00", Offset = "0x7D1100", VA = "0x107D1D00", Slot = "8")]
		public override void Copy(int recordNo1, int recordNo2)
		{
		}

		// Token: 0x06000C31 RID: 3121 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C31")]
		[Address(RVA = "0x7D1DC0", Offset = "0x7D11C0", VA = "0x107D1DC0", Slot = "9")]
		public override object Get(int record)
		{
			return null;
		}

		// Token: 0x06000C32 RID: 3122 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000C32")]
		[Address(RVA = "0x7D1F70", Offset = "0x7D1370", VA = "0x107D1F70", Slot = "12")]
		public override void Set(int record, object value)
		{
		}

		// Token: 0x06000C33 RID: 3123 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000C33")]
		[Address(RVA = "0x7D1E60", Offset = "0x7D1260", VA = "0x107D1E60", Slot = "13")]
		public override void SetCapacity(int capacity)
		{
		}

		// Token: 0x06000C34 RID: 3124 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C34")]
		[Address(RVA = "0x7D1BA0", Offset = "0x7D0FA0", VA = "0x107D1BA0", Slot = "14")]
		public override object ConvertXmlToObject(string s)
		{
			return null;
		}

		// Token: 0x06000C35 RID: 3125 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C35")]
		[Address(RVA = "0x7D1A60", Offset = "0x7D0E60", VA = "0x107D1A60", Slot = "16")]
		public override string ConvertObjectToXml(object value)
		{
			return null;
		}

		// Token: 0x06000C36 RID: 3126 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C36")]
		[Address(RVA = "0x7D1D80", Offset = "0x7D1180", VA = "0x107D1D80", Slot = "18")]
		protected override object GetEmptyStorage(int recordCount)
		{
			return null;
		}

		// Token: 0x06000C37 RID: 3127 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000C37")]
		[Address(RVA = "0x7D1C10", Offset = "0x7D1010", VA = "0x107D1C10", Slot = "19")]
		protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex)
		{
		}

		// Token: 0x06000C38 RID: 3128 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000C38")]
		[Address(RVA = "0x7D1F00", Offset = "0x7D1300", VA = "0x107D1F00", Slot = "20")]
		protected override void SetStorage(object store, BitArray nullbits)
		{
		}

		// Token: 0x0400046B RID: 1131
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400046B")]
		private float[] _values;
	}
}
