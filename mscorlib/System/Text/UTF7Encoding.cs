using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Text
{
	/// <summary>Represents a UTF-7 encoding of Unicode characters.</summary>
	// Token: 0x020001D9 RID: 473
	[Token(Token = "0x20001D9")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public class UTF7Encoding : Encoding
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Text.UTF7Encoding" /> class.</summary>
		// Token: 0x0600119D RID: 4509 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600119D")]
		[Address(RVA = "0xB93E70", Offset = "0xB93270", VA = "0x10B93E70")]
		public UTF7Encoding()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Text.UTF7Encoding" /> class. A parameter specifies whether to allow optional characters.</summary>
		/// <param name="allowOptionals">
		///   <see langword="true" /> to specify that optional characters are allowed; otherwise, <see langword="false" />.</param>
		// Token: 0x0600119E RID: 4510 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600119E")]
		[Address(RVA = "0xB93E40", Offset = "0xB93240", VA = "0x10B93E40")]
		public UTF7Encoding(bool allowOptionals)
		{
		}

		// Token: 0x0600119F RID: 4511 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600119F")]
		[Address(RVA = "0xB93B60", Offset = "0xB92F60", VA = "0x10B93B60")]
		private void MakeTables()
		{
		}

		// Token: 0x060011A0 RID: 4512 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60011A0")]
		[Address(RVA = "0xB93DD0", Offset = "0xB931D0", VA = "0x10B93DD0", Slot = "5")]
		internal override void SetDefaultFallbacks()
		{
		}

		// Token: 0x060011A1 RID: 4513 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60011A1")]
		[Address(RVA = "0xB93DB0", Offset = "0xB931B0", VA = "0x10B93DB0")]
		[OnDeserializing]
		private void OnDeserializing(StreamingContext ctx)
		{
		}

		// Token: 0x060011A2 RID: 4514 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60011A2")]
		[Address(RVA = "0xB93D20", Offset = "0xB93120", VA = "0x10B93D20")]
		[OnDeserialized]
		private void OnDeserialized(StreamingContext ctx)
		{
		}

		/// <summary>Gets a value indicating whether the specified object is equal to the current <see cref="T:System.Text.UTF7Encoding" /> object.</summary>
		/// <param name="value">An object to compare to the current <see cref="T:System.Text.UTF7Encoding" /> object.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="value" /> is a <see cref="T:System.Text.UTF7Encoding" /> object and is equal to the current <see cref="T:System.Text.UTF7Encoding" /> object; otherwise, <see langword="false" />.</returns>
		// Token: 0x060011A3 RID: 4515 RVA: 0x0000DCE0 File Offset: 0x0000BEE0
		[Token(Token = "0x60011A3")]
		[Address(RVA = "0xB92390", Offset = "0xB91790", VA = "0x10B92390", Slot = "0")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		public override bool Equals(object value)
		{
			return default(bool);
		}

		/// <summary>Returns the hash code for the current <see cref="T:System.Text.UTF7Encoding" /> object.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x060011A4 RID: 4516 RVA: 0x0000DCF8 File Offset: 0x0000BEF8
		[Token(Token = "0x60011A4")]
		[Address(RVA = "0xB938A0", Offset = "0xB92CA0", VA = "0x10B938A0", Slot = "2")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Calculates the number of bytes produced by encoding a set of characters from the specified character array.</summary>
		/// <param name="chars">The character array containing the set of characters to encode.</param>
		/// <param name="index">The index of the first character to encode.</param>
		/// <param name="count">The number of characters to encode.</param>
		/// <returns>The number of bytes produced by encoding the specified characters.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="chars" /> is <see langword="null" /> (<see langword="Nothing" />).</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> or <paramref name="count" /> is less than zero.  
		/// -or-  
		/// <paramref name="index" /> and <paramref name="count" /> do not denote a valid range in <paramref name="chars" />.  
		/// -or-  
		/// The resulting number of bytes is greater than the maximum number that can be returned as an int.</exception>
		/// <exception cref="T:System.Text.EncoderFallbackException">A fallback occurred (see Character Encoding in the .NET Framework for complete explanation)  
		///  -and-  
		///  <see cref="P:System.Text.Encoding.EncoderFallback" /> is set to <see cref="T:System.Text.EncoderExceptionFallback" />.</exception>
		// Token: 0x060011A5 RID: 4517 RVA: 0x0000DD10 File Offset: 0x0000BF10
		[Token(Token = "0x60011A5")]
		[Address(RVA = "0xB92540", Offset = "0xB91940", VA = "0x10B92540", Slot = "11")]
		public override int GetByteCount(char[] chars, int index, int count)
		{
			return 0;
		}

		/// <summary>Calculates the number of bytes produced by encoding the characters in the specified <see cref="T:System.String" /> object.</summary>
		/// <param name="s">The <see cref="T:System.String" /> object containing the set of characters to encode.</param>
		/// <returns>The number of bytes produced by encoding the specified characters.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="s" /> is <see langword="null" /> (<see langword="Nothing" />).</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The resulting number of bytes is greater than the maximum number that can be returned as an int.</exception>
		/// <exception cref="T:System.Text.EncoderFallbackException">A fallback occurred (see Character Encoding in the .NET Framework for fuller explanation)  
		///  -and-  
		///  <see cref="P:System.Text.Encoding.EncoderFallback" /> is set to <see cref="T:System.Text.EncoderExceptionFallback" />.</exception>
		// Token: 0x060011A6 RID: 4518 RVA: 0x0000DD28 File Offset: 0x0000BF28
		[Token(Token = "0x60011A6")]
		[Address(RVA = "0xB92650", Offset = "0xB91A50", VA = "0x10B92650", Slot = "10")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		public override int GetByteCount(string s)
		{
			return 0;
		}

		/// <summary>Calculates the number of bytes produced by encoding a set of characters starting at the specified character pointer.</summary>
		/// <param name="chars">A pointer to the first character to encode.</param>
		/// <param name="count">The number of characters to encode.</param>
		/// <returns>The number of bytes produced by encoding the specified characters.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="chars" /> is <see langword="null" /> (<see langword="Nothing" /> in Visual Basic .NET).</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="count" /> is less than zero.  
		/// -or-  
		/// The resulting number of bytes is greater than the maximum number that can be returned as an int.</exception>
		/// <exception cref="T:System.Text.EncoderFallbackException">A fallback occurred (see Character Encoding in the .NET Framework for complete explanation)  
		///  -and-  
		///  <see cref="P:System.Text.Encoding.EncoderFallback" /> is set to <see cref="T:System.Text.EncoderExceptionFallback" />.</exception>
		// Token: 0x060011A7 RID: 4519 RVA: 0x0000DD40 File Offset: 0x0000BF40
		[Token(Token = "0x60011A7")]
		[Address(RVA = "0xB92470", Offset = "0xB91870", VA = "0x10B92470", Slot = "12")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2BE0", Offset = "0x1FE0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2BE0", Offset = "0x1FE0")]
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
		///   <paramref name="s" /> is <see langword="null" /> (<see langword="Nothing" />).  
		/// -or-  
		/// <paramref name="bytes" /> is <see langword="null" /> (<see langword="Nothing" />).</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="charIndex" /> or <paramref name="charCount" /> or <paramref name="byteIndex" /> is less than zero.  
		/// -or-  
		/// <paramref name="charIndex" /> and <paramref name="charCount" /> do not denote a valid range in <paramref name="chars" />.  
		/// -or-  
		/// <paramref name="byteIndex" /> is not a valid index in <paramref name="bytes" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="bytes" /> does not have enough capacity from <paramref name="byteIndex" /> to the end of the array to accommodate the resulting bytes.</exception>
		/// <exception cref="T:System.Text.EncoderFallbackException">A fallback occurred (see Character Encoding in the .NET Framework for fuller explanation)  
		///  -and-  
		///  <see cref="P:System.Text.Encoding.EncoderFallback" /> is set to <see cref="T:System.Text.EncoderExceptionFallback" />.</exception>
		// Token: 0x060011A8 RID: 4520 RVA: 0x0000DD58 File Offset: 0x0000BF58
		[Token(Token = "0x60011A8")]
		[Address(RVA = "0xB92F20", Offset = "0xB92320", VA = "0x10B92F20", Slot = "18")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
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
		///   <paramref name="chars" /> is <see langword="null" /> (<see langword="Nothing" />).  
		/// -or-  
		/// <paramref name="bytes" /> is <see langword="null" /> (<see langword="Nothing" />).</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="charIndex" /> or <paramref name="charCount" /> or <paramref name="byteIndex" /> is less than zero.  
		/// -or-  
		/// <paramref name="charIndex" /> and <paramref name="charCount" /> do not denote a valid range in <paramref name="chars" />.  
		/// -or-  
		/// <paramref name="byteIndex" /> is not a valid index in <paramref name="bytes" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="bytes" /> does not have enough capacity from <paramref name="byteIndex" /> to the end of the array to accommodate the resulting bytes.</exception>
		/// <exception cref="T:System.Text.EncoderFallbackException">A fallback occurred (see Character Encoding in the .NET Framework for fuller explanation)  
		///  -and-  
		///  <see cref="P:System.Text.Encoding.EncoderFallback" /> is set to <see cref="T:System.Text.EncoderExceptionFallback" />.</exception>
		// Token: 0x060011A9 RID: 4521 RVA: 0x0000DD70 File Offset: 0x0000BF70
		[Token(Token = "0x60011A9")]
		[Address(RVA = "0xB926D0", Offset = "0xB91AD0", VA = "0x10B926D0", Slot = "16")]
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
		///   <paramref name="chars" /> is <see langword="null" /> (<see langword="Nothing" />).  
		/// -or-  
		/// <paramref name="bytes" /> is <see langword="null" /> (<see langword="Nothing" />).</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="charCount" /> or <paramref name="byteCount" /> is less than zero.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="byteCount" /> is less than the resulting number of bytes.</exception>
		/// <exception cref="T:System.Text.EncoderFallbackException">A fallback occurred (see Character Encoding in the .NET Framework for fuller explanation)  
		///  -and-  
		///  <see cref="P:System.Text.Encoding.EncoderFallback" /> is set to <see cref="T:System.Text.EncoderExceptionFallback" />.</exception>
		// Token: 0x060011AA RID: 4522 RVA: 0x0000DD88 File Offset: 0x0000BF88
		[Token(Token = "0x60011AA")]
		[Address(RVA = "0xB92E10", Offset = "0xB92210", VA = "0x10B92E10", Slot = "20")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2BE0", Offset = "0x1FE0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2BE0", Offset = "0x1FE0")]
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
		///   <paramref name="bytes" /> is <see langword="null" /> (<see langword="Nothing" />).</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> or <paramref name="count" /> is less than zero.  
		/// -or-  
		/// <paramref name="index" /> and <paramref name="count" /> do not denote a valid range in <paramref name="bytes" />.  
		/// -or-  
		/// The resulting number of characters is greater than the maximum number that can be returned as an int.</exception>
		/// <exception cref="T:System.Text.DecoderFallbackException">A fallback occurred (see Character Encoding in the .NET Framework for complete explanation)  
		///  -and-  
		///  <see cref="P:System.Text.Encoding.DecoderFallback" /> is set to <see cref="T:System.Text.DecoderExceptionFallback" />.</exception>
		// Token: 0x060011AB RID: 4523 RVA: 0x0000DDA0 File Offset: 0x0000BFA0
		[Token(Token = "0x60011AB")]
		[Address(RVA = "0xB931A0", Offset = "0xB925A0", VA = "0x10B931A0", Slot = "21")]
		public override int GetCharCount(byte[] bytes, int index, int count)
		{
			return 0;
		}

		/// <summary>Calculates the number of characters produced by decoding a sequence of bytes starting at the specified byte pointer.</summary>
		/// <param name="bytes">A pointer to the first byte to decode.</param>
		/// <param name="count">The number of bytes to decode.</param>
		/// <returns>The number of characters produced by decoding the specified sequence of bytes.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="bytes" /> is <see langword="null" /> (<see langword="Nothing" />).</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="count" /> is less than zero.  
		/// -or-  
		/// The resulting number of characters is greater than the maximum number that can be returned as an int.</exception>
		/// <exception cref="T:System.Text.DecoderFallbackException">A fallback occurred (see Character Encoding in the .NET Framework for fuller explanation)  
		///  -and-  
		///  <see cref="P:System.Text.Encoding.DecoderFallback" /> is set to <see cref="T:System.Text.DecoderExceptionFallback" />.</exception>
		// Token: 0x060011AC RID: 4524 RVA: 0x0000DDB8 File Offset: 0x0000BFB8
		[Token(Token = "0x60011AC")]
		[Address(RVA = "0xB930D0", Offset = "0xB924D0", VA = "0x10B930D0", Slot = "22")]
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
		///   <paramref name="bytes" /> is <see langword="null" /> (<see langword="Nothing" />).  
		/// -or-  
		/// <paramref name="chars" /> is <see langword="null" /> (<see langword="Nothing" />).</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="byteIndex" /> or <paramref name="byteCount" /> or <paramref name="charIndex" /> is less than zero.  
		/// -or-  
		/// <paramref name="byteindex" /> and <paramref name="byteCount" /> do not denote a valid range in <paramref name="bytes" />.  
		/// -or-  
		/// <paramref name="charIndex" /> is not a valid index in <paramref name="chars" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="chars" /> does not have enough capacity from <paramref name="charIndex" /> to the end of the array to accommodate the resulting characters.</exception>
		/// <exception cref="T:System.Text.DecoderFallbackException">A fallback occurred (see Character Encoding in the .NET Framework for complete explanation)  
		///  -and-  
		///  <see cref="P:System.Text.Encoding.DecoderFallback" /> is set to <see cref="T:System.Text.DecoderExceptionFallback" />.</exception>
		// Token: 0x060011AD RID: 4525 RVA: 0x0000DDD0 File Offset: 0x0000BFD0
		[Token(Token = "0x60011AD")]
		[Address(RVA = "0xB93640", Offset = "0xB92A40", VA = "0x10B93640", Slot = "26")]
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
		///   <paramref name="bytes" /> is <see langword="null" /> (<see langword="Nothing" />).  
		/// -or-  
		/// <paramref name="chars" /> is <see langword="null" /> (<see langword="Nothing" />).</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="byteCount" /> or <paramref name="charCount" /> is less than zero.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="charCount" /> is less than the resulting number of characters.</exception>
		/// <exception cref="T:System.Text.DecoderFallbackException">A fallback occurred (see Character Encoding in the .NET Framework for complete explanation)  
		///  -and-  
		///  <see cref="P:System.Text.Encoding.DecoderFallback" /> is set to <see cref="T:System.Text.DecoderExceptionFallback" />.</exception>
		// Token: 0x060011AE RID: 4526 RVA: 0x0000DDE8 File Offset: 0x0000BFE8
		[Token(Token = "0x60011AE")]
		[Address(RVA = "0xB93550", Offset = "0xB92950", VA = "0x10B93550", Slot = "27")]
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
		///   <paramref name="bytes" /> is <see langword="null" /> (<see langword="Nothing" />).</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> or <paramref name="count" /> is less than zero.  
		/// -or-  
		/// <paramref name="index" /> and <paramref name="count" /> do not denote a valid range in <paramref name="bytes" />.</exception>
		/// <exception cref="T:System.Text.DecoderFallbackException">A fallback occurred (see Character Encoding in the .NET Framework for fuller explanation)  
		///  -and-  
		///  <see cref="P:System.Text.Encoding.DecoderFallback" /> is set to <see cref="T:System.Text.DecoderExceptionFallback" />.</exception>
		// Token: 0x060011AF RID: 4527 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60011AF")]
		[Address(RVA = "0xB93A50", Offset = "0xB92E50", VA = "0x10B93A50", Slot = "35")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		public override string GetString(byte[] bytes, int index, int count)
		{
			return null;
		}

		// Token: 0x060011B0 RID: 4528 RVA: 0x0000DE00 File Offset: 0x0000C000
		[Token(Token = "0x60011B0")]
		[Address(RVA = "0xB92440", Offset = "0xB91840", VA = "0x10B92440", Slot = "13")]
		internal unsafe override int GetByteCount(char* chars, int count, EncoderNLS baseEncoder)
		{
			return 0;
		}

		// Token: 0x060011B1 RID: 4529 RVA: 0x0000DE18 File Offset: 0x0000C018
		[Token(Token = "0x60011B1")]
		[Address(RVA = "0xB92890", Offset = "0xB91C90", VA = "0x10B92890", Slot = "19")]
		internal unsafe override int GetBytes(char* chars, int charCount, byte* bytes, int byteCount, EncoderNLS baseEncoder)
		{
			return 0;
		}

		// Token: 0x060011B2 RID: 4530 RVA: 0x0000DE30 File Offset: 0x0000C030
		[Token(Token = "0x60011B2")]
		[Address(RVA = "0xB932B0", Offset = "0xB926B0", VA = "0x10B932B0", Slot = "23")]
		internal unsafe override int GetCharCount(byte* bytes, int count, DecoderNLS baseDecoder)
		{
			return 0;
		}

		// Token: 0x060011B3 RID: 4531 RVA: 0x0000DE48 File Offset: 0x0000C048
		[Token(Token = "0x60011B3")]
		[Address(RVA = "0xB932E0", Offset = "0xB926E0", VA = "0x10B932E0", Slot = "28")]
		internal unsafe override int GetChars(byte* bytes, int byteCount, char* chars, int charCount, DecoderNLS baseDecoder)
		{
			return 0;
		}

		/// <summary>Obtains a decoder that converts a UTF-7 encoded sequence of bytes into a sequence of Unicode characters.</summary>
		/// <returns>A <see cref="T:System.Text.Decoder" /> that converts a UTF-7 encoded sequence of bytes into a sequence of Unicode characters.</returns>
		// Token: 0x060011B4 RID: 4532 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60011B4")]
		[Address(RVA = "0xB93800", Offset = "0xB92C00", VA = "0x10B93800", Slot = "30")]
		public override System.Text.Decoder GetDecoder()
		{
			return null;
		}

		/// <summary>Obtains an encoder that converts a sequence of Unicode characters into a UTF-7 encoded sequence of bytes.</summary>
		/// <returns>A <see cref="T:System.Text.Encoder" /> that converts a sequence of Unicode characters into a UTF-7 encoded sequence of bytes.</returns>
		// Token: 0x060011B5 RID: 4533 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60011B5")]
		[Address(RVA = "0xB93850", Offset = "0xB92C50", VA = "0x10B93850", Slot = "31")]
		public override System.Text.Encoder GetEncoder()
		{
			return null;
		}

		/// <summary>Calculates the maximum number of bytes produced by encoding the specified number of characters.</summary>
		/// <param name="charCount">The number of characters to encode.</param>
		/// <returns>The maximum number of bytes produced by encoding the specified number of characters.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="charCount" /> is less than zero.  
		/// -or-  
		/// The resulting number of bytes is greater than the maximum number that can be returned as an int.</exception>
		/// <exception cref="T:System.Text.EncoderFallbackException">A fallback occurred (see Character Encoding in the .NET Framework for complete explanation)  
		///  -and-  
		///  <see cref="P:System.Text.Encoding.EncoderFallback" /> is set to <see cref="T:System.Text.EncoderExceptionFallback" />.</exception>
		// Token: 0x060011B6 RID: 4534 RVA: 0x0000DE60 File Offset: 0x0000C060
		[Token(Token = "0x60011B6")]
		[Address(RVA = "0xB93910", Offset = "0xB92D10", VA = "0x10B93910", Slot = "32")]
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
		/// The resulting number of characters is greater than the maximum number that can be returned as an int.</exception>
		/// <exception cref="T:System.Text.DecoderFallbackException">A fallback occurred (see Character Encoding in the .NET Framework for complete explanation)  
		///  -and-  
		///  <see cref="P:System.Text.Encoding.DecoderFallback" /> is set to <see cref="T:System.Text.DecoderExceptionFallback" />.</exception>
		// Token: 0x060011B7 RID: 4535 RVA: 0x0000DE78 File Offset: 0x0000C078
		[Token(Token = "0x60011B7")]
		[Address(RVA = "0xB939D0", Offset = "0xB92DD0", VA = "0x10B939D0", Slot = "33")]
		public override int GetMaxCharCount(int byteCount)
		{
			return 0;
		}

		// Token: 0x0400095C RID: 2396
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400095C")]
		private byte[] base64Bytes;

		// Token: 0x0400095D RID: 2397
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400095D")]
		private sbyte[] base64Values;

		// Token: 0x0400095E RID: 2398
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400095E")]
		private bool[] directEncode;

		// Token: 0x0400095F RID: 2399
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400095F")]
		[OptionalField]
		private bool m_allowOptionals;

		// Token: 0x020001DA RID: 474
		[Token(Token = "0x20001DA")]
		[Serializable]
		private class Decoder : DecoderNLS, ISerializable
		{
			// Token: 0x060011B8 RID: 4536 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60011B8")]
			[Address(RVA = "0xB86FB0", Offset = "0xB863B0", VA = "0x10B86FB0")]
			public Decoder(UTF7Encoding encoding)
			{
			}

			// Token: 0x060011B9 RID: 4537 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60011B9")]
			[Address(RVA = "0xB86DE0", Offset = "0xB861E0", VA = "0x10B86DE0")]
			internal Decoder(SerializationInfo info, StreamingContext context)
			{
			}

			// Token: 0x060011BA RID: 4538 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60011BA")]
			[Address(RVA = "0xB86D30", Offset = "0xB86130", VA = "0x10B86D30", Slot = "13")]
			void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
			{
			}

			// Token: 0x060011BB RID: 4539 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60011BB")]
			[Address(RVA = "0xB86CF0", Offset = "0xB860F0", VA = "0x10B86CF0", Slot = "4")]
			public override void Reset()
			{
			}

			// Token: 0x170001BC RID: 444
			// (get) Token: 0x060011BC RID: 4540 RVA: 0x0000DE90 File Offset: 0x0000C090
			[Token(Token = "0x170001BC")]
			internal override bool HasState
			{
				[Token(Token = "0x60011BC")]
				[Address(RVA = "0xB86FC0", Offset = "0xB863C0", VA = "0x10B86FC0", Slot = "14")]
				get
				{
					return default(bool);
				}
			}

			// Token: 0x04000960 RID: 2400
			[FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x4000960")]
			internal int bits;

			// Token: 0x04000961 RID: 2401
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x4000961")]
			internal int bitCount;

			// Token: 0x04000962 RID: 2402
			[FieldOffset(Offset = "0x24")]
			[Token(Token = "0x4000962")]
			internal bool firstByte;
		}

		// Token: 0x020001DB RID: 475
		[Token(Token = "0x20001DB")]
		[Serializable]
		private class Encoder : EncoderNLS, ISerializable
		{
			// Token: 0x060011BD RID: 4541 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60011BD")]
			[Address(RVA = "0xB87A50", Offset = "0xB86E50", VA = "0x10B87A50")]
			public Encoder(UTF7Encoding encoding)
			{
			}

			// Token: 0x060011BE RID: 4542 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60011BE")]
			[Address(RVA = "0xB878D0", Offset = "0xB86CD0", VA = "0x10B878D0")]
			internal Encoder(SerializationInfo info, StreamingContext context)
			{
			}

			// Token: 0x060011BF RID: 4543 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60011BF")]
			[Address(RVA = "0xB87830", Offset = "0xB86C30", VA = "0x10B87830", Slot = "11")]
			void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
			{
			}

			// Token: 0x060011C0 RID: 4544 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60011C0")]
			[Address(RVA = "0xB877F0", Offset = "0xB86BF0", VA = "0x10B877F0", Slot = "4")]
			public override void Reset()
			{
			}

			// Token: 0x170001BD RID: 445
			// (get) Token: 0x060011C1 RID: 4545 RVA: 0x0000DEA8 File Offset: 0x0000C0A8
			[Token(Token = "0x170001BD")]
			internal override bool HasState
			{
				[Token(Token = "0x60011C1")]
				[Address(RVA = "0xB87A60", Offset = "0xB86E60", VA = "0x10B87A60", Slot = "12")]
				get
				{
					return default(bool);
				}
			}

			// Token: 0x04000963 RID: 2403
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x4000963")]
			internal int bits;

			// Token: 0x04000964 RID: 2404
			[FieldOffset(Offset = "0x24")]
			[Token(Token = "0x4000964")]
			internal int bitCount;
		}

		// Token: 0x020001DC RID: 476
		[Token(Token = "0x20001DC")]
		[Serializable]
		internal sealed class DecoderUTF7Fallback : DecoderFallback
		{
			// Token: 0x060011C2 RID: 4546 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60011C2")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public DecoderUTF7Fallback()
			{
			}

			// Token: 0x060011C3 RID: 4547 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x60011C3")]
			[Address(RVA = "0xB86C40", Offset = "0xB86040", VA = "0x10B86C40", Slot = "4")]
			public override DecoderFallbackBuffer CreateFallbackBuffer()
			{
				return null;
			}

			// Token: 0x170001BE RID: 446
			// (get) Token: 0x060011C4 RID: 4548 RVA: 0x0000DEC0 File Offset: 0x0000C0C0
			[Token(Token = "0x170001BE")]
			public override int MaxCharCount
			{
				[Token(Token = "0x60011C4")]
				[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "5")]
				get
				{
					return 0;
				}
			}

			// Token: 0x060011C5 RID: 4549 RVA: 0x0000DED8 File Offset: 0x0000C0D8
			[Token(Token = "0x60011C5")]
			[Address(RVA = "0xB86C90", Offset = "0xB86090", VA = "0x10B86C90", Slot = "0")]
			public override bool Equals(object value)
			{
				return default(bool);
			}

			// Token: 0x060011C6 RID: 4550 RVA: 0x0000DEF0 File Offset: 0x0000C0F0
			[Token(Token = "0x60011C6")]
			[Address(RVA = "0xB86CE0", Offset = "0xB860E0", VA = "0x10B86CE0", Slot = "2")]
			public override int GetHashCode()
			{
				return 0;
			}
		}

		// Token: 0x020001DD RID: 477
		[Token(Token = "0x20001DD")]
		internal sealed class DecoderUTF7FallbackBuffer : DecoderFallbackBuffer
		{
			// Token: 0x060011C7 RID: 4551 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60011C7")]
			[Address(RVA = "0xB86C00", Offset = "0xB86000", VA = "0x10B86C00")]
			public DecoderUTF7FallbackBuffer(UTF7Encoding.DecoderUTF7Fallback fallback)
			{
			}

			// Token: 0x060011C8 RID: 4552 RVA: 0x0000DF08 File Offset: 0x0000C108
			[Token(Token = "0x60011C8")]
			[Address(RVA = "0xB86AF0", Offset = "0xB85EF0", VA = "0x10B86AF0", Slot = "4")]
			public override bool Fallback(byte[] bytesUnknown, int index)
			{
				return default(bool);
			}

			// Token: 0x060011C9 RID: 4553 RVA: 0x0000DF20 File Offset: 0x0000C120
			[Token(Token = "0x60011C9")]
			[Address(RVA = "0xB86B40", Offset = "0xB85F40", VA = "0x10B86B40", Slot = "5")]
			public override char GetNextChar()
			{
				return '\0';
			}

			// Token: 0x170001BF RID: 447
			// (get) Token: 0x060011CA RID: 4554 RVA: 0x0000DF38 File Offset: 0x0000C138
			[Token(Token = "0x170001BF")]
			public override int Remaining
			{
				[Token(Token = "0x60011CA")]
				[Address(RVA = "0xB86C20", Offset = "0xB86020", VA = "0x10B86C20", Slot = "6")]
				get
				{
					return 0;
				}
			}

			// Token: 0x060011CB RID: 4555 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60011CB")]
			[Address(RVA = "0xB86BE0", Offset = "0xB85FE0", VA = "0x10B86BE0", Slot = "7")]
			public override void Reset()
			{
			}

			// Token: 0x060011CC RID: 4556 RVA: 0x0000DF50 File Offset: 0x0000C150
			[Token(Token = "0x60011CC")]
			[Address(RVA = "0xB86B60", Offset = "0xB85F60", VA = "0x10B86B60", Slot = "9")]
			internal unsafe override int InternalFallback(byte[] bytes, byte* pBytes)
			{
				return 0;
			}

			// Token: 0x04000965 RID: 2405
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000965")]
			private char cFallback;

			// Token: 0x04000966 RID: 2406
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4000966")]
			private int iCount;

			// Token: 0x04000967 RID: 2407
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000967")]
			private int iSize;
		}
	}
}
