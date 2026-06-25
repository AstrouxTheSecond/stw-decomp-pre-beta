using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Data.Common
{
	// Token: 0x020000B7 RID: 183
	[Token(Token = "0x20000B7")]
	internal sealed class ByteStorage : DataStorage
	{
		// Token: 0x06000A5E RID: 2654 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000A5E")]
		[Address(RVA = "0x7C1050", Offset = "0x7C0450", VA = "0x107C1050")]
		internal ByteStorage(DataColumn column)
		{
		}

		// Token: 0x06000A5F RID: 2655 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A5F")]
		[Address(RVA = "0x7C0100", Offset = "0x7BF500", VA = "0x107C0100", Slot = "4")]
		public override object Aggregate(int[] records, AggregateType kind)
		{
			return null;
		}

		// Token: 0x06000A60 RID: 2656 RVA: 0x00006884 File Offset: 0x00004A84
		[Token(Token = "0x6000A60")]
		[Address(RVA = "0x7C0970", Offset = "0x7BFD70", VA = "0x107C0970", Slot = "5")]
		public override int Compare(int recordNo1, int recordNo2)
		{
			return 0;
		}

		// Token: 0x06000A61 RID: 2657 RVA: 0x0000689C File Offset: 0x00004A9C
		[Token(Token = "0x6000A61")]
		[Address(RVA = "0x7C0880", Offset = "0x7BFC80", VA = "0x107C0880", Slot = "6")]
		public override int CompareValueTo(int recordNo, object value)
		{
			return 0;
		}

		// Token: 0x06000A62 RID: 2658 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A62")]
		[Address(RVA = "0x7C0AA0", Offset = "0x7BFEA0", VA = "0x107C0AA0", Slot = "7")]
		public override object ConvertValue(object value)
		{
			return null;
		}

		// Token: 0x06000A63 RID: 2659 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000A63")]
		[Address(RVA = "0x7C0CB0", Offset = "0x7C00B0", VA = "0x107C0CB0", Slot = "8")]
		public override void Copy(int recordNo1, int recordNo2)
		{
		}

		// Token: 0x06000A64 RID: 2660 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A64")]
		[Address(RVA = "0x7C0D70", Offset = "0x7C0170", VA = "0x107C0D70", Slot = "9")]
		public override object Get(int record)
		{
			return null;
		}

		// Token: 0x06000A65 RID: 2661 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000A65")]
		[Address(RVA = "0x7C0F10", Offset = "0x7C0310", VA = "0x107C0F10", Slot = "12")]
		public override void Set(int record, object value)
		{
		}

		// Token: 0x06000A66 RID: 2662 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000A66")]
		[Address(RVA = "0x7C0E00", Offset = "0x7C0200", VA = "0x107C0E00", Slot = "13")]
		public override void SetCapacity(int capacity)
		{
		}

		// Token: 0x06000A67 RID: 2663 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A67")]
		[Address(RVA = "0x7C0B50", Offset = "0x7BFF50", VA = "0x107C0B50", Slot = "14")]
		public override object ConvertXmlToObject(string s)
		{
			return null;
		}

		// Token: 0x06000A68 RID: 2664 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A68")]
		[Address(RVA = "0x7C0A20", Offset = "0x7BFE20", VA = "0x107C0A20", Slot = "16")]
		public override string ConvertObjectToXml(object value)
		{
			return null;
		}

		// Token: 0x06000A69 RID: 2665 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A69")]
		[Address(RVA = "0x7C0D30", Offset = "0x7C0130", VA = "0x107C0D30", Slot = "18")]
		protected override object GetEmptyStorage(int recordCount)
		{
			return null;
		}

		// Token: 0x06000A6A RID: 2666 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000A6A")]
		[Address(RVA = "0x7C0BC0", Offset = "0x7BFFC0", VA = "0x107C0BC0", Slot = "19")]
		protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex)
		{
		}

		// Token: 0x06000A6B RID: 2667 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000A6B")]
		[Address(RVA = "0x7C0EA0", Offset = "0x7C02A0", VA = "0x107C0EA0", Slot = "20")]
		protected override void SetStorage(object store, BitArray nullbits)
		{
		}

		// Token: 0x0400040A RID: 1034
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400040A")]
		private byte[] _values;
	}
}
