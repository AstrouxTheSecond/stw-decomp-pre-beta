using System;
using Cpp2IlInjected;

namespace System.Text
{
	/// <summary>Throws <see cref="T:System.Text.EncoderFallbackException" /> when an input character cannot be converted to an encoded output byte sequence. This class cannot be inherited.</summary>
	// Token: 0x020001C4 RID: 452
	[Token(Token = "0x20001C4")]
	public sealed class EncoderExceptionFallbackBuffer : EncoderFallbackBuffer
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Text.EncoderExceptionFallbackBuffer" /> class.</summary>
		// Token: 0x0600105F RID: 4191 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600105F")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public EncoderExceptionFallbackBuffer()
		{
		}

		/// <summary>Throws an exception because the input character cannot be encoded. Parameters specify the value and index position of the character that cannot be converted.</summary>
		/// <param name="charUnknown">An input character.</param>
		/// <param name="index">The index position of the character in the input buffer.</param>
		/// <returns>None. No value is returned because the <see cref="M:System.Text.EncoderExceptionFallbackBuffer.Fallback(System.Char,System.Int32)" /> method always throws an exception.</returns>
		/// <exception cref="T:System.Text.EncoderFallbackException">
		///   <paramref name="charUnknown" /> cannot be encoded. This method always throws an exception that reports the value of the <paramref name="charUnknown" /> and <paramref name="index" /> parameters.</exception>
		// Token: 0x06001060 RID: 4192 RVA: 0x0000D158 File Offset: 0x0000B358
		[Token(Token = "0x6001060")]
		[Address(RVA = "0xA36650", Offset = "0xA35A50", VA = "0x10A36650", Slot = "4")]
		public override bool Fallback(char charUnknown, int index)
		{
			return default(bool);
		}

		/// <summary>Throws an exception because the input character cannot be encoded. Parameters specify the value and index position of the surrogate pair in the input, and the nominal return value is not used.</summary>
		/// <param name="charUnknownHigh">The high surrogate of the input pair.</param>
		/// <param name="charUnknownLow">The low surrogate of the input pair.</param>
		/// <param name="index">The index position of the surrogate pair in the input buffer.</param>
		/// <returns>None. No value is returned because the <see cref="M:System.Text.EncoderExceptionFallbackBuffer.Fallback(System.Char,System.Char,System.Int32)" /> method always throws an exception.</returns>
		/// <exception cref="T:System.Text.EncoderFallbackException">The character represented by <paramref name="charUnknownHigh" /> and <paramref name="charUnknownLow" /> cannot be encoded.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">Either <paramref name="charUnknownHigh" /> or <paramref name="charUnknownLow" /> is invalid. <paramref name="charUnknownHigh" /> is not between U+D800 and U+DBFF, inclusive, or <paramref name="charUnknownLow" /> is not between U+DC00 and U+DFFF, inclusive.</exception>
		// Token: 0x06001061 RID: 4193 RVA: 0x0000D170 File Offset: 0x0000B370
		[Token(Token = "0x6001061")]
		[Address(RVA = "0xA36730", Offset = "0xA35B30", VA = "0x10A36730", Slot = "5")]
		public override bool Fallback(char charUnknownHigh, char charUnknownLow, int index)
		{
			return default(bool);
		}

		/// <summary>Retrieves the next character in the exception fallback buffer.</summary>
		/// <returns>The return value is always the Unicode character, NULL (U+0000).  
		///  A return value is defined, although it is unchanging, because this method implements an abstract method.</returns>
		// Token: 0x06001062 RID: 4194 RVA: 0x0000D188 File Offset: 0x0000B388
		[Token(Token = "0x6001062")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "6")]
		public override char GetNextChar()
		{
			return '\0';
		}

		/// <summary>Causes the next call to the <see cref="M:System.Text.EncoderExceptionFallbackBuffer.GetNextChar" /> method to access the exception data buffer character position that is prior to the current position.</summary>
		/// <returns>The return value is always <see langword="false" />.  
		///  A return value is defined, although it is unchanging, because this method implements an abstract method.</returns>
		// Token: 0x06001063 RID: 4195 RVA: 0x0000D1A0 File Offset: 0x0000B3A0
		[Token(Token = "0x6001063")]
		[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "7")]
		public override bool MovePrevious()
		{
			return default(bool);
		}

		/// <summary>Gets the number of characters in the current <see cref="T:System.Text.EncoderExceptionFallbackBuffer" /> object that remain to be processed.</summary>
		/// <returns>The return value is always zero.  
		///  A return value is defined, although it is unchanging, because this method implements an abstract method.</returns>
		// Token: 0x17000195 RID: 405
		// (get) Token: 0x06001064 RID: 4196 RVA: 0x0000D1B8 File Offset: 0x0000B3B8
		[Token(Token = "0x17000195")]
		public override int Remaining
		{
			[Token(Token = "0x6001064")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "8")]
			get
			{
				return 0;
			}
		}
	}
}
