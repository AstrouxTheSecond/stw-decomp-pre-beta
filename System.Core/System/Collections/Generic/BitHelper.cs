using System;
using Cpp2IlInjected;

namespace System.Collections.Generic
{
	// Token: 0x02000268 RID: 616
	[Token(Token = "0x2000268")]
	internal sealed class BitHelper
	{
		// Token: 0x06000BE2 RID: 3042 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BE2")]
		[Address(RVA = "0x450AD0", Offset = "0x44FED0", VA = "0x10450AD0")]
		internal unsafe BitHelper(int* bitArrayPtr, int length)
		{
		}

		// Token: 0x06000BE3 RID: 3043 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BE3")]
		[Address(RVA = "0x450B00", Offset = "0x44FF00", VA = "0x10450B00")]
		internal BitHelper(int[] bitArray, int length)
		{
		}

		// Token: 0x06000BE4 RID: 3044 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BE4")]
		[Address(RVA = "0x450A40", Offset = "0x44FE40", VA = "0x10450A40")]
		internal void MarkBit(int bitPosition)
		{
		}

		// Token: 0x06000BE5 RID: 3045 RVA: 0x000065D0 File Offset: 0x000047D0
		[Token(Token = "0x6000BE5")]
		[Address(RVA = "0x4509C0", Offset = "0x44FDC0", VA = "0x104509C0")]
		internal bool IsMarked(int bitPosition)
		{
			return default(bool);
		}

		// Token: 0x06000BE6 RID: 3046 RVA: 0x000065E8 File Offset: 0x000047E8
		[Token(Token = "0x6000BE6")]
		[Address(RVA = "0x450AB0", Offset = "0x44FEB0", VA = "0x10450AB0")]
		internal static int ToIntArrayLength(int n)
		{
			return 0;
		}

		// Token: 0x04000434 RID: 1076
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000434")]
		private readonly int _length;

		// Token: 0x04000435 RID: 1077
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000435")]
		private unsafe readonly int* _arrayPtr;

		// Token: 0x04000436 RID: 1078
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000436")]
		private readonly int[] _array;

		// Token: 0x04000437 RID: 1079
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000437")]
		private readonly bool _useStackAlloc;
	}
}
