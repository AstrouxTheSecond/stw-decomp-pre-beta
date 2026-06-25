using System;
using Cpp2IlInjected;

namespace System.Collections.Generic
{
	// Token: 0x0200058F RID: 1423
	[Token(Token = "0x200058F")]
	internal class ArraySortHelper<TKey, TValue>
	{
		// Token: 0x17000667 RID: 1639
		// (get) Token: 0x060029F5 RID: 10741 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000667")]
		public static ArraySortHelper<TKey, TValue> Default
		{
			[Token(Token = "0x60029F5")]
			[Address(RVA = "0xF5AF00", Offset = "0xF5A300", VA = "0x10F5AF00")]
			get
			{
				return null;
			}
		}

		// Token: 0x060029F6 RID: 10742 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60029F6")]
		[Address(RVA = "0xF59620", Offset = "0xF58A20", VA = "0x10F59620")]
		private static ArraySortHelper<TKey, TValue> CreateArraySortHelper()
		{
			return null;
		}

		// Token: 0x060029F7 RID: 10743 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60029F7")]
		[Address(RVA = "0xF5A780", Offset = "0xF59B80", VA = "0x10F5A780")]
		public void Sort(TKey[] keys, TValue[] values, int index, int length, IComparer<TKey> comparer)
		{
		}

		// Token: 0x060029F8 RID: 10744 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60029F8")]
		[Address(RVA = "0xF5AA60", Offset = "0xF59E60", VA = "0x10F5AA60")]
		private static void SwapIfGreaterWithItems(TKey[] keys, TValue[] values, IComparer<TKey> comparer, int a, int b)
		{
		}

		// Token: 0x060029F9 RID: 10745 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60029F9")]
		[Address(RVA = "0xF5AD50", Offset = "0xF5A150", VA = "0x10F5AD50")]
		private static void Swap(TKey[] keys, TValue[] values, int i, int j)
		{
		}

		// Token: 0x060029FA RID: 10746 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60029FA")]
		[Address(RVA = "0xF5A0A0", Offset = "0xF594A0", VA = "0x10F5A0A0")]
		internal static void IntrospectiveSort(TKey[] keys, TValue[] values, int left, int length, IComparer<TKey> comparer)
		{
		}

		// Token: 0x060029FB RID: 10747 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60029FB")]
		[Address(RVA = "0xF59EA0", Offset = "0xF592A0", VA = "0x10F59EA0")]
		private static void IntroSort(TKey[] keys, TValue[] values, int lo, int hi, int depthLimit, IComparer<TKey> comparer)
		{
		}

		// Token: 0x060029FC RID: 10748 RVA: 0x00016638 File Offset: 0x00014838
		[Token(Token = "0x60029FC")]
		[Address(RVA = "0xF5A460", Offset = "0xF59860", VA = "0x10F5A460")]
		private static int PickPivotAndPartition(TKey[] keys, TValue[] values, int lo, int hi, IComparer<TKey> comparer)
		{
			return 0;
		}

		// Token: 0x060029FD RID: 10749 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60029FD")]
		[Address(RVA = "0xF59AE0", Offset = "0xF58EE0", VA = "0x10F59AE0")]
		private static void Heapsort(TKey[] keys, TValue[] values, int lo, int hi, IComparer<TKey> comparer)
		{
		}

		// Token: 0x060029FE RID: 10750 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60029FE")]
		[Address(RVA = "0xF59910", Offset = "0xF58D10", VA = "0x10F59910")]
		private static void DownHeap(TKey[] keys, TValue[] values, int i, int n, int lo, IComparer<TKey> comparer)
		{
		}

		// Token: 0x060029FF RID: 10751 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60029FF")]
		[Address(RVA = "0xF59C40", Offset = "0xF59040", VA = "0x10F59C40")]
		private static void InsertionSort(TKey[] keys, TValue[] values, int lo, int hi, IComparer<TKey> comparer)
		{
		}

		// Token: 0x06002A00 RID: 10752 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002A00")]
		[Address(RVA = "0x4BAF50", Offset = "0x4BA350", VA = "0x104BAF50")]
		public ArraySortHelper()
		{
		}

		// Token: 0x040017FA RID: 6138
		[Token(Token = "0x40017FA")]
		private static ArraySortHelper<TKey, TValue> s_defaultArraySortHelper;
	}
}
