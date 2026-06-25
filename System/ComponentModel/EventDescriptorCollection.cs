using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.ComponentModel
{
	/// <summary>Represents a collection of <see cref="T:System.ComponentModel.EventDescriptor" /> objects.</summary>
	// Token: 0x020000DE RID: 222
	[Token(Token = "0x20000DE")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0xCBC0", Offset = "0xBFC0")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0xCBC0", Offset = "0xBFC0")]
	public class EventDescriptorCollection : ICollection, IEnumerable, IList
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.EventDescriptorCollection" /> class with the given array of <see cref="T:System.ComponentModel.EventDescriptor" /> objects.</summary>
		/// <param name="events">An array of type <see cref="T:System.ComponentModel.EventDescriptor" /> that provides the events for this collection.</param>
		// Token: 0x060004CB RID: 1227 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60004CB")]
		[Address(RVA = "0x7A19D0", Offset = "0x7A0DD0", VA = "0x107A19D0")]
		public EventDescriptorCollection(EventDescriptor[] events)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.EventDescriptorCollection" /> class with the given array of <see cref="T:System.ComponentModel.EventDescriptor" /> objects. The collection is optionally read-only.</summary>
		/// <param name="events">An array of type <see cref="T:System.ComponentModel.EventDescriptor" /> that provides the events for this collection.</param>
		/// <param name="readOnly">
		///   <see langword="true" /> to specify a read-only collection; otherwise, <see langword="false" />.</param>
		// Token: 0x060004CC RID: 1228 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60004CC")]
		[Address(RVA = "0x7A1A40", Offset = "0x7A0E40", VA = "0x107A1A40")]
		public EventDescriptorCollection(EventDescriptor[] events, bool readOnly)
		{
		}

		/// <summary>Gets the number of event descriptors in the collection.</summary>
		/// <returns>The number of event descriptors in the collection.</returns>
		// Token: 0x170000AB RID: 171
		// (get) Token: 0x060004CD RID: 1229 RVA: 0x00003FF0 File Offset: 0x000021F0
		[Token(Token = "0x170000AB")]
		public int Count
		{
			[Token(Token = "0x60004CD")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets or sets the event with the specified index number.</summary>
		/// <param name="index">The zero-based index number of the <see cref="T:System.ComponentModel.EventDescriptor" /> to get or set.</param>
		/// <returns>The <see cref="T:System.ComponentModel.EventDescriptor" /> with the specified index number.</returns>
		/// <exception cref="T:System.IndexOutOfRangeException">
		///   <paramref name="index" /> is not a valid index for <see cref="P:System.ComponentModel.EventDescriptorCollection.Item(System.Int32)" />.</exception>
		// Token: 0x170000AC RID: 172
		// (get) Token: 0x060004CE RID: 1230 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000AC")]
		public virtual EventDescriptor Item
		{
			[Token(Token = "0x60004CE")]
			[Address(RVA = "0x7A1AC0", Offset = "0x7A0EC0", VA = "0x107A1AC0", Slot = "19")]
			get
			{
				return null;
			}
		}

		/// <summary>Adds an <see cref="T:System.ComponentModel.EventDescriptor" /> to the end of the collection.</summary>
		/// <param name="value">An <see cref="T:System.ComponentModel.EventDescriptor" /> to add to the collection.</param>
		/// <returns>The position of the <see cref="T:System.ComponentModel.EventDescriptor" /> within the collection.</returns>
		/// <exception cref="T:System.NotSupportedException">The collection is read-only.</exception>
		// Token: 0x060004CF RID: 1231 RVA: 0x00004008 File Offset: 0x00002208
		[Token(Token = "0x60004CF")]
		[Address(RVA = "0x7A0980", Offset = "0x79FD80", VA = "0x107A0980")]
		public int Add(EventDescriptor value)
		{
			return 0;
		}

		/// <summary>Removes all objects from the collection.</summary>
		/// <exception cref="T:System.NotSupportedException">The collection is read-only.</exception>
		// Token: 0x060004D0 RID: 1232 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60004D0")]
		[Address(RVA = "0x7A0A50", Offset = "0x79FE50", VA = "0x107A0A50")]
		public void Clear()
		{
		}

		/// <summary>Returns whether the collection contains the given <see cref="T:System.ComponentModel.EventDescriptor" />.</summary>
		/// <param name="value">The <see cref="T:System.ComponentModel.EventDescriptor" /> to find within the collection.</param>
		/// <returns>
		///   <see langword="true" /> if the collection contains the <paramref name="value" /> parameter given; otherwise, <see langword="false" />.</returns>
		// Token: 0x060004D1 RID: 1233 RVA: 0x00004020 File Offset: 0x00002220
		[Token(Token = "0x60004D1")]
		[Address(RVA = "0x7A0AB0", Offset = "0x79FEB0", VA = "0x107A0AB0")]
		public bool Contains(EventDescriptor value)
		{
			return default(bool);
		}

		/// <summary>Copies the elements of the collection to an <see cref="T:System.Array" />, starting at a particular <see cref="T:System.Array" /> index.</summary>
		/// <param name="array">The one-dimensional <see cref="T:System.Array" /> that is the destination of the elements copied from collection. The <see cref="T:System.Array" /> must have zero-based indexing.</param>
		/// <param name="index">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		// Token: 0x060004D2 RID: 1234 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60004D2")]
		[Address(RVA = "0x7A12B0", Offset = "0x7A06B0", VA = "0x107A12B0", Slot = "4")]
		void ICollection.CopyTo(Array array, int index)
		{
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60004D3")]
		[Address(RVA = "0x7A0B00", Offset = "0x79FF00", VA = "0x107A0B00")]
		private void EnsureEventsOwned()
		{
		}

		// Token: 0x060004D4 RID: 1236 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60004D4")]
		[Address(RVA = "0x7A0B80", Offset = "0x79FF80", VA = "0x107A0B80")]
		private void EnsureSize(int sizeNeeded)
		{
		}

		/// <summary>Returns the index of the given <see cref="T:System.ComponentModel.EventDescriptor" />.</summary>
		/// <param name="value">The <see cref="T:System.ComponentModel.EventDescriptor" /> to find within the collection.</param>
		/// <returns>The index of the given <see cref="T:System.ComponentModel.EventDescriptor" /> within the collection.</returns>
		// Token: 0x060004D5 RID: 1237 RVA: 0x00004038 File Offset: 0x00002238
		[Token(Token = "0x60004D5")]
		[Address(RVA = "0x7A0CD0", Offset = "0x7A00D0", VA = "0x107A0CD0")]
		public int IndexOf(EventDescriptor value)
		{
			return 0;
		}

		/// <summary>Inserts an <see cref="T:System.ComponentModel.EventDescriptor" /> to the collection at a specified index.</summary>
		/// <param name="index">The index within the collection in which to insert the <paramref name="value" /> parameter.</param>
		/// <param name="value">An <see cref="T:System.ComponentModel.EventDescriptor" /> to insert into the collection.</param>
		/// <exception cref="T:System.NotSupportedException">The collection is read-only.</exception>
		// Token: 0x060004D6 RID: 1238 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60004D6")]
		[Address(RVA = "0x7A0D10", Offset = "0x7A0110", VA = "0x107A0D10")]
		public void Insert(int index, EventDescriptor value)
		{
		}

		/// <summary>Removes the specified <see cref="T:System.ComponentModel.EventDescriptor" /> from the collection.</summary>
		/// <param name="value">The <see cref="T:System.ComponentModel.EventDescriptor" /> to remove from the collection.</param>
		/// <exception cref="T:System.NotSupportedException">The collection is read-only.</exception>
		// Token: 0x060004D7 RID: 1239 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60004D7")]
		[Address(RVA = "0x7A1210", Offset = "0x7A0610", VA = "0x107A1210")]
		public void Remove(EventDescriptor value)
		{
		}

		/// <summary>Removes the <see cref="T:System.ComponentModel.EventDescriptor" /> at the specified index from the collection.</summary>
		/// <param name="index">The index of the <see cref="T:System.ComponentModel.EventDescriptor" /> to remove.</param>
		/// <exception cref="T:System.NotSupportedException">The collection is read-only.</exception>
		// Token: 0x060004D8 RID: 1240 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60004D8")]
		[Address(RVA = "0x7A1160", Offset = "0x7A0560", VA = "0x107A1160")]
		public void RemoveAt(int index)
		{
		}

		/// <summary>Gets an enumerator for this <see cref="T:System.ComponentModel.EventDescriptorCollection" />.</summary>
		/// <returns>An enumerator that implements <see cref="T:System.Collections.IEnumerator" />.</returns>
		// Token: 0x060004D9 RID: 1241 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004D9")]
		[Address(RVA = "0x7A0C50", Offset = "0x7A0050", VA = "0x107A0C50")]
		public IEnumerator GetEnumerator()
		{
			return null;
		}

		/// <summary>Sorts the members of this <see cref="T:System.ComponentModel.EventDescriptorCollection" />. The specified order is applied first, followed by the default sort for this collection, which is usually alphabetical.</summary>
		/// <param name="names">An array of strings describing the order in which to sort the <see cref="T:System.ComponentModel.EventDescriptor" /> objects in this collection.</param>
		// Token: 0x060004DA RID: 1242 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60004DA")]
		[Address(RVA = "0x7A0E60", Offset = "0x7A0260", VA = "0x107A0E60")]
		protected void InternalSort(string[] names)
		{
		}

		/// <summary>Sorts the members of this <see cref="T:System.ComponentModel.EventDescriptorCollection" />, using the specified <see cref="T:System.Collections.IComparer" />.</summary>
		/// <param name="sorter">A comparer to use to sort the <see cref="T:System.ComponentModel.EventDescriptor" /> objects in this collection.</param>
		// Token: 0x060004DB RID: 1243 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60004DB")]
		[Address(RVA = "0x7A0DF0", Offset = "0x7A01F0", VA = "0x107A0DF0")]
		protected void InternalSort(IComparer sorter)
		{
		}

		/// <summary>Gets the number of elements contained in the collection.</summary>
		/// <returns>The number of elements contained in the collection.</returns>
		// Token: 0x170000AD RID: 173
		// (get) Token: 0x060004DC RID: 1244 RVA: 0x00004050 File Offset: 0x00002250
		[Token(Token = "0x170000AD")]
		int ICollection.Count
		{
			[Token(Token = "0x60004DC")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10", Slot = "5")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets an object that can be used to synchronize access to the collection.</summary>
		/// <returns>An object that can be used to synchronize access to the collection.</returns>
		// Token: 0x170000AE RID: 174
		// (get) Token: 0x060004DD RID: 1245 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000AE")]
		object ICollection.SyncRoot
		{
			[Token(Token = "0x60004DD")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "6")]
			get
			{
				return null;
			}
		}

		/// <summary>Returns an enumerator that iterates through a collection.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> that can be used to iterate through the collection.</returns>
		// Token: 0x060004DE RID: 1246 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004DE")]
		[Address(RVA = "0x7A12E0", Offset = "0x7A06E0", VA = "0x107A12E0", Slot = "7")]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		/// <summary>Gets or sets the element at the specified index.</summary>
		/// <param name="index">The zero-based index of the element to get or set.</param>
		/// <returns>The element at the specified index.</returns>
		/// <exception cref="T:System.NotSupportedException">The collection is read-only.</exception>
		/// <exception cref="T:System.IndexOutOfRangeException">
		///   <paramref name="index" /> is less than 0.  
		/// -or-  
		/// <paramref name="index" /> is equal to or greater than <see cref="P:System.ComponentModel.EventDescriptorCollection.Count" />.</exception>
		// Token: 0x170000AF RID: 175
		// (get) Token: 0x060004DF RID: 1247 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060004E0 RID: 1248 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000AF")]
		object IList.Item
		{
			[Token(Token = "0x60004DF")]
			[Address(RVA = "0x7A17E0", Offset = "0x7A0BE0", VA = "0x107A17E0", Slot = "8")]
			get
			{
				return null;
			}
			[Token(Token = "0x60004E0")]
			[Address(RVA = "0x7A1800", Offset = "0x7A0C00", VA = "0x107A1800", Slot = "9")]
			set
			{
			}
		}

		/// <summary>Adds an item to the collection.</summary>
		/// <param name="value">The <see cref="T:System.Object" /> to add to the collection.</param>
		/// <returns>The position into which the new element was inserted.</returns>
		/// <exception cref="T:System.NotSupportedException">The collection is read-only.</exception>
		// Token: 0x060004E1 RID: 1249 RVA: 0x00004068 File Offset: 0x00002268
		[Token(Token = "0x60004E1")]
		[Address(RVA = "0x7A1360", Offset = "0x7A0760", VA = "0x107A1360", Slot = "10")]
		int IList.Add(object value)
		{
			return 0;
		}

		/// <summary>Removes all the items from the collection.</summary>
		/// <exception cref="T:System.NotSupportedException">The collection is read-only.</exception>
		// Token: 0x060004E2 RID: 1250 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60004E2")]
		[Address(RVA = "0x7A0A50", Offset = "0x79FE50", VA = "0x107A0A50", Slot = "12")]
		void IList.Clear()
		{
		}

		/// <summary>Determines whether the collection contains a specific value.</summary>
		/// <param name="value">The <see cref="T:System.Object" /> to locate in the collection.</param>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Object" /> is found in the collection; otherwise, <see langword="false" />.</returns>
		// Token: 0x060004E3 RID: 1251 RVA: 0x00004080 File Offset: 0x00002280
		[Token(Token = "0x60004E3")]
		[Address(RVA = "0x7A1480", Offset = "0x7A0880", VA = "0x107A1480", Slot = "11")]
		bool IList.Contains(object value)
		{
			return default(bool);
		}

		/// <summary>Determines the index of a specific item in the collection.</summary>
		/// <param name="value">The <see cref="T:System.Object" /> to locate in the collection.</param>
		/// <returns>The index of <paramref name="value" /> if found in the list; otherwise, -1.</returns>
		// Token: 0x060004E4 RID: 1252 RVA: 0x00004098 File Offset: 0x00002298
		[Token(Token = "0x60004E4")]
		[Address(RVA = "0x7A1520", Offset = "0x7A0920", VA = "0x107A1520", Slot = "15")]
		int IList.IndexOf(object value)
		{
			return 0;
		}

		/// <summary>Inserts an item to the collection at the specified index.</summary>
		/// <param name="index">The zero-based index at which <paramref name="value" /> should be inserted.</param>
		/// <param name="value">The <see cref="T:System.Object" /> to insert into the collection.</param>
		/// <exception cref="T:System.NotSupportedException">The collection is read-only.</exception>
		// Token: 0x060004E5 RID: 1253 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60004E5")]
		[Address(RVA = "0x7A15B0", Offset = "0x7A09B0", VA = "0x107A15B0", Slot = "16")]
		void IList.Insert(int index, object value)
		{
		}

		/// <summary>Removes the first occurrence of a specific object from the collection.</summary>
		/// <param name="value">The <see cref="T:System.Object" /> to remove from the collection.</param>
		/// <exception cref="T:System.NotSupportedException">The collection is read-only.</exception>
		// Token: 0x060004E6 RID: 1254 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60004E6")]
		[Address(RVA = "0x7A16F0", Offset = "0x7A0AF0", VA = "0x107A16F0", Slot = "17")]
		void IList.Remove(object value)
		{
		}

		/// <summary>Removes the item at the specified index.</summary>
		/// <param name="index">The zero-based index of the item to remove.</param>
		/// <exception cref="T:System.NotSupportedException">The collection is read-only.</exception>
		// Token: 0x060004E7 RID: 1255 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60004E7")]
		[Address(RVA = "0x7A16E0", Offset = "0x7A0AE0", VA = "0x107A16E0", Slot = "18")]
		void IList.RemoveAt(int index)
		{
		}

		/// <summary>Gets a value indicating whether the collection is read-only.</summary>
		/// <returns>
		///   <see langword="true" /> if the collection is read-only; otherwise, <see langword="false" />.</returns>
		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x060004E8 RID: 1256 RVA: 0x000040B0 File Offset: 0x000022B0
		[Token(Token = "0x170000B0")]
		bool IList.IsReadOnly
		{
			[Token(Token = "0x60004E8")]
			[Address(RVA = "0x3922C0", Offset = "0x3916C0", VA = "0x103922C0", Slot = "13")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value indicating whether the collection has a fixed size.</summary>
		/// <returns>
		///   <see langword="true" /> if the collection has a fixed size; otherwise, <see langword="false" />.</returns>
		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x060004E9 RID: 1257 RVA: 0x000040C8 File Offset: 0x000022C8
		[Token(Token = "0x170000B1")]
		bool IList.IsFixedSize
		{
			[Token(Token = "0x60004E9")]
			[Address(RVA = "0x3922C0", Offset = "0x3916C0", VA = "0x103922C0", Slot = "14")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060004EA RID: 1258 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60004EA")]
		[Address(RVA = "0x7A1940", Offset = "0x7A0D40", VA = "0x107A1940")]
		static EventDescriptorCollection()
		{
		}

		// Token: 0x0400036F RID: 879
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400036F")]
		private EventDescriptor[] events;

		// Token: 0x04000370 RID: 880
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000370")]
		private string[] namedSort;

		// Token: 0x04000371 RID: 881
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000371")]
		private IComparer comparer;

		// Token: 0x04000372 RID: 882
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000372")]
		private bool eventsOwned;

		// Token: 0x04000373 RID: 883
		[FieldOffset(Offset = "0x15")]
		[Token(Token = "0x4000373")]
		private bool needSort;

		// Token: 0x04000374 RID: 884
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000374")]
		private int eventCount;

		// Token: 0x04000375 RID: 885
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000375")]
		private bool readOnly;

		/// <summary>Specifies an empty collection to use, rather than creating a new one with no items. This <see langword="static" /> field is read-only.</summary>
		// Token: 0x04000376 RID: 886
		[Token(Token = "0x4000376")]
		public static readonly EventDescriptorCollection Empty;
	}
}
