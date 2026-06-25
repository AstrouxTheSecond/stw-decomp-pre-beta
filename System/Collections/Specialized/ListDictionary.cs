using System;
using Cpp2IlInjected;

namespace System.Collections.Specialized
{
	/// <summary>Implements <see langword="IDictionary" /> using a singly linked list. Recommended for collections that typically include fewer than 10 items.</summary>
	// Token: 0x02000223 RID: 547
	[Token(Token = "0x2000223")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	[Serializable]
	public class ListDictionary : IDictionary, ICollection, IEnumerable
	{
		/// <summary>Creates an empty <see cref="T:System.Collections.Specialized.ListDictionary" /> using the default comparer.</summary>
		// Token: 0x06000CFC RID: 3324 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000CFC")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public ListDictionary()
		{
		}

		/// <summary>Creates an empty <see cref="T:System.Collections.Specialized.ListDictionary" /> using the specified comparer.</summary>
		/// <param name="comparer">The <see cref="T:System.Collections.IComparer" /> to use to determine whether two keys are equal.  
		///  -or-  
		///  <see langword="null" /> to use the default comparer, which is each key's implementation of <see cref="M:System.Object.Equals(System.Object)" />.</param>
		// Token: 0x06000CFD RID: 3325 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000CFD")]
		[Address(RVA = "0x7A45A0", Offset = "0x7A39A0", VA = "0x107A45A0")]
		public ListDictionary(IComparer comparer)
		{
		}

		/// <summary>Gets or sets the value associated with the specified key.</summary>
		/// <param name="key">The key whose value to get or set.</param>
		/// <returns>The value associated with the specified key. If the specified key is not found, attempting to get it returns <see langword="null" />, and attempting to set it creates a new entry using the specified key.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is <see langword="null" />.</exception>
		// Token: 0x17000299 RID: 665
		// (get) Token: 0x06000CFE RID: 3326 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000CFF RID: 3327 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000299")]
		public object Item
		{
			[Token(Token = "0x6000CFE")]
			[Address(RVA = "0x7A45C0", Offset = "0x7A39C0", VA = "0x107A45C0", Slot = "4")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000CFF")]
			[Address(RVA = "0x7A47B0", Offset = "0x7A3BB0", VA = "0x107A47B0", Slot = "5")]
			set
			{
			}
		}

		/// <summary>Gets the number of key/value pairs contained in the <see cref="T:System.Collections.Specialized.ListDictionary" />.</summary>
		/// <returns>The number of key/value pairs contained in the <see cref="T:System.Collections.Specialized.ListDictionary" />.</returns>
		// Token: 0x1700029A RID: 666
		// (get) Token: 0x06000D00 RID: 3328 RVA: 0x00006B88 File Offset: 0x00004D88
		[Token(Token = "0x1700029A")]
		public int Count
		{
			[Token(Token = "0x6000D00")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0", Slot = "15")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets an <see cref="T:System.Collections.ICollection" /> containing the keys in the <see cref="T:System.Collections.Specialized.ListDictionary" />.</summary>
		/// <returns>An <see cref="T:System.Collections.ICollection" /> containing the keys in the <see cref="T:System.Collections.Specialized.ListDictionary" />.</returns>
		// Token: 0x1700029B RID: 667
		// (get) Token: 0x06000D01 RID: 3329 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700029B")]
		public ICollection Keys
		{
			[Token(Token = "0x6000D01")]
			[Address(RVA = "0x7A46B0", Offset = "0x7A3AB0", VA = "0x107A46B0", Slot = "6")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Collections.Specialized.ListDictionary" /> is read-only.</summary>
		/// <returns>This property always returns <see langword="false" />.</returns>
		// Token: 0x1700029C RID: 668
		// (get) Token: 0x06000D02 RID: 3330 RVA: 0x00006BA0 File Offset: 0x00004DA0
		[Token(Token = "0x1700029C")]
		public bool IsReadOnly
		{
			[Token(Token = "0x6000D02")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "11")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets an object that can be used to synchronize access to the <see cref="T:System.Collections.Specialized.ListDictionary" />.</summary>
		/// <returns>An object that can be used to synchronize access to the <see cref="T:System.Collections.Specialized.ListDictionary" />.</returns>
		// Token: 0x1700029D RID: 669
		// (get) Token: 0x06000D03 RID: 3331 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700029D")]
		public object SyncRoot
		{
			[Token(Token = "0x6000D03")]
			[Address(RVA = "0x7A4700", Offset = "0x7A3B00", VA = "0x107A4700", Slot = "16")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets an <see cref="T:System.Collections.ICollection" /> containing the values in the <see cref="T:System.Collections.Specialized.ListDictionary" />.</summary>
		/// <returns>An <see cref="T:System.Collections.ICollection" /> containing the values in the <see cref="T:System.Collections.Specialized.ListDictionary" />.</returns>
		// Token: 0x1700029E RID: 670
		// (get) Token: 0x06000D04 RID: 3332 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700029E")]
		public ICollection Values
		{
			[Token(Token = "0x6000D04")]
			[Address(RVA = "0x7A4760", Offset = "0x7A3B60", VA = "0x107A4760", Slot = "7")]
			get
			{
				return null;
			}
		}

		/// <summary>Adds an entry with the specified key and value into the <see cref="T:System.Collections.Specialized.ListDictionary" />.</summary>
		/// <param name="key">The key of the entry to add.</param>
		/// <param name="value">The value of the entry to add. The value can be <see langword="null" />.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">An entry with the same key already exists in the <see cref="T:System.Collections.Specialized.ListDictionary" />.</exception>
		// Token: 0x06000D05 RID: 3333 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D05")]
		[Address(RVA = "0x7A4070", Offset = "0x7A3470", VA = "0x107A4070", Slot = "9")]
		public void Add(object key, object value)
		{
		}

		/// <summary>Removes all entries from the <see cref="T:System.Collections.Specialized.ListDictionary" />.</summary>
		// Token: 0x06000D06 RID: 3334 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D06")]
		[Address(RVA = "0x735520", Offset = "0x734920", VA = "0x10735520", Slot = "10")]
		public void Clear()
		{
		}

		/// <summary>Determines whether the <see cref="T:System.Collections.Specialized.ListDictionary" /> contains a specific key.</summary>
		/// <param name="key">The key to locate in the <see cref="T:System.Collections.Specialized.ListDictionary" />.</param>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Collections.Specialized.ListDictionary" /> contains an entry with the specified key; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is <see langword="null" />.</exception>
		// Token: 0x06000D07 RID: 3335 RVA: 0x00006BB8 File Offset: 0x00004DB8
		[Token(Token = "0x6000D07")]
		[Address(RVA = "0x7A41C0", Offset = "0x7A35C0", VA = "0x107A41C0", Slot = "8")]
		public bool Contains(object key)
		{
			return default(bool);
		}

		/// <summary>Copies the <see cref="T:System.Collections.Specialized.ListDictionary" /> entries to a one-dimensional <see cref="T:System.Array" /> instance at the specified index.</summary>
		/// <param name="array">The one-dimensional <see cref="T:System.Array" /> that is the destination of the <see cref="T:System.Collections.DictionaryEntry" /> objects copied from <see cref="T:System.Collections.Specialized.ListDictionary" />. The <see cref="T:System.Array" /> must have zero-based indexing.</param>
		/// <param name="index">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than zero.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="array" /> is multidimensional.  
		/// -or-  
		/// The number of elements in the source <see cref="T:System.Collections.Specialized.ListDictionary" /> is greater than the available space from <paramref name="index" /> to the end of the destination <paramref name="array" />.</exception>
		/// <exception cref="T:System.InvalidCastException">The type of the source <see cref="T:System.Collections.Specialized.ListDictionary" /> cannot be cast automatically to the type of the destination <paramref name="array" />.</exception>
		// Token: 0x06000D08 RID: 3336 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D08")]
		[Address(RVA = "0x7A4290", Offset = "0x7A3690", VA = "0x107A4290", Slot = "14")]
		public void CopyTo(Array array, int index)
		{
		}

		/// <summary>Returns an <see cref="T:System.Collections.IDictionaryEnumerator" /> that iterates through the <see cref="T:System.Collections.Specialized.ListDictionary" />.</summary>
		/// <returns>An <see cref="T:System.Collections.IDictionaryEnumerator" /> for the <see cref="T:System.Collections.Specialized.ListDictionary" />.</returns>
		// Token: 0x06000D09 RID: 3337 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D09")]
		[Address(RVA = "0x7A43E0", Offset = "0x7A37E0", VA = "0x107A43E0", Slot = "12")]
		public IDictionaryEnumerator GetEnumerator()
		{
			return null;
		}

		/// <summary>Returns an <see cref="T:System.Collections.IEnumerator" /> that iterates through the <see cref="T:System.Collections.Specialized.ListDictionary" />.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> for the <see cref="T:System.Collections.Specialized.ListDictionary" />.</returns>
		// Token: 0x06000D0A RID: 3338 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D0A")]
		[Address(RVA = "0x7A4540", Offset = "0x7A3940", VA = "0x107A4540", Slot = "17")]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		/// <summary>Removes the entry with the specified key from the <see cref="T:System.Collections.Specialized.ListDictionary" />.</summary>
		/// <param name="key">The key of the entry to remove.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="key" /> is <see langword="null" />.</exception>
		// Token: 0x06000D0B RID: 3339 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D0B")]
		[Address(RVA = "0x7A4440", Offset = "0x7A3840", VA = "0x107A4440", Slot = "13")]
		public void Remove(object key)
		{
		}

		// Token: 0x0400098C RID: 2444
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400098C")]
		private ListDictionary.DictionaryNode head;

		// Token: 0x0400098D RID: 2445
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400098D")]
		private int version;

		// Token: 0x0400098E RID: 2446
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400098E")]
		private int count;

		// Token: 0x0400098F RID: 2447
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400098F")]
		private IComparer comparer;

		// Token: 0x04000990 RID: 2448
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000990")]
		[NonSerialized]
		private object _syncRoot;

		// Token: 0x02000224 RID: 548
		[Token(Token = "0x2000224")]
		private class NodeEnumerator : IDictionaryEnumerator, IEnumerator
		{
			// Token: 0x06000D0C RID: 3340 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000D0C")]
			[Address(RVA = "0x735EF0", Offset = "0x7352F0", VA = "0x10735EF0")]
			public NodeEnumerator(ListDictionary list)
			{
			}

			// Token: 0x1700029F RID: 671
			// (get) Token: 0x06000D0D RID: 3341 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x1700029F")]
			public object Current
			{
				[Token(Token = "0x6000D0D")]
				[Address(RVA = "0x7A82E0", Offset = "0x7A76E0", VA = "0x107A82E0", Slot = "8")]
				get
				{
					return null;
				}
			}

			// Token: 0x170002A0 RID: 672
			// (get) Token: 0x06000D0E RID: 3342 RVA: 0x00006BD0 File Offset: 0x00004DD0
			[Token(Token = "0x170002A0")]
			public DictionaryEntry Entry
			{
				[Token(Token = "0x6000D0E")]
				[Address(RVA = "0x7A83A0", Offset = "0x7A77A0", VA = "0x107A83A0", Slot = "6")]
				get
				{
					return default(DictionaryEntry);
				}
			}

			// Token: 0x170002A1 RID: 673
			// (get) Token: 0x06000D0F RID: 3343 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170002A1")]
			public object Key
			{
				[Token(Token = "0x6000D0F")]
				[Address(RVA = "0x7A8430", Offset = "0x7A7830", VA = "0x107A8430", Slot = "4")]
				get
				{
					return null;
				}
			}

			// Token: 0x170002A2 RID: 674
			// (get) Token: 0x06000D10 RID: 3344 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170002A2")]
			public object Value
			{
				[Token(Token = "0x6000D10")]
				[Address(RVA = "0x7A84A0", Offset = "0x7A78A0", VA = "0x107A84A0", Slot = "5")]
				get
				{
					return null;
				}
			}

			// Token: 0x06000D11 RID: 3345 RVA: 0x00006BE8 File Offset: 0x00004DE8
			[Token(Token = "0x6000D11")]
			[Address(RVA = "0x7A81C0", Offset = "0x7A75C0", VA = "0x107A81C0", Slot = "7")]
			public bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x06000D12 RID: 3346 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000D12")]
			[Address(RVA = "0x7A8260", Offset = "0x7A7660", VA = "0x107A8260", Slot = "9")]
			public void Reset()
			{
			}

			// Token: 0x04000991 RID: 2449
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000991")]
			private ListDictionary list;

			// Token: 0x04000992 RID: 2450
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000992")]
			private ListDictionary.DictionaryNode current;

			// Token: 0x04000993 RID: 2451
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000993")]
			private int version;

			// Token: 0x04000994 RID: 2452
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4000994")]
			private bool start;
		}

		// Token: 0x02000225 RID: 549
		[Token(Token = "0x2000225")]
		private class NodeKeyValueCollection : ICollection, IEnumerable
		{
			// Token: 0x06000D13 RID: 3347 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000D13")]
			[Address(RVA = "0x6D72C0", Offset = "0x6D66C0", VA = "0x106D72C0")]
			public NodeKeyValueCollection(ListDictionary list, bool isKeys)
			{
			}

			// Token: 0x06000D14 RID: 3348 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000D14")]
			[Address(RVA = "0x7A8510", Offset = "0x7A7910", VA = "0x107A8510", Slot = "4")]
			void ICollection.CopyTo(Array array, int index)
			{
			}

			// Token: 0x170002A3 RID: 675
			// (get) Token: 0x06000D15 RID: 3349 RVA: 0x00006C00 File Offset: 0x00004E00
			[Token(Token = "0x170002A3")]
			int ICollection.Count
			{
				[Token(Token = "0x6000D15")]
				[Address(RVA = "0x736470", Offset = "0x735870", VA = "0x10736470", Slot = "5")]
				get
				{
					return 0;
				}
			}

			// Token: 0x170002A4 RID: 676
			// (get) Token: 0x06000D16 RID: 3350 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170002A4")]
			object ICollection.SyncRoot
			{
				[Token(Token = "0x6000D16")]
				[Address(RVA = "0x7A85F0", Offset = "0x7A79F0", VA = "0x107A85F0", Slot = "6")]
				get
				{
					return null;
				}
			}

			// Token: 0x06000D17 RID: 3351 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000D17")]
			[Address(RVA = "0x7A8660", Offset = "0x7A7A60", VA = "0x107A8660", Slot = "7")]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}

			// Token: 0x04000995 RID: 2453
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000995")]
			private ListDictionary list;

			// Token: 0x04000996 RID: 2454
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000996")]
			private bool isKeys;

			// Token: 0x02000226 RID: 550
			[Token(Token = "0x2000226")]
			private class NodeKeyValueEnumerator : IEnumerator
			{
				// Token: 0x06000D18 RID: 3352 RVA: 0x00002053 File Offset: 0x00000253
				[Token(Token = "0x6000D18")]
				[Address(RVA = "0x7366A0", Offset = "0x735AA0", VA = "0x107366A0")]
				public NodeKeyValueEnumerator(ListDictionary list, bool isKeys)
				{
				}

				// Token: 0x170002A5 RID: 677
				// (get) Token: 0x06000D19 RID: 3353 RVA: 0x00002050 File Offset: 0x00000250
				[Token(Token = "0x170002A5")]
				public object Current
				{
					[Token(Token = "0x6000D19")]
					[Address(RVA = "0x7A87F0", Offset = "0x7A7BF0", VA = "0x107A87F0", Slot = "5")]
					get
					{
						return null;
					}
				}

				// Token: 0x06000D1A RID: 3354 RVA: 0x00006C18 File Offset: 0x00004E18
				[Token(Token = "0x6000D1A")]
				[Address(RVA = "0x7A86D0", Offset = "0x7A7AD0", VA = "0x107A86D0", Slot = "4")]
				public bool MoveNext()
				{
					return default(bool);
				}

				// Token: 0x06000D1B RID: 3355 RVA: 0x00002053 File Offset: 0x00000253
				[Token(Token = "0x6000D1B")]
				[Address(RVA = "0x7A8770", Offset = "0x7A7B70", VA = "0x107A8770", Slot = "6")]
				public void Reset()
				{
				}

				// Token: 0x04000997 RID: 2455
				[FieldOffset(Offset = "0x8")]
				[Token(Token = "0x4000997")]
				private ListDictionary list;

				// Token: 0x04000998 RID: 2456
				[FieldOffset(Offset = "0xC")]
				[Token(Token = "0x4000998")]
				private ListDictionary.DictionaryNode current;

				// Token: 0x04000999 RID: 2457
				[FieldOffset(Offset = "0x10")]
				[Token(Token = "0x4000999")]
				private int version;

				// Token: 0x0400099A RID: 2458
				[FieldOffset(Offset = "0x14")]
				[Token(Token = "0x400099A")]
				private bool isKeys;

				// Token: 0x0400099B RID: 2459
				[FieldOffset(Offset = "0x15")]
				[Token(Token = "0x400099B")]
				private bool start;
			}
		}

		// Token: 0x02000227 RID: 551
		[Token(Token = "0x2000227")]
		[Serializable]
		private class DictionaryNode
		{
			// Token: 0x06000D1C RID: 3356 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000D1C")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public DictionaryNode()
			{
			}

			// Token: 0x0400099C RID: 2460
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400099C")]
			public object key;

			// Token: 0x0400099D RID: 2461
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x400099D")]
			public object value;

			// Token: 0x0400099E RID: 2462
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x400099E")]
			public ListDictionary.DictionaryNode next;
		}
	}
}
