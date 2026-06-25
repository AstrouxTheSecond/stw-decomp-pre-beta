using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace TMPro
{
	// Token: 0x0200005A RID: 90
	[Token(Token = "0x2000034")]
	public class TMP_ResourceManager
	{
		// Token: 0x060002CD RID: 717 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000272")]
		[Address(RVA = "0x1A69A0", Offset = "0x1A5DA0", VA = "0x101A69A0")]
		static TMP_ResourceManager()
		{
		}

		// Token: 0x060002CE RID: 718 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000273")]
		[Address(RVA = "0x1A6760", Offset = "0x1A5B60", VA = "0x101A6760")]
		internal static TMP_Settings GetTextSettings()
		{
			return null;
		}

		// Token: 0x060002CF RID: 719 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000274")]
		[Address(RVA = "0x1A6680", Offset = "0x1A5A80", VA = "0x101A6680")]
		public static void AddFontAsset(TMP_FontAsset fontAsset)
		{
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x00003150 File Offset: 0x00001350
		[Token(Token = "0x6000275")]
		[Address(RVA = "0x1A6920", Offset = "0x1A5D20", VA = "0x101A6920")]
		public static bool TryGetFontAsset(int hashcode, out TMP_FontAsset fontAsset)
		{
			return default(bool);
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000276")]
		[Address(RVA = "0x1A6840", Offset = "0x1A5C40", VA = "0x101A6840")]
		internal static void RebuildFontAssetCache(int instanceID)
		{
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000277")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public TMP_ResourceManager()
		{
		}

		// Token: 0x0400020C RID: 524
		[Token(Token = "0x40001A0")]
		private static readonly TMP_ResourceManager s_instance;

		// Token: 0x0400020D RID: 525
		[Token(Token = "0x40001A1")]
		private static TMP_Settings s_TextSettings;

		// Token: 0x0400020E RID: 526
		[Token(Token = "0x40001A2")]
		private static readonly List<TMP_FontAsset> s_FontAssetReferences;

		// Token: 0x0400020F RID: 527
		[Token(Token = "0x40001A3")]
		private static readonly Dictionary<int, TMP_FontAsset> s_FontAssetReferenceLookup;
	}
}
