using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Data.Common
{
	// Token: 0x020000B6 RID: 182
	[Token(Token = "0x20000B6")]
	internal sealed class BooleanStorage : DataStorage
	{
		// Token: 0x06000A50 RID: 2640 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000A50")]
		[Address(RVA = "0x7C0010", Offset = "0x7BF410", VA = "0x107C0010")]
		internal BooleanStorage(DataColumn column)
		{
		}

		// Token: 0x06000A51 RID: 2641 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A51")]
		[Address(RVA = "0x7BF550", Offset = "0x7BE950", VA = "0x107BF550", Slot = "4")]
		public override object Aggregate(int[] records, AggregateType kind)
		{
			return null;
		}

		// Token: 0x06000A52 RID: 2642 RVA: 0x00006854 File Offset: 0x00004A54
		[Token(Token = "0x6000A52")]
		[Address(RVA = "0x7BF920", Offset = "0x7BED20", VA = "0x107BF920", Slot = "5")]
		public override int Compare(int recordNo1, int recordNo2)
		{
			return 0;
		}

		// Token: 0x06000A53 RID: 2643 RVA: 0x0000686C File Offset: 0x00004A6C
		[Token(Token = "0x6000A53")]
		[Address(RVA = "0x7BF830", Offset = "0x7BEC30", VA = "0x107BF830", Slot = "6")]
		public override int CompareValueTo(int recordNo, object value)
		{
			return 0;
		}

		// Token: 0x06000A54 RID: 2644 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A54")]
		[Address(RVA = "0x7BFA60", Offset = "0x7BEE60", VA = "0x107BFA60", Slot = "7")]
		public override object ConvertValue(object value)
		{
			return null;
		}

		// Token: 0x06000A55 RID: 2645 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000A55")]
		[Address(RVA = "0x7BFC70", Offset = "0x7BF070", VA = "0x107BFC70", Slot = "8")]
		public override void Copy(int recordNo1, int recordNo2)
		{
		}

		// Token: 0x06000A56 RID: 2646 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A56")]
		[Address(RVA = "0x7BFD30", Offset = "0x7BF130", VA = "0x107BFD30", Slot = "9")]
		public override object Get(int record)
		{
			return null;
		}

		// Token: 0x06000A57 RID: 2647 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000A57")]
		[Address(RVA = "0x7BFED0", Offset = "0x7BF2D0", VA = "0x107BFED0", Slot = "12")]
		public override void Set(int record, object value)
		{
		}

		// Token: 0x06000A58 RID: 2648 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000A58")]
		[Address(RVA = "0x7BFDC0", Offset = "0x7BF1C0", VA = "0x107BFDC0", Slot = "13")]
		public override void SetCapacity(int capacity)
		{
		}

		// Token: 0x06000A59 RID: 2649 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A59")]
		[Address(RVA = "0x7BFB10", Offset = "0x7BEF10", VA = "0x107BFB10", Slot = "14")]
		public override object ConvertXmlToObject(string s)
		{
			return null;
		}

		// Token: 0x06000A5A RID: 2650 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A5A")]
		[Address(RVA = "0x7BF9E0", Offset = "0x7BEDE0", VA = "0x107BF9E0", Slot = "16")]
		public override string ConvertObjectToXml(object value)
		{
			return null;
		}

		// Token: 0x06000A5B RID: 2651 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A5B")]
		[Address(RVA = "0x7BFCF0", Offset = "0x7BF0F0", VA = "0x107BFCF0", Slot = "18")]
		protected override object GetEmptyStorage(int recordCount)
		{
			return null;
		}

		// Token: 0x06000A5C RID: 2652 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000A5C")]
		[Address(RVA = "0x7BFB80", Offset = "0x7BEF80", VA = "0x107BFB80", Slot = "19")]
		protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex)
		{
		}

		// Token: 0x06000A5D RID: 2653 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000A5D")]
		[Address(RVA = "0x7BFE60", Offset = "0x7BF260", VA = "0x107BFE60", Slot = "20")]
		protected override void SetStorage(object store, BitArray nullbits)
		{
		}

		// Token: 0x04000409 RID: 1033
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000409")]
		private bool[] _values;
	}
}
