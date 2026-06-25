using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Data.Common
{
	// Token: 0x020000C5 RID: 197
	[Token(Token = "0x20000C5")]
	internal sealed class SByteStorage : DataStorage
	{
		// Token: 0x06000B29 RID: 2857 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000B29")]
		[Address(RVA = "0x7D0F30", Offset = "0x7D0330", VA = "0x107D0F30")]
		public SByteStorage(DataColumn column)
		{
		}

		// Token: 0x06000B2A RID: 2858 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B2A")]
		[Address(RVA = "0x7D0010", Offset = "0x7CF410", VA = "0x107D0010", Slot = "4")]
		public override object Aggregate(int[] records, AggregateType kind)
		{
			return null;
		}

		// Token: 0x06000B2B RID: 2859 RVA: 0x00006C44 File Offset: 0x00004E44
		[Token(Token = "0x6000B2B")]
		[Address(RVA = "0x7D0880", Offset = "0x7CFC80", VA = "0x107D0880", Slot = "5")]
		public override int Compare(int recordNo1, int recordNo2)
		{
			return 0;
		}

		// Token: 0x06000B2C RID: 2860 RVA: 0x00006C5C File Offset: 0x00004E5C
		[Token(Token = "0x6000B2C")]
		[Address(RVA = "0x7D0790", Offset = "0x7CFB90", VA = "0x107D0790", Slot = "6")]
		public override int CompareValueTo(int recordNo, object value)
		{
			return 0;
		}

		// Token: 0x06000B2D RID: 2861 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B2D")]
		[Address(RVA = "0x7D09E0", Offset = "0x7CFDE0", VA = "0x107D09E0", Slot = "7")]
		public override object ConvertValue(object value)
		{
			return null;
		}

		// Token: 0x06000B2E RID: 2862 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000B2E")]
		[Address(RVA = "0x7C0CB0", Offset = "0x7C00B0", VA = "0x107C0CB0", Slot = "8")]
		public override void Copy(int recordNo1, int recordNo2)
		{
		}

		// Token: 0x06000B2F RID: 2863 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B2F")]
		[Address(RVA = "0x7D0C30", Offset = "0x7D0030", VA = "0x107D0C30", Slot = "9")]
		public override object Get(int record)
		{
			return null;
		}

		// Token: 0x06000B30 RID: 2864 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000B30")]
		[Address(RVA = "0x7D0DF0", Offset = "0x7D01F0", VA = "0x107D0DF0", Slot = "12")]
		public override void Set(int record, object value)
		{
		}

		// Token: 0x06000B31 RID: 2865 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000B31")]
		[Address(RVA = "0x7D0CE0", Offset = "0x7D00E0", VA = "0x107D0CE0", Slot = "13")]
		public override void SetCapacity(int capacity)
		{
		}

		// Token: 0x06000B32 RID: 2866 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B32")]
		[Address(RVA = "0x7D0A90", Offset = "0x7CFE90", VA = "0x107D0A90", Slot = "14")]
		public override object ConvertXmlToObject(string s)
		{
			return null;
		}

		// Token: 0x06000B33 RID: 2867 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B33")]
		[Address(RVA = "0x7D0960", Offset = "0x7CFD60", VA = "0x107D0960", Slot = "16")]
		public override string ConvertObjectToXml(object value)
		{
			return null;
		}

		// Token: 0x06000B34 RID: 2868 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B34")]
		[Address(RVA = "0x7D0BF0", Offset = "0x7CFFF0", VA = "0x107D0BF0", Slot = "18")]
		protected override object GetEmptyStorage(int recordCount)
		{
			return null;
		}

		// Token: 0x06000B35 RID: 2869 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000B35")]
		[Address(RVA = "0x7D0B00", Offset = "0x7CFF00", VA = "0x107D0B00", Slot = "19")]
		protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex)
		{
		}

		// Token: 0x06000B36 RID: 2870 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000B36")]
		[Address(RVA = "0x7D0D80", Offset = "0x7D0180", VA = "0x107D0D80", Slot = "20")]
		protected override void SetStorage(object store, BitArray nullbits)
		{
		}

		// Token: 0x0400045B RID: 1115
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400045B")]
		private sbyte[] _values;
	}
}
