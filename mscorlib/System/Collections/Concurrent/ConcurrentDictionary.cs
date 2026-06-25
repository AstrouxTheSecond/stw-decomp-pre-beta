using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Collections.Concurrent
{
	/// <summary>Represents a thread-safe collection of key/value pairs that can be accessed by multiple threads concurrently.</summary>
	/// <typeparam name="TKey">The type of the keys in the dictionary.</typeparam>
	/// <typeparam name="TValue">The type of the values in the dictionary.</typeparam>
	// Token: 0x0200057E RID: 1406
	[Token(Token = "0x200057E")]
	[Attribute(Name = "DebuggerDisplayAttribute", RVA = "0x328A0", Offset = "0x31CA0")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x328A0", Offset = "0x31CA0")]
	[DebuggerTypeProxy(typeof(IDictionaryDebugView<, >))]
	[Serializable]
	public class ConcurrentDictionary<TKey, TValue> : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, IDictionary, ICollection, IReadOnlyDictionary<TKey, TValue>, IReadOnlyCollection<KeyValuePair<TKey, TValue>>
	{
		// Token: 0x0600297B RID: 10619 RVA: 0x000162C0 File Offset: 0x000144C0
		[Token(Token = "0x600297B")]
		[Address(RVA = "0xE7B640", Offset = "0xE7AA40", VA = "0x10E7B640")]
		private static bool IsValueWriteAtomic()
		{
			return default(bool);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.Concurrent.ConcurrentDictionary`2" /> class that is empty, has the default concurrency level, has the default initial capacity, and uses the default comparer for the key type.</summary>
		// Token: 0x0600297C RID: 10620 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600297C")]
		[Address(RVA = "0xE84A90", Offset = "0xE83E90", VA = "0x10E84A90")]
		public ConcurrentDictionary()
		{
		}

		// Token: 0x0600297D RID: 10621 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600297D")]
		[Address(RVA = "0xE84F60", Offset = "0xE84360", VA = "0x10E84F60")]
		internal ConcurrentDictionary(int concurrencyLevel, int capacity, bool growLockArray, IEqualityComparer<TKey> comparer)
		{
		}

		/// <summary>Attempts to add the specified key and value to the <see cref="T:System.Collections.Concurrent.ConcurrentDictionary`2" />.</summary>
		/// <param name="key">The key of the element to add.</param>
		/// <param name="value">The value of the element to add. The value can be  <see langword="null" /> for reference types.</param>
		/// <returns>
		///   <see langword="true" /> if the key/value pair was added to the <see cref="T:System.Collections.Concurrent.ConcurrentDictionary`2" /> successfully; <see langword="false" /> if the key already exists.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is  <see langword="null" />.</exception>
		/// <exception cref="T:System.OverflowException">The dictionary already contains the maximum number of elements (<see cref="F:System.Int32.MaxValue" />).</exception>
		// Token: 0x0600297E RID: 10622 RVA: 0x000162D8 File Offset: 0x000144D8
		[Token(Token = "0x600297E")]
		[Address(RVA = "0xE83400", Offset = "0xE82800", VA = "0x10E83400")]
		public bool TryAdd(TKey key, TValue value)
		{
			return default(bool);
		}

		/// <summary>Determines whether the <see cref="T:System.Collections.Concurrent.ConcurrentDictionary`2" /> contains the specified key.</summary>
		/// <param name="key">The key to locate in the <see cref="T:System.Collections.Concurrent.ConcurrentDictionary`2" />.</param>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Collections.Concurrent.ConcurrentDictionary`2" /> contains an element with the specified key; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is <see langword="null" />.</exception>
		// Token: 0x0600297F RID: 10623 RVA: 0x000162F0 File Offset: 0x000144F0
		[Token(Token = "0x600297F")]
		[Address(RVA = "0xE76470", Offset = "0xE75870", VA = "0x10E76470", Slot = "34")]
		public bool ContainsKey(TKey key)
		{
			return default(bool);
		}

		/// <summary>Attempts to remove and return the value that has the specified key from the <see cref="T:System.Collections.Concurrent.ConcurrentDictionary`2" />.</summary>
		/// <param name="key">The key of the element to remove and return.</param>
		/// <param name="value">When this method returns, contains the object removed from the <see cref="T:System.Collections.Concurrent.ConcurrentDictionary`2" />, or the default value of  the <see langword="TValue" /> type if <paramref name="key" /> does not exist.</param>
		/// <returns>
		///   <see langword="true" /> if the object was removed successfully; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is  <see langword="null" />.</exception>
		// Token: 0x06002980 RID: 10624 RVA: 0x00016308 File Offset: 0x00014508
		[Token(Token = "0x6002980")]
		[Address(RVA = "0xE84890", Offset = "0xE83C90", VA = "0x10E84890")]
		public bool TryRemove(TKey key, out TValue value)
		{
			return default(bool);
		}

		// Token: 0x06002981 RID: 10625 RVA: 0x00016320 File Offset: 0x00014520
		[Token(Token = "0x6002981")]
		[Address(RVA = "0xE84460", Offset = "0xE83860", VA = "0x10E84460")]
		private bool TryRemoveInternal(TKey key, out TValue value, bool matchValue, TValue oldValue)
		{
			return default(bool);
		}

		/// <summary>Attempts to get the value associated with the specified key from the <see cref="T:System.Collections.Concurrent.ConcurrentDictionary`2" />.</summary>
		/// <param name="key">The key of the value to get.</param>
		/// <param name="value">When this method returns, contains the object from the <see cref="T:System.Collections.Concurrent.ConcurrentDictionary`2" /> that has the specified key, or the default value of the type if the operation failed.</param>
		/// <returns>
		///   <see langword="true" /> if the key was found in the <see cref="T:System.Collections.Concurrent.ConcurrentDictionary`2" />; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is  <see langword="null" />.</exception>
		// Token: 0x06002982 RID: 10626 RVA: 0x00016338 File Offset: 0x00014538
		[Token(Token = "0x6002982")]
		[Address(RVA = "0xE83990", Offset = "0xE82D90", VA = "0x10E83990", Slot = "35")]
		public bool TryGetValue(TKey key, out TValue value)
		{
			return default(bool);
		}

		// Token: 0x06002983 RID: 10627 RVA: 0x00016350 File Offset: 0x00014550
		[Token(Token = "0x6002983")]
		[Address(RVA = "0xE83830", Offset = "0xE82C30", VA = "0x10E83830")]
		private bool TryGetValueInternal(TKey key, int hashcode, out TValue value)
		{
			return default(bool);
		}

		/// <summary>Removes all keys and values from the <see cref="T:System.Collections.Concurrent.ConcurrentDictionary`2" />.</summary>
		// Token: 0x06002984 RID: 10628 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002984")]
		[Address(RVA = "0xE76050", Offset = "0xE75450", VA = "0x10E76050", Slot = "27")]
		public void Clear()
		{
		}

		// Token: 0x06002985 RID: 10629 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002985")]
		[Address(RVA = "0xE7C2B0", Offset = "0xE7B6B0", VA = "0x10E7C2B0", Slot = "17")]
		void ICollection<KeyValuePair<!0, !1>>.CopyTo(KeyValuePair<TKey, TValue>[] array, int index)
		{
		}

		/// <summary>Copies the key and value pairs stored in the <see cref="T:System.Collections.Concurrent.ConcurrentDictionary`2" /> to a new array.</summary>
		/// <returns>A new array containing a snapshot of key and value pairs copied from the <see cref="T:System.Collections.Concurrent.ConcurrentDictionary`2" />.</returns>
		// Token: 0x06002986 RID: 10630 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002986")]
		[Address(RVA = "0xE80FC0", Offset = "0xE803C0", VA = "0x10E80FC0")]
		public KeyValuePair<TKey, TValue>[] ToArray()
		{
			return null;
		}

		// Token: 0x06002987 RID: 10631 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002987")]
		[Address(RVA = "0xE76F80", Offset = "0xE76380", VA = "0x10E76F80")]
		private void CopyToPairs(KeyValuePair<TKey, TValue>[] array, int index)
		{
		}

		// Token: 0x06002988 RID: 10632 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002988")]
		[Address(RVA = "0xE767C0", Offset = "0xE75BC0", VA = "0x10E767C0")]
		private void CopyToEntries(DictionaryEntry[] array, int index)
		{
		}

		// Token: 0x06002989 RID: 10633 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002989")]
		[Address(RVA = "0xE76AD0", Offset = "0xE75ED0", VA = "0x10E76AD0")]
		private void CopyToObjects(object[] array, int index)
		{
		}

		/// <summary>Returns an enumerator that iterates through the <see cref="T:System.Collections.Concurrent.ConcurrentDictionary`2" />.</summary>
		/// <returns>An enumerator for the <see cref="T:System.Collections.Concurrent.ConcurrentDictionary`2" />.</returns>
		// Token: 0x0600298A RID: 10634 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600298A")]
		[Address(RVA = "0xE77300", Offset = "0xE76700", VA = "0x10E77300", Slot = "19")]
		public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
		{
			return null;
		}

		// Token: 0x0600298B RID: 10635 RVA: 0x00016368 File Offset: 0x00014568
		[Token(Token = "0x600298B")]
		[Address(RVA = "0xE82CE0", Offset = "0xE820E0", VA = "0x10E82CE0")]
		private bool TryAddInternal(TKey key, int hashcode, TValue value, bool updateIfExists, bool acquireLock, out TValue resultingValue)
		{
			return default(bool);
		}

		/// <summary>Gets or sets the value associated with the specified key.</summary>
		/// <param name="key">The key of the value to get or set.</param>
		/// <returns>The value of the key/value pair at the specified index.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is  <see langword="null" />.</exception>
		/// <exception cref="T:System.Collections.Generic.KeyNotFoundException">The property is retrieved and <paramref name="key" /> does not exist in the collection.</exception>
		// Token: 0x1700064B RID: 1611
		// (get) Token: 0x0600298C RID: 10636 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x0600298D RID: 10637 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700064B")]
		public TValue Item
		{
			[Token(Token = "0x600298C")]
			[Address(RVA = "0xE858F0", Offset = "0xE84CF0", VA = "0x10E858F0", Slot = "36")]
			get
			{
				return null;
			}
			[Token(Token = "0x600298D")]
			[Address(RVA = "0xE85B10", Offset = "0xE84F10", VA = "0x10E85B10", Slot = "5")]
			set
			{
			}
		}

		// Token: 0x0600298E RID: 10638 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600298E")]
		[Address(RVA = "0xE80700", Offset = "0xE7FB00", VA = "0x10E80700")]
		private static void ThrowKeyNotFoundException()
		{
		}

		// Token: 0x0600298F RID: 10639 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600298F")]
		[Address(RVA = "0xE80890", Offset = "0xE7FC90", VA = "0x10E80890")]
		private static void ThrowKeyNullException()
		{
		}

		/// <summary>Gets the number of key/value pairs contained in the <see cref="T:System.Collections.Concurrent.ConcurrentDictionary`2" />.</summary>
		/// <returns>The number of key/value pairs contained in the <see cref="T:System.Collections.Concurrent.ConcurrentDictionary`2" />.</returns>
		/// <exception cref="T:System.OverflowException">The dictionary already contains the maximum number of elements (<see cref="F:System.Int32.MaxValue" />).</exception>
		// Token: 0x1700064C RID: 1612
		// (get) Token: 0x06002990 RID: 10640 RVA: 0x00016380 File Offset: 0x00014580
		[Token(Token = "0x1700064C")]
		public int Count
		{
			[Token(Token = "0x6002990")]
			[Address(RVA = "0xE85590", Offset = "0xE84990", VA = "0x10E85590", Slot = "39")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06002991 RID: 10641 RVA: 0x00016398 File Offset: 0x00014598
		[Token(Token = "0x6002991")]
		[Address(RVA = "0xE771A0", Offset = "0xE765A0", VA = "0x10E771A0")]
		private int GetCountInternal()
		{
			return 0;
		}

		/// <summary>Adds a key/value pair to the <see cref="T:System.Collections.Concurrent.ConcurrentDictionary`2" /> by using the specified function if the key does not already exist. Returns the new value, or the existing value if the key exists.</summary>
		/// <param name="key">The key of the element to add.</param>
		/// <param name="valueFactory">The function used to generate a value for the key.</param>
		/// <returns>The value for the key. This will be either the existing value for the key if the key is already in the dictionary, or the new value if the key was not in the dictionary.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> or <paramref name="valueFactory" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.OverflowException">The dictionary already contains the maximum number of elements (<see cref="F:System.Int32.MaxValue" />).</exception>
		// Token: 0x06002992 RID: 10642 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002992")]
		[Address(RVA = "0xE78430", Offset = "0xE77830", VA = "0x10E78430")]
		public TValue GetOrAdd(TKey key, Func<TKey, TValue> valueFactory)
		{
			return null;
		}

		/// <summary>Gets a value that indicates whether the <see cref="T:System.Collections.Concurrent.ConcurrentDictionary`2" /> is empty.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Collections.Concurrent.ConcurrentDictionary`2" /> is empty; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700064D RID: 1613
		// (get) Token: 0x06002993 RID: 10643 RVA: 0x000163B0 File Offset: 0x000145B0
		[Token(Token = "0x1700064D")]
		public bool IsEmpty
		{
			[Token(Token = "0x6002993")]
			[Address(RVA = "0xE85690", Offset = "0xE84A90", VA = "0x10E85690")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06002994 RID: 10644 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002994")]
		[Address(RVA = "0xE7C970", Offset = "0xE7BD70", VA = "0x10E7C970", Slot = "9")]
		void IDictionary<!0, !1>.Add(TKey key, TValue value)
		{
		}

		// Token: 0x06002995 RID: 10645 RVA: 0x000163C8 File Offset: 0x000145C8
		[Token(Token = "0x6002995")]
		[Address(RVA = "0xE7CCB0", Offset = "0xE7C0B0", VA = "0x10E7CCB0", Slot = "10")]
		bool IDictionary<!0, !1>.Remove(TKey key)
		{
			return default(bool);
		}

		/// <summary>Gets a collection containing the keys in the <see cref="T:System.Collections.Generic.Dictionary`2" />.</summary>
		/// <returns>A collection of keys in the <see cref="T:System.Collections.Generic.Dictionary`2" />.</returns>
		// Token: 0x1700064E RID: 1614
		// (get) Token: 0x06002996 RID: 10646 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700064E")]
		public ICollection<TKey> Keys
		{
			[Token(Token = "0x6002996")]
			[Address(RVA = "0xE7CCF0", Offset = "0xE7C0F0", VA = "0x10E7CCF0", Slot = "6")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700064F RID: 1615
		// (get) Token: 0x06002997 RID: 10647 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700064F")]
		IEnumerable<TKey> IReadOnlyDictionary<!0, !1>.Keys
		{
			[Token(Token = "0x6002997")]
			[Address(RVA = "0xE7CCF0", Offset = "0xE7C0F0", VA = "0x10E7CCF0", Slot = "37")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets a collection that contains the values in the <see cref="T:System.Collections.Generic.Dictionary`2" />.</summary>
		/// <returns>A collection that contains the values in the <see cref="T:System.Collections.Generic.Dictionary`2" />.</returns>
		// Token: 0x17000650 RID: 1616
		// (get) Token: 0x06002998 RID: 10648 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000650")]
		public ICollection<TValue> Values
		{
			[Token(Token = "0x6002998")]
			[Address(RVA = "0xE7CD20", Offset = "0xE7C120", VA = "0x10E7CD20", Slot = "7")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000651 RID: 1617
		// (get) Token: 0x06002999 RID: 10649 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000651")]
		IEnumerable<TValue> IReadOnlyDictionary<!0, !1>.Values
		{
			[Token(Token = "0x6002999")]
			[Address(RVA = "0xE7CD20", Offset = "0xE7C120", VA = "0x10E7CD20", Slot = "38")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600299A RID: 10650 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600299A")]
		[Address(RVA = "0xE7B970", Offset = "0xE7AD70", VA = "0x10E7B970", Slot = "14")]
		void ICollection<KeyValuePair<!0, !1>>.Add(KeyValuePair<TKey, TValue> keyValuePair)
		{
		}

		// Token: 0x0600299B RID: 10651 RVA: 0x000163E0 File Offset: 0x000145E0
		[Token(Token = "0x600299B")]
		[Address(RVA = "0xE7BA70", Offset = "0xE7AE70", VA = "0x10E7BA70", Slot = "16")]
		bool ICollection<KeyValuePair<!0, !1>>.Contains(KeyValuePair<TKey, TValue> keyValuePair)
		{
			return default(bool);
		}

		// Token: 0x17000652 RID: 1618
		// (get) Token: 0x0600299C RID: 10652 RVA: 0x000163F8 File Offset: 0x000145F8
		[Token(Token = "0x17000652")]
		bool ICollection<KeyValuePair<!0, !1>>.IsReadOnly
		{
			[Token(Token = "0x600299C")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "13")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x0600299D RID: 10653 RVA: 0x00016410 File Offset: 0x00014610
		[Token(Token = "0x600299D")]
		[Address(RVA = "0xE7C790", Offset = "0xE7BB90", VA = "0x10E7C790", Slot = "18")]
		bool ICollection<KeyValuePair<!0, !1>>.Remove(KeyValuePair<TKey, TValue> keyValuePair)
		{
			return default(bool);
		}

		/// <summary>Returns an enumerator that iterates through the <see cref="T:System.Collections.Concurrent.ConcurrentDictionary`2" />.</summary>
		/// <returns>An enumerator for the <see cref="T:System.Collections.Concurrent.ConcurrentDictionary`2" />.</returns>
		// Token: 0x0600299E RID: 10654 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600299E")]
		[Address(RVA = "0xE805E0", Offset = "0xE7F9E0", VA = "0x10E805E0", Slot = "20")]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		/// <summary>Adds the specified key and value to the dictionary.</summary>
		/// <param name="key">The object to use as the key.</param>
		/// <param name="value">The object to use as the value.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="key" /> is of a type that is not assignable to the key type  of the <see cref="T:System.Collections.Generic.Dictionary`2" />.  
		/// -or-  
		/// <paramref name="value" /> is of a type that is not assignable to the type of values in the <see cref="T:System.Collections.Generic.Dictionary`2" />.  
		/// -or-  
		/// A value with the same key already exists in the <see cref="T:System.Collections.Generic.Dictionary`2" />.</exception>
		/// <exception cref="T:System.OverflowException">The dictionary already contains the maximum number of elements (<see cref="F:System.Int32.MaxValue" />).</exception>
		// Token: 0x0600299F RID: 10655 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600299F")]
		[Address(RVA = "0xE7E6F0", Offset = "0xE7DAF0", VA = "0x10E7E6F0", Slot = "26")]
		void IDictionary.Add(object key, object value)
		{
		}

		/// <summary>Gets a value that indicates the <see cref="T:System.Collections.Generic.IDictionary`2" /> contains an element with the specified key.</summary>
		/// <param name="key">The key to locate in the <see cref="T:System.Collections.Generic.IDictionary`2" />.</param>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Collections.Generic.IDictionary`2" /> contains an element with the specified key; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is <see langword="null" />.</exception>
		// Token: 0x060029A0 RID: 10656 RVA: 0x00016428 File Offset: 0x00014628
		[Token(Token = "0x60029A0")]
		[Address(RVA = "0xE7EE20", Offset = "0xE7E220", VA = "0x10E7EE20", Slot = "25")]
		bool IDictionary.Contains(object key)
		{
			return default(bool);
		}

		/// <summary>Provides a <see cref="T:System.Collections.IDictionaryEnumerator" /> for the <see cref="T:System.Collections.Generic.IDictionary`2" />.</summary>
		/// <returns>A <see cref="T:System.Collections.IDictionaryEnumerator" /> for the <see cref="T:System.Collections.Generic.IDictionary`2" />.</returns>
		// Token: 0x060029A1 RID: 10657 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60029A1")]
		[Address(RVA = "0xE7F060", Offset = "0xE7E460", VA = "0x10E7F060", Slot = "29")]
		IDictionaryEnumerator IDictionary.GetEnumerator()
		{
			return null;
		}

		/// <summary>Gets a value that indicates whether the <see cref="T:System.Collections.Generic.IDictionary`2" /> is read-only.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Collections.Generic.IDictionary`2" /> is read-only; otherwise, <see langword="false" />. For <see cref="T:System.Collections.Concurrent.ConcurrentDictionary`2" />, this property always returns <see langword="false" />.</returns>
		// Token: 0x17000653 RID: 1619
		// (get) Token: 0x060029A2 RID: 10658 RVA: 0x00016440 File Offset: 0x00014640
		[Token(Token = "0x17000653")]
		bool IDictionary.IsReadOnly
		{
			[Token(Token = "0x60029A2")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "28")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets an <see cref="T:System.Collections.ICollection" /> that contains the keys of the  <see cref="T:System.Collections.Generic.IDictionary`2" />.</summary>
		/// <returns>An interface that contains the keys of the <see cref="T:System.Collections.Generic.IDictionary`2" />.</returns>
		// Token: 0x17000654 RID: 1620
		// (get) Token: 0x060029A3 RID: 10659 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000654")]
		ICollection IDictionary.Keys
		{
			[Token(Token = "0x60029A3")]
			[Address(RVA = "0xE7CCF0", Offset = "0xE7C0F0", VA = "0x10E7CCF0", Slot = "23")]
			get
			{
				return null;
			}
		}

		/// <summary>Removes the element with the specified key from the <see cref="T:System.Collections.IDictionary" />.</summary>
		/// <param name="key">The key of the element to remove.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is <see langword="null" />.</exception>
		// Token: 0x060029A4 RID: 10660 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60029A4")]
		[Address(RVA = "0xE7F440", Offset = "0xE7E840", VA = "0x10E7F440", Slot = "30")]
		void IDictionary.Remove(object key)
		{
		}

		/// <summary>Gets an <see cref="T:System.Collections.ICollection" /> that contains the values in the <see cref="T:System.Collections.IDictionary" />.</summary>
		/// <returns>An interface that contains the values in the <see cref="T:System.Collections.IDictionary" />.</returns>
		// Token: 0x17000655 RID: 1621
		// (get) Token: 0x060029A5 RID: 10661 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000655")]
		ICollection IDictionary.Values
		{
			[Token(Token = "0x60029A5")]
			[Address(RVA = "0xE7CD20", Offset = "0xE7C120", VA = "0x10E7CD20", Slot = "24")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the value associated with the specified key.</summary>
		/// <param name="key">The key of the value to get or set.</param>
		/// <returns>The value associated with the specified key, or  <see langword="null" /> if <paramref name="key" /> is not in the dictionary or <paramref name="key" /> is of a type that is not assignable to the key type of the <see cref="T:System.Collections.Concurrent.ConcurrentDictionary`2" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is  <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">A value is being assigned, and <paramref name="key" /> is of a type that is not assignable to the key type or the value type of the <see cref="T:System.Collections.Concurrent.ConcurrentDictionary`2" />.</exception>
		// Token: 0x17000656 RID: 1622
		// (get) Token: 0x060029A6 RID: 10662 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x060029A7 RID: 10663 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000656")]
		object IDictionary.Item
		{
			[Token(Token = "0x60029A6")]
			[Address(RVA = "0xE7F6A0", Offset = "0xE7EAA0", VA = "0x10E7F6A0", Slot = "21")]
			get
			{
				return null;
			}
			[Token(Token = "0x60029A7")]
			[Address(RVA = "0xE7FFD0", Offset = "0xE7F3D0", VA = "0x10E7FFD0", Slot = "22")]
			set
			{
			}
		}

		/// <summary>Copies the elements of the <see cref="T:System.Collections.ICollection" /> to an array, starting at the specified array index.</summary>
		/// <param name="array">The one-dimensional array that is the destination of the elements copied from the <see cref="T:System.Collections.ICollection" />. The array must have zero-based indexing.</param>
		/// <param name="index">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than 0.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="index" /> is equal to or greater than the length of the <paramref name="array" />.  
		/// -or-  
		/// The number of elements in the source <see cref="T:System.Collections.ICollection" /> is greater than the available space from <paramref name="index" /> to the end of the destination <paramref name="array" />.</exception>
		// Token: 0x060029A8 RID: 10664 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60029A8")]
		[Address(RVA = "0xE7D090", Offset = "0xE7C490", VA = "0x10E7D090", Slot = "31")]
		void ICollection.CopyTo(Array array, int index)
		{
		}

		/// <summary>Gets an object that can be used to synchronize access to the <see cref="T:System.Collections.ICollection" />. This property is not supported.</summary>
		/// <returns>Always returns null.</returns>
		/// <exception cref="T:System.NotSupportedException">This property is not supported.</exception>
		// Token: 0x17000657 RID: 1623
		// (get) Token: 0x060029A9 RID: 10665 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000657")]
		object ICollection.SyncRoot
		{
			[Token(Token = "0x60029A9")]
			[Address(RVA = "0xE7DDE0", Offset = "0xE7D1E0", VA = "0x10E7DDE0", Slot = "33")]
			get
			{
				return null;
			}
		}

		// Token: 0x060029AA RID: 10666 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60029AA")]
		[Address(RVA = "0xE79880", Offset = "0xE78C80", VA = "0x10E79880")]
		private void GrowTable(ConcurrentDictionary<TKey, TValue>.Tables tables)
		{
		}

		// Token: 0x060029AB RID: 10667 RVA: 0x00016458 File Offset: 0x00014658
		[Token(Token = "0x60029AB")]
		[Address(RVA = "0xE77180", Offset = "0xE76580", VA = "0x10E77180")]
		private static int GetBucket(int hashcode, int bucketCount)
		{
			return 0;
		}

		// Token: 0x060029AC RID: 10668 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60029AC")]
		[Address(RVA = "0xE77150", Offset = "0xE76550", VA = "0x10E77150")]
		private static void GetBucketAndLockNo(int hashcode, out int bucketNo, out int lockNo, int bucketCount, int lockCount)
		{
		}

		// Token: 0x17000658 RID: 1624
		// (get) Token: 0x060029AD RID: 10669 RVA: 0x00016470 File Offset: 0x00014670
		[Token(Token = "0x17000658")]
		private static int DefaultConcurrencyLevel
		{
			[Token(Token = "0x60029AD")]
			[Address(RVA = "0xE85680", Offset = "0xE84A80", VA = "0x10E85680")]
			get
			{
				return 0;
			}
		}

		// Token: 0x060029AE RID: 10670 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60029AE")]
		[Address(RVA = "0xE755E0", Offset = "0xE749E0", VA = "0x10E755E0")]
		private void AcquireAllLocks(ref int locksAcquired)
		{
		}

		// Token: 0x060029AF RID: 10671 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60029AF")]
		[Address(RVA = "0xE75910", Offset = "0xE74D10", VA = "0x10E75910")]
		private void AcquireLocks(int fromInclusive, int toExclusive, ref int locksAcquired)
		{
		}

		// Token: 0x060029B0 RID: 10672 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60029B0")]
		[Address(RVA = "0xE7B910", Offset = "0xE7AD10", VA = "0x10E7B910")]
		private void ReleaseLocks(int fromInclusive, int toExclusive)
		{
		}

		// Token: 0x060029B1 RID: 10673 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60029B1")]
		[Address(RVA = "0xE77D40", Offset = "0xE77140", VA = "0x10E77D40")]
		private ReadOnlyCollection<TKey> GetKeys()
		{
			return null;
		}

		// Token: 0x060029B2 RID: 10674 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60029B2")]
		[Address(RVA = "0xE78CE0", Offset = "0xE780E0", VA = "0x10E78CE0")]
		private ReadOnlyCollection<TValue> GetValues()
		{
			return null;
		}

		// Token: 0x060029B3 RID: 10675 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60029B3")]
		[Address(RVA = "0xE84A00", Offset = "0xE83E00", VA = "0x10E84A00")]
		static ConcurrentDictionary()
		{
		}

		// Token: 0x040017C5 RID: 6085
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40017C5")]
		private ConcurrentDictionary<TKey, TValue>.Tables _tables;

		// Token: 0x040017C6 RID: 6086
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40017C6")]
		private IEqualityComparer<TKey> _comparer;

		// Token: 0x040017C7 RID: 6087
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40017C7")]
		private readonly bool _growLockArray;

		// Token: 0x040017C8 RID: 6088
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40017C8")]
		private int _budget;

		// Token: 0x040017C9 RID: 6089
		[Token(Token = "0x40017C9")]
		private const int DefaultCapacity = 31;

		// Token: 0x040017CA RID: 6090
		[Token(Token = "0x40017CA")]
		private const int MaxLockNumber = 1024;

		// Token: 0x040017CB RID: 6091
		[Token(Token = "0x40017CB")]
		private static readonly bool s_isValueWriteAtomic;

		// Token: 0x0200057F RID: 1407
		[Token(Token = "0x200057F")]
		private sealed class Tables
		{
			// Token: 0x060029B4 RID: 10676 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60029B4")]
			[Address(RVA = "0xE86B30", Offset = "0xE85F30", VA = "0x10E86B30")]
			internal Tables(ConcurrentDictionary<TKey, TValue>.Node[] buckets, object[] locks, int[] countPerLock)
			{
			}

			// Token: 0x040017CC RID: 6092
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40017CC")]
			internal readonly ConcurrentDictionary<TKey, TValue>.Node[] _buckets;

			// Token: 0x040017CD RID: 6093
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40017CD")]
			internal readonly object[] _locks;

			// Token: 0x040017CE RID: 6094
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40017CE")]
			internal int[] _countPerLock;
		}

		// Token: 0x02000580 RID: 1408
		[Token(Token = "0x2000580")]
		[Serializable]
		private sealed class Node
		{
			// Token: 0x060029B5 RID: 10677 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60029B5")]
			[Address(RVA = "0xE86AE0", Offset = "0xE85EE0", VA = "0x10E86AE0")]
			internal Node(TKey key, TValue value, int hashcode, ConcurrentDictionary<TKey, TValue>.Node next)
			{
			}

			// Token: 0x040017CF RID: 6095
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40017CF")]
			internal readonly TKey _key;

			// Token: 0x040017D0 RID: 6096
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40017D0")]
			internal TValue _value;

			// Token: 0x040017D1 RID: 6097
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40017D1")]
			internal ConcurrentDictionary<TKey, TValue>.Node _next;

			// Token: 0x040017D2 RID: 6098
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40017D2")]
			internal readonly int _hashcode;
		}

		// Token: 0x02000581 RID: 1409
		[Token(Token = "0x2000581")]
		[Serializable]
		private sealed class DictionaryEnumerator : IDictionaryEnumerator, IEnumerator
		{
			// Token: 0x060029B6 RID: 10678 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60029B6")]
			[Address(RVA = "0xE86050", Offset = "0xE85450", VA = "0x10E86050")]
			internal DictionaryEnumerator(ConcurrentDictionary<TKey, TValue> dictionary)
			{
			}

			// Token: 0x17000659 RID: 1625
			// (get) Token: 0x060029B7 RID: 10679 RVA: 0x00016488 File Offset: 0x00014688
			[Token(Token = "0x17000659")]
			public DictionaryEntry Entry
			{
				[Token(Token = "0x60029B7")]
				[Address(RVA = "0xE86270", Offset = "0xE85670", VA = "0x10E86270", Slot = "6")]
				get
				{
					return default(DictionaryEntry);
				}
			}

			// Token: 0x1700065A RID: 1626
			// (get) Token: 0x060029B8 RID: 10680 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x1700065A")]
			public object Key
			{
				[Token(Token = "0x60029B8")]
				[Address(RVA = "0xE86830", Offset = "0xE85C30", VA = "0x10E86830", Slot = "4")]
				get
				{
					return null;
				}
			}

			// Token: 0x1700065B RID: 1627
			// (get) Token: 0x060029B9 RID: 10681 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x1700065B")]
			public object Value
			{
				[Token(Token = "0x60029B9")]
				[Address(RVA = "0xE86910", Offset = "0xE85D10", VA = "0x10E86910", Slot = "5")]
				get
				{
					return null;
				}
			}

			// Token: 0x1700065C RID: 1628
			// (get) Token: 0x060029BA RID: 10682 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x1700065C")]
			public object Current
			{
				[Token(Token = "0x60029BA")]
				[Address(RVA = "0xE86150", Offset = "0xE85550", VA = "0x10E86150", Slot = "8")]
				get
				{
					return null;
				}
			}

			// Token: 0x060029BB RID: 10683 RVA: 0x000164A0 File Offset: 0x000146A0
			[Token(Token = "0x60029BB")]
			[Address(RVA = "0xE85E10", Offset = "0xE85210", VA = "0x10E85E10", Slot = "7")]
			public bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x060029BC RID: 10684 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60029BC")]
			[Address(RVA = "0xE85F50", Offset = "0xE85350", VA = "0x10E85F50", Slot = "9")]
			public void Reset()
			{
			}

			// Token: 0x040017D3 RID: 6099
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40017D3")]
			private IEnumerator<KeyValuePair<TKey, TValue>> _enumerator;
		}

		// Token: 0x02000582 RID: 1410
		[Token(Token = "0x2000582")]
		[CompilerGenerated]
		private sealed class <GetEnumerator>d__32 : IEnumerator<KeyValuePair<TKey, TValue>>, IDisposable, IEnumerator
		{
			// Token: 0x060029BD RID: 10685 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60029BD")]
			[Address(RVA = "0x3B9630", Offset = "0x3B8A30", VA = "0x103B9630")]
			[DebuggerHidden]
			public <GetEnumerator>d__32(int <>1__state)
			{
			}

			// Token: 0x060029BE RID: 10686 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60029BE")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			// Token: 0x060029BF RID: 10687 RVA: 0x000164B8 File Offset: 0x000146B8
			[Token(Token = "0x60029BF")]
			[Address(RVA = "0x3B9360", Offset = "0x3B8760", VA = "0x103B9360", Slot = "6")]
			private bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x1700065D RID: 1629
			// (get) Token: 0x060029C0 RID: 10688 RVA: 0x000164D0 File Offset: 0x000146D0
			[Token(Token = "0x1700065D")]
			KeyValuePair<TKey, TValue> IEnumerator<KeyValuePair<!0, !1>>.Current
			{
				[Token(Token = "0x60029C0")]
				[Address(RVA = "0x3B9460", Offset = "0x3B8860", VA = "0x103B9460", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return default(KeyValuePair<TKey, TValue>);
				}
			}

			// Token: 0x060029C1 RID: 10689 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60029C1")]
			[Address(RVA = "0x3B9540", Offset = "0x3B8940", VA = "0x103B9540", Slot = "8")]
			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			// Token: 0x1700065E RID: 1630
			// (get) Token: 0x060029C2 RID: 10690 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x1700065E")]
			object IEnumerator.Current
			{
				[Token(Token = "0x60029C2")]
				[Address(RVA = "0x3B9590", Offset = "0x3B8990", VA = "0x103B9590", Slot = "7")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x040017D4 RID: 6100
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40017D4")]
			private int <>1__state;

			// Token: 0x040017D5 RID: 6101
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40017D5")]
			private KeyValuePair<TKey, TValue> <>2__current;

			// Token: 0x040017D6 RID: 6102
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40017D6")]
			public ConcurrentDictionary<TKey, TValue> <>4__this;

			// Token: 0x040017D7 RID: 6103
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40017D7")]
			private ConcurrentDictionary<TKey, TValue>.Node[] <buckets>5__1;

			// Token: 0x040017D8 RID: 6104
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40017D8")]
			private ConcurrentDictionary<TKey, TValue>.Node <current>5__2;

			// Token: 0x040017D9 RID: 6105
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40017D9")]
			private int <i>5__3;
		}
	}
}
