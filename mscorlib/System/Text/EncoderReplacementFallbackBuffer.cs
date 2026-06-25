using System;
using Cpp2IlInjected;

namespace System.Text
{
	/// <summary>Represents a substitute input string that is used when the original input character cannot be encoded. This class cannot be inherited.</summary>
	// Token: 0x020001CA RID: 458
	[Token(Token = "0x20001CA")]
	public sealed class EncoderReplacementFallbackBuffer : EncoderFallbackBuffer
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Text.EncoderReplacementFallbackBuffer" /> class using the value of a <see cref="T:System.Text.EncoderReplacementFallback" /> object.</summary>
		/// <param name="fallback">A <see cref="T:System.Text.EncoderReplacementFallback" /> object.</param>
		// Token: 0x06001091 RID: 4241 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001091")]
		[Address(RVA = "0xA381F0", Offset = "0xA375F0", VA = "0x10A381F0")]
		public EncoderReplacementFallbackBuffer(EncoderReplacementFallback fallback)
		{
		}

		/// <summary>Prepares the replacement fallback buffer to use the current replacement string.</summary>
		/// <param name="charUnknown">An input character. This parameter is ignored in this operation unless an exception is thrown.</param>
		/// <param name="index">The index position of the character in the input buffer. This parameter is ignored in this operation.</param>
		/// <returns>
		///   <see langword="true" /> if the replacement string is not empty; <see langword="false" /> if the replacement string is empty.</returns>
		/// <exception cref="T:System.ArgumentException">This method is called again before the <see cref="M:System.Text.EncoderReplacementFallbackBuffer.GetNextChar" /> method has read all the characters in the replacement fallback buffer.</exception>
		// Token: 0x06001092 RID: 4242 RVA: 0x0000D2D8 File Offset: 0x0000B4D8
		[Token(Token = "0x6001092")]
		[Address(RVA = "0xA37FF0", Offset = "0xA373F0", VA = "0x10A37FF0", Slot = "4")]
		public override bool Fallback(char charUnknown, int index)
		{
			return default(bool);
		}

		/// <summary>Indicates whether a replacement string can be used when an input surrogate pair cannot be encoded, or whether the surrogate pair can be ignored. Parameters specify the surrogate pair and the index position of the pair in the input.</summary>
		/// <param name="charUnknownHigh">The high surrogate of the input pair.</param>
		/// <param name="charUnknownLow">The low surrogate of the input pair.</param>
		/// <param name="index">The index position of the surrogate pair in the input buffer.</param>
		/// <returns>
		///   <see langword="true" /> if the replacement string is not empty; <see langword="false" /> if the replacement string is empty.</returns>
		/// <exception cref="T:System.ArgumentException">This method is called again before the <see cref="M:System.Text.EncoderReplacementFallbackBuffer.GetNextChar" /> method has read all the replacement string characters.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The value of <paramref name="charUnknownHigh" /> is less than U+D800 or greater than U+D8FF.  
		///  -or-  
		///  The value of <paramref name="charUnknownLow" /> is less than U+DC00 or greater than U+DFFF.</exception>
		// Token: 0x06001093 RID: 4243 RVA: 0x0000D2F0 File Offset: 0x0000B4F0
		[Token(Token = "0x6001093")]
		[Address(RVA = "0xA37DA0", Offset = "0xA371A0", VA = "0x10A37DA0", Slot = "5")]
		public override bool Fallback(char charUnknownHigh, char charUnknownLow, int index)
		{
			return default(bool);
		}

		/// <summary>Retrieves the next character in the replacement fallback buffer.</summary>
		/// <returns>The next Unicode character in the replacement fallback buffer that the application can encode.</returns>
		// Token: 0x06001094 RID: 4244 RVA: 0x0000D308 File Offset: 0x0000B508
		[Token(Token = "0x6001094")]
		[Address(RVA = "0xA38140", Offset = "0xA37540", VA = "0x10A38140", Slot = "6")]
		public override char GetNextChar()
		{
			return '\0';
		}

		/// <summary>Causes the next call to the <see cref="M:System.Text.EncoderReplacementFallbackBuffer.GetNextChar" /> method to access the character position in the replacement fallback buffer prior to the current character position.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="M:System.Text.EncoderReplacementFallbackBuffer.MovePrevious" /> operation was successful; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001095 RID: 4245 RVA: 0x0000D320 File Offset: 0x0000B520
		[Token(Token = "0x6001095")]
		[Address(RVA = "0xA38190", Offset = "0xA37590", VA = "0x10A38190", Slot = "7")]
		public override bool MovePrevious()
		{
			return default(bool);
		}

		/// <summary>Gets the number of characters in the replacement fallback buffer that remain to be processed.</summary>
		/// <returns>The number of characters in the replacement fallback buffer that have not yet been processed.</returns>
		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x06001096 RID: 4246 RVA: 0x0000D338 File Offset: 0x0000B538
		[Token(Token = "0x170001A0")]
		public override int Remaining
		{
			[Token(Token = "0x6001096")]
			[Address(RVA = "0xA38240", Offset = "0xA37640", VA = "0x10A38240", Slot = "8")]
			get
			{
				return 0;
			}
		}

		/// <summary>Initializes all internal state information and data in this instance of <see cref="T:System.Text.EncoderReplacementFallbackBuffer" />.</summary>
		// Token: 0x06001097 RID: 4247 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001097")]
		[Address(RVA = "0xA381C0", Offset = "0xA375C0", VA = "0x10A381C0", Slot = "9")]
		public override void Reset()
		{
		}

		// Token: 0x040008E8 RID: 2280
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40008E8")]
		private string strDefault;

		// Token: 0x040008E9 RID: 2281
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40008E9")]
		private int fallbackCount;

		// Token: 0x040008EA RID: 2282
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40008EA")]
		private int fallbackIndex;
	}
}
