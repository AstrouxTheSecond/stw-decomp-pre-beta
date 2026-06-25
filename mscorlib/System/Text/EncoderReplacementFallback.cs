using System;
using Cpp2IlInjected;

namespace System.Text
{
	/// <summary>Provides a failure handling mechanism, called a fallback, for an input character that cannot be converted to an output byte sequence. The fallback uses a user-specified replacement string instead of the original input character. This class cannot be inherited.</summary>
	// Token: 0x020001C9 RID: 457
	[Token(Token = "0x20001C9")]
	[Serializable]
	public sealed class EncoderReplacementFallback : EncoderFallback
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Text.EncoderReplacementFallback" /> class.</summary>
		// Token: 0x0600108A RID: 4234 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600108A")]
		[Address(RVA = "0xA38350", Offset = "0xA37750", VA = "0x10A38350")]
		public EncoderReplacementFallback()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Text.EncoderReplacementFallback" /> class using a specified replacement string.</summary>
		/// <param name="replacement">A string that is converted in an encoding operation in place of an input character that cannot be encoded.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="replacement" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="replacement" /> contains an invalid surrogate pair. In other words, the surrogate does not consist of one high surrogate component followed by one low surrogate component.</exception>
		// Token: 0x0600108B RID: 4235 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600108B")]
		[Address(RVA = "0xA38390", Offset = "0xA37790", VA = "0x10A38390")]
		public EncoderReplacementFallback(string replacement)
		{
		}

		/// <summary>Gets the replacement string that is the value of the <see cref="T:System.Text.EncoderReplacementFallback" /> object.</summary>
		/// <returns>A substitute string that is used in place of an input character that cannot be encoded.</returns>
		// Token: 0x1700019E RID: 414
		// (get) Token: 0x0600108C RID: 4236 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700019E")]
		public string DefaultString
		{
			[Token(Token = "0x600108C")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
		}

		/// <summary>Creates a <see cref="T:System.Text.EncoderFallbackBuffer" /> object that is initialized with the replacement string of this <see cref="T:System.Text.EncoderReplacementFallback" /> object.</summary>
		/// <returns>A <see cref="T:System.Text.EncoderFallbackBuffer" /> object equal to this <see cref="T:System.Text.EncoderReplacementFallback" /> object.</returns>
		// Token: 0x0600108D RID: 4237 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600108D")]
		[Address(RVA = "0xA38260", Offset = "0xA37660", VA = "0x10A38260", Slot = "4")]
		public override EncoderFallbackBuffer CreateFallbackBuffer()
		{
			return null;
		}

		/// <summary>Gets the number of characters in the replacement string for the <see cref="T:System.Text.EncoderReplacementFallback" /> object.</summary>
		/// <returns>The number of characters in the string used in place of an input character that cannot be encoded.</returns>
		// Token: 0x1700019F RID: 415
		// (get) Token: 0x0600108E RID: 4238 RVA: 0x0000D290 File Offset: 0x0000B490
		[Token(Token = "0x1700019F")]
		public override int MaxCharCount
		{
			[Token(Token = "0x600108E")]
			[Address(RVA = "0x2AC150", Offset = "0x2AB550", VA = "0x102AC150", Slot = "5")]
			get
			{
				return 0;
			}
		}

		/// <summary>Indicates whether the value of a specified object is equal to the <see cref="T:System.Text.EncoderReplacementFallback" /> object.</summary>
		/// <param name="value">A <see cref="T:System.Text.EncoderReplacementFallback" /> object.</param>
		/// <returns>
		///   <see langword="true" /> if the <paramref name="value" /> parameter specifies an <see cref="T:System.Text.EncoderReplacementFallback" /> object and the replacement string of that object is equal to the replacement string of this <see cref="T:System.Text.EncoderReplacementFallback" /> object; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600108F RID: 4239 RVA: 0x0000D2A8 File Offset: 0x0000B4A8
		[Token(Token = "0x600108F")]
		[Address(RVA = "0xA382D0", Offset = "0xA376D0", VA = "0x10A382D0", Slot = "0")]
		public override bool Equals(object value)
		{
			return default(bool);
		}

		/// <summary>Retrieves the hash code for the value of the <see cref="T:System.Text.EncoderReplacementFallback" /> object.</summary>
		/// <returns>The hash code of the value of the object.</returns>
		// Token: 0x06001090 RID: 4240 RVA: 0x0000D2C0 File Offset: 0x0000B4C0
		[Token(Token = "0x6001090")]
		[Address(RVA = "0x2C30E0", Offset = "0x2C24E0", VA = "0x102C30E0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x040008E7 RID: 2279
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40008E7")]
		private string strDefault;
	}
}
