using System;
using Cpp2IlInjected;

namespace System.Linq
{
	// Token: 0x02000037 RID: 55
	[Token(Token = "0x2000037")]
	internal abstract class EnumerableSorter<TElement>
	{
		// Token: 0x06000160 RID: 352
		[Token(Token = "0x6000160")]
		[Address(Slot = "4")]
		internal abstract void ComputeKeys(TElement[] elements, int count);

		// Token: 0x06000161 RID: 353
		[Token(Token = "0x6000161")]
		[Address(Slot = "5")]
		internal abstract int CompareKeys(int index1, int index2);

		// Token: 0x06000162 RID: 354 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000162")]
		[Address(RVA = "0xAF0C10", Offset = "0xAF0010", VA = "0x10AF0C10")]
		internal int[] Sort(TElement[] elements, int count)
		{
			return null;
		}

		// Token: 0x06000163 RID: 355 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000163")]
		[Address(RVA = "0xAF0A60", Offset = "0xAEFE60", VA = "0x10AF0A60")]
		private void QuickSort(int[] map, int left, int right)
		{
		}

		// Token: 0x06000164 RID: 356 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000164")]
		[Address(RVA = "0x4BAF50", Offset = "0x4BA350", VA = "0x104BAF50")]
		protected EnumerableSorter()
		{
		}
	}
}
