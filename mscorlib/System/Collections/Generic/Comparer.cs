using System;
using Cpp2IlInjected;

namespace System.Collections.Generic
{
	/// <summary>Provides a base class for implementations of the <see cref="T:System.Collections.Generic.IComparer`1" /> generic interface.</summary>
	/// <typeparam name="T">The type of objects to compare.</typeparam>
	// Token: 0x0200059E RID: 1438
	[Token(Token = "0x200059E")]
	[Attribute(Name = "TypeDependencyAttribute", RVA = "0x34DF0", Offset = "0x341F0")]
	[Serializable]
	public abstract class Comparer<T> : IComparer, IComparer<T>
	{
		/// <summary>Returns a default sort order comparer for the type specified by the generic argument.</summary>
		/// <returns>An object that inherits <see cref="T:System.Collections.Generic.Comparer`1" /> and serves as a sort order comparer for type <paramref name="T" />.</returns>
		// Token: 0x17000686 RID: 1670
		// (get) Token: 0x06002A6C RID: 10860 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000686")]
		public static Comparer<T> Default
		{
			[Token(Token = "0x6002A6C")]
			[Address(RVA = "0x7DD350", Offset = "0x7DC750", VA = "0x107DD350")]
			get
			{
				return null;
			}
		}

		// Token: 0x06002A6D RID: 10861 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002A6D")]
		[Address(RVA = "0xF5B740", Offset = "0xF5AB40", VA = "0x10F5B740")]
		private static Comparer<T> CreateComparer()
		{
			return null;
		}

		/// <summary>When overridden in a derived class, performs a comparison of two objects of the same type and returns a value indicating whether one object is less than, equal to, or greater than the other.</summary>
		/// <param name="x">The first object to compare.</param>
		/// <param name="y">The second object to compare.</param>
		/// <returns>A signed integer that indicates the relative values of <paramref name="x" /> and <paramref name="y" />, as shown in the following table.  
		///   Value  
		///
		///   Meaning  
		///
		///   Less than zero  
		///
		///  <paramref name="x" /> is less than <paramref name="y" />.  
		///
		///   Zero  
		///
		///  <paramref name="x" /> equals <paramref name="y" />.  
		///
		///   Greater than zero  
		///
		///  <paramref name="x" /> is greater than <paramref name="y" />.</returns>
		/// <exception cref="T:System.ArgumentException">Type <paramref name="T" /> does not implement either the <see cref="T:System.IComparable`1" /> generic interface or the <see cref="T:System.IComparable" /> interface.</exception>
		// Token: 0x06002A6E RID: 10862
		[Token(Token = "0x6002A6E")]
		[Address(Slot = "6")]
		public abstract int Compare(T x, T y);

		/// <summary>Compares two objects and returns a value indicating whether one is less than, equal to, or greater than the other.</summary>
		/// <param name="x">The first object to compare.</param>
		/// <param name="y">The second object to compare.</param>
		/// <returns>A signed integer that indicates the relative values of <paramref name="x" /> and <paramref name="y" />, as shown in the following table.  
		///   Value  
		///
		///   Meaning  
		///
		///   Less than zero  
		///
		///  <paramref name="x" /> is less than <paramref name="y" />.  
		///
		///   Zero  
		///
		///  <paramref name="x" /> equals <paramref name="y" />.  
		///
		///   Greater than zero  
		///
		///  <paramref name="x" /> is greater than <paramref name="y" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="x" /> or <paramref name="y" /> is of a type that cannot be cast to type <paramref name="T" />.  
		/// -or-  
		/// <paramref name="x" /> and <paramref name="y" /> do not implement either the <see cref="T:System.IComparable`1" /> generic interface or the <see cref="T:System.IComparable" /> interface.</exception>
		// Token: 0x06002A6F RID: 10863 RVA: 0x00016980 File Offset: 0x00014B80
		[Token(Token = "0x6002A6F")]
		[Address(RVA = "0xF5ECA0", Offset = "0xF5E0A0", VA = "0x10F5ECA0", Slot = "4")]
		int IComparer.Compare(object x, object y)
		{
			return 0;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.Generic.Comparer`1" /> class.</summary>
		// Token: 0x06002A70 RID: 10864 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002A70")]
		[Address(RVA = "0x4BAF50", Offset = "0x4BA350", VA = "0x104BAF50")]
		protected Comparer()
		{
		}

		// Token: 0x04001822 RID: 6178
		[Token(Token = "0x4001822")]
		private static Comparer<T> defaultComparer;
	}
}
