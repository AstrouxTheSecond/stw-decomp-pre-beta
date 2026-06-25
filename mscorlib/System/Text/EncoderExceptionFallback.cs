using System;
using Cpp2IlInjected;

namespace System.Text
{
	/// <summary>Provides a failure-handling mechanism, called a fallback, for an input character that cannot be converted to an output byte sequence. The fallback throws an exception if an input character cannot be converted to an output byte sequence. This class cannot be inherited.</summary>
	// Token: 0x020001C3 RID: 451
	[Token(Token = "0x20001C3")]
	[Serializable]
	public sealed class EncoderExceptionFallback : EncoderFallback
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Text.EncoderExceptionFallback" /> class.</summary>
		// Token: 0x0600105A RID: 4186 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600105A")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public EncoderExceptionFallback()
		{
		}

		/// <summary>Returns an encoder fallback buffer that throws an exception if it cannot convert a character sequence to a byte sequence.</summary>
		/// <returns>An encoder fallback buffer that throws an exception when it cannot encode a character sequence.</returns>
		// Token: 0x0600105B RID: 4187 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600105B")]
		[Address(RVA = "0xA369E0", Offset = "0xA35DE0", VA = "0x10A369E0", Slot = "4")]
		public override EncoderFallbackBuffer CreateFallbackBuffer()
		{
			return null;
		}

		/// <summary>Gets the maximum number of characters this instance can return.</summary>
		/// <returns>The return value is always zero.</returns>
		// Token: 0x17000194 RID: 404
		// (get) Token: 0x0600105C RID: 4188 RVA: 0x0000D110 File Offset: 0x0000B310
		[Token(Token = "0x17000194")]
		public override int MaxCharCount
		{
			[Token(Token = "0x600105C")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "5")]
			get
			{
				return 0;
			}
		}

		/// <summary>Indicates whether the current <see cref="T:System.Text.EncoderExceptionFallback" /> object and a specified object are equal.</summary>
		/// <param name="value">An object that derives from the <see cref="T:System.Text.EncoderExceptionFallback" /> class.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="value" /> is not <see langword="null" /> (<see langword="Nothing" /> in Visual Basic .NET) and is a <see cref="T:System.Text.EncoderExceptionFallback" /> object; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600105D RID: 4189 RVA: 0x0000D128 File Offset: 0x0000B328
		[Token(Token = "0x600105D")]
		[Address(RVA = "0xA36A20", Offset = "0xA35E20", VA = "0x10A36A20", Slot = "0")]
		public override bool Equals(object value)
		{
			return default(bool);
		}

		/// <summary>Retrieves the hash code for this instance.</summary>
		/// <returns>The return value is always the same arbitrary value, and has no special significance.</returns>
		// Token: 0x0600105E RID: 4190 RVA: 0x0000D140 File Offset: 0x0000B340
		[Token(Token = "0x600105E")]
		[Address(RVA = "0xA36A70", Offset = "0xA35E70", VA = "0x10A36A70", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}
	}
}
