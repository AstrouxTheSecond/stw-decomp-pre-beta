using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Data.Common
{
	// Token: 0x020000B8 RID: 184
	[Token(Token = "0x20000B8")]
	internal sealed class CharStorage : DataStorage
	{
		// Token: 0x06000A6C RID: 2668 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000A6C")]
		[Address(RVA = "0x7C1C70", Offset = "0x7C1070", VA = "0x107C1C70")]
		internal CharStorage(DataColumn column)
		{
		}

		// Token: 0x06000A6D RID: 2669 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A6D")]
		[Address(RVA = "0x7C1140", Offset = "0x7C0540", VA = "0x107C1140", Slot = "4")]
		public override object Aggregate(int[] records, AggregateType kind)
		{
			return null;
		}

		// Token: 0x06000A6E RID: 2670 RVA: 0x000068B4 File Offset: 0x00004AB4
		[Token(Token = "0x6000A6E")]
		[Address(RVA = "0x7C1550", Offset = "0x7C0950", VA = "0x107C1550", Slot = "5")]
		public override int Compare(int recordNo1, int recordNo2)
		{
			return 0;
		}

		// Token: 0x06000A6F RID: 2671 RVA: 0x000068CC File Offset: 0x00004ACC
		[Token(Token = "0x6000A6F")]
		[Address(RVA = "0x7C1460", Offset = "0x7C0860", VA = "0x107C1460", Slot = "6")]
		public override int CompareValueTo(int recordNo, object value)
		{
			return 0;
		}

		// Token: 0x06000A70 RID: 2672 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A70")]
		[Address(RVA = "0x7C1680", Offset = "0x7C0A80", VA = "0x107C1680", Slot = "7")]
		public override object ConvertValue(object value)
		{
			return null;
		}

		// Token: 0x06000A71 RID: 2673 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000A71")]
		[Address(RVA = "0x7C1890", Offset = "0x7C0C90", VA = "0x107C1890", Slot = "8")]
		public override void Copy(int recordNo1, int recordNo2)
		{
		}

		// Token: 0x06000A72 RID: 2674 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A72")]
		[Address(RVA = "0x7C1950", Offset = "0x7C0D50", VA = "0x107C1950", Slot = "9")]
		public override object Get(int record)
		{
			return null;
		}

		// Token: 0x06000A73 RID: 2675 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000A73")]
		[Address(RVA = "0x7C1AF0", Offset = "0x7C0EF0", VA = "0x107C1AF0", Slot = "12")]
		public override void Set(int record, object value)
		{
		}

		// Token: 0x06000A74 RID: 2676 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000A74")]
		[Address(RVA = "0x7C19E0", Offset = "0x7C0DE0", VA = "0x107C19E0", Slot = "13")]
		public override void SetCapacity(int capacity)
		{
		}

		// Token: 0x06000A75 RID: 2677 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A75")]
		[Address(RVA = "0x7C1730", Offset = "0x7C0B30", VA = "0x107C1730", Slot = "14")]
		public override object ConvertXmlToObject(string s)
		{
			return null;
		}

		// Token: 0x06000A76 RID: 2678 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A76")]
		[Address(RVA = "0x7C1600", Offset = "0x7C0A00", VA = "0x107C1600", Slot = "16")]
		public override string ConvertObjectToXml(object value)
		{
			return null;
		}

		// Token: 0x06000A77 RID: 2679 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A77")]
		[Address(RVA = "0x7C1910", Offset = "0x7C0D10", VA = "0x107C1910", Slot = "18")]
		protected override object GetEmptyStorage(int recordCount)
		{
			return null;
		}

		// Token: 0x06000A78 RID: 2680 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000A78")]
		[Address(RVA = "0x7C17A0", Offset = "0x7C0BA0", VA = "0x107C17A0", Slot = "19")]
		protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex)
		{
		}

		// Token: 0x06000A79 RID: 2681 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000A79")]
		[Address(RVA = "0x7C1A80", Offset = "0x7C0E80", VA = "0x107C1A80", Slot = "20")]
		protected override void SetStorage(object store, BitArray nullbits)
		{
		}

		// Token: 0x0400040B RID: 1035
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400040B")]
		private char[] _values;
	}
}
