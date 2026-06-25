using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace System.Linq
{
	// Token: 0x02000038 RID: 56
	[Token(Token = "0x2000038")]
	internal class EnumerableSorter<TElement, TKey> : EnumerableSorter<TElement>
	{
		// Token: 0x06000165 RID: 357 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000165")]
		[Address(RVA = "0xAF0EC0", Offset = "0xAF02C0", VA = "0x10AF0EC0")]
		internal EnumerableSorter(Func<TElement, TKey> keySelector, IComparer<TKey> comparer, bool descending, EnumerableSorter<TElement> next)
		{
		}

		// Token: 0x06000166 RID: 358 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000166")]
		[Address(RVA = "0xAF0E00", Offset = "0xAF0200", VA = "0x10AF0E00", Slot = "4")]
		internal override void ComputeKeys(TElement[] elements, int count)
		{
		}

		// Token: 0x06000167 RID: 359 RVA: 0x00002670 File Offset: 0x00000870
		[Token(Token = "0x6000167")]
		[Address(RVA = "0xAF0CC0", Offset = "0xAF00C0", VA = "0x10AF0CC0", Slot = "5")]
		internal override int CompareKeys(int index1, int index2)
		{
			return 0;
		}

		// Token: 0x04000096 RID: 150
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000096")]
		internal Func<TElement, TKey> keySelector;

		// Token: 0x04000097 RID: 151
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000097")]
		internal IComparer<TKey> comparer;

		// Token: 0x04000098 RID: 152
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000098")]
		internal bool descending;

		// Token: 0x04000099 RID: 153
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000099")]
		internal EnumerableSorter<TElement> next;

		// Token: 0x0400009A RID: 154
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400009A")]
		internal TKey[] keys;
	}
}
