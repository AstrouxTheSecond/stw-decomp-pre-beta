using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Text
{
	/// <summary>Represents a UTF-8 encoding of Unicode characters.</summary>
	// Token: 0x020001DE RID: 478
	[Token(Token = "0x20001DE")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public class UTF8Encoding : Encoding
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Text.UTF8Encoding" /> class.</summary>
		// Token: 0x060011CD RID: 4557 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60011CD")]
		[Address(RVA = "0xB97440", Offset = "0xB96840", VA = "0x10B97440")]
		public UTF8Encoding()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Text.UTF8Encoding" /> class. A parameter specifies whether to provide a Unicode byte order mark.</summary>
		/// <param name="encoderShouldEmitUTF8Identifier">
		///   <see langword="true" /> to specify that the <see cref="M:System.Text.UTF8Encoding.GetPreamble" /> method returns a Unicode byte order mark; otherwise, <see langword="false" />.</param>
		// Token: 0x060011CE RID: 4558 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60011CE")]
		[Address(RVA = "0xB97410", Offset = "0xB96810", VA = "0x10B97410")]
		public UTF8Encoding(bool encoderShouldEmitUTF8Identifier)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Text.UTF8Encoding" /> class. Parameters specify whether to provide a Unicode byte order mark and whether to throw an exception when an invalid encoding is detected.</summary>
		/// <param name="encoderShouldEmitUTF8Identifier">
		///   <see langword="true" /> to specify that the <see cref="M:System.Text.UTF8Encoding.GetPreamble" /> method should return a Unicode byte order mark; otherwise, <see langword="false" />.</param>
		/// <param name="throwOnInvalidBytes">
		///   <see langword="true" /> to throw an exception when an invalid encoding is detected; otherwise, <see langword="false" />.</param>
		// Token: 0x060011CF RID: 4559 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60011CF")]
		[Address(RVA = "0xB973D0", Offset = "0xB967D0", VA = "0x10B973D0")]
		public UTF8Encoding(bool encoderShouldEmitUTF8Identifier, bool throwOnInvalidBytes)
		{
		}

		// Token: 0x060011D0 RID: 4560 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60011D0")]
		[Address(RVA = "0xB97340", Offset = "0xB96740", VA = "0x10B97340", Slot = "5")]
		internal override void SetDefaultFallbacks()
		{
		}

		/// <summary>Calculates the number of bytes produced by encoding a set of characters from the specified character array.</summary>
		/// <param name="chars">The character array containing the set of characters to encode.</param>
		/// <param name="index">The index of the first character to encode.</param>
		/// <param name="count">The number of characters to encode.</param>
		/// <returns>The number of bytes produced by encoding the specified characters.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="chars" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> or <paramref name="count" /> is less than zero.  
		/// -or-  
		/// <paramref name="index" /> and <paramref name="count" /> do not denote a valid range in <paramref name="chars" />.  
		/// -or-  
		/// The resulting number of bytes is greater than the maximum number that can be returned as an integer.</exception>
		/// <exception cref="T:System.ArgumentException">Error detection is enabled, and <paramref name="chars" /> contains an invalid sequence of characters.</exception>
		/// <exception cref="T:System.Text.EncoderFallbackException">A fallback occurred (see Character Encoding in the .NET Framework for complete explanation)  
		///  -and-  
		///  The <see cref="P:System.Text.Encoding.EncoderFallback" /> property is set to <see cref="T:System.Text.EncoderExceptionFallback" />.</exception>
		// Token: 0x060011D1 RID: 4561 RVA: 0x0000DF68 File Offset: 0x0000C168
		[Token(Token = "0x60011D1")]
		[Address(RVA = "0xB94CF0", Offset = "0xB940F0", VA = "0x10B94CF0", Slot = "11")]
		public override int GetByteCount(char[] chars, int index, int count)
		{
			return 0;
		}

		/// <summary>Calculates the number of bytes produced by encoding the characters in the specified <see cref="T:System.String" />.</summary>
		/// <param name="chars">The <see cref="T:System.String" /> containing the set of characters to encode.</param>
		/// <returns>The number of bytes produced by encoding the specified characters.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="chars" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The resulting number of bytes is greater than the maximum number that can be returned as an integer.</exception>
		/// <exception cref="T:System.ArgumentException">Error detection is enabled, and <paramref name="chars" /> contains an invalid sequence of characters.</exception>
		/// <exception cref="T:System.Text.EncoderFallbackException">A fallback occurred (see Character Encoding in the .NET Framework for complete explanation)  
		///  -and-  
		///  <see cref="P:System.Text.Encoding.EncoderFallback" /> is set to <see cref="T:System.Text.EncoderExceptionFallback" />.</exception>
		// Token: 0x060011D2 RID: 4562 RVA: 0x0000DF80 File Offset: 0x0000C180
		[Token(Token = "0x60011D2")]
		[Address(RVA = "0xB94E00", Offset = "0xB94200", VA = "0x10B94E00", Slot = "10")]
		public override int GetByteCount(string chars)
		{
			return 0;
		}

		/// <summary>Calculates the number of bytes produced by encoding a set of characters starting at the specified character pointer.</summary>
		/// <param name="chars">A pointer to the first character to encode.</param>
		/// <param name="count">The number of characters to encode.</param>
		/// <returns>The number of bytes produced by encoding the specified characters.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="chars" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="count" /> is less than zero.  
		/// -or-  
		/// The resulting number of bytes is greater than the maximum number that can be returned as an integer.</exception>
		/// <exception cref="T:System.ArgumentException">Error detection is enabled, and <paramref name="chars" /> contains an invalid sequence of characters.</exception>
		/// <exception cref="T:System.Text.EncoderFallbackException">A fallback occurred (see Character Encoding in the .NET Framework for a complete explanation)  
		///  -and-  
		///  <see cref="P:System.Text.Encoding.EncoderFallback" /> is set to <see cref="T:System.Text.EncoderExceptionFallback" />.</exception>
		// Token: 0x060011D3 RID: 4563 RVA: 0x0000DF98 File Offset: 0x0000C198
		[Token(Token = "0x60011D3")]
		[Address(RVA = "0xB946A0", Offset = "0xB93AA0", VA = "0x10B946A0", Slot = "12")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x3FF0", Offset = "0x33F0")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x3FF0", Offset = "0x33F0")]
		public unsafe override int GetByteCount(char* chars, int count)
		{
			return 0;
		}

		/// <summary>Encodes a set of characters from the specified <see cref="T:System.String" /> into the specified byte array.</summary>
		/// <param name="s">The <see cref="T:System.String" /> containing the set of characters to encode.</param>
		/// <param name="charIndex">The index of the first character to encode.</param>
		/// <param name="charCount">The number of characters to encode.</param>
		/// <param name="bytes">The byte array to contain the resulting sequence of bytes.</param>
		/// <param name="byteIndex">The index at which to start writing the resulting sequence of bytes.</param>
		/// <returns>The actual number of bytes written into <paramref name="bytes" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="s" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="bytes" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="charIndex" /> or <paramref name="charCount" /> or <paramref name="byteIndex" /> is less than zero.  
		/// -or-  
		/// <paramref name="charIndex" /> and <paramref name="charCount" /> do not denote a valid range in <paramref name="chars" />.  
		/// -or-  
		/// <paramref name="byteIndex" /> is not a valid index in <paramref name="bytes" />.</exception>
		/// <exception cref="T:System.ArgumentException">Error detection is enabled, and <paramref name="s" /> contains an invalid sequence of characters.  
		///  -or-  
		///  <paramref name="bytes" /> does not have enough capacity from <paramref name="byteIndex" /> to the end of the array to accommodate the resulting bytes.</exception>
		/// <exception cref="T:System.Text.EncoderFallbackException">A fallback occurred (see Character Encoding in the .NET Framework for complete explanation)  
		///  -and-  
		///  <see cref="P:System.Text.Encoding.EncoderFallback" /> is set to <see cref="T:System.Text.EncoderExceptionFallback" />.</exception>
		// Token: 0x060011D4 RID: 4564 RVA: 0x0000DFB0 File Offset: 0x0000C1B0
		[Token(Token = "0x60011D4")]
		[Address(RVA = "0xB959B0", Offset = "0xB94DB0", VA = "0x10B959B0", Slot = "18")]
		public override int GetBytes(string s, int charIndex, int charCount, byte[] bytes, int byteIndex)
		{
			return 0;
		}

		/// <summary>Encodes a set of characters from the specified character array into the specified byte array.</summary>
		/// <param name="chars">The character array containing the set of characters to encode.</param>
		/// <param name="charIndex">The index of the first character to encode.</param>
		/// <param name="charCount">The number of characters to encode.</param>
		/// <param name="bytes">The byte array to contain the resulting sequence of bytes.</param>
		/// <param name="byteIndex">The index at which to start writing the resulting sequence of bytes.</param>
		/// <returns>The actual number of bytes written into <paramref name="bytes" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="chars" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="bytes" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="charIndex" /> or <paramref name="charCount" /> or <paramref name="byteIndex" /> is less than zero.  
		/// -or-  
		/// <paramref name="charIndex" /> and <paramref name="charCount" /> do not denote a valid range in <paramref name="chars" />.  
		/// -or-  
		/// <paramref name="byteIndex" /> is not a valid index in <paramref name="bytes" />.</exception>
		/// <exception cref="T:System.ArgumentException">Error detection is enabled, and <paramref name="chars" /> contains an invalid sequence of characters.  
		///  -or-  
		///  <paramref name="bytes" /> does not have enough capacity from <paramref name="byteIndex" /> to the end of the array to accommodate the resulting bytes.</exception>
		/// <exception cref="T:System.Text.EncoderFallbackException">A fallback occurred (see Character Encoding in the .NET Framework for complete explanation)  
		///  -and-  
		///  <see cref="P:System.Text.Encoding.EncoderFallback" /> is set to <see cref="T:System.Text.EncoderExceptionFallback" />.</exception>
		// Token: 0x060011D5 RID: 4565 RVA: 0x0000DFC8 File Offset: 0x0000C1C8
		[Token(Token = "0x60011D5")]
		[Address(RVA = "0xB957F0", Offset = "0xB94BF0", VA = "0x10B957F0", Slot = "16")]
		public override int GetBytes(char[] chars, int charIndex, int charCount, byte[] bytes, int byteIndex)
		{
			return 0;
		}

		/// <summary>Encodes a set of characters starting at the specified character pointer into a sequence of bytes that are stored starting at the specified byte pointer.</summary>
		/// <param name="chars">A pointer to the first character to encode.</param>
		/// <param name="charCount">The number of characters to encode.</param>
		/// <param name="bytes">A pointer to the location at which to start writing the resulting sequence of bytes.</param>
		/// <param name="byteCount">The maximum number of bytes to write.</param>
		/// <returns>The actual number of bytes written at the location indicated by <paramref name="bytes" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="chars" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="bytes" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="charCount" /> or <paramref name="byteCount" /> is less than zero.</exception>
		/// <exception cref="T:System.ArgumentException">Error detection is enabled, and <paramref name="chars" /> contains an invalid sequence of characters.  
		///  -or-  
		///  <paramref name="byteCount" /> is less than the resulting number of bytes.</exception>
		/// <exception cref="T:System.Text.EncoderFallbackException">A fallback occurred (see Character Encoding in the .NET Framework for complete explanation)  
		///  -and-  
		///  <see cref="P:System.Text.Encoding.EncoderFallback" /> is set to <see cref="T:System.Text.EncoderExceptionFallback" />.</exception>
		// Token: 0x060011D6 RID: 4566 RVA: 0x0000DFE0 File Offset: 0x0000C1E0
		[Token(Token = "0x60011D6")]
		[Address(RVA = "0xB95B60", Offset = "0xB94F60", VA = "0x10B95B60", Slot = "20")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x3FF0", Offset = "0x33F0")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x3FF0", Offset = "0x33F0")]
		public unsafe override int GetBytes(char* chars, int charCount, byte* bytes, int byteCount)
		{
			return 0;
		}

		/// <summary>Calculates the number of characters produced by decoding a sequence of bytes from the specified byte array.</summary>
		/// <param name="bytes">The byte array containing the sequence of bytes to decode.</param>
		/// <param name="index">The index of the first byte to decode.</param>
		/// <param name="count">The number of bytes to decode.</param>
		/// <returns>The number of characters produced by decoding the specified sequence of bytes.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="bytes" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> or <paramref name="count" /> is less than zero.  
		/// -or-  
		/// <paramref name="index" /> and <paramref name="count" /> do not denote a valid range in <paramref name="bytes" />.  
		/// -or-  
		/// The resulting number of bytes is greater than the maximum number that can be returned as an integer.</exception>
		/// <exception cref="T:System.ArgumentException">Error detection is enabled, and <paramref name="bytes" /> contains an invalid sequence of bytes.</exception>
		/// <exception cref="T:System.Text.DecoderFallbackException">A fallback occurred (see Character Encoding in the .NET Framework for complete explanation)  
		///  -and-  
		///  <see cref="P:System.Text.Encoding.DecoderFallback" /> is set to <see cref="T:System.Text.DecoderExceptionFallback" />.</exception>
		// Token: 0x060011D7 RID: 4567 RVA: 0x0000DFF8 File Offset: 0x0000C1F8
		[Token(Token = "0x60011D7")]
		[Address(RVA = "0xB96200", Offset = "0xB95600", VA = "0x10B96200", Slot = "21")]
		public override int GetCharCount(byte[] bytes, int index, int count)
		{
			return 0;
		}

		/// <summary>Calculates the number of characters produced by decoding a sequence of bytes starting at the specified byte pointer.</summary>
		/// <param name="bytes">A pointer to the first byte to decode.</param>
		/// <param name="count">The number of bytes to decode.</param>
		/// <returns>The number of characters produced by decoding the specified sequence of bytes.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="bytes" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="count" /> is less than zero.  
		/// -or-  
		/// The resulting number of bytes is greater than the maximum number that can be returned as an integer.</exception>
		/// <exception cref="T:System.ArgumentException">Error detection is enabled, and <paramref name="bytes" /> contains an invalid sequence of bytes.</exception>
		/// <exception cref="T:System.Text.DecoderFallbackException">A fallback occurred (see Character Encoding in the .NET Framework for complete explanation)  
		///  -and-  
		///  <see cref="P:System.Text.Encoding.DecoderFallback" /> is set to <see cref="T:System.Text.DecoderExceptionFallback" />.</exception>
		// Token: 0x060011D8 RID: 4568 RVA: 0x0000E010 File Offset: 0x0000C210
		[Token(Token = "0x60011D8")]
		[Address(RVA = "0xB96130", Offset = "0xB95530", VA = "0x10B96130", Slot = "22")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2BE0", Offset = "0x1FE0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2BE0", Offset = "0x1FE0")]
		public unsafe override int GetCharCount(byte* bytes, int count)
		{
			return 0;
		}

		/// <summary>Decodes a sequence of bytes from the specified byte array into the specified character array.</summary>
		/// <param name="bytes">The byte array containing the sequence of bytes to decode.</param>
		/// <param name="byteIndex">The index of the first byte to decode.</param>
		/// <param name="byteCount">The number of bytes to decode.</param>
		/// <param name="chars">The character array to contain the resulting set of characters.</param>
		/// <param name="charIndex">The index at which to start writing the resulting set of characters.</param>
		/// <returns>The actual number of characters written into <paramref name="chars" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="bytes" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="chars" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="byteIndex" /> or <paramref name="byteCount" /> or <paramref name="charIndex" /> is less than zero.  
		/// -or-  
		/// <paramref name="byteindex" /> and <paramref name="byteCount" /> do not denote a valid range in <paramref name="bytes" />.  
		/// -or-  
		/// <paramref name="charIndex" /> is not a valid index in <paramref name="chars" />.</exception>
		/// <exception cref="T:System.ArgumentException">Error detection is enabled, and <paramref name="bytes" /> contains an invalid sequence of bytes.  
		///  -or-  
		///  <paramref name="chars" /> does not have enough capacity from <paramref name="charIndex" /> to the end of the array to accommodate the resulting characters.</exception>
		/// <exception cref="T:System.Text.DecoderFallbackException">A fallback occurred (see Character Encoding in the .NET Framework for complete explanation)  
		///  -and-  
		///  <see cref="P:System.Text.Encoding.DecoderFallback" /> is set to <see cref="T:System.Text.DecoderExceptionFallback" />.</exception>
		// Token: 0x060011D9 RID: 4569 RVA: 0x0000E028 File Offset: 0x0000C228
		[Token(Token = "0x60011D9")]
		[Address(RVA = "0xB96400", Offset = "0xB95800", VA = "0x10B96400", Slot = "26")]
		public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex)
		{
			return 0;
		}

		/// <summary>Decodes a sequence of bytes starting at the specified byte pointer into a set of characters that are stored starting at the specified character pointer.</summary>
		/// <param name="bytes">A pointer to the first byte to decode.</param>
		/// <param name="byteCount">The number of bytes to decode.</param>
		/// <param name="chars">A pointer to the location at which to start writing the resulting set of characters.</param>
		/// <param name="charCount">The maximum number of characters to write.</param>
		/// <returns>The actual number of characters written at the location indicated by <paramref name="chars" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="bytes" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="chars" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="byteCount" /> or <paramref name="charCount" /> is less than zero.</exception>
		/// <exception cref="T:System.ArgumentException">Error detection is enabled, and <paramref name="bytes" /> contains an invalid sequence of bytes.  
		///  -or-  
		///  <paramref name="charCount" /> is less than the resulting number of characters.</exception>
		/// <exception cref="T:System.Text.DecoderFallbackException">A fallback occurred (see Character Encoding in the .NET Framework for complete explanation)  
		///  -and-  
		///  <see cref="P:System.Text.Encoding.DecoderFallback" /> is set to <see cref="T:System.Text.DecoderExceptionFallback" />.</exception>
		// Token: 0x060011DA RID: 4570 RVA: 0x0000E040 File Offset: 0x0000C240
		[Token(Token = "0x60011DA")]
		[Address(RVA = "0xB96310", Offset = "0xB95710", VA = "0x10B96310", Slot = "27")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x3FF0", Offset = "0x33F0")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x3FF0", Offset = "0x33F0")]
		public unsafe override int GetChars(byte* bytes, int byteCount, char* chars, int charCount)
		{
			return 0;
		}

		/// <summary>Decodes a range of bytes from a byte array into a string.</summary>
		/// <param name="bytes">The byte array containing the sequence of bytes to decode.</param>
		/// <param name="index">The index of the first byte to decode.</param>
		/// <param name="count">The number of bytes to decode.</param>
		/// <returns>A <see cref="T:System.String" /> containing the results of decoding the specified sequence of bytes.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="bytes" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> or <paramref name="count" /> is less than zero.  
		/// -or-  
		/// <paramref name="index" /> and <paramref name="count" /> do not denote a valid range in <paramref name="bytes" />.</exception>
		/// <exception cref="T:System.ArgumentException">Error detection is enabled, and <paramref name="bytes" /> contains an invalid sequence of bytes.</exception>
		/// <exception cref="T:System.Text.DecoderFallbackException">A fallback occurred (see Character Encoding in the .NET Framework for complete explanation)  
		///  -and-  
		///  <see cref="P:System.Text.Encoding.DecoderFallback" /> is set to <see cref="T:System.Text.DecoderExceptionFallback" />.</exception>
		// Token: 0x060011DB RID: 4571 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60011DB")]
		[Address(RVA = "0xB97210", Offset = "0xB96610", VA = "0x10B97210", Slot = "35")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		public override string GetString(byte[] bytes, int index, int count)
		{
			return null;
		}

		// Token: 0x060011DC RID: 4572 RVA: 0x0000E058 File Offset: 0x0000C258
		[Token(Token = "0x60011DC")]
		[Address(RVA = "0xB94770", Offset = "0xB93B70", VA = "0x10B94770", Slot = "13")]
		internal unsafe override int GetByteCount(char* chars, int count, EncoderNLS baseEncoder)
		{
			return 0;
		}

		// Token: 0x060011DD RID: 4573 RVA: 0x0000E070 File Offset: 0x0000C270
		[Token(Token = "0x60011DD")]
		[Address(RVA = "0xB97320", Offset = "0xB96720", VA = "0x10B97320")]
		private unsafe static int PtrDiff(char* a, char* b)
		{
			return 0;
		}

		// Token: 0x060011DE RID: 4574 RVA: 0x0000E088 File Offset: 0x0000C288
		[Token(Token = "0x60011DE")]
		[Address(RVA = "0xB97330", Offset = "0xB96730", VA = "0x10B97330")]
		private unsafe static int PtrDiff(byte* a, byte* b)
		{
			return 0;
		}

		// Token: 0x060011DF RID: 4575 RVA: 0x0000E0A0 File Offset: 0x0000C2A0
		[Token(Token = "0x60011DF")]
		[Address(RVA = "0x384F50", Offset = "0x384350", VA = "0x10384F50")]
		private static bool InRange(int ch, int start, int end)
		{
			return default(bool);
		}

		// Token: 0x060011E0 RID: 4576 RVA: 0x0000E0B8 File Offset: 0x0000C2B8
		[Token(Token = "0x60011E0")]
		[Address(RVA = "0xB95120", Offset = "0xB94520", VA = "0x10B95120", Slot = "19")]
		internal unsafe override int GetBytes(char* chars, int charCount, byte* bytes, int byteCount, EncoderNLS baseEncoder)
		{
			return 0;
		}

		// Token: 0x060011E1 RID: 4577 RVA: 0x0000E0D0 File Offset: 0x0000C2D0
		[Token(Token = "0x60011E1")]
		[Address(RVA = "0xB95C50", Offset = "0xB95050", VA = "0x10B95C50", Slot = "23")]
		internal unsafe override int GetCharCount(byte* bytes, int count, DecoderNLS baseDecoder)
		{
			return 0;
		}

		// Token: 0x060011E2 RID: 4578 RVA: 0x0000E0E8 File Offset: 0x0000C2E8
		[Token(Token = "0x60011E2")]
		[Address(RVA = "0xB965C0", Offset = "0xB959C0", VA = "0x10B965C0", Slot = "28")]
		internal unsafe override int GetChars(byte* bytes, int byteCount, char* chars, int charCount, DecoderNLS baseDecoder)
		{
			return 0;
		}

		// Token: 0x060011E3 RID: 4579 RVA: 0x0000E100 File Offset: 0x0000C300
		[Token(Token = "0x60011E3")]
		[Address(RVA = "0xB94600", Offset = "0xB93A00", VA = "0x10B94600")]
		private unsafe bool FallbackInvalidByteSequence(ref byte* pSrc, int ch, DecoderFallbackBuffer fallback, ref char* pTarget)
		{
			return default(bool);
		}

		// Token: 0x060011E4 RID: 4580 RVA: 0x0000E118 File Offset: 0x0000C318
		[Token(Token = "0x60011E4")]
		[Address(RVA = "0xB94660", Offset = "0xB93A60", VA = "0x10B94660")]
		private unsafe int FallbackInvalidByteSequence(byte* pSrc, int ch, DecoderFallbackBuffer fallback)
		{
			return 0;
		}

		// Token: 0x060011E5 RID: 4581 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60011E5")]
		[Address(RVA = "0xB94E80", Offset = "0xB94280", VA = "0x10B94E80")]
		private unsafe byte[] GetBytesUnknown(ref byte* pSrc, int ch)
		{
			return null;
		}

		/// <summary>Obtains a decoder that converts a UTF-8 encoded sequence of bytes into a sequence of Unicode characters.</summary>
		/// <returns>A decoder that converts a UTF-8 encoded sequence of bytes into a sequence of Unicode characters.</returns>
		// Token: 0x060011E6 RID: 4582 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60011E6")]
		[Address(RVA = "0xB96E40", Offset = "0xB96240", VA = "0x10B96E40", Slot = "30")]
		public override Decoder GetDecoder()
		{
			return null;
		}

		/// <summary>Obtains an encoder that converts a sequence of Unicode characters into a UTF-8 encoded sequence of bytes.</summary>
		/// <returns>A <see cref="T:System.Text.Encoder" /> that converts a sequence of Unicode characters into a UTF-8 encoded sequence of bytes.</returns>
		// Token: 0x060011E7 RID: 4583 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60011E7")]
		[Address(RVA = "0xB96E90", Offset = "0xB96290", VA = "0x10B96E90", Slot = "31")]
		public override Encoder GetEncoder()
		{
			return null;
		}

		/// <summary>Calculates the maximum number of bytes produced by encoding the specified number of characters.</summary>
		/// <param name="charCount">The number of characters to encode.</param>
		/// <returns>The maximum number of bytes produced by encoding the specified number of characters.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="charCount" /> is less than zero.  
		/// -or-  
		/// The resulting number of bytes is greater than the maximum number that can be returned as an integer.</exception>
		/// <exception cref="T:System.Text.EncoderFallbackException">A fallback occurred (see Character Encoding in the .NET Framework for complete explanation)  
		///  -and-  
		///  <see cref="P:System.Text.Encoding.EncoderFallback" /> is set to <see cref="T:System.Text.EncoderExceptionFallback" />.</exception>
		// Token: 0x060011E8 RID: 4584 RVA: 0x0000E130 File Offset: 0x0000C330
		[Token(Token = "0x60011E8")]
		[Address(RVA = "0xB96F40", Offset = "0xB96340", VA = "0x10B96F40", Slot = "32")]
		public override int GetMaxByteCount(int charCount)
		{
			return 0;
		}

		/// <summary>Calculates the maximum number of characters produced by decoding the specified number of bytes.</summary>
		/// <param name="byteCount">The number of bytes to decode.</param>
		/// <returns>The maximum number of characters produced by decoding the specified number of bytes.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="byteCount" /> is less than zero.  
		/// -or-  
		/// The resulting number of bytes is greater than the maximum number that can be returned as an integer.</exception>
		/// <exception cref="T:System.Text.DecoderFallbackException">A fallback occurred (see Character Encoding in the .NET Framework for complete explanation)  
		///  -and-  
		///  <see cref="P:System.Text.Encoding.DecoderFallback" /> is set to <see cref="T:System.Text.DecoderExceptionFallback" />.</exception>
		// Token: 0x060011E9 RID: 4585 RVA: 0x0000E148 File Offset: 0x0000C348
		[Token(Token = "0x60011E9")]
		[Address(RVA = "0xB97070", Offset = "0xB96470", VA = "0x10B97070", Slot = "33")]
		public override int GetMaxCharCount(int byteCount)
		{
			return 0;
		}

		/// <summary>Returns a Unicode byte order mark encoded in UTF-8 format, if the <see cref="T:System.Text.UTF8Encoding" /> encoding object is configured to supply one.</summary>
		/// <returns>A byte array containing the Unicode byte order mark, if the <see cref="T:System.Text.UTF8Encoding" /> encoding object is configured to supply one. Otherwise, this method returns a zero-length byte array.</returns>
		// Token: 0x060011EA RID: 4586 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60011EA")]
		[Address(RVA = "0xB97190", Offset = "0xB96590", VA = "0x10B97190", Slot = "6")]
		public override byte[] GetPreamble()
		{
			return null;
		}

		/// <summary>Determines whether the specified object is equal to the current <see cref="T:System.Text.UTF8Encoding" /> object.</summary>
		/// <param name="value">The object to compare with the current instance.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="value" /> is an instance of <see cref="T:System.Text.UTF8Encoding" /> and is equal to the current object; otherwise, <see langword="false" />.</returns>
		// Token: 0x060011EB RID: 4587 RVA: 0x0000E160 File Offset: 0x0000C360
		[Token(Token = "0x60011EB")]
		[Address(RVA = "0xB94550", Offset = "0xB93950", VA = "0x10B94550", Slot = "0")]
		public override bool Equals(object value)
		{
			return default(bool);
		}

		/// <summary>Returns the hash code for the current instance.</summary>
		/// <returns>The hash code for the current instance.</returns>
		// Token: 0x060011EC RID: 4588 RVA: 0x0000E178 File Offset: 0x0000C378
		[Token(Token = "0x60011EC")]
		[Address(RVA = "0xB96EE0", Offset = "0xB962E0", VA = "0x10B96EE0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x04000968 RID: 2408
		[Token(Token = "0x4000968")]
		private const int UTF8_CODEPAGE = 65001;

		// Token: 0x04000969 RID: 2409
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000969")]
		private bool emitUTF8Identifier;

		// Token: 0x0400096A RID: 2410
		[FieldOffset(Offset = "0x1D")]
		[Token(Token = "0x400096A")]
		private bool isThrowException;

		// Token: 0x0400096B RID: 2411
		[Token(Token = "0x400096B")]
		private const int FinalByte = 536870912;

		// Token: 0x0400096C RID: 2412
		[Token(Token = "0x400096C")]
		private const int SupplimentarySeq = 268435456;

		// Token: 0x0400096D RID: 2413
		[Token(Token = "0x400096D")]
		private const int ThreeByteSeq = 134217728;

		// Token: 0x020001DF RID: 479
		[Token(Token = "0x20001DF")]
		[Serializable]
		internal class UTF8Encoder : EncoderNLS, ISerializable
		{
			// Token: 0x060011ED RID: 4589 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60011ED")]
			[Address(RVA = "0xB87A50", Offset = "0xB86E50", VA = "0x10B87A50")]
			public UTF8Encoder(UTF8Encoding encoding)
			{
			}

			// Token: 0x060011EE RID: 4590 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60011EE")]
			[Address(RVA = "0xB94300", Offset = "0xB93700", VA = "0x10B94300")]
			internal UTF8Encoder(SerializationInfo info, StreamingContext context)
			{
			}

			// Token: 0x060011EF RID: 4591 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60011EF")]
			[Address(RVA = "0xB94240", Offset = "0xB93640", VA = "0x10B94240", Slot = "11")]
			void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
			{
			}

			// Token: 0x060011F0 RID: 4592 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60011F0")]
			[Address(RVA = "0xB94210", Offset = "0xB93610", VA = "0x10B94210", Slot = "4")]
			public override void Reset()
			{
			}

			// Token: 0x170001C0 RID: 448
			// (get) Token: 0x060011F1 RID: 4593 RVA: 0x0000E190 File Offset: 0x0000C390
			[Token(Token = "0x170001C0")]
			internal override bool HasState
			{
				[Token(Token = "0x60011F1")]
				[Address(RVA = "0xB90330", Offset = "0xB8F730", VA = "0x10B90330", Slot = "12")]
				get
				{
					return default(bool);
				}
			}

			// Token: 0x0400096E RID: 2414
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x400096E")]
			internal int surrogateChar;
		}

		// Token: 0x020001E0 RID: 480
		[Token(Token = "0x20001E0")]
		[Serializable]
		internal class UTF8Decoder : DecoderNLS, ISerializable
		{
			// Token: 0x060011F2 RID: 4594 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60011F2")]
			[Address(RVA = "0xB86FB0", Offset = "0xB863B0", VA = "0x10B86FB0")]
			public UTF8Decoder(UTF8Encoding encoding)
			{
			}

			// Token: 0x060011F3 RID: 4595 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60011F3")]
			[Address(RVA = "0xB93FB0", Offset = "0xB933B0", VA = "0x10B93FB0")]
			internal UTF8Decoder(SerializationInfo info, StreamingContext context)
			{
			}

			// Token: 0x060011F4 RID: 4596 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60011F4")]
			[Address(RVA = "0xB93ED0", Offset = "0xB932D0", VA = "0x10B93ED0", Slot = "13")]
			void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
			{
			}

			// Token: 0x060011F5 RID: 4597 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60011F5")]
			[Address(RVA = "0xB93EA0", Offset = "0xB932A0", VA = "0x10B93EA0", Slot = "4")]
			public override void Reset()
			{
			}

			// Token: 0x170001C1 RID: 449
			// (get) Token: 0x060011F6 RID: 4598 RVA: 0x0000E1A8 File Offset: 0x0000C3A8
			[Token(Token = "0x170001C1")]
			internal override bool HasState
			{
				[Token(Token = "0x60011F6")]
				[Address(RVA = "0x7458E0", Offset = "0x744CE0", VA = "0x107458E0", Slot = "14")]
				get
				{
					return default(bool);
				}
			}

			// Token: 0x0400096F RID: 2415
			[FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x400096F")]
			internal int bits;
		}
	}
}
