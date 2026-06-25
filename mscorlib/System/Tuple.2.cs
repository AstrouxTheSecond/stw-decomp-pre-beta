using System;
using System.Collections;
using System.Text;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Represents a 2-tuple, or pair.</summary>
	/// <typeparam name="T1">The type of the tuple's first component.</typeparam>
	/// <typeparam name="T2">The type of the tuple's second component.</typeparam>
	// Token: 0x02000085 RID: 133
	[Token(Token = "0x2000085")]
	[Serializable]
	public class Tuple<T1, T2> : IStructuralEquatable, IStructuralComparable, IComparable, ITupleInternal
	{
		/// <summary>Gets the value of the current <see cref="T:System.Tuple`2" /> object's first component.</summary>
		/// <returns>The value of the current <see cref="T:System.Tuple`2" /> object's first component.</returns>
		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060003C8 RID: 968 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000071")]
		public T1 Item1
		{
			[Token(Token = "0x60003C8")]
			[Address(RVA = "0x6916E0", Offset = "0x690AE0", VA = "0x106916E0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the value of the current <see cref="T:System.Tuple`2" /> object's second component.</summary>
		/// <returns>The value of the current <see cref="T:System.Tuple`2" /> object's second component.</returns>
		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060003C9 RID: 969 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000072")]
		public T2 Item2
		{
			[Token(Token = "0x60003C9")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			get
			{
				return null;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Tuple`2" /> class.</summary>
		/// <param name="item1">The value of the tuple's first component.</param>
		/// <param name="item2">The value of the tuple's second component.</param>
		// Token: 0x060003CA RID: 970 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003CA")]
		[Address(RVA = "0x957F90", Offset = "0x957390", VA = "0x10957F90")]
		public Tuple(T1 item1, T2 item2)
		{
		}

		/// <summary>Returns a value that indicates whether the current <see cref="T:System.Tuple`2" /> object is equal to a specified object.</summary>
		/// <param name="obj">The object to compare with this instance.</param>
		/// <returns>
		///   <see langword="true" /> if the current instance is equal to the specified object; otherwise, <see langword="false" />.</returns>
		// Token: 0x060003CB RID: 971 RVA: 0x00003BD0 File Offset: 0x00001DD0
		[Token(Token = "0x60003CB")]
		[Address(RVA = "0x955CD0", Offset = "0x9550D0", VA = "0x10955CD0", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		/// <summary>Returns a value that indicates whether the current <see cref="T:System.Tuple`2" /> object is equal to a specified object based on a specified comparison method.</summary>
		/// <param name="other">The object to compare with this instance.</param>
		/// <param name="comparer">An object that defines the method to use to evaluate whether the two objects are equal.</param>
		/// <returns>
		///   <see langword="true" /> if the current instance is equal to the specified object; otherwise, <see langword="false" />.</returns>
		// Token: 0x060003CC RID: 972 RVA: 0x00003BE8 File Offset: 0x00001DE8
		[Token(Token = "0x60003CC")]
		[Address(RVA = "0x956CF0", Offset = "0x9560F0", VA = "0x10956CF0", Slot = "4")]
		bool IStructuralEquatable.Equals(object other, IEqualityComparer comparer)
		{
			return default(bool);
		}

		/// <summary>Compares the current <see cref="T:System.Tuple`2" /> object to a specified object and returns an integer that indicates whether the current object is before, after, or in the same position as the specified object in the sort order.</summary>
		/// <param name="obj">An object to compare with the current instance.</param>
		/// <returns>A signed integer that indicates the relative position of this instance and <paramref name="obj" /> in the sort order, as shown in the following table.  
		///   Value  
		///
		///   Description  
		///
		///   A negative integer  
		///
		///   This instance precedes <paramref name="obj" />.  
		///
		///   Zero  
		///
		///   This instance and <paramref name="obj" /> have the same position in the sort order.  
		///
		///   A positive integer  
		///
		///   This instance follows <paramref name="obj" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="obj" /> is not a <see cref="T:System.Tuple`2" /> object.</exception>
		// Token: 0x060003CD RID: 973 RVA: 0x00003C00 File Offset: 0x00001E00
		[Token(Token = "0x60003CD")]
		[Address(RVA = "0x957720", Offset = "0x956B20", VA = "0x10957720", Slot = "7")]
		int IComparable.CompareTo(object obj)
		{
			return 0;
		}

		/// <summary>Compares the current <see cref="T:System.Tuple`2" /> object to a specified object by using a specified comparer, and returns an integer that indicates whether the current object is before, after, or in the same position as the specified object in the sort order.</summary>
		/// <param name="other">An object to compare with the current instance.</param>
		/// <param name="comparer">An object that provides custom rules for comparison.</param>
		/// <returns>A signed integer that indicates the relative position of this instance and <paramref name="other" /> in the sort order, as shown in the following table.  
		///   Value  
		///
		///   Description  
		///
		///   A negative integer  
		///
		///   This instance precedes <paramref name="other" />.  
		///
		///   Zero  
		///
		///   This instance and <paramref name="other" /> have the same position in the sort order.  
		///
		///   A positive integer  
		///
		///   This instance follows <paramref name="other" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="other" /> is not a <see cref="T:System.Tuple`2" /> object.</exception>
		// Token: 0x060003CE RID: 974 RVA: 0x00003C18 File Offset: 0x00001E18
		[Token(Token = "0x60003CE")]
		[Address(RVA = "0x9565E0", Offset = "0x9559E0", VA = "0x109565E0", Slot = "6")]
		int IStructuralComparable.CompareTo(object other, IComparer comparer)
		{
			return 0;
		}

		/// <summary>Returns the hash code for the current <see cref="T:System.Tuple`2" /> object.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x060003CF RID: 975 RVA: 0x00003C30 File Offset: 0x00001E30
		[Token(Token = "0x60003CF")]
		[Address(RVA = "0x955E20", Offset = "0x955220", VA = "0x10955E20", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Calculates the hash code for the current <see cref="T:System.Tuple`2" /> object by using a specified computation method.</summary>
		/// <param name="comparer">An object whose <see cref="M:System.Collections.IEqualityComparer.GetHashCode(System.Object)" /> method calculates the hash code of the current <see cref="T:System.Tuple`2" /> object.</param>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x060003D0 RID: 976 RVA: 0x00003C48 File Offset: 0x00001E48
		[Token(Token = "0x60003D0")]
		[Address(RVA = "0x957370", Offset = "0x956770", VA = "0x10957370", Slot = "5")]
		int IStructuralEquatable.GetHashCode(IEqualityComparer comparer)
		{
			return 0;
		}

		/// <summary>Returns a string that represents the value of this <see cref="T:System.Tuple`2" /> instance.</summary>
		/// <returns>The string representation of this <see cref="T:System.Tuple`2" /> object.</returns>
		// Token: 0x060003D1 RID: 977 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60003D1")]
		[Address(RVA = "0x957E90", Offset = "0x957290", VA = "0x10957E90", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x060003D2 RID: 978 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60003D2")]
		[Address(RVA = "0x957AC0", Offset = "0x956EC0", VA = "0x10957AC0", Slot = "8")]
		string ITupleInternal.ToString(StringBuilder sb)
		{
			return null;
		}

		// Token: 0x040001C9 RID: 457
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40001C9")]
		private readonly T1 m_Item1;

		// Token: 0x040001CA RID: 458
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40001CA")]
		private readonly T2 m_Item2;
	}
}
