using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Data.Common
{
	// Token: 0x020000D8 RID: 216
	[Token(Token = "0x20000D8")]
	internal sealed class StringStorage : DataStorage
	{
		// Token: 0x06000C4C RID: 3148 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000C4C")]
		[Address(RVA = "0xB24250", Offset = "0xB23650", VA = "0x10B24250")]
		public StringStorage(DataColumn column)
		{
		}

		// Token: 0x06000C4D RID: 3149 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C4D")]
		[Address(RVA = "0xB23AB0", Offset = "0xB22EB0", VA = "0x10B23AB0", Slot = "4")]
		public override object Aggregate(int[] recordNos, AggregateType kind)
		{
			return null;
		}

		// Token: 0x06000C4E RID: 3150 RVA: 0x000072A4 File Offset: 0x000054A4
		[Token(Token = "0x6000C4E")]
		[Address(RVA = "0xB23E10", Offset = "0xB23210", VA = "0x10B23E10", Slot = "5")]
		public override int Compare(int recordNo1, int recordNo2)
		{
			return 0;
		}

		// Token: 0x06000C4F RID: 3151 RVA: 0x000072BC File Offset: 0x000054BC
		[Token(Token = "0x6000C4F")]
		[Address(RVA = "0xB23D70", Offset = "0xB23170", VA = "0x10B23D70", Slot = "6")]
		public override int CompareValueTo(int recordNo, object value)
		{
			return 0;
		}

		// Token: 0x06000C50 RID: 3152 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C50")]
		[Address(RVA = "0xB23EE0", Offset = "0xB232E0", VA = "0x10B23EE0", Slot = "7")]
		public override object ConvertValue(object value)
		{
			return null;
		}

		// Token: 0x06000C51 RID: 3153 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000C51")]
		[Address(RVA = "0x7CEAB0", Offset = "0x7CDEB0", VA = "0x107CEAB0", Slot = "8")]
		public override void Copy(int recordNo1, int recordNo2)
		{
		}

		// Token: 0x06000C52 RID: 3154 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C52")]
		[Address(RVA = "0x7CF1B0", Offset = "0x7CE5B0", VA = "0x107CF1B0", Slot = "9")]
		public override object Get(int recordNo)
		{
			return null;
		}

		// Token: 0x06000C53 RID: 3155 RVA: 0x000072D4 File Offset: 0x000054D4
		[Token(Token = "0x6000C53")]
		[Address(RVA = "0xB24080", Offset = "0xB23480", VA = "0x10B24080", Slot = "10")]
		public override int GetStringLength(int record)
		{
			return 0;
		}

		// Token: 0x06000C54 RID: 3156 RVA: 0x000072EC File Offset: 0x000054EC
		[Token(Token = "0x6000C54")]
		[Address(RVA = "0x7CF1F0", Offset = "0x7CE5F0", VA = "0x107CF1F0", Slot = "11")]
		public override bool IsNull(int record)
		{
			return default(bool);
		}

		// Token: 0x06000C55 RID: 3157 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000C55")]
		[Address(RVA = "0xB241B0", Offset = "0xB235B0", VA = "0x10B241B0", Slot = "12")]
		public override void Set(int record, object value)
		{
		}

		// Token: 0x06000C56 RID: 3158 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000C56")]
		[Address(RVA = "0xB240C0", Offset = "0xB234C0", VA = "0x10B240C0", Slot = "13")]
		public override void SetCapacity(int capacity)
		{
		}

		// Token: 0x06000C57 RID: 3159 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C57")]
		[Address(RVA = "0x3DFAA0", Offset = "0x3DEEA0", VA = "0x103DFAA0", Slot = "14")]
		public override object ConvertXmlToObject(string s)
		{
			return null;
		}

		// Token: 0x06000C58 RID: 3160 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C58")]
		[Address(RVA = "0xB23E90", Offset = "0xB23290", VA = "0x10B23E90", Slot = "16")]
		public override string ConvertObjectToXml(object value)
		{
			return null;
		}

		// Token: 0x06000C59 RID: 3161 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C59")]
		[Address(RVA = "0xB24040", Offset = "0xB23440", VA = "0x10B24040", Slot = "18")]
		protected override object GetEmptyStorage(int recordCount)
		{
			return null;
		}

		// Token: 0x06000C5A RID: 3162 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000C5A")]
		[Address(RVA = "0xB23F10", Offset = "0xB23310", VA = "0x10B23F10", Slot = "19")]
		protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex)
		{
		}

		// Token: 0x06000C5B RID: 3163 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000C5B")]
		[Address(RVA = "0xB24150", Offset = "0xB23550", VA = "0x10B24150", Slot = "20")]
		protected override void SetStorage(object store, BitArray nullbits)
		{
		}

		// Token: 0x04000470 RID: 1136
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000470")]
		private string[] _values;
	}
}
