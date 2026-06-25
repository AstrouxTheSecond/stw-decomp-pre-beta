using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Collections.Specialized
{
	/// <summary>Represents a collection of key/value pairs that are accessible by the key or index.</summary>
	// Token: 0x0200022D RID: 557
	[Token(Token = "0x200022D")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	[Serializable]
	public class OrderedDictionary : IDictionary, ICollection, IEnumerable, ISerializable, IDeserializationCallback
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.Specialized.OrderedDictionary" /> class.</summary>
		// Token: 0x06000D4F RID: 3407 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D4F")]
		[Address(RVA = "0x7A9AC0", Offset = "0x7A8EC0", VA = "0x107A9AC0")]
		public OrderedDictionary()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.Specialized.OrderedDictionary" /> class using the specified initial capacity.</summary>
		/// <param name="capacity">The initial number of elements that the <see cref="T:System.Collections.Specialized.OrderedDictionary" /> collection can contain.</param>
		// Token: 0x06000D50 RID: 3408 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D50")]
		[Address(RVA = "0x7A9A90", Offset = "0x7A8E90", VA = "0x107A9A90")]
		public OrderedDictionary(int capacity)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.Specialized.OrderedDictionary" /> class using the specified initial capacity and comparer.</summary>
		/// <param name="capacity">The initial number of elements that the <see cref="T:System.Collections.Specialized.OrderedDictionary" /> collection can contain.</param>
		/// <param name="comparer">The <see cref="T:System.Collections.IComparer" /> to use to determine whether two keys are equal.  
		///  -or-  
		///  <see langword="null" /> to use the default comparer, which is each key's implementation of <see cref="M:System.Object.Equals(System.Object)" />.</param>
		// Token: 0x06000D51 RID: 3409 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D51")]
		[Address(RVA = "0x7A9B10", Offset = "0x7A8F10", VA = "0x107A9B10")]
		public OrderedDictionary(int capacity, IEqualityComparer comparer)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.Specialized.OrderedDictionary" /> class that is serializable using the specified <see cref="T:System.Runtime.Serialization.SerializationInfo" /> and <see cref="T:System.Runtime.Serialization.StreamingContext" /> objects.</summary>
		/// <param name="info">A <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object containing the information required to serialize the <see cref="T:System.Collections.Specialized.OrderedDictionary" /> collection.</param>
		/// <param name="context">A <see cref="T:System.Runtime.Serialization.StreamingContext" /> object containing the source and destination of the serialized stream associated with the <see cref="T:System.Collections.Specialized.OrderedDictionary" />.</param>
		// Token: 0x06000D52 RID: 3410 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D52")]
		[Address(RVA = "0x7A9AF0", Offset = "0x7A8EF0", VA = "0x107A9AF0")]
		protected OrderedDictionary(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Gets the number of key/values pairs contained in the <see cref="T:System.Collections.Specialized.OrderedDictionary" /> collection.</summary>
		/// <returns>The number of key/value pairs contained in the <see cref="T:System.Collections.Specialized.OrderedDictionary" /> collection.</returns>
		// Token: 0x170002AF RID: 687
		// (get) Token: 0x06000D53 RID: 3411 RVA: 0x00006CA8 File Offset: 0x00004EA8
		[Token(Token = "0x170002AF")]
		public int Count
		{
			[Token(Token = "0x6000D53")]
			[Address(RVA = "0x7A9B40", Offset = "0x7A8F40", VA = "0x107A9B40", Slot = "15")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Collections.Specialized.OrderedDictionary" /> collection is read-only.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Collections.Specialized.OrderedDictionary" /> collection is read-only; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x06000D54 RID: 3412 RVA: 0x00006CC0 File Offset: 0x00004EC0
		[Token(Token = "0x170002B0")]
		public bool IsReadOnly
		{
			[Token(Token = "0x6000D54")]
			[Address(RVA = "0x1A2100", Offset = "0x1A1500", VA = "0x101A2100", Slot = "11")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets an <see cref="T:System.Collections.ICollection" /> object containing the keys in the <see cref="T:System.Collections.Specialized.OrderedDictionary" /> collection.</summary>
		/// <returns>An <see cref="T:System.Collections.ICollection" /> object containing the keys in the <see cref="T:System.Collections.Specialized.OrderedDictionary" /> collection.</returns>
		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x06000D55 RID: 3413 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002B1")]
		public ICollection Keys
		{
			[Token(Token = "0x6000D55")]
			[Address(RVA = "0x7A9BF0", Offset = "0x7A8FF0", VA = "0x107A9BF0", Slot = "6")]
			get
			{
				return null;
			}
		}

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x06000D56 RID: 3414 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002B2")]
		private ArrayList objectsArray
		{
			[Token(Token = "0x6000D56")]
			[Address(RVA = "0x7A9D30", Offset = "0x7A9130", VA = "0x107A9D30")]
			get
			{
				return null;
			}
		}

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x06000D57 RID: 3415 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002B3")]
		private Hashtable objectsTable
		{
			[Token(Token = "0x6000D57")]
			[Address(RVA = "0x7A9D90", Offset = "0x7A9190", VA = "0x107A9D90")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets an object that can be used to synchronize access to the <see cref="T:System.Collections.Specialized.OrderedDictionary" /> object.</summary>
		/// <returns>An object that can be used to synchronize access to the <see cref="T:System.Collections.Specialized.OrderedDictionary" /> object.</returns>
		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x06000D58 RID: 3416 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002B4")]
		object ICollection.SyncRoot
		{
			[Token(Token = "0x6000D58")]
			[Address(RVA = "0x7A9970", Offset = "0x7A8D70", VA = "0x107A9970", Slot = "16")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the value with the specified key.</summary>
		/// <param name="key">The key of the value to get or set.</param>
		/// <returns>The value associated with the specified key. If the specified key is not found, attempting to get it returns <see langword="null" />, and attempting to set it creates a new element using the specified key.</returns>
		/// <exception cref="T:System.NotSupportedException">The property is being set and the <see cref="T:System.Collections.Specialized.OrderedDictionary" /> collection is read-only.</exception>
		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x06000D59 RID: 3417 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000D5A RID: 3418 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170002B5")]
		public object Item
		{
			[Token(Token = "0x6000D59")]
			[Address(RVA = "0x7A9BB0", Offset = "0x7A8FB0", VA = "0x107A9BB0", Slot = "4")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000D5A")]
			[Address(RVA = "0x7A9DF0", Offset = "0x7A91F0", VA = "0x107A9DF0", Slot = "5")]
			set
			{
			}
		}

		/// <summary>Gets an <see cref="T:System.Collections.ICollection" /> object containing the values in the <see cref="T:System.Collections.Specialized.OrderedDictionary" /> collection.</summary>
		/// <returns>An <see cref="T:System.Collections.ICollection" /> object containing the values in the <see cref="T:System.Collections.Specialized.OrderedDictionary" /> collection.</returns>
		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x06000D5B RID: 3419 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002B6")]
		public ICollection Values
		{
			[Token(Token = "0x6000D5B")]
			[Address(RVA = "0x7A9C90", Offset = "0x7A9090", VA = "0x107A9C90", Slot = "7")]
			get
			{
				return null;
			}
		}

		/// <summary>Adds an entry with the specified key and value into the <see cref="T:System.Collections.Specialized.OrderedDictionary" /> collection with the lowest available index.</summary>
		/// <param name="key">The key of the entry to add.</param>
		/// <param name="value">The value of the entry to add. This value can be <see langword="null" />.</param>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Collections.Specialized.OrderedDictionary" /> collection is read-only.</exception>
		/// <exception cref="T:System.ArgumentException">An element with the same key already exists in the <see cref="T:System.Collections.Specialized.OrderedDictionary" /> collection.</exception>
		// Token: 0x06000D5C RID: 3420 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D5C")]
		[Address(RVA = "0x7A8FA0", Offset = "0x7A83A0", VA = "0x107A8FA0", Slot = "9")]
		public void Add(object key, object value)
		{
		}

		/// <summary>Removes all elements from the <see cref="T:System.Collections.Specialized.OrderedDictionary" /> collection.</summary>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Collections.Specialized.OrderedDictionary" /> collection is read-only.</exception>
		// Token: 0x06000D5D RID: 3421 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D5D")]
		[Address(RVA = "0x7A90A0", Offset = "0x7A84A0", VA = "0x107A90A0", Slot = "10")]
		public void Clear()
		{
		}

		/// <summary>Determines whether the <see cref="T:System.Collections.Specialized.OrderedDictionary" /> collection contains a specific key.</summary>
		/// <param name="key">The key to locate in the <see cref="T:System.Collections.Specialized.OrderedDictionary" /> collection.</param>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Collections.Specialized.OrderedDictionary" /> collection contains an element with the specified key; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000D5E RID: 3422 RVA: 0x00006CD8 File Offset: 0x00004ED8
		[Token(Token = "0x6000D5E")]
		[Address(RVA = "0x7A9150", Offset = "0x7A8550", VA = "0x107A9150", Slot = "8")]
		public bool Contains(object key)
		{
			return default(bool);
		}

		/// <summary>Copies the <see cref="T:System.Collections.Specialized.OrderedDictionary" /> elements to a one-dimensional <see cref="T:System.Array" /> object at the specified index.</summary>
		/// <param name="array">The one-dimensional <see cref="T:System.Array" /> object that is the destination of the <see cref="T:System.Collections.DictionaryEntry" /> objects copied from <see cref="T:System.Collections.Specialized.OrderedDictionary" /> collection. The <see cref="T:System.Array" /> must have zero-based indexing.</param>
		/// <param name="index">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		// Token: 0x06000D5F RID: 3423 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D5F")]
		[Address(RVA = "0x7A9190", Offset = "0x7A8590", VA = "0x107A9190", Slot = "14")]
		public void CopyTo(Array array, int index)
		{
		}

		// Token: 0x06000D60 RID: 3424 RVA: 0x00006CF0 File Offset: 0x00004EF0
		[Token(Token = "0x6000D60")]
		[Address(RVA = "0x7A9400", Offset = "0x7A8800", VA = "0x107A9400")]
		private int IndexOfKey(object key)
		{
			return 0;
		}

		/// <summary>Implements the <see cref="T:System.Runtime.Serialization.ISerializable" /> interface and is called back by the deserialization event when deserialization is complete.</summary>
		/// <param name="sender">The source of the deserialization event.</param>
		/// <exception cref="T:System.Runtime.Serialization.SerializationException">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object associated with the current <see cref="T:System.Collections.Specialized.OrderedDictionary" /> collection is invalid.</exception>
		// Token: 0x06000D61 RID: 3425 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D61")]
		[Address(RVA = "0x7A9580", Offset = "0x7A8980", VA = "0x107A9580", Slot = "20")]
		protected virtual void OnDeserialization(object sender)
		{
		}

		/// <summary>Removes the entry with the specified key from the <see cref="T:System.Collections.Specialized.OrderedDictionary" /> collection.</summary>
		/// <param name="key">The key of the entry to remove.</param>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Collections.Specialized.OrderedDictionary" /> collection is read-only.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is <see langword="null" />.</exception>
		// Token: 0x06000D62 RID: 3426 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D62")]
		[Address(RVA = "0x7A9870", Offset = "0x7A8C70", VA = "0x107A9870", Slot = "13")]
		public void Remove(object key)
		{
		}

		/// <summary>Returns an <see cref="T:System.Collections.IDictionaryEnumerator" /> object that iterates through the <see cref="T:System.Collections.Specialized.OrderedDictionary" /> collection.</summary>
		/// <returns>An <see cref="T:System.Collections.IDictionaryEnumerator" /> object for the <see cref="T:System.Collections.Specialized.OrderedDictionary" /> collection.</returns>
		// Token: 0x06000D63 RID: 3427 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D63")]
		[Address(RVA = "0x7A91D0", Offset = "0x7A85D0", VA = "0x107A91D0", Slot = "21")]
		public virtual IDictionaryEnumerator GetEnumerator()
		{
			return null;
		}

		/// <summary>Returns an <see cref="T:System.Collections.IDictionaryEnumerator" /> object that iterates through the <see cref="T:System.Collections.Specialized.OrderedDictionary" /> collection.</summary>
		/// <returns>An <see cref="T:System.Collections.IDictionaryEnumerator" /> object for the <see cref="T:System.Collections.Specialized.OrderedDictionary" /> collection.</returns>
		// Token: 0x06000D64 RID: 3428 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D64")]
		[Address(RVA = "0x7A99D0", Offset = "0x7A8DD0", VA = "0x107A99D0", Slot = "17")]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		/// <summary>Implements the <see cref="T:System.Runtime.Serialization.ISerializable" /> interface and returns the data needed to serialize the <see cref="T:System.Collections.Specialized.OrderedDictionary" /> collection.</summary>
		/// <param name="info">A <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object containing the information required to serialize the <see cref="T:System.Collections.Specialized.OrderedDictionary" /> collection.</param>
		/// <param name="context">A <see cref="T:System.Runtime.Serialization.StreamingContext" /> object containing the source and destination of the serialized stream associated with the <see cref="T:System.Collections.Specialized.OrderedDictionary" />.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="info" /> is <see langword="null" />.</exception>
		// Token: 0x06000D65 RID: 3429 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D65")]
		[Address(RVA = "0x7A9290", Offset = "0x7A8690", VA = "0x107A9290", Slot = "22")]
		public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Implements the <see cref="T:System.Runtime.Serialization.ISerializable" /> interface and is called back by the deserialization event when deserialization is complete.</summary>
		/// <param name="sender">The source of the deserialization event.</param>
		// Token: 0x06000D66 RID: 3430 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D66")]
		[Address(RVA = "0x1F1130", Offset = "0x1F0530", VA = "0x101F1130", Slot = "19")]
		void IDeserializationCallback.OnDeserialization(object sender)
		{
		}

		// Token: 0x040009B3 RID: 2483
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40009B3")]
		private ArrayList _objectsArray;

		// Token: 0x040009B4 RID: 2484
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40009B4")]
		private Hashtable _objectsTable;

		// Token: 0x040009B5 RID: 2485
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40009B5")]
		private int _initialCapacity;

		// Token: 0x040009B6 RID: 2486
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40009B6")]
		private IEqualityComparer _comparer;

		// Token: 0x040009B7 RID: 2487
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40009B7")]
		private bool _readOnly;

		// Token: 0x040009B8 RID: 2488
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40009B8")]
		private object _syncRoot;

		// Token: 0x040009B9 RID: 2489
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40009B9")]
		private SerializationInfo _siInfo;

		// Token: 0x0200022E RID: 558
		[Token(Token = "0x200022E")]
		private class OrderedDictionaryEnumerator : IDictionaryEnumerator, IEnumerator
		{
			// Token: 0x06000D67 RID: 3431 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000D67")]
			[Address(RVA = "0x7A8910", Offset = "0x7A7D10", VA = "0x107A8910")]
			internal OrderedDictionaryEnumerator(ArrayList array, int objectReturnType)
			{
			}

			// Token: 0x170002B7 RID: 695
			// (get) Token: 0x06000D68 RID: 3432 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170002B7")]
			public object Current
			{
				[Token(Token = "0x6000D68")]
				[Address(RVA = "0x7A8950", Offset = "0x7A7D50", VA = "0x107A8950", Slot = "8")]
				get
				{
					return null;
				}
			}

			// Token: 0x170002B8 RID: 696
			// (get) Token: 0x06000D69 RID: 3433 RVA: 0x00006D08 File Offset: 0x00004F08
			[Token(Token = "0x170002B8")]
			public DictionaryEntry Entry
			{
				[Token(Token = "0x6000D69")]
				[Address(RVA = "0x7A8B00", Offset = "0x7A7F00", VA = "0x107A8B00", Slot = "6")]
				get
				{
					return default(DictionaryEntry);
				}
			}

			// Token: 0x170002B9 RID: 697
			// (get) Token: 0x06000D6A RID: 3434 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170002B9")]
			public object Key
			{
				[Token(Token = "0x6000D6A")]
				[Address(RVA = "0x7A8BD0", Offset = "0x7A7FD0", VA = "0x107A8BD0", Slot = "4")]
				get
				{
					return null;
				}
			}

			// Token: 0x170002BA RID: 698
			// (get) Token: 0x06000D6B RID: 3435 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170002BA")]
			public object Value
			{
				[Token(Token = "0x6000D6B")]
				[Address(RVA = "0x7A8C40", Offset = "0x7A8040", VA = "0x107A8C40", Slot = "5")]
				get
				{
					return null;
				}
			}

			// Token: 0x06000D6C RID: 3436 RVA: 0x00006D20 File Offset: 0x00004F20
			[Token(Token = "0x6000D6C")]
			[Address(RVA = "0x7A8870", Offset = "0x7A7C70", VA = "0x107A8870", Slot = "7")]
			public bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x06000D6D RID: 3437 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000D6D")]
			[Address(RVA = "0x7A88C0", Offset = "0x7A7CC0", VA = "0x107A88C0", Slot = "9")]
			public void Reset()
			{
			}

			// Token: 0x040009BA RID: 2490
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40009BA")]
			private int _objectReturnType;

			// Token: 0x040009BB RID: 2491
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40009BB")]
			private IEnumerator arrayEnumerator;
		}

		// Token: 0x0200022F RID: 559
		[Token(Token = "0x200022F")]
		private class OrderedDictionaryKeyValueCollection : ICollection, IEnumerable
		{
			// Token: 0x06000D6E RID: 3438 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000D6E")]
			[Address(RVA = "0x6D72C0", Offset = "0x6D66C0", VA = "0x106D72C0")]
			public OrderedDictionaryKeyValueCollection(ArrayList array, bool isKeys)
			{
			}

			// Token: 0x06000D6F RID: 3439 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000D6F")]
			[Address(RVA = "0x7A8CC0", Offset = "0x7A80C0", VA = "0x107A8CC0", Slot = "4")]
			void ICollection.CopyTo(Array array, int index)
			{
			}

			// Token: 0x170002BB RID: 699
			// (get) Token: 0x06000D70 RID: 3440 RVA: 0x00006D38 File Offset: 0x00004F38
			[Token(Token = "0x170002BB")]
			int ICollection.Count
			{
				[Token(Token = "0x6000D70")]
				[Address(RVA = "0x1D0850", Offset = "0x1CFC50", VA = "0x101D0850", Slot = "5")]
				get
				{
					return 0;
				}
			}

			// Token: 0x170002BC RID: 700
			// (get) Token: 0x06000D71 RID: 3441 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170002BC")]
			object ICollection.SyncRoot
			{
				[Token(Token = "0x6000D71")]
				[Address(RVA = "0x7421E0", Offset = "0x7415E0", VA = "0x107421E0", Slot = "6")]
				get
				{
					return null;
				}
			}

			// Token: 0x06000D72 RID: 3442 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000D72")]
			[Address(RVA = "0x7A8F20", Offset = "0x7A8320", VA = "0x107A8F20", Slot = "7")]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}

			// Token: 0x040009BC RID: 2492
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40009BC")]
			private ArrayList _objects;

			// Token: 0x040009BD RID: 2493
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40009BD")]
			private bool isKeys;
		}
	}
}
