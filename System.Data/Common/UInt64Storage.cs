using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Data.Common
{
	// Token: 0x020000DC RID: 220
	[Token(Token = "0x20000DC")]
	internal sealed class UInt64Storage : DataStorage
	{
		// Token: 0x06000C88 RID: 3208 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000C88")]
		[Address(RVA = "0xB28920", Offset = "0xB27D20", VA = "0x10B28920")]
		public UInt64Storage(DataColumn column)
		{
		}

		// Token: 0x06000C89 RID: 3209 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C89")]
		[Address(RVA = "0xB279A0", Offset = "0xB26DA0", VA = "0x10B279A0", Slot = "4")]
		public override object Aggregate(int[] records, AggregateType kind)
		{
			return null;
		}

		// Token: 0x06000C8A RID: 3210 RVA: 0x000073AC File Offset: 0x000055AC
		[Token(Token = "0x6000C8A")]
		[Address(RVA = "0xB28260", Offset = "0xB27660", VA = "0x10B28260", Slot = "5")]
		public override int Compare(int recordNo1, int recordNo2)
		{
			return 0;
		}

		// Token: 0x06000C8B RID: 3211 RVA: 0x000073C4 File Offset: 0x000055C4
		[Token(Token = "0x6000C8B")]
		[Address(RVA = "0xB28170", Offset = "0xB27570", VA = "0x10B28170", Slot = "6")]
		public override int CompareValueTo(int recordNo, object value)
		{
			return 0;
		}

		// Token: 0x06000C8C RID: 3212 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C8C")]
		[Address(RVA = "0xB28400", Offset = "0xB27800", VA = "0x10B28400", Slot = "7")]
		public override object ConvertValue(object value)
		{
			return null;
		}

		// Token: 0x06000C8D RID: 3213 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000C8D")]
		[Address(RVA = "0xB25590", Offset = "0xB24990", VA = "0x10B25590", Slot = "8")]
		public override void Copy(int recordNo1, int recordNo2)
		{
		}

		// Token: 0x06000C8E RID: 3214 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C8E")]
		[Address(RVA = "0xB28650", Offset = "0xB27A50", VA = "0x10B28650", Slot = "9")]
		public override object Get(int record)
		{
			return null;
		}

		// Token: 0x06000C8F RID: 3215 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000C8F")]
		[Address(RVA = "0xB28810", Offset = "0xB27C10", VA = "0x10B28810", Slot = "12")]
		public override void Set(int record, object value)
		{
		}

		// Token: 0x06000C90 RID: 3216 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000C90")]
		[Address(RVA = "0xB28700", Offset = "0xB27B00", VA = "0x10B28700", Slot = "13")]
		public override void SetCapacity(int capacity)
		{
		}

		// Token: 0x06000C91 RID: 3217 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C91")]
		[Address(RVA = "0xB284B0", Offset = "0xB278B0", VA = "0x10B284B0", Slot = "14")]
		public override object ConvertXmlToObject(string s)
		{
			return null;
		}

		// Token: 0x06000C92 RID: 3218 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C92")]
		[Address(RVA = "0xB28380", Offset = "0xB27780", VA = "0x10B28380", Slot = "16")]
		public override string ConvertObjectToXml(object value)
		{
			return null;
		}

		// Token: 0x06000C93 RID: 3219 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C93")]
		[Address(RVA = "0xB28610", Offset = "0xB27A10", VA = "0x10B28610", Slot = "18")]
		protected override object GetEmptyStorage(int recordCount)
		{
			return null;
		}

		// Token: 0x06000C94 RID: 3220 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000C94")]
		[Address(RVA = "0xB28520", Offset = "0xB27920", VA = "0x10B28520", Slot = "19")]
		protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex)
		{
		}

		// Token: 0x06000C95 RID: 3221 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000C95")]
		[Address(RVA = "0xB287A0", Offset = "0xB27BA0", VA = "0x10B287A0", Slot = "20")]
		protected override void SetStorage(object store, BitArray nullbits)
		{
		}

		// Token: 0x04000477 RID: 1143
		[Token(Token = "0x4000477")]
		private static readonly ulong s_defaultValue;

		// Token: 0x04000478 RID: 1144
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000478")]
		private ulong[] _values;
	}
}
