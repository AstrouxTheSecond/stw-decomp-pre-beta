using System;
using System.Diagnostics;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Collections.Generic
{
	/// <summary>Represents a set of values.To browse the .NET Framework source code for this type, see the Reference Source.</summary>
	/// <typeparam name="T">The type of elements in the hash set.</typeparam>
	// Token: 0x02000269 RID: 617
	[Token(Token = "0x2000269")]
	[Attribute(Name = "DebuggerDisplayAttribute", RVA = "0x29570", Offset = "0x28970")]
	[DebuggerTypeProxy(typeof(ICollectionDebugView<>))]
	[Serializable]
	public class HashSet<T> : ICollection<!0>, IEnumerable<!0>, IEnumerable, ISet<T>, IReadOnlyCollection<T>, ISerializable, IDeserializationCallback
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.Generic.HashSet`1" /> class that is empty and uses the default equality comparer for the set type.</summary>
		// Token: 0x06000BE7 RID: 3047 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BE7")]
		[Address(RVA = "0x874000", Offset = "0x873400", VA = "0x10874000")]
		public HashSet()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.Generic.HashSet`1" /> class that is empty and uses the specified equality comparer for the set type.</summary>
		/// <param name="comparer">The <see cref="T:System.Collections.Generic.IEqualityComparer`1" /> implementation to use when comparing values in the set, or <see langword="null" /> to use the default <see cref="T:System.Collections.Generic.EqualityComparer`1" /> implementation for the set type.</param>
		// Token: 0x06000BE8 RID: 3048 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BE8")]
		[Address(RVA = "0xC6E4A0", Offset = "0xC6D8A0", VA = "0x10C6E4A0")]
		public HashSet(IEqualityComparer<T> comparer)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.Generic.HashSet`1" /> class that uses the default equality comparer for the set type, contains elements copied from the specified collection, and has sufficient capacity to accommodate the number of elements copied.</summary>
		/// <param name="collection">The collection whose elements are copied to the new set.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="collection" /> is <see langword="null" />.</exception>
		// Token: 0x06000BE9 RID: 3049 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BE9")]
		[Address(RVA = "0xC6E110", Offset = "0xC6D510", VA = "0x10C6E110")]
		public HashSet(IEnumerable<T> collection)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.Generic.HashSet`1" /> class that uses the specified equality comparer for the set type, contains elements copied from the specified collection, and has sufficient capacity to accommodate the number of elements copied.</summary>
		/// <param name="collection">The collection whose elements are copied to the new set.</param>
		/// <param name="comparer">The <see cref="T:System.Collections.Generic.IEqualityComparer`1" /> implementation to use when comparing values in the set, or <see langword="null" /> to use the default <see cref="T:System.Collections.Generic.EqualityComparer`1" /> implementation for the set type.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="collection" /> is <see langword="null" />.</exception>
		// Token: 0x06000BEA RID: 3050 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BEA")]
		[Address(RVA = "0xC6E160", Offset = "0xC6D560", VA = "0x10C6E160")]
		public HashSet(IEnumerable<T> collection, IEqualityComparer<T> comparer)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.Generic.HashSet`1" /> class with serialized data.</summary>
		/// <param name="info">A <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object that contains the information required to serialize the <see cref="T:System.Collections.Generic.HashSet`1" /> object.</param>
		/// <param name="context">A <see cref="T:System.Runtime.Serialization.StreamingContext" /> structure that contains the source and destination of the serialized stream associated with the <see cref="T:System.Collections.Generic.HashSet`1" /> object.</param>
		// Token: 0x06000BEB RID: 3051 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BEB")]
		[Address(RVA = "0xC6E500", Offset = "0xC6D900", VA = "0x10C6E500")]
		protected HashSet(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x06000BEC RID: 3052 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BEC")]
		[Address(RVA = "0xC6A690", Offset = "0xC69A90", VA = "0x10C6A690")]
		private void CopyFrom(HashSet<T> source)
		{
		}

		// Token: 0x06000BED RID: 3053 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BED")]
		[Address(RVA = "0xC69870", Offset = "0xC68C70", VA = "0x10C69870", Slot = "6")]
		void ICollection<!0>.Add(T item)
		{
		}

		/// <summary>Removes all elements from a <see cref="T:System.Collections.Generic.HashSet`1" /> object.</summary>
		// Token: 0x06000BEE RID: 3054 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BEE")]
		[Address(RVA = "0xC6A0C0", Offset = "0xC694C0", VA = "0x10C6A0C0", Slot = "7")]
		public void Clear()
		{
		}

		/// <summary>Determines whether a <see cref="T:System.Collections.Generic.HashSet`1" /> object contains the specified element.</summary>
		/// <param name="item">The element to locate in the <see cref="T:System.Collections.Generic.HashSet`1" /> object.</param>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Collections.Generic.HashSet`1" /> object contains the specified element; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000BEF RID: 3055 RVA: 0x00006600 File Offset: 0x00004800
		[Token(Token = "0x6000BEF")]
		[Address(RVA = "0xC6A5B0", Offset = "0xC699B0", VA = "0x10C6A5B0", Slot = "8")]
		public bool Contains(T item)
		{
			return default(bool);
		}

		/// <summary>Copies the elements of a <see cref="T:System.Collections.Generic.HashSet`1" /> object to an array, starting at the specified array index.</summary>
		/// <param name="array">The one-dimensional array that is the destination of the elements copied from the <see cref="T:System.Collections.Generic.HashSet`1" /> object. The array must have zero-based indexing.</param>
		/// <param name="arrayIndex">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="arrayIndex" /> is less than 0.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="arrayIndex" /> is greater than the length of the destination <paramref name="array" />.</exception>
		// Token: 0x06000BF0 RID: 3056 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BF0")]
		[Address(RVA = "0xC6AA70", Offset = "0xC69E70", VA = "0x10C6AA70", Slot = "9")]
		public void CopyTo(T[] array, int arrayIndex)
		{
		}

		/// <summary>Removes the specified element from a <see cref="T:System.Collections.Generic.HashSet`1" /> object.</summary>
		/// <param name="item">The element to remove.</param>
		/// <returns>
		///     <see langword="true" /> if the element is successfully found and removed; otherwise, <see langword="false" />.  This method returns <see langword="false" /> if <paramref name="item" /> is not found in the <see cref="T:System.Collections.Generic.HashSet`1" /> object.</returns>
		// Token: 0x06000BF1 RID: 3057 RVA: 0x00006618 File Offset: 0x00004818
		[Token(Token = "0x6000BF1")]
		[Address(RVA = "0xD29D10", Offset = "0xD29110", VA = "0x10D29D10", Slot = "10")]
		public bool Remove(T item)
		{
			return default(bool);
		}

		/// <summary>Gets the number of elements that are contained in a set.</summary>
		/// <returns>The number of elements that are contained in the set.</returns>
		// Token: 0x1700026C RID: 620
		// (get) Token: 0x06000BF2 RID: 3058 RVA: 0x00006630 File Offset: 0x00004830
		[Token(Token = "0x1700026C")]
		public int Count
		{
			[Token(Token = "0x6000BF2")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0", Slot = "20")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x06000BF3 RID: 3059 RVA: 0x00006648 File Offset: 0x00004848
		[Token(Token = "0x1700026D")]
		bool ICollection<!0>.IsReadOnly
		{
			[Token(Token = "0x6000BF3")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "5")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Returns an enumerator that iterates through a <see cref="T:System.Collections.Generic.HashSet`1" /> object.</summary>
		/// <returns>A <see cref="T:System.Collections.Generic.HashSet`1.Enumerator" /> object for the <see cref="T:System.Collections.Generic.HashSet`1" /> object.</returns>
		// Token: 0x06000BF4 RID: 3060 RVA: 0x00006660 File Offset: 0x00004860
		[Token(Token = "0x6000BF4")]
		[Address(RVA = "0xD26C00", Offset = "0xD26000", VA = "0x10D26C00")]
		public HashSet<T>.Enumerator GetEnumerator()
		{
			return default(HashSet<T>.Enumerator);
		}

		// Token: 0x06000BF5 RID: 3061 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BF5")]
		[Address(RVA = "0xC6D930", Offset = "0xC6CD30", VA = "0x10C6D930", Slot = "11")]
		IEnumerator<T> IEnumerable<!0>.GetEnumerator()
		{
			return null;
		}

		/// <summary>Returns an enumerator that iterates through a collection.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> object that can be used to iterate through the collection.</returns>
		// Token: 0x06000BF6 RID: 3062 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BF6")]
		[Address(RVA = "0xC6D930", Offset = "0xC6CD30", VA = "0x10C6D930", Slot = "12")]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		/// <summary>Implements the <see cref="T:System.Runtime.Serialization.ISerializable" /> interface and returns the data needed to serialize a <see cref="T:System.Collections.Generic.HashSet`1" /> object.</summary>
		/// <param name="info">A <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object that contains the information required to serialize the <see cref="T:System.Collections.Generic.HashSet`1" /> object.</param>
		/// <param name="context">A <see cref="T:System.Runtime.Serialization.StreamingContext" /> structure that contains the source and destination of the serialized stream associated with the <see cref="T:System.Collections.Generic.HashSet`1" /> object.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="info" /> is <see langword="null" />.</exception>
		// Token: 0x06000BF7 RID: 3063 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BF7")]
		[Address(RVA = "0xC6B020", Offset = "0xC6A420", VA = "0x10C6B020", Slot = "23")]
		public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Implements the <see cref="T:System.Runtime.Serialization.ISerializable" /> interface and raises the deserialization event when the deserialization is complete.</summary>
		/// <param name="sender">The source of the deserialization event.</param>
		/// <exception cref="T:System.Runtime.Serialization.SerializationException">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object associated with the current <see cref="T:System.Collections.Generic.HashSet`1" /> object is invalid.</exception>
		// Token: 0x06000BF8 RID: 3064 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BF8")]
		[Address(RVA = "0xC6C9A0", Offset = "0xC6BDA0", VA = "0x10C6C9A0", Slot = "24")]
		public virtual void OnDeserialization(object sender)
		{
		}

		/// <summary>Adds the specified element to a set.</summary>
		/// <param name="item">The element to add to the set.</param>
		/// <returns>
		///     <see langword="true" /> if the element is added to the <see cref="T:System.Collections.Generic.HashSet`1" /> object; <see langword="false" /> if the element is already present.</returns>
		// Token: 0x06000BF9 RID: 3065 RVA: 0x00006678 File Offset: 0x00004878
		[Token(Token = "0x6000BF9")]
		[Address(RVA = "0xC698B0", Offset = "0xC68CB0", VA = "0x10C698B0", Slot = "13")]
		public bool Add(T item)
		{
			return default(bool);
		}

		/// <summary>Modifies the current <see cref="T:System.Collections.Generic.HashSet`1" /> object to contain all elements that are present in itself, the specified collection, or both.</summary>
		/// <param name="other">The collection to compare to the current <see cref="T:System.Collections.Generic.HashSet`1" /> object.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="other" /> is <see langword="null" />.</exception>
		// Token: 0x06000BFA RID: 3066 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BFA")]
		[Address(RVA = "0xC6DD20", Offset = "0xC6D120", VA = "0x10C6DD20", Slot = "25")]
		public void UnionWith(IEnumerable<T> other)
		{
		}

		/// <summary>Determines whether a <see cref="T:System.Collections.Generic.HashSet`1" /> object is a subset of the specified collection.</summary>
		/// <param name="other">The collection to compare to the current <see cref="T:System.Collections.Generic.HashSet`1" /> object.</param>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Collections.Generic.HashSet`1" /> object is a subset of <paramref name="other" />; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="other" /> is <see langword="null" />.</exception>
		// Token: 0x06000BFB RID: 3067 RVA: 0x00006690 File Offset: 0x00004890
		[Token(Token = "0x6000BFB")]
		[Address(RVA = "0xC6C310", Offset = "0xC6B710", VA = "0x10C6C310", Slot = "14")]
		public bool IsSubsetOf(IEnumerable<T> other)
		{
			return default(bool);
		}

		/// <summary>Determines whether a <see cref="T:System.Collections.Generic.HashSet`1" /> object is a proper subset of the specified collection.</summary>
		/// <param name="other">The collection to compare to the current <see cref="T:System.Collections.Generic.HashSet`1" /> object.</param>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Collections.Generic.HashSet`1" /> object is a proper subset of <paramref name="other" />; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="other" /> is <see langword="null" />.</exception>
		// Token: 0x06000BFC RID: 3068 RVA: 0x000066A8 File Offset: 0x000048A8
		[Token(Token = "0x6000BFC")]
		[Address(RVA = "0xC6B730", Offset = "0xC6AB30", VA = "0x10C6B730", Slot = "17")]
		public bool IsProperSubsetOf(IEnumerable<T> other)
		{
			return default(bool);
		}

		/// <summary>Determines whether a <see cref="T:System.Collections.Generic.HashSet`1" /> object is a superset of the specified collection.</summary>
		/// <param name="other">The collection to compare to the current <see cref="T:System.Collections.Generic.HashSet`1" /> object.</param>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Collections.Generic.HashSet`1" /> object is a superset of <paramref name="other" />; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="other" /> is <see langword="null" />.</exception>
		// Token: 0x06000BFD RID: 3069 RVA: 0x000066C0 File Offset: 0x000048C0
		[Token(Token = "0x6000BFD")]
		[Address(RVA = "0xC6C5C0", Offset = "0xC6B9C0", VA = "0x10C6C5C0", Slot = "15")]
		public bool IsSupersetOf(IEnumerable<T> other)
		{
			return default(bool);
		}

		/// <summary>Determines whether a <see cref="T:System.Collections.Generic.HashSet`1" /> object is a proper superset of the specified collection.</summary>
		/// <param name="other">The collection to compare to the current <see cref="T:System.Collections.Generic.HashSet`1" /> object. </param>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Collections.Generic.HashSet`1" /> object is a proper superset of <paramref name="other" />; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="other" /> is <see langword="null" />.</exception>
		// Token: 0x06000BFE RID: 3070 RVA: 0x000066D8 File Offset: 0x000048D8
		[Token(Token = "0x6000BFE")]
		[Address(RVA = "0xC6BA90", Offset = "0xC6AE90", VA = "0x10C6BA90", Slot = "16")]
		public bool IsProperSupersetOf(IEnumerable<T> other)
		{
			return default(bool);
		}

		/// <summary>Determines whether the current <see cref="T:System.Collections.Generic.HashSet`1" /> object and a specified collection share common elements.</summary>
		/// <param name="other">The collection to compare to the current <see cref="T:System.Collections.Generic.HashSet`1" /> object.</param>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Collections.Generic.HashSet`1" /> object and <paramref name="other" /> share at least one common element; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="other" /> is <see langword="null" />.</exception>
		// Token: 0x06000BFF RID: 3071 RVA: 0x000066F0 File Offset: 0x000048F0
		[Token(Token = "0x6000BFF")]
		[Address(RVA = "0xC6CE40", Offset = "0xC6C240", VA = "0x10C6CE40", Slot = "18")]
		public bool Overlaps(IEnumerable<T> other)
		{
			return default(bool);
		}

		/// <summary>Determines whether a <see cref="T:System.Collections.Generic.HashSet`1" /> object and the specified collection contain the same elements.</summary>
		/// <param name="other">The collection to compare to the current <see cref="T:System.Collections.Generic.HashSet`1" /> object.</param>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Collections.Generic.HashSet`1" /> object is equal to <paramref name="other" />; otherwise, false.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="other" /> is <see langword="null" />.</exception>
		// Token: 0x06000C00 RID: 3072 RVA: 0x00006708 File Offset: 0x00004908
		[Token(Token = "0x6000C00")]
		[Address(RVA = "0xC6D730", Offset = "0xC6CB30", VA = "0x10C6D730", Slot = "19")]
		public bool SetEquals(IEnumerable<T> other)
		{
			return default(bool);
		}

		/// <summary>Copies the elements of a <see cref="T:System.Collections.Generic.HashSet`1" /> object to an array.</summary>
		/// <param name="array">The one-dimensional array that is the destination of the elements copied from the <see cref="T:System.Collections.Generic.HashSet`1" /> object. The array must have zero-based indexing.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="array" /> is <see langword="null" />.</exception>
		// Token: 0x06000C01 RID: 3073 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C01")]
		[Address(RVA = "0xC6AC30", Offset = "0xC6A030", VA = "0x10C6AC30")]
		public void CopyTo(T[] array)
		{
		}

		/// <summary>Copies the specified number of elements of a <see cref="T:System.Collections.Generic.HashSet`1" /> object to an array, starting at the specified array index.</summary>
		/// <param name="array">The one-dimensional array that is the destination of the elements copied from the <see cref="T:System.Collections.Generic.HashSet`1" /> object. The array must have zero-based indexing.</param>
		/// <param name="arrayIndex">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		/// <param name="count">The number of elements to copy to <paramref name="array" />.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="arrayIndex" /> is less than 0.-or-
		///         <paramref name="count" /> is less than 0.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="arrayIndex" /> is greater than the length of the destination <paramref name="array" />.-or-
		///         <paramref name="count" /> is greater than the available space from the <paramref name="index" /> to the end of the destination <paramref name="array" />.</exception>
		// Token: 0x06000C02 RID: 3074 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C02")]
		[Address(RVA = "0xC6AC60", Offset = "0xC6A060", VA = "0x10C6AC60")]
		public void CopyTo(T[] array, int arrayIndex, int count)
		{
		}

		/// <summary>Gets the <see cref="T:System.Collections.Generic.IEqualityComparer`1" /> object that is used to determine equality for the values in the set.</summary>
		/// <returns>The <see cref="T:System.Collections.Generic.IEqualityComparer`1" /> object that is used to determine equality for the values in the set.</returns>
		// Token: 0x1700026E RID: 622
		// (get) Token: 0x06000C03 RID: 3075 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700026E")]
		public IEqualityComparer<T> Comparer
		{
			[Token(Token = "0x6000C03")]
			[Address(RVA = "0x1A9B00", Offset = "0x1A8F00", VA = "0x101A9B00")]
			get
			{
				return null;
			}
		}

		/// <summary>Sets the capacity of a <see cref="T:System.Collections.Generic.HashSet`1" /> object to the actual number of elements it contains, rounded up to a nearby, implementation-specific value.</summary>
		// Token: 0x06000C04 RID: 3076 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C04")]
		[Address(RVA = "0xC6DB70", Offset = "0xC6CF70", VA = "0x10C6DB70")]
		public void TrimExcess()
		{
		}

		// Token: 0x06000C05 RID: 3077 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C05")]
		[Address(RVA = "0xC6B2E0", Offset = "0xC6A6E0", VA = "0x10C6B2E0")]
		private void Initialize(int capacity)
		{
		}

		// Token: 0x06000C06 RID: 3078 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C06")]
		[Address(RVA = "0xC6B240", Offset = "0xC6A640", VA = "0x10C6B240")]
		private void IncreaseCapacity()
		{
		}

		// Token: 0x06000C07 RID: 3079 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C07")]
		[Address(RVA = "0xC6D4B0", Offset = "0xC6C8B0", VA = "0x10C6D4B0")]
		private void SetCapacity(int newSize)
		{
		}

		// Token: 0x06000C08 RID: 3080 RVA: 0x00006720 File Offset: 0x00004920
		[Token(Token = "0x6000C08")]
		[Address(RVA = "0xC69230", Offset = "0xC68630", VA = "0x10C69230")]
		private bool AddIfNotPresent(T value)
		{
			return default(bool);
		}

		// Token: 0x06000C09 RID: 3081 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C09")]
		[Address(RVA = "0xC696C0", Offset = "0xC68AC0", VA = "0x10C696C0")]
		private void AddValue(int index, int hashCode, T value)
		{
		}

		// Token: 0x06000C0A RID: 3082 RVA: 0x00006738 File Offset: 0x00004938
		[Token(Token = "0x6000C0A")]
		[Address(RVA = "0xC6A120", Offset = "0xC69520", VA = "0x10C6A120")]
		private bool ContainsAllElements(IEnumerable<T> other)
		{
			return default(bool);
		}

		// Token: 0x06000C0B RID: 3083 RVA: 0x00006750 File Offset: 0x00004950
		[Token(Token = "0x6000C0B")]
		[Address(RVA = "0xC6BFC0", Offset = "0xC6B3C0", VA = "0x10C6BFC0")]
		private bool IsSubsetOfHashSetWithSameEC(HashSet<T> other)
		{
			return default(bool);
		}

		// Token: 0x06000C0C RID: 3084 RVA: 0x00006768 File Offset: 0x00004968
		[Token(Token = "0x6000C0C")]
		[Address(RVA = "0xC6B630", Offset = "0xC6AA30", VA = "0x10C6B630")]
		private int InternalIndexOf(T item)
		{
			return 0;
		}

		// Token: 0x06000C0D RID: 3085 RVA: 0x00006780 File Offset: 0x00004980
		[Token(Token = "0x6000C0D")]
		[Address(RVA = "0xC69D20", Offset = "0xC69120", VA = "0x10C69D20")]
		private HashSet<T>.ElementCount CheckUniqueAndUnfoundElements(IEnumerable<T> other, bool returnIfUnfound)
		{
			return default(HashSet<T>.ElementCount);
		}

		// Token: 0x06000C0E RID: 3086 RVA: 0x00006798 File Offset: 0x00004998
		[Token(Token = "0x6000C0E")]
		[Address(RVA = "0xC698E0", Offset = "0xC68CE0", VA = "0x10C698E0")]
		private static bool AreEqualityComparersEqual(HashSet<T> set1, HashSet<T> set2)
		{
			return default(bool);
		}

		// Token: 0x06000C0F RID: 3087 RVA: 0x000067B0 File Offset: 0x000049B0
		[Token(Token = "0x6000C0F")]
		[Address(RVA = "0xC6B4B0", Offset = "0xC6A8B0", VA = "0x10C6B4B0")]
		private int InternalGetHashCode(T item)
		{
			return 0;
		}

		// Token: 0x04000438 RID: 1080
		[Token(Token = "0x4000438")]
		private const int Lower31BitMask = 2147483647;

		// Token: 0x04000439 RID: 1081
		[Token(Token = "0x4000439")]
		private const int StackAllocThreshold = 100;

		// Token: 0x0400043A RID: 1082
		[Token(Token = "0x400043A")]
		private const int ShrinkThreshold = 3;

		// Token: 0x0400043B RID: 1083
		[Token(Token = "0x400043B")]
		private const string CapacityName = "Capacity";

		// Token: 0x0400043C RID: 1084
		[Token(Token = "0x400043C")]
		private const string ElementsName = "Elements";

		// Token: 0x0400043D RID: 1085
		[Token(Token = "0x400043D")]
		private const string ComparerName = "Comparer";

		// Token: 0x0400043E RID: 1086
		[Token(Token = "0x400043E")]
		private const string VersionName = "Version";

		// Token: 0x0400043F RID: 1087
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400043F")]
		private int[] _buckets;

		// Token: 0x04000440 RID: 1088
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000440")]
		private HashSet<T>.Slot[] _slots;

		// Token: 0x04000441 RID: 1089
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000441")]
		private int _count;

		// Token: 0x04000442 RID: 1090
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000442")]
		private int _lastIndex;

		// Token: 0x04000443 RID: 1091
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000443")]
		private int _freeList;

		// Token: 0x04000444 RID: 1092
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000444")]
		private IEqualityComparer<T> _comparer;

		// Token: 0x04000445 RID: 1093
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000445")]
		private int _version;

		// Token: 0x04000446 RID: 1094
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000446")]
		private SerializationInfo _siInfo;

		// Token: 0x0200026A RID: 618
		[Token(Token = "0x200026A")]
		internal struct ElementCount
		{
			// Token: 0x04000447 RID: 1095
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000447")]
			internal int uniqueCount;

			// Token: 0x04000448 RID: 1096
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000448")]
			internal int unfoundCount;
		}

		// Token: 0x0200026B RID: 619
		[Token(Token = "0x200026B")]
		internal struct Slot
		{
			// Token: 0x04000449 RID: 1097
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000449")]
			internal int hashCode;

			// Token: 0x0400044A RID: 1098
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400044A")]
			internal int next;

			// Token: 0x0400044B RID: 1099
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400044B")]
			internal T value;
		}

		/// <summary>Enumerates the elements of a <see cref="T:System.Collections.Generic.HashSet`1" /> object.</summary>
		// Token: 0x0200026C RID: 620
		[Token(Token = "0x200026C")]
		[Serializable]
		public struct Enumerator : IEnumerator<!0>, IDisposable, IEnumerator
		{
			// Token: 0x06000C10 RID: 3088 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000C10")]
			[Address(RVA = "0xC5D780", Offset = "0xC5CB80", VA = "0x10C5D780")]
			internal Enumerator(HashSet<T> set)
			{
			}

			/// <summary>Releases all resources used by a <see cref="T:System.Collections.Generic.HashSet`1.Enumerator" /> object.</summary>
			// Token: 0x06000C11 RID: 3089 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000C11")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
			public void Dispose()
			{
			}

			/// <summary>Advances the enumerator to the next element of the <see cref="T:System.Collections.Generic.HashSet`1" /> collection.</summary>
			/// <returns>
			///     <see langword="true" /> if the enumerator was successfully advanced to the next element; <see langword="false" /> if the enumerator has passed the end of the collection.</returns>
			/// <exception cref="T:System.InvalidOperationException">The collection was modified after the enumerator was created. </exception>
			// Token: 0x06000C12 RID: 3090 RVA: 0x000067C8 File Offset: 0x000049C8
			[Token(Token = "0x6000C12")]
			[Address(RVA = "0xC5CCE0", Offset = "0xC5C0E0", VA = "0x10C5CCE0", Slot = "6")]
			public bool MoveNext()
			{
				return default(bool);
			}

			/// <summary>Gets the element at the current position of the enumerator.</summary>
			/// <returns>The element in the <see cref="T:System.Collections.Generic.HashSet`1" /> collection at the current position of the enumerator.</returns>
			// Token: 0x1700026F RID: 623
			// (get) Token: 0x06000C13 RID: 3091 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x1700026F")]
			public T Current
			{
				[Token(Token = "0x6000C13")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "4")]
				get
				{
					return null;
				}
			}

			/// <summary>Gets the element at the current position of the enumerator.</summary>
			/// <returns>The element in the collection at the current position of the enumerator, as an <see cref="T:System.Object" />.</returns>
			/// <exception cref="T:System.InvalidOperationException">The enumerator is positioned before the first element of the collection or after the last element. </exception>
			// Token: 0x17000270 RID: 624
			// (get) Token: 0x06000C14 RID: 3092 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000270")]
			object IEnumerator.Current
			{
				[Token(Token = "0x6000C14")]
				[Address(RVA = "0xC5D370", Offset = "0xC5C770", VA = "0x10C5D370", Slot = "7")]
				get
				{
					return null;
				}
			}

			/// <summary>Sets the enumerator to its initial position, which is before the first element in the collection.</summary>
			/// <exception cref="T:System.InvalidOperationException">The collection was modified after the enumerator was created. </exception>
			// Token: 0x06000C15 RID: 3093 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000C15")]
			[Address(RVA = "0xC5D170", Offset = "0xC5C570", VA = "0x10C5D170", Slot = "8")]
			void IEnumerator.Reset()
			{
			}

			// Token: 0x0400044C RID: 1100
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400044C")]
			private HashSet<T> _set;

			// Token: 0x0400044D RID: 1101
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400044D")]
			private int _index;

			// Token: 0x0400044E RID: 1102
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400044E")]
			private int _version;

			// Token: 0x0400044F RID: 1103
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400044F")]
			private T _current;
		}
	}
}
