using System;
using Cpp2IlInjected;

namespace System.Text
{
	/// <summary>Provides a failure-handling mechanism, called a fallback, for an encoded input byte sequence that cannot be converted to an output character. The fallback emits a user-specified replacement string instead of a decoded input byte sequence. This class cannot be inherited.</summary>
	// Token: 0x020001BE RID: 446
	[Token(Token = "0x20001BE")]
	[Serializable]
	public sealed class DecoderReplacementFallback : DecoderFallback
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Text.DecoderReplacementFallback" /> class.</summary>
		// Token: 0x06001033 RID: 4147 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001033")]
		[Address(RVA = "0xA35C50", Offset = "0xA35050", VA = "0x10A35C50")]
		public DecoderReplacementFallback()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Text.DecoderReplacementFallback" /> class using a specified replacement string.</summary>
		/// <param name="replacement">A string that is emitted in a decoding operation in place of an input byte sequence that cannot be decoded.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="replacement" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="replacement" /> contains an invalid surrogate pair. In other words, the surrogate pair does not consist of one high surrogate component followed by one low surrogate component.</exception>
		// Token: 0x06001034 RID: 4148 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001034")]
		[Address(RVA = "0xA35C90", Offset = "0xA35090", VA = "0x10A35C90")]
		public DecoderReplacementFallback(string replacement)
		{
		}

		/// <summary>Gets the replacement string that is the value of the <see cref="T:System.Text.DecoderReplacementFallback" /> object.</summary>
		/// <returns>A substitute string that is emitted in place of an input byte sequence that cannot be decoded.</returns>
		// Token: 0x1700018B RID: 395
		// (get) Token: 0x06001035 RID: 4149 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700018B")]
		public string DefaultString
		{
			[Token(Token = "0x6001035")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
		}

		/// <summary>Creates a <see cref="T:System.Text.DecoderFallbackBuffer" /> object that is initialized with the replacement string of this <see cref="T:System.Text.DecoderReplacementFallback" /> object.</summary>
		/// <returns>A <see cref="T:System.Text.DecoderFallbackBuffer" /> object that specifies a string to use instead of the original decoding operation input.</returns>
		// Token: 0x06001036 RID: 4150 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001036")]
		[Address(RVA = "0xA35B70", Offset = "0xA34F70", VA = "0x10A35B70", Slot = "4")]
		public override DecoderFallbackBuffer CreateFallbackBuffer()
		{
			return null;
		}

		/// <summary>Gets the number of characters in the replacement string for the <see cref="T:System.Text.DecoderReplacementFallback" /> object.</summary>
		/// <returns>The number of characters in the string that is emitted in place of a byte sequence that cannot be decoded, that is, the length of the string returned by the <see cref="P:System.Text.DecoderReplacementFallback.DefaultString" /> property.</returns>
		// Token: 0x1700018C RID: 396
		// (get) Token: 0x06001037 RID: 4151 RVA: 0x0000CF48 File Offset: 0x0000B148
		[Token(Token = "0x1700018C")]
		public override int MaxCharCount
		{
			[Token(Token = "0x6001037")]
			[Address(RVA = "0x2AC150", Offset = "0x2AB550", VA = "0x102AC150", Slot = "5")]
			get
			{
				return 0;
			}
		}

		/// <summary>Indicates whether the value of a specified object is equal to the <see cref="T:System.Text.DecoderReplacementFallback" /> object.</summary>
		/// <param name="value">A <see cref="T:System.Text.DecoderReplacementFallback" /> object.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="value" /> is a <see cref="T:System.Text.DecoderReplacementFallback" /> object having a <see cref="P:System.Text.DecoderReplacementFallback.DefaultString" /> property that is equal to the <see cref="P:System.Text.DecoderReplacementFallback.DefaultString" /> property of the current <see cref="T:System.Text.DecoderReplacementFallback" /> object; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001038 RID: 4152 RVA: 0x0000CF60 File Offset: 0x0000B160
		[Token(Token = "0x6001038")]
		[Address(RVA = "0xA35BD0", Offset = "0xA34FD0", VA = "0x10A35BD0", Slot = "0")]
		public override bool Equals(object value)
		{
			return default(bool);
		}

		/// <summary>Retrieves the hash code for the value of the <see cref="T:System.Text.DecoderReplacementFallback" /> object.</summary>
		/// <returns>The hash code of the value of the object.</returns>
		// Token: 0x06001039 RID: 4153 RVA: 0x0000CF78 File Offset: 0x0000B178
		[Token(Token = "0x6001039")]
		[Address(RVA = "0x2C30E0", Offset = "0x2C24E0", VA = "0x102C30E0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x040008C6 RID: 2246
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40008C6")]
		private string strDefault;
	}
}
