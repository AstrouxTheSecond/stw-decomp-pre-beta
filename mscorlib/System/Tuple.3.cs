using System;
using System.Collections;
using System.Text;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Represents a 3-tuple, or triple.</summary>
	/// <typeparam name="T1">The type of the tuple's first component.</typeparam>
	/// <typeparam name="T2">The type of the tuple's second component.</typeparam>
	/// <typeparam name="T3">The type of the tuple's third component.</typeparam>
	// Token: 0x02000086 RID: 134
	[Token(Token = "0x2000086")]
	[Serializable]
	public class Tuple<T1, T2, T3> : IStructuralEquatable, IStructuralComparable, IComparable, ITupleInternal
	{
		/// <summary>Gets the value of the current <see cref="T:System.Tuple`3" /> object's first component.</summary>
		/// <returns>The value of the current <see cref="T:System.Tuple`3" /> object's first component.</returns>
		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060003D3 RID: 979 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000073")]
		public T1 Item1
		{
			[Token(Token = "0x60003D3")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the value of the current <see cref="T:System.Tuple`3" /> object's second component.</summary>
		/// <returns>The value of the current <see cref="T:System.Tuple`3" /> object's second component.</returns>
		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060003D4 RID: 980 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000074")]
		public T2 Item2
		{
			[Token(Token = "0x60003D4")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the value of the current <see cref="T:System.Tuple`3" /> object's third component.</summary>
		/// <returns>The value of the current <see cref="T:System.Tuple`3" /> object's third component.</returns>
		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060003D5 RID: 981 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000075")]
		public T3 Item3
		{
			[Token(Token = "0x60003D5")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return null;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Tuple`3" /> class.</summary>
		/// <param name="item1">The value of the tuple's first component.</param>
		/// <param name="item2">The value of the tuple's second component.</param>
		/// <param name="item3">The value of the tuple's third component.</param>
		// Token: 0x060003D6 RID: 982 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003D6")]
		[Address(RVA = "0x958540", Offset = "0x957940", VA = "0x10958540")]
		public Tuple(T1 item1, T2 item2, T3 item3)
		{
		}

		/// <summary>Returns a value that indicates whether the current <see cref="T:System.Tuple`3" /> object is equal to a specified object.</summary>
		/// <param name="obj">The object to compare with this instance.</param>
		/// <returns>
		///   <see langword="true" /> if the current instance is equal to the specified object; otherwise, <see langword="false" />.</returns>
		// Token: 0x060003D7 RID: 983 RVA: 0x00003C60 File Offset: 0x00001E60
		[Token(Token = "0x60003D7")]
		[Address(RVA = "0x958060", Offset = "0x957460", VA = "0x10958060", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		/// <summary>Returns a value that indicates whether the current <see cref="T:System.Tuple`3" /> object is equal to a specified object based on a specified comparison method.</summary>
		/// <param name="other">The object to compare with this instance.</param>
		/// <param name="comparer">An object that defines the method to use to evaluate whether the two objects are equal.</param>
		/// <returns>
		///   <see langword="true" /> if the current instance is equal to the specified object; otherwise, <see langword="false" />.</returns>
		// Token: 0x060003D8 RID: 984 RVA: 0x00003C78 File Offset: 0x00001E78
		[Token(Token = "0x60003D8")]
		[Address(RVA = "0x958260", Offset = "0x957660", VA = "0x10958260", Slot = "4")]
		bool IStructuralEquatable.Equals(object other, IEqualityComparer comparer)
		{
			return default(bool);
		}

		/// <summary>Compares the current <see cref="T:System.Tuple`3" /> object to a specified object and returns an integer that indicates whether the current object is before, after, or in the same position as the specified object in the sort order.</summary>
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
		///   <paramref name="obj" /> is not a <see cref="T:System.Tuple`3" /> object.</exception>
		// Token: 0x060003D9 RID: 985 RVA: 0x00003C90 File Offset: 0x00001E90
		[Token(Token = "0x60003D9")]
		[Address(RVA = "0x9583B0", Offset = "0x9577B0", VA = "0x109583B0", Slot = "7")]
		int IComparable.CompareTo(object obj)
		{
			return 0;
		}

		/// <summary>Compares the current <see cref="T:System.Tuple`3" /> object to a specified object by using a specified comparer, and returns an integer that indicates whether the current object is before, after, or in the same position as the specified object in the sort order.</summary>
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
		///   <paramref name="other" /> is not a <see cref="T:System.Tuple`3" /> object.</exception>
		// Token: 0x060003DA RID: 986 RVA: 0x00003CA8 File Offset: 0x00001EA8
		[Token(Token = "0x60003DA")]
		[Address(RVA = "0x958140", Offset = "0x957540", VA = "0x10958140", Slot = "6")]
		int IStructuralComparable.CompareTo(object other, IComparer comparer)
		{
			return 0;
		}

		/// <summary>Returns the hash code for the current <see cref="T:System.Tuple`3" /> object.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x060003DB RID: 987 RVA: 0x00003CC0 File Offset: 0x00001EC0
		[Token(Token = "0x60003DB")]
		[Address(RVA = "0x9580D0", Offset = "0x9574D0", VA = "0x109580D0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Calculates the hash code for the current <see cref="T:System.Tuple`3" /> object by using a specified computation method.</summary>
		/// <param name="comparer">An object whose <see cref="M:System.Collections.IEqualityComparer.GetHashCode(System.Object)" /> method calculates the hash code of the current <see cref="T:System.Tuple`3" /> object.</param>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x060003DC RID: 988 RVA: 0x00003CD8 File Offset: 0x00001ED8
		[Token(Token = "0x60003DC")]
		[Address(RVA = "0x958330", Offset = "0x957730", VA = "0x10958330", Slot = "5")]
		int IStructuralEquatable.GetHashCode(IEqualityComparer comparer)
		{
			return 0;
		}

		/// <summary>Returns a string that represents the value of this <see cref="T:System.Tuple`3" /> instance.</summary>
		/// <returns>The string representation of this <see cref="T:System.Tuple`3" /> object.</returns>
		// Token: 0x060003DD RID: 989 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60003DD")]
		[Address(RVA = "0x9584C0", Offset = "0x9578C0", VA = "0x109584C0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x060003DE RID: 990 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60003DE")]
		[Address(RVA = "0x958420", Offset = "0x957820", VA = "0x10958420", Slot = "8")]
		string ITupleInternal.ToString(StringBuilder sb)
		{
			return null;
		}

		// Token: 0x040001CB RID: 459
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40001CB")]
		private readonly T1 m_Item1;

		// Token: 0x040001CC RID: 460
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40001CC")]
		private readonly T2 m_Item2;

		// Token: 0x040001CD RID: 461
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40001CD")]
		private readonly T3 m_Item3;
	}
}
