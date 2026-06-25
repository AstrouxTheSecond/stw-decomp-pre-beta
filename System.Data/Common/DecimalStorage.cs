using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Data.Common
{
	// Token: 0x020000BD RID: 189
	[Token(Token = "0x20000BD")]
	internal sealed class DecimalStorage : DataStorage
	{
		// Token: 0x06000AC8 RID: 2760 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000AC8")]
		[Address(RVA = "0x7C8D60", Offset = "0x7C8160", VA = "0x107C8D60")]
		internal DecimalStorage(DataColumn column)
		{
		}

		// Token: 0x06000AC9 RID: 2761 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000AC9")]
		[Address(RVA = "0x7C7B20", Offset = "0x7C6F20", VA = "0x107C7B20", Slot = "4")]
		public override object Aggregate(int[] records, AggregateType kind)
		{
			return null;
		}

		// Token: 0x06000ACA RID: 2762 RVA: 0x00006A94 File Offset: 0x00004C94
		[Token(Token = "0x6000ACA")]
		[Address(RVA = "0x7C85C0", Offset = "0x7C79C0", VA = "0x107C85C0", Slot = "5")]
		public override int Compare(int recordNo1, int recordNo2)
		{
			return 0;
		}

		// Token: 0x06000ACB RID: 2763 RVA: 0x00006AAC File Offset: 0x00004CAC
		[Token(Token = "0x6000ACB")]
		[Address(RVA = "0x7C8440", Offset = "0x7C7840", VA = "0x107C8440", Slot = "6")]
		public override int CompareValueTo(int recordNo, object value)
		{
			return 0;
		}

		// Token: 0x06000ACC RID: 2764 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000ACC")]
		[Address(RVA = "0x7C8810", Offset = "0x7C7C10", VA = "0x107C8810", Slot = "7")]
		public override object ConvertValue(object value)
		{
			return null;
		}

		// Token: 0x06000ACD RID: 2765 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000ACD")]
		[Address(RVA = "0x7C6260", Offset = "0x7C5660", VA = "0x107C6260", Slot = "8")]
		public override void Copy(int recordNo1, int recordNo2)
		{
		}

		// Token: 0x06000ACE RID: 2766 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000ACE")]
		[Address(RVA = "0x7C8A80", Offset = "0x7C7E80", VA = "0x107C8A80", Slot = "9")]
		public override object Get(int record)
		{
			return null;
		}

		// Token: 0x06000ACF RID: 2767 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000ACF")]
		[Address(RVA = "0x7C8C20", Offset = "0x7C8020", VA = "0x107C8C20", Slot = "12")]
		public override void Set(int record, object value)
		{
		}

		// Token: 0x06000AD0 RID: 2768 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000AD0")]
		[Address(RVA = "0x7C8B10", Offset = "0x7C7F10", VA = "0x107C8B10", Slot = "13")]
		public override void SetCapacity(int capacity)
		{
		}

		// Token: 0x06000AD1 RID: 2769 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000AD1")]
		[Address(RVA = "0x7C88D0", Offset = "0x7C7CD0", VA = "0x107C88D0", Slot = "14")]
		public override object ConvertXmlToObject(string s)
		{
			return null;
		}

		// Token: 0x06000AD2 RID: 2770 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000AD2")]
		[Address(RVA = "0x7C8780", Offset = "0x7C7B80", VA = "0x107C8780", Slot = "16")]
		public override string ConvertObjectToXml(object value)
		{
			return null;
		}

		// Token: 0x06000AD3 RID: 2771 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000AD3")]
		[Address(RVA = "0x7C8A40", Offset = "0x7C7E40", VA = "0x107C8A40", Slot = "18")]
		protected override object GetEmptyStorage(int recordCount)
		{
			return null;
		}

		// Token: 0x06000AD4 RID: 2772 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000AD4")]
		[Address(RVA = "0x7C8940", Offset = "0x7C7D40", VA = "0x107C8940", Slot = "19")]
		protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex)
		{
		}

		// Token: 0x06000AD5 RID: 2773 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000AD5")]
		[Address(RVA = "0x7C8BB0", Offset = "0x7C7FB0", VA = "0x107C8BB0", Slot = "20")]
		protected override void SetStorage(object store, BitArray nullbits)
		{
		}

		// Token: 0x04000448 RID: 1096
		[Token(Token = "0x4000448")]
		private static readonly decimal s_defaultValue;

		// Token: 0x04000449 RID: 1097
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000449")]
		private decimal[] _values;
	}
}
