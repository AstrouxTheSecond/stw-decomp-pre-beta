using System;
using System.Collections;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace System.Linq
{
	// Token: 0x02000033 RID: 51
	[Token(Token = "0x2000033")]
	internal class GroupedEnumerable<TSource, TKey, TElement> : IEnumerable<IGrouping<TKey, TElement>>, IEnumerable
	{
		// Token: 0x06000150 RID: 336 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000150")]
		[Address(RVA = "0xAF1D20", Offset = "0xAF1120", VA = "0x10AF1D20")]
		public GroupedEnumerable(IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TElement> elementSelector, IEqualityComparer<TKey> comparer)
		{
		}

		// Token: 0x06000151 RID: 337 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000151")]
		[Address(RVA = "0xAF1CA0", Offset = "0xAF10A0", VA = "0x10AF1CA0", Slot = "4")]
		public IEnumerator<IGrouping<TKey, TElement>> GetEnumerator()
		{
			return null;
		}

		// Token: 0x06000152 RID: 338 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000152")]
		[Address(RVA = "0xAF1CF0", Offset = "0xAF10F0", VA = "0x10AF1CF0", Slot = "5")]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		// Token: 0x04000087 RID: 135
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000087")]
		private IEnumerable<TSource> source;

		// Token: 0x04000088 RID: 136
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000088")]
		private Func<TSource, TKey> keySelector;

		// Token: 0x04000089 RID: 137
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000089")]
		private Func<TSource, TElement> elementSelector;

		// Token: 0x0400008A RID: 138
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400008A")]
		private IEqualityComparer<TKey> comparer;
	}
}
