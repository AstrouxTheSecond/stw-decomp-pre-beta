using System;
using Cpp2IlInjected;

namespace System.Text
{
	/// <summary>Throws <see cref="T:System.Text.DecoderFallbackException" /> when an encoded input byte sequence cannot be converted to a decoded output character. This class cannot be inherited.</summary>
	// Token: 0x020001B9 RID: 441
	[Token(Token = "0x20001B9")]
	public sealed class DecoderExceptionFallbackBuffer : DecoderFallbackBuffer
	{
		/// <summary>Throws <see cref="T:System.Text.DecoderFallbackException" /> when the input byte sequence cannot be decoded. The nominal return value is not used.</summary>
		/// <param name="bytesUnknown">An input array of bytes.</param>
		/// <param name="index">The index position of a byte in the input.</param>
		/// <returns>None. No value is returned because the <see cref="M:System.Text.DecoderExceptionFallbackBuffer.Fallback(System.Byte[],System.Int32)" /> method always throws an exception.  
		///  The nominal return value is <see langword="true" />. A return value is defined, although it is unchanging, because this method implements an abstract method.</returns>
		/// <exception cref="T:System.Text.DecoderFallbackException">This method always throws an exception that reports the value and index position of the input byte that cannot be decoded.</exception>
		// Token: 0x0600100B RID: 4107 RVA: 0x0000CE10 File Offset: 0x0000B010
		[Token(Token = "0x600100B")]
		[Address(RVA = "0xA34480", Offset = "0xA33880", VA = "0x10A34480", Slot = "4")]
		public override bool Fallback(byte[] bytesUnknown, int index)
		{
			return default(bool);
		}

		/// <summary>Retrieves the next character in the exception data buffer.</summary>
		/// <returns>The return value is always the Unicode character NULL (U+0000).  
		///  A return value is defined, although it is unchanging, because this method implements an abstract method.</returns>
		// Token: 0x0600100C RID: 4108 RVA: 0x0000CE28 File Offset: 0x0000B028
		[Token(Token = "0x600100C")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "5")]
		public override char GetNextChar()
		{
			return '\0';
		}

		/// <summary>Gets the number of characters in the current <see cref="T:System.Text.DecoderExceptionFallbackBuffer" /> object that remain to be processed.</summary>
		/// <returns>The return value is always zero.  
		///  A return value is defined, although it is unchanging, because this method implements an abstract method.</returns>
		// Token: 0x17000183 RID: 387
		// (get) Token: 0x0600100D RID: 4109 RVA: 0x0000CE40 File Offset: 0x0000B040
		[Token(Token = "0x17000183")]
		public override int Remaining
		{
			[Token(Token = "0x600100D")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "6")]
			get
			{
				return 0;
			}
		}

		// Token: 0x0600100E RID: 4110 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600100E")]
		[Address(RVA = "0xA344A0", Offset = "0xA338A0", VA = "0x10A344A0")]
		private void Throw(byte[] bytesUnknown, int index)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Text.DecoderExceptionFallbackBuffer" /> class.</summary>
		// Token: 0x0600100F RID: 4111 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600100F")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public DecoderExceptionFallbackBuffer()
		{
		}
	}
}
