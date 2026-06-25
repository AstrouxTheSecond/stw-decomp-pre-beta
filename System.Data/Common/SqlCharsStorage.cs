using System;
using System.Collections;
using System.Data.SqlTypes;
using Cpp2IlInjected;

namespace System.Data.Common
{
	// Token: 0x020000CA RID: 202
	[Token(Token = "0x20000CA")]
	internal sealed class SqlCharsStorage : DataStorage
	{
		// Token: 0x06000B76 RID: 2934 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000B76")]
		[Address(RVA = "0xB10680", Offset = "0xB0FA80", VA = "0x10B10680")]
		public SqlCharsStorage(DataColumn column)
		{
		}

		// Token: 0x06000B77 RID: 2935 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B77")]
		[Address(RVA = "0xB0FDB0", Offset = "0xB0F1B0", VA = "0x10B0FDB0", Slot = "4")]
		public override object Aggregate(int[] records, AggregateType kind)
		{
			return null;
		}

		// Token: 0x06000B78 RID: 2936 RVA: 0x00006E9C File Offset: 0x0000509C
		[Token(Token = "0x6000B78")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "5")]
		public override int Compare(int recordNo1, int recordNo2)
		{
			return 0;
		}

		// Token: 0x06000B79 RID: 2937 RVA: 0x00006EB4 File Offset: 0x000050B4
		[Token(Token = "0x6000B79")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "6")]
		public override int CompareValueTo(int recordNo, object value)
		{
			return 0;
		}

		// Token: 0x06000B7A RID: 2938 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000B7A")]
		[Address(RVA = "0x7CEAB0", Offset = "0x7CDEB0", VA = "0x107CEAB0", Slot = "8")]
		public override void Copy(int recordNo1, int recordNo2)
		{
		}

		// Token: 0x06000B7B RID: 2939 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B7B")]
		[Address(RVA = "0xB0FA80", Offset = "0xB0EE80", VA = "0x10B0FA80", Slot = "9")]
		public override object Get(int record)
		{
			return null;
		}

		// Token: 0x06000B7C RID: 2940 RVA: 0x00006ECC File Offset: 0x000050CC
		[Token(Token = "0x6000B7C")]
		[Address(RVA = "0xB0FAB0", Offset = "0xB0EEB0", VA = "0x10B0FAB0", Slot = "11")]
		public override bool IsNull(int record)
		{
			return default(bool);
		}

		// Token: 0x06000B7D RID: 2941 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000B7D")]
		[Address(RVA = "0xB10550", Offset = "0xB0F950", VA = "0x10B10550", Slot = "12")]
		public override void Set(int record, object value)
		{
		}

		// Token: 0x06000B7E RID: 2942 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000B7E")]
		[Address(RVA = "0xB10460", Offset = "0xB0F860", VA = "0x10B10460", Slot = "13")]
		public override void SetCapacity(int capacity)
		{
		}

		// Token: 0x06000B7F RID: 2943 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B7F")]
		[Address(RVA = "0xB10140", Offset = "0xB0F540", VA = "0x10B10140", Slot = "14")]
		public override object ConvertXmlToObject(string s)
		{
			return null;
		}

		// Token: 0x06000B80 RID: 2944 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B80")]
		[Address(RVA = "0xB0FFC0", Offset = "0xB0F3C0", VA = "0x10B0FFC0", Slot = "16")]
		public override string ConvertObjectToXml(object value)
		{
			return null;
		}

		// Token: 0x06000B81 RID: 2945 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B81")]
		[Address(RVA = "0xB10420", Offset = "0xB0F820", VA = "0x10B10420", Slot = "18")]
		protected override object GetEmptyStorage(int recordCount)
		{
			return null;
		}

		// Token: 0x06000B82 RID: 2946 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000B82")]
		[Address(RVA = "0xB102F0", Offset = "0xB0F6F0", VA = "0x10B102F0", Slot = "19")]
		protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex)
		{
		}

		// Token: 0x06000B83 RID: 2947 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000B83")]
		[Address(RVA = "0xB104F0", Offset = "0xB0F8F0", VA = "0x10B104F0", Slot = "20")]
		protected override void SetStorage(object store, BitArray nullbits)
		{
		}

		// Token: 0x0400045F RID: 1119
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400045F")]
		private SqlChars[] _values;
	}
}
