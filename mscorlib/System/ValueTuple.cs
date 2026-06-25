using System;
using System.Collections;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Provides static methods for creating value tuples.</summary>
	// Token: 0x0200007B RID: 123
	[Token(Token = "0x200007B")]
	[Serializable]
	public struct ValueTuple : IEquatable<ValueTuple>, IStructuralEquatable, IStructuralComparable, IComparable, IComparable<ValueTuple>
	{
		/// <summary>Returns a value that indicates whether the current <see cref="T:System.ValueTuple" /> instance is equal to a specified object.</summary>
		/// <param name="obj">The object to compare to the current instance.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="obj" /> is a <see cref="T:System.ValueTuple" /> instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x060002ED RID: 749 RVA: 0x000033D8 File Offset: 0x000015D8
		[Token(Token = "0x60002ED")]
		[Address(RVA = "0xFF99C0", Offset = "0xFF8DC0", VA = "0x10FF99C0", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		/// <summary>Determines whether two <see cref="T:System.ValueTuple" /> instances are equal. This method always returns <see langword="true" />.</summary>
		/// <param name="other">The value tuple to compare with the current instance.</param>
		/// <returns>This method always returns <see langword="true" />.</returns>
		// Token: 0x060002EE RID: 750 RVA: 0x000033F0 File Offset: 0x000015F0
		[Token(Token = "0x60002EE")]
		[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "4")]
		public bool Equals(ValueTuple other)
		{
			return default(bool);
		}

		/// <summary>Returns a value that indicates whether the current <see cref="T:System.ValueTuple" /> instance is equal to a specified object based on a specified comparison method.</summary>
		/// <param name="other">The object to compare with this instance.</param>
		/// <param name="comparer">An object that defines the method to use to evaluate whether the two objects are equal.</param>
		/// <returns>
		///   <see langword="true" /> if the current instance is equal to the specified object; otherwise, <see langword="false" />.</returns>
		// Token: 0x060002EF RID: 751 RVA: 0x00003408 File Offset: 0x00001608
		[Token(Token = "0x60002EF")]
		[Address(RVA = "0xFF9AC0", Offset = "0xFF8EC0", VA = "0x10FF9AC0", Slot = "5")]
		bool IStructuralEquatable.Equals(object other, IEqualityComparer comparer)
		{
			return default(bool);
		}

		/// <summary>Compares this <see cref="T:System.ValueTuple" /> instance with a specified object and returns an indication of their relative values.</summary>
		/// <param name="other">The object to compare with the current instance</param>
		/// <returns>0 if <paramref name="other" /> is a <see cref="T:System.ValueTuple" /> instance; otherwise, 1 if <paramref name="other" /> is <see langword="null" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="other" /> is not a <see cref="T:System.ValueTuple" /> instance.</exception>
		// Token: 0x060002F0 RID: 752 RVA: 0x00003420 File Offset: 0x00001620
		[Token(Token = "0x60002F0")]
		[Address(RVA = "0xFF9B00", Offset = "0xFF8F00", VA = "0x10FF9B00", Slot = "8")]
		int IComparable.CompareTo(object other)
		{
			return 0;
		}

		/// <summary>Compares the current <see cref="T:System.ValueTuple" /> instance to a specified <see cref="T:System.ValueTuple" /> instance.</summary>
		/// <param name="other">The object to compare with the current instance.</param>
		/// <returns>This method always returns 0.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="other" /> is not a <see cref="T:System.ValueTuple" /> instance.</exception>
		// Token: 0x060002F1 RID: 753 RVA: 0x00003438 File Offset: 0x00001638
		[Token(Token = "0x60002F1")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "9")]
		public int CompareTo(ValueTuple other)
		{
			return 0;
		}

		/// <summary>Compares the current <see cref="T:System.ValueTuple" /> instance to a specified object.</summary>
		/// <param name="other">The object to compare with the current instance.</param>
		/// <param name="comparer">An object that provides custom rules for comparison. This parameter is ignored.</param>
		/// <returns>Returns 0 if <paramref name="other" /> is a <see cref="T:System.ValueTuple" /> instance and 1 if <paramref name="other" /> is <see langword="null" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="other" /> is not a <see cref="T:System.ValueTuple" /> instance.</exception>
		// Token: 0x060002F2 RID: 754 RVA: 0x00003450 File Offset: 0x00001650
		[Token(Token = "0x60002F2")]
		[Address(RVA = "0xFF9A00", Offset = "0xFF8E00", VA = "0x10FF9A00", Slot = "7")]
		int IStructuralComparable.CompareTo(object other, IComparer comparer)
		{
			return 0;
		}

		/// <summary>Returns the hash code for the current <see cref="T:System.ValueTuple" /> instance.</summary>
		/// <returns>This method always return 0.</returns>
		// Token: 0x060002F3 RID: 755 RVA: 0x00003468 File Offset: 0x00001668
		[Token(Token = "0x60002F3")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Returns the hash code for this <see cref="T:System.ValueTuple" /> instance.</summary>
		/// <param name="comparer">An object whose <see cref="M:System.Collections.IEqualityComparer.GetHashCode(System.Object)" /> method computes the hash code. This parameter is ignored.</param>
		/// <returns>The hash code for this <see cref="T:System.ValueTuple" /> instance.</returns>
		// Token: 0x060002F4 RID: 756 RVA: 0x00003480 File Offset: 0x00001680
		[Token(Token = "0x60002F4")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "6")]
		int IStructuralEquatable.GetHashCode(IEqualityComparer comparer)
		{
			return 0;
		}

		/// <summary>Returns the string representation of this <see cref="T:System.ValueTuple" /> instance.</summary>
		/// <returns>This method always returns "()".</returns>
		// Token: 0x060002F5 RID: 757 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60002F5")]
		[Address(RVA = "0xFF9BC0", Offset = "0xFF8FC0", VA = "0x10FF9BC0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x060002F6 RID: 758 RVA: 0x00003498 File Offset: 0x00001698
		[Token(Token = "0x60002F6")]
		[Address(RVA = "0xFF9950", Offset = "0xFF8D50", VA = "0x10FF9950")]
		internal static int CombineHashCodes(int h1, int h2)
		{
			return 0;
		}
	}
}
