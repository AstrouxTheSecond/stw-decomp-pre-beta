using System;
using System.Collections;
using System.Data.SqlTypes;
using Cpp2IlInjected;

namespace System.Data.Common
{
	// Token: 0x020000D2 RID: 210
	[Token(Token = "0x20000D2")]
	internal sealed class SqlMoneyStorage : DataStorage
	{
		// Token: 0x06000BED RID: 3053 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000BED")]
		[Address(RVA = "0xB20330", Offset = "0xB1F730", VA = "0x10B20330")]
		public SqlMoneyStorage(DataColumn column)
		{
		}

		// Token: 0x06000BEE RID: 3054 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BEE")]
		[Address(RVA = "0xB1EDF0", Offset = "0xB1E1F0", VA = "0x10B1EDF0", Slot = "4")]
		public override object Aggregate(int[] records, AggregateType kind)
		{
			return null;
		}

		// Token: 0x06000BEF RID: 3055 RVA: 0x000070DC File Offset: 0x000052DC
		[Token(Token = "0x6000BEF")]
		[Address(RVA = "0xB1FC60", Offset = "0xB1F060", VA = "0x10B1FC60", Slot = "5")]
		public override int Compare(int recordNo1, int recordNo2)
		{
			return 0;
		}

		// Token: 0x06000BF0 RID: 3056 RVA: 0x000070F4 File Offset: 0x000052F4
		[Token(Token = "0x6000BF0")]
		[Address(RVA = "0xB1FBD0", Offset = "0xB1EFD0", VA = "0x10B1FBD0", Slot = "6")]
		public override int CompareValueTo(int recordNo, object value)
		{
			return 0;
		}

		// Token: 0x06000BF1 RID: 3057 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BF1")]
		[Address(RVA = "0xB1FE50", Offset = "0xB1F250", VA = "0x10B1FE50", Slot = "7")]
		public override object ConvertValue(object value)
		{
			return null;
		}

		// Token: 0x06000BF2 RID: 3058 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000BF2")]
		[Address(RVA = "0xB19EA0", Offset = "0xB192A0", VA = "0x10B19EA0", Slot = "8")]
		public override void Copy(int recordNo1, int recordNo2)
		{
		}

		// Token: 0x06000BF3 RID: 3059 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BF3")]
		[Address(RVA = "0xB20180", Offset = "0xB1F580", VA = "0x10B20180", Slot = "9")]
		public override object Get(int record)
		{
			return null;
		}

		// Token: 0x06000BF4 RID: 3060 RVA: 0x0000710C File Offset: 0x0000530C
		[Token(Token = "0x6000BF4")]
		[Address(RVA = "0xB19FA0", Offset = "0xB193A0", VA = "0x10B19FA0", Slot = "11")]
		public override bool IsNull(int record)
		{
			return default(bool);
		}

		// Token: 0x06000BF5 RID: 3061 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000BF5")]
		[Address(RVA = "0xB202E0", Offset = "0xB1F6E0", VA = "0x10B202E0", Slot = "12")]
		public override void Set(int record, object value)
		{
		}

		// Token: 0x06000BF6 RID: 3062 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000BF6")]
		[Address(RVA = "0xB201F0", Offset = "0xB1F5F0", VA = "0x10B201F0", Slot = "13")]
		public override void SetCapacity(int capacity)
		{
		}

		// Token: 0x06000BF7 RID: 3063 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BF7")]
		[Address(RVA = "0xB1FEB0", Offset = "0xB1F2B0", VA = "0x10B1FEB0", Slot = "14")]
		public override object ConvertXmlToObject(string s)
		{
			return null;
		}

		// Token: 0x06000BF8 RID: 3064 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BF8")]
		[Address(RVA = "0xB1FCD0", Offset = "0xB1F0D0", VA = "0x10B1FCD0", Slot = "16")]
		public override string ConvertObjectToXml(object value)
		{
			return null;
		}

		// Token: 0x06000BF9 RID: 3065 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BF9")]
		[Address(RVA = "0xB20140", Offset = "0xB1F540", VA = "0x10B20140", Slot = "18")]
		protected override object GetEmptyStorage(int recordCount)
		{
			return null;
		}

		// Token: 0x06000BFA RID: 3066 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000BFA")]
		[Address(RVA = "0xB20040", Offset = "0xB1F440", VA = "0x10B20040", Slot = "19")]
		protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex)
		{
		}

		// Token: 0x06000BFB RID: 3067 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000BFB")]
		[Address(RVA = "0xB20280", Offset = "0xB1F680", VA = "0x10B20280", Slot = "20")]
		protected override void SetStorage(object store, BitArray nullbits)
		{
		}

		// Token: 0x04000467 RID: 1127
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000467")]
		private SqlMoney[] _values;
	}
}
