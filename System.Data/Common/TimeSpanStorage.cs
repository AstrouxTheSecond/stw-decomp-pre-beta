using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Data.Common
{
	// Token: 0x020000D9 RID: 217
	[Token(Token = "0x20000D9")]
	internal sealed class TimeSpanStorage : DataStorage
	{
		// Token: 0x06000C5C RID: 3164 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000C5C")]
		[Address(RVA = "0xB259A0", Offset = "0xB24DA0", VA = "0x10B259A0")]
		public TimeSpanStorage(DataColumn column)
		{
		}

		// Token: 0x06000C5D RID: 3165 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C5D")]
		[Address(RVA = "0xB242F0", Offset = "0xB236F0", VA = "0x10B242F0", Slot = "4")]
		public override object Aggregate(int[] records, AggregateType kind)
		{
			return null;
		}

		// Token: 0x06000C5E RID: 3166 RVA: 0x00007304 File Offset: 0x00005504
		[Token(Token = "0x6000C5E")]
		[Address(RVA = "0xB24FC0", Offset = "0xB243C0", VA = "0x10B24FC0", Slot = "5")]
		public override int Compare(int recordNo1, int recordNo2)
		{
			return 0;
		}

		// Token: 0x06000C5F RID: 3167 RVA: 0x0000731C File Offset: 0x0000551C
		[Token(Token = "0x6000C5F")]
		[Address(RVA = "0xB24E50", Offset = "0xB24250", VA = "0x10B24E50", Slot = "6")]
		public override int CompareValueTo(int recordNo, object value)
		{
			return 0;
		}

		// Token: 0x06000C60 RID: 3168 RVA: 0x00007334 File Offset: 0x00005534
		[Token(Token = "0x6000C60")]
		[Address(RVA = "0xB251F0", Offset = "0xB245F0", VA = "0x10B251F0")]
		private static TimeSpan ConvertToTimeSpan(object value)
		{
			return default(TimeSpan);
		}

		// Token: 0x06000C61 RID: 3169 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C61")]
		[Address(RVA = "0xB253A0", Offset = "0xB247A0", VA = "0x10B253A0", Slot = "7")]
		public override object ConvertValue(object value)
		{
			return null;
		}

		// Token: 0x06000C62 RID: 3170 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000C62")]
		[Address(RVA = "0xB25590", Offset = "0xB24990", VA = "0x10B25590", Slot = "8")]
		public override void Copy(int recordNo1, int recordNo2)
		{
		}

		// Token: 0x06000C63 RID: 3171 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C63")]
		[Address(RVA = "0xB25640", Offset = "0xB24A40", VA = "0x10B25640", Slot = "9")]
		public override object Get(int record)
		{
			return null;
		}

		// Token: 0x06000C64 RID: 3172 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000C64")]
		[Address(RVA = "0xB25850", Offset = "0xB24C50", VA = "0x10B25850", Slot = "12")]
		public override void Set(int record, object value)
		{
		}

		// Token: 0x06000C65 RID: 3173 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000C65")]
		[Address(RVA = "0xB25740", Offset = "0xB24B40", VA = "0x10B25740", Slot = "13")]
		public override void SetCapacity(int capacity)
		{
		}

		// Token: 0x06000C66 RID: 3174 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C66")]
		[Address(RVA = "0xB25420", Offset = "0xB24820", VA = "0x10B25420", Slot = "14")]
		public override object ConvertXmlToObject(string s)
		{
			return null;
		}

		// Token: 0x06000C67 RID: 3175 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C67")]
		[Address(RVA = "0xB25170", Offset = "0xB24570", VA = "0x10B25170", Slot = "16")]
		public override string ConvertObjectToXml(object value)
		{
			return null;
		}

		// Token: 0x06000C68 RID: 3176 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C68")]
		[Address(RVA = "0xB25600", Offset = "0xB24A00", VA = "0x10B25600", Slot = "18")]
		protected override object GetEmptyStorage(int recordCount)
		{
			return null;
		}

		// Token: 0x06000C69 RID: 3177 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000C69")]
		[Address(RVA = "0xB25490", Offset = "0xB24890", VA = "0x10B25490", Slot = "19")]
		protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex)
		{
		}

		// Token: 0x06000C6A RID: 3178 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000C6A")]
		[Address(RVA = "0xB257E0", Offset = "0xB24BE0", VA = "0x10B257E0", Slot = "20")]
		protected override void SetStorage(object store, BitArray nullbits)
		{
		}

		// Token: 0x06000C6B RID: 3179 RVA: 0x0000206A File Offset: 0x0000026A
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000C6B")]
		[Address(RVA = "0xB25940", Offset = "0xB24D40", VA = "0x10B25940")]
		static TimeSpanStorage()
		{
		}

		// Token: 0x04000471 RID: 1137
		[Token(Token = "0x4000471")]
		private static readonly TimeSpan s_defaultValue;

		// Token: 0x04000472 RID: 1138
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000472")]
		private TimeSpan[] _values;
	}
}
