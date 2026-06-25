using System;
using System.Collections;
using System.Data.SqlTypes;
using Cpp2IlInjected;

namespace System.Data.Common
{
	// Token: 0x020000CC RID: 204
	[Token(Token = "0x20000CC")]
	internal sealed class SqlDecimalStorage : DataStorage
	{
		// Token: 0x06000B93 RID: 2963 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000B93")]
		[Address(RVA = "0xB18B10", Offset = "0xB17F10", VA = "0x10B18B10")]
		public SqlDecimalStorage(DataColumn column)
		{
		}

		// Token: 0x06000B94 RID: 2964 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B94")]
		[Address(RVA = "0xB17500", Offset = "0xB16900", VA = "0x10B17500", Slot = "4")]
		public override object Aggregate(int[] records, AggregateType kind)
		{
			return null;
		}

		// Token: 0x06000B95 RID: 2965 RVA: 0x00006F2C File Offset: 0x0000512C
		[Token(Token = "0x6000B95")]
		[Address(RVA = "0xB18350", Offset = "0xB17750", VA = "0x10B18350", Slot = "5")]
		public override int Compare(int recordNo1, int recordNo2)
		{
			return 0;
		}

		// Token: 0x06000B96 RID: 2966 RVA: 0x00006F44 File Offset: 0x00005144
		[Token(Token = "0x6000B96")]
		[Address(RVA = "0xB182B0", Offset = "0xB176B0", VA = "0x10B182B0", Slot = "6")]
		public override int CompareValueTo(int recordNo, object value)
		{
			return 0;
		}

		// Token: 0x06000B97 RID: 2967 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B97")]
		[Address(RVA = "0xB18540", Offset = "0xB17940", VA = "0x10B18540", Slot = "7")]
		public override object ConvertValue(object value)
		{
			return null;
		}

		// Token: 0x06000B98 RID: 2968 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000B98")]
		[Address(RVA = "0xB18860", Offset = "0xB17C60", VA = "0x10B18860", Slot = "8")]
		public override void Copy(int recordNo1, int recordNo2)
		{
		}

		// Token: 0x06000B99 RID: 2969 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B99")]
		[Address(RVA = "0xB18900", Offset = "0xB17D00", VA = "0x10B18900", Slot = "9")]
		public override object Get(int record)
		{
			return null;
		}

		// Token: 0x06000B9A RID: 2970 RVA: 0x00006F5C File Offset: 0x0000515C
		[Token(Token = "0x6000B9A")]
		[Address(RVA = "0xB18980", Offset = "0xB17D80", VA = "0x10B18980", Slot = "11")]
		public override bool IsNull(int record)
		{
			return default(bool);
		}

		// Token: 0x06000B9B RID: 2971 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000B9B")]
		[Address(RVA = "0xB18AB0", Offset = "0xB17EB0", VA = "0x10B18AB0", Slot = "12")]
		public override void Set(int record, object value)
		{
		}

		// Token: 0x06000B9C RID: 2972 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000B9C")]
		[Address(RVA = "0xB189C0", Offset = "0xB17DC0", VA = "0x10B189C0", Slot = "13")]
		public override void SetCapacity(int capacity)
		{
		}

		// Token: 0x06000B9D RID: 2973 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B9D")]
		[Address(RVA = "0xB185B0", Offset = "0xB179B0", VA = "0x10B185B0", Slot = "14")]
		public override object ConvertXmlToObject(string s)
		{
			return null;
		}

		// Token: 0x06000B9E RID: 2974 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B9E")]
		[Address(RVA = "0xB183C0", Offset = "0xB177C0", VA = "0x10B183C0", Slot = "16")]
		public override string ConvertObjectToXml(object value)
		{
			return null;
		}

		// Token: 0x06000B9F RID: 2975 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B9F")]
		[Address(RVA = "0xB188C0", Offset = "0xB17CC0", VA = "0x10B188C0", Slot = "18")]
		protected override object GetEmptyStorage(int recordCount)
		{
			return null;
		}

		// Token: 0x06000BA0 RID: 2976 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000BA0")]
		[Address(RVA = "0xB18750", Offset = "0xB17B50", VA = "0x10B18750", Slot = "19")]
		protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex)
		{
		}

		// Token: 0x06000BA1 RID: 2977 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000BA1")]
		[Address(RVA = "0xB18A50", Offset = "0xB17E50", VA = "0x10B18A50", Slot = "20")]
		protected override void SetStorage(object store, BitArray nullbits)
		{
		}

		// Token: 0x04000461 RID: 1121
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000461")]
		private SqlDecimal[] _values;
	}
}
