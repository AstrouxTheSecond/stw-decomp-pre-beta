using System;
using System.Diagnostics;
using Cpp2IlInjected;

namespace System.Collections.Generic
{
	/// <summary>Represents a collection of key/value pairs that are sorted by key based on the associated <see cref="T:System.Collections.Generic.IComparer`1" /> implementation.</summary>
	/// <typeparam name="TKey">The type of keys in the collection.</typeparam>
	/// <typeparam name="TValue">The type of values in the collection.</typeparam>
	// Token: 0x0200023C RID: 572
	[Token(Token = "0x200023C")]
	[Attribute(Name = "DebuggerDisplayAttribute", RVA = "0x16FC0", Offset = "0x163C0")]
	[DebuggerTypeProxy(typeof(IDictionaryDebugView<, >))]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x16FC0", Offset = "0x163C0")]
	[Serializable]
	public class SortedList<TKey, TValue> : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, IDictionary, ICollection, IReadOnlyDictionary<TKey, TValue>, IReadOnlyCollection<KeyValuePair<TKey, TValue>>
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.Generic.SortedList`2" /> class that is empty, has the default initial capacity, and uses the default <see cref="T:System.Collections.Generic.IComparer`1" />.</summary>
		// Token: 0x06000DD0 RID: 3536 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DD0")]
		[Address(RVA = "0xDCC540", Offset = "0xDCB940", VA = "0x10DCC540")]
		public SortedList()
		{
		}

		/// <summary>Adds an element with the specified key and value into the <see cref="T:System.Collections.Generic.SortedList`2" />.</summary>
		/// <param name="key">The key of the element to add.</param>
		/// <param name="value">The value of the element to add. The value can be <see langword="null" /> for reference types.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">An element with the same key already exists in the <see cref="T:System.Collections.Generic.SortedList`2" />.</exception>
		// Token: 0x06000DD1 RID: 3537 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DD1")]
		[Address(RVA = "0xDC69C0", Offset = "0xDC5DC0", VA = "0x10DC69C0", Slot = "9")]
		public void Add(TKey key, TValue value)
		{
		}

		// Token: 0x06000DD2 RID: 3538 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DD2")]
		[Address(RVA = "0xDC81C0", Offset = "0xDC75C0", VA = "0x10DC81C0", Slot = "14")]
		void ICollection<KeyValuePair<!0, !1>>.Add(KeyValuePair<TKey, TValue> keyValuePair)
		{
		}

		// Token: 0x06000DD3 RID: 3539 RVA: 0x00006F30 File Offset: 0x00005130
		[Token(Token = "0x6000DD3")]
		[Address(RVA = "0xDC8430", Offset = "0xDC7830", VA = "0x10DC8430", Slot = "16")]
		bool ICollection<KeyValuePair<!0, !1>>.Contains(KeyValuePair<TKey, TValue> keyValuePair)
		{
			return default(bool);
		}

		// Token: 0x06000DD4 RID: 3540 RVA: 0x00006F48 File Offset: 0x00005148
		[Token(Token = "0x6000DD4")]
		[Address(RVA = "0xDC8EC0", Offset = "0xDC82C0", VA = "0x10DC8EC0", Slot = "18")]
		bool ICollection<KeyValuePair<!0, !1>>.Remove(KeyValuePair<TKey, TValue> keyValuePair)
		{
			return default(bool);
		}

		/// <summary>Gets or sets the number of elements that the <see cref="T:System.Collections.Generic.SortedList`2" /> can contain.</summary>
		/// <returns>The number of elements that the <see cref="T:System.Collections.Generic.SortedList`2" /> can contain.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <see cref="P:System.Collections.Generic.SortedList`2.Capacity" /> is set to a value that is less than <see cref="P:System.Collections.Generic.SortedList`2.Count" />.</exception>
		/// <exception cref="T:System.OutOfMemoryException">There is not enough memory available on the system.</exception>
		// Token: 0x170002D0 RID: 720
		// (set) Token: 0x06000DD5 RID: 3541 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170002D0")]
		public int Capacity
		{
			[Token(Token = "0x6000DD5")]
			[Address(RVA = "0xDCC9B0", Offset = "0xDCBDB0", VA = "0x10DCC9B0")]
			set
			{
			}
		}

		/// <summary>Adds an element with the provided key and value to the <see cref="T:System.Collections.IDictionary" />.</summary>
		/// <param name="key">The <see cref="T:System.Object" /> to use as the key of the element to add.</param>
		/// <param name="value">The <see cref="T:System.Object" /> to use as the value of the element to add.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="key" /> is of a type that is not assignable to the key type <paramref name="TKey" /> of the <see cref="T:System.Collections.IDictionary" />.  
		/// -or-  
		/// <paramref name="value" /> is of a type that is not assignable to the value type <paramref name="TValue" /> of the <see cref="T:System.Collections.IDictionary" />.  
		/// -or-  
		/// An element with the same key already exists in the <see cref="T:System.Collections.IDictionary" />.</exception>
		// Token: 0x06000DD6 RID: 3542 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DD6")]
		[Address(RVA = "0xDCAAB0", Offset = "0xDC9EB0", VA = "0x10DCAAB0", Slot = "26")]
		void IDictionary.Add(object key, object value)
		{
		}

