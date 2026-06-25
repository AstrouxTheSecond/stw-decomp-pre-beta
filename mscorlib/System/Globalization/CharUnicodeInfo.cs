using System;
using Cpp2IlInjected;

namespace System.Globalization
{
	/// <summary>Retrieves information about a Unicode character. This class cannot be inherited.</summary>
	// Token: 0x020002B2 RID: 690
	[Token(Token = "0x20002B2")]
	public static class CharUnicodeInfo
	{
		// Token: 0x0600186A RID: 6250 RVA: 0x000105D8 File Offset: 0x0000E7D8
		[Token(Token = "0x600186A")]
		[Address(RVA = "0x3D5FE0", Offset = "0x3D53E0", VA = "0x103D5FE0")]
		internal static int InternalConvertToUtf32(string s, int index)
		{
			return 0;
		}

		// Token: 0x0600186B RID: 6251 RVA: 0x000105F0 File Offset: 0x0000E7F0
		[Token(Token = "0x600186B")]
		[Address(RVA = "0x3D6380", Offset = "0x3D5780", VA = "0x103D6380")]
		internal static bool IsWhiteSpace(string s, int index)
		{
			return default(bool);
		}

		// Token: 0x0600186C RID: 6252 RVA: 0x00010608 File Offset: 0x0000E808
		[Token(Token = "0x600186C")]
		[Address(RVA = "0x3D6560", Offset = "0x3D5960", VA = "0x103D6560")]
		internal static bool IsWhiteSpace(char c)
		{
			return default(bool);
		}

		/// <summary>Gets the Unicode category of the specified character.</summary>
		/// <param name="ch">The Unicode character for which to get the Unicode category.</param>
		/// <returns>A <see cref="T:System.Globalization.UnicodeCategory" /> value indicating the category of the specified character.</returns>
		// Token: 0x0600186D RID: 6253 RVA: 0x00010620 File Offset: 0x0000E820
		[Token(Token = "0x600186D")]
		[Address(RVA = "0x3D5F80", Offset = "0x3D5380", VA = "0x103D5F80")]
		public static UnicodeCategory GetUnicodeCategory(char ch)
		{
			return UnicodeCategory.UppercaseLetter;
		}

		/// <summary>Gets the Unicode category of the character at the specified index of the specified string.</summary>
		/// <param name="s">The <see cref="T:System.String" /> containing the Unicode character for which to get the Unicode category.</param>
		/// <param name="index">The index of the Unicode character for which to get the Unicode category.</param>
		/// <returns>A <see cref="T:System.Globalization.UnicodeCategory" /> value indicating the category of the character at the specified index of the specified string.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="s" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is outside the range of valid indexes in <paramref name="s" />.</exception>
		// Token: 0x0600186E RID: 6254 RVA: 0x00010638 File Offset: 0x0000E838
		[Token(Token = "0x600186E")]
		[Address(RVA = "0x3D5DF0", Offset = "0x3D51F0", VA = "0x103D5DF0")]
		public static UnicodeCategory GetUnicodeCategory(string s, int index)
		{
			return UnicodeCategory.UppercaseLetter;
		}

		// Token: 0x0600186F RID: 6255 RVA: 0x00010650 File Offset: 0x0000E850
		[Token(Token = "0x600186F")]
		[Address(RVA = "0x3D6160", Offset = "0x3D5560", VA = "0x103D6160")]
		internal static UnicodeCategory InternalGetUnicodeCategory(int ch)
		{
			return UnicodeCategory.UppercaseLetter;
		}

		// Token: 0x06001870 RID: 6256 RVA: 0x00010668 File Offset: 0x0000E868
		[Token(Token = "0x6001870")]
		[Address(RVA = "0x3D6080", Offset = "0x3D5480", VA = "0x103D6080")]
		internal static byte InternalGetCategoryValue(int ch, int offset)
		{
			return 0;
		}

		// Token: 0x06001871 RID: 6257 RVA: 0x00010680 File Offset: 0x0000E880
		[Token(Token = "0x6001871")]
		[Address(RVA = "0x3D6280", Offset = "0x3D5680", VA = "0x103D6280")]
		internal static UnicodeCategory InternalGetUnicodeCategory(string value, int index)
		{
			return UnicodeCategory.UppercaseLetter;
		}

		// Token: 0x06001872 RID: 6258 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001872")]
		[Address(RVA = "0x3D6600", Offset = "0x3D5A00", VA = "0x103D6600")]
		static CharUnicodeInfo()
		{
		}

		// Token: 0x04000CB0 RID: 3248
		[Token(Token = "0x4000CB0")]
		private static ushort[] s_pCategoryLevel1Index;

		// Token: 0x04000CB1 RID: 3249
		[Token(Token = "0x4000CB1")]
		private static byte[] s_pCategoriesValue;

		// Token: 0x04000CB2 RID: 3250
		[Token(Token = "0x4000CB2")]
		private static ushort[] s_pNumericLevel1Index;

		// Token: 0x04000CB3 RID: 3251
		[Token(Token = "0x4000CB3")]
		private static byte[] s_pNumericValues;

		// Token: 0x04000CB4 RID: 3252
		[Token(Token = "0x4000CB4")]
		private static ushort[] s_pDigitValues;

		// Token: 0x020002B3 RID: 691
		[Token(Token = "0x20002B3")]
		internal static class Debug
		{
			// Token: 0x06001873 RID: 6259 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001873")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
			internal static void Assert(bool condition, string message)
			{
			}
		}
	}
}
