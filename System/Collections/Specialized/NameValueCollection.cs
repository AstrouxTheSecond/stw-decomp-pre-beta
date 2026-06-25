using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Collections.Specialized
{
	/// <summary>Represents a collection of associated <see cref="T:System.String" /> keys and <see cref="T:System.String" /> values that can be accessed either with the key or with the index.</summary>
	// Token: 0x0200022C RID: 556
	[Token(Token = "0x200022C")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	[Serializable]
	public class NameValueCollection : NameObjectCollectionBase
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.Specialized.NameValueCollection" /> class that is empty, has the default initial capacity and uses the default case-insensitive hash code provider and the default case-insensitive comparer.</summary>
		// Token: 0x06000D3F RID: 3391 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D3F")]
		[Address(RVA = "0x7A8080", Offset = "0x7A7480", VA = "0x107A8080")]
		public NameValueCollection()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.Specialized.NameValueCollection" /> class that is empty, has the specified initial capacity, and uses the specified <see cref="T:System.Collections.IEqualityComparer" /> object.</summary>
		/// <param name="capacity">The initial number of entries that the <see cref="T:System.Collections.Specialized.NameValueCollection" /> object can contain.</param>
		/// <param name="equalityComparer">The <see cref="T:System.Collections.IEqualityComparer" /> object to use to determine whether two keys are equal and to generate hash codes for the keys in the collection.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="capacity" /> is less than zero.</exception>
		// Token: 0x06000D40 RID: 3392 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D40")]
		[Address(RVA = "0x7A8020", Offset = "0x7A7420", VA = "0x107A8020")]
		public NameValueCollection(int capacity, IEqualityComparer equalityComparer)
		{
		}

		// Token: 0x06000D41 RID: 3393 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D41")]
		[Address(RVA = "0x7A8120", Offset = "0x7A7520", VA = "0x107A8120")]
		internal NameValueCollection(DBNull dummy)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.Specialized.NameValueCollection" /> class that is serializable and uses the specified <see cref="T:System.Runtime.Serialization.SerializationInfo" /> and <see cref="T:System.Runtime.Serialization.StreamingContext" />.</summary>
		/// <param name="info">A <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object that contains the information required to serialize the new <see cref="T:System.Collections.Specialized.NameValueCollection" /> instance.</param>
		/// <param name="context">A <see cref="T:System.Runtime.Serialization.StreamingContext" /> object that contains the source and destination of the serialized stream associated with the new <see cref="T:System.Collections.Specialized.NameValueCollection" /> instance.</param>
		// Token: 0x06000D42 RID: 3394 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D42")]
		[Address(RVA = "0x7A7FC0", Offset = "0x7A73C0", VA = "0x107A7FC0")]
		protected NameValueCollection(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Resets the cached arrays of the collection to <see langword="null" />.</summary>
		// Token: 0x06000D43 RID: 3395 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D43")]
		[Address(RVA = "0x7A7E30", Offset = "0x7A7230", VA = "0x107A7E30")]
		protected void InvalidateCachedArrays()
		{
		}

		// Token: 0x06000D44 RID: 3396 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D44")]
		[Address(RVA = "0x7A79E0", Offset = "0x7A6DE0", VA = "0x107A79E0")]
		private static string GetAsOneString(ArrayList list)
		{
			return null;
		}

		// Token: 0x06000D45 RID: 3397 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D45")]
		[Address(RVA = "0x7A7B50", Offset = "0x7A6F50", VA = "0x107A7B50")]
		private static string[] GetAsStringArray(ArrayList list)
		{
			return null;
		}

		/// <summary>Adds an entry with the specified name and value to the <see cref="T:System.Collections.Specialized.NameValueCollection" />.</summary>
		/// <param name="name">The <see cref="T:System.String" /> key of the entry to add. The key can be <see langword="null" />.</param>
		/// <param name="value">The <see cref="T:System.String" /> value of the entry to add. The value can be <see langword="null" />.</param>
		/// <exception cref="T:System.NotSupportedException">The collection is read-only.</exception>
		// Token: 0x06000D46 RID: 3398 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D46")]
		[Address(RVA = "0x7A78B0", Offset = "0x7A6CB0", VA = "0x107A78B0", Slot = "14")]
		public virtual void Add(string name, string value)
		{
		}

		/// <summary>Gets the values associated with the specified key from the <see cref="T:System.Collections.Specialized.NameValueCollection" /> combined into one comma-separated list.</summary>
		/// <param name="name">The <see cref="T:System.String" /> key of the entry that contains the values to get. The key can be <see langword="null" />.</param>
		/// <returns>A <see cref="T:System.String" /> that contains a comma-separated list of the values associated with the specified key from the <see cref="T:System.Collections.Specialized.NameValueCollection" />, if found; otherwise, <see langword="null" />.</returns>
		// Token: 0x06000D47 RID: 3399 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D47")]
		[Address(RVA = "0x7A7CD0", Offset = "0x7A70D0", VA = "0x107A7CD0", Slot = "15")]
		public virtual string Get(string name)
		{
			return null;
		}

		/// <summary>Gets the values associated with the specified key from the <see cref="T:System.Collections.Specialized.NameValueCollection" />.</summary>
		/// <param name="name">The <see cref="T:System.String" /> key of the entry that contains the values to get. The key can be <see langword="null" />.</param>
		/// <returns>A <see cref="T:System.String" /> array that contains the values associated with the specified key from the <see cref="T:System.Collections.Specialized.NameValueCollection" />, if found; otherwise, <see langword="null" />.</returns>
		// Token: 0x06000D48 RID: 3400 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D48")]
		[Address(RVA = "0x7A7BE0", Offset = "0x7A6FE0", VA = "0x107A7BE0", Slot = "16")]
		public virtual string[] GetValues(string name)
		{
			return null;
		}

		/// <summary>Sets the value of an entry in the <see cref="T:System.Collections.Specialized.NameValueCollection" />.</summary>
		/// <param name="name">The <see cref="T:System.String" /> key of the entry to add the new value to. The key can be <see langword="null" />.</param>
		/// <param name="value">The <see cref="T:System.Object" /> that represents the new value to add to the specified entry. The value can be <see langword="null" />.</param>
		/// <exception cref="T:System.NotSupportedException">The collection is read-only.</exception>
		// Token: 0x06000D49 RID: 3401 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D49")]
		[Address(RVA = "0x7A7E80", Offset = "0x7A7280", VA = "0x107A7E80", Slot = "17")]
		public virtual void Set(string name, string value)
		{
		}

		/// <summary>Removes the entries with the specified key from the <see cref="T:System.Collections.Specialized.NameObjectCollectionBase" /> instance.</summary>
		/// <param name="name">The <see cref="T:System.String" /> key of the entry to remove. The key can be <see langword="null" />.</param>
		/// <exception cref="T:System.NotSupportedException">The collection is read-only.</exception>
		// Token: 0x06000D4A RID: 3402 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D4A")]
		[Address(RVA = "0x7A7E50", Offset = "0x7A7250", VA = "0x107A7E50", Slot = "18")]
		public virtual void Remove(string name)
		{
		}

		/// <summary>Gets or sets the entry with the specified key in the <see cref="T:System.Collections.Specialized.NameValueCollection" />.</summary>
		/// <param name="name">The <see cref="T:System.String" /> key of the entry to locate. The key can be <see langword="null" />.</param>
		/// <returns>A <see cref="T:System.String" /> that contains the comma-separated list of values associated with the specified key, if found; otherwise, <see langword="null" />.</returns>
		/// <exception cref="T:System.NotSupportedException">The collection is read-only and the operation attempts to modify the collection.</exception>
		// Token: 0x170002AE RID: 686
		// (get) Token: 0x06000D4B RID: 3403 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000D4C RID: 3404 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170002AE")]
		public string Item
		{
			[Token(Token = "0x6000D4B")]
			[Address(RVA = "0x7A8170", Offset = "0x7A7570", VA = "0x107A8170")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000D4C")]
			[Address(RVA = "0x7A8190", Offset = "0x7A7590", VA = "0x107A8190")]
			set
			{
			}
		}

		/// <summary>Gets the values at the specified index of the <see cref="T:System.Collections.Specialized.NameValueCollection" /> combined into one comma-separated list.</summary>
		/// <param name="index">The zero-based index of the entry that contains the values to get from the collection.</param>
		/// <returns>A <see cref="T:System.String" /> that contains a comma-separated list of the values at the specified index of the <see cref="T:System.Collections.Specialized.NameValueCollection" />, if found; otherwise, <see langword="null" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is outside the valid range of indexes for the collection.</exception>
		// Token: 0x06000D4D RID: 3405 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D4D")]
		[Address(RVA = "0x7A7D50", Offset = "0x7A7150", VA = "0x107A7D50", Slot = "19")]
		public virtual string Get(int index)
		{
			return null;
		}

		/// <summary>Gets the key at the specified index of the <see cref="T:System.Collections.Specialized.NameValueCollection" />.</summary>
		/// <param name="index">The zero-based index of the key to get from the collection.</param>
		/// <returns>A <see cref="T:System.String" /> that contains the key at the specified index of the <see cref="T:System.Collections.Specialized.NameValueCollection" />, if found; otherwise, <see langword="null" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is outside the valid range of indexes for the collection.</exception>
		// Token: 0x06000D4E RID: 3406 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D4E")]
		[Address(RVA = "0x7A7BD0", Offset = "0x7A6FD0", VA = "0x107A7BD0", Slot = "20")]
		public virtual string GetKey(int index)
		{
			return null;
		}

		// Token: 0x040009B1 RID: 2481
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40009B1")]
		private string[] _all;

		// Token: 0x040009B2 RID: 2482
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40009B2")]
		private string[] _allKeys;
	}
}
