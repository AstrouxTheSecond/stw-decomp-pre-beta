using System;
using System.Globalization;
using Cpp2IlInjected;

namespace System.Collections
{
	/// <summary>Compares two objects for equivalence, ignoring the case of strings.</summary>
	// Token: 0x0200054D RID: 1357
	[Token(Token = "0x200054D")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public class CaseInsensitiveComparer : IComparer
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.CaseInsensitiveComparer" /> class using the <see cref="P:System.Threading.Thread.CurrentCulture" /> of the current thread.</summary>
		// Token: 0x060027C0 RID: 10176 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60027C0")]
		[Address(RVA = "0x997F60", Offset = "0x997360", VA = "0x10997F60")]
		public CaseInsensitiveComparer()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.CaseInsensitiveComparer" /> class using the specified <see cref="T:System.Globalization.CultureInfo" />.</summary>
		/// <param name="culture">The <see cref="T:System.Globalization.CultureInfo" /> to use for the new <see cref="T:System.Collections.CaseInsensitiveComparer" />.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="culture" /> is <see langword="null" />.</exception>
		// Token: 0x060027C1 RID: 10177 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60027C1")]
		[Address(RVA = "0x997EE0", Offset = "0x9972E0", VA = "0x10997EE0")]
		public CaseInsensitiveComparer(CultureInfo culture)
		{
		}

		/// <summary>Gets an instance of <see cref="T:System.Collections.CaseInsensitiveComparer" /> that is associated with the <see cref="P:System.Threading.Thread.CurrentCulture" /> of the current thread and that is always available.</summary>
		/// <returns>An instance of <see cref="T:System.Collections.CaseInsensitiveComparer" /> that is associated with the <see cref="P:System.Threading.Thread.CurrentCulture" /> of the current thread.</returns>
		// Token: 0x170005D2 RID: 1490
		// (get) Token: 0x060027C2 RID: 10178 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170005D2")]
		public static CaseInsensitiveComparer Default
		{
			[Token(Token = "0x60027C2")]
			[Address(RVA = "0x997FF0", Offset = "0x9973F0", VA = "0x10997FF0")]
			get
			{
				return null;
			}
		}

		/// <summary>Performs a case-insensitive comparison of two objects of the same type and returns a value indicating whether one is less than, equal to, or greater than the other.</summary>
		/// <param name="a">The first object to compare.</param>
		/// <param name="b">The second object to compare.</param>
		/// <returns>A signed integer that indicates the relative values of <paramref name="a" /> and <paramref name="b" />, as shown in the following table.  
		///   Value  
		///
		///   Meaning  
		///
		///   Less than zero  
		///
		///  <paramref name="a" /> is less than <paramref name="b" />, with casing ignored.  
		///
		///   Zero  
		///
		///  <paramref name="a" /> equals <paramref name="b" />, with casing ignored.  
		///
		///   Greater than zero  
		///
		///  <paramref name="a" /> is greater than <paramref name="b" />, with casing ignored.</returns>
		/// <exception cref="T:System.ArgumentException">Neither <paramref name="a" /> nor <paramref name="b" /> implements the <see cref="T:System.IComparable" /> interface.  
		///  -or-  
		///  <paramref name="a" /> and <paramref name="b" /> are of different types.</exception>
		// Token: 0x060027C3 RID: 10179 RVA: 0x00015960 File Offset: 0x00013B60
		[Token(Token = "0x60027C3")]
		[Address(RVA = "0x997D00", Offset = "0x997100", VA = "0x10997D00", Slot = "4")]
		public int Compare(object a, object b)
		{
			return 0;
		}

		// Token: 0x04001753 RID: 5971
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001753")]
		private CompareInfo m_compareInfo;
	}
}
