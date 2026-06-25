using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace System.Linq
{
	// Token: 0x02000031 RID: 49
	[Token(Token = "0x2000031")]
	internal class Set<TElement>
	{
		// Token: 0x0600014B RID: 331 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600014B")]
		[Address(RVA = "0xAF7170", Offset = "0xAF6570", VA = "0x10AF7170")]
		public Set(IEqualityComparer<TElement> comparer)
		{
		}

		// Token: 0x0600014C RID: 332 RVA: 0x00002610 File Offset: 0x00000810
		[Token(Token = "0x600014C")]
		[Address(RVA = "0xAF68F0", Offset = "0xAF5CF0", VA = "0x10AF68F0")]
		public bool Add(TElement value)
		{
			return default(bool);
		}

		// Token: 0x0600014D RID: 333 RVA: 0x00002628 File Offset: 0x00000828
		[Token(Token = "0x600014D")]
		[Address(RVA = "0xAF6B30", Offset = "0xAF5F30", VA = "0x10AF6B30")]
		private bool Find(TElement value, bool add)
		{
			return default(bool);
		}

		// Token: 0x0600014E RID: 334 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600014E")]
		[Address(RVA = "0xAF6E30", Offset = "0xAF6230", VA = "0x10AF6E30")]
		private void Resize()
		{
		}

		// Token: 0x0600014F RID: 335 RVA: 0x00002640 File Offset: 0x00000840
		[Token(Token = "0x600014F")]
		[Address(RVA = "0xAF6D40", Offset = "0xAF6140", VA = "0x10AF6D40")]
		internal int InternalGetHashCode(TElement value)
		{
			return 0;
		}

		// Token: 0x0400007F RID: 127
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400007F")]
		private int[] buckets;

		// Token: 0x04000080 RID: 128
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000080")]
		private Set<TElement>.Slot[] slots;

		// Token: 0x04000081 RID: 129
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000081")]
		private int count;

		// Token: 0x04000082 RID: 130
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000082")]
		private int freeList;

		// Token: 0x04000083 RID: 131
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000083")]
		private IEqualityComparer<TElement> comparer;

		// Token: 0x02000032 RID: 50
		[Token(Token = "0x2000032")]
		internal struct Slot
		{
			// Token: 0x04000084 RID: 132
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000084")]
			internal int hashCode;

			// Token: 0x04000085 RID: 133
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000085")]
			internal TElement value;

			// Token: 0x04000086 RID: 134
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000086")]
			internal int next;
		}
	}
}
