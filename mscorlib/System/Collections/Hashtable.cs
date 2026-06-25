using System;
using System.Diagnostics;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Collections
{
	/// <summary>Represents a collection of key/value pairs that are organized based on the hash code of the key.</summary>
	// Token: 0x02000554 RID: 1364
	[Token(Token = "0x2000554")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2ECF0", Offset = "0x2E0F0")]
	[Attribute(Name = "DebuggerDisplayAttribute", RVA = "0x2ECF0", Offset = "0x2E0F0")]
	[DebuggerTypeProxy(typeof(Hashtable.HashtableDebugView))]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x2ECF0", Offset = "0x2E0F0")]
	[Serializable]
	public class Hashtable : IDictionary, ICollection, IEnumerable, ISerializable, IDeserializationCallback, ICloneable
	{
		// Token: 0x06002805 RID: 10245 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002805")]
		[Address(RVA = "0x69D3D0", Offset = "0x69C7D0", VA = "0x1069D3D0")]
		internal Hashtable(bool trash)
		{
		}

		/// <summary>Initializes a new, empty instance of the <see cref="T:System.Collections.Hashtable" /> class using the default initial capacity, load factor, hash code provider, and comparer.</summary>
		// Token: 0x06002806 RID: 10246 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002806")]
		[Address(RVA = "0x733C90", Offset = "0x733090", VA = "0x10733C90")]
		public Hashtable()
		{
		}

		/// <summary>Initializes a new, empty instance of the <see cref="T:System.Collections.Hashtable" /> class using the specified initial capacity, and the default load factor, hash code provider, and comparer.</summary>
		/// <param name="capacity">The approximate number of elements that the <see cref="T:System.Collections.Hashtable" /> object can initially contain.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="capacity" /> is less than zero.</exception>
		// Token: 0x06002807 RID: 10247 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002807")]
		[Address(RVA = "0x733DC0", Offset = "0x7331C0", VA = "0x10733DC0")]
		public Hashtable(int capacity)
		{
		}

		/// <summary>Initializes a new, empty instance of the <see cref="T:System.Collections.Hashtable" /> class using the specified initial capacity and load factor, and the default hash code provider and comparer.</summary>
		/// <param name="capacity">The approximate number of elements that the <see cref="T:System.Collections.Hashtable" /> object can initially contain.</param>
		/// <param name="loadFactor">A number in the range from 0.1 through 1.0 that is multiplied by the default value which provides the best performance. The result is the maximum ratio of elements to buckets.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="capacity" /> is less than zero.  
		/// -or-  
		/// <paramref name="loadFactor" /> is less than 0.1.  
		/// -or-  
		/// <paramref name="loadFactor" /> is greater than 1.0.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="capacity" /> is causing an overflow.</exception>
		// Token: 0x06002808 RID: 10248 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002808")]
		[Address(RVA = "0x733DE0", Offset = "0x7331E0", VA = "0x10733DE0")]
		public Hashtable(int capacity, float loadFactor)
		{
		}

		/// <summary>Initializes a new, empty instance of the <see cref="T:System.Collections.Hashtable" /> class using the specified initial capacity, load factor, hash code provider, and comparer.</summary>
		/// <param name="capacity">The approximate number of elements that the <see cref="T:System.Collections.Hashtable" /> object can initially contain.</param>
		/// <param name="loadFactor">A number in the range from 0.1 through 1.0 that is multiplied by the default value which provides the best performance. The result is the maximum ratio of elements to buckets.</param>
		/// <param name="hcp">The <see cref="T:System.Collections.IHashCodeProvider" /> object that supplies the hash codes for all keys in the <see cref="T:System.Collections.Hashtable" />.  
		///  -or-  
		///  <see langword="null" /> to use the default hash code provider, which is each key's implementation of <see cref="M:System.Object.GetHashCode" />.</param>
		/// <param name="comparer">The <see cref="T:System.Collections.IComparer" /> object to use to determine whether two keys are equal.  
		///  -or-  
		///  <see langword="null" /> to use the default comparer, which is each key's implementation of <see cref="M:System.Object.Equals(System.Object)" />.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="capacity" /> is less than zero.  
		/// -or-  
		/// <paramref name="loadFactor" /> is less than 0.1.  
		/// -or-  
		/// <paramref name="loadFactor" /> is greater than 1.0.</exception>
		// Token: 0x06002809 RID: 10249 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002809")]
		[Address(RVA = "0x734020", Offset = "0x733420", VA = "0x10734020")]
		[Obsolete]
		public Hashtable(int capacity, float loadFactor, IHashCodeProvider hcp, IComparer comparer)
		{
		}

		/// <summary>Initializes a new, empty instance of the <see cref="T:System.Collections.Hashtable" /> class using the specified initial capacity, load factor, and <see cref="T:System.Collections.IEqualityComparer" /> object.</summary>
		/// <param name="capacity">The approximate number of elements that the <see cref="T:System.Collections.Hashtable" /> object can initially contain.</param>
		/// <param name="loadFactor">A number in the range from 0.1 through 1.0 that is multiplied by the default value which provides the best performance. The result is the maximum ratio of elements to buckets.</param>
		/// <param name="equalityComparer">The <see cref="T:System.Collections.IEqualityComparer" /> object that defines the hash code provider and the comparer to use with the <see cref="T:System.Collections.Hashtable" />.  
		///  -or-  
		///  <see langword="null" /> to use the default hash code provider and the default comparer. The default hash code provider is each key's implementation of <see cref="M:System.Object.GetHashCode" /> and the default comparer is each key's implementation of <see cref="M:System.Object.Equals(System.Object)" />.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="capacity" /> is less than zero.  
		/// -or-  
		/// <paramref name="loadFactor" /> is less than 0.1.  
		/// -or-  
		/// <paramref name="loadFactor" /> is greater than 1.0.</exception>
		// Token: 0x0600280A RID: 10250 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600280A")]
		[Address(RVA = "0x733D30", Offset = "0x733130", VA = "0x10733D30")]
		public Hashtable(int capacity, float loadFactor, IEqualityComparer equalityComparer)
		{
		}

		/// <summary>Initializes a new, empty instance of the <see cref="T:System.Collections.Hashtable" /> class using the default initial capacity and load factor, and the specified hash code provider and comparer.</summary>
		/// <param name="hcp">The <see cref="T:System.Collections.IHashCodeProvider" /> object that supplies the hash codes for all keys in the <see cref="T:System.Collections.Hashtable" /> object.  
		///  -or-  
		///  <see langword="null" /> to use the default hash code provider, which is each key's implementation of <see cref="M:System.Object.GetHashCode" />.</param>
		/// <param name="comparer">The <see cref="T:System.Collections.IComparer" /> object to use to determine whether two keys are equal.  
		///  -or-  
		///  <see langword="null" /> to use the default comparer, which is each key's implementation of <see cref="M:System.Object.Equals(System.Object)" />.</param>
		// Token: 0x0600280B RID: 10251 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600280B")]
		[Address(RVA = "0x7340A0", Offset = "0x7334A0", VA = "0x107340A0")]
		[Obsolete]
		public Hashtable(IHashCodeProvider hcp, IComparer comparer)
		{
		}

		/// <summary>Initializes a new, empty instance of the <see cref="T:System.Collections.Hashtable" /> class using the default initial capacity and load factor, and the specified <see cref="T:System.Collections.IEqualityComparer" /> object.</summary>
		/// <param name="equalityComparer">The <see cref="T:System.Collections.IEqualityComparer" /> object that defines the hash code provider and the comparer to use with the <see cref="T:System.Collections.Hashtable" /> object.  
		///  -or-  
		///  <see langword="null" /> to use the default hash code provider and the default comparer. The default hash code provider is each key's implementation of <see cref="M:System.Object.GetHashCode" /> and the default comparer is each key's implementation of <see cref="M:System.Object.Equals(System.Object)" />.</param>
		// Token: 0x0600280C RID: 10252 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600280C")]
		[Address(RVA = "0x733D60", Offset = "0x733160", VA = "0x10733D60")]
		public Hashtable(IEqualityComparer equalityComparer)
		{
		}

		/// <summary>Initializes a new, empty instance of the <see cref="T:System.Collections.Hashtable" /> class using the specified initial capacity and <see cref="T:System.Collections.IEqualityComparer" />, and the default load factor.</summary>
		/// <param name="capacity">The approximate number of elements that the <see cref="T:System.Collections.Hashtable" /> object can initially contain.</param>
		/// <param name="equalityComparer">The <see cref="T:System.Collections.IEqualityComparer" /> object that defines the hash code provider and the comparer to use with the <see cref="T:System.Collections.Hashtable" />.  
		///  -or-  
		///  <see langword="null" /> to use the default hash code provider and the default comparer. The default hash code provider is each key's implementation of <see cref="M:System.Object.GetHashCode" /> and the default comparer is each key's implementation of <see cref="M:System.Object.Equals(System.Object)" />.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="capacity" /> is less than zero.</exception>
		// Token: 0x0600280D RID: 10253 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600280D")]
		[Address(RVA = "0x733D90", Offset = "0x733190", VA = "0x10733D90")]
		public Hashtable(int capacity, IEqualityComparer equalityComparer)
		{
		}

		/// <summary>Initializes a new, empty instance of the <see cref="T:System.Collections.Hashtable" /> class that is serializable using the specified <see cref="T:System.Runtime.Serialization.SerializationInfo" /> and <see cref="T:System.Runtime.Serialization.StreamingContext" /> objects.</summary>
		/// <param name="info">A <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object containing the information required to serialize the <see cref="T:System.Collections.Hashtable" /> object.</param>
		/// <param name="context">A <see cref="T:System.Runtime.Serialization.StreamingContext" /> object containing the source and destination of the serialized stream associated with the <see cref="T:System.Collections.Hashtable" />.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="info" /> is <see langword="null" />.</exception>
		// Token: 0x0600280E RID: 10254 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600280E")]
		[Address(RVA = "0x733CB0", Offset = "0x7330B0", VA = "0x10733CB0")]
		protected Hashtable(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x0600280F RID: 10255 RVA: 0x00015AF8 File Offset: 0x00013CF8
		[Token(Token = "0x600280F")]
		[Address(RVA = "0x732B90", Offset = "0x731F90", VA = "0x10732B90")]
		private uint InitHash(object key, int hashsize, out uint seed, out uint incr)
		{
			return 0U;
		}

		/// <summary>Adds an element with the specified key and value into the <see cref="T:System.Collections.Hashtable" />.</summary>
		/// <param name="key">The key of the element to add.</param>
		/// <param name="value">The value of the element to add. The value can be <see langword="null" />.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">An element with the same key already exists in the <see cref="T:System.Collections.Hashtable" />.</exception>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Collections.Hashtable" /> is read-only.  
		///  -or-  
		///  The <see cref="T:System.Collections.Hashtable" /> has a fixed size.</exception>
		// Token: 0x06002810 RID: 10256 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002810")]
		[Address(RVA = "0x731F60", Offset = "0x731360", VA = "0x10731F60", Slot = "21")]
		public virtual void Add(object key, object value)
		{
		}

		/// <summary>Removes all elements from the <see cref="T:System.Collections.Hashtable" />.</summary>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Collections.Hashtable" /> is read-only.</exception>
		// Token: 0x06002811 RID: 10257 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002811")]
		[Address(RVA = "0x731F80", Offset = "0x731380", VA = "0x10731F80", Slot = "22")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		public virtual void Clear()
		{
		}

		/// <summary>Creates a shallow copy of the <see cref="T:System.Collections.Hashtable" />.</summary>
		/// <returns>A shallow copy of the <see cref="T:System.Collections.Hashtable" />.</returns>
		// Token: 0x06002812 RID: 10258 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002812")]
		[Address(RVA = "0x732060", Offset = "0x731460", VA = "0x10732060", Slot = "23")]
		public virtual object Clone()
		{
			return null;
		}

		/// <summary>Determines whether the <see cref="T:System.Collections.Hashtable" /> contains a specific key.</summary>
		/// <param name="key">The key to locate in the <see cref="T:System.Collections.Hashtable" />.</param>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Collections.Hashtable" /> contains an element with the specified key; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is <see langword="null" />.</exception>
		// Token: 0x06002813 RID: 10259 RVA: 0x00015B10 File Offset: 0x00013D10
		[Token(Token = "0x6002813")]
		[Address(RVA = "0x7322B0", Offset = "0x7316B0", VA = "0x107322B0", Slot = "24")]
		public virtual bool Contains(object key)
		{
			return default(bool);
		}

		/// <summary>Determines whether the <see cref="T:System.Collections.Hashtable" /> contains a specific key.</summary>
		/// <param name="key">The key to locate in the <see cref="T:System.Collections.Hashtable" />.</param>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Collections.Hashtable" /> contains an element with the specified key; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is <see langword="null" />.</exception>
		// Token: 0x06002814 RID: 10260 RVA: 0x00015B28 File Offset: 0x00013D28
		[Token(Token = "0x6002814")]
		[Address(RVA = "0x732150", Offset = "0x731550", VA = "0x10732150", Slot = "25")]
		public virtual bool ContainsKey(object key)
		{
			return default(bool);
		}

		// Token: 0x06002815 RID: 10261 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002815")]
		[Address(RVA = "0x7323B0", Offset = "0x7317B0", VA = "0x107323B0")]
		private void CopyKeys(Array array, int arrayIndex)
		{
		}

		// Token: 0x06002816 RID: 10262 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002816")]
		[Address(RVA = "0x7322D0", Offset = "0x7316D0", VA = "0x107322D0")]
		private void CopyEntries(Array array, int arrayIndex)
		{
		}

		/// <summary>Copies the <see cref="T:System.Collections.Hashtable" /> elements to a one-dimensional <see cref="T:System.Array" /> instance at the specified index.</summary>
		/// <param name="array">The one-dimensional <see cref="T:System.Array" /> that is the destination of the <see cref="T:System.Collections.DictionaryEntry" /> objects copied from <see cref="T:System.Collections.Hashtable" />. The <see cref="T:System.Array" /> must have zero-based indexing.</param>
		/// <param name="arrayIndex">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="arrayIndex" /> is less than zero.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="array" /> is multidimensional.  
		/// -or-  
		/// The number of elements in the source <see cref="T:System.Collections.Hashtable" /> is greater than the available space from <paramref name="arrayIndex" /> to the end of the destination <paramref name="array" />.</exception>
		/// <exception cref="T:System.InvalidCastException">The type of the source <see cref="T:System.Collections.Hashtable" /> cannot be cast automatically to the type of the destination <paramref name="array" />.</exception>
		// Token: 0x06002817 RID: 10263 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002817")]
		[Address(RVA = "0x732430", Offset = "0x731830", VA = "0x10732430", Slot = "26")]
		public virtual void CopyTo(Array array, int arrayIndex)
		{
		}

		// Token: 0x06002818 RID: 10264 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002818")]
		[Address(RVA = "0x732650", Offset = "0x731A50", VA = "0x10732650")]
		private void CopyValues(Array array, int arrayIndex)
		{
		}

		/// <summary>Gets or sets the value associated with the specified key.</summary>
		/// <param name="key">The key whose value to get or set.</param>
		/// <returns>The value associated with the specified key. If the specified key is not found, attempting to get it returns <see langword="null" />, and attempting to set it creates a new element using the specified key.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.NotSupportedException">The property is set and the <see cref="T:System.Collections.Hashtable" /> is read-only.  
		///  -or-  
		///  The property is set, <paramref name="key" /> does not exist in the collection, and the <see cref="T:System.Collections.Hashtable" /> has a fixed size.</exception>
		// Token: 0x170005E7 RID: 1511
		// (get) Token: 0x06002819 RID: 10265 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x0600281A RID: 10266 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170005E7")]
		public virtual object Item
		{
			[Token(Token = "0x6002819")]
			[Address(RVA = "0x734210", Offset = "0x733610", VA = "0x10734210", Slot = "27")]
			get
			{
				return null;
			}
			[Token(Token = "0x600281A")]
			[Address(RVA = "0x734740", Offset = "0x733B40", VA = "0x10734740", Slot = "28")]
			set
			{
			}
		}

		// Token: 0x0600281B RID: 10267 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600281B")]
		[Address(RVA = "0x734120", Offset = "0x733520", VA = "0x10734120")]
		private void expand()
		{
		}

		// Token: 0x0600281C RID: 10268 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600281C")]
		[Address(RVA = "0x7345C0", Offset = "0x7339C0", VA = "0x107345C0")]
		private void rehash()
		{
		}

		// Token: 0x0600281D RID: 10269 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600281D")]
		[Address(RVA = "0x733C70", Offset = "0x733070", VA = "0x10733C70")]
		private void UpdateVersion()
		{
		}

		// Token: 0x0600281E RID: 10270 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600281E")]
		[Address(RVA = "0x7345F0", Offset = "0x7339F0", VA = "0x107345F0")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B740", Offset = "0x1AB40")]
		private void rehash(int newsize, bool forceNewHashCode)
		{
		}

		/// <summary>Returns an enumerator that iterates through a collection.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> that can be used to iterate through the collection.</returns>
		// Token: 0x0600281F RID: 10271 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600281F")]
		[Address(RVA = "0x733BF0", Offset = "0x732FF0", VA = "0x10733BF0", Slot = "17")]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		/// <summary>Returns an <see cref="T:System.Collections.IDictionaryEnumerator" /> that iterates through the <see cref="T:System.Collections.Hashtable" />.</summary>
		/// <returns>An <see cref="T:System.Collections.IDictionaryEnumerator" /> for the <see cref="T:System.Collections.Hashtable" />.</returns>
		// Token: 0x06002820 RID: 10272 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002820")]
		[Address(RVA = "0x7326D0", Offset = "0x731AD0", VA = "0x107326D0", Slot = "29")]
		public virtual IDictionaryEnumerator GetEnumerator()
		{
			return null;
		}

		/// <summary>Returns the hash code for the specified key.</summary>
		/// <param name="key">The <see cref="T:System.Object" /> for which a hash code is to be returned.</param>
		/// <returns>The hash code for <paramref name="key" />.</returns>
		/// <exception cref="T:System.NullReferenceException">
		///   <paramref name="key" /> is <see langword="null" />.</exception>
		// Token: 0x06002821 RID: 10273 RVA: 0x00015B40 File Offset: 0x00013D40
		[Token(Token = "0x6002821")]
		[Address(RVA = "0x732750", Offset = "0x731B50", VA = "0x10732750", Slot = "30")]
		protected virtual int GetHash(object key)
		{
			return 0;
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Collections.Hashtable" /> is read-only.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Collections.Hashtable" /> is read-only; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x170005E8 RID: 1512
		// (get) Token: 0x06002822 RID: 10274 RVA: 0x00015B58 File Offset: 0x00013D58
		[Token(Token = "0x170005E8")]
		public virtual bool IsReadOnly
		{
			[Token(Token = "0x6002822")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "31")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Compares a specific <see cref="T:System.Object" /> with a specific key in the <see cref="T:System.Collections.Hashtable" />.</summary>
		/// <param name="item">The <see cref="T:System.Object" /> to compare with <paramref name="key" />.</param>
		/// <param name="key">The key in the <see cref="T:System.Collections.Hashtable" /> to compare with <paramref name="item" />.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="item" /> and <paramref name="key" /> are equal; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="item" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="key" /> is <see langword="null" />.</exception>
		// Token: 0x06002823 RID: 10275 RVA: 0x00015B70 File Offset: 0x00013D70
		[Token(Token = "0x6002823")]
		[Address(RVA = "0x7330F0", Offset = "0x7324F0", VA = "0x107330F0", Slot = "32")]
		protected virtual bool KeyEquals(object item, object key)
		{
			return default(bool);
		}

		/// <summary>Gets an <see cref="T:System.Collections.ICollection" /> containing the keys in the <see cref="T:System.Collections.Hashtable" />.</summary>
		/// <returns>An <see cref="T:System.Collections.ICollection" /> containing the keys in the <see cref="T:System.Collections.Hashtable" />.</returns>
		// Token: 0x170005E9 RID: 1513
		// (get) Token: 0x06002824 RID: 10276 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170005E9")]
		public virtual ICollection Keys
		{
			[Token(Token = "0x6002824")]
			[Address(RVA = "0x7343E0", Offset = "0x7337E0", VA = "0x107343E0", Slot = "33")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets an <see cref="T:System.Collections.ICollection" /> containing the values in the <see cref="T:System.Collections.Hashtable" />.</summary>
		/// <returns>An <see cref="T:System.Collections.ICollection" /> containing the values in the <see cref="T:System.Collections.Hashtable" />.</returns>
		// Token: 0x170005EA RID: 1514
		// (get) Token: 0x06002825 RID: 10277 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170005EA")]
		public virtual ICollection Values
		{
			[Token(Token = "0x6002825")]
			[Address(RVA = "0x7344A0", Offset = "0x7338A0", VA = "0x107344A0", Slot = "34")]
			get
			{
				return null;
			}
		}

		// Token: 0x06002826 RID: 10278 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002826")]
		[Address(RVA = "0x732BE0", Offset = "0x731FE0", VA = "0x10732BE0")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B740", Offset = "0x1AB40")]
		private void Insert(object key, object nvalue, bool add)
		{
		}

		// Token: 0x06002827 RID: 10279 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002827")]
		[Address(RVA = "0x734500", Offset = "0x733900", VA = "0x10734500")]
		private void putEntry(Hashtable.bucket[] newBuckets, object key, object nvalue, int hashcode)
		{
		}

		/// <summary>Removes the element with the specified key from the <see cref="T:System.Collections.Hashtable" />.</summary>
		/// <param name="key">The key of the element to remove.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Collections.Hashtable" /> is read-only.  
		///  -or-  
		///  The <see cref="T:System.Collections.Hashtable" /> has a fixed size.</exception>
		// Token: 0x06002828 RID: 10280 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002828")]
		[Address(RVA = "0x733930", Offset = "0x732D30", VA = "0x10733930", Slot = "35")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B740", Offset = "0x1AB40")]
		public virtual void Remove(object key)
		{
		}

		/// <summary>Gets an object that can be used to synchronize access to the <see cref="T:System.Collections.Hashtable" />.</summary>
		/// <returns>An object that can be used to synchronize access to the <see cref="T:System.Collections.Hashtable" />.</returns>
		// Token: 0x170005EB RID: 1515
		// (get) Token: 0x06002829 RID: 10281 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170005EB")]
		public virtual object SyncRoot
		{
			[Token(Token = "0x6002829")]
			[Address(RVA = "0x734440", Offset = "0x733840", VA = "0x10734440", Slot = "36")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the number of key/value pairs contained in the <see cref="T:System.Collections.Hashtable" />.</summary>
		/// <returns>The number of key/value pairs contained in the <see cref="T:System.Collections.Hashtable" />.</returns>
		// Token: 0x170005EC RID: 1516
		// (get) Token: 0x0600282A RID: 10282 RVA: 0x00015B88 File Offset: 0x00013D88
		[Token(Token = "0x170005EC")]
		public virtual int Count
		{
			[Token(Token = "0x600282A")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "37")]
			get
			{
				return 0;
			}
		}

		/// <summary>Returns a synchronized (thread-safe) wrapper for the <see cref="T:System.Collections.Hashtable" />.</summary>
		/// <param name="table">The <see cref="T:System.Collections.Hashtable" /> to synchronize.</param>
		/// <returns>A synchronized (thread-safe) wrapper for the <see cref="T:System.Collections.Hashtable" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="table" /> is <see langword="null" />.</exception>
		// Token: 0x0600282B RID: 10283 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600282B")]
		[Address(RVA = "0x733B70", Offset = "0x732F70", VA = "0x10733B70")]
		public static Hashtable Synchronized(Hashtable table)
		{
			return null;
		}

		/// <summary>Implements the <see cref="T:System.Runtime.Serialization.ISerializable" /> interface and returns the data needed to serialize the <see cref="T:System.Collections.Hashtable" />.</summary>
		/// <param name="info">A <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object containing the information required to serialize the <see cref="T:System.Collections.Hashtable" />.</param>
		/// <param name="context">A <see cref="T:System.Runtime.Serialization.StreamingContext" /> object containing the source and destination of the serialized stream associated with the <see cref="T:System.Collections.Hashtable" />.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="info" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">The collection was modified.</exception>
		// Token: 0x0600282C RID: 10284 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600282C")]
		[Address(RVA = "0x7327C0", Offset = "0x731BC0", VA = "0x107327C0", Slot = "38")]
		public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Implements the <see cref="T:System.Runtime.Serialization.ISerializable" /> interface and raises the deserialization event when the deserialization is complete.</summary>
		/// <param name="sender">The source of the deserialization event.</param>
		/// <exception cref="T:System.Runtime.Serialization.SerializationException">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object associated with the current <see cref="T:System.Collections.Hashtable" /> is invalid.</exception>
		// Token: 0x0600282D RID: 10285 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600282D")]
		[Address(RVA = "0x7331E0", Offset = "0x7325E0", VA = "0x107331E0", Slot = "39")]
		public virtual void OnDeserialization(object sender)
		{
		}

		// Token: 0x0400175B RID: 5979
		[Token(Token = "0x400175B")]
		internal const int HashPrime = 101;

		// Token: 0x0400175C RID: 5980
		[Token(Token = "0x400175C")]
		private const int InitialSize = 3;

		// Token: 0x0400175D RID: 5981
		[Token(Token = "0x400175D")]
		private const string LoadFactorName = "LoadFactor";

		// Token: 0x0400175E RID: 5982
		[Token(Token = "0x400175E")]
		private const string VersionName = "Version";

		// Token: 0x0400175F RID: 5983
		[Token(Token = "0x400175F")]
		private const string ComparerName = "Comparer";

		// Token: 0x04001760 RID: 5984
		[Token(Token = "0x4001760")]
		private const string HashCodeProviderName = "HashCodeProvider";

		// Token: 0x04001761 RID: 5985
		[Token(Token = "0x4001761")]
		private const string HashSizeName = "HashSize";

		// Token: 0x04001762 RID: 5986
		[Token(Token = "0x4001762")]
		private const string KeysName = "Keys";

		// Token: 0x04001763 RID: 5987
		[Token(Token = "0x4001763")]
		private const string ValuesName = "Values";

		// Token: 0x04001764 RID: 5988
		[Token(Token = "0x4001764")]
		private const string KeyComparerName = "KeyComparer";

		// Token: 0x04001765 RID: 5989
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001765")]
		private Hashtable.bucket[] buckets;

		// Token: 0x04001766 RID: 5990
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4001766")]
		private int count;

		// Token: 0x04001767 RID: 5991
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001767")]
		private int occupancy;

		// Token: 0x04001768 RID: 5992
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4001768")]
		private int loadsize;

		// Token: 0x04001769 RID: 5993
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4001769")]
		private float loadFactor;

		// Token: 0x0400176A RID: 5994
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400176A")]
		private int version;

		// Token: 0x0400176B RID: 5995
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400176B")]
		private bool isWriterInProgress;

		// Token: 0x0400176C RID: 5996
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400176C")]
		private ICollection keys;

		// Token: 0x0400176D RID: 5997
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400176D")]
		private ICollection values;

		// Token: 0x0400176E RID: 5998
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x400176E")]
		private IEqualityComparer _keycomparer;

		// Token: 0x0400176F RID: 5999
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400176F")]
		private object _syncRoot;

		// Token: 0x02000555 RID: 1365
		[Token(Token = "0x2000555")]
		private struct bucket
		{
			// Token: 0x04001770 RID: 6000
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4001770")]
			public object key;

			// Token: 0x04001771 RID: 6001
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x4001771")]
			public object val;

			// Token: 0x04001772 RID: 6002
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4001772")]
			public int hash_coll;
		}

		// Token: 0x02000556 RID: 1366
		[Token(Token = "0x2000556")]
		[Serializable]
		private class KeyCollection : ICollection, IEnumerable
		{
			// Token: 0x0600282E RID: 10286 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600282E")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			internal KeyCollection(Hashtable hashtable)
			{
			}

			// Token: 0x0600282F RID: 10287 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600282F")]
			[Address(RVA = "0x734AF0", Offset = "0x733EF0", VA = "0x10734AF0", Slot = "8")]
			public virtual void CopyTo(Array array, int arrayIndex)
			{
			}

			// Token: 0x06002830 RID: 10288 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x6002830")]
			[Address(RVA = "0x734C40", Offset = "0x734040", VA = "0x10734C40", Slot = "9")]
			public virtual IEnumerator GetEnumerator()
			{
				return null;
			}

			// Token: 0x170005ED RID: 1517
			// (get) Token: 0x06002831 RID: 10289 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x170005ED")]
			public virtual object SyncRoot
			{
				[Token(Token = "0x6002831")]
				[Address(RVA = "0x212130", Offset = "0x211530", VA = "0x10212130", Slot = "10")]
				get
				{
					return null;
				}
			}

			// Token: 0x170005EE RID: 1518
			// (get) Token: 0x06002832 RID: 10290 RVA: 0x00015BA0 File Offset: 0x00013DA0
			[Token(Token = "0x170005EE")]
			public virtual int Count
			{
				[Token(Token = "0x6002832")]
				[Address(RVA = "0x3A7500", Offset = "0x3A6900", VA = "0x103A7500", Slot = "11")]
				get
				{
					return 0;
				}
			}

			// Token: 0x04001773 RID: 6003
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4001773")]
			private Hashtable _hashtable;
		}

		// Token: 0x02000557 RID: 1367
		[Token(Token = "0x2000557")]
		[Serializable]
		private class ValueCollection : ICollection, IEnumerable
		{
			// Token: 0x06002833 RID: 10291 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002833")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			internal ValueCollection(Hashtable hashtable)
			{
			}

			// Token: 0x06002834 RID: 10292 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002834")]
			[Address(RVA = "0x73B870", Offset = "0x73AC70", VA = "0x1073B870", Slot = "8")]
			public virtual void CopyTo(Array array, int arrayIndex)
			{
			}

			// Token: 0x06002835 RID: 10293 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x6002835")]
			[Address(RVA = "0x73B9C0", Offset = "0x73ADC0", VA = "0x1073B9C0", Slot = "9")]
			public virtual IEnumerator GetEnumerator()
			{
				return null;
			}

			// Token: 0x170005EF RID: 1519
			// (get) Token: 0x06002836 RID: 10294 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x170005EF")]
			public virtual object SyncRoot
			{
				[Token(Token = "0x6002836")]
				[Address(RVA = "0x212130", Offset = "0x211530", VA = "0x10212130", Slot = "10")]
				get
				{
					return null;
				}
			}

			// Token: 0x170005F0 RID: 1520
			// (get) Token: 0x06002837 RID: 10295 RVA: 0x00015BB8 File Offset: 0x00013DB8
			[Token(Token = "0x170005F0")]
			public virtual int Count
			{
				[Token(Token = "0x6002837")]
				[Address(RVA = "0x3A7500", Offset = "0x3A6900", VA = "0x103A7500", Slot = "11")]
				get
				{
					return 0;
				}
			}

			// Token: 0x04001774 RID: 6004
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4001774")]
			private Hashtable _hashtable;
		}

		// Token: 0x02000558 RID: 1368
		[Token(Token = "0x2000558")]
		[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
		[Serializable]
		private class SyncHashtable : Hashtable, IEnumerable
		{
			// Token: 0x06002838 RID: 10296 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002838")]
			[Address(RVA = "0x73A110", Offset = "0x739510", VA = "0x1073A110")]
			internal SyncHashtable(Hashtable table)
			{
			}

			// Token: 0x06002839 RID: 10297 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002839")]
			[Address(RVA = "0x73A130", Offset = "0x739530", VA = "0x1073A130")]
			internal SyncHashtable(SerializationInfo info, StreamingContext context)
			{
			}

			// Token: 0x0600283A RID: 10298 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600283A")]
			[Address(RVA = "0x739EB0", Offset = "0x7392B0", VA = "0x10739EB0", Slot = "38")]
			public override void GetObjectData(SerializationInfo info, StreamingContext context)
			{
			}

			// Token: 0x170005F1 RID: 1521
			// (get) Token: 0x0600283B RID: 10299 RVA: 0x00015BD0 File Offset: 0x00013DD0
			[Token(Token = "0x170005F1")]
			public override int Count
			{
				[Token(Token = "0x600283B")]
				[Address(RVA = "0x73A290", Offset = "0x739690", VA = "0x1073A290", Slot = "37")]
				get
				{
					return 0;
				}
			}

			// Token: 0x170005F2 RID: 1522
			// (get) Token: 0x0600283C RID: 10300 RVA: 0x00015BE8 File Offset: 0x00013DE8
			[Token(Token = "0x170005F2")]
			public override bool IsReadOnly
			{
				[Token(Token = "0x600283C")]
				[Address(RVA = "0x73A2C0", Offset = "0x7396C0", VA = "0x1073A2C0", Slot = "31")]
				get
				{
					return default(bool);
				}
			}

			// Token: 0x170005F3 RID: 1523
			// (get) Token: 0x0600283D RID: 10301 RVA: 0x00002082 File Offset: 0x00000282
			// (set) Token: 0x0600283E RID: 10302 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170005F3")]
			public override object Item
			{
				[Token(Token = "0x600283D")]
				[Address(RVA = "0x73A2F0", Offset = "0x7396F0", VA = "0x1073A2F0", Slot = "27")]
				get
				{
					return null;
				}
				[Token(Token = "0x600283E")]
				[Address(RVA = "0x73A550", Offset = "0x739950", VA = "0x1073A550", Slot = "28")]
				set
				{
				}
			}

			// Token: 0x170005F4 RID: 1524
			// (get) Token: 0x0600283F RID: 10303 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x170005F4")]
			public override object SyncRoot
			{
				[Token(Token = "0x600283F")]
				[Address(RVA = "0x73A420", Offset = "0x739820", VA = "0x1073A420", Slot = "36")]
				get
				{
					return null;
				}
			}

			// Token: 0x06002840 RID: 10304 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002840")]
			[Address(RVA = "0x739930", Offset = "0x738D30", VA = "0x10739930", Slot = "21")]
			public override void Add(object key, object value)
			{
			}

			// Token: 0x06002841 RID: 10305 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002841")]
			[Address(RVA = "0x739A20", Offset = "0x738E20", VA = "0x10739A20", Slot = "22")]
			public override void Clear()
			{
			}

			// Token: 0x06002842 RID: 10306 RVA: 0x00015C00 File Offset: 0x00013E00
			[Token(Token = "0x6002842")]
			[Address(RVA = "0x739D60", Offset = "0x739160", VA = "0x10739D60", Slot = "24")]
			public override bool Contains(object key)
			{
				return default(bool);
			}

			// Token: 0x06002843 RID: 10307 RVA: 0x00015C18 File Offset: 0x00013E18
			[Token(Token = "0x6002843")]
			[Address(RVA = "0x739CD0", Offset = "0x7390D0", VA = "0x10739CD0", Slot = "25")]
			public override bool ContainsKey(object key)
			{
				return default(bool);
			}

			// Token: 0x06002844 RID: 10308 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002844")]
			[Address(RVA = "0x739D90", Offset = "0x739190", VA = "0x10739D90", Slot = "26")]
			public override void CopyTo(Array array, int arrayIndex)
			{
			}

			// Token: 0x06002845 RID: 10309 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x6002845")]
			[Address(RVA = "0x739B10", Offset = "0x738F10", VA = "0x10739B10", Slot = "23")]
			public override object Clone()
			{
				return null;
			}

			// Token: 0x06002846 RID: 10310 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x6002846")]
			[Address(RVA = "0x739E80", Offset = "0x739280", VA = "0x10739E80", Slot = "17")]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}

			// Token: 0x06002847 RID: 10311 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x6002847")]
			[Address(RVA = "0x739E80", Offset = "0x739280", VA = "0x10739E80", Slot = "29")]
			public override IDictionaryEnumerator GetEnumerator()
			{
				return null;
			}

			// Token: 0x170005F5 RID: 1525
			// (get) Token: 0x06002848 RID: 10312 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x170005F5")]
			public override ICollection Keys
			{
				[Token(Token = "0x6002848")]
				[Address(RVA = "0x73A320", Offset = "0x739720", VA = "0x1073A320", Slot = "33")]
				get
				{
					return null;
				}
			}

			// Token: 0x170005F6 RID: 1526
			// (get) Token: 0x06002849 RID: 10313 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x170005F6")]
			public override ICollection Values
			{
				[Token(Token = "0x6002849")]
				[Address(RVA = "0x73A450", Offset = "0x739850", VA = "0x1073A450", Slot = "34")]
				get
				{
					return null;
				}
			}

			// Token: 0x0600284A RID: 10314 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600284A")]
			[Address(RVA = "0x73A020", Offset = "0x739420", VA = "0x1073A020", Slot = "35")]
			public override void Remove(object key)
			{
			}

			// Token: 0x0600284B RID: 10315 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600284B")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "39")]
			public override void OnDeserialization(object sender)
			{
			}

			// Token: 0x04001775 RID: 6005
			[FieldOffset(Offset = "0x34")]
			[Token(Token = "0x4001775")]
			protected Hashtable _table;
		}

		// Token: 0x02000559 RID: 1369
		[Token(Token = "0x2000559")]
		[Serializable]
		private class HashtableEnumerator : IDictionaryEnumerator, IEnumerator, ICloneable
		{
			// Token: 0x0600284C RID: 10316 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600284C")]
			[Address(RVA = "0x731CE0", Offset = "0x7310E0", VA = "0x10731CE0")]
			internal HashtableEnumerator(Hashtable hashtable, int getObjRetType)
			{
			}

			// Token: 0x0600284D RID: 10317 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x600284D")]
			[Address(RVA = "0x423E20", Offset = "0x423220", VA = "0x10423E20", Slot = "10")]
			public object Clone()
			{
				return null;
			}

			// Token: 0x170005F7 RID: 1527
			// (get) Token: 0x0600284E RID: 10318 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x170005F7")]
			public virtual object Key
			{
				[Token(Token = "0x600284E")]
				[Address(RVA = "0x731E80", Offset = "0x731280", VA = "0x10731E80", Slot = "11")]
				get
				{
					return null;
				}
			}

			// Token: 0x0600284F RID: 10319 RVA: 0x00015C30 File Offset: 0x00013E30
			[Token(Token = "0x600284F")]
			[Address(RVA = "0x731B40", Offset = "0x730F40", VA = "0x10731B40", Slot = "12")]
			public virtual bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x170005F8 RID: 1528
			// (get) Token: 0x06002850 RID: 10320 RVA: 0x00015C48 File Offset: 0x00013E48
			[Token(Token = "0x170005F8")]
			public virtual DictionaryEntry Entry
			{
				[Token(Token = "0x6002850")]
				[Address(RVA = "0x731DF0", Offset = "0x7311F0", VA = "0x10731DF0", Slot = "13")]
				get
				{
					return default(DictionaryEntry);
				}
			}

			// Token: 0x170005F9 RID: 1529
			// (get) Token: 0x06002851 RID: 10321 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x170005F9")]
			public virtual object Current
			{
				[Token(Token = "0x6002851")]
				[Address(RVA = "0x731D30", Offset = "0x731130", VA = "0x10731D30", Slot = "14")]
				get
				{
					return null;
				}
			}

			// Token: 0x170005FA RID: 1530
			// (get) Token: 0x06002852 RID: 10322 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x170005FA")]
			public virtual object Value
			{
				[Token(Token = "0x6002852")]
				[Address(RVA = "0x731EF0", Offset = "0x7312F0", VA = "0x10731EF0", Slot = "15")]
				get
				{
					return null;
				}
			}

			// Token: 0x06002853 RID: 10323 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002853")]
			[Address(RVA = "0x731C30", Offset = "0x731030", VA = "0x10731C30", Slot = "16")]
			public virtual void Reset()
			{
			}

			// Token: 0x04001776 RID: 6006
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4001776")]
			private Hashtable hashtable;

			// Token: 0x04001777 RID: 6007
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4001777")]
			private int bucket;

			// Token: 0x04001778 RID: 6008
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4001778")]
			private int version;

			// Token: 0x04001779 RID: 6009
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4001779")]
			private bool current;

			// Token: 0x0400177A RID: 6010
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x400177A")]
			private int getObjectRetType;

			// Token: 0x0400177B RID: 6011
			[FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x400177B")]
			private object currentKey;

			// Token: 0x0400177C RID: 6012
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x400177C")]
			private object currentValue;
		}

		// Token: 0x0200055A RID: 1370
		[Token(Token = "0x200055A")]
		internal class HashtableDebugView
		{
		}
	}
}
