using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Provides methods for creating, manipulating, searching, and sorting arrays, thereby serving as the base class for all arrays in the common language runtime.</summary>
	// Token: 0x0200007D RID: 125
	[Token(Token = "0x200007D")]
	public abstract class Array : ICollection, IEnumerable, IList, IStructuralComparable, IStructuralEquatable, ICloneable
	{
		/// <summary>Creates a multidimensional <see cref="T:System.Array" /> of the specified <see cref="T:System.Type" /> and dimension lengths, with zero-based indexing. The dimension lengths are specified in an array of 64-bit integers.</summary>
		/// <param name="elementType">The <see cref="T:System.Type" /> of the <see cref="T:System.Array" /> to create.</param>
		/// <param name="lengths">An array of 64-bit integers that represent the size of each dimension of the <see cref="T:System.Array" /> to create. Each integer in the array must be between zero and <see cref="F:System.Int32.MaxValue" />, inclusive.</param>
		/// <returns>A new multidimensional <see cref="T:System.Array" /> of the specified <see cref="T:System.Type" /> with the specified length for each dimension, using zero-based indexing.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="elementType" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="lengths" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="elementType" /> is not a valid <see cref="T:System.Type" />.  
		/// -or-  
		/// The <paramref name="lengths" /> array contains less than one element.</exception>
		/// <exception cref="T:System.NotSupportedException">
		///   <paramref name="elementType" /> is not supported. For example, <see cref="T:System.Void" /> is not supported.  
		/// -or-  
		/// <paramref name="elementType" /> is an open generic type.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">Any value in <paramref name="lengths" /> is less than zero or greater than <see cref="F:System.Int32.MaxValue" />.</exception>
		// Token: 0x06000302 RID: 770 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000302")]
		[Address(RVA = "0x98E230", Offset = "0x98D630", VA = "0x1098E230")]
		public static Array CreateInstance(Type elementType, params long[] lengths)
		{
			return null;
		}

		/// <summary>Returns a read-only wrapper for the specified array.</summary>
		/// <param name="array">The one-dimensional, zero-based array to wrap in a read-only <see cref="T:System.Collections.ObjectModel.ReadOnlyCollection`1" /> wrapper.</param>
		/// <typeparam name="T">The type of the elements of the array.</typeparam>
		/// <returns>A read-only <see cref="T:System.Collections.ObjectModel.ReadOnlyCollection`1" /> wrapper for the specified array.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		// Token: 0x06000303 RID: 771 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000303")]
		[Address(RVA = "0x306930", Offset = "0x305D30", VA = "0x10306930")]
		public static ReadOnlyCollection<T> AsReadOnly<T>(T[] array)
		{
			return null;
		}

		/// <summary>Changes the number of elements of a one-dimensional array to the specified new size.</summary>
		/// <param name="array">The one-dimensional, zero-based array to resize, or <see langword="null" /> to create a new array with the specified size.</param>
		/// <param name="newSize">The size of the new array.</param>
		/// <typeparam name="T">The type of the elements of the array.</typeparam>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="newSize" /> is less than zero.</exception>
		// Token: 0x06000304 RID: 772 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000304")]
		[Address(RVA = "0x5C44E0", Offset = "0x5C38E0", VA = "0x105C44E0")]
		public static void Resize<T>(ref T[] array, int newSize)
		{
		}

		/// <summary>Gets the number of elements contained in the <see cref="T:System.Array" />.</summary>
		/// <returns>The number of elements contained in the collection.</returns>
		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000305 RID: 773 RVA: 0x00003588 File Offset: 0x00001788
		[Token(Token = "0x17000062")]
		int ICollection.Count
		{
			[Token(Token = "0x6000305")]
			[Address(RVA = "0x98F7A0", Offset = "0x98EBA0", VA = "0x1098F7A0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000306 RID: 774 RVA: 0x000035A0 File Offset: 0x000017A0
		[Token(Token = "0x17000063")]
		bool IList.IsReadOnly
		{
			[Token(Token = "0x6000306")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "13")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets or sets the element at the specified index.</summary>
		/// <param name="index">The index of the element to get or set.</param>
		/// <returns>The element at the specified index.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than zero.  
		/// -or-  
		/// <paramref name="index" /> is equal to or greater than <see cref="P:System.Collections.ICollection.Count" />.</exception>
		/// <exception cref="T:System.ArgumentException">The current <see cref="T:System.Array" /> does not have exactly one dimension.</exception>
		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000307 RID: 775 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x06000308 RID: 776 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000064")]
		object IList.Item
		{
			[Token(Token = "0x6000307")]
			[Address(RVA = "0x990E30", Offset = "0x990230", VA = "0x10990E30", Slot = "8")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000308")]
			[Address(RVA = "0x990E40", Offset = "0x990240", VA = "0x10990E40", Slot = "9")]
			set
			{
			}
		}

		/// <summary>Calling this method always throws a <see cref="T:System.NotSupportedException" /> exception.</summary>
		/// <param name="value">The object to be added to the <see cref="T:System.Collections.IList" />.</param>
		/// <returns>Adding a value to an array is not supported. No value is returned.</returns>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Collections.IList" /> has a fixed size.</exception>
		// Token: 0x06000309 RID: 777 RVA: 0x000035B8 File Offset: 0x000017B8
		[Token(Token = "0x6000309")]
		[Address(RVA = "0x990C10", Offset = "0x990010", VA = "0x10990C10", Slot = "10")]
		int IList.Add(object value)
		{
			return 0;
		}

		/// <summary>Determines whether an element is in the <see cref="T:System.Collections.IList" />.</summary>
		/// <param name="value">The object to locate in the current list. The element to locate can be <see langword="null" /> for reference types.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="value" /> is found in the <see cref="T:System.Collections.IList" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600030A RID: 778 RVA: 0x000035D0 File Offset: 0x000017D0
		[Token(Token = "0x600030A")]
		[Address(RVA = "0x990CC0", Offset = "0x9900C0", VA = "0x10990CC0", Slot = "11")]
		bool IList.Contains(object value)
		{
			return default(bool);
		}

		/// <summary>Removes all items from the <see cref="T:System.Collections.IList" />.</summary>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Collections.IList" /> is read-only.</exception>
		// Token: 0x0600030B RID: 779 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600030B")]
		[Address(RVA = "0x990C60", Offset = "0x990060", VA = "0x10990C60", Slot = "12")]
		void IList.Clear()
		{
		}

		/// <summary>Determines the index of a specific item in the <see cref="T:System.Collections.IList" />.</summary>
		/// <param name="value">The object to locate in the current list.</param>
		/// <returns>The index of value if found in the list; otherwise, -1.</returns>
		// Token: 0x0600030C RID: 780 RVA: 0x000035E8 File Offset: 0x000017E8
		[Token(Token = "0x600030C")]
		[Address(RVA = "0x98F640", Offset = "0x98EA40", VA = "0x1098F640", Slot = "15")]
		int IList.IndexOf(object value)
		{
			return 0;
		}

		/// <summary>Inserts an item to the <see cref="T:System.Collections.IList" /> at the specified index.</summary>
		/// <param name="index">The index at which <paramref name="value" /> should be inserted.</param>
		/// <param name="value">The object to insert.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is not a valid index in the <see cref="T:System.Collections.IList" />.</exception>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Collections.IList" /> is read-only.  
		///  -or-  
		///  The <see cref="T:System.Collections.IList" /> has a fixed size.</exception>
		/// <exception cref="T:System.NullReferenceException">
		///   <paramref name="value" /> is null reference in the <see cref="T:System.Collections.IList" />.</exception>
		// Token: 0x0600030D RID: 781 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600030D")]
		[Address(RVA = "0x990D40", Offset = "0x990140", VA = "0x10990D40", Slot = "16")]
		void IList.Insert(int index, object value)
		{
		}

		/// <summary>Removes the first occurrence of a specific object from the <see cref="T:System.Collections.IList" />.</summary>
		/// <param name="value">The object to remove from the <see cref="T:System.Collections.IList" />.</param>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Collections.IList" /> is read-only.  
		///  -or-  
		///  The <see cref="T:System.Collections.IList" /> has a fixed size.</exception>
		// Token: 0x0600030E RID: 782 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600030E")]
		[Address(RVA = "0x990DE0", Offset = "0x9901E0", VA = "0x10990DE0", Slot = "17")]
		void IList.Remove(object value)
		{
		}

		/// <summary>Removes the <see cref="T:System.Collections.IList" /> item at the specified index.</summary>
		/// <param name="index">The index of the element to remove.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">index is not a valid index in the <see cref="T:System.Collections.IList" />.</exception>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Collections.IList" /> is read-only.  
		///  -or-  
		///  The <see cref="T:System.Collections.IList" /> has a fixed size.</exception>
		// Token: 0x0600030F RID: 783 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600030F")]
		[Address(RVA = "0x990D90", Offset = "0x990190", VA = "0x10990D90", Slot = "18")]
		void IList.RemoveAt(int index)
		{
		}

		/// <summary>Copies all the elements of the current one-dimensional array to the specified one-dimensional array starting at the specified destination array index. The index is specified as a 32-bit integer.</summary>
		/// <param name="array">The one-dimensional array that is the destination of the elements copied from the current array.</param>
		/// <param name="index">A 32-bit integer that represents the index in <paramref name="array" /> at which copying begins.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than the lower bound of <paramref name="array" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="array" /> is multidimensional.  
		/// -or-  
		/// The number of elements in the source array is greater than the available number of elements from <paramref name="index" /> to the end of the destination <paramref name="array" />.</exception>
		/// <exception cref="T:System.ArrayTypeMismatchException">The type of the source <see cref="T:System.Array" /> cannot be cast automatically to the type of the destination <paramref name="array" />.</exception>
		/// <exception cref="T:System.RankException">The source array is multidimensional.</exception>
		/// <exception cref="T:System.InvalidCastException">At least one element in the source <see cref="T:System.Array" /> cannot be cast to the type of destination <paramref name="array" />.</exception>
		// Token: 0x06000310 RID: 784 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000310")]
		[Address(RVA = "0x98D990", Offset = "0x98CD90", VA = "0x1098D990", Slot = "4")]
		public void CopyTo(Array array, int index)
		{
		}

		/// <summary>Creates a shallow copy of the <see cref="T:System.Array" />.</summary>
		/// <returns>A shallow copy of the <see cref="T:System.Array" />.</returns>
		// Token: 0x06000311 RID: 785 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000311")]
		[Address(RVA = "0x423E20", Offset = "0x423220", VA = "0x10423E20", Slot = "22")]
		public object Clone()
		{
			return null;
		}

		/// <summary>Determines whether the current collection object precedes, occurs in the same position as, or follows another object in the sort order.</summary>
		/// <param name="other">The object to compare with the current instance.</param>
		/// <param name="comparer">An object that compares the current object and <paramref name="other" />.</param>
		/// <returns>An integer that indicates the relationship of the current collection object to other, as shown in the following table.  
		///   Return value  
		///
		///   Description  
		///
		///   -1  
		///
		///   The current instance precedes <paramref name="other" />.  
		///
		///   0  
		///
		///   The current instance and <paramref name="other" /> are equal.  
		///
		///   1  
		///
		///   The current instance follows <paramref name="other" />.</returns>
		// Token: 0x06000312 RID: 786 RVA: 0x00003600 File Offset: 0x00001800
		[Token(Token = "0x6000312")]
		[Address(RVA = "0x990E60", Offset = "0x990260", VA = "0x10990E60", Slot = "19")]
		int IStructuralComparable.CompareTo(object other, IComparer comparer)
		{
			return 0;
		}

		/// <summary>Determines whether an object is equal to the current instance.</summary>
		/// <param name="other">The object to compare with the current instance.</param>
		/// <param name="comparer">An object that determines whether the current instance and <paramref name="other" /> are equal.</param>
		/// <returns>
		///   <see langword="true" /> if the two objects are equal; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000313 RID: 787 RVA: 0x00003618 File Offset: 0x00001818
		[Token(Token = "0x6000313")]
		[Address(RVA = "0x991020", Offset = "0x990420", VA = "0x10991020", Slot = "20")]
		bool IStructuralEquatable.Equals(object other, IEqualityComparer comparer)
		{
			return default(bool);
		}

		// Token: 0x06000314 RID: 788 RVA: 0x00003630 File Offset: 0x00001830
		[Token(Token = "0x6000314")]
		[Address(RVA = "0x98D8D0", Offset = "0x98CCD0", VA = "0x1098D8D0")]
		internal static int CombineHashCodes(int h1, int h2)
		{
			return 0;
		}

		/// <summary>Returns a hash code for the current instance.</summary>
		/// <param name="comparer">An object that computes the hash code of the current object.</param>
		/// <returns>The hash code for the current instance.</returns>
		// Token: 0x06000315 RID: 789 RVA: 0x00003648 File Offset: 0x00001848
		[Token(Token = "0x6000315")]
		[Address(RVA = "0x9911C0", Offset = "0x9905C0", VA = "0x109911C0", Slot = "21")]
		int IStructuralEquatable.GetHashCode(IEqualityComparer comparer)
		{
			return 0;
		}

		/// <summary>Searches an entire one-dimensional sorted array for a specific element, using the <see cref="T:System.IComparable" /> interface implemented by each element of the array and by the specified object.</summary>
		/// <param name="array">The sorted one-dimensional <see cref="T:System.Array" /> to search.</param>
		/// <param name="value">The object to search for.</param>
		/// <returns>The index of the specified <paramref name="value" /> in the specified <paramref name="array" />, if <paramref name="value" /> is found; otherwise, a negative number. If <paramref name="value" /> is not found and <paramref name="value" /> is less than one or more elements in <paramref name="array" />, the negative number returned is the bitwise complement of the index of the first element that is larger than <paramref name="value" />. If <paramref name="value" /> is not found and <paramref name="value" /> is greater than all elements in <paramref name="array" />, the negative number returned is the bitwise complement of (the index of the last element plus 1). If this method is called with a non-sorted <paramref name="array" />, the return value can be incorrect and a negative number could be returned, even if <paramref name="value" /> is present in <paramref name="array" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.RankException">
		///   <paramref name="array" /> is multidimensional.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="value" /> is of a type that is not compatible with the elements of <paramref name="array" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">
		///   <paramref name="value" /> does not implement the <see cref="T:System.IComparable" /> interface, and the search encounters an element that does not implement the <see cref="T:System.IComparable" /> interface.</exception>
		// Token: 0x06000316 RID: 790 RVA: 0x00003660 File Offset: 0x00001860
		[Token(Token = "0x6000316")]
		[Address(RVA = "0x98D2C0", Offset = "0x98C6C0", VA = "0x1098D2C0")]
		public static int BinarySearch(Array array, object value)
		{
			return 0;
		}

		// Token: 0x06000317 RID: 791 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000317")]
		[Address(RVA = "0xBDD8D0", Offset = "0xBDCCD0", VA = "0x10BDD8D0")]
		public static TOutput[] ConvertAll<TOutput, TInput>(TInput[] array, Converter<TInput, TOutput> converter)
		{
			return null;
		}

		/// <summary>Copies a range of elements from an <see cref="T:System.Array" /> starting at the first element and pastes them into another <see cref="T:System.Array" /> starting at the first element. The length is specified as a 64-bit integer.</summary>
		/// <param name="sourceArray">The <see cref="T:System.Array" /> that contains the data to copy.</param>
		/// <param name="destinationArray">The <see cref="T:System.Array" /> that receives the data.</param>
		/// <param name="length">A 64-bit integer that represents the number of elements to copy. The integer must be between zero and <see cref="F:System.Int32.MaxValue" />, inclusive.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="sourceArray" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="destinationArray" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.RankException">
		///   <paramref name="sourceArray" /> and <paramref name="destinationArray" /> have different ranks.</exception>
		/// <exception cref="T:System.ArrayTypeMismatchException">
		///   <paramref name="sourceArray" /> and <paramref name="destinationArray" /> are of incompatible types.</exception>
		/// <exception cref="T:System.InvalidCastException">At least one element in <paramref name="sourceArray" /> cannot be cast to the type of <paramref name="destinationArray" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="length" /> is less than 0 or greater than <see cref="F:System.Int32.MaxValue" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="length" /> is greater than the number of elements in <paramref name="sourceArray" />.  
		/// -or-  
		/// <paramref name="length" /> is greater than the number of elements in <paramref name="destinationArray" />.</exception>
		// Token: 0x06000318 RID: 792 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000318")]
		[Address(RVA = "0x98DA20", Offset = "0x98CE20", VA = "0x1098DA20")]
		public static void Copy(Array sourceArray, Array destinationArray, long length)
		{
		}

		/// <summary>Copies a range of elements from an <see cref="T:System.Array" /> starting at the specified source index and pastes them to another <see cref="T:System.Array" /> starting at the specified destination index. The length and the indexes are specified as 64-bit integers.</summary>
		/// <param name="sourceArray">The <see cref="T:System.Array" /> that contains the data to copy.</param>
		/// <param name="sourceIndex">A 64-bit integer that represents the index in the <paramref name="sourceArray" /> at which copying begins.</param>
		/// <param name="destinationArray">The <see cref="T:System.Array" /> that receives the data.</param>
		/// <param name="destinationIndex">A 64-bit integer that represents the index in the <paramref name="destinationArray" /> at which storing begins.</param>
		/// <param name="length">A 64-bit integer that represents the number of elements to copy. The integer must be between zero and <see cref="F:System.Int32.MaxValue" />, inclusive.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="sourceArray" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="destinationArray" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.RankException">
		///   <paramref name="sourceArray" /> and <paramref name="destinationArray" /> have different ranks.</exception>
		/// <exception cref="T:System.ArrayTypeMismatchException">
		///   <paramref name="sourceArray" /> and <paramref name="destinationArray" /> are of incompatible types.</exception>
		/// <exception cref="T:System.InvalidCastException">At least one element in <paramref name="sourceArray" /> cannot be cast to the type of <paramref name="destinationArray" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="sourceIndex" /> is outside the range of valid indexes for the <paramref name="sourceArray" />.  
		/// -or-  
		/// <paramref name="destinationIndex" /> is outside the range of valid indexes for the <paramref name="destinationArray" />.  
		/// -or-  
		/// <paramref name="length" /> is less than 0 or greater than <see cref="F:System.Int32.MaxValue" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="length" /> is greater than the number of elements from <paramref name="sourceIndex" /> to the end of <paramref name="sourceArray" />.  
		/// -or-  
		/// <paramref name="length" /> is greater than the number of elements from <paramref name="destinationIndex" /> to the end of <paramref name="destinationArray" />.</exception>
		// Token: 0x06000319 RID: 793 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000319")]
		[Address(RVA = "0x98E070", Offset = "0x98D470", VA = "0x1098E070")]
		public static void Copy(Array sourceArray, long sourceIndex, Array destinationArray, long destinationIndex, long length)
		{
		}

		/// <summary>Copies all the elements of the current one-dimensional array to the specified one-dimensional array starting at the specified destination array index. The index is specified as a 64-bit integer.</summary>
		/// <param name="array">The one-dimensional array that is the destination of the elements copied from the current array.</param>
		/// <param name="index">A 64-bit integer that represents the index in <paramref name="array" /> at which copying begins.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is outside the range of valid indexes for <paramref name="array" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="array" /> is multidimensional.  
		/// -or-  
		/// The number of elements in the source array is greater than the available number of elements from <paramref name="index" /> to the end of the destination <paramref name="array" />.</exception>
		/// <exception cref="T:System.ArrayTypeMismatchException">The type of the source <see cref="T:System.Array" /> cannot be cast automatically to the type of the destination <paramref name="array" />.</exception>
		/// <exception cref="T:System.RankException">The source <see cref="T:System.Array" /> is multidimensional.</exception>
		/// <exception cref="T:System.InvalidCastException">At least one element in the source <see cref="T:System.Array" /> cannot be cast to the type of destination <paramref name="array" />.</exception>
		// Token: 0x0600031A RID: 794 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600031A")]
		[Address(RVA = "0x98D900", Offset = "0x98CD00", VA = "0x1098D900")]
		public void CopyTo(Array array, long index)
		{
		}

		/// <summary>Performs the specified action on each element of the specified array.</summary>
		/// <param name="array">The one-dimensional, zero-based <see cref="T:System.Array" /> on whose elements the action is to be performed.</param>
		/// <param name="action">The <see cref="T:System.Action`1" /> to perform on each element of <paramref name="array" />.</param>
		/// <typeparam name="T">The type of the elements of the array.</typeparam>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="action" /> is <see langword="null" />.</exception>
		// Token: 0x0600031B RID: 795 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600031B")]
		[Address(RVA = "0x2DFF80", Offset = "0x2DF380", VA = "0x102DFF80")]
		public static void ForEach<T>(T[] array, Action<T> action)
		{
		}

		/// <summary>Gets a 64-bit integer that represents the total number of elements in all the dimensions of the <see cref="T:System.Array" />.</summary>
		/// <returns>A 64-bit integer that represents the total number of elements in all the dimensions of the <see cref="T:System.Array" />.</returns>
		// Token: 0x17000065 RID: 101
		// (get) Token: 0x0600031C RID: 796 RVA: 0x00003678 File Offset: 0x00001878
		[Token(Token = "0x17000065")]
		public long LongLength
		{
			[Token(Token = "0x600031C")]
			[Address(RVA = "0x991340", Offset = "0x990740", VA = "0x10991340")]
			get
			{
				return 0L;
			}
		}

		/// <summary>Gets a 64-bit integer that represents the number of elements in the specified dimension of the <see cref="T:System.Array" />.</summary>
		/// <param name="dimension">A zero-based dimension of the <see cref="T:System.Array" /> whose length needs to be determined.</param>
		/// <returns>A 64-bit integer that represents the number of elements in the specified dimension.</returns>
		/// <exception cref="T:System.IndexOutOfRangeException">
		///   <paramref name="dimension" /> is less than zero.  
		/// -or-  
		/// <paramref name="dimension" /> is equal to or greater than <see cref="P:System.Array.Rank" />.</exception>
		// Token: 0x0600031D RID: 797 RVA: 0x00003690 File Offset: 0x00001890
		[Token(Token = "0x600031D")]
		[Address(RVA = "0x98EC30", Offset = "0x98E030", VA = "0x1098EC30")]
		public long GetLongLength(int dimension)
		{
			return 0L;
		}

		/// <summary>Gets the value at the specified position in the one-dimensional <see cref="T:System.Array" />. The index is specified as a 64-bit integer.</summary>
		/// <param name="index">A 64-bit integer that represents the position of the <see cref="T:System.Array" /> element to get.</param>
		/// <returns>The value at the specified position in the one-dimensional <see cref="T:System.Array" />.</returns>
		/// <exception cref="T:System.ArgumentException">The current <see cref="T:System.Array" /> does not have exactly one dimension.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is outside the range of valid indexes for the current <see cref="T:System.Array" />.</exception>
		// Token: 0x0600031E RID: 798 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600031E")]
		[Address(RVA = "0x98F200", Offset = "0x98E600", VA = "0x1098F200")]
		public object GetValue(long index)
		{
			return null;
		}

		/// <summary>Gets the value at the specified position in the two-dimensional <see cref="T:System.Array" />. The indexes are specified as 64-bit integers.</summary>
		/// <param name="index1">A 64-bit integer that represents the first-dimension index of the <see cref="T:System.Array" /> element to get.</param>
		/// <param name="index2">A 64-bit integer that represents the second-dimension index of the <see cref="T:System.Array" /> element to get.</param>
		/// <returns>The value at the specified position in the two-dimensional <see cref="T:System.Array" />.</returns>
		/// <exception cref="T:System.ArgumentException">The current <see cref="T:System.Array" /> does not have exactly two dimensions.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">Either <paramref name="index1" /> or <paramref name="index2" /> is outside the range of valid indexes for the corresponding dimension of the current <see cref="T:System.Array" />.</exception>
		// Token: 0x0600031F RID: 799 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600031F")]
		[Address(RVA = "0x98F310", Offset = "0x98E710", VA = "0x1098F310")]
		public object GetValue(long index1, long index2)
		{
			return null;
		}

		/// <summary>Gets the value at the specified position in the three-dimensional <see cref="T:System.Array" />. The indexes are specified as 64-bit integers.</summary>
		/// <param name="index1">A 64-bit integer that represents the first-dimension index of the <see cref="T:System.Array" /> element to get.</param>
		/// <param name="index2">A 64-bit integer that represents the second-dimension index of the <see cref="T:System.Array" /> element to get.</param>
		/// <param name="index3">A 64-bit integer that represents the third-dimension index of the <see cref="T:System.Array" /> element to get.</param>
		/// <returns>The value at the specified position in the three-dimensional <see cref="T:System.Array" />.</returns>
		/// <exception cref="T:System.ArgumentException">The current <see cref="T:System.Array" /> does not have exactly three dimensions.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index1" /> or <paramref name="index2" /> or <paramref name="index3" /> is outside the range of valid indexes for the corresponding dimension of the current <see cref="T:System.Array" />.</exception>
		// Token: 0x06000320 RID: 800 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000320")]
		[Address(RVA = "0x98EE50", Offset = "0x98E250", VA = "0x1098EE50")]
		public object GetValue(long index1, long index2, long index3)
		{
			return null;
		}

		/// <summary>Gets the value at the specified position in the multidimensional <see cref="T:System.Array" />. The indexes are specified as an array of 64-bit integers.</summary>
		/// <param name="indices">A one-dimensional array of 64-bit integers that represent the indexes specifying the position of the <see cref="T:System.Array" /> element to get.</param>
		/// <returns>The value at the specified position in the multidimensional <see cref="T:System.Array" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="indices" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The number of dimensions in the current <see cref="T:System.Array" /> is not equal to the number of elements in <paramref name="indices" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">Any element in <paramref name="indices" /> is outside the range of valid indexes for the corresponding dimension of the current <see cref="T:System.Array" />.</exception>
		// Token: 0x06000321 RID: 801 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000321")]
		[Address(RVA = "0x98ED00", Offset = "0x98E100", VA = "0x1098ED00")]
		public object GetValue(params long[] indices)
		{
			return null;
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Array" /> has a fixed size.</summary>
		/// <returns>This property is always <see langword="true" /> for all arrays.</returns>
		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000322 RID: 802 RVA: 0x000036A8 File Offset: 0x000018A8
		[Token(Token = "0x17000066")]
		public bool IsFixedSize
		{
			[Token(Token = "0x6000322")]
			[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "14")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Array" /> is read-only.</summary>
		/// <returns>This property is always <see langword="false" /> for all arrays.</returns>
		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000323 RID: 803 RVA: 0x000036C0 File Offset: 0x000018C0
		[Token(Token = "0x17000067")]
		public bool IsReadOnly
		{
			[Token(Token = "0x6000323")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "23")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value indicating whether access to the <see cref="T:System.Array" /> is synchronized (thread safe).</summary>
		/// <returns>This property is always <see langword="false" /> for all arrays.</returns>
		// Token: 0x17000068 RID: 104
		// (get) Token: 0x06000324 RID: 804 RVA: 0x000036D8 File Offset: 0x000018D8
		[Token(Token = "0x17000068")]
		public bool IsSynchronized
		{
			[Token(Token = "0x6000324")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "24")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets an object that can be used to synchronize access to the <see cref="T:System.Array" />.</summary>
		/// <returns>An object that can be used to synchronize access to the <see cref="T:System.Array" />.</returns>
		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000325 RID: 805 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000069")]
		public object SyncRoot
		{
			[Token(Token = "0x6000325")]
			[Address(RVA = "0x2903E0", Offset = "0x28F7E0", VA = "0x102903E0", Slot = "6")]
			get
			{
				return null;
			}
		}

		/// <summary>Searches a range of elements in a one-dimensional sorted array for a value, using the <see cref="T:System.IComparable" /> interface implemented by each element of the array and by the specified value.</summary>
		/// <param name="array">The sorted one-dimensional <see cref="T:System.Array" /> to search.</param>
		/// <param name="index">The starting index of the range to search.</param>
		/// <param name="length">The length of the range to search.</param>
		/// <param name="value">The object to search for.</param>
		/// <returns>The index of the specified <paramref name="value" /> in the specified <paramref name="array" />, if <paramref name="value" /> is found; otherwise, a negative number. If <paramref name="value" /> is not found and <paramref name="value" /> is less than one or more elements in <paramref name="array" />, the negative number returned is the bitwise complement of the index of the first element that is larger than <paramref name="value" />. If <paramref name="value" /> is not found and <paramref name="value" /> is greater than all elements in <paramref name="array" />, the negative number returned is the bitwise complement of (the index of the last element plus 1). If this method is called with a non-sorted <paramref name="array" />, the return value can be incorrect and a negative number could be returned, even if <paramref name="value" /> is present in <paramref name="array" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.RankException">
		///   <paramref name="array" /> is multidimensional.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than the lower bound of <paramref name="array" />.  
		/// -or-  
		/// <paramref name="length" /> is less than zero.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="index" /> and <paramref name="length" /> do not specify a valid range in <paramref name="array" />.  
		/// -or-  
		/// <paramref name="value" /> is of a type that is not compatible with the elements of <paramref name="array" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">
		///   <paramref name="value" /> does not implement the <see cref="T:System.IComparable" /> interface, and the search encounters an element that does not implement the <see cref="T:System.IComparable" /> interface.</exception>
		// Token: 0x06000326 RID: 806 RVA: 0x000036F0 File Offset: 0x000018F0
		[Token(Token = "0x6000326")]
		[Address(RVA = "0x98D3C0", Offset = "0x98C7C0", VA = "0x1098D3C0")]
		public static int BinarySearch(Array array, int index, int length, object value)
		{
			return 0;
		}

		/// <summary>Searches an entire one-dimensional sorted array for a value using the specified <see cref="T:System.Collections.IComparer" /> interface.</summary>
		/// <param name="array">The sorted one-dimensional <see cref="T:System.Array" /> to search.</param>
		/// <param name="value">The object to search for.</param>
		/// <param name="comparer">The <see cref="T:System.Collections.IComparer" /> implementation to use when comparing elements.  
		///  -or-  
		///  <see langword="null" /> to use the <see cref="T:System.IComparable" /> implementation of each element.</param>
		/// <returns>The index of the specified <paramref name="value" /> in the specified <paramref name="array" />, if <paramref name="value" /> is found; otherwise, a negative number. If <paramref name="value" /> is not found and <paramref name="value" /> is less than one or more elements in <paramref name="array" />, the negative number returned is the bitwise complement of the index of the first element that is larger than <paramref name="value" />. If <paramref name="value" /> is not found and <paramref name="value" /> is greater than all elements in <paramref name="array" />, the negative number returned is the bitwise complement of (the index of the last element plus 1). If this method is called with a non-sorted <paramref name="array" />, the return value can be incorrect and a negative number could be returned, even if <paramref name="value" /> is present in <paramref name="array" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.RankException">
		///   <paramref name="array" /> is multidimensional.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="comparer" /> is <see langword="null" />, and <paramref name="value" /> is of a type that is not compatible with the elements of <paramref name="array" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">
		///   <paramref name="comparer" /> is <see langword="null" />, <paramref name="value" /> does not implement the <see cref="T:System.IComparable" /> interface, and the search encounters an element that does not implement the <see cref="T:System.IComparable" /> interface.</exception>
		// Token: 0x06000327 RID: 807 RVA: 0x00003708 File Offset: 0x00001908
		[Token(Token = "0x6000327")]
		[Address(RVA = "0x98D340", Offset = "0x98C740", VA = "0x1098D340")]
		public static int BinarySearch(Array array, object value, IComparer comparer)
		{
			return 0;
		}

		/// <summary>Searches a range of elements in a one-dimensional sorted array for a value, using the specified <see cref="T:System.Collections.IComparer" /> interface.</summary>
		/// <param name="array">The sorted one-dimensional <see cref="T:System.Array" /> to search.</param>
		/// <param name="index">The starting index of the range to search.</param>
		/// <param name="length">The length of the range to search.</param>
		/// <param name="value">The object to search for.</param>
		/// <param name="comparer">The <see cref="T:System.Collections.IComparer" /> implementation to use when comparing elements.  
		///  -or-  
		///  <see langword="null" /> to use the <see cref="T:System.IComparable" /> implementation of each element.</param>
		/// <returns>The index of the specified <paramref name="value" /> in the specified <paramref name="array" />, if <paramref name="value" /> is found; otherwise, a negative number. If <paramref name="value" /> is not found and <paramref name="value" /> is less than one or more elements in <paramref name="array" />, the negative number returned is the bitwise complement of the index of the first element that is larger than <paramref name="value" />. If <paramref name="value" /> is not found and <paramref name="value" /> is greater than all elements in <paramref name="array" />, the negative number returned is the bitwise complement of (the index of the last element plus 1). If this method is called with a non-sorted <paramref name="array" />, the return value can be incorrect and a negative number could be returned, even if <paramref name="value" /> is present in <paramref name="array" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.RankException">
		///   <paramref name="array" /> is multidimensional.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than the lower bound of <paramref name="array" />.  
		/// -or-  
		/// <paramref name="length" /> is less than zero.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="index" /> and <paramref name="length" /> do not specify a valid range in <paramref name="array" />.  
		/// -or-  
		/// <paramref name="comparer" /> is <see langword="null" />, and <paramref name="value" /> is of a type that is not compatible with the elements of <paramref name="array" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">
		///   <paramref name="comparer" /> is <see langword="null" />, <paramref name="value" /> does not implement the <see cref="T:System.IComparable" /> interface, and the search encounters an element that does not implement the <see cref="T:System.IComparable" /> interface.</exception>
		// Token: 0x06000328 RID: 808 RVA: 0x00003720 File Offset: 0x00001920
		[Token(Token = "0x6000328")]
		[Address(RVA = "0x98D3E0", Offset = "0x98C7E0", VA = "0x1098D3E0")]
		public static int BinarySearch(Array array, int index, int length, object value, IComparer comparer)
		{
			return 0;
		}

		// Token: 0x06000329 RID: 809 RVA: 0x00003738 File Offset: 0x00001938
		[Token(Token = "0x6000329")]
		[Address(RVA = "0x98EC70", Offset = "0x98E070", VA = "0x1098EC70")]
		private static int GetMedian(int low, int hi)
		{
			return 0;
		}

		/// <summary>Searches an entire one-dimensional sorted array for a specific element, using the <see cref="T:System.IComparable`1" /> generic interface implemented by each element of the <see cref="T:System.Array" /> and by the specified object.</summary>
		/// <param name="array">The sorted one-dimensional, zero-based <see cref="T:System.Array" /> to search.</param>
		/// <param name="value">The object to search for.</param>
		/// <typeparam name="T">The type of the elements of the array.</typeparam>
		/// <returns>The index of the specified <paramref name="value" /> in the specified <paramref name="array" />, if <paramref name="value" /> is found; otherwise, a negative number. If <paramref name="value" /> is not found and <paramref name="value" /> is less than one or more elements in <paramref name="array" />, the negative number returned is the bitwise complement of the index of the first element that is larger than <paramref name="value" />. If <paramref name="value" /> is not found and <paramref name="value" /> is greater than all elements in <paramref name="array" />, the negative number returned is the bitwise complement of (the index of the last element plus 1). If this method is called with a non-sorted <paramref name="array" />, the return value can be incorrect and a negative number could be returned, even if <paramref name="value" /> is present in <paramref name="array" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">
		///   <paramref name="T" /> does not implement the <see cref="T:System.IComparable`1" /> generic interface.</exception>
		// Token: 0x0600032A RID: 810 RVA: 0x00003750 File Offset: 0x00001950
		[Token(Token = "0x600032A")]
		[Address(RVA = "0x99EF00", Offset = "0x99E300", VA = "0x1099EF00")]
		public static int BinarySearch<T>(T[] array, T value)
		{
			return 0;
		}

		/// <summary>Searches an entire one-dimensional sorted array for a value using the specified <see cref="T:System.Collections.Generic.IComparer`1" /> generic interface.</summary>
		/// <param name="array">The sorted one-dimensional, zero-based <see cref="T:System.Array" /> to search.</param>
		/// <param name="value">The object to search for.</param>
		/// <param name="comparer">The <see cref="T:System.Collections.Generic.IComparer`1" /> implementation to use when comparing elements.  
		///  -or-  
		///  <see langword="null" /> to use the <see cref="T:System.IComparable`1" /> implementation of each element.</param>
		/// <typeparam name="T">The type of the elements of the array.</typeparam>
		/// <returns>The index of the specified <paramref name="value" /> in the specified <paramref name="array" />, if <paramref name="value" /> is found; otherwise, a negative number. If <paramref name="value" /> is not found and <paramref name="value" /> is less than one or more elements in <paramref name="array" />, the negative number returned is the bitwise complement of the index of the first element that is larger than <paramref name="value" />. If <paramref name="value" /> is not found and <paramref name="value" /> is greater than all elements in <paramref name="array" />, the negative number returned is the bitwise complement of (the index of the last element plus 1). If this method is called with a non-sorted <paramref name="array" />, the return value can be incorrect and a negative number could be returned, even if <paramref name="value" /> is present in <paramref name="array" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="comparer" /> is <see langword="null" />, and <paramref name="value" /> is of a type that is not compatible with the elements of <paramref name="array" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">
		///   <paramref name="comparer" /> is <see langword="null" />, and <paramref name="T" /> does not implement the <see cref="T:System.IComparable`1" /> generic interface</exception>
		// Token: 0x0600032B RID: 811 RVA: 0x00003768 File Offset: 0x00001968
		[Token(Token = "0x600032B")]
		[Address(RVA = "0x99EF80", Offset = "0x99E380", VA = "0x1099EF80")]
		public static int BinarySearch<T>(T[] array, T value, IComparer<T> comparer)
		{
			return 0;
		}

		/// <summary>Searches a range of elements in a one-dimensional sorted array for a value, using the <see cref="T:System.IComparable`1" /> generic interface implemented by each element of the <see cref="T:System.Array" /> and by the specified value.</summary>
		/// <param name="array">The sorted one-dimensional, zero-based <see cref="T:System.Array" /> to search.</param>
		/// <param name="index">The starting index of the range to search.</param>
		/// <param name="length">The length of the range to search.</param>
		/// <param name="value">The object to search for.</param>
		/// <typeparam name="T">The type of the elements of the array.</typeparam>
		/// <returns>The index of the specified <paramref name="value" /> in the specified <paramref name="array" />, if <paramref name="value" /> is found; otherwise, a negative number. If <paramref name="value" /> is not found and <paramref name="value" /> is less than one or more elements in <paramref name="array" />, the negative number returned is the bitwise complement of the index of the first element that is larger than <paramref name="value" />. If <paramref name="value" /> is not found and <paramref name="value" /> is greater than all elements in <paramref name="array" />, the negative number returned is the bitwise complement of (the index of the last element plus 1). If this method is called with a non-sorted <paramref name="array" />, the return value can be incorrect and a negative number could be returned, even if <paramref name="value" /> is present in <paramref name="array" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than the lower bound of <paramref name="array" />.  
		/// -or-  
		/// <paramref name="length" /> is less than zero.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="index" /> and <paramref name="length" /> do not specify a valid range in <paramref name="array" />.  
		/// -or-  
		/// <paramref name="value" /> is of a type that is not compatible with the elements of <paramref name="array" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">
		///   <paramref name="T" /> does not implement the <see cref="T:System.IComparable`1" /> generic interface.</exception>
		// Token: 0x0600032C RID: 812 RVA: 0x00003780 File Offset: 0x00001980
		[Token(Token = "0x600032C")]
		[Address(RVA = "0x5CC710", Offset = "0x5CBB10", VA = "0x105CC710")]
		public static int BinarySearch<T>(T[] array, int index, int length, T value)
		{
			return 0;
		}

		/// <summary>Searches a range of elements in a one-dimensional sorted array for a value, using the specified <see cref="T:System.Collections.Generic.IComparer`1" /> generic interface.</summary>
		/// <param name="array">The sorted one-dimensional, zero-based <see cref="T:System.Array" /> to search.</param>
		/// <param name="index">The starting index of the range to search.</param>
		/// <param name="length">The length of the range to search.</param>
		/// <param name="value">The object to search for.</param>
		/// <param name="comparer">The <see cref="T:System.Collections.Generic.IComparer`1" /> implementation to use when comparing elements.  
		///  -or-  
		///  <see langword="null" /> to use the <see cref="T:System.IComparable`1" /> implementation of each element.</param>
		/// <typeparam name="T">The type of the elements of the array.</typeparam>
		/// <returns>The index of the specified <paramref name="value" /> in the specified <paramref name="array" />, if <paramref name="value" /> is found; otherwise, a negative number. If <paramref name="value" /> is not found and <paramref name="value" /> is less than one or more elements in <paramref name="array" />, the negative number returned is the bitwise complement of the index of the first element that is larger than <paramref name="value" />. If <paramref name="value" /> is not found and <paramref name="value" /> is greater than all elements in <paramref name="array" />, the negative number returned is the bitwise complement of (the index of the last element plus 1). If this method is called with a non-sorted <paramref name="array" />, the return value can be incorrect and a negative number could be returned, even if <paramref name="value" /> is present in <paramref name="array" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than the lower bound of <paramref name="array" />.  
		/// -or-  
		/// <paramref name="length" /> is less than zero.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="index" /> and <paramref name="length" /> do not specify a valid range in <paramref name="array" />.  
		/// -or-  
		/// <paramref name="comparer" /> is <see langword="null" />, and <paramref name="value" /> is of a type that is not compatible with the elements of <paramref name="array" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">
		///   <paramref name="comparer" /> is <see langword="null" />, and <paramref name="T" /> does not implement the <see cref="T:System.IComparable`1" /> generic interface.</exception>
		// Token: 0x0600032D RID: 813 RVA: 0x00003798 File Offset: 0x00001998
		[Token(Token = "0x600032D")]
		[Address(RVA = "0x99ED10", Offset = "0x99E110", VA = "0x1099ED10")]
		public static int BinarySearch<T>(T[] array, int index, int length, T value, IComparer<T> comparer)
		{
			return 0;
		}

		/// <summary>Searches for the specified object and returns the index of its first occurrence in a one-dimensional array.</summary>
		/// <param name="array">The one-dimensional array to search.</param>
		/// <param name="value">The object to locate in <paramref name="array" />.</param>
		/// <returns>The index of the first occurrence of <paramref name="value" /> in <paramref name="array" />, if found; otherwise, the lower bound of the array minus 1.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.RankException">
		///   <paramref name="array" /> is multidimensional.</exception>
		// Token: 0x0600032E RID: 814 RVA: 0x000037B0 File Offset: 0x000019B0
		[Token(Token = "0x600032E")]
		[Address(RVA = "0x98F640", Offset = "0x98EA40", VA = "0x1098F640")]
		public static int IndexOf(Array array, object value)
		{
			return 0;
		}

		/// <summary>Searches for the specified object in a range of elements of a one-dimensional array, and returns the index of its first occurrence. The range extends from a specified index to the end of the array.</summary>
		/// <param name="array">The one-dimensional array to search.</param>
		/// <param name="value">The object to locate in <paramref name="array" />.</param>
		/// <param name="startIndex">The starting index of the search. 0 (zero) is valid in an empty array.</param>
		/// <returns>The index of the first occurrence of <paramref name="value" />, if it's found, within the range of elements in <paramref name="array" /> that extends from <paramref name="startIndex" /> to the last element; otherwise, the lower bound of the array minus 1.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="startIndex" /> is outside the range of valid indexes for <paramref name="array" />.</exception>
		/// <exception cref="T:System.RankException">
		///   <paramref name="array" /> is multidimensional.</exception>
		// Token: 0x0600032F RID: 815 RVA: 0x000037C8 File Offset: 0x000019C8
		[Token(Token = "0x600032F")]
		[Address(RVA = "0x98F6C0", Offset = "0x98EAC0", VA = "0x1098F6C0")]
		public static int IndexOf(Array array, object value, int startIndex)
		{
			return 0;
		}

		/// <summary>Searches for the specified object in a range of elements of a one-dimensional array, and returns the index of ifs first occurrence. The range extends from a specified index for a specified number of elements.</summary>
		/// <param name="array">The one-dimensional array to search.</param>
		/// <param name="value">The object to locate in <paramref name="array" />.</param>
		/// <param name="startIndex">The starting index of the search. 0 (zero) is valid in an empty array.</param>
		/// <param name="count">The number of elements to search.</param>
		/// <returns>The index of the first occurrence of <paramref name="value" />, if it's found in the <paramref name="array" /> from index <paramref name="startIndex" /> to <paramref name="startIndex" /> + <paramref name="count" /> - 1; otherwise, the lower bound of the array minus 1.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="startIndex" /> is outside the range of valid indexes for <paramref name="array" />.  
		/// -or-  
		/// <paramref name="count" /> is less than zero.  
		/// -or-  
		/// <paramref name="startIndex" /> and <paramref name="count" /> do not specify a valid section in <paramref name="array" />.</exception>
		/// <exception cref="T:System.RankException">
		///   <paramref name="array" /> is multidimensional.</exception>
		// Token: 0x06000330 RID: 816 RVA: 0x000037E0 File Offset: 0x000019E0
		[Token(Token = "0x6000330")]
		[Address(RVA = "0x98F440", Offset = "0x98E840", VA = "0x1098F440")]
		public static int IndexOf(Array array, object value, int startIndex, int count)
		{
			return 0;
		}

		/// <summary>Searches for the specified object and returns the index of its first occurrence in a one-dimensional array.</summary>
		/// <param name="array">The one-dimensional, zero-based array to search.</param>
		/// <param name="value">The object to locate in <paramref name="array" />.</param>
		/// <typeparam name="T">The type of the elements of the array.</typeparam>
		/// <returns>The zero-based index of the first occurrence of <paramref name="value" /> in the entire <paramref name="array" />, if found; otherwise, -1.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		// Token: 0x06000331 RID: 817 RVA: 0x000037F8 File Offset: 0x000019F8
		[Token(Token = "0x6000331")]
		[Address(RVA = "0x99FDF0", Offset = "0x99F1F0", VA = "0x1099FDF0")]
		public static int IndexOf<T>(T[] array, T value)
		{
			return 0;
		}

		/// <summary>Searches for the specified object in a range of elements of a one dimensional array, and returns the index of its first occurrence. The range extends from a specified index to the end of the array.</summary>
		/// <param name="array">The one-dimensional, zero-based array to search.</param>
		/// <param name="value">The object to locate in <paramref name="array" />.</param>
		/// <param name="startIndex">The zero-based starting index of the search. 0 (zero) is valid in an empty array.</param>
		/// <typeparam name="T">The type of the elements of the array.</typeparam>
		/// <returns>The zero-based index of the first occurrence of <paramref name="value" /> within the range of elements in <paramref name="array" /> that extends from <paramref name="startIndex" /> to the last element, if found; otherwise, -1.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="startIndex" /> is outside the range of valid indexes for <paramref name="array" />.</exception>
		// Token: 0x06000332 RID: 818 RVA: 0x00003810 File Offset: 0x00001A10
		[Token(Token = "0x6000332")]
		[Address(RVA = "0x9A1B50", Offset = "0x9A0F50", VA = "0x109A1B50")]
		public static int IndexOf<T>(T[] array, T value, int startIndex)
		{
			return 0;
		}

		/// <summary>Searches for the specified object in a range of elements of a one-dimensional array, and returns the index of its first occurrence. The range extends from a specified index for a specified number of elements.</summary>
		/// <param name="array">The one-dimensional, zero-based array to search.</param>
		/// <param name="value">The object to locate in <paramref name="array" />.</param>
		/// <param name="startIndex">The zero-based starting index of the search. 0 (zero) is valid in an empty array.</param>
		/// <param name="count">The number of elements in the section to search.</param>
		/// <typeparam name="T">The type of the elements of the array.</typeparam>
		/// <returns>The zero-based index of the first occurrence of <paramref name="value" /> within the range of elements in <paramref name="array" /> that starts at <paramref name="startIndex" /> and contains the number of elements specified in <paramref name="count" />, if found; otherwise, -1.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="startIndex" /> is outside the range of valid indexes for <paramref name="array" />.  
		/// -or-  
		/// <paramref name="count" /> is less than zero.  
		/// -or-  
		/// <paramref name="startIndex" /> and <paramref name="count" /> do not specify a valid section in <paramref name="array" />.</exception>
		// Token: 0x06000333 RID: 819 RVA: 0x00003828 File Offset: 0x00001A28
		[Token(Token = "0x6000333")]
		[Address(RVA = "0x9A1A60", Offset = "0x9A0E60", VA = "0x109A1A60")]
		public static int IndexOf<T>(T[] array, T value, int startIndex, int count)
		{
			return 0;
		}

		/// <summary>Searches for the specified object and returns the index of the last occurrence within the entire one-dimensional <see cref="T:System.Array" />.</summary>
		/// <param name="array">The one-dimensional <see cref="T:System.Array" /> to search.</param>
		/// <param name="value">The object to locate in <paramref name="array" />.</param>
		/// <returns>The index of the last occurrence of <paramref name="value" /> within the entire <paramref name="array" />, if found; otherwise, the lower bound of the array minus 1.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.RankException">
		///   <paramref name="array" /> is multidimensional.</exception>
		// Token: 0x06000334 RID: 820 RVA: 0x00003840 File Offset: 0x00001A40
		[Token(Token = "0x6000334")]
		[Address(RVA = "0x98F840", Offset = "0x98EC40", VA = "0x1098F840")]
		public static int LastIndexOf(Array array, object value)
		{
			return 0;
		}

		/// <summary>Searches for the specified object and returns the index of the last occurrence within the range of elements in the one-dimensional <see cref="T:System.Array" /> that extends from the first element to the specified index.</summary>
		/// <param name="array">The one-dimensional <see cref="T:System.Array" /> to search.</param>
		/// <param name="value">The object to locate in <paramref name="array" />.</param>
		/// <param name="startIndex">The starting index of the backward search.</param>
		/// <returns>The index of the last occurrence of <paramref name="value" /> within the range of elements in <paramref name="array" /> that extends from the first element to <paramref name="startIndex" />, if found; otherwise, the lower bound of the array minus 1.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="startIndex" /> is outside the range of valid indexes for <paramref name="array" />.</exception>
		/// <exception cref="T:System.RankException">
		///   <paramref name="array" /> is multidimensional.</exception>
		// Token: 0x06000335 RID: 821 RVA: 0x00003858 File Offset: 0x00001A58
		[Token(Token = "0x6000335")]
		[Address(RVA = "0x98FAE0", Offset = "0x98EEE0", VA = "0x1098FAE0")]
		public static int LastIndexOf(Array array, object value, int startIndex)
		{
			return 0;
		}

		/// <summary>Searches for the specified object and returns the index of the last occurrence within the range of elements in the one-dimensional <see cref="T:System.Array" /> that contains the specified number of elements and ends at the specified index.</summary>
		/// <param name="array">The one-dimensional <see cref="T:System.Array" /> to search.</param>
		/// <param name="value">The object to locate in <paramref name="array" />.</param>
		/// <param name="startIndex">The starting index of the backward search.</param>
		/// <param name="count">The number of elements in the section to search.</param>
		/// <returns>The index of the last occurrence of <paramref name="value" /> within the range of elements in <paramref name="array" /> that contains the number of elements specified in <paramref name="count" /> and ends at <paramref name="startIndex" />, if found; otherwise, the lower bound of the array minus 1.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="startIndex" /> is outside the range of valid indexes for <paramref name="array" />.  
		/// -or-  
		/// <paramref name="count" /> is less than zero.  
		/// -or-  
		/// <paramref name="startIndex" /> and <paramref name="count" /> do not specify a valid section in <paramref name="array" />.</exception>
		/// <exception cref="T:System.RankException">
		///   <paramref name="array" /> is multidimensional.</exception>
		// Token: 0x06000336 RID: 822 RVA: 0x00003870 File Offset: 0x00001A70
		[Token(Token = "0x6000336")]
		[Address(RVA = "0x98F8C0", Offset = "0x98ECC0", VA = "0x1098F8C0")]
		public static int LastIndexOf(Array array, object value, int startIndex, int count)
		{
			return 0;
		}

		/// <summary>Searches for the specified object and returns the index of the last occurrence within the entire <see cref="T:System.Array" />.</summary>
		/// <param name="array">The one-dimensional, zero-based <see cref="T:System.Array" /> to search.</param>
		/// <param name="value">The object to locate in <paramref name="array" />.</param>
		/// <typeparam name="T">The type of the elements of the array.</typeparam>
		/// <returns>The zero-based index of the last occurrence of <paramref name="value" /> within the entire <paramref name="array" />, if found; otherwise, -1.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		// Token: 0x06000337 RID: 823 RVA: 0x00003888 File Offset: 0x00001A88
		[Token(Token = "0x6000337")]
		[Address(RVA = "0x59FA00", Offset = "0x59EE00", VA = "0x1059FA00")]
		public static int LastIndexOf<T>(T[] array, T value)
		{
			return 0;
		}

		/// <summary>Searches for the specified object and returns the index of the last occurrence within the range of elements in the <see cref="T:System.Array" /> that extends from the first element to the specified index.</summary>
		/// <param name="array">The one-dimensional, zero-based <see cref="T:System.Array" /> to search.</param>
		/// <param name="value">The object to locate in <paramref name="array" />.</param>
		/// <param name="startIndex">The zero-based starting index of the backward search.</param>
		/// <typeparam name="T">The type of the elements of the array.</typeparam>
		/// <returns>The zero-based index of the last occurrence of <paramref name="value" /> within the range of elements in <paramref name="array" /> that extends from the first element to <paramref name="startIndex" />, if found; otherwise, -1.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="startIndex" /> is outside the range of valid indexes for <paramref name="array" />.</exception>
		// Token: 0x06000338 RID: 824 RVA: 0x000038A0 File Offset: 0x00001AA0
		[Token(Token = "0x6000338")]
		[Address(RVA = "0x59F890", Offset = "0x59EC90", VA = "0x1059F890")]
		public static int LastIndexOf<T>(T[] array, T value, int startIndex)
		{
			return 0;
		}

		/// <summary>Searches for the specified object and returns the index of the last occurrence within the range of elements in the <see cref="T:System.Array" /> that contains the specified number of elements and ends at the specified index.</summary>
		/// <param name="array">The one-dimensional, zero-based <see cref="T:System.Array" /> to search.</param>
		/// <param name="value">The object to locate in <paramref name="array" />.</param>
		/// <param name="startIndex">The zero-based starting index of the backward search.</param>
		/// <param name="count">The number of elements in the section to search.</param>
		/// <typeparam name="T">The type of the elements of the array.</typeparam>
		/// <returns>The zero-based index of the last occurrence of <paramref name="value" /> within the range of elements in <paramref name="array" /> that contains the number of elements specified in <paramref name="count" /> and ends at <paramref name="startIndex" />, if found; otherwise, -1.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="startIndex" /> is outside the range of valid indexes for <paramref name="array" />.  
		/// -or-  
		/// <paramref name="count" /> is less than zero.  
		/// -or-  
		/// <paramref name="startIndex" /> and <paramref name="count" /> do not specify a valid section in <paramref name="array" />.</exception>
		// Token: 0x06000339 RID: 825 RVA: 0x000038B8 File Offset: 0x00001AB8
		[Token(Token = "0x6000339")]
		[Address(RVA = "0x59F910", Offset = "0x59ED10", VA = "0x1059F910")]
		public static int LastIndexOf<T>(T[] array, T value, int startIndex, int count)
		{
			return 0;
		}

		/// <summary>Reverses the sequence of the elements in the entire one-dimensional <see cref="T:System.Array" />.</summary>
		/// <param name="array">The one-dimensional <see cref="T:System.Array" /> to reverse.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.RankException">
		///   <paramref name="array" /> is multidimensional.</exception>
		// Token: 0x0600033A RID: 826 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600033A")]
		[Address(RVA = "0x98FDA0", Offset = "0x98F1A0", VA = "0x1098FDA0")]
		public static void Reverse(Array array)
		{
		}

		/// <summary>Reverses the sequence of the elements in a range of elements in the one-dimensional <see cref="T:System.Array" />.</summary>
		/// <param name="array">The one-dimensional <see cref="T:System.Array" /> to reverse.</param>
		/// <param name="index">The starting index of the section to reverse.</param>
		/// <param name="length">The number of elements in the section to reverse.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.RankException">
		///   <paramref name="array" /> is multidimensional.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than the lower bound of <paramref name="array" />.  
		/// -or-  
		/// <paramref name="length" /> is less than zero.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="index" /> and <paramref name="length" /> do not specify a valid range in <paramref name="array" />.</exception>
		// Token: 0x0600033B RID: 827 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600033B")]
		[Address(RVA = "0x98FB50", Offset = "0x98EF50", VA = "0x1098FB50")]
		public static void Reverse(Array array, int index, int length)
		{
		}

		// Token: 0x0600033C RID: 828 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600033C")]
		[Address(RVA = "0x5C5DD0", Offset = "0x5C51D0", VA = "0x105C5DD0")]
		public static void Reverse<T>(T[] array)
		{
		}

		// Token: 0x0600033D RID: 829 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600033D")]
		[Address(RVA = "0x5C8890", Offset = "0x5C7C90", VA = "0x105C8890")]
		public static void Reverse<T>(T[] array, int index, int length)
		{
		}

		/// <summary>Sets a value to the element at the specified position in the one-dimensional <see cref="T:System.Array" />. The index is specified as a 64-bit integer.</summary>
		/// <param name="value">The new value for the specified element.</param>
		/// <param name="index">A 64-bit integer that represents the position of the <see cref="T:System.Array" /> element to set.</param>
		/// <exception cref="T:System.ArgumentException">The current <see cref="T:System.Array" /> does not have exactly one dimension.</exception>
		/// <exception cref="T:System.InvalidCastException">
		///   <paramref name="value" /> cannot be cast to the element type of the current <see cref="T:System.Array" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is outside the range of valid indexes for the current <see cref="T:System.Array" />.</exception>
		// Token: 0x0600033E RID: 830 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600033E")]
		[Address(RVA = "0x990350", Offset = "0x98F750", VA = "0x10990350")]
		public void SetValue(object value, long index)
		{
		}

		/// <summary>Sets a value to the element at the specified position in the two-dimensional <see cref="T:System.Array" />. The indexes are specified as 64-bit integers.</summary>
		/// <param name="value">The new value for the specified element.</param>
		/// <param name="index1">A 64-bit integer that represents the first-dimension index of the <see cref="T:System.Array" /> element to set.</param>
		/// <param name="index2">A 64-bit integer that represents the second-dimension index of the <see cref="T:System.Array" /> element to set.</param>
		/// <exception cref="T:System.ArgumentException">The current <see cref="T:System.Array" /> does not have exactly two dimensions.</exception>
		/// <exception cref="T:System.InvalidCastException">
		///   <paramref name="value" /> cannot be cast to the element type of the current <see cref="T:System.Array" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">Either <paramref name="index1" /> or <paramref name="index2" /> is outside the range of valid indexes for the corresponding dimension of the current <see cref="T:System.Array" />.</exception>
		// Token: 0x0600033F RID: 831 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600033F")]
		[Address(RVA = "0x9903E0", Offset = "0x98F7E0", VA = "0x109903E0")]
		public void SetValue(object value, long index1, long index2)
		{
		}

		/// <summary>Sets a value to the element at the specified position in the three-dimensional <see cref="T:System.Array" />. The indexes are specified as 64-bit integers.</summary>
		/// <param name="value">The new value for the specified element.</param>
		/// <param name="index1">A 64-bit integer that represents the first-dimension index of the <see cref="T:System.Array" /> element to set.</param>
		/// <param name="index2">A 64-bit integer that represents the second-dimension index of the <see cref="T:System.Array" /> element to set.</param>
		/// <param name="index3">A 64-bit integer that represents the third-dimension index of the <see cref="T:System.Array" /> element to set.</param>
		/// <exception cref="T:System.ArgumentException">The current <see cref="T:System.Array" /> does not have exactly three dimensions.</exception>
		/// <exception cref="T:System.InvalidCastException">
		///   <paramref name="value" /> cannot be cast to the element type of the current <see cref="T:System.Array" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index1" /> or <paramref name="index2" /> or <paramref name="index3" /> is outside the range of valid indexes for the corresponding dimension of the current <see cref="T:System.Array" />.</exception>
		// Token: 0x06000340 RID: 832 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000340")]
		[Address(RVA = "0x9901C0", Offset = "0x98F5C0", VA = "0x109901C0")]
		public void SetValue(object value, long index1, long index2, long index3)
		{
		}

		/// <summary>Sets a value to the element at the specified position in the multidimensional <see cref="T:System.Array" />. The indexes are specified as an array of 64-bit integers.</summary>
		/// <param name="value">The new value for the specified element.</param>
		/// <param name="indices">A one-dimensional array of 64-bit integers that represent the indexes specifying the position of the element to set.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="indices" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The number of dimensions in the current <see cref="T:System.Array" /> is not equal to the number of elements in <paramref name="indices" />.</exception>
		/// <exception cref="T:System.InvalidCastException">
		///   <paramref name="value" /> cannot be cast to the element type of the current <see cref="T:System.Array" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">Any element in <paramref name="indices" /> is outside the range of valid indexes for the corresponding dimension of the current <see cref="T:System.Array" />.</exception>
		// Token: 0x06000341 RID: 833 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000341")]
		[Address(RVA = "0x98FE60", Offset = "0x98F260", VA = "0x1098FE60")]
		public void SetValue(object value, params long[] indices)
		{
		}

		/// <summary>Sorts the elements in an entire one-dimensional <see cref="T:System.Array" /> using the <see cref="T:System.IComparable" /> implementation of each element of the <see cref="T:System.Array" />.</summary>
		/// <param name="array">The one-dimensional <see cref="T:System.Array" /> to sort.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.RankException">
		///   <paramref name="array" /> is multidimensional.</exception>
		/// <exception cref="T:System.InvalidOperationException">One or more elements in <paramref name="array" /> do not implement the <see cref="T:System.IComparable" /> interface.</exception>
		// Token: 0x06000342 RID: 834 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000342")]
		[Address(RVA = "0x990780", Offset = "0x98FB80", VA = "0x10990780")]
		public static void Sort(Array array)
		{
		}

		/// <summary>Sorts the elements in a range of elements in a one-dimensional <see cref="T:System.Array" /> using the <see cref="T:System.IComparable" /> implementation of each element of the <see cref="T:System.Array" />.</summary>
		/// <param name="array">The one-dimensional <see cref="T:System.Array" /> to sort.</param>
		/// <param name="index">The starting index of the range to sort.</param>
		/// <param name="length">The number of elements in the range to sort.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.RankException">
		///   <paramref name="array" /> is multidimensional.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than the lower bound of <paramref name="array" />.  
		/// -or-  
		/// <paramref name="length" /> is less than zero.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="index" /> and <paramref name="length" /> do not specify a valid range in <paramref name="array" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">One or more elements in <paramref name="array" /> do not implement the <see cref="T:System.IComparable" /> interface.</exception>
		// Token: 0x06000343 RID: 835 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000343")]
		[Address(RVA = "0x9906E0", Offset = "0x98FAE0", VA = "0x109906E0")]
		public static void Sort(Array array, int index, int length)
		{
		}

		/// <summary>Sorts the elements in a one-dimensional <see cref="T:System.Array" /> using the specified <see cref="T:System.Collections.IComparer" />.</summary>
		/// <param name="array">The one-dimensional array to sort.</param>
		/// <param name="comparer">The implementation to use when comparing elements.  
		///  -or-  
		///  <see langword="null" /> to use the <see cref="T:System.IComparable" /> implementation of each element.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.RankException">
		///   <paramref name="array" /> is multidimensional.</exception>
		/// <exception cref="T:System.InvalidOperationException">
		///   <paramref name="comparer" /> is <see langword="null" />, and one or more elements in <paramref name="array" /> do not implement the <see cref="T:System.IComparable" /> interface.</exception>
		/// <exception cref="T:System.ArgumentException">The implementation of <paramref name="comparer" /> caused an error during the sort. For example, <paramref name="comparer" /> might not return 0 when comparing an item with itself.</exception>
		// Token: 0x06000344 RID: 836 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000344")]
		[Address(RVA = "0x990B70", Offset = "0x98FF70", VA = "0x10990B70")]
		public static void Sort(Array array, IComparer comparer)
		{
		}

		/// <summary>Sorts the elements in a range of elements in a one-dimensional <see cref="T:System.Array" /> using the specified <see cref="T:System.Collections.IComparer" />.</summary>
		/// <param name="array">The one-dimensional <see cref="T:System.Array" /> to sort.</param>
		/// <param name="index">The starting index of the range to sort.</param>
		/// <param name="length">The number of elements in the range to sort.</param>
		/// <param name="comparer">The <see cref="T:System.Collections.IComparer" /> implementation to use when comparing elements.  
		///  -or-  
		///  <see langword="null" /> to use the <see cref="T:System.IComparable" /> implementation of each element.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.RankException">
		///   <paramref name="array" /> is multidimensional.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than the lower bound of <paramref name="array" />.  
		/// -or-  
		/// <paramref name="length" /> is less than zero.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="index" /> and <paramref name="length" /> do not specify a valid range in <paramref name="array" />.  
		/// -or-  
		/// The implementation of <paramref name="comparer" /> caused an error during the sort. For example, <paramref name="comparer" /> might not return 0 when comparing an item with itself.</exception>
		/// <exception cref="T:System.InvalidOperationException">
		///   <paramref name="comparer" /> is <see langword="null" />, and one or more elements in <paramref name="array" /> do not implement the <see cref="T:System.IComparable" /> interface.</exception>
		// Token: 0x06000345 RID: 837 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000345")]
		[Address(RVA = "0x990BF0", Offset = "0x98FFF0", VA = "0x10990BF0")]
		public static void Sort(Array array, int index, int length, IComparer comparer)
		{
		}

		/// <summary>Sorts a pair of one-dimensional <see cref="T:System.Array" /> objects (one contains the keys and the other contains the corresponding items) based on the keys in the first <see cref="T:System.Array" /> using the <see cref="T:System.IComparable" /> implementation of each key.</summary>
		/// <param name="keys">The one-dimensional <see cref="T:System.Array" /> that contains the keys to sort.</param>
		/// <param name="items">The one-dimensional <see cref="T:System.Array" /> that contains the items that correspond to each of the keys in the <paramref name="keys" /><see cref="T:System.Array" />.  
		///  -or-  
		///  <see langword="null" /> to sort only the <paramref name="keys" /><see cref="T:System.Array" />.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="keys" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.RankException">The <paramref name="keys" /><see cref="T:System.Array" /> is multidimensional.  
		///  -or-  
		///  The <paramref name="items" /><see cref="T:System.Array" /> is multidimensional.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="items" /> is not <see langword="null" />, and the length of <paramref name="keys" /> is greater than the length of <paramref name="items" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">One or more elements in the <paramref name="keys" /><see cref="T:System.Array" /> do not implement the <see cref="T:System.IComparable" /> interface.</exception>
		// Token: 0x06000346 RID: 838 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000346")]
		[Address(RVA = "0x990AD0", Offset = "0x98FED0", VA = "0x10990AD0")]
		public static void Sort(Array keys, Array items)
		{
		}

		/// <summary>Sorts a pair of one-dimensional <see cref="T:System.Array" /> objects (one contains the keys and the other contains the corresponding items) based on the keys in the first <see cref="T:System.Array" /> using the specified <see cref="T:System.Collections.IComparer" />.</summary>
		/// <param name="keys">The one-dimensional <see cref="T:System.Array" /> that contains the keys to sort.</param>
		/// <param name="items">The one-dimensional <see cref="T:System.Array" /> that contains the items that correspond to each of the keys in the <paramref name="keys" /><see cref="T:System.Array" />.  
		///  -or-  
		///  <see langword="null" /> to sort only the <paramref name="keys" /><see cref="T:System.Array" />.</param>
		/// <param name="comparer">The <see cref="T:System.Collections.IComparer" /> implementation to use when comparing elements.  
		///  -or-  
		///  <see langword="null" /> to use the <see cref="T:System.IComparable" /> implementation of each element.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="keys" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.RankException">The <paramref name="keys" /><see cref="T:System.Array" /> is multidimensional.  
		///  -or-  
		///  The <paramref name="items" /><see cref="T:System.Array" /> is multidimensional.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="items" /> is not <see langword="null" />, and the length of <paramref name="keys" /> is greater than the length of <paramref name="items" />.  
		/// -or-  
		/// The implementation of <paramref name="comparer" /> caused an error during the sort. For example, <paramref name="comparer" /> might not return 0 when comparing an item with itself.</exception>
		/// <exception cref="T:System.InvalidOperationException">
		///   <paramref name="comparer" /> is <see langword="null" />, and one or more elements in the <paramref name="keys" /><see cref="T:System.Array" /> do not implement the <see cref="T:System.IComparable" /> interface.</exception>
		// Token: 0x06000347 RID: 839 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000347")]
		[Address(RVA = "0x990700", Offset = "0x98FB00", VA = "0x10990700")]
		public static void Sort(Array keys, Array items, IComparer comparer)
		{
		}

		/// <summary>Sorts a range of elements in a pair of one-dimensional <see cref="T:System.Array" /> objects (one contains the keys and the other contains the corresponding items) based on the keys in the first <see cref="T:System.Array" /> using the <see cref="T:System.IComparable" /> implementation of each key.</summary>
		/// <param name="keys">The one-dimensional <see cref="T:System.Array" /> that contains the keys to sort.</param>
		/// <param name="items">The one-dimensional <see cref="T:System.Array" /> that contains the items that correspond to each of the keys in the <paramref name="keys" /><see cref="T:System.Array" />.  
		///  -or-  
		///  <see langword="null" /> to sort only the <paramref name="keys" /><see cref="T:System.Array" />.</param>
		/// <param name="index">The starting index of the range to sort.</param>
		/// <param name="length">The number of elements in the range to sort.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="keys" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.RankException">The <paramref name="keys" /><see cref="T:System.Array" /> is multidimensional.  
		///  -or-  
		///  The <paramref name="items" /><see cref="T:System.Array" /> is multidimensional.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than the lower bound of <paramref name="keys" />.  
		/// -or-  
		/// <paramref name="length" /> is less than zero.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="items" /> is not <see langword="null" />, and the length of <paramref name="keys" /> is greater than the length of <paramref name="items" />.  
		/// -or-  
		/// <paramref name="index" /> and <paramref name="length" /> do not specify a valid range in the <paramref name="keys" /><see cref="T:System.Array" />.  
		/// -or-  
		/// <paramref name="items" /> is not <see langword="null" />, and <paramref name="index" /> and <paramref name="length" /> do not specify a valid range in the <paramref name="items" /><see cref="T:System.Array" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">One or more elements in the <paramref name="keys" /><see cref="T:System.Array" /> do not implement the <see cref="T:System.IComparable" /> interface.</exception>
		// Token: 0x06000348 RID: 840 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000348")]
		[Address(RVA = "0x990B50", Offset = "0x98FF50", VA = "0x10990B50")]
		public static void Sort(Array keys, Array items, int index, int length)
		{
		}

		/// <summary>Sorts a range of elements in a pair of one-dimensional <see cref="T:System.Array" /> objects (one contains the keys and the other contains the corresponding items) based on the keys in the first <see cref="T:System.Array" /> using the specified <see cref="T:System.Collections.IComparer" />.</summary>
		/// <param name="keys">The one-dimensional <see cref="T:System.Array" /> that contains the keys to sort.</param>
		/// <param name="items">The one-dimensional <see cref="T:System.Array" /> that contains the items that correspond to each of the keys in the <paramref name="keys" /><see cref="T:System.Array" />.  
		///  -or-  
		///  <see langword="null" /> to sort only the <paramref name="keys" /><see cref="T:System.Array" />.</param>
		/// <param name="index">The starting index of the range to sort.</param>
		/// <param name="length">The number of elements in the range to sort.</param>
		/// <param name="comparer">The <see cref="T:System.Collections.IComparer" /> implementation to use when comparing elements.  
		///  -or-  
		///  <see langword="null" /> to use the <see cref="T:System.IComparable" /> implementation of each element.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="keys" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.RankException">The <paramref name="keys" /><see cref="T:System.Array" /> is multidimensional.  
		///  -or-  
		///  The <paramref name="items" /><see cref="T:System.Array" /> is multidimensional.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than the lower bound of <paramref name="keys" />.  
		/// -or-  
		/// <paramref name="length" /> is less than zero.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="items" /> is not <see langword="null" />, and the lower bound of <paramref name="keys" /> does not match the lower bound of <paramref name="items" />.  
		/// -or-  
		/// <paramref name="items" /> is not <see langword="null" />, and the length of <paramref name="keys" /> is greater than the length of <paramref name="items" />.  
		/// -or-  
		/// <paramref name="index" /> and <paramref name="length" /> do not specify a valid range in the <paramref name="keys" /><see cref="T:System.Array" />.  
		/// -or-  
		/// <paramref name="items" /> is not <see langword="null" />, and <paramref name="index" /> and <paramref name="length" /> do not specify a valid range in the <paramref name="items" /><see cref="T:System.Array" />.  
		/// -or-  
		/// The implementation of <paramref name="comparer" /> caused an error during the sort. For example, <paramref name="comparer" /> might not return 0 when comparing an item with itself.</exception>
		/// <exception cref="T:System.InvalidOperationException">
		///   <paramref name="comparer" /> is <see langword="null" />, and one or more elements in the <paramref name="keys" /><see cref="T:System.Array" /> do not implement the <see cref="T:System.IComparable" /> interface.</exception>
		// Token: 0x06000349 RID: 841 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000349")]
		[Address(RVA = "0x990800", Offset = "0x98FC00", VA = "0x10990800")]
		public static void Sort(Array keys, Array items, int index, int length, IComparer comparer)
		{
		}

		/// <summary>Sorts the elements in an entire <see cref="T:System.Array" /> using the <see cref="T:System.IComparable`1" /> generic interface implementation of each element of the <see cref="T:System.Array" />.</summary>
		/// <param name="array">The one-dimensional, zero-based <see cref="T:System.Array" /> to sort.</param>
		/// <typeparam name="T">The type of the elements of the array.</typeparam>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">One or more elements in <paramref name="array" /> do not implement the <see cref="T:System.IComparable`1" /> generic interface.</exception>
		// Token: 0x0600034A RID: 842 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600034A")]
		[Address(RVA = "0x5CCB40", Offset = "0x5CBF40", VA = "0x105CCB40")]
		public static void Sort<T>(T[] array)
		{
		}

		/// <summary>Sorts the elements in a range of elements in an <see cref="T:System.Array" /> using the <see cref="T:System.IComparable`1" /> generic interface implementation of each element of the <see cref="T:System.Array" />.</summary>
		/// <param name="array">The one-dimensional, zero-based <see cref="T:System.Array" /> to sort</param>
		/// <param name="index">The starting index of the range to sort.</param>
		/// <param name="length">The number of elements in the range to sort.</param>
		/// <typeparam name="T">The type of the elements of the array.</typeparam>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than the lower bound of <paramref name="array" />.  
		/// -or-  
		/// <paramref name="length" /> is less than zero.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="index" /> and <paramref name="length" /> do not specify a valid range in <paramref name="array" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">One or more elements in <paramref name="array" /> do not implement the <see cref="T:System.IComparable`1" /> generic interface.</exception>
		// Token: 0x0600034B RID: 843 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600034B")]
		[Address(RVA = "0x5CC920", Offset = "0x5CBD20", VA = "0x105CC920")]
		public static void Sort<T>(T[] array, int index, int length)
		{
		}

		/// <summary>Sorts the elements in an <see cref="T:System.Array" /> using the specified <see cref="T:System.Collections.Generic.IComparer`1" /> generic interface.</summary>
		/// <param name="array">The one-dimensional, zero-base <see cref="T:System.Array" /> to sort</param>
		/// <param name="comparer">The <see cref="T:System.Collections.Generic.IComparer`1" /> generic interface implementation to use when comparing elements, or <see langword="null" /> to use the <see cref="T:System.IComparable`1" /> generic interface implementation of each element.</param>
		/// <typeparam name="T">The type of the elements of the array.</typeparam>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">
		///   <paramref name="comparer" /> is <see langword="null" />, and one or more elements in <paramref name="array" /> do not implement the <see cref="T:System.IComparable`1" /> generic interface.</exception>
		/// <exception cref="T:System.ArgumentException">The implementation of <paramref name="comparer" /> caused an error during the sort. For example, <paramref name="comparer" /> might not return 0 when comparing an item with itself.</exception>
		// Token: 0x0600034C RID: 844 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600034C")]
		[Address(RVA = "0x5CB490", Offset = "0x5CA890", VA = "0x105CB490")]
		public static void Sort<T>(T[] array, IComparer<T> comparer)
		{
		}

		/// <summary>Sorts the elements in a range of elements in an <see cref="T:System.Array" /> using the specified <see cref="T:System.Collections.Generic.IComparer`1" /> generic interface.</summary>
		/// <param name="array">The one-dimensional, zero-based <see cref="T:System.Array" /> to sort.</param>
		/// <param name="index">The starting index of the range to sort.</param>
		/// <param name="length">The number of elements in the range to sort.</param>
		/// <param name="comparer">The <see cref="T:System.Collections.Generic.IComparer`1" /> generic interface implementation to use when comparing elements, or <see langword="null" /> to use the <see cref="T:System.IComparable`1" /> generic interface implementation of each element.</param>
		/// <typeparam name="T">The type of the elements of the array.</typeparam>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than the lower bound of <paramref name="array" />.  
		/// -or-  
		/// <paramref name="length" /> is less than zero.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="index" /> and <paramref name="length" /> do not specify a valid range in <paramref name="array" />.  
		/// -or-  
		/// The implementation of <paramref name="comparer" /> caused an error during the sort. For example, <paramref name="comparer" /> might not return 0 when comparing an item with itself.</exception>
		/// <exception cref="T:System.InvalidOperationException">
		///   <paramref name="comparer" /> is <see langword="null" />, and one or more elements in <paramref name="array" /> do not implement the <see cref="T:System.IComparable`1" /> generic interface.</exception>
		// Token: 0x0600034D RID: 845 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600034D")]
		[Address(RVA = "0x5CC590", Offset = "0x5CB990", VA = "0x105CC590")]
		public static void Sort<T>(T[] array, int index, int length, IComparer<T> comparer)
		{
		}

		/// <summary>Sorts the elements in an <see cref="T:System.Array" /> using the specified <see cref="T:System.Comparison`1" />.</summary>
		/// <param name="array">The one-dimensional, zero-based <see cref="T:System.Array" /> to sort</param>
		/// <param name="comparison">The <see cref="T:System.Comparison`1" /> to use when comparing elements.</param>
		/// <typeparam name="T">The type of the elements of the array.</typeparam>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="comparison" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The implementation of <paramref name="comparison" /> caused an error during the sort. For example, <paramref name="comparison" /> might not return 0 when comparing an item with itself.</exception>
		// Token: 0x0600034E RID: 846 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600034E")]
		[Address(RVA = "0x5CB900", Offset = "0x5CAD00", VA = "0x105CB900")]
		public static void Sort<T>(T[] array, Comparison<T> comparison)
		{
		}

		/// <summary>Sorts a pair of <see cref="T:System.Array" /> objects (one contains the keys and the other contains the corresponding items) based on the keys in the first <see cref="T:System.Array" /> using the <see cref="T:System.IComparable`1" /> generic interface implementation of each key.</summary>
		/// <param name="keys">The one-dimensional, zero-based <see cref="T:System.Array" /> that contains the keys to sort.</param>
		/// <param name="items">The one-dimensional, zero-based <see cref="T:System.Array" /> that contains the items that correspond to the keys in <paramref name="keys" />, or <see langword="null" /> to sort only <paramref name="keys" />.</param>
		/// <typeparam name="TKey">The type of the elements of the key array.</typeparam>
		/// <typeparam name="TValue">The type of the elements of the items array.</typeparam>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="keys" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="items" /> is not <see langword="null" />, and the lower bound of <paramref name="keys" /> does not match the lower bound of <paramref name="items" />.  
		/// -or-  
		/// <paramref name="items" /> is not <see langword="null" />, and the length of <paramref name="keys" /> is greater than the length of <paramref name="items" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">One or more elements in the <paramref name="keys" /><see cref="T:System.Array" /> do not implement the <see cref="T:System.IComparable`1" /> generic interface.</exception>
		// Token: 0x0600034F RID: 847 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600034F")]
		[Address(RVA = "0x5CC690", Offset = "0x5CBA90", VA = "0x105CC690")]
		public static void Sort<TKey, TValue>(TKey[] keys, TValue[] items)
		{
		}

		/// <summary>Sorts a range of elements in a pair of <see cref="T:System.Array" /> objects (one contains the keys and the other contains the corresponding items) based on the keys in the first <see cref="T:System.Array" /> using the <see cref="T:System.IComparable`1" /> generic interface implementation of each key.</summary>
		/// <param name="keys">The one-dimensional, zero-based <see cref="T:System.Array" /> that contains the keys to sort.</param>
		/// <param name="items">The one-dimensional, zero-based <see cref="T:System.Array" /> that contains the items that correspond to the keys in <paramref name="keys" />, or <see langword="null" /> to sort only <paramref name="keys" />.</param>
		/// <param name="index">The starting index of the range to sort.</param>
		/// <param name="length">The number of elements in the range to sort.</param>
		/// <typeparam name="TKey">The type of the elements of the key array.</typeparam>
		/// <typeparam name="TValue">The type of the elements of the items array.</typeparam>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="keys" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than the lower bound of <paramref name="keys" />.  
		/// -or-  
		/// <paramref name="length" /> is less than zero.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="items" /> is not <see langword="null" />, and the lower bound of <paramref name="keys" /> does not match the lower bound of <paramref name="items" />.  
		/// -or-  
		/// <paramref name="items" /> is not <see langword="null" />, and the length of <paramref name="keys" /> is greater than the length of <paramref name="items" />.  
		/// -or-  
		/// <paramref name="index" /> and <paramref name="length" /> do not specify a valid range in the <paramref name="keys" /><see cref="T:System.Array" />.  
		/// -or-  
		/// <paramref name="items" /> is not <see langword="null" />, and <paramref name="index" /> and <paramref name="length" /> do not specify a valid range in the <paramref name="items" /><see cref="T:System.Array" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">One or more elements in the <paramref name="keys" /><see cref="T:System.Array" /> do not implement the <see cref="T:System.IComparable`1" /> generic interface.</exception>
		// Token: 0x06000350 RID: 848 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000350")]
		[Address(RVA = "0x5CC710", Offset = "0x5CBB10", VA = "0x105CC710")]
		public static void Sort<TKey, TValue>(TKey[] keys, TValue[] items, int index, int length)
		{
		}

		/// <summary>Sorts a pair of <see cref="T:System.Array" /> objects (one contains the keys and the other contains the corresponding items) based on the keys in the first <see cref="T:System.Array" /> using the specified <see cref="T:System.Collections.Generic.IComparer`1" /> generic interface.</summary>
		/// <param name="keys">The one-dimensional, zero-based <see cref="T:System.Array" /> that contains the keys to sort.</param>
		/// <param name="items">The one-dimensional, zero-based <see cref="T:System.Array" /> that contains the items that correspond to the keys in <paramref name="keys" />, or <see langword="null" /> to sort only <paramref name="keys" />.</param>
		/// <param name="comparer">The <see cref="T:System.Collections.Generic.IComparer`1" /> generic interface implementation to use when comparing elements, or <see langword="null" /> to use the <see cref="T:System.IComparable`1" /> generic interface implementation of each element.</param>
		/// <typeparam name="TKey">The type of the elements of the key array.</typeparam>
		/// <typeparam name="TValue">The type of the elements of the items array.</typeparam>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="keys" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="items" /> is not <see langword="null" />, and the lower bound of <paramref name="keys" /> does not match the lower bound of <paramref name="items" />.  
		/// -or-  
		/// <paramref name="items" /> is not <see langword="null" />, and the length of <paramref name="keys" /> is greater than the length of <paramref name="items" />.  
		/// -or-  
		/// The implementation of <paramref name="comparer" /> caused an error during the sort. For example, <paramref name="comparer" /> might not return 0 when comparing an item with itself.</exception>
		/// <exception cref="T:System.InvalidOperationException">
		///   <paramref name="comparer" /> is <see langword="null" />, and one or more elements in the <paramref name="keys" /><see cref="T:System.Array" /> do not implement the <see cref="T:System.IComparable`1" /> generic interface.</exception>
		// Token: 0x06000351 RID: 849 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000351")]
		[Address(RVA = "0x5CC8A0", Offset = "0x5CBCA0", VA = "0x105CC8A0")]
		public static void Sort<TKey, TValue>(TKey[] keys, TValue[] items, IComparer<TKey> comparer)
		{
		}

		/// <summary>Sorts a range of elements in a pair of <see cref="T:System.Array" /> objects (one contains the keys and the other contains the corresponding items) based on the keys in the first <see cref="T:System.Array" /> using the specified <see cref="T:System.Collections.Generic.IComparer`1" /> generic interface.</summary>
		/// <param name="keys">The one-dimensional, zero-based <see cref="T:System.Array" /> that contains the keys to sort.</param>
		/// <param name="items">The one-dimensional, zero-based <see cref="T:System.Array" /> that contains the items that correspond to the keys in <paramref name="keys" />, or <see langword="null" /> to sort only <paramref name="keys" />.</param>
		/// <param name="index">The starting index of the range to sort.</param>
		/// <param name="length">The number of elements in the range to sort.</param>
		/// <param name="comparer">The <see cref="T:System.Collections.Generic.IComparer`1" /> generic interface implementation to use when comparing elements, or <see langword="null" /> to use the <see cref="T:System.IComparable`1" /> generic interface implementation of each element.</param>
		/// <typeparam name="TKey">The type of the elements of the key array.</typeparam>
		/// <typeparam name="TValue">The type of the elements of the items array.</typeparam>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="keys" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than the lower bound of <paramref name="keys" />.  
		/// -or-  
		/// <paramref name="length" /> is less than zero.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="items" /> is not <see langword="null" />, and the lower bound of <paramref name="keys" /> does not match the lower bound of <paramref name="items" />.  
		/// -or-  
		/// <paramref name="items" /> is not <see langword="null" />, and the length of <paramref name="keys" /> is greater than the length of <paramref name="items" />.  
		/// -or-  
		/// <paramref name="index" /> and <paramref name="length" /> do not specify a valid range in the <paramref name="keys" /><see cref="T:System.Array" />.  
		/// -or-  
		/// <paramref name="items" /> is not <see langword="null" />, and <paramref name="index" /> and <paramref name="length" /> do not specify a valid range in the <paramref name="items" /><see cref="T:System.Array" />.  
		/// -or-  
		/// The implementation of <paramref name="comparer" /> caused an error during the sort. For example, <paramref name="comparer" /> might not return 0 when comparing an item with itself.</exception>
		/// <exception cref="T:System.InvalidOperationException">
		///   <paramref name="comparer" /> is <see langword="null" />, and one or more elements in the <paramref name="keys" /><see cref="T:System.Array" /> do not implement the <see cref="T:System.IComparable`1" /> generic interface.</exception>
		// Token: 0x06000352 RID: 850 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000352")]
		[Address(RVA = "0x5CC740", Offset = "0x5CBB40", VA = "0x105CC740")]
		public static void Sort<TKey, TValue>(TKey[] keys, TValue[] items, int index, int length, IComparer<TKey> comparer)
		{
		}

		/// <summary>Determines whether the specified array contains elements that match the conditions defined by the specified predicate.</summary>
		/// <param name="array">The one-dimensional, zero-based <see cref="T:System.Array" /> to search.</param>
		/// <param name="match">The <see cref="T:System.Predicate`1" /> that defines the conditions of the elements to search for.</param>
		/// <typeparam name="T">The type of the elements of the array.</typeparam>
		/// <returns>
		///   <see langword="true" /> if <paramref name="array" /> contains one or more elements that match the conditions defined by the specified predicate; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="match" /> is <see langword="null" />.</exception>
		// Token: 0x06000353 RID: 851 RVA: 0x000038D0 File Offset: 0x00001AD0
		[Token(Token = "0x6000353")]
		[Address(RVA = "0xB7A070", Offset = "0xB79470", VA = "0x10B7A070")]
		public static bool Exists<T>(T[] array, Predicate<T> match)
		{
			return default(bool);
		}

		// Token: 0x06000354 RID: 852 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000354")]
		[Address(RVA = "0x2DFE00", Offset = "0x2DF200", VA = "0x102DFE00")]
		public static void Fill<T>(T[] array, T value)
		{
		}

		// Token: 0x06000355 RID: 853 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000355")]
		[Address(RVA = "0x2DFE90", Offset = "0x2DF290", VA = "0x102DFE90")]
		public static void Fill<T>(T[] array, T value, int startIndex, int count)
		{
		}

		/// <summary>Searches for an element that matches the conditions defined by the specified predicate, and returns the first occurrence within the entire <see cref="T:System.Array" />.</summary>
		/// <param name="array">The one-dimensional, zero-based array to search.</param>
		/// <param name="match">The predicate that defines the conditions of the element to search for.</param>
		/// <typeparam name="T">The type of the elements of the array.</typeparam>
		/// <returns>The first element that matches the conditions defined by the specified predicate, if found; otherwise, the default value for type <paramref name="T" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="match" /> is <see langword="null" />.</exception>
		// Token: 0x06000356 RID: 854 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000356")]
		[Address(RVA = "0x267CC0", Offset = "0x2670C0", VA = "0x10267CC0")]
		public static T Find<T>(T[] array, Predicate<T> match)
		{
			return null;
		}

		/// <summary>Retrieves all the elements that match the conditions defined by the specified predicate.</summary>
		/// <param name="array">The one-dimensional, zero-based <see cref="T:System.Array" /> to search.</param>
		/// <param name="match">The <see cref="T:System.Predicate`1" /> that defines the conditions of the elements to search for.</param>
		/// <typeparam name="T">The type of the elements of the array.</typeparam>
		/// <returns>An <see cref="T:System.Array" /> containing all the elements that match the conditions defined by the specified predicate, if found; otherwise, an empty <see cref="T:System.Array" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="match" /> is <see langword="null" />.</exception>
		// Token: 0x06000357 RID: 855 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000357")]
		[Address(RVA = "0xBDD9E0", Offset = "0xBDCDE0", VA = "0x10BDD9E0")]
		public static T[] FindAll<T>(T[] array, Predicate<T> match)
		{
			return null;
		}

		/// <summary>Searches for an element that matches the conditions defined by the specified predicate, and returns the zero-based index of the first occurrence within the entire <see cref="T:System.Array" />.</summary>
		/// <param name="array">The one-dimensional, zero-based <see cref="T:System.Array" /> to search.</param>
		/// <param name="match">The <see cref="T:System.Predicate`1" /> that defines the conditions of the element to search for.</param>
		/// <typeparam name="T">The type of the elements of the array.</typeparam>
		/// <returns>The zero-based index of the first occurrence of an element that matches the conditions defined by <paramref name="match" />, if found; otherwise, -1.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="match" /> is <see langword="null" />.</exception>
		// Token: 0x06000358 RID: 856 RVA: 0x000038E8 File Offset: 0x00001AE8
		[Token(Token = "0x6000358")]
		[Address(RVA = "0x99F3D0", Offset = "0x99E7D0", VA = "0x1099F3D0")]
		public static int FindIndex<T>(T[] array, Predicate<T> match)
		{
			return 0;
		}

		/// <summary>Searches for an element that matches the conditions defined by the specified predicate, and returns the zero-based index of the first occurrence within the range of elements in the <see cref="T:System.Array" /> that extends from the specified index to the last element.</summary>
		/// <param name="array">The one-dimensional, zero-based <see cref="T:System.Array" /> to search.</param>
		/// <param name="startIndex">The zero-based starting index of the search.</param>
		/// <param name="match">The <see cref="T:System.Predicate`1" /> that defines the conditions of the element to search for.</param>
		/// <typeparam name="T">The type of the elements of the array.</typeparam>
		/// <returns>The zero-based index of the first occurrence of an element that matches the conditions defined by <paramref name="match" />, if found; otherwise, -1.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="match" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="startIndex" /> is outside the range of valid indexes for <paramref name="array" />.</exception>
		// Token: 0x06000359 RID: 857 RVA: 0x00003900 File Offset: 0x00001B00
		[Token(Token = "0x6000359")]
		[Address(RVA = "0x99F350", Offset = "0x99E750", VA = "0x1099F350")]
		public static int FindIndex<T>(T[] array, int startIndex, Predicate<T> match)
		{
			return 0;
		}

		/// <summary>Searches for an element that matches the conditions defined by the specified predicate, and returns the zero-based index of the first occurrence within the range of elements in the <see cref="T:System.Array" /> that starts at the specified index and contains the specified number of elements.</summary>
		/// <param name="array">The one-dimensional, zero-based <see cref="T:System.Array" /> to search.</param>
		/// <param name="startIndex">The zero-based starting index of the search.</param>
		/// <param name="count">The number of elements in the section to search.</param>
		/// <param name="match">The <see cref="T:System.Predicate`1" /> that defines the conditions of the element to search for.</param>
		/// <typeparam name="T">The type of the elements of the array.</typeparam>
		/// <returns>The zero-based index of the first occurrence of an element that matches the conditions defined by <paramref name="match" />, if found; otherwise, -1.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="match" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="startIndex" /> is outside the range of valid indexes for <paramref name="array" />.  
		/// -or-  
		/// <paramref name="count" /> is less than zero.  
		/// -or-  
		/// <paramref name="startIndex" /> and <paramref name="count" /> do not specify a valid section in <paramref name="array" />.</exception>
		// Token: 0x0600035A RID: 858 RVA: 0x00003918 File Offset: 0x00001B18
		[Token(Token = "0x600035A")]
		[Address(RVA = "0x99F440", Offset = "0x99E840", VA = "0x1099F440")]
		public static int FindIndex<T>(T[] array, int startIndex, int count, Predicate<T> match)
		{
			return 0;
		}

		/// <summary>Searches for an element that matches the conditions defined by the specified predicate, and returns the last occurrence within the entire <see cref="T:System.Array" />.</summary>
		/// <param name="array">The one-dimensional, zero-based <see cref="T:System.Array" /> to search.</param>
		/// <param name="match">The <see cref="T:System.Predicate`1" /> that defines the conditions of the element to search for.</param>
		/// <typeparam name="T">The type of the elements of the array.</typeparam>
		/// <returns>The last element that matches the conditions defined by the specified predicate, if found; otherwise, the default value for type <paramref name="T" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="match" /> is <see langword="null" />.</exception>
		// Token: 0x0600035B RID: 859 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600035B")]
		[Address(RVA = "0x267BF0", Offset = "0x266FF0", VA = "0x10267BF0")]
		public static T FindLast<T>(T[] array, Predicate<T> match)
		{
			return null;
		}

		/// <summary>Searches for an element that matches the conditions defined by the specified predicate, and returns the zero-based index of the last occurrence within the entire <see cref="T:System.Array" />.</summary>
		/// <param name="array">The one-dimensional, zero-based <see cref="T:System.Array" /> to search.</param>
		/// <param name="match">The <see cref="T:System.Predicate`1" /> that defines the conditions of the element to search for.</param>
		/// <typeparam name="T">The type of the elements of the array.</typeparam>
		/// <returns>The zero-based index of the last occurrence of an element that matches the conditions defined by <paramref name="match" />, if found; otherwise, -1.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="match" /> is <see langword="null" />.</exception>
		// Token: 0x0600035C RID: 860 RVA: 0x00003930 File Offset: 0x00001B30
		[Token(Token = "0x600035C")]
		[Address(RVA = "0x99F6F0", Offset = "0x99EAF0", VA = "0x1099F6F0")]
		public static int FindLastIndex<T>(T[] array, Predicate<T> match)
		{
			return 0;
		}

		/// <summary>Searches for an element that matches the conditions defined by the specified predicate, and returns the zero-based index of the last occurrence within the range of elements in the <see cref="T:System.Array" /> that extends from the first element to the specified index.</summary>
		/// <param name="array">The one-dimensional, zero-based <see cref="T:System.Array" /> to search.</param>
		/// <param name="startIndex">The zero-based starting index of the backward search.</param>
		/// <param name="match">The <see cref="T:System.Predicate`1" /> that defines the conditions of the element to search for.</param>
		/// <typeparam name="T">The type of the elements of the array.</typeparam>
		/// <returns>The zero-based index of the last occurrence of an element that matches the conditions defined by <paramref name="match" />, if found; otherwise, -1.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="match" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="startIndex" /> is outside the range of valid indexes for <paramref name="array" />.</exception>
		// Token: 0x0600035D RID: 861 RVA: 0x00003948 File Offset: 0x00001B48
		[Token(Token = "0x600035D")]
		[Address(RVA = "0x99F770", Offset = "0x99EB70", VA = "0x1099F770")]
		public static int FindLastIndex<T>(T[] array, int startIndex, Predicate<T> match)
		{
			return 0;
		}

		/// <summary>Searches for an element that matches the conditions defined by the specified predicate, and returns the zero-based index of the last occurrence within the range of elements in the <see cref="T:System.Array" /> that contains the specified number of elements and ends at the specified index.</summary>
		/// <param name="array">The one-dimensional, zero-based <see cref="T:System.Array" /> to search.</param>
		/// <param name="startIndex">The zero-based starting index of the backward search.</param>
		/// <param name="count">The number of elements in the section to search.</param>
		/// <param name="match">The <see cref="T:System.Predicate`1" /> that defines the conditions of the element to search for.</param>
		/// <typeparam name="T">The type of the elements of the array.</typeparam>
		/// <returns>The zero-based index of the last occurrence of an element that matches the conditions defined by <paramref name="match" />, if found; otherwise, -1.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="match" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="startIndex" /> is outside the range of valid indexes for <paramref name="array" />.  
		/// -or-  
		/// <paramref name="count" /> is less than zero.  
		/// -or-  
		/// <paramref name="startIndex" /> and <paramref name="count" /> do not specify a valid section in <paramref name="array" />.</exception>
		// Token: 0x0600035E RID: 862 RVA: 0x00003960 File Offset: 0x00001B60
		[Token(Token = "0x600035E")]
		[Address(RVA = "0x99F590", Offset = "0x99E990", VA = "0x1099F590")]
		public static int FindLastIndex<T>(T[] array, int startIndex, int count, Predicate<T> match)
		{
			return 0;
		}

		/// <summary>Determines whether every element in the array matches the conditions defined by the specified predicate.</summary>
		/// <param name="array">The one-dimensional, zero-based <see cref="T:System.Array" /> to check against the conditions.</param>
		/// <param name="match">The predicate that defines the conditions to check against the elements.</param>
		/// <typeparam name="T">The type of the elements of the array.</typeparam>
		/// <returns>
		///   <see langword="true" /> if every element in <paramref name="array" /> matches the conditions defined by the specified predicate; otherwise, <see langword="false" />. If there are no elements in the array, the return value is <see langword="true" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="match" /> is <see langword="null" />.</exception>
		// Token: 0x0600035F RID: 863 RVA: 0x00003978 File Offset: 0x00001B78
		[Token(Token = "0x600035F")]
		[Address(RVA = "0x4880D0", Offset = "0x4874D0", VA = "0x104880D0")]
		public static bool TrueForAll<T>(T[] array, Predicate<T> match)
		{
			return default(bool);
		}

		/// <summary>Returns an <see cref="T:System.Collections.IEnumerator" /> for the <see cref="T:System.Array" />.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> for the <see cref="T:System.Array" />.</returns>
		// Token: 0x06000360 RID: 864 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000360")]
		[Address(RVA = "0x98EB60", Offset = "0x98DF60", VA = "0x1098EB60", Slot = "7")]
		public IEnumerator GetEnumerator()
		{
			return null;
		}

		// Token: 0x06000361 RID: 865 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000361")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		private Array()
		{
		}

		// Token: 0x06000362 RID: 866 RVA: 0x00003990 File Offset: 0x00001B90
		[Token(Token = "0x6000362")]
		[Address(RVA = "0x98F7A0", Offset = "0x98EBA0", VA = "0x1098F7A0")]
		internal int InternalArray__ICollection_get_Count()
		{
			return 0;
		}

		// Token: 0x06000363 RID: 867 RVA: 0x000039A8 File Offset: 0x00001BA8
		[Token(Token = "0x6000363")]
		[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160")]
		internal bool InternalArray__ICollection_get_IsReadOnly()
		{
			return default(bool);
		}

		// Token: 0x06000364 RID: 868 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000364")]
		[Address(RVA = "0x3069C0", Offset = "0x305DC0", VA = "0x103069C0")]
		internal IEnumerator<T> InternalArray__IEnumerable_GetEnumerator<T>()
		{
			return null;
		}

		// Token: 0x06000365 RID: 869 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000365")]
		[Address(RVA = "0x98F750", Offset = "0x98EB50", VA = "0x1098F750")]
		internal void InternalArray__ICollection_Clear()
		{
		}

		// Token: 0x06000366 RID: 870 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000366")]
		[Address(RVA = "0x2E0220", Offset = "0x2DF620", VA = "0x102E0220")]
		internal void InternalArray__ICollection_Add<T>(T item)
		{
		}

		// Token: 0x06000367 RID: 871 RVA: 0x000039C0 File Offset: 0x00001BC0
		[Token(Token = "0x6000367")]
		[Address(RVA = "0x4833B0", Offset = "0x4827B0", VA = "0x104833B0")]
		internal bool InternalArray__ICollection_Remove<T>(T item)
		{
			return default(bool);
		}

		// Token: 0x06000368 RID: 872 RVA: 0x000039D8 File Offset: 0x00001BD8
		[Token(Token = "0x6000368")]
		[Address(RVA = "0xB7A220", Offset = "0xB79620", VA = "0x10B7A220")]
		internal bool InternalArray__ICollection_Contains<T>(T item)
		{
			return default(bool);
		}

		// Token: 0x06000369 RID: 873 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000369")]
		[Address(RVA = "0x2E4F30", Offset = "0x2E4330", VA = "0x102E4F30")]
		internal void InternalArray__ICollection_CopyTo<T>(T[] array, int arrayIndex)
		{
		}

		// Token: 0x0600036A RID: 874 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600036A")]
		[Address(RVA = "0x267E50", Offset = "0x267250", VA = "0x10267E50")]
		internal T InternalArray__IReadOnlyList_get_Item<T>(int index)
		{
			return null;
		}

		// Token: 0x0600036B RID: 875 RVA: 0x000039F0 File Offset: 0x00001BF0
		[Token(Token = "0x600036B")]
		[Address(RVA = "0x98F7A0", Offset = "0x98EBA0", VA = "0x1098F7A0")]
		internal int InternalArray__IReadOnlyCollection_get_Count()
		{
			return 0;
		}

		// Token: 0x0600036C RID: 876 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600036C")]
		[Address(RVA = "0x40C710", Offset = "0x40BB10", VA = "0x1040C710")]
		internal void InternalArray__Insert<T>(int index, T item)
		{
		}

		// Token: 0x0600036D RID: 877 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600036D")]
		[Address(RVA = "0x98F7F0", Offset = "0x98EBF0", VA = "0x1098F7F0")]
		internal void InternalArray__RemoveAt(int index)
		{
		}

		// Token: 0x0600036E RID: 878 RVA: 0x00003A08 File Offset: 0x00001C08
		[Token(Token = "0x600036E")]
		[Address(RVA = "0x9A2F90", Offset = "0x9A2390", VA = "0x109A2F90")]
		internal int InternalArray__IndexOf<T>(T item)
		{
			return 0;
		}

		// Token: 0x0600036F RID: 879 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600036F")]
		[Address(RVA = "0x566F40", Offset = "0x566340", VA = "0x10566F40")]
		internal T InternalArray__get_Item<T>(int index)
		{
			return null;
		}

		// Token: 0x06000370 RID: 880 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000370")]
		[Address(RVA = "0x411910", Offset = "0x410D10", VA = "0x10411910")]
		internal void InternalArray__set_Item<T>(int index, T item)
		{
		}

		// Token: 0x06000371 RID: 881 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000371")]
		internal void GetGenericValueImpl<T>(int pos, out T value)
		{
		}

		// Token: 0x06000372 RID: 882 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000372")]
		internal void SetGenericValueImpl<T>(int pos, ref T value)
		{
		}

		/// <summary>Gets the total number of elements in all the dimensions of the <see cref="T:System.Array" />.</summary>
		/// <returns>The total number of elements in all the dimensions of the <see cref="T:System.Array" />; zero if there are no elements in the array.</returns>
		/// <exception cref="T:System.OverflowException">The array is multidimensional and contains more than <see cref="F:System.Int32.MaxValue" /> elements.</exception>
		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000373 RID: 883 RVA: 0x00003A20 File Offset: 0x00001C20
		[Token(Token = "0x1700006A")]
		public int Length
		{
			[Token(Token = "0x6000373")]
			[Address(RVA = "0x98F7A0", Offset = "0x98EBA0", VA = "0x1098F7A0")]
			[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets the rank (number of dimensions) of the <see cref="T:System.Array" />. For example, a one-dimensional array returns 1, a two-dimensional array returns 2, and so on.</summary>
		/// <returns>The rank (number of dimensions) of the <see cref="T:System.Array" />.</returns>
		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000374 RID: 884 RVA: 0x00003A38 File Offset: 0x00001C38
		[Token(Token = "0x1700006B")]
		public int Rank
		{
			[Token(Token = "0x6000374")]
			[Address(RVA = "0x98EC80", Offset = "0x98E080", VA = "0x1098EC80")]
			[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000375 RID: 885 RVA: 0x00003A50 File Offset: 0x00001C50
		[Token(Token = "0x6000375")]
		[Address(RVA = "0x98EC80", Offset = "0x98E080", VA = "0x1098EC80")]
		private int GetRank()
		{
			return 0;
		}

		/// <summary>Gets a 32-bit integer that represents the number of elements in the specified dimension of the <see cref="T:System.Array" />.</summary>
		/// <param name="dimension">A zero-based dimension of the <see cref="T:System.Array" /> whose length needs to be determined.</param>
		/// <returns>A 32-bit integer that represents the number of elements in the specified dimension.</returns>
		/// <exception cref="T:System.IndexOutOfRangeException">
		///   <paramref name="dimension" /> is less than zero.  
		/// -or-  
		/// <paramref name="dimension" /> is equal to or greater than <see cref="P:System.Array.Rank" />.</exception>
		// Token: 0x06000376 RID: 886 RVA: 0x00003A68 File Offset: 0x00001C68
		[Token(Token = "0x6000376")]
		[Address(RVA = "0x98EC10", Offset = "0x98E010", VA = "0x1098EC10")]
		public int GetLength(int dimension)
		{
			return 0;
		}

		/// <summary>Gets the index of the first element of the specified dimension in the array.</summary>
		/// <param name="dimension">A zero-based dimension of the array whose starting index needs to be determined.</param>
		/// <returns>The index of the first element of the specified dimension in the array.</returns>
		/// <exception cref="T:System.IndexOutOfRangeException">
		///   <paramref name="dimension" /> is less than zero.  
		/// -or-  
		/// <paramref name="dimension" /> is equal to or greater than <see cref="P:System.Array.Rank" />.</exception>
		// Token: 0x06000377 RID: 887 RVA: 0x00003A80 File Offset: 0x00001C80
		[Token(Token = "0x6000377")]
		[Address(RVA = "0x98EC50", Offset = "0x98E050", VA = "0x1098EC50")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		public int GetLowerBound(int dimension)
		{
			return 0;
		}

		/// <summary>Gets the value at the specified position in the multidimensional <see cref="T:System.Array" />. The indexes are specified as an array of 32-bit integers.</summary>
		/// <param name="indices">A one-dimensional array of 32-bit integers that represent the indexes specifying the position of the <see cref="T:System.Array" /> element to get.</param>
		/// <returns>The value at the specified position in the multidimensional <see cref="T:System.Array" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="indices" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The number of dimensions in the current <see cref="T:System.Array" /> is not equal to the number of elements in <paramref name="indices" />.</exception>
		/// <exception cref="T:System.IndexOutOfRangeException">Any element in <paramref name="indices" /> is outside the range of valid indexes for the corresponding dimension of the current <see cref="T:System.Array" />.</exception>
		// Token: 0x06000378 RID: 888 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000378")]
		[Address(RVA = "0x98ECE0", Offset = "0x98E0E0", VA = "0x1098ECE0")]
		public object GetValue(params int[] indices)
		{
			return null;
		}

		/// <summary>Sets a value to the element at the specified position in the multidimensional <see cref="T:System.Array" />. The indexes are specified as an array of 32-bit integers.</summary>
		/// <param name="value">The new value for the specified element.</param>
		/// <param name="indices">A one-dimensional array of 32-bit integers that represent the indexes specifying the position of the element to set.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="indices" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The number of dimensions in the current <see cref="T:System.Array" /> is not equal to the number of elements in <paramref name="indices" />.</exception>
		/// <exception cref="T:System.InvalidCastException">
		///   <paramref name="value" /> cannot be cast to the element type of the current <see cref="T:System.Array" />.</exception>
		/// <exception cref="T:System.IndexOutOfRangeException">Any element in <paramref name="indices" /> is outside the range of valid indexes for the corresponding dimension of the current <see cref="T:System.Array" />.</exception>
		// Token: 0x06000379 RID: 889 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000379")]
		[Address(RVA = "0x98FE40", Offset = "0x98F240", VA = "0x1098FE40")]
		public void SetValue(object value, params int[] indices)
		{
		}

		// Token: 0x0600037A RID: 890 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600037A")]
		[Address(RVA = "0x98ECC0", Offset = "0x98E0C0", VA = "0x1098ECC0")]
		internal object GetValueImpl(int pos)
		{
			return null;
		}

		// Token: 0x0600037B RID: 891 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600037B")]
		[Address(RVA = "0x98FE20", Offset = "0x98F220", VA = "0x1098FE20")]
		internal void SetValueImpl(object value, int pos)
		{
		}

		// Token: 0x0600037C RID: 892 RVA: 0x00003A98 File Offset: 0x00001C98
		[Token(Token = "0x600037C")]
		[Address(RVA = "0x98EB40", Offset = "0x98DF40", VA = "0x1098EB40")]
		internal static bool FastCopy(Array source, int source_idx, Array dest, int dest_idx, int length)
		{
			return default(bool);
		}

		// Token: 0x0600037D RID: 893 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600037D")]
		[Address(RVA = "0x98E210", Offset = "0x98D610", VA = "0x1098E210")]
		internal static Array CreateInstanceImpl(Type elementType, int[] lengths, int[] bounds)
		{
			return null;
		}

		/// <summary>Gets the index of the last element of the specified dimension in the array.</summary>
		/// <param name="dimension">A zero-based dimension of the array whose upper bound needs to be determined.</param>
		/// <returns>The index of the last element of the specified dimension in the array, or -1 if the specified dimension is empty.</returns>
		/// <exception cref="T:System.IndexOutOfRangeException">
		///   <paramref name="dimension" /> is less than zero.  
		/// -or-  
		/// <paramref name="dimension" /> is equal to or greater than <see cref="P:System.Array.Rank" />.</exception>
		// Token: 0x0600037E RID: 894 RVA: 0x00003AB0 File Offset: 0x00001CB0
		[Token(Token = "0x600037E")]
		[Address(RVA = "0x98EC90", Offset = "0x98E090", VA = "0x1098EC90")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		public int GetUpperBound(int dimension)
		{
			return 0;
		}

		/// <summary>Gets the value at the specified position in the one-dimensional <see cref="T:System.Array" />. The index is specified as a 32-bit integer.</summary>
		/// <param name="index">A 32-bit integer that represents the position of the <see cref="T:System.Array" /> element to get.</param>
		/// <returns>The value at the specified position in the one-dimensional <see cref="T:System.Array" />.</returns>
		/// <exception cref="T:System.ArgumentException">The current <see cref="T:System.Array" /> does not have exactly one dimension.</exception>
		/// <exception cref="T:System.IndexOutOfRangeException">
		///   <paramref name="index" /> is outside the range of valid indexes for the current <see cref="T:System.Array" />.</exception>
		// Token: 0x0600037F RID: 895 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600037F")]
		[Address(RVA = "0x98F000", Offset = "0x98E400", VA = "0x1098F000")]
		public object GetValue(int index)
		{
			return null;
		}

		/// <summary>Gets the value at the specified position in the two-dimensional <see cref="T:System.Array" />. The indexes are specified as 32-bit integers.</summary>
		/// <param name="index1">A 32-bit integer that represents the first-dimension index of the <see cref="T:System.Array" /> element to get.</param>
		/// <param name="index2">A 32-bit integer that represents the second-dimension index of the <see cref="T:System.Array" /> element to get.</param>
		/// <returns>The value at the specified position in the two-dimensional <see cref="T:System.Array" />.</returns>
		/// <exception cref="T:System.ArgumentException">The current <see cref="T:System.Array" /> does not have exactly two dimensions.</exception>
		/// <exception cref="T:System.IndexOutOfRangeException">Either <paramref name="index1" /> or <paramref name="index2" /> is outside the range of valid indexes for the corresponding dimension of the current <see cref="T:System.Array" />.</exception>
		// Token: 0x06000380 RID: 896 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000380")]
		[Address(RVA = "0x98F290", Offset = "0x98E690", VA = "0x1098F290")]
		public object GetValue(int index1, int index2)
		{
			return null;
		}

		/// <summary>Gets the value at the specified position in the three-dimensional <see cref="T:System.Array" />. The indexes are specified as 32-bit integers.</summary>
		/// <param name="index1">A 32-bit integer that represents the first-dimension index of the <see cref="T:System.Array" /> element to get.</param>
		/// <param name="index2">A 32-bit integer that represents the second-dimension index of the <see cref="T:System.Array" /> element to get.</param>
		/// <param name="index3">A 32-bit integer that represents the third-dimension index of the <see cref="T:System.Array" /> element to get.</param>
		/// <returns>The value at the specified position in the three-dimensional <see cref="T:System.Array" />.</returns>
		/// <exception cref="T:System.ArgumentException">The current <see cref="T:System.Array" /> does not have exactly three dimensions.</exception>
		/// <exception cref="T:System.IndexOutOfRangeException">
		///   <paramref name="index1" /> or <paramref name="index2" /> or <paramref name="index3" /> is outside the range of valid indexes for the corresponding dimension of the current <see cref="T:System.Array" />.</exception>
		// Token: 0x06000381 RID: 897 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000381")]
		[Address(RVA = "0x98F160", Offset = "0x98E560", VA = "0x1098F160")]
		public object GetValue(int index1, int index2, int index3)
		{
			return null;
		}

		/// <summary>Sets a value to the element at the specified position in the one-dimensional <see cref="T:System.Array" />. The index is specified as a 32-bit integer.</summary>
		/// <param name="value">The new value for the specified element.</param>
		/// <param name="index">A 32-bit integer that represents the position of the <see cref="T:System.Array" /> element to set.</param>
		/// <exception cref="T:System.ArgumentException">The current <see cref="T:System.Array" /> does not have exactly one dimension.</exception>
		/// <exception cref="T:System.InvalidCastException">
		///   <paramref name="value" /> cannot be cast to the element type of the current <see cref="T:System.Array" />.</exception>
		/// <exception cref="T:System.IndexOutOfRangeException">
		///   <paramref name="index" /> is outside the range of valid indexes for the current <see cref="T:System.Array" />.</exception>
		// Token: 0x06000382 RID: 898 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000382")]
		[Address(RVA = "0x990060", Offset = "0x98F460", VA = "0x10990060")]
		public void SetValue(object value, int index)
		{
		}

		/// <summary>Sets a value to the element at the specified position in the two-dimensional <see cref="T:System.Array" />. The indexes are specified as 32-bit integers.</summary>
		/// <param name="value">The new value for the specified element.</param>
		/// <param name="index1">A 32-bit integer that represents the first-dimension index of the <see cref="T:System.Array" /> element to set.</param>
		/// <param name="index2">A 32-bit integer that represents the second-dimension index of the <see cref="T:System.Array" /> element to set.</param>
		/// <exception cref="T:System.ArgumentException">The current <see cref="T:System.Array" /> does not have exactly two dimensions.</exception>
		/// <exception cref="T:System.InvalidCastException">
		///   <paramref name="value" /> cannot be cast to the element type of the current <see cref="T:System.Array" />.</exception>
		/// <exception cref="T:System.IndexOutOfRangeException">Either <paramref name="index1" /> or <paramref name="index2" /> is outside the range of valid indexes for the corresponding dimension of the current <see cref="T:System.Array" />.</exception>
		// Token: 0x06000383 RID: 899 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000383")]
		[Address(RVA = "0x990510", Offset = "0x98F910", VA = "0x10990510")]
		public void SetValue(object value, int index1, int index2)
		{
		}

		/// <summary>Sets a value to the element at the specified position in the three-dimensional <see cref="T:System.Array" />. The indexes are specified as 32-bit integers.</summary>
		/// <param name="value">The new value for the specified element.</param>
		/// <param name="index1">A 32-bit integer that represents the first-dimension index of the <see cref="T:System.Array" /> element to set.</param>
		/// <param name="index2">A 32-bit integer that represents the second-dimension index of the <see cref="T:System.Array" /> element to set.</param>
		/// <param name="index3">A 32-bit integer that represents the third-dimension index of the <see cref="T:System.Array" /> element to set.</param>
		/// <exception cref="T:System.ArgumentException">The current <see cref="T:System.Array" /> does not have exactly three dimensions.</exception>
		/// <exception cref="T:System.InvalidCastException">
		///   <paramref name="value" /> cannot be cast to the element type of the current <see cref="T:System.Array" />.</exception>
		/// <exception cref="T:System.IndexOutOfRangeException">
		///   <paramref name="index1" /> or <paramref name="index2" /> or <paramref name="index3" /> is outside the range of valid indexes for the corresponding dimension of the current <see cref="T:System.Array" />.</exception>
		// Token: 0x06000384 RID: 900 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000384")]
		[Address(RVA = "0x98FFC0", Offset = "0x98F3C0", VA = "0x1098FFC0")]
		public void SetValue(object value, int index1, int index2, int index3)
		{
		}

		// Token: 0x06000385 RID: 901 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000385")]
		[Address(RVA = "0x991320", Offset = "0x990720", VA = "0x10991320")]
		internal static Array UnsafeCreateInstance(Type elementType, int[] lengths, int[] lowerBounds)
		{
			return null;
		}

		// Token: 0x06000386 RID: 902 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000386")]
		[Address(RVA = "0x98E380", Offset = "0x98D780", VA = "0x1098E380")]
		internal static Array UnsafeCreateInstance(Type elementType, int length1, int length2)
		{
			return null;
		}

		// Token: 0x06000387 RID: 903 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000387")]
		[Address(RVA = "0x991330", Offset = "0x990730", VA = "0x10991330")]
		internal static Array UnsafeCreateInstance(Type elementType, params int[] lengths)
		{
			return null;
		}

		/// <summary>Creates a one-dimensional <see cref="T:System.Array" /> of the specified <see cref="T:System.Type" /> and length, with zero-based indexing.</summary>
		/// <param name="elementType">The <see cref="T:System.Type" /> of the <see cref="T:System.Array" /> to create.</param>
		/// <param name="length">The size of the <see cref="T:System.Array" /> to create.</param>
		/// <returns>A new one-dimensional <see cref="T:System.Array" /> of the specified <see cref="T:System.Type" /> with the specified length, using zero-based indexing.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="elementType" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="elementType" /> is not a valid <see cref="T:System.Type" />.</exception>
		/// <exception cref="T:System.NotSupportedException">
		///   <paramref name="elementType" /> is not supported. For example, <see cref="T:System.Void" /> is not supported.  
		/// -or-  
		/// <paramref name="elementType" /> is an open generic type.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="length" /> is less than zero.</exception>
		// Token: 0x06000388 RID: 904 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000388")]
		[Address(RVA = "0x98EAD0", Offset = "0x98DED0", VA = "0x1098EAD0")]
		public static Array CreateInstance(Type elementType, int length)
		{
			return null;
		}

		/// <summary>Creates a two-dimensional <see cref="T:System.Array" /> of the specified <see cref="T:System.Type" /> and dimension lengths, with zero-based indexing.</summary>
		/// <param name="elementType">The <see cref="T:System.Type" /> of the <see cref="T:System.Array" /> to create.</param>
		/// <param name="length1">The size of the first dimension of the <see cref="T:System.Array" /> to create.</param>
		/// <param name="length2">The size of the second dimension of the <see cref="T:System.Array" /> to create.</param>
		/// <returns>A new two-dimensional <see cref="T:System.Array" /> of the specified <see cref="T:System.Type" /> with the specified length for each dimension, using zero-based indexing.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="elementType" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="elementType" /> is not a valid <see cref="T:System.Type" />.</exception>
		/// <exception cref="T:System.NotSupportedException">
		///   <paramref name="elementType" /> is not supported. For example, <see cref="T:System.Void" /> is not supported.  
		/// -or-  
		/// <paramref name="elementType" /> is an open generic type.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="length1" /> is less than zero.  
		/// -or-  
		/// <paramref name="length2" /> is less than zero.</exception>
		// Token: 0x06000389 RID: 905 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000389")]
		[Address(RVA = "0x98E380", Offset = "0x98D780", VA = "0x1098E380")]
		public static Array CreateInstance(Type elementType, int length1, int length2)
		{
			return null;
		}

		/// <summary>Creates a three-dimensional <see cref="T:System.Array" /> of the specified <see cref="T:System.Type" /> and dimension lengths, with zero-based indexing.</summary>
		/// <param name="elementType">The <see cref="T:System.Type" /> of the <see cref="T:System.Array" /> to create.</param>
		/// <param name="length1">The size of the first dimension of the <see cref="T:System.Array" /> to create.</param>
		/// <param name="length2">The size of the second dimension of the <see cref="T:System.Array" /> to create.</param>
		/// <param name="length3">The size of the third dimension of the <see cref="T:System.Array" /> to create.</param>
		/// <returns>A new three-dimensional <see cref="T:System.Array" /> of the specified <see cref="T:System.Type" /> with the specified length for each dimension, using zero-based indexing.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="elementType" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="elementType" /> is not a valid <see cref="T:System.Type" />.</exception>
		/// <exception cref="T:System.NotSupportedException">
		///   <paramref name="elementType" /> is not supported. For example, <see cref="T:System.Void" /> is not supported.  
		/// -or-  
		/// <paramref name="elementType" /> is an open generic type.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="length1" /> is less than zero.  
		/// -or-  
		/// <paramref name="length2" /> is less than zero.  
		/// -or-  
		/// <paramref name="length3" /> is less than zero.</exception>
		// Token: 0x0600038A RID: 906 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600038A")]
		[Address(RVA = "0x98E7F0", Offset = "0x98DBF0", VA = "0x1098E7F0")]
		public static Array CreateInstance(Type elementType, int length1, int length2, int length3)
		{
			return null;
		}

		/// <summary>Creates a multidimensional <see cref="T:System.Array" /> of the specified <see cref="T:System.Type" /> and dimension lengths, with zero-based indexing. The dimension lengths are specified in an array of 32-bit integers.</summary>
		/// <param name="elementType">The <see cref="T:System.Type" /> of the <see cref="T:System.Array" /> to create.</param>
		/// <param name="lengths">An array of 32-bit integers that represent the size of each dimension of the <see cref="T:System.Array" /> to create.</param>
		/// <returns>A new multidimensional <see cref="T:System.Array" /> of the specified <see cref="T:System.Type" /> with the specified length for each dimension, using zero-based indexing.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="elementType" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="lengths" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="elementType" /> is not a valid <see cref="T:System.Type" />.  
		/// -or-  
		/// The <paramref name="lengths" /> array contains less than one element.</exception>
		/// <exception cref="T:System.NotSupportedException">
		///   <paramref name="elementType" /> is not supported. For example, <see cref="T:System.Void" /> is not supported.  
		/// -or-  
		/// <paramref name="elementType" /> is an open generic type.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">Any value in <paramref name="lengths" /> is less than zero.</exception>
		// Token: 0x0600038B RID: 907 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600038B")]
		[Address(RVA = "0x98E890", Offset = "0x98DC90", VA = "0x1098E890")]
		public static Array CreateInstance(Type elementType, params int[] lengths)
		{
			return null;
		}

		/// <summary>Creates a multidimensional <see cref="T:System.Array" /> of the specified <see cref="T:System.Type" /> and dimension lengths, with the specified lower bounds.</summary>
		/// <param name="elementType">The <see cref="T:System.Type" /> of the <see cref="T:System.Array" /> to create.</param>
		/// <param name="lengths">A one-dimensional array that contains the size of each dimension of the <see cref="T:System.Array" /> to create.</param>
		/// <param name="lowerBounds">A one-dimensional array that contains the lower bound (starting index) of each dimension of the <see cref="T:System.Array" /> to create.</param>
		/// <returns>A new multidimensional <see cref="T:System.Array" /> of the specified <see cref="T:System.Type" /> with the specified length and lower bound for each dimension.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="elementType" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="lengths" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="lowerBounds" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="elementType" /> is not a valid <see cref="T:System.Type" />.  
		/// -or-  
		/// The <paramref name="lengths" /> array contains less than one element.  
		/// -or-  
		/// The <paramref name="lengths" /> and <paramref name="lowerBounds" /> arrays do not contain the same number of elements.</exception>
		/// <exception cref="T:System.NotSupportedException">
		///   <paramref name="elementType" /> is not supported. For example, <see cref="T:System.Void" /> is not supported.  
		/// -or-  
		/// <paramref name="elementType" /> is an open generic type.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">Any value in <paramref name="lengths" /> is less than zero.  
		///  -or-  
		///  Any value in <paramref name="lowerBounds" /> is very large, such that the sum of a dimension's lower bound and length is greater than <see cref="F:System.Int32.MaxValue" />.</exception>
		// Token: 0x0600038C RID: 908 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600038C")]
		[Address(RVA = "0x98E400", Offset = "0x98D800", VA = "0x1098E400")]
		public static Array CreateInstance(Type elementType, int[] lengths, int[] lowerBounds)
		{
			return null;
		}

		/// <summary>Sets a range of elements in an array to the default value of each element type.</summary>
		/// <param name="array">The array whose elements need to be cleared.</param>
		/// <param name="index">The starting index of the range of elements to clear.</param>
		/// <param name="length">The number of elements to clear.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.IndexOutOfRangeException">
		///   <paramref name="index" /> is less than the lower bound of <paramref name="array" />.  
		/// -or-  
		/// <paramref name="length" /> is less than zero.  
		/// -or-  
		/// The sum of <paramref name="index" /> and <paramref name="length" /> is greater than the size of <paramref name="array" />.</exception>
		// Token: 0x0600038D RID: 909 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600038D")]
		[Address(RVA = "0x98D7F0", Offset = "0x98CBF0", VA = "0x1098D7F0")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		public static void Clear(Array array, int index, int length)
		{
		}

		// Token: 0x0600038E RID: 910 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600038E")]
		[Address(RVA = "0x98D7D0", Offset = "0x98CBD0", VA = "0x1098D7D0")]
		private static void ClearInternal(Array a, int index, int count)
		{
		}

		/// <summary>Copies a range of elements from an <see cref="T:System.Array" /> starting at the first element and pastes them into another <see cref="T:System.Array" /> starting at the first element. The length is specified as a 32-bit integer.</summary>
		/// <param name="sourceArray">The <see cref="T:System.Array" /> that contains the data to copy.</param>
		/// <param name="destinationArray">The <see cref="T:System.Array" /> that receives the data.</param>
		/// <param name="length">A 32-bit integer that represents the number of elements to copy.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="sourceArray" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="destinationArray" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.RankException">
		///   <paramref name="sourceArray" /> and <paramref name="destinationArray" /> have different ranks.</exception>
		/// <exception cref="T:System.ArrayTypeMismatchException">
		///   <paramref name="sourceArray" /> and <paramref name="destinationArray" /> are of incompatible types.</exception>
		/// <exception cref="T:System.InvalidCastException">At least one element in <paramref name="sourceArray" /> cannot be cast to the type of <paramref name="destinationArray" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="length" /> is less than zero.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="length" /> is greater than the number of elements in <paramref name="sourceArray" />.  
		/// -or-  
		/// <paramref name="length" /> is greater than the number of elements in <paramref name="destinationArray" />.</exception>
		// Token: 0x0600038F RID: 911 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600038F")]
		[Address(RVA = "0x98DB20", Offset = "0x98CF20", VA = "0x1098DB20")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x3BD10", Offset = "0x3B110")]
		public static void Copy(Array sourceArray, Array destinationArray, int length)
		{
		}

		/// <summary>Copies a range of elements from an <see cref="T:System.Array" /> starting at the specified source index and pastes them to another <see cref="T:System.Array" /> starting at the specified destination index. The length and the indexes are specified as 32-bit integers.</summary>
		/// <param name="sourceArray">The <see cref="T:System.Array" /> that contains the data to copy.</param>
		/// <param name="sourceIndex">A 32-bit integer that represents the index in the <paramref name="sourceArray" /> at which copying begins.</param>
		/// <param name="destinationArray">The <see cref="T:System.Array" /> that receives the data.</param>
		/// <param name="destinationIndex">A 32-bit integer that represents the index in the <paramref name="destinationArray" /> at which storing begins.</param>
		/// <param name="length">A 32-bit integer that represents the number of elements to copy.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="sourceArray" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="destinationArray" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.RankException">
		///   <paramref name="sourceArray" /> and <paramref name="destinationArray" /> have different ranks.</exception>
		/// <exception cref="T:System.ArrayTypeMismatchException">
		///   <paramref name="sourceArray" /> and <paramref name="destinationArray" /> are of incompatible types.</exception>
		/// <exception cref="T:System.InvalidCastException">At least one element in <paramref name="sourceArray" /> cannot be cast to the type of <paramref name="destinationArray" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="sourceIndex" /> is less than the lower bound of the first dimension of <paramref name="sourceArray" />.  
		/// -or-  
		/// <paramref name="destinationIndex" /> is less than the lower bound of the first dimension of <paramref name="destinationArray" />.  
		/// -or-  
		/// <paramref name="length" /> is less than zero.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="length" /> is greater than the number of elements from <paramref name="sourceIndex" /> to the end of <paramref name="sourceArray" />.  
		/// -or-  
		/// <paramref name="length" /> is greater than the number of elements from <paramref name="destinationIndex" /> to the end of <paramref name="destinationArray" />.</exception>
		// Token: 0x06000390 RID: 912 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000390")]
		[Address(RVA = "0x98DBC0", Offset = "0x98CFC0", VA = "0x1098DBC0")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x3BD10", Offset = "0x3B110")]
		public static void Copy(Array sourceArray, int sourceIndex, Array destinationArray, int destinationIndex, int length)
		{
		}

		// Token: 0x06000391 RID: 913 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000391")]
		[Address(RVA = "0x98E190", Offset = "0x98D590", VA = "0x1098E190")]
		private static Exception CreateArrayTypeMismatchException()
		{
			return null;
		}

		// Token: 0x06000392 RID: 914 RVA: 0x00003AC8 File Offset: 0x00001CC8
		[Token(Token = "0x6000392")]
		[Address(RVA = "0x98D720", Offset = "0x98CB20", VA = "0x1098D720")]
		private static bool CanAssignArrayElement(Type source, Type target)
		{
			return default(bool);
		}

		/// <summary>Copies a range of elements from an <see cref="T:System.Array" /> starting at the specified source index and pastes them to another <see cref="T:System.Array" /> starting at the specified destination index.  Guarantees that all changes are undone if the copy does not succeed completely.</summary>
		/// <param name="sourceArray">The <see cref="T:System.Array" /> that contains the data to copy.</param>
		/// <param name="sourceIndex">A 32-bit integer that represents the index in the <paramref name="sourceArray" /> at which copying begins.</param>
		/// <param name="destinationArray">The <see cref="T:System.Array" /> that receives the data.</param>
		/// <param name="destinationIndex">A 32-bit integer that represents the index in the <paramref name="destinationArray" /> at which storing begins.</param>
		/// <param name="length">A 32-bit integer that represents the number of elements to copy.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="sourceArray" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="destinationArray" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.RankException">
		///   <paramref name="sourceArray" /> and <paramref name="destinationArray" /> have different ranks.</exception>
		/// <exception cref="T:System.ArrayTypeMismatchException">The <paramref name="sourceArray" /> type is neither the same as nor derived from the <paramref name="destinationArray" /> type.</exception>
		/// <exception cref="T:System.InvalidCastException">At least one element in <paramref name="sourceArray" /> cannot be cast to the type of <paramref name="destinationArray" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="sourceIndex" /> is less than the lower bound of the first dimension of <paramref name="sourceArray" />.  
		/// -or-  
		/// <paramref name="destinationIndex" /> is less than the lower bound of the first dimension of <paramref name="destinationArray" />.  
		/// -or-  
		/// <paramref name="length" /> is less than zero.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="length" /> is greater than the number of elements from <paramref name="sourceIndex" /> to the end of <paramref name="sourceArray" />.  
		/// -or-  
		/// <paramref name="length" /> is greater than the number of elements from <paramref name="destinationIndex" /> to the end of <paramref name="destinationArray" />.</exception>
		// Token: 0x06000393 RID: 915 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000393")]
		[Address(RVA = "0x98D8F0", Offset = "0x98CCF0", VA = "0x1098D8F0")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		public static void ConstrainedCopy(Array sourceArray, int sourceIndex, Array destinationArray, int destinationIndex, int length)
		{
		}

		/// <summary>Returns an empty array.</summary>
		/// <typeparam name="T">The type of the elements of the array.</typeparam>
		/// <returns>An empty array.</returns>
		// Token: 0x06000394 RID: 916 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000394")]
		[Address(RVA = "0x297D30", Offset = "0x297130", VA = "0x10297D30")]
		public static T[] Empty<T>()
		{
			return null;
		}

		/// <summary>Initializes every element of the value-type <see cref="T:System.Array" /> by calling the default constructor of the value type.</summary>
		// Token: 0x06000395 RID: 917 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000395")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public void Initialize()
		{
		}

		// Token: 0x06000396 RID: 918 RVA: 0x00003AE0 File Offset: 0x00001CE0
		[Token(Token = "0x6000396")]
		[Address(RVA = "0x99FB20", Offset = "0x99EF20", VA = "0x1099FB20")]
		private static int IndexOfImpl<T>(T[] array, T value, int startIndex, int count)
		{
			return 0;
		}

		// Token: 0x06000397 RID: 919 RVA: 0x00003AF8 File Offset: 0x00001CF8
		[Token(Token = "0x6000397")]
		[Address(RVA = "0x59F850", Offset = "0x59EC50", VA = "0x1059F850")]
		private static int LastIndexOfImpl<T>(T[] array, T value, int startIndex, int count)
		{
			return 0;
		}

		// Token: 0x06000398 RID: 920 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000398")]
		[Address(RVA = "0x990590", Offset = "0x98F990", VA = "0x10990590")]
		private static void SortImpl(Array keys, Array items, int index, int length, IComparer comparer)
		{
		}

		// Token: 0x06000399 RID: 921 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000399")]
		[Address(RVA = "0x571AB0", Offset = "0x570EB0", VA = "0x10571AB0")]
		internal static T UnsafeLoad<T>(T[] array, int index)
		{
			return null;
		}

		// Token: 0x0600039A RID: 922 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600039A")]
		[Address(RVA = "0x5CDD90", Offset = "0x5CD190", VA = "0x105CDD90")]
		internal static void UnsafeStore<T>(T[] array, int index, T value)
		{
		}

		// Token: 0x0600039B RID: 923 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600039B")]
		[Address(RVA = "0x2903E0", Offset = "0x28F7E0", VA = "0x102903E0")]
		internal static R UnsafeMov<R, S>(S instance)
		{
			return null;
		}

		// Token: 0x0200007E RID: 126
		[Token(Token = "0x200007E")]
		private sealed class ArrayEnumerator : IEnumerator, ICloneable
		{
			// Token: 0x0600039C RID: 924 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600039C")]
			[Address(RVA = "0x98B7A0", Offset = "0x98ABA0", VA = "0x1098B7A0")]
			internal ArrayEnumerator(Array array)
			{
			}

			// Token: 0x0600039D RID: 925 RVA: 0x00003B10 File Offset: 0x00001D10
			[Token(Token = "0x600039D")]
			[Address(RVA = "0x98B780", Offset = "0x98AB80", VA = "0x1098B780", Slot = "4")]
			public bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x0600039E RID: 926 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600039E")]
			[Address(RVA = "0x548150", Offset = "0x547550", VA = "0x10548150", Slot = "6")]
			public void Reset()
			{
			}

			// Token: 0x0600039F RID: 927 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x600039F")]
			[Address(RVA = "0x423E20", Offset = "0x423220", VA = "0x10423E20", Slot = "7")]
			public object Clone()
			{
				return null;
			}

			// Token: 0x1700006C RID: 108
			// (get) Token: 0x060003A0 RID: 928 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x1700006C")]
			public object Current
			{
				[Token(Token = "0x60003A0")]
				[Address(RVA = "0x98B820", Offset = "0x98AC20", VA = "0x1098B820", Slot = "5")]
				get
				{
					return null;
				}
			}

			// Token: 0x040001BD RID: 445
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40001BD")]
			private Array _array;

			// Token: 0x040001BE RID: 446
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40001BE")]
			private int _index;

			// Token: 0x040001BF RID: 447
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x40001BF")]
			private int _endIndex;
		}

		// Token: 0x0200007F RID: 127
		[Token(Token = "0x200007F")]
		internal struct InternalEnumerator<T> : IEnumerator<T>, IDisposable, IEnumerator
		{
			// Token: 0x060003A1 RID: 929 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60003A1")]
			[Address(RVA = "0x3B3010", Offset = "0x3B2410", VA = "0x103B3010")]
			internal InternalEnumerator(Array array)
			{
			}

			// Token: 0x060003A2 RID: 930 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60003A2")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
			public void Dispose()
			{
			}

			// Token: 0x060003A3 RID: 931 RVA: 0x00003B28 File Offset: 0x00001D28
			[Token(Token = "0x60003A3")]
			[Address(RVA = "0x3AFCE0", Offset = "0x3AF0E0", VA = "0x103AFCE0", Slot = "6")]
			public bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x1700006D RID: 109
			// (get) Token: 0x060003A4 RID: 932 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x1700006D")]
			public T Current
			{
				[Token(Token = "0x60003A4")]
				[Address(RVA = "0x4BF4A0", Offset = "0x4BE8A0", VA = "0x104BF4A0", Slot = "4")]
				get
				{
					return null;
				}
			}

			// Token: 0x060003A5 RID: 933 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60003A5")]
			[Address(RVA = "0x3AFD20", Offset = "0x3AF120", VA = "0x103AFD20", Slot = "8")]
			void IEnumerator.Reset()
			{
			}

			// Token: 0x1700006E RID: 110
			// (get) Token: 0x060003A6 RID: 934 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x1700006E")]
			object IEnumerator.Current
			{
				[Token(Token = "0x60003A6")]
				[Address(RVA = "0x4BE5F0", Offset = "0x4BD9F0", VA = "0x104BE5F0", Slot = "7")]
				get
				{
					return null;
				}
			}

			// Token: 0x040001C0 RID: 448
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40001C0")]
			private readonly Array array;

			// Token: 0x040001C1 RID: 449
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40001C1")]
			private int idx;
		}

		// Token: 0x02000080 RID: 128
		[Token(Token = "0x2000080")]
		internal class EmptyInternalEnumerator<T> : IEnumerator<T>, IDisposable, IEnumerator
		{
			// Token: 0x060003A7 RID: 935 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60003A7")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
			public void Dispose()
			{
			}

			// Token: 0x060003A8 RID: 936 RVA: 0x00003B40 File Offset: 0x00001D40
			[Token(Token = "0x60003A8")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "6")]
			public bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x1700006F RID: 111
			// (get) Token: 0x060003A9 RID: 937 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x1700006F")]
			public T Current
			{
				[Token(Token = "0x60003A9")]
				[Address(RVA = "0xA89030", Offset = "0xA88430", VA = "0x10A89030", Slot = "4")]
				get
				{
					return null;
				}
			}

			// Token: 0x17000070 RID: 112
			// (get) Token: 0x060003AA RID: 938 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x17000070")]
			object IEnumerator.Current
			{
				[Token(Token = "0x60003AA")]
				[Address(RVA = "0x4BA5E0", Offset = "0x4B99E0", VA = "0x104BA5E0", Slot = "7")]
				get
				{
					return null;
				}
			}

			// Token: 0x060003AB RID: 939 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60003AB")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "8")]
			void IEnumerator.Reset()
			{
			}

			// Token: 0x060003AC RID: 940 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60003AC")]
			[Address(RVA = "0x4BAF50", Offset = "0x4BA350", VA = "0x104BAF50")]
			public EmptyInternalEnumerator()
			{
			}

			// Token: 0x060003AD RID: 941 RVA: 0x00002050 File Offset: 0x00000250
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x60003AD")]
			[Address(RVA = "0x4BAE90", Offset = "0x4BA290", VA = "0x104BAE90")]
			static EmptyInternalEnumerator()
			{
			}

			// Token: 0x040001C2 RID: 450
			[Token(Token = "0x40001C2")]
			public static readonly Array.EmptyInternalEnumerator<T> Value;
		}

		// Token: 0x02000081 RID: 129
		[Token(Token = "0x2000081")]
		private struct SorterObjectArray
		{
			// Token: 0x060003AE RID: 942 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60003AE")]
			[Address(RVA = "0x99ECA0", Offset = "0x99E0A0", VA = "0x1099ECA0")]
			internal SorterObjectArray(object[] keys, object[] items, IComparer comparer)
			{
			}

			// Token: 0x060003AF RID: 943 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60003AF")]
			[Address(RVA = "0x99E840", Offset = "0x99DC40", VA = "0x1099E840")]
			internal void SwapIfGreaterWithItems(int a, int b)
			{
			}

			// Token: 0x060003B0 RID: 944 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60003B0")]
			[Address(RVA = "0x99EAB0", Offset = "0x99DEB0", VA = "0x1099EAB0")]
			private void Swap(int i, int j)
			{
			}

			// Token: 0x060003B1 RID: 945 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60003B1")]
			[Address(RVA = "0x99E830", Offset = "0x99DC30", VA = "0x1099E830")]
			internal void Sort(int left, int length)
			{
			}

			// Token: 0x060003B2 RID: 946 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60003B2")]
			[Address(RVA = "0x99E570", Offset = "0x99D970", VA = "0x1099E570")]
			private void IntrospectiveSort(int left, int length)
			{
			}

			// Token: 0x060003B3 RID: 947 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60003B3")]
			[Address(RVA = "0x99E4A0", Offset = "0x99D8A0", VA = "0x1099E4A0")]
			private void IntroSort(int lo, int hi, int depthLimit)
			{
			}

			// Token: 0x060003B4 RID: 948 RVA: 0x00003B58 File Offset: 0x00001D58
			[Token(Token = "0x60003B4")]
			[Address(RVA = "0x99E6D0", Offset = "0x99DAD0", VA = "0x1099E6D0")]
			private int PickPivotAndPartition(int lo, int hi)
			{
				return 0;
			}

			// Token: 0x060003B5 RID: 949 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60003B5")]
			[Address(RVA = "0x99E240", Offset = "0x99D640", VA = "0x1099E240")]
			private void Heapsort(int lo, int hi)
			{
			}

			// Token: 0x060003B6 RID: 950 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60003B6")]
			[Address(RVA = "0x99DFC0", Offset = "0x99D3C0", VA = "0x1099DFC0")]
			private void DownHeap(int i, int n, int lo)
			{
			}

			// Token: 0x060003B7 RID: 951 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60003B7")]
			[Address(RVA = "0x99E2C0", Offset = "0x99D6C0", VA = "0x1099E2C0")]
			private void InsertionSort(int lo, int hi)
			{
			}

			// Token: 0x040001C3 RID: 451
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40001C3")]
			private object[] keys;

			// Token: 0x040001C4 RID: 452
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x40001C4")]
			private object[] items;

			// Token: 0x040001C5 RID: 453
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40001C5")]
			private IComparer comparer;
		}

		// Token: 0x02000082 RID: 130
		[Token(Token = "0x2000082")]
		private struct SorterGenericArray
		{
			// Token: 0x060003B8 RID: 952 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60003B8")]
			[Address(RVA = "0x99DF50", Offset = "0x99D350", VA = "0x1099DF50")]
			internal SorterGenericArray(Array keys, Array items, IComparer comparer)
			{
			}

			// Token: 0x060003B9 RID: 953 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60003B9")]
			[Address(RVA = "0x99DD50", Offset = "0x99D150", VA = "0x1099DD50")]
			internal void SwapIfGreaterWithItems(int a, int b)
			{
			}

			// Token: 0x060003BA RID: 954 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60003BA")]
			[Address(RVA = "0x99DE90", Offset = "0x99D290", VA = "0x1099DE90")]
			private void Swap(int i, int j)
			{
			}

			// Token: 0x060003BB RID: 955 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60003BB")]
			[Address(RVA = "0x99DD40", Offset = "0x99D140", VA = "0x1099DD40")]
			internal void Sort(int left, int length)
			{
			}

			// Token: 0x060003BC RID: 956 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60003BC")]
			[Address(RVA = "0x99DA80", Offset = "0x99CE80", VA = "0x1099DA80")]
			private void IntrospectiveSort(int left, int length)
			{
			}

			// Token: 0x060003BD RID: 957 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60003BD")]
			[Address(RVA = "0x99D9B0", Offset = "0x99CDB0", VA = "0x1099D9B0")]
			private void IntroSort(int lo, int hi, int depthLimit)
			{
			}

			// Token: 0x060003BE RID: 958 RVA: 0x00003B70 File Offset: 0x00001D70
			[Token(Token = "0x60003BE")]
			[Address(RVA = "0x99DBF0", Offset = "0x99CFF0", VA = "0x1099DBF0")]
			private int PickPivotAndPartition(int lo, int hi)
			{
				return 0;
			}

			// Token: 0x060003BF RID: 959 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60003BF")]
			[Address(RVA = "0x99D7D0", Offset = "0x99CBD0", VA = "0x1099D7D0")]
			private void Heapsort(int lo, int hi)
			{
			}

			// Token: 0x060003C0 RID: 960 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60003C0")]
			[Address(RVA = "0x99D5F0", Offset = "0x99C9F0", VA = "0x1099D5F0")]
			private void DownHeap(int i, int n, int lo)
			{
			}

			// Token: 0x060003C1 RID: 961 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60003C1")]
			[Address(RVA = "0x99D850", Offset = "0x99CC50", VA = "0x1099D850")]
			private void InsertionSort(int lo, int hi)
			{
			}

			// Token: 0x040001C6 RID: 454
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40001C6")]
			private Array keys;

			// Token: 0x040001C7 RID: 455
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x40001C7")]
			private Array items;

			// Token: 0x040001C8 RID: 456
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40001C8")]
			private IComparer comparer;
		}
	}
}
