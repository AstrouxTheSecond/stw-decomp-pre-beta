using System;
using Cpp2IlInjected;

namespace System.Collections.Generic
{
	/// <summary>Represents a generic read-only collection of key/value pairs.</summary>
	/// <typeparam name="TKey">The type of keys in the read-only dictionary.</typeparam>
	/// <typeparam name="TValue">The type of values in the read-only dictionary.</typeparam>
	// Token: 0x020005B7 RID: 1463
	[Token(Token = "0x20005B7")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	public interface IReadOnlyDictionary<TKey, TValue> : IReadOnlyCollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<!0, !1>>, IEnumerable
	{
		/// <summary>Determines whether the read-only dictionary contains an element that has the specified key.</summary>
		/// <param name="key">The key to locate.</param>
		/// <returns>
		///   <see langword="true" /> if the read-only dictionary contains an element that has the specified key; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is <see langword="null" />.</exception>
		// Token: 0x06002AD4 RID: 10964
		[Token(Token = "0x6002AD4")]
		[Address(Slot = "0")]
		bool ContainsKey(TKey key);

		/// <summary>Gets the value that is associated with the specified key.</summary>
		/// <param name="key">The key to locate.</param>
		/// <param name="value">When this method returns, the value associated with the specified key, if the key is found; otherwise, the default value for the type of the <paramref name="value" /> parameter. This parameter is passed uninitialized.</param>
		/// <returns>
		///   <see langword="true" /> if the object that implements the <see cref="T:System.Collections.Generic.IReadOnlyDictionary`2" /> interface contains an element that has the specified key; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is <see langword="null" />.</exception>
		// Token: 0x06002AD5 RID: 10965
		[Token(Token = "0x6002AD5")]
		[Address(Slot = "1")]
		bool TryGetValue(TKey key, out TValue value);

		/// <summary>Gets the element that has the specified key in the read-only dictionary.</summary>
		/// <param name="key">The key to locate.</param>
		/// <returns>The element that has the specified key in the read-only dictionary.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Collections.Generic.KeyNotFoundException">The property is retrieved and <paramref name="key" /> is not found.</exception>
		// Token: 0x17000690 RID: 1680
		// (get) Token: 0x06002AD6 RID: 10966
		[Token(Token = "0x17000690")]
		TValue Item { [Token(Token = "0x6002AD6")] [Address(Slot = "2")] get; }

		/// <summary>Gets an enumerable collection that contains the keys in the read-only dictionary.</summary>
		/// <returns>An enumerable collection that contains the keys in the read-only dictionary.</returns>
		// Token: 0x17000691 RID: 1681
		// (get) Token: 0x06002AD7 RID: 10967
		[Token(Token = "0x17000691")]
		IEnumerable<TKey> Keys { [Token(Token = "0x6002AD7")] [Address(Slot = "3")] get; }

		/// <summary>Gets an enumerable collection that contains the values in the read-only dictionary.</summary>
		/// <returns>An enumerable collection that contains the values in the read-only dictionary.</returns>
		// Token: 0x17000692 RID: 1682
		// (get) Token: 0x06002AD8 RID: 10968
		[Token(Token = "0x17000692")]
		IEnumerable<TValue> Values { [Token(Token = "0x6002AD8")] [Address(Slot = "4")] get; }
	}
}
