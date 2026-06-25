using System;
using System.Collections;
using System.Data.SqlTypes;
using Cpp2IlInjected;

namespace System.Data.Common
{
	// Token: 0x020000CB RID: 203
	[Token(Token = "0x20000CB")]
	internal sealed class SqlDateTimeStorage : DataStorage
	{
		// Token: 0x06000B84 RID: 2948 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000B84")]
		[Address(RVA = "0xB173F0", Offset = "0xB167F0", VA = "0x10B173F0")]
		public SqlDateTimeStorage(DataColumn column)
		{
		}

		// Token: 0x06000B85 RID: 2949 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B85")]
		[Address(RVA = "0xB166B0", Offset = "0xB15AB0", VA = "0x10B166B0", Slot = "4")]
		public override object Aggregate(int[] records, AggregateType kind)
		{
			return null;
		}

		// Token: 0x06000B86 RID: 2950 RVA: 0x00006EE4 File Offset: 0x000050E4
		[Token(Token = "0x6000B86")]
		[Address(RVA = "0xB16C40", Offset = "0xB16040", VA = "0x10B16C40", Slot = "5")]
		public override int Compare(int recordNo1, int recordNo2)
		{
			return 0;
		}

		// Token: 0x06000B87 RID: 2951 RVA: 0x00006EFC File Offset: 0x000050FC
		[Token(Token = "0x6000B87")]
		[Address(RVA = "0xB16BA0", Offset = "0xB15FA0", VA = "0x10B16BA0", Slot = "6")]
		public override int CompareValueTo(int recordNo, object value)
		{
			return 0;
		}

		// Token: 0x06000B88 RID: 2952 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B88")]
		[Address(RVA = "0xB16E30", Offset = "0xB16230", VA = "0x10B16E30", Slot = "7")]
		public override object ConvertValue(object value)
		{
			return null;
		}

		// Token: 0x06000B89 RID: 2953 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000B89")]
		[Address(RVA = "0xB17140", Offset = "0xB16540", VA = "0x10B17140", Slot = "8")]
		public override void Copy(int recordNo1, int recordNo2)
		{
		}

		// Token: 0x06000B8A RID: 2954 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B8A")]
		[Address(RVA = "0xB171E0", Offset = "0xB165E0", VA = "0x10B171E0", Slot = "9")]
		public override object Get(int record)
		{
			return null;
		}

		// Token: 0x06000B8B RID: 2955 RVA: 0x00006F14 File Offset: 0x00005114
		[Token(Token = "0x6000B8B")]
		[Address(RVA = "0xB17260", Offset = "0xB16660", VA = "0x10B17260", Slot = "11")]
		public override bool IsNull(int record)
		{
			return default(bool);
		}

		// Token: 0x06000B8C RID: 2956 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000B8C")]
		[Address(RVA = "0xB17390", Offset = "0xB16790", VA = "0x10B17390", Slot = "12")]
		public override void Set(int record, object value)
		{
		}

		// Token: 0x06000B8D RID: 2957 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000B8D")]
		[Address(RVA = "0xB172A0", Offset = "0xB166A0", VA = "0x10B172A0", Slot = "13")]
		public override void SetCapacity(int capacity)
		{
		}

		// Token: 0x06000B8E RID: 2958 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B8E")]
		[Address(RVA = "0xB16EA0", Offset = "0xB162A0", VA = "0x10B16EA0", Slot = "14")]
		public override object ConvertXmlToObject(string s)
		{
			return null;
		}

		// Token: 0x06000B8F RID: 2959 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B8F")]
		[Address(RVA = "0xB16CB0", Offset = "0xB160B0", VA = "0x10B16CB0", Slot = "16")]
		public override string ConvertObjectToXml(object value)
		{
			return null;
		}

		// Token: 0x06000B90 RID: 2960 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B90")]
		[Address(RVA = "0xB171A0", Offset = "0xB165A0", VA = "0x10B171A0", Slot = "18")]
		protected override object GetEmptyStorage(int recordCount)
		{
			return null;
		}

		// Token: 0x06000B91 RID: 2961 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000B91")]
		[Address(RVA = "0xB17030", Offset = "0xB16430", VA = "0x10B17030", Slot = "19")]
		protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex)
		{
		}

		// Token: 0x06000B92 RID: 2962 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000B92")]
		[Address(RVA = "0xB17330", Offset = "0xB16730", VA = "0x10B17330", Slot = "20")]
		protected override void SetStorage(object store, BitArray nullbits)
		{
		}

		// Token: 0x04000460 RID: 1120
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000460")]
		private SqlDateTime[] _values;
	}
}
