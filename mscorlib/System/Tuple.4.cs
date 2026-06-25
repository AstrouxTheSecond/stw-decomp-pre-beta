using System;
using System.Collections;
using System.Text;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Represents a 4-tuple, or quadruple.</summary>
	/// <typeparam name="T1">The type of the tuple's first component.</typeparam>
	/// <typeparam name="T2">The type of the tuple's second component.</typeparam>
	/// <typeparam name="T3">The type of the tuple's third component.</typeparam>
	/// <typeparam name="T4">The type of the tuple's fourth component.</typeparam>
	// Token: 0x02000087 RID: 135
	[Token(Token = "0x2000087")]
	[Serializable]
	public class Tuple<T1, T2, T3, T4> : IStructuralEquatable, IStructuralComparable, IComparable, ITupleInternal
	{
		/// <summary>Gets the value of the current <see cref="T:System.Tuple`4" /> object's first component.</summary>
		/// <returns>The value of the current <see cref="T:System.Tuple`4" /> object's first component.</returns>
		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060003DF RID: 991 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000076")]
		public T1 Item1
		{
			[Token(Token = "0x60003DF")]
			[Address(RVA = "0x1F1ED0", Offset = "0x1F12D0", VA = "0x101F1ED0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the value of the current <see cref="T:System.Tuple`4" /> object's second component.</summary>
		/// <returns>The value of the current <see cref="T:System.Tuple`4" /> object's second component.</returns>
		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060003E0 RID: 992 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000077")]
		public T2 Item2
		{
			[Token(Token = "0x60003E0")]
			[Address(RVA = "0x2A2760", Offset = "0x2A1B60", VA = "0x102A2760")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the value of the current <see cref="T:System.Tuple`4" /> object's third component.</summary>
		/// <returns>The value of the current <see cref="T:System.Tuple`4" /> object's third component.</returns>
		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060003E1 RID: 993 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000078")]
		public T3 Item3
		{
			[Token(Token = "0x60003E1")]
			[Address(RVA = "0x44B880", Offset = "0x44AC80", VA = "0x1044B880")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the value of the current <see cref="T:System.Tuple`4" /> object's fourth component.</summary>
		/// <returns>The value of the current <see cref="T:System.Tuple`4" /> object's fourth component.</returns>
		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060003E2 RID: 994 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000079")]
		public T4 Item4
		{
			[Token(Token = "0x60003E2")]
			[Address(RVA = "0x95A730", Offset = "0x959B30", VA = "0x1095A730")]
			get
			{
				return null;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Tuple`4" /> class.</summary>
		/// <param name="item1">The value of the tuple's first component.</param>
		/// <param name="item2">The value of the tuple's second component.</param>
		/// <param name="item3">The value of the tuple's third component.</param>
		/// <param name="item4">The value of the tuple's fourth component</param>
		// Token: 0x060003E3 RID: 995 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003E3")]
		[Address(RVA = "0x95A6B0", Offset = "0x959AB0", VA = "0x1095A6B0")]
		public Tuple(T1 item1, T2 item2, T3 item3, T4 item4)
		{
		}

		/// <summary>Returns a value that indicates whether the current <see cref="T:System.Tuple`4" /> object is equal to a specified object.</summary>
		/// <param name="obj">The object to compare with this instance.</param>
		/// <returns>
		///   <see langword="true" /> if the current instance is equal to the specified object; otherwise, <see langword="false" />.</returns>
		// Token: 0x060003E4 RID: 996 RVA: 0x00003CF0 File Offset: 0x00001EF0
		[Token(Token = "0x60003E4")]
		[Address(RVA = "0x958660", Offset = "0x957A60", VA = "0x10958660", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		/// <summary>Returns a value that indicates whether the current <see cref="T:System.Tuple`4" /> object is equal to a specified object based on a specified comparison method.</summary>
		/// <param name="other">The object to compare with this instance.</param>
		/// <param name="comparer">An object that defines the method to use to evaluate whether the two objects are equal.</param>
		/// <returns>
		///   <see langword="true" /> if the current instance is equal to the specified object; otherwise, <see langword="false" />.</returns>
		// Token: 0x060003E5 RID: 997 RVA: 0x00003D08 File Offset: 0x00001F08
		[Token(Token = "0x60003E5")]
		[Address(RVA = "0x9596F0", Offset = "0x958AF0", VA = "0x109596F0", Slot = "4")]
		bool IStructuralEquatable.Equals(object other, IEqualityComparer comparer)
		{
			return default(bool);
		}

		/// <summary>Compares the current <see cref="T:System.Tuple`4" /> object to a specified object and returns an integer that indicates whether the current object is before, after, or in the same position as the specified object in the sort order.</summary>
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
		///   <paramref name="obj" /> is not a <see cref="T:System.Tuple`4" /> object.</exception>
		// Token: 0x060003E6 RID: 998 RVA: 0x00003D20 File Offset: 0x00001F20
		[Token(Token = "0x60003E6")]
		[Address(RVA = "0x959F40", Offset = "0x959340", VA = "0x10959F40", Slot = "7")]
		int IComparable.CompareTo(object obj)
		{
			return 0;
		}

		/// <summary>Compares the current <see cref="T:System.Tuple`4" /> object to a specified object by using a specified comparer and returns an integer that indicates whether the current object is before, after, or in the same position as the specified object in the sort order.</summary>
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
		///   <paramref name="other" /> is not a <see cref="T:System.Tuple`4" /> object.</exception>
		// Token: 0x060003E7 RID: 999 RVA: 0x00003D38 File Offset: 0x00001F38
		[Token(Token = "0x60003E7")]
		[Address(RVA = "0x958900", Offset = "0x957D00", VA = "0x10958900", Slot = "6")]
		int IStructuralComparable.CompareTo(object other, IComparer comparer)
		{
			return 0;
		}

		/// <summary>Returns the hash code for the current <see cref="T:System.Tuple`4" /> object.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x060003E8 RID: 1000 RVA: 0x00003D50 File Offset: 0x00001F50
		[Token(Token = "0x60003E8")]
		[Address(RVA = "0x958740", Offset = "0x957B40", VA = "0x10958740", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Calculates the hash code for the current <see cref="T:System.Tuple`4" /> object by using a specified computation method.</summary>
		/// <param name="comparer">An object whose <see cref="M:System.Collections.IEqualityComparer.GetHashCode(System.Object)" /> method calculates the hash code of the current <see cref="T:System.Tuple`4" /> object.</param>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x060003E9 RID: 1001 RVA: 0x00003D68 File Offset: 0x00001F68
		[Token(Token = "0x60003E9")]
		[Address(RVA = "0x959960", Offset = "0x958D60", VA = "0x10959960", Slot = "5")]
		int IStructuralEquatable.GetHashCode(IEqualityComparer comparer)
		{
			return 0;
		}

		/// <summary>Returns a string that represents the value of this <see cref="T:System.Tuple`4" /> instance.</summary>
		/// <returns>The string representation of this <see cref="T:System.Tuple`4" /> object.</returns>
		// Token: 0x060003EA RID: 1002 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60003EA")]
		[Address(RVA = "0x95A5F0", Offset = "0x9599F0", VA = "0x1095A5F0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x060003EB RID: 1003 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60003EB")]
		[Address(RVA = "0x95A060", Offset = "0x959460", VA = "0x1095A060", Slot = "8")]
		string ITupleInternal.ToString(StringBuilder sb)
		{
			return null;
		}

		// Token: 0x040001CE RID: 462
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40001CE")]
		private readonly T1 m_Item1;

		// Token: 0x040001CF RID: 463
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40001CF")]
		private readonly T2 m_Item2;

		// Token: 0x040001D0 RID: 464
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40001D0")]
		private readonly T3 m_Item3;

		// Token: 0x040001D1 RID: 465
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40001D1")]
		private readonly T4 m_Item4;
	}
}
