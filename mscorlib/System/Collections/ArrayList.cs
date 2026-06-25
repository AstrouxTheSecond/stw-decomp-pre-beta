using System;
using System.Diagnostics;
using Cpp2IlInjected;

namespace System.Collections
{
	/// <summary>Implements the <see cref="T:System.Collections.IList" /> interface using an array whose size is dynamically increased as required.</summary>
	// Token: 0x02000546 RID: 1350
	[Token(Token = "0x2000546")]
	[DebuggerTypeProxy(typeof(ArrayList.ArrayListDebugView))]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2E410", Offset = "0x2D810")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x2E410", Offset = "0x2D810")]
	[Attribute(Name = "DebuggerDisplayAttribute", RVA = "0x2E410", Offset = "0x2D810")]
	[Serializable]
	public class ArrayList : IList, ICollection, IEnumerable, ICloneable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.ArrayList" /> class that is empty and has the default initial capacity.</summary>
		// Token: 0x06002752 RID: 10066 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002752")]
		[Address(RVA = "0x98CC90", Offset = "0x98C090", VA = "0x1098CC90")]
		public ArrayList()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.ArrayList" /> class that is empty and has the specified initial capacity.</summary>
		/// <param name="capacity">The number of elements that the new list can initially store.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="capacity" /> is less than zero.</exception>
		// Token: 0x06002753 RID: 10067 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002753")]
		[Address(RVA = "0x98CBA0", Offset = "0x98BFA0", VA = "0x1098CBA0")]
		public ArrayList(int capacity)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.ArrayList" /> class that contains elements copied from the specified collection and that has the same initial capacity as the number of elements copied.</summary>
		/// <param name="c">The <see cref="T:System.Collections.ICollection" /> whose elements are copied to the new list.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="c" /> is <see langword="null" />.</exception>
		// Token: 0x06002754 RID: 10068 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002754")]
		[Address(RVA = "0x98CCF0", Offset = "0x98C0F0", VA = "0x1098CCF0")]
		public ArrayList(ICollection c)
		{
		}

		/// <summary>Gets or sets the number of elements that the <see cref="T:System.Collections.ArrayList" /> can contain.</summary>
		/// <returns>The number of elements that the <see cref="T:System.Collections.ArrayList" /> can contain.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <see cref="P:System.Collections.ArrayList.Capacity" /> is set to a value that is less than <see cref="P:System.Collections.ArrayList.Count" />.</exception>
		/// <exception cref="T:System.OutOfMemoryException">There is not enough memory available on the system.</exception>
		// Token: 0x170005BA RID: 1466
		// (set) Token: 0x06002755 RID: 10069 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170005BA")]
		public virtual int Capacity
		{
			[Token(Token = "0x6002755")]
			[Address(RVA = "0x98CED0", Offset = "0x98C2D0", VA = "0x1098CED0", Slot = "20")]
			set
			{
			}
		}

		/// <summary>Gets the number of elements actually contained in the <see cref="T:System.Collections.ArrayList" />.</summary>
		/// <returns>The number of elements actually contained in the <see cref="T:System.Collections.ArrayList" />.</returns>
		// Token: 0x170005BB RID: 1467
		// (get) Token: 0x06002756 RID: 10070 RVA: 0x00015708 File Offset: 0x00013908
		[Token(Token = "0x170005BB")]
		public virtual int Count
		{
			[Token(Token = "0x6002756")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "21")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Collections.ArrayList" /> has a fixed size.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Collections.ArrayList" /> has a fixed size; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x170005BC RID: 1468
		// (get) Token: 0x06002757 RID: 10071 RVA: 0x00015720 File Offset: 0x00013920
		[Token(Token = "0x170005BC")]
		public virtual bool IsFixedSize
		{
			[Token(Token = "0x6002757")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "22")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Collections.ArrayList" /> is read-only.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Collections.ArrayList" /> is read-only; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x170005BD RID: 1469
		// (get) Token: 0x06002758 RID: 10072 RVA: 0x00015738 File Offset: 0x00013938
		[Token(Token = "0x170005BD")]
		public virtual bool IsReadOnly
		{
			[Token(Token = "0x6002758")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "23")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets an object that can be used to synchronize access to the <see cref="T:System.Collections.ArrayList" />.</summary>
		/// <returns>An object that can be used to synchronize access to the <see cref="T:System.Collections.ArrayList" />.</returns>
		// Token: 0x170005BE RID: 1470
		// (get) Token: 0x06002759 RID: 10073 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170005BE")]
		public virtual object SyncRoot
		{
			[Token(Token = "0x6002759")]
			[Address(RVA = "0x98CE70", Offset = "0x98C270", VA = "0x1098CE70", Slot = "24")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the element at the specified index.</summary>
		/// <param name="index">The zero-based index of the element to get or set.</param>
		/// <returns>The element at the specified index.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than zero.  
		/// -or-  
		/// <paramref name="index" /> is equal to or greater than <see cref="P:System.Collections.ArrayList.Count" />.</exception>
		// Token: 0x170005BF RID: 1471
		// (get) Token: 0x0600275A RID: 10074 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x0600275B RID: 10075 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170005BF")]
		public virtual object Item
		{
			[Token(Token = "0x600275A")]
			[Address(RVA = "0x98CDD0", Offset = "0x98C1D0", VA = "0x1098CDD0", Slot = "25")]
			get
			{
				return null;
			}
			[Token(Token = "0x600275B")]
			[Address(RVA = "0x98CFA0", Offset = "0x98C3A0", VA = "0x1098CFA0", Slot = "26")]
			set
			{
			}
		}

		/// <summary>Creates an <see cref="T:System.Collections.ArrayList" /> wrapper for a specific <see cref="T:System.Collections.IList" />.</summary>
		/// <param name="list">The <see cref="T:System.Collections.IList" /> to wrap.</param>
		/// <returns>The <see cref="T:System.Collections.ArrayList" /> wrapper around the <see cref="T:System.Collections.IList" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="list" /> is <see langword="null" />.</exception>
		// Token: 0x0600275C RID: 10076 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600275C")]
		[Address(RVA = "0x98BD60", Offset = "0x98B160", VA = "0x1098BD60")]
		public static ArrayList Adapter(IList list)
		{
			return null;
		}

		/// <summary>Adds an object to the end of the <see cref="T:System.Collections.ArrayList" />.</summary>
		/// <param name="value">The <see cref="T:System.Object" /> to be added to the end of the <see cref="T:System.Collections.ArrayList" />. The value can be <see langword="null" />.</param>
		/// <returns>The <see cref="T:System.Collections.ArrayList" /> index at which the <paramref name="value" /> has been added.</returns>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Collections.ArrayList" /> is read-only.  
		///  -or-  
		///  The <see cref="T:System.Collections.ArrayList" /> has a fixed size.</exception>
		// Token: 0x0600275D RID: 10077 RVA: 0x00015750 File Offset: 0x00013950
		[Token(Token = "0x600275D")]
		[Address(RVA = "0x98BE10", Offset = "0x98B210", VA = "0x1098BE10", Slot = "27")]
		public virtual int Add(object value)
		{
			return 0;
		}

		/// <summary>Adds the elements of an <see cref="T:System.Collections.ICollection" /> to the end of the <see cref="T:System.Collections.ArrayList" />.</summary>
		/// <param name="c">The <see cref="T:System.Collections.ICollection" /> whose elements should be added to the end of the <see cref="T:System.Collections.ArrayList" />. The collection itself cannot be <see langword="null" />, but it can contain elements that are <see langword="null" />.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="c" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Collections.ArrayList" /> is read-only.  
		///  -or-  
		///  The <see cref="T:System.Collections.ArrayList" /> has a fixed size.</exception>
		// Token: 0x0600275E RID: 10078 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600275E")]
		[Address(RVA = "0x98BDE0", Offset = "0x98B1E0", VA = "0x1098BDE0", Slot = "28")]
		public virtual void AddRange(ICollection c)
		{
		}

		/// <summary>Removes all elements from the <see cref="T:System.Collections.ArrayList" />.</summary>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Collections.ArrayList" /> is read-only.  
		///  -or-  
		///  The <see cref="T:System.Collections.ArrayList" /> has a fixed size.</exception>
		// Token: 0x0600275F RID: 10079 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600275F")]
		[Address(RVA = "0x6C9650", Offset = "0x6C8A50", VA = "0x106C9650", Slot = "29")]
		public virtual void Clear()
		{
		}

		/// <summary>Creates a shallow copy of the <see cref="T:System.Collections.ArrayList" />.</summary>
		/// <returns>A shallow copy of the <see cref="T:System.Collections.ArrayList" />.</returns>
		// Token: 0x06002760 RID: 10080 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002760")]
		[Address(RVA = "0x98BEA0", Offset = "0x98B2A0", VA = "0x1098BEA0", Slot = "30")]
		public virtual object Clone()
		{
			return null;
		}

		/// <summary>Determines whether an element is in the <see cref="T:System.Collections.ArrayList" />.</summary>
		/// <param name="item">The <see cref="T:System.Object" /> to locate in the <see cref="T:System.Collections.ArrayList" />. The value can be <see langword="null" />.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="item" /> is found in the <see cref="T:System.Collections.ArrayList" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06002761 RID: 10081 RVA: 0x00015768 File Offset: 0x00013968
		[Token(Token = "0x6002761")]
		[Address(RVA = "0x98BFF0", Offset = "0x98B3F0", VA = "0x1098BFF0", Slot = "31")]
		public virtual bool Contains(object item)
		{
			return default(bool);
		}

		/// <summary>Copies the entire <see cref="T:System.Collections.ArrayList" /> to a compatible one-dimensional <see cref="T:System.Array" />, starting at the beginning of the target array.</summary>
		/// <param name="array">The one-dimensional <see cref="T:System.Array" /> that is the destination of the elements copied from <see cref="T:System.Collections.ArrayList" />. The <see cref="T:System.Array" /> must have zero-based indexing.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="array" /> is multidimensional.  
		/// -or-  
		/// The number of elements in the source <see cref="T:System.Collections.ArrayList" /> is greater than the number of elements that the destination <paramref name="array" /> can contain.</exception>
		/// <exception cref="T:System.InvalidCastException">The type of the source <see cref="T:System.Collections.ArrayList" /> cannot be cast automatically to the type of the destination <paramref name="array" />.</exception>
		// Token: 0x06002762 RID: 10082 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002762")]
		[Address(RVA = "0x98C200", Offset = "0x98B600", VA = "0x1098C200", Slot = "32")]
		public virtual void CopyTo(Array array)
		{
		}

		/// <summary>Copies the entire <see cref="T:System.Collections.ArrayList" /> to a compatible one-dimensional <see cref="T:System.Array" />, starting at the specified index of the target array.</summary>
		/// <param name="array">The one-dimensional <see cref="T:System.Array" /> that is the destination of the elements copied from <see cref="T:System.Collections.ArrayList" />. The <see cref="T:System.Array" /> must have zero-based indexing.</param>
		/// <param name="arrayIndex">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="arrayIndex" /> is less than zero.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="array" /> is multidimensional.  
		/// -or-  
		/// The number of elements in the source <see cref="T:System.Collections.ArrayList" /> is greater than the available space from <paramref name="arrayIndex" /> to the end of the destination <paramref name="array" />.</exception>
		/// <exception cref="T:System.InvalidCastException">The type of the source <see cref="T:System.Collections.ArrayList" /> cannot be cast automatically to the type of the destination <paramref name="array" />.</exception>
		// Token: 0x06002763 RID: 10083 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002763")]
		[Address(RVA = "0x98C0A0", Offset = "0x98B4A0", VA = "0x1098C0A0", Slot = "33")]
		public virtual void CopyTo(Array array, int arrayIndex)
		{
		}

		/// <summary>Copies a range of elements from the <see cref="T:System.Collections.ArrayList" /> to a compatible one-dimensional <see cref="T:System.Array" />, starting at the specified index of the target array.</summary>
		/// <param name="index">The zero-based index in the source <see cref="T:System.Collections.ArrayList" /> at which copying begins.</param>
		/// <param name="array">The one-dimensional <see cref="T:System.Array" /> that is the destination of the elements copied from <see cref="T:System.Collections.ArrayList" />. The <see cref="T:System.Array" /> must have zero-based indexing.</param>
		/// <param name="arrayIndex">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		/// <param name="count">The number of elements to copy.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than zero.  
		/// -or-  
		/// <paramref name="arrayIndex" /> is less than zero.  
		/// -or-  
		/// <paramref name="count" /> is less than zero.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="array" /> is multidimensional.  
		/// -or-  
		/// <paramref name="index" /> is equal to or greater than the <see cref="P:System.Collections.ArrayList.Count" /> of the source <see cref="T:System.Collections.ArrayList" />.  
		/// -or-  
		/// The number of elements from <paramref name="index" /> to the end of the source <see cref="T:System.Collections.ArrayList" /> is greater than the available space from <paramref name="arrayIndex" /> to the end of the destination <paramref name="array" />.</exception>
		/// <exception cref="T:System.InvalidCastException">The type of the source <see cref="T:System.Collections.ArrayList" /> cannot be cast automatically to the type of the destination <paramref name="array" />.</exception>
		// Token: 0x06002764 RID: 10084 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002764")]
		[Address(RVA = "0x98C130", Offset = "0x98B530", VA = "0x1098C130", Slot = "34")]
		public virtual void CopyTo(int index, Array array, int arrayIndex, int count)
		{
		}

		// Token: 0x06002765 RID: 10085 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002765")]
		[Address(RVA = "0x98C230", Offset = "0x98B630", VA = "0x1098C230")]
		private void EnsureCapacity(int min)
		{
		}

		/// <summary>Returns an enumerator for the entire <see cref="T:System.Collections.ArrayList" />.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> for the entire <see cref="T:System.Collections.ArrayList" />.</returns>
		// Token: 0x06002766 RID: 10086 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002766")]
		[Address(RVA = "0x98C290", Offset = "0x98B690", VA = "0x1098C290", Slot = "35")]
		public virtual IEnumerator GetEnumerator()
		{
			return null;
		}

		/// <summary>Searches for the specified <see cref="T:System.Object" /> and returns the zero-based index of the first occurrence within the entire <see cref="T:System.Collections.ArrayList" />.</summary>
		/// <param name="value">The <see cref="T:System.Object" /> to locate in the <see cref="T:System.Collections.ArrayList" />. The value can be <see langword="null" />.</param>
		/// <returns>The zero-based index of the first occurrence of <paramref name="value" /> within the entire <see cref="T:System.Collections.ArrayList" />, if found; otherwise, -1.</returns>
		// Token: 0x06002767 RID: 10087 RVA: 0x00015780 File Offset: 0x00013980
		[Token(Token = "0x6002767")]
		[Address(RVA = "0x98C390", Offset = "0x98B790", VA = "0x1098C390", Slot = "36")]
		public virtual int IndexOf(object value)
		{
			return 0;
		}

		/// <summary>Inserts an element into the <see cref="T:System.Collections.ArrayList" /> at the specified index.</summary>
		/// <param name="index">The zero-based index at which <paramref name="value" /> should be inserted.</param>
		/// <param name="value">The <see cref="T:System.Object" /> to insert. The value can be <see langword="null" />.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than zero.  
		/// -or-  
		/// <paramref name="index" /> is greater than <see cref="P:System.Collections.ArrayList.Count" />.</exception>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Collections.ArrayList" /> is read-only.  
		///  -or-  
		///  The <see cref="T:System.Collections.ArrayList" /> has a fixed size.</exception>
		// Token: 0x06002768 RID: 10088 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002768")]
		[Address(RVA = "0x98C500", Offset = "0x98B900", VA = "0x1098C500", Slot = "37")]
		public virtual void Insert(int index, object value)
		{
		}

		/// <summary>Inserts the elements of a collection into the <see cref="T:System.Collections.ArrayList" /> at the specified index.</summary>
		/// <param name="index">The zero-based index at which the new elements should be inserted.</param>
		/// <param name="c">The <see cref="T:System.Collections.ICollection" /> whose elements should be inserted into the <see cref="T:System.Collections.ArrayList" />. The collection itself cannot be <see langword="null" />, but it can contain elements that are <see langword="null" />.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="c" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than zero.  
		/// -or-  
		/// <paramref name="index" /> is greater than <see cref="P:System.Collections.ArrayList.Count" />.</exception>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Collections.ArrayList" /> is read-only.  
		///  -or-  
		///  The <see cref="T:System.Collections.ArrayList" /> has a fixed size.</exception>
		// Token: 0x06002769 RID: 10089 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002769")]
		[Address(RVA = "0x98C3B0", Offset = "0x98B7B0", VA = "0x1098C3B0", Slot = "38")]
		public virtual void InsertRange(int index, ICollection c)
		{
		}

		/// <summary>Returns a read-only <see cref="T:System.Collections.ArrayList" /> wrapper.</summary>
		/// <param name="list">The <see cref="T:System.Collections.ArrayList" /> to wrap.</param>
		/// <returns>A read-only <see cref="T:System.Collections.ArrayList" /> wrapper around <paramref name="list" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="list" /> is <see langword="null" />.</exception>
		// Token: 0x0600276A RID: 10090 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600276A")]
		[Address(RVA = "0x98C610", Offset = "0x98BA10", VA = "0x1098C610")]
		public static ArrayList ReadOnly(ArrayList list)
		{
			return null;
		}

		/// <summary>Removes the first occurrence of a specific object from the <see cref="T:System.Collections.ArrayList" />.</summary>
		/// <param name="obj">The <see cref="T:System.Object" /> to remove from the <see cref="T:System.Collections.ArrayList" />. The value can be <see langword="null" />.</param>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Collections.ArrayList" /> is read-only.  
		///  -or-  
		///  The <see cref="T:System.Collections.ArrayList" /> has a fixed size.</exception>
		// Token: 0x0600276B RID: 10091 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600276B")]
		[Address(RVA = "0x98C890", Offset = "0x98BC90", VA = "0x1098C890", Slot = "39")]
		public virtual void Remove(object obj)
		{
		}

		/// <summary>Removes the element at the specified index of the <see cref="T:System.Collections.ArrayList" />.</summary>
		/// <param name="index">The zero-based index of the element to remove.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than zero.  
		/// -or-  
		/// <paramref name="index" /> is equal to or greater than <see cref="P:System.Collections.ArrayList.Count" />.</exception>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Collections.ArrayList" /> is read-only.  
		///  -or-  
		///  The <see cref="T:System.Collections.ArrayList" /> has a fixed size.</exception>
		// Token: 0x0600276C RID: 10092 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600276C")]
		[Address(RVA = "0x98C690", Offset = "0x98BA90", VA = "0x1098C690", Slot = "40")]
		public virtual void RemoveAt(int index)
		{
		}

		/// <summary>Removes a range of elements from the <see cref="T:System.Collections.ArrayList" />.</summary>
		/// <param name="index">The zero-based starting index of the range of elements to remove.</param>
		/// <param name="count">The number of elements to remove.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than zero.  
		/// -or-  
		/// <paramref name="count" /> is less than zero.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="index" /> and <paramref name="count" /> do not denote a valid range of elements in the <see cref="T:System.Collections.ArrayList" />.</exception>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Collections.ArrayList" /> is read-only.  
		///  -or-  
		///  The <see cref="T:System.Collections.ArrayList" /> has a fixed size.</exception>
		// Token: 0x0600276D RID: 10093 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600276D")]
		[Address(RVA = "0x98C750", Offset = "0x98BB50", VA = "0x1098C750", Slot = "41")]
		public virtual void RemoveRange(int index, int count)
		{
		}

		/// <summary>Sorts the elements in the entire <see cref="T:System.Collections.ArrayList" /> using the specified comparer.</summary>
		/// <param name="comparer">The <see cref="T:System.Collections.IComparer" /> implementation to use when comparing elements.  
		///  -or-  
		///  A null reference (<see langword="Nothing" /> in Visual Basic) to use the <see cref="T:System.IComparable" /> implementation of each element.</param>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Collections.ArrayList" /> is read-only.</exception>
		/// <exception cref="T:System.InvalidOperationException">An error occurred while comparing two elements.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <see langword="null" /> is passed for <paramref name="comparer" />, and the elements in the list do not implement <see cref="T:System.IComparable" />.</exception>
		// Token: 0x0600276E RID: 10094 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600276E")]
		[Address(RVA = "0x98C8D0", Offset = "0x98BCD0", VA = "0x1098C8D0", Slot = "42")]
		public virtual void Sort(IComparer comparer)
		{
		}

		/// <summary>Sorts the elements in a range of elements in <see cref="T:System.Collections.ArrayList" /> using the specified comparer.</summary>
		/// <param name="index">The zero-based starting index of the range to sort.</param>
		/// <param name="count">The length of the range to sort.</param>
		/// <param name="comparer">The <see cref="T:System.Collections.IComparer" /> implementation to use when comparing elements.  
		///  -or-  
		///  A null reference (<see langword="Nothing" /> in Visual Basic) to use the <see cref="T:System.IComparable" /> implementation of each element.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than zero.  
		/// -or-  
		/// <paramref name="count" /> is less than zero.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="index" /> and <paramref name="count" /> do not specify a valid range in the <see cref="T:System.Collections.ArrayList" />.</exception>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Collections.ArrayList" /> is read-only.</exception>
		/// <exception cref="T:System.InvalidOperationException">An error occurred while comparing two elements.</exception>
		// Token: 0x0600276F RID: 10095 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600276F")]
		[Address(RVA = "0x98C910", Offset = "0x98BD10", VA = "0x1098C910", Slot = "43")]
		public virtual void Sort(int index, int count, IComparer comparer)
		{
		}

		/// <summary>Copies the elements of the <see cref="T:System.Collections.ArrayList" /> to a new <see cref="T:System.Object" /> array.</summary>
		/// <returns>An <see cref="T:System.Object" /> array containing copies of the elements of the <see cref="T:System.Collections.ArrayList" />.</returns>
		// Token: 0x06002770 RID: 10096 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002770")]
		[Address(RVA = "0x98CA00", Offset = "0x98BE00", VA = "0x1098CA00", Slot = "44")]
		public virtual object[] ToArray()
		{
			return null;
		}

		/// <summary>Copies the elements of the <see cref="T:System.Collections.ArrayList" /> to a new array of the specified element type.</summary>
		/// <param name="type">The element <see cref="T:System.Type" /> of the destination array to create and copy elements to.</param>
		/// <returns>An array of the specified element type containing copies of the elements of the <see cref="T:System.Collections.ArrayList" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="type" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidCastException">The type of the source <see cref="T:System.Collections.ArrayList" /> cannot be cast automatically to the specified type.</exception>
		// Token: 0x06002771 RID: 10097 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002771")]
		[Address(RVA = "0x98CA60", Offset = "0x98BE60", VA = "0x1098CA60", Slot = "45")]
		public virtual Array ToArray(Type type)
		{
			return null;
		}

		// Token: 0x06002772 RID: 10098 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6002772")]
		[Address(RVA = "0x98CB40", Offset = "0x98BF40", VA = "0x1098CB40")]
		static ArrayList()
		{
		}

		// Token: 0x0400173E RID: 5950
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400173E")]
		private object[] _items;

		// Token: 0x0400173F RID: 5951
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400173F")]
		private int _size;

		// Token: 0x04001740 RID: 5952
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001740")]
		private int _version;

		// Token: 0x04001741 RID: 5953
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4001741")]
		[NonSerialized]
		private object _syncRoot;

		// Token: 0x04001742 RID: 5954
		[Token(Token = "0x4001742")]
		private static readonly object[] emptyArray;

		// Token: 0x02000547 RID: 1351
		[Token(Token = "0x2000547")]
		[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
		[Serializable]
		private class IListWrapper : ArrayList
		{
			// Token: 0x06002773 RID: 10099 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002773")]
			[Address(RVA = "0x99CBD0", Offset = "0x99BFD0", VA = "0x1099CBD0")]
			internal IListWrapper(IList list)
			{
			}

			// Token: 0x170005C0 RID: 1472
			// (set) Token: 0x06002774 RID: 10100 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170005C0")]
			public override int Capacity
			{
				[Token(Token = "0x6002774")]
				[Address(RVA = "0x99CDC0", Offset = "0x99C1C0", VA = "0x1099CDC0", Slot = "20")]
				set
				{
				}
			}

			// Token: 0x170005C1 RID: 1473
			// (get) Token: 0x06002775 RID: 10101 RVA: 0x00015798 File Offset: 0x00013998
			[Token(Token = "0x170005C1")]
			public override int Count
			{
				[Token(Token = "0x6002775")]
				[Address(RVA = "0x99CC30", Offset = "0x99C030", VA = "0x1099CC30", Slot = "21")]
				get
				{
					return 0;
				}
			}

			// Token: 0x170005C2 RID: 1474
			// (get) Token: 0x06002776 RID: 10102 RVA: 0x000157B0 File Offset: 0x000139B0
			[Token(Token = "0x170005C2")]
			public override bool IsReadOnly
			{
				[Token(Token = "0x6002776")]
				[Address(RVA = "0x99CCD0", Offset = "0x99C0D0", VA = "0x1099CCD0", Slot = "23")]
				get
				{
					return default(bool);
				}
			}

			// Token: 0x170005C3 RID: 1475
			// (get) Token: 0x06002777 RID: 10103 RVA: 0x000157C8 File Offset: 0x000139C8
			[Token(Token = "0x170005C3")]
			public override bool IsFixedSize
			{
				[Token(Token = "0x6002777")]
				[Address(RVA = "0x99CC80", Offset = "0x99C080", VA = "0x1099CC80", Slot = "22")]
				get
				{
					return default(bool);
				}
			}

			// Token: 0x170005C4 RID: 1476
			// (get) Token: 0x06002778 RID: 10104 RVA: 0x00002082 File Offset: 0x00000282
			// (set) Token: 0x06002779 RID: 10105 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170005C4")]
			public override object Item
			{
				[Token(Token = "0x6002778")]
				[Address(RVA = "0x99CD20", Offset = "0x99C120", VA = "0x1099CD20", Slot = "25")]
				get
				{
					return null;
				}
				[Token(Token = "0x6002779")]
				[Address(RVA = "0x99CE40", Offset = "0x99C240", VA = "0x1099CE40", Slot = "26")]
				set
				{
				}
			}

			// Token: 0x170005C5 RID: 1477
			// (get) Token: 0x0600277A RID: 10106 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x170005C5")]
			public override object SyncRoot
			{
				[Token(Token = "0x600277A")]
				[Address(RVA = "0x99CD70", Offset = "0x99C170", VA = "0x1099CD70", Slot = "24")]
				get
				{
					return null;
				}
			}

			// Token: 0x0600277B RID: 10107 RVA: 0x000157E0 File Offset: 0x000139E0
			[Token(Token = "0x600277B")]
			[Address(RVA = "0x99BF00", Offset = "0x99B300", VA = "0x1099BF00", Slot = "27")]
			public override int Add(object obj)
			{
				return 0;
			}

			// Token: 0x0600277C RID: 10108 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600277C")]
			[Address(RVA = "0x99BEC0", Offset = "0x99B2C0", VA = "0x1099BEC0", Slot = "28")]
			public override void AddRange(ICollection c)
			{
			}

			// Token: 0x0600277D RID: 10109 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600277D")]
			[Address(RVA = "0x99BF50", Offset = "0x99B350", VA = "0x1099BF50", Slot = "29")]
			public override void Clear()
			{
			}

			// Token: 0x0600277E RID: 10110 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x600277E")]
			[Address(RVA = "0x99C000", Offset = "0x99B400", VA = "0x1099C000", Slot = "30")]
			public override object Clone()
			{
				return null;
			}

			// Token: 0x0600277F RID: 10111 RVA: 0x000157F8 File Offset: 0x000139F8
			[Token(Token = "0x600277F")]
			[Address(RVA = "0x99C050", Offset = "0x99B450", VA = "0x1099C050", Slot = "31")]
			public override bool Contains(object obj)
			{
				return default(bool);
			}

			// Token: 0x06002780 RID: 10112 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002780")]
			[Address(RVA = "0x99C100", Offset = "0x99B500", VA = "0x1099C100", Slot = "33")]
			public override void CopyTo(Array array, int index)
			{
			}

			// Token: 0x06002781 RID: 10113 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002781")]
			[Address(RVA = "0x99C150", Offset = "0x99B550", VA = "0x1099C150", Slot = "34")]
			public override void CopyTo(int index, Array array, int arrayIndex, int count)
			{
			}

			// Token: 0x06002782 RID: 10114 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x6002782")]
			[Address(RVA = "0x99C340", Offset = "0x99B740", VA = "0x1099C340", Slot = "35")]
			public override IEnumerator GetEnumerator()
			{
				return null;
			}

			// Token: 0x06002783 RID: 10115 RVA: 0x00015810 File Offset: 0x00013A10
			[Token(Token = "0x6002783")]
			[Address(RVA = "0x99C390", Offset = "0x99B790", VA = "0x1099C390", Slot = "36")]
			public override int IndexOf(object value)
			{
				return 0;
			}

			// Token: 0x06002784 RID: 10116 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002784")]
			[Address(RVA = "0x99C650", Offset = "0x99BA50", VA = "0x1099C650", Slot = "37")]
			public override void Insert(int index, object obj)
			{
			}

			// Token: 0x06002785 RID: 10117 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002785")]
			[Address(RVA = "0x99C3E0", Offset = "0x99B7E0", VA = "0x1099C3E0", Slot = "38")]
			public override void InsertRange(int index, ICollection c)
			{
			}

			// Token: 0x06002786 RID: 10118 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002786")]
			[Address(RVA = "0x98C890", Offset = "0x98BC90", VA = "0x1098C890", Slot = "39")]
			public override void Remove(object value)
			{
			}

			// Token: 0x06002787 RID: 10119 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002787")]
			[Address(RVA = "0x99C6A0", Offset = "0x99BAA0", VA = "0x1099C6A0", Slot = "40")]
			public override void RemoveAt(int index)
			{
			}

			// Token: 0x06002788 RID: 10120 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002788")]
			[Address(RVA = "0x99C6F0", Offset = "0x99BAF0", VA = "0x1099C6F0", Slot = "41")]
			public override void RemoveRange(int index, int count)
			{
			}

			// Token: 0x06002789 RID: 10121 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002789")]
			[Address(RVA = "0x99C860", Offset = "0x99BC60", VA = "0x1099C860", Slot = "43")]
			public override void Sort(int index, int count, IComparer comparer)
			{
			}

			// Token: 0x0600278A RID: 10122 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x600278A")]
			[Address(RVA = "0x99CA60", Offset = "0x99BE60", VA = "0x1099CA60", Slot = "44")]
			public override object[] ToArray()
			{
				return null;
			}

			// Token: 0x0600278B RID: 10123 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x600278B")]
			[Address(RVA = "0x99CAD0", Offset = "0x99BED0", VA = "0x1099CAD0", Slot = "45")]
			public override Array ToArray(Type type)
			{
				return null;
			}

			// Token: 0x04001743 RID: 5955
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4001743")]
			private IList _list;
		}

		// Token: 0x02000548 RID: 1352
		[Token(Token = "0x2000548")]
		[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
		[Serializable]
		private class ReadOnlyArrayList : ArrayList
		{
			// Token: 0x0600278C RID: 10124 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600278C")]
			[Address(RVA = "0x99D440", Offset = "0x99C840", VA = "0x1099D440")]
			internal ReadOnlyArrayList(ArrayList l)
			{
			}

			// Token: 0x170005C6 RID: 1478
			// (get) Token: 0x0600278D RID: 10125 RVA: 0x00015828 File Offset: 0x00013A28
			[Token(Token = "0x170005C6")]
			public override int Count
			{
				[Token(Token = "0x600278D")]
				[Address(RVA = "0x99D4A0", Offset = "0x99C8A0", VA = "0x1099D4A0", Slot = "21")]
				get
				{
					return 0;
				}
			}

			// Token: 0x170005C7 RID: 1479
			// (get) Token: 0x0600278E RID: 10126 RVA: 0x00015840 File Offset: 0x00013A40
			[Token(Token = "0x170005C7")]
			public override bool IsReadOnly
			{
				[Token(Token = "0x600278E")]
				[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "23")]
				get
				{
					return default(bool);
				}
			}

			// Token: 0x170005C8 RID: 1480
			// (get) Token: 0x0600278F RID: 10127 RVA: 0x00015858 File Offset: 0x00013A58
			[Token(Token = "0x170005C8")]
			public override bool IsFixedSize
			{
				[Token(Token = "0x600278F")]
				[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "22")]
				get
				{
					return default(bool);
				}
			}

			// Token: 0x170005C9 RID: 1481
			// (get) Token: 0x06002790 RID: 10128 RVA: 0x00002082 File Offset: 0x00000282
			// (set) Token: 0x06002791 RID: 10129 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170005C9")]
			public override object Item
			{
				[Token(Token = "0x6002790")]
				[Address(RVA = "0x99D4D0", Offset = "0x99C8D0", VA = "0x1099D4D0", Slot = "25")]
				get
				{
					return null;
				}
				[Token(Token = "0x6002791")]
				[Address(RVA = "0x99D590", Offset = "0x99C990", VA = "0x1099D590", Slot = "26")]
				set
				{
				}
			}

			// Token: 0x170005CA RID: 1482
			// (get) Token: 0x06002792 RID: 10130 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x170005CA")]
			public override object SyncRoot
			{
				[Token(Token = "0x6002792")]
				[Address(RVA = "0x99D500", Offset = "0x99C900", VA = "0x1099D500", Slot = "24")]
				get
				{
					return null;
				}
			}

			// Token: 0x06002793 RID: 10131 RVA: 0x00015870 File Offset: 0x00013A70
			[Token(Token = "0x6002793")]
			[Address(RVA = "0x99CEF0", Offset = "0x99C2F0", VA = "0x1099CEF0", Slot = "27")]
			public override int Add(object obj)
			{
				return 0;
			}

			// Token: 0x06002794 RID: 10132 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002794")]
			[Address(RVA = "0x99CE90", Offset = "0x99C290", VA = "0x1099CE90", Slot = "28")]
			public override void AddRange(ICollection c)
			{
			}

			// Token: 0x170005CB RID: 1483
			// (set) Token: 0x06002795 RID: 10133 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170005CB")]
			public override int Capacity
			{
				[Token(Token = "0x6002795")]
				[Address(RVA = "0x99D530", Offset = "0x99C930", VA = "0x1099D530", Slot = "20")]
				set
				{
				}
			}

			// Token: 0x06002796 RID: 10134 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002796")]
			[Address(RVA = "0x99CF50", Offset = "0x99C350", VA = "0x1099CF50", Slot = "29")]
			public override void Clear()
			{
			}

			// Token: 0x06002797 RID: 10135 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x6002797")]
			[Address(RVA = "0x99CFB0", Offset = "0x99C3B0", VA = "0x1099CFB0", Slot = "30")]
			public override object Clone()
			{
				return null;
			}

			// Token: 0x06002798 RID: 10136 RVA: 0x00015888 File Offset: 0x00013A88
			[Token(Token = "0x6002798")]
			[Address(RVA = "0x99D0A0", Offset = "0x99C4A0", VA = "0x1099D0A0", Slot = "31")]
			public override bool Contains(object obj)
			{
				return default(bool);
			}

			// Token: 0x06002799 RID: 10137 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002799")]
			[Address(RVA = "0x99D110", Offset = "0x99C510", VA = "0x1099D110", Slot = "33")]
			public override void CopyTo(Array array, int index)
			{
			}

			// Token: 0x0600279A RID: 10138 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600279A")]
			[Address(RVA = "0x99D0D0", Offset = "0x99C4D0", VA = "0x1099D0D0", Slot = "34")]
			public override void CopyTo(int index, Array array, int arrayIndex, int count)
			{
			}

			// Token: 0x0600279B RID: 10139 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x600279B")]
			[Address(RVA = "0x99D140", Offset = "0x99C540", VA = "0x1099D140", Slot = "35")]
			public override IEnumerator GetEnumerator()
			{
				return null;
			}

			// Token: 0x0600279C RID: 10140 RVA: 0x000158A0 File Offset: 0x00013AA0
			[Token(Token = "0x600279C")]
			[Address(RVA = "0x99D170", Offset = "0x99C570", VA = "0x1099D170", Slot = "36")]
			public override int IndexOf(object value)
			{
				return 0;
			}

			// Token: 0x0600279D RID: 10141 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600279D")]
			[Address(RVA = "0x99D200", Offset = "0x99C600", VA = "0x1099D200", Slot = "37")]
			public override void Insert(int index, object obj)
			{
			}

			// Token: 0x0600279E RID: 10142 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600279E")]
			[Address(RVA = "0x99D1A0", Offset = "0x99C5A0", VA = "0x1099D1A0", Slot = "38")]
			public override void InsertRange(int index, ICollection c)
			{
			}

			// Token: 0x0600279F RID: 10143 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600279F")]
			[Address(RVA = "0x99D320", Offset = "0x99C720", VA = "0x1099D320", Slot = "39")]
			public override void Remove(object value)
			{
			}

			// Token: 0x060027A0 RID: 10144 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60027A0")]
			[Address(RVA = "0x99D260", Offset = "0x99C660", VA = "0x1099D260", Slot = "40")]
			public override void RemoveAt(int index)
			{
			}

			// Token: 0x060027A1 RID: 10145 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60027A1")]
			[Address(RVA = "0x99D2C0", Offset = "0x99C6C0", VA = "0x1099D2C0", Slot = "41")]
			public override void RemoveRange(int index, int count)
			{
			}

			// Token: 0x060027A2 RID: 10146 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60027A2")]
			[Address(RVA = "0x99D380", Offset = "0x99C780", VA = "0x1099D380", Slot = "43")]
			public override void Sort(int index, int count, IComparer comparer)
			{
			}

			// Token: 0x060027A3 RID: 10147 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x60027A3")]
			[Address(RVA = "0x99D410", Offset = "0x99C810", VA = "0x1099D410", Slot = "44")]
			public override object[] ToArray()
			{
				return null;
			}

			// Token: 0x060027A4 RID: 10148 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x60027A4")]
			[Address(RVA = "0x99D3E0", Offset = "0x99C7E0", VA = "0x1099D3E0", Slot = "45")]
			public override Array ToArray(Type type)
			{
				return null;
			}

			// Token: 0x04001744 RID: 5956
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4001744")]
			private ArrayList _list;
		}

		// Token: 0x02000549 RID: 1353
		[Token(Token = "0x2000549")]
		[Serializable]
		private sealed class ArrayListEnumeratorSimple : IEnumerator, ICloneable
		{
			// Token: 0x060027A5 RID: 10149 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60027A5")]
			[Address(RVA = "0x98BBC0", Offset = "0x98AFC0", VA = "0x1098BBC0")]
			internal ArrayListEnumeratorSimple(ArrayList list)
			{
			}

			// Token: 0x060027A6 RID: 10150 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x60027A6")]
			[Address(RVA = "0x423E20", Offset = "0x423220", VA = "0x10423E20", Slot = "7")]
			public object Clone()
			{
				return null;
			}

			// Token: 0x060027A7 RID: 10151 RVA: 0x000158B8 File Offset: 0x00013AB8
			[Token(Token = "0x60027A7")]
			[Address(RVA = "0x98B930", Offset = "0x98AD30", VA = "0x1098B930", Slot = "4")]
			public bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x170005CC RID: 1484
			// (get) Token: 0x060027A8 RID: 10152 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x170005CC")]
			public object Current
			{
				[Token(Token = "0x60027A8")]
				[Address(RVA = "0x98BC90", Offset = "0x98B090", VA = "0x1098BC90", Slot = "5")]
				get
				{
					return null;
				}
			}

			// Token: 0x060027A9 RID: 10153 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60027A9")]
			[Address(RVA = "0x98BAC0", Offset = "0x98AEC0", VA = "0x1098BAC0", Slot = "6")]
			public void Reset()
			{
			}

			// Token: 0x060027AA RID: 10154 RVA: 0x00002050 File Offset: 0x00000250
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x60027AA")]
			[Address(RVA = "0x98BB70", Offset = "0x98AF70", VA = "0x1098BB70")]
			static ArrayListEnumeratorSimple()
			{
			}

			// Token: 0x04001745 RID: 5957
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4001745")]
			private ArrayList list;

			// Token: 0x04001746 RID: 5958
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4001746")]
			private int index;

			// Token: 0x04001747 RID: 5959
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4001747")]
			private int version;

			// Token: 0x04001748 RID: 5960
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4001748")]
			private object currentElement;

			// Token: 0x04001749 RID: 5961
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4001749")]
			[NonSerialized]
			private bool isArrayList;

			// Token: 0x0400174A RID: 5962
			[Token(Token = "0x400174A")]
			private static object dummyObject;
		}

		// Token: 0x0200054A RID: 1354
		[Token(Token = "0x200054A")]
		internal class ArrayListDebugView
		{
		}
	}
}
