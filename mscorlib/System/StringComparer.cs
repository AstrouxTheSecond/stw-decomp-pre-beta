using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Represents a string comparison operation that uses specific case and culture-based or ordinal comparison rules.</summary>
	// Token: 0x02000133 RID: 307
	[Token(Token = "0x2000133")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public abstract class StringComparer : IComparer, IEqualityComparer, IComparer<string>, IEqualityComparer<string>
	{
		/// <summary>Gets a <see cref="T:System.StringComparer" /> object that performs a case-insensitive string comparison using the word comparison rules of the invariant culture.</summary>
		/// <returns>A new <see cref="T:System.StringComparer" /> object.</returns>
		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x06000BB1 RID: 2993 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170000E5")]
		public static StringComparer InvariantCultureIgnoreCase
		{
			[Token(Token = "0x6000BB1")]
			[Address(RVA = "0xA3BAE0", Offset = "0xA3AEE0", VA = "0x10A3BAE0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets a <see cref="T:System.StringComparer" /> object that performs case-insensitive string comparisons using the word comparison rules of the current culture.</summary>
		/// <returns>A new object for string comparison.</returns>
		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x06000BB2 RID: 2994 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170000E6")]
		public static StringComparer CurrentCultureIgnoreCase
		{
			[Token(Token = "0x6000BB2")]
			[Address(RVA = "0xA3BA70", Offset = "0xA3AE70", VA = "0x10A3BA70")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets a <see cref="T:System.StringComparer" /> object that performs a case-sensitive ordinal string comparison.</summary>
		/// <returns>A <see cref="T:System.StringComparer" /> object.</returns>
		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x06000BB3 RID: 2995 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170000E7")]
		public static StringComparer Ordinal
		{
			[Token(Token = "0x6000BB3")]
			[Address(RVA = "0xA3BB80", Offset = "0xA3AF80", VA = "0x10A3BB80")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets a <see cref="T:System.StringComparer" /> object that performs a case-insensitive ordinal string comparison.</summary>
		/// <returns>A <see cref="T:System.StringComparer" /> object.</returns>
		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x06000BB4 RID: 2996 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170000E8")]
		public static StringComparer OrdinalIgnoreCase
		{
			[Token(Token = "0x6000BB4")]
			[Address(RVA = "0xA3BB30", Offset = "0xA3AF30", VA = "0x10A3BB30")]
			get
			{
				return null;
			}
		}

		/// <summary>Creates a <see cref="T:System.StringComparer" /> object that compares strings according to the rules of a specified culture.</summary>
		/// <param name="culture">A culture whose linguistic rules are used to perform a string comparison.</param>
		/// <param name="ignoreCase">
		///   <see langword="true" /> to specify that comparison operations be case-insensitive; <see langword="false" /> to specify that comparison operations be case-sensitive.</param>
		/// <returns>A new <see cref="T:System.StringComparer" /> object that performs string comparisons according to the comparison rules used by the <paramref name="culture" /> parameter and the case rule specified by the <paramref name="ignoreCase" /> parameter.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="culture" /> is <see langword="null" />.</exception>
		// Token: 0x06000BB5 RID: 2997 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000BB5")]
		[Address(RVA = "0xA3B7C0", Offset = "0xA3ABC0", VA = "0x10A3B7C0")]
		public static StringComparer Create(CultureInfo culture, bool ignoreCase)
		{
			return null;
		}

		/// <summary>When overridden in a derived class, compares two objects and returns an indication of their relative sort order.</summary>
		/// <param name="x">An object to compare to <paramref name="y" />.</param>
		/// <param name="y">An object to compare to <paramref name="x" />.</param>
		/// <returns>A signed integer that indicates the relative values of <paramref name="x" /> and <paramref name="y" />, as shown in the following table.  
		///   Value  
		///
		///   Meaning  
		///
		///   Less than zero  
		///
		///  <paramref name="x" /> precedes  <paramref name="y" /> in the sort order.  
		///
		///  -or-  
		///
		///  <paramref name="x" /> is <see langword="null" /> and <paramref name="y" /> is not <see langword="null" />.  
		///
		///   Zero  
		///
		///  <paramref name="x" /> is equal to <paramref name="y" />.  
		///
		///  -or-  
		///
		///  <paramref name="x" /> and <paramref name="y" /> are both <see langword="null" />.  
		///
		///   Greater than zero  
		///
		///  <paramref name="x" /> follows <paramref name="y" /> in the sort order.  
		///
		///  -or-  
		///
		///  <paramref name="y" /> is <see langword="null" /> and <paramref name="x" /> is not <see langword="null" />.</returns>
		/// <exception cref="T:System.ArgumentException">Neither <paramref name="x" /> nor <paramref name="y" /> is a <see cref="T:System.String" /> object, and neither <paramref name="x" /> nor <paramref name="y" /> implements the <see cref="T:System.IComparable" /> interface.</exception>
		// Token: 0x06000BB6 RID: 2998 RVA: 0x0000A410 File Offset: 0x00008610
		[Token(Token = "0x6000BB6")]
		[Address(RVA = "0xA3B670", Offset = "0xA3AA70", VA = "0x10A3B670", Slot = "4")]
		public int Compare(object x, object y)
		{
			return 0;
		}

		/// <summary>When overridden in a derived class, indicates whether two objects are equal.</summary>
		/// <param name="x">An object to compare to <paramref name="y" />.</param>
		/// <param name="y">An object to compare to <paramref name="x" />.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="x" /> and <paramref name="y" /> refer to the same object, or <paramref name="x" /> and <paramref name="y" /> are both the same type of object and those objects are equal, or both <paramref name="x" /> and <paramref name="y" /> are <see langword="null" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000BB7 RID: 2999 RVA: 0x0000A428 File Offset: 0x00008628
		[Token(Token = "0x6000BB7")]
		[Address(RVA = "0xA3B840", Offset = "0xA3AC40", VA = "0x10A3B840", Slot = "5")]
		public bool Equals(object x, object y)
		{
			return default(bool);
		}

		/// <summary>When overridden in a derived class, gets the hash code for the specified object.</summary>
		/// <param name="obj">An object.</param>
		/// <returns>A 32-bit signed hash code calculated from the value of the <paramref name="obj" /> parameter.</returns>
		/// <exception cref="T:System.ArgumentException">Not enough memory is available to allocate the buffer that is required to compute the hash code.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="obj" /> is <see langword="null" />.</exception>
		// Token: 0x06000BB8 RID: 3000 RVA: 0x0000A440 File Offset: 0x00008640
		[Token(Token = "0x6000BB8")]
		[Address(RVA = "0xA3B8E0", Offset = "0xA3ACE0", VA = "0x10A3B8E0", Slot = "6")]
		public int GetHashCode(object obj)
		{
			return 0;
		}

		/// <summary>When overridden in a derived class, compares two strings and returns an indication of their relative sort order.</summary>
		/// <param name="x">A string to compare to <paramref name="y" />.</param>
		/// <param name="y">A string to compare to <paramref name="x" />.</param>
		/// <returns>A signed integer that indicates the relative values of <paramref name="x" /> and <paramref name="y" />, as shown in the following table.  
		///   Value  
		///
		///   Meaning  
		///
		///   Less than zero  
		///
		///  <paramref name="x" /> precedes <paramref name="y" /> in the sort order.  
		///
		///  -or-  
		///
		///  <paramref name="x" /> is <see langword="null" /> and <paramref name="y" /> is not <see langword="null" />.  
		///
		///   Zero  
		///
		///  <paramref name="x" /> is equal to <paramref name="y" />.  
		///
		///  -or-  
		///
		///  <paramref name="x" /> and <paramref name="y" /> are both <see langword="null" />.  
		///
		///   Greater than zero  
		///
		///  <paramref name="x" /> follows <paramref name="y" /> in the sort order.  
		///
		///  -or-  
		///
		///  <paramref name="y" /> is <see langword="null" /> and <paramref name="x" /> is not <see langword="null" />.</returns>
		// Token: 0x06000BB9 RID: 3001
		[Token(Token = "0x6000BB9")]
		[Address(Slot = "10")]
		public abstract int Compare(string x, string y);

		/// <summary>When overridden in a derived class, indicates whether two strings are equal.</summary>
		/// <param name="x">A string to compare to <paramref name="y" />.</param>
		/// <param name="y">A string to compare to <paramref name="x" />.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="x" /> and <paramref name="y" /> refer to the same object, or <paramref name="x" /> and <paramref name="y" /> are equal, or <paramref name="x" /> and <paramref name="y" /> are <see langword="null" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000BBA RID: 3002
		[Token(Token = "0x6000BBA")]
		[Address(Slot = "11")]
		public abstract bool Equals(string x, string y);

		/// <summary>When overridden in a derived class, gets the hash code for the specified string.</summary>
		/// <param name="obj">A string.</param>
		/// <returns>A 32-bit signed hash code calculated from the value of the <paramref name="obj" /> parameter.</returns>
		/// <exception cref="T:System.ArgumentException">Not enough memory is available to allocate the buffer that is required to compute the hash code.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="obj" /> is <see langword="null" />.</exception>
		// Token: 0x06000BBB RID: 3003
		[Token(Token = "0x6000BBB")]
		[Address(Slot = "12")]
		public abstract int GetHashCode(string obj);

		/// <summary>Initializes a new instance of the <see cref="T:System.StringComparer" /> class.</summary>
		// Token: 0x06000BBC RID: 3004 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BBC")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		protected StringComparer()
		{
		}

		// Token: 0x06000BBD RID: 3005 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000BBD")]
		[Address(RVA = "0xA3B980", Offset = "0xA3AD80", VA = "0x10A3B980")]
		static StringComparer()
		{
		}

		// Token: 0x040004AE RID: 1198
		[Token(Token = "0x40004AE")]
		private static readonly StringComparer _invariantCulture;

		// Token: 0x040004AF RID: 1199
		[Token(Token = "0x40004AF")]
		private static readonly StringComparer _invariantCultureIgnoreCase;

		// Token: 0x040004B0 RID: 1200
		[Token(Token = "0x40004B0")]
		private static readonly StringComparer _ordinal;

		// Token: 0x040004B1 RID: 1201
		[Token(Token = "0x40004B1")]
		private static readonly StringComparer _ordinalIgnoreCase;
	}
}
