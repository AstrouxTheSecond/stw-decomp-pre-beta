using System;
using Cpp2IlInjected;

namespace System.Collections.Specialized
{
	/// <summary>Represents a collection of strings.</summary>
	// Token: 0x02000230 RID: 560
	[Token(Token = "0x2000230")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	[Serializable]
	public class StringCollection : IList, ICollection, IEnumerable
	{
		/// <summary>Gets or sets the element at the specified index.</summary>
		/// <param name="index">The zero-based index of the entry to get or set.</param>
		/// <returns>The element at the specified index.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than zero.  
		/// -or-  
		/// <paramref name="index" /> is equal to or greater than <see cref="P:System.Collections.Specialized.StringCollection.Count" />.</exception>
		// Token: 0x170002BD RID: 701
		// (get) Token: 0x06000D73 RID: 3443 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000D74 RID: 3444 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170002BD")]
		public string Item
		{
			[Token(Token = "0x6000D73")]
			[Address(RVA = "0x7B3D60", Offset = "0x7B3160", VA = "0x107B3D60")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000D74")]
			[Address(RVA = "0x7B3EA0", Offset = "0x7B32A0", VA = "0x107B3EA0")]
			set
			{
			}
		}

		/// <summary>Gets the number of strings contained in the <see cref="T:System.Collections.Specialized.StringCollection" />.</summary>
		/// <returns>The number of strings contained in the <see cref="T:System.Collections.Specialized.StringCollection" />.</returns>
		// Token: 0x170002BE RID: 702
		// (get) Token: 0x06000D75 RID: 3445 RVA: 0x00006D50 File Offset: 0x00004F50
		[Token(Token = "0x170002BE")]
		public int Count
		{
			[Token(Token = "0x6000D75")]
			[Address(RVA = "0x1D0850", Offset = "0x1CFC50", VA = "0x101D0850", Slot = "16")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Collections.Specialized.StringCollection" /> object is read-only.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Collections.Specialized.StringCollection" /> object is read-only; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x170002BF RID: 703
		// (get) Token: 0x06000D76 RID: 3446 RVA: 0x00006D68 File Offset: 0x00004F68
		[Token(Token = "0x170002BF")]
		bool IList.IsReadOnly
		{
			[Token(Token = "0x6000D76")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "9")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Collections.Specialized.StringCollection" /> object has a fixed size.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Collections.Specialized.StringCollection" /> object has a fixed size; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x06000D77 RID: 3447 RVA: 0x00006D80 File Offset: 0x00004F80
		[Token(Token = "0x170002C0")]
		bool IList.IsFixedSize
		{
			[Token(Token = "0x6000D77")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "10")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Adds a string to the end of the <see cref="T:System.Collections.Specialized.StringCollection" />.</summary>
		/// <param name="value">The string to add to the end of the <see cref="T:System.Collections.Specialized.StringCollection" />. The value can be <see langword="null" />.</param>
		/// <returns>The zero-based index at which the new element is inserted.</returns>
		// Token: 0x06000D78 RID: 3448 RVA: 0x00006D98 File Offset: 0x00004F98
		[Token(Token = "0x6000D78")]
		[Address(RVA = "0x547DD0", Offset = "0x5471D0", VA = "0x10547DD0")]
		public int Add(string value)
		{
			return 0;
		}

		/// <summary>Removes all the strings from the <see cref="T:System.Collections.Specialized.StringCollection" />.</summary>
		// Token: 0x06000D79 RID: 3449 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D79")]
		[Address(RVA = "0x2119D0", Offset = "0x210DD0", VA = "0x102119D0", Slot = "8")]
		public void Clear()
		{
		}

		/// <summary>Determines whether the specified string is in the <see cref="T:System.Collections.Specialized.StringCollection" />.</summary>
		/// <param name="value">The string to locate in the <see cref="T:System.Collections.Specialized.StringCollection" />. The value can be <see langword="null" />.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="value" /> is found in the <see cref="T:System.Collections.Specialized.StringCollection" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000D7A RID: 3450 RVA: 0x00006DB0 File Offset: 0x00004FB0
		[Token(Token = "0x6000D7A")]
		[Address(RVA = "0x73BB00", Offset = "0x73AF00", VA = "0x1073BB00")]
		public bool Contains(string value)
		{
			return default(bool);
		}

		/// <summary>Copies the entire <see cref="T:System.Collections.Specialized.StringCollection" /> values to a one-dimensional array of strings, starting at the specified index of the target array.</summary>
		/// <param name="array">The one-dimensional array of strings that is the destination of the elements copied from <see cref="T:System.Collections.Specialized.StringCollection" />. The <see cref="T:System.Array" /> must have zero-based indexing.</param>
		/// <param name="index">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than zero.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="array" /> is multidimensional.  
		/// -or-  
		/// The number of elements in the source <see cref="T:System.Collections.Specialized.StringCollection" /> is greater than the available space from <paramref name="index" /> to the end of the destination <paramref name="array" />.</exception>
		/// <exception cref="T:System.InvalidCastException">The type of the source <see cref="T:System.Collections.Specialized.StringCollection" /> cannot be cast automatically to the type of the destination <paramref name="array" />.</exception>
		// Token: 0x06000D7B RID: 3451 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D7B")]
		[Address(RVA = "0x7B3A40", Offset = "0x7B2E40", VA = "0x107B3A40")]
		public void CopyTo(string[] array, int index)
		{
		}

		/// <summary>Searches for the specified string and returns the zero-based index of the first occurrence within the <see cref="T:System.Collections.Specialized.StringCollection" />.</summary>
		/// <param name="value">The string to locate. The value can be <see langword="null" />.</param>
		/// <returns>The zero-based index of the first occurrence of <paramref name="value" /> in the <see cref="T:System.Collections.Specialized.StringCollection" />, if found; otherwise, -1.</returns>
		// Token: 0x06000D7C RID: 3452 RVA: 0x00006DC8 File Offset: 0x00004FC8
		[Token(Token = "0x6000D7C")]
		[Address(RVA = "0x7B3A70", Offset = "0x7B2E70", VA = "0x107B3A70")]
		public int IndexOf(string value)
		{
			return 0;
		}

		/// <summary>Inserts a string into the <see cref="T:System.Collections.Specialized.StringCollection" /> at the specified index.</summary>
		/// <param name="index">The zero-based index at which <paramref name="value" /> is inserted.</param>
		/// <param name="value">The string to insert. The value can be <see langword="null" />.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than zero.  
		/// -or-  
		/// <paramref name="index" /> greater than <see cref="P:System.Collections.Specialized.StringCollection.Count" />.</exception>
		// Token: 0x06000D7D RID: 3453 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D7D")]
		[Address(RVA = "0x7B3AA0", Offset = "0x7B2EA0", VA = "0x107B3AA0")]
		public void Insert(int index, string value)
		{
		}

		/// <summary>Removes the first occurrence of a specific string from the <see cref="T:System.Collections.Specialized.StringCollection" />.</summary>
		/// <param name="value">The string to remove from the <see cref="T:System.Collections.Specialized.StringCollection" />. The value can be <see langword="null" />.</param>
		// Token: 0x06000D7E RID: 3454 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D7E")]
		[Address(RVA = "0x7B3B00", Offset = "0x7B2F00", VA = "0x107B3B00")]
		public void Remove(string value)
		{
		}

		/// <summary>Removes the string at the specified index of the <see cref="T:System.Collections.Specialized.StringCollection" />.</summary>
		/// <param name="index">The zero-based index of the string to remove.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than zero.  
		/// -or-  
		/// <paramref name="index" /> is equal to or greater than <see cref="P:System.Collections.Specialized.StringCollection.Count" />.</exception>
		// Token: 0x06000D7F RID: 3455 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D7F")]
		[Address(RVA = "0x7B3AD0", Offset = "0x7B2ED0", VA = "0x107B3AD0", Slot = "14")]
		public void RemoveAt(int index)
		{
		}

		/// <summary>Gets an object that can be used to synchronize access to the <see cref="T:System.Collections.Specialized.StringCollection" />.</summary>
		/// <returns>An object that can be used to synchronize access to the <see cref="T:System.Collections.Specialized.StringCollection" />.</returns>
		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x06000D80 RID: 3456 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002C1")]
		public object SyncRoot
		{
			[Token(Token = "0x6000D80")]
			[Address(RVA = "0x7421E0", Offset = "0x7415E0", VA = "0x107421E0", Slot = "17")]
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
		/// <paramref name="index" /> is equal to or greater than <see cref="P:System.Collections.Specialized.StringCollection.Count" />.</exception>
		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x06000D81 RID: 3457 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000D82 RID: 3458 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170002C2")]
		object IList.Item
		{
			[Token(Token = "0x6000D81")]
			[Address(RVA = "0x7B3D60", Offset = "0x7B3160", VA = "0x107B3D60", Slot = "4")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000D82")]
			[Address(RVA = "0x7B3DD0", Offset = "0x7B31D0", VA = "0x107B3DD0", Slot = "5")]
			set
			{
			}
		}

		/// <summary>Adds an object to the end of the <see cref="T:System.Collections.Specialized.StringCollection" />.</summary>
		/// <param name="value">The <see cref="T:System.Object" /> to be added to the end of the <see cref="T:System.Collections.Specialized.StringCollection" />. The value can be <see langword="null" />.</param>
		/// <returns>The <see cref="T:System.Collections.Specialized.StringCollection" /> index at which the <paramref name="value" /> has been added.</returns>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Collections.Specialized.StringCollection" /> is read-only.  
		///  -or-  
		///  The <see cref="T:System.Collections.Specialized.StringCollection" /> has a fixed size.</exception>
		// Token: 0x06000D83 RID: 3459 RVA: 0x00006DE0 File Offset: 0x00004FE0
		[Token(Token = "0x6000D83")]
		[Address(RVA = "0x7B3B30", Offset = "0x7B2F30", VA = "0x107B3B30", Slot = "6")]
		int IList.Add(object value)
		{
			return 0;
		}

		/// <summary>Determines whether an element is in the <see cref="T:System.Collections.Specialized.StringCollection" />.</summary>
		/// <param name="value">The <see cref="T:System.Object" /> to locate in the <see cref="T:System.Collections.Specialized.StringCollection" />. The value can be <see langword="null" />.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="value" /> is found in the <see cref="T:System.Collections.Specialized.StringCollection" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000D84 RID: 3460 RVA: 0x00006DF8 File Offset: 0x00004FF8
		[Token(Token = "0x6000D84")]
		[Address(RVA = "0x7B3BA0", Offset = "0x7B2FA0", VA = "0x107B3BA0", Slot = "7")]
		bool IList.Contains(object value)
		{
			return default(bool);
		}

		/// <summary>Searches for the specified <see cref="T:System.Object" /> and returns the zero-based index of the first occurrence within the entire <see cref="T:System.Collections.Specialized.StringCollection" />.</summary>
		/// <param name="value">The <see cref="T:System.Object" /> to locate in the <see cref="T:System.Collections.Specialized.StringCollection" />. The value can be <see langword="null" />.</param>
		/// <returns>The zero-based index of the first occurrence of <paramref name="value" /> within the entire <see cref="T:System.Collections.Specialized.StringCollection" />, if found; otherwise, -1.</returns>
		// Token: 0x06000D85 RID: 3461 RVA: 0x00006E10 File Offset: 0x00005010
		[Token(Token = "0x6000D85")]
		[Address(RVA = "0x7B3C10", Offset = "0x7B3010", VA = "0x107B3C10", Slot = "11")]
		int IList.IndexOf(object value)
		{
			return 0;
		}

		/// <summary>Inserts an element into the <see cref="T:System.Collections.Specialized.StringCollection" /> at the specified index.</summary>
		/// <param name="index">The zero-based index at which <paramref name="value" /> should be inserted.</param>
		/// <param name="value">The <see cref="T:System.Object" /> to insert. The value can be <see langword="null" />.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than zero.  
		/// -or-  
		/// <paramref name="index" /> is greater than <see cref="P:System.Collections.Specialized.StringCollection.Count" />.</exception>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Collections.Specialized.StringCollection" /> is read-only.  
		///  -or-  
		///  The <see cref="T:System.Collections.Specialized.StringCollection" /> has a fixed size.</exception>
		// Token: 0x06000D86 RID: 3462 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D86")]
		[Address(RVA = "0x7B3C80", Offset = "0x7B3080", VA = "0x107B3C80", Slot = "12")]
		void IList.Insert(int index, object value)
		{
		}

		/// <summary>Removes the first occurrence of a specific object from the <see cref="T:System.Collections.Specialized.StringCollection" />.</summary>
		/// <param name="value">The <see cref="T:System.Object" /> to remove from the <see cref="T:System.Collections.Specialized.StringCollection" />. The value can be <see langword="null" />.</param>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Collections.Specialized.StringCollection" /> is read-only.  
		///  -or-  
		///  The <see cref="T:System.Collections.Specialized.StringCollection" /> has a fixed size.</exception>
		// Token: 0x06000D87 RID: 3463 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D87")]
		[Address(RVA = "0x7B3CF0", Offset = "0x7B30F0", VA = "0x107B3CF0", Slot = "13")]
		void IList.Remove(object value)
		{
		}

		/// <summary>Copies the entire <see cref="T:System.Collections.Specialized.StringCollection" /> to a compatible one-dimensional <see cref="T:System.Array" />, starting at the specified index of the target array.</summary>
		/// <param name="array">The one-dimensional <see cref="T:System.Array" /> that is the destination of the elements copied from <see cref="T:System.Collections.Specialized.StringCollection" />. The <see cref="T:System.Array" /> must have zero-based indexing.</param>
		/// <param name="index">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than zero.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="array" /> is multidimensional.  
		/// -or-  
		/// The number of elements in the source <see cref="T:System.Collections.Specialized.StringCollection" /> is greater than the available space from <paramref name="index" /> to the end of the destination <paramref name="array" />.</exception>
		/// <exception cref="T:System.InvalidCastException">The type of the source <see cref="T:System.Collections.Specialized.StringCollection" /> cannot be cast automatically to the type of the destination <paramref name="array" />.</exception>
		// Token: 0x06000D88 RID: 3464 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D88")]
		[Address(RVA = "0x7B3A40", Offset = "0x7B2E40", VA = "0x107B3A40", Slot = "15")]
		void ICollection.CopyTo(Array array, int index)
		{
		}

		/// <summary>Returns a <see cref="T:System.Collections.IEnumerator" /> that iterates through the <see cref="T:System.Collections.Specialized.StringCollection" />.</summary>
		/// <returns>A <see cref="T:System.Collections.IEnumerator" /> for the <see cref="T:System.Collections.Specialized.StringCollection" />.</returns>
		// Token: 0x06000D89 RID: 3465 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D89")]
		[Address(RVA = "0x211B20", Offset = "0x210F20", VA = "0x10211B20", Slot = "18")]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.Specialized.StringCollection" /> class.</summary>
		// Token: 0x06000D8A RID: 3466 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D8A")]
		[Address(RVA = "0x7B3E40", Offset = "0x7B3240", VA = "0x107B3E40")]
		public StringCollection()
		{
		}

		// Token: 0x040009BE RID: 2494
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40009BE")]
		private ArrayList data;
	}
}
