using System;
using System.Collections;
using System.Data.SqlTypes;
using Cpp2IlInjected;

namespace System.Data.Common
{
	// Token: 0x020000D4 RID: 212
	[Token(Token = "0x20000D4")]
	internal sealed class SqlStringStorage : DataStorage
	{
		// Token: 0x06000C0B RID: 3083 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000C0B")]
		[Address(RVA = "0xB22670", Offset = "0xB21A70", VA = "0x10B22670")]
		public SqlStringStorage(DataColumn column)
		{
		}

		// Token: 0x06000C0C RID: 3084 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C0C")]
		[Address(RVA = "0xB219D0", Offset = "0xB20DD0", VA = "0x10B219D0", Slot = "4")]
		public override object Aggregate(int[] recordNos, AggregateType kind)
		{
			return null;
		}

		// Token: 0x06000C0D RID: 3085 RVA: 0x0000716C File Offset: 0x0000536C
		[Token(Token = "0x6000C0D")]
		[Address(RVA = "0xB21DF0", Offset = "0xB211F0", VA = "0x10B21DF0", Slot = "5")]
		public override int Compare(int recordNo1, int recordNo2)
		{
			return 0;
		}

		// Token: 0x06000C0E RID: 3086 RVA: 0x00007184 File Offset: 0x00005384
		[Token(Token = "0x6000C0E")]
		[Address(RVA = "0xB21E70", Offset = "0xB21270", VA = "0x10B21E70")]
		public int Compare(SqlString valueNo1, SqlString valueNo2)
		{
			return 0;
		}

		// Token: 0x06000C0F RID: 3087 RVA: 0x0000719C File Offset: 0x0000539C
		[Token(Token = "0x6000C0F")]
		[Address(RVA = "0xB21D30", Offset = "0xB21130", VA = "0x10B21D30", Slot = "6")]
		public override int CompareValueTo(int recordNo, object value)
		{
			return 0;
		}

		// Token: 0x06000C10 RID: 3088 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C10")]
		[Address(RVA = "0xB22090", Offset = "0xB21490", VA = "0x10B22090", Slot = "7")]
		public override object ConvertValue(object value)
		{
			return null;
		}

		// Token: 0x06000C11 RID: 3089 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000C11")]
		[Address(RVA = "0xB18860", Offset = "0xB17C60", VA = "0x10B18860", Slot = "8")]
		public override void Copy(int recordNo1, int recordNo2)
		{
		}

		// Token: 0x06000C12 RID: 3090 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C12")]
		[Address(RVA = "0xB22460", Offset = "0xB21860", VA = "0x10B22460", Slot = "9")]
		public override object Get(int record)
		{
			return null;
		}

		// Token: 0x06000C13 RID: 3091 RVA: 0x000071B4 File Offset: 0x000053B4
		[Token(Token = "0x6000C13")]
		[Address(RVA = "0xB223F0", Offset = "0xB217F0", VA = "0x10B223F0", Slot = "10")]
		public override int GetStringLength(int record)
		{
			return 0;
		}

		// Token: 0x06000C14 RID: 3092 RVA: 0x000071CC File Offset: 0x000053CC
		[Token(Token = "0x6000C14")]
		[Address(RVA = "0xB224E0", Offset = "0xB218E0", VA = "0x10B224E0", Slot = "11")]
		public override bool IsNull(int record)
		{
			return default(bool);
		}

		// Token: 0x06000C15 RID: 3093 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000C15")]
		[Address(RVA = "0xB22610", Offset = "0xB21A10", VA = "0x10B22610", Slot = "12")]
		public override void Set(int record, object value)
		{
		}

		// Token: 0x06000C16 RID: 3094 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000C16")]
		[Address(RVA = "0xB22520", Offset = "0xB21920", VA = "0x10B22520", Slot = "13")]
		public override void SetCapacity(int capacity)
		{
		}

		// Token: 0x06000C17 RID: 3095 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C17")]
		[Address(RVA = "0xB22100", Offset = "0xB21500", VA = "0x10B22100", Slot = "14")]
		public override object ConvertXmlToObject(string s)
		{
			return null;
		}

		// Token: 0x06000C18 RID: 3096 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C18")]
		[Address(RVA = "0xB21F10", Offset = "0xB21310", VA = "0x10B21F10", Slot = "16")]
		public override string ConvertObjectToXml(object value)
		{
			return null;
		}

		// Token: 0x06000C19 RID: 3097 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C19")]
		[Address(RVA = "0xB223B0", Offset = "0xB217B0", VA = "0x10B223B0", Slot = "18")]
		protected override object GetEmptyStorage(int recordCount)
		{
			return null;
		}

		// Token: 0x06000C1A RID: 3098 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000C1A")]
		[Address(RVA = "0xB222A0", Offset = "0xB216A0", VA = "0x10B222A0", Slot = "19")]
		protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex)
		{
		}

		// Token: 0x06000C1B RID: 3099 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000C1B")]
		[Address(RVA = "0xB225B0", Offset = "0xB219B0", VA = "0x10B225B0", Slot = "20")]
		protected override void SetStorage(object store, BitArray nullbits)
		{
		}

		// Token: 0x04000469 RID: 1129
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000469")]
		private SqlString[] _values;
	}
}
