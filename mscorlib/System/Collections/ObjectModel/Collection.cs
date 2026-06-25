using System;
using System.Collections.Generic;
using System.Diagnostics;
using Cpp2IlInjected;

namespace System.Collections.ObjectModel
{
	/// <summary>Provides the base class for a generic collection.</summary>
	/// <typeparam name="T">The type of elements in the collection.</typeparam>
	// Token: 0x02000579 RID: 1401
	[Token(Token = "0x2000579")]
	[DebuggerTypeProxy(typeof(Mscorlib_CollectionDebugView<>))]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x31010", Offset = "0x30410")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x31010", Offset = "0x30410")]
	[Attribute(Name = "DebuggerDisplayAttribute", RVA = "0x31010", Offset = "0x30410")]
	[Serializable]
	public class Collection<T> : IList<!0>, ICollection<!0>, IEnumerable<!0>, IEnumerable, IList, ICollection, IReadOnlyList<!0>, IReadOnlyCollection<T>
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.ObjectModel.Collection`1" /> class that is empty.</summary>
		// Token: 0x0600292C RID: 10540 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600292C")]
		[Address(RVA = "0xE3B360", Offset = "0xE3A760", VA = "0x10E3B360")]
		public Collection()
		{
		}

		/// <summary>Gets the number of elements actually contained in the <see cref="T:System.Collections.ObjectModel.Collection`1" />.</summary>
		/// <returns>The number of elements actually contained in the <see cref="T:System.Collections.ObjectModel.Collection`1" />.</returns>
		// Token: 0x17000639 RID: 1593
		// (get) Token: 0x0600292D RID: 10541 RVA: 0x00016098 File Offset: 0x00014298
		[Token(Token = "0x17000639")]
		public int Count
		{
			[Token(Token = "0x600292D")]
			[Address(RVA = "0xE3B3C0", Offset = "0xE3A7C0", VA = "0x10E3B3C0", Slot = "33")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets a <see cref="T:System.Collections.Generic.IList`1" /> wrapper around the <see cref="T:System.Collections.ObjectModel.Collection`1" />.</summary>
		/// <returns>A <see cref="T:System.Collections.Generic.IList`1" /> wrapper around the <see cref="T:System.Collections.ObjectModel.Collection`1" />.</returns>
		// Token: 0x1700063A RID: 1594
		// (get) Token: 0x0600292E RID: 10542 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700063A")]
		protected IList<T> Items
		{
			[Token(Token = "0x600292E")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the element at the specified index.</summary>
		/// <param name="index">The zero-based index of the element to get or set.</param>
		/// <returns>The element at the specified index.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than zero.  
		/// -or-  
		/// <paramref name="index" /> is equal to or greater than <see cref="P:System.Collections.ObjectModel.Collection`1.Count" />.</exception>
		// Token: 0x1700063B RID: 1595
		// (get) Token: 0x0600292F RID: 10543 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x06002930 RID: 10544 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700063B")]
		public T Item
		{
			[Token(Token = "0x600292F")]
			[Address(RVA = "0xE3B190", Offset = "0xE3A590", VA = "0x10E3B190", Slot = "32")]
			get
			{
				return null;
			}
			[Token(Token = "0x6002930")]
			[Address(RVA = "0xE3B410", Offset = "0xE3A810", VA = "0x10E3B410", Slot = "5")]
			set
			{
			}
		}

		/// <summary>Adds an object to the end of the <see cref="T:System.Collections.ObjectModel.Collection`1" />.</summary>
		/// <param name="item">The object to be added to the end of the <see cref="T:System.Collections.ObjectModel.Collection`1" />. The value can be <see langword="null" /> for reference types.</param>
		// Token: 0x06002931 RID: 10545 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002931")]
		[Address(RVA = "0xE3A010", Offset = "0xE39410", VA = "0x10E3A010", Slot = "11")]
		public void Add(T item)
		{
		}

		/// <summary>Removes all elements from the <see cref="T:System.Collections.ObjectModel.Collection`1" />.</summary>
		// Token: 0x06002932 RID: 10546 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002932")]
		[Address(RVA = "0xE3A100", Offset = "0xE39500", VA = "0x10E3A100", Slot = "22")]
		public void Clear()
		{
		}

		/// <summary>Copies the entire <see cref="T:System.Collections.ObjectModel.Collection`1" /> to a compatible one-dimensional <see cref="T:System.Array" />, starting at the specified index of the target array.</summary>
		/// <param name="array">The one-dimensional <see cref="T:System.Array" /> that is the destination of the elements copied from <see cref="T:System.Collections.ObjectModel.Collection`1" />. The <see cref="T:System.Array" /> must have zero-based indexing.</param>
		/// <param name="index">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than zero.</exception>
		/// <exception cref="T:System.ArgumentException">The number of elements in the source <see cref="T:System.Collections.ObjectModel.Collection`1" /> is greater than the available space from <paramref name="index" /> to the end of the destination <paramref name="array" />.</exception>
		// Token: 0x06002933 RID: 10547 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002933")]
		[Address(RVA = "0xE3A1C0", Offset = "0xE395C0", VA = "0x10E3A1C0", Slot = "14")]
		public void CopyTo(T[] array, int index)
		{
		}

		/// <summary>Determines whether an element is in the <see cref="T:System.Collections.ObjectModel.Collection`1" />.</summary>
		/// <param name="item">The object to locate in the <see cref="T:System.Collections.ObjectModel.Collection`1" />. The value can be <see langword="null" /> for reference types.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="item" /> is found in the <see cref="T:System.Collections.ObjectModel.Collection`1" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06002934 RID: 10548 RVA: 0x000160B0 File Offset: 0x000142B0
		[Token(Token = "0x6002934")]
		[Address(RVA = "0xE3A170", Offset = "0xE39570", VA = "0x10E3A170", Slot = "13")]
		public bool Contains(T item)
		{
			return default(bool);
		}

		/// <summary>Returns an enumerator that iterates through the <see cref="T:System.Collections.ObjectModel.Collection`1" />.</summary>
		/// <returns>An <see cref="T:System.Collections.Generic.IEnumerator`1" /> for the <see cref="T:System.Collections.ObjectModel.Collection`1" />.</returns>
		// Token: 0x06002935 RID: 10549 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002935")]
		[Address(RVA = "0xE3A210", Offset = "0xE39610", VA = "0x10E3A210", Slot = "16")]
		public IEnumerator<T> GetEnumerator()
		{
			return null;
		}

		/// <summary>Searches for the specified object and returns the zero-based index of the first occurrence within the entire <see cref="T:System.Collections.ObjectModel.Collection`1" />.</summary>
		/// <param name="item">The object to locate in the <see cref="T:System.Collections.Generic.List`1" />. The value can be <see langword="null" /> for reference types.</param>
		/// <returns>The zero-based index of the first occurrence of <paramref name="item" /> within the entire <see cref="T:System.Collections.ObjectModel.Collection`1" />, if found; otherwise, -1.</returns>
		// Token: 0x06002936 RID: 10550 RVA: 0x000160C8 File Offset: 0x000142C8
		[Token(Token = "0x6002936")]
		[Address(RVA = "0xE3A260", Offset = "0xE39660", VA = "0x10E3A260", Slot = "6")]
		public int IndexOf(T item)
		{
			return 0;
		}

		/// <summary>Inserts an element into the <see cref="T:System.Collections.ObjectModel.Collection`1" /> at the specified index.</summary>
		/// <param name="index">The zero-based index at which <paramref name="item" /> should be inserted.</param>
		/// <param name="item">The object to insert. The value can be <see langword="null" /> for reference types.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than zero.  
		/// -or-  
		/// <paramref name="index" /> is greater than <see cref="P:System.Collections.ObjectModel.Collection`1.Count" />.</exception>
		// Token: 0x06002937 RID: 10551 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002937")]
		[Address(RVA = "0xE3A300", Offset = "0xE39700", VA = "0x10E3A300", Slot = "7")]
		public void Insert(int index, T item)
		{
		}

		/// <summary>Removes the first occurrence of a specific object from the <see cref="T:System.Collections.ObjectModel.Collection`1" />.</summary>
		/// <param name="item">The object to remove from the <see cref="T:System.Collections.ObjectModel.Collection`1" />. The value can be <see langword="null" /> for reference types.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="item" /> is successfully removed; otherwise, <see langword="false" />.  This method also returns <see langword="false" /> if <paramref name="item" /> was not found in the original <see cref="T:System.Collections.ObjectModel.Collection`1" />.</returns>
		// Token: 0x06002938 RID: 10552 RVA: 0x000160E0 File Offset: 0x000142E0
		[Token(Token = "0x6002938")]
		[Address(RVA = "0xE3A580", Offset = "0xE39980", VA = "0x10E3A580", Slot = "15")]
		public bool Remove(T item)
		{
			return default(bool);
		}

		/// <summary>Removes the element at the specified index of the <see cref="T:System.Collections.ObjectModel.Collection`1" />.</summary>
		/// <param name="index">The zero-based index of the element to remove.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than zero.  
		/// -or-  
		/// <paramref name="index" /> is equal to or greater than <see cref="P:System.Collections.ObjectModel.Collection`1.Count" />.</exception>
		// Token: 0x06002939 RID: 10553 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002939")]
		[Address(RVA = "0xE3A420", Offset = "0xE39820", VA = "0x10E3A420", Slot = "28")]
		public void RemoveAt(int index)
		{
		}

		/// <summary>Removes all elements from the <see cref="T:System.Collections.ObjectModel.Collection`1" />.</summary>
		// Token: 0x0600293A RID: 10554 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600293A")]
		[Address(RVA = "0xE3A0B0", Offset = "0xE394B0", VA = "0x10E3A0B0", Slot = "34")]
		protected virtual void ClearItems()
		{
		}

		/// <summary>Inserts an element into the <see cref="T:System.Collections.ObjectModel.Collection`1" /> at the specified index.</summary>
		/// <param name="index">The zero-based index at which <paramref name="item" /> should be inserted.</param>
		/// <param name="item">The object to insert. The value can be <see langword="null" /> for reference types.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than zero.  
		/// -or-  
		/// <paramref name="index" /> is greater than <see cref="P:System.Collections.ObjectModel.Collection`1.Count" />.</exception>
		// Token: 0x0600293B RID: 10555 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600293B")]
		[Address(RVA = "0xE3A2B0", Offset = "0xE396B0", VA = "0x10E3A2B0", Slot = "35")]
		protected virtual void InsertItem(int index, T item)
		{
		}

		/// <summary>Removes the element at the specified index of the <see cref="T:System.Collections.ObjectModel.Collection`1" />.</summary>
		/// <param name="index">The zero-based index of the element to remove.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than zero.  
		/// -or-  
		/// <paramref name="index" /> is equal to or greater than <see cref="P:System.Collections.ObjectModel.Collection`1.Count" />.</exception>
		// Token: 0x0600293C RID: 10556 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600293C")]
		[Address(RVA = "0xE3A4E0", Offset = "0xE398E0", VA = "0x10E3A4E0", Slot = "36")]
		protected virtual void RemoveItem(int index)
		{
		}

		/// <summary>Replaces the element at the specified index.</summary>
		/// <param name="index">The zero-based index of the element to replace.</param>
		/// <param name="item">The new value for the element at the specified index. The value can be <see langword="null" /> for reference types.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than zero.  
		/// -or-  
		/// <paramref name="index" /> is greater than <see cref="P:System.Collections.ObjectModel.Collection`1.Count" />.</exception>
		// Token: 0x0600293D RID: 10557 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600293D")]
		[Address(RVA = "0xE3A630", Offset = "0xE39A30", VA = "0x10E3A630", Slot = "37")]
		protected virtual void SetItem(int index, T item)
		{
		}

		// Token: 0x1700063C RID: 1596
		// (get) Token: 0x0600293E RID: 10558 RVA: 0x000160F8 File Offset: 0x000142F8
		[Token(Token = "0x1700063C")]
		bool ICollection<!0>.IsReadOnly
		{
			[Token(Token = "0x600293E")]
			[Address(RVA = "0xE3A680", Offset = "0xE39A80", VA = "0x10E3A680", Slot = "10")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Returns an enumerator that iterates through a collection.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> that can be used to iterate through the collection.</returns>
		// Token: 0x0600293F RID: 10559 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600293F")]
		[Address(RVA = "0xE3AB40", Offset = "0xE39F40", VA = "0x10E3AB40", Slot = "17")]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		/// <summary>Gets an object that can be used to synchronize access to the <see cref="T:System.Collections.ICollection" />.</summary>
		/// <returns>An object that can be used to synchronize access to the <see cref="T:System.Collections.ICollection" />.  In the default implementation of <see cref="T:System.Collections.ObjectModel.Collection`1" />, this property always returns the current instance.</returns>
		// Token: 0x1700063D RID: 1597
		// (get) Token: 0x06002940 RID: 10560 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700063D")]
		object ICollection.SyncRoot
		{
			[Token(Token = "0x6002940")]
			[Address(RVA = "0xE3AAB0", Offset = "0xE39EB0", VA = "0x10E3AAB0", Slot = "31")]
			get
			{
				return null;
			}
		}

		/// <summary>Copies the elements of the <see cref="T:System.Collections.ICollection" /> to an <see cref="T:System.Array" />, starting at a particular <see cref="T:System.Array" /> index.</summary>
		/// <param name="array">The one-dimensional <see cref="T:System.Array" /> that is the destination of the elements copied from <see cref="T:System.Collections.ICollection" />. The <see cref="T:System.Array" /> must have zero-based indexing.</param>
		/// <param name="index">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than zero.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="array" /> is multidimensional.  
		/// -or-  
		/// <paramref name="array" /> does not have zero-based indexing.  
		/// -or-  
		/// The number of elements in the source <see cref="T:System.Collections.ICollection" /> is greater than the available space from <paramref name="index" /> to the end of the destination <paramref name="array" />.  
		/// -or-  
		/// The type of the source <see cref="T:System.Collections.ICollection" /> cannot be cast automatically to the type of the destination <paramref name="array" />.</exception>
		// Token: 0x06002941 RID: 10561 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002941")]
		[Address(RVA = "0xE3A6D0", Offset = "0xE39AD0", VA = "0x10E3A6D0", Slot = "29")]
		void ICollection.CopyTo(Array array, int index)
		{
		}

		/// <summary>Gets or sets the element at the specified index.</summary>
		/// <param name="index">The zero-based index of the element to get or set.</param>
		/// <returns>The element at the specified index.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is not a valid index in the <see cref="T:System.Collections.IList" />.</exception>
		/// <exception cref="T:System.ArgumentException">The property is set and <paramref name="value" /> is of a type that is not assignable to the <see cref="T:System.Collections.IList" />.</exception>
		// Token: 0x1700063E RID: 1598
		// (get) Token: 0x06002942 RID: 10562 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x06002943 RID: 10563 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700063E")]
		object IList.Item
		{
			[Token(Token = "0x6002942")]
			[Address(RVA = "0xE3B190", Offset = "0xE3A590", VA = "0x10E3B190", Slot = "18")]
			get
			{
				return null;
			}
			[Token(Token = "0x6002943")]
			[Address(RVA = "0xE3B1E0", Offset = "0xE3A5E0", VA = "0x10E3B1E0", Slot = "19")]
			set
			{
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Collections.IList" /> is read-only.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Collections.IList" /> is read-only; otherwise, <see langword="false" />.  In the default implementation of <see cref="T:System.Collections.ObjectModel.Collection`1" />, this property always returns <see langword="false" />.</returns>
		// Token: 0x1700063F RID: 1599
		// (get) Token: 0x06002944 RID: 10564 RVA: 0x00016110 File Offset: 0x00014310
		[Token(Token = "0x1700063F")]
		bool IList.IsReadOnly
		{
			[Token(Token = "0x6002944")]
			[Address(RVA = "0xE3A680", Offset = "0xE39A80", VA = "0x10E3A680", Slot = "23")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Collections.IList" /> has a fixed size.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Collections.IList" /> has a fixed size; otherwise, <see langword="false" />.  In the default implementation of <see cref="T:System.Collections.ObjectModel.Collection`1" />, this property always returns <see langword="false" />.</returns>
		// Token: 0x17000640 RID: 1600
		// (get) Token: 0x06002945 RID: 10565 RVA: 0x00016128 File Offset: 0x00014328
		[Token(Token = "0x17000640")]
		bool IList.IsFixedSize
		{
			[Token(Token = "0x6002945")]
			[Address(RVA = "0xE3B100", Offset = "0xE3A500", VA = "0x10E3B100", Slot = "24")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Adds an item to the <see cref="T:System.Collections.IList" />.</summary>
		/// <param name="value">The <see cref="T:System.Object" /> to add to the <see cref="T:System.Collections.IList" />.</param>
		/// <returns>The position into which the new element was inserted.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="value" /> is of a type that is not assignable to the <see cref="T:System.Collections.IList" />.</exception>
		// Token: 0x06002946 RID: 10566 RVA: 0x00016140 File Offset: 0x00014340
		[Token(Token = "0x6002946")]
		[Address(RVA = "0xE3AB90", Offset = "0xE39F90", VA = "0x10E3AB90", Slot = "20")]
		int IList.Add(object value)
		{
			return 0;
		}

		/// <summary>Determines whether the <see cref="T:System.Collections.IList" /> contains a specific value.</summary>
		/// <param name="value">The <see cref="T:System.Object" /> to locate in the <see cref="T:System.Collections.IList" />.</param>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Object" /> is found in the <see cref="T:System.Collections.IList" />; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="value" /> is of a type that is not assignable to the <see cref="T:System.Collections.IList" />.</exception>
		// Token: 0x06002947 RID: 10567 RVA: 0x00016158 File Offset: 0x00014358
		[Token(Token = "0x6002947")]
		[Address(RVA = "0xE3AD50", Offset = "0xE3A150", VA = "0x10E3AD50", Slot = "21")]
		bool IList.Contains(object value)
		{
			return default(bool);
		}

		/// <summary>Determines the index of a specific item in the <see cref="T:System.Collections.IList" />.</summary>
		/// <param name="value">The <see cref="T:System.Object" /> to locate in the <see cref="T:System.Collections.IList" />.</param>
		/// <returns>The index of <paramref name="value" /> if found in the list; otherwise, -1.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="value" /> is of a type that is not assignable to the <see cref="T:System.Collections.IList" />.</exception>
		// Token: 0x06002948 RID: 10568 RVA: 0x00016170 File Offset: 0x00014370
		[Token(Token = "0x6002948")]
		[Address(RVA = "0xE3ADE0", Offset = "0xE3A1E0", VA = "0x10E3ADE0", Slot = "25")]
		int IList.IndexOf(object value)
		{
			return 0;
		}

		/// <summary>Inserts an item into the <see cref="T:System.Collections.IList" /> at the specified index.</summary>
		/// <param name="index">The zero-based index at which <paramref name="value" /> should be inserted.</param>
		/// <param name="value">The <see cref="T:System.Object" /> to insert into the <see cref="T:System.Collections.IList" />.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is not a valid index in the <see cref="T:System.Collections.IList" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="value" /> is of a type that is not assignable to the <see cref="T:System.Collections.IList" />.</exception>
		// Token: 0x06002949 RID: 10569 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002949")]
		[Address(RVA = "0xE3AE70", Offset = "0xE3A270", VA = "0x10E3AE70", Slot = "26")]
		void IList.Insert(int index, object value)
		{
		}

		/// <summary>Removes the first occurrence of a specific object from the <see cref="T:System.Collections.IList" />.</summary>
		/// <param name="value">The <see cref="T:System.Object" /> to remove from the <see cref="T:System.Collections.IList" />.</param>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="value" /> is of a type that is not assignable to the <see cref="T:System.Collections.IList" />.</exception>
		// Token: 0x0600294A RID: 10570 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600294A")]
		[Address(RVA = "0xE3B030", Offset = "0xE3A430", VA = "0x10E3B030", Slot = "27")]
		void IList.Remove(object value)
		{
		}

		// Token: 0x0600294B RID: 10571 RVA: 0x00016188 File Offset: 0x00014388
		[Token(Token = "0x600294B")]
		[Address(RVA = "0xE3A3C0", Offset = "0xE397C0", VA = "0x10E3A3C0")]
		private static bool IsCompatibleObject(object value)
		{
			return default(bool);
		}

		// Token: 0x040017BC RID: 6076
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40017BC")]
		private IList<T> items;

		// Token: 0x040017BD RID: 6077
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40017BD")]
		[NonSerialized]
		private object _syncRoot;
	}
}
