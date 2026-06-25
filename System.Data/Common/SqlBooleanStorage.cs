using System;
using System.Collections;
using System.Data.SqlTypes;
using Cpp2IlInjected;

namespace System.Data.Common
{
	// Token: 0x020000D5 RID: 213
	[Token(Token = "0x20000D5")]
	internal sealed class SqlBooleanStorage : DataStorage
	{
		// Token: 0x06000C1C RID: 3100 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000C1C")]
		[Address(RVA = "0xB0DD40", Offset = "0xB0D140", VA = "0x10B0DD40")]
		public SqlBooleanStorage(DataColumn column)
		{
		}

		// Token: 0x06000C1D RID: 3101 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C1D")]
		[Address(RVA = "0xB0D1A0", Offset = "0xB0C5A0", VA = "0x10B0D1A0", Slot = "4")]
		public override object Aggregate(int[] records, AggregateType kind)
		{
			return null;
		}

		// Token: 0x06000C1E RID: 3102 RVA: 0x000071E4 File Offset: 0x000053E4
		[Token(Token = "0x6000C1E")]
		[Address(RVA = "0xB0D630", Offset = "0xB0CA30", VA = "0x10B0D630", Slot = "5")]
		public override int Compare(int recordNo1, int recordNo2)
		{
			return 0;
		}

		// Token: 0x06000C1F RID: 3103 RVA: 0x000071FC File Offset: 0x000053FC
		[Token(Token = "0x6000C1F")]
		[Address(RVA = "0xB0D5A0", Offset = "0xB0C9A0", VA = "0x10B0D5A0", Slot = "6")]
		public override int CompareValueTo(int recordNo, object value)
		{
			return 0;
		}

		// Token: 0x06000C20 RID: 3104 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C20")]
		[Address(RVA = "0xB0D810", Offset = "0xB0CC10", VA = "0x10B0D810", Slot = "7")]
		public override object ConvertValue(object value)
		{
			return null;
		}

		// Token: 0x06000C21 RID: 3105 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000C21")]
		[Address(RVA = "0xB0DAD0", Offset = "0xB0CED0", VA = "0x10B0DAD0", Slot = "8")]
		public override void Copy(int recordNo1, int recordNo2)
		{
		}

		// Token: 0x06000C22 RID: 3106 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C22")]
		[Address(RVA = "0xB0DB60", Offset = "0xB0CF60", VA = "0x10B0DB60", Slot = "9")]
		public override object Get(int record)
		{
			return null;
		}

		// Token: 0x06000C23 RID: 3107 RVA: 0x00007214 File Offset: 0x00005414
		[Token(Token = "0x6000C23")]
		[Address(RVA = "0xB0DBD0", Offset = "0xB0CFD0", VA = "0x10B0DBD0", Slot = "11")]
		public override bool IsNull(int record)
		{
			return default(bool);
		}

		// Token: 0x06000C24 RID: 3108 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000C24")]
		[Address(RVA = "0xB0DD00", Offset = "0xB0D100", VA = "0x10B0DD00", Slot = "12")]
		public override void Set(int record, object value)
		{
		}

		// Token: 0x06000C25 RID: 3109 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000C25")]
		[Address(RVA = "0xB0DC10", Offset = "0xB0D010", VA = "0x10B0DC10", Slot = "13")]
		public override void SetCapacity(int capacity)
		{
		}

		// Token: 0x06000C26 RID: 3110 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C26")]
		[Address(RVA = "0xB0D860", Offset = "0xB0CC60", VA = "0x10B0D860", Slot = "14")]
		public override object ConvertXmlToObject(string s)
		{
			return null;
		}

		// Token: 0x06000C27 RID: 3111 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C27")]
		[Address(RVA = "0xB0D690", Offset = "0xB0CA90", VA = "0x10B0D690", Slot = "16")]
		public override string ConvertObjectToXml(object value)
		{
			return null;
		}

		// Token: 0x06000C28 RID: 3112 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C28")]
		[Address(RVA = "0xB0DB20", Offset = "0xB0CF20", VA = "0x10B0DB20", Slot = "18")]
		protected override object GetEmptyStorage(int recordCount)
		{
			return null;
		}

		// Token: 0x06000C29 RID: 3113 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000C29")]
		[Address(RVA = "0xB0D9E0", Offset = "0xB0CDE0", VA = "0x10B0D9E0", Slot = "19")]
		protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex)
		{
		}

		// Token: 0x06000C2A RID: 3114 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000C2A")]
		[Address(RVA = "0xB0DCA0", Offset = "0xB0D0A0", VA = "0x10B0DCA0", Slot = "20")]
		protected override void SetStorage(object store, BitArray nullbits)
		{
		}

		// Token: 0x0400046A RID: 1130
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400046A")]
		private SqlBoolean[] _values;
	}
}
