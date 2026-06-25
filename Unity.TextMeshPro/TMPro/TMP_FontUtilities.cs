using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace TMPro
{
	// Token: 0x02000034 RID: 52
	[Token(Token = "0x2000023")]
	public static class TMP_FontUtilities
	{
		// Token: 0x06000169 RID: 361 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000134")]
		[Address(RVA = "0x3353A0", Offset = "0x3347A0", VA = "0x103353A0")]
		public static TMP_FontAsset SearchForCharacter(TMP_FontAsset font, uint unicode, out TMP_Character character)
		{
			return null;
		}

		// Token: 0x0600016A RID: 362 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000135")]
		[Address(RVA = "0x3352E0", Offset = "0x3346E0", VA = "0x103352E0")]
		public static TMP_FontAsset SearchForCharacter(List<TMP_FontAsset> fonts, uint unicode, out TMP_Character character)
		{
			return null;
		}

		// Token: 0x0600016B RID: 363 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000136")]
		[Address(RVA = "0x3350F0", Offset = "0x3344F0", VA = "0x103350F0")]
		private static TMP_FontAsset SearchForCharacterInternal(TMP_FontAsset font, uint unicode, out TMP_Character character)
		{
			return null;
		}

		// Token: 0x0600016C RID: 364 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000137")]
		[Address(RVA = "0x335030", Offset = "0x334430", VA = "0x10335030")]
		private static TMP_FontAsset SearchForCharacterInternal(List<TMP_FontAsset> fonts, uint unicode, out TMP_Character character)
		{
			return null;
		}

		// Token: 0x04000130 RID: 304
		[Token(Token = "0x40000FC")]
		private static List<int> k_searchedFontAssets;
	}
}
