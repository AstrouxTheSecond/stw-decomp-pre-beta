using System;
using System.Diagnostics;
using Cpp2IlInjected;

namespace System.Collections.Generic
{
	/// <summary>Represents a strongly typed list of objects that can be accessed by index. Provides methods to search, sort, and manipulate lists.</summary>
	/// <typeparam name="T">The type of elements in the list.</typeparam>
	// Token: 0x020005BA RID: 1466
	[Token(Token = "0x20005BA")]
	[DebuggerTypeProxy(typeof(Mscorlib_CollectionDebugView<>))]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x35520", Offset = "0x34920")]
	[Attribute(Name = "DebuggerDisplayAttribute", RVA = "0x35520", Offset = "0x34920")]
	[Serializable]
	public class List<T> : IList<!0>, ICollection<!0>, IEnumerable<!0>, IEnumerable, IList, ICollection, IReadOnlyList<!0>, IReadOnlyCollection<T>
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.Generic.List`1" /> class that is empty and has the default initial capacity.</summary>
		// Token: 0x06002ADD RID: 10973 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002ADD")]
		[Address(RVA = "0x6CFE10", Offset = "0x6CF210", VA = "0x106CFE10")]
		public List()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.Generic.List`1" /> class that is empty and has the specified initial capacity.</summary>
		/// <param name="capacity">The number of elements that the new list can initially store.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="capacity" /> is less than 0.</exception>
		// Token: 0x06002ADE RID: 10974 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002ADE")]
		[Address(RVA = "0x6CF540", Offset = "0x6CE940", VA = "0x106CF540")]
		public List(int capacity)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.Generic.List`1" /> class that contains elements copied from the specified collection and has sufficient capacity to accommodate the number of elements copied.</summary>
		/// <param name="collection">The collection whose elements are copied to the new list.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="collection" /> is <see langword="null" />.</exception>
		// Token: 0x06002ADF RID: 10975 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002ADF")]
		[Address(RVA = "0x6CFED0", Offset = "0x6CF2D0", VA = "0x106CFED0")]
		public List(IEnumerable<T> collection)
		{
		}

		/// <summary>Gets or sets the total number of elements the internal data structure can hold without resizing.</summary>
		/// <returns>The number of elements that the <see cref="T:System.Collections.Generic.List`1" /> can contain before resizing is required.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <see cref="P:System.Collections.Generic.List`1.Capacity" /> is set to a value that is less than <see cref="P:System.Collections.Generic.List`1.Count" />.</exception>
		/// <exception cref="T:System.OutOfMemoryException">There is not enough memory available on the system.</exception>
		// Token: 0x17000694 RID: 1684
		// (get) Token: 0x06002AE0 RID: 10976 RVA: 0x00016E48 File Offset: 0x00015048
		// (set) Token: 0x06002AE1 RID: 10977 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000694")]
		public int Capacity
		{
			[Token(Token = "0x6002AE0")]
			[Address(RVA = "0x3A7500", Offset = "0x3A6900", VA = "0x103A7500")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6002AE1")]
			[Address(RVA = "0x6D0BD0", Offset = "0x6CFFD0", VA = "0x106D0BD0")]
			set
			{
			}
		}

		/// <summary>Gets the number of elements contained in the <see cref="T:System.Collections.Generic.List`1" />.</summary>
		/// <returns>The number of elements contained in the <see cref="T:System.Collections.Generic.List`1" />.</returns>
		// Token: 0x17000695 RID: 1685
		// (get) Token: 0x06002AE2 RID: 10978 RVA: 0x00016E60 File Offset: 0x00015060
		[Token(Token = "0x17000695")]
		public int Count
		{
			[Token(Token = "0x6002AE2")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "33")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Collections.IList" /> has a fixed size.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Collections.IList" /> has a fixed size; otherwise, <see langword="false" />.  In the default implementation of <see cref="T:System.Collections.Generic.List`1" />, this property always returns <see langword="false" />.</returns>
		// Token: 0x17000696 RID: 1686
		// (get) Token: 0x06002AE3 RID: 10979 RVA: 0x00016E78 File Offset: 0x00015078
		[Token(Token = "0x17000696")]
		bool IList.IsFixedSize
		{
			[Token(Token = "0x6002AE3")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "24")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000697 RID: 1687
		// (get) Token: 0x06002AE4 RID: 10980 RVA: 0x00016E90 File Offset: 0x00015090
		[Token(Token = "0x17000697")]
		bool ICollection<!0>.IsReadOnly
		{
			[Token(Token = "0x6002AE4")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "10")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Collections.IList" /> is read-only.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Collections.IList" /> is read-only; otherwise, <see langword="false" />.  In the default implementation of <see cref="T:System.Collections.Generic.List`1" />, this property always returns <see langword="false" />.</returns>
		// Token: 0x17000698 RID: 1688
		// (get) Token: 0x06002AE5 RID: 10981 RVA: 0x00016EA8 File Offset: 0x000150A8
		[Token(Token = "0x17000698")]
		bool IList.IsReadOnly
		{
			[Token(Token = "0x6002AE5")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "23")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets an object that can be used to synchronize access to the <see cref="T:System.Collections.ICollection" />.</summary>
		/// <returns>An object that can be used to synchronize access to the <see cref="T:System.Collections.ICollection" />.  In the default implementation of <see cref="T:System.Collections.Generic.List`1" />, this property always returns the current instance.</returns>
		// Token: 0x17000699 RID: 1689
		// (get) Token: 0x06002AE6 RID: 10982 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000699")]
		object ICollection.SyncRoot
		{
			[Token(Token = "0x6002AE6")]
			[Address(RVA = "0x6CCDD0", Offset = "0x6CC1D0", VA = "0x106CCDD0", Slot = "31")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the element at the specified index.</summary>
		/// <param name="index">The zero-based index of the element to get or set.</param>
		/// <returns>The element at the specified index.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than 0.  
		/// -or-  
		/// <paramref name="index" /> is equal to or greater than <see cref="P:System.Collections.Generic.List`1.Count" />.</exception>
		// Token: 0x1700069A RID: 1690
		// (get) Token: 0x06002AE7 RID: 10983 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x06002AE8 RID: 10984 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700069A")]
		public T Item
		{
			[Token(Token = "0x6002AE7")]
			[Address(RVA = "0xEAAB00", Offset = "0xEA9F00", VA = "0x10EAAB00", Slot = "32")]
			get
			{
				return null;
			}
			[Token(Token = "0x6002AE8")]
			[Address(RVA = "0x6D0D90", Offset = "0x6D0190", VA = "0x106D0D90", Slot = "5")]
			set
			{
			}
		}

		// Token: 0x06002AE9 RID: 10985 RVA: 0x00016EC0 File Offset: 0x000150C0
		[Token(Token = "0x6002AE9")]
		[Address(RVA = "0x6CB800", Offset = "0x6CAC00", VA = "0x106CB800")]
		private static bool IsCompatibleObject(object value)
		{
			return default(bool);
		}

		/// <summary>Gets or sets the element at the specified index.</summary>
		/// <param name="index">The zero-based index of the element to get or set.</param>
		/// <returns>The element at the specified index.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is not a valid index in the <see cref="T:System.Collections.IList" />.</exception>
		/// <exception cref="T:System.ArgumentException">The property is set and <paramref name="value" /> is of a type that is not assignable to the <see cref="T:System.Collections.IList" />.</exception>
		// Token: 0x1700069B RID: 1691
		// (get) Token: 0x06002AEA RID: 10986 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x06002AEB RID: 10987 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700069B")]
		object IList.Item
		{
			[Token(Token = "0x6002AEA")]
			[Address(RVA = "0x6CEB10", Offset = "0x6CDF10", VA = "0x106CEB10", Slot = "18")]
			get
			{
				return null;
			}
			[Token(Token = "0x6002AEB")]
			[Address(RVA = "0x6CEF60", Offset = "0x6CE360", VA = "0x106CEF60", Slot = "19")]
			set
			{
			}
		}

		/// <summary>Adds an object to the end of the <see cref="T:System.Collections.Generic.List`1" />.</summary>
		/// <param name="item">The object to be added to the end of the <see cref="T:System.Collections.Generic.List`1" />. The value can be <see langword="null" /> for reference types.</param>
		// Token: 0x06002AEC RID: 10988 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002AEC")]
		[Address(RVA = "0xE9C450", Offset = "0xE9B850", VA = "0x10E9C450", Slot = "11")]
		public void Add(T item)
		{
		}

		/// <summary>Adds an item to the <see cref="T:System.Collections.IList" />.</summary>
		/// <param name="item">The <see cref="T:System.Object" /> to add to the <see cref="T:System.Collections.IList" />.</param>
		/// <returns>The position into which the new element was inserted.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="item" /> is of a type that is not assignable to the <see cref="T:System.Collections.IList" />.</exception>
		// Token: 0x06002AED RID: 10989 RVA: 0x00016ED8 File Offset: 0x000150D8
		[Token(Token = "0x6002AED")]
		[Address(RVA = "0x6CCE90", Offset = "0x6CC290", VA = "0x106CCE90", Slot = "20")]
		int IList.Add(object item)
		{
			return 0;
		}

		/// <summary>Adds the elements of the specified collection to the end of the <see cref="T:System.Collections.Generic.List`1" />.</summary>
		/// <param name="collection">The collection whose elements should be added to the end of the <see cref="T:System.Collections.Generic.List`1" />. The collection itself cannot be <see langword="null" />, but it can contain elements that are <see langword="null" />, if type <paramref name="T" /> is a reference type.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="collection" /> is <see langword="null" />.</exception>
		// Token: 0x06002AEE RID: 10990 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002AEE")]
		[Address(RVA = "0x6C9440", Offset = "0x6C8840", VA = "0x106C9440")]
		public void AddRange(IEnumerable<T> collection)
		{
		}

		/// <summary>Removes all elements from the <see cref="T:System.Collections.Generic.List`1" />.</summary>
		// Token: 0x06002AEF RID: 10991 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002AEF")]
		[Address(RVA = "0x6C9650", Offset = "0x6C8A50", VA = "0x106C9650", Slot = "22")]
		public void Clear()
		{
		}

		/// <summary>Determines whether an element is in the <see cref="T:System.Collections.Generic.List`1" />.</summary>
		/// <param name="item">The object to locate in the <see cref="T:System.Collections.Generic.List`1" />. The value can be <see langword="null" /> for reference types.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="item" /> is found in the <see cref="T:System.Collections.Generic.List`1" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06002AF0 RID: 10992 RVA: 0x00016EF0 File Offset: 0x000150F0
		[Token(Token = "0x6002AF0")]
		[Address(RVA = "0x6C9680", Offset = "0x6C8A80", VA = "0x106C9680", Slot = "13")]
		public bool Contains(T item)
		{
			return default(bool);
		}

		/// <summary>Determines whether the <see cref="T:System.Collections.IList" /> contains a specific value.</summary>
		/// <param name="item">The <see cref="T:System.Object" /> to locate in the <see cref="T:System.Collections.IList" />.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="item" /> is found in the <see cref="T:System.Collections.IList" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06002AF1 RID: 10993 RVA: 0x00016F08 File Offset: 0x00015108
		[Token(Token = "0x6002AF1")]
		[Address(RVA = "0x6CD9B0", Offset = "0x6CCDB0", VA = "0x106CD9B0", Slot = "21")]
		bool IList.Contains(object item)
		{
			return default(bool);
		}

		/// <summary>Copies the entire <see cref="T:System.Collections.Generic.List`1" /> to a compatible one-dimensional array, starting at the beginning of the target array.</summary>
		/// <param name="array">The one-dimensional <see cref="T:System.Array" /> that is the destination of the elements copied from <see cref="T:System.Collections.Generic.List`1" />. The <see cref="T:System.Array" /> must have zero-based indexing.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The number of elements in the source <see cref="T:System.Collections.Generic.List`1" /> is greater than the number of elements that the destination <paramref name="array" /> can contain.</exception>
		// Token: 0x06002AF2 RID: 10994 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002AF2")]
		[Address(RVA = "0x6C9960", Offset = "0x6C8D60", VA = "0x106C9960")]
		public void CopyTo(T[] array)
		{
		}

		/// <summary>Copies the elements of the <see cref="T:System.Collections.ICollection" /> to an <see cref="T:System.Array" />, starting at a particular <see cref="T:System.Array" /> index.</summary>
		/// <param name="array">The one-dimensional <see cref="T:System.Array" /> that is the destination of the elements copied from <see cref="T:System.Collections.ICollection" />. The <see cref="T:System.Array" /> must have zero-based indexing.</param>
		/// <param name="arrayIndex">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="arrayIndex" /> is less than 0.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="array" /> is multidimensional.  
		/// -or-  
		/// <paramref name="array" /> does not have zero-based indexing.  
		/// -or-  
		/// The number of elements in the source <see cref="T:System.Collections.ICollection" /> is greater than the available space from <paramref name="arrayIndex" /> to the end of the destination <paramref name="array" />.  
		/// -or-  
		/// The type of the source <see cref="T:System.Collections.ICollection" /> cannot be cast automatically to the type of the destination <paramref name="array" />.</exception>
		// Token: 0x06002AF3 RID: 10995 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002AF3")]
		[Address(RVA = "0x6CCA90", Offset = "0x6CBE90", VA = "0x106CCA90", Slot = "29")]
		void ICollection.CopyTo(Array array, int arrayIndex)
		{
		}

		/// <summary>Copies a range of elements from the <see cref="T:System.Collections.Generic.List`1" /> to a compatible one-dimensional array, starting at the specified index of the target array.</summary>
		/// <param name="index">The zero-based index in the source <see cref="T:System.Collections.Generic.List`1" /> at which copying begins.</param>
		/// <param name="array">The one-dimensional <see cref="T:System.Array" /> that is the destination of the elements copied from <see cref="T:System.Collections.Generic.List`1" />. The <see cref="T:System.Array" /> must have zero-based indexing.</param>
		/// <param name="arrayIndex">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		/// <param name="count">The number of elements to copy.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than 0.  
		/// -or-  
		/// <paramref name="arrayIndex" /> is less than 0.  
		/// -or-  
		/// <paramref name="count" /> is less than 0.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="index" /> is equal to or greater than the <see cref="P:System.Collections.Generic.List`1.Count" /> of the source <see cref="T:System.Collections.Generic.List`1" />.  
		/// -or-  
		/// The number of elements from <paramref name="index" /> to the end of the source <see cref="T:System.Collections.Generic.List`1" /> is greater than the available space from <paramref name="arrayIndex" /> to the end of the destination <paramref name="array" />.</exception>
		// Token: 0x06002AF4 RID: 10996 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002AF4")]
		[Address(RVA = "0x6C9990", Offset = "0x6C8D90", VA = "0x106C9990")]
		public void CopyTo(int index, T[] array, int arrayIndex, int count)
		{
		}

		/// <summary>Copies the entire <see cref="T:System.Collections.Generic.List`1" /> to a compatible one-dimensional array, starting at the specified index of the target array.</summary>
		/// <param name="array">The one-dimensional <see cref="T:System.Array" /> that is the destination of the elements copied from <see cref="T:System.Collections.Generic.List`1" />. The <see cref="T:System.Array" /> must have zero-based indexing.</param>
		/// <param name="arrayIndex">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="arrayIndex" /> is less than 0.</exception>
		/// <exception cref="T:System.ArgumentException">The number of elements in the source <see cref="T:System.Collections.Generic.List`1" /> is greater than the available space from <paramref name="arrayIndex" /> to the end of the destination <paramref name="array" />.</exception>
		// Token: 0x06002AF5 RID: 10997 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002AF5")]
		[Address(RVA = "0x6C99D0", Offset = "0x6C8DD0", VA = "0x106C99D0", Slot = "14")]
		public void CopyTo(T[] array, int arrayIndex)
		{
		}

		// Token: 0x06002AF6 RID: 10998 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002AF6")]
		[Address(RVA = "0x6C99F0", Offset = "0x6C8DF0", VA = "0x106C99F0")]
		private void EnsureCapacity(int min)
		{
		}

		/// <summary>Searches for an element that matches the conditions defined by the specified predicate, and returns the first occurrence within the entire <see cref="T:System.Collections.Generic.List`1" />.</summary>
		/// <param name="match">The <see cref="T:System.Predicate`1" /> delegate that defines the conditions of the element to search for.</param>
		/// <returns>The first element that matches the conditions defined by the specified predicate, if found; otherwise, the default value for type <paramref name="T" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="match" /> is <see langword="null" />.</exception>
		// Token: 0x06002AF7 RID: 10999 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002AF7")]
		[Address(RVA = "0xE9D600", Offset = "0xE9CA00", VA = "0x10E9D600")]
		public T Find(Predicate<T> match)
		{
			return null;
		}

		/// <summary>Searches for an element that matches the conditions defined by the specified predicate, and returns the zero-based index of the first occurrence within the entire <see cref="T:System.Collections.Generic.List`1" />.</summary>
		/// <param name="match">The <see cref="T:System.Predicate`1" /> delegate that defines the conditions of the element to search for.</param>
		/// <returns>The zero-based index of the first occurrence of an element that matches the conditions defined by <paramref name="match" />, if found; otherwise, -1.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="match" /> is <see langword="null" />.</exception>
		// Token: 0x06002AF8 RID: 11000 RVA: 0x00016F20 File Offset: 0x00015120
		[Token(Token = "0x6002AF8")]
		[Address(RVA = "0x6C9B20", Offset = "0x6C8F20", VA = "0x106C9B20")]
		public int FindIndex(Predicate<T> match)
		{
			return 0;
		}

		/// <summary>Searches for an element that matches the conditions defined by the specified predicate, and returns the zero-based index of the first occurrence within the range of elements in the <see cref="T:System.Collections.Generic.List`1" /> that starts at the specified index and contains the specified number of elements.</summary>
		/// <param name="startIndex">The zero-based starting index of the search.</param>
		/// <param name="count">The number of elements in the section to search.</param>
		/// <param name="match">The <see cref="T:System.Predicate`1" /> delegate that defines the conditions of the element to search for.</param>
		/// <returns>The zero-based index of the first occurrence of an element that matches the conditions defined by <paramref name="match" />, if found; otherwise, -1.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="match" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="startIndex" /> is outside the range of valid indexes for the <see cref="T:System.Collections.Generic.List`1" />.  
		/// -or-  
		/// <paramref name="count" /> is less than 0.  
		/// -or-  
		/// <paramref name="startIndex" /> and <paramref name="count" /> do not specify a valid section in the <see cref="T:System.Collections.Generic.List`1" />.</exception>
		// Token: 0x06002AF9 RID: 11001 RVA: 0x00016F38 File Offset: 0x00015138
		[Token(Token = "0x6002AF9")]
		[Address(RVA = "0x6C9C20", Offset = "0x6C9020", VA = "0x106C9C20")]
		public int FindIndex(int startIndex, int count, Predicate<T> match)
		{
			return 0;
		}

		/// <summary>Returns an enumerator that iterates through the <see cref="T:System.Collections.Generic.List`1" />.</summary>
		/// <returns>A <see cref="T:System.Collections.Generic.List`1.Enumerator" /> for the <see cref="T:System.Collections.Generic.List`1" />.</returns>
		// Token: 0x06002AFA RID: 11002 RVA: 0x00016F50 File Offset: 0x00015150
		[Token(Token = "0x6002AFA")]
		[Address(RVA = "0xE9D7E0", Offset = "0xE9CBE0", VA = "0x10E9D7E0")]
		public List<T>.Enumerator GetEnumerator()
		{
			return default(List<T>.Enumerator);
		}

		// Token: 0x06002AFB RID: 11003 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002AFB")]
		[Address(RVA = "0x6CC540", Offset = "0x6CB940", VA = "0x106CC540", Slot = "16")]
		IEnumerator<T> IEnumerable<!0>.GetEnumerator()
		{
			return null;
		}

		/// <summary>Returns an enumerator that iterates through a collection.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> that can be used to iterate through the collection.</returns>
		// Token: 0x06002AFC RID: 11004 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002AFC")]
		[Address(RVA = "0x6CC540", Offset = "0x6CB940", VA = "0x106CC540", Slot = "17")]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		/// <summary>Searches for the specified object and returns the zero-based index of the first occurrence within the entire <see cref="T:System.Collections.Generic.List`1" />.</summary>
		/// <param name="item">The object to locate in the <see cref="T:System.Collections.Generic.List`1" />. The value can be <see langword="null" /> for reference types.</param>
		/// <returns>The zero-based index of the first occurrence of <paramref name="item" /> within the entire <see cref="T:System.Collections.Generic.List`1" />, if found; otherwise, -1.</returns>
		// Token: 0x06002AFD RID: 11005 RVA: 0x00016F68 File Offset: 0x00015168
		[Token(Token = "0x6002AFD")]
		[Address(RVA = "0x6CA2C0", Offset = "0x6C96C0", VA = "0x106CA2C0", Slot = "6")]
		public int IndexOf(T item)
		{
			return 0;
		}

		/// <summary>Determines the index of a specific item in the <see cref="T:System.Collections.IList" />.</summary>
		/// <param name="item">The object to locate in the <see cref="T:System.Collections.IList" />.</param>
		/// <returns>The index of <paramref name="item" /> if found in the list; otherwise, -1.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="item" /> is of a type that is not assignable to the <see cref="T:System.Collections.IList" />.</exception>
		// Token: 0x06002AFE RID: 11006 RVA: 0x00016F80 File Offset: 0x00015180
		[Token(Token = "0x6002AFE")]
		[Address(RVA = "0x6CDDD0", Offset = "0x6CD1D0", VA = "0x106CDDD0", Slot = "25")]
		int IList.IndexOf(object item)
		{
			return 0;
		}

		/// <summary>Inserts an element into the <see cref="T:System.Collections.Generic.List`1" /> at the specified index.</summary>
		/// <param name="index">The zero-based index at which <paramref name="item" /> should be inserted.</param>
		/// <param name="item">The object to insert. The value can be <see langword="null" /> for reference types.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than 0.  
		/// -or-  
		/// <paramref name="index" /> is greater than <see cref="P:System.Collections.Generic.List`1.Count" />.</exception>
		// Token: 0x06002AFF RID: 11007 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002AFF")]
		[Address(RVA = "0x6CB530", Offset = "0x6CA930", VA = "0x106CB530", Slot = "7")]
		public void Insert(int index, T item)
		{
		}

		/// <summary>Inserts an item to the <see cref="T:System.Collections.IList" /> at the specified index.</summary>
		/// <param name="index">The zero-based index at which <paramref name="item" /> should be inserted.</param>
		/// <param name="item">The object to insert into the <see cref="T:System.Collections.IList" />.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is not a valid index in the <see cref="T:System.Collections.IList" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="item" /> is of a type that is not assignable to the <see cref="T:System.Collections.IList" />.</exception>
		// Token: 0x06002B00 RID: 11008 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B00")]
		[Address(RVA = "0x6CDEE0", Offset = "0x6CD2E0", VA = "0x106CDEE0", Slot = "26")]
		void IList.Insert(int index, object item)
		{
		}

		/// <summary>Inserts the elements of a collection into the <see cref="T:System.Collections.Generic.List`1" /> at the specified index.</summary>
		/// <param name="index">The zero-based index at which the new elements should be inserted.</param>
		/// <param name="collection">The collection whose elements should be inserted into the <see cref="T:System.Collections.Generic.List`1" />. The collection itself cannot be <see langword="null" />, but it can contain elements that are <see langword="null" />, if type <paramref name="T" /> is a reference type.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="collection" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than 0.  
		/// -or-  
		/// <paramref name="index" /> is greater than <see cref="P:System.Collections.Generic.List`1.Count" />.</exception>
		// Token: 0x06002B01 RID: 11009 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B01")]
		[Address(RVA = "0x6CA660", Offset = "0x6C9A60", VA = "0x106CA660")]
		public void InsertRange(int index, IEnumerable<T> collection)
		{
		}

		/// <summary>Removes the first occurrence of a specific object from the <see cref="T:System.Collections.Generic.List`1" />.</summary>
		/// <param name="item">The object to remove from the <see cref="T:System.Collections.Generic.List`1" />. The value can be <see langword="null" /> for reference types.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="item" /> is successfully removed; otherwise, <see langword="false" />.  This method also returns <see langword="false" /> if <paramref name="item" /> was not found in the <see cref="T:System.Collections.Generic.List`1" />.</returns>
		// Token: 0x06002B02 RID: 11010 RVA: 0x00016F98 File Offset: 0x00015198
		[Token(Token = "0x6002B02")]
		[Address(RVA = "0x6CC2C0", Offset = "0x6CB6C0", VA = "0x106CC2C0", Slot = "15")]
		public bool Remove(T item)
		{
			return default(bool);
		}

		/// <summary>Removes the first occurrence of a specific object from the <see cref="T:System.Collections.IList" />.</summary>
		/// <param name="item">The object to remove from the <see cref="T:System.Collections.IList" />.</param>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="item" /> is of a type that is not assignable to the <see cref="T:System.Collections.IList" />.</exception>
		// Token: 0x06002B03 RID: 11011 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B03")]
		[Address(RVA = "0x6CE890", Offset = "0x6CDC90", VA = "0x106CE890", Slot = "27")]
		void IList.Remove(object item)
		{
		}

		/// <summary>Removes all the elements that match the conditions defined by the specified predicate.</summary>
		/// <param name="match">The <see cref="T:System.Predicate`1" /> delegate that defines the conditions of the elements to remove.</param>
		/// <returns>The number of elements removed from the <see cref="T:System.Collections.Generic.List`1" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="match" /> is <see langword="null" />.</exception>
		// Token: 0x06002B04 RID: 11012 RVA: 0x00016FB0 File Offset: 0x000151B0
		[Token(Token = "0x6002B04")]
		[Address(RVA = "0x6CBA50", Offset = "0x6CAE50", VA = "0x106CBA50")]
		public int RemoveAll(Predicate<T> match)
		{
			return 0;
		}

		/// <summary>Removes the element at the specified index of the <see cref="T:System.Collections.Generic.List`1" />.</summary>
		/// <param name="index">The zero-based index of the element to remove.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than 0.  
		/// -or-  
		/// <paramref name="index" /> is equal to or greater than <see cref="P:System.Collections.Generic.List`1.Count" />.</exception>
		// Token: 0x06002B05 RID: 11013 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B05")]
		[Address(RVA = "0xEA1280", Offset = "0xEA0680", VA = "0x10EA1280", Slot = "28")]
		public void RemoveAt(int index)
		{
		}

		/// <summary>Removes a range of elements from the <see cref="T:System.Collections.Generic.List`1" />.</summary>
		/// <param name="index">The zero-based starting index of the range of elements to remove.</param>
		/// <param name="count">The number of elements to remove.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than 0.  
		/// -or-  
		/// <paramref name="count" /> is less than 0.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="index" /> and <paramref name="count" /> do not denote a valid range of elements in the <see cref="T:System.Collections.Generic.List`1" />.</exception>
		// Token: 0x06002B06 RID: 11014 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B06")]
		[Address(RVA = "0x6CC110", Offset = "0x6CB510", VA = "0x106CC110")]
		public void RemoveRange(int index, int count)
		{
		}

		/// <summary>Reverses the order of the elements in the entire <see cref="T:System.Collections.Generic.List`1" />.</summary>
		// Token: 0x06002B07 RID: 11015 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B07")]
		[Address(RVA = "0x6CC3A0", Offset = "0x6CB7A0", VA = "0x106CC3A0")]
		public void Reverse()
		{
		}

		/// <summary>Reverses the order of the elements in the specified range.</summary>
		/// <param name="index">The zero-based starting index of the range to reverse.</param>
		/// <param name="count">The number of elements in the range to reverse.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than 0.  
		/// -or-  
		/// <paramref name="count" /> is less than 0.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="index" /> and <paramref name="count" /> do not denote a valid range of elements in the <see cref="T:System.Collections.Generic.List`1" />.</exception>
		// Token: 0x06002B08 RID: 11016 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B08")]
		[Address(RVA = "0x6CC330", Offset = "0x6CB730", VA = "0x106CC330")]
		public void Reverse(int index, int count)
		{
		}

		/// <summary>Sorts the elements in the entire <see cref="T:System.Collections.Generic.List`1" /> using the default comparer.</summary>
		/// <exception cref="T:System.InvalidOperationException">The default comparer <see cref="P:System.Collections.Generic.Comparer`1.Default" /> cannot find an implementation of the <see cref="T:System.IComparable`1" /> generic interface or the <see cref="T:System.IComparable" /> interface for type <paramref name="T" />.</exception>
		// Token: 0x06002B09 RID: 11017 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B09")]
		[Address(RVA = "0x6CC480", Offset = "0x6CB880", VA = "0x106CC480")]
		public void Sort()
		{
		}

		/// <summary>Sorts the elements in the entire <see cref="T:System.Collections.Generic.List`1" /> using the specified comparer.</summary>
		/// <param name="comparer">The <see cref="T:System.Collections.Generic.IComparer`1" /> implementation to use when comparing elements, or <see langword="null" /> to use the default comparer <see cref="P:System.Collections.Generic.Comparer`1.Default" />.</param>
		/// <exception cref="T:System.InvalidOperationException">
		///   <paramref name="comparer" /> is <see langword="null" />, and the default comparer <see cref="P:System.Collections.Generic.Comparer`1.Default" /> cannot find implementation of the <see cref="T:System.IComparable`1" /> generic interface or the <see cref="T:System.IComparable" /> interface for type <paramref name="T" />.</exception>
		/// <exception cref="T:System.ArgumentException">The implementation of <paramref name="comparer" /> caused an error during the sort. For example, <paramref name="comparer" /> might not return 0 when comparing an item with itself.</exception>
		// Token: 0x06002B0A RID: 11018 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B0A")]
		[Address(RVA = "0x6CC430", Offset = "0x6CB830", VA = "0x106CC430")]
		public void Sort(IComparer<T> comparer)
		{
		}

		/// <summary>Sorts the elements in a range of elements in <see cref="T:System.Collections.Generic.List`1" /> using the specified comparer.</summary>
		/// <param name="index">The zero-based starting index of the range to sort.</param>
		/// <param name="count">The length of the range to sort.</param>
		/// <param name="comparer">The <see cref="T:System.Collections.Generic.IComparer`1" /> implementation to use when comparing elements, or <see langword="null" /> to use the default comparer <see cref="P:System.Collections.Generic.Comparer`1.Default" />.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than 0.  
		/// -or-  
		/// <paramref name="count" /> is less than 0.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="index" /> and <paramref name="count" /> do not specify a valid range in the <see cref="T:System.Collections.Generic.List`1" />.  
		/// -or-  
		/// The implementation of <paramref name="comparer" /> caused an error during the sort. For example, <paramref name="comparer" /> might not return 0 when comparing an item with itself.</exception>
		/// <exception cref="T:System.InvalidOperationException">
		///   <paramref name="comparer" /> is <see langword="null" />, and the default comparer <see cref="P:System.Collections.Generic.Comparer`1.Default" /> cannot find implementation of the <see cref="T:System.IComparable`1" /> generic interface or the <see cref="T:System.IComparable" /> interface for type <paramref name="T" />.</exception>
		// Token: 0x06002B0B RID: 11019 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B0B")]
		[Address(RVA = "0x6CC4D0", Offset = "0x6CB8D0", VA = "0x106CC4D0")]
		public void Sort(int index, int count, IComparer<T> comparer)
		{
		}

		/// <summary>Sorts the elements in the entire <see cref="T:System.Collections.Generic.List`1" /> using the specified <see cref="T:System.Comparison`1" />.</summary>
		/// <param name="comparison">The <see cref="T:System.Comparison`1" /> to use when comparing elements.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="comparison" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The implementation of <paramref name="comparison" /> caused an error during the sort. For example, <paramref name="comparison" /> might not return 0 when comparing an item with itself.</exception>
		// Token: 0x06002B0C RID: 11020 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B0C")]
		[Address(RVA = "0x6CC3E0", Offset = "0x6CB7E0", VA = "0x106CC3E0")]
		public void Sort(Comparison<T> comparison)
		{
		}

		/// <summary>Copies the elements of the <see cref="T:System.Collections.Generic.List`1" /> to a new array.</summary>
		/// <returns>An array containing copies of the elements of the <see cref="T:System.Collections.Generic.List`1" />.</returns>
		// Token: 0x06002B0D RID: 11021 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002B0D")]
		[Address(RVA = "0x6CF420", Offset = "0x6CE820", VA = "0x106CF420")]
		public T[] ToArray()
		{
			return null;
		}

		/// <summary>Sets the capacity to the actual number of elements in the <see cref="T:System.Collections.Generic.List`1" />, if that number is less than a threshold value.</summary>
		// Token: 0x06002B0E RID: 11022 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B0E")]
		[Address(RVA = "0x6CF470", Offset = "0x6CE870", VA = "0x106CF470")]
		public void TrimExcess()
		{
		}

		// Token: 0x06002B0F RID: 11023 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6002B0F")]
		[Address(RVA = "0x6CF4C0", Offset = "0x6CE8C0", VA = "0x106CF4C0")]
		static List()
		{
		}

		// Token: 0x04001824 RID: 6180
		[Token(Token = "0x4001824")]
		private const int _defaultCapacity = 4;

		// Token: 0x04001825 RID: 6181
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001825")]
		private T[] _items;

		// Token: 0x04001826 RID: 6182
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001826")]
		private int _size;

		// Token: 0x04001827 RID: 6183
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001827")]
		private int _version;

		// Token: 0x04001828 RID: 6184
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001828")]
		[NonSerialized]
		private object _syncRoot;

		// Token: 0x04001829 RID: 6185
		[Token(Token = "0x4001829")]
		private static readonly T[] _emptyArray;

		/// <summary>Enumerates the elements of a <see cref="T:System.Collections.Generic.List`1" />.</summary>
		/// <typeparam name="T" />
		// Token: 0x020005BB RID: 1467
		[Token(Token = "0x20005BB")]
		[Serializable]
		public struct Enumerator : IEnumerator<!0>, IDisposable, IEnumerator
		{
			// Token: 0x06002B10 RID: 11024 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002B10")]
			[Address(RVA = "0x6C9240", Offset = "0x6C8640", VA = "0x106C9240")]
			internal Enumerator(List<T> list)
			{
			}

			/// <summary>Releases all resources used by the <see cref="T:System.Collections.Generic.List`1.Enumerator" />.</summary>
			// Token: 0x06002B11 RID: 11025 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002B11")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
			public void Dispose()
			{
			}

			/// <summary>Advances the enumerator to the next element of the <see cref="T:System.Collections.Generic.List`1" />.</summary>
			/// <returns>
			///   <see langword="true" /> if the enumerator was successfully advanced to the next element; <see langword="false" /> if the enumerator has passed the end of the collection.</returns>
			/// <exception cref="T:System.InvalidOperationException">The collection was modified after the enumerator was created.</exception>
			// Token: 0x06002B12 RID: 11026 RVA: 0x00016FC8 File Offset: 0x000151C8
			[Token(Token = "0x6002B12")]
			[Address(RVA = "0x6C78D0", Offset = "0x6C6CD0", VA = "0x106C78D0", Slot = "6")]
			public bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x06002B13 RID: 11027 RVA: 0x00016FE0 File Offset: 0x000151E0
			[Token(Token = "0x6002B13")]
			[Address(RVA = "0x6C7530", Offset = "0x6C6930", VA = "0x106C7530")]
			private bool MoveNextRare()
			{
				return default(bool);
			}

			/// <summary>Gets the element at the current position of the enumerator.</summary>
			/// <returns>The element in the <see cref="T:System.Collections.Generic.List`1" /> at the current position of the enumerator.</returns>
			// Token: 0x1700069C RID: 1692
			// (get) Token: 0x06002B14 RID: 11028 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x1700069C")]
			public T Current
			{
				[Token(Token = "0x6002B14")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "4")]
				get
				{
					return null;
				}
			}

			/// <summary>Gets the element at the current position of the enumerator.</summary>
			/// <returns>The element in the <see cref="T:System.Collections.Generic.List`1" /> at the current position of the enumerator.</returns>
			/// <exception cref="T:System.InvalidOperationException">The enumerator is positioned before the first element of the collection or after the last element.</exception>
			// Token: 0x1700069D RID: 1693
			// (get) Token: 0x06002B15 RID: 11029 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x1700069D")]
			object IEnumerator.Current
			{
				[Token(Token = "0x6002B15")]
				[Address(RVA = "0x6C8D30", Offset = "0x6C8130", VA = "0x106C8D30", Slot = "7")]
				get
				{
					return null;
				}
			}

			/// <summary>Sets the enumerator to its initial position, which is before the first element in the collection.</summary>
			/// <exception cref="T:System.InvalidOperationException">The collection was modified after the enumerator was created.</exception>
			// Token: 0x06002B16 RID: 11030 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002B16")]
			[Address(RVA = "0x6C8510", Offset = "0x6C7910", VA = "0x106C8510", Slot = "8")]
			void IEnumerator.Reset()
			{
			}

			// Token: 0x0400182A RID: 6186
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400182A")]
			private List<T> list;

			// Token: 0x0400182B RID: 6187
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400182B")]
			private int index;

			// Token: 0x0400182C RID: 6188
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400182C")]
			private int version;

			// Token: 0x0400182D RID: 6189
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400182D")]
			private T current;
		}
	}
}
