using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine;

namespace TMPro
{
	// Token: 0x02000061 RID: 97
	[Token(Token = "0x200003B")]
	[ExcludeFromPreset]
	[Serializable]
	public class TMP_Settings : ScriptableObject
	{
		// Token: 0x1700009C RID: 156
		// (get) Token: 0x060002DA RID: 730 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700008D")]
		public static string version
		{
			[Token(Token = "0x600027F")]
			[Address(RVA = "0x1A7610", Offset = "0x1A6A10", VA = "0x101A7610")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x060002DB RID: 731 RVA: 0x00003168 File Offset: 0x00001368
		[Token(Token = "0x1700008E")]
		public static bool enableWordWrapping
		{
			[Token(Token = "0x6000280")]
			[Address(RVA = "0x1A7300", Offset = "0x1A6700", VA = "0x101A7300")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x060002DC RID: 732 RVA: 0x00003180 File Offset: 0x00001380
		[Token(Token = "0x1700008F")]
		public static bool enableKerning
		{
			[Token(Token = "0x6000281")]
			[Address(RVA = "0x1A7280", Offset = "0x1A6680", VA = "0x101A7280")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x060002DD RID: 733 RVA: 0x00003198 File Offset: 0x00001398
		[Token(Token = "0x17000090")]
		public static bool enableExtraPadding
		{
			[Token(Token = "0x6000282")]
			[Address(RVA = "0x1A7260", Offset = "0x1A6660", VA = "0x101A7260")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x060002DE RID: 734 RVA: 0x000031B0 File Offset: 0x000013B0
		[Token(Token = "0x17000091")]
		public static bool enableTintAllSprites
		{
			[Token(Token = "0x6000283")]
			[Address(RVA = "0x1A72E0", Offset = "0x1A66E0", VA = "0x101A72E0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x060002DF RID: 735 RVA: 0x000031C8 File Offset: 0x000013C8
		[Token(Token = "0x17000092")]
		public static bool enableParseEscapeCharacters
		{
			[Token(Token = "0x6000284")]
			[Address(RVA = "0x1A72A0", Offset = "0x1A66A0", VA = "0x101A72A0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x060002E0 RID: 736 RVA: 0x000031E0 File Offset: 0x000013E0
		[Token(Token = "0x17000093")]
		public static bool enableRaycastTarget
		{
			[Token(Token = "0x6000285")]
			[Address(RVA = "0x1A72C0", Offset = "0x1A66C0", VA = "0x101A72C0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x060002E1 RID: 737 RVA: 0x000031F8 File Offset: 0x000013F8
		[Token(Token = "0x17000094")]
		public static bool getFontFeaturesAtRuntime
		{
			[Token(Token = "0x6000286")]
			[Address(RVA = "0x1A7360", Offset = "0x1A6760", VA = "0x101A7360")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x060002E2 RID: 738 RVA: 0x00003210 File Offset: 0x00001410
		// (set) Token: 0x060002E3 RID: 739 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000095")]
		public static int missingGlyphCharacter
		{
			[Token(Token = "0x6000287")]
			[Address(RVA = "0x1A75B0", Offset = "0x1A69B0", VA = "0x101A75B0")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000288")]
			[Address(RVA = "0x1A76C0", Offset = "0x1A6AC0", VA = "0x101A76C0")]
			set
			{
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x060002E4 RID: 740 RVA: 0x00003228 File Offset: 0x00001428
		[Token(Token = "0x17000096")]
		public static bool warningsDisabled
		{
			[Token(Token = "0x6000289")]
			[Address(RVA = "0x1A7640", Offset = "0x1A6A40", VA = "0x101A7640")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x060002E5 RID: 741 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000097")]
		public static TMP_FontAsset defaultFontAsset
		{
			[Token(Token = "0x600028A")]
			[Address(RVA = "0x1A70E0", Offset = "0x1A64E0", VA = "0x101A70E0")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x060002E6 RID: 742 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000098")]
		public static string defaultFontAssetPath
		{
			[Token(Token = "0x600028B")]
			[Address(RVA = "0x1A70C0", Offset = "0x1A64C0", VA = "0x101A70C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x060002E7 RID: 743 RVA: 0x00003240 File Offset: 0x00001440
		[Token(Token = "0x17000099")]
		public static float defaultFontSize
		{
			[Token(Token = "0x600028C")]
			[Address(RVA = "0x1A7100", Offset = "0x1A6500", VA = "0x101A7100")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x060002E8 RID: 744 RVA: 0x00003258 File Offset: 0x00001458
		[Token(Token = "0x1700009A")]
		public static float defaultTextAutoSizingMinRatio
		{
			[Token(Token = "0x600028D")]
			[Address(RVA = "0x1A71A0", Offset = "0x1A65A0", VA = "0x101A71A0")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x060002E9 RID: 745 RVA: 0x00003270 File Offset: 0x00001470
		[Token(Token = "0x1700009B")]
		public static float defaultTextAutoSizingMaxRatio
		{
			[Token(Token = "0x600028E")]
			[Address(RVA = "0x1A7180", Offset = "0x1A6580", VA = "0x101A7180")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x060002EA RID: 746 RVA: 0x00003288 File Offset: 0x00001488
		[Token(Token = "0x1700009C")]
		public static Vector2 defaultTextMeshProTextContainerSize
		{
			[Token(Token = "0x600028F")]
			[Address(RVA = "0x1A71C0", Offset = "0x1A65C0", VA = "0x101A71C0")]
			get
			{
				return default(Vector2);
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x060002EB RID: 747 RVA: 0x000032A0 File Offset: 0x000014A0
		[Token(Token = "0x1700009D")]
		public static Vector2 defaultTextMeshProUITextContainerSize
		{
			[Token(Token = "0x6000290")]
			[Address(RVA = "0x1A7200", Offset = "0x1A6600", VA = "0x101A7200")]
			get
			{
				return default(Vector2);
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x060002EC RID: 748 RVA: 0x000032B8 File Offset: 0x000014B8
		[Token(Token = "0x1700009E")]
		public static bool autoSizeTextContainer
		{
			[Token(Token = "0x6000291")]
			[Address(RVA = "0x1A7080", Offset = "0x1A6480", VA = "0x101A7080")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x060002ED RID: 749 RVA: 0x000032D0 File Offset: 0x000014D0
		// (set) Token: 0x060002EE RID: 750 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700009F")]
		public static bool isTextObjectScaleStatic
		{
			[Token(Token = "0x6000292")]
			[Address(RVA = "0x1A7410", Offset = "0x1A6810", VA = "0x101A7410")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000293")]
			[Address(RVA = "0x1A7680", Offset = "0x1A6A80", VA = "0x101A7680")]
			set
			{
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x060002EF RID: 751 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170000A0")]
		public static List<TMP_FontAsset> fallbackFontAssets
		{
			[Token(Token = "0x6000294")]
			[Address(RVA = "0x1A7320", Offset = "0x1A6720", VA = "0x101A7320")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x060002F0 RID: 752 RVA: 0x000032E8 File Offset: 0x000014E8
		[Token(Token = "0x170000A1")]
		public static bool matchMaterialPreset
		{
			[Token(Token = "0x6000295")]
			[Address(RVA = "0x1A7570", Offset = "0x1A6970", VA = "0x101A7570")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x060002F1 RID: 753 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170000A2")]
		public static TMP_SpriteAsset defaultSpriteAsset
		{
			[Token(Token = "0x6000296")]
			[Address(RVA = "0x1A7140", Offset = "0x1A6540", VA = "0x101A7140")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x060002F2 RID: 754 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170000A3")]
		public static string defaultSpriteAssetPath
		{
			[Token(Token = "0x6000297")]
			[Address(RVA = "0x1A7120", Offset = "0x1A6520", VA = "0x101A7120")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x060002F3 RID: 755 RVA: 0x00003300 File Offset: 0x00001500
		// (set) Token: 0x060002F4 RID: 756 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000A4")]
		public static bool enableEmojiSupport
		{
			[Token(Token = "0x6000298")]
			[Address(RVA = "0x1A7240", Offset = "0x1A6640", VA = "0x101A7240")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000299")]
			[Address(RVA = "0x1A7660", Offset = "0x1A6A60", VA = "0x101A7660")]
			set
			{
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x060002F5 RID: 757 RVA: 0x00003318 File Offset: 0x00001518
		// (set) Token: 0x060002F6 RID: 758 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000A5")]
		public static uint missingCharacterSpriteUnicode
		{
			[Token(Token = "0x600029A")]
			[Address(RVA = "0x1A7590", Offset = "0x1A6990", VA = "0x101A7590")]
			get
			{
				return 0U;
			}
			[Token(Token = "0x600029B")]
			[Address(RVA = "0x1A76A0", Offset = "0x1A6AA0", VA = "0x101A76A0")]
			set
			{
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x060002F7 RID: 759 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170000A6")]
		public static string defaultColorGradientPresetsPath
		{
			[Token(Token = "0x600029C")]
			[Address(RVA = "0x1A70A0", Offset = "0x1A64A0", VA = "0x101A70A0")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x060002F8 RID: 760 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170000A7")]
		public static TMP_StyleSheet defaultStyleSheet
		{
			[Token(Token = "0x600029D")]
			[Address(RVA = "0x1A7160", Offset = "0x1A6560", VA = "0x101A7160")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x060002F9 RID: 761 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170000A8")]
		public static string styleSheetsResourcePath
		{
			[Token(Token = "0x600029E")]
			[Address(RVA = "0x1A75D0", Offset = "0x1A69D0", VA = "0x101A75D0")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x060002FA RID: 762 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170000A9")]
		public static TextAsset leadingCharacters
		{
			[Token(Token = "0x600029F")]
			[Address(RVA = "0x1A7430", Offset = "0x1A6830", VA = "0x101A7430")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x060002FB RID: 763 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170000AA")]
		public static TextAsset followingCharacters
		{
			[Token(Token = "0x60002A0")]
			[Address(RVA = "0x1A7340", Offset = "0x1A6740", VA = "0x101A7340")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x060002FC RID: 764 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170000AB")]
		public static TMP_Settings.LineBreakingTable linebreakingRules
		{
			[Token(Token = "0x60002A1")]
			[Address(RVA = "0x1A7450", Offset = "0x1A6850", VA = "0x101A7450")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x060002FD RID: 765 RVA: 0x00003330 File Offset: 0x00001530
		// (set) Token: 0x060002FE RID: 766 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000AC")]
		public static bool useModernHangulLineBreakingRules
		{
			[Token(Token = "0x60002A2")]
			[Address(RVA = "0x1A75F0", Offset = "0x1A69F0", VA = "0x101A75F0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60002A3")]
			[Address(RVA = "0x1A76E0", Offset = "0x1A6AE0", VA = "0x101A76E0")]
			set
			{
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x060002FF RID: 767 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170000AD")]
		public static TMP_Settings instance
		{
			[Token(Token = "0x60002A4")]
			[Address(RVA = "0x1A7380", Offset = "0x1A6780", VA = "0x101A7380")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000300 RID: 768 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60002A5")]
		[Address(RVA = "0x1A6EB0", Offset = "0x1A62B0", VA = "0x101A6EB0")]
		public static TMP_Settings LoadDefaultSettings()
		{
			return null;
		}

		// Token: 0x06000301 RID: 769 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60002A6")]
		[Address(RVA = "0x1A6D40", Offset = "0x1A6140", VA = "0x101A6D40")]
		public static TMP_Settings GetSettings()
		{
			return null;
		}

		// Token: 0x06000302 RID: 770 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60002A7")]
		[Address(RVA = "0x1A6CC0", Offset = "0x1A60C0", VA = "0x101A6CC0")]
		public static TMP_FontAsset GetFontAsset()
		{
			return null;
		}

		// Token: 0x06000303 RID: 771 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60002A8")]
		[Address(RVA = "0x1A6DB0", Offset = "0x1A61B0", VA = "0x101A6DB0")]
		public static TMP_SpriteAsset GetSpriteAsset()
		{
			return null;
		}

		// Token: 0x06000304 RID: 772 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60002A9")]
		[Address(RVA = "0x1A6E30", Offset = "0x1A6230", VA = "0x101A6E30")]
		public static TMP_StyleSheet GetStyleSheet()
		{
			return null;
		}

		// Token: 0x06000305 RID: 773 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002AA")]
		[Address(RVA = "0x1A6F80", Offset = "0x1A6380", VA = "0x101A6F80")]
		public static void LoadLinebreakingRules()
		{
		}

		// Token: 0x06000306 RID: 774 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60002AB")]
		[Address(RVA = "0x1A6C00", Offset = "0x1A6000", VA = "0x101A6C00")]
		private static Dictionary<int, char> GetCharacters(TextAsset file)
		{
			return null;
		}

		// Token: 0x06000307 RID: 775 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002AC")]
		[Address(RVA = "0x1A7060", Offset = "0x1A6460", VA = "0x101A7060")]
		public TMP_Settings()
		{
		}

		// Token: 0x040002AD RID: 685
		[Token(Token = "0x4000241")]
		private static TMP_Settings s_Instance;

		// Token: 0x040002AE RID: 686
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000242")]
		[SerializeField]
		private bool m_enableWordWrapping;

		// Token: 0x040002AF RID: 687
		[FieldOffset(Offset = "0xD")]
		[Token(Token = "0x4000243")]
		[SerializeField]
		private bool m_enableKerning;

		// Token: 0x040002B0 RID: 688
		[FieldOffset(Offset = "0xE")]
		[Token(Token = "0x4000244")]
		[SerializeField]
		private bool m_enableExtraPadding;

		// Token: 0x040002B1 RID: 689
		[FieldOffset(Offset = "0xF")]
		[Token(Token = "0x4000245")]
		[SerializeField]
		private bool m_enableTintAllSprites;

		// Token: 0x040002B2 RID: 690
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000246")]
		[SerializeField]
		private bool m_enableParseEscapeCharacters;

		// Token: 0x040002B3 RID: 691
		[FieldOffset(Offset = "0x11")]
		[Token(Token = "0x4000247")]
		[SerializeField]
		private bool m_EnableRaycastTarget;

		// Token: 0x040002B4 RID: 692
		[FieldOffset(Offset = "0x12")]
		[Token(Token = "0x4000248")]
		[SerializeField]
		private bool m_GetFontFeaturesAtRuntime;

		// Token: 0x040002B5 RID: 693
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000249")]
		[SerializeField]
		private int m_missingGlyphCharacter;

		// Token: 0x040002B6 RID: 694
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400024A")]
		[SerializeField]
		private bool m_warningsDisabled;

		// Token: 0x040002B7 RID: 695
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400024B")]
		[SerializeField]
		private TMP_FontAsset m_defaultFontAsset;

		// Token: 0x040002B8 RID: 696
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400024C")]
		[SerializeField]
		private string m_defaultFontAssetPath;

		// Token: 0x040002B9 RID: 697
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400024D")]
		[SerializeField]
		private float m_defaultFontSize;

		// Token: 0x040002BA RID: 698
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400024E")]
		[SerializeField]
		private float m_defaultAutoSizeMinRatio;

		// Token: 0x040002BB RID: 699
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x400024F")]
		[SerializeField]
		private float m_defaultAutoSizeMaxRatio;

		// Token: 0x040002BC RID: 700
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000250")]
		[SerializeField]
		private Vector2 m_defaultTextMeshProTextContainerSize;

		// Token: 0x040002BD RID: 701
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000251")]
		[SerializeField]
		private Vector2 m_defaultTextMeshProUITextContainerSize;

		// Token: 0x040002BE RID: 702
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000252")]
		[SerializeField]
		private bool m_autoSizeTextContainer;

		// Token: 0x040002BF RID: 703
		[FieldOffset(Offset = "0x41")]
		[Token(Token = "0x4000253")]
		[SerializeField]
		private bool m_IsTextObjectScaleStatic;

		// Token: 0x040002C0 RID: 704
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000254")]
		[SerializeField]
		private List<TMP_FontAsset> m_fallbackFontAssets;

		// Token: 0x040002C1 RID: 705
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000255")]
		[SerializeField]
		private bool m_matchMaterialPreset;

		// Token: 0x040002C2 RID: 706
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x4000256")]
		[SerializeField]
		private TMP_SpriteAsset m_defaultSpriteAsset;

		// Token: 0x040002C3 RID: 707
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000257")]
		[SerializeField]
		private string m_defaultSpriteAssetPath;

		// Token: 0x040002C4 RID: 708
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x4000258")]
		[SerializeField]
		private bool m_enableEmojiSupport;

		// Token: 0x040002C5 RID: 709
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000259")]
		[SerializeField]
		private uint m_MissingCharacterSpriteUnicode;

		// Token: 0x040002C6 RID: 710
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x400025A")]
		[SerializeField]
		private string m_defaultColorGradientPresetsPath;

		// Token: 0x040002C7 RID: 711
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x400025B")]
		[SerializeField]
		private TMP_StyleSheet m_defaultStyleSheet;

		// Token: 0x040002C8 RID: 712
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x400025C")]
		[SerializeField]
		private string m_StyleSheetsResourcePath;

		// Token: 0x040002C9 RID: 713
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x400025D")]
		[SerializeField]
		private TextAsset m_leadingCharacters;

		// Token: 0x040002CA RID: 714
		[FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x400025E")]
		[SerializeField]
		private TextAsset m_followingCharacters;

		// Token: 0x040002CB RID: 715
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x400025F")]
		[SerializeField]
		private TMP_Settings.LineBreakingTable m_linebreakingRules;

		// Token: 0x040002CC RID: 716
		[FieldOffset(Offset = "0x74")]
		[Token(Token = "0x4000260")]
		[SerializeField]
		private bool m_UseModernHangulLineBreakingRules;

		// Token: 0x02000062 RID: 98
		[Token(Token = "0x200009C")]
		public class LineBreakingTable
		{
			// Token: 0x06000308 RID: 776 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600062D")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public LineBreakingTable()
			{
			}

			// Token: 0x040002CD RID: 717
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40005DB")]
			public Dictionary<int, char> leadingCharacters;

			// Token: 0x040002CE RID: 718
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40005DC")]
			public Dictionary<int, char> followingCharacters;
		}
	}
}
