using System;
using Cpp2IlInjected;

namespace System.Collections
{
	/// <summary>Provides the <see langword="abstract" /> base class for a strongly typed collection.</summary>
	// Token: 0x0200054F RID: 1359
	[Token(Token = "0x200054F")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public abstract class CollectionBase : IList, ICollection, IEnumerable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.CollectionBase" /> class with the default initial capacity.</summary>
		// Token: 0x060027C8 RID: 10184 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60027C8")]
		[Address(RVA = "0x99B6F0", Offset = "0x99AAF0", VA = "0x1099B6F0")]
		protected CollectionBase()
		{
		}

		/// <summary>Gets an <see cref="T:System.Collections.ArrayList" /> containing the list of elements in the <see cref="T:System.Collections.CollectionBase" /> instance.</summary>
		/// <returns>An <see cref="T:System.Collections.ArrayList" /> representing the <see cref="T:System.Collections.CollectionBase" /> instance itself.  
		///  Retrieving the value of this property is an O(1) operation.</returns>
		// Token: 0x170005D4 RID: 1492
		// (get) Token: 0x060027C9 RID: 10185 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170005D4")]
		protected ArrayList InnerList
		{
			[Token(Token = "0x60027C9")]
			[Address(RVA = "0x99B770", Offset = "0x99AB70", VA = "0x1099B770")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets an <see cref="T:System.Collections.IList" /> containing the list of elements in the <see cref="T:System.Collections.CollectionBase" /> instance.</summary>
		/// <returns>An <see cref="T:System.Collections.IList" /> representing the <see cref="T:System.Collections.CollectionBase" /> instance itself.</returns>
		// Token: 0x170005D5 RID: 1493
		// (get) Token: 0x060027CA RID: 10186 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170005D5")]
		protected IList List
		{
			[Token(Token = "0x60027CA")]
			[Address(RVA = "0x2903E0", Offset = "0x28F7E0", VA = "0x102903E0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the number of elements contained in the <see cref="T:System.Collections.CollectionBase" /> instance. This property cannot be overridden.</summary>
		/// <returns>The number of elements contained in the <see cref="T:System.Collections.CollectionBase" /> instance.  
		///  Retrieving the value of this property is an O(1) operation.</returns>
		// Token: 0x170005D6 RID: 1494
		// (get) Token: 0x060027CB RID: 10187 RVA: 0x00015990 File Offset: 0x00013B90
		[Token(Token = "0x170005D6")]
		public int Count
		{
			[Token(Token = "0x60027CB")]
			[Address(RVA = "0x99B740", Offset = "0x99AB40", VA = "0x1099B740", Slot = "16")]
			get
			{
				return 0;
			}
		}

		/// <summary>Removes all objects from the <see cref="T:System.Collections.CollectionBase" /> instance. This method cannot be overridden.</summary>
		// Token: 0x060027CC RID: 10188 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60027CC")]
		[Address(RVA = "0x99A8A0", Offset = "0x999CA0", VA = "0x1099A8A0", Slot = "8")]
		public void Clear()
		{
		}

		/// <summary>Removes the element at the specified index of the <see cref="T:System.Collections.CollectionBase" /> instance. This method is not overridable.</summary>
		/// <param name="index">The zero-based index of the element to remove.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than zero.  
		/// -or-  
		/// <paramref name="index" /> is equal to or greater than <see cref="P:System.Collections.CollectionBase.Count" />.</exception>
		// Token: 0x060027CD RID: 10189 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60027CD")]
		[Address(RVA = "0x99AA00", Offset = "0x999E00", VA = "0x1099AA00", Slot = "14")]
		public void RemoveAt(int index)
		{
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Collections.CollectionBase" /> is read-only.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Collections.CollectionBase" /> is read-only; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x170005D7 RID: 1495
		// (get) Token: 0x060027CE RID: 10190 RVA: 0x000159A8 File Offset: 0x00013BA8
		[Token(Token = "0x170005D7")]
		bool IList.IsReadOnly
		{
			[Token(Token = "0x60027CE")]
			[Address(RVA = "0x99B3D0", Offset = "0x99A7D0", VA = "0x1099B3D0", Slot = "9")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Collections.CollectionBase" /> has a fixed size.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Collections.CollectionBase" /> has a fixed size; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x170005D8 RID: 1496
		// (get) Token: 0x060027CF RID: 10191 RVA: 0x000159C0 File Offset: 0x00013BC0
		[Token(Token = "0x170005D8")]
		bool IList.IsFixedSize
		{
			[Token(Token = "0x60027CF")]
			[Address(RVA = "0x99B360", Offset = "0x99A760", VA = "0x1099B360", Slot = "10")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets an object that can be used to synchronize access to the <see cref="T:System.Collections.CollectionBase" />.</summary>
		/// <returns>An object that can be used to synchronize access to the <see cref="T:System.Collections.CollectionBase" />.</returns>
		// Token: 0x170005D9 RID: 1497
		// (get) Token: 0x060027D0 RID: 10192 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170005D9")]
		object ICollection.SyncRoot
		{
			[Token(Token = "0x60027D0")]
			[Address(RVA = "0x99AC50", Offset = "0x99A050", VA = "0x1099AC50", Slot = "17")]
			get
			{
				return null;
			}
		}

		/// <summary>Copies the entire <see cref="T:System.Collections.CollectionBase" /> to a compatible one-dimensional <see cref="T:System.Array" />, starting at the specified index of the target array.</summary>
		/// <param name="array">The one-dimensional <see cref="T:System.Array" /> that is the destination of the elements copied from <see cref="T:System.Collections.CollectionBase" />. The <see cref="T:System.Array" /> must have zero-based indexing.</param>
		/// <param name="index">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than zero.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="array" /> is multidimensional.  
		/// -or-  
		/// The number of elements in the source <see cref="T:System.Collections.CollectionBase" /> is greater than the available space from <paramref name="index" /> to the end of the destination <paramref name="array" />.</exception>
		/// <exception cref="T:System.InvalidCastException">The type of the source <see cref="T:System.Collections.CollectionBase" /> cannot be cast automatically to the type of the destination <paramref name="array" />.</exception>
		// Token: 0x060027D1 RID: 10193 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60027D1")]
		[Address(RVA = "0x99ABE0", Offset = "0x999FE0", VA = "0x1099ABE0", Slot = "15")]
		void ICollection.CopyTo(Array array, int index)
		{
		}

		/// <summary>Gets or sets the element at the specified index.</summary>
		/// <param name="index">The zero-based index of the element to get or set.</param>
		/// <returns>The element at the specified index.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than zero.  
		/// -or-  
		/// <paramref name="index" /> is equal to or greater than <see cref="P:System.Collections.CollectionBase.Count" />.</exception>
		// Token: 0x170005DA RID: 1498
		// (get) Token: 0x060027D2 RID: 10194 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x060027D3 RID: 10195 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170005DA")]
		object IList.Item
		{
			[Token(Token = "0x60027D2")]
			[Address(RVA = "0x99B440", Offset = "0x99A840", VA = "0x1099B440", Slot = "4")]
			get
			{
				return null;
			}
			[Token(Token = "0x60027D3")]
			[Address(RVA = "0x99B500", Offset = "0x99A900", VA = "0x1099B500", Slot = "5")]
			set
			{
			}
		}

		/// <summary>Determines whether the <see cref="T:System.Collections.CollectionBase" /> contains a specific element.</summary>
		/// <param name="value">The <see cref="T:System.Object" /> to locate in the <see cref="T:System.Collections.CollectionBase" />.</param>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Collections.CollectionBase" /> contains the specified <paramref name="value" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x060027D4 RID: 10196 RVA: 0x000159D8 File Offset: 0x00013BD8
		[Token(Token = "0x60027D4")]
		[Address(RVA = "0x99AEA0", Offset = "0x99A2A0", VA = "0x1099AEA0", Slot = "7")]
		bool IList.Contains(object value)
		{
			return default(bool);
		}

		/// <summary>Adds an object to the end of the <see cref="T:System.Collections.CollectionBase" />.</summary>
		/// <param name="value">The <see cref="T:System.Object" /> to be added to the end of the <see cref="T:System.Collections.CollectionBase" />.</param>
		/// <returns>The <see cref="T:System.Collections.CollectionBase" /> index at which the <paramref name="value" /> has been added.</returns>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Collections.CollectionBase" /> is read-only.  
		///  -or-  
		///  The <see cref="T:System.Collections.CollectionBase" /> has a fixed size.</exception>
		// Token: 0x060027D5 RID: 10197 RVA: 0x000159F0 File Offset: 0x00013BF0
		[Token(Token = "0x60027D5")]
		[Address(RVA = "0x99ACC0", Offset = "0x99A0C0", VA = "0x1099ACC0", Slot = "6")]
		int IList.Add(object value)
		{
			return 0;
		}

		/// <summary>Removes the first occurrence of a specific object from the <see cref="T:System.Collections.CollectionBase" />.</summary>
		/// <param name="value">The <see cref="T:System.Object" /> to remove from the <see cref="T:System.Collections.CollectionBase" />.</param>
		/// <exception cref="T:System.ArgumentException">The <paramref name="value" /> parameter was not found in the <see cref="T:System.Collections.CollectionBase" /> object.</exception>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Collections.CollectionBase" /> is read-only.  
		///  -or-  
		///  The <see cref="T:System.Collections.CollectionBase" /> has a fixed size.</exception>
		// Token: 0x060027D6 RID: 10198 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60027D6")]
		[Address(RVA = "0x99B140", Offset = "0x99A540", VA = "0x1099B140", Slot = "13")]
		void IList.Remove(object value)
		{
		}

		/// <summary>Searches for the specified <see cref="T:System.Object" /> and returns the zero-based index of the first occurrence within the entire <see cref="T:System.Collections.CollectionBase" />.</summary>
		/// <param name="value">The <see cref="T:System.Object" /> to locate in the <see cref="T:System.Collections.CollectionBase" />.</param>
		/// <returns>The zero-based index of the first occurrence of <paramref name="value" /> within the entire <see cref="T:System.Collections.CollectionBase" />, if found; otherwise, -1.</returns>
		// Token: 0x060027D7 RID: 10199 RVA: 0x00015A08 File Offset: 0x00013C08
		[Token(Token = "0x60027D7")]
		[Address(RVA = "0x99AF10", Offset = "0x99A310", VA = "0x1099AF10", Slot = "11")]
		int IList.IndexOf(object value)
		{
			return 0;
		}

		/// <summary>Inserts an element into the <see cref="T:System.Collections.CollectionBase" /> at the specified index.</summary>
		/// <param name="index">The zero-based index at which <paramref name="value" /> should be inserted.</param>
		/// <param name="value">The <see cref="T:System.Object" /> to insert.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than zero.  
		/// -or-  
		/// <paramref name="index" /> is greater than <see cref="P:System.Collections.CollectionBase.Count" />.</exception>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Collections.CollectionBase" /> is read-only.  
		///  -or-  
		///  The <see cref="T:System.Collections.CollectionBase" /> has a fixed size.</exception>
		// Token: 0x060027D8 RID: 10200 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60027D8")]
		[Address(RVA = "0x99AF80", Offset = "0x99A380", VA = "0x1099AF80", Slot = "12")]
		void IList.Insert(int index, object value)
		{
		}

		/// <summary>Returns an enumerator that iterates through the <see cref="T:System.Collections.CollectionBase" /> instance.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> for the <see cref="T:System.Collections.CollectionBase" /> instance.</returns>
		// Token: 0x060027D9 RID: 10201 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60027D9")]
		[Address(RVA = "0x99A930", Offset = "0x999D30", VA = "0x1099A930", Slot = "18")]
		public IEnumerator GetEnumerator()
		{
			return null;
		}

		/// <summary>Performs additional custom processes before setting a value in the <see cref="T:System.Collections.CollectionBase" /> instance.</summary>
		/// <param name="index">The zero-based index at which <paramref name="oldValue" /> can be found.</param>
		/// <param name="oldValue">The value to replace with <paramref name="newValue" />.</param>
		/// <param name="newValue">The new value of the element at <paramref name="index" />.</param>
		// Token: 0x060027DA RID: 10202 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60027DA")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "19")]
		protected virtual void OnSet(int index, object oldValue, object newValue)
		{
		}

		/// <summary>Performs additional custom processes before inserting a new element into the <see cref="T:System.Collections.CollectionBase" /> instance.</summary>
		/// <param name="index">The zero-based index at which to insert <paramref name="value" />.</param>
		/// <param name="value">The new value of the element at <paramref name="index" />.</param>
		// Token: 0x060027DB RID: 10203 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60027DB")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "20")]
		protected virtual void OnInsert(int index, object value)
		{
		}

		/// <summary>Performs additional custom processes when clearing the contents of the <see cref="T:System.Collections.CollectionBase" /> instance.</summary>
		// Token: 0x060027DC RID: 10204 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60027DC")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "21")]
		protected virtual void OnClear()
		{
		}

		/// <summary>Performs additional custom processes when removing an element from the <see cref="T:System.Collections.CollectionBase" /> instance.</summary>
		/// <param name="index">The zero-based index at which <paramref name="value" /> can be found.</param>
		/// <param name="value">The value of the element to remove from <paramref name="index" />.</param>
		// Token: 0x060027DD RID: 10205 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60027DD")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "22")]
		protected virtual void OnRemove(int index, object value)
		{
		}

		/// <summary>Performs additional custom processes when validating a value.</summary>
		/// <param name="value">The object to validate.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="value" /> is <see langword="null" />.</exception>
		// Token: 0x060027DE RID: 10206 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60027DE")]
		[Address(RVA = "0x99A9A0", Offset = "0x999DA0", VA = "0x1099A9A0", Slot = "23")]
		protected virtual void OnValidate(object value)
		{
		}

		/// <summary>Performs additional custom processes after setting a value in the <see cref="T:System.Collections.CollectionBase" /> instance.</summary>
		/// <param name="index">The zero-based index at which <paramref name="oldValue" /> can be found.</param>
		/// <param name="oldValue">The value to replace with <paramref name="newValue" />.</param>
		/// <param name="newValue">The new value of the element at <paramref name="index" />.</param>
		// Token: 0x060027DF RID: 10207 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60027DF")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "24")]
		protected virtual void OnSetComplete(int index, object oldValue, object newValue)
		{
		}

		/// <summary>Performs additional custom processes after inserting a new element into the <see cref="T:System.Collections.CollectionBase" /> instance.</summary>
		/// <param name="index">The zero-based index at which to insert <paramref name="value" />.</param>
		/// <param name="value">The new value of the element at <paramref name="index" />.</param>
		// Token: 0x060027E0 RID: 10208 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60027E0")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "25")]
		protected virtual void OnInsertComplete(int index, object value)
		{
		}

		/// <summary>Performs additional custom processes after clearing the contents of the <see cref="T:System.Collections.CollectionBase" /> instance.</summary>
		// Token: 0x060027E1 RID: 10209 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60027E1")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "26")]
		protected virtual void OnClearComplete()
		{
		}

		/// <summary>Performs additional custom processes after removing an element from the <see cref="T:System.Collections.CollectionBase" /> instance.</summary>
		/// <param name="index">The zero-based index at which <paramref name="value" /> can be found.</param>
		/// <param name="value">The value of the element to remove from <paramref name="index" />.</param>
		// Token: 0x060027E2 RID: 10210 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60027E2")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "27")]
		protected virtual void OnRemoveComplete(int index, object value)
		{
		}

		// Token: 0x04001755 RID: 5973
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001755")]
		private ArrayList list;
	}
}
