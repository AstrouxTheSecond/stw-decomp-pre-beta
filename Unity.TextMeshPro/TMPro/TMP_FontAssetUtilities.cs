using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace TMPro
{
	// Token: 0x02000035 RID: 53
	[Token(Token = "0x2000024")]
	public class TMP_FontAssetUtilities
	{
		// Token: 0x0600016D RID: 365 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000138")]
		[Address(RVA = "0x334B90", Offset = "0x333F90", VA = "0x10334B90")]
		static TMP_FontAssetUtilities()
		{
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x0600016E RID: 366 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700003E")]
		public static TMP_FontAssetUtilities instance
		{
			[Token(Token = "0x6000139")]
			[Address(RVA = "0x334BE0", Offset = "0x333FE0", VA = "0x10334BE0")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600016F RID: 367 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600013A")]
		[Address(RVA = "0x334420", Offset = "0x333820", VA = "0x10334420")]
		public static TMP_Character GetCharacterFromFontAsset(uint unicode, TMP_FontAsset sourceFontAsset, bool includeFallbacks, FontStyles fontStyle, FontWeight fontWeight, out bool isAlternativeTypeface)
		{
			return null;
		}

		// Token: 0x06000170 RID: 368 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600013B")]
		[Address(RVA = "0x334090", Offset = "0x333490", VA = "0x10334090")]
		private static TMP_Character GetCharacterFromFontAsset_Internal(uint unicode, TMP_FontAsset sourceFontAsset, bool includeFallbacks, FontStyles fontStyle, FontWeight fontWeight, out bool isAlternativeTypeface)
		{
			return null;
		}

		// Token: 0x06000171 RID: 369 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600013C")]
		[Address(RVA = "0x334530", Offset = "0x333930", VA = "0x10334530")]
		public static TMP_Character GetCharacterFromFontAssets(uint unicode, TMP_FontAsset sourceFontAsset, List<TMP_FontAsset> fontAssets, bool includeFallbacks, FontStyles fontStyle, FontWeight fontWeight, out bool isAlternativeTypeface)
		{
			return null;
		}

		// Token: 0x06000172 RID: 370 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600013D")]
		[Address(RVA = "0x3348C0", Offset = "0x333CC0", VA = "0x103348C0")]
		public static TMP_SpriteCharacter GetSpriteCharacterFromSpriteAsset(uint unicode, TMP_SpriteAsset spriteAsset, bool includeFallbacks)
		{
			return null;
		}

		// Token: 0x06000173 RID: 371 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600013E")]
		[Address(RVA = "0x334720", Offset = "0x333B20", VA = "0x10334720")]
		private static TMP_SpriteCharacter GetSpriteCharacterFromSpriteAsset_Internal(uint unicode, TMP_SpriteAsset spriteAsset, bool includeFallbacks)
		{
			return null;
		}

		// Token: 0x06000174 RID: 372 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600013F")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public TMP_FontAssetUtilities()
		{
		}

		// Token: 0x04000131 RID: 305
		[Token(Token = "0x40000FD")]
		private static readonly TMP_FontAssetUtilities s_Instance;

		// Token: 0x04000132 RID: 306
		[Token(Token = "0x40000FE")]
		private static HashSet<int> k_SearchedAssets;

		// Token: 0x04000133 RID: 307
		[Token(Token = "0x40000FF")]
		private static bool k_IsFontEngineInitialized;
	}
}
