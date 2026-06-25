using System;
using Cpp2IlInjected;

namespace System.Collections
{
	/// <summary>Represents a nongeneric collection of key/value pairs.</summary>
	// Token: 0x0200055E RID: 1374
	[Token(Token = "0x200055E")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x9660", Offset = "0x8A60")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x9660", Offset = "0x8A60")]
	public interface IDictionary : ICollection, IEnumerable
	{
		/// <summary>Gets or sets the element with the specified key.</summary>
		/// <param name="key">The key of the element to get or set.</param>
		/// <returns>The element with the specified key, or <see langword="null" /> if the key does not exist.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.NotSupportedException">The property is set and the <see cref="T:System.Collections.IDictionary" /> object is read-only.  
		///  -or-  
		///  The property is set, <paramref name="key" /> does not exist in the collection, and the <see cref="T:System.Collections.IDictionary" /> has a fixed size.</exception>
		// Token: 0x170005FE RID: 1534
		// (get) Token: 0x0600285D RID: 10333
		// (set) Token: 0x0600285E RID: 10334
		[Token(Token = "0x170005FE")]
		object Item { [Token(Token = "0x600285D")] [Address(Slot = "0")] get; [Token(Token = "0x600285E")] [Address(Slot = "1")] set; }

		/// <summary>Gets an <see cref="T:System.Collections.ICollection" /> object containing the keys of the <see cref="T:System.Collections.IDictionary" /> object.</summary>
		/// <returns>An <see cref="T:System.Collections.ICollection" /> object containing the keys of the <see cref="T:System.Collections.IDictionary" /> object.</returns>
		// Token: 0x170005FF RID: 1535
		// (get) Token: 0x0600285F RID: 10335
		[Token(Token = "0x170005FF")]
		ICollection Keys { [Token(Token = "0x600285F")] [Address(Slot = "2")] get; }

		/// <summary>Gets an <see cref="T:System.Collections.ICollection" /> object containing the values in the <see cref="T:System.Collections.IDictionary" /> object.</summary>
		/// <returns>An <see cref="T:System.Collections.ICollection" /> object containing the values in the <see cref="T:System.Collections.IDictionary" /> object.</returns>
		// Token: 0x17000600 RID: 1536
		// (get) Token: 0x06002860 RID: 10336
		[Token(Token = "0x17000600")]
		ICollection Values { [Token(Token = "0x6002860")] [Address(Slot = "3")] get; }

		/// <summary>Determines whether the <see cref="T:System.Collections.IDictionary" /> object contains an element with the specified key.</summary>
		/// <param name="key">The key to locate in the <see cref="T:System.Collections.IDictionary" /> object.</param>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Collections.IDictionary" /> contains an element with the key; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is <see langword="null" />.</exception>
		// Token: 0x06002861 RID: 10337
		[Token(Token = "0x6002861")]
		[Address(Slot = "4")]
		bool Contains(object key);

		/// <summary>Adds an element with the provided key and value to the <see cref="T:System.Collections.IDictionary" /> object.</summary>
		/// <param name="key">The <see cref="T:System.Object" /> to use as the key of the element to add.</param>
		/// <param name="value">The <see cref="T:System.Object" /> to use as the value of the element to add.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">An element with the same key already exists in the <see cref="T:System.Collections.IDictionary" /> object.</exception>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Collections.IDictionary" /> is read-only.  
		///  -or-  
		///  The <see cref="T:System.Collections.IDictionary" /> has a fixed size.</exception>
		// Token: 0x06002862 RID: 10338
		[Token(Token = "0x6002862")]
		[Address(Slot = "5")]
		void Add(object key, object value);

		/// <summary>Removes all elements from the <see cref="T:System.Collections.IDictionary" /> object.</summary>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Collections.IDictionary" /> object is read-only.</exception>
		// Token: 0x06002863 RID: 10339
		[Token(Token = "0x6002863")]
		[Address(Slot = "6")]
		void Clear();

		/// <summary>Gets a value indicating whether the <see cref="T:System.Collections.IDictionary" /> object is read-only.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Collections.IDictionary" /> object is read-only; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000601 RID: 1537
		// (get) Token: 0x06002864 RID: 10340
		[Token(Token = "0x17000601")]
		bool IsReadOnly { [Token(Token = "0x6002864")] [Address(Slot = "7")] get; }

		/// <summary>Returns an <see cref="T:System.Collections.IDictionaryEnumerator" /> object for the <see cref="T:System.Collections.IDictionary" /> object.</summary>
		/// <returns>An <see cref="T:System.Collections.IDictionaryEnumerator" /> object for the <see cref="T:System.Collections.IDictionary" /> object.</returns>
		// Token: 0x06002865 RID: 10341
		[Token(Token = "0x6002865")]
		[Address(Slot = "8")]
		IDictionaryEnumerator GetEnumerator();

		/// <summary>Removes the element with the specified key from the <see cref="T:System.Collections.IDictionary" /> object.</summary>
		/// <param name="key">The key of the element to remove.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Collections.IDictionary" /> object is read-only.  
		///  -or-  
		///  The <see cref="T:System.Collections.IDictionary" /> has a fixed size.</exception>
		// Token: 0x06002866 RID: 10342
		[Token(Token = "0x6002866")]
		[Address(Slot = "9")]
		void Remove(object key);
	}
}
