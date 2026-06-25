using System;
using System.Collections.Generic;
using System.Diagnostics;
using Cpp2IlInjected;

namespace System.Collections.ObjectModel
{
	/// <summary>Provides the base class for a generic read-only collection.</summary>
	/// <typeparam name="T">The type of elements in the collection.</typeparam>
	// Token: 0x0200057B RID: 1403
	[Token(Token = "0x200057B")]
	[DebuggerTypeProxy(typeof(Mscorlib_CollectionDebugView<>))]
	[Attribute(Name = "DebuggerDisplayAttribute", RVA = "0x31370", Offset = "0x30770")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x31370", Offset = "0x30770")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x31370", Offset = "0x30770")]
	[Serializable]
	public class ReadOnlyCollection<T> : IList<!0>, ICollection<!0>, IEnumerable<!0>, IEnumerable, IList, ICollection, IReadOnlyList<!0>, IReadOnlyCollection<T>
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.ObjectModel.ReadOnlyCollection`1" /> class that is a read-only wrapper around the specified list.</summary>
		/// <param name="list">The list to wrap.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="list" /> is <see langword="null" />.</exception>
		// Token: 0x0600295A RID: 10586 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600295A")]
		[Address(RVA = "0xE44D80", Offset = "0xE44180", VA = "0x10E44D80")]
		public ReadOnlyCollection(IList<T> list)
		{
		}

		/// <summary>Gets the number of elements contained in the <see cref="T:System.Collections.ObjectModel.ReadOnlyCollection`1" /> instance.</summary>
		/// <returns>The number of elements contained in the <see cref="T:System.Collections.ObjectModel.ReadOnlyCollection`1" /> instance.</returns>
		// Token: 0x17000643 RID: 1603
		// (get) Token: 0x0600295B RID: 10587 RVA: 0x000161B8 File Offset: 0x000143B8
		[Token(Token = "0x17000643")]
		public int Count
		{
			[Token(Token = "0x600295B")]
			[Address(RVA = "0xE44DC0", Offset = "0xE441C0", VA = "0x10E44DC0", Slot = "33")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets the element at the specified index.</summary>
		/// <param name="index">The zero-based index of the element to get.</param>
		/// <returns>The element at the specified index.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than zero.  
		/// -or-  
		/// <paramref name="index" /> is equal to or greater than <see cref="P:System.Collections.ObjectModel.ReadOnlyCollection`1.Count" />.</exception>
		// Token: 0x17000644 RID: 1604
		// (get) Token: 0x0600295C RID: 10588 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000644")]
		public T Item
		{
			[Token(Token = "0x600295C")]
			[Address(RVA = "0xE42730", Offset = "0xE41B30", VA = "0x10E42730", Slot = "32")]
			get
			{
				return null;
			}
		}

		/// <summary>Determines whether an element is in the <see cref="T:System.Collections.ObjectModel.ReadOnlyCollection`1" />.</summary>
		/// <param name="value">The object to locate in the <see cref="T:System.Collections.ObjectModel.ReadOnlyCollection`1" />. The value can be <see langword="null" /> for reference types.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="value" /> is found in the <see cref="T:System.Collections.ObjectModel.ReadOnlyCollection`1" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600295D RID: 10589 RVA: 0x000161D0 File Offset: 0x000143D0
		[Token(Token = "0x600295D")]
		[Address(RVA = "0xE420A0", Offset = "0xE414A0", VA = "0x10E420A0", Slot = "13")]
		public bool Contains(T value)
		{
			return default(bool);
		}

		/// <summary>Copies the entire <see cref="T:System.Collections.ObjectModel.ReadOnlyCollection`1" /> to a compatible one-dimensional <see cref="T:System.Array" />, starting at the specified index of the target array.</summary>
		/// <param name="array">The one-dimensional <see cref="T:System.Array" /> that is the destination of the elements copied from <see cref="T:System.Collections.ObjectModel.ReadOnlyCollection`1" />. The <see cref="T:System.Array" /> must have zero-based indexing.</param>
		/// <param name="index">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than zero.</exception>
		/// <exception cref="T:System.ArgumentException">The number of elements in the source <see cref="T:System.Collections.ObjectModel.ReadOnlyCollection`1" /> is greater than the available space from <paramref name="index" /> to the end of the destination <paramref name="array" />.</exception>
		// Token: 0x0600295E RID: 10590 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600295E")]
		[Address(RVA = "0xE42130", Offset = "0xE41530", VA = "0x10E42130", Slot = "14")]
		public void CopyTo(T[] array, int index)
		{
		}

		/// <summary>Returns an enumerator that iterates through the <see cref="T:System.Collections.ObjectModel.ReadOnlyCollection`1" />.</summary>
		/// <returns>An <see cref="T:System.Collections.Generic.IEnumerator`1" /> for the <see cref="T:System.Collections.ObjectModel.ReadOnlyCollection`1" />.</returns>
		// Token: 0x0600295F RID: 10591 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600295F")]
		[Address(RVA = "0xE3B3C0", Offset = "0xE3A7C0", VA = "0x10E3B3C0", Slot = "16")]
		public IEnumerator<T> GetEnumerator()
		{
			return null;
		}

		/// <summary>Searches for the specified object and returns the zero-based index of the first occurrence within the entire <see cref="T:System.Collections.ObjectModel.ReadOnlyCollection`1" />.</summary>
		/// <param name="value">The object to locate in the <see cref="T:System.Collections.Generic.List`1" />. The value can be <see langword="null" /> for reference types.</param>
		/// <returns>The zero-based index of the first occurrence of <paramref name="item" /> within the entire <see cref="T:System.Collections.ObjectModel.ReadOnlyCollection`1" />, if found; otherwise, -1.</returns>
		// Token: 0x06002960 RID: 10592 RVA: 0x000161E8 File Offset: 0x000143E8
		[Token(Token = "0x6002960")]
		[Address(RVA = "0xE42300", Offset = "0xE41700", VA = "0x10E42300", Slot = "6")]
		public int IndexOf(T value)
		{
			return 0;
		}

		// Token: 0x17000645 RID: 1605
		// (get) Token: 0x06002961 RID: 10593 RVA: 0x00016200 File Offset: 0x00014400
		[Token(Token = "0x17000645")]
		bool ICollection<!0>.IsReadOnly
		{
			[Token(Token = "0x6002961")]
			[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "10")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000646 RID: 1606
		// (get) Token: 0x06002962 RID: 10594 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x06002963 RID: 10595 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000646")]
		T IList<!0>.Item
		{
			[Token(Token = "0x6002962")]
			[Address(RVA = "0xE42730", Offset = "0xE41B30", VA = "0x10E42730", Slot = "4")]
			get
			{
				return null;
			}
			[Token(Token = "0x6002963")]
			[Address(RVA = "0xE426B0", Offset = "0xE41AB0", VA = "0x10E426B0", Slot = "5")]
			set
			{
			}
		}

		// Token: 0x06002964 RID: 10596 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002964")]
		[Address(RVA = "0xE426B0", Offset = "0xE41AB0", VA = "0x10E426B0", Slot = "11")]
		void ICollection<!0>.Add(T value)
		{
		}

		// Token: 0x06002965 RID: 10597 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002965")]
		[Address(RVA = "0xE426B0", Offset = "0xE41AB0", VA = "0x10E426B0", Slot = "12")]
		void ICollection<!0>.Clear()
		{
		}

		// Token: 0x06002966 RID: 10598 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002966")]
		[Address(RVA = "0xE426B0", Offset = "0xE41AB0", VA = "0x10E426B0", Slot = "7")]
		void IList<!0>.Insert(int index, T value)
		{
		}

		// Token: 0x06002967 RID: 10599 RVA: 0x00016218 File Offset: 0x00014418
		[Token(Token = "0x6002967")]
		[Address(RVA = "0xE426C0", Offset = "0xE41AC0", VA = "0x10E426C0", Slot = "15")]
		bool ICollection<!0>.Remove(T value)
		{
			return default(bool);
		}

		// Token: 0x06002968 RID: 10600 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002968")]
		[Address(RVA = "0xE426B0", Offset = "0xE41AB0", VA = "0x10E426B0", Slot = "8")]
		void IList<!0>.RemoveAt(int index)
		{
		}

		/// <summary>Returns an enumerator that iterates through a collection.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> that can be used to iterate through the collection.</returns>
		// Token: 0x06002969 RID: 10601 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002969")]
		[Address(RVA = "0xE44450", Offset = "0xE43850", VA = "0x10E44450", Slot = "17")]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		/// <summary>Gets an object that can be used to synchronize access to the <see cref="T:System.Collections.ICollection" />.</summary>
		/// <returns>An object that can be used to synchronize access to the <see cref="T:System.Collections.ICollection" />.  In the default implementation of <see cref="T:System.Collections.ObjectModel.ReadOnlyCollection`1" />, this property always returns the current instance.</returns>
		// Token: 0x17000647 RID: 1607
		// (get) Token: 0x0600296A RID: 10602 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000647")]
		object ICollection.SyncRoot
		{
			[Token(Token = "0x600296A")]
			[Address(RVA = "0xE440E0", Offset = "0xE434E0", VA = "0x10E440E0", Slot = "31")]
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
		// Token: 0x0600296B RID: 10603 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600296B")]
		[Address(RVA = "0xE427F0", Offset = "0xE41BF0", VA = "0x10E427F0", Slot = "29")]
		void ICollection.CopyTo(Array array, int index)
		{
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Collections.IList" /> has a fixed size.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Collections.IList" /> has a fixed size; otherwise, <see langword="false" />.  In the default implementation of <see cref="T:System.Collections.ObjectModel.ReadOnlyCollection`1" />, this property always returns <see langword="true" />.</returns>
		// Token: 0x17000648 RID: 1608
		// (get) Token: 0x0600296C RID: 10604 RVA: 0x00016230 File Offset: 0x00014430
		[Token(Token = "0x17000648")]
		bool IList.IsFixedSize
		{
			[Token(Token = "0x600296C")]
			[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "24")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Collections.IList" /> is read-only.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Collections.IList" /> is read-only; otherwise, <see langword="false" />.  In the default implementation of <see cref="T:System.Collections.ObjectModel.ReadOnlyCollection`1" />, this property always returns <see langword="true" />.</returns>
		// Token: 0x17000649 RID: 1609
		// (get) Token: 0x0600296D RID: 10605 RVA: 0x00016248 File Offset: 0x00014448
		[Token(Token = "0x17000649")]
		bool IList.IsReadOnly
		{
			[Token(Token = "0x600296D")]
			[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "23")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets the element at the specified index. A <see cref="T:System.NotSupportedException" /> occurs if you try to set the item at the specified index.</summary>
		/// <param name="index">The zero-based index of the element to get.</param>
		/// <returns>The element at the specified index.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is not a valid index in the <see cref="T:System.Collections.IList" />.</exception>
		/// <exception cref="T:System.NotSupportedException">Always thrown if the property is set.</exception>
		// Token: 0x1700064A RID: 1610
		// (get) Token: 0x0600296E RID: 10606 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x0600296F RID: 10607 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700064A")]
		object IList.Item
		{
			[Token(Token = "0x600296E")]
			[Address(RVA = "0xE44D00", Offset = "0xE44100", VA = "0x10E44D00", Slot = "18")]
			get
			{
				return null;
			}
			[Token(Token = "0x600296F")]
			[Address(RVA = "0xE426B0", Offset = "0xE41AB0", VA = "0x10E426B0", Slot = "19")]
			set
			{
			}
		}

		/// <summary>Adds an item to the <see cref="T:System.Collections.IList" />.  This implementation always throws <see cref="T:System.NotSupportedException" />.</summary>
		/// <param name="value">The <see cref="T:System.Object" /> to add to the <see cref="T:System.Collections.IList" />.</param>
		/// <returns>The position into which the new element was inserted.</returns>
		/// <exception cref="T:System.NotSupportedException">Always thrown.</exception>
		// Token: 0x06002970 RID: 10608 RVA: 0x00016260 File Offset: 0x00014460
		[Token(Token = "0x6002970")]
		[Address(RVA = "0xE44590", Offset = "0xE43990", VA = "0x10E44590", Slot = "20")]
		int IList.Add(object value)
		{
			return 0;
		}

		/// <summary>Removes all items from the <see cref="T:System.Collections.IList" />.  This implementation always throws <see cref="T:System.NotSupportedException" />.</summary>
		/// <exception cref="T:System.NotSupportedException">Always thrown.</exception>
		// Token: 0x06002971 RID: 10609 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002971")]
		[Address(RVA = "0xE426B0", Offset = "0xE41AB0", VA = "0x10E426B0", Slot = "22")]
		void IList.Clear()
		{
		}

		// Token: 0x06002972 RID: 10610 RVA: 0x00016278 File Offset: 0x00014478
		[Token(Token = "0x6002972")]
		[Address(RVA = "0xE425A0", Offset = "0xE419A0", VA = "0x10E425A0")]
		private static bool IsCompatibleObject(object value)
		{
			return default(bool);
		}

		/// <summary>Determines whether the <see cref="T:System.Collections.IList" /> contains a specific value.</summary>
		/// <param name="value">The <see cref="T:System.Object" /> to locate in the <see cref="T:System.Collections.IList" />.</param>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Object" /> is found in the <see cref="T:System.Collections.IList" />; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="value" /> is not of the type specified for the generic type parameter <paramref name="T" />.</exception>
		// Token: 0x06002973 RID: 10611 RVA: 0x00016290 File Offset: 0x00014490
		[Token(Token = "0x6002973")]
		[Address(RVA = "0xE445A0", Offset = "0xE439A0", VA = "0x10E445A0", Slot = "21")]
		bool IList.Contains(object value)
		{
			return default(bool);
		}

		/// <summary>Determines the index of a specific item in the <see cref="T:System.Collections.IList" />.</summary>
		/// <param name="value">The <see cref="T:System.Object" /> to locate in the <see cref="T:System.Collections.IList" />.</param>
		/// <returns>The index of <paramref name="value" /> if found in the list; otherwise, -1.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="value" /> is not of the type specified for the generic type parameter <paramref name="T" />.</exception>
		// Token: 0x06002974 RID: 10612 RVA: 0x000162A8 File Offset: 0x000144A8
		[Token(Token = "0x6002974")]
		[Address(RVA = "0xE44880", Offset = "0xE43C80", VA = "0x10E44880", Slot = "25")]
		int IList.IndexOf(object value)
		{
			return 0;
		}

		/// <summary>Inserts an item to the <see cref="T:System.Collections.IList" /> at the specified index.  This implementation always throws <see cref="T:System.NotSupportedException" />.</summary>
		/// <param name="index">The zero-based index at which <paramref name="value" /> should be inserted.</param>
		/// <param name="value">The <see cref="T:System.Object" /> to insert into the <see cref="T:System.Collections.IList" />.</param>
		/// <exception cref="T:System.NotSupportedException">Always thrown.</exception>
		// Token: 0x06002975 RID: 10613 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002975")]
		[Address(RVA = "0xE426B0", Offset = "0xE41AB0", VA = "0x10E426B0", Slot = "26")]
		void IList.Insert(int index, object value)
		{
		}

		/// <summary>Removes the first occurrence of a specific object from the <see cref="T:System.Collections.IList" />.  This implementation always throws <see cref="T:System.NotSupportedException" />.</summary>
		/// <param name="value">The <see cref="T:System.Object" /> to remove from the <see cref="T:System.Collections.IList" />.</param>
		/// <exception cref="T:System.NotSupportedException">Always thrown.</exception>
		// Token: 0x06002976 RID: 10614 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002976")]
		[Address(RVA = "0xE426B0", Offset = "0xE41AB0", VA = "0x10E426B0", Slot = "27")]
		void IList.Remove(object value)
		{
		}

		/// <summary>Removes the <see cref="T:System.Collections.IList" /> item at the specified index.  This implementation always throws <see cref="T:System.NotSupportedException" />.</summary>
		/// <param name="index">The zero-based index of the item to remove.</param>
		/// <exception cref="T:System.NotSupportedException">Always thrown.</exception>
		// Token: 0x06002977 RID: 10615 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002977")]
		[Address(RVA = "0xE426B0", Offset = "0xE41AB0", VA = "0x10E426B0", Slot = "28")]
		void IList.RemoveAt(int index)
		{
		}

		// Token: 0x040017C2 RID: 6082
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40017C2")]
		private IList<T> list;

		// Token: 0x040017C3 RID: 6083
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40017C3")]
		[NonSerialized]
		private object _syncRoot;
	}
}