		/// <summary>Gets the number of key/value pairs contained in the <see cref="T:System.Collections.Generic.SortedList`2" />.</summary>
		/// <returns>The number of key/value pairs contained in the <see cref="T:System.Collections.Generic.SortedList`2" />.</returns>
		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x06000DD7 RID: 3543 RVA: 0x00006F60 File Offset: 0x00005160
		[Token(Token = "0x170002D1")]
		public int Count
		{
			[Token(Token = "0x6000DD7")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0", Slot = "39")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets a collection containing the keys in the <see cref="T:System.Collections.Generic.SortedList`2" />, in sorted order.</summary>
		/// <returns>A <see cref="T:System.Collections.Generic.IList`1" /> containing the keys in the <see cref="T:System.Collections.Generic.SortedList`2" />.</returns>
		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x06000DD8 RID: 3544 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002D2")]
		public IList<TKey> Keys
		{
			[Token(Token = "0x6000DD8")]
			[Address(RVA = "0xDC9050", Offset = "0xDC8450", VA = "0x10DC9050")]
			get
			{
				return null;
			}
		}

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x06000DD9 RID: 3545 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002D3")]
		ICollection<TKey> IDictionary<!0, !1>.Keys
		{
			[Token(Token = "0x6000DD9")]
			[Address(RVA = "0xDC9050", Offset = "0xDC8450", VA = "0x10DC9050", Slot = "6")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets an <see cref="T:System.Collections.ICollection" /> containing the keys of the <see cref="T:System.Collections.IDictionary" />.</summary>
		/// <returns>An <see cref="T:System.Collections.ICollection" /> containing the keys of the <see cref="T:System.Collections.IDictionary" />.</returns>
		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x06000DDA RID: 3546 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002D4")]
		ICollection IDictionary.Keys
		{
			[Token(Token = "0x6000DDA")]
			[Address(RVA = "0xDC9050", Offset = "0xDC8450", VA = "0x10DC9050", Slot = "23")]
			get
			{
				return null;
			}
		}

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x06000DDB RID: 3547 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002D5")]
		IEnumerable<TKey> IReadOnlyDictionary<!0, !1>.Keys
		{
			[Token(Token = "0x6000DDB")]
			[Address(RVA = "0xDC9050", Offset = "0xDC8450", VA = "0x10DC9050", Slot = "37")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets a collection containing the values in the <see cref="T:System.Collections.Generic.SortedList`2" />.</summary>
		/// <returns>A <see cref="T:System.Collections.Generic.IList`1" /> containing the values in the <see cref="T:System.Collections.Generic.SortedList`2" />.</returns>
		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x06000DDC RID: 3548 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002D6")]
		public IList<TValue> Values
		{
			[Token(Token = "0x6000DDC")]
			[Address(RVA = "0xDC9080", Offset = "0xDC8480", VA = "0x10DC9080")]
			get
			{
				return null;
			}
		}

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x06000DDD RID: 3549 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002D7")]
		ICollection<TValue> IDictionary<!0, !1>.Values
		{
			[Token(Token = "0x6000DDD")]
			[Address(RVA = "0xDC9080", Offset = "0xDC8480", VA = "0x10DC9080", Slot = "7")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets an <see cref="T:System.Collections.ICollection" /> containing the values in the <see cref="T:System.Collections.IDictionary" />.</summary>
		/// <returns>An <see cref="T:System.Collections.ICollection" /> containing the values in the <see cref="T:System.Collections.IDictionary" />.</returns>
		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x06000DDE RID: 3550 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002D8")]
		ICollection IDictionary.Values
		{
			[Token(Token = "0x6000DDE")]
			[Address(RVA = "0xDC9080", Offset = "0xDC8480", VA = "0x10DC9080", Slot = "24")]
			get
			{
				return null;
			}
		}

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x06000DDF RID: 3551 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002D9")]
		IEnumerable<TValue> IReadOnlyDictionary<!0, !1>.Values
		{
			[Token(Token = "0x6000DDF")]
			[Address(RVA = "0xDC9080", Offset = "0xDC8480", VA = "0x10DC9080", Slot = "38")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000DE0 RID: 3552 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DE0")]
		[Address(RVA = "0xDC7110", Offset = "0xDC6510", VA = "0x10DC7110")]
		private SortedList<TKey, TValue>.KeyList GetKeyListHelper()
		{
			return null;
		}

		// Token: 0x06000DE1 RID: 3553 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DE1")]
		[Address(RVA = "0xDC73F0", Offset = "0xDC67F0", VA = "0x10DC73F0")]
		private SortedList<TKey, TValue>.ValueList GetValueListHelper()
		{
			return null;
		}

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x06000DE2 RID: 3554 RVA: 0x00006F78 File Offset: 0x00005178
		[Token(Token = "0x170002DA")]
		bool ICollection<KeyValuePair<!0, !1>>.IsReadOnly
		{
			[Token(Token = "0x6000DE2")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "13")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Collections.IDictionary" /> is read-only.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Collections.IDictionary" /> is read-only; otherwise, <see langword="false" />.  In the default implementation of <see cref="T:System.Collections.Generic.SortedList`2" />, this property always returns <see langword="false" />.</returns>
		// Token: 0x170002DB RID: 731
		// (get) Token: 0x06000DE3 RID: 3555 RVA: 0x00006F90 File Offset: 0x00005190
		[Token(Token = "0x170002DB")]
		bool IDictionary.IsReadOnly
		{
			[Token(Token = "0x6000DE3")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "28")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets an object that can be used to synchronize access to the <see cref="T:System.Collections.ICollection" />.</summary>
		/// <returns>An object that can be used to synchronize access to the <see cref="T:System.Collections.ICollection" />.  In the default implementation of <see cref="T:System.Collections.Generic.SortedList`2" />, this property always returns the current instance.</returns>
		// Token: 0x170002DC RID: 732
		// (get) Token: 0x06000DE4 RID: 3556 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002DC")]
		object ICollection.SyncRoot
		{
			[Token(Token = "0x6000DE4")]
			[Address(RVA = "0xDCA820", Offset = "0xDC9C20", VA = "0x10DCA820", Slot = "33")]
			get
			{
				return null;
			}
		}

		/// <summary>Removes all elements from the <see cref="T:System.Collections.Generic.SortedList`2" />.</summary>
		// Token: 0x06000DE5 RID: 3557 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DE5")]
		[Address(RVA = "0xDC6CA0", Offset = "0xDC60A0", VA = "0x10DC6CA0", Slot = "27")]
		public void Clear()
		{
		}

		/// <summary>Determines whether the <see cref="T:System.Collections.IDictionary" /> contains an element with the specified key.</summary>
		/// <param name="key">The key to locate in the <see cref="T:System.Collections.IDictionary" />.</param>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Collections.IDictionary" /> contains an element with the key; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is <see langword="null" />.</exception>
		// Token: 0x06000DE6 RID: 3558 RVA: 0x00006FA8 File Offset: 0x000051A8
		[Token(Token = "0x6000DE6")]
		[Address(RVA = "0xDCB2A0", Offset = "0xDCA6A0", VA = "0x10DCB2A0", Slot = "25")]
		bool IDictionary.Contains(object key)
		{
			return default(bool);
		}

		/// <summary>Determines whether the <see cref="T:System.Collections.Generic.SortedList`2" /> contains a specific key.</summary>
		/// <param name="key">The key to locate in the <see cref="T:System.Collections.Generic.SortedList`2" />.</param>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Collections.Generic.SortedList`2" /> contains an element with the specified key; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is <see langword="null" />.</exception>
		// Token: 0x06000DE7 RID: 3559 RVA: 0x00006FC0 File Offset: 0x000051C0
		[Token(Token = "0x6000DE7")]
		[Address(RVA = "0xDC6CF0", Offset = "0xDC60F0", VA = "0x10DC6CF0", Slot = "34")]
		public bool ContainsKey(TKey key)
		{
			return default(bool);
		}

		/// <summary>Determines whether the <see cref="T:System.Collections.Generic.SortedList`2" /> contains a specific value.</summary>
		/// <param name="value">The value to locate in the <see cref="T:System.Collections.Generic.SortedList`2" />. The value can be <see langword="null" /> for reference types.</param>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Collections.Generic.SortedList`2" /> contains an element with the specified value; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000DE8 RID: 3560 RVA: 0x00006FD8 File Offset: 0x000051D8
		[Token(Token = "0x6000DE8")]
		[Address(RVA = "0xDC6D90", Offset = "0xDC6190", VA = "0x10DC6D90")]
		public bool ContainsValue(TValue value)
		{
			return default(bool);
		}

		// Token: 0x06000DE9 RID: 3561 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DE9")]
		[Address(RVA = "0xDC8920", Offset = "0xDC7D20", VA = "0x10DC8920", Slot = "17")]
		void ICollection<KeyValuePair<!0, !1>>.CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
		{
		}

		/// <summary>Copies the elements of the <see cref="T:System.Collections.ICollection" /> to an <see cref="T:System.Array" />, starting at a particular <see cref="T:System.Array" /> index.</summary>
		/// <param name="array">The one-dimensional <see cref="T:System.Array" /> that is the destination of the elements copied from <see cref="T:System.Collections.ICollection" />. The <see cref="T:System.Array" /> must have zero-based indexing.</param>
		/// <param name="arrayIndex">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="arrayIndex" /> is less than zero.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="array" /> is multidimensional.  
		/// -or-  
		/// <paramref name="array" /> does not have zero-based indexing.  
		/// -or-  
		/// The number of elements in the source <see cref="T:System.Collections.ICollection" /> is greater than the available space from <paramref name="arrayIndex" /> to the end of the destination <paramref name="array" />.  
		/// -or-  
		/// The type of the source <see cref="T:System.Collections.ICollection" /> cannot be cast automatically to the type of the destination <paramref name="array" />.</exception>
		// Token: 0x06000DEA RID: 3562 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DEA")]
		[Address(RVA = "0xDC9330", Offset = "0xDC8730", VA = "0x10DC9330", Slot = "31")]
		void ICollection.CopyTo(Array array, int index)
		{
		}

		// Token: 0x06000DEB RID: 3563 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DEB")]
		[Address(RVA = "0xDC6E30", Offset = "0xDC6230", VA = "0x10DC6E30")]
		private void EnsureCapacity(int min)
		{
		}

		// Token: 0x06000DEC RID: 3564 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DEC")]
		[Address(RVA = "0xDC6FC0", Offset = "0xDC63C0", VA = "0x10DC6FC0")]
		private TValue GetByIndex(int index)
		{
			return null;
		}

		// Token: 0x06000DED RID: 3565 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DED")]
		[Address(RVA = "0xDC9140", Offset = "0xDC8540", VA = "0x10DC9140", Slot = "19")]
		IEnumerator<KeyValuePair<TKey, TValue>> IEnumerable<KeyValuePair<!0, !1>>.GetEnumerator()
		{
			return null;
		}

		/// <summary>Returns an <see cref="T:System.Collections.IDictionaryEnumerator" /> for the <see cref="T:System.Collections.IDictionary" />.</summary>
		/// <returns>An <see cref="T:System.Collections.IDictionaryEnumerator" /> for the <see cref="T:System.Collections.IDictionary" />.</returns>
		// Token: 0x06000DEE RID: 3566 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DEE")]
		[Address(RVA = "0xDCB480", Offset = "0xDCA880", VA = "0x10DCB480", Slot = "29")]
		IDictionaryEnumerator IDictionary.GetEnumerator()
		{
			return null;
		}

		/// <summary>Returns an enumerator that iterates through a collection.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> that can be used to iterate through the collection.</returns>
		// Token: 0x06000DEF RID: 3567 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DEF")]
		[Address(RVA = "0xDC9140", Offset = "0xDC8540", VA = "0x10DC9140", Slot = "20")]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		// Token: 0x06000DF0 RID: 3568 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DF0")]
		[Address(RVA = "0xDC7350", Offset = "0xDC6750", VA = "0x10DC7350")]
		private TKey GetKey(int index)
		{
			return null;
		}

		/// <summary>Gets or sets the value associated with the specified key.</summary>
		/// <param name="key">The key whose value to get or set.</param>
		/// <returns>The value associated with the specified key. If the specified key is not found, a get operation throws a <see cref="T:System.Collections.Generic.KeyNotFoundException" /> and a set operation creates a new element using the specified key.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Collections.Generic.KeyNotFoundException">The property is retrieved and <paramref name="key" /> does not exist in the collection.</exception>
		// Token: 0x170002DD RID: 733
		// (get) Token: 0x06000DF1 RID: 3569 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000DF2 RID: 3570 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170002DD")]
		public TValue Item
		{
			[Token(Token = "0x6000DF1")]
			[Address(RVA = "0xDCC640", Offset = "0xDCBA40", VA = "0x10DCC640", Slot = "36")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000DF2")]
			[Address(RVA = "0xDCD030", Offset = "0xDCC430", VA = "0x10DCD030", Slot = "5")]
			set
			{
			}
		}

		/// <summary>Gets or sets the element with the specified key.</summary>
		/// <param name="key">The key of the element to get or set.</param>
		/// <returns>The element with the specified key, or <see langword="null" /> if <paramref name="key" /> is not in the dictionary or <paramref name="key" /> is of a type that is not assignable to the key type <paramref name="TKey" /> of the <see cref="T:System.Collections.Generic.SortedList`2" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">A value is being assigned, and <paramref name="key" /> is of a type that is not assignable to the key type <paramref name="TKey" /> of the <see cref="T:System.Collections.Generic.SortedList`2" />.  
		///  -or-  
		///  A value is being assigned, and <paramref name="value" /> is of a type that is not assignable to the value type <paramref name="TValue" /> of the <see cref="T:System.Collections.Generic.SortedList`2" />.</exception>
		// Token: 0x170002DE RID: 734
		// (get) Token: 0x06000DF3 RID: 3571 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000DF4 RID: 3572 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170002DE")]
		object IDictionary.Item
		{
			[Token(Token = "0x6000DF3")]
			[Address(RVA = "0xDCB6D0", Offset = "0xDCAAD0", VA = "0x10DCB6D0", Slot = "21")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000DF4")]
			[Address(RVA = "0xDCBC60", Offset = "0xDCB060", VA = "0x10DCBC60", Slot = "22")]
			set
			{
			}
		}

		/// <summary>Searches for the specified key and returns the zero-based index within the entire <see cref="T:System.Collections.Generic.SortedList`2" />.</summary>
		/// <param name="key">The key to locate in the <see cref="T:System.Collections.Generic.SortedList`2" />.</param>
		/// <returns>The zero-based index of <paramref name="key" /> within the entire <see cref="T:System.Collections.Generic.SortedList`2" />, if found; otherwise, -1.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is <see langword="null" />.</exception>
		// Token: 0x06000DF5 RID: 3573 RVA: 0x00006FF0 File Offset: 0x000051F0
		[Token(Token = "0x6000DF5")]
		[Address(RVA = "0xDC75C0", Offset = "0xDC69C0", VA = "0x10DC75C0")]
		public int IndexOfKey(TKey key)
		{
			return 0;
		}

		/// <summary>Searches for the specified value and returns the zero-based index of the first occurrence within the entire <see cref="T:System.Collections.Generic.SortedList`2" />.</summary>
		/// <param name="value">The value to locate in the <see cref="T:System.Collections.Generic.SortedList`2" />.  The value can be <see langword="null" /> for reference types.</param>
		/// <returns>The zero-based index of the first occurrence of <paramref name="value" /> within the entire <see cref="T:System.Collections.Generic.SortedList`2" />, if found; otherwise, -1.</returns>
		// Token: 0x06000DF6 RID: 3574 RVA: 0x00007008 File Offset: 0x00005208
		[Token(Token = "0x6000DF6")]
		[Address(RVA = "0xDC76C0", Offset = "0xDC6AC0", VA = "0x10DC76C0")]
		public int IndexOfValue(TValue value)
		{
			return 0;
		}

		// Token: 0x06000DF7 RID: 3575 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DF7")]
		[Address(RVA = "0xDC7980", Offset = "0xDC6D80", VA = "0x10DC7980")]
		private void Insert(int index, TKey key, TValue value)
		{
		}

		/// <summary>Gets the value associated with the specified key.</summary>
		/// <param name="key">The key whose value to get.</param>
		/// <param name="value">When this method returns, the value associated with the specified key, if the key is found; otherwise, the default value for the type of the <paramref name="value" /> parameter. This parameter is passed uninitialized.</param>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Collections.Generic.SortedList`2" /> contains an element with the specified key; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is <see langword="null" />.</exception>
		// Token: 0x06000DF8 RID: 3576 RVA: 0x00007020 File Offset: 0x00005220
		[Token(Token = "0x6000DF8")]
		[Address(RVA = "0xDCC430", Offset = "0xDCB830", VA = "0x10DCC430", Slot = "35")]
		public bool TryGetValue(TKey key, out TValue value)
		{
			return default(bool);
		}

		/// <summary>Removes the element at the specified index of the <see cref="T:System.Collections.Generic.SortedList`2" />.</summary>
		/// <param name="index">The zero-based index of the element to remove.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than zero.  
		/// -or-  
		/// <paramref name="index" /> is equal to or greater than <see cref="P:System.Collections.Generic.SortedList`2.Count" />.</exception>
		// Token: 0x06000DF9 RID: 3577 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DF9")]
		[Address(RVA = "0xDC7DE0", Offset = "0xDC71E0", VA = "0x10DC7DE0")]
		public void RemoveAt(int index)
		{
		}

		/// <summary>Removes the element with the specified key from the <see cref="T:System.Collections.Generic.SortedList`2" />.</summary>
		/// <param name="key">The key of the element to remove.</param>
		/// <returns>
		///   <see langword="true" /> if the element is successfully removed; otherwise, <see langword="false" />.  This method also returns <see langword="false" /> if <paramref name="key" /> was not found in the original <see cref="T:System.Collections.Generic.SortedList`2" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is <see langword="null" />.</exception>
		// Token: 0x06000DFA RID: 3578 RVA: 0x00007038 File Offset: 0x00005238
		[Token(Token = "0x6000DFA")]
		[Address(RVA = "0xDC8040", Offset = "0xDC7440", VA = "0x10DC8040", Slot = "10")]
		public bool Remove(TKey key)
		{
			return default(bool);
		}

		/// <summary>Removes the element with the specified key from the <see cref="T:System.Collections.IDictionary" />.</summary>
		/// <param name="key">The key of the element to remove.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is <see langword="null" />.</exception>
		// Token: 0x06000DFB RID: 3579 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DFB")]
		[Address(RVA = "0xDCB5B0", Offset = "0xDCA9B0", VA = "0x10DCB5B0", Slot = "30")]
		void IDictionary.Remove(object key)
		{
		}

		// Token: 0x06000DFC RID: 3580 RVA: 0x00007050 File Offset: 0x00005250
		[Token(Token = "0x6000DFC")]
		[Address(RVA = "0xDC7C30", Offset = "0xDC7030", VA = "0x10DC7C30")]
		private static bool IsCompatibleKey(object key)
		{
			return default(bool);
		}

		// Token: 0x040009DD RID: 2525
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40009DD")]
		private TKey[] keys;

		// Token: 0x040009DE RID: 2526
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40009DE")]
		private TValue[] values;

		// Token: 0x040009DF RID: 2527
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40009DF")]
		private int _size;

		// Token: 0x040009E0 RID: 2528
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40009E0")]
		private int version;

		// Token: 0x040009E1 RID: 2529
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40009E1")]
		private IComparer<TKey> comparer;

		// Token: 0x040009E2 RID: 2530
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40009E2")]
		private SortedList<TKey, TValue>.KeyList keyList;

		// Token: 0x040009E3 RID: 2531
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40009E3")]
		private SortedList<TKey, TValue>.ValueList valueList;

		// Token: 0x040009E4 RID: 2532
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40009E4")]
		[NonSerialized]
		private object _syncRoot;

		// Token: 0x040009E5 RID: 2533
		[Token(Token = "0x40009E5")]
		private const int DefaultCapacity = 4;

		// Token: 0x040009E6 RID: 2534
		[Token(Token = "0x40009E6")]
		private const int MaxArrayLength = 2146435071;

		// Token: 0x0200023D RID: 573
		[Token(Token = "0x200023D")]
		[Serializable]
		private struct Enumerator : IEnumerator<KeyValuePair<TKey, TValue>>, IDisposable, IEnumerator, IDictionaryEnumerator
		{
			// Token: 0x06000DFD RID: 3581 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000DFD")]
			[Address(RVA = "0xDC1CD0", Offset = "0xDC10D0", VA = "0x10DC1CD0")]
			internal Enumerator(SortedList<TKey, TValue> sortedList, int getEnumeratorRetType)
			{
			}

			// Token: 0x06000DFE RID: 3582 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000DFE")]
			[Address(RVA = "0xDBF1A0", Offset = "0xDBE5A0", VA = "0x10DBF1A0", Slot = "5")]
			public void Dispose()
			{
			}

			// Token: 0x170002DF RID: 735
			// (get) Token: 0x06000DFF RID: 3583 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170002DF")]
			object IDictionaryEnumerator.Key
			{
				[Token(Token = "0x6000DFF")]
				[Address(RVA = "0xDC02E0", Offset = "0xDBF6E0", VA = "0x10DC02E0", Slot = "9")]
				get
				{
					return null;
				}
			}

			// Token: 0x06000E00 RID: 3584 RVA: 0x00007068 File Offset: 0x00005268
			[Token(Token = "0x6000E00")]
			[Address(RVA = "0xDBFB00", Offset = "0xDBEF00", VA = "0x10DBFB00", Slot = "6")]
			public bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x170002E0 RID: 736
			// (get) Token: 0x06000E01 RID: 3585 RVA: 0x00007080 File Offset: 0x00005280
			[Token(Token = "0x170002E0")]
			DictionaryEntry IDictionaryEnumerator.Entry
			{
				[Token(Token = "0x6000E01")]
				[Address(RVA = "0xDBFDD0", Offset = "0xDBF1D0", VA = "0x10DBFDD0", Slot = "11")]
				get
				{
					return default(DictionaryEntry);
				}
			}

			// Token: 0x170002E1 RID: 737
			// (get) Token: 0x06000E02 RID: 3586 RVA: 0x00007098 File Offset: 0x00005298
			[Token(Token = "0x170002E1")]
			public KeyValuePair<TKey, TValue> Current
			{
				[Token(Token = "0x6000E02")]
				[Address(RVA = "0xDC1FC0", Offset = "0xDC13C0", VA = "0x10DC1FC0", Slot = "4")]
				get
				{
					return default(KeyValuePair<TKey, TValue>);
				}
			}

			// Token: 0x170002E2 RID: 738
			// (get) Token: 0x06000E03 RID: 3587 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170002E2")]
			object IEnumerator.Current
			{
				[Token(Token = "0x6000E03")]
				[Address(RVA = "0xDC1010", Offset = "0xDC0410", VA = "0x10DC1010", Slot = "7")]
				get
				{
					return null;
				}
			}

			// Token: 0x170002E3 RID: 739
			// (get) Token: 0x06000E04 RID: 3588 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170002E3")]
			object IDictionaryEnumerator.Value
			{
				[Token(Token = "0x6000E04")]
				[Address(RVA = "0xDC07D0", Offset = "0xDBFBD0", VA = "0x10DC07D0", Slot = "10")]
				get
				{
					return null;
				}
			}

			// Token: 0x06000E05 RID: 3589 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000E05")]
			[Address(RVA = "0xDC09B0", Offset = "0xDBFDB0", VA = "0x10DC09B0", Slot = "8")]
			void IEnumerator.Reset()
			{
			}

			// Token: 0x040009E7 RID: 2535
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40009E7")]
			private SortedList<TKey, TValue> _sortedList;

			// Token: 0x040009E8 RID: 2536
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40009E8")]
			private TKey _key;

			// Token: 0x040009E9 RID: 2537
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40009E9")]
			private TValue _value;

			// Token: 0x040009EA RID: 2538
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40009EA")]
			private int _index;

			// Token: 0x040009EB RID: 2539
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40009EB")]
			private int _version;

			// Token: 0x040009EC RID: 2540
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40009EC")]
			private int _getEnumeratorRetType;
		}

		// Token: 0x0200023E RID: 574
		[Token(Token = "0x200023E")]
		[Serializable]
		private sealed class SortedListKeyEnumerator : IEnumerator<TKey>, IDisposable, IEnumerator
		{
			// Token: 0x06000E06 RID: 3590 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000E06")]
			[Address(RVA = "0xDC5FB0", Offset = "0xDC53B0", VA = "0x10DC5FB0")]
			internal SortedListKeyEnumerator(SortedList<TKey, TValue> sortedList)
			{
			}

			// Token: 0x06000E07 RID: 3591 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000E07")]
			[Address(RVA = "0xDC5710", Offset = "0xDC4B10", VA = "0x10DC5710", Slot = "5")]
			public void Dispose()
			{
			}

			// Token: 0x06000E08 RID: 3592 RVA: 0x000070B0 File Offset: 0x000052B0
			[Token(Token = "0x6000E08")]
			[Address(RVA = "0xDC59F0", Offset = "0xDC4DF0", VA = "0x10DC59F0", Slot = "6")]
			public bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x170002E4 RID: 740
			// (get) Token: 0x06000E09 RID: 3593 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170002E4")]
			public TKey Current
			{
				[Token(Token = "0x6000E09")]
				[Address(RVA = "0xDC5FE0", Offset = "0xDC53E0", VA = "0x10DC5FE0", Slot = "4")]
				get
				{
					return null;
				}
			}

			// Token: 0x170002E5 RID: 741
			// (get) Token: 0x06000E0A RID: 3594 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170002E5")]
			object IEnumerator.Current
			{
				[Token(Token = "0x6000E0A")]
				[Address(RVA = "0xDC5E60", Offset = "0xDC5260", VA = "0x10DC5E60", Slot = "7")]
				get
				{
					return null;
				}
			}

			// Token: 0x06000E0B RID: 3595 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000E0B")]
			[Address(RVA = "0xDC5AE0", Offset = "0xDC4EE0", VA = "0x10DC5AE0", Slot = "8")]
			void IEnumerator.Reset()
			{
			}

			// Token: 0x040009ED RID: 2541
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40009ED")]
			private SortedList<TKey, TValue> _sortedList;

			// Token: 0x040009EE RID: 2542
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40009EE")]
			private int _index;

			// Token: 0x040009EF RID: 2543
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40009EF")]
			private int _version;

			// Token: 0x040009F0 RID: 2544
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40009F0")]
			private TKey _currentKey;
		}

		// Token: 0x0200023F RID: 575
		[Token(Token = "0x200023F")]
		[Serializable]
		private sealed class SortedListValueEnumerator : IEnumerator<TValue>, IDisposable, IEnumerator
		{
			// Token: 0x06000E0C RID: 3596 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000E0C")]
			[Address(RVA = "0xDC5FB0", Offset = "0xDC53B0", VA = "0x10DC5FB0")]
			internal SortedListValueEnumerator(SortedList<TKey, TValue> sortedList)
			{
			}

			// Token: 0x06000E0D RID: 3597 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000E0D")]
			[Address(RVA = "0xDC6010", Offset = "0xDC5410", VA = "0x10DC6010", Slot = "5")]
			public void Dispose()
			{
			}

			// Token: 0x06000E0E RID: 3598 RVA: 0x000070C8 File Offset: 0x000052C8
			[Token(Token = "0x6000E0E")]
			[Address(RVA = "0xDC6030", Offset = "0xDC5430", VA = "0x10DC6030", Slot = "6")]
			public bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x170002E6 RID: 742
			// (get) Token: 0x06000E0F RID: 3599 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170002E6")]
			public TValue Current
			{
				[Token(Token = "0x6000E0F")]
				[Address(RVA = "0x4215E0", Offset = "0x4209E0", VA = "0x104215E0", Slot = "4")]
				get
				{
					return null;
				}
			}

			// Token: 0x170002E7 RID: 743
			// (get) Token: 0x06000E10 RID: 3600 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170002E7")]
			object IEnumerator.Current
			{
				[Token(Token = "0x6000E10")]
				[Address(RVA = "0xDC6680", Offset = "0xDC5A80", VA = "0x10DC6680", Slot = "7")]
				get
				{
					return null;
				}
			}

			// Token: 0x06000E11 RID: 3601 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000E11")]
			[Address(RVA = "0xDC6570", Offset = "0xDC5970", VA = "0x10DC6570", Slot = "8")]
			void IEnumerator.Reset()
			{
			}

			// Token: 0x040009F1 RID: 2545
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40009F1")]
			private SortedList<TKey, TValue> _sortedList;

			// Token: 0x040009F2 RID: 2546
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40009F2")]
			private int _index;

			// Token: 0x040009F3 RID: 2547
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40009F3")]
			private int _version;

			// Token: 0x040009F4 RID: 2548
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40009F4")]
			private TValue _currentValue;
		}

		// Token: 0x02000240 RID: 576
		[Token(Token = "0x2000240")]
		[Attribute(Name = "DebuggerDisplayAttribute", RVA = "0x17110", Offset = "0x16510")]
		[Attribute(Name = "DefaultMemberAttribute", RVA = "0x17110", Offset = "0x16510")]
		[DebuggerTypeProxy(typeof(DictionaryKeyCollectionDebugView<, >))]
		[Serializable]
		private sealed class KeyList : IList<TKey>, ICollection<!0>, IEnumerable<!0>, IEnumerable, ICollection
		{
			// Token: 0x06000E12 RID: 3602 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000E12")]
			[Address(RVA = "0x3B9630", Offset = "0x3B8A30", VA = "0x103B9630")]
			internal KeyList(SortedList<TKey, TValue> dictionary)
			{
			}

			// Token: 0x170002E8 RID: 744
			// (get) Token: 0x06000E13 RID: 3603 RVA: 0x000070E0 File Offset: 0x000052E0
			[Token(Token = "0x170002E8")]
			public int Count
			{
				[Token(Token = "0x6000E13")]
				[Address(RVA = "0x7350D0", Offset = "0x7344D0", VA = "0x107350D0", Slot = "19")]
				get
				{
					return 0;
				}
			}

			// Token: 0x170002E9 RID: 745
			// (get) Token: 0x06000E14 RID: 3604 RVA: 0x000070F8 File Offset: 0x000052F8
			[Token(Token = "0x170002E9")]
			public bool IsReadOnly
			{
				[Token(Token = "0x6000E14")]
				[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "10")]
				get
				{
					return default(bool);
				}
			}

			// Token: 0x170002EA RID: 746
			// (get) Token: 0x06000E15 RID: 3605 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170002EA")]
			object ICollection.SyncRoot
			{
				[Token(Token = "0x6000E15")]
				[Address(RVA = "0xDC2F70", Offset = "0xDC2370", VA = "0x10DC2F70", Slot = "20")]
				get
				{
					return null;
				}
			}

			// Token: 0x06000E16 RID: 3606 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000E16")]
			[Address(RVA = "0xDC2080", Offset = "0xDC1480", VA = "0x10DC2080", Slot = "11")]
			public void Add(TKey key)
			{
			}

			// Token: 0x06000E17 RID: 3607 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000E17")]
			[Address(RVA = "0xDC2210", Offset = "0xDC1610", VA = "0x10DC2210", Slot = "12")]
			public void Clear()
			{
			}

			// Token: 0x06000E18 RID: 3608 RVA: 0x00007110 File Offset: 0x00005310
			[Token(Token = "0x6000E18")]
			[Address(RVA = "0xDC2330", Offset = "0xDC1730", VA = "0x10DC2330", Slot = "13")]
			public bool Contains(TKey key)
			{
				return default(bool);
			}

			// Token: 0x06000E19 RID: 3609 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000E19")]
			[Address(RVA = "0xDC2370", Offset = "0xDC1770", VA = "0x10DC2370", Slot = "14")]
			public void CopyTo(TKey[] array, int arrayIndex)
			{
			}

			// Token: 0x06000E1A RID: 3610 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000E1A")]
			[Address(RVA = "0xDC2E20", Offset = "0xDC2220", VA = "0x10DC2E20", Slot = "18")]
			void ICollection.CopyTo(Array array, int arrayIndex)
			{
			}

			// Token: 0x06000E1B RID: 3611 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000E1B")]
			[Address(RVA = "0xDC2760", Offset = "0xDC1B60", VA = "0x10DC2760", Slot = "7")]
			public void Insert(int index, TKey value)
			{
			}

			// Token: 0x170002EB RID: 747
			// (get) Token: 0x06000E1C RID: 3612 RVA: 0x00002050 File Offset: 0x00000250
			// (set) Token: 0x06000E1D RID: 3613 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x170002EB")]
			public TKey Item
			{
				[Token(Token = "0x6000E1C")]
				[Address(RVA = "0xDC30B0", Offset = "0xDC24B0", VA = "0x10DC30B0", Slot = "4")]
				get
				{
					return null;
				}
				[Token(Token = "0x6000E1D")]
				[Address(RVA = "0xDC3180", Offset = "0xDC2580", VA = "0x10DC3180", Slot = "5")]
				set
				{
				}
			}

			// Token: 0x06000E1E RID: 3614 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000E1E")]
			[Address(RVA = "0xDC23B0", Offset = "0xDC17B0", VA = "0x10DC23B0", Slot = "16")]
			public IEnumerator<TKey> GetEnumerator()
			{
				return null;
			}

			// Token: 0x06000E1F RID: 3615 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000E1F")]
			[Address(RVA = "0xDC23B0", Offset = "0xDC17B0", VA = "0x10DC23B0", Slot = "17")]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}

			// Token: 0x06000E20 RID: 3616 RVA: 0x00007128 File Offset: 0x00005328
			[Token(Token = "0x6000E20")]
			[Address(RVA = "0xDC2400", Offset = "0xDC1800", VA = "0x10DC2400", Slot = "6")]
			public int IndexOf(TKey key)
			{
				return 0;
			}

			// Token: 0x06000E21 RID: 3617 RVA: 0x00007140 File Offset: 0x00005340
			[Token(Token = "0x6000E21")]
			[Address(RVA = "0xDC29E0", Offset = "0xDC1DE0", VA = "0x10DC29E0", Slot = "15")]
			public bool Remove(TKey key)
			{
				return default(bool);
			}

			// Token: 0x06000E22 RID: 3618 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000E22")]
			[Address(RVA = "0xDC28A0", Offset = "0xDC1CA0", VA = "0x10DC28A0", Slot = "8")]
			public void RemoveAt(int index)
			{
			}

			// Token: 0x040009F5 RID: 2549
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40009F5")]
			private SortedList<TKey, TValue> _dict;
		}

		// Token: 0x02000241 RID: 577
		[Token(Token = "0x2000241")]
		[Attribute(Name = "DefaultMemberAttribute", RVA = "0x17260", Offset = "0x16660")]
		[Attribute(Name = "DebuggerDisplayAttribute", RVA = "0x17260", Offset = "0x16660")]
		[DebuggerTypeProxy(typeof(DictionaryValueCollectionDebugView<, >))]
		[Serializable]
		private sealed class ValueList : IList<TValue>, ICollection<TValue>, IEnumerable<TValue>, IEnumerable, ICollection
		{
			// Token: 0x06000E23 RID: 3619 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000E23")]
			[Address(RVA = "0x3B9630", Offset = "0x3B8A30", VA = "0x103B9630")]
			internal ValueList(SortedList<TKey, TValue> dictionary)
			{
			}

			// Token: 0x170002EC RID: 748
			// (get) Token: 0x06000E24 RID: 3620 RVA: 0x00007158 File Offset: 0x00005358
			[Token(Token = "0x170002EC")]
			public int Count
			{
				[Token(Token = "0x6000E24")]
				[Address(RVA = "0x7350D0", Offset = "0x7344D0", VA = "0x107350D0", Slot = "19")]
				get
				{
					return 0;
				}
			}

			// Token: 0x170002ED RID: 749
			// (get) Token: 0x06000E25 RID: 3621 RVA: 0x00007170 File Offset: 0x00005370
			[Token(Token = "0x170002ED")]
			public bool IsReadOnly
			{
				[Token(Token = "0x6000E25")]
				[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "10")]
				get
				{
					return default(bool);
				}
			}

			// Token: 0x170002EE RID: 750
			// (get) Token: 0x06000E26 RID: 3622 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170002EE")]
			object ICollection.SyncRoot
			{
				[Token(Token = "0x6000E26")]
				[Address(RVA = "0xDCDEB0", Offset = "0xDCD2B0", VA = "0x10DCDEB0", Slot = "20")]
				get
				{
					return null;
				}
			}

			// Token: 0x06000E27 RID: 3623 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000E27")]
			[Address(RVA = "0xDCD190", Offset = "0xDCC590", VA = "0x10DCD190", Slot = "11")]
			public void Add(TValue key)
			{
			}

			// Token: 0x06000E28 RID: 3624 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000E28")]
			[Address(RVA = "0xDCD280", Offset = "0xDCC680", VA = "0x10DCD280", Slot = "12")]
			public void Clear()
			{
			}

			// Token: 0x06000E29 RID: 3625 RVA: 0x00007188 File Offset: 0x00005388
			[Token(Token = "0x6000E29")]
			[Address(RVA = "0xDCD3C0", Offset = "0xDCC7C0", VA = "0x10DCD3C0", Slot = "13")]
			public bool Contains(TValue value)
			{
				return default(bool);
			}

			// Token: 0x06000E2A RID: 3626 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000E2A")]
			[Address(RVA = "0xDCD400", Offset = "0xDCC800", VA = "0x10DCD400", Slot = "14")]
			public void CopyTo(TValue[] array, int arrayIndex)
			{
			}

			// Token: 0x06000E2B RID: 3627 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000E2B")]
			[Address(RVA = "0xDCDA70", Offset = "0xDCCE70", VA = "0x10DCDA70", Slot = "18")]
			void ICollection.CopyTo(Array array, int index)
			{
			}

			// Token: 0x06000E2C RID: 3628 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000E2C")]
			[Address(RVA = "0xDCD600", Offset = "0xDCCA00", VA = "0x10DCD600", Slot = "7")]
			public void Insert(int index, TValue value)
			{
			}

			// Token: 0x170002EF RID: 751
			// (get) Token: 0x06000E2D RID: 3629 RVA: 0x00002050 File Offset: 0x00000250
			// (set) Token: 0x06000E2E RID: 3630 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x170002EF")]
			public TValue Item
			{
				[Token(Token = "0x6000E2D")]
				[Address(RVA = "0xDCDFA0", Offset = "0xDCD3A0", VA = "0x10DCDFA0", Slot = "4")]
				get
				{
					return null;
				}
				[Token(Token = "0x6000E2E")]
				[Address(RVA = "0xDCE0E0", Offset = "0xDCD4E0", VA = "0x10DCE0E0", Slot = "5")]
				set
				{
				}
			}

			// Token: 0x06000E2F RID: 3631 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000E2F")]
			[Address(RVA = "0xDC23B0", Offset = "0xDC17B0", VA = "0x10DC23B0", Slot = "16")]
			public IEnumerator<TValue> GetEnumerator()
			{
				return null;
			}

			// Token: 0x06000E30 RID: 3632 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000E30")]
			[Address(RVA = "0xDC23B0", Offset = "0xDC17B0", VA = "0x10DC23B0", Slot = "17")]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}

			// Token: 0x06000E31 RID: 3633 RVA: 0x000071A0 File Offset: 0x000053A0
			[Token(Token = "0x6000E31")]
			[Address(RVA = "0xDCD500", Offset = "0xDCC900", VA = "0x10DCD500", Slot = "6")]
			public int IndexOf(TValue value)
			{
				return 0;
			}

			// Token: 0x06000E32 RID: 3634 RVA: 0x000071B8 File Offset: 0x000053B8
			[Token(Token = "0x6000E32")]
			[Address(RVA = "0xDCD7E0", Offset = "0xDCCBE0", VA = "0x10DCD7E0", Slot = "15")]
			public bool Remove(TValue value)
			{
				return default(bool);
			}

			// Token: 0x06000E33 RID: 3635 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000E33")]
			[Address(RVA = "0xDCD6F0", Offset = "0xDCCAF0", VA = "0x10DCD6F0", Slot = "8")]
			public void RemoveAt(int index)
			{
			}

			// Token: 0x040009F6 RID: 2550
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40009F6")]
			private SortedList<TKey, TValue> _dict;
		}
	}
}
