using System;
using System.Globalization;
using Cpp2IlInjected;

namespace System.Collections
{
	/// <summary>Supplies a hash code for an object, using a hashing algorithm that ignores the case of strings.</summary>
	// Token: 0x0200054E RID: 1358
	[Token(Token = "0x200054E")]
	[Obsolete]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2EA70", Offset = "0x2DE70")]
	[Attribute(Name = "ObsoleteAttribute", RVA = "0x2EA70", Offset = "0x2DE70")]
	[Serializable]
	public class CaseInsensitiveHashCodeProvider : IHashCodeProvider
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.CaseInsensitiveHashCodeProvider" /> class using the <see cref="P:System.Threading.Thread.CurrentCulture" /> of the current thread.</summary>
		// Token: 0x060027C4 RID: 10180 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60027C4")]
		[Address(RVA = "0x9981E0", Offset = "0x9975E0", VA = "0x109981E0")]
		public CaseInsensitiveHashCodeProvider()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.CaseInsensitiveHashCodeProvider" /> class using the specified <see cref="T:System.Globalization.CultureInfo" />.</summary>
		/// <param name="culture">The <see cref="T:System.Globalization.CultureInfo" /> to use for the new <see cref="T:System.Collections.CaseInsensitiveHashCodeProvider" />.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="culture" /> is <see langword="null" />.</exception>
		// Token: 0x060027C5 RID: 10181 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60027C5")]
		[Address(RVA = "0x998160", Offset = "0x997560", VA = "0x10998160")]
		public CaseInsensitiveHashCodeProvider(CultureInfo culture)
		{
		}

		/// <summary>Gets an instance of <see cref="T:System.Collections.CaseInsensitiveHashCodeProvider" /> that is associated with the <see cref="P:System.Threading.Thread.CurrentCulture" /> of the current thread and that is always available.</summary>
		/// <returns>An instance of <see cref="T:System.Collections.CaseInsensitiveHashCodeProvider" /> that is associated with the <see cref="P:System.Threading.Thread.CurrentCulture" /> of the current thread.</returns>
		// Token: 0x170005D3 RID: 1491
		// (get) Token: 0x060027C6 RID: 10182 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170005D3")]
		public static CaseInsensitiveHashCodeProvider Default
		{
			[Token(Token = "0x60027C6")]
			[Address(RVA = "0x998260", Offset = "0x997660", VA = "0x10998260")]
			get
			{
				return null;
			}
		}

		/// <summary>Returns a hash code for the given object, using a hashing algorithm that ignores the case of strings.</summary>
		/// <param name="obj">The <see cref="T:System.Object" /> for which a hash code is to be returned.</param>
		/// <returns>A hash code for the given object, using a hashing algorithm that ignores the case of strings.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="obj" /> is <see langword="null" />.</exception>
		// Token: 0x060027C7 RID: 10183 RVA: 0x00015978 File Offset: 0x00013B78
		[Token(Token = "0x60027C7")]
		[Address(RVA = "0x9980C0", Offset = "0x9974C0", VA = "0x109980C0", Slot = "4")]
		public int GetHashCode(object obj)
		{
			return 0;
		}

		// Token: 0x04001754 RID: 5972
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001754")]
		private TextInfo m_text;
	}
}
