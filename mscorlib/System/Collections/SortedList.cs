using System;
using System.Diagnostics;
using Cpp2IlInjected;

namespace System.Collections
{
	/// <summary>Represents a collection of key/value pairs that are sorted by the keys and are accessible by key and by index.</summary>
	// Token: 0x02000570 RID: 1392
	[Token(Token = "0x2000570")]
	[DebuggerTypeProxy(typeof(SortedList.SortedListDebugView))]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x30C30", Offset = "0x30030")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x30C30", Offset = "0x30030")]
	[Attribute(Name = "DebuggerDisplayAttribute", RVA = "0x30C30", Offset = "0x30030")]
	[Serializable]
	public class SortedList : IDictionary, ICollection, IEnumerable, ICloneable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.SortedList" /> class that is empty, has the default initial capacity, and is sorted according to the <see cref="T:System.IComparable" /> interface implemented by each key added to the <see cref="T:System.Collections.SortedList" /> object.</summary>
		// Token: 0x060028BA RID: 10426 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60028BA")]
		[Address(RVA = "0x738B90", Offset = "0x737F90", VA = "0x10738B90")]
		public SortedList()
		{
		}

		// Token: 0x060028BB RID: 10427 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60028BB")]
		[Address(RVA = "0x7385D0", Offset = "0x7379D0", VA = "0x107385D0")]
		private void Init()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.SortedList" /> class that is empty, has the specified initial capacity, and is sorted according to the <see cref="T:System.IComparable" /> interface implemented by each key added to the <see cref="T:System.Collections.SortedList" /> object.</summary>
		/// <param name="initialCapacity">The initial number of elements that the <see cref="T:System.Collections.SortedList" /> object can contain.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="initialCapacity" /> is less than zero.</exception>
		/// <exception cref="T:System.OutOfMemoryException">There is not enough available memory to create a <see cref="T:System.Collections.SortedList" /> object with the specified <paramref name="initialCapacity" />.</exception>
		// Token: 0x060028BC RID: 10428 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60028BC")]
		[Address(RVA = "0x738AB0", Offset = "0x737EB0", VA = "0x10738AB0")]
		public SortedList(int initialCapacity)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.SortedList" /> class that is empty, has the default initial capacity, and is sorted according to the specified <see cref="T:System.Collections.IComparer" /> interface.</summary>
		/// <param name="comparer">The <see cref="T:System.Collections.IComparer" /> implementation to use when comparing keys.  
		///  -or-  
		///  <see langword="null" /> to use the <see cref="T:System.IComparable" /> implementation of each key.</param>
		// Token: 0x060028BD RID: 10429 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60028BD")]
		[Address(RVA = "0x738C50", Offset = "0x738050", VA = "0x10738C50")]
		public SortedList(IComparer comparer)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.SortedList" /> class that is empty, has the specified initial capacity, and is sorted according to the specified <see cref="T:System.Collections.IComparer" /> interface.</summary>
		/// <param name="comparer">The <see cref="T:System.Collections.IComparer" /> implementation to use when comparing keys.  
		///  -or-  
		///  <see langword="null" /> to use the <see cref="T:System.IComparable" /> implementation of each key.</param>
		/// <param name="capacity">The initial number of elements that the <see cref="T:System.Collections.SortedList" /> object can contain.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="capacity" /> is less than zero.</exception>
		/// <exception cref="T:System.OutOfMemoryException">There is not enough available memory to create a <see cref="T:System.Collections.SortedList" /> object with the specified <paramref name="capacity" />.</exception>
		// Token: 0x060028BE RID: 10430 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60028BE")]
		[Address(RVA = "0x738C70", Offset = "0x738070", VA = "0x10738C70")]
		public SortedList(IComparer comparer, int capacity)
		{
		}

		/// <summary>Adds an element with the specified key and value to a <see cref="T:System.Collections.SortedList" /> object.</summary>
		/// <param name="key">The key of the element to add.</param>
		/// <param name="value">The value of the element to add. The value can be <see langword="null" />.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">An element with the specified <paramref name="key" /> already exists in the <see cref="T:System.Collections.SortedList" /> object.  
		///  -or-  
		///  The <see cref="T:System.Collections.SortedList" /> is set to use the <see cref="T:System.IComparable" /> interface, and <paramref name="key" /> does not implement the <see cref="T:System.IComparable" /> interface.</exception>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Collections.SortedList" /> is read-only.  
		///  -or-  
		///  The <see cref="T:System.Collections.SortedList" /> has a fixed size.</exception>
		/// <exception cref="T:System.OutOfMemoryException">There is not enough available memory to add the element to the <see cref="T:System.Collections.SortedList" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">The comparer throws an exception.</exception>
		// Token: 0x060028BF RID: 10431 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60028BF")]
		[Address(RVA = "0x737CD0", Offset = "0x7370D0", VA = "0x10737CD0", Slot = "19")]
		public virtual void Add(object key, object value)
		{
		}

		/// <summary>Gets or sets the capacity of a <see cref="T:System.Collections.SortedList" /> object.</summary>
		/// <returns>The number of elements that the <see cref="T:System.Collections.SortedList" /> object can contain.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The value assigned is less than the current number of elements in the <see cref="T:System.Collections.SortedList" /> object.</exception>
		/// <exception cref="T:System.OutOfMemoryException">There is not enough memory available on the system.</exception>
		// Token: 0x1700061C RID: 1564
		// (get) Token: 0x060028C0 RID: 10432 RVA: 0x00015D98 File Offset: 0x00013F98
		// (set) Token: 0x060028C1 RID: 10433 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700061C")]
		public virtual int Capacity
		{
			[Token(Token = "0x60028C0")]
			[Address(RVA = "0x3A7500", Offset = "0x3A6900", VA = "0x103A7500", Slot = "20")]
			get
			{
				return 0;
			}
			[Token(Token = "0x60028C1")]
			[Address(RVA = "0x738D60", Offset = "0x738160", VA = "0x10738D60", Slot = "21")]
			set
			{
			}
		}

		/// <summary>Gets the number of elements contained in a <see cref="T:System.Collections.SortedList" /> object.</summary>
		/// <returns>The number of elements contained in the <see cref="T:System.Collections.SortedList" /> object.</returns>
		// Token: 0x1700061D RID: 1565
		// (get) Token: 0x060028C2 RID: 10434 RVA: 0x00015DB0 File Offset: 0x00013FB0
		[Token(Token = "0x1700061D")]
		public virtual int Count
		{
			[Token(Token = "0x60028C2")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0", Slot = "22")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets the keys in a <see cref="T:System.Collections.SortedList" /> object.</summary>
		/// <returns>An <see cref="T:System.Collections.ICollection" /> object containing the keys in the <see cref="T:System.Collections.SortedList" /> object.</returns>
		// Token: 0x1700061E RID: 1566
		// (get) Token: 0x060028C3 RID: 10435 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700061E")]
		public virtual ICollection Keys
		{
			[Token(Token = "0x60028C3")]
			[Address(RVA = "0x2FEAB0", Offset = "0x2FDEB0", VA = "0x102FEAB0", Slot = "23")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the values in a <see cref="T:System.Collections.SortedList" /> object.</summary>
		/// <returns>An <see cref="T:System.Collections.ICollection" /> object containing the values in the <see cref="T:System.Collections.SortedList" /> object.</returns>
		// Token: 0x1700061F RID: 1567
		// (get) Token: 0x060028C4 RID: 10436 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700061F")]
		public virtual ICollection Values
		{
			[Token(Token = "0x60028C4")]
			[Address(RVA = "0x2FEBF0", Offset = "0x2FDFF0", VA = "0x102FEBF0", Slot = "24")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets a value indicating whether a <see cref="T:System.Collections.SortedList" /> object is read-only.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Collections.SortedList" /> object is read-only; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000620 RID: 1568
		// (get) Token: 0x060028C5 RID: 10437 RVA: 0x00015DC8 File Offset: 0x00013FC8
		[Token(Token = "0x17000620")]
		public virtual bool IsReadOnly
		{
			[Token(Token = "0x60028C5")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "25")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets an object that can be used to synchronize access to a <see cref="T:System.Collections.SortedList" /> object.</summary>
		/// <returns>An object that can be used to synchronize access to the <see cref="T:System.Collections.SortedList" /> object.</returns>
		// Token: 0x17000621 RID: 1569
		// (get) Token: 0x060028C6 RID: 10438 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000621")]
		public virtual object SyncRoot
		{
			[Token(Token = "0x60028C6")]
			[Address(RVA = "0x738D00", Offset = "0x738100", VA = "0x10738D00", Slot = "26")]
			get
			{
				return null;
			}
		}

		/// <summary>Removes all elements from a <see cref="T:System.Collections.SortedList" /> object.</summary>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Collections.SortedList" /> object is read-only.  
		///  -or-  
		///  The <see cref="T:System.Collections.SortedList" /> has a fixed size.</exception>
		// Token: 0x060028C7 RID: 10439 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60028C7")]
		[Address(RVA = "0x737DF0", Offset = "0x7371F0", VA = "0x10737DF0", Slot = "27")]
		public virtual void Clear()
		{
		}

		/// <summary>Creates a shallow copy of a <see cref="T:System.Collections.SortedList" /> object.</summary>
		/// <returns>A shallow copy of the <see cref="T:System.Collections.SortedList" /> object.</returns>
		// Token: 0x060028C8 RID: 10440 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60028C8")]
		[Address(RVA = "0x737E30", Offset = "0x737230", VA = "0x10737E30", Slot = "28")]
		public virtual object Clone()
		{
			return null;
		}

		/// <summary>Determines whether a <see cref="T:System.Collections.SortedList" /> object contains a specific key.</summary>
		/// <param name="key">The key to locate in the <see cref="T:System.Collections.SortedList" /> object.</param>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Collections.SortedList" /> object contains an element with the specified <paramref name="key" />; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">The comparer throws an exception.</exception>
		// Token: 0x060028C9 RID: 10441 RVA: 0x00015DE0 File Offset: 0x00013FE0
		[Token(Token = "0x60028C9")]
		[Address(RVA = "0x737F80", Offset = "0x737380", VA = "0x10737F80", Slot = "29")]
		public virtual bool Contains(object key)
		{
			return default(bool);
		}

		/// <summary>Determines whether a <see cref="T:System.Collections.SortedList" /> object contains a specific key.</summary>
		/// <param name="key">The key to locate in the <see cref="T:System.Collections.SortedList" /> object.</param>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Collections.SortedList" /> object contains an element with the specified <paramref name="key" />; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">The comparer throws an exception.</exception>
		// Token: 0x060028CA RID: 10442 RVA: 0x00015DF8 File Offset: 0x00013FF8
		[Token(Token = "0x60028CA")]
		[Address(RVA = "0x737F80", Offset = "0x737380", VA = "0x10737F80", Slot = "30")]
		public virtual bool ContainsKey(object key)
		{
			return default(bool);
		}

		/// <summary>Determines whether a <see cref="T:System.Collections.SortedList" /> object contains a specific value.</summary>
		/// <param name="value">The value to locate in the <see cref="T:System.Collections.SortedList" /> object. The value can be <see langword="null" />.</param>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Collections.SortedList" /> object contains an element with the specified <paramref name="value" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x060028CB RID: 10443 RVA: 0x00015E10 File Offset: 0x00014010
		[Token(Token = "0x60028CB")]
		[Address(RVA = "0x737FB0", Offset = "0x7373B0", VA = "0x10737FB0", Slot = "31")]
		public virtual bool ContainsValue(object value)
		{
			return default(bool);
		}

		/// <summary>Copies <see cref="T:System.Collections.SortedList" /> elements to a one-dimensional <see cref="T:System.Array" /> object, starting at the specified index in the array.</summary>
		/// <param name="array">The one-dimensional <see cref="T:System.Array" /> object that is the destination of the <see cref="T:System.Collections.DictionaryEntry" /> objects copied from <see cref="T:System.Collections.SortedList" />. The <see cref="T:System.Array" /> must have zero-based indexing.</param>
		/// <param name="arrayIndex">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="arrayIndex" /> is less than zero.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="array" /> is multidimensional.  
		/// -or-  
		/// The number of elements in the source <see cref="T:System.Collections.SortedList" /> object is greater than the available space from <paramref name="arrayIndex" /> to the end of the destination <paramref name="array" />.</exception>
		/// <exception cref="T:System.InvalidCastException">The type of the source <see cref="T:System.Collections.SortedList" /> cannot be cast automatically to the type of the destination <paramref name="array" />.</exception>
		// Token: 0x060028CC RID: 10444 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60028CC")]
		[Address(RVA = "0x737FF0", Offset = "0x7373F0", VA = "0x10737FF0", Slot = "32")]
		public virtual void CopyTo(Array array, int arrayIndex)
		{
		}

		// Token: 0x060028CD RID: 10445 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60028CD")]
		[Address(RVA = "0x738220", Offset = "0x737620", VA = "0x10738220")]
		private void EnsureCapacity(int min)
		{
		}

		/// <summary>Gets the value at the specified index of a <see cref="T:System.Collections.SortedList" /> object.</summary>
		/// <param name="index">The zero-based index of the value to get.</param>
		/// <returns>The value at the specified index of the <see cref="T:System.Collections.SortedList" /> object.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is outside the range of valid indexes for the <see cref="T:System.Collections.SortedList" /> object.</exception>
		// Token: 0x060028CE RID: 10446 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60028CE")]
		[Address(RVA = "0x738270", Offset = "0x737670", VA = "0x10738270", Slot = "33")]
		public virtual object GetByIndex(int index)
		{
			return null;
		}

		/// <summary>Returns an <see cref="T:System.Collections.IEnumerator" /> that iterates through the <see cref="T:System.Collections.SortedList" />.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> for the <see cref="T:System.Collections.SortedList" />.</returns>
		// Token: 0x060028CF RID: 10447 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60028CF")]
		[Address(RVA = "0x7389E0", Offset = "0x737DE0", VA = "0x107389E0", Slot = "17")]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		/// <summary>Returns an <see cref="T:System.Collections.IDictionaryEnumerator" /> object that iterates through a <see cref="T:System.Collections.SortedList" /> object.</summary>
		/// <returns>An <see cref="T:System.Collections.IDictionaryEnumerator" /> object for the <see cref="T:System.Collections.SortedList" /> object.</returns>
		// Token: 0x060028D0 RID: 10448 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60028D0")]
		[Address(RVA = "0x738320", Offset = "0x737720", VA = "0x10738320", Slot = "34")]
		public virtual IDictionaryEnumerator GetEnumerator()
		{
			return null;
		}

		/// <summary>Gets the key at the specified index of a <see cref="T:System.Collections.SortedList" /> object.</summary>
		/// <param name="index">The zero-based index of the key to get.</param>
		/// <returns>The key at the specified index of the <see cref="T:System.Collections.SortedList" /> object.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is outside the range of valid indexes for the <see cref="T:System.Collections.SortedList" /> object.</exception>
		// Token: 0x060028D1 RID: 10449 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60028D1")]
		[Address(RVA = "0x7383F0", Offset = "0x7377F0", VA = "0x107383F0", Slot = "35")]
		public virtual object GetKey(int index)
		{
			return null;
		}

		/// <summary>Gets the keys in a <see cref="T:System.Collections.SortedList" /> object.</summary>
		/// <returns>An <see cref="T:System.Collections.IList" /> object containing the keys in the <see cref="T:System.Collections.SortedList" /> object.</returns>
		// Token: 0x060028D2 RID: 10450 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60028D2")]
		[Address(RVA = "0x738390", Offset = "0x737790", VA = "0x10738390", Slot = "36")]
		public virtual IList GetKeyList()
		{
			return null;
		}

		/// <summary>Gets the values in a <see cref="T:System.Collections.SortedList" /> object.</summary>
		/// <returns>An <see cref="T:System.Collections.IList" /> object containing the values in the <see cref="T:System.Collections.SortedList" /> object.</returns>
		// Token: 0x060028D3 RID: 10451 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60028D3")]
		[Address(RVA = "0x7384A0", Offset = "0x7378A0", VA = "0x107384A0", Slot = "37")]
		public virtual IList GetValueList()
		{
			return null;
		}

		/// <summary>Gets or sets the value associated with a specific key in a <see cref="T:System.Collections.SortedList" /> object.</summary>
		/// <param name="key">The key associated with the value to get or set.</param>
		/// <returns>The value associated with the <paramref name="key" /> parameter in the <see cref="T:System.Collections.SortedList" /> object, if <paramref name="key" /> is found; otherwise, <see langword="null" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.NotSupportedException">The property is set and the <see cref="T:System.Collections.SortedList" /> object is read-only.  
		///  -or-  
		///  The property is set, <paramref name="key" /> does not exist in the collection, and the <see cref="T:System.Collections.SortedList" /> has a fixed size.</exception>
		/// <exception cref="T:System.OutOfMemoryException">There is not enough available memory to add the element to the <see cref="T:System.Collections.SortedList" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">The comparer throws an exception.</exception>
		// Token: 0x17000622 RID: 1570
		// (get) Token: 0x060028D4 RID: 10452 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x060028D5 RID: 10453 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000622")]
		public virtual object Item
		{
			[Token(Token = "0x60028D4")]
			[Address(RVA = "0x738CB0", Offset = "0x7380B0", VA = "0x10738CB0", Slot = "38")]
			get
			{
				return null;
			}
			[Token(Token = "0x60028D5")]
			[Address(RVA = "0x738E90", Offset = "0x738290", VA = "0x10738E90", Slot = "39")]
			set
			{
			}
		}

		/// <summary>Returns the zero-based index of the specified key in a <see cref="T:System.Collections.SortedList" /> object.</summary>
		/// <param name="key">The key to locate in the <see cref="T:System.Collections.SortedList" /> object.</param>
		/// <returns>The zero-based index of the <paramref name="key" /> parameter, if <paramref name="key" /> is found in the <see cref="T:System.Collections.SortedList" /> object; otherwise, -1.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">The comparer throws an exception.</exception>
		// Token: 0x060028D6 RID: 10454 RVA: 0x00015E28 File Offset: 0x00014028
		[Token(Token = "0x60028D6")]
		[Address(RVA = "0x738500", Offset = "0x737900", VA = "0x10738500", Slot = "40")]
		public virtual int IndexOfKey(object key)
		{
			return 0;
		}

		/// <summary>Returns the zero-based index of the first occurrence of the specified value in a <see cref="T:System.Collections.SortedList" /> object.</summary>
		/// <param name="value">The value to locate in the <see cref="T:System.Collections.SortedList" /> object. The value can be <see langword="null" />.</param>
		/// <returns>The zero-based index of the first occurrence of the <paramref name="value" /> parameter, if <paramref name="value" /> is found in the <see cref="T:System.Collections.SortedList" /> object; otherwise, -1.</returns>
		// Token: 0x060028D7 RID: 10455 RVA: 0x00015E40 File Offset: 0x00014040
		[Token(Token = "0x60028D7")]
		[Address(RVA = "0x738590", Offset = "0x737990", VA = "0x10738590", Slot = "41")]
		public virtual int IndexOfValue(object value)
		{
			return 0;
		}

		// Token: 0x060028D8 RID: 10456 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60028D8")]
		[Address(RVA = "0x738680", Offset = "0x737A80", VA = "0x10738680")]
		private void Insert(int index, object key, object value)
		{
		}

		/// <summary>Removes the element at the specified index of a <see cref="T:System.Collections.SortedList" /> object.</summary>
		/// <param name="index">The zero-based index of the element to remove.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is outside the range of valid indexes for the <see cref="T:System.Collections.SortedList" /> object.</exception>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Collections.SortedList" /> is read-only.  
		///  -or-  
		///  The <see cref="T:System.Collections.SortedList" /> has a fixed size.</exception>
		// Token: 0x060028D9 RID: 10457 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60028D9")]
		[Address(RVA = "0x7387B0", Offset = "0x737BB0", VA = "0x107387B0", Slot = "42")]
		public virtual void RemoveAt(int index)
		{
		}

		/// <summary>Removes the element with the specified key from a <see cref="T:System.Collections.SortedList" /> object.</summary>
		/// <param name="key">The key of the element to remove.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Collections.SortedList" /> object is read-only.  
		///  -or-  
		///  The <see cref="T:System.Collections.SortedList" /> has a fixed size.</exception>
		// Token: 0x060028DA RID: 10458 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60028DA")]
		[Address(RVA = "0x7388D0", Offset = "0x737CD0", VA = "0x107388D0", Slot = "43")]
		public virtual void Remove(object key)
		{
		}

		/// <summary>Returns a synchronized (thread-safe) wrapper for a <see cref="T:System.Collections.SortedList" /> object.</summary>
		/// <param name="list">The <see cref="T:System.Collections.SortedList" /> object to synchronize.</param>
		/// <returns>A synchronized (thread-safe) wrapper for the <see cref="T:System.Collections.SortedList" /> object.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="list" /> is <see langword="null" />.</exception>
		// Token: 0x060028DB RID: 10459 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60028DB")]
		[Address(RVA = "0x738910", Offset = "0x737D10", VA = "0x10738910")]
		public static SortedList Synchronized(SortedList list)
		{
			return null;
		}

		// Token: 0x060028DC RID: 10460 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60028DC")]
		[Address(RVA = "0x738A50", Offset = "0x737E50", VA = "0x10738A50")]
		static SortedList()
		{
		}

		// Token: 0x0400179D RID: 6045
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400179D")]
		private object[] keys;

		// Token: 0x0400179E RID: 6046
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400179E")]
		private object[] values;

		// Token: 0x0400179F RID: 6047
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400179F")]
		private int _size;

		// Token: 0x040017A0 RID: 6048
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40017A0")]
		private int version;

		// Token: 0x040017A1 RID: 6049
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40017A1")]
		private IComparer comparer;

		// Token: 0x040017A2 RID: 6050
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40017A2")]
		private SortedList.KeyList keyList;

		// Token: 0x040017A3 RID: 6051
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40017A3")]
		private SortedList.ValueList valueList;

		// Token: 0x040017A4 RID: 6052
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40017A4")]
		[NonSerialized]
		private object _syncRoot;

		// Token: 0x040017A5 RID: 6053
		[Token(Token = "0x40017A5")]
		private const int _defaultCapacity = 16;

		// Token: 0x040017A6 RID: 6054
		[Token(Token = "0x40017A6")]
		private static object[] emptyArray;

		// Token: 0x02000571 RID: 1393
		[Token(Token = "0x2000571")]
		[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
		[Serializable]
		private class SyncSortedList : SortedList
		{
			// Token: 0x060028DD RID: 10461 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60028DD")]
			[Address(RVA = "0x73B450", Offset = "0x73A850", VA = "0x1073B450")]
			internal SyncSortedList(SortedList list)
			{
			}

			// Token: 0x17000623 RID: 1571
			// (get) Token: 0x060028DE RID: 10462 RVA: 0x00015E58 File Offset: 0x00014058
			[Token(Token = "0x17000623")]
			public override int Count
			{
				[Token(Token = "0x60028DE")]
				[Address(RVA = "0x73B5B0", Offset = "0x73A9B0", VA = "0x1073B5B0", Slot = "22")]
				get
				{
					return 0;
				}
			}

			// Token: 0x17000624 RID: 1572
			// (get) Token: 0x060028DF RID: 10463 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x17000624")]
			public override object SyncRoot
			{
				[Token(Token = "0x60028DF")]
				[Address(RVA = "0x1CA1B0", Offset = "0x1C95B0", VA = "0x101CA1B0", Slot = "26")]
				get
				{
					return null;
				}
			}

			// Token: 0x17000625 RID: 1573
			// (get) Token: 0x060028E0 RID: 10464 RVA: 0x00015E70 File Offset: 0x00014070
			[Token(Token = "0x17000625")]
			public override bool IsReadOnly
			{
				[Token(Token = "0x60028E0")]
				[Address(RVA = "0x73B690", Offset = "0x73AA90", VA = "0x1073B690", Slot = "25")]
				get
				{
					return default(bool);
				}
			}

			// Token: 0x17000626 RID: 1574
			// (get) Token: 0x060028E1 RID: 10465 RVA: 0x00002082 File Offset: 0x00000282
			// (set) Token: 0x060028E2 RID: 10466 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000626")]
			public override object Item
			{
				[Token(Token = "0x60028E1")]
				[Address(RVA = "0x73B6C0", Offset = "0x73AAC0", VA = "0x1073B6C0", Slot = "38")]
				get
				{
					return null;
				}
				[Token(Token = "0x60028E2")]
				[Address(RVA = "0x73B7A0", Offset = "0x73ABA0", VA = "0x1073B7A0", Slot = "39")]
				set
				{
				}
			}

			// Token: 0x060028E3 RID: 10467 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60028E3")]
			[Address(RVA = "0x73A640", Offset = "0x739A40", VA = "0x1073A640", Slot = "19")]
			public override void Add(object key, object value)
			{
			}

			// Token: 0x17000627 RID: 1575
			// (get) Token: 0x060028E4 RID: 10468 RVA: 0x00015E88 File Offset: 0x00014088
			[Token(Token = "0x17000627")]
			public override int Capacity
			{
				[Token(Token = "0x60028E4")]
				[Address(RVA = "0x73B4D0", Offset = "0x73A8D0", VA = "0x1073B4D0", Slot = "20")]
				get
				{
					return 0;
				}
			}

			// Token: 0x060028E5 RID: 10469 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60028E5")]
			[Address(RVA = "0x73A710", Offset = "0x739B10", VA = "0x1073A710", Slot = "27")]
			public override void Clear()
			{
			}

			// Token: 0x060028E6 RID: 10470 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x60028E6")]
			[Address(RVA = "0x73A7E0", Offset = "0x739BE0", VA = "0x1073A7E0", Slot = "28")]
			public override object Clone()
			{
				return null;
			}

			// Token: 0x060028E7 RID: 10471 RVA: 0x00015EA0 File Offset: 0x000140A0
			[Token(Token = "0x60028E7")]
			[Address(RVA = "0x73AA80", Offset = "0x739E80", VA = "0x1073AA80", Slot = "29")]
			public override bool Contains(object key)
			{
				return default(bool);
			}

			// Token: 0x060028E8 RID: 10472 RVA: 0x00015EB8 File Offset: 0x000140B8
			[Token(Token = "0x60028E8")]
			[Address(RVA = "0x73A8C0", Offset = "0x739CC0", VA = "0x1073A8C0", Slot = "30")]
			public override bool ContainsKey(object key)
			{
				return default(bool);
			}

			// Token: 0x060028E9 RID: 10473 RVA: 0x00015ED0 File Offset: 0x000140D0
			[Token(Token = "0x60028E9")]
			[Address(RVA = "0x73A9A0", Offset = "0x739DA0", VA = "0x1073A9A0", Slot = "31")]
			public override bool ContainsValue(object key)
			{
				return default(bool);
			}

			// Token: 0x060028EA RID: 10474 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60028EA")]
			[Address(RVA = "0x73AB60", Offset = "0x739F60", VA = "0x1073AB60", Slot = "32")]
			public override void CopyTo(Array array, int index)
			{
			}

			// Token: 0x060028EB RID: 10475 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x60028EB")]
			[Address(RVA = "0x73AC30", Offset = "0x73A030", VA = "0x1073AC30", Slot = "33")]
			public override object GetByIndex(int index)
			{
				return null;
			}

			// Token: 0x060028EC RID: 10476 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x60028EC")]
			[Address(RVA = "0x73AD10", Offset = "0x73A110", VA = "0x1073AD10", Slot = "34")]
			public override IDictionaryEnumerator GetEnumerator()
			{
				return null;
			}

			// Token: 0x060028ED RID: 10477 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x60028ED")]
			[Address(RVA = "0x73AED0", Offset = "0x73A2D0", VA = "0x1073AED0", Slot = "35")]
			public override object GetKey(int index)
			{
				return null;
			}

			// Token: 0x060028EE RID: 10478 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x60028EE")]
			[Address(RVA = "0x73ADF0", Offset = "0x73A1F0", VA = "0x1073ADF0", Slot = "36")]
			public override IList GetKeyList()
			{
				return null;
			}

			// Token: 0x060028EF RID: 10479 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x60028EF")]
			[Address(RVA = "0x73AFB0", Offset = "0x73A3B0", VA = "0x1073AFB0", Slot = "37")]
			public override IList GetValueList()
			{
				return null;
			}

			// Token: 0x060028F0 RID: 10480 RVA: 0x00015EE8 File Offset: 0x000140E8
			[Token(Token = "0x60028F0")]
			[Address(RVA = "0x73B090", Offset = "0x73A490", VA = "0x1073B090", Slot = "40")]
			public override int IndexOfKey(object key)
			{
				return 0;
			}

			// Token: 0x060028F1 RID: 10481 RVA: 0x00015F00 File Offset: 0x00014100
			[Token(Token = "0x60028F1")]
			[Address(RVA = "0x73B1D0", Offset = "0x73A5D0", VA = "0x1073B1D0", Slot = "41")]
			public override int IndexOfValue(object value)
			{
				return 0;
			}

			// Token: 0x060028F2 RID: 10482 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60028F2")]
			[Address(RVA = "0x73B2B0", Offset = "0x73A6B0", VA = "0x1073B2B0", Slot = "42")]
			public override void RemoveAt(int index)
			{
			}

			// Token: 0x060028F3 RID: 10483 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60028F3")]
			[Address(RVA = "0x73B380", Offset = "0x73A780", VA = "0x1073B380", Slot = "43")]
			public override void Remove(object key)
			{
			}

			// Token: 0x040017A7 RID: 6055
			[FieldOffset(Offset = "0x28")]
			[Token(Token = "0x40017A7")]
			private SortedList _list;

			// Token: 0x040017A8 RID: 6056
			[FieldOffset(Offset = "0x2C")]
			[Token(Token = "0x40017A8")]
			private object _root;
		}

		// Token: 0x02000572 RID: 1394
		[Token(Token = "0x2000572")]
		[Serializable]
		private class SortedListEnumerator : IDictionaryEnumerator, IEnumerator, ICloneable
		{
			// Token: 0x060028F4 RID: 10484 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60028F4")]
			[Address(RVA = "0x737990", Offset = "0x736D90", VA = "0x10737990")]
			internal SortedListEnumerator(SortedList sortedList, int index, int count, int getObjRetType)
			{
			}

			// Token: 0x060028F5 RID: 10485 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x60028F5")]
			[Address(RVA = "0x423E20", Offset = "0x423220", VA = "0x10423E20", Slot = "10")]
			public object Clone()
			{
				return null;
			}

			// Token: 0x17000628 RID: 1576
			// (get) Token: 0x060028F6 RID: 10486 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x17000628")]
			public virtual object Key
			{
				[Token(Token = "0x60028F6")]
				[Address(RVA = "0x737B70", Offset = "0x736F70", VA = "0x10737B70", Slot = "11")]
				get
				{
					return null;
				}
			}

			// Token: 0x060028F7 RID: 10487 RVA: 0x00015F18 File Offset: 0x00014118
			[Token(Token = "0x60028F7")]
			[Address(RVA = "0x737820", Offset = "0x736C20", VA = "0x10737820", Slot = "12")]
			public virtual bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x17000629 RID: 1577
			// (get) Token: 0x060028F8 RID: 10488 RVA: 0x00015F30 File Offset: 0x00014130
			[Token(Token = "0x17000629")]
			public virtual DictionaryEntry Entry
			{
				[Token(Token = "0x60028F8")]
				[Address(RVA = "0x737AA0", Offset = "0x736EA0", VA = "0x10737AA0", Slot = "13")]
				get
				{
					return default(DictionaryEntry);
				}
			}

			// Token: 0x1700062A RID: 1578
			// (get) Token: 0x060028F9 RID: 10489 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x1700062A")]
			public virtual object Current
			{
				[Token(Token = "0x60028F9")]
				[Address(RVA = "0x7379E0", Offset = "0x736DE0", VA = "0x107379E0", Slot = "14")]
				get
				{
					return null;
				}
			}

			// Token: 0x1700062B RID: 1579
			// (get) Token: 0x060028FA RID: 10490 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x1700062B")]
			public virtual object Value
			{
				[Token(Token = "0x60028FA")]
				[Address(RVA = "0x737C20", Offset = "0x737020", VA = "0x10737C20", Slot = "15")]
				get
				{
					return null;
				}
			}

			// Token: 0x060028FB RID: 10491 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60028FB")]
			[Address(RVA = "0x737900", Offset = "0x736D00", VA = "0x10737900", Slot = "16")]
			public virtual void Reset()
			{
			}

			// Token: 0x040017A9 RID: 6057
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40017A9")]
			private SortedList sortedList;

			// Token: 0x040017AA RID: 6058
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40017AA")]
			private object key;

			// Token: 0x040017AB RID: 6059
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x40017AB")]
			private object value;

			// Token: 0x040017AC RID: 6060
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x40017AC")]
			private int index;

			// Token: 0x040017AD RID: 6061
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x40017AD")]
			private int startIndex;

			// Token: 0x040017AE RID: 6062
			[FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x40017AE")]
			private int endIndex;

			// Token: 0x040017AF RID: 6063
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x40017AF")]
			private int version;

			// Token: 0x040017B0 RID: 6064
			[FieldOffset(Offset = "0x24")]
			[Token(Token = "0x40017B0")]
			private bool current;

			// Token: 0x040017B1 RID: 6065
			[FieldOffset(Offset = "0x28")]
			[Token(Token = "0x40017B1")]
			private int getObjectRetType;
		}

		// Token: 0x02000573 RID: 1395
		[Token(Token = "0x2000573")]
		[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
		[Serializable]
		private class KeyList : IList, ICollection, IEnumerable
		{
			// Token: 0x060028FC RID: 10492 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60028FC")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			internal KeyList(SortedList sortedList)
			{
			}

			// Token: 0x1700062C RID: 1580
			// (get) Token: 0x060028FD RID: 10493 RVA: 0x00015F48 File Offset: 0x00014148
			[Token(Token = "0x1700062C")]
			public virtual int Count
			{
				[Token(Token = "0x60028FD")]
				[Address(RVA = "0x7350D0", Offset = "0x7344D0", VA = "0x107350D0", Slot = "19")]
				get
				{
					return 0;
				}
			}

			// Token: 0x1700062D RID: 1581
			// (get) Token: 0x060028FE RID: 10494 RVA: 0x00015F60 File Offset: 0x00014160
			[Token(Token = "0x1700062D")]
			public virtual bool IsReadOnly
			{
				[Token(Token = "0x60028FE")]
				[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "20")]
				get
				{
					return default(bool);
				}
			}

			// Token: 0x1700062E RID: 1582
			// (get) Token: 0x060028FF RID: 10495 RVA: 0x00015F78 File Offset: 0x00014178
			[Token(Token = "0x1700062E")]
			public virtual bool IsFixedSize
			{
				[Token(Token = "0x60028FF")]
				[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "21")]
				get
				{
					return default(bool);
				}
			}

			// Token: 0x1700062F RID: 1583
			// (get) Token: 0x06002900 RID: 10496 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x1700062F")]
			public virtual object SyncRoot
			{
				[Token(Token = "0x6002900")]
				[Address(RVA = "0x735120", Offset = "0x734520", VA = "0x10735120", Slot = "22")]
				get
				{
					return null;
				}
			}

			// Token: 0x06002901 RID: 10497 RVA: 0x00015F90 File Offset: 0x00014190
			[Token(Token = "0x6002901")]
			[Address(RVA = "0x734CC0", Offset = "0x7340C0", VA = "0x10734CC0", Slot = "23")]
			public virtual int Add(object key)
			{
				return 0;
			}

			// Token: 0x06002902 RID: 10498 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002902")]
			[Address(RVA = "0x734D20", Offset = "0x734120", VA = "0x10734D20", Slot = "24")]
			public virtual void Clear()
			{
			}

			// Token: 0x06002903 RID: 10499 RVA: 0x00015FA8 File Offset: 0x000141A8
			[Token(Token = "0x6002903")]
			[Address(RVA = "0x734D80", Offset = "0x734180", VA = "0x10734D80", Slot = "25")]
			public virtual bool Contains(object key)
			{
				return default(bool);
			}

			// Token: 0x06002904 RID: 10500 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002904")]
			[Address(RVA = "0x734DB0", Offset = "0x7341B0", VA = "0x10734DB0", Slot = "26")]
			public virtual void CopyTo(Array array, int arrayIndex)
			{
			}

			// Token: 0x06002905 RID: 10501 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002905")]
			[Address(RVA = "0x734FB0", Offset = "0x7343B0", VA = "0x10734FB0", Slot = "27")]
			public virtual void Insert(int index, object value)
			{
			}

			// Token: 0x17000630 RID: 1584
			// (get) Token: 0x06002906 RID: 10502 RVA: 0x00002082 File Offset: 0x00000282
			// (set) Token: 0x06002907 RID: 10503 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000630")]
			public virtual object Item
			{
				[Token(Token = "0x6002906")]
				[Address(RVA = "0x7350F0", Offset = "0x7344F0", VA = "0x107350F0", Slot = "28")]
				get
				{
					return null;
				}
				[Token(Token = "0x6002907")]
				[Address(RVA = "0x735150", Offset = "0x734550", VA = "0x10735150", Slot = "29")]
				set
				{
				}
			}

			// Token: 0x06002908 RID: 10504 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x6002908")]
			[Address(RVA = "0x734E60", Offset = "0x734260", VA = "0x10734E60", Slot = "30")]
			public virtual IEnumerator GetEnumerator()
			{
				return null;
			}

			// Token: 0x06002909 RID: 10505 RVA: 0x00015FC0 File Offset: 0x000141C0
			[Token(Token = "0x6002909")]
			[Address(RVA = "0x734EF0", Offset = "0x7342F0", VA = "0x10734EF0", Slot = "31")]
			public virtual int IndexOf(object key)
			{
				return 0;
			}

			// Token: 0x0600290A RID: 10506 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600290A")]
			[Address(RVA = "0x735070", Offset = "0x734470", VA = "0x10735070", Slot = "32")]
			public virtual void Remove(object key)
			{
			}

			// Token: 0x0600290B RID: 10507 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600290B")]
			[Address(RVA = "0x735010", Offset = "0x734410", VA = "0x10735010", Slot = "33")]
			public virtual void RemoveAt(int index)
			{
			}

			// Token: 0x040017B2 RID: 6066
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40017B2")]
			private SortedList sortedList;
		}

		// Token: 0x02000574 RID: 1396
		[Token(Token = "0x2000574")]
		[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
		[Serializable]
		private class ValueList : IList, ICollection, IEnumerable
		{
			// Token: 0x0600290C RID: 10508 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600290C")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			internal ValueList(SortedList sortedList)
			{
			}

			// Token: 0x17000631 RID: 1585
			// (get) Token: 0x0600290D RID: 10509 RVA: 0x00015FD8 File Offset: 0x000141D8
			[Token(Token = "0x17000631")]
			public virtual int Count
			{
				[Token(Token = "0x600290D")]
				[Address(RVA = "0x7350D0", Offset = "0x7344D0", VA = "0x107350D0", Slot = "19")]
				get
				{
					return 0;
				}
			}

			// Token: 0x17000632 RID: 1586
			// (get) Token: 0x0600290E RID: 10510 RVA: 0x00015FF0 File Offset: 0x000141F0
			[Token(Token = "0x17000632")]
			public virtual bool IsReadOnly
			{
				[Token(Token = "0x600290E")]
				[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "20")]
				get
				{
					return default(bool);
				}
			}

			// Token: 0x17000633 RID: 1587
			// (get) Token: 0x0600290F RID: 10511 RVA: 0x00016008 File Offset: 0x00014208
			[Token(Token = "0x17000633")]
			public virtual bool IsFixedSize
			{
				[Token(Token = "0x600290F")]
				[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "21")]
				get
				{
					return default(bool);
				}
			}

			// Token: 0x17000634 RID: 1588
			// (get) Token: 0x06002910 RID: 10512 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x17000634")]
			public virtual object SyncRoot
			{
				[Token(Token = "0x6002910")]
				[Address(RVA = "0x735120", Offset = "0x734520", VA = "0x10735120", Slot = "22")]
				get
				{
					return null;
				}
			}

			// Token: 0x06002911 RID: 10513 RVA: 0x00016020 File Offset: 0x00014220
			[Token(Token = "0x6002911")]
			[Address(RVA = "0x73BA40", Offset = "0x73AE40", VA = "0x1073BA40", Slot = "23")]
			public virtual int Add(object key)
			{
				return 0;
			}

			// Token: 0x06002912 RID: 10514 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002912")]
			[Address(RVA = "0x73BAA0", Offset = "0x73AEA0", VA = "0x1073BAA0", Slot = "24")]
			public virtual void Clear()
			{
			}

			// Token: 0x06002913 RID: 10515 RVA: 0x00016038 File Offset: 0x00014238
			[Token(Token = "0x6002913")]
			[Address(RVA = "0x73BB00", Offset = "0x73AF00", VA = "0x1073BB00", Slot = "25")]
			public virtual bool Contains(object value)
			{
				return default(bool);
			}

			// Token: 0x06002914 RID: 10516 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002914")]
			[Address(RVA = "0x73BB30", Offset = "0x73AF30", VA = "0x1073BB30", Slot = "26")]
			public virtual void CopyTo(Array array, int arrayIndex)
			{
			}

			// Token: 0x06002915 RID: 10517 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002915")]
			[Address(RVA = "0x73BCD0", Offset = "0x73B0D0", VA = "0x1073BCD0", Slot = "27")]
			public virtual void Insert(int index, object value)
			{
			}

			// Token: 0x17000635 RID: 1589
			// (get) Token: 0x06002916 RID: 10518 RVA: 0x00002082 File Offset: 0x00000282
			// (set) Token: 0x06002917 RID: 10519 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000635")]
			public virtual object Item
			{
				[Token(Token = "0x6002916")]
				[Address(RVA = "0x73BDF0", Offset = "0x73B1F0", VA = "0x1073BDF0", Slot = "28")]
				get
				{
					return null;
				}
				[Token(Token = "0x6002917")]
				[Address(RVA = "0x73BE20", Offset = "0x73B220", VA = "0x1073BE20", Slot = "29")]
				set
				{
				}
			}

			// Token: 0x06002918 RID: 10520 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x6002918")]
			[Address(RVA = "0x73BBE0", Offset = "0x73AFE0", VA = "0x1073BBE0", Slot = "30")]
			public virtual IEnumerator GetEnumerator()
			{
				return null;
			}

			// Token: 0x06002919 RID: 10521 RVA: 0x00016050 File Offset: 0x00014250
			[Token(Token = "0x6002919")]
			[Address(RVA = "0x73BC70", Offset = "0x73B070", VA = "0x1073BC70", Slot = "31")]
			public virtual int IndexOf(object value)
			{
				return 0;
			}

			// Token: 0x0600291A RID: 10522 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600291A")]
			[Address(RVA = "0x73BD90", Offset = "0x73B190", VA = "0x1073BD90", Slot = "32")]
			public virtual void Remove(object value)
			{
			}

			// Token: 0x0600291B RID: 10523 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600291B")]
			[Address(RVA = "0x73BD30", Offset = "0x73B130", VA = "0x1073BD30", Slot = "33")]
			public virtual void RemoveAt(int index)
			{
			}

			// Token: 0x040017B3 RID: 6067
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40017B3")]
			private SortedList sortedList;
		}

		// Token: 0x02000575 RID: 1397
		[Token(Token = "0x2000575")]
		internal class SortedListDebugView
		{
		}
	}
}
