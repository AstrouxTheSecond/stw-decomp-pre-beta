using System;
using System.Collections;
using System.Runtime.InteropServices;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Represents a value tuple with 2 components.</summary>
	/// <typeparam name="T1">The type of the value tuple's first element.</typeparam>
	/// <typeparam name="T2">The type of the value tuple's second element.</typeparam>
	// Token: 0x0200007C RID: 124
	[Token(Token = "0x200007C")]
	[Serializable]
	[StructLayout(3)]
	public struct ValueTuple<T1, T2> : IEquatable<ValueTuple<T1, T2>>, IStructuralEquatable, IStructuralComparable, IComparable, IComparable<ValueTuple<T1, T2>>
	{
		/// <summary>Initializes a new <see cref="T:System.ValueTuple`2" /> instance.</summary>
		/// <param name="item1">The value tuple's first element.</param>
		/// <param name="item2">The value tuple's second element.</param>
		// Token: 0x060002F7 RID: 759 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002F7")]
		[Address(RVA = "0x4CC470", Offset = "0x4CB870", VA = "0x104CC470")]
		public ValueTuple(T1 item1, T2 item2)
		{
		}

		/// <summary>Returns a value that indicates whether the current <see cref="T:System.ValueTuple`2" /> instance is equal to a specified object.</summary>
		/// <param name="obj">The object to compare with this instance.</param>
		/// <returns>
		///   <see langword="true" /> if the current instance is equal to the specified object; otherwise, <see langword="false" />.</returns>
		// Token: 0x060002F8 RID: 760 RVA: 0x000034B0 File Offset: 0x000016B0
		[Token(Token = "0x60002F8")]
		[Address(RVA = "0x95AFB0", Offset = "0x95A3B0", VA = "0x1095AFB0", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		/// <summary>Returns a value that indicates whether the current <see cref="T:System.ValueTuple`2" /> instance is equal to a specified <see cref="T:System.ValueTuple`2" /> instance.</summary>
		/// <param name="other">The value tuple to compare with this instance.</param>
		/// <returns>
		///   <see langword="true" /> if the current instance is equal to the specified tuple; otherwise, <see langword="false" />.</returns>
		// Token: 0x060002F9 RID: 761 RVA: 0x000034C8 File Offset: 0x000016C8
		[Token(Token = "0x60002F9")]
		[Address(RVA = "0x95B280", Offset = "0x95A680", VA = "0x1095B280", Slot = "4")]
		public bool Equals(ValueTuple<T1, T2> other)
		{
			return default(bool);
		}

		/// <summary>Returns a value that indicates whether the current <see cref="T:System.ValueTuple`2" /> instance is equal to a specified object based on a specified comparison method.</summary>
		/// <param name="other">The object to compare with this instance.</param>
		/// <param name="comparer">An object that defines the method to use to evaluate whether the two objects are equal.</param>
		/// <returns>
		///   <see langword="true" /> if the current instance is equal to the specified objects; otherwise, <see langword="false" />.</returns>
		// Token: 0x060002FA RID: 762 RVA: 0x000034E0 File Offset: 0x000016E0
		[Token(Token = "0x60002FA")]
		[Address(RVA = "0x95C0F0", Offset = "0x95B4F0", VA = "0x1095C0F0", Slot = "5")]
		bool IStructuralEquatable.Equals(object other, IEqualityComparer comparer)
		{
			return default(bool);
		}

		/// <summary>Compares the current <see cref="T:System.ValueTuple`2" /> instance to a specified object by using a specified comparer and returns an integer that indicates whether the current object is before, after, or in the same position as the specified object in the sort order.</summary>
		/// <param name="other">The object to compare with the current instance.</param>
		/// <returns>A signed integer that indicates the relative position of this instance and <paramref name="obj" /> in the sort order, as shown in the following table.  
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
		// Token: 0x060002FB RID: 763 RVA: 0x000034F8 File Offset: 0x000016F8
		[Token(Token = "0x60002FB")]
		[Address(RVA = "0x95C5A0", Offset = "0x95B9A0", VA = "0x1095C5A0", Slot = "8")]
		int IComparable.CompareTo(object other)
		{
			return 0;
		}

		/// <summary>Compares the current <see cref="T:System.ValueTuple`2" /> instance to a specified <see cref="T:System.ValueTuple`2" /> instance.</summary>
		/// <param name="other">The tuple to compare with this instance.</param>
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
		// Token: 0x060002FC RID: 764 RVA: 0x00003510 File Offset: 0x00001710
		[Token(Token = "0x60002FC")]
		[Address(RVA = "0x95AB20", Offset = "0x959F20", VA = "0x1095AB20", Slot = "9")]
		public int CompareTo(ValueTuple<T1, T2> other)
		{
			return 0;
		}

		/// <summary>Compares the current <see cref="T:System.ValueTuple`2" /> instance to a specified object by using a specified comparer and returns an integer that indicates whether the current object is before, after, or in the same position as the specified object in the sort order.</summary>
		/// <param name="other">The object to compare with the current instance.</param>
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
		// Token: 0x060002FD RID: 765 RVA: 0x00003528 File Offset: 0x00001728
		[Token(Token = "0x60002FD")]
		[Address(RVA = "0x95B6A0", Offset = "0x95AAA0", VA = "0x1095B6A0", Slot = "7")]
		int IStructuralComparable.CompareTo(object other, IComparer comparer)
		{
			return 0;
		}

		/// <summary>Calculates the hash code for the current <see cref="T:System.ValueTuple`2" /> instance.</summary>
		/// <returns>The hash code for the current <see cref="T:System.ValueTuple`2" /> instance.</returns>
		// Token: 0x060002FE RID: 766 RVA: 0x00003540 File Offset: 0x00001740
		[Token(Token = "0x60002FE")]
		[Address(RVA = "0x95B5D0", Offset = "0x95A9D0", VA = "0x1095B5D0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Calculates the hash code for the current <see cref="T:System.ValueTuple`2" /> instance by using a specified computation method.</summary>
		/// <param name="comparer">An object whose <see cref="M:System.Collections.IEqualityComparer.GetHashCode(System.Object)" /> method calculates the hash code of the current <see cref="T:System.ValueTuple`2" /> instance.</param>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x060002FF RID: 767 RVA: 0x00003558 File Offset: 0x00001758
		[Token(Token = "0x60002FF")]
		[Address(RVA = "0x95C310", Offset = "0x95B710", VA = "0x1095C310", Slot = "6")]
		int IStructuralEquatable.GetHashCode(IEqualityComparer comparer)
		{
			return 0;
		}

		// Token: 0x06000300 RID: 768 RVA: 0x00003570 File Offset: 0x00001770
		[Token(Token = "0x6000300")]
		[Address(RVA = "0x95B3E0", Offset = "0x95A7E0", VA = "0x1095B3E0")]
		private int GetHashCodeCore(IEqualityComparer comparer)
		{
			return 0;
		}

		/// <summary>Returns a string that represents the value of this <see cref="T:System.ValueTuple`2" /> instance.</summary>
		/// <returns>The string representation of this <see cref="T:System.ValueTuple`2" /> instance.</returns>
		// Token: 0x06000301 RID: 769 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000301")]
		[Address(RVA = "0x95CAA0", Offset = "0x95BEA0", VA = "0x1095CAA0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		/// <summary>Gets the value of the current <see cref="T:System.ValueTuple`2" /> instance's first element.</summary>
		// Token: 0x040001BB RID: 443
		[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40001BB")]
		public T1 Item1;

		/// <summary>Gets the value of the current <see cref="T:System.ValueTuple`2" /> instance's second element.</summary>
		// Token: 0x040001BC RID: 444
		[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40001BC")]
		public T2 Item2;
	}
}
