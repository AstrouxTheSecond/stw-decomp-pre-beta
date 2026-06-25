using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Data.Common
{
	// Token: 0x020000BC RID: 188
	[Token(Token = "0x20000BC")]
	internal sealed class DateTimeStorage : DataStorage
	{
		// Token: 0x06000AB9 RID: 2745 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000AB9")]
		[Address(RVA = "0x7C7A00", Offset = "0x7C6E00", VA = "0x107C7A00")]
		internal DateTimeStorage(DataColumn column)
		{
		}

		// Token: 0x06000ABA RID: 2746 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000ABA")]
		[Address(RVA = "0x7C67F0", Offset = "0x7C5BF0", VA = "0x107C67F0", Slot = "4")]
		public override object Aggregate(int[] records, AggregateType kind)
		{
			return null;
		}

		// Token: 0x06000ABB RID: 2747 RVA: 0x00006A64 File Offset: 0x00004C64
		[Token(Token = "0x6000ABB")]
		[Address(RVA = "0x7C6E10", Offset = "0x7C6210", VA = "0x107C6E10", Slot = "5")]
		public override int Compare(int recordNo1, int recordNo2)
		{
			return 0;
		}

		// Token: 0x06000ABC RID: 2748 RVA: 0x00006A7C File Offset: 0x00004C7C
		[Token(Token = "0x6000ABC")]
		[Address(RVA = "0x7C6C90", Offset = "0x7C6090", VA = "0x107C6C90", Slot = "6")]
		public override int CompareValueTo(int recordNo, object value)
		{
			return 0;
		}

		// Token: 0x06000ABD RID: 2749 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000ABD")]
		[Address(RVA = "0x7C70C0", Offset = "0x7C64C0", VA = "0x107C70C0", Slot = "7")]
		public override object ConvertValue(object value)
		{
			return null;
		}

		// Token: 0x06000ABE RID: 2750 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000ABE")]
		[Address(RVA = "0x7B8610", Offset = "0x7B7A10", VA = "0x107B8610", Slot = "8")]
		public override void Copy(int recordNo1, int recordNo2)
		{
		}

		// Token: 0x06000ABF RID: 2751 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000ABF")]
		[Address(RVA = "0x7C73A0", Offset = "0x7C67A0", VA = "0x107C73A0", Slot = "9")]
		public override object Get(int record)
		{
			return null;
		}

		// Token: 0x06000AC0 RID: 2752 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000AC0")]
		[Address(RVA = "0x7C76E0", Offset = "0x7C6AE0", VA = "0x107C76E0", Slot = "12")]
		public override void Set(int record, object value)
		{
		}

		// Token: 0x06000AC1 RID: 2753 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000AC1")]
		[Address(RVA = "0x7C74B0", Offset = "0x7C68B0", VA = "0x107C74B0", Slot = "13")]
		public override void SetCapacity(int capacity)
		{
		}

		// Token: 0x06000AC2 RID: 2754 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000AC2")]
		[Address(RVA = "0x7C7180", Offset = "0x7C6580", VA = "0x107C7180", Slot = "14")]
		public override object ConvertXmlToObject(string s)
		{
			return null;
		}

		// Token: 0x06000AC3 RID: 2755 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000AC3")]
		[Address(RVA = "0x7C6FE0", Offset = "0x7C63E0", VA = "0x107C6FE0", Slot = "16")]
		public override string ConvertObjectToXml(object value)
		{
			return null;
		}

		// Token: 0x06000AC4 RID: 2756 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000AC4")]
		[Address(RVA = "0x7C7360", Offset = "0x7C6760", VA = "0x107C7360", Slot = "18")]
		protected override object GetEmptyStorage(int recordCount)
		{
			return null;
		}

		// Token: 0x06000AC5 RID: 2757 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000AC5")]
		[Address(RVA = "0x7C7220", Offset = "0x7C6620", VA = "0x107C7220", Slot = "19")]
		protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex)
		{
		}

		// Token: 0x06000AC6 RID: 2758 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000AC6")]
		[Address(RVA = "0x7C7550", Offset = "0x7C6950", VA = "0x107C7550", Slot = "20")]
		protected override void SetStorage(object store, BitArray nullbits)
		{
		}

		// Token: 0x06000AC7 RID: 2759 RVA: 0x0000206A File Offset: 0x0000026A
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000AC7")]
		[Address(RVA = "0x7C79A0", Offset = "0x7C6DA0", VA = "0x107C79A0")]
		static DateTimeStorage()
		{
		}

		// Token: 0x04000446 RID: 1094
		[Token(Token = "0x4000446")]
		private static readonly DateTime s_defaultValue;

		// Token: 0x04000447 RID: 1095
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000447")]
		private DateTime[] _values;
	}
}
