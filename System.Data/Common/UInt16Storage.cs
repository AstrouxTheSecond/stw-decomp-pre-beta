using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Data.Common
{
	// Token: 0x020000DA RID: 218
	[Token(Token = "0x20000DA")]
	internal sealed class UInt16Storage : DataStorage
	{
		// Token: 0x06000C6C RID: 3180 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000C6C")]
		[Address(RVA = "0xB26960", Offset = "0xB25D60", VA = "0x10B26960")]
		public UInt16Storage(DataColumn column)
		{
		}

		// Token: 0x06000C6D RID: 3181 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C6D")]
		[Address(RVA = "0xB25A80", Offset = "0xB24E80", VA = "0x10B25A80", Slot = "4")]
		public override object Aggregate(int[] records, AggregateType kind)
		{
			return null;
		}

		// Token: 0x06000C6E RID: 3182 RVA: 0x0000734C File Offset: 0x0000554C
		[Token(Token = "0x6000C6E")]
		[Address(RVA = "0xB262E0", Offset = "0xB256E0", VA = "0x10B262E0", Slot = "5")]
		public override int Compare(int recordNo1, int recordNo2)
		{
			return 0;
		}

		// Token: 0x06000C6F RID: 3183 RVA: 0x00007364 File Offset: 0x00005564
		[Token(Token = "0x6000C6F")]
		[Address(RVA = "0xB26200", Offset = "0xB25600", VA = "0x10B26200", Slot = "6")]
		public override int CompareValueTo(int recordNo, object value)
		{
			return 0;
		}

		// Token: 0x06000C70 RID: 3184 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C70")]
		[Address(RVA = "0xB26400", Offset = "0xB25800", VA = "0x10B26400", Slot = "7")]
		public override object ConvertValue(object value)
		{
			return null;
		}

		// Token: 0x06000C71 RID: 3185 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000C71")]
		[Address(RVA = "0xB26600", Offset = "0xB25A00", VA = "0x10B26600", Slot = "8")]
		public override void Copy(int recordNo1, int recordNo2)
		{
		}

		// Token: 0x06000C72 RID: 3186 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C72")]
		[Address(RVA = "0xB266A0", Offset = "0xB25AA0", VA = "0x10B266A0", Slot = "9")]
		public override object Get(int record)
		{
			return null;
		}

		// Token: 0x06000C73 RID: 3187 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000C73")]
		[Address(RVA = "0xB26850", Offset = "0xB25C50", VA = "0x10B26850", Slot = "12")]
		public override void Set(int record, object value)
		{
		}

		// Token: 0x06000C74 RID: 3188 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000C74")]
		[Address(RVA = "0xB26740", Offset = "0xB25B40", VA = "0x10B26740", Slot = "13")]
		public override void SetCapacity(int capacity)
		{
		}

		// Token: 0x06000C75 RID: 3189 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C75")]
		[Address(RVA = "0xB264B0", Offset = "0xB258B0", VA = "0x10B264B0", Slot = "14")]
		public override object ConvertXmlToObject(string s)
		{
			return null;
		}

		// Token: 0x06000C76 RID: 3190 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C76")]
		[Address(RVA = "0xB26380", Offset = "0xB25780", VA = "0x10B26380", Slot = "16")]
		public override string ConvertObjectToXml(object value)
		{
			return null;
		}

		// Token: 0x06000C77 RID: 3191 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C77")]
		[Address(RVA = "0xB26660", Offset = "0xB25A60", VA = "0x10B26660", Slot = "18")]
		protected override object GetEmptyStorage(int recordCount)
		{
			return null;
		}

		// Token: 0x06000C78 RID: 3192 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000C78")]
		[Address(RVA = "0xB26520", Offset = "0xB25920", VA = "0x10B26520", Slot = "19")]
		protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex)
		{
		}

		// Token: 0x06000C79 RID: 3193 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000C79")]
		[Address(RVA = "0xB267E0", Offset = "0xB25BE0", VA = "0x10B267E0", Slot = "20")]
		protected override void SetStorage(object store, BitArray nullbits)
		{
		}

		// Token: 0x04000473 RID: 1139
		[Token(Token = "0x4000473")]
		private static readonly ushort s_defaultValue;

		// Token: 0x04000474 RID: 1140
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000474")]
		private ushort[] _values;
	}
}
