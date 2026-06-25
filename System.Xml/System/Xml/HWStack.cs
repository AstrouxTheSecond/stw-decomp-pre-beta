using System;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x020000CA RID: 202
	[Token(Token = "0x20000CA")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	internal class HWStack : ICloneable
	{
		// Token: 0x06000A66 RID: 2662 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A66")]
		[Address(RVA = "0x655E00", Offset = "0x655200", VA = "0x10655E00")]
		internal HWStack(int GrowthRate)
		{
		}

		// Token: 0x06000A67 RID: 2663 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A67")]
		[Address(RVA = "0x655DA0", Offset = "0x6551A0", VA = "0x10655DA0")]
		internal HWStack(int GrowthRate, int limit)
		{
		}

		// Token: 0x06000A68 RID: 2664 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A68")]
		[Address(RVA = "0x655CB0", Offset = "0x6550B0", VA = "0x10655CB0")]
		internal object Push()
		{
			return null;
		}

		// Token: 0x06000A69 RID: 2665 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A69")]
		[Address(RVA = "0x655C70", Offset = "0x655070", VA = "0x10655C70")]
		internal object Pop()
		{
			return null;
		}

		// Token: 0x06000A6A RID: 2666 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A6A")]
		[Address(RVA = "0x655C30", Offset = "0x655030", VA = "0x10655C30")]
		internal object Peek()
		{
			return null;
		}

		// Token: 0x06000A6B RID: 2667 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A6B")]
		[Address(RVA = "0x655B10", Offset = "0x654F10", VA = "0x10655B10")]
		internal void AddToTop(object o)
		{
		}

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x06000A6C RID: 2668 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000A6D RID: 2669 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170002FE")]
		internal object Item
		{
			[Token(Token = "0x6000A6C")]
			[Address(RVA = "0x655E60", Offset = "0x655260", VA = "0x10655E60")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000A6D")]
			[Address(RVA = "0x655EE0", Offset = "0x6552E0", VA = "0x10655EE0")]
			set
			{
			}
		}

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x06000A6E RID: 2670 RVA: 0x00005A78 File Offset: 0x00003C78
		[Token(Token = "0x170002FF")]
		internal int Length
		{
			[Token(Token = "0x6000A6E")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000A6F RID: 2671 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A6F")]
		[Address(RVA = "0x3E6490", Offset = "0x3E5890", VA = "0x103E6490")]
		private HWStack(object[] stack, int growthRate, int used, int size)
		{
		}

		// Token: 0x06000A70 RID: 2672 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A70")]
		[Address(RVA = "0x655B70", Offset = "0x654F70", VA = "0x10655B70", Slot = "4")]
		public object Clone()
		{
			return null;
		}

		// Token: 0x04000562 RID: 1378
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000562")]
		private object[] stack;

		// Token: 0x04000563 RID: 1379
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000563")]
		private int growthRate;

		// Token: 0x04000564 RID: 1380
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000564")]
		private int used;

		// Token: 0x04000565 RID: 1381
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000565")]
		private int size;

		// Token: 0x04000566 RID: 1382
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000566")]
		private int limit;
	}
}
