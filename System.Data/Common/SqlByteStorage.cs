using System;
using System.Collections;
using System.Data.SqlTypes;
using Cpp2IlInjected;

namespace System.Data.Common
{
	// Token: 0x020000C8 RID: 200
	[Token(Token = "0x20000C8")]
	internal sealed class SqlByteStorage : DataStorage
	{
		// Token: 0x06000B59 RID: 2905 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000B59")]
		[Address(RVA = "0xB0F310", Offset = "0xB0E710", VA = "0x10B0F310")]
		public SqlByteStorage(DataColumn column)
		{
		}

		// Token: 0x06000B5A RID: 2906 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B5A")]
		[Address(RVA = "0xB0DE30", Offset = "0xB0D230", VA = "0x10B0DE30", Slot = "4")]
		public override object Aggregate(int[] records, AggregateType kind)
		{
			return null;
		}

		// Token: 0x06000B5B RID: 2907 RVA: 0x00006E0C File Offset: 0x0000500C
		[Token(Token = "0x6000B5B")]
		[Address(RVA = "0xB0EC00", Offset = "0xB0E000", VA = "0x10B0EC00", Slot = "5")]
		public override int Compare(int recordNo1, int recordNo2)
		{
			return 0;
		}

		// Token: 0x06000B5C RID: 2908 RVA: 0x00006E24 File Offset: 0x00005024
		[Token(Token = "0x6000B5C")]
		[Address(RVA = "0xB0EB70", Offset = "0xB0DF70", VA = "0x10B0EB70", Slot = "6")]
		public override int CompareValueTo(int recordNo, object value)
		{
			return 0;
		}

		// Token: 0x06000B5D RID: 2909 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B5D")]
		[Address(RVA = "0xB0EDE0", Offset = "0xB0E1E0", VA = "0x10B0EDE0", Slot = "7")]
		public override object ConvertValue(object value)
		{
			return null;
		}

		// Token: 0x06000B5E RID: 2910 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000B5E")]
		[Address(RVA = "0xB0F0A0", Offset = "0xB0E4A0", VA = "0x10B0F0A0", Slot = "8")]
		public override void Copy(int recordNo1, int recordNo2)
		{
		}

		// Token: 0x06000B5F RID: 2911 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B5F")]
		[Address(RVA = "0xB0F130", Offset = "0xB0E530", VA = "0x10B0F130", Slot = "9")]
		public override object Get(int record)
		{
			return null;
		}

		// Token: 0x06000B60 RID: 2912 RVA: 0x00006E3C File Offset: 0x0000503C
		[Token(Token = "0x6000B60")]
		[Address(RVA = "0xB0F1A0", Offset = "0xB0E5A0", VA = "0x10B0F1A0", Slot = "11")]
		public override bool IsNull(int record)
		{
			return default(bool);
		}

		// Token: 0x06000B61 RID: 2913 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000B61")]
		[Address(RVA = "0xB0F2D0", Offset = "0xB0E6D0", VA = "0x10B0F2D0", Slot = "12")]
		public override void Set(int record, object value)
		{
		}

		// Token: 0x06000B62 RID: 2914 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000B62")]
		[Address(RVA = "0xB0F1E0", Offset = "0xB0E5E0", VA = "0x10B0F1E0", Slot = "13")]
		public override void SetCapacity(int capacity)
		{
		}

		// Token: 0x06000B63 RID: 2915 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B63")]
		[Address(RVA = "0xB0EE30", Offset = "0xB0E230", VA = "0x10B0EE30", Slot = "14")]
		public override object ConvertXmlToObject(string s)
		{
			return null;
		}

		// Token: 0x06000B64 RID: 2916 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B64")]
		[Address(RVA = "0xB0EC60", Offset = "0xB0E060", VA = "0x10B0EC60", Slot = "16")]
		public override string ConvertObjectToXml(object value)
		{
			return null;
		}

		// Token: 0x06000B65 RID: 2917 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B65")]
		[Address(RVA = "0xB0F0F0", Offset = "0xB0E4F0", VA = "0x10B0F0F0", Slot = "18")]
		protected override object GetEmptyStorage(int recordCount)
		{
			return null;
		}

		// Token: 0x06000B66 RID: 2918 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000B66")]
		[Address(RVA = "0xB0EFB0", Offset = "0xB0E3B0", VA = "0x10B0EFB0", Slot = "19")]
		protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex)
		{
		}

		// Token: 0x06000B67 RID: 2919 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000B67")]
		[Address(RVA = "0xB0F270", Offset = "0xB0E670", VA = "0x10B0F270", Slot = "20")]
		protected override void SetStorage(object store, BitArray nullbits)
		{
		}

		// Token: 0x0400045D RID: 1117
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400045D")]
		private SqlByte[] _values;
	}
}
