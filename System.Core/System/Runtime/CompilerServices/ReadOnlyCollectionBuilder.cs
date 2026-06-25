using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Cpp2IlInjected;

namespace System.Runtime.CompilerServices
{
	/// <summary>The builder for read only collection.</summary>
	/// <typeparam name="T">The type of the collection element.</typeparam>
	// Token: 0x0200024B RID: 587
	[Token(Token = "0x200024B")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	[Serializable]
	public sealed class ReadOnlyCollectionBuilder<T> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, IList, ICollection
	{
		/// <summary>Constructs a ReadOnlyCollectionBuilder.</summary>
		// Token: 0x06000B0C RID: 2828 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B0C")]
		[Address(RVA = "0xB43720", Offset = "0xB42B20", VA = "0x10B43720")]
		public ReadOnlyCollectionBuilder()
		{
		}

		/// <summary>Constructs a ReadOnlyCollectionBuilder with a given initial capacity. The contents are empty but builder will have reserved room for the given number of elements before any reallocations are required.</summary>
		/// <param name="capacity">Initial capacity.</param>
		// Token: 0x06000B0D RID: 2829 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B0D")]
		[Address(RVA = "0xB43680", Offset = "0xB42A80", VA = "0x10B43680")]
		public ReadOnlyCollectionBuilder(int capacity)
		{
		}

		/// <summary>Gets and sets the capacity of this ReadOnlyCollectionBuilder.</summary>
		/// <returns>The capacity of this ReadOnlyCollectionBuilder.</returns>
		// Token: 0x17000248 RID: 584
		// (set) Token: 0x06000B0E RID: 2830 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000248")]
		public int Capacity
		{
			[Token(Token = "0x6000B0E")]
			[Address(RVA = "0xB437E0", Offset = "0xB42BE0", VA = "0x10B437E0")]
			set
			{
			}
		}

		/// <summary>Returns number of elements in the ReadOnlyCollectionBuilder.</summary>
		/// <returns>The number of elements in the ReadOnlyCollectionBuilder.</returns>
		// Token: 0x17000249 RID: 585
		// (get) Token: 0x06000B0F RID: 2831 RVA: 0x00005F70 File Offset: 0x00004170
		[Token(Token = "0x17000249")]
		public int Count
		{
			[Token(Token = "0x6000B0F")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "30")]
			get
			{
				return 0;
			}
		}

		/// <summary>Returns the index of the first occurrence of a given value in the builder.</summary>
		/// <param name="item">An item to search for.</param>
		/// <returns>The index of the first occurrence of an item.</returns>
		// Token: 0x06000B10 RID: 2832 RVA: 0x00005F88 File Offset: 0x00004188
		[Token(Token = "0x6000B10")]
		[Address(RVA = "0xB42C10", Offset = "0xB42010", VA = "0x10B42C10", Slot = "6")]
		public int IndexOf(T item)
		{
			return 0;
		}

		/// <summary>Inserts an item to the <see cref="T:System.Runtime.CompilerServices.ReadOnlyCollectionBuilder`1" /> at the specified index.</summary>
		/// <param name="index">The zero-based index at which item should be inserted.</param>
		/// <param name="item">The object to insert into the <see cref="T:System.Runtime.CompilerServices.ReadOnlyCollectionBuilder`1" />.</param>
		// Token: 0x06000B11 RID: 2833 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B11")]
		[Address(RVA = "0xB42C40", Offset = "0xB42040", VA = "0x10B42C40", Slot = "7")]
		public void Insert(int index, T item)
		{
		}

		/// <summary>Removes the <see cref="T:System.Runtime.CompilerServices.ReadOnlyCollectionBuilder`1" /> item at the specified index.</summary>
		/// <param name="index">The zero-based index of the item to remove.</param>
		// Token: 0x06000B12 RID: 2834 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B12")]
		[Address(RVA = "0xB42D80", Offset = "0xB42180", VA = "0x10B42D80", Slot = "28")]
		public void RemoveAt(int index)
		{
		}

		/// <summary>Gets or sets the element at the specified index.</summary>
		/// <param name="index">The zero-based index of the element to get or set.</param>
		/// <returns>The element at the specified index.</returns>
		// Token: 0x1700024A RID: 586
		// (get) Token: 0x06000B13 RID: 2835 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000B14 RID: 2836 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700024A")]
		public T Item
		{
			[Token(Token = "0x6000B13")]
			[Address(RVA = "0xB43760", Offset = "0xB42B60", VA = "0x10B43760", Slot = "4")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000B14")]
			[Address(RVA = "0xB438B0", Offset = "0xB42CB0", VA = "0x10B438B0", Slot = "5")]
			set
			{
			}
		}

		/// <summary>Adds an item to the <see cref="T:System.Runtime.CompilerServices.ReadOnlyCollectionBuilder`1" />.</summary>
		/// <param name="item">The object to add to the <see cref="T:System.Runtime.CompilerServices.ReadOnlyCollectionBuilder`1" />.</param>
		// Token: 0x06000B15 RID: 2837 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B15")]
		[Address(RVA = "0xB42A40", Offset = "0xB41E40", VA = "0x10B42A40", Slot = "11")]
		public void Add(T item)
		{
		}

		/// <summary>Removes all items from the <see cref="T:System.Runtime.CompilerServices.ReadOnlyCollectionBuilder`1" />.</summary>
		// Token: 0x06000B16 RID: 2838 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B16")]
		[Address(RVA = "0x6C9650", Offset = "0x6C8A50", VA = "0x106C9650", Slot = "22")]
		public void Clear()
		{
		}

		/// <summary>Determines whether the <see cref="T:System.Runtime.CompilerServices.ReadOnlyCollectionBuilder`1" /> contains a specific value</summary>
		/// <param name="item">the object to locate in the <see cref="T:System.Runtime.CompilerServices.ReadOnlyCollectionBuilder`1" />.</param>
		/// <returns>true if item is found in the <see cref="T:System.Runtime.CompilerServices.ReadOnlyCollectionBuilder`1" />; otherwise, false.</returns>
		// Token: 0x06000B17 RID: 2839 RVA: 0x00005FA0 File Offset: 0x000041A0
		[Token(Token = "0x6000B17")]
		[Address(RVA = "0xB42AB0", Offset = "0xB41EB0", VA = "0x10B42AB0", Slot = "13")]
		public bool Contains(T item)
		{
			return default(bool);
		}

		/// <summary>Copies the elements of the <see cref="T:System.Runtime.CompilerServices.ReadOnlyCollectionBuilder`1" /> to an <see cref="T:System.Array" />, starting at particular <see cref="T:System.Array" /> index.</summary>
		/// <param name="array">The one-dimensional <see cref="T:System.Array" /> that is the destination of the elements copied from <see cref="T:System.Runtime.CompilerServices.ReadOnlyCollectionBuilder`1" />.</param>
		/// <param name="arrayIndex">The zero-based index in array at which copying begins.</param>
		// Token: 0x06000B18 RID: 2840 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B18")]
		[Address(RVA = "0x6C99D0", Offset = "0x6C8DD0", VA = "0x106C99D0", Slot = "14")]
		public void CopyTo(T[] array, int arrayIndex)
		{
		}

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x06000B19 RID: 2841 RVA: 0x00005FB8 File Offset: 0x000041B8
		[Token(Token = "0x1700024B")]
		bool ICollection<!0>.IsReadOnly
		{
			[Token(Token = "0x6000B19")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "10")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Removes the first occurrence of a specific object from the <see cref="T:System.Runtime.CompilerServices.ReadOnlyCollectionBuilder`1" />.</summary>
		/// <param name="item">The object to remove from the <see cref="T:System.Runtime.CompilerServices.ReadOnlyCollectionBuilder`1" />.</param>
		/// <returns>true if item was successfully removed from the <see cref="T:System.Runtime.CompilerServices.ReadOnlyCollectionBuilder`1" />; otherwise, false. This method also returns false if item is not found in the original <see cref="T:System.Runtime.CompilerServices.ReadOnlyCollectionBuilder`1" />.</returns>
		// Token: 0x06000B1A RID: 2842 RVA: 0x00005FD0 File Offset: 0x000041D0
		[Token(Token = "0x6000B1A")]
		[Address(RVA = "0xB42E30", Offset = "0xB42230", VA = "0x10B42E30", Slot = "15")]
		public bool Remove(T item)
		{
			return default(bool);
		}

		/// <summary>Returns an enumerator that iterates through the collection.</summary>
		/// <returns>A <see cref="T:System.Collections.Generic.IEnumerator`1" /> that can be used to iterate through the collection.</returns>
		// Token: 0x06000B1B RID: 2843 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B1B")]
		[Address(RVA = "0xB42BC0", Offset = "0xB41FC0", VA = "0x10B42BC0", Slot = "16")]
		public IEnumerator<T> GetEnumerator()
		{
			return null;
		}

		/// <summary>Returns an enumerator that iterates through the collection.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> that can be used to iterate through the collection.</returns>
		// Token: 0x06000B1C RID: 2844 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B1C")]
		[Address(RVA = "0xB42F30", Offset = "0xB42330", VA = "0x10B42F30", Slot = "17")]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Collections.IList" /> is read-only.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Collections.IList" /> is read-only; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700024C RID: 588
		// (get) Token: 0x06000B1D RID: 2845 RVA: 0x00005FE8 File Offset: 0x000041E8
		[Token(Token = "0x1700024C")]
		bool IList.IsReadOnly
		{
			[Token(Token = "0x6000B1D")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "23")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Adds an item to the <see cref="T:System.Collections.IList" />.</summary>
		/// <param name="value">The <see cref="T:System.Object" /> to add to the <see cref="T:System.Collections.IList" />.</param>
		/// <returns>The position into which the new element was inserted.</returns>
		// Token: 0x06000B1E RID: 2846 RVA: 0x00006000 File Offset: 0x00004200
		[Token(Token = "0x6000B1E")]
		[Address(RVA = "0xB42F60", Offset = "0xB42360", VA = "0x10B42F60", Slot = "20")]
		int IList.Add(object value)
		{
			return 0;
		}

		/// <summary>Determines whether the <see cref="T:System.Collections.IList" /> contains a specific value.</summary>
		/// <param name="value">The <see cref="T:System.Object" /> to locate in the <see cref="T:System.Collections.IList" />.</param>
		/// <returns>
		///     <see langword="true" /> if <paramref name="item" /> is found in the <see cref="T:System.Collections.IList" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000B1F RID: 2847 RVA: 0x00006018 File Offset: 0x00004218
		[Token(Token = "0x6000B1F")]
		[Address(RVA = "0xB430F0", Offset = "0xB424F0", VA = "0x10B430F0", Slot = "21")]
		bool IList.Contains(object value)
		{
			return default(bool);
		}

		/// <summary>Determines the index of a specific item in the <see cref="T:System.Collections.IList" />.</summary>
		/// <param name="value">The object to locate in the <see cref="T:System.Collections.IList" />.</param>
		/// <returns>The index of <paramref name="item" /> if found in the list; otherwise, –1.</returns>
		// Token: 0x06000B20 RID: 2848 RVA: 0x00006030 File Offset: 0x00004230
		[Token(Token = "0x6000B20")]
		[Address(RVA = "0xB43180", Offset = "0xB42580", VA = "0x10B43180", Slot = "25")]
		int IList.IndexOf(object value)
		{
			return 0;
		}

		/// <summary>Inserts an item to the <see cref="T:System.Collections.IList" /> at the specified index.</summary>
		/// <param name="index">The zero-based index at which <paramref name="item" /> should be inserted.</param>
		/// <param name="value">The object to insert into the <see cref="T:System.Collections.IList" />.</param>
		// Token: 0x06000B21 RID: 2849 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B21")]
		[Address(RVA = "0xB43210", Offset = "0xB42610", VA = "0x10B43210", Slot = "26")]
		void IList.Insert(int index, object value)
		{
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Collections.IList" /> has a fixed size.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Collections.IList" /> has a fixed size; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700024D RID: 589
		// (get) Token: 0x06000B22 RID: 2850 RVA: 0x00006048 File Offset: 0x00004248
		[Token(Token = "0x1700024D")]
		bool IList.IsFixedSize
		{
			[Token(Token = "0x6000B22")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "24")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Removes the first occurrence of a specific object from the <see cref="T:System.Collections.IList" />.</summary>
		/// <param name="value">The object to remove from the <see cref="T:System.Collections.IList" />.</param>
		// Token: 0x06000B23 RID: 2851 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B23")]
		[Address(RVA = "0xB43390", Offset = "0xB42790", VA = "0x10B43390", Slot = "27")]
		void IList.Remove(object value)
		{
		}

		/// <summary>Gets or sets the element at the specified index.</summary>
		/// <param name="index">The zero-based index of the element to get or set.</param>
		/// <returns>The element at the specified index.</returns>
		// Token: 0x1700024E RID: 590
		// (get) Token: 0x06000B24 RID: 2852 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000B25 RID: 2853 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700024E")]
		object IList.Item
		{
			[Token(Token = "0x6000B24")]
			[Address(RVA = "0xB43420", Offset = "0xB42820", VA = "0x10B43420", Slot = "18")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000B25")]
			[Address(RVA = "0xB43450", Offset = "0xB42850", VA = "0x10B43450", Slot = "19")]
			set
			{
			}
		}

		/// <summary>Copies the elements of the <see cref="T:System.Collections.Generic.ICollection`1" /> to an array, starting at the specified array index.</summary>
		/// <param name="array">The one-dimensional array that is the destination of the elements copied from <see cref="T:System.Collections.Generic.ICollection`1" />. The array must have zero-based indexing.</param>
		/// <param name="index">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		// Token: 0x06000B26 RID: 2854 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B26")]
		[Address(RVA = "0xB42E80", Offset = "0xB42280", VA = "0x10B42E80", Slot = "29")]
		void ICollection.CopyTo(Array array, int index)
		{
		}

		/// <summary>Gets an object that can be used to synchronize access to the <see cref="T:System.Collections.ICollection" />.</summary>
		/// <returns>An object that can be used to synchronize access to the <see cref="T:System.Collections.ICollection" />.</returns>
		// Token: 0x1700024F RID: 591
		// (get) Token: 0x06000B27 RID: 2855 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700024F")]
		object ICollection.SyncRoot
		{
			[Token(Token = "0x6000B27")]
			[Address(RVA = "0x2903E0", Offset = "0x28F7E0", VA = "0x102903E0", Slot = "31")]
			get
			{
				return null;
			}
		}

		/// <summary>Copies the elements of the <see cref="T:System.Runtime.CompilerServices.ReadOnlyCollectionBuilder`1" /> to a new array.</summary>
		/// <returns>An array containing copies of the elements of the <see cref="T:System.Runtime.CompilerServices.ReadOnlyCollectionBuilder`1" />.</returns>
		// Token: 0x06000B28 RID: 2856 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B28")]
		[Address(RVA = "0x6CF420", Offset = "0x6CE820", VA = "0x106CF420")]
		public T[] ToArray()
		{
			return null;
		}

		/// <summary>Creates a <see cref="T:System.Collections.ObjectModel.ReadOnlyCollection`1" /> containing all of the elements of the <see cref="T:System.Runtime.CompilerServices.ReadOnlyCollectionBuilder`1" />, avoiding copying the elements to the new array if possible. Resets the <see cref="T:System.Runtime.CompilerServices.ReadOnlyCollectionBuilder`1" /> after the <see cref="T:System.Collections.ObjectModel.ReadOnlyCollection`1" /> has been created.</summary>
		/// <returns>A new instance of <see cref="T:System.Collections.ObjectModel.ReadOnlyCollection`1" />.</returns>
		// Token: 0x06000B29 RID: 2857 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B29")]
		[Address(RVA = "0xB435D0", Offset = "0xB429D0", VA = "0x10B435D0")]
		public ReadOnlyCollection<T> ToReadOnlyCollection()
		{
			return null;
		}

		// Token: 0x06000B2A RID: 2858 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B2A")]
		[Address(RVA = "0xB42B70", Offset = "0xB41F70", VA = "0x10B42B70")]
		private void EnsureCapacity(int min)
		{
		}

		// Token: 0x06000B2B RID: 2859 RVA: 0x00006060 File Offset: 0x00004260
		[Token(Token = "0x6000B2B")]
		[Address(RVA = "0xB42D20", Offset = "0xB42120", VA = "0x10B42D20")]
		private static bool IsCompatibleObject(object value)
		{
			return default(bool);
		}

		// Token: 0x06000B2C RID: 2860 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B2C")]
		[Address(RVA = "0xB43660", Offset = "0xB42A60", VA = "0x10B43660")]
		private static void ValidateNullValue(object value, string argument)
		{
		}

		// Token: 0x040003FD RID: 1021
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40003FD")]
		private T[] _items;

		// Token: 0x040003FE RID: 1022
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40003FE")]
		private int _size;

		// Token: 0x040003FF RID: 1023
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40003FF")]
		private int _version;

		// Token: 0x0200024C RID: 588
		[Token(Token = "0x200024C")]
		[Serializable]
		private class Enumerator : IEnumerator<!0>, IDisposable, IEnumerator
		{
			// Token: 0x06000B2D RID: 2861 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000B2D")]
			[Address(RVA = "0xB41040", Offset = "0xB40440", VA = "0x10B41040")]
			internal Enumerator(ReadOnlyCollectionBuilder<T> builder)
			{
			}

			// Token: 0x17000250 RID: 592
			// (get) Token: 0x06000B2E RID: 2862 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000250")]
			public T Current
			{
				[Token(Token = "0x6000B2E")]
				[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570", Slot = "4")]
				get
				{
					return null;
				}
			}

			// Token: 0x06000B2F RID: 2863 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000B2F")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
			public void Dispose()
			{
			}

			// Token: 0x17000251 RID: 593
			// (get) Token: 0x06000B30 RID: 2864 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000251")]
			object IEnumerator.Current
			{
				[Token(Token = "0x6000B30")]
				[Address(RVA = "0xB40FE0", Offset = "0xB403E0", VA = "0x10B40FE0", Slot = "7")]
				get
				{
					return null;
				}
			}

			// Token: 0x06000B31 RID: 2865 RVA: 0x00006078 File Offset: 0x00004278
			[Token(Token = "0x6000B31")]
			[Address(RVA = "0xB40EE0", Offset = "0xB402E0", VA = "0x10B40EE0", Slot = "6")]
			public bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x06000B32 RID: 2866 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000B32")]
			[Address(RVA = "0xB40F80", Offset = "0xB40380", VA = "0x10B40F80", Slot = "8")]
			void IEnumerator.Reset()
			{
			}

			// Token: 0x04000400 RID: 1024
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000400")]
			private readonly ReadOnlyCollectionBuilder<T> _builder;

			// Token: 0x04000401 RID: 1025
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000401")]
			private readonly int _version;

			// Token: 0x04000402 RID: 1026
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000402")]
			private int _index;

			// Token: 0x04000403 RID: 1027
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000403")]
			private T _current;
		}
	}
}
