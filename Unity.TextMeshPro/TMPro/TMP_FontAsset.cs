using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.TextCore;
using UnityEngine.TextCore.LowLevel;

namespace TMPro
{
	// Token: 0x02000026 RID: 38
	[Token(Token = "0x200001A")]
	[ExcludeFromPreset]
	[Serializable]
	public class TMP_FontAsset : TMP_Asset
	{
		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000E2 RID: 226 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x060000E3 RID: 227 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000021")]
		public string version
		{
			[Token(Token = "0x60000BB")]
			[Address(RVA = "0x1A9B00", Offset = "0x1A8F00", VA = "0x101A9B00")]
			get
			{
				return null;
			}
			[Token(Token = "0x60000BC")]
			[Address(RVA = "0x2B0E20", Offset = "0x2B0220", VA = "0x102B0E20")]
			internal set
			{
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000E4 RID: 228 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x060000E5 RID: 229 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000022")]
		public Font sourceFontFile
		{
			[Token(Token = "0x60000BD")]
			[Address(RVA = "0x1A90D0", Offset = "0x1A84D0", VA = "0x101A90D0")]
			get
			{
				return null;
			}
			[Token(Token = "0x60000BE")]
			[Address(RVA = "0x1A9160", Offset = "0x1A8560", VA = "0x101A9160")]
			internal set
			{
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000E6 RID: 230 RVA: 0x00002568 File Offset: 0x00000768
		// (set) Token: 0x060000E7 RID: 231 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000023")]
		public AtlasPopulationMode atlasPopulationMode
		{
			[Token(Token = "0x60000BF")]
			[Address(RVA = "0x1F0220", Offset = "0x1EF620", VA = "0x101F0220")]
			get
			{
				return AtlasPopulationMode.Static;
			}
			[Token(Token = "0x60000C0")]
			[Address(RVA = "0x2C1E10", Offset = "0x2C1210", VA = "0x102C1E10")]
			set
			{
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000E8 RID: 232 RVA: 0x00002580 File Offset: 0x00000780
		// (set) Token: 0x060000E9 RID: 233 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000024")]
		public FaceInfo faceInfo
		{
			[Token(Token = "0x60000C1")]
			[Address(RVA = "0x2C1D40", Offset = "0x2C1140", VA = "0x102C1D40")]
			get
			{
				return default(FaceInfo);
			}
			[Token(Token = "0x60000C2")]
			[Address(RVA = "0x2C1EC0", Offset = "0x2C12C0", VA = "0x102C1EC0")]
			set
			{
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000EA RID: 234 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x060000EB RID: 235 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000025")]
		public List<Glyph> glyphTable
		{
			[Token(Token = "0x60000C3")]
			[Address(RVA = "0x1AA070", Offset = "0x1A9470", VA = "0x101AA070")]
			get
			{
				return null;
			}
			[Token(Token = "0x60000C4")]
			[Address(RVA = "0x1A9130", Offset = "0x1A8530", VA = "0x101A9130")]
			internal set
			{
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000EC RID: 236 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000026")]
		public Dictionary<uint, Glyph> glyphLookupTable
		{
			[Token(Token = "0x60000C5")]
			[Address(RVA = "0x2C1D80", Offset = "0x2C1180", VA = "0x102C1D80")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000ED RID: 237 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x060000EE RID: 238 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000027")]
		public List<TMP_Character> characterTable
		{
			[Token(Token = "0x60000C6")]
			[Address(RVA = "0x1A90C0", Offset = "0x1A84C0", VA = "0x101A90C0")]
			get
			{
				return null;
			}
			[Token(Token = "0x60000C7")]
			[Address(RVA = "0x1A9140", Offset = "0x1A8540", VA = "0x101A9140")]
			internal set
			{
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000EF RID: 239 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000028")]
		public Dictionary<uint, TMP_Character> characterLookupTable
		{
			[Token(Token = "0x60000C8")]
			[Address(RVA = "0x2C1CC0", Offset = "0x2C10C0", VA = "0x102C1CC0")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000F0 RID: 240 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000029")]
		public Texture2D atlasTexture
		{
			[Token(Token = "0x60000C9")]
			[Address(RVA = "0x2C1C30", Offset = "0x2C1030", VA = "0x102C1C30")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000F1 RID: 241 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x060000F2 RID: 242 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700002A")]
		public Texture2D[] atlasTextures
		{
			[Token(Token = "0x60000CA")]
			[Address(RVA = "0x210A80", Offset = "0x20FE80", VA = "0x10210A80")]
			get
			{
				return null;
			}
			[Token(Token = "0x60000CB")]
			[Address(RVA = "0x1AB150", Offset = "0x1AA550", VA = "0x101AB150")]
			set
			{
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000F3 RID: 243 RVA: 0x00002598 File Offset: 0x00000798
		[Token(Token = "0x1700002B")]
		public int atlasTextureCount
		{
			[Token(Token = "0x60000CC")]
			[Address(RVA = "0x2C1C20", Offset = "0x2C1020", VA = "0x102C1C20")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000F4 RID: 244 RVA: 0x000025B0 File Offset: 0x000007B0
		// (set) Token: 0x060000F5 RID: 245 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700002C")]
		public bool isMultiAtlasTexturesEnabled
		{
			[Token(Token = "0x60000CD")]
			[Address(RVA = "0x2C1DB0", Offset = "0x2C11B0", VA = "0x102C1DB0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60000CE")]
			[Address(RVA = "0x2C1F50", Offset = "0x2C1350", VA = "0x102C1F50")]
			set
			{
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000F6 RID: 246 RVA: 0x000025C8 File Offset: 0x000007C8
		// (set) Token: 0x060000F7 RID: 247 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700002D")]
		internal bool clearDynamicDataOnBuild
		{
			[Token(Token = "0x60000CF")]
			[Address(RVA = "0x2C1CF0", Offset = "0x2C10F0", VA = "0x102C1CF0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60000D0")]
			[Address(RVA = "0x2C1E60", Offset = "0x2C1260", VA = "0x102C1E60")]
			set
			{
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000F8 RID: 248 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x060000F9 RID: 249 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700002E")]
		internal List<GlyphRect> usedGlyphRects
		{
			[Token(Token = "0x60000D1")]
			[Address(RVA = "0x2C1DC0", Offset = "0x2C11C0", VA = "0x102C1DC0")]
			get
			{
				return null;
			}
			[Token(Token = "0x60000D2")]
			[Address(RVA = "0x2C1F70", Offset = "0x2C1370", VA = "0x102C1F70")]
			set
			{
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000FA RID: 250 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x060000FB RID: 251 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700002F")]
		internal List<GlyphRect> freeGlyphRects
		{
			[Token(Token = "0x60000D3")]
			[Address(RVA = "0x2232E0", Offset = "0x2226E0", VA = "0x102232E0")]
			get
			{
				return null;
			}
			[Token(Token = "0x60000D4")]
			[Address(RVA = "0x2C1F30", Offset = "0x2C1330", VA = "0x102C1F30")]
			set
			{
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000FC RID: 252 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000030")]
		[Obsolete]
		public FaceInfo_Legacy fontInfo
		{
			[Token(Token = "0x60000D5")]
			[Address(RVA = "0x1A2330", Offset = "0x1A1730", VA = "0x101A2330")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000FD RID: 253 RVA: 0x000025E0 File Offset: 0x000007E0
		// (set) Token: 0x060000FE RID: 254 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000031")]
		public int atlasWidth
		{
			[Token(Token = "0x60000D6")]
			[Address(RVA = "0x1FE1E0", Offset = "0x1FD5E0", VA = "0x101FE1E0")]
			get
			{
				return 0;
			}
			[Token(Token = "0x60000D7")]
			[Address(RVA = "0x2C1E40", Offset = "0x2C1240", VA = "0x102C1E40")]
			internal set
			{
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000FF RID: 255 RVA: 0x000025F8 File Offset: 0x000007F8
		// (set) Token: 0x06000100 RID: 256 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000032")]
		public int atlasHeight
		{
			[Token(Token = "0x60000D8")]
			[Address(RVA = "0x1A24C0", Offset = "0x1A18C0", VA = "0x101A24C0")]
			get
			{
				return 0;
			}
			[Token(Token = "0x60000D9")]
			[Address(RVA = "0x2C1DD0", Offset = "0x2C11D0", VA = "0x102C1DD0")]
			internal set
			{
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000101 RID: 257 RVA: 0x00002610 File Offset: 0x00000810
		// (set) Token: 0x06000102 RID: 258 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000033")]
		public int atlasPadding
		{
			[Token(Token = "0x60000DA")]
			[Address(RVA = "0x2BA7E0", Offset = "0x2B9BE0", VA = "0x102BA7E0")]
			get
			{
				return 0;
			}
			[Token(Token = "0x60000DB")]
			[Address(RVA = "0x2C1DF0", Offset = "0x2C11F0", VA = "0x102C1DF0")]
			internal set
			{
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000103 RID: 259 RVA: 0x00002628 File Offset: 0x00000828
		// (set) Token: 0x06000104 RID: 260 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000034")]
		public GlyphRenderMode atlasRenderMode
		{
			[Token(Token = "0x60000DC")]
			[Address(RVA = "0x2A3120", Offset = "0x2A2520", VA = "0x102A3120")]
			get
			{
				return (GlyphRenderMode)0;
			}
			[Token(Token = "0x60000DD")]
			[Address(RVA = "0x2C1E20", Offset = "0x2C1220", VA = "0x102C1E20")]
			internal set
			{
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000105 RID: 261 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000106 RID: 262 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000035")]
		public TMP_FontFeatureTable fontFeatureTable
		{
			[Token(Token = "0x60000DE")]
			[Address(RVA = "0x2A32A0", Offset = "0x2A26A0", VA = "0x102A32A0")]
			get
			{
				return null;
			}
			[Token(Token = "0x60000DF")]
			[Address(RVA = "0x2C1EF0", Offset = "0x2C12F0", VA = "0x102C1EF0")]
			internal set
			{
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000107 RID: 263 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000108 RID: 264 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000036")]
		public List<TMP_FontAsset> fallbackFontAssetTable
		{
			[Token(Token = "0x60000E0")]
			[Address(RVA = "0x2A32B0", Offset = "0x2A26B0", VA = "0x102A32B0")]
			get
			{
				return null;
			}
			[Token(Token = "0x60000E1")]
			[Address(RVA = "0x2BA8B0", Offset = "0x2B9CB0", VA = "0x102BA8B0")]
			set
			{
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000109 RID: 265 RVA: 0x00002640 File Offset: 0x00000840
		// (set) Token: 0x0600010A RID: 266 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000037")]
		public FontAssetCreationSettings creationSettings
		{
			[Token(Token = "0x60000E2")]
			[Address(RVA = "0x2C1D00", Offset = "0x2C1100", VA = "0x102C1D00")]
			get
			{
				return default(FontAssetCreationSettings);
			}
			[Token(Token = "0x60000E3")]
			[Address(RVA = "0x2C1E80", Offset = "0x2C1280", VA = "0x102C1E80")]
			set
			{
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x0600010B RID: 267 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x0600010C RID: 268 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000038")]
		public TMP_FontWeightPair[] fontWeightTable
		{
			[Token(Token = "0x60000E4")]
			[Address(RVA = "0x1C6E80", Offset = "0x1C6280", VA = "0x101C6E80")]
			get
			{
				return null;
			}
			[Token(Token = "0x60000E5")]
			[Address(RVA = "0x2C1F10", Offset = "0x2C1310", VA = "0x102C1F10")]
			internal set
			{
			}
		}

		// Token: 0x0600010D RID: 269 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60000E6")]
		[Address(RVA = "0x2BB520", Offset = "0x2BA920", VA = "0x102BB520")]
		public static TMP_FontAsset CreateFontAsset(Font font)
		{
			return null;
		}

		// Token: 0x0600010E RID: 270 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60000E7")]
		[Address(RVA = "0x2BB590", Offset = "0x2BA990", VA = "0x102BB590")]
		public static TMP_FontAsset CreateFontAsset(Font font, int samplingPointSize, int atlasPadding, GlyphRenderMode renderMode, int atlasWidth, int atlasHeight, AtlasPopulationMode atlasPopulationMode = AtlasPopulationMode.Dynamic, bool enableMultiAtlasSupport = true)
		{
			return null;
		}

		// Token: 0x0600010F RID: 271 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000E8")]
		[Address(RVA = "0x2BAF40", Offset = "0x2BA340", VA = "0x102BAF40")]
		private void Awake()
		{
		}

		// Token: 0x06000110 RID: 272 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000E9")]
		[Address(RVA = "0x2BD290", Offset = "0x2BC690", VA = "0x102BD290")]
		public void ReadFontAssetDefinition()
		{
		}

		// Token: 0x06000111 RID: 273 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000EA")]
		[Address(RVA = "0x2BCE20", Offset = "0x2BC220", VA = "0x102BCE20")]
		internal void InitializeDictionaryLookupTables()
		{
		}

		// Token: 0x06000112 RID: 274 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000EB")]
		[Address(RVA = "0x2BCF90", Offset = "0x2BC390", VA = "0x102BCF90")]
		internal void InitializeGlyphLookupDictionary()
		{
		}

		// Token: 0x06000113 RID: 275 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000EC")]
		[Address(RVA = "0x2BCC80", Offset = "0x2BC080", VA = "0x102BCC80")]
		internal void InitializeCharacterLookupDictionary()
		{
		}

		// Token: 0x06000114 RID: 276 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000ED")]
		[Address(RVA = "0x2BD140", Offset = "0x2BC540", VA = "0x102BD140")]
		internal void InitializeGlyphPaidAdjustmentRecordsLookupDictionary()
		{
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000EE")]
		[Address(RVA = "0x2BAC60", Offset = "0x2BA060", VA = "0x102BAC60")]
		internal void AddSynthesizedCharactersAndFaceMetrics()
		{
		}

		// Token: 0x06000116 RID: 278 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000EF")]
		[Address(RVA = "0x2BA9F0", Offset = "0x2B9DF0", VA = "0x102BA9F0")]
		private void AddSynthesizedCharacter(uint unicode, bool addImmediately = false)
		{
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000F0")]
		[Address(RVA = "0x2BA960", Offset = "0x2B9D60", VA = "0x102BA960")]
		internal void AddCharacterToLookupCache(uint unicode, TMP_Character character)
		{
		}

		// Token: 0x06000118 RID: 280 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000F1")]
		[Address(RVA = "0x2BDA40", Offset = "0x2BCE40", VA = "0x102BDA40")]
		internal void SortCharacterTable()
		{
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000F2")]
		[Address(RVA = "0x2BDB60", Offset = "0x2BCF60", VA = "0x102BDB60")]
		internal void SortGlyphTable()
		{
		}

		// Token: 0x0600011A RID: 282 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000F3")]
		[Address(RVA = "0x2BDB30", Offset = "0x2BCF30", VA = "0x102BDB30")]
		internal void SortFontFeatureTable()
		{
		}

		// Token: 0x0600011B RID: 283 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000F4")]
		[Address(RVA = "0x2BD860", Offset = "0x2BCC60", VA = "0x102BD860")]
		internal void SortAllTables()
		{
		}

		// Token: 0x0600011C RID: 284 RVA: 0x00002658 File Offset: 0x00000858
		[Token(Token = "0x60000F5")]
		[Address(RVA = "0x2BC520", Offset = "0x2BB920", VA = "0x102BC520")]
		public bool HasCharacter(int character)
		{
			return default(bool);
		}

		// Token: 0x0600011D RID: 285 RVA: 0x00002670 File Offset: 0x00000870
		[Token(Token = "0x60000F6")]
		[Address(RVA = "0x2BC000", Offset = "0x2BB400", VA = "0x102BC000")]
		public bool HasCharacter(char character, bool searchFallbacks = false, bool tryAddCharacter = false)
		{
			return default(bool);
		}

		// Token: 0x0600011E RID: 286 RVA: 0x00002688 File Offset: 0x00000888
		[Token(Token = "0x60000F7")]
		[Address(RVA = "0x2BBE10", Offset = "0x2BB210", VA = "0x102BBE10")]
		private bool HasCharacter_Internal(uint character, bool searchFallbacks = false, bool tryAddCharacter = false)
		{
			return default(bool);
		}

		// Token: 0x0600011F RID: 287 RVA: 0x000026A0 File Offset: 0x000008A0
		[Token(Token = "0x60000F8")]
		[Address(RVA = "0x2BCB90", Offset = "0x2BBF90", VA = "0x102BCB90")]
		public bool HasCharacters(string text, out List<char> missingCharacters)
		{
			return default(bool);
		}

		// Token: 0x06000120 RID: 288 RVA: 0x000026B8 File Offset: 0x000008B8
		[Token(Token = "0x60000F9")]
		[Address(RVA = "0x2BC600", Offset = "0x2BBA00", VA = "0x102BC600")]
		public bool HasCharacters(string text, out uint[] missingCharacters, bool searchFallbacks = false, bool tryAddCharacter = false)
		{
			return default(bool);
		}

		// Token: 0x06000121 RID: 289 RVA: 0x000026D0 File Offset: 0x000008D0
		[Token(Token = "0x60000FA")]
		[Address(RVA = "0x2BC570", Offset = "0x2BB970", VA = "0x102BC570")]
		public bool HasCharacters(string text)
		{
			return default(bool);
		}

		// Token: 0x06000122 RID: 290 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60000FB")]
		[Address(RVA = "0x2BBC60", Offset = "0x2BB060", VA = "0x102BBC60")]
		public static string GetCharacters(TMP_FontAsset fontAsset)
		{
			return null;
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60000FC")]
		[Address(RVA = "0x2BBBA0", Offset = "0x2BAFA0", VA = "0x102BBBA0")]
		public static int[] GetCharactersArray(TMP_FontAsset fontAsset)
		{
			return null;
		}

		// Token: 0x06000124 RID: 292 RVA: 0x000026E8 File Offset: 0x000008E8
		[Token(Token = "0x60000FD")]
		[Address(RVA = "0x2BBD20", Offset = "0x2BB120", VA = "0x102BBD20")]
		internal uint GetGlyphIndex(uint unicode)
		{
			return 0U;
		}

		// Token: 0x06000125 RID: 293 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000FE")]
		[Address(RVA = "0x2BD5A0", Offset = "0x2BC9A0", VA = "0x102BD5A0")]
		internal static void RegisterFontAssetForFontFeatureUpdate(TMP_FontAsset fontAsset)
		{
		}

		// Token: 0x06000126 RID: 294 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000FF")]
		[Address(RVA = "0x2C0300", Offset = "0x2BF700", VA = "0x102C0300")]
		internal static void UpdateFontFeaturesForFontAssetsInQueue()
		{
		}

		// Token: 0x06000127 RID: 295 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000100")]
		[Address(RVA = "0x2BD4D0", Offset = "0x2BC8D0", VA = "0x102BD4D0")]
		internal static void RegisterFontAssetForAtlasTextureUpdate(TMP_FontAsset fontAsset)
		{
		}

		// Token: 0x06000128 RID: 296 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000101")]
		[Address(RVA = "0x2C00C0", Offset = "0x2BF4C0", VA = "0x102C00C0")]
		internal static void UpdateAtlasTexturesForFontAssetsInQueue()
		{
		}

		// Token: 0x06000129 RID: 297 RVA: 0x00002700 File Offset: 0x00000900
		[Token(Token = "0x6000102")]
		[Address(RVA = "0x2BE440", Offset = "0x2BD840", VA = "0x102BE440")]
		public bool TryAddCharacters(uint[] unicodes, bool includeFontFeatures = false)
		{
			return default(bool);
		}

		// Token: 0x0600012A RID: 298 RVA: 0x00002718 File Offset: 0x00000918
		[Token(Token = "0x6000103")]
		[Address(RVA = "0x2BE470", Offset = "0x2BD870", VA = "0x102BE470")]
		public bool TryAddCharacters(uint[] unicodes, out uint[] missingUnicodes, bool includeFontFeatures = false)
		{
			return default(bool);
		}

		// Token: 0x0600012B RID: 299 RVA: 0x00002730 File Offset: 0x00000930
		[Token(Token = "0x6000104")]
		[Address(RVA = "0x2BF6D0", Offset = "0x2BEAD0", VA = "0x102BF6D0")]
		public bool TryAddCharacters(string characters, bool includeFontFeatures = false)
		{
			return default(bool);
		}

		// Token: 0x0600012C RID: 300 RVA: 0x00002748 File Offset: 0x00000948
		[Token(Token = "0x6000105")]
		[Address(RVA = "0x2BEDB0", Offset = "0x2BE1B0", VA = "0x102BEDB0")]
		public bool TryAddCharacters(string characters, out string missingCharacters, bool includeFontFeatures = false)
		{
			return default(bool);
		}

		// Token: 0x0600012D RID: 301 RVA: 0x00002760 File Offset: 0x00000960
		[Token(Token = "0x6000106")]
		[Address(RVA = "0x2BDC50", Offset = "0x2BD050", VA = "0x102BDC50")]
		internal bool TryAddCharacterInternal(uint unicode, out TMP_Character character)
		{
			return default(bool);
		}

		// Token: 0x0600012E RID: 302 RVA: 0x00002778 File Offset: 0x00000978
		[Token(Token = "0x6000107")]
		[Address(RVA = "0x2BFA20", Offset = "0x2BEE20", VA = "0x102BFA20")]
		internal bool TryGetCharacter_and_QueueRenderToTexture(uint unicode, out TMP_Character character)
		{
			return default(bool);
		}

		// Token: 0x0600012F RID: 303 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000108")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		internal void TryAddGlyphsToAtlasTextures()
		{
		}

		// Token: 0x06000130 RID: 304 RVA: 0x00002790 File Offset: 0x00000990
		[Token(Token = "0x6000109")]
		[Address(RVA = "0x2BF700", Offset = "0x2BEB00", VA = "0x102BF700")]
		private bool TryAddGlyphsToNewAtlasTexture()
		{
			return default(bool);
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600010A")]
		[Address(RVA = "0x2BD670", Offset = "0x2BCA70", VA = "0x102BD670")]
		private void SetupNewAtlasTexture()
		{
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600010B")]
		[Address(RVA = "0x2BFF00", Offset = "0x2BF300", VA = "0x102BFF00")]
		internal void UpdateAtlasTexture()
		{
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600010C")]
		[Address(RVA = "0x2C0670", Offset = "0x2BFA70", VA = "0x102C0670")]
		internal void UpdateGlyphAdjustmentRecords()
		{
		}

		// Token: 0x06000134 RID: 308 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600010D")]
		[Address(RVA = "0x2C0420", Offset = "0x2BF820", VA = "0x102C0420")]
		internal void UpdateGlyphAdjustmentRecords(uint[] glyphIndexes)
		{
		}

		// Token: 0x06000135 RID: 309 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600010E")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		internal void UpdateGlyphAdjustmentRecords(List<uint> glyphIndexes)
		{
		}

		// Token: 0x06000136 RID: 310 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600010F")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		internal void UpdateGlyphAdjustmentRecords(List<uint> newGlyphIndexes, List<uint> allGlyphIndexes)
		{
		}

		// Token: 0x06000137 RID: 311 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000110")]
		[Address(RVA = "0x279150", Offset = "0x278550", VA = "0x10279150")]
		private void CopyListDataToArray<T>(List<T> srcList, ref T[] dstArray)
		{
		}

		// Token: 0x06000138 RID: 312 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000111")]
		[Address(RVA = "0x2BB3A0", Offset = "0x2BA7A0", VA = "0x102BB3A0")]
		public void ClearFontAssetData(bool setAtlasSizeToZero = false)
		{
		}

		// Token: 0x06000139 RID: 313 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000112")]
		[Address(RVA = "0x2BB380", Offset = "0x2BA780", VA = "0x102BB380")]
		internal void ClearFontAssetDataInternal()
		{
		}

		// Token: 0x0600013A RID: 314 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000113")]
		[Address(RVA = "0x2C01D0", Offset = "0x2BF5D0", VA = "0x102C01D0")]
		internal void UpdateFontAssetData()
		{
		}

		// Token: 0x0600013B RID: 315 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000114")]
		[Address(RVA = "0x2BB3D0", Offset = "0x2BA7D0", VA = "0x102BB3D0")]
		internal void ClearFontAssetTables()
		{
		}

		// Token: 0x0600013C RID: 316 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000115")]
		[Address(RVA = "0x2BAFC0", Offset = "0x2BA3C0", VA = "0x102BAFC0")]
		internal void ClearAtlasTextures(bool setAtlasSizeToZero = false)
		{
		}

		// Token: 0x0600013D RID: 317 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000116")]
		[Address(RVA = "0x2C08F0", Offset = "0x2BFCF0", VA = "0x102C08F0")]
		internal void UpgradeFontAsset()
		{
		}

		// Token: 0x0600013E RID: 318 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000117")]
		[Address(RVA = "0x2C14D0", Offset = "0x2C08D0", VA = "0x102C14D0")]
		private void UpgradeGlyphAdjustmentTableToFontFeatureTable()
		{
		}

		// Token: 0x0600013F RID: 319 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000118")]
		[Address(RVA = "0x2C19B0", Offset = "0x2C0DB0", VA = "0x102C19B0")]
		public TMP_FontAsset()
		{
		}

		// Token: 0x06000140 RID: 320 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000119")]
		[Address(RVA = "0x2C1820", Offset = "0x2C0C20", VA = "0x102C1820")]
		static TMP_FontAsset()
		{
		}

		// Token: 0x040000B0 RID: 176
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000088")]
		[SerializeField]
		private string m_Version;

		// Token: 0x040000B1 RID: 177
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000089")]
		[SerializeField]
		internal string m_SourceFontFileGUID;

		// Token: 0x040000B2 RID: 178
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400008A")]
		[SerializeField]
		private Font m_SourceFontFile;

		// Token: 0x040000B3 RID: 179
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400008B")]
		[SerializeField]
		private AtlasPopulationMode m_AtlasPopulationMode;

		// Token: 0x040000B4 RID: 180
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x400008C")]
		[SerializeField]
		internal FaceInfo m_FaceInfo;

		// Token: 0x040000B5 RID: 181
		[FieldOffset(Offset = "0x7C")]
		[Token(Token = "0x400008D")]
		[SerializeField]
		internal List<Glyph> m_GlyphTable;

		// Token: 0x040000B6 RID: 182
		[FieldOffset(Offset = "0x80")]
		[Token(Token = "0x400008E")]
		internal Dictionary<uint, Glyph> m_GlyphLookupDictionary;

		// Token: 0x040000B7 RID: 183
		[FieldOffset(Offset = "0x84")]
		[Token(Token = "0x400008F")]
		[SerializeField]
		internal List<TMP_Character> m_CharacterTable;

		// Token: 0x040000B8 RID: 184
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x4000090")]
		internal Dictionary<uint, TMP_Character> m_CharacterLookupDictionary;

		// Token: 0x040000B9 RID: 185
		[FieldOffset(Offset = "0x8C")]
		[Token(Token = "0x4000091")]
		internal Texture2D m_AtlasTexture;

		// Token: 0x040000BA RID: 186
		[FieldOffset(Offset = "0x90")]
		[Token(Token = "0x4000092")]
		[SerializeField]
		internal Texture2D[] m_AtlasTextures;

		// Token: 0x040000BB RID: 187
		[FieldOffset(Offset = "0x94")]
		[Token(Token = "0x4000093")]
		[SerializeField]
		internal int m_AtlasTextureIndex;

		// Token: 0x040000BC RID: 188
		[FieldOffset(Offset = "0x98")]
		[Token(Token = "0x4000094")]
		[SerializeField]
		private bool m_IsMultiAtlasTexturesEnabled;

		// Token: 0x040000BD RID: 189
		[FieldOffset(Offset = "0x99")]
		[Token(Token = "0x4000095")]
		[SerializeField]
		private bool m_ClearDynamicDataOnBuild;

		// Token: 0x040000BE RID: 190
		[FieldOffset(Offset = "0x9C")]
		[Token(Token = "0x4000096")]
		[SerializeField]
		private List<GlyphRect> m_UsedGlyphRects;

		// Token: 0x040000BF RID: 191
		[FieldOffset(Offset = "0xA0")]
		[Token(Token = "0x4000097")]
		[SerializeField]
		private List<GlyphRect> m_FreeGlyphRects;

		// Token: 0x040000C0 RID: 192
		[FieldOffset(Offset = "0xA4")]
		[Token(Token = "0x4000098")]
		[SerializeField]
		private FaceInfo_Legacy m_fontInfo;

		// Token: 0x040000C1 RID: 193
		[FieldOffset(Offset = "0xA8")]
		[Token(Token = "0x4000099")]
		[SerializeField]
		public Texture2D atlas;

		// Token: 0x040000C2 RID: 194
		[FieldOffset(Offset = "0xAC")]
		[Token(Token = "0x400009A")]
		[SerializeField]
		internal int m_AtlasWidth;

		// Token: 0x040000C3 RID: 195
		[FieldOffset(Offset = "0xB0")]
		[Token(Token = "0x400009B")]
		[SerializeField]
		internal int m_AtlasHeight;

		// Token: 0x040000C4 RID: 196
		[FieldOffset(Offset = "0xB4")]
		[Token(Token = "0x400009C")]
		[SerializeField]
		internal int m_AtlasPadding;

		// Token: 0x040000C5 RID: 197
		[FieldOffset(Offset = "0xB8")]
		[Token(Token = "0x400009D")]
		[SerializeField]
		internal GlyphRenderMode m_AtlasRenderMode;

		// Token: 0x040000C6 RID: 198
		[FieldOffset(Offset = "0xBC")]
		[Token(Token = "0x400009E")]
		[SerializeField]
		internal List<TMP_Glyph> m_glyphInfoList;

		// Token: 0x040000C7 RID: 199
		[FieldOffset(Offset = "0xC0")]
		[Token(Token = "0x400009F")]
		[SerializeField]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x70B0", Offset = "0x64B0")]
		internal KerningTable m_KerningTable;

		// Token: 0x040000C8 RID: 200
		[FieldOffset(Offset = "0xC4")]
		[Token(Token = "0x40000A0")]
		[SerializeField]
		internal TMP_FontFeatureTable m_FontFeatureTable;

		// Token: 0x040000C9 RID: 201
		[FieldOffset(Offset = "0xC8")]
		[Token(Token = "0x40000A1")]
		[SerializeField]
		private List<TMP_FontAsset> fallbackFontAssets;

		// Token: 0x040000CA RID: 202
		[FieldOffset(Offset = "0xCC")]
		[Token(Token = "0x40000A2")]
		[SerializeField]
		internal List<TMP_FontAsset> m_FallbackFontAssetTable;

		// Token: 0x040000CB RID: 203
		[FieldOffset(Offset = "0xD0")]
		[Token(Token = "0x40000A3")]
		[SerializeField]
		internal FontAssetCreationSettings m_CreationSettings;

		// Token: 0x040000CC RID: 204
		[FieldOffset(Offset = "0x110")]
		[Token(Token = "0x40000A4")]
		[SerializeField]
		private TMP_FontWeightPair[] m_FontWeightTable;

		// Token: 0x040000CD RID: 205
		[FieldOffset(Offset = "0x114")]
		[Token(Token = "0x40000A5")]
		[SerializeField]
		private TMP_FontWeightPair[] fontWeights;

		// Token: 0x040000CE RID: 206
		[FieldOffset(Offset = "0x118")]
		[Token(Token = "0x40000A6")]
		public float normalStyle;

		// Token: 0x040000CF RID: 207
		[FieldOffset(Offset = "0x11C")]
		[Token(Token = "0x40000A7")]
		public float normalSpacingOffset;

		// Token: 0x040000D0 RID: 208
		[FieldOffset(Offset = "0x120")]
		[Token(Token = "0x40000A8")]
		public float boldStyle;

		// Token: 0x040000D1 RID: 209
		[FieldOffset(Offset = "0x124")]
		[Token(Token = "0x40000A9")]
		public float boldSpacing;

		// Token: 0x040000D2 RID: 210
		[FieldOffset(Offset = "0x128")]
		[Token(Token = "0x40000AA")]
		public byte italicStyle;

		// Token: 0x040000D3 RID: 211
		[FieldOffset(Offset = "0x129")]
		[Token(Token = "0x40000AB")]
		public byte tabSize;

		// Token: 0x040000D4 RID: 212
		[FieldOffset(Offset = "0x12A")]
		[Token(Token = "0x40000AC")]
		internal bool IsFontAssetLookupTablesDirty;

		// Token: 0x040000D5 RID: 213
		[Token(Token = "0x40000AD")]
		private static ProfilerMarker k_ReadFontAssetDefinitionMarker;

		// Token: 0x040000D6 RID: 214
		[Token(Token = "0x40000AE")]
		private static ProfilerMarker k_AddSynthesizedCharactersMarker;

		// Token: 0x040000D7 RID: 215
		[Token(Token = "0x40000AF")]
		private static ProfilerMarker k_TryAddCharacterMarker;

		// Token: 0x040000D8 RID: 216
		[Token(Token = "0x40000B0")]
		private static ProfilerMarker k_TryAddCharactersMarker;

		// Token: 0x040000D9 RID: 217
		[Token(Token = "0x40000B1")]
		private static ProfilerMarker k_UpdateGlyphAdjustmentRecordsMarker;

		// Token: 0x040000DA RID: 218
		[Token(Token = "0x40000B2")]
		private static ProfilerMarker k_ClearFontAssetDataMarker;

		// Token: 0x040000DB RID: 219
		[Token(Token = "0x40000B3")]
		private static ProfilerMarker k_UpdateFontAssetDataMarker;

		// Token: 0x040000DC RID: 220
		[Token(Token = "0x40000B4")]
		private static string s_DefaultMaterialSuffix;

		// Token: 0x040000DD RID: 221
		[FieldOffset(Offset = "0x12C")]
		[Token(Token = "0x40000B5")]
		internal HashSet<int> FallbackSearchQueryLookup;

		// Token: 0x040000DE RID: 222
		[Token(Token = "0x40000B6")]
		private static HashSet<int> k_SearchedFontAssetLookup;

		// Token: 0x040000DF RID: 223
		[Token(Token = "0x40000B7")]
		private static List<TMP_FontAsset> k_FontAssets_FontFeaturesUpdateQueue;

		// Token: 0x040000E0 RID: 224
		[Token(Token = "0x40000B8")]
		private static HashSet<int> k_FontAssets_FontFeaturesUpdateQueueLookup;

		// Token: 0x040000E1 RID: 225
		[Token(Token = "0x40000B9")]
		private static List<TMP_FontAsset> k_FontAssets_AtlasTexturesUpdateQueue;

		// Token: 0x040000E2 RID: 226
		[Token(Token = "0x40000BA")]
		private static HashSet<int> k_FontAssets_AtlasTexturesUpdateQueueLookup;

		// Token: 0x040000E3 RID: 227
		[FieldOffset(Offset = "0x130")]
		[Token(Token = "0x40000BB")]
		private List<Glyph> m_GlyphsToRender;

		// Token: 0x040000E4 RID: 228
		[FieldOffset(Offset = "0x134")]
		[Token(Token = "0x40000BC")]
		private List<Glyph> m_GlyphsRendered;

		// Token: 0x040000E5 RID: 229
		[FieldOffset(Offset = "0x138")]
		[Token(Token = "0x40000BD")]
		private List<uint> m_GlyphIndexList;

		// Token: 0x040000E6 RID: 230
		[FieldOffset(Offset = "0x13C")]
		[Token(Token = "0x40000BE")]
		private List<uint> m_GlyphIndexListNewlyAdded;

		// Token: 0x040000E7 RID: 231
		[FieldOffset(Offset = "0x140")]
		[Token(Token = "0x40000BF")]
		internal List<uint> m_GlyphsToAdd;

		// Token: 0x040000E8 RID: 232
		[FieldOffset(Offset = "0x144")]
		[Token(Token = "0x40000C0")]
		internal HashSet<uint> m_GlyphsToAddLookup;

		// Token: 0x040000E9 RID: 233
		[FieldOffset(Offset = "0x148")]
		[Token(Token = "0x40000C1")]
		internal List<TMP_Character> m_CharactersToAdd;

		// Token: 0x040000EA RID: 234
		[FieldOffset(Offset = "0x14C")]
		[Token(Token = "0x40000C2")]
		internal HashSet<uint> m_CharactersToAddLookup;

		// Token: 0x040000EB RID: 235
		[FieldOffset(Offset = "0x150")]
		[Token(Token = "0x40000C3")]
		internal List<uint> s_MissingCharacterList;

		// Token: 0x040000EC RID: 236
		[FieldOffset(Offset = "0x154")]
		[Token(Token = "0x40000C4")]
		internal HashSet<uint> m_MissingUnicodesFromFontFile;

		// Token: 0x040000ED RID: 237
		[Token(Token = "0x40000C5")]
		internal static uint[] k_GlyphIndexArray;

		// Token: 0x02000027 RID: 39
		[Token(Token = "0x2000082")]
		[CompilerGenerated]
		[Serializable]
		private sealed class <>c
		{
			// Token: 0x06000141 RID: 321 RVA: 0x00002050 File Offset: 0x00000250
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x60005F9")]
			[Address(RVA = "0x349C10", Offset = "0x349010", VA = "0x10349C10")]
			static <>c()
			{
			}

			// Token: 0x06000142 RID: 322 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60005FA")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c()
			{
			}

			// Token: 0x06000143 RID: 323 RVA: 0x000027A8 File Offset: 0x000009A8
			[Token(Token = "0x60005FB")]
			[Address(RVA = "0x1C9500", Offset = "0x1C8900", VA = "0x101C9500")]
			internal uint <SortCharacterTable>b__124_0(TMP_Character c)
			{
				return 0U;
			}

			// Token: 0x06000144 RID: 324 RVA: 0x000027C0 File Offset: 0x000009C0
			[Token(Token = "0x60005FC")]
			[Address(RVA = "0x1C9520", Offset = "0x1C8920", VA = "0x101C9520")]
			internal uint <SortGlyphTable>b__125_0(Glyph c)
			{
				return 0U;
			}

			// Token: 0x040000EE RID: 238
			[Token(Token = "0x4000597")]
			public static readonly TMP_FontAsset.<>c <>9;

			// Token: 0x040000EF RID: 239
			[Token(Token = "0x4000598")]
			public static Func<TMP_Character, uint> <>9__124_0;

			// Token: 0x040000F0 RID: 240
			[Token(Token = "0x4000599")]
			public static Func<Glyph, uint> <>9__125_0;
		}
	}
}
