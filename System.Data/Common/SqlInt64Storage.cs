using System;
using System.Collections;
using System.Data.SqlTypes;
using Cpp2IlInjected;

namespace System.Data.Common
{
	// Token: 0x020000D1 RID: 209
	[Token(Token = "0x20000D1")]
	internal sealed class SqlInt64Storage : DataStorage
	{
		// Token: 0x06000BDE RID: 3038 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000BDE")]
		[Address(RVA = "0xB1ED00", Offset = "0xB1E100", VA = "0x10B1ED00")]
		public SqlInt64Storage(DataColumn column)
		{
		}

		// Token: 0x06000BDF RID: 3039 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BDF")]
		[Address(RVA = "0xB1D800", Offset = "0xB1CC00", VA = "0x10B1D800", Slot = "4")]
		public override object Aggregate(int[] records, AggregateType kind)
		{
			return null;
		}

		// Token: 0x06000BE0 RID: 3040 RVA: 0x00007094 File Offset: 0x00005294
		[Token(Token = "0x6000BE0")]
		[Address(RVA = "0xB1E630", Offset = "0xB1DA30", VA = "0x10B1E630", Slot = "5")]
		public override int Compare(int recordNo1, int recordNo2)
		{
			return 0;
		}

		// Token: 0x06000BE1 RID: 3041 RVA: 0x000070AC File Offset: 0x000052AC
		[Token(Token = "0x6000BE1")]
		[Address(RVA = "0xB1E5A0", Offset = "0xB1D9A0", VA = "0x10B1E5A0", Slot = "6")]
		public override int CompareValueTo(int recordNo, object value)
		{
			return 0;
		}

		// Token: 0x06000BE2 RID: 3042 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BE2")]
		[Address(RVA = "0xB1E820", Offset = "0xB1DC20", VA = "0x10B1E820", Slot = "7")]
		public override object ConvertValue(object value)
		{
			return null;
		}

		// Token: 0x06000BE3 RID: 3043 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000BE3")]
		[Address(RVA = "0xB19EA0", Offset = "0xB192A0", VA = "0x10B19EA0", Slot = "8")]
		public override void Copy(int recordNo1, int recordNo2)
		{
		}

		// Token: 0x06000BE4 RID: 3044 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BE4")]
		[Address(RVA = "0xB1EB50", Offset = "0xB1DF50", VA = "0x10B1EB50", Slot = "9")]
		public override object Get(int record)
		{
			return null;
		}

		// Token: 0x06000BE5 RID: 3045 RVA: 0x000070C4 File Offset: 0x000052C4
		[Token(Token = "0x6000BE5")]
		[Address(RVA = "0xB19FA0", Offset = "0xB193A0", VA = "0x10B19FA0", Slot = "11")]
		public override bool IsNull(int record)
		{
			return default(bool);
		}

		// Token: 0x06000BE6 RID: 3046 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000BE6")]
		[Address(RVA = "0xB1ECB0", Offset = "0xB1E0B0", VA = "0x10B1ECB0", Slot = "12")]
		public override void Set(int record, object value)
		{
		}

		// Token: 0x06000BE7 RID: 3047 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000BE7")]
		[Address(RVA = "0xB1EBC0", Offset = "0xB1DFC0", VA = "0x10B1EBC0", Slot = "13")]
		public override void SetCapacity(int capacity)
		{
		}

		// Token: 0x06000BE8 RID: 3048 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BE8")]
		[Address(RVA = "0xB1E880", Offset = "0xB1DC80", VA = "0x10B1E880", Slot = "14")]
		public override object ConvertXmlToObject(string s)
		{
			return null;
		}

		// Token: 0x06000BE9 RID: 3049 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BE9")]
		[Address(RVA = "0xB1E6A0", Offset = "0xB1DAA0", VA = "0x10B1E6A0", Slot = "16")]
		public override string ConvertObjectToXml(object value)
		{
			return null;
		}

		// Token: 0x06000BEA RID: 3050 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BEA")]
		[Address(RVA = "0xB1EB10", Offset = "0xB1DF10", VA = "0x10B1EB10", Slot = "18")]
		protected override object GetEmptyStorage(int recordCount)
		{
			return null;
		}

		// Token: 0x06000BEB RID: 3051 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000BEB")]
		[Address(RVA = "0xB1EA10", Offset = "0xB1DE10", VA = "0x10B1EA10", Slot = "19")]
		protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex)
		{
		}

		// Token: 0x06000BEC RID: 3052 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000BEC")]
		[Address(RVA = "0xB1EC50", Offset = "0xB1E050", VA = "0x10B1EC50", Slot = "20")]
		protected override void SetStorage(object store, BitArray nullbits)
		{
		}

		// Token: 0x04000466 RID: 1126
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000466")]
		private SqlInt64[] _values;
	}
}
