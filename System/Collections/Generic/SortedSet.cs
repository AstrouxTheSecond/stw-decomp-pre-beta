using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Collections.Generic
{
	/// <summary>Represents a collection of objects that is maintained in sorted order.</summary>
	/// <typeparam name="T">The type of elements in the set.</typeparam>
	// Token: 0x02000242 RID: 578
	[Token(Token = "0x2000242")]
	[DebuggerTypeProxy(typeof(ICollectionDebugView<>))]
	[Attribute(Name = "DebuggerDisplayAttribute", RVA = "0x17380", Offset = "0x16780")]
	[Serializable]
	public class SortedSet<T> : ISet<T>, ICollection<T>, IEnumerable<T>, IEnumerable, ICollection, IReadOnlyCollection<T>, ISerializable, IDeserializationCallback
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.Generic.SortedSet`1" /> class.</summary>
		// Token: 0x06000E34 RID: 3636 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000E34")]
		[Address(RVA = "0xE482D0", Offset = "0xE476D0", VA = "0x10E482D0")]
		public SortedSet()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.Generic.SortedSet`1" /> class that uses a specified comparer.</summary>
		/// <param name="comparer">The default comparer to use for comparing objects.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="comparer" /> is <see langword="null" />.</exception>
		// Token: 0x06000E35 RID: 3637 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000E35")]
		[Address(RVA = "0xE48340", Offset = "0xE47740", VA = "0x10E48340")]
		public SortedSet(IComparer<T> comparer)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.Generic.SortedSet`1" /> class that contains serialized data.</summary>
		/// <param name="info">The object that contains the information that is required to serialize the <see cref="T:System.Collections.Generic.SortedSet`1" /> object.</param>
		/// <param name="context">The structure that contains the source and destination of the serialized stream associated with the <see cref="T:System.Collections.Generic.SortedSet`1" /> object.</param>
		// Token: 0x06000E36 RID: 3638 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000E36")]
		[Address(RVA = "0xE48310", Offset = "0xE47710", VA = "0x10E48310")]
		protected SortedSet(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x06000E37 RID: 3639 RVA: 0x000071D0 File Offset: 0x000053D0
		[Token(Token = "0x6000E37")]
		[Address(RVA = "0xE455D0", Offset = "0xE449D0", VA = "0x10E455D0")]
		private bool ContainsAllElements(IEnumerable<T> collection)
		{
			return default(bool);
		}

		// Token: 0x06000E38 RID: 3640 RVA: 0x000071E8 File Offset: 0x000053E8
		[Token(Token = "0x6000E38")]
		[Address(RVA = "0xE462A0", Offset = "0xE456A0", VA = "0x10E462A0", Slot = "26")]
		internal virtual bool InOrderTreeWalk(TreeWalkPredicate<T> action)
		{
			return default(bool);
		}

		// Token: 0x06000E39 RID: 3641 RVA: 0x00007200 File Offset: 0x00005400
		[Token(Token = "0x6000E39")]
		[Address(RVA = "0xE450D0", Offset = "0xE444D0", VA = "0x10E450D0", Slot = "27")]
		internal virtual bool BreadthFirstTreeWalk(TreeWalkPredicate<T> action)
		{
			return default(bool);
		}

		/// <summary>Gets the number of elements in the <see cref="T:System.Collections.Generic.SortedSet`1" />.</summary>
		/// <returns>The number of elements in the <see cref="T:System.Collections.Generic.SortedSet`1" />.</returns>
		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x06000E3A RID: 3642 RVA: 0x00007218 File Offset: 0x00005418
		[Token(Token = "0x170002F0")]
		public int Count
		{
			[Token(Token = "0x6000E3A")]
			[Address(RVA = "0xE48380", Offset = "0xE47780", VA = "0x10E48380", Slot = "23")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets the <see cref="T:System.Collections.Generic.IComparer`1" /> object that is used to order the values in the <see cref="T:System.Collections.Generic.SortedSet`1" />.</summary>
		/// <returns>The comparer that is used to order the values in the <see cref="T:System.Collections.Generic.SortedSet`1" />.</returns>
		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x06000E3B RID: 3643 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002F1")]
		public IComparer<T> Comparer
		{
			[Token(Token = "0x6000E3B")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
		}

		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x06000E3C RID: 3644 RVA: 0x00007230 File Offset: 0x00005430
		[Token(Token = "0x170002F2")]
		bool ICollection<!0>.IsReadOnly
		{
			[Token(Token = "0x6000E3C")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "12")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets an object that can be used to synchronize access to the <see cref="T:System.Collections.ICollection" />.</summary>
		/// <returns>An object that can be used to synchronize access to the <see cref="T:System.Collections.ICollection" />. In the default implementation of <see cref="T:System.Collections.Generic.Dictionary`2.KeyCollection" />, this property always returns the current instance.</returns>
		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x06000E3D RID: 3645 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002F3")]
		object ICollection.SyncRoot
		{
			[Token(Token = "0x6000E3D")]
			[Address(RVA = "0xE48210", Offset = "0xE47610", VA = "0x10E48210", Slot = "22")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000E3E RID: 3646 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000E3E")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "28")]
		internal virtual void VersionCheck()
		{
		}

		// Token: 0x06000E3F RID: 3647 RVA: 0x00007248 File Offset: 0x00005448
		[Token(Token = "0x6000E3F")]
		[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "29")]
		internal virtual bool IsWithinRange(T item)
		{
			return default(bool);
		}

		/// <summary>Adds an element to the set and returns a value that indicates if it was successfully added.</summary>
		/// <param name="item">The element to add to the set.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="item" /> is added to the set; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000E40 RID: 3648 RVA: 0x00007260 File Offset: 0x00005460
		[Token(Token = "0x6000E40")]
		[Address(RVA = "0xE450A0", Offset = "0xE444A0", VA = "0x10E450A0", Slot = "4")]
		public bool Add(T item)
		{
			return default(bool);
		}

		// Token: 0x06000E41 RID: 3649 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000E41")]
		[Address(RVA = "0xE47DF0", Offset = "0xE471F0", VA = "0x10E47DF0", Slot = "13")]
		void ICollection<!0>.Add(T item)
		{
		}

		// Token: 0x06000E42 RID: 3650 RVA: 0x00007278 File Offset: 0x00005478
		[Token(Token = "0x6000E42")]
		[Address(RVA = "0xE44E10", Offset = "0xE44210", VA = "0x10E44E10", Slot = "30")]
		internal virtual bool AddIfNotPresent(T item)
		{
			return default(bool);
		}

		/// <summary>Removes a specified item from the <see cref="T:System.Collections.Generic.SortedSet`1" />.</summary>
		/// <param name="item">The element to remove.</param>
		/// <returns>
		///   <see langword="true" /> if the element is found and successfully removed; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000E43 RID: 3651 RVA: 0x00007290 File Offset: 0x00005490
		[Token(Token = "0x6000E43")]
		[Address(RVA = "0xE479B0", Offset = "0xE46DB0", VA = "0x10E479B0", Slot = "17")]
		public bool Remove(T item)
		{
			return default(bool);
		}

		// Token: 0x06000E44 RID: 3652 RVA: 0x000072A8 File Offset: 0x000054A8
		[Token(Token = "0x6000E44")]
		[Address(RVA = "0xE45A00", Offset = "0xE44E00", VA = "0x10E45A00", Slot = "31")]
		internal virtual bool DoRemove(T item)
		{
			return default(bool);
		}

		/// <summary>Removes all elements from the set.</summary>
		// Token: 0x06000E45 RID: 3653 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000E45")]
		[Address(RVA = "0xE455B0", Offset = "0xE449B0", VA = "0x10E455B0", Slot = "32")]
		public virtual void Clear()
		{
		}

		/// <summary>Determines whether the set contains a specific element.</summary>
		/// <param name="item">The element to locate in the set.</param>
		/// <returns>
		///   <see langword="true" /> if the set contains <paramref name="item" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000E46 RID: 3654 RVA: 0x000072C0 File Offset: 0x000054C0
		[Token(Token = "0x6000E46")]
		[Address(RVA = "0xE45790", Offset = "0xE44B90", VA = "0x10E45790", Slot = "33")]
		public virtual bool Contains(T item)
		{
			return default(bool);
		}

		/// <summary>Copies the complete <see cref="T:System.Collections.Generic.SortedSet`1" /> to a compatible one-dimensional array, starting at the specified array index.</summary>
		/// <param name="array">A one-dimensional array that is the destination of the elements copied from the <see cref="T:System.Collections.Generic.SortedSet`1" />. The array must have zero-based indexing.</param>
		/// <param name="index">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		/// <exception cref="T:System.ArgumentException">The number of elements in the source array is greater than the available space from <paramref name="index" /> to the end of the destination array.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than zero.</exception>
		// Token: 0x06000E47 RID: 3655 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000E47")]
		[Address(RVA = "0xE459B0", Offset = "0xE44DB0", VA = "0x10E459B0", Slot = "16")]
		public void CopyTo(T[] array, int index)
		{
		}

		/// <summary>Copies a specified number of elements from <see cref="T:System.Collections.Generic.SortedSet`1" /> to a compatible one-dimensional array, starting at the specified array index.</summary>
		/// <param name="array">A one-dimensional array that is the destination of the elements copied from the <see cref="T:System.Collections.Generic.SortedSet`1" />. The array must have zero-based indexing.</param>
		/// <param name="index">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		/// <param name="count">The number of elements to copy.</param>
		/// <exception cref="T:System.ArgumentException">The number of elements in the source array is greater than the available space from <paramref name="index" /> to the end of the destination array.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than zero.  
		/// -or-  
		/// <paramref name="count" /> is less than zero.</exception>
		// Token: 0x06000E48 RID: 3656 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000E48")]
		[Address(RVA = "0xE457C0", Offset = "0xE44BC0", VA = "0x10E457C0")]
		public void CopyTo(T[] array, int index, int count)
		{
		}

		/// <summary>Copies the complete <see cref="T:System.Collections.Generic.SortedSet`1" /> to a compatible one-dimensional array, starting at the specified array index.</summary>
		/// <param name="array">A one-dimensional array that is the destination of the elements copied from the <see cref="T:System.Collections.Generic.SortedSet`1" />. The array must have zero-based indexing.</param>
		/// <param name="index">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		/// <exception cref="T:System.ArgumentException">The number of elements in the source array is greater than the available space from <paramref name="index" /> to the end of the destination array.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than zero.</exception>
		// Token: 0x06000E49 RID: 3657 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000E49")]
		[Address(RVA = "0xE47E90", Offset = "0xE47290", VA = "0x10E47E90", Slot = "20")]
		void ICollection.CopyTo(Array array, int index)
		{
		}

		/// <summary>Returns an enumerator that iterates through the <see cref="T:System.Collections.Generic.SortedSet`1" />.</summary>
		/// <returns>An enumerator that iterates through the <see cref="T:System.Collections.Generic.SortedSet`1" /> in sorted order.</returns>
		// Token: 0x06000E4A RID: 3658 RVA: 0x000072D8 File Offset: 0x000054D8
		[Token(Token = "0x6000E4A")]
		[Address(RVA = "0xE45EF0", Offset = "0xE452F0", VA = "0x10E45EF0")]
		public SortedSet<T>.Enumerator GetEnumerator()
		{
			return default(SortedSet<T>.Enumerator);
		}

		// Token: 0x06000E4B RID: 3659 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E4B")]
		[Address(RVA = "0xE47E20", Offset = "0xE47220", VA = "0x10E47E20", Slot = "18")]
		IEnumerator<T> IEnumerable<!0>.GetEnumerator()
		{
			return null;
		}

		/// <summary>Returns an enumerator that iterates through a collection.</summary>
		/// <returns>An enumerator that can be used to iterate through the collection.</returns>
		// Token: 0x06000E4C RID: 3660 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E4C")]
		[Address(RVA = "0xE47E20", Offset = "0xE47220", VA = "0x10E47E20", Slot = "19")]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		// Token: 0x06000E4D RID: 3661 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000E4D")]
		[Address(RVA = "0xE46420", Offset = "0xE45820", VA = "0x10E46420")]
		private void InsertionBalance(SortedSet<T>.Node current, ref SortedSet<T>.Node parent, SortedSet<T>.Node grandParent, SortedSet<T>.Node greatGrandParent)
		{
		}

		// Token: 0x06000E4E RID: 3662 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000E4E")]
		[Address(RVA = "0xE479E0", Offset = "0xE46DE0", VA = "0x10E479E0")]
		private void ReplaceChildOrRoot(SortedSet<T>.Node parent, SortedSet<T>.Node child, SortedSet<T>.Node newChild)
		{
		}

		// Token: 0x06000E4F RID: 3663 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000E4F")]
		[Address(RVA = "0xE47A20", Offset = "0xE46E20", VA = "0x10E47A20")]
		private void ReplaceNode(SortedSet<T>.Node match, SortedSet<T>.Node parentOfMatch, SortedSet<T>.Node successor, SortedSet<T>.Node parentOfSuccessor)
		{
		}

		// Token: 0x06000E50 RID: 3664 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E50")]
		[Address(RVA = "0xE45D50", Offset = "0xE45150", VA = "0x10E45D50", Slot = "34")]
		internal virtual SortedSet<T>.Node FindNode(T item)
		{
			return null;
		}

		// Token: 0x06000E51 RID: 3665 RVA: 0x000072F0 File Offset: 0x000054F0
		[Token(Token = "0x6000E51")]
		[Address(RVA = "0xE46530", Offset = "0xE45930", VA = "0x10E46530", Slot = "35")]
		internal virtual int InternalIndexOf(T item)
		{
			return 0;
		}

		// Token: 0x06000E52 RID: 3666 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E52")]
		[Address(RVA = "0xE45E00", Offset = "0xE45200", VA = "0x10E45E00")]
		internal SortedSet<T>.Node FindRange(T from, T to, bool lowerBoundActive, bool upperBoundActive)
		{
			return null;
		}

		// Token: 0x06000E53 RID: 3667 RVA: 0x00007308 File Offset: 0x00005508
		[Token(Token = "0x6000E53")]
		[Address(RVA = "0xE461F0", Offset = "0xE455F0", VA = "0x10E461F0")]
		private bool HasEqualComparer(SortedSet<T> other)
		{
			return default(bool);
		}

		/// <summary>Determines whether a <see cref="T:System.Collections.Generic.SortedSet`1" /> object is a subset of the specified collection.</summary>
		/// <param name="other">The collection to compare to the current <see cref="T:System.Collections.Generic.SortedSet`1" /> object.</param>
		/// <returns>
		///   <see langword="true" /> if the current <see cref="T:System.Collections.Generic.SortedSet`1" /> object is a subset of <paramref name="other" />; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="other" /> is <see langword="null" />.</exception>
		// Token: 0x06000E54 RID: 3668 RVA: 0x00007320 File Offset: 0x00005520
		[Token(Token = "0x6000E54")]
		[Address(RVA = "0xE46E30", Offset = "0xE46230", VA = "0x10E46E30", Slot = "5")]
		public bool IsSubsetOf(IEnumerable<T> other)
		{
			return default(bool);
		}

		// Token: 0x06000E55 RID: 3669 RVA: 0x00007338 File Offset: 0x00005538
		[Token(Token = "0x6000E55")]
		[Address(RVA = "0xE46BA0", Offset = "0xE45FA0", VA = "0x10E46BA0")]
		private bool IsSubsetOfSortedSetWithSameComparer(SortedSet<T> asSorted)
		{
			return default(bool);
		}

		/// <summary>Determines whether a <see cref="T:System.Collections.Generic.SortedSet`1" /> object is a proper subset of the specified collection.</summary>
		/// <param name="other">The collection to compare to the current <see cref="T:System.Collections.Generic.SortedSet`1" /> object.</param>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Collections.Generic.SortedSet`1" /> object is a proper subset of <paramref name="other" />; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="other" /> is <see langword="null" />.</exception>
		// Token: 0x06000E56 RID: 3670 RVA: 0x00007350 File Offset: 0x00005550
		[Token(Token = "0x6000E56")]
		[Address(RVA = "0xE46610", Offset = "0xE45A10", VA = "0x10E46610", Slot = "8")]
		public bool IsProperSubsetOf(IEnumerable<T> other)
		{
			return default(bool);
		}

		/// <summary>Determines whether a <see cref="T:System.Collections.Generic.SortedSet`1" /> object is a superset of the specified collection.</summary>
		/// <param name="other">The collection to compare to the current <see cref="T:System.Collections.Generic.SortedSet`1" /> object.</param>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Collections.Generic.SortedSet`1" /> object is a superset of <paramref name="other" />; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="other" /> is <see langword="null" />.</exception>
		// Token: 0x06000E57 RID: 3671 RVA: 0x00007368 File Offset: 0x00005568
		[Token(Token = "0x6000E57")]
		[Address(RVA = "0xE46FA0", Offset = "0xE463A0", VA = "0x10E46FA0", Slot = "6")]
		public bool IsSupersetOf(IEnumerable<T> other)
		{
			return default(bool);
		}

		/// <summary>Determines whether a <see cref="T:System.Collections.Generic.SortedSet`1" /> object is a proper superset of the specified collection.</summary>
		/// <param name="other">The collection to compare to the current <see cref="T:System.Collections.Generic.SortedSet`1" /> object.</param>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Collections.Generic.SortedSet`1" /> object is a proper superset of <paramref name="other" />; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="other" /> is <see langword="null" />.</exception>
		// Token: 0x06000E58 RID: 3672 RVA: 0x00007380 File Offset: 0x00005580
		[Token(Token = "0x6000E58")]
		[Address(RVA = "0xE467D0", Offset = "0xE45BD0", VA = "0x10E467D0", Slot = "7")]
		public bool IsProperSupersetOf(IEnumerable<T> other)
		{
			return default(bool);
		}

		/// <summary>Determines whether the current <see cref="T:System.Collections.Generic.SortedSet`1" /> object and the specified collection contain the same elements.</summary>
		/// <param name="other">The collection to compare to the current <see cref="T:System.Collections.Generic.SortedSet`1" /> object.</param>
		/// <returns>
		///   <see langword="true" /> if the current <see cref="T:System.Collections.Generic.SortedSet`1" /> object is equal to <paramref name="other" />; otherwise, false.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="other" /> is <see langword="null" />.</exception>
		// Token: 0x06000E59 RID: 3673 RVA: 0x00007398 File Offset: 0x00005598
		[Token(Token = "0x6000E59")]
		[Address(RVA = "0xE47B80", Offset = "0xE46F80", VA = "0x10E47B80", Slot = "10")]
		public bool SetEquals(IEnumerable<T> other)
		{
			return default(bool);
		}

		/// <summary>Determines whether the current <see cref="T:System.Collections.Generic.SortedSet`1" /> object and a specified collection share common elements.</summary>
		/// <param name="other">The collection to compare to the current <see cref="T:System.Collections.Generic.SortedSet`1" /> object.</param>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Collections.Generic.SortedSet`1" /> object and <paramref name="other" /> share at least one common element; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="other" /> is <see langword="null" />.</exception>
		// Token: 0x06000E5A RID: 3674 RVA: 0x000073B0 File Offset: 0x000055B0
		[Token(Token = "0x6000E5A")]
		[Address(RVA = "0xE475B0", Offset = "0xE469B0", VA = "0x10E475B0", Slot = "9")]
		public bool Overlaps(IEnumerable<T> other)
		{
			return default(bool);
		}

		// Token: 0x06000E5B RID: 3675 RVA: 0x000073C8 File Offset: 0x000055C8
		[Token(Token = "0x6000E5B")]
		[Address(RVA = "0xE45230", Offset = "0xE44630", VA = "0x10E45230")]
		private SortedSet<T>.ElementCount CheckUniqueAndUnfoundElements(IEnumerable<T> other, bool returnIfUnfound)
		{
			return default(SortedSet<T>.ElementCount);
		}

		/// <summary>Gets the minimum value in the <see cref="T:System.Collections.Generic.SortedSet`1" />, as defined by the comparer.</summary>
		/// <returns>The minimum value in the set.</returns>
		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x06000E5C RID: 3676 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002F4")]
		public T Min
		{
			[Token(Token = "0x6000E5C")]
			[Address(RVA = "0xE484C0", Offset = "0xE478C0", VA = "0x10E484C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x06000E5D RID: 3677 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002F5")]
		internal virtual T MinInternal
		{
			[Token(Token = "0x6000E5D")]
			[Address(RVA = "0xE48450", Offset = "0xE47850", VA = "0x10E48450", Slot = "36")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the maximum value in the <see cref="T:System.Collections.Generic.SortedSet`1" />, as defined by the comparer.</summary>
		/// <returns>The maximum value in the set.</returns>
		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x06000E5E RID: 3678 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002F6")]
		public T Max
		{
			[Token(Token = "0x6000E5E")]
			[Address(RVA = "0xE48420", Offset = "0xE47820", VA = "0x10E48420")]
			get
			{
				return null;
			}
		}

		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x06000E5F RID: 3679 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002F7")]
		internal virtual T MaxInternal
		{
			[Token(Token = "0x6000E5F")]
			[Address(RVA = "0xE483B0", Offset = "0xE477B0", VA = "0x10E483B0", Slot = "37")]
			get
			{
				return null;
			}
		}

		/// <summary>Returns a view of a subset in a <see cref="T:System.Collections.Generic.SortedSet`1" />.</summary>
		/// <param name="lowerValue">The lowest desired value in the view.</param>
		/// <param name="upperValue">The highest desired value in the view.</param>
		/// <returns>A subset view that contains only the values in the specified range.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="lowerValue" /> is more than <paramref name="upperValue" /> according to the comparer.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">A tried operation on the view was outside the range specified by <paramref name="lowerValue" /> and <paramref name="upperValue" />.</exception>
		// Token: 0x06000E60 RID: 3680 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E60")]
		[Address(RVA = "0xE460E0", Offset = "0xE454E0", VA = "0x10E460E0", Slot = "38")]
		public virtual SortedSet<T> GetViewBetween(T lowerValue, T upperValue)
		{
			return null;
		}

		/// <summary>Implements the <see cref="T:System.Runtime.Serialization.ISerializable" /> interface, and returns the data that you need to serialize the <see cref="T:System.Collections.Generic.SortedSet`1" /> instance.</summary>
		/// <param name="info">A <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object that contains the information that is required to serialize the <see cref="T:System.Collections.Generic.SortedSet`1" /> instance.</param>
		/// <param name="context">A <see cref="T:System.Runtime.Serialization.StreamingContext" /> structure that contains the source and destination of the serialized stream associated with the <see cref="T:System.Collections.Generic.SortedSet`1" /> instance.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="info" /> is <see langword="null" />.</exception>
		// Token: 0x06000E61 RID: 3681 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000E61")]
		[Address(RVA = "0xE482A0", Offset = "0xE476A0", VA = "0x10E482A0", Slot = "24")]
		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Implements the <see cref="T:System.Runtime.Serialization.ISerializable" /> interface and returns the data that you must have to serialize a <see cref="T:System.Collections.Generic.SortedSet`1" /> object.</summary>
		/// <param name="info">A <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object that contains the information that is required to serialize the <see cref="T:System.Collections.Generic.SortedSet`1" /> object.</param>
		/// <param name="context">A <see cref="T:System.Runtime.Serialization.StreamingContext" /> structure that contains the source and destination of the serialized stream associated with the <see cref="T:System.Collections.Generic.SortedSet`1" /> object.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="info" /> is <see langword="null" />.</exception>
		// Token: 0x06000E62 RID: 3682 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000E62")]
		[Address(RVA = "0xE45F50", Offset = "0xE45350", VA = "0x10E45F50", Slot = "39")]
		protected virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Implements the <see cref="T:System.Runtime.Serialization.IDeserializationCallback" /> interface, and raises the deserialization event when the deserialization is completed.</summary>
		/// <param name="sender">The source of the deserialization event.</param>
		/// <exception cref="T:System.Runtime.Serialization.SerializationException">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object associated with the current <see cref="T:System.Collections.Generic.SortedSet`1" /> instance is invalid.</exception>
		// Token: 0x06000E63 RID: 3683 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000E63")]
		[Address(RVA = "0xE48270", Offset = "0xE47670", VA = "0x10E48270", Slot = "25")]
		void IDeserializationCallback.OnDeserialization(object sender)
		{
		}

		/// <summary>Implements the <see cref="T:System.Runtime.Serialization.ISerializable" /> interface, and raises the deserialization event when the deserialization is completed.</summary>
		/// <param name="sender">The source of the deserialization event.</param>
		/// <exception cref="T:System.Runtime.Serialization.SerializationException">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object associated with the current <see cref="T:System.Collections.Generic.SortedSet`1" /> object is invalid.</exception>
		// Token: 0x06000E64 RID: 3684 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000E64")]
		[Address(RVA = "0xE47350", Offset = "0xE46750", VA = "0x10E47350", Slot = "40")]
		protected virtual void OnDeserialization(object sender)
		{
		}

		// Token: 0x06000E65 RID: 3685 RVA: 0x000073E0 File Offset: 0x000055E0
		[Token(Token = "0x6000E65")]
		[Address(RVA = "0xE47330", Offset = "0xE46730", VA = "0x10E47330")]
		private static int Log2(int value)
		{
			return 0;
		}

		// Token: 0x040009F7 RID: 2551
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40009F7")]
		private SortedSet<T>.Node root;

		// Token: 0x040009F8 RID: 2552
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40009F8")]
		private IComparer<T> comparer;

		// Token: 0x040009F9 RID: 2553
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40009F9")]
		private int count;

		// Token: 0x040009FA RID: 2554
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40009FA")]
		private int version;

		// Token: 0x040009FB RID: 2555
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40009FB")]
		[NonSerialized]
		private object _syncRoot;

		// Token: 0x040009FC RID: 2556
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40009FC")]
		private SerializationInfo siInfo;

		// Token: 0x02000243 RID: 579
		[Token(Token = "0x2000243")]
		[Serializable]
		internal sealed class TreeSubSet : SortedSet<T>, ISerializable, IDeserializationCallback
		{
			// Token: 0x06000E66 RID: 3686 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000E66")]
			[Address(RVA = "0xE4A570", Offset = "0xE49970", VA = "0x10E4A570")]
			public TreeSubSet(SortedSet<T> Underlying, T Min, T Max, bool lowerBoundActive, bool upperBoundActive)
			{
			}

			// Token: 0x06000E67 RID: 3687 RVA: 0x000073F8 File Offset: 0x000055F8
			[Token(Token = "0x6000E67")]
			[Address(RVA = "0xE49580", Offset = "0xE48980", VA = "0x10E49580", Slot = "30")]
			internal override bool AddIfNotPresent(T item)
			{
				return default(bool);
			}

			// Token: 0x06000E68 RID: 3688 RVA: 0x00007410 File Offset: 0x00005610
			[Token(Token = "0x6000E68")]
			[Address(RVA = "0xE49A80", Offset = "0xE48E80", VA = "0x10E49A80", Slot = "33")]
			public override bool Contains(T item)
			{
				return default(bool);
			}

			// Token: 0x06000E69 RID: 3689 RVA: 0x00007428 File Offset: 0x00005628
			[Token(Token = "0x6000E69")]
			[Address(RVA = "0xE49AC0", Offset = "0xE48EC0", VA = "0x10E49AC0", Slot = "31")]
			internal override bool DoRemove(T item)
			{
				return default(bool);
			}

			// Token: 0x06000E6A RID: 3690 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000E6A")]
			[Address(RVA = "0xE498D0", Offset = "0xE48CD0", VA = "0x10E498D0", Slot = "32")]
			public override void Clear()
			{
			}

			// Token: 0x06000E6B RID: 3691 RVA: 0x00007440 File Offset: 0x00005640
			[Token(Token = "0x6000E6B")]
			[Address(RVA = "0xE4A300", Offset = "0xE49700", VA = "0x10E4A300", Slot = "29")]
			internal override bool IsWithinRange(T item)
			{
				return default(bool);
			}

			// Token: 0x170002F8 RID: 760
			// (get) Token: 0x06000E6C RID: 3692 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170002F8")]
			internal override T MinInternal
			{
				[Token(Token = "0x6000E6C")]
				[Address(RVA = "0xE4A710", Offset = "0xE49B10", VA = "0x10E4A710", Slot = "36")]
				get
				{
					return null;
				}
			}

			// Token: 0x170002F9 RID: 761
			// (get) Token: 0x06000E6D RID: 3693 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170002F9")]
			internal override T MaxInternal
			{
				[Token(Token = "0x6000E6D")]
				[Address(RVA = "0xE4A620", Offset = "0xE49A20", VA = "0x10E4A620", Slot = "37")]
				get
				{
					return null;
				}
			}

			// Token: 0x06000E6E RID: 3694 RVA: 0x00007458 File Offset: 0x00005658
			[Token(Token = "0x6000E6E")]
			[Address(RVA = "0xE49D80", Offset = "0xE49180", VA = "0x10E49D80", Slot = "26")]
			internal override bool InOrderTreeWalk(TreeWalkPredicate<T> action)
			{
				return default(bool);
			}

			// Token: 0x06000E6F RID: 3695 RVA: 0x00007470 File Offset: 0x00005670
			[Token(Token = "0x6000E6F")]
			[Address(RVA = "0xE49630", Offset = "0xE48A30", VA = "0x10E49630", Slot = "27")]
			internal override bool BreadthFirstTreeWalk(TreeWalkPredicate<T> action)
			{
				return default(bool);
			}

			// Token: 0x06000E70 RID: 3696 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000E70")]
			[Address(RVA = "0xE49B30", Offset = "0xE48F30", VA = "0x10E49B30", Slot = "34")]
			internal override SortedSet<T>.Node FindNode(T item)
			{
				return null;
			}

			// Token: 0x06000E71 RID: 3697 RVA: 0x00007488 File Offset: 0x00005688
			[Token(Token = "0x6000E71")]
			[Address(RVA = "0xE4A090", Offset = "0xE49490", VA = "0x10E4A090", Slot = "35")]
			internal override int InternalIndexOf(T item)
			{
				return 0;
			}

			// Token: 0x06000E72 RID: 3698 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000E72")]
			[Address(RVA = "0x873840", Offset = "0x872C40", VA = "0x10873840", Slot = "28")]
			internal override void VersionCheck()
			{
			}

			// Token: 0x06000E73 RID: 3699 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000E73")]
			[Address(RVA = "0xE4A4A0", Offset = "0xE498A0", VA = "0x10E4A4A0")]
			private void VersionCheckImpl()
			{
			}

			// Token: 0x06000E74 RID: 3700 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000E74")]
			[Address(RVA = "0xE49BE0", Offset = "0xE48FE0", VA = "0x10E49BE0", Slot = "38")]
			public override SortedSet<T> GetViewBetween(T lowerValue, T upperValue)
			{
				return null;
			}

			// Token: 0x06000E75 RID: 3701 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000E75")]
			[Address(RVA = "0xE482A0", Offset = "0xE476A0", VA = "0x10E482A0", Slot = "24")]
			void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
			{
			}

			// Token: 0x06000E76 RID: 3702 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000E76")]
			[Address(RVA = "0xE49B90", Offset = "0xE48F90", VA = "0x10E49B90", Slot = "39")]
			protected override void GetObjectData(SerializationInfo info, StreamingContext context)
			{
			}

			// Token: 0x06000E77 RID: 3703 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000E77")]
			[Address(RVA = "0xE4A440", Offset = "0xE49840", VA = "0x10E4A440", Slot = "25")]
			void IDeserializationCallback.OnDeserialization(object sender)
			{
			}

			// Token: 0x06000E78 RID: 3704 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000E78")]
			[Address(RVA = "0xE4A3F0", Offset = "0xE497F0", VA = "0x10E4A3F0", Slot = "40")]
			protected override void OnDeserialization(object sender)
			{
			}

			// Token: 0x06000E79 RID: 3705 RVA: 0x000074A0 File Offset: 0x000056A0
			[Token(Token = "0x6000E79")]
			[Address(RVA = "0xE4A490", Offset = "0xE49890", VA = "0x10E4A490")]
			[CompilerGenerated]
			private bool <VersionCheckImpl>b__20_0(SortedSet<T>.Node n)
			{
				return default(bool);
			}

			// Token: 0x040009FD RID: 2557
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40009FD")]
			private SortedSet<T> _underlying;

			// Token: 0x040009FE RID: 2558
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40009FE")]
			private T _min;

			// Token: 0x040009FF RID: 2559
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40009FF")]
			private T _max;

			// Token: 0x04000A00 RID: 2560
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000A00")]
			private bool _lBoundActive;

			// Token: 0x04000A01 RID: 2561
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000A01")]
			private bool _uBoundActive;

			// Token: 0x02000244 RID: 580
			[Token(Token = "0x2000244")]
			[CompilerGenerated]
			private sealed class <>c__DisplayClass9_0
			{
				// Token: 0x06000E7A RID: 3706 RVA: 0x00002053 File Offset: 0x00000253
				[Token(Token = "0x6000E7A")]
				[Address(RVA = "0x4BAF50", Offset = "0x4BA350", VA = "0x104BAF50")]
				public <>c__DisplayClass9_0()
				{
				}

				// Token: 0x06000E7B RID: 3707 RVA: 0x000074B8 File Offset: 0x000056B8
				[Token(Token = "0x6000E7B")]
				[Address(RVA = "0xE4A8F0", Offset = "0xE49CF0", VA = "0x10E4A8F0")]
				internal bool <Clear>b__0(SortedSet<T>.Node n)
				{
					return default(bool);
				}

				// Token: 0x04000A02 RID: 2562
				[FieldOffset(Offset = "0x0")]
				[Token(Token = "0x4000A02")]
				public List<T> toRemove;
			}
		}

		// Token: 0x02000245 RID: 581
		[Token(Token = "0x2000245")]
		[Serializable]
		internal sealed class Node
		{
			// Token: 0x06000E7C RID: 3708 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000E7C")]
			[Address(RVA = "0xE41CE0", Offset = "0xE410E0", VA = "0x10E41CE0")]
			public Node(T item, NodeColor color)
			{
			}

			// Token: 0x06000E7D RID: 3709 RVA: 0x000074D0 File Offset: 0x000056D0
			[Token(Token = "0x6000E7D")]
			[Address(RVA = "0xE41710", Offset = "0xE40B10", VA = "0x10E41710")]
			public static bool IsNonNullRed(SortedSet<T>.Node node)
			{
				return default(bool);
			}

			// Token: 0x06000E7E RID: 3710 RVA: 0x000074E8 File Offset: 0x000056E8
			[Token(Token = "0x6000E7E")]
			[Address(RVA = "0xE41770", Offset = "0xE40B70", VA = "0x10E41770")]
			public static bool IsNullOrBlack(SortedSet<T>.Node node)
			{
				return default(bool);
			}

			// Token: 0x170002FA RID: 762
			// (get) Token: 0x06000E7F RID: 3711 RVA: 0x00002050 File Offset: 0x00000250
			// (set) Token: 0x06000E80 RID: 3712 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x170002FA")]
			public T Item
			{
				[Token(Token = "0x6000E7F")]
				[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
				[CompilerGenerated]
				get
				{
					return null;
				}
				[Token(Token = "0x6000E80")]
				[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
				[CompilerGenerated]
				set
				{
				}
			}

			// Token: 0x170002FB RID: 763
			// (get) Token: 0x06000E81 RID: 3713 RVA: 0x00002050 File Offset: 0x00000250
			// (set) Token: 0x06000E82 RID: 3714 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x170002FB")]
			public SortedSet<T>.Node Left
			{
				[Token(Token = "0x6000E81")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
				[CompilerGenerated]
				get
				{
					return null;
				}
				[Token(Token = "0x6000E82")]
				[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
				[CompilerGenerated]
				set
				{
				}
			}

			// Token: 0x170002FC RID: 764
			// (get) Token: 0x06000E83 RID: 3715 RVA: 0x00002050 File Offset: 0x00000250
			// (set) Token: 0x06000E84 RID: 3716 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x170002FC")]
			public SortedSet<T>.Node Right
			{
				[Token(Token = "0x6000E83")]
				[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
				[CompilerGenerated]
				get
				{
					return null;
				}
				[Token(Token = "0x6000E84")]
				[Address(RVA = "0x1AC4F0", Offset = "0x1AB8F0", VA = "0x101AC4F0")]
				[CompilerGenerated]
				set
				{
				}
			}

			// Token: 0x170002FD RID: 765
			// (get) Token: 0x06000E85 RID: 3717 RVA: 0x00007500 File Offset: 0x00005700
			// (set) Token: 0x06000E86 RID: 3718 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x170002FD")]
			public NodeColor Color
			{
				[Token(Token = "0x6000E85")]
				[Address(RVA = "0x29FC70", Offset = "0x29F070", VA = "0x1029FC70")]
				[CompilerGenerated]
				get
				{
					return NodeColor.Black;
				}
				[Token(Token = "0x6000E86")]
				[Address(RVA = "0x366740", Offset = "0x365B40", VA = "0x10366740")]
				[CompilerGenerated]
				set
				{
				}
			}

			// Token: 0x170002FE RID: 766
			// (get) Token: 0x06000E87 RID: 3719 RVA: 0x00007518 File Offset: 0x00005718
			[Token(Token = "0x170002FE")]
			public bool IsBlack
			{
				[Token(Token = "0x6000E87")]
				[Address(RVA = "0xE41E20", Offset = "0xE41220", VA = "0x10E41E20")]
				get
				{
					return default(bool);
				}
			}

			// Token: 0x170002FF RID: 767
			// (get) Token: 0x06000E88 RID: 3720 RVA: 0x00007530 File Offset: 0x00005730
			[Token(Token = "0x170002FF")]
			public bool IsRed
			{
				[Token(Token = "0x6000E88")]
				[Address(RVA = "0xE41E50", Offset = "0xE41250", VA = "0x10E41E50")]
				get
				{
					return default(bool);
				}
			}

			// Token: 0x17000300 RID: 768
			// (get) Token: 0x06000E89 RID: 3721 RVA: 0x00007548 File Offset: 0x00005748
			[Token(Token = "0x17000300")]
			public bool Is2Node
			{
				[Token(Token = "0x6000E89")]
				[Address(RVA = "0xE41D30", Offset = "0xE41130", VA = "0x10E41D30")]
				get
				{
					return default(bool);
				}
			}

			// Token: 0x17000301 RID: 769
			// (get) Token: 0x06000E8A RID: 3722 RVA: 0x00007560 File Offset: 0x00005760
			[Token(Token = "0x17000301")]
			public bool Is4Node
			{
				[Token(Token = "0x6000E8A")]
				[Address(RVA = "0xE41DB0", Offset = "0xE411B0", VA = "0x10E41DB0")]
				get
				{
					return default(bool);
				}
			}

			// Token: 0x06000E8B RID: 3723 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000E8B")]
			[Address(RVA = "0xE415E0", Offset = "0xE409E0", VA = "0x10E415E0")]
			public void ColorBlack()
			{
			}

			// Token: 0x06000E8C RID: 3724 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000E8C")]
			[Address(RVA = "0xE41610", Offset = "0xE40A10", VA = "0x10E41610")]
			public void ColorRed()
			{
			}

			// Token: 0x06000E8D RID: 3725 RVA: 0x00007578 File Offset: 0x00005778
			[Token(Token = "0x6000E8D")]
			[Address(RVA = "0xE41640", Offset = "0xE40A40", VA = "0x10E41640")]
			public TreeRotation GetRotation(SortedSet<T>.Node current, SortedSet<T>.Node sibling)
			{
				return TreeRotation.Left;
			}

			// Token: 0x06000E8E RID: 3726 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000E8E")]
			[Address(RVA = "0xE416B0", Offset = "0xE40AB0", VA = "0x10E416B0")]
			public SortedSet<T>.Node GetSibling(SortedSet<T>.Node node)
			{
				return null;
			}

			// Token: 0x06000E8F RID: 3727 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000E8F")]
			[Address(RVA = "0xE41C60", Offset = "0xE41060", VA = "0x10E41C60")]
			public void Split4Node()
			{
			}

			// Token: 0x06000E90 RID: 3728 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000E90")]
			[Address(RVA = "0xE41B10", Offset = "0xE40F10", VA = "0x10E41B10")]
			public SortedSet<T>.Node Rotate(TreeRotation rotation)
			{
				return null;
			}

			// Token: 0x06000E91 RID: 3729 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000E91")]
			[Address(RVA = "0xE41970", Offset = "0xE40D70", VA = "0x10E41970")]
			public SortedSet<T>.Node RotateLeft()
			{
				return null;
			}

			// Token: 0x06000E92 RID: 3730 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000E92")]
			[Address(RVA = "0xE418B0", Offset = "0xE40CB0", VA = "0x10E418B0")]
			public SortedSet<T>.Node RotateLeftRight()
			{
				return null;
			}

			// Token: 0x06000E93 RID: 3731 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000E93")]
			[Address(RVA = "0xE41AA0", Offset = "0xE40EA0", VA = "0x10E41AA0")]
			public SortedSet<T>.Node RotateRight()
			{
				return null;
			}

			// Token: 0x06000E94 RID: 3732 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000E94")]
			[Address(RVA = "0xE419E0", Offset = "0xE40DE0", VA = "0x10E419E0")]
			public SortedSet<T>.Node RotateRightLeft()
			{
				return null;
			}

			// Token: 0x06000E95 RID: 3733 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000E95")]
			[Address(RVA = "0xE417D0", Offset = "0xE40BD0", VA = "0x10E417D0")]
			public void Merge2Nodes()
			{
			}

			// Token: 0x06000E96 RID: 3734 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000E96")]
			[Address(RVA = "0xE41850", Offset = "0xE40C50", VA = "0x10E41850")]
			public void ReplaceChild(SortedSet<T>.Node child, SortedSet<T>.Node newChild)
			{
			}

			// Token: 0x04000A03 RID: 2563
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000A03")]
			[CompilerGenerated]
			private T <Item>k__BackingField;

			// Token: 0x04000A04 RID: 2564
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000A04")]
			[CompilerGenerated]
			private SortedSet<T>.Node <Left>k__BackingField;

			// Token: 0x04000A05 RID: 2565
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000A05")]
			[CompilerGenerated]
			private SortedSet<T>.Node <Right>k__BackingField;

			// Token: 0x04000A06 RID: 2566
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000A06")]
			[CompilerGenerated]
			private NodeColor <Color>k__BackingField;
		}

		/// <summary>Enumerates the elements of a <see cref="T:System.Collections.Generic.SortedSet`1" /> object.</summary>
		/// <typeparam name="T" />
		// Token: 0x02000246 RID: 582
		[Token(Token = "0x2000246")]
		[Serializable]
		public struct Enumerator : IEnumerator<T>, IDisposable, IEnumerator, ISerializable, IDeserializationCallback
		{
			// Token: 0x06000E97 RID: 3735 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000E97")]
			[Address(RVA = "0xE40770", Offset = "0xE3FB70", VA = "0x10E40770")]
			internal Enumerator(SortedSet<T> set)
			{
			}

			// Token: 0x06000E98 RID: 3736 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000E98")]
			[Address(RVA = "0xE407E0", Offset = "0xE3FBE0", VA = "0x10E407E0")]
			internal Enumerator(SortedSet<T> set, bool reverse)
			{
			}

			/// <summary>Implements the <see cref="T:System.Runtime.Serialization.ISerializable" /> interface and returns the data needed to serialize the <see cref="T:System.Collections.Generic.SortedSet`1" /> instance.</summary>
			/// <param name="info">A <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object that contains the information required to serialize the <see cref="T:System.Collections.Generic.SortedSet`1" /> instance.</param>
			/// <param name="context">A <see cref="T:System.Runtime.Serialization.StreamingContext" /> object that contains the source and destination of the serialized stream associated with the <see cref="T:System.Collections.Generic.SortedSet`1" /> instance.</param>
			/// <exception cref="T:System.ArgumentNullException">
			///   <paramref name="info" /> is <see langword="null" />.</exception>
			// Token: 0x06000E99 RID: 3737 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000E99")]
			[Address(RVA = "0xE404E0", Offset = "0xE3F8E0", VA = "0x10E404E0", Slot = "9")]
			void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
			{
			}

			/// <summary>Implements the <see cref="T:System.Runtime.Serialization.ISerializable" /> interface and raises the deserialization event when the deserialization is complete.</summary>
			/// <param name="sender">The source of the deserialization event.</param>
			/// <exception cref="T:System.Runtime.Serialization.SerializationException">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object associated with the current <see cref="T:System.Collections.Generic.SortedSet`1" /> instance is invalid.</exception>
			// Token: 0x06000E9A RID: 3738 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000E9A")]
			[Address(RVA = "0xE40490", Offset = "0xE3F890", VA = "0x10E40490", Slot = "10")]
			void IDeserializationCallback.OnDeserialization(object sender)
			{
			}

			// Token: 0x06000E9B RID: 3739 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000E9B")]
			[Address(RVA = "0xE3F7A0", Offset = "0xE3EBA0", VA = "0x10E3F7A0")]
			private void Initialize()
			{
			}

			/// <summary>Advances the enumerator to the next element of the <see cref="T:System.Collections.Generic.SortedSet`1" /> collection.</summary>
			/// <returns>
			///   <see langword="true" /> if the enumerator was successfully advanced to the next element; <see langword="false" /> if the enumerator has passed the end of the collection.</returns>
			/// <exception cref="T:System.InvalidOperationException">The collection was modified after the enumerator was created.</exception>
			// Token: 0x06000E9C RID: 3740 RVA: 0x00007590 File Offset: 0x00005790
			[Token(Token = "0x6000E9C")]
			[Address(RVA = "0xE3F960", Offset = "0xE3ED60", VA = "0x10E3F960", Slot = "6")]
			public bool MoveNext()
			{
				return default(bool);
			}

			/// <summary>Releases all resources used by the <see cref="T:System.Collections.Generic.SortedSet`1.Enumerator" />.</summary>
			// Token: 0x06000E9D RID: 3741 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000E9D")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
			public void Dispose()
			{
			}

			/// <summary>Gets the element at the current position of the enumerator.</summary>
			/// <returns>The element in the collection at the current position of the enumerator.</returns>
			// Token: 0x17000302 RID: 770
			// (get) Token: 0x06000E9E RID: 3742 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000302")]
			public T Current
			{
				[Token(Token = "0x6000E9E")]
				[Address(RVA = "0xE40A20", Offset = "0xE3FE20", VA = "0x10E40A20", Slot = "4")]
				get
				{
					return null;
				}
			}

			/// <summary>Gets the element at the current position of the enumerator.</summary>
			/// <returns>The element in the collection at the current position of the enumerator.</returns>
			/// <exception cref="T:System.InvalidOperationException">The enumerator is positioned before the first element of the collection or after the last element.</exception>
			// Token: 0x17000303 RID: 771
			// (get) Token: 0x06000E9F RID: 3743 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000303")]
			object IEnumerator.Current
			{
				[Token(Token = "0x6000E9F")]
				[Address(RVA = "0xE403E0", Offset = "0xE3F7E0", VA = "0x10E403E0", Slot = "7")]
				get
				{
					return null;
				}
			}

			// Token: 0x06000EA0 RID: 3744 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000EA0")]
			[Address(RVA = "0xE3FFB0", Offset = "0xE3F3B0", VA = "0x10E3FFB0")]
			internal void Reset()
			{
			}

			/// <summary>Sets the enumerator to its initial position, which is before the first element in the collection.</summary>
			/// <exception cref="T:System.InvalidOperationException">The collection was modified after the enumerator was created.</exception>
			// Token: 0x06000EA1 RID: 3745 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000EA1")]
			[Address(RVA = "0xE40220", Offset = "0xE3F620", VA = "0x10E40220", Slot = "8")]
			void IEnumerator.Reset()
			{
			}

			// Token: 0x06000EA2 RID: 3746 RVA: 0x00002053 File Offset: 0x00000253
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x6000EA2")]
			[Address(RVA = "0xE40680", Offset = "0xE3FA80", VA = "0x10E40680")]
			static Enumerator()
			{
			}

			// Token: 0x04000A07 RID: 2567
			[Token(Token = "0x4000A07")]
			private static readonly SortedSet<T>.Node s_dummyNode;

			// Token: 0x04000A08 RID: 2568
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000A08")]
			private SortedSet<T> _tree;

			// Token: 0x04000A09 RID: 2569
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000A09")]
			private int _version;

			// Token: 0x04000A0A RID: 2570
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000A0A")]
			private Stack<SortedSet<T>.Node> _stack;

			// Token: 0x04000A0B RID: 2571
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000A0B")]
			private SortedSet<T>.Node _current;

			// Token: 0x04000A0C RID: 2572
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000A0C")]
			private bool _reverse;
		}

		// Token: 0x02000247 RID: 583
		[Token(Token = "0x2000247")]
		internal struct ElementCount
		{
			// Token: 0x04000A0D RID: 2573
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000A0D")]
			internal int UniqueCount;

			// Token: 0x04000A0E RID: 2574
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000A0E")]
			internal int UnfoundCount;
		}

		// Token: 0x02000248 RID: 584
		[Token(Token = "0x2000248")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass52_0
		{
			// Token: 0x06000EA3 RID: 3747 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000EA3")]
			[Address(RVA = "0x4BAF50", Offset = "0x4BA350", VA = "0x104BAF50")]
			public <>c__DisplayClass52_0()
			{
			}

			// Token: 0x06000EA4 RID: 3748 RVA: 0x000075A8 File Offset: 0x000057A8
			[Token(Token = "0x6000EA4")]
			[Address(RVA = "0xE4A800", Offset = "0xE49C00", VA = "0x10E4A800")]
			internal bool <CopyTo>b__0(SortedSet<T>.Node node)
			{
				return default(bool);
			}

			// Token: 0x04000A0F RID: 2575
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000A0F")]
			public int index;

			// Token: 0x04000A10 RID: 2576
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000A10")]
			public int count;

			// Token: 0x04000A11 RID: 2577
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000A11")]
			public T[] array;
		}

		// Token: 0x02000249 RID: 585
		[Token(Token = "0x2000249")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass53_0
		{
			// Token: 0x06000EA5 RID: 3749 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000EA5")]
			[Address(RVA = "0x4BAF50", Offset = "0x4BA350", VA = "0x104BAF50")]
			public <>c__DisplayClass53_0()
			{
			}

			// Token: 0x04000A12 RID: 2578
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000A12")]
			public int index;
		}

		// Token: 0x0200024A RID: 586
		[Token(Token = "0x200024A")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass53_1
		{
			// Token: 0x06000EA6 RID: 3750 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000EA6")]
			[Address(RVA = "0x4BAF50", Offset = "0x4BA350", VA = "0x104BAF50")]
			public <>c__DisplayClass53_1()
			{
			}

			// Token: 0x06000EA7 RID: 3751 RVA: 0x000075C0 File Offset: 0x000057C0
			[Token(Token = "0x6000EA7")]
			[Address(RVA = "0xE4A860", Offset = "0xE49C60", VA = "0x10E4A860")]
			internal bool <System.Collections.ICollection.CopyTo>b__0(SortedSet<T>.Node node)
			{
				return default(bool);
			}

			// Token: 0x04000A13 RID: 2579
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000A13")]
			public object[] objects;

			// Token: 0x04000A14 RID: 2580
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000A14")]
			public SortedSet<T>.<>c__DisplayClass53_0 CS$<>8__locals1;
		}
	}
}
