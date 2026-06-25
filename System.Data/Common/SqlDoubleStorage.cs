using System;
using System.Collections;
using System.Data.SqlTypes;
using Cpp2IlInjected;

namespace System.Data.Common
{
	// Token: 0x020000CD RID: 205
	[Token(Token = "0x20000CD")]
	internal sealed class SqlDoubleStorage : DataStorage
	{
		// Token: 0x06000BA2 RID: 2978 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000BA2")]
		[Address(RVA = "0xB1A120", Offset = "0xB19520", VA = "0x10B1A120")]
		public SqlDoubleStorage(DataColumn column)
		{
		}

		// Token: 0x06000BA3 RID: 2979 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BA3")]
		[Address(RVA = "0xB18C20", Offset = "0xB18020", VA = "0x10B18C20", Slot = "4")]
		public override object Aggregate(int[] records, AggregateType kind)
		{
			return null;
		}

		// Token: 0x06000BA4 RID: 2980 RVA: 0x00006F74 File Offset: 0x00005174
		[Token(Token = "0x6000BA4")]
		[Address(RVA = "0xB199C0", Offset = "0xB18DC0", VA = "0x10B199C0", Slot = "5")]
		public override int Compare(int recordNo1, int recordNo2)
		{
			return 0;
		}

		// Token: 0x06000BA5 RID: 2981 RVA: 0x00006F8C File Offset: 0x0000518C
		[Token(Token = "0x6000BA5")]
		[Address(RVA = "0xB19930", Offset = "0xB18D30", VA = "0x10B19930", Slot = "6")]
		public override int CompareValueTo(int recordNo, object value)
		{
			return 0;
		}

		// Token: 0x06000BA6 RID: 2982 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BA6")]
		[Address(RVA = "0xB19BB0", Offset = "0xB18FB0", VA = "0x10B19BB0", Slot = "7")]
		public override object ConvertValue(object value)
		{
			return null;
		}

		// Token: 0x06000BA7 RID: 2983 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000BA7")]
		[Address(RVA = "0xB19EA0", Offset = "0xB192A0", VA = "0x10B19EA0", Slot = "8")]
		public override void Copy(int recordNo1, int recordNo2)
		{
		}

		// Token: 0x06000BA8 RID: 2984 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BA8")]
		[Address(RVA = "0xB19F30", Offset = "0xB19330", VA = "0x10B19F30", Slot = "9")]
		public override object Get(int record)
		{
			return null;
		}

		// Token: 0x06000BA9 RID: 2985 RVA: 0x00006FA4 File Offset: 0x000051A4
		[Token(Token = "0x6000BA9")]
		[Address(RVA = "0xB19FA0", Offset = "0xB193A0", VA = "0x10B19FA0", Slot = "11")]
		public override bool IsNull(int record)
		{
			return default(bool);
		}

		// Token: 0x06000BAA RID: 2986 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000BAA")]
		[Address(RVA = "0xB1A0D0", Offset = "0xB194D0", VA = "0x10B1A0D0", Slot = "12")]
		public override void Set(int record, object value)
		{
		}

		// Token: 0x06000BAB RID: 2987 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000BAB")]
		[Address(RVA = "0xB19FE0", Offset = "0xB193E0", VA = "0x10B19FE0", Slot = "13")]
		public override void SetCapacity(int capacity)
		{
		}

		// Token: 0x06000BAC RID: 2988 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BAC")]
		[Address(RVA = "0xB19C10", Offset = "0xB19010", VA = "0x10B19C10", Slot = "14")]
		public override object ConvertXmlToObject(string s)
		{
			return null;
		}

		// Token: 0x06000BAD RID: 2989 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BAD")]
		[Address(RVA = "0xB19A30", Offset = "0xB18E30", VA = "0x10B19A30", Slot = "16")]
		public override string ConvertObjectToXml(object value)
		{
			return null;
		}

		// Token: 0x06000BAE RID: 2990 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BAE")]
		[Address(RVA = "0xB19EF0", Offset = "0xB192F0", VA = "0x10B19EF0", Slot = "18")]
		protected override object GetEmptyStorage(int recordCount)
		{
			return null;
		}

		// Token: 0x06000BAF RID: 2991 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000BAF")]
		[Address(RVA = "0xB19DA0", Offset = "0xB191A0", VA = "0x10B19DA0", Slot = "19")]
		protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex)
		{
		}

		// Token: 0x06000BB0 RID: 2992 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000BB0")]
		[Address(RVA = "0xB1A070", Offset = "0xB19470", VA = "0x10B1A070", Slot = "20")]
		protected override void SetStorage(object store, BitArray nullbits)
		{
		}

		// Token: 0x04000462 RID: 1122
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000462")]
		private SqlDouble[] _values;
	}
}
