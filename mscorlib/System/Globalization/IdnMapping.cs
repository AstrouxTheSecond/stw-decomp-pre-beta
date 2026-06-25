using System;
using Cpp2IlInjected;

namespace System.Globalization
{
	/// <summary>Supports the use of non-ASCII characters for Internet domain names. This class cannot be inherited.</summary>
	// Token: 0x020002EE RID: 750
	[Token(Token = "0x20002EE")]
	public sealed class IdnMapping
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Globalization.IdnMapping" /> class.</summary>
		// Token: 0x06001AE2 RID: 6882 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001AE2")]
		[Address(RVA = "0x861F30", Offset = "0x861330", VA = "0x10861F30")]
		public IdnMapping()
		{
		}

		/// <summary>Indicates whether a specified object and the current <see cref="T:System.Globalization.IdnMapping" /> object are equal.</summary>
		/// <param name="obj">The object to compare to the current object.</param>
		/// <returns>
		///   <see langword="true" /> if the object specified by the <paramref name="obj" /> parameter is derived from <see cref="T:System.Globalization.IdnMapping" /> and its <see cref="P:System.Globalization.IdnMapping.AllowUnassigned" /> and <see cref="P:System.Globalization.IdnMapping.UseStd3AsciiRules" /> properties are equal; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001AE3 RID: 6883 RVA: 0x00011FA0 File Offset: 0x000101A0
		[Token(Token = "0x6001AE3")]
		[Address(RVA = "0x8611F0", Offset = "0x8605F0", VA = "0x108611F0", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		/// <summary>Returns a hash code for this <see cref="T:System.Globalization.IdnMapping" /> object.</summary>
		/// <returns>One of four 32-bit signed constants derived from the properties of an <see cref="T:System.Globalization.IdnMapping" /> object.  The return value has no special meaning and is not suitable for use in a hash code algorithm.</returns>
		// Token: 0x06001AE4 RID: 6884 RVA: 0x00011FB8 File Offset: 0x000101B8
		[Token(Token = "0x6001AE4")]
		[Address(RVA = "0x8613D0", Offset = "0x8607D0", VA = "0x108613D0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Encodes a string of domain name labels that consist of Unicode characters to a string of displayable Unicode characters in the US-ASCII character range. The string is formatted according to the IDNA standard.</summary>
		/// <param name="unicode">The string to convert, which consists of one or more domain name labels delimited with label separators.</param>
		/// <returns>The equivalent of the string specified by the <paramref name="unicode" /> parameter, consisting of displayable Unicode characters in the US-ASCII character range (U+0020 to U+007E) and formatted according to the IDNA standard.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="unicode" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="unicode" /> is invalid based on the <see cref="P:System.Globalization.IdnMapping.AllowUnassigned" /> and <see cref="P:System.Globalization.IdnMapping.UseStd3AsciiRules" /> properties, and the IDNA standard.</exception>
		// Token: 0x06001AE5 RID: 6885 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001AE5")]
		[Address(RVA = "0x861310", Offset = "0x860710", VA = "0x10861310")]
		public string GetAscii(string unicode)
		{
			return null;
		}

		/// <summary>Encodes the specified number of characters in a  substring of domain name labels that include Unicode characters outside the US-ASCII character range. The substring is converted to a string of displayable Unicode characters in the US-ASCII character range and is formatted according to the IDNA standard.</summary>
		/// <param name="unicode">The string to convert, which consists of one or more domain name labels delimited with label separators.</param>
		/// <param name="index">A zero-based offset into <paramref name="unicode" /> that specifies the start of the substring.</param>
		/// <param name="count">The number of characters to convert in the substring that starts at the position specified by  <paramref name="index" /> in the <paramref name="unicode" /> string.</param>
		/// <returns>The equivalent of the substring specified by the <paramref name="unicode" />, <paramref name="index" />, and <paramref name="count" /> parameters, consisting of displayable Unicode characters in the US-ASCII character range (U+0020 to U+007E) and formatted according to the IDNA standard.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="unicode" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> or <paramref name="count" /> is less than zero.  
		/// -or-  
		/// <paramref name="index" /> is greater than the length of <paramref name="unicode" />.  
		/// -or-  
		/// <paramref name="index" /> is greater than the length of <paramref name="unicode" /> minus <paramref name="count" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="unicode" /> is invalid based on the <see cref="P:System.Globalization.IdnMapping.AllowUnassigned" /> and <see cref="P:System.Globalization.IdnMapping.UseStd3AsciiRules" /> properties, and the IDNA standard.</exception>
		// Token: 0x06001AE6 RID: 6886 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001AE6")]
		[Address(RVA = "0x861250", Offset = "0x860650", VA = "0x10861250")]
		public string GetAscii(string unicode, int index, int count)
		{
			return null;
		}

		// Token: 0x06001AE7 RID: 6887 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001AE7")]
		[Address(RVA = "0x861030", Offset = "0x860430", VA = "0x10861030")]
		private string Convert(string input, int index, int count, bool toAscii)
		{
			return null;
		}

		// Token: 0x06001AE8 RID: 6888 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001AE8")]
		[Address(RVA = "0x861660", Offset = "0x860A60", VA = "0x10861660")]
		private string ToAscii(string s, int offset)
		{
			return null;
		}

		// Token: 0x06001AE9 RID: 6889 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001AE9")]
		[Address(RVA = "0x861A50", Offset = "0x860E50", VA = "0x10861A50")]
		private void VerifyLength(string s, int offset)
		{
		}

		// Token: 0x06001AEA RID: 6890 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001AEA")]
		[Address(RVA = "0x861570", Offset = "0x860970", VA = "0x10861570")]
		private string NamePrep(string s, int offset)
		{
			return null;
		}

		// Token: 0x06001AEB RID: 6891 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001AEB")]
		[Address(RVA = "0x861B30", Offset = "0x860F30", VA = "0x10861B30")]
		private void VerifyProhibitedCharacters(string s, int offset)
		{
		}

		// Token: 0x06001AEC RID: 6892 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001AEC")]
		[Address(RVA = "0x861D50", Offset = "0x861150", VA = "0x10861D50")]
		private void VerifyStd3AsciiRules(string s, int offset)
		{
		}

		/// <summary>Decodes a string of one or more domain name labels, encoded according to the IDNA standard, to a string of Unicode characters.</summary>
		/// <param name="ascii">The string to decode, which consists of one or more labels in the US-ASCII character range (U+0020 to U+007E) encoded according to the IDNA standard.</param>
		/// <returns>The Unicode equivalent of the IDNA substring specified by the <paramref name="ascii" /> parameter.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="ascii" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="ascii" /> is invalid based on the <see cref="P:System.Globalization.IdnMapping.AllowUnassigned" /> and <see cref="P:System.Globalization.IdnMapping.UseStd3AsciiRules" /> properties, and the IDNA standard.</exception>
		// Token: 0x06001AED RID: 6893 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001AED")]
		[Address(RVA = "0x8614B0", Offset = "0x8608B0", VA = "0x108614B0")]
		public string GetUnicode(string ascii)
		{
			return null;
		}

		/// <summary>Decodes a substring of a specified length that contains one or more domain name labels, encoded according to the IDNA standard, to a string of Unicode characters.</summary>
		/// <param name="ascii">The string to decode, which consists of one or more labels in the US-ASCII character range (U+0020 to U+007E) encoded according to the IDNA standard.</param>
		/// <param name="index">A zero-based offset into <paramref name="ascii" /> that specifies the start of the substring.</param>
		/// <param name="count">The number of characters to convert in the substring that starts at the position specified by <paramref name="index" /> in the <paramref name="ascii" /> string.</param>
		/// <returns>The Unicode equivalent of the IDNA substring specified by the <paramref name="ascii" />, <paramref name="index" />, and <paramref name="count" /> parameters.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="ascii" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> or <paramref name="count" /> is less than zero.  
		/// -or-  
		/// <paramref name="index" /> is greater than the length of <paramref name="ascii" />.  
		/// -or-  
		/// <paramref name="index" /> is greater than the length of <paramref name="ascii" /> minus <paramref name="count" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="ascii" /> is invalid based on the <see cref="P:System.Globalization.IdnMapping.AllowUnassigned" /> and <see cref="P:System.Globalization.IdnMapping.UseStd3AsciiRules" /> properties, and the IDNA standard.</exception>
		// Token: 0x06001AEE RID: 6894 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001AEE")]
		[Address(RVA = "0x8613F0", Offset = "0x8607F0", VA = "0x108613F0")]
		public string GetUnicode(string ascii, int index, int count)
		{
			return null;
		}

		// Token: 0x06001AEF RID: 6895 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001AEF")]
		[Address(RVA = "0x8618F0", Offset = "0x860CF0", VA = "0x108618F0")]
		private string ToUnicode(string s, int offset)
		{
			return null;
		}

		// Token: 0x04000F1C RID: 3868
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000F1C")]
		private bool allow_unassigned;

		// Token: 0x04000F1D RID: 3869
		[FieldOffset(Offset = "0x9")]
		[Token(Token = "0x4000F1D")]
		private bool use_std3;

		// Token: 0x04000F1E RID: 3870
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000F1E")]
		private Punycode puny;
	}
}
