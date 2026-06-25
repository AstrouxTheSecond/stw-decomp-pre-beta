using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Data.Common
{
	// Token: 0x020000BF RID: 191
	[Token(Token = "0x20000BF")]
	internal sealed class Int16Storage : DataStorage
	{
		// Token: 0x06000AE4 RID: 2788 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000AE4")]
		[Address(RVA = "0x7CADD0", Offset = "0x7CA1D0", VA = "0x107CADD0")]
		internal Int16Storage(DataColumn column)
		{
		}

		// Token: 0x06000AE5 RID: 2789 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000AE5")]
		[Address(RVA = "0x7C9EA0", Offset = "0x7C92A0", VA = "0x107C9EA0", Slot = "4")]
		public override object Aggregate(int[] records, AggregateType kind)
		{
			return null;
		}

		// Token: 0x06000AE6 RID: 2790 RVA: 0x00006AF4 File Offset: 0x00004CF4
		[Token(Token = "0x6000AE6")]
		[Address(RVA = "0x7CA770", Offset = "0x7C9B70", VA = "0x107CA770", Slot = "5")]
		public override int Compare(int recordNo1, int recordNo2)
		{
			return 0;
		}

		// Token: 0x06000AE7 RID: 2791 RVA: 0x00006B0C File Offset: 0x00004D0C
		[Token(Token = "0x6000AE7")]
		[Address(RVA = "0x7CA680", Offset = "0x7C9A80", VA = "0x107CA680", Slot = "6")]
		public override int CompareValueTo(int recordNo, object value)
		{
			return 0;
		}

		// Token: 0x06000AE8 RID: 2792 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000AE8")]
		[Address(RVA = "0x7CA8A0", Offset = "0x7C9CA0", VA = "0x107CA8A0", Slot = "7")]
		public override object ConvertValue(object value)
		{
			return null;
		}

		// Token: 0x06000AE9 RID: 2793 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000AE9")]
		[Address(RVA = "0x7C1890", Offset = "0x7C0C90", VA = "0x107C1890", Slot = "8")]
		public override void Copy(int recordNo1, int recordNo2)
		{
		}

		// Token: 0x06000AEA RID: 2794 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000AEA")]
		[Address(RVA = "0x7CAAF0", Offset = "0x7C9EF0", VA = "0x107CAAF0", Slot = "9")]
		public override object Get(int record)
		{
			return null;
		}

		// Token: 0x06000AEB RID: 2795 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000AEB")]
		[Address(RVA = "0x7CAC90", Offset = "0x7CA090", VA = "0x107CAC90", Slot = "12")]
		public override void Set(int record, object value)
		{
		}

		// Token: 0x06000AEC RID: 2796 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000AEC")]
		[Address(RVA = "0x7CAB80", Offset = "0x7C9F80", VA = "0x107CAB80", Slot = "13")]
		public override void SetCapacity(int capacity)
		{
		}

		// Token: 0x06000AED RID: 2797 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000AED")]
		[Address(RVA = "0x7CA950", Offset = "0x7C9D50", VA = "0x107CA950", Slot = "14")]
		public override object ConvertXmlToObject(string s)
		{
			return null;
		}

		// Token: 0x06000AEE RID: 2798 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000AEE")]
		[Address(RVA = "0x7CA820", Offset = "0x7C9C20", VA = "0x107CA820", Slot = "16")]
		public override string ConvertObjectToXml(object value)
		{
			return null;
		}

		// Token: 0x06000AEF RID: 2799 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000AEF")]
		[Address(RVA = "0x7CAAB0", Offset = "0x7C9EB0", VA = "0x107CAAB0", Slot = "18")]
		protected override object GetEmptyStorage(int recordCount)
		{
			return null;
		}

		// Token: 0x06000AF0 RID: 2800 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000AF0")]
		[Address(RVA = "0x7CA9C0", Offset = "0x7C9DC0", VA = "0x107CA9C0", Slot = "19")]
		protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex)
		{
		}

		// Token: 0x06000AF1 RID: 2801 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000AF1")]
		[Address(RVA = "0x7CAC20", Offset = "0x7CA020", VA = "0x107CAC20", Slot = "20")]
		protected override void SetStorage(object store, BitArray nullbits)
		{
		}

		// Token: 0x0400044B RID: 1099
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400044B")]
		private short[] _values;
	}
}
