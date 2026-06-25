using System;
using Cpp2IlInjected;

namespace System.Collections.Specialized
{
	/// <summary>Implements <see langword="IDictionary" /> by using a <see cref="T:System.Collections.Specialized.ListDictionary" /> while the collection is small, and then switching to a <see cref="T:System.Collections.Hashtable" /> when the collection gets large.</summary>
	// Token: 0x02000222 RID: 546
	[Token(Token = "0x2000222")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	[Serializable]
	public class HybridDictionary : IDictionary, ICollection, IEnumerable
	{
		/// <summary>Creates an empty case-sensitive <see cref="T:System.Collections.Specialized.HybridDictionary" />.</summary>
		// Token: 0x06000CEA RID: 3306 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000CEA")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public HybridDictionary()
		{
		}

		/// <summary>Creates an empty <see cref="T:System.Collections.Specialized.HybridDictionary" /> with the specified case sensitivity.</summary>
		/// <param name="caseInsensitive">A Boolean that denotes whether the <see cref="T:System.Collections.Specialized.HybridDictionary" /> is case-insensitive.</param>
		// Token: 0x06000CEB RID: 3307 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000CEB")]
		[Address(RVA = "0x7A2DA0", Offset = "0x7A21A0", VA = "0x107A2DA0")]
		public HybridDictionary(bool caseInsensitive)
		{
		}

		/// <summary>Gets or sets the value associated with the specified key.</summary>
		/// <param name="key">The key whose value to get or set.</param>
		/// <returns>The value associated with the specified key. If the specified key is not found, attempting to get it returns <see langword="null" />, and attempting to set it creates a new entry using the specified key.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is <see langword="null" />.</exception>
		// Token: 0x17000292 RID: 658
		// (get) Token: 0x06000CEC RID: 3308 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000CED RID: 3309 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000292")]
		public object Item
		{
			[Token(Token = "0x6000CEC")]
			[Address(RVA = "0x7A2E00", Offset = "0x7A2200", VA = "0x107A2E00", Slot = "4")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000CED")]
			[Address(RVA = "0x7A3110", Offset = "0x7A2510", VA = "0x107A3110", Slot = "5")]
			set
			{
			}
		}

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x06000CEE RID: 3310 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000293")]
		private ListDictionary List
		{
			[Token(Token = "0x6000CEE")]
			[Address(RVA = "0x7A3000", Offset = "0x7A2400", VA = "0x107A3000")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000CEF RID: 3311 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000CEF")]
		[Address(RVA = "0x7A2440", Offset = "0x7A1840", VA = "0x107A2440")]
		private void ChangeOver()
		{
		}

		/// <summary>Gets the number of key/value pairs contained in the <see cref="T:System.Collections.Specialized.HybridDictionary" />.</summary>
		/// <returns>The number of key/value pairs contained in the <see cref="T:System.Collections.Specialized.HybridDictionary" />.  
		///  Retrieving the value of this property is an O(1) operation.</returns>
		// Token: 0x17000294 RID: 660
		// (get) Token: 0x06000CF0 RID: 3312 RVA: 0x00006B40 File Offset: 0x00004D40
		[Token(Token = "0x17000294")]
		public int Count
		{
			[Token(Token = "0x6000CF0")]
			[Address(RVA = "0x7A2DC0", Offset = "0x7A21C0", VA = "0x107A2DC0", Slot = "15")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets an <see cref="T:System.Collections.ICollection" /> containing the keys in the <see cref="T:System.Collections.Specialized.HybridDictionary" />.</summary>
		/// <returns>An <see cref="T:System.Collections.ICollection" /> containing the keys in the <see cref="T:System.Collections.Specialized.HybridDictionary" />.</returns>
		// Token: 0x17000295 RID: 661
		// (get) Token: 0x06000CF1 RID: 3313 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000295")]
		public ICollection Keys
		{
			[Token(Token = "0x6000CF1")]
			[Address(RVA = "0x7A2F80", Offset = "0x7A2380", VA = "0x107A2F80", Slot = "6")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Collections.Specialized.HybridDictionary" /> is read-only.</summary>
		/// <returns>This property always returns <see langword="false" />.</returns>
		// Token: 0x17000296 RID: 662
		// (get) Token: 0x06000CF2 RID: 3314 RVA: 0x00006B58 File Offset: 0x00004D58
		[Token(Token = "0x17000296")]
		public bool IsReadOnly
		{
			[Token(Token = "0x6000CF2")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "11")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets an object that can be used to synchronize access to the <see cref="T:System.Collections.Specialized.HybridDictionary" />.</summary>
		/// <returns>An object that can be used to synchronize access to the <see cref="T:System.Collections.Specialized.HybridDictionary" />.</returns>
		// Token: 0x17000297 RID: 663
		// (get) Token: 0x06000CF3 RID: 3315 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000297")]
		public object SyncRoot
		{
			[Token(Token = "0x6000CF3")]
			[Address(RVA = "0x2903E0", Offset = "0x28F7E0", VA = "0x102903E0", Slot = "16")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets an <see cref="T:System.Collections.ICollection" /> containing the values in the <see cref="T:System.Collections.Specialized.HybridDictionary" />.</summary>
		/// <returns>An <see cref="T:System.Collections.ICollection" /> containing the values in the <see cref="T:System.Collections.Specialized.HybridDictionary" />.</returns>
		// Token: 0x17000298 RID: 664
		// (get) Token: 0x06000CF4 RID: 3316 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000298")]
		public ICollection Values
		{
			[Token(Token = "0x6000CF4")]
			[Address(RVA = "0x7A3090", Offset = "0x7A2490", VA = "0x107A3090", Slot = "7")]
			get
			{
				return null;
			}
		}

		/// <summary>Adds an entry with the specified key and value into the <see cref="T:System.Collections.Specialized.HybridDictionary" />.</summary>
		/// <param name="key">The key of the entry to add.</param>
		/// <param name="value">The value of the entry to add. The value can be <see langword="null" />.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">An entry with the same key already exists in the <see cref="T:System.Collections.Specialized.HybridDictionary" />.</exception>
		// Token: 0x06000CF5 RID: 3317 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000CF5")]
		[Address(RVA = "0x7A2340", Offset = "0x7A1740", VA = "0x107A2340", Slot = "9")]
		public void Add(object key, object value)
		{
		}

		/// <summary>Removes all entries from the <see cref="T:System.Collections.Specialized.HybridDictionary" />.</summary>
		// Token: 0x06000CF6 RID: 3318 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000CF6")]
		[Address(RVA = "0x7A26D0", Offset = "0x7A1AD0", VA = "0x107A26D0", Slot = "10")]
		public void Clear()
		{
		}

		/// <summary>Determines whether the <see cref="T:System.Collections.Specialized.HybridDictionary" /> contains a specific key.</summary>
		/// <param name="key">The key to locate in the <see cref="T:System.Collections.Specialized.HybridDictionary" />.</param>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Collections.Specialized.HybridDictionary" /> contains an entry with the specified key; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is <see langword="null" />.</exception>
		// Token: 0x06000CF7 RID: 3319 RVA: 0x00006B70 File Offset: 0x00004D70
		[Token(Token = "0x6000CF7")]
		[Address(RVA = "0x7A2720", Offset = "0x7A1B20", VA = "0x107A2720", Slot = "8")]
		public bool Contains(object key)
		{
			return default(bool);
		}

		/// <summary>Copies the <see cref="T:System.Collections.Specialized.HybridDictionary" /> entries to a one-dimensional <see cref="T:System.Array" /> instance at the specified index.</summary>
		/// <param name="array">The one-dimensional <see cref="T:System.Array" /> that is the destination of the <see cref="T:System.Collections.DictionaryEntry" /> objects copied from <see cref="T:System.Collections.Specialized.HybridDictionary" />. The <see cref="T:System.Array" /> must have zero-based indexing.</param>
		/// <param name="index">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than zero.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="array" /> is multidimensional.  
		/// -or-  
		/// The number of elements in the source <see cref="T:System.Collections.Specialized.HybridDictionary" /> is greater than the available space from <paramref name="arrayIndex" /> to the end of the destination <paramref name="array" />.</exception>
		/// <exception cref="T:System.InvalidCastException">The type of the source <see cref="T:System.Collections.Specialized.HybridDictionary" /> cannot be cast automatically to the type of the destination <paramref name="array" />.</exception>
		// Token: 0x06000CF8 RID: 3320 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000CF8")]
		[Address(RVA = "0x7A2880", Offset = "0x7A1C80", VA = "0x107A2880", Slot = "14")]
		public void CopyTo(Array array, int index)
		{
		}

		/// <summary>Returns an <see cref="T:System.Collections.IDictionaryEnumerator" /> that iterates through the <see cref="T:System.Collections.Specialized.HybridDictionary" />.</summary>
		/// <returns>An <see cref="T:System.Collections.IDictionaryEnumerator" /> for the <see cref="T:System.Collections.Specialized.HybridDictionary" />.</returns>
		// Token: 0x06000CF9 RID: 3321 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000CF9")]
		[Address(RVA = "0x7A2A10", Offset = "0x7A1E10", VA = "0x107A2A10", Slot = "12")]
		public IDictionaryEnumerator GetEnumerator()
		{
			return null;
		}

		/// <summary>Returns an <see cref="T:System.Collections.IEnumerator" /> that iterates through the <see cref="T:System.Collections.Specialized.HybridDictionary" />.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> for the <see cref="T:System.Collections.Specialized.HybridDictionary" />.</returns>
		// Token: 0x06000CFA RID: 3322 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000CFA")]
		[Address(RVA = "0x7A2CA0", Offset = "0x7A20A0", VA = "0x107A2CA0", Slot = "17")]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		/// <summary>Removes the entry with the specified key from the <see cref="T:System.Collections.Specialized.HybridDictionary" />.</summary>
		/// <param name="key">The key of the entry to remove.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is <see langword="null" />.</exception>
		// Token: 0x06000CFB RID: 3323 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000CFB")]
		[Address(RVA = "0x7A2B10", Offset = "0x7A1F10", VA = "0x107A2B10", Slot = "13")]
		public void Remove(object key)
		{
		}

		// Token: 0x04000989 RID: 2441
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000989")]
		private ListDictionary list;

		// Token: 0x0400098A RID: 2442
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400098A")]
		private Hashtable hashtable;

		// Token: 0x0400098B RID: 2443
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400098B")]
		private bool caseInsensitive;
	}
}
