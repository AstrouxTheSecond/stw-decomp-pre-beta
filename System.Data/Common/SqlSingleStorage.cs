using System;
using System.Collections;
using System.Data.SqlTypes;
using Cpp2IlInjected;

namespace System.Data.Common
{
	// Token: 0x020000D3 RID: 211
	[Token(Token = "0x20000D3")]
	internal sealed class SqlSingleStorage : DataStorage
	{
		// Token: 0x06000BFC RID: 3068 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000BFC")]
		[Address(RVA = "0xB218D0", Offset = "0xB20CD0", VA = "0x10B218D0")]
		public SqlSingleStorage(DataColumn column)
		{
		}

		// Token: 0x06000BFD RID: 3069 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BFD")]
		[Address(RVA = "0xB20430", Offset = "0xB1F830", VA = "0x10B20430", Slot = "4")]
		public override object Aggregate(int[] records, AggregateType kind)
		{
			return null;
		}

		// Token: 0x06000BFE RID: 3070 RVA: 0x00007124 File Offset: 0x00005324
		[Token(Token = "0x6000BFE")]
		[Address(RVA = "0xB21220", Offset = "0xB20620", VA = "0x10B21220", Slot = "5")]
		public override int Compare(int recordNo1, int recordNo2)
		{
			return 0;
		}

		// Token: 0x06000BFF RID: 3071 RVA: 0x0000713C File Offset: 0x0000533C
		[Token(Token = "0x6000BFF")]
		[Address(RVA = "0xB21190", Offset = "0xB20590", VA = "0x10B21190", Slot = "6")]
		public override int CompareValueTo(int recordNo, object value)
		{
			return 0;
		}

		// Token: 0x06000C00 RID: 3072 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C00")]
		[Address(RVA = "0xB21400", Offset = "0xB20800", VA = "0x10B21400", Slot = "7")]
		public override object ConvertValue(object value)
		{
			return null;
		}

		// Token: 0x06000C01 RID: 3073 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000C01")]
		[Address(RVA = "0xB1D470", Offset = "0xB1C870", VA = "0x10B1D470", Slot = "8")]
		public override void Copy(int recordNo1, int recordNo2)
		{
		}

		// Token: 0x06000C02 RID: 3074 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C02")]
		[Address(RVA = "0xB21720", Offset = "0xB20B20", VA = "0x10B21720", Slot = "9")]
		public override object Get(int record)
		{
			return null;
		}

		// Token: 0x06000C03 RID: 3075 RVA: 0x00007154 File Offset: 0x00005354
		[Token(Token = "0x6000C03")]
		[Address(RVA = "0xB1D580", Offset = "0xB1C980", VA = "0x10B1D580", Slot = "11")]
		public override bool IsNull(int record)
		{
			return default(bool);
		}

		// Token: 0x06000C04 RID: 3076 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000C04")]
		[Address(RVA = "0xB21880", Offset = "0xB20C80", VA = "0x10B21880", Slot = "12")]
		public override void Set(int record, object value)
		{
		}

		// Token: 0x06000C05 RID: 3077 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000C05")]
		[Address(RVA = "0xB21790", Offset = "0xB20B90", VA = "0x10B21790", Slot = "13")]
		public override void SetCapacity(int capacity)
		{
		}

		// Token: 0x06000C06 RID: 3078 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C06")]
		[Address(RVA = "0xB21460", Offset = "0xB20860", VA = "0x10B21460", Slot = "14")]
		public override object ConvertXmlToObject(string s)
		{
			return null;
		}

		// Token: 0x06000C07 RID: 3079 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C07")]
		[Address(RVA = "0xB21280", Offset = "0xB20680", VA = "0x10B21280", Slot = "16")]
		public override string ConvertObjectToXml(object value)
		{
			return null;
		}

		// Token: 0x06000C08 RID: 3080 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C08")]
		[Address(RVA = "0xB216E0", Offset = "0xB20AE0", VA = "0x10B216E0", Slot = "18")]
		protected override object GetEmptyStorage(int recordCount)
		{
			return null;
		}

		// Token: 0x06000C09 RID: 3081 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000C09")]
		[Address(RVA = "0xB215E0", Offset = "0xB209E0", VA = "0x10B215E0", Slot = "19")]
		protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex)
		{
		}

		// Token: 0x06000C0A RID: 3082 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000C0A")]
		[Address(RVA = "0xB21820", Offset = "0xB20C20", VA = "0x10B21820", Slot = "20")]
		protected override void SetStorage(object store, BitArray nullbits)
		{
		}

		// Token: 0x04000468 RID: 1128
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000468")]
		private SqlSingle[] _values;
	}
}
