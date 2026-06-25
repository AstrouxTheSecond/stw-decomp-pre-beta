using System;
using System.Collections;
using System.Data.SqlTypes;
using Cpp2IlInjected;

namespace System.Data.Common
{
	// Token: 0x020000C7 RID: 199
	[Token(Token = "0x20000C7")]
	internal sealed class SqlBinaryStorage : DataStorage
	{
		// Token: 0x06000B4A RID: 2890 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000B4A")]
		[Address(RVA = "0xB0D0B0", Offset = "0xB0C4B0", VA = "0x10B0D0B0")]
		public SqlBinaryStorage(DataColumn column)
		{
		}

		// Token: 0x06000B4B RID: 2891 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B4B")]
		[Address(RVA = "0xB0C700", Offset = "0xB0BB00", VA = "0x10B0C700", Slot = "4")]
		public override object Aggregate(int[] records, AggregateType kind)
		{
			return null;
		}

		// Token: 0x06000B4C RID: 2892 RVA: 0x00006DC4 File Offset: 0x00004FC4
		[Token(Token = "0x6000B4C")]
		[Address(RVA = "0xB0C9B0", Offset = "0xB0BDB0", VA = "0x10B0C9B0", Slot = "5")]
		public override int Compare(int recordNo1, int recordNo2)
		{
			return 0;
		}

		// Token: 0x06000B4D RID: 2893 RVA: 0x00006DDC File Offset: 0x00004FDC
		[Token(Token = "0x6000B4D")]
		[Address(RVA = "0xB0C920", Offset = "0xB0BD20", VA = "0x10B0C920", Slot = "6")]
		public override int CompareValueTo(int recordNo, object value)
		{
			return 0;
		}

		// Token: 0x06000B4E RID: 2894 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B4E")]
		[Address(RVA = "0xB0CB90", Offset = "0xB0BF90", VA = "0x10B0CB90", Slot = "7")]
		public override object ConvertValue(object value)
		{
			return null;
		}

		// Token: 0x06000B4F RID: 2895 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000B4F")]
		[Address(RVA = "0xB0CE40", Offset = "0xB0C240", VA = "0x10B0CE40", Slot = "8")]
		public override void Copy(int recordNo1, int recordNo2)
		{
		}

		// Token: 0x06000B50 RID: 2896 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B50")]
		[Address(RVA = "0xB0CED0", Offset = "0xB0C2D0", VA = "0x10B0CED0", Slot = "9")]
		public override object Get(int record)
		{
			return null;
		}

		// Token: 0x06000B51 RID: 2897 RVA: 0x00006DF4 File Offset: 0x00004FF4
		[Token(Token = "0x6000B51")]
		[Address(RVA = "0xB0CF40", Offset = "0xB0C340", VA = "0x10B0CF40", Slot = "11")]
		public override bool IsNull(int record)
		{
			return default(bool);
		}

		// Token: 0x06000B52 RID: 2898 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000B52")]
		[Address(RVA = "0xB0D070", Offset = "0xB0C470", VA = "0x10B0D070", Slot = "12")]
		public override void Set(int record, object value)
		{
		}

		// Token: 0x06000B53 RID: 2899 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000B53")]
		[Address(RVA = "0xB0CF80", Offset = "0xB0C380", VA = "0x10B0CF80", Slot = "13")]
		public override void SetCapacity(int capacity)
		{
		}

		// Token: 0x06000B54 RID: 2900 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B54")]
		[Address(RVA = "0xB0CBE0", Offset = "0xB0BFE0", VA = "0x10B0CBE0", Slot = "14")]
		public override object ConvertXmlToObject(string s)
		{
			return null;
		}

		// Token: 0x06000B55 RID: 2901 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B55")]
		[Address(RVA = "0xB0CA10", Offset = "0xB0BE10", VA = "0x10B0CA10", Slot = "16")]
		public override string ConvertObjectToXml(object value)
		{
			return null;
		}

		// Token: 0x06000B56 RID: 2902 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B56")]
		[Address(RVA = "0xB0CE90", Offset = "0xB0C290", VA = "0x10B0CE90", Slot = "18")]
		protected override object GetEmptyStorage(int recordCount)
		{
			return null;
		}

		// Token: 0x06000B57 RID: 2903 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000B57")]
		[Address(RVA = "0xB0CD60", Offset = "0xB0C160", VA = "0x10B0CD60", Slot = "19")]
		protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex)
		{
		}

		// Token: 0x06000B58 RID: 2904 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000B58")]
		[Address(RVA = "0xB0D010", Offset = "0xB0C410", VA = "0x10B0D010", Slot = "20")]
		protected override void SetStorage(object store, BitArray nullbits)
		{
		}

		// Token: 0x0400045C RID: 1116
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400045C")]
		private SqlBinary[] _values;
	}
}
