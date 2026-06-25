using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine;

namespace TMPro
{
	// Token: 0x02000007 RID: 7
	[Token(Token = "0x2000007")]
	public class MaterialReferenceManager
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000012 RID: 18 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000001")]
		public static MaterialReferenceManager instance
		{
			[Token(Token = "0x6000012")]
			[Address(RVA = "0x2B1DB0", Offset = "0x2B11B0", VA = "0x102B1DB0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000013")]
		[Address(RVA = "0x2B15D0", Offset = "0x2B09D0", VA = "0x102B15D0")]
		public static void AddFontAsset(TMP_FontAsset fontAsset)
		{
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000014")]
		[Address(RVA = "0x2B1540", Offset = "0x2B0940", VA = "0x102B1540")]
		private void AddFontAssetInternal(TMP_FontAsset fontAsset)
		{
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000015")]
		[Address(RVA = "0x2B1850", Offset = "0x2B0C50", VA = "0x102B1850")]
		public static void AddSpriteAsset(TMP_SpriteAsset spriteAsset)
		{
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000016")]
		[Address(RVA = "0x2B17C0", Offset = "0x2B0BC0", VA = "0x102B17C0")]
		private void AddSpriteAssetInternal(TMP_SpriteAsset spriteAsset)
		{
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000017")]
		[Address(RVA = "0x2B18F0", Offset = "0x2B0CF0", VA = "0x102B18F0")]
		public static void AddSpriteAsset(int hashCode, TMP_SpriteAsset spriteAsset)
		{
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000018")]
		[Address(RVA = "0x2B1720", Offset = "0x2B0B20", VA = "0x102B1720")]
		private void AddSpriteAssetInternal(int hashCode, TMP_SpriteAsset spriteAsset)
		{
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000019")]
		[Address(RVA = "0x2B16C0", Offset = "0x2B0AC0", VA = "0x102B16C0")]
		public static void AddFontMaterial(int hashCode, Material material)
		{
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600001A")]
		[Address(RVA = "0x2B1670", Offset = "0x2B0A70", VA = "0x102B1670")]
		private void AddFontMaterialInternal(int hashCode, Material material)
		{
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600001B")]
		[Address(RVA = "0x2B14C0", Offset = "0x2B08C0", VA = "0x102B14C0")]
		public static void AddColorGradientPreset(int hashCode, TMP_ColorGradient spriteAsset)
		{
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600001C")]
		[Address(RVA = "0x2B1450", Offset = "0x2B0850", VA = "0x102B1450")]
		private void AddColorGradientPreset_Internal(int hashCode, TMP_ColorGradient spriteAsset)
		{
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002058 File Offset: 0x00000258
		[Token(Token = "0x600001D")]
		[Address(RVA = "0x2B19A0", Offset = "0x2B0DA0", VA = "0x102B19A0")]
		public bool Contains(TMP_FontAsset font)
		{
			return default(bool);
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002070 File Offset: 0x00000270
		[Token(Token = "0x600001E")]
		[Address(RVA = "0x2B19F0", Offset = "0x2B0DF0", VA = "0x102B19F0")]
		public bool Contains(TMP_SpriteAsset sprite)
		{
			return default(bool);
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002088 File Offset: 0x00000288
		[Token(Token = "0x600001F")]
		[Address(RVA = "0x2B1B40", Offset = "0x2B0F40", VA = "0x102B1B40")]
		public static bool TryGetFontAsset(int hashCode, out TMP_FontAsset fontAsset)
		{
			return default(bool);
		}

		// Token: 0x06000020 RID: 32 RVA: 0x000020A0 File Offset: 0x000002A0
		[Token(Token = "0x6000020")]
		[Address(RVA = "0x2B1AF0", Offset = "0x2B0EF0", VA = "0x102B1AF0")]
		private bool TryGetFontAssetInternal(int hashCode, out TMP_FontAsset fontAsset)
		{
			return default(bool);
		}

		// Token: 0x06000021 RID: 33 RVA: 0x000020B8 File Offset: 0x000002B8
		[Token(Token = "0x6000021")]
		[Address(RVA = "0x2B1CA0", Offset = "0x2B10A0", VA = "0x102B1CA0")]
		public static bool TryGetSpriteAsset(int hashCode, out TMP_SpriteAsset spriteAsset)
		{
			return default(bool);
		}

		// Token: 0x06000022 RID: 34 RVA: 0x000020D0 File Offset: 0x000002D0
		[Token(Token = "0x6000022")]
		[Address(RVA = "0x2B1C50", Offset = "0x2B1050", VA = "0x102B1C50")]
		private bool TryGetSpriteAssetInternal(int hashCode, out TMP_SpriteAsset spriteAsset)
		{
			return default(bool);
		}

		// Token: 0x06000023 RID: 35 RVA: 0x000020E8 File Offset: 0x000002E8
		[Token(Token = "0x6000023")]
		[Address(RVA = "0x2B1A90", Offset = "0x2B0E90", VA = "0x102B1A90")]
		public static bool TryGetColorGradientPreset(int hashCode, out TMP_ColorGradient gradientPreset)
		{
			return default(bool);
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00002100 File Offset: 0x00000300
		[Token(Token = "0x6000024")]
		[Address(RVA = "0x2B1A40", Offset = "0x2B0E40", VA = "0x102B1A40")]
		private bool TryGetColorGradientPresetInternal(int hashCode, out TMP_ColorGradient gradientPreset)
		{
			return default(bool);
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00002118 File Offset: 0x00000318
		[Token(Token = "0x6000025")]
		[Address(RVA = "0x2B1BF0", Offset = "0x2B0FF0", VA = "0x102B1BF0")]
		public static bool TryGetMaterial(int hashCode, out Material material)
		{
			return default(bool);
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00002130 File Offset: 0x00000330
		[Token(Token = "0x6000026")]
		[Address(RVA = "0x2B1BA0", Offset = "0x2B0FA0", VA = "0x102B1BA0")]
		private bool TryGetMaterialInternal(int hashCode, out Material material)
		{
			return default(bool);
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000027")]
		[Address(RVA = "0x2B1D00", Offset = "0x2B1100", VA = "0x102B1D00")]
		public MaterialReferenceManager()
		{
		}

		// Token: 0x04000009 RID: 9
		[Token(Token = "0x4000009")]
		private static MaterialReferenceManager s_Instance;

		// Token: 0x0400000A RID: 10
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400000A")]
		private Dictionary<int, Material> m_FontMaterialReferenceLookup;

		// Token: 0x0400000B RID: 11
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400000B")]
		private Dictionary<int, TMP_FontAsset> m_FontAssetReferenceLookup;

		// Token: 0x0400000C RID: 12
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400000C")]
		private Dictionary<int, TMP_SpriteAsset> m_SpriteAssetReferenceLookup;

		// Token: 0x0400000D RID: 13
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400000D")]
		private Dictionary<int, TMP_ColorGradient> m_ColorGradientReferenceLookup;
	}
}
