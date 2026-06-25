using System;
using System.Collections.Generic;
using System.Diagnostics;
using Cpp2IlInjected;

namespace System.Collections.ObjectModel
{
	/// <summary>Provides the abstract base class for a collection whose keys are embedded in the values.</summary>
	/// <typeparam name="TKey">The type of keys in the collection.</typeparam>
	/// <typeparam name="TItem">The type of items in the collection.</typeparam>
	// Token: 0x0200057A RID: 1402
	[Token(Token = "0x200057A")]
	[DebuggerTypeProxy(typeof(Mscorlib_KeyedCollectionDebugView<, >))]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x31200", Offset = "0x30600")]
	[Attribute(Name = "DebuggerDisplayAttribute", RVA = "0x31200", Offset = "0x30600")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x31200", Offset = "0x30600")]
	[Serializable]
	public abstract class KeyedCollection<TKey, TItem> : Collection<TItem>
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.ObjectModel.KeyedCollection`2" /> class that uses the default equality comparer.</summary>
		// Token: 0x0600294C RID: 10572 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600294C")]
		[Address(RVA = "0xAE4950", Offset = "0xAE3D50", VA = "0x10AE4950")]
		protected KeyedCollection()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.ObjectModel.KeyedCollection`2" /> class that uses the specified equality comparer.</summary>
		/// <param name="comparer">The implementation of the <see cref="T:System.Collections.Generic.IEqualityComparer`1" /> generic interface to use when comparing keys, or <see langword="null" /> to use the default equality comparer for the type of the key, obtained from <see cref="P:System.Collections.Generic.EqualityComparer`1.Default" />.</param>
		// Token: 0x0600294D RID: 10573 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600294D")]
		[Address(RVA = "0x95D180", Offset = "0x95C580", VA = "0x1095D180")]
		protected KeyedCollection(IEqualityComparer<TKey> comparer)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.ObjectModel.KeyedCollection`2" /> class that uses the specified equality comparer and creates a lookup dictionary when the specified threshold is exceeded.</summary>
		/// <param name="comparer">The implementation of the <see cref="T:System.Collections.Generic.IEqualityComparer`1" /> generic interface to use when comparing keys, or <see langword="null" /> to use the default equality comparer for the type of the key, obtained from <see cref="P:System.Collections.Generic.EqualityComparer`1.Default" />.</param>
		/// <param name="dictionaryCreationThreshold">The number of elements the collection can hold without creating a lookup dictionary (0 creates the lookup dictionary when the first item is added), or -1 to specify that a lookup dictionary is never created.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="dictionaryCreationThreshold" /> is less than -1.</exception>
		// Token: 0x0600294E RID: 10574 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600294E")]
		[Address(RVA = "0xE41300", Offset = "0xE40700", VA = "0x10E41300")]
		protected KeyedCollection(IEqualityComparer<TKey> comparer, int dictionaryCreationThreshold)
		{
		}

		/// <summary>Gets the element with the specified key.</summary>
		/// <param name="key">The key of the element to get.</param>
		/// <returns>The element with the specified key. If an element with the specified key is not found, an exception is thrown.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Collections.Generic.KeyNotFoundException">An element with the specified key does not exist in the collection.</exception>
		// Token: 0x17000641 RID: 1601
		// (get) Token: 0x0600294F RID: 10575 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000641")]
		public new TItem Item
		{
			[Token(Token = "0x600294F")]
			[Address(RVA = "0xE41370", Offset = "0xE40770", VA = "0x10E41370")]
			get
			{
				return null;
			}
		}

		/// <summary>Determines whether the collection contains an element with the specified key.</summary>
		/// <param name="key">The key to locate in the <see cref="T:System.Collections.ObjectModel.KeyedCollection`2" />.</param>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Collections.ObjectModel.KeyedCollection`2" /> contains an element with the specified key; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is <see langword="null" />.</exception>
		// Token: 0x06002950 RID: 10576 RVA: 0x000161A0 File Offset: 0x000143A0
		[Token(Token = "0x6002950")]
		[Address(RVA = "0xE40BA0", Offset = "0xE3FFA0", VA = "0x10E40BA0")]
		public bool Contains(TKey key)
		{
			return default(bool);
		}

		/// <summary>Gets the lookup dictionary of the <see cref="T:System.Collections.ObjectModel.KeyedCollection`2" />.</summary>
		/// <returns>The lookup dictionary of the <see cref="T:System.Collections.ObjectModel.KeyedCollection`2" />, if it exists; otherwise, <see langword="null" />.</returns>
		// Token: 0x17000642 RID: 1602
		// (get) Token: 0x06002951 RID: 10577 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000642")]
		protected IDictionary<TKey, TItem> Dictionary
		{
			[Token(Token = "0x6002951")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			get
			{
				return null;
			}
		}

		/// <summary>Removes all elements from the <see cref="T:System.Collections.ObjectModel.KeyedCollection`2" />.</summary>
		// Token: 0x06002952 RID: 10578 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002952")]
		[Address(RVA = "0xE40B50", Offset = "0xE3FF50", VA = "0x10E40B50", Slot = "34")]
		protected override void ClearItems()
		{
		}

		/// <summary>When implemented in a derived class, extracts the key from the specified element.</summary>
		/// <param name="item">The element from which to extract the key.</param>
		/// <returns>The key for the specified element.</returns>
		// Token: 0x06002953 RID: 10579
		[Token(Token = "0x6002953")]
		[Address(Slot = "38")]
		protected abstract TKey GetKeyForItem(TItem item);

		/// <summary>Inserts an element into the <see cref="T:System.Collections.ObjectModel.KeyedCollection`2" /> at the specified index.</summary>
		/// <param name="index">The zero-based index at which <paramref name="item" /> should be inserted.</param>
		/// <param name="item">The object to insert.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than 0.  
		/// -or-  
		/// <paramref name="index" /> is greater than <see cref="P:System.Collections.ObjectModel.Collection`1.Count" />.</exception>
		// Token: 0x06002954 RID: 10580 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002954")]
		[Address(RVA = "0xE41050", Offset = "0xE40450", VA = "0x10E41050", Slot = "35")]
		protected override void InsertItem(int index, TItem item)
		{
		}

		/// <summary>Removes the element at the specified index of the <see cref="T:System.Collections.ObjectModel.KeyedCollection`2" />.</summary>
		/// <param name="index">The index of the element to remove.</param>
		// Token: 0x06002955 RID: 10581 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002955")]
		[Address(RVA = "0xE410C0", Offset = "0xE404C0", VA = "0x10E410C0", Slot = "36")]
		protected override void RemoveItem(int index)
		{
		}

		/// <summary>Replaces the item at the specified index with the specified item.</summary>
		/// <param name="index">The zero-based index of the item to be replaced.</param>
		/// <param name="item">The new item.</param>
		// Token: 0x06002956 RID: 10582 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002956")]
		[Address(RVA = "0xE411A0", Offset = "0xE405A0", VA = "0x10E411A0", Slot = "37")]
		protected override void SetItem(int index, TItem item)
		{
		}

		// Token: 0x06002957 RID: 10583 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002957")]
		[Address(RVA = "0xE40AC0", Offset = "0xE3FEC0", VA = "0x10E40AC0")]
		private void AddKey(TKey key, TItem item)
		{
		}

		// Token: 0x06002958 RID: 10584 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002958")]
		[Address(RVA = "0xE40E10", Offset = "0xE40210", VA = "0x10E40E10")]
		private void CreateDictionary()
		{
		}

		// Token: 0x06002959 RID: 10585 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002959")]
		[Address(RVA = "0xE41170", Offset = "0xE40570", VA = "0x10E41170")]
		private void RemoveKey(TKey key)
		{
		}

		// Token: 0x040017BE RID: 6078
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40017BE")]
		private IEqualityComparer<TKey> comparer;

		// Token: 0x040017BF RID: 6079
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40017BF")]
		private Dictionary<TKey, TItem> dict;

		// Token: 0x040017C0 RID: 6080
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40017C0")]
		private int keyCount;

		// Token: 0x040017C1 RID: 6081
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40017C1")]
		private int threshold;
	}
}
