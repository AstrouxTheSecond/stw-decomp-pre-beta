using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Data.Common
{
	// Token: 0x020000BB RID: 187
	[Token(Token = "0x20000BB")]
	internal sealed class DateTimeOffsetStorage : DataStorage
	{
		// Token: 0x06000AAA RID: 2730 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000AAA")]
		[Address(RVA = "0x7C66D0", Offset = "0x7C5AD0", VA = "0x107C66D0")]
		internal DateTimeOffsetStorage(DataColumn column)
		{
		}

		// Token: 0x06000AAB RID: 2731 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000AAB")]
		[Address(RVA = "0x7C5790", Offset = "0x7C4B90", VA = "0x107C5790", Slot = "4")]
		public override object Aggregate(int[] records, AggregateType kind)
		{
			return null;
		}

		// Token: 0x06000AAC RID: 2732 RVA: 0x00006A34 File Offset: 0x00004C34
		[Token(Token = "0x6000AAC")]
		[Address(RVA = "0x7C5DE0", Offset = "0x7C51E0", VA = "0x107C5DE0", Slot = "5")]
		public override int Compare(int recordNo1, int recordNo2)
		{
			return 0;
		}

		// Token: 0x06000AAD RID: 2733 RVA: 0x00006A4C File Offset: 0x00004C4C
		[Token(Token = "0x6000AAD")]
		[Address(RVA = "0x7C5C50", Offset = "0x7C5050", VA = "0x107C5C50", Slot = "6")]
		public override int CompareValueTo(int recordNo, object value)
		{
			return 0;
		}

		// Token: 0x06000AAE RID: 2734 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000AAE")]
		[Address(RVA = "0x7C6070", Offset = "0x7C5470", VA = "0x107C6070", Slot = "7")]
		public override object ConvertValue(object value)
		{
			return null;
		}

		// Token: 0x06000AAF RID: 2735 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000AAF")]
		[Address(RVA = "0x7C6260", Offset = "0x7C5660", VA = "0x107C6260", Slot = "8")]
		public override void Copy(int recordNo1, int recordNo2)
		{
		}

		// Token: 0x06000AB0 RID: 2736 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000AB0")]
		[Address(RVA = "0x7C6320", Offset = "0x7C5720", VA = "0x107C6320", Slot = "9")]
		public override object Get(int record)
		{
			return null;
		}

		// Token: 0x06000AB1 RID: 2737 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000AB1")]
		[Address(RVA = "0x7C6550", Offset = "0x7C5950", VA = "0x107C6550", Slot = "12")]
		public override void Set(int record, object value)
		{
		}

		// Token: 0x06000AB2 RID: 2738 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000AB2")]
		[Address(RVA = "0x7C6440", Offset = "0x7C5840", VA = "0x107C6440", Slot = "13")]
		public override void SetCapacity(int capacity)
		{
		}

		// Token: 0x06000AB3 RID: 2739 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000AB3")]
		[Address(RVA = "0x7C60F0", Offset = "0x7C54F0", VA = "0x107C60F0", Slot = "14")]
		public override object ConvertXmlToObject(string s)
		{
			return null;
		}

		// Token: 0x06000AB4 RID: 2740 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000AB4")]
		[Address(RVA = "0x7C5FE0", Offset = "0x7C53E0", VA = "0x107C5FE0", Slot = "16")]
		public override string ConvertObjectToXml(object value)
		{
			return null;
		}

		// Token: 0x06000AB5 RID: 2741 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000AB5")]
		[Address(RVA = "0x7C62E0", Offset = "0x7C56E0", VA = "0x107C62E0", Slot = "18")]
		protected override object GetEmptyStorage(int recordCount)
		{
			return null;
		}

		// Token: 0x06000AB6 RID: 2742 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000AB6")]
		[Address(RVA = "0x7C6160", Offset = "0x7C5560", VA = "0x107C6160", Slot = "19")]
		protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex)
		{
		}

		// Token: 0x06000AB7 RID: 2743 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000AB7")]
		[Address(RVA = "0x7C64E0", Offset = "0x7C58E0", VA = "0x107C64E0", Slot = "20")]
		protected override void SetStorage(object store, BitArray nullbits)
		{
		}

		// Token: 0x06000AB8 RID: 2744 RVA: 0x0000206A File Offset: 0x0000026A
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000AB8")]
		[Address(RVA = "0x7C6670", Offset = "0x7C5A70", VA = "0x107C6670")]
		static DateTimeOffsetStorage()
		{
		}

		// Token: 0x04000444 RID: 1092
		[Token(Token = "0x4000444")]
		private static readonly DateTimeOffset s_defaultValue;

		// Token: 0x04000445 RID: 1093
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000445")]
		private DateTimeOffset[] _values;
	}
}
