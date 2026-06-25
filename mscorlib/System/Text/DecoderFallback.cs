using System;
using Cpp2IlInjected;

namespace System.Text
{
	/// <summary>Provides a failure-handling mechanism, called a fallback, for an encoded input byte sequence that cannot be converted to an output character.</summary>
	// Token: 0x020001BB RID: 443
	[Token(Token = "0x20001BB")]
	[Serializable]
	public abstract class DecoderFallback
	{
		// Token: 0x17000184 RID: 388
		// (get) Token: 0x06001013 RID: 4115 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000184")]
		private static object InternalSyncObject
		{
			[Token(Token = "0x6001013")]
			[Address(RVA = "0xA34DE0", Offset = "0xA341E0", VA = "0x10A34DE0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets an object that outputs a substitute string in place of an input byte sequence that cannot be decoded.</summary>
		/// <returns>A type derived from the <see cref="T:System.Text.DecoderFallback" /> class. The default value is a <see cref="T:System.Text.DecoderReplacementFallback" /> object that emits the QUESTION MARK character ("?", U+003F) in place of unknown byte sequences.</returns>
		// Token: 0x17000185 RID: 389
		// (get) Token: 0x06001014 RID: 4116 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000185")]
		public static DecoderFallback ReplacementFallback
		{
			[Token(Token = "0x6001014")]
			[Address(RVA = "0xA34E50", Offset = "0xA34250", VA = "0x10A34E50")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets an object that throws an exception when an input byte sequence cannot be decoded.</summary>
		/// <returns>A type derived from the <see cref="T:System.Text.DecoderFallback" /> class. The default value is a <see cref="T:System.Text.DecoderExceptionFallback" /> object.</returns>
		// Token: 0x17000186 RID: 390
		// (get) Token: 0x06001015 RID: 4117 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000186")]
		public static DecoderFallback ExceptionFallback
		{
			[Token(Token = "0x6001015")]
			[Address(RVA = "0xA34CA0", Offset = "0xA340A0", VA = "0x10A34CA0")]
			get
			{
				return null;
			}
		}

		/// <summary>When overridden in a derived class, initializes a new instance of the <see cref="T:System.Text.DecoderFallbackBuffer" /> class.</summary>
		/// <returns>An object that provides a fallback buffer for a decoder.</returns>
		// Token: 0x06001016 RID: 4118
		[Token(Token = "0x6001016")]
		[Address(Slot = "4")]
		public abstract DecoderFallbackBuffer CreateFallbackBuffer();

		/// <summary>When overridden in a derived class, gets the maximum number of characters the current <see cref="T:System.Text.DecoderFallback" /> object can return.</summary>
		/// <returns>The maximum number of characters the current <see cref="T:System.Text.DecoderFallback" /> object can return.</returns>
		// Token: 0x17000187 RID: 391
		// (get) Token: 0x06001017 RID: 4119
		[Token(Token = "0x17000187")]
		public abstract int MaxCharCount { [Token(Token = "0x6001017")] [Address(Slot = "5")] get; }

		/// <summary>Initializes a new instance of the <see cref="T:System.Text.DecoderFallback" /> class.</summary>
		// Token: 0x06001018 RID: 4120 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001018")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		protected DecoderFallback()
		{
		}

		// Token: 0x040008BC RID: 2236
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40008BC")]
		internal bool bIsMicrosoftBestFitFallback;

		// Token: 0x040008BD RID: 2237
		[Token(Token = "0x40008BD")]
		private static DecoderFallback replacementFallback;

		// Token: 0x040008BE RID: 2238
		[Token(Token = "0x40008BE")]
		private static DecoderFallback exceptionFallback;

		// Token: 0x040008BF RID: 2239
		[Token(Token = "0x40008BF")]
		private static object s_InternalSyncObject;
	}
}
