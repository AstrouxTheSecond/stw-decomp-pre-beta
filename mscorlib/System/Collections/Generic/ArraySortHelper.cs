using System;
using Cpp2IlInjected;

namespace System.Collections.Generic
{
	// Token: 0x0200058E RID: 1422
	[Token(Token = "0x200058E")]
	internal class ArraySortHelper<T>
	{
		// Token: 0x060029E9 RID: 10729 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60029E9")]
		[Address(RVA = "0xF4AA10", Offset = "0xF49E10", VA = "0x10F4AA10")]
		public static void Sort(T[] keys, int index, int length, IComparer<T> comparer)
		{
		}

		// Token: 0x060029EA RID: 10730 RVA: 0x000165F0 File Offset: 0x000147F0
		[Token(Token = "0x60029EA")]
		[Address(RVA = "0xF44C50", Offset = "0xF44050", VA = "0x10F44C50")]
		public static int BinarySearch(T[] array, int index, int length, T value, IComparer<T> comparer)
		{
			return 0;
		}

		// Token: 0x060029EB RID: 10731 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60029EB")]
		[Address(RVA = "0xF4BDD0", Offset = "0xF4B1D0", VA = "0x10F4BDD0")]
		internal static void Sort(T[] keys, int index, int length, Comparison<T> comparer)
		{
		}

		// Token: 0x060029EC RID: 10732 RVA: 0x00016608 File Offset: 0x00014808
		[Token(Token = "0x60029EC")]
		[Address(RVA = "0xF47110", Offset = "0xF46510", VA = "0x10F47110")]
		internal static int InternalBinarySearch(T[] array, int index, int length, T value, IComparer<T> comparer)
		{
			return 0;
		}

		// Token: 0x060029ED RID: 10733 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60029ED")]
		[Address(RVA = "0xF4E150", Offset = "0xF4D550", VA = "0x10F4E150")]
		private static void SwapIfGreater(T[] keys, Comparison<T> comparer, int a, int b)
		{
		}

		// Token: 0x060029EE RID: 10734 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60029EE")]
		[Address(RVA = "0xF4E950", Offset = "0xF4DD50", VA = "0x10F4E950")]
		private static void Swap(T[] a, int i, int j)
		{
		}

		// Token: 0x060029EF RID: 10735 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60029EF")]
		[Address(RVA = "0xF478B0", Offset = "0xF46CB0", VA = "0x10F478B0")]
		internal static void IntrospectiveSort(T[] keys, int left, int length, Comparison<T> comparer)
		{
		}

		// Token: 0x060029F0 RID: 10736 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60029F0")]
		[Address(RVA = "0xF476C0", Offset = "0xF46AC0", VA = "0x10F476C0")]
		private static void IntroSort(T[] keys, int lo, int hi, int depthLimit, Comparison<T> comparer)
		{
		}

		// Token: 0x060029F1 RID: 10737 RVA: 0x00016620 File Offset: 0x00014820
		[Token(Token = "0x60029F1")]
		[Address(RVA = "0xF48CE0", Offset = "0xF480E0", VA = "0x10F48CE0")]
		private static int PickPivotAndPartition(T[] keys, int lo, int hi, Comparison<T> comparer)
		{
			return 0;
		}

		// Token: 0x060029F2 RID: 10738 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60029F2")]
		[Address(RVA = "0xF46380", Offset = "0xF45780", VA = "0x10F46380")]
		private static void Heapsort(T[] keys, int lo, int hi, Comparison<T> comparer)
		{
		}

		// Token: 0x060029F3 RID: 10739 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60029F3")]
		[Address(RVA = "0xF46140", Offset = "0xF45540", VA = "0x10F46140")]
		private static void DownHeap(T[] keys, int i, int n, int lo, Comparison<T> comparer)
		{
		}

		// Token: 0x060029F4 RID: 10740 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60029F4")]
		[Address(RVA = "0xF46B90", Offset = "0xF45F90", VA = "0x10F46B90")]
		private static void InsertionSort(T[] keys, int lo, int hi, Comparison<T> comparer)
		{
		}
	}
}
