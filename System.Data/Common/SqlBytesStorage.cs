using System;
using System.Collections;
using System.Data.SqlTypes;
using Cpp2IlInjected;

namespace System.Data.Common
{
	// Token: 0x020000C9 RID: 201
	[Token(Token = "0x20000C9")]
	internal sealed class SqlBytesStorage : DataStorage
	{
		// Token: 0x06000B68 RID: 2920 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000B68")]
		[Address(RVA = "0xB0FD10", Offset = "0xB0F110", VA = "0x10B0FD10")]
		public SqlBytesStorage(DataColumn column)
		{
		}

		// Token: 0x06000B69 RID: 2921 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B69")]
		[Address(RVA = "0xB0F400", Offset = "0xB0E800", VA = "0x10B0F400", Slot = "4")]
		public override object Aggregate(int[] records, AggregateType kind)
		{
			return null;
		}

		// Token: 0x06000B6A RID: 2922 RVA: 0x00006E54 File Offset: 0x00005054
		[Token(Token = "0x6000B6A")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "5")]
		public override int Compare(int recordNo1, int recordNo2)
		{
			return 0;
		}

		// Token: 0x06000B6B RID: 2923 RVA: 0x00006E6C File Offset: 0x0000506C
		[Token(Token = "0x6000B6B")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "6")]
		public override int CompareValueTo(int recordNo, object value)
		{
			return 0;
		}

		// Token: 0x06000B6C RID: 2924 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000B6C")]
		[Address(RVA = "0x7CEAB0", Offset = "0x7CDEB0", VA = "0x107CEAB0", Slot = "8")]
		public override void Copy(int recordNo1, int recordNo2)
		{
		}

		// Token: 0x06000B6D RID: 2925 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B6D")]
		[Address(RVA = "0xB0FA80", Offset = "0xB0EE80", VA = "0x10B0FA80", Slot = "9")]
		public override object Get(int record)
		{
			return null;
		}

		// Token: 0x06000B6E RID: 2926 RVA: 0x00006E84 File Offset: 0x00005084
		[Token(Token = "0x6000B6E")]
		[Address(RVA = "0xB0FAB0", Offset = "0xB0EEB0", VA = "0x10B0FAB0", Slot = "11")]
		public override bool IsNull(int record)
		{
			return default(bool);
		}

		// Token: 0x06000B6F RID: 2927 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000B6F")]
		[Address(RVA = "0xB0FBE0", Offset = "0xB0EFE0", VA = "0x10B0FBE0", Slot = "12")]
		public override void Set(int record, object value)
		{
		}

		// Token: 0x06000B70 RID: 2928 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000B70")]
		[Address(RVA = "0xB0FAF0", Offset = "0xB0EEF0", VA = "0x10B0FAF0", Slot = "13")]
		public override void SetCapacity(int capacity)
		{
		}

		// Token: 0x06000B71 RID: 2929 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B71")]
		[Address(RVA = "0xB0F790", Offset = "0xB0EB90", VA = "0x10B0F790", Slot = "14")]
		public override object ConvertXmlToObject(string s)
		{
			return null;
		}

		// Token: 0x06000B72 RID: 2930 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B72")]
		[Address(RVA = "0xB0F610", Offset = "0xB0EA10", VA = "0x10B0F610", Slot = "16")]
		public override string ConvertObjectToXml(object value)
		{
			return null;
		}

		// Token: 0x06000B73 RID: 2931 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B73")]
		[Address(RVA = "0xB0FA40", Offset = "0xB0EE40", VA = "0x10B0FA40", Slot = "18")]
		protected override object GetEmptyStorage(int recordCount)
		{
			return null;
		}

		// Token: 0x06000B74 RID: 2932 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000B74")]
		[Address(RVA = "0xB0F910", Offset = "0xB0ED10", VA = "0x10B0F910", Slot = "19")]
		protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex)
		{
		}

		// Token: 0x06000B75 RID: 2933 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000B75")]
		[Address(RVA = "0xB0FB80", Offset = "0xB0EF80", VA = "0x10B0FB80", Slot = "20")]
		protected override void SetStorage(object store, BitArray nullbits)
		{
		}

		// Token: 0x0400045E RID: 1118
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400045E")]
		private SqlBytes[] _values;
	}
}
