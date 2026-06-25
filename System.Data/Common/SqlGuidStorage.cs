using System;
using System.Collections;
using System.Data.SqlTypes;
using Cpp2IlInjected;

namespace System.Data.Common
{
	// Token: 0x020000CE RID: 206
	[Token(Token = "0x20000CE")]
	internal sealed class SqlGuidStorage : DataStorage
	{
		// Token: 0x06000BB1 RID: 2993 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000BB1")]
		[Address(RVA = "0xB1AB30", Offset = "0xB19F30", VA = "0x10B1AB30")]
		public SqlGuidStorage(DataColumn column)
		{
		}

		// Token: 0x06000BB2 RID: 2994 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BB2")]
		[Address(RVA = "0xB1A210", Offset = "0xB19610", VA = "0x10B1A210", Slot = "4")]
		public override object Aggregate(int[] records, AggregateType kind)
		{
			return null;
		}

		// Token: 0x06000BB3 RID: 2995 RVA: 0x00006FBC File Offset: 0x000051BC
		[Token(Token = "0x6000BB3")]
		[Address(RVA = "0xB1A4C0", Offset = "0xB198C0", VA = "0x10B1A4C0", Slot = "5")]
		public override int Compare(int recordNo1, int recordNo2)
		{
			return 0;
		}

		// Token: 0x06000BB4 RID: 2996 RVA: 0x00006FD4 File Offset: 0x000051D4
		[Token(Token = "0x6000BB4")]
		[Address(RVA = "0xB1A430", Offset = "0xB19830", VA = "0x10B1A430", Slot = "6")]
		public override int CompareValueTo(int recordNo, object value)
		{
			return 0;
		}

		// Token: 0x06000BB5 RID: 2997 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BB5")]
		[Address(RVA = "0xB1A6A0", Offset = "0xB19AA0", VA = "0x10B1A6A0", Slot = "7")]
		public override object ConvertValue(object value)
		{
			return null;
		}

		// Token: 0x06000BB6 RID: 2998 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000BB6")]
		[Address(RVA = "0xB0CE40", Offset = "0xB0C240", VA = "0x10B0CE40", Slot = "8")]
		public override void Copy(int recordNo1, int recordNo2)
		{
		}

		// Token: 0x06000BB7 RID: 2999 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BB7")]
		[Address(RVA = "0xB1A990", Offset = "0xB19D90", VA = "0x10B1A990", Slot = "9")]
		public override object Get(int record)
		{
			return null;
		}

		// Token: 0x06000BB8 RID: 3000 RVA: 0x00006FEC File Offset: 0x000051EC
		[Token(Token = "0x6000BB8")]
		[Address(RVA = "0xB0CF40", Offset = "0xB0C340", VA = "0x10B0CF40", Slot = "11")]
		public override bool IsNull(int record)
		{
			return default(bool);
		}

		// Token: 0x06000BB9 RID: 3001 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000BB9")]
		[Address(RVA = "0xB1AAF0", Offset = "0xB19EF0", VA = "0x10B1AAF0", Slot = "12")]
		public override void Set(int record, object value)
		{
		}

		// Token: 0x06000BBA RID: 3002 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000BBA")]
		[Address(RVA = "0xB1AA00", Offset = "0xB19E00", VA = "0x10B1AA00", Slot = "13")]
		public override void SetCapacity(int capacity)
		{
		}

		// Token: 0x06000BBB RID: 3003 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BBB")]
		[Address(RVA = "0xB1A6F0", Offset = "0xB19AF0", VA = "0x10B1A6F0", Slot = "14")]
		public override object ConvertXmlToObject(string s)
		{
			return null;
		}

		// Token: 0x06000BBC RID: 3004 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BBC")]
		[Address(RVA = "0xB1A520", Offset = "0xB19920", VA = "0x10B1A520", Slot = "16")]
		public override string ConvertObjectToXml(object value)
		{
			return null;
		}

		// Token: 0x06000BBD RID: 3005 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BBD")]
		[Address(RVA = "0xB1A950", Offset = "0xB19D50", VA = "0x10B1A950", Slot = "18")]
		protected override object GetEmptyStorage(int recordCount)
		{
			return null;
		}

		// Token: 0x06000BBE RID: 3006 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000BBE")]
		[Address(RVA = "0xB1A870", Offset = "0xB19C70", VA = "0x10B1A870", Slot = "19")]
		protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex)
		{
		}

		// Token: 0x06000BBF RID: 3007 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000BBF")]
		[Address(RVA = "0xB1AA90", Offset = "0xB19E90", VA = "0x10B1AA90", Slot = "20")]
		protected override void SetStorage(object store, BitArray nullbits)
		{
		}

		// Token: 0x04000463 RID: 1123
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000463")]
		private SqlGuid[] _values;
	}
}
