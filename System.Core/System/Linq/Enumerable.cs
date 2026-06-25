using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Linq
{
	/// <summary>Provides a set of <see langword="static" /> (<see langword="Shared" /> in Visual Basic) methods for querying objects that implement <see cref="T:System.Collections.Generic.IEnumerable`1" />.</summary>
	// Token: 0x0200001B RID: 27
	[Token(Token = "0x200001B")]
	public static class Enumerable
	{
		/// <summary>Filters a sequence of values based on a predicate.</summary>
		/// <param name="source">An <see cref="T:System.Collections.Generic.IEnumerable`1" /> to filter.</param>
		/// <param name="predicate">A function to test each element for a condition.</param>
		/// <typeparam name="TSource">The type of the elements of <paramref name="source" />.</typeparam>
		/// <returns>An <see cref="T:System.Collections.Generic.IEnumerable`1" /> that contains elements from the input sequence that satisfy the condition.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="source" /> or <paramref name="predicate" /> is <see langword="null" />.</exception>
		// Token: 0x060000A9 RID: 169 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000A9")]
		[Address(RVA = "0x3083C0", Offset = "0x3077C0", VA = "0x103083C0")]
		public static IEnumerable<TSource> Where<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
		{
			return null;
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000AA")]
		[Address(RVA = "0x307DD0", Offset = "0x3071D0", VA = "0x10307DD0")]
		public static IEnumerable<TResult> Select<TResult, TSource>(this IEnumerable<TSource> source, Func<TSource, TResult> selector)
		{
			return null;
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000AB")]
		[Address(RVA = "0x9B0D60", Offset = "0x9B0160", VA = "0x109B0D60")]
		private static Func<TSource, bool> CombinePredicates<TSource>(Func<TSource, bool> predicate1, Func<TSource, bool> predicate2)
		{
			return null;
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000AC")]
		[Address(RVA = "0x9B0DF0", Offset = "0x9B01F0", VA = "0x109B0DF0")]
		private static Func<TSource, TResult> CombineSelectors<TSource, TResult, TMiddle>(Func<TSource, TMiddle> selector1, Func<TMiddle, TResult> selector2)
		{
			return null;
		}

		// Token: 0x060000AD RID: 173 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000AD")]
		[Address(RVA = "0x306EB0", Offset = "0x3062B0", VA = "0x10306EB0")]
		public static IEnumerable<TResult> SelectMany<TResult, TSource>(this IEnumerable<TSource> source, Func<TSource, IEnumerable<TResult>> selector)
		{
			return null;
		}

		// Token: 0x060000AE RID: 174 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000AE")]
		[Address(RVA = "0x306E50", Offset = "0x306250", VA = "0x10306E50")]
		private static IEnumerable<TResult> SelectManyIterator<TResult, TSource>(IEnumerable<TSource> source, Func<TSource, IEnumerable<TResult>> selector)
		{
			return null;
		}

		/// <summary>Returns a specified number of contiguous elements from the start of a sequence.</summary>
		/// <param name="source">The sequence to return elements from.</param>
		/// <param name="count">The number of elements to return.</param>
		/// <typeparam name="TSource">The type of the elements of <paramref name="source" />.</typeparam>
		/// <returns>An <see cref="T:System.Collections.Generic.IEnumerable`1" /> that contains the specified number of elements from the start of the input sequence.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="source" /> is <see langword="null" />.</exception>
		// Token: 0x060000AF RID: 175 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000AF")]
		[Address(RVA = "0x3080A0", Offset = "0x3074A0", VA = "0x103080A0")]
		public static IEnumerable<TSource> Take<TSource>(this IEnumerable<TSource> source, int count)
		{
			return null;
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000B0")]
		[Address(RVA = "0x308040", Offset = "0x307440", VA = "0x10308040")]
		private static IEnumerable<TSource> TakeIterator<TSource>(IEnumerable<TSource> source, int count)
		{
			return null;
		}

		/// <summary>Sorts the elements of a sequence in ascending order according to a key.</summary>
		/// <param name="source">A sequence of values to order.</param>
		/// <param name="keySelector">A function to extract a key from an element.</param>
		/// <typeparam name="TSource">The type of the elements of <paramref name="source" />.</typeparam>
		/// <typeparam name="TKey">The type of the key returned by <paramref name="keySelector" />.</typeparam>
		/// <returns>An <see cref="T:System.Linq.IOrderedEnumerable`1" /> whose elements are sorted according to a key.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="source" /> or <paramref name="keySelector" /> is <see langword="null" />.</exception>
		// Token: 0x060000B1 RID: 177 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000B1")]
		[Address(RVA = "0x5A1620", Offset = "0x5A0A20", VA = "0x105A1620")]
		public static IOrderedEnumerable<TSource> OrderBy<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector)
		{
			return null;
		}

		/// <summary>Performs a subsequent ordering of the elements in a sequence in ascending order according to a key.</summary>
		/// <param name="source">An <see cref="T:System.Linq.IOrderedEnumerable`1" /> that contains elements to sort.</param>
		/// <param name="keySelector">A function to extract a key from each element.</param>
		/// <typeparam name="TSource">The type of the elements of <paramref name="source" />.</typeparam>
		/// <typeparam name="TKey">The type of the key returned by <paramref name="keySelector" />.</typeparam>
		/// <returns>An <see cref="T:System.Linq.IOrderedEnumerable`1" /> whose elements are sorted according to a key.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="source" /> or <paramref name="keySelector" /> is <see langword="null" />.</exception>
		// Token: 0x060000B2 RID: 178 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000B2")]
		[Address(RVA = "0x5A17A0", Offset = "0x5A0BA0", VA = "0x105A17A0")]
		public static IOrderedEnumerable<TSource> ThenBy<TSource, TKey>(this IOrderedEnumerable<TSource> source, Func<TSource, TKey> keySelector)
		{
			return null;
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000B3")]
		[Address(RVA = "0x488F90", Offset = "0x488390", VA = "0x10488F90")]
		public static IEnumerable<IGrouping<TKey, TSource>> GroupBy<TKey, TSource>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector)
		{
			return null;
		}

		/// <summary>Produces the set union of two sequences by using the default equality comparer.</summary>
		/// <param name="first">An <see cref="T:System.Collections.Generic.IEnumerable`1" /> whose distinct elements form the first set for the union.</param>
		/// <param name="second">An <see cref="T:System.Collections.Generic.IEnumerable`1" /> whose distinct elements form the second set for the union.</param>
		/// <typeparam name="TSource">The type of the elements of the input sequences.</typeparam>
		/// <returns>An <see cref="T:System.Collections.Generic.IEnumerable`1" /> that contains the elements from both input sequences, excluding duplicates.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="first" /> or <paramref name="second" /> is <see langword="null" />.</exception>
		// Token: 0x060000B4 RID: 180 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000B4")]
		[Address(RVA = "0x3082C0", Offset = "0x3076C0", VA = "0x103082C0")]
		public static IEnumerable<TSource> Union<TSource>(this IEnumerable<TSource> first, IEnumerable<TSource> second)
		{
			return null;
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000B5")]
		[Address(RVA = "0x308260", Offset = "0x307660", VA = "0x10308260")]
		private static IEnumerable<TSource> UnionIterator<TSource>(IEnumerable<TSource> first, IEnumerable<TSource> second, IEqualityComparer<TSource> comparer)
		{
			return null;
		}

		/// <summary>Creates an array from a <see cref="T:System.Collections.Generic.IEnumerable`1" />.</summary>
		/// <param name="source">An <see cref="T:System.Collections.Generic.IEnumerable`1" /> to create an array from.</param>
		/// <typeparam name="TSource">The type of the elements of <paramref name="source" />.</typeparam>
		/// <returns>An array that contains the elements from the input sequence.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="source" /> is <see langword="null" />.</exception>
		// Token: 0x060000B6 RID: 182 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000B6")]
		[Address(RVA = "0xBE0380", Offset = "0xBDF780", VA = "0x10BE0380")]
		public static TSource[] ToArray<TSource>(this IEnumerable<TSource> source)
		{
			return null;
		}

		/// <summary>Creates a <see cref="T:System.Collections.Generic.List`1" /> from an <see cref="T:System.Collections.Generic.IEnumerable`1" />.</summary>
		/// <param name="source">The <see cref="T:System.Collections.Generic.IEnumerable`1" /> to create a <see cref="T:System.Collections.Generic.List`1" /> from.</param>
		/// <typeparam name="TSource">The type of the elements of <paramref name="source" />.</typeparam>
		/// <returns>A <see cref="T:System.Collections.Generic.List`1" /> that contains elements from the input sequence.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="source" /> is <see langword="null" />.</exception>
		// Token: 0x060000B7 RID: 183 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000B7")]
		[Address(RVA = "0x308160", Offset = "0x307560", VA = "0x10308160")]
		public static List<TSource> ToList<TSource>(this IEnumerable<TSource> source)
		{
			return null;
		}

		/// <summary>Casts the elements of an <see cref="T:System.Collections.IEnumerable" /> to the specified type.</summary>
		/// <param name="source">The <see cref="T:System.Collections.IEnumerable" /> that contains the elements to be cast to type <paramref name="TResult" />.</param>
		/// <typeparam name="TResult">The type to cast the elements of <paramref name="source" /> to.</typeparam>
		/// <returns>An <see cref="T:System.Collections.Generic.IEnumerable`1" /> that contains each element of the source sequence cast to the specified type.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="source" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidCastException">An element in the sequence cannot be cast to type <paramref name="TResult" />.</exception>
		// Token: 0x060000B8 RID: 184 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000B8")]
		[Address(RVA = "0x306DC0", Offset = "0x3061C0", VA = "0x10306DC0")]
		public static IEnumerable<TResult> Cast<TResult>(this IEnumerable source)
		{
			return null;
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000B9")]
		[Address(RVA = "0x306C90", Offset = "0x306090", VA = "0x10306C90")]
		private static IEnumerable<TResult> CastIterator<TResult>(IEnumerable source)
		{
			return null;
		}

		/// <summary>Returns the first element of a sequence.</summary>
		/// <param name="source">The <see cref="T:System.Collections.Generic.IEnumerable`1" /> to return the first element of.</param>
		/// <typeparam name="TSource">The type of the elements of <paramref name="source" />.</typeparam>
		/// <returns>The first element in the specified sequence.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="source" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">The source sequence is empty.</exception>
		// Token: 0x060000BA RID: 186 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000BA")]
		[Address(RVA = "0xBDF1D0", Offset = "0xBDE5D0", VA = "0x10BDF1D0")]
		public static TSource First<TSource>(this IEnumerable<TSource> source)
		{
			return null;
		}

		/// <summary>Returns the first element of a sequence, or a default value if the sequence contains no elements.</summary>
		/// <param name="source">The <see cref="T:System.Collections.Generic.IEnumerable`1" /> to return the first element of.</param>
		/// <typeparam name="TSource">The type of the elements of <paramref name="source" />.</typeparam>
		/// <returns>
		///     <see langword="default" />(<paramref name="TSource" />) if <paramref name="source" /> is empty; otherwise, the first element in <paramref name="source" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="source" /> is <see langword="null" />.</exception>
		// Token: 0x060000BB RID: 187 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000BB")]
		[Address(RVA = "0xBDEF80", Offset = "0xBDE380", VA = "0x10BDEF80")]
		public static TSource FirstOrDefault<TSource>(this IEnumerable<TSource> source)
		{
			return null;
		}

		/// <summary>Returns the first element of the sequence that satisfies a condition or a default value if no such element is found.</summary>
		/// <param name="source">An <see cref="T:System.Collections.Generic.IEnumerable`1" /> to return an element from.</param>
		/// <param name="predicate">A function to test each element for a condition.</param>
		/// <typeparam name="TSource">The type of the elements of <paramref name="source" />.</typeparam>
		/// <returns>
		///     <see langword="default" />(<paramref name="TSource" />) if <paramref name="source" /> is empty or if no element passes the test specified by <paramref name="predicate" />; otherwise, the first element in <paramref name="source" /> that passes the test specified by <paramref name="predicate" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="source" /> or <paramref name="predicate" /> is <see langword="null" />.</exception>
		// Token: 0x060000BC RID: 188 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000BC")]
		[Address(RVA = "0xBDED90", Offset = "0xBDE190", VA = "0x10BDED90")]
		public static TSource FirstOrDefault<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
		{
			return null;
		}

		/// <summary>Returns the last element of a sequence.</summary>
		/// <param name="source">An <see cref="T:System.Collections.Generic.IEnumerable`1" /> to return the last element of.</param>
		/// <typeparam name="TSource">The type of the elements of <paramref name="source" />.</typeparam>
		/// <returns>The value at the last position in the source sequence.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="source" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">The source sequence is empty.</exception>
		// Token: 0x060000BD RID: 189 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000BD")]
		[Address(RVA = "0xBDF630", Offset = "0xBDEA30", VA = "0x10BDF630")]
		public static TSource Last<TSource>(this IEnumerable<TSource> source)
		{
			return null;
		}

		/// <summary>Returns the last element of a sequence that satisfies a condition or a default value if no such element is found.</summary>
		/// <param name="source">An <see cref="T:System.Collections.Generic.IEnumerable`1" /> to return an element from.</param>
		/// <param name="predicate">A function to test each element for a condition.</param>
		/// <typeparam name="TSource">The type of the elements of <paramref name="source" />.</typeparam>
		/// <returns>
		///     <see langword="default" />(<paramref name="TSource" />) if the sequence is empty or if no elements pass the test in the predicate function; otherwise, the last element that passes the test in the predicate function.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="source" /> or <paramref name="predicate" /> is <see langword="null" />.</exception>
		// Token: 0x060000BE RID: 190 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000BE")]
		[Address(RVA = "0xBDF430", Offset = "0xBDE830", VA = "0x10BDF430")]
		public static TSource LastOrDefault<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
		{
			return null;
		}

		/// <summary>Returns the only element of a sequence, and throws an exception if there is not exactly one element in the sequence.</summary>
		/// <param name="source">An <see cref="T:System.Collections.Generic.IEnumerable`1" /> to return the single element of.</param>
		/// <typeparam name="TSource">The type of the elements of <paramref name="source" />.</typeparam>
		/// <returns>The single element of the input sequence.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="source" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">The input sequence contains more than one element.-or-The input sequence is empty.</exception>
		// Token: 0x060000BF RID: 191 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000BF")]
		[Address(RVA = "0xBE0060", Offset = "0xBDF460", VA = "0x10BE0060")]
		public static TSource Single<TSource>(this IEnumerable<TSource> source)
		{
			return null;
		}

		/// <summary>Returns the only element of a sequence that satisfies a specified condition, and throws an exception if more than one such element exists.</summary>
		/// <param name="source">An <see cref="T:System.Collections.Generic.IEnumerable`1" /> to return a single element from.</param>
		/// <param name="predicate">A function to test an element for a condition.</param>
		/// <typeparam name="TSource">The type of the elements of <paramref name="source" />.</typeparam>
		/// <returns>The single element of the input sequence that satisfies a condition.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="source" /> or <paramref name="predicate" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">No element satisfies the condition in <paramref name="predicate" />.-or-More than one element satisfies the condition in <paramref name="predicate" />.-or-The source sequence is empty.</exception>
		// Token: 0x060000C0 RID: 192 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000C0")]
		[Address(RVA = "0xBDFE10", Offset = "0xBDF210", VA = "0x10BDFE10")]
		public static TSource Single<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
		{
			return null;
		}

		/// <summary>Returns the only element of a sequence, or a default value if the sequence is empty; this method throws an exception if there is more than one element in the sequence.</summary>
		/// <param name="source">An <see cref="T:System.Collections.Generic.IEnumerable`1" /> to return the single element of.</param>
		/// <typeparam name="TSource">The type of the elements of <paramref name="source" />.</typeparam>
		/// <returns>The single element of the input sequence, or <see langword="default" />(<paramref name="TSource" />) if the sequence contains no elements.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="source" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">The input sequence contains more than one element.</exception>
		// Token: 0x060000C1 RID: 193 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000C1")]
		[Address(RVA = "0xBDF930", Offset = "0xBDED30", VA = "0x10BDF930")]
		public static TSource SingleOrDefault<TSource>(this IEnumerable<TSource> source)
		{
			return null;
		}

		/// <summary>Returns the only element of a sequence that satisfies a specified condition or a default value if no such element exists; this method throws an exception if more than one element satisfies the condition.</summary>
		/// <param name="source">An <see cref="T:System.Collections.Generic.IEnumerable`1" /> to return a single element from.</param>
		/// <param name="predicate">A function to test an element for a condition.</param>
		/// <typeparam name="TSource">The type of the elements of <paramref name="source" />.</typeparam>
		/// <returns>The single element of the input sequence that satisfies the condition, or <see langword="default" />(<paramref name="TSource" />) if no such element is found.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="source" /> or <paramref name="predicate" /> is <see langword="null" />.</exception>
		// Token: 0x060000C2 RID: 194 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000C2")]
		[Address(RVA = "0xBDFBD0", Offset = "0xBDEFD0", VA = "0x10BDFBD0")]
		public static TSource SingleOrDefault<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
		{
			return null;
		}

		/// <summary>Determines whether a sequence contains any elements.</summary>
		/// <param name="source">The <see cref="T:System.Collections.Generic.IEnumerable`1" /> to check for emptiness.</param>
		/// <typeparam name="TSource">The type of the elements of <paramref name="source" />.</typeparam>
		/// <returns>
		///     <see langword="true" /> if the source sequence contains any elements; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="source" /> is <see langword="null" />.</exception>
		// Token: 0x060000C3 RID: 195 RVA: 0x00002340 File Offset: 0x00000540
		[Token(Token = "0x60000C3")]
		[Address(RVA = "0x4885B0", Offset = "0x4879B0", VA = "0x104885B0")]
		public static bool Any<TSource>(this IEnumerable<TSource> source)
		{
			return default(bool);
		}

		/// <summary>Determines whether any element of a sequence satisfies a condition.</summary>
		/// <param name="source">An <see cref="T:System.Collections.Generic.IEnumerable`1" /> whose elements to apply the predicate to.</param>
		/// <param name="predicate">A function to test each element for a condition.</param>
		/// <typeparam name="TSource">The type of the elements of <paramref name="source" />.</typeparam>
		/// <returns>
		///     <see langword="true" /> if any elements in the source sequence pass the test in the specified predicate; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="source" /> or <paramref name="predicate" /> is <see langword="null" />.</exception>
		// Token: 0x060000C4 RID: 196 RVA: 0x00002358 File Offset: 0x00000558
		[Token(Token = "0x60000C4")]
		[Address(RVA = "0x488730", Offset = "0x487B30", VA = "0x10488730")]
		public static bool Any<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
		{
			return default(bool);
		}

		/// <summary>Determines whether all elements of a sequence satisfy a condition.</summary>
		/// <param name="source">An <see cref="T:System.Collections.Generic.IEnumerable`1" /> that contains the elements to apply the predicate to.</param>
		/// <param name="predicate">A function to test each element for a condition.</param>
		/// <typeparam name="TSource">The type of the elements of <paramref name="source" />.</typeparam>
		/// <returns>
		///     <see langword="true" /> if every element of the source sequence passes the test in the specified predicate, or if the sequence is empty; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="source" /> or <paramref name="predicate" /> is <see langword="null" />.</exception>
		// Token: 0x060000C5 RID: 197 RVA: 0x00002370 File Offset: 0x00000570
		[Token(Token = "0x60000C5")]
		[Address(RVA = "0x4883D0", Offset = "0x4877D0", VA = "0x104883D0")]
		public static bool All<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
		{
			return default(bool);
		}

		/// <summary>Returns the number of elements in a sequence.</summary>
		/// <param name="source">A sequence that contains elements to be counted.</param>
		/// <typeparam name="TSource">The type of the elements of <paramref name="source" />.</typeparam>
		/// <returns>The number of elements in the input sequence.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="source" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.OverflowException">The number of elements in <paramref name="source" /> is larger than <see cref="F:System.Int32.MaxValue" />.</exception>
		// Token: 0x060000C6 RID: 198 RVA: 0x00002388 File Offset: 0x00000588
		[Token(Token = "0x60000C6")]
		[Address(RVA = "0x5A1230", Offset = "0x5A0630", VA = "0x105A1230")]
		public static int Count<TSource>(this IEnumerable<TSource> source)
		{
			return 0;
		}

		/// <summary>Returns a number that represents how many elements in the specified sequence satisfy a condition.</summary>
		/// <param name="source">A sequence that contains elements to be tested and counted.</param>
		/// <param name="predicate">A function to test each element for a condition.</param>
		/// <typeparam name="TSource">The type of the elements of <paramref name="source" />.</typeparam>
		/// <returns>A number that represents how many elements in the sequence satisfy the condition in the predicate function.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="source" /> or <paramref name="predicate" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.OverflowException">The number of elements in <paramref name="source" /> is larger than <see cref="F:System.Int32.MaxValue" />.</exception>
		// Token: 0x060000C7 RID: 199 RVA: 0x000023A0 File Offset: 0x000005A0
		[Token(Token = "0x60000C7")]
		[Address(RVA = "0x5A1000", Offset = "0x5A0400", VA = "0x105A1000")]
		public static int Count<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
		{
			return 0;
		}

		/// <summary>Determines whether a sequence contains a specified element by using the default equality comparer.</summary>
		/// <param name="source">A sequence in which to locate a value.</param>
		/// <param name="value">The value to locate in the sequence.</param>
		/// <typeparam name="TSource">The type of the elements of <paramref name="source" />.</typeparam>
		/// <returns>
		///     <see langword="true" /> if the source sequence contains an element that has the specified value; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="source" /> is <see langword="null" />.</exception>
		// Token: 0x060000C8 RID: 200 RVA: 0x000023B8 File Offset: 0x000005B8
		[Token(Token = "0x60000C8")]
		[Address(RVA = "0x488920", Offset = "0x487D20", VA = "0x10488920")]
		public static bool Contains<TSource>(this IEnumerable<TSource> source, TSource value)
		{
			return default(bool);
		}

		/// <summary>Determines whether a sequence contains a specified element by using a specified <see cref="T:System.Collections.Generic.IEqualityComparer`1" />.</summary>
		/// <param name="source">A sequence in which to locate a value.</param>
		/// <param name="value">The value to locate in the sequence.</param>
		/// <param name="comparer">An equality comparer to compare values.</param>
		/// <typeparam name="TSource">The type of the elements of <paramref name="source" />.</typeparam>
		/// <returns>
		///     <see langword="true" /> if the source sequence contains an element that has the specified value; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="source" /> is <see langword="null" />.</exception>
		// Token: 0x060000C9 RID: 201 RVA: 0x000023D0 File Offset: 0x000005D0
		[Token(Token = "0x60000C9")]
		[Address(RVA = "0x4889E0", Offset = "0x487DE0", VA = "0x104889E0")]
		public static bool Contains<TSource>(this IEnumerable<TSource> source, TSource value, IEqualityComparer<TSource> comparer)
		{
			return default(bool);
		}

		/// <summary>Computes the sum of a sequence of <see cref="T:System.Int32" /> values.</summary>
		/// <param name="source">A sequence of <see cref="T:System.Int32" /> values to calculate the sum of.</param>
		/// <returns>The sum of the values in the sequence.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="source" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.OverflowException">The sum is larger than <see cref="F:System.Int32.MaxValue" />.</exception>
		// Token: 0x060000CA RID: 202 RVA: 0x000023E8 File Offset: 0x000005E8
		[Token(Token = "0x60000CA")]
		[Address(RVA = "0x454370", Offset = "0x453770", VA = "0x10454370")]
		public static int Sum(this IEnumerable<int> source)
		{
			return 0;
		}

		/// <summary>Computes the sum of a sequence of <see cref="T:System.Int64" /> values.</summary>
		/// <param name="source">A sequence of <see cref="T:System.Int64" /> values to calculate the sum of.</param>
		/// <returns>The sum of the values in the sequence.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="source" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.OverflowException">The sum is larger than <see cref="F:System.Int64.MaxValue" />.</exception>
		// Token: 0x060000CB RID: 203 RVA: 0x00002400 File Offset: 0x00000600
		[Token(Token = "0x60000CB")]
		[Address(RVA = "0x454160", Offset = "0x453560", VA = "0x10454160")]
		public static long Sum(this IEnumerable<long> source)
		{
			return 0L;
		}

		/// <summary>Computes the sum of the sequence of <see cref="T:System.Int32" /> values that are obtained by invoking a transform function on each element of the input sequence.</summary>
		/// <param name="source">A sequence of values that are used to calculate a sum.</param>
		/// <param name="selector">A transform function to apply to each element.</param>
		/// <typeparam name="TSource">The type of the elements of <paramref name="source" />.</typeparam>
		/// <returns>The sum of the projected values.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="source" /> or <paramref name="selector" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.OverflowException">The sum is larger than <see cref="F:System.Int32.MaxValue" />.</exception>
		// Token: 0x060000CC RID: 204 RVA: 0x00002418 File Offset: 0x00000618
		[Token(Token = "0x60000CC")]
		[Address(RVA = "0x5A1670", Offset = "0x5A0A70", VA = "0x105A1670")]
		public static int Sum<TSource>(this IEnumerable<TSource> source, Func<TSource, int> selector)
		{
			return 0;
		}

		/// <summary>Computes the sum of the sequence of <see cref="T:System.Int64" /> values that are obtained by invoking a transform function on each element of the input sequence.</summary>
		/// <param name="source">A sequence of values that are used to calculate a sum.</param>
		/// <param name="selector">A transform function to apply to each element.</param>
		/// <typeparam name="TSource">The type of the elements of <paramref name="source" />.</typeparam>
		/// <returns>The sum of the projected values.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="source" /> or <paramref name="selector" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.OverflowException">The sum is larger than <see cref="F:System.Int64.MaxValue" />.</exception>
		// Token: 0x060000CD RID: 205 RVA: 0x00002430 File Offset: 0x00000630
		[Token(Token = "0x60000CD")]
		[Address(RVA = "0x5A16A0", Offset = "0x5A0AA0", VA = "0x105A16A0")]
		public static long Sum<TSource>(this IEnumerable<TSource> source, Func<TSource, long> selector)
		{
			return 0L;
		}

		// Token: 0x0200001C RID: 28
		[Token(Token = "0x200001C")]
		private abstract class Iterator<TSource> : IEnumerable<TSource>, IEnumerable, IEnumerator<!0>, IDisposable, IEnumerator
		{
			// Token: 0x060000CE RID: 206 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60000CE")]
			[Address(RVA = "0xAF2E60", Offset = "0xAF2260", VA = "0x10AF2E60")]
			public Iterator()
			{
			}

			// Token: 0x17000018 RID: 24
			// (get) Token: 0x060000CF RID: 207 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000018")]
			public TSource Current
			{
				[Token(Token = "0x60000CF")]
				[Address(RVA = "0x6C9380", Offset = "0x6C8780", VA = "0x106C9380", Slot = "6")]
				get
				{
					return null;
				}
			}

			// Token: 0x060000D0 RID: 208
			[Token(Token = "0x60000D0")]
			[Address(Slot = "11")]
			public abstract Enumerable.Iterator<TSource> Clone();

			// Token: 0x060000D1 RID: 209 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60000D1")]
			[Address(RVA = "0xAF2B30", Offset = "0xAF1F30", VA = "0x10AF2B30", Slot = "12")]
			public virtual void Dispose()
			{
			}

			// Token: 0x060000D2 RID: 210 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60000D2")]
			[Address(RVA = "0xAF2B50", Offset = "0xAF1F50", VA = "0x10AF2B50", Slot = "4")]
			public IEnumerator<TSource> GetEnumerator()
			{
				return null;
			}

			// Token: 0x060000D3 RID: 211
			[Token(Token = "0x60000D3")]
			[Address(Slot = "13")]
			public abstract bool MoveNext();

			// Token: 0x060000D4 RID: 212
			[Token(Token = "0x60000D4")]
			[Address(Slot = "14")]
			public abstract IEnumerable<TResult> Select<TResult>(Func<TSource, TResult> selector);

			// Token: 0x060000D5 RID: 213
			[Token(Token = "0x60000D5")]
			[Address(Slot = "15")]
			public abstract IEnumerable<TSource> Where(Func<TSource, bool> predicate);

			// Token: 0x17000019 RID: 25
			// (get) Token: 0x060000D6 RID: 214 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000019")]
			object IEnumerator.Current
			{
				[Token(Token = "0x60000D6")]
				[Address(RVA = "0xAF2DA0", Offset = "0xAF21A0", VA = "0x10AF2DA0", Slot = "9")]
				get
				{
					return null;
				}
			}

			// Token: 0x060000D7 RID: 215 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60000D7")]
			[Address(RVA = "0xAF1CF0", Offset = "0xAF10F0", VA = "0x10AF1CF0", Slot = "5")]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}

			// Token: 0x060000D8 RID: 216 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60000D8")]
			[Address(RVA = "0xAF2C60", Offset = "0xAF2060", VA = "0x10AF2C60", Slot = "10")]
			void IEnumerator.Reset()
			{
			}

			// Token: 0x0400002D RID: 45
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400002D")]
			private int threadId;

			// Token: 0x0400002E RID: 46
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400002E")]
			internal int state;

			// Token: 0x0400002F RID: 47
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400002F")]
			internal TSource current;
		}

		// Token: 0x0200001D RID: 29
		[Token(Token = "0x200001D")]
		private class WhereEnumerableIterator<TSource> : Enumerable.Iterator<TSource>
		{
			// Token: 0x060000D9 RID: 217 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60000D9")]
			[Address(RVA = "0xAF90E0", Offset = "0xAF84E0", VA = "0x10AF90E0")]
			public WhereEnumerableIterator(IEnumerable<TSource> source, Func<TSource, bool> predicate)
			{
			}

			// Token: 0x060000DA RID: 218 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60000DA")]
			[Address(RVA = "0xAF8920", Offset = "0xAF7D20", VA = "0x10AF8920", Slot = "11")]
			public override Enumerable.Iterator<TSource> Clone()
			{
				return null;
			}

			// Token: 0x060000DB RID: 219 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60000DB")]
			[Address(RVA = "0xAF8A40", Offset = "0xAF7E40", VA = "0x10AF8A40", Slot = "12")]
			public override void Dispose()
			{
			}

			// Token: 0x060000DC RID: 220 RVA: 0x00002448 File Offset: 0x00000648
			[Token(Token = "0x60000DC")]
			[Address(RVA = "0xAF8ED0", Offset = "0xAF82D0", VA = "0x10AF8ED0", Slot = "13")]
			public override bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x060000DD RID: 221 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60000DD")]
			[Address(RVA = "0x315640", Offset = "0x314A40", VA = "0x10315640", Slot = "14")]
			public override IEnumerable<TResult> Select<TResult>(Func<TSource, TResult> selector)
			{
				return null;
			}

			// Token: 0x060000DE RID: 222 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60000DE")]
			[Address(RVA = "0xAF9000", Offset = "0xAF8400", VA = "0x10AF9000", Slot = "15")]
			public override IEnumerable<TSource> Where(Func<TSource, bool> predicate)
			{
				return null;
			}

			// Token: 0x04000030 RID: 48
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000030")]
			private IEnumerable<TSource> source;

			// Token: 0x04000031 RID: 49
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000031")]
			private Func<TSource, bool> predicate;

			// Token: 0x04000032 RID: 50
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000032")]
			private IEnumerator<TSource> enumerator;
		}

		// Token: 0x0200001E RID: 30
		[Token(Token = "0x200001E")]
		private class WhereArrayIterator<TSource> : Enumerable.Iterator<TSource>
		{
			// Token: 0x060000DF RID: 223 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60000DF")]
			[Address(RVA = "0xAF88E0", Offset = "0xAF7CE0", VA = "0x10AF88E0")]
			public WhereArrayIterator(TSource[] source, Func<TSource, bool> predicate)
			{
			}

			// Token: 0x060000E0 RID: 224 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60000E0")]
			[Address(RVA = "0xAF8780", Offset = "0xAF7B80", VA = "0x10AF8780", Slot = "11")]
			public override Enumerable.Iterator<TSource> Clone()
			{
				return null;
			}

			// Token: 0x060000E1 RID: 225 RVA: 0x00002460 File Offset: 0x00000660
			[Token(Token = "0x60000E1")]
			[Address(RVA = "0xAF87E0", Offset = "0xAF7BE0", VA = "0x10AF87E0", Slot = "13")]
			public override bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x060000E2 RID: 226 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60000E2")]
			[Address(RVA = "0x3155E0", Offset = "0x3149E0", VA = "0x103155E0", Slot = "14")]
			public override IEnumerable<TResult> Select<TResult>(Func<TSource, TResult> selector)
			{
				return null;
			}

			// Token: 0x060000E3 RID: 227 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60000E3")]
			[Address(RVA = "0xAF8870", Offset = "0xAF7C70", VA = "0x10AF8870", Slot = "15")]
			public override IEnumerable<TSource> Where(Func<TSource, bool> predicate)
			{
				return null;
			}

			// Token: 0x04000033 RID: 51
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000033")]
			private TSource[] source;

			// Token: 0x04000034 RID: 52
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000034")]
			private Func<TSource, bool> predicate;

			// Token: 0x04000035 RID: 53
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000035")]
			private int index;
		}

		// Token: 0x0200001F RID: 31
		[Token(Token = "0x200001F")]
		private class WhereListIterator<TSource> : Enumerable.Iterator<TSource>
		{
			// Token: 0x060000E4 RID: 228 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60000E4")]
			[Address(RVA = "0xAF88E0", Offset = "0xAF7CE0", VA = "0x10AF88E0")]
			public WhereListIterator(List<TSource> source, Func<TSource, bool> predicate)
			{
			}

			// Token: 0x060000E5 RID: 229 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60000E5")]
			[Address(RVA = "0xAF8780", Offset = "0xAF7B80", VA = "0x10AF8780", Slot = "11")]
			public override Enumerable.Iterator<TSource> Clone()
			{
				return null;
			}

			// Token: 0x060000E6 RID: 230 RVA: 0x00002478 File Offset: 0x00000678
			[Token(Token = "0x60000E6")]
			[Address(RVA = "0xAF9120", Offset = "0xAF8520", VA = "0x10AF9120", Slot = "13")]
			public override bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x060000E7 RID: 231 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60000E7")]
			[Address(RVA = "0x3155E0", Offset = "0x3149E0", VA = "0x103155E0", Slot = "14")]
			public override IEnumerable<TResult> Select<TResult>(Func<TSource, TResult> selector)
			{
				return null;
			}

			// Token: 0x060000E8 RID: 232 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60000E8")]
			[Address(RVA = "0xAF91E0", Offset = "0xAF85E0", VA = "0x10AF91E0", Slot = "15")]
			public override IEnumerable<TSource> Where(Func<TSource, bool> predicate)
			{
				return null;
			}

			// Token: 0x04000036 RID: 54
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000036")]
			private List<TSource> source;

			// Token: 0x04000037 RID: 55
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000037")]
			private Func<TSource, bool> predicate;

			// Token: 0x04000038 RID: 56
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000038")]
			private List<TSource>.Enumerator enumerator;
		}

		// Token: 0x02000020 RID: 32
		[Token(Token = "0x2000020")]
		private class WhereSelectEnumerableIterator<TSource, TResult> : Enumerable.Iterator<TResult>
		{
			// Token: 0x060000E9 RID: 233 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60000E9")]
			[Address(RVA = "0xAF9670", Offset = "0xAF8A70", VA = "0x10AF9670")]
			public WhereSelectEnumerableIterator(IEnumerable<TSource> source, Func<TSource, bool> predicate, Func<TSource, TResult> selector)
			{
			}

			// Token: 0x060000EA RID: 234 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60000EA")]
			[Address(RVA = "0xAF9250", Offset = "0xAF8650", VA = "0x10AF9250", Slot = "11")]
			public override Enumerable.Iterator<TResult> Clone()
			{
				return null;
			}

			// Token: 0x060000EB RID: 235 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60000EB")]
			[Address(RVA = "0xAF9830", Offset = "0xAF8C30", VA = "0x10AF9830", Slot = "12")]
			public override void Dispose()
			{
			}

			// Token: 0x060000EC RID: 236 RVA: 0x00002490 File Offset: 0x00000690
			[Token(Token = "0x60000EC")]
			[Address(RVA = "0xAF9D10", Offset = "0xAF9110", VA = "0x10AF9D10", Slot = "13")]
			public override bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x060000ED RID: 237 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60000ED")]
			[Address(RVA = "0x315710", Offset = "0x314B10", VA = "0x10315710", Slot = "14")]
			public override IEnumerable<TResult2> Select<TResult2>(Func<TResult, TResult2> selector)
			{
				return null;
			}

			// Token: 0x060000EE RID: 238 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60000EE")]
			[Address(RVA = "0xAFA7D0", Offset = "0xAF9BD0", VA = "0x10AFA7D0", Slot = "15")]
			public override IEnumerable<TResult> Where(Func<TResult, bool> predicate)
			{
				return null;
			}

			// Token: 0x04000039 RID: 57
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000039")]
			private IEnumerable<TSource> source;

			// Token: 0x0400003A RID: 58
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400003A")]
			private Func<TSource, bool> predicate;

			// Token: 0x0400003B RID: 59
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400003B")]
			private Func<TSource, TResult> selector;

			// Token: 0x0400003C RID: 60
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400003C")]
			private IEnumerator<TSource> enumerator;
		}

		// Token: 0x02000021 RID: 33
		[Token(Token = "0x2000021")]
		private class WhereSelectArrayIterator<TSource, TResult> : Enumerable.Iterator<TResult>
		{
			// Token: 0x060000EF RID: 239 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60000EF")]
			[Address(RVA = "0xAF9670", Offset = "0xAF8A70", VA = "0x10AF9670")]
			public WhereSelectArrayIterator(TSource[] source, Func<TSource, bool> predicate, Func<TSource, TResult> selector)
			{
			}

			// Token: 0x060000F0 RID: 240 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60000F0")]
			[Address(RVA = "0xAF9250", Offset = "0xAF8650", VA = "0x10AF9250", Slot = "11")]
			public override Enumerable.Iterator<TResult> Clone()
			{
				return null;
			}

			// Token: 0x060000F1 RID: 241 RVA: 0x000024A8 File Offset: 0x000006A8
			[Token(Token = "0x60000F1")]
			[Address(RVA = "0xAF9330", Offset = "0xAF8730", VA = "0x10AF9330", Slot = "13")]
			public override bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x060000F2 RID: 242 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60000F2")]
			[Address(RVA = "0x315710", Offset = "0x314B10", VA = "0x10315710", Slot = "14")]
			public override IEnumerable<TResult2> Select<TResult2>(Func<TResult, TResult2> selector)
			{
				return null;
			}

			// Token: 0x060000F3 RID: 243 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60000F3")]
			[Address(RVA = "0xAF95E0", Offset = "0xAF89E0", VA = "0x10AF95E0", Slot = "15")]
			public override IEnumerable<TResult> Where(Func<TResult, bool> predicate)
			{
				return null;
			}

			// Token: 0x0400003D RID: 61
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400003D")]
			private TSource[] source;

			// Token: 0x0400003E RID: 62
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400003E")]
			private Func<TSource, bool> predicate;

			// Token: 0x0400003F RID: 63
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400003F")]
			private Func<TSource, TResult> selector;

			// Token: 0x04000040 RID: 64
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000040")]
			private int index;
		}

		// Token: 0x02000022 RID: 34
		[Token(Token = "0x2000022")]
		private class WhereSelectListIterator<TSource, TResult> : Enumerable.Iterator<TResult>
		{
			// Token: 0x060000F4 RID: 244 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60000F4")]
			[Address(RVA = "0xAF9670", Offset = "0xAF8A70", VA = "0x10AF9670")]
			public WhereSelectListIterator(List<TSource> source, Func<TSource, bool> predicate, Func<TSource, TResult> selector)
			{
			}

			// Token: 0x060000F5 RID: 245 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60000F5")]
			[Address(RVA = "0xAF9250", Offset = "0xAF8650", VA = "0x10AF9250", Slot = "11")]
			public override Enumerable.Iterator<TResult> Clone()
			{
				return null;
			}

			// Token: 0x060000F6 RID: 246 RVA: 0x000024C0 File Offset: 0x000006C0
			[Token(Token = "0x60000F6")]
			[Address(RVA = "0xAFA900", Offset = "0xAF9D00", VA = "0x10AFA900", Slot = "13")]
			public override bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x060000F7 RID: 247 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60000F7")]
			[Address(RVA = "0x315710", Offset = "0x314B10", VA = "0x10315710", Slot = "14")]
			public override IEnumerable<TResult2> Select<TResult2>(Func<TResult, TResult2> selector)
			{
				return null;
			}

			// Token: 0x060000F8 RID: 248 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60000F8")]
			[Address(RVA = "0xAFABD0", Offset = "0xAF9FD0", VA = "0x10AFABD0", Slot = "15")]
			public override IEnumerable<TResult> Where(Func<TResult, bool> predicate)
			{
				return null;
			}

			// Token: 0x04000041 RID: 65
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000041")]
			private List<TSource> source;

			// Token: 0x04000042 RID: 66
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000042")]
			private Func<TSource, bool> predicate;

			// Token: 0x04000043 RID: 67
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000043")]
			private Func<TSource, TResult> selector;

			// Token: 0x04000044 RID: 68
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000044")]
			private List<TSource>.Enumerator enumerator;
		}

		// Token: 0x02000023 RID: 35
		[Token(Token = "0x2000023")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass6_0<TSource>
		{
			// Token: 0x060000F9 RID: 249 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60000F9")]
			[Address(RVA = "0x4BAF50", Offset = "0x4BA350", VA = "0x104BAF50")]
			public <>c__DisplayClass6_0()
			{
			}

			// Token: 0x060000FA RID: 250 RVA: 0x000024D8 File Offset: 0x000006D8
			[Token(Token = "0x60000FA")]
			[Address(RVA = "0xE39EB0", Offset = "0xE392B0", VA = "0x10E39EB0")]
			internal bool <CombinePredicates>b__0(TSource x)
			{
				return default(bool);
			}

			// Token: 0x04000045 RID: 69
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000045")]
			public Func<TSource, bool> predicate1;

			// Token: 0x04000046 RID: 70
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000046")]
			public Func<TSource, bool> predicate2;
		}

		// Token: 0x02000024 RID: 36
		[Token(Token = "0x2000024")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass7_0<TSource, TMiddle, TResult>
		{
			// Token: 0x060000FB RID: 251 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60000FB")]
			[Address(RVA = "0x4BAF50", Offset = "0x4BA350", VA = "0x104BAF50")]
			public <>c__DisplayClass7_0()
			{
			}

			// Token: 0x060000FC RID: 252 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60000FC")]
			[Address(RVA = "0xE39FB0", Offset = "0xE393B0", VA = "0x10E39FB0")]
			internal TResult <CombineSelectors>b__0(TSource x)
			{
				return null;
			}

			// Token: 0x04000047 RID: 71
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000047")]
			public Func<TMiddle, TResult> selector2;

			// Token: 0x04000048 RID: 72
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000048")]
			public Func<TSource, TMiddle> selector1;
		}

		// Token: 0x02000025 RID: 37
		[Token(Token = "0x2000025")]
		[CompilerGenerated]
		private sealed class <SelectManyIterator>d__17<TSource, TResult> : IEnumerable<TResult>, IEnumerable, IEnumerator<!1>, IDisposable, IEnumerator
		{
			// Token: 0x060000FD RID: 253 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60000FD")]
			[Address(RVA = "0xAF7CB0", Offset = "0xAF70B0", VA = "0x10AF7CB0")]
			[DebuggerHidden]
			public <SelectManyIterator>d__17(int <>1__state)
			{
			}

			// Token: 0x060000FE RID: 254 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60000FE")]
			[Address(RVA = "0xE39CF0", Offset = "0xE390F0", VA = "0x10E39CF0", Slot = "7")]
			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			// Token: 0x060000FF RID: 255 RVA: 0x000024F0 File Offset: 0x000006F0
			[Token(Token = "0x60000FF")]
			[Address(RVA = "0xE39970", Offset = "0xE38D70", VA = "0x10E39970", Slot = "8")]
			private bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x06000100 RID: 256 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000100")]
			[Address(RVA = "0xE39DC0", Offset = "0xE391C0", VA = "0x10E39DC0")]
			private void <>m__Finally1()
			{
			}

			// Token: 0x06000101 RID: 257 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000101")]
			[Address(RVA = "0xE39E10", Offset = "0xE39210", VA = "0x10E39E10")]
			private void <>m__Finally2()
			{
			}

			// Token: 0x1700001A RID: 26
			// (get) Token: 0x06000102 RID: 258 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x1700001A")]
			TResult IEnumerator<!1>.Current
			{
				[Token(Token = "0x6000102")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "6")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x06000103 RID: 259 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000103")]
			[Address(RVA = "0xE39CA0", Offset = "0xE390A0", VA = "0x10E39CA0", Slot = "10")]
			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			// Token: 0x1700001B RID: 27
			// (get) Token: 0x06000104 RID: 260 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x1700001B")]
			object IEnumerator.Current
			{
				[Token(Token = "0x6000104")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "9")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x06000105 RID: 261 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000105")]
			[Address(RVA = "0xE39C10", Offset = "0xE39010", VA = "0x10E39C10", Slot = "4")]
			[DebuggerHidden]
			IEnumerator<TResult> IEnumerable<!1>.GetEnumerator()
			{
				return null;
			}

			// Token: 0x06000106 RID: 262 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000106")]
			[Address(RVA = "0xAF84A0", Offset = "0xAF78A0", VA = "0x10AF84A0", Slot = "5")]
			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}

			// Token: 0x04000049 RID: 73
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000049")]
			private int <>1__state;

			// Token: 0x0400004A RID: 74
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400004A")]
			private TResult <>2__current;

			// Token: 0x0400004B RID: 75
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400004B")]
			private int <>l__initialThreadId;

			// Token: 0x0400004C RID: 76
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400004C")]
			private IEnumerable<TSource> source;

			// Token: 0x0400004D RID: 77
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400004D")]
			public IEnumerable<TSource> <>3__source;

			// Token: 0x0400004E RID: 78
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400004E")]
			private Func<TSource, IEnumerable<TResult>> selector;

			// Token: 0x0400004F RID: 79
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400004F")]
			public Func<TSource, IEnumerable<TResult>> <>3__selector;

			// Token: 0x04000050 RID: 80
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000050")]
			private IEnumerator<TSource> <>7__wrap1;

			// Token: 0x04000051 RID: 81
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000051")]
			private IEnumerator<TResult> <>7__wrap2;
		}

		// Token: 0x02000026 RID: 38
		[Token(Token = "0x2000026")]
		[CompilerGenerated]
		private sealed class <TakeIterator>d__25<TSource> : IEnumerable<TSource>, IEnumerable, IEnumerator<!0>, IDisposable, IEnumerator
		{
			// Token: 0x06000107 RID: 263 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000107")]
			[Address(RVA = "0xAF7CB0", Offset = "0xAF70B0", VA = "0x10AF7CB0")]
			[DebuggerHidden]
			public <TakeIterator>d__25(int <>1__state)
			{
			}

			// Token: 0x06000108 RID: 264 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000108")]
			[Address(RVA = "0xAF7BD0", Offset = "0xAF6FD0", VA = "0x10AF7BD0", Slot = "7")]
			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			// Token: 0x06000109 RID: 265 RVA: 0x00002508 File Offset: 0x00000708
			[Token(Token = "0x6000109")]
			[Address(RVA = "0xAF7630", Offset = "0xAF6A30", VA = "0x10AF7630", Slot = "8")]
			private bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x0600010A RID: 266 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600010A")]
			[Address(RVA = "0xAF7C10", Offset = "0xAF7010", VA = "0x10AF7C10")]
			private void <>m__Finally1()
			{
			}

			// Token: 0x1700001C RID: 28
			// (get) Token: 0x0600010B RID: 267 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x1700001C")]
			TSource IEnumerator<!0>.Current
			{
				[Token(Token = "0x600010B")]
				[Address(RVA = "0x31F630", Offset = "0x31EA30", VA = "0x1031F630", Slot = "6")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x0600010C RID: 268 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600010C")]
			[Address(RVA = "0xAF7AF0", Offset = "0xAF6EF0", VA = "0x10AF7AF0", Slot = "10")]
			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			// Token: 0x1700001D RID: 29
			// (get) Token: 0x0600010D RID: 269 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x1700001D")]
			object IEnumerator.Current
			{
				[Token(Token = "0x600010D")]
				[Address(RVA = "0xAF7B90", Offset = "0xAF6F90", VA = "0x10AF7B90", Slot = "9")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x0600010E RID: 270 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600010E")]
			[Address(RVA = "0xAF7A30", Offset = "0xAF6E30", VA = "0x10AF7A30", Slot = "4")]
			[DebuggerHidden]
			IEnumerator<TSource> IEnumerable<!0>.GetEnumerator()
			{
				return null;
			}

			// Token: 0x0600010F RID: 271 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600010F")]
			[Address(RVA = "0xAF7AC0", Offset = "0xAF6EC0", VA = "0x10AF7AC0", Slot = "5")]
			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}

			// Token: 0x04000052 RID: 82
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000052")]
			private int <>1__state;

			// Token: 0x04000053 RID: 83
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000053")]
			private TSource <>2__current;

			// Token: 0x04000054 RID: 84
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000054")]
			private int <>l__initialThreadId;

			// Token: 0x04000055 RID: 85
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000055")]
			private int count;

			// Token: 0x04000056 RID: 86
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000056")]
			public int <>3__count;

			// Token: 0x04000057 RID: 87
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000057")]
			private IEnumerable<TSource> source;

			// Token: 0x04000058 RID: 88
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000058")]
			public IEnumerable<TSource> <>3__source;

			// Token: 0x04000059 RID: 89
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000059")]
			private IEnumerator<TSource> <>7__wrap1;
		}

		// Token: 0x02000027 RID: 39
		[Token(Token = "0x2000027")]
		[CompilerGenerated]
		private sealed class <UnionIterator>d__71<TSource> : IEnumerable<!0>, IEnumerable, IEnumerator<!0>, IDisposable, IEnumerator
		{
			// Token: 0x06000110 RID: 272 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000110")]
			[Address(RVA = "0xAF7CB0", Offset = "0xAF70B0", VA = "0x10AF7CB0")]
			[DebuggerHidden]
			public <UnionIterator>d__71(int <>1__state)
			{
			}

			// Token: 0x06000111 RID: 273 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000111")]
			[Address(RVA = "0xAF85B0", Offset = "0xAF79B0", VA = "0x10AF85B0", Slot = "7")]
			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			// Token: 0x06000112 RID: 274 RVA: 0x00002520 File Offset: 0x00000720
			[Token(Token = "0x6000112")]
			[Address(RVA = "0xAF80C0", Offset = "0xAF74C0", VA = "0x10AF80C0", Slot = "8")]
			private bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x06000113 RID: 275 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000113")]
			[Address(RVA = "0xAF8640", Offset = "0xAF7A40", VA = "0x10AF8640")]
			private void <>m__Finally1()
			{
			}

			// Token: 0x06000114 RID: 276 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000114")]
			[Address(RVA = "0xAF8730", Offset = "0xAF7B30", VA = "0x10AF8730")]
			private void <>m__Finally2()
			{
			}

			// Token: 0x1700001E RID: 30
			// (get) Token: 0x06000115 RID: 277 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x1700001E")]
			TSource IEnumerator<!0>.Current
			{
				[Token(Token = "0x6000115")]
				[Address(RVA = "0x6C9300", Offset = "0x6C8700", VA = "0x106C9300", Slot = "6")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x06000116 RID: 278 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000116")]
			[Address(RVA = "0xAF8520", Offset = "0xAF7920", VA = "0x10AF8520", Slot = "10")]
			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			// Token: 0x1700001F RID: 31
			// (get) Token: 0x06000117 RID: 279 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x1700001F")]
			object IEnumerator.Current
			{
				[Token(Token = "0x6000117")]
				[Address(RVA = "0xAF8570", Offset = "0xAF7970", VA = "0x10AF8570", Slot = "9")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x06000118 RID: 280 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000118")]
			[Address(RVA = "0xAF8410", Offset = "0xAF7810", VA = "0x10AF8410", Slot = "4")]
			[DebuggerHidden]
			IEnumerator<TSource> IEnumerable<!0>.GetEnumerator()
			{
				return null;
			}

			// Token: 0x06000119 RID: 281 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000119")]
			[Address(RVA = "0xAF84A0", Offset = "0xAF78A0", VA = "0x10AF84A0", Slot = "5")]
			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}

			// Token: 0x0400005A RID: 90
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400005A")]
			private int <>1__state;

			// Token: 0x0400005B RID: 91
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400005B")]
			private TSource <>2__current;

			// Token: 0x0400005C RID: 92
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400005C")]
			private int <>l__initialThreadId;

			// Token: 0x0400005D RID: 93
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400005D")]
			private IEqualityComparer<TSource> comparer;

			// Token: 0x0400005E RID: 94
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400005E")]
			public IEqualityComparer<TSource> <>3__comparer;

			// Token: 0x0400005F RID: 95
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400005F")]
			private IEnumerable<TSource> first;

			// Token: 0x04000060 RID: 96
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000060")]
			public IEnumerable<TSource> <>3__first;

			// Token: 0x04000061 RID: 97
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000061")]
			private Set<TSource> <set>5__1;

			// Token: 0x04000062 RID: 98
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000062")]
			private IEnumerable<TSource> second;

			// Token: 0x04000063 RID: 99
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000063")]
			public IEnumerable<TSource> <>3__second;

			// Token: 0x04000064 RID: 100
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000064")]
			private IEnumerator<TSource> <>7__wrap1;
		}

		// Token: 0x02000028 RID: 40
		[Token(Token = "0x2000028")]
		[CompilerGenerated]
		private sealed class <CastIterator>d__99<TResult> : IEnumerable<!0>, IEnumerable, IEnumerator<!0>, IDisposable, IEnumerator
		{
			// Token: 0x0600011A RID: 282 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600011A")]
			[Address(RVA = "0xE39940", Offset = "0xE38D40", VA = "0x10E39940")]
			[DebuggerHidden]
			public <CastIterator>d__99(int <>1__state)
			{
			}

			// Token: 0x0600011B RID: 283 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600011B")]
			[Address(RVA = "0xAF7BD0", Offset = "0xAF6FD0", VA = "0x10AF7BD0", Slot = "7")]
			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			// Token: 0x0600011C RID: 284 RVA: 0x00002538 File Offset: 0x00000738
			[Token(Token = "0x600011C")]
			[Address(RVA = "0xE39290", Offset = "0xE38690", VA = "0x10E39290", Slot = "8")]
			private bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x0600011D RID: 285 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600011D")]
			[Address(RVA = "0xE39880", Offset = "0xE38C80", VA = "0x10E39880")]
			private void <>m__Finally1()
			{
			}

			// Token: 0x17000020 RID: 32
			// (get) Token: 0x0600011E RID: 286 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000020")]
			TResult IEnumerator<!0>.Current
			{
				[Token(Token = "0x600011E")]
				[Address(RVA = "0x436C30", Offset = "0x436030", VA = "0x10436C30", Slot = "6")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x0600011F RID: 287 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600011F")]
			[Address(RVA = "0xE39790", Offset = "0xE38B90", VA = "0x10E39790", Slot = "10")]
			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			// Token: 0x17000021 RID: 33
			// (get) Token: 0x06000120 RID: 288 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000021")]
			object IEnumerator.Current
			{
				[Token(Token = "0x6000120")]
				[Address(RVA = "0xE39830", Offset = "0xE38C30", VA = "0x10E39830", Slot = "9")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x06000121 RID: 289 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000121")]
			[Address(RVA = "0xE39660", Offset = "0xE38A60", VA = "0x10E39660", Slot = "4")]
			[DebuggerHidden]
			IEnumerator<TResult> IEnumerable<!0>.GetEnumerator()
			{
				return null;
			}

			// Token: 0x06000122 RID: 290 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000122")]
			[Address(RVA = "0xE39760", Offset = "0xE38B60", VA = "0x10E39760", Slot = "5")]
			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}

			// Token: 0x04000065 RID: 101
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000065")]
			private int <>1__state;

			// Token: 0x04000066 RID: 102
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000066")]
			private TResult <>2__current;

			// Token: 0x04000067 RID: 103
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000067")]
			private int <>l__initialThreadId;

			// Token: 0x04000068 RID: 104
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000068")]
			private IEnumerable source;

			// Token: 0x04000069 RID: 105
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000069")]
			public IEnumerable <>3__source;

			// Token: 0x0400006A RID: 106
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400006A")]
			private IEnumerator <>7__wrap1;
		}
	}
}
