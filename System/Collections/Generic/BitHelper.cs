using System;
using Cpp2IlInjected;

namespace System.Collections.Generic
{
	// Token: 0x02000231 RID: 561
	[Token(Token = "0x2000231")]
	internal sealed class BitHelper
	{
		// Token: 0x06000D8B RID: 3467 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D8B")]
		[Address(RVA = "0x450AD0", Offset = "0x44FED0", VA = "0x10450AD0")]
		internal unsafe BitHelper(int* bitArrayPtr, int length)
		{
		}

		// Token: 0x06000D8C RID: 3468 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D8C")]
		[Address(RVA = "0x450B00", Offset = "0x44FF00", VA = "0x10450B00")]
		internal BitHelper(int[] bitArray, int length)
		{
		}

		// Token: 0x06000D8D RID: 3469 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D8D")]
		[Address(RVA = "0x450A40", Offset = "0x44FE40", VA = "0x10450A40")]
		internal void MarkBit(int bitPosition)
		{
		}

		// Token: 0x06000D8E RID: 3470 RVA: 0x00006E28 File Offset: 0x00005028
		[Token(Token = "0x6000D8E")]
		[Address(RVA = "0x4509C0", Offset = "0x44FDC0", VA = "0x104509C0")]
		internal bool IsMarked(int bitPosition)
		{
			return default(bool);
		}

		// Token: 0x06000D8F RID: 3471 RVA: 0x00006E40 File Offset: 0x00005040
		[Token(Token = "0x6000D8F")]
		[Address(RVA = "0x450AB0", Offset = "0x44FEB0", VA = "0x10450AB0")]
		internal static int ToIntArrayLength(int n)
		{
			return 0;
		}

		// Token: 0x040009BF RID: 2495
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40009BF")]
		private readonly int _length;

		// Token: 0x040009C0 RID: 2496
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40009C0")]
		private unsafe readonly int* _arrayPtr;

		// Token: 0x040009C1 RID: 2497
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40009C1")]
		private readonly int[] _array;

		// Token: 0x040009C2 RID: 2498
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40009C2")]
		private readonly bool _useStackAlloc;
	}
}
