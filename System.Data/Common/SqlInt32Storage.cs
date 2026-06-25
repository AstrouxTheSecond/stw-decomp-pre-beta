using System;
using System.Collections;
using System.Data.SqlTypes;
using Cpp2IlInjected;

namespace System.Data.Common
{
	// Token: 0x020000D0 RID: 208
	[Token(Token = "0x20000D0")]
	internal sealed class SqlInt32Storage : DataStorage
	{
		// Token: 0x06000BCF RID: 3023 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000BCF")]
		[Address(RVA = "0xB1D700", Offset = "0xB1CB00", VA = "0x10B1D700")]
		public SqlInt32Storage(DataColumn column)
		{
		}

		// Token: 0x06000BD0 RID: 3024 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BD0")]
		[Address(RVA = "0xB1C190", Offset = "0xB1B590", VA = "0x10B1C190", Slot = "4")]
		public override object Aggregate(int[] records, AggregateType kind)
		{
			return null;
		}

		// Token: 0x06000BD1 RID: 3025 RVA: 0x0000704C File Offset: 0x0000524C
		[Token(Token = "0x6000BD1")]
		[Address(RVA = "0xB1CFB0", Offset = "0xB1C3B0", VA = "0x10B1CFB0", Slot = "5")]
		public override int Compare(int recordNo1, int recordNo2)
		{
			return 0;
		}

		// Token: 0x06000BD2 RID: 3026 RVA: 0x00007064 File Offset: 0x00005264
		[Token(Token = "0x6000BD2")]
		[Address(RVA = "0xB1CF20", Offset = "0xB1C320", VA = "0x10B1CF20", Slot = "6")]
		public override int CompareValueTo(int recordNo, object value)
		{
			return 0;
		}

		// Token: 0x06000BD3 RID: 3027 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BD3")]
		[Address(RVA = "0xB1D190", Offset = "0xB1C590", VA = "0x10B1D190", Slot = "7")]
		public override object ConvertValue(object value)
		{
			return null;
		}

		// Token: 0x06000BD4 RID: 3028 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000BD4")]
		[Address(RVA = "0xB1D470", Offset = "0xB1C870", VA = "0x10B1D470", Slot = "8")]
		public override void Copy(int recordNo1, int recordNo2)
		{
		}

		// Token: 0x06000BD5 RID: 3029 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BD5")]
		[Address(RVA = "0xB1D510", Offset = "0xB1C910", VA = "0x10B1D510", Slot = "9")]
		public override object Get(int record)
		{
			return null;
		}

		// Token: 0x06000BD6 RID: 3030 RVA: 0x0000707C File Offset: 0x0000527C
		[Token(Token = "0x6000BD6")]
		[Address(RVA = "0xB1D580", Offset = "0xB1C980", VA = "0x10B1D580", Slot = "11")]
		public override bool IsNull(int record)
		{
			return default(bool);
		}

		// Token: 0x06000BD7 RID: 3031 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000BD7")]
		[Address(RVA = "0xB1D6B0", Offset = "0xB1CAB0", VA = "0x10B1D6B0", Slot = "12")]
		public override void Set(int record, object value)
		{
		}

		// Token: 0x06000BD8 RID: 3032 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000BD8")]
		[Address(RVA = "0xB1D5C0", Offset = "0xB1C9C0", VA = "0x10B1D5C0", Slot = "13")]
		public override void SetCapacity(int capacity)
		{
		}

		// Token: 0x06000BD9 RID: 3033 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BD9")]
		[Address(RVA = "0xB1D1F0", Offset = "0xB1C5F0", VA = "0x10B1D1F0", Slot = "14")]
		public override object ConvertXmlToObject(string s)
		{
			return null;
		}

		// Token: 0x06000BDA RID: 3034 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BDA")]
		[Address(RVA = "0xB1D010", Offset = "0xB1C410", VA = "0x10B1D010", Slot = "16")]
		public override string ConvertObjectToXml(object value)
		{
			return null;
		}

		// Token: 0x06000BDB RID: 3035 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BDB")]
		[Address(RVA = "0xB1D4D0", Offset = "0xB1C8D0", VA = "0x10B1D4D0", Slot = "18")]
		protected override object GetEmptyStorage(int recordCount)
		{
			return null;
		}

		// Token: 0x06000BDC RID: 3036 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000BDC")]
		[Address(RVA = "0xB1D370", Offset = "0xB1C770", VA = "0x10B1D370", Slot = "19")]
		protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex)
		{
		}

		// Token: 0x06000BDD RID: 3037 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000BDD")]
		[Address(RVA = "0xB1D650", Offset = "0xB1CA50", VA = "0x10B1D650", Slot = "20")]
		protected override void SetStorage(object store, BitArray nullbits)
		{
		}

		// Token: 0x04000465 RID: 1125
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000465")]
		private SqlInt32[] _values;
	}
}
