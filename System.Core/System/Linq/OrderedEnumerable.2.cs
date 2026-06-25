using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace System.Linq
{
	// Token: 0x02000036 RID: 54
	[Token(Token = "0x2000036")]
	internal class OrderedEnumerable<TElement, TKey> : OrderedEnumerable<TElement>
	{
		// Token: 0x0600015E RID: 350 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600015E")]
		[Address(RVA = "0xAF60F0", Offset = "0xAF54F0", VA = "0x10AF60F0")]
		internal OrderedEnumerable(IEnumerable<TElement> source, Func<TElement, TKey> keySelector, IComparer<TKey> comparer, bool descending)
		{
		}

		// Token: 0x0600015F RID: 351 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600015F")]
		[Address(RVA = "0xAF6060", Offset = "0xAF5460", VA = "0x10AF6060", Slot = "7")]
		internal override EnumerableSorter<TElement> GetEnumerableSorter(EnumerableSorter<TElement> next)
		{
			return null;
		}

		// Token: 0x04000092 RID: 146
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000092")]
		internal OrderedEnumerable<TElement> parent;

		// Token: 0x04000093 RID: 147
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000093")]
		internal Func<TElement, TKey> keySelector;

		// Token: 0x04000094 RID: 148
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000094")]
		internal IComparer<TKey> comparer;

		// Token: 0x04000095 RID: 149
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000095")]
		internal bool descending;
	}
}
