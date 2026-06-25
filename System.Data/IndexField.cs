using System;
using Cpp2IlInjected;

namespace System.Data
{
	// Token: 0x0200007B RID: 123
	[Token(Token = "0x200007B")]
	internal struct IndexField
	{
		// Token: 0x0600067F RID: 1663 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600067F")]
		[Address(RVA = "0x4CC470", Offset = "0x4CB870", VA = "0x104CC470")]
		internal IndexField(DataColumn column, bool isDescending)
		{
		}

		// Token: 0x06000680 RID: 1664 RVA: 0x000040F4 File Offset: 0x000022F4
		[Token(Token = "0x6000680")]
		[Address(RVA = "0x4CC490", Offset = "0x4CB890", VA = "0x104CC490")]
		public static bool operator ==(IndexField if1, IndexField if2)
		{
			return default(bool);
		}

		// Token: 0x06000681 RID: 1665 RVA: 0x0000410C File Offset: 0x0000230C
		[Token(Token = "0x6000681")]
		[Address(RVA = "0x4CC3A0", Offset = "0x4CB7A0", VA = "0x104CC3A0", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x06000682 RID: 1666 RVA: 0x00004124 File Offset: 0x00002324
		[Token(Token = "0x6000682")]
		[Address(RVA = "0x4CC420", Offset = "0x4CB820", VA = "0x104CC420", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x04000282 RID: 642
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000282")]
		public readonly DataColumn Column;

		// Token: 0x04000283 RID: 643
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000283")]
		public readonly bool IsDescending;
	}
}
