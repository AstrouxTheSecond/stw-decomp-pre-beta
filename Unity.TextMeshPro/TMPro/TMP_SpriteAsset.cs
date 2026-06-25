using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.TextCore;

namespace TMPro
{
	// Token: 0x02000067 RID: 103
	[Token(Token = "0x200003F")]
	[ExcludeFromPreset]
	public class TMP_SpriteAsset : TMP_Asset
	{
		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000320 RID: 800 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000321 RID: 801 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000B0")]
		public string version
		{
			[Token(Token = "0x60002BE")]
			[Address(RVA = "0x1A90D0", Offset = "0x1A84D0", VA = "0x101A90D0")]
			get
			{
				return null;
			}
			[Token(Token = "0x60002BF")]
			[Address(RVA = "0x1A9160", Offset = "0x1A8560", VA = "0x101A9160")]
			internal set
			{
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x06000322 RID: 802 RVA: 0x000033C0 File Offset: 0x000015C0
		// (set) Token: 0x06000323 RID: 803 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000B1")]
		public FaceInfo faceInfo
		{
			[Token(Token = "0x60002C0")]
			[Address(RVA = "0x1A9030", Offset = "0x1A8430", VA = "0x101A9030")]
			get
			{
				return default(FaceInfo);
			}
			[Token(Token = "0x60002C1")]
			[Address(RVA = "0x1A90E0", Offset = "0x1A84E0", VA = "0x101A90E0")]
			internal set
			{
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x06000324 RID: 804 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000325 RID: 805 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000B2")]
		public List<TMP_SpriteCharacter> spriteCharacterTable
		{
			[Token(Token = "0x60002C2")]
			[Address(RVA = "0x1A90A0", Offset = "0x1A84A0", VA = "0x101A90A0")]
			get
			{
				return null;
			}
			[Token(Token = "0x60002C3")]
			[Address(RVA = "0x1A9130", Offset = "0x1A8530", VA = "0x101A9130")]
			internal set
			{
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06000326 RID: 806 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000327 RID: 807 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000B3")]
		public Dictionary<uint, TMP_SpriteCharacter> spriteCharacterLookupTable
		{
			[Token(Token = "0x60002C4")]
			[Address(RVA = "0x1A9070", Offset = "0x1A8470", VA = "0x101A9070")]
			get
			{
				return null;
			}
			[Token(Token = "0x60002C5")]
			[Address(RVA = "0x1A9110", Offset = "0x1A8510", VA = "0x101A9110")]
			internal set
			{
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x06000328 RID: 808 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000329 RID: 809 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000B4")]
		public List<TMP_SpriteGlyph> spriteGlyphTable
		{
			[Token(Token = "0x60002C6")]
			[Address(RVA = "0x1A90C0", Offset = "0x1A84C0", VA = "0x101A90C0")]
			get
			{
				return null;
			}
			[Token(Token = "0x60002C7")]
			[Address(RVA = "0x1A9140", Offset = "0x1A8540", VA = "0x101A9140")]
			internal set
			{
			}
		}

		// Token: 0x0600032A RID: 810 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002C8")]
		[Address(RVA = "0x1A7940", Offset = "0x1A6D40", VA = "0x101A7940")]
		private void Awake()
		{
		}

		// Token: 0x0600032B RID: 811 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60002C9")]
		[Address(RVA = "0x1A79C0", Offset = "0x1A6DC0", VA = "0x101A79C0")]
		private Material GetDefaultSpriteMaterial()
		{
			return null;
		}

		// Token: 0x0600032C RID: 812 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002CA")]
		[Address(RVA = "0x1A8780", Offset = "0x1A7B80", VA = "0x101A8780")]
		public void UpdateLookupTables()
		{
		}

		// Token: 0x0600032D RID: 813 RVA: 0x000033D8 File Offset: 0x000015D8
		[Token(Token = "0x60002CB")]
		[Address(RVA = "0x1A7A70", Offset = "0x1A6E70", VA = "0x101A7A70")]
		public int GetSpriteIndexFromHashcode(int hashCode)
		{
			return 0;
		}

		// Token: 0x0600032E RID: 814 RVA: 0x000033F0 File Offset: 0x000015F0
		[Token(Token = "0x60002CC")]
		[Address(RVA = "0x1A7B60", Offset = "0x1A6F60", VA = "0x101A7B60")]
		public int GetSpriteIndexFromUnicode(uint unicode)
		{
			return 0;
		}

		// Token: 0x0600032F RID: 815 RVA: 0x00003408 File Offset: 0x00001608
		[Token(Token = "0x60002CD")]
		[Address(RVA = "0x1A7AF0", Offset = "0x1A6EF0", VA = "0x101A7AF0")]
		public int GetSpriteIndexFromName(string name)
		{
			return 0;
		}

		// Token: 0x06000330 RID: 816 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60002CE")]
		[Address(RVA = "0x1A8240", Offset = "0x1A7640", VA = "0x101A8240")]
		public static TMP_SpriteAsset SearchForSpriteByUnicode(TMP_SpriteAsset spriteAsset, uint unicode, bool includeFallbacks, out int spriteIndex)
		{
			return null;
		}

		// Token: 0x06000331 RID: 817 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60002CF")]
		[Address(RVA = "0x1A8070", Offset = "0x1A7470", VA = "0x101A8070")]
		private static TMP_SpriteAsset SearchForSpriteByUnicodeInternal(List<TMP_SpriteAsset> spriteAssets, uint unicode, bool includeFallbacks, out int spriteIndex)
		{
			return null;
		}

		// Token: 0x06000332 RID: 818 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60002D0")]
		[Address(RVA = "0x1A81B0", Offset = "0x1A75B0", VA = "0x101A81B0")]
		private static TMP_SpriteAsset SearchForSpriteByUnicodeInternal(TMP_SpriteAsset spriteAsset, uint unicode, bool includeFallbacks, out int spriteIndex)
		{
			return null;
		}

		// Token: 0x06000333 RID: 819 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60002D1")]
		[Address(RVA = "0x1A7DC0", Offset = "0x1A71C0", VA = "0x101A7DC0")]
		public static TMP_SpriteAsset SearchForSpriteByHashCode(TMP_SpriteAsset spriteAsset, int hashCode, bool includeFallbacks, out int spriteIndex)
		{
			return null;
		}

		// Token: 0x06000334 RID: 820 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60002D2")]
		[Address(RVA = "0x1A7C80", Offset = "0x1A7080", VA = "0x101A7C80")]
		private static TMP_SpriteAsset SearchForSpriteByHashCodeInternal(List<TMP_SpriteAsset> spriteAssets, int hashCode, bool searchFallbacks, out int spriteIndex)
		{
			return null;
		}

		// Token: 0x06000335 RID: 821 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60002D3")]
		[Address(RVA = "0x1A7BF0", Offset = "0x1A6FF0", VA = "0x101A7BF0")]
		private static TMP_SpriteAsset SearchForSpriteByHashCodeInternal(TMP_SpriteAsset spriteAsset, int hashCode, bool searchFallbacks, out int spriteIndex)
		{
			return null;
		}

		// Token: 0x06000336 RID: 822 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002D4")]
		[Address(RVA = "0x1A8690", Offset = "0x1A7A90", VA = "0x101A8690")]
		public void SortGlyphTable()
		{
		}

		// Token: 0x06000337 RID: 823 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002D5")]
		[Address(RVA = "0x1A83E0", Offset = "0x1A77E0", VA = "0x101A83E0")]
		internal void SortCharacterTable()
		{
		}

		// Token: 0x06000338 RID: 824 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002D6")]
		[Address(RVA = "0x1A84D0", Offset = "0x1A78D0", VA = "0x101A84D0")]
		internal void SortGlyphAndCharacterTables()
		{
		}

		// Token: 0x06000339 RID: 825 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002D7")]
		[Address(RVA = "0x1A8B70", Offset = "0x1A7F70", VA = "0x101A8B70")]
		private void UpgradeSpriteAsset()
		{
		}

		// Token: 0x0600033A RID: 826 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002D8")]
		[Address(RVA = "0x1A8FC0", Offset = "0x1A83C0", VA = "0x101A8FC0")]
		public TMP_SpriteAsset()
		{
		}

		// Token: 0x04000328 RID: 808
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40002AA")]
		internal Dictionary<int, int> m_NameLookup;

		// Token: 0x04000329 RID: 809
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40002AB")]
		internal Dictionary<uint, int> m_GlyphIndexLookup;

		// Token: 0x0400032A RID: 810
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40002AC")]
		[SerializeField]
		private string m_Version;

		// Token: 0x0400032B RID: 811
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40002AD")]
		[SerializeField]
		internal FaceInfo m_FaceInfo;

		// Token: 0x0400032C RID: 812
		[FieldOffset(Offset = "0x78")]
		[Token(Token = "0x40002AE")]
		public Texture spriteSheet;

		// Token: 0x0400032D RID: 813
		[FieldOffset(Offset = "0x7C")]
		[Token(Token = "0x40002AF")]
		[SerializeField]
		private List<TMP_SpriteCharacter> m_SpriteCharacterTable;

		// Token: 0x0400032E RID: 814
		[FieldOffset(Offset = "0x80")]
		[Token(Token = "0x40002B0")]
		internal Dictionary<uint, TMP_SpriteCharacter> m_SpriteCharacterLookup;

		// Token: 0x0400032F RID: 815
		[FieldOffset(Offset = "0x84")]
		[Token(Token = "0x40002B1")]
		[SerializeField]
		private List<TMP_SpriteGlyph> m_SpriteGlyphTable;

		// Token: 0x04000330 RID: 816
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x40002B2")]
		internal Dictionary<uint, TMP_SpriteGlyph> m_SpriteGlyphLookup;

		// Token: 0x04000331 RID: 817
		[FieldOffset(Offset = "0x8C")]
		[Token(Token = "0x40002B3")]
		public List<TMP_Sprite> spriteInfoList;

		// Token: 0x04000332 RID: 818
		[FieldOffset(Offset = "0x90")]
		[Token(Token = "0x40002B4")]
		[SerializeField]
		public List<TMP_SpriteAsset> fallbackSpriteAssets;

		// Token: 0x04000333 RID: 819
		[FieldOffset(Offset = "0x94")]
		[Token(Token = "0x40002B5")]
		internal bool m_IsSpriteAssetLookupTablesDirty;

		// Token: 0x04000334 RID: 820
		[Token(Token = "0x40002B6")]
		private static HashSet<int> k_searchedSpriteAssets;

		// Token: 0x02000068 RID: 104
		[Token(Token = "0x200009E")]
		[CompilerGenerated]
		[Serializable]
		private sealed class <>c
		{
			// Token: 0x0600033B RID: 827 RVA: 0x00002050 File Offset: 0x00000250
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x6000634")]
			[Address(RVA = "0x1C9540", Offset = "0x1C8940", VA = "0x101C9540")]
			static <>c()
			{
			}

			// Token: 0x0600033C RID: 828 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000635")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c()
			{
			}

			// Token: 0x0600033D RID: 829 RVA: 0x00003420 File Offset: 0x00001620
			[Token(Token = "0x6000636")]
			[Address(RVA = "0x1C9520", Offset = "0x1C8920", VA = "0x101C9520")]
			internal uint <SortGlyphTable>b__40_0(TMP_SpriteGlyph item)
			{
				return 0U;
			}

			// Token: 0x0600033E RID: 830 RVA: 0x00003438 File Offset: 0x00001638
			[Token(Token = "0x6000637")]
			[Address(RVA = "0x1C9500", Offset = "0x1C8900", VA = "0x101C9500")]
			internal uint <SortCharacterTable>b__41_0(TMP_SpriteCharacter c)
			{
				return 0U;
			}

			// Token: 0x04000335 RID: 821
			[Token(Token = "0x40005ED")]
			public static readonly TMP_SpriteAsset.<>c <>9;

			// Token: 0x04000336 RID: 822
			[Token(Token = "0x40005EE")]
			public static Func<TMP_SpriteGlyph, uint> <>9__40_0;

			// Token: 0x04000337 RID: 823
			[Token(Token = "0x40005EF")]
			public static Func<TMP_SpriteCharacter, uint> <>9__41_0;
		}
	}
}
