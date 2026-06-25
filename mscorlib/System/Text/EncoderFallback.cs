using System;
using Cpp2IlInjected;

namespace System.Text
{
	/// <summary>Provides a failure-handling mechanism, called a fallback, for an input character that cannot be converted to an encoded output byte sequence.</summary>
	// Token: 0x020001C6 RID: 454
	[Token(Token = "0x20001C6")]
	[Serializable]
	public abstract class EncoderFallback
	{
		// Token: 0x17000196 RID: 406
		// (get) Token: 0x06001069 RID: 4201 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000196")]
		private static object InternalSyncObject
		{
			[Token(Token = "0x6001069")]
			[Address(RVA = "0xA37140", Offset = "0xA36540", VA = "0x10A37140")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets an object that outputs a substitute string in place of an input character that cannot be encoded.</summary>
		/// <returns>A type derived from the <see cref="T:System.Text.EncoderFallback" /> class. The default value is a <see cref="T:System.Text.EncoderReplacementFallback" /> object that replaces unknown input characters with the QUESTION MARK character ("?", U+003F).</returns>
		// Token: 0x17000197 RID: 407
		// (get) Token: 0x0600106A RID: 4202 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000197")]
		public static EncoderFallback ReplacementFallback
		{
			[Token(Token = "0x600106A")]
			[Address(RVA = "0xA371B0", Offset = "0xA365B0", VA = "0x10A371B0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets an object that throws an exception when an input character cannot be encoded.</summary>
		/// <returns>A type derived from the <see cref="T:System.Text.EncoderFallback" /> class. The default value is a <see cref="T:System.Text.EncoderExceptionFallback" /> object.</returns>
		// Token: 0x17000198 RID: 408
		// (get) Token: 0x0600106B RID: 4203 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000198")]
		public static EncoderFallback ExceptionFallback
		{
			[Token(Token = "0x600106B")]
			[Address(RVA = "0xA37000", Offset = "0xA36400", VA = "0x10A37000")]
			get
			{
				return null;
			}
		}

		/// <summary>When overridden in a derived class, initializes a new instance of the <see cref="T:System.Text.EncoderFallbackBuffer" /> class.</summary>
		/// <returns>An object that provides a fallback buffer for an encoder.</returns>
		// Token: 0x0600106C RID: 4204
		[Token(Token = "0x600106C")]
		[Address(Slot = "4")]
		public abstract EncoderFallbackBuffer CreateFallbackBuffer();

		/// <summary>When overridden in a derived class, gets the maximum number of characters the current <see cref="T:System.Text.EncoderFallback" /> object can return.</summary>
		/// <returns>The maximum number of characters the current <see cref="T:System.Text.EncoderFallback" /> object can return.</returns>
		// Token: 0x17000199 RID: 409
		// (get) Token: 0x0600106D RID: 4205
		[Token(Token = "0x17000199")]
		public abstract int MaxCharCount { [Token(Token = "0x600106D")] [Address(Slot = "5")] get; }

		/// <summary>Initializes a new instance of the <see cref="T:System.Text.EncoderFallback" /> class.</summary>
		// Token: 0x0600106E RID: 4206 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600106E")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		protected EncoderFallback()
		{
		}

		// Token: 0x040008D7 RID: 2263
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40008D7")]
		internal bool bIsMicrosoftBestFitFallback;

		// Token: 0x040008D8 RID: 2264
		[Token(Token = "0x40008D8")]
		private static EncoderFallback replacementFallback;

		// Token: 0x040008D9 RID: 2265
		[Token(Token = "0x40008D9")]
		private static EncoderFallback exceptionFallback;

		// Token: 0x040008DA RID: 2266
		[Token(Token = "0x40008DA")]
		private static object s_InternalSyncObject;
	}
}
