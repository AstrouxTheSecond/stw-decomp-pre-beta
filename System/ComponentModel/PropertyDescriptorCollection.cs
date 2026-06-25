using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.ComponentModel
{
	/// <summary>Represents a collection of <see cref="T:System.ComponentModel.PropertyDescriptor" /> objects.</summary>
	// Token: 0x020000FC RID: 252
	[Token(Token = "0x20000FC")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	public class PropertyDescriptorCollection : ICollection, IEnumerable, IList, IDictionary
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.PropertyDescriptorCollection" /> class.</summary>
		/// <param name="properties">An array of type <see cref="T:System.ComponentModel.PropertyDescriptor" /> that provides the properties for this collection.</param>
		// Token: 0x0600055D RID: 1373 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600055D")]
		[Address(RVA = "0x7ABA10", Offset = "0x7AAE10", VA = "0x107ABA10")]
		public PropertyDescriptorCollection(PropertyDescriptor[] properties)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.PropertyDescriptorCollection" /> class, which is optionally read-only.</summary>
		/// <param name="properties">An array of type <see cref="T:System.ComponentModel.PropertyDescriptor" /> that provides the properties for this collection.</param>
		/// <param name="readOnly">If <see langword="true" />, specifies that the collection cannot be modified.</param>
		// Token: 0x0600055E RID: 1374 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600055E")]
		[Address(RVA = "0x7ABA80", Offset = "0x7AAE80", VA = "0x107ABA80")]
		public PropertyDescriptorCollection(PropertyDescriptor[] properties, bool readOnly)
		{
		}

		/// <summary>Gets the number of property descriptors in the collection.</summary>
		/// <returns>The number of property descriptors in the collection.</returns>
		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x0600055F RID: 1375 RVA: 0x00004278 File Offset: 0x00002478
		[Token(Token = "0x170000D0")]
		public int Count
		{
			[Token(Token = "0x600055F")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.ComponentModel.PropertyDescriptor" /> at the specified index number.</summary>
		/// <param name="index">The zero-based index of the <see cref="T:System.ComponentModel.PropertyDescriptor" /> to get or set.</param>
		/// <returns>The <see cref="T:System.ComponentModel.PropertyDescriptor" /> with the specified index number.</returns>
		/// <exception cref="T:System.IndexOutOfRangeException">The <paramref name="index" /> parameter is not a valid index for <see cref="P:System.ComponentModel.PropertyDescriptorCollection.Item(System.Int32)" />.</exception>
		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x06000560 RID: 1376 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000D1")]
		public virtual PropertyDescriptor Item
		{
			[Token(Token = "0x6000560")]
			[Address(RVA = "0x7ABB30", Offset = "0x7AAF30", VA = "0x107ABB30", Slot = "29")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.ComponentModel.PropertyDescriptor" /> with the specified name.</summary>
		/// <param name="name">The name of the <see cref="T:System.ComponentModel.PropertyDescriptor" /> to get from the collection.</param>
		/// <returns>The <see cref="T:System.ComponentModel.PropertyDescriptor" /> with the specified name, or <see langword="null" /> if the property does not exist.</returns>
		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x06000561 RID: 1377 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000D2")]
		public virtual PropertyDescriptor Item
		{
			[Token(Token = "0x6000561")]
			[Address(RVA = "0x7ABB00", Offset = "0x7AAF00", VA = "0x107ABB00", Slot = "30")]
			get
			{
				return null;
			}
		}

		/// <summary>Adds the specified <see cref="T:System.ComponentModel.PropertyDescriptor" /> to the collection.</summary>
		/// <param name="value">The <see cref="T:System.ComponentModel.PropertyDescriptor" /> to add to the collection.</param>
		/// <returns>The index of the <see cref="T:System.ComponentModel.PropertyDescriptor" /> that was added to the collection.</returns>
		/// <exception cref="T:System.NotSupportedException">The collection is read-only.</exception>
		// Token: 0x06000562 RID: 1378 RVA: 0x00004290 File Offset: 0x00002490
		[Token(Token = "0x6000562")]
		[Address(RVA = "0x7AA080", Offset = "0x7A9480", VA = "0x107AA080")]
		public int Add(PropertyDescriptor value)
		{
			return 0;
		}

		/// <summary>Removes all <see cref="T:System.ComponentModel.PropertyDescriptor" /> objects from the collection.</summary>
		/// <exception cref="T:System.NotSupportedException">The collection is read-only.</exception>
		// Token: 0x06000563 RID: 1379 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000563")]
		[Address(RVA = "0x7AA150", Offset = "0x7A9550", VA = "0x107AA150")]
		public void Clear()
		{
		}

		/// <summary>Returns whether the collection contains the given <see cref="T:System.ComponentModel.PropertyDescriptor" />.</summary>
		/// <param name="value">The <see cref="T:System.ComponentModel.PropertyDescriptor" /> to find in the collection.</param>
		/// <returns>
		///   <see langword="true" /> if the collection contains the given <see cref="T:System.ComponentModel.PropertyDescriptor" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000564 RID: 1380 RVA: 0x000042A8 File Offset: 0x000024A8
		[Token(Token = "0x6000564")]
		[Address(RVA = "0x7AA1C0", Offset = "0x7A95C0", VA = "0x107AA1C0")]
		public bool Contains(PropertyDescriptor value)
		{
			return default(bool);
		}

		/// <summary>Copies the entire collection to an array, starting at the specified index number.</summary>
		/// <param name="array">An array of <see cref="T:System.ComponentModel.PropertyDescriptor" /> objects to copy elements of the collection to.</param>
		/// <param name="index">The index of the <paramref name="array" /> parameter at which copying begins.</param>
		// Token: 0x06000565 RID: 1381 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000565")]
		[Address(RVA = "0x7AA210", Offset = "0x7A9610", VA = "0x107AA210", Slot = "4")]
		public void CopyTo(Array array, int index)
		{
		}

		// Token: 0x06000566 RID: 1382 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000566")]
		[Address(RVA = "0x7AA240", Offset = "0x7A9640", VA = "0x107AA240")]
		private void EnsurePropsOwned()
		{
		}

		// Token: 0x06000567 RID: 1383 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000567")]
		[Address(RVA = "0x7AA2C0", Offset = "0x7A96C0", VA = "0x107AA2C0")]
		private void EnsureSize(int sizeNeeded)
		{
		}

		/// <summary>Returns the <see cref="T:System.ComponentModel.PropertyDescriptor" /> with the specified name, using a Boolean to indicate whether to ignore case.</summary>
		/// <param name="name">The name of the <see cref="T:System.ComponentModel.PropertyDescriptor" /> to return from the collection.</param>
		/// <param name="ignoreCase">
		///   <see langword="true" /> if you want to ignore the case of the property name; otherwise, <see langword="false" />.</param>
		/// <returns>A <see cref="T:System.ComponentModel.PropertyDescriptor" /> with the specified name, or <see langword="null" /> if the property does not exist.</returns>
		// Token: 0x06000568 RID: 1384 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000568")]
		[Address(RVA = "0x7AA390", Offset = "0x7A9790", VA = "0x107AA390", Slot = "31")]
		public virtual PropertyDescriptor Find(string name, bool ignoreCase)
		{
			return null;
		}

		/// <summary>Returns the index of the given <see cref="T:System.ComponentModel.PropertyDescriptor" />.</summary>
		/// <param name="value">The <see cref="T:System.ComponentModel.PropertyDescriptor" /> to return the index of.</param>
		/// <returns>The index of the given <see cref="T:System.ComponentModel.PropertyDescriptor" />.</returns>
		// Token: 0x06000569 RID: 1385 RVA: 0x000042C0 File Offset: 0x000024C0
		[Token(Token = "0x6000569")]
		[Address(RVA = "0x7AA6B0", Offset = "0x7A9AB0", VA = "0x107AA6B0")]
		public int IndexOf(PropertyDescriptor value)
		{
			return 0;
		}

		/// <summary>Adds the <see cref="T:System.ComponentModel.PropertyDescriptor" /> to the collection at the specified index number.</summary>
		/// <param name="index">The index at which to add the <paramref name="value" /> parameter to the collection.</param>
		/// <param name="value">The <see cref="T:System.ComponentModel.PropertyDescriptor" /> to add to the collection.</param>
		/// <exception cref="T:System.NotSupportedException">The collection is read-only.</exception>
		// Token: 0x0600056A RID: 1386 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600056A")]
		[Address(RVA = "0x7AA6F0", Offset = "0x7A9AF0", VA = "0x107AA6F0")]
		public void Insert(int index, PropertyDescriptor value)
		{
		}

		/// <summary>Removes the specified <see cref="T:System.ComponentModel.PropertyDescriptor" /> from the collection.</summary>
		/// <param name="value">The <see cref="T:System.ComponentModel.PropertyDescriptor" /> to remove from the collection.</param>
		/// <exception cref="T:System.NotSupportedException">The collection is read-only.</exception>
		// Token: 0x0600056B RID: 1387 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600056B")]
		[Address(RVA = "0x7AABF0", Offset = "0x7A9FF0", VA = "0x107AABF0")]
		public void Remove(PropertyDescriptor value)
		{
		}

		/// <summary>Removes the <see cref="T:System.ComponentModel.PropertyDescriptor" /> at the specified index from the collection.</summary>
		/// <param name="index">The index of the <see cref="T:System.ComponentModel.PropertyDescriptor" /> to remove from the collection.</param>
		/// <exception cref="T:System.NotSupportedException">The collection is read-only.</exception>
		// Token: 0x0600056C RID: 1388 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600056C")]
		[Address(RVA = "0x7AAB40", Offset = "0x7A9F40", VA = "0x107AAB40")]
		public void RemoveAt(int index)
		{
		}

		/// <summary>Sorts the members of this collection. The specified order is applied first, followed by the default sort for this collection, which is usually alphabetical.</summary>
		/// <param name="names">An array of strings describing the order in which to sort the <see cref="T:System.ComponentModel.PropertyDescriptor" /> objects in this collection.</param>
		// Token: 0x0600056D RID: 1389 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600056D")]
		[Address(RVA = "0x7AA840", Offset = "0x7A9C40", VA = "0x107AA840")]
		protected void InternalSort(string[] names)
		{
		}

		/// <summary>Sorts the members of this collection, using the specified <see cref="T:System.Collections.IComparer" />.</summary>
		/// <param name="sorter">A comparer to use to sort the <see cref="T:System.ComponentModel.PropertyDescriptor" /> objects in this collection.</param>
		// Token: 0x0600056E RID: 1390 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600056E")]
		[Address(RVA = "0x7AA7D0", Offset = "0x7A9BD0", VA = "0x107AA7D0")]
		protected void InternalSort(IComparer sorter)
		{
		}

		/// <summary>Returns an enumerator for this class.</summary>
		/// <returns>An enumerator of type <see cref="T:System.Collections.IEnumerator" />.</returns>
		// Token: 0x0600056F RID: 1391 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600056F")]
		[Address(RVA = "0x7AA620", Offset = "0x7A9A20", VA = "0x107AA620", Slot = "32")]
		public virtual IEnumerator GetEnumerator()
		{
			return null;
		}

		/// <summary>Gets the number of elements contained in the collection.</summary>
		/// <returns>The number of elements contained in the collection.</returns>
		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x06000570 RID: 1392 RVA: 0x000042D8 File Offset: 0x000024D8
		[Token(Token = "0x170000D3")]
		int ICollection.Count
		{
			[Token(Token = "0x6000570")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570", Slot = "5")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets an object that can be used to synchronize access to the collection.</summary>
		/// <returns>An object that can be used to synchronize access to the collection.</returns>
		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x06000571 RID: 1393 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000D4")]
		object ICollection.SyncRoot
		{
			[Token(Token = "0x6000571")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "6")]
			get
			{
				return null;
			}
		}

		/// <summary>Adds an element with the provided key and value to the <see cref="T:System.Collections.IDictionary" />.</summary>
		/// <param name="key">The <see cref="T:System.Object" /> to use as the key of the element to add.</param>
		/// <param name="value">The <see cref="T:System.Object" /> to use as the value of the element to add.</param>
		/// <exception cref="T:System.NotSupportedException">The collection is read-only.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="value" /> is <see langword="null" />.</exception>
		// Token: 0x06000572 RID: 1394 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000572")]
		[Address(RVA = "0x7AAC90", Offset = "0x7AA090", VA = "0x107AAC90", Slot = "24")]
		void IDictionary.Add(object key, object value)
		{
		}

		/// <summary>Removes all elements from the <see cref="T:System.Collections.IDictionary" />.</summary>
		// Token: 0x06000573 RID: 1395 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000573")]
		[Address(RVA = "0x7AAD20", Offset = "0x7AA120", VA = "0x107AAD20", Slot = "25")]
		void IDictionary.Clear()
		{
		}

		/// <summary>Determines whether the <see cref="T:System.Collections.IDictionary" /> contains an element with the specified key.</summary>
		/// <param name="key">The key to locate in the <see cref="T:System.Collections.IDictionary" />.</param>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Collections.IDictionary" /> contains an element with the key; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000574 RID: 1396 RVA: 0x000042F0 File Offset: 0x000024F0
		[Token(Token = "0x6000574")]
		[Address(RVA = "0x7AAD30", Offset = "0x7AA130", VA = "0x107AAD30", Slot = "23")]
		bool IDictionary.Contains(object key)
		{
			return default(bool);
		}

		/// <summary>Returns an enumerator for this class.</summary>
		/// <returns>An enumerator of type <see cref="T:System.Collections.IEnumerator" />.</returns>
		// Token: 0x06000575 RID: 1397 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000575")]
		[Address(RVA = "0x7AADB0", Offset = "0x7AA1B0", VA = "0x107AADB0", Slot = "27")]
		IDictionaryEnumerator IDictionary.GetEnumerator()
		{
			return null;
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Collections.IDictionary" /> is read-only.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Collections.IDictionary" /> is read-only; otherwise, <see langword="false" />.</returns>
		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x06000576 RID: 1398 RVA: 0x00004308 File Offset: 0x00002508
		[Token(Token = "0x170000D5")]
		bool IDictionary.IsReadOnly
		{
			[Token(Token = "0x6000576")]
			[Address(RVA = "0x7AAE90", Offset = "0x7AA290", VA = "0x107AAE90", Slot = "26")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets or sets the element with the specified key.</summary>
		/// <param name="key">The key of the element to get or set.</param>
		/// <returns>The element with the specified key.</returns>
		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x06000577 RID: 1399 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000578 RID: 1400 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000D6")]
		object IDictionary.Item
		{
			[Token(Token = "0x6000577")]
			[Address(RVA = "0x7AAEA0", Offset = "0x7AA2A0", VA = "0x107AAEA0", Slot = "19")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000578")]
			[Address(RVA = "0x7AB080", Offset = "0x7AA480", VA = "0x107AB080", Slot = "20")]
			set
			{
			}
		}

		/// <summary>Gets an <see cref="T:System.Collections.ICollection" /> containing the keys of the <see cref="T:System.Collections.IDictionary" />.</summary>
		/// <returns>An <see cref="T:System.Collections.ICollection" /> containing the keys of the <see cref="T:System.Collections.IDictionary" />.</returns>
		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x06000579 RID: 1401 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000D7")]
		ICollection IDictionary.Keys
		{
			[Token(Token = "0x6000579")]
			[Address(RVA = "0x7AAF10", Offset = "0x7AA310", VA = "0x107AAF10", Slot = "21")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets an <see cref="T:System.Collections.ICollection" /> containing the values in the <see cref="T:System.Collections.IDictionary" />.</summary>
		/// <returns>An <see cref="T:System.Collections.ICollection" /> containing the values in the <see cref="T:System.Collections.IDictionary" />.</returns>
		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x0600057A RID: 1402 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000D8")]
		ICollection IDictionary.Values
		{
			[Token(Token = "0x600057A")]
			[Address(RVA = "0x7AAFE0", Offset = "0x7AA3E0", VA = "0x107AAFE0", Slot = "22")]
			get
			{
				return null;
			}
		}

		/// <summary>Removes the element with the specified key from the <see cref="T:System.Collections.IDictionary" />.</summary>
		/// <param name="key">The key of the element to remove.</param>
		// Token: 0x0600057B RID: 1403 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600057B")]
		[Address(RVA = "0x7AAE00", Offset = "0x7AA200", VA = "0x107AAE00", Slot = "28")]
		void IDictionary.Remove(object key)
		{
		}

		/// <summary>Returns an <see cref="T:System.Collections.IEnumerator" /> for the <see cref="T:System.Collections.IDictionary" />.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> for the <see cref="T:System.Collections.IDictionary" />.</returns>
		// Token: 0x0600057C RID: 1404 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600057C")]
		[Address(RVA = "0x7AB3C0", Offset = "0x7AA7C0", VA = "0x107AB3C0", Slot = "7")]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		/// <summary>Adds an item to the <see cref="T:System.Collections.IList" />.</summary>
		/// <param name="value">The item to add to the collection.</param>
		/// <returns>The position into which the new element was inserted.</returns>
		// Token: 0x0600057D RID: 1405 RVA: 0x00004320 File Offset: 0x00002520
		[Token(Token = "0x600057D")]
		[Address(RVA = "0x7AB3E0", Offset = "0x7AA7E0", VA = "0x107AB3E0", Slot = "10")]
		int IList.Add(object value)
		{
			return 0;
		}

		/// <summary>Removes all items from the collection.</summary>
		/// <exception cref="T:System.NotSupportedException">The collection is read-only.</exception>
		// Token: 0x0600057E RID: 1406 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600057E")]
		[Address(RVA = "0x7AAD20", Offset = "0x7AA120", VA = "0x107AAD20", Slot = "12")]
		void IList.Clear()
		{
		}

		/// <summary>Determines whether the collection contains a specific value.</summary>
		/// <param name="value">The item to locate in the collection.</param>
		/// <returns>
		///   <see langword="true" /> if the item is found in the collection; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600057F RID: 1407 RVA: 0x00004338 File Offset: 0x00002538
		[Token(Token = "0x600057F")]
		[Address(RVA = "0x7AB460", Offset = "0x7AA860", VA = "0x107AB460", Slot = "11")]
		bool IList.Contains(object value)
		{
			return default(bool);
		}

		/// <summary>Determines the index of a specified item in the collection.</summary>
		/// <param name="value">The item to locate in the collection.</param>
		/// <returns>The index of <paramref name="value" /> if found in the list, otherwise -1.</returns>
		// Token: 0x06000580 RID: 1408 RVA: 0x00004350 File Offset: 0x00002550
		[Token(Token = "0x6000580")]
		[Address(RVA = "0x7AB500", Offset = "0x7AA900", VA = "0x107AB500", Slot = "15")]
		int IList.IndexOf(object value)
		{
			return 0;
		}

		/// <summary>Inserts an item into the collection at a specified index.</summary>
		/// <param name="index">The zero-based index at which <paramref name="value" /> should be inserted.</param>
		/// <param name="value">The item to insert into the collection.</param>
		/// <exception cref="T:System.NotSupportedException">The collection is read-only.</exception>
		// Token: 0x06000581 RID: 1409 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000581")]
		[Address(RVA = "0x7AB590", Offset = "0x7AA990", VA = "0x107AB590", Slot = "16")]
		void IList.Insert(int index, object value)
		{
		}

		/// <summary>Gets a value indicating whether the collection is read-only.</summary>
		/// <returns>
		///   <see langword="true" /> if the collection is read-only; otherwise, <see langword="false" />.</returns>
		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06000582 RID: 1410 RVA: 0x00004368 File Offset: 0x00002568
		[Token(Token = "0x170000D9")]
		bool IList.IsReadOnly
		{
			[Token(Token = "0x6000582")]
			[Address(RVA = "0x7AAE90", Offset = "0x7AA290", VA = "0x107AAE90", Slot = "13")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value indicating whether the collection has a fixed size.</summary>
		/// <returns>
		///   <see langword="true" /> if the collection has a fixed size; otherwise, <see langword="false" />.</returns>
		// Token: 0x170000DA RID: 218
		// (get) Token: 0x06000583 RID: 1411 RVA: 0x00004380 File Offset: 0x00002580
		[Token(Token = "0x170000DA")]
		bool IList.IsFixedSize
		{
			[Token(Token = "0x6000583")]
			[Address(RVA = "0x7AAE90", Offset = "0x7AA290", VA = "0x107AAE90", Slot = "14")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Removes the first occurrence of a specified value from the collection.</summary>
		/// <param name="value">The item to remove from the collection.</param>
		/// <exception cref="T:System.NotSupportedException">The collection is read-only.</exception>
		// Token: 0x06000584 RID: 1412 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000584")]
		[Address(RVA = "0x7AB6D0", Offset = "0x7AAAD0", VA = "0x107AB6D0", Slot = "17")]
		void IList.Remove(object value)
		{
		}

		/// <summary>Removes the item at the specified index.</summary>
		/// <param name="index">The zero-based index of the item to remove.</param>
		/// <exception cref="T:System.NotSupportedException">The collection is read-only.</exception>
		// Token: 0x06000585 RID: 1413 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000585")]
		[Address(RVA = "0x7AB6C0", Offset = "0x7AAAC0", VA = "0x107AB6C0", Slot = "18")]
		void IList.RemoveAt(int index)
		{
		}

		/// <summary>Gets or sets an item from the collection at a specified index.</summary>
		/// <param name="index">The zero-based index of the item to get or set.</param>
		/// <returns>The element at the specified index.</returns>
		/// <exception cref="T:System.NotSupportedException">The collection is read-only.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="value" /> is not a <see cref="T:System.ComponentModel.PropertyDescriptor" />.</exception>
		/// <exception cref="T:System.IndexOutOfRangeException">
		///   <paramref name="index" /> is less than 0.  
		/// -or-  
		/// <paramref name="index" /> is equal to or greater than <see cref="P:System.ComponentModel.EventDescriptorCollection.Count" />.</exception>
		// Token: 0x170000DB RID: 219
		// (get) Token: 0x06000586 RID: 1414 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000587 RID: 1415 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000DB")]
		object IList.Item
		{
			[Token(Token = "0x6000586")]
			[Address(RVA = "0x7AB7C0", Offset = "0x7AABC0", VA = "0x107AB7C0", Slot = "8")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000587")]
			[Address(RVA = "0x7AB7E0", Offset = "0x7AABE0", VA = "0x107AB7E0", Slot = "9")]
			set
			{
			}
		}

		// Token: 0x06000588 RID: 1416 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000588")]
		[Address(RVA = "0x7AB980", Offset = "0x7AAD80", VA = "0x107AB980")]
		static PropertyDescriptorCollection()
		{
		}

		/// <summary>Specifies an empty collection that you can use instead of creating a new one with no items. This <see langword="static" /> field is read-only.</summary>
		// Token: 0x040003A8 RID: 936
		[Token(Token = "0x40003A8")]
		public static readonly PropertyDescriptorCollection Empty;

		// Token: 0x040003A9 RID: 937
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40003A9")]
		private IDictionary cachedFoundProperties;

		// Token: 0x040003AA RID: 938
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40003AA")]
		private bool cachedIgnoreCase;

		// Token: 0x040003AB RID: 939
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40003AB")]
		private PropertyDescriptor[] properties;

		// Token: 0x040003AC RID: 940
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40003AC")]
		private int propCount;

		// Token: 0x040003AD RID: 941
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40003AD")]
		private string[] namedSort;

		// Token: 0x040003AE RID: 942
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40003AE")]
		private IComparer comparer;

		// Token: 0x040003AF RID: 943
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40003AF")]
		private bool propsOwned;

		// Token: 0x040003B0 RID: 944
		[FieldOffset(Offset = "0x21")]
		[Token(Token = "0x40003B0")]
		private bool needSort;

		// Token: 0x040003B1 RID: 945
		[FieldOffset(Offset = "0x22")]
		[Token(Token = "0x40003B1")]
		private bool readOnly;

		// Token: 0x020000FD RID: 253
		[Token(Token = "0x20000FD")]
		private class PropertyDescriptorEnumerator : IDictionaryEnumerator, IEnumerator
		{
			// Token: 0x06000589 RID: 1417 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000589")]
			[Address(RVA = "0x5AC320", Offset = "0x5AB720", VA = "0x105AC320")]
			public PropertyDescriptorEnumerator(PropertyDescriptorCollection owner)
			{
			}

			// Token: 0x170000DC RID: 220
			// (get) Token: 0x0600058A RID: 1418 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170000DC")]
			public object Current
			{
				[Token(Token = "0x600058A")]
				[Address(RVA = "0x7ABBF0", Offset = "0x7AAFF0", VA = "0x107ABBF0", Slot = "8")]
				get
				{
					return null;
				}
			}

			// Token: 0x170000DD RID: 221
			// (get) Token: 0x0600058B RID: 1419 RVA: 0x00004398 File Offset: 0x00002598
			[Token(Token = "0x170000DD")]
			public DictionaryEntry Entry
			{
				[Token(Token = "0x600058B")]
				[Address(RVA = "0x7ABC90", Offset = "0x7AB090", VA = "0x107ABC90", Slot = "6")]
				get
				{
					return default(DictionaryEntry);
				}
			}

			// Token: 0x170000DE RID: 222
			// (get) Token: 0x0600058C RID: 1420 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170000DE")]
			public object Key
			{
				[Token(Token = "0x600058C")]
				[Address(RVA = "0x7ABD00", Offset = "0x7AB100", VA = "0x107ABD00", Slot = "4")]
				get
				{
					return null;
				}
			}

			// Token: 0x170000DF RID: 223
			// (get) Token: 0x0600058D RID: 1421 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170000DF")]
			public object Value
			{
				[Token(Token = "0x600058D")]
				[Address(RVA = "0x7ABD00", Offset = "0x7AB100", VA = "0x107ABD00", Slot = "5")]
				get
				{
					return null;
				}
			}

			// Token: 0x0600058E RID: 1422 RVA: 0x000043B0 File Offset: 0x000025B0
			[Token(Token = "0x600058E")]
			[Address(RVA = "0x7ABBC0", Offset = "0x7AAFC0", VA = "0x107ABBC0", Slot = "7")]
			public bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x0600058F RID: 1423 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600058F")]
			[Address(RVA = "0x548150", Offset = "0x547550", VA = "0x10548150", Slot = "9")]
			public void Reset()
			{
			}

			// Token: 0x040003B2 RID: 946
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40003B2")]
			private PropertyDescriptorCollection owner;

			// Token: 0x040003B3 RID: 947
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40003B3")]
			private int index;
		}
	}
}
