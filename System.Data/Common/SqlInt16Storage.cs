using System;
using System.Collections;
using System.Data.SqlTypes;
using Cpp2IlInjected;

namespace System.Data.Common
{
	// Token: 0x020000CF RID: 207
	[Token(Token = "0x20000CF")]
	internal sealed class SqlInt16Storage : DataStorage
	{
		// Token: 0x06000BC0 RID: 3008 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000BC0")]
		[Address(RVA = "0xB1C0A0", Offset = "0xB1B4A0", VA = "0x10B1C0A0")]
		public SqlInt16Storage(DataColumn column)
		{
		}

		// Token: 0x06000BC1 RID: 3009 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BC1")]
		[Address(RVA = "0xB1AC20", Offset = "0xB1A020", VA = "0x10B1AC20", Slot = "4")]
		public override object Aggregate(int[] records, AggregateType kind)
		{
			return null;
		}

		// Token: 0x06000BC2 RID: 3010 RVA: 0x00007004 File Offset: 0x00005204
		[Token(Token = "0x6000BC2")]
		[Address(RVA = "0xB1B9E0", Offset = "0xB1ADE0", VA = "0x10B1B9E0", Slot = "5")]
		public override int Compare(int recordNo1, int recordNo2)
		{
			return 0;
		}

		// Token: 0x06000BC3 RID: 3011 RVA: 0x0000701C File Offset: 0x0000521C
		[Token(Token = "0x6000BC3")]
		[Address(RVA = "0xB1B950", Offset = "0xB1AD50", VA = "0x10B1B950", Slot = "6")]
		public override int CompareValueTo(int recordNo, object value)
		{
			return 0;
		}

		// Token: 0x06000BC4 RID: 3012 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BC4")]
		[Address(RVA = "0xB1BBC0", Offset = "0xB1AFC0", VA = "0x10B1BBC0", Slot = "7")]
		public override object ConvertValue(object value)
		{
			return null;
		}

		// Token: 0x06000BC5 RID: 3013 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000BC5")]
		[Address(RVA = "0xB0CE40", Offset = "0xB0C240", VA = "0x10B0CE40", Slot = "8")]
		public override void Copy(int recordNo1, int recordNo2)
		{
		}

		// Token: 0x06000BC6 RID: 3014 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BC6")]
		[Address(RVA = "0xB1BEB0", Offset = "0xB1B2B0", VA = "0x10B1BEB0", Slot = "9")]
		public override object Get(int record)
		{
			return null;
		}

		// Token: 0x06000BC7 RID: 3015 RVA: 0x00007034 File Offset: 0x00005234
		[Token(Token = "0x6000BC7")]
		[Address(RVA = "0xB1BF20", Offset = "0xB1B320", VA = "0x10B1BF20", Slot = "11")]
		public override bool IsNull(int record)
		{
			return default(bool);
		}

		// Token: 0x06000BC8 RID: 3016 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000BC8")]
		[Address(RVA = "0xB1C060", Offset = "0xB1B460", VA = "0x10B1C060", Slot = "12")]
		public override void Set(int record, object value)
		{
		}

		// Token: 0x06000BC9 RID: 3017 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000BC9")]
		[Address(RVA = "0xB1BF60", Offset = "0xB1B360", VA = "0x10B1BF60", Slot = "13")]
		public override void SetCapacity(int capacity)
		{
		}

		// Token: 0x06000BCA RID: 3018 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BCA")]
		[Address(RVA = "0xB1BC10", Offset = "0xB1B010", VA = "0x10B1BC10", Slot = "14")]
		public override object ConvertXmlToObject(string s)
		{
			return null;
		}

		// Token: 0x06000BCB RID: 3019 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BCB")]
		[Address(RVA = "0xB1BA40", Offset = "0xB1AE40", VA = "0x10B1BA40", Slot = "16")]
		public override string ConvertObjectToXml(object value)
		{
			return null;
		}

		// Token: 0x06000BCC RID: 3020 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BCC")]
		[Address(RVA = "0xB1BE70", Offset = "0xB1B270", VA = "0x10B1BE70", Slot = "18")]
		protected override object GetEmptyStorage(int recordCount)
		{
			return null;
		}

		// Token: 0x06000BCD RID: 3021 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000BCD")]
		[Address(RVA = "0xB1BD90", Offset = "0xB1B190", VA = "0x10B1BD90", Slot = "19")]
		protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex)
		{
		}

		// Token: 0x06000BCE RID: 3022 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000BCE")]
		[Address(RVA = "0xB1C000", Offset = "0xB1B400", VA = "0x10B1C000", Slot = "20")]
		protected override void SetStorage(object store, BitArray nullbits)
		{
		}

		// Token: 0x04000464 RID: 1124
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000464")]
		private SqlInt16[] _values;
	}
}
