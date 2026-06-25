using System;
using Cpp2IlInjected;

namespace System.Text
{
	/// <summary>Provides a failure-handling mechanism, called a fallback, for an encoded input byte sequence that cannot be converted to an input character. The fallback throws an exception instead of decoding the input byte sequence. This class cannot be inherited.</summary>
	// Token: 0x020001B8 RID: 440
	[Token(Token = "0x20001B8")]
	[Serializable]
	public sealed class DecoderExceptionFallback : DecoderFallback
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Text.DecoderExceptionFallback" /> class.</summary>
		// Token: 0x06001006 RID: 4102 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001006")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public DecoderExceptionFallback()
		{
		}

		/// <summary>Returns a decoder fallback buffer that throws an exception if it cannot convert a sequence of bytes to a character.</summary>
		/// <returns>A decoder fallback buffer that throws an exception when it cannot decode a byte sequence.</returns>
		// Token: 0x06001007 RID: 4103 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001007")]
		[Address(RVA = "0xA34670", Offset = "0xA33A70", VA = "0x10A34670", Slot = "4")]
		public override DecoderFallbackBuffer CreateFallbackBuffer()
		{
			return null;
		}

		/// <summary>Gets the maximum number of characters this instance can return.</summary>
		/// <returns>The return value is always zero.</returns>
		// Token: 0x17000182 RID: 386
		// (get) Token: 0x06001008 RID: 4104 RVA: 0x0000CDC8 File Offset: 0x0000AFC8
		[Token(Token = "0x17000182")]
		public override int MaxCharCount
		{
			[Token(Token = "0x6001008")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "5")]
			get
			{
				return 0;
			}
		}

		/// <summary>Indicates whether the current <see cref="T:System.Text.DecoderExceptionFallback" /> object and a specified object are equal.</summary>
		/// <param name="value">An object that derives from the <see cref="T:System.Text.DecoderExceptionFallback" /> class.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="value" /> is not <see langword="null" /> and is a <see cref="T:System.Text.DecoderExceptionFallback" /> object; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001009 RID: 4105 RVA: 0x0000CDE0 File Offset: 0x0000AFE0
		[Token(Token = "0x6001009")]
		[Address(RVA = "0xA346B0", Offset = "0xA33AB0", VA = "0x10A346B0", Slot = "0")]
		public override bool Equals(object value)
		{
			return default(bool);
		}

		/// <summary>Retrieves the hash code for this instance.</summary>
		/// <returns>The return value is always the same arbitrary value, and has no special significance.</returns>
		// Token: 0x0600100A RID: 4106 RVA: 0x0000CDF8 File Offset: 0x0000AFF8
		[Token(Token = "0x600100A")]
		[Address(RVA = "0xA34700", Offset = "0xA33B00", VA = "0x10A34700", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}
	}
}
