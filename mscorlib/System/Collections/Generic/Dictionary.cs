using System;
using System.Diagnostics;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Collections.Generic
{
	/// <summary>Represents a collection of keys and values.</summary>
	/// <typeparam name="TKey">The type of the keys in the dictionary.</typeparam>
	/// <typeparam name="TValue">The type of the values in the dictionary.</typeparam>
	// Token: 0x02000591 RID: 1425
	[Token(Token = "0x2000591")]
	[DebuggerTypeProxy(typeof(IDictionaryDebugView<, >))]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x34700", Offset = "0x33B00")]
	[Attribute(Name = "DebuggerDisplayAttribute", RVA = "0x34700", Offset = "0x33B00")]
	[Serializable]
	public class Dictionary<TKey, TValue> : IDictionary<!0, !1>, ICollection<KeyValuePair<!0, !1>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, IDictionary, ICollection, IReadOnlyDictionary<!0, !1>, IReadOnlyCollection<KeyValuePair<TKey, TValue>>, ISerializable, IDeserializationCallback
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.Generic.Dictionary`2" /> class that is empty, has the default initial capacity, and uses the default equality comparer for the key type.</summary>
		// Token: 0x06002A01 RID: 10753 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002A01")]
		[Address(RVA = "0xAE4950", Offset = "0xAE3D50", VA = "0x10AE4950")]
		public Dictionary()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.Generic.Dictionary`2" /> class that is empty, has the specified initial capacity, and uses the default equality comparer for the key type.</summary>
		/// <param name="capacity">The initial number of elements that the <see cref="T:System.Collections.Generic.Dictionary`2" /> can contain.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="capacity" /> is less than 0.</exception>
		// Token: 0x06002A02 RID: 10754 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002A02")]
		[Address(RVA = "0x95D180", Offset = "0x95C580", VA = "0x1095D180")]
		public Dictionary(int capacity)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.Generic.Dictionary`2" /> class that is empty, has the default initial capacity, and uses the specified <see cref="T:System.Collections.Generic.IEqualityComparer`1" />.</summary>
		/// <param name="comparer">The <see cref="T:System.Collections.Generic.IEqualityComparer`1" /> implementation to use when comparing keys, or <see langword="null" /> to use the default <see cref="T:System.Collections.Generic.EqualityComparer`1" /> for the type of the key.</param>
		// Token: 0x06002A03 RID: 10755 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002A03")]
		[Address(RVA = "0xAE4E80", Offset = "0xAE4280", VA = "0x10AE4E80")]
		public Dictionary(IEqualityComparer<TKey> comparer)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.Generic.Dictionary`2" /> class that is empty, has the specified initial capacity, and uses the specified <see cref="T:System.Collections.Generic.IEqualityComparer`1" />.</summary>
		/// <param name="capacity">The initial number of elements that the <see cref="T:System.Collections.Generic.Dictionary`2" /> can contain.</param>
		/// <param name="comparer">The <see cref="T:System.Collections.Generic.IEqualityComparer`1" /> implementation to use when comparing keys, or <see langword="null" /> to use the default <see cref="T:System.Collections.Generic.EqualityComparer`1" /> for the type of the key.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="capacity" /> is less than 0.</exception>
		// Token: 0x06002A04 RID: 10756 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002A04")]
		[Address(RVA = "0xAE4890", Offset = "0xAE3C90", VA = "0x10AE4890")]
		public Dictionary(int capacity, IEqualityComparer<TKey> comparer)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.Generic.Dictionary`2" /> class that contains elements copied from the specified <see cref="T:System.Collections.Generic.IDictionary`2" /> and uses the default equality comparer for the key type.</summary>
		/// <param name="dictionary">The <see cref="T:System.Collections.Generic.IDictionary`2" /> whose elements are copied to the new <see cref="T:System.Collections.Generic.Dictionary`2" />.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="dictionary" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="dictionary" /> contains one or more duplicate keys.</exception>
		// Token: 0x06002A05 RID: 10757 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002A05")]
		[Address(RVA = "0xAE4A40", Offset = "0xAE3E40", VA = "0x10AE4A40")]
		public Dictionary(IDictionary<TKey, TValue> dictionary)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.Generic.Dictionary`2" /> class that contains elements copied from the specified <see cref="T:System.Collections.Generic.IDictionary`2" /> and uses the specified <see cref="T:System.Collections.Generic.IEqualityComparer`1" />.</summary>
		/// <param name="dictionary">The <see cref="T:System.Collections.Generic.IDictionary`2" /> whose elements are copied to the new <see cref="T:System.Collections.Generic.Dictionary`2" />.</param>
		/// <param name="comparer">The <see cref="T:System.Collections.Generic.IEqualityComparer`1" /> implementation to use when comparing keys, or <see langword="null" /> to use the default <see cref="T:System.Collections.Generic.EqualityComparer`1" /> for the type of the key.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="dictionary" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="dictionary" /> contains one or more duplicate keys.</exception>
		// Token: 0x06002A06 RID: 10758 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002A06")]
		[Address(RVA = "0xAE4F70", Offset = "0xAE4370", VA = "0x10AE4F70")]
		public Dictionary(IDictionary<TKey, TValue> dictionary, IEqualityComparer<TKey> comparer)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.Generic.Dictionary`2" /> class with serialized data.</summary>
		/// <param name="info">A <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object containing the information required to serialize the <see cref="T:System.Collections.Generic.Dictionary`2" />.</param>
		/// <param name="context">A <see cref="T:System.Runtime.Serialization.StreamingContext" /> structure containing the source and destination of the serialized stream associated with the <see cref="T:System.Collections.Generic.Dictionary`2" />.</param>
		// Token: 0x06002A07 RID: 10759 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002A07")]
		[Address(RVA = "0xAE4EB0", Offset = "0xAE42B0", VA = "0x10AE4EB0")]
		protected Dictionary(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Gets the number of key/value pairs contained in the <see cref="T:System.Collections.Generic.Dictionary`2" />.</summary>
		/// <returns>The number of key/value pairs contained in the <see cref="T:System.Collections.Generic.Dictionary`2" />.</returns>
		// Token: 0x17000668 RID: 1640
		// (get) Token: 0x06002A08 RID: 10760 RVA: 0x00016650 File Offset: 0x00014850
		[Token(Token = "0x17000668")]
		public int Count
		{
			[Token(Token = "0x6002A08")]
			[Address(RVA = "0xAE5310", Offset = "0xAE4710", VA = "0x10AE5310", Slot = "39")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets a collection containing the keys in the <see cref="T:System.Collections.Generic.Dictionary`2" />.</summary>
		/// <returns>A <see cref="T:System.Collections.Generic.Dictionary`2.KeyCollection" /> containing the keys in the <see cref="T:System.Collections.Generic.Dictionary`2" />.</returns>
		// Token: 0x17000669 RID: 1641
		// (get) Token: 0x06002A09 RID: 10761 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000669")]
		public Dictionary<TKey, TValue>.KeyCollection Keys
		{
			[Token(Token = "0x6002A09")]
			[Address(RVA = "0xAE2230", Offset = "0xAE1630", VA = "0x10AE2230")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700066A RID: 1642
		// (get) Token: 0x06002A0A RID: 10762 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700066A")]
		ICollection<TKey> IDictionary<!0, !1>.Keys
		{
			[Token(Token = "0x6002A0A")]
			[Address(RVA = "0xAE2230", Offset = "0xAE1630", VA = "0x10AE2230", Slot = "6")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700066B RID: 1643
		// (get) Token: 0x06002A0B RID: 10763 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700066B")]
		IEnumerable<TKey> IReadOnlyDictionary<!0, !1>.Keys
		{
			[Token(Token = "0x6002A0B")]
			[Address(RVA = "0xAE2230", Offset = "0xAE1630", VA = "0x10AE2230", Slot = "37")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets a collection containing the values in the <see cref="T:System.Collections.Generic.Dictionary`2" />.</summary>
		/// <returns>A <see cref="T:System.Collections.Generic.Dictionary`2.ValueCollection" /> containing the values in the <see cref="T:System.Collections.Generic.Dictionary`2" />.</returns>
		// Token: 0x1700066C RID: 1644
		// (get) Token: 0x06002A0C RID: 10764 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700066C")]
		public Dictionary<TKey, TValue>.ValueCollection Values
		{
			[Token(Token = "0x6002A0C")]
			[Address(RVA = "0xAE2290", Offset = "0xAE1690", VA = "0x10AE2290")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700066D RID: 1645
		// (get) Token: 0x06002A0D RID: 10765 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700066D")]
		ICollection<TValue> IDictionary<!0, !1>.Values
		{
			[Token(Token = "0x6002A0D")]
			[Address(RVA = "0xAE2290", Offset = "0xAE1690", VA = "0x10AE2290", Slot = "7")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700066E RID: 1646
		// (get) Token: 0x06002A0E RID: 10766 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700066E")]
		IEnumerable<TValue> IReadOnlyDictionary<!0, !1>.Values
		{
			[Token(Token = "0x6002A0E")]
			[Address(RVA = "0xAE2290", Offset = "0xAE1690", VA = "0x10AE2290", Slot = "38")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the value associated with the specified key.</summary>
		/// <param name="key">The key of the value to get or set.</param>
		/// <returns>The value associated with the specified key. If the specified key is not found, a get operation throws a <see cref="T:System.Collections.Generic.KeyNotFoundException" />, and a set operation creates a new element with the specified key.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Collections.Generic.KeyNotFoundException">The property is retrieved and <paramref name="key" /> does not exist in the collection.</exception>
		// Token: 0x1700066F RID: 1647
		// (get) Token: 0x06002A0F RID: 10767 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x06002A10 RID: 10768 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700066F")]
		public TValue Item
		{
			[Token(Token = "0x6002A0F")]
			[Address(RVA = "0xAE53C0", Offset = "0xAE47C0", VA = "0x10AE53C0", Slot = "36")]
			get
			{
				return null;
			}
			[Token(Token = "0x6002A10")]
			[Address(RVA = "0xAE54A0", Offset = "0xAE48A0", VA = "0x10AE54A0", Slot = "5")]
			set
			{
			}
		}

		/// <summary>Adds the specified key and value to the dictionary.</summary>
		/// <param name="key">The key of the element to add.</param>
		/// <param name="value">The value of the element to add. The value can be <see langword="null" /> for reference types.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">An element with the same key already exists in the <see cref="T:System.Collections.Generic.Dictionary`2" />.</exception>
		// Token: 0x06002A11 RID: 10769 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002A11")]
		[Address(RVA = "0xADFF70", Offset = "0xADF370", VA = "0x10ADFF70", Slot = "9")]
		public void Add(TKey key, TValue value)
		{
		}

		// Token: 0x06002A12 RID: 10770 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002A12")]
		[Address(RVA = "0xAE1F00", Offset = "0xAE1300", VA = "0x10AE1F00", Slot = "14")]
		void ICollection<KeyValuePair<!0, !1>>.Add(KeyValuePair<TKey, TValue> keyValuePair)
		{
		}

		// Token: 0x06002A13 RID: 10771 RVA: 0x00016668 File Offset: 0x00014868
		[Token(Token = "0x6002A13")]
		[Address(RVA = "0xAE1FE0", Offset = "0xAE13E0", VA = "0x10AE1FE0", Slot = "16")]
		bool ICollection<KeyValuePair<!0, !1>>.Contains(KeyValuePair<TKey, TValue> keyValuePair)
		{
			return default(bool);
		}

		// Token: 0x06002A14 RID: 10772 RVA: 0x00016680 File Offset: 0x00014880
		[Token(Token = "0x6002A14")]
		[Address(RVA = "0xAE20B0", Offset = "0xAE14B0", VA = "0x10AE20B0", Slot = "18")]
		bool ICollection<KeyValuePair<!0, !1>>.Remove(KeyValuePair<TKey, TValue> keyValuePair)
		{
			return default(bool);
		}

		/// <summary>Removes all keys and values from the <see cref="T:System.Collections.Generic.Dictionary`2" />.</summary>
		// Token: 0x06002A15 RID: 10773 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002A15")]
		[Address(RVA = "0xADFFB0", Offset = "0xADF3B0", VA = "0x10ADFFB0", Slot = "27")]
		public void Clear()
		{
		}

		/// <summary>Determines whether the <see cref="T:System.Collections.Generic.Dictionary`2" /> contains the specified key.</summary>
		/// <param name="key">The key to locate in the <see cref="T:System.Collections.Generic.Dictionary`2" />.</param>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Collections.Generic.Dictionary`2" /> contains an element with the specified key; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is <see langword="null" />.</exception>
		// Token: 0x06002A16 RID: 10774 RVA: 0x00016698 File Offset: 0x00014898
		[Token(Token = "0x6002A16")]
		[Address(RVA = "0xAE0040", Offset = "0xADF440", VA = "0x10AE0040", Slot = "34")]
		public bool ContainsKey(TKey key)
		{
			return default(bool);
		}

		/// <summary>Determines whether the <see cref="T:System.Collections.Generic.Dictionary`2" /> contains a specific value.</summary>
		/// <param name="value">The value to locate in the <see cref="T:System.Collections.Generic.Dictionary`2" />. The value can be <see langword="null" /> for reference types.</param>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Collections.Generic.Dictionary`2" /> contains an element with the specified value; otherwise, <see langword="false" />.</returns>
		// Token: 0x06002A17 RID: 10775 RVA: 0x000166B0 File Offset: 0x000148B0
		[Token(Token = "0x6002A17")]
		[Address(RVA = "0xAE0080", Offset = "0xADF480", VA = "0x10AE0080")]
		public bool ContainsValue(TValue value)
		{
			return default(bool);
		}

		// Token: 0x06002A18 RID: 10776 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002A18")]
		[Address(RVA = "0xAE0390", Offset = "0xADF790", VA = "0x10AE0390")]
		private void CopyTo(KeyValuePair<TKey, TValue>[] array, int index)
		{
		}

		/// <summary>Returns an enumerator that iterates through the <see cref="T:System.Collections.Generic.Dictionary`2" />.</summary>
		/// <returns>A <see cref="T:System.Collections.Generic.Dictionary`2.Enumerator" /> structure for the <see cref="T:System.Collections.Generic.Dictionary`2" />.</returns>
		// Token: 0x06002A19 RID: 10777 RVA: 0x000166C8 File Offset: 0x000148C8
		[Token(Token = "0x6002A19")]
		[Address(RVA = "0xD2FAC0", Offset = "0xD2EEC0", VA = "0x10D2FAC0")]
		public Dictionary<TKey, TValue>.Enumerator GetEnumerator()
		{
			return default(Dictionary<TKey, TValue>.Enumerator);
		}

		// Token: 0x06002A1A RID: 10778 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002A1A")]
		[Address(RVA = "0xAE22F0", Offset = "0xAE16F0", VA = "0x10AE22F0", Slot = "19")]
		IEnumerator<KeyValuePair<TKey, TValue>> IEnumerable<KeyValuePair<!0, !1>>.GetEnumerator()
		{
			return null;
		}

		/// <summary>Implements the <see cref="T:System.Runtime.Serialization.ISerializable" /> interface and returns the data needed to serialize the <see cref="T:System.Collections.Generic.Dictionary`2" /> instance.</summary>
		/// <param name="info">A <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object that contains the information required to serialize the <see cref="T:System.Collections.Generic.Dictionary`2" /> instance.</param>
		/// <param name="context">A <see cref="T:System.Runtime.Serialization.StreamingContext" /> structure that contains the source and destination of the serialized stream associated with the <see cref="T:System.Collections.Generic.Dictionary`2" /> instance.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="info" /> is <see langword="null" />.</exception>
		// Token: 0x06002A1B RID: 10779 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002A1B")]
		[Address(RVA = "0xAE09C0", Offset = "0xADFDC0", VA = "0x10AE09C0", Slot = "42")]
		public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x06002A1C RID: 10780 RVA: 0x000166E0 File Offset: 0x000148E0
		[Token(Token = "0x6002A1C")]
		[Address(RVA = "0xAE0690", Offset = "0xADFA90", VA = "0x10AE0690")]
		private int FindEntry(TKey key)
		{
			return 0;
		}

		// Token: 0x06002A1D RID: 10781 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002A1D")]
		[Address(RVA = "0xAE0B50", Offset = "0xADFF50", VA = "0x10AE0B50")]
		private void Initialize(int capacity)
		{
		}

		// Token: 0x06002A1E RID: 10782 RVA: 0x000166F8 File Offset: 0x000148F8
		[Token(Token = "0x6002A1E")]
		[Address(RVA = "0xAE4020", Offset = "0xAE3420", VA = "0x10AE4020")]
		private bool TryInsert(TKey key, TValue value, InsertionBehavior behavior)
		{
			return default(bool);
		}

		/// <summary>Implements the <see cref="T:System.Runtime.Serialization.ISerializable" /> interface and raises the deserialization event when the deserialization is complete.</summary>
		/// <param name="sender">The source of the deserialization event.</param>
		/// <exception cref="T:System.Runtime.Serialization.SerializationException">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object associated with the current <see cref="T:System.Collections.Generic.Dictionary`2" /> instance is invalid.</exception>
		// Token: 0x06002A1F RID: 10783 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002A1F")]
		[Address(RVA = "0xAE1260", Offset = "0xAE0660", VA = "0x10AE1260", Slot = "43")]
		public virtual void OnDeserialization(object sender)
		{
		}

		// Token: 0x06002A20 RID: 10784 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002A20")]
		[Address(RVA = "0xAE1A50", Offset = "0xAE0E50", VA = "0x10AE1A50")]
		private void Resize()
		{
		}

		// Token: 0x06002A21 RID: 10785 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002A21")]
		[Address(RVA = "0xAE1B30", Offset = "0xAE0F30", VA = "0x10AE1B30")]
		private void Resize(int newSize, bool forceNewHashCodes)
		{
		}

		/// <summary>Removes the value with the specified key from the <see cref="T:System.Collections.Generic.Dictionary`2" />.</summary>
		/// <param name="key">The key of the element to remove.</param>
		/// <returns>
		///   <see langword="true" /> if the element is successfully found and removed; otherwise, <see langword="false" />.  This method returns <see langword="false" /> if <paramref name="key" /> is not found in the <see cref="T:System.Collections.Generic.Dictionary`2" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is <see langword="null" />.</exception>
		// Token: 0x06002A22 RID: 10786 RVA: 0x00016710 File Offset: 0x00014910
		[Token(Token = "0x6002A22")]
		[Address(RVA = "0xAE1840", Offset = "0xAE0C40", VA = "0x10AE1840", Slot = "10")]
		public bool Remove(TKey key)
		{
			return default(bool);
		}

		/// <summary>Gets the value associated with the specified key.</summary>
		/// <param name="key">The key of the value to get.</param>
		/// <param name="value">When this method returns, contains the value associated with the specified key, if the key is found; otherwise, the default value for the type of the <paramref name="value" /> parameter. This parameter is passed uninitialized.</param>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Collections.Generic.Dictionary`2" /> contains an element with the specified key; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is <see langword="null" />.</exception>
		// Token: 0x06002A23 RID: 10787 RVA: 0x00016728 File Offset: 0x00014928
		[Token(Token = "0x6002A23")]
		[Address(RVA = "0xAE3FB0", Offset = "0xAE33B0", VA = "0x10AE3FB0", Slot = "35")]
		public bool TryGetValue(TKey key, out TValue value)
		{
			return default(bool);
		}

		// Token: 0x06002A24 RID: 10788 RVA: 0x00016740 File Offset: 0x00014940
		[Token(Token = "0x6002A24")]
		[Address(RVA = "0xAE3EC0", Offset = "0xAE32C0", VA = "0x10AE3EC0")]
		public bool TryAdd(TKey key, TValue value)
		{
			return default(bool);
		}

		// Token: 0x17000670 RID: 1648
		// (get) Token: 0x06002A25 RID: 10789 RVA: 0x00016758 File Offset: 0x00014958
		[Token(Token = "0x17000670")]
		bool ICollection<KeyValuePair<!0, !1>>.IsReadOnly
		{
			[Token(Token = "0x6002A25")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "13")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06002A26 RID: 10790 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002A26")]
		[Address(RVA = "0xAE2080", Offset = "0xAE1480", VA = "0x10AE2080", Slot = "17")]
		void ICollection<KeyValuePair<!0, !1>>.CopyTo(KeyValuePair<TKey, TValue>[] array, int index)
		{
		}

		/// <summary>Copies the elements of the <see cref="T:System.Collections.Generic.ICollection`1" /> to an array, starting at the specified array index.</summary>
		/// <param name="array">The one-dimensional array that is the destination of the elements copied from <see cref="T:System.Collections.Generic.ICollection`1" />. The array must have zero-based indexing.</param>
		/// <param name="index">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than 0.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="array" /> is multidimensional.  
		/// -or-  
		/// <paramref name="array" /> does not have zero-based indexing.  
		/// -or-  
		/// The number of elements in the source <see cref="T:System.Collections.Generic.ICollection`1" /> is greater than the available space from <paramref name="index" /> to the end of the destination <paramref name="array" />.  
		/// -or-  
		/// The type of the source <see cref="T:System.Collections.Generic.ICollection`1" /> cannot be cast automatically to the type of the destination <paramref name="array" />.</exception>
		// Token: 0x06002A27 RID: 10791 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002A27")]
		[Address(RVA = "0xAE28C0", Offset = "0xAE1CC0", VA = "0x10AE28C0", Slot = "31")]
		void ICollection.CopyTo(Array array, int index)
		{
		}

		/// <summary>Returns an enumerator that iterates through the collection.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> that can be used to iterate through the collection.</returns>
		// Token: 0x06002A28 RID: 10792 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002A28")]
		[Address(RVA = "0xAE22F0", Offset = "0xAE16F0", VA = "0x10AE22F0", Slot = "20")]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		/// <summary>Gets an object that can be used to synchronize access to the <see cref="T:System.Collections.ICollection" />.</summary>
		/// <returns>An object that can be used to synchronize access to the <see cref="T:System.Collections.ICollection" />.</returns>
		// Token: 0x17000671 RID: 1649
		// (get) Token: 0x06002A29 RID: 10793 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000671")]
		object ICollection.SyncRoot
		{
			[Token(Token = "0x6002A29")]
			[Address(RVA = "0xAE2DA0", Offset = "0xAE21A0", VA = "0x10AE2DA0", Slot = "33")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets a value that indicates whether the <see cref="T:System.Collections.IDictionary" /> is read-only.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Collections.IDictionary" /> is read-only; otherwise, <see langword="false" />.  In the default implementation of <see cref="T:System.Collections.Generic.Dictionary`2" />, this property always returns <see langword="false" />.</returns>
		// Token: 0x17000672 RID: 1650
		// (get) Token: 0x06002A2A RID: 10794 RVA: 0x00016770 File Offset: 0x00014970
		[Token(Token = "0x17000672")]
		bool IDictionary.IsReadOnly
		{
			[Token(Token = "0x6002A2A")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "28")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets an <see cref="T:System.Collections.ICollection" /> containing the keys of the <see cref="T:System.Collections.IDictionary" />.</summary>
		/// <returns>An <see cref="T:System.Collections.ICollection" /> containing the keys of the <see cref="T:System.Collections.IDictionary" />.</returns>
		// Token: 0x17000673 RID: 1651
		// (get) Token: 0x06002A2B RID: 10795 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000673")]
		ICollection IDictionary.Keys
		{
			[Token(Token = "0x6002A2B")]
			[Address(RVA = "0xAE3870", Offset = "0xAE2C70", VA = "0x10AE3870", Slot = "23")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets an <see cref="T:System.Collections.ICollection" /> containing the values in the <see cref="T:System.Collections.IDictionary" />.</summary>
		/// <returns>An <see cref="T:System.Collections.ICollection" /> containing the values in the <see cref="T:System.Collections.IDictionary" />.</returns>
		// Token: 0x17000674 RID: 1652
		// (get) Token: 0x06002A2C RID: 10796 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000674")]
		ICollection IDictionary.Values
		{
			[Token(Token = "0x6002A2C")]
			[Address(RVA = "0xAE38A0", Offset = "0xAE2CA0", VA = "0x10AE38A0", Slot = "24")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the value with the specified key.</summary>
		/// <param name="key">The key of the value to get.</param>
		/// <returns>The value associated with the specified key, or <see langword="null" /> if <paramref name="key" /> is not in the dictionary or <paramref name="key" /> is of a type that is not assignable to the key type <paramref name="TKey" /> of the <see cref="T:System.Collections.Generic.Dictionary`2" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">A value is being assigned, and <paramref name="key" /> is of a type that is not assignable to the key type <paramref name="TKey" /> of the <see cref="T:System.Collections.Generic.Dictionary`2" />.  
		///  -or-  
		///  A value is being assigned, and <paramref name="value" /> is of a type that is not assignable to the value type <paramref name="TValue" /> of the <see cref="T:System.Collections.Generic.Dictionary`2" />.</exception>
		// Token: 0x17000675 RID: 1653
		// (get) Token: 0x06002A2D RID: 10797 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x06002A2E RID: 10798 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000675")]
		object IDictionary.Item
		{
			[Token(Token = "0x6002A2D")]
			[Address(RVA = "0xAE3770", Offset = "0xAE2B70", VA = "0x10AE3770", Slot = "21")]
			get
			{
				return null;
			}
			[Token(Token = "0x6002A2E")]
			[Address(RVA = "0xAE38D0", Offset = "0xAE2CD0", VA = "0x10AE38D0", Slot = "22")]
			set
			{
			}
		}

		// Token: 0x06002A2F RID: 10799 RVA: 0x00016788 File Offset: 0x00014988
		[Token(Token = "0x6002A2F")]
		[Address(RVA = "0xAE0DD0", Offset = "0xAE01D0", VA = "0x10AE0DD0")]
		private static bool IsCompatibleKey(object key)
		{
			return default(bool);
		}

		/// <summary>Adds the specified key and value to the dictionary.</summary>
		/// <param name="key">The object to use as the key.</param>
		/// <param name="value">The object to use as the value.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="key" /> is of a type that is not assignable to the key type <paramref name="TKey" /> of the <see cref="T:System.Collections.Generic.Dictionary`2" />.  
		/// -or-  
		/// <paramref name="value" /> is of a type that is not assignable to <paramref name="TValue" />, the type of values in the <see cref="T:System.Collections.Generic.Dictionary`2" />.  
		/// -or-  
		/// A value with the same key already exists in the <see cref="T:System.Collections.Generic.Dictionary`2" />.</exception>
		// Token: 0x06002A30 RID: 10800 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002A30")]
		[Address(RVA = "0xAE3160", Offset = "0xAE2560", VA = "0x10AE3160", Slot = "26")]
		void IDictionary.Add(object key, object value)
		{
		}

		/// <summary>Determines whether the <see cref="T:System.Collections.IDictionary" /> contains an element with the specified key.</summary>
		/// <param name="key">The key to locate in the <see cref="T:System.Collections.IDictionary" />.</param>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Collections.IDictionary" /> contains an element with the specified key; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is <see langword="null" />.</exception>
		// Token: 0x06002A31 RID: 10801 RVA: 0x000167A0 File Offset: 0x000149A0
		[Token(Token = "0x6002A31")]
		[Address(RVA = "0xAE3450", Offset = "0xAE2850", VA = "0x10AE3450", Slot = "25")]
		bool IDictionary.Contains(object key)
		{
			return default(bool);
		}

		/// <summary>Returns an <see cref="T:System.Collections.IDictionaryEnumerator" /> for the <see cref="T:System.Collections.IDictionary" />.</summary>
		/// <returns>An <see cref="T:System.Collections.IDictionaryEnumerator" /> for the <see cref="T:System.Collections.IDictionary" />.</returns>
		// Token: 0x06002A32 RID: 10802 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002A32")]
		[Address(RVA = "0xAE34F0", Offset = "0xAE28F0", VA = "0x10AE34F0", Slot = "29")]
		IDictionaryEnumerator IDictionary.GetEnumerator()
		{
			return null;
		}

		/// <summary>Removes the element with the specified key from the <see cref="T:System.Collections.IDictionary" />.</summary>
		/// <param name="key">The key of the element to remove.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is <see langword="null" />.</exception>
		// Token: 0x06002A33 RID: 10803 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002A33")]
		[Address(RVA = "0xAE35E0", Offset = "0xAE29E0", VA = "0x10AE35E0", Slot = "30")]
		void IDictionary.Remove(object key)
		{
		}

		// Token: 0x040017FF RID: 6143
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40017FF")]
		private int[] buckets;

		// Token: 0x04001800 RID: 6144
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001800")]
		private Dictionary<TKey, TValue>.Entry[] entries;

		// Token: 0x04001801 RID: 6145
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001801")]
		private int count;

		// Token: 0x04001802 RID: 6146
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001802")]
		private int version;

		// Token: 0x04001803 RID: 6147
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001803")]
		private int freeList;

		// Token: 0x04001804 RID: 6148
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001804")]
		private int freeCount;

		// Token: 0x04001805 RID: 6149
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001805")]
		private IEqualityComparer<TKey> comparer;

		// Token: 0x04001806 RID: 6150
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001806")]
		private Dictionary<TKey, TValue>.KeyCollection keys;

		// Token: 0x04001807 RID: 6151
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001807")]
		private Dictionary<TKey, TValue>.ValueCollection values;

		// Token: 0x04001808 RID: 6152
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001808")]
		private object _syncRoot;

		// Token: 0x04001809 RID: 6153
		[Token(Token = "0x4001809")]
		private const string VersionName = "Version";

		// Token: 0x0400180A RID: 6154
		[Token(Token = "0x400180A")]
		private const string HashSizeName = "HashSize";

		// Token: 0x0400180B RID: 6155
		[Token(Token = "0x400180B")]
		private const string KeyValuePairsName = "KeyValuePairs";

		// Token: 0x0400180C RID: 6156
		[Token(Token = "0x400180C")]
		private const string ComparerName = "Comparer";

		// Token: 0x02000592 RID: 1426
		[Token(Token = "0x2000592")]
		private struct Entry
		{
			// Token: 0x0400180D RID: 6157
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400180D")]
			public int hashCode;

			// Token: 0x0400180E RID: 6158
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400180E")]
			public int next;

			// Token: 0x0400180F RID: 6159
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400180F")]
			public TKey key;

			// Token: 0x04001810 RID: 6160
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4001810")]
			public TValue value;
		}

		/// <summary>Enumerates the elements of a <see cref="T:System.Collections.Generic.Dictionary`2" />.</summary>
		/// <typeparam name="TKey" />
		/// <typeparam name="TValue" />
		// Token: 0x02000593 RID: 1427
		[Token(Token = "0x2000593")]
		[Serializable]
		public struct Enumerator : IEnumerator<KeyValuePair<!0, !1>>, IDisposable, IEnumerator, IDictionaryEnumerator
		{
			// Token: 0x06002A34 RID: 10804 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002A34")]
			[Address(RVA = "0x7E5F10", Offset = "0x7E5310", VA = "0x107E5F10")]
			internal Enumerator(Dictionary<TKey, TValue> dictionary, int getEnumeratorRetType)
			{
			}

			/// <summary>Advances the enumerator to the next element of the <see cref="T:System.Collections.Generic.Dictionary`2" />.</summary>
			/// <returns>
			///   <see langword="true" /> if the enumerator was successfully advanced to the next element; <see langword="false" /> if the enumerator has passed the end of the collection.</returns>
			/// <exception cref="T:System.InvalidOperationException">The collection was modified after the enumerator was created.</exception>
			// Token: 0x06002A35 RID: 10805 RVA: 0x000167B8 File Offset: 0x000149B8
			[Token(Token = "0x6002A35")]
			[Address(RVA = "0x7DDEF0", Offset = "0x7DD2F0", VA = "0x107DDEF0", Slot = "6")]
			public bool MoveNext()
			{
				return default(bool);
			}

			/// <summary>Gets the element at the current position of the enumerator.</summary>
			/// <returns>The element in the <see cref="T:System.Collections.Generic.Dictionary`2" /> at the current position of the enumerator.</returns>
			// Token: 0x17000676 RID: 1654
			// (get) Token: 0x06002A36 RID: 10806 RVA: 0x000167D0 File Offset: 0x000149D0
			[Token(Token = "0x17000676")]
			public KeyValuePair<TKey, TValue> Current
			{
				[Token(Token = "0x6002A36")]
				[Address(RVA = "0x436C30", Offset = "0x436030", VA = "0x10436C30", Slot = "4")]
				get
				{
					return default(KeyValuePair<TKey, TValue>);
				}
			}

			/// <summary>Releases all resources used by the <see cref="T:System.Collections.Generic.Dictionary`2.Enumerator" />.</summary>
			// Token: 0x06002A37 RID: 10807 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002A37")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
			public void Dispose()
			{
			}

			/// <summary>Gets the element at the current position of the enumerator.</summary>
			/// <returns>The element in the collection at the current position of the enumerator, as an <see cref="T:System.Object" />.</returns>
			/// <exception cref="T:System.InvalidOperationException">The enumerator is positioned before the first element of the collection or after the last element.</exception>
			// Token: 0x17000677 RID: 1655
			// (get) Token: 0x06002A38 RID: 10808 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x17000677")]
			object IEnumerator.Current
			{
				[Token(Token = "0x6002A38")]
				[Address(RVA = "0x7E3640", Offset = "0x7E2A40", VA = "0x107E3640", Slot = "7")]
				get
				{
					return null;
				}
			}

			/// <summary>Sets the enumerator to its initial position, which is before the first element in the collection.</summary>
			/// <exception cref="T:System.InvalidOperationException">The collection was modified after the enumerator was created.</exception>
			// Token: 0x06002A39 RID: 10809 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002A39")]
			[Address(RVA = "0x7E2DE0", Offset = "0x7E21E0", VA = "0x107E2DE0", Slot = "8")]
			void IEnumerator.Reset()
			{
			}

			/// <summary>Gets the element at the current position of the enumerator.</summary>
			/// <returns>The element in the dictionary at the current position of the enumerator, as a <see cref="T:System.Collections.DictionaryEntry" />.</returns>
			/// <exception cref="T:System.InvalidOperationException">The enumerator is positioned before the first element of the collection or after the last element.</exception>
			// Token: 0x17000678 RID: 1656
			// (get) Token: 0x06002A3A RID: 10810 RVA: 0x000167E8 File Offset: 0x000149E8
			[Token(Token = "0x17000678")]
			DictionaryEntry IDictionaryEnumerator.Entry
			{
				[Token(Token = "0x6002A3A")]
				[Address(RVA = "0x7DF220", Offset = "0x7DE620", VA = "0x107DF220", Slot = "11")]
				get
				{
					return default(DictionaryEntry);
				}
			}

			/// <summary>Gets the key of the element at the current position of the enumerator.</summary>
			/// <returns>The key of the element in the dictionary at the current position of the enumerator.</returns>
			/// <exception cref="T:System.InvalidOperationException">The enumerator is positioned before the first element of the collection or after the last element.</exception>
			// Token: 0x17000679 RID: 1657
			// (get) Token: 0x06002A3B RID: 10811 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x17000679")]
			object IDictionaryEnumerator.Key
			{
				[Token(Token = "0x6002A3B")]
				[Address(RVA = "0x7E1820", Offset = "0x7E0C20", VA = "0x107E1820", Slot = "9")]
				get
				{
					return null;
				}
			}

			/// <summary>Gets the value of the element at the current position of the enumerator.</summary>
			/// <returns>The value of the element in the dictionary at the current position of the enumerator.</returns>
			/// <exception cref="T:System.InvalidOperationException">The enumerator is positioned before the first element of the collection or after the last element.</exception>
			// Token: 0x1700067A RID: 1658
			// (get) Token: 0x06002A3C RID: 10812 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x1700067A")]
			object IDictionaryEnumerator.Value
			{
				[Token(Token = "0x6002A3C")]
				[Address(RVA = "0x7E19E0", Offset = "0x7E0DE0", VA = "0x107E19E0", Slot = "10")]
				get
				{
					return null;
				}
			}

			// Token: 0x04001811 RID: 6161
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4001811")]
			private Dictionary<TKey, TValue> dictionary;

			// Token: 0x04001812 RID: 6162
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4001812")]
			private int version;

			// Token: 0x04001813 RID: 6163
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4001813")]
			private int index;

			// Token: 0x04001814 RID: 6164
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4001814")]
			private KeyValuePair<TKey, TValue> current;

			// Token: 0x04001815 RID: 6165
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4001815")]
			private int getEnumeratorRetType;
		}

		/// <summary>Represents the collection of keys in a <see cref="T:System.Collections.Generic.Dictionary`2" />. This class cannot be inherited.</summary>
		/// <typeparam name="TKey" />
		/// <typeparam name="TValue" />
		// Token: 0x02000594 RID: 1428
		[Token(Token = "0x2000594")]
		[DebuggerTypeProxy(typeof(DictionaryKeyCollectionDebugView<, >))]
		[Attribute(Name = "DebuggerDisplayAttribute", RVA = "0x348E0", Offset = "0x33CE0")]
		[Serializable]
		public sealed class KeyCollection : ICollection<!0>, IEnumerable<!0>, IEnumerable, ICollection, IReadOnlyCollection<TKey>
		{
			/// <summary>Initializes a new instance of the <see cref="T:System.Collections.Generic.Dictionary`2.KeyCollection" /> class that reflects the keys in the specified <see cref="T:System.Collections.Generic.Dictionary`2" />.</summary>
			/// <param name="dictionary">The <see cref="T:System.Collections.Generic.Dictionary`2" /> whose keys are reflected in the new <see cref="T:System.Collections.Generic.Dictionary`2.KeyCollection" />.</param>
			/// <exception cref="T:System.ArgumentNullException">
			///   <paramref name="dictionary" /> is <see langword="null" />.</exception>
			// Token: 0x06002A3D RID: 10813 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002A3D")]
			[Address(RVA = "0x6F7080", Offset = "0x6F6480", VA = "0x106F7080")]
			public KeyCollection(Dictionary<TKey, TValue> dictionary)
			{
			}

			/// <summary>Returns an enumerator that iterates through the <see cref="T:System.Collections.Generic.Dictionary`2.KeyCollection" />.</summary>
			/// <returns>A <see cref="T:System.Collections.Generic.Dictionary`2.KeyCollection.Enumerator" /> for the <see cref="T:System.Collections.Generic.Dictionary`2.KeyCollection" />.</returns>
			// Token: 0x06002A3E RID: 10814 RVA: 0x00016800 File Offset: 0x00014A00
			[Token(Token = "0x6002A3E")]
			[Address(RVA = "0x8D31A0", Offset = "0x8D25A0", VA = "0x108D31A0")]
			public Dictionary<TKey, TValue>.KeyCollection.Enumerator GetEnumerator()
			{
				return default(Dictionary<TKey, TValue>.KeyCollection.Enumerator);
			}

			/// <summary>Copies the <see cref="T:System.Collections.Generic.Dictionary`2.KeyCollection" /> elements to an existing one-dimensional <see cref="T:System.Array" />, starting at the specified array index.</summary>
			/// <param name="array">The one-dimensional <see cref="T:System.Array" /> that is the destination of the elements copied from <see cref="T:System.Collections.Generic.Dictionary`2.KeyCollection" />. The <see cref="T:System.Array" /> must have zero-based indexing.</param>
			/// <param name="index">The zero-based index in <paramref name="array" /> at which copying begins.</param>
			/// <exception cref="T:System.ArgumentNullException">
			///   <paramref name="array" /> is <see langword="null" />.</exception>
			/// <exception cref="T:System.ArgumentOutOfRangeException">
			///   <paramref name="index" /> is less than zero.</exception>
			/// <exception cref="T:System.ArgumentException">The number of elements in the source <see cref="T:System.Collections.Generic.Dictionary`2.KeyCollection" /> is greater than the available space from <paramref name="index" /> to the end of the destination <paramref name="array" />.</exception>
			// Token: 0x06002A3F RID: 10815 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002A3F")]
			[Address(RVA = "0x6F1570", Offset = "0x6F0970", VA = "0x106F1570", Slot = "9")]
			public void CopyTo(TKey[] array, int index)
			{
			}

			/// <summary>Gets the number of elements contained in the <see cref="T:System.Collections.Generic.Dictionary`2.KeyCollection" />.</summary>
			/// <returns>The number of elements contained in the <see cref="T:System.Collections.Generic.Dictionary`2.KeyCollection" />.  
			///  Retrieving the value of this property is an O(1) operation.</returns>
			// Token: 0x1700067B RID: 1659
			// (get) Token: 0x06002A40 RID: 10816 RVA: 0x00016818 File Offset: 0x00014A18
			[Token(Token = "0x1700067B")]
			public int Count
			{
				[Token(Token = "0x6002A40")]
				[Address(RVA = "0x6F7780", Offset = "0x6F6B80", VA = "0x106F7780", Slot = "16")]
				get
				{
					return 0;
				}
			}

			// Token: 0x1700067C RID: 1660
			// (get) Token: 0x06002A41 RID: 10817 RVA: 0x00016830 File Offset: 0x00014A30
			[Token(Token = "0x1700067C")]
			bool ICollection<!0>.IsReadOnly
			{
				[Token(Token = "0x6002A41")]
				[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "5")]
				get
				{
					return default(bool);
				}
			}

			// Token: 0x06002A42 RID: 10818 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002A42")]
			[Address(RVA = "0x6F2D70", Offset = "0x6F2170", VA = "0x106F2D70", Slot = "6")]
			void ICollection<!0>.Add(TKey item)
			{
			}

			// Token: 0x06002A43 RID: 10819 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002A43")]
			[Address(RVA = "0x6F34A0", Offset = "0x6F28A0", VA = "0x106F34A0", Slot = "7")]
			void ICollection<!0>.Clear()
			{
			}

			// Token: 0x06002A44 RID: 10820 RVA: 0x00016848 File Offset: 0x00014A48
			[Token(Token = "0x6002A44")]
			[Address(RVA = "0x6F3620", Offset = "0x6F2A20", VA = "0x106F3620", Slot = "8")]
			bool ICollection<!0>.Contains(TKey item)
			{
				return default(bool);
			}

			// Token: 0x06002A45 RID: 10821 RVA: 0x00016860 File Offset: 0x00014A60
			[Token(Token = "0x6002A45")]
			[Address(RVA = "0x6F3810", Offset = "0x6F2C10", VA = "0x106F3810", Slot = "10")]
			bool ICollection<!0>.Remove(TKey item)
			{
				return default(bool);
			}

			// Token: 0x06002A46 RID: 10822 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x6002A46")]
			[Address(RVA = "0x6F3AE0", Offset = "0x6F2EE0", VA = "0x106F3AE0", Slot = "11")]
			IEnumerator<TKey> IEnumerable<!0>.GetEnumerator()
			{
				return null;
			}

			/// <summary>Returns an enumerator that iterates through a collection.</summary>
			/// <returns>An <see cref="T:System.Collections.IEnumerator" /> that can be used to iterate through the collection.</returns>
			// Token: 0x06002A47 RID: 10823 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x6002A47")]
			[Address(RVA = "0x6F3AE0", Offset = "0x6F2EE0", VA = "0x106F3AE0", Slot = "12")]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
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
			// Token: 0x06002A48 RID: 10824 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002A48")]
			[Address(RVA = "0x6F4A70", Offset = "0x6F3E70", VA = "0x106F4A70", Slot = "13")]
			void ICollection.CopyTo(Array array, int index)
			{
			}

			/// <summary>Gets an object that can be used to synchronize access to the <see cref="T:System.Collections.ICollection" />.</summary>
			/// <returns>An object that can be used to synchronize access to the <see cref="T:System.Collections.ICollection" />.  In the default implementation of <see cref="T:System.Collections.Generic.Dictionary`2.KeyCollection" />, this property always returns the current instance.</returns>
			// Token: 0x1700067D RID: 1661
			// (get) Token: 0x06002A49 RID: 10825 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x1700067D")]
			object ICollection.SyncRoot
			{
				[Token(Token = "0x6002A49")]
				[Address(RVA = "0x6F6DA0", Offset = "0x6F61A0", VA = "0x106F6DA0", Slot = "15")]
				get
				{
					return null;
				}
			}

			// Token: 0x04001816 RID: 6166
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4001816")]
			private Dictionary<TKey, TValue> dictionary;

			/// <summary>Enumerates the elements of a <see cref="T:System.Collections.Generic.Dictionary`2.KeyCollection" />.</summary>
			/// <typeparam name="TKey" />
			/// <typeparam name="TValue" />
			// Token: 0x02000595 RID: 1429
			[Token(Token = "0x2000595")]
			[Serializable]
			public struct Enumerator : IEnumerator<!0>, IDisposable, IEnumerator
			{
				// Token: 0x06002A4A RID: 10826 RVA: 0x00002050 File Offset: 0x00000250
				[Token(Token = "0x6002A4A")]
				[Address(RVA = "0x6F13D0", Offset = "0x6F07D0", VA = "0x106F13D0")]
				internal Enumerator(Dictionary<TKey, TValue> dictionary)
				{
				}

				/// <summary>Releases all resources used by the <see cref="T:System.Collections.Generic.Dictionary`2.KeyCollection.Enumerator" />.</summary>
				// Token: 0x06002A4B RID: 10827 RVA: 0x00002050 File Offset: 0x00000250
				[Token(Token = "0x6002A4B")]
				[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
				public void Dispose()
				{
				}

				/// <summary>Advances the enumerator to the next element of the <see cref="T:System.Collections.Generic.Dictionary`2.KeyCollection" />.</summary>
				/// <returns>
				///   <see langword="true" /> if the enumerator was successfully advanced to the next element; <see langword="false" /> if the enumerator has passed the end of the collection.</returns>
				/// <exception cref="T:System.InvalidOperationException">The collection was modified after the enumerator was created.</exception>
				// Token: 0x06002A4C RID: 10828 RVA: 0x00016878 File Offset: 0x00014A78
				[Token(Token = "0x6002A4C")]
				[Address(RVA = "0x6EA1E0", Offset = "0x6E95E0", VA = "0x106EA1E0", Slot = "6")]
				public bool MoveNext()
				{
					return default(bool);
				}

				/// <summary>Gets the element at the current position of the enumerator.</summary>
				/// <returns>The element in the <see cref="T:System.Collections.Generic.Dictionary`2.KeyCollection" /> at the current position of the enumerator.</returns>
				// Token: 0x1700067E RID: 1662
				// (get) Token: 0x06002A4D RID: 10829 RVA: 0x00002082 File Offset: 0x00000282
				[Token(Token = "0x1700067E")]
				public TKey Current
				{
					[Token(Token = "0x6002A4D")]
					[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "4")]
					get
					{
						return null;
					}
				}

				/// <summary>Gets the element at the current position of the enumerator.</summary>
				/// <returns>The element in the collection at the current position of the enumerator.</returns>
				/// <exception cref="T:System.InvalidOperationException">The enumerator is positioned before the first element of the collection or after the last element.</exception>
				// Token: 0x1700067F RID: 1663
				// (get) Token: 0x06002A4E RID: 10830 RVA: 0x00002082 File Offset: 0x00000282
				[Token(Token = "0x1700067F")]
				object IEnumerator.Current
				{
					[Token(Token = "0x6002A4E")]
					[Address(RVA = "0x6F0C30", Offset = "0x6F0030", VA = "0x106F0C30", Slot = "7")]
					get
					{
						return null;
					}
				}

				/// <summary>Sets the enumerator to its initial position, which is before the first element in the collection.</summary>
				/// <exception cref="T:System.InvalidOperationException">The collection was modified after the enumerator was created.</exception>
				// Token: 0x06002A4F RID: 10831 RVA: 0x00002050 File Offset: 0x00000250
				[Token(Token = "0x6002A4F")]
				[Address(RVA = "0x6EE030", Offset = "0x6ED430", VA = "0x106EE030", Slot = "8")]
				void IEnumerator.Reset()
				{
				}

				// Token: 0x04001817 RID: 6167
				[FieldOffset(Offset = "0x0")]
				[Token(Token = "0x4001817")]
				private Dictionary<TKey, TValue> dictionary;

				// Token: 0x04001818 RID: 6168
				[FieldOffset(Offset = "0x0")]
				[Token(Token = "0x4001818")]
				private int index;

				// Token: 0x04001819 RID: 6169
				[FieldOffset(Offset = "0x0")]
				[Token(Token = "0x4001819")]
				private int version;

				// Token: 0x0400181A RID: 6170
				[FieldOffset(Offset = "0x0")]
				[Token(Token = "0x400181A")]
				private TKey currentKey;
			}
		}

		/// <summary>Represents the collection of values in a <see cref="T:System.Collections.Generic.Dictionary`2" />. This class cannot be inherited.</summary>
		/// <typeparam name="TKey" />
		/// <typeparam name="TValue" />
		// Token: 0x02000596 RID: 1430
		[Token(Token = "0x2000596")]
		[Attribute(Name = "DebuggerDisplayAttribute", RVA = "0x34A20", Offset = "0x33E20")]
		[DebuggerTypeProxy(typeof(DictionaryValueCollectionDebugView<, >))]
		[Serializable]
		public sealed class ValueCollection : ICollection<TValue>, IEnumerable<TValue>, IEnumerable, ICollection, IReadOnlyCollection<TValue>
		{
			/// <summary>Initializes a new instance of the <see cref="T:System.Collections.Generic.Dictionary`2.ValueCollection" /> class that reflects the values in the specified <see cref="T:System.Collections.Generic.Dictionary`2" />.</summary>
			/// <param name="dictionary">The <see cref="T:System.Collections.Generic.Dictionary`2" /> whose values are reflected in the new <see cref="T:System.Collections.Generic.Dictionary`2.ValueCollection" />.</param>
			/// <exception cref="T:System.ArgumentNullException">
			///   <paramref name="dictionary" /> is <see langword="null" />.</exception>
			// Token: 0x06002A50 RID: 10832 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002A50")]
			[Address(RVA = "0x8DAB30", Offset = "0x8D9F30", VA = "0x108DAB30")]
			public ValueCollection(Dictionary<TKey, TValue> dictionary)
			{
			}

			/// <summary>Returns an enumerator that iterates through the <see cref="T:System.Collections.Generic.Dictionary`2.ValueCollection" />.</summary>
			/// <returns>A <see cref="T:System.Collections.Generic.Dictionary`2.ValueCollection.Enumerator" /> for the <see cref="T:System.Collections.Generic.Dictionary`2.ValueCollection" />.</returns>
			// Token: 0x06002A51 RID: 10833 RVA: 0x00016890 File Offset: 0x00014A90
			[Token(Token = "0x6002A51")]
			[Address(RVA = "0x8D31A0", Offset = "0x8D25A0", VA = "0x108D31A0")]
			public Dictionary<TKey, TValue>.ValueCollection.Enumerator GetEnumerator()
			{
				return default(Dictionary<TKey, TValue>.ValueCollection.Enumerator);
			}

			/// <summary>Copies the <see cref="T:System.Collections.Generic.Dictionary`2.ValueCollection" /> elements to an existing one-dimensional <see cref="T:System.Array" />, starting at the specified array index.</summary>
			/// <param name="array">The one-dimensional <see cref="T:System.Array" /> that is the destination of the elements copied from <see cref="T:System.Collections.Generic.Dictionary`2.ValueCollection" />. The <see cref="T:System.Array" /> must have zero-based indexing.</param>
			/// <param name="index">The zero-based index in <paramref name="array" /> at which copying begins.</param>
			/// <exception cref="T:System.ArgumentNullException">
			///   <paramref name="array" /> is <see langword="null" />.</exception>
			/// <exception cref="T:System.ArgumentOutOfRangeException">
			///   <paramref name="index" /> is less than zero.</exception>
			/// <exception cref="T:System.ArgumentException">The number of elements in the source <see cref="T:System.Collections.Generic.Dictionary`2.ValueCollection" /> is greater than the available space from <paramref name="index" /> to the end of the destination <paramref name="array" />.</exception>
			// Token: 0x06002A52 RID: 10834 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002A52")]
			[Address(RVA = "0x8D9050", Offset = "0x8D8450", VA = "0x108D9050", Slot = "9")]
			public void CopyTo(TValue[] array, int index)
			{
			}

			/// <summary>Gets the number of elements contained in the <see cref="T:System.Collections.Generic.Dictionary`2.ValueCollection" />.</summary>
			/// <returns>The number of elements contained in the <see cref="T:System.Collections.Generic.Dictionary`2.ValueCollection" />.</returns>
			// Token: 0x17000680 RID: 1664
			// (get) Token: 0x06002A53 RID: 10835 RVA: 0x000168A8 File Offset: 0x00014AA8
			[Token(Token = "0x17000680")]
			public int Count
			{
				[Token(Token = "0x6002A53")]
				[Address(RVA = "0x6F7780", Offset = "0x6F6B80", VA = "0x106F7780", Slot = "16")]
				get
				{
					return 0;
				}
			}

			// Token: 0x17000681 RID: 1665
			// (get) Token: 0x06002A54 RID: 10836 RVA: 0x000168C0 File Offset: 0x00014AC0
			[Token(Token = "0x17000681")]
			bool ICollection<!1>.IsReadOnly
			{
				[Token(Token = "0x6002A54")]
				[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "5")]
				get
				{
					return default(bool);
				}
			}

			// Token: 0x06002A55 RID: 10837 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002A55")]
			[Address(RVA = "0x8D9290", Offset = "0x8D8690", VA = "0x108D9290", Slot = "6")]
			void ICollection<!1>.Add(TValue item)
			{
			}

			// Token: 0x06002A56 RID: 10838 RVA: 0x000168D8 File Offset: 0x00014AD8
			[Token(Token = "0x6002A56")]
			[Address(RVA = "0x8D9510", Offset = "0x8D8910", VA = "0x108D9510", Slot = "10")]
			bool ICollection<!1>.Remove(TValue item)
			{
				return default(bool);
			}

			// Token: 0x06002A57 RID: 10839 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002A57")]
			[Address(RVA = "0x8D94C0", Offset = "0x8D88C0", VA = "0x108D94C0", Slot = "7")]
			void ICollection<!1>.Clear()
			{
			}

			// Token: 0x06002A58 RID: 10840 RVA: 0x000168F0 File Offset: 0x00014AF0
			[Token(Token = "0x6002A58")]
			[Address(RVA = "0x6F3620", Offset = "0x6F2A20", VA = "0x106F3620", Slot = "8")]
			bool ICollection<!1>.Contains(TValue item)
			{
				return default(bool);
			}

			// Token: 0x06002A59 RID: 10841 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x6002A59")]
			[Address(RVA = "0x6F3AE0", Offset = "0x6F2EE0", VA = "0x106F3AE0", Slot = "11")]
			IEnumerator<TValue> IEnumerable<!1>.GetEnumerator()
			{
				return null;
			}

			/// <summary>Returns an enumerator that iterates through a collection.</summary>
			/// <returns>An <see cref="T:System.Collections.IEnumerator" /> that can be used to iterate through the collection.</returns>
			// Token: 0x06002A5A RID: 10842 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x6002A5A")]
			[Address(RVA = "0x6F3AE0", Offset = "0x6F2EE0", VA = "0x106F3AE0", Slot = "12")]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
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
			// Token: 0x06002A5B RID: 10843 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002A5B")]
			[Address(RVA = "0x8D9D80", Offset = "0x8D9180", VA = "0x108D9D80", Slot = "13")]
			void ICollection.CopyTo(Array array, int index)
			{
			}

			/// <summary>Gets an object that can be used to synchronize access to the <see cref="T:System.Collections.ICollection" />.</summary>
			/// <returns>An object that can be used to synchronize access to the <see cref="T:System.Collections.ICollection" />.  In the default implementation of <see cref="T:System.Collections.Generic.Dictionary`2.ValueCollection" />, this property always returns the current instance.</returns>
			// Token: 0x17000682 RID: 1666
			// (get) Token: 0x06002A5C RID: 10844 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x17000682")]
			object ICollection.SyncRoot
			{
				[Token(Token = "0x6002A5C")]
				[Address(RVA = "0x8DA8E0", Offset = "0x8D9CE0", VA = "0x108DA8E0", Slot = "15")]
				get
				{
					return null;
				}
			}

			// Token: 0x0400181B RID: 6171
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400181B")]
			private Dictionary<TKey, TValue> dictionary;

			/// <summary>Enumerates the elements of a <see cref="T:System.Collections.Generic.Dictionary`2.ValueCollection" />.</summary>
			/// <typeparam name="TKey" />
			/// <typeparam name="TValue" />
			// Token: 0x02000597 RID: 1431
			[Token(Token = "0x2000597")]
			[Serializable]
			public struct Enumerator : IEnumerator<TValue>, IDisposable, IEnumerator
			{
				// Token: 0x06002A5D RID: 10845 RVA: 0x00002050 File Offset: 0x00000250
				[Token(Token = "0x6002A5D")]
				[Address(RVA = "0x6F13D0", Offset = "0x6F07D0", VA = "0x106F13D0")]
				internal Enumerator(Dictionary<TKey, TValue> dictionary)
				{
				}

				/// <summary>Releases all resources used by the <see cref="T:System.Collections.Generic.Dictionary`2.ValueCollection.Enumerator" />.</summary>
				// Token: 0x06002A5E RID: 10846 RVA: 0x00002050 File Offset: 0x00000250
				[Token(Token = "0x6002A5E")]
				[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
				public void Dispose()
				{
				}

				/// <summary>Advances the enumerator to the next element of the <see cref="T:System.Collections.Generic.Dictionary`2.ValueCollection" />.</summary>
				/// <returns>
				///   <see langword="true" /> if the enumerator was successfully advanced to the next element; <see langword="false" /> if the enumerator has passed the end of the collection.</returns>
				/// <exception cref="T:System.InvalidOperationException">The collection was modified after the enumerator was created.</exception>
				// Token: 0x06002A5F RID: 10847 RVA: 0x00016908 File Offset: 0x00014B08
				[Token(Token = "0x6002A5F")]
				[Address(RVA = "0x8CEC90", Offset = "0x8CE090", VA = "0x108CEC90", Slot = "6")]
				public bool MoveNext()
				{
					return default(bool);
				}

				/// <summary>Gets the element at the current position of the enumerator.</summary>
				/// <returns>The element in the <see cref="T:System.Collections.Generic.Dictionary`2.ValueCollection" /> at the current position of the enumerator.</returns>
				// Token: 0x17000683 RID: 1667
				// (get) Token: 0x06002A60 RID: 10848 RVA: 0x00002082 File Offset: 0x00000282
				[Token(Token = "0x17000683")]
				public TValue Current
				{
					[Token(Token = "0x6002A60")]
					[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "4")]
					get
					{
						return null;
					}
				}

				/// <summary>Gets the element at the current position of the enumerator.</summary>
				/// <returns>The element in the collection at the current position of the enumerator.</returns>
				/// <exception cref="T:System.InvalidOperationException">The enumerator is positioned before the first element of the collection or after the last element.</exception>
				// Token: 0x17000684 RID: 1668
				// (get) Token: 0x06002A61 RID: 10849 RVA: 0x00002082 File Offset: 0x00000282
				[Token(Token = "0x17000684")]
				object IEnumerator.Current
				{
					[Token(Token = "0x6002A61")]
					[Address(RVA = "0x8D02D0", Offset = "0x8CF6D0", VA = "0x108D02D0", Slot = "7")]
					get
					{
						return null;
					}
				}

				/// <summary>Sets the enumerator to its initial position, which is before the first element in the collection.</summary>
				/// <exception cref="T:System.InvalidOperationException">The collection was modified after the enumerator was created.</exception>
				// Token: 0x06002A62 RID: 10850 RVA: 0x00002050 File Offset: 0x00000250
				[Token(Token = "0x6002A62")]
				[Address(RVA = "0x8CF450", Offset = "0x8CE850", VA = "0x108CF450", Slot = "8")]
				void IEnumerator.Reset()
				{
				}

				// Token: 0x0400181C RID: 6172
				[FieldOffset(Offset = "0x0")]
				[Token(Token = "0x400181C")]
				private Dictionary<TKey, TValue> dictionary;

				// Token: 0x0400181D RID: 6173
				[FieldOffset(Offset = "0x0")]
				[Token(Token = "0x400181D")]
				private int index;

				// Token: 0x0400181E RID: 6174
				[FieldOffset(Offset = "0x0")]
				[Token(Token = "0x400181E")]
				private int version;

				// Token: 0x0400181F RID: 6175
				[FieldOffset(Offset = "0x0")]
				[Token(Token = "0x400181F")]
				private TValue currentValue;
			}
		}
	}
}
