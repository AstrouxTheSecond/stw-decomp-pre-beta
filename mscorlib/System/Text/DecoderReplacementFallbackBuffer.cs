using System;
using Cpp2IlInjected;

namespace System.Text
{
	/// <summary>Represents a substitute output string that is emitted when the original input byte sequence cannot be decoded. This class cannot be inherited.</summary>
	// Token: 0x020001BF RID: 447
	[Token(Token = "0x20001BF")]
	public sealed class DecoderReplacementFallbackBuffer : DecoderFallbackBuffer
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Text.DecoderReplacementFallbackBuffer" /> class using the value of a <see cref="T:System.Text.DecoderReplacementFallback" /> object.</summary>
		/// <param name="fallback">A <see cref="T:System.Text.DecoderReplacementFallback" /> object that contains a replacement string.</param>
		// Token: 0x0600103A RID: 4154 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600103A")]
		[Address(RVA = "0xA35B10", Offset = "0xA34F10", VA = "0x10A35B10")]
		public DecoderReplacementFallbackBuffer(DecoderReplacementFallback fallback)
		{
		}

		/// <summary>Prepares the replacement fallback buffer to use the current replacement string.</summary>
		/// <param name="bytesUnknown">An input byte sequence. This parameter is ignored unless an exception is thrown.</param>
		/// <param name="index">The index position of the byte in <paramref name="bytesUnknown" />. This parameter is ignored in this operation.</param>
		/// <returns>
		///   <see langword="true" /> if the replacement string is not empty; <see langword="false" /> if the replacement string is empty.</returns>
		/// <exception cref="T:System.ArgumentException">This method is called again before the <see cref="M:System.Text.DecoderReplacementFallbackBuffer.GetNextChar" /> method has read all the characters in the replacement fallback buffer.</exception>
		// Token: 0x0600103B RID: 4155 RVA: 0x0000CF90 File Offset: 0x0000B190
		[Token(Token = "0x600103B")]
		[Address(RVA = "0xA35A60", Offset = "0xA34E60", VA = "0x10A35A60", Slot = "4")]
		public override bool Fallback(byte[] bytesUnknown, int index)
		{
			return default(bool);
		}

		/// <summary>Retrieves the next character in the replacement fallback buffer.</summary>
		/// <returns>The next character in the replacement fallback buffer.</returns>
		// Token: 0x0600103C RID: 4156 RVA: 0x0000CFA8 File Offset: 0x0000B1A8
		[Token(Token = "0x600103C")]
		[Address(RVA = "0xA35AA0", Offset = "0xA34EA0", VA = "0x10A35AA0", Slot = "5")]
		public override char GetNextChar()
		{
			return '\0';
		}

		/// <summary>Gets the number of characters in the replacement fallback buffer that remain to be processed.</summary>
		/// <returns>The number of characters in the replacement fallback buffer that have not yet been processed.</returns>
		// Token: 0x1700018D RID: 397
		// (get) Token: 0x0600103D RID: 4157 RVA: 0x0000CFC0 File Offset: 0x0000B1C0
		[Token(Token = "0x1700018D")]
		public override int Remaining
		{
			[Token(Token = "0x600103D")]
			[Address(RVA = "0xA35B50", Offset = "0xA34F50", VA = "0x10A35B50", Slot = "6")]
			get
			{
				return 0;
			}
		}

		/// <summary>Initializes all internal state information and data in the <see cref="T:System.Text.DecoderReplacementFallbackBuffer" /> object.</summary>
		// Token: 0x0600103E RID: 4158 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600103E")]
		[Address(RVA = "0xA35AF0", Offset = "0xA34EF0", VA = "0x10A35AF0", Slot = "7")]
		public override void Reset()
		{
		}

		// Token: 0x0600103F RID: 4159 RVA: 0x0000CFD8 File Offset: 0x0000B1D8
		[Token(Token = "0x600103F")]
		[Address(RVA = "0x297C20", Offset = "0x297020", VA = "0x10297C20", Slot = "9")]
		internal unsafe override int InternalFallback(byte[] bytes, byte* pBytes)
		{
			return 0;
		}

		// Token: 0x040008C7 RID: 2247
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40008C7")]
		private string strDefault;

		// Token: 0x040008C8 RID: 2248
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40008C8")]
		private int fallbackCount;

		// Token: 0x040008C9 RID: 2249
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40008C9")]
		private int fallbackIndex;
	}
}
