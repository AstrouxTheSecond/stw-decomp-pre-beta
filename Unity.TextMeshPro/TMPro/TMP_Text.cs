using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Cpp2IlInjected;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.UI;

namespace TMPro
{
	// Token: 0x0200007B RID: 123
	[Token(Token = "0x2000052")]
	public abstract class TMP_Text : MaskableGraphic
	{
		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x060003B2 RID: 946 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x060003B3 RID: 947 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000D8")]
		public virtual string text
		{
			[Token(Token = "0x600034C")]
			[Address(RVA = "0x1C6FC0", Offset = "0x1C63C0", VA = "0x101C6FC0", Slot = "65")]
			get
			{
				return null;
			}
			[Token(Token = "0x600034D")]
			[Address(RVA = "0x1C8630", Offset = "0x1C7A30", VA = "0x101C8630", Slot = "66")]
			set
			{
			}
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x060003B4 RID: 948 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x060003B5 RID: 949 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000D9")]
		public ITextPreprocessor textPreprocessor
		{
			[Token(Token = "0x600034E")]
			[Address(RVA = "0x1C6F00", Offset = "0x1C6300", VA = "0x101C6F00")]
			get
			{
				return null;
			}
			[Token(Token = "0x600034F")]
			[Address(RVA = "0x1C85C0", Offset = "0x1C79C0", VA = "0x101C85C0")]
			set
			{
			}
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x060003B6 RID: 950 RVA: 0x00003528 File Offset: 0x00001728
		// (set) Token: 0x060003B7 RID: 951 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000DA")]
		public bool isRightToLeftText
		{
			[Token(Token = "0x6000350")]
			[Address(RVA = "0x1C6740", Offset = "0x1C5B40", VA = "0x101C6740")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000351")]
			[Address(RVA = "0x1C7DC0", Offset = "0x1C71C0", VA = "0x101C7DC0")]
			set
			{
			}
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x060003B8 RID: 952 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x060003B9 RID: 953 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000DB")]
		public TMP_FontAsset font
		{
			[Token(Token = "0x6000352")]
			[Address(RVA = "0x1AAB30", Offset = "0x1A9F30", VA = "0x101AAB30")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000353")]
			[Address(RVA = "0x1C7B80", Offset = "0x1C6F80", VA = "0x101C7B80")]
			set
			{
			}
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x060003BA RID: 954 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x060003BB RID: 955 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000DC")]
		public virtual Material fontSharedMaterial
		{
			[Token(Token = "0x6000354")]
			[Address(RVA = "0x1A2910", Offset = "0x1A1D10", VA = "0x101A2910", Slot = "67")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000355")]
			[Address(RVA = "0x1C7930", Offset = "0x1C6D30", VA = "0x101C7930", Slot = "68")]
			set
			{
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x060003BC RID: 956 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x060003BD RID: 957 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000DD")]
		public virtual Material[] fontSharedMaterials
		{
			[Token(Token = "0x6000356")]
			[Address(RVA = "0x1C6690", Offset = "0x1C5A90", VA = "0x101C6690", Slot = "69")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000357")]
			[Address(RVA = "0x1C78E0", Offset = "0x1C6CE0", VA = "0x101C78E0", Slot = "70")]
			set
			{
			}
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x060003BE RID: 958 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x060003BF RID: 959 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000DE")]
		public Material fontMaterial
		{
			[Token(Token = "0x6000358")]
			[Address(RVA = "0x1C6630", Offset = "0x1C5A30", VA = "0x101C6630")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000359")]
			[Address(RVA = "0x1C7800", Offset = "0x1C6C00", VA = "0x101C7800")]
			set
			{
			}
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x060003C0 RID: 960 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x060003C1 RID: 961 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000DF")]
		public virtual Material[] fontMaterials
		{
			[Token(Token = "0x600035A")]
			[Address(RVA = "0x1C6660", Offset = "0x1C5A60", VA = "0x101C6660", Slot = "71")]
			get
			{
				return null;
			}
			[Token(Token = "0x600035B")]
			[Address(RVA = "0x1C78E0", Offset = "0x1C6CE0", VA = "0x101C78E0", Slot = "72")]
			set
			{
			}
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x060003C2 RID: 962 RVA: 0x00003540 File Offset: 0x00001740
		// (set) Token: 0x060003C3 RID: 963 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000E0")]
		public override Color color
		{
			[Token(Token = "0x600035C")]
			[Address(RVA = "0x1C6490", Offset = "0x1C5890", VA = "0x101C6490", Slot = "22")]
			get
			{
				return default(Color);
			}
			[Token(Token = "0x600035D")]
			[Address(RVA = "0x1C7540", Offset = "0x1C6940", VA = "0x101C7540", Slot = "23")]
			set
			{
			}
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x060003C4 RID: 964 RVA: 0x00003558 File Offset: 0x00001758
		// (set) Token: 0x060003C5 RID: 965 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000E1")]
		public float alpha
		{
			[Token(Token = "0x600035E")]
			[Address(RVA = "0x1C6360", Offset = "0x1C5760", VA = "0x101C6360")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x600035F")]
			[Address(RVA = "0x1C7390", Offset = "0x1C6790", VA = "0x101C7390")]
			set
			{
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x060003C6 RID: 966 RVA: 0x00003570 File Offset: 0x00001770
		// (set) Token: 0x060003C7 RID: 967 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000E2")]
		public bool enableVertexGradient
		{
			[Token(Token = "0x6000360")]
			[Address(RVA = "0x1C64E0", Offset = "0x1C58E0", VA = "0x101C64E0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000361")]
			[Address(RVA = "0x1C7670", Offset = "0x1C6A70", VA = "0x101C7670")]
			set
			{
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x060003C8 RID: 968 RVA: 0x00003588 File Offset: 0x00001788
		// (set) Token: 0x060003C9 RID: 969 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000E3")]
		public VertexGradient colorGradient
		{
			[Token(Token = "0x6000362")]
			[Address(RVA = "0x1C6450", Offset = "0x1C5850", VA = "0x101C6450")]
			get
			{
				return default(VertexGradient);
			}
			[Token(Token = "0x6000363")]
			[Address(RVA = "0x1C74F0", Offset = "0x1C68F0", VA = "0x101C74F0")]
			set
			{
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x060003CA RID: 970 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x060003CB RID: 971 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000E4")]
		public TMP_ColorGradient colorGradientPreset
		{
			[Token(Token = "0x6000364")]
			[Address(RVA = "0x1C6440", Offset = "0x1C5840", VA = "0x101C6440")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000365")]
			[Address(RVA = "0x1C74C0", Offset = "0x1C68C0", VA = "0x101C74C0")]
			set
			{
			}
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x060003CC RID: 972 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x060003CD RID: 973 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000E5")]
		public TMP_SpriteAsset spriteAsset
		{
			[Token(Token = "0x6000366")]
			[Address(RVA = "0x1C6E80", Offset = "0x1C6280", VA = "0x101C6E80")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000367")]
			[Address(RVA = "0x1C8540", Offset = "0x1C7940", VA = "0x101C8540")]
			set
			{
			}
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x060003CE RID: 974 RVA: 0x000035A0 File Offset: 0x000017A0
		// (set) Token: 0x060003CF RID: 975 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000E6")]
		public bool tintAllSprites
		{
			[Token(Token = "0x6000368")]
			[Address(RVA = "0x1C7070", Offset = "0x1C6470", VA = "0x101C7070")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000369")]
			[Address(RVA = "0x1C86B0", Offset = "0x1C7AB0", VA = "0x101C86B0")]
			set
			{
			}
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x060003D0 RID: 976 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x060003D1 RID: 977 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000E7")]
		public TMP_StyleSheet styleSheet
		{
			[Token(Token = "0x600036A")]
			[Address(RVA = "0x1C6E90", Offset = "0x1C6290", VA = "0x101C6E90")]
			get
			{
				return null;
			}
			[Token(Token = "0x600036B")]
			[Address(RVA = "0x1C8580", Offset = "0x1C7980", VA = "0x101C8580")]
			set
			{
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x060003D2 RID: 978 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x060003D3 RID: 979 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000E8")]
		public TMP_Style textStyle
		{
			[Token(Token = "0x600036C")]
			[Address(RVA = "0x1C6F10", Offset = "0x1C6310", VA = "0x101C6F10")]
			get
			{
				return null;
			}
			[Token(Token = "0x600036D")]
			[Address(RVA = "0x1C85D0", Offset = "0x1C79D0", VA = "0x101C85D0")]
			set
			{
			}
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x060003D4 RID: 980 RVA: 0x000035B8 File Offset: 0x000017B8
		// (set) Token: 0x060003D5 RID: 981 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000E9")]
		public bool overrideColorTags
		{
			[Token(Token = "0x600036E")]
			[Address(RVA = "0x1C6AB0", Offset = "0x1C5EB0", VA = "0x101C6AB0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x600036F")]
			[Address(RVA = "0x1C83A0", Offset = "0x1C77A0", VA = "0x101C83A0")]
			set
			{
			}
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x060003D6 RID: 982 RVA: 0x000035D0 File Offset: 0x000017D0
		// (set) Token: 0x060003D7 RID: 983 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000EA")]
		public Color32 faceColor
		{
			[Token(Token = "0x6000370")]
			[Address(RVA = "0x1C6510", Offset = "0x1C5910", VA = "0x101C6510")]
			get
			{
				return default(Color32);
			}
			[Token(Token = "0x6000371")]
			[Address(RVA = "0x1C7750", Offset = "0x1C6B50", VA = "0x101C7750")]
			set
			{
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x060003D8 RID: 984 RVA: 0x000035E8 File Offset: 0x000017E8
		// (set) Token: 0x060003D9 RID: 985 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000EB")]
		public Color32 outlineColor
		{
			[Token(Token = "0x6000372")]
			[Address(RVA = "0x1C6910", Offset = "0x1C5D10", VA = "0x101C6910")]
			get
			{
				return default(Color32);
			}
			[Token(Token = "0x6000373")]
			[Address(RVA = "0x1C8290", Offset = "0x1C7690", VA = "0x101C8290")]
			set
			{
			}
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x060003DA RID: 986 RVA: 0x00003600 File Offset: 0x00001800
		// (set) Token: 0x060003DB RID: 987 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000EC")]
		public float outlineWidth
		{
			[Token(Token = "0x6000374")]
			[Address(RVA = "0x1C69F0", Offset = "0x1C5DF0", VA = "0x101C69F0")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000375")]
			[Address(RVA = "0x1C82F0", Offset = "0x1C76F0", VA = "0x101C82F0")]
			set
			{
			}
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x060003DC RID: 988 RVA: 0x00003618 File Offset: 0x00001818
		// (set) Token: 0x060003DD RID: 989 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000ED")]
		public float fontSize
		{
			[Token(Token = "0x6000376")]
			[Address(RVA = "0x1A2080", Offset = "0x1A1480", VA = "0x101A2080")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000377")]
			[Address(RVA = "0x1C7A70", Offset = "0x1C6E70", VA = "0x101C7A70")]
			set
			{
			}
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x060003DE RID: 990 RVA: 0x00003630 File Offset: 0x00001830
		// (set) Token: 0x060003DF RID: 991 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000EE")]
		public FontWeight fontWeight
		{
			[Token(Token = "0x6000378")]
			[Address(RVA = "0x1C66C0", Offset = "0x1C5AC0", VA = "0x101C66C0")]
			get
			{
				return (FontWeight)0;
			}
			[Token(Token = "0x6000379")]
			[Address(RVA = "0x1C7B30", Offset = "0x1C6F30", VA = "0x101C7B30")]
			set
			{
			}
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x060003E0 RID: 992 RVA: 0x00003648 File Offset: 0x00001848
		[Token(Token = "0x170000EF")]
		public float pixelsPerUnit
		{
			[Token(Token = "0x600037A")]
			[Address(RVA = "0x1C6AE0", Offset = "0x1C5EE0", VA = "0x101C6AE0")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x060003E1 RID: 993 RVA: 0x00003660 File Offset: 0x00001860
		// (set) Token: 0x060003E2 RID: 994 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000F0")]
		public bool enableAutoSizing
		{
			[Token(Token = "0x600037B")]
			[Address(RVA = "0x1C64B0", Offset = "0x1C58B0", VA = "0x101C64B0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x600037C")]
			[Address(RVA = "0x1C75A0", Offset = "0x1C69A0", VA = "0x101C75A0")]
			set
			{
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x060003E3 RID: 995 RVA: 0x00003678 File Offset: 0x00001878
		// (set) Token: 0x060003E4 RID: 996 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000F1")]
		public float fontSizeMin
		{
			[Token(Token = "0x600037D")]
			[Address(RVA = "0x1A21D0", Offset = "0x1A15D0", VA = "0x101A21D0")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x600037E")]
			[Address(RVA = "0x1C7A20", Offset = "0x1C6E20", VA = "0x101C7A20")]
			set
			{
			}
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x060003E5 RID: 997 RVA: 0x00003690 File Offset: 0x00001890
		// (set) Token: 0x060003E6 RID: 998 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000F2")]
		public float fontSizeMax
		{
			[Token(Token = "0x600037F")]
			[Address(RVA = "0x1A21B0", Offset = "0x1A15B0", VA = "0x101A21B0")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000380")]
			[Address(RVA = "0x1C79D0", Offset = "0x1C6DD0", VA = "0x101C79D0")]
			set
			{
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x060003E7 RID: 999 RVA: 0x000036A8 File Offset: 0x000018A8
		// (set) Token: 0x060003E8 RID: 1000 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000F3")]
		public FontStyles fontStyle
		{
			[Token(Token = "0x6000381")]
			[Address(RVA = "0x1C66B0", Offset = "0x1C5AB0", VA = "0x101C66B0")]
			get
			{
				return FontStyles.Normal;
			}
			[Token(Token = "0x6000382")]
			[Address(RVA = "0x1C7AE0", Offset = "0x1C6EE0", VA = "0x101C7AE0")]
			set
			{
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x060003E9 RID: 1001 RVA: 0x000036C0 File Offset: 0x000018C0
		[Token(Token = "0x170000F4")]
		public bool isUsingBold
		{
			[Token(Token = "0x6000383")]
			[Address(RVA = "0x1C6790", Offset = "0x1C5B90", VA = "0x101C6790")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x060003EA RID: 1002 RVA: 0x000036D8 File Offset: 0x000018D8
		// (set) Token: 0x060003EB RID: 1003 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000F5")]
		public HorizontalAlignmentOptions horizontalAlignment
		{
			[Token(Token = "0x6000384")]
			[Address(RVA = "0x1C66F0", Offset = "0x1C5AF0", VA = "0x101C66F0")]
			get
			{
				return (HorizontalAlignmentOptions)0;
			}
			[Token(Token = "0x6000385")]
			[Address(RVA = "0x1C7C90", Offset = "0x1C7090", VA = "0x101C7C90")]
			set
			{
			}
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x060003EC RID: 1004 RVA: 0x000036F0 File Offset: 0x000018F0
		// (set) Token: 0x060003ED RID: 1005 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000F6")]
		public VerticalAlignmentOptions verticalAlignment
		{
			[Token(Token = "0x6000386")]
			[Address(RVA = "0x1C7120", Offset = "0x1C6520", VA = "0x101C7120")]
			get
			{
				return (VerticalAlignmentOptions)0;
			}
			[Token(Token = "0x6000387")]
			[Address(RVA = "0x1C8760", Offset = "0x1C7B60", VA = "0x101C8760")]
			set
			{
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x060003EE RID: 1006 RVA: 0x00003708 File Offset: 0x00001908
		// (set) Token: 0x060003EF RID: 1007 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000F7")]
		public TextAlignmentOptions alignment
		{
			[Token(Token = "0x6000388")]
			[Address(RVA = "0x1C6340", Offset = "0x1C5740", VA = "0x101C6340")]
			get
			{
				return (TextAlignmentOptions)0;
			}
			[Token(Token = "0x6000389")]
			[Address(RVA = "0x1C7340", Offset = "0x1C6740", VA = "0x101C7340")]
			set
			{
			}
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x060003F0 RID: 1008 RVA: 0x00003720 File Offset: 0x00001920
		// (set) Token: 0x060003F1 RID: 1009 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000F8")]
		public float characterSpacing
		{
			[Token(Token = "0x600038A")]
			[Address(RVA = "0x1A22E0", Offset = "0x1A16E0", VA = "0x101A22E0")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x600038B")]
			[Address(RVA = "0x1C7400", Offset = "0x1C6800", VA = "0x101C7400")]
			set
			{
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x060003F2 RID: 1010 RVA: 0x00003738 File Offset: 0x00001938
		// (set) Token: 0x060003F3 RID: 1011 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000F9")]
		public float wordSpacing
		{
			[Token(Token = "0x600038C")]
			[Address(RVA = "0x1A2590", Offset = "0x1A1990", VA = "0x101A2590")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x600038D")]
			[Address(RVA = "0x1C87E0", Offset = "0x1C7BE0", VA = "0x101C87E0")]
			set
			{
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x060003F4 RID: 1012 RVA: 0x00003750 File Offset: 0x00001950
		// (set) Token: 0x060003F5 RID: 1013 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000FA")]
		public float lineSpacing
		{
			[Token(Token = "0x600038E")]
			[Address(RVA = "0x1C6850", Offset = "0x1C5C50", VA = "0x101C6850")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x600038F")]
			[Address(RVA = "0x1C7F80", Offset = "0x1C7380", VA = "0x101C7F80")]
			set
			{
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x060003F6 RID: 1014 RVA: 0x00003768 File Offset: 0x00001968
		// (set) Token: 0x060003F7 RID: 1015 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000FB")]
		public float lineSpacingAdjustment
		{
			[Token(Token = "0x6000390")]
			[Address(RVA = "0x1A27B0", Offset = "0x1A1BB0", VA = "0x101A27B0")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000391")]
			[Address(RVA = "0x1C7F20", Offset = "0x1C7320", VA = "0x101C7F20")]
			set
			{
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x060003F8 RID: 1016 RVA: 0x00003780 File Offset: 0x00001980
		// (set) Token: 0x060003F9 RID: 1017 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000FC")]
		public float paragraphSpacing
		{
			[Token(Token = "0x6000392")]
			[Address(RVA = "0x1A27E0", Offset = "0x1A1BE0", VA = "0x101A27E0")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000393")]
			[Address(RVA = "0x1C8420", Offset = "0x1C7820", VA = "0x101C8420")]
			set
			{
			}
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x060003FA RID: 1018 RVA: 0x00003798 File Offset: 0x00001998
		// (set) Token: 0x060003FB RID: 1019 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000FD")]
		public float characterWidthAdjustment
		{
			[Token(Token = "0x6000394")]
			[Address(RVA = "0x1C6430", Offset = "0x1C5830", VA = "0x101C6430")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000395")]
			[Address(RVA = "0x1C7460", Offset = "0x1C6860", VA = "0x101C7460")]
			set
			{
			}
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x060003FC RID: 1020 RVA: 0x000037B0 File Offset: 0x000019B0
		// (set) Token: 0x060003FD RID: 1021 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000FE")]
		public bool enableWordWrapping
		{
			[Token(Token = "0x6000396")]
			[Address(RVA = "0x1C64F0", Offset = "0x1C58F0", VA = "0x101C64F0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000397")]
			[Address(RVA = "0x1C76B0", Offset = "0x1C6AB0", VA = "0x101C76B0")]
			set
			{
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x060003FE RID: 1022 RVA: 0x000037C8 File Offset: 0x000019C8
		// (set) Token: 0x060003FF RID: 1023 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000FF")]
		public float wordWrappingRatios
		{
			[Token(Token = "0x6000398")]
			[Address(RVA = "0x1C7130", Offset = "0x1C6530", VA = "0x101C7130")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000399")]
			[Address(RVA = "0x1C8840", Offset = "0x1C7C40", VA = "0x101C8840")]
			set
			{
			}
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x06000400 RID: 1024 RVA: 0x000037E0 File Offset: 0x000019E0
		// (set) Token: 0x06000401 RID: 1025 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000100")]
		public TextOverflowModes overflowMode
		{
			[Token(Token = "0x600039A")]
			[Address(RVA = "0x1A26B0", Offset = "0x1A1AB0", VA = "0x101A26B0")]
			get
			{
				return TextOverflowModes.Overflow;
			}
			[Token(Token = "0x600039B")]
			[Address(RVA = "0x1C8350", Offset = "0x1C7750", VA = "0x101C8350")]
			set
			{
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x06000402 RID: 1026 RVA: 0x000037F8 File Offset: 0x000019F8
		[Token(Token = "0x17000101")]
		public bool isTextOverflowing
		{
			[Token(Token = "0x600039C")]
			[Address(RVA = "0x1C6760", Offset = "0x1C5B60", VA = "0x101C6760")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x06000403 RID: 1027 RVA: 0x00003810 File Offset: 0x00001A10
		[Token(Token = "0x17000102")]
		public int firstOverflowCharacterIndex
		{
			[Token(Token = "0x600039D")]
			[Address(RVA = "0x1C65F0", Offset = "0x1C59F0", VA = "0x101C65F0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x06000404 RID: 1028 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000405 RID: 1029 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000103")]
		public TMP_Text linkedTextComponent
		{
			[Token(Token = "0x600039E")]
			[Address(RVA = "0x1C6860", Offset = "0x1C5C60", VA = "0x101C6860")]
			get
			{
				return null;
			}
			[Token(Token = "0x600039F")]
			[Address(RVA = "0x1C7FE0", Offset = "0x1C73E0", VA = "0x101C7FE0")]
			set
			{
			}
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x06000406 RID: 1030 RVA: 0x00003828 File Offset: 0x00001A28
		[Token(Token = "0x17000104")]
		public bool isTextTruncated
		{
			[Token(Token = "0x60003A0")]
			[Address(RVA = "0x1C6780", Offset = "0x1C5B80", VA = "0x101C6780")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x06000407 RID: 1031 RVA: 0x00003840 File Offset: 0x00001A40
		// (set) Token: 0x06000408 RID: 1032 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000105")]
		public bool enableKerning
		{
			[Token(Token = "0x60003A1")]
			[Address(RVA = "0x1C64D0", Offset = "0x1C58D0", VA = "0x101C64D0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60003A2")]
			[Address(RVA = "0x1C7620", Offset = "0x1C6A20", VA = "0x101C7620")]
			set
			{
			}
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x06000409 RID: 1033 RVA: 0x00003858 File Offset: 0x00001A58
		// (set) Token: 0x0600040A RID: 1034 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000106")]
		public bool extraPadding
		{
			[Token(Token = "0x60003A3")]
			[Address(RVA = "0x1C6500", Offset = "0x1C5900", VA = "0x101C6500")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60003A4")]
			[Address(RVA = "0x1C7700", Offset = "0x1C6B00", VA = "0x101C7700")]
			set
			{
			}
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x0600040B RID: 1035 RVA: 0x00003870 File Offset: 0x00001A70
		// (set) Token: 0x0600040C RID: 1036 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000107")]
		public bool richText
		{
			[Token(Token = "0x60003A5")]
			[Address(RVA = "0x1C6D90", Offset = "0x1C6190", VA = "0x101C6D90")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60003A6")]
			[Address(RVA = "0x1C84F0", Offset = "0x1C78F0", VA = "0x101C84F0")]
			set
			{
			}
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x0600040D RID: 1037 RVA: 0x00003888 File Offset: 0x00001A88
		// (set) Token: 0x0600040E RID: 1038 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000108")]
		public bool parseCtrlCharacters
		{
			[Token(Token = "0x60003A7")]
			[Address(RVA = "0x1C6AD0", Offset = "0x1C5ED0", VA = "0x101C6AD0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60003A8")]
			[Address(RVA = "0x1C8480", Offset = "0x1C7880", VA = "0x101C8480")]
			set
			{
			}
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x0600040F RID: 1039 RVA: 0x000038A0 File Offset: 0x00001AA0
		// (set) Token: 0x06000410 RID: 1040 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000109")]
		public bool isOverlay
		{
			[Token(Token = "0x60003A9")]
			[Address(RVA = "0x1C6730", Offset = "0x1C5B30", VA = "0x101C6730")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60003AA")]
			[Address(RVA = "0x1C7D70", Offset = "0x1C7170", VA = "0x101C7D70")]
			set
			{
			}
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x06000411 RID: 1041 RVA: 0x000038B8 File Offset: 0x00001AB8
		// (set) Token: 0x06000412 RID: 1042 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700010A")]
		public bool isOrthographic
		{
			[Token(Token = "0x60003AB")]
			[Address(RVA = "0x1C6720", Offset = "0x1C5B20", VA = "0x101C6720")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60003AC")]
			[Address(RVA = "0x1C7D30", Offset = "0x1C7130", VA = "0x101C7D30")]
			set
			{
			}
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x06000413 RID: 1043 RVA: 0x000038D0 File Offset: 0x00001AD0
		// (set) Token: 0x06000414 RID: 1044 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700010B")]
		public bool enableCulling
		{
			[Token(Token = "0x60003AD")]
			[Address(RVA = "0x1C64C0", Offset = "0x1C58C0", VA = "0x101C64C0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60003AE")]
			[Address(RVA = "0x1C75E0", Offset = "0x1C69E0", VA = "0x101C75E0")]
			set
			{
			}
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x06000415 RID: 1045 RVA: 0x000038E8 File Offset: 0x00001AE8
		// (set) Token: 0x06000416 RID: 1046 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700010C")]
		public bool ignoreVisibility
		{
			[Token(Token = "0x60003AF")]
			[Address(RVA = "0x1C6710", Offset = "0x1C5B10", VA = "0x101C6710")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60003B0")]
			[Address(RVA = "0x1C7D10", Offset = "0x1C7110", VA = "0x101C7D10")]
			set
			{
			}
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x06000417 RID: 1047 RVA: 0x00003900 File Offset: 0x00001B00
		// (set) Token: 0x06000418 RID: 1048 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700010D")]
		public TextureMappingOptions horizontalMapping
		{
			[Token(Token = "0x60003B1")]
			[Address(RVA = "0x1C6700", Offset = "0x1C5B00", VA = "0x101C6700")]
			get
			{
				return TextureMappingOptions.Character;
			}
			[Token(Token = "0x60003B2")]
			[Address(RVA = "0x1C7CD0", Offset = "0x1C70D0", VA = "0x101C7CD0")]
			set
			{
			}
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x06000419 RID: 1049 RVA: 0x00003918 File Offset: 0x00001B18
		// (set) Token: 0x0600041A RID: 1050 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700010E")]
		public TextureMappingOptions verticalMapping
		{
			[Token(Token = "0x60003B3")]
			[Address(RVA = "0x1A26A0", Offset = "0x1A1AA0", VA = "0x101A26A0")]
			get
			{
				return TextureMappingOptions.Character;
			}
			[Token(Token = "0x60003B4")]
			[Address(RVA = "0x1C87A0", Offset = "0x1C7BA0", VA = "0x101C87A0")]
			set
			{
			}
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x0600041B RID: 1051 RVA: 0x00003930 File Offset: 0x00001B30
		// (set) Token: 0x0600041C RID: 1052 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700010F")]
		public float mappingUvLineOffset
		{
			[Token(Token = "0x60003B5")]
			[Address(RVA = "0x1A2690", Offset = "0x1A1A90", VA = "0x101A2690")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x60003B6")]
			[Address(RVA = "0x1C80C0", Offset = "0x1C74C0", VA = "0x101C80C0")]
			set
			{
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x0600041D RID: 1053 RVA: 0x00003948 File Offset: 0x00001B48
		// (set) Token: 0x0600041E RID: 1054 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000110")]
		public TextRenderFlags renderMode
		{
			[Token(Token = "0x60003B7")]
			[Address(RVA = "0x1C6D80", Offset = "0x1C6180", VA = "0x101C6D80")]
			get
			{
				return TextRenderFlags.DontRender;
			}
			[Token(Token = "0x60003B8")]
			[Address(RVA = "0x1C84D0", Offset = "0x1C78D0", VA = "0x101C84D0")]
			set
			{
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x0600041F RID: 1055 RVA: 0x00003960 File Offset: 0x00001B60
		// (set) Token: 0x06000420 RID: 1056 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000111")]
		public VertexSortingOrder geometrySortingOrder
		{
			[Token(Token = "0x60003B9")]
			[Address(RVA = "0x1C66D0", Offset = "0x1C5AD0", VA = "0x101C66D0")]
			get
			{
				return VertexSortingOrder.Normal;
			}
			[Token(Token = "0x60003BA")]
			[Address(RVA = "0x1C7C30", Offset = "0x1C7030", VA = "0x101C7C30")]
			set
			{
			}
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000421 RID: 1057 RVA: 0x00003978 File Offset: 0x00001B78
		// (set) Token: 0x06000422 RID: 1058 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000112")]
		public bool isTextObjectScaleStatic
		{
			[Token(Token = "0x60003BB")]
			[Address(RVA = "0x1C6750", Offset = "0x1C5B50", VA = "0x101C6750")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60003BC")]
			[Address(RVA = "0x1C7E10", Offset = "0x1C7210", VA = "0x101C7E10")]
			set
			{
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000423 RID: 1059 RVA: 0x00003990 File Offset: 0x00001B90
		// (set) Token: 0x06000424 RID: 1060 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000113")]
		public bool vertexBufferAutoSizeReduction
		{
			[Token(Token = "0x60003BD")]
			[Address(RVA = "0x1C7110", Offset = "0x1C6510", VA = "0x101C7110")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60003BE")]
			[Address(RVA = "0x1C8730", Offset = "0x1C7B30", VA = "0x101C8730")]
			set
			{
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06000425 RID: 1061 RVA: 0x000039A8 File Offset: 0x00001BA8
		// (set) Token: 0x06000426 RID: 1062 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000114")]
		public int firstVisibleCharacter
		{
			[Token(Token = "0x60003BF")]
			[Address(RVA = "0x1C6600", Offset = "0x1C5A00", VA = "0x101C6600")]
			get
			{
				return 0;
			}
			[Token(Token = "0x60003C0")]
			[Address(RVA = "0x1C77C0", Offset = "0x1C6BC0", VA = "0x101C77C0")]
			set
			{
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x06000427 RID: 1063 RVA: 0x000039C0 File Offset: 0x00001BC0
		// (set) Token: 0x06000428 RID: 1064 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000115")]
		public int maxVisibleCharacters
		{
			[Token(Token = "0x60003C1")]
			[Address(RVA = "0x1C68A0", Offset = "0x1C5CA0", VA = "0x101C68A0")]
			get
			{
				return 0;
			}
			[Token(Token = "0x60003C2")]
			[Address(RVA = "0x1C81D0", Offset = "0x1C75D0", VA = "0x101C81D0")]
			set
			{
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x06000429 RID: 1065 RVA: 0x000039D8 File Offset: 0x00001BD8
		// (set) Token: 0x0600042A RID: 1066 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000116")]
		public int maxVisibleWords
		{
			[Token(Token = "0x60003C3")]
			[Address(RVA = "0x1C68C0", Offset = "0x1C5CC0", VA = "0x101C68C0")]
			get
			{
				return 0;
			}
			[Token(Token = "0x60003C4")]
			[Address(RVA = "0x1C8250", Offset = "0x1C7650", VA = "0x101C8250")]
			set
			{
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x0600042B RID: 1067 RVA: 0x000039F0 File Offset: 0x00001BF0
		// (set) Token: 0x0600042C RID: 1068 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000117")]
		public int maxVisibleLines
		{
			[Token(Token = "0x60003C5")]
			[Address(RVA = "0x1C68B0", Offset = "0x1C5CB0", VA = "0x101C68B0")]
			get
			{
				return 0;
			}
			[Token(Token = "0x60003C6")]
			[Address(RVA = "0x1C8210", Offset = "0x1C7610", VA = "0x101C8210")]
			set
			{
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x0600042D RID: 1069 RVA: 0x00003A08 File Offset: 0x00001C08
		// (set) Token: 0x0600042E RID: 1070 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000118")]
		public bool useMaxVisibleDescender
		{
			[Token(Token = "0x60003C7")]
			[Address(RVA = "0x1C7100", Offset = "0x1C6500", VA = "0x101C7100")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60003C8")]
			[Address(RVA = "0x1C86F0", Offset = "0x1C7AF0", VA = "0x101C86F0")]
			set
			{
			}
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x0600042F RID: 1071 RVA: 0x00003A20 File Offset: 0x00001C20
		// (set) Token: 0x06000430 RID: 1072 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000119")]
		public int pageToDisplay
		{
			[Token(Token = "0x60003C9")]
			[Address(RVA = "0x1C6AC0", Offset = "0x1C5EC0", VA = "0x101C6AC0")]
			get
			{
				return 0;
			}
			[Token(Token = "0x60003CA")]
			[Address(RVA = "0x1C83E0", Offset = "0x1C77E0", VA = "0x101C83E0")]
			set
			{
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06000431 RID: 1073 RVA: 0x00003A38 File Offset: 0x00001C38
		// (set) Token: 0x06000432 RID: 1074 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700011A")]
		public virtual Vector4 margin
		{
			[Token(Token = "0x60003CB")]
			[Address(RVA = "0x1C6870", Offset = "0x1C5C70", VA = "0x101C6870", Slot = "73")]
			get
			{
				return default(Vector4);
			}
			[Token(Token = "0x60003CC")]
			[Address(RVA = "0x1C8110", Offset = "0x1C7510", VA = "0x101C8110", Slot = "74")]
			set
			{
			}
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06000433 RID: 1075 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700011B")]
		public TMP_TextInfo textInfo
		{
			[Token(Token = "0x60003CD")]
			[Address(RVA = "0x1C6EF0", Offset = "0x1C62F0", VA = "0x101C6EF0")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x06000434 RID: 1076 RVA: 0x00003A50 File Offset: 0x00001C50
		// (set) Token: 0x06000435 RID: 1077 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700011C")]
		public bool havePropertiesChanged
		{
			[Token(Token = "0x60003CE")]
			[Address(RVA = "0x1C66E0", Offset = "0x1C5AE0", VA = "0x101C66E0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60003CF")]
			[Address(RVA = "0x1C7C60", Offset = "0x1C7060", VA = "0x101C7C60")]
			set
			{
			}
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x06000436 RID: 1078 RVA: 0x00003A68 File Offset: 0x00001C68
		// (set) Token: 0x06000437 RID: 1079 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700011D")]
		public bool isUsingLegacyAnimationComponent
		{
			[Token(Token = "0x60003D0")]
			[Address(RVA = "0x1C67A0", Offset = "0x1C5BA0", VA = "0x101C67A0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60003D1")]
			[Address(RVA = "0x1C7EA0", Offset = "0x1C72A0", VA = "0x101C7EA0")]
			set
			{
			}
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x06000438 RID: 1080 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700011E")]
		public new Transform transform
		{
			[Token(Token = "0x60003D2")]
			[Address(RVA = "0x1C7080", Offset = "0x1C6480", VA = "0x101C7080")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x06000439 RID: 1081 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700011F")]
		public new RectTransform rectTransform
		{
			[Token(Token = "0x60003D3")]
			[Address(RVA = "0x1C6D00", Offset = "0x1C6100", VA = "0x101C6D00")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x0600043A RID: 1082 RVA: 0x00003A80 File Offset: 0x00001C80
		// (set) Token: 0x0600043B RID: 1083 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000120")]
		public virtual bool autoSizeTextContainer
		{
			[Token(Token = "0x60003D4")]
			[Address(RVA = "0x1C6370", Offset = "0x1C5770", VA = "0x101C6370", Slot = "75")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60003D5")]
			[Address(RVA = "0x1C73E0", Offset = "0x1C67E0", VA = "0x101C73E0", Slot = "76")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x0600043C RID: 1084 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000121")]
		public virtual Mesh mesh
		{
			[Token(Token = "0x60003D6")]
			[Address(RVA = "0x1C68E0", Offset = "0x1C5CE0", VA = "0x101C68E0", Slot = "77")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x0600043D RID: 1085 RVA: 0x00003A98 File Offset: 0x00001C98
		// (set) Token: 0x0600043E RID: 1086 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000122")]
		public bool isVolumetricText
		{
			[Token(Token = "0x60003D7")]
			[Address(RVA = "0x1C67B0", Offset = "0x1C5BB0", VA = "0x101C67B0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60003D8")]
			[Address(RVA = "0x1C7EC0", Offset = "0x1C72C0", VA = "0x101C7EC0")]
			set
			{
			}
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x0600043F RID: 1087 RVA: 0x00003AB0 File Offset: 0x00001CB0
		[Token(Token = "0x17000123")]
		public Bounds bounds
		{
			[Token(Token = "0x60003D9")]
			[Address(RVA = "0x1C6380", Offset = "0x1C5780", VA = "0x101C6380")]
			get
			{
				return default(Bounds);
			}
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x06000440 RID: 1088 RVA: 0x00003AC8 File Offset: 0x00001CC8
		[Token(Token = "0x17000124")]
		public Bounds textBounds
		{
			[Token(Token = "0x60003DA")]
			[Address(RVA = "0x1C6EA0", Offset = "0x1C62A0", VA = "0x101C6EA0")]
			get
			{
				return default(Bounds);
			}
		}

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000441 RID: 1089 RVA: 0x00002050 File Offset: 0x00000250
		// (remove) Token: 0x06000442 RID: 1090 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x14000001")]
		public static event Func<int, string, TMP_FontAsset> OnFontAssetRequest
		{
			[Token(Token = "0x60003DB")]
			[Address(RVA = "0x1C6140", Offset = "0x1C5540", VA = "0x101C6140")]
			[CompilerGenerated]
			add
			{
			}
			[Token(Token = "0x60003DC")]
			[Address(RVA = "0x1C7140", Offset = "0x1C6540", VA = "0x101C7140")]
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06000443 RID: 1091 RVA: 0x00002050 File Offset: 0x00000250
		// (remove) Token: 0x06000444 RID: 1092 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x14000002")]
		public static event Func<int, string, TMP_SpriteAsset> OnSpriteAssetRequest
		{
			[Token(Token = "0x60003DD")]
			[Address(RVA = "0x1C6280", Offset = "0x1C5680", VA = "0x101C6280")]
			[CompilerGenerated]
			add
			{
			}
			[Token(Token = "0x60003DE")]
			[Address(RVA = "0x1C7280", Offset = "0x1C6680", VA = "0x101C7280")]
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x06000445 RID: 1093 RVA: 0x00002050 File Offset: 0x00000250
		// (remove) Token: 0x06000446 RID: 1094 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x14000003")]
		public virtual event Action<TMP_TextInfo> OnPreRenderText
		{
			[Token(Token = "0x60003DF")]
			[Address(RVA = "0x1C6200", Offset = "0x1C5600", VA = "0x101C6200", Slot = "78")]
			[CompilerGenerated]
			add
			{
			}
			[Token(Token = "0x60003E0")]
			[Address(RVA = "0x1C7200", Offset = "0x1C6600", VA = "0x101C7200", Slot = "79")]
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x06000447 RID: 1095 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000125")]
		protected TMP_SpriteAnimator spriteAnimator
		{
			[Token(Token = "0x60003E1")]
			[Address(RVA = "0x1C6DA0", Offset = "0x1C61A0", VA = "0x101C6DA0")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x06000448 RID: 1096 RVA: 0x00003AE0 File Offset: 0x00001CE0
		[Token(Token = "0x17000126")]
		public float flexibleHeight
		{
			[Token(Token = "0x60003E2")]
			[Address(RVA = "0x1C6610", Offset = "0x1C5A10", VA = "0x101C6610", Slot = "80")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x06000449 RID: 1097 RVA: 0x00003AF8 File Offset: 0x00001CF8
		[Token(Token = "0x17000127")]
		public float flexibleWidth
		{
			[Token(Token = "0x60003E3")]
			[Address(RVA = "0x1C6620", Offset = "0x1C5A20", VA = "0x101C6620", Slot = "81")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x0600044A RID: 1098 RVA: 0x00003B10 File Offset: 0x00001D10
		[Token(Token = "0x17000128")]
		public float minWidth
		{
			[Token(Token = "0x60003E4")]
			[Address(RVA = "0x1C6900", Offset = "0x1C5D00", VA = "0x101C6900", Slot = "82")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x0600044B RID: 1099 RVA: 0x00003B28 File Offset: 0x00001D28
		[Token(Token = "0x17000129")]
		public float minHeight
		{
			[Token(Token = "0x60003E5")]
			[Address(RVA = "0x1C68F0", Offset = "0x1C5CF0", VA = "0x101C68F0", Slot = "83")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x0600044C RID: 1100 RVA: 0x00003B40 File Offset: 0x00001D40
		[Token(Token = "0x1700012A")]
		public float maxWidth
		{
			[Token(Token = "0x60003E6")]
			[Address(RVA = "0x1C68D0", Offset = "0x1C5CD0", VA = "0x101C68D0")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x0600044D RID: 1101 RVA: 0x00003B58 File Offset: 0x00001D58
		[Token(Token = "0x1700012B")]
		public float maxHeight
		{
			[Token(Token = "0x60003E7")]
			[Address(RVA = "0x1C6890", Offset = "0x1C5C90", VA = "0x101C6890")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x0600044E RID: 1102 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700012C")]
		protected LayoutElement layoutElement
		{
			[Token(Token = "0x60003E8")]
			[Address(RVA = "0x1C67C0", Offset = "0x1C5BC0", VA = "0x101C67C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x0600044F RID: 1103 RVA: 0x00003B70 File Offset: 0x00001D70
		[Token(Token = "0x1700012D")]
		public virtual float preferredWidth
		{
			[Token(Token = "0x60003E9")]
			[Address(RVA = "0x1C6CD0", Offset = "0x1C60D0", VA = "0x101C6CD0", Slot = "84")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x06000450 RID: 1104 RVA: 0x00003B88 File Offset: 0x00001D88
		[Token(Token = "0x1700012E")]
		public virtual float preferredHeight
		{
			[Token(Token = "0x60003EA")]
			[Address(RVA = "0x1C6CA0", Offset = "0x1C60A0", VA = "0x101C6CA0", Slot = "85")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x06000451 RID: 1105 RVA: 0x00003BA0 File Offset: 0x00001DA0
		[Token(Token = "0x1700012F")]
		public virtual float renderedWidth
		{
			[Token(Token = "0x60003EB")]
			[Address(RVA = "0x1B5AF0", Offset = "0x1B4EF0", VA = "0x101B5AF0", Slot = "86")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x06000452 RID: 1106 RVA: 0x00003BB8 File Offset: 0x00001DB8
		[Token(Token = "0x17000130")]
		public virtual float renderedHeight
		{
			[Token(Token = "0x60003EC")]
			[Address(RVA = "0x1B5960", Offset = "0x1B4D60", VA = "0x101B5960", Slot = "87")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x06000453 RID: 1107 RVA: 0x00003BD0 File Offset: 0x00001DD0
		[Token(Token = "0x17000131")]
		public int layoutPriority
		{
			[Token(Token = "0x60003ED")]
			[Address(RVA = "0x1C6840", Offset = "0x1C5C40", VA = "0x101C6840", Slot = "88")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000454 RID: 1108 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003EE")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "89")]
		protected virtual void LoadFontAsset()
		{
		}

		// Token: 0x06000455 RID: 1109 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003EF")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "90")]
		protected virtual void SetSharedMaterial(Material mat)
		{
		}

		// Token: 0x06000456 RID: 1110 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60003F0")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "91")]
		protected virtual Material GetMaterial(Material mat)
		{
			return null;
		}

		// Token: 0x06000457 RID: 1111 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003F1")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "92")]
		protected virtual void SetFontBaseMaterial(Material mat)
		{
		}

		// Token: 0x06000458 RID: 1112 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60003F2")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "93")]
		protected virtual Material[] GetSharedMaterials()
		{
			return null;
		}

		// Token: 0x06000459 RID: 1113 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003F3")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "94")]
		protected virtual void SetSharedMaterials(Material[] materials)
		{
		}

		// Token: 0x0600045A RID: 1114 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60003F4")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "95")]
		protected virtual Material[] GetMaterials(Material[] mats)
		{
			return null;
		}

		// Token: 0x0600045B RID: 1115 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60003F5")]
		[Address(RVA = "0x1B0210", Offset = "0x1AF610", VA = "0x101B0210", Slot = "96")]
		protected virtual Material CreateMaterialInstance(Material source)
		{
			return null;
		}

		// Token: 0x0600045C RID: 1116 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003F6")]
		[Address(RVA = "0x1BE5F0", Offset = "0x1BD9F0", VA = "0x101BE5F0")]
		protected void SetVertexColorGradient(TMP_ColorGradient gradient)
		{
		}

		// Token: 0x0600045D RID: 1117 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003F7")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		protected void SetTextSortingOrder(VertexSortingOrder order)
		{
		}

		// Token: 0x0600045E RID: 1118 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003F8")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		protected void SetTextSortingOrder(int[] order)
		{
		}

		// Token: 0x0600045F RID: 1119 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003F9")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "97")]
		protected virtual void SetFaceColor(Color32 color)
		{
		}

		// Token: 0x06000460 RID: 1120 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003FA")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "98")]
		protected virtual void SetOutlineColor(Color32 color)
		{
		}

		// Token: 0x06000461 RID: 1121 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003FB")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "99")]
		protected virtual void SetOutlineThickness(float thickness)
		{
		}

		// Token: 0x06000462 RID: 1122 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003FC")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "100")]
		protected virtual void SetShaderDepth()
		{
		}

		// Token: 0x06000463 RID: 1123 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003FD")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "101")]
		protected virtual void SetCulling()
		{
		}

		// Token: 0x06000464 RID: 1124 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003FE")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "102")]
		internal virtual void UpdateCulling()
		{
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x00003BE8 File Offset: 0x00001DE8
		[Token(Token = "0x60003FF")]
		[Address(RVA = "0x1B4E30", Offset = "0x1B4230", VA = "0x101B4E30", Slot = "103")]
		protected virtual float GetPaddingForMaterial()
		{
			return 0f;
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x00003C00 File Offset: 0x00001E00
		[Token(Token = "0x6000400")]
		[Address(RVA = "0x1B4F60", Offset = "0x1B4360", VA = "0x101B4F60", Slot = "104")]
		protected virtual float GetPaddingForMaterial(Material mat)
		{
			return 0f;
		}

		// Token: 0x06000467 RID: 1127 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000401")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "105")]
		protected virtual Vector3[] GetTextContainerLocalCorners()
		{
			return null;
		}

		// Token: 0x06000468 RID: 1128 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000402")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "106")]
		public virtual void ForceMeshUpdate(bool ignoreActiveState = false, bool forceTextReparsing = false)
		{
		}

		// Token: 0x06000469 RID: 1129 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000403")]
		[Address(RVA = "0x1BDE00", Offset = "0x1BD200", VA = "0x101BDE00")]
		internal void SetTextInternal(string text)
		{
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000404")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "107")]
		public virtual void UpdateGeometry(Mesh mesh, int index)
		{
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000405")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "108")]
		public virtual void UpdateVertexData(TMP_VertexDataUpdateFlags flags)
		{
		}

		// Token: 0x0600046C RID: 1132 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000406")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "109")]
		public virtual void UpdateVertexData()
		{
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000407")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "110")]
		public virtual void SetVertices(Vector3[] vertices)
		{
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000408")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "111")]
		public virtual void UpdateMeshPadding()
		{
		}

		// Token: 0x0600046F RID: 1135 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000409")]
		[Address(RVA = "0x1B0300", Offset = "0x1AF700", VA = "0x101B0300", Slot = "47")]
		public override void CrossFadeColor(Color targetColor, float duration, bool ignoreTimeScale, bool useAlpha)
		{
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600040A")]
		[Address(RVA = "0x1B02A0", Offset = "0x1AF6A0", VA = "0x101B02A0", Slot = "49")]
		public override void CrossFadeAlpha(float alpha, float duration, bool ignoreTimeScale)
		{
		}

		// Token: 0x06000471 RID: 1137 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600040B")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "112")]
		protected virtual void InternalCrossFadeColor(Color targetColor, float duration, bool ignoreTimeScale, bool useAlpha)
		{
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600040C")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "113")]
		protected virtual void InternalCrossFadeAlpha(float alpha, float duration, bool ignoreTimeScale)
		{
		}

		// Token: 0x06000473 RID: 1139 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600040D")]
		[Address(RVA = "0x1B96C0", Offset = "0x1B8AC0", VA = "0x101B96C0")]
		protected void ParseInputText()
		{
		}

		// Token: 0x06000474 RID: 1140 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600040E")]
		[Address(RVA = "0x1B9AA0", Offset = "0x1B8EA0", VA = "0x101B9AA0")]
		private void PopulateTextBackingArray(string sourceText)
		{
		}

		// Token: 0x06000475 RID: 1141 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600040F")]
		[Address(RVA = "0x1B9AE0", Offset = "0x1B8EE0", VA = "0x101B9AE0")]
		private void PopulateTextBackingArray(string sourceText, int start, int length)
		{
		}

		// Token: 0x06000476 RID: 1142 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000410")]
		[Address(RVA = "0x1B97D0", Offset = "0x1B8BD0", VA = "0x101B97D0")]
		private void PopulateTextBackingArray(StringBuilder sourceText, int start, int length)
		{
		}

		// Token: 0x06000477 RID: 1143 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000411")]
		[Address(RVA = "0x1B9940", Offset = "0x1B8D40", VA = "0x101B9940")]
		private void PopulateTextBackingArray(char[] sourceText, int start, int length)
		{
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000412")]
		[Address(RVA = "0x1B9C30", Offset = "0x1B9030", VA = "0x101B9C30")]
		private void PopulateTextBackingArray(int[] sourceText, int start, int length)
		{
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000413")]
		[Address(RVA = "0x1B9D80", Offset = "0x1B9180", VA = "0x101B9D80")]
		private void PopulateTextProcessingArray()
		{
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000414")]
		[Address(RVA = "0x1BE510", Offset = "0x1BD910", VA = "0x101BE510")]
		public void SetText(string sourceText, bool syncTextInputBox = true)
		{
		}

		// Token: 0x0600047B RID: 1147 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000415")]
		[Address(RVA = "0x1BE040", Offset = "0x1BD440", VA = "0x101BE040")]
		public void SetText(string sourceText, float arg0)
		{
		}

		// Token: 0x0600047C RID: 1148 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000416")]
		[Address(RVA = "0x1BDFE0", Offset = "0x1BD3E0", VA = "0x101BDFE0")]
		public void SetText(string sourceText, float arg0, float arg1)
		{
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000417")]
		[Address(RVA = "0x1BE0A0", Offset = "0x1BD4A0", VA = "0x101BE0A0")]
		public void SetText(string sourceText, float arg0, float arg1, float arg2)
		{
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000418")]
		[Address(RVA = "0x1BDF70", Offset = "0x1BD370", VA = "0x101BDF70")]
		public void SetText(string sourceText, float arg0, float arg1, float arg2, float arg3)
		{
		}

		// Token: 0x0600047F RID: 1151 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000419")]
		[Address(RVA = "0x1BE580", Offset = "0x1BD980", VA = "0x101BE580")]
		public void SetText(string sourceText, float arg0, float arg1, float arg2, float arg3, float arg4)
		{
		}

		// Token: 0x06000480 RID: 1152 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600041A")]
		[Address(RVA = "0x1BDE90", Offset = "0x1BD290", VA = "0x101BDE90")]
		public void SetText(string sourceText, float arg0, float arg1, float arg2, float arg3, float arg4, float arg5)
		{
		}

		// Token: 0x06000481 RID: 1153 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600041B")]
		[Address(RVA = "0x1BDF00", Offset = "0x1BD300", VA = "0x101BDF00")]
		public void SetText(string sourceText, float arg0, float arg1, float arg2, float arg3, float arg4, float arg5, float arg6)
		{
		}

		// Token: 0x06000482 RID: 1154 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600041C")]
		[Address(RVA = "0x1BE100", Offset = "0x1BD500", VA = "0x101BE100")]
		public void SetText(string sourceText, float arg0, float arg1, float arg2, float arg3, float arg4, float arg5, float arg6, float arg7)
		{
		}

		// Token: 0x06000483 RID: 1155 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600041D")]
		[Address(RVA = "0x1BDE40", Offset = "0x1BD240", VA = "0x101BDE40")]
		public void SetText(StringBuilder sourceText)
		{
		}

		// Token: 0x06000484 RID: 1156 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600041E")]
		[Address(RVA = "0x1BE360", Offset = "0x1BD760", VA = "0x101BE360")]
		private void SetText(StringBuilder sourceText, int start, int length)
		{
		}

		// Token: 0x06000485 RID: 1157 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600041F")]
		[Address(RVA = "0x1BDC20", Offset = "0x1BD020", VA = "0x101BDC20")]
		public void SetText(char[] sourceText)
		{
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000420")]
		[Address(RVA = "0x1BDE80", Offset = "0x1BD280", VA = "0x101BDE80")]
		public void SetText(char[] sourceText, int start, int length)
		{
		}

		// Token: 0x06000487 RID: 1159 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000421")]
		[Address(RVA = "0x1BDC20", Offset = "0x1BD020", VA = "0x101BDC20")]
		public void SetCharArray(char[] sourceText)
		{
		}

		// Token: 0x06000488 RID: 1160 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000422")]
		[Address(RVA = "0x1BDC60", Offset = "0x1BD060", VA = "0x101BDC60")]
		public void SetCharArray(char[] sourceText, int start, int length)
		{
		}

		// Token: 0x06000489 RID: 1161 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000423")]
		[Address(RVA = "0x1B5CF0", Offset = "0x1B50F0", VA = "0x101B5CF0")]
		private TMP_Style GetStyle(int hashCode)
		{
			return null;
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x00003C18 File Offset: 0x00001E18
		[Token(Token = "0x6000424")]
		[Address(RVA = "0x1BAF10", Offset = "0x1BA310", VA = "0x101BAF10")]
		private bool ReplaceOpeningStyleTag(ref TMP_Text.TextBackingContainer sourceText, int srcIndex, out int srcOffset, ref TMP_Text.UnicodeChar[] charBuffer, ref int writeIndex)
		{
			return default(bool);
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x00003C30 File Offset: 0x00001E30
		[Token(Token = "0x6000425")]
		[Address(RVA = "0x1BB350", Offset = "0x1BA750", VA = "0x101BB350")]
		private bool ReplaceOpeningStyleTag(ref int[] sourceText, int srcIndex, out int srcOffset, ref TMP_Text.UnicodeChar[] charBuffer, ref int writeIndex)
		{
			return default(bool);
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000426")]
		[Address(RVA = "0x1BABB0", Offset = "0x1B9FB0", VA = "0x101BABB0")]
		private void ReplaceClosingStyleTag(ref TMP_Text.TextBackingContainer sourceText, int srcIndex, ref TMP_Text.UnicodeChar[] charBuffer, ref int writeIndex)
		{
		}

		// Token: 0x0600048D RID: 1165 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000427")]
		[Address(RVA = "0x1BA850", Offset = "0x1B9C50", VA = "0x101BA850")]
		private void ReplaceClosingStyleTag(ref int[] sourceText, int srcIndex, ref TMP_Text.UnicodeChar[] charBuffer, ref int writeIndex)
		{
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x00003C48 File Offset: 0x00001E48
		[Token(Token = "0x6000428")]
		[Address(RVA = "0x1B8D30", Offset = "0x1B8130", VA = "0x101B8D30")]
		private bool InsertOpeningStyleTag(TMP_Style style, int srcIndex, ref TMP_Text.UnicodeChar[] charBuffer, ref int writeIndex)
		{
			return default(bool);
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000429")]
		[Address(RVA = "0x1B80F0", Offset = "0x1B74F0", VA = "0x101B80F0")]
		private void InsertClosingStyleTag(ref TMP_Text.UnicodeChar[] charBuffer, ref int writeIndex)
		{
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x00003C60 File Offset: 0x00001E60
		[Token(Token = "0x600042A")]
		[Address(RVA = "0x1B4CA0", Offset = "0x1B40A0", VA = "0x101B4CA0")]
		private int GetMarkupTagHashCode(int[] tagDefinition, int readIndex)
		{
			return 0;
		}

		// Token: 0x06000491 RID: 1169 RVA: 0x00003C78 File Offset: 0x00001E78
		[Token(Token = "0x600042B")]
		[Address(RVA = "0x1B4D70", Offset = "0x1B4170", VA = "0x101B4D70")]
		private int GetMarkupTagHashCode(TMP_Text.TextBackingContainer tagDefinition, int readIndex)
		{
			return 0;
		}

		// Token: 0x06000492 RID: 1170 RVA: 0x00003C90 File Offset: 0x00001E90
		[Token(Token = "0x600042C")]
		[Address(RVA = "0x1B5B30", Offset = "0x1B4F30", VA = "0x101B5B30")]
		private int GetStyleHashCode(ref int[] text, int index, out int closeIndex)
		{
			return 0;
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x00003CA8 File Offset: 0x00001EA8
		[Token(Token = "0x600042D")]
		[Address(RVA = "0x1B5C20", Offset = "0x1B5020", VA = "0x101B5C20")]
		private int GetStyleHashCode(ref TMP_Text.TextBackingContainer text, int index, out int closeIndex)
		{
			return 0;
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600042E")]
		[Address(RVA = "0x279670", Offset = "0x278A70", VA = "0x10279670")]
		private void ResizeInternalArray<T>(ref T[] array)
		{
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600042F")]
		[Address(RVA = "0x279610", Offset = "0x278A10", VA = "0x10279610")]
		private void ResizeInternalArray<T>(ref T[] array, int size)
		{
		}

		// Token: 0x06000496 RID: 1174 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000430")]
		[Address(RVA = "0x1AC500", Offset = "0x1AB900", VA = "0x101AC500")]
		private void AddFloatToInternalTextBackingArray(float value, int padding, int precision, ref int writeIndex)
		{
		}

		// Token: 0x06000497 RID: 1175 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000431")]
		[Address(RVA = "0x1AC9A0", Offset = "0x1ABDA0", VA = "0x101AC9A0")]
		private void AddIntegerToInternalTextBackingArray(double number, int padding, ref int writeIndex)
		{
		}

		// Token: 0x06000498 RID: 1176 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000432")]
		[Address(RVA = "0x1B9080", Offset = "0x1B8480", VA = "0x101B9080")]
		private string InternalTextBackingArrayToString()
		{
			return null;
		}

		// Token: 0x06000499 RID: 1177 RVA: 0x00003CC0 File Offset: 0x00001EC0
		[Token(Token = "0x6000433")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "114")]
		internal virtual int SetArraySizes(TMP_Text.UnicodeChar[] unicodeChars)
		{
			return 0;
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x00003CD8 File Offset: 0x00001ED8
		[Token(Token = "0x6000434")]
		[Address(RVA = "0x1B53D0", Offset = "0x1B47D0", VA = "0x101B53D0")]
		public Vector2 GetPreferredValues()
		{
			return default(Vector2);
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x00003CF0 File Offset: 0x00001EF0
		[Token(Token = "0x6000435")]
		[Address(RVA = "0x1B5590", Offset = "0x1B4990", VA = "0x101B5590")]
		public Vector2 GetPreferredValues(float width, float height)
		{
			return default(Vector2);
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x00003D08 File Offset: 0x00001F08
		[Token(Token = "0x6000436")]
		[Address(RVA = "0x1B5450", Offset = "0x1B4850", VA = "0x101B5450")]
		public Vector2 GetPreferredValues(string text)
		{
			return default(Vector2);
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x00003D20 File Offset: 0x00001F20
		[Token(Token = "0x6000437")]
		[Address(RVA = "0x1B5640", Offset = "0x1B4A40", VA = "0x101B5640")]
		public Vector2 GetPreferredValues(string text, float width, float height)
		{
			return default(Vector2);
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x00003D38 File Offset: 0x00001F38
		[Token(Token = "0x6000438")]
		[Address(RVA = "0x1B57E0", Offset = "0x1B4BE0", VA = "0x101B57E0")]
		protected float GetPreferredWidth()
		{
			return 0f;
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x00003D50 File Offset: 0x00001F50
		[Token(Token = "0x6000439")]
		[Address(RVA = "0x1B5750", Offset = "0x1B4B50", VA = "0x101B5750")]
		private float GetPreferredWidth(Vector2 margin)
		{
			return 0f;
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x00003D68 File Offset: 0x00001F68
		[Token(Token = "0x600043A")]
		[Address(RVA = "0x1B5120", Offset = "0x1B4520", VA = "0x101B5120")]
		protected float GetPreferredHeight()
		{
			return 0f;
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x00003D80 File Offset: 0x00001F80
		[Token(Token = "0x600043B")]
		[Address(RVA = "0x1B5310", Offset = "0x1B4710", VA = "0x101B5310")]
		private float GetPreferredHeight(Vector2 margin)
		{
			return 0f;
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x00003D98 File Offset: 0x00001F98
		[Token(Token = "0x600043C")]
		[Address(RVA = "0x1B5A30", Offset = "0x1B4E30", VA = "0x101B5A30")]
		public Vector2 GetRenderedValues()
		{
			return default(Vector2);
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x00003DB0 File Offset: 0x00001FB0
		[Token(Token = "0x600043D")]
		[Address(RVA = "0x1B5980", Offset = "0x1B4D80", VA = "0x101B5980")]
		public Vector2 GetRenderedValues(bool onlyVisibleCharacters)
		{
			return default(Vector2);
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x00003DC8 File Offset: 0x00001FC8
		[Token(Token = "0x600043E")]
		[Address(RVA = "0x1B5AF0", Offset = "0x1B4EF0", VA = "0x101B5AF0")]
		private float GetRenderedWidth()
		{
			return 0f;
		}

		// Token: 0x060004A5 RID: 1189 RVA: 0x00003DE0 File Offset: 0x00001FE0
		[Token(Token = "0x600043F")]
		[Address(RVA = "0x1B5AD0", Offset = "0x1B4ED0", VA = "0x101B5AD0")]
		protected float GetRenderedWidth(bool onlyVisibleCharacters)
		{
			return 0f;
		}

		// Token: 0x060004A6 RID: 1190 RVA: 0x00003DF8 File Offset: 0x00001FF8
		[Token(Token = "0x6000440")]
		[Address(RVA = "0x1B5960", Offset = "0x1B4D60", VA = "0x101B5960")]
		private float GetRenderedHeight()
		{
			return 0f;
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x00003E10 File Offset: 0x00002010
		[Token(Token = "0x6000441")]
		[Address(RVA = "0x1B5940", Offset = "0x1B4D40", VA = "0x101B5940")]
		protected float GetRenderedHeight(bool onlyVisibleCharacters)
		{
			return 0f;
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x00003E28 File Offset: 0x00002028
		[Token(Token = "0x6000442")]
		[Address(RVA = "0x1AD030", Offset = "0x1AC430", VA = "0x101AD030", Slot = "115")]
		protected virtual Vector2 CalculatePreferredValues(ref float fontSize, Vector2 marginSize, bool isTextAutoSizingEnabled, bool isWordWrappingEnabled)
		{
			return default(Vector2);
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x00003E40 File Offset: 0x00002040
		[Token(Token = "0x6000443")]
		[Address(RVA = "0x1B4990", Offset = "0x1B3D90", VA = "0x101B4990", Slot = "116")]
		protected virtual Bounds GetCompoundBounds()
		{
			return default(Bounds);
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x00003E58 File Offset: 0x00002058
		[Token(Token = "0x6000444")]
		[Address(RVA = "0x1B4960", Offset = "0x1B3D60", VA = "0x101B4960", Slot = "117")]
		internal virtual Rect GetCanvasSpaceClippingRect()
		{
			return default(Rect);
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x00003E70 File Offset: 0x00002070
		[Token(Token = "0x6000445")]
		[Address(RVA = "0x1B61E0", Offset = "0x1B55E0", VA = "0x101B61E0")]
		protected Bounds GetTextBounds()
		{
			return default(Bounds);
		}

		// Token: 0x060004AC RID: 1196 RVA: 0x00003E88 File Offset: 0x00002088
		[Token(Token = "0x6000446")]
		[Address(RVA = "0x1B5DE0", Offset = "0x1B51E0", VA = "0x101B5DE0")]
		protected Bounds GetTextBounds(bool onlyVisibleCharacters)
		{
			return default(Bounds);
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000447")]
		[Address(RVA = "0x1ACAB0", Offset = "0x1ABEB0", VA = "0x101ACAB0")]
		protected void AdjustLineOffset(int startIndex, int endIndex, float offset)
		{
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000448")]
		[Address(RVA = "0x1BB800", Offset = "0x1BAC00", VA = "0x101BB800")]
		protected void ResizeLineExtents(int size)
		{
		}

		// Token: 0x060004AF RID: 1199 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000449")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "118")]
		public virtual TMP_TextInfo GetTextInfo(string text)
		{
			return null;
		}

		// Token: 0x060004B0 RID: 1200 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600044A")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "119")]
		public virtual void ComputeMarginSize()
		{
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600044B")]
		[Address(RVA = "0x1B8430", Offset = "0x1B7830", VA = "0x101B8430")]
		protected void InsertNewLine(int i, float baseScale, float currentElementScale, float currentEmScale, float glyphAdjustment, float boldSpacingAdjustment, float characterSpacingAdjustment, float width, float lineGap, ref bool isMaxVisibleDescenderSet, ref float maxVisibleDescender)
		{
		}

		// Token: 0x060004B2 RID: 1202 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600044C")]
		[Address(RVA = "0x1BD800", Offset = "0x1BCC00", VA = "0x101BD800")]
		protected void SaveWordWrappingState(ref WordWrapState state, int index, int count)
		{
		}

		// Token: 0x060004B3 RID: 1203 RVA: 0x00003EA0 File Offset: 0x000020A0
		[Token(Token = "0x600044D")]
		[Address(RVA = "0x1BB9E0", Offset = "0x1BADE0", VA = "0x101BB9E0")]
		protected int RestoreWordWrappingState(ref WordWrapState state)
		{
			return 0;
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600044E")]
		[Address(RVA = "0x1BBE20", Offset = "0x1BB220", VA = "0x101BBE20", Slot = "120")]
		protected virtual void SaveGlyphVertexInfo(float padding, float style_padding, Color32 vertexColor)
		{
		}

		// Token: 0x060004B5 RID: 1205 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600044F")]
		[Address(RVA = "0x1BCE40", Offset = "0x1BC240", VA = "0x101BCE40", Slot = "121")]
		protected virtual void SaveSpriteVertexInfo(Color32 vertexColor)
		{
		}

		// Token: 0x060004B6 RID: 1206 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000450")]
		[Address(RVA = "0x1B20B0", Offset = "0x1B14B0", VA = "0x101B20B0", Slot = "122")]
		protected virtual void FillCharacterVertexBuffers(int i, int index_X4)
		{
		}

		// Token: 0x060004B7 RID: 1207 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000451")]
		[Address(RVA = "0x1B2BA0", Offset = "0x1B1FA0", VA = "0x101B2BA0", Slot = "123")]
		protected virtual void FillCharacterVertexBuffers(int i, int index_X4, bool isVolumetric)
		{
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000452")]
		[Address(RVA = "0x1B3DD0", Offset = "0x1B31D0", VA = "0x101B3DD0", Slot = "124")]
		protected virtual void FillSpriteVertexBuffers(int i, int index_X4)
		{
		}

		// Token: 0x060004B9 RID: 1209 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000453")]
		[Address(RVA = "0x1B0A00", Offset = "0x1AFE00", VA = "0x101B0A00", Slot = "125")]
		protected virtual void DrawUnderlineMesh(Vector3 start, Vector3 end, ref int index, float startScale, float endScale, float maxScale, float sdfScale, Color32 underlineColor)
		{
		}

		// Token: 0x060004BA RID: 1210 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000454")]
		[Address(RVA = "0x1B0370", Offset = "0x1AF770", VA = "0x101B0370", Slot = "126")]
		protected virtual void DrawTextHighlight(Vector3 start, Vector3 end, ref int index, Color32 highlightColor)
		{
		}

		// Token: 0x060004BB RID: 1211 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000455")]
		[Address(RVA = "0x1B9200", Offset = "0x1B8600", VA = "0x101B9200")]
		protected void LoadDefaultSettings()
		{
		}

		// Token: 0x060004BC RID: 1212 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000456")]
		[Address(RVA = "0x1B5B10", Offset = "0x1B4F10", VA = "0x101B5B10")]
		protected void GetSpecialCharacters(TMP_FontAsset fontAsset)
		{
		}

		// Token: 0x060004BD RID: 1213 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000457")]
		[Address(RVA = "0x1B49B0", Offset = "0x1B3DB0", VA = "0x101B49B0")]
		protected void GetEllipsisSpecialCharacter(TMP_FontAsset fontAsset)
		{
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000458")]
		[Address(RVA = "0x1B7290", Offset = "0x1B6690", VA = "0x101B7290")]
		protected void GetUnderlineSpecialCharacter(TMP_FontAsset fontAsset)
		{
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000459")]
		[Address(RVA = "0x1BB7A0", Offset = "0x1BABA0", VA = "0x101BB7A0")]
		protected void ReplaceTagWithCharacter(int[] chars, int insertionIndex, int tagLength, char c)
		{
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600045A")]
		[Address(RVA = "0x1B4C10", Offset = "0x1B4010", VA = "0x101B4C10")]
		protected TMP_FontAsset GetFontAssetForWeight(int fontWeight)
		{
			return null;
		}

		// Token: 0x060004C1 RID: 1217 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600045B")]
		[Address(RVA = "0x1B65B0", Offset = "0x1B59B0", VA = "0x101B65B0")]
		internal TMP_TextElement GetTextElement(uint unicode, TMP_FontAsset fontAsset, FontStyles fontStyle, FontWeight fontWeight, out bool isUsingAlternativeTypeface)
		{
			return null;
		}

		// Token: 0x060004C2 RID: 1218 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600045C")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "127")]
		protected virtual void SetActiveSubMeshes(bool state)
		{
		}

		// Token: 0x060004C3 RID: 1219 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600045D")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "128")]
		protected virtual void DestroySubMeshObjects()
		{
		}

		// Token: 0x060004C4 RID: 1220 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600045E")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "129")]
		public virtual void ClearMesh()
		{
		}

		// Token: 0x060004C5 RID: 1221 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600045F")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "130")]
		public virtual void ClearMesh(bool uploadGeometry)
		{
		}

		// Token: 0x060004C6 RID: 1222 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000460")]
		[Address(RVA = "0x1B5050", Offset = "0x1B4450", VA = "0x101B5050", Slot = "131")]
		public virtual string GetParsedText()
		{
			return null;
		}

		// Token: 0x060004C7 RID: 1223 RVA: 0x00003EB8 File Offset: 0x000020B8
		[Token(Token = "0x6000461")]
		[Address(RVA = "0x1B9120", Offset = "0x1B8520", VA = "0x101B9120")]
		internal bool IsSelfOrLinkedAncestor(TMP_Text targetTextComponent)
		{
			return default(bool);
		}

		// Token: 0x060004C8 RID: 1224 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000462")]
		[Address(RVA = "0x1BA740", Offset = "0x1B9B40", VA = "0x101BA740")]
		internal void ReleaseLinkedTextComponent(TMP_Text targetTextComponent)
		{
		}

		// Token: 0x060004C9 RID: 1225 RVA: 0x00003ED0 File Offset: 0x000020D0
		[Token(Token = "0x6000463")]
		[Address(RVA = "0x1B95F0", Offset = "0x1B89F0", VA = "0x101B95F0")]
		protected Vector2 PackUV(float x, float y, float scale)
		{
			return default(Vector2);
		}

		// Token: 0x060004CA RID: 1226 RVA: 0x00003EE8 File Offset: 0x000020E8
		[Token(Token = "0x6000464")]
		[Address(RVA = "0x1B9660", Offset = "0x1B8A60", VA = "0x101B9660")]
		protected float PackUV(float x, float y)
		{
			return 0f;
		}

		// Token: 0x060004CB RID: 1227 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000465")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "132")]
		internal virtual void InternalUpdate()
		{
		}

		// Token: 0x060004CC RID: 1228 RVA: 0x00003F00 File Offset: 0x00002100
		[Token(Token = "0x6000466")]
		[Address(RVA = "0x1B7FE0", Offset = "0x1B73E0", VA = "0x101B7FE0")]
		protected int HexToInt(char hex)
		{
			return 0;
		}

		// Token: 0x060004CD RID: 1229 RVA: 0x00003F18 File Offset: 0x00002118
		[Token(Token = "0x6000467")]
		[Address(RVA = "0x1B6C10", Offset = "0x1B6010", VA = "0x101B6C10")]
		protected int GetUTF16(string text, int i)
		{
			return 0;
		}

		// Token: 0x060004CE RID: 1230 RVA: 0x00003F30 File Offset: 0x00002130
		[Token(Token = "0x6000468")]
		[Address(RVA = "0x1B6A70", Offset = "0x1B5E70", VA = "0x101B6A70")]
		protected int GetUTF16(int[] text, int i)
		{
			return 0;
		}

		// Token: 0x060004CF RID: 1231 RVA: 0x00003F48 File Offset: 0x00002148
		[Token(Token = "0x6000469")]
		[Address(RVA = "0x1B6A70", Offset = "0x1B5E70", VA = "0x101B6A70")]
		internal int GetUTF16(uint[] text, int i)
		{
			return 0;
		}

		// Token: 0x060004D0 RID: 1232 RVA: 0x00003F60 File Offset: 0x00002160
		[Token(Token = "0x600046A")]
		[Address(RVA = "0x1B6B50", Offset = "0x1B5F50", VA = "0x101B6B50")]
		protected int GetUTF16(StringBuilder text, int i)
		{
			return 0;
		}

		// Token: 0x060004D1 RID: 1233 RVA: 0x00003F78 File Offset: 0x00002178
		[Token(Token = "0x600046B")]
		[Address(RVA = "0x1B69C0", Offset = "0x1B5DC0", VA = "0x101B69C0")]
		private int GetUTF16(TMP_Text.TextBackingContainer text, int i)
		{
			return 0;
		}

		// Token: 0x060004D2 RID: 1234 RVA: 0x00003F90 File Offset: 0x00002190
		[Token(Token = "0x600046C")]
		[Address(RVA = "0x1B6E80", Offset = "0x1B6280", VA = "0x101B6E80")]
		protected int GetUTF32(string text, int i)
		{
			return 0;
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x00003FA8 File Offset: 0x000021A8
		[Token(Token = "0x600046D")]
		[Address(RVA = "0x1B6CD0", Offset = "0x1B60D0", VA = "0x101B6CD0")]
		protected int GetUTF32(int[] text, int i)
		{
			return 0;
		}

		// Token: 0x060004D4 RID: 1236 RVA: 0x00003FC0 File Offset: 0x000021C0
		[Token(Token = "0x600046E")]
		[Address(RVA = "0x1B6CD0", Offset = "0x1B60D0", VA = "0x101B6CD0")]
		internal int GetUTF32(uint[] text, int i)
		{
			return 0;
		}

		// Token: 0x060004D5 RID: 1237 RVA: 0x00003FD8 File Offset: 0x000021D8
		[Token(Token = "0x600046F")]
		[Address(RVA = "0x1B7130", Offset = "0x1B6530", VA = "0x101B7130")]
		protected int GetUTF32(StringBuilder text, int i)
		{
			return 0;
		}

		// Token: 0x060004D6 RID: 1238 RVA: 0x00003FF0 File Offset: 0x000021F0
		[Token(Token = "0x6000470")]
		[Address(RVA = "0x1B6FE0", Offset = "0x1B63E0", VA = "0x101B6FE0")]
		private int GetUTF32(TMP_Text.TextBackingContainer text, int i)
		{
			return 0;
		}

		// Token: 0x060004D7 RID: 1239 RVA: 0x00004008 File Offset: 0x00002208
		[Token(Token = "0x6000471")]
		[Address(RVA = "0x1B73A0", Offset = "0x1B67A0", VA = "0x101B73A0")]
		protected Color32 HexCharsToColor(char[] hexChars, int tagCount)
		{
			return default(Color32);
		}

		// Token: 0x060004D8 RID: 1240 RVA: 0x00004020 File Offset: 0x00002220
		[Token(Token = "0x6000472")]
		[Address(RVA = "0x1B7C60", Offset = "0x1B7060", VA = "0x101B7C60")]
		protected Color32 HexCharsToColor(char[] hexChars, int startIndex, int length)
		{
			return default(Color32);
		}

		// Token: 0x060004D9 RID: 1241 RVA: 0x00004038 File Offset: 0x00002238
		[Token(Token = "0x6000473")]
		[Address(RVA = "0x1B48C0", Offset = "0x1B3CC0", VA = "0x101B48C0")]
		private int GetAttributeParameters(char[] chars, int startIndex, int length, ref float[] parameters)
		{
			return 0;
		}

		// Token: 0x060004DA RID: 1242 RVA: 0x00004050 File Offset: 0x00002250
		[Token(Token = "0x6000474")]
		[Address(RVA = "0x1B0020", Offset = "0x1AF420", VA = "0x101B0020")]
		protected float ConvertToFloat(char[] chars, int startIndex, int length)
		{
			return 0f;
		}

		// Token: 0x060004DB RID: 1243 RVA: 0x00004068 File Offset: 0x00002268
		[Token(Token = "0x6000475")]
		[Address(RVA = "0x1B0050", Offset = "0x1AF450", VA = "0x101B0050")]
		protected float ConvertToFloat(char[] chars, int startIndex, int length, out int lastIndex)
		{
			return 0f;
		}

		// Token: 0x060004DC RID: 1244 RVA: 0x00004080 File Offset: 0x00002280
		[Token(Token = "0x6000476")]
		[Address(RVA = "0x1BE6A0", Offset = "0x1BDAA0", VA = "0x101BE6A0")]
		internal bool ValidateHtmlTag(TMP_Text.UnicodeChar[] chars, int startIndex, out int endIndex)
		{
			return default(bool);
		}

		// Token: 0x060004DD RID: 1245 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000477")]
		[Address(RVA = "0x1C5710", Offset = "0x1C4B10", VA = "0x101C5710")]
		protected TMP_Text()
		{
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000478")]
		[Address(RVA = "0x1C53D0", Offset = "0x1C47D0", VA = "0x101C53D0")]
		static TMP_Text()
		{
		}

		// Token: 0x040003C5 RID: 965
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x4000344")]
		[SerializeField]
		[Attribute(Name = "TextAreaAttribute", RVA = "0xC6D0", Offset = "0xBAD0")]
		protected string m_text;

		// Token: 0x040003C6 RID: 966
		[FieldOffset(Offset = "0x74")]
		[Token(Token = "0x4000345")]
		private bool m_IsTextBackingStringDirty;

		// Token: 0x040003C7 RID: 967
		[FieldOffset(Offset = "0x78")]
		[Token(Token = "0x4000346")]
		[SerializeField]
		protected ITextPreprocessor m_TextPreprocessor;

		// Token: 0x040003C8 RID: 968
		[FieldOffset(Offset = "0x7C")]
		[Token(Token = "0x4000347")]
		[SerializeField]
		protected bool m_isRightToLeft;

		// Token: 0x040003C9 RID: 969
		[FieldOffset(Offset = "0x80")]
		[Token(Token = "0x4000348")]
		[SerializeField]
		protected TMP_FontAsset m_fontAsset;

		// Token: 0x040003CA RID: 970
		[FieldOffset(Offset = "0x84")]
		[Token(Token = "0x4000349")]
		protected TMP_FontAsset m_currentFontAsset;

		// Token: 0x040003CB RID: 971
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x400034A")]
		protected bool m_isSDFShader;

		// Token: 0x040003CC RID: 972
		[FieldOffset(Offset = "0x8C")]
		[Token(Token = "0x400034B")]
		[SerializeField]
		protected Material m_sharedMaterial;

		// Token: 0x040003CD RID: 973
		[FieldOffset(Offset = "0x90")]
		[Token(Token = "0x400034C")]
		protected Material m_currentMaterial;

		// Token: 0x040003CE RID: 974
		[Token(Token = "0x400034D")]
		protected static MaterialReference[] m_materialReferences;

		// Token: 0x040003CF RID: 975
		[Token(Token = "0x400034E")]
		protected static Dictionary<int, int> m_materialReferenceIndexLookup;

		// Token: 0x040003D0 RID: 976
		[Token(Token = "0x400034F")]
		protected static TMP_TextProcessingStack<MaterialReference> m_materialReferenceStack;

		// Token: 0x040003D1 RID: 977
		[FieldOffset(Offset = "0x94")]
		[Token(Token = "0x4000350")]
		protected int m_currentMaterialIndex;

		// Token: 0x040003D2 RID: 978
		[FieldOffset(Offset = "0x98")]
		[Token(Token = "0x4000351")]
		[SerializeField]
		protected Material[] m_fontSharedMaterials;

		// Token: 0x040003D3 RID: 979
		[FieldOffset(Offset = "0x9C")]
		[Token(Token = "0x4000352")]
		[SerializeField]
		protected Material m_fontMaterial;

		// Token: 0x040003D4 RID: 980
		[FieldOffset(Offset = "0xA0")]
		[Token(Token = "0x4000353")]
		[SerializeField]
		protected Material[] m_fontMaterials;

		// Token: 0x040003D5 RID: 981
		[FieldOffset(Offset = "0xA4")]
		[Token(Token = "0x4000354")]
		protected bool m_isMaterialDirty;

		// Token: 0x040003D6 RID: 982
		[FieldOffset(Offset = "0xA8")]
		[Token(Token = "0x4000355")]
		[SerializeField]
		protected Color32 m_fontColor32;

		// Token: 0x040003D7 RID: 983
		[FieldOffset(Offset = "0xAC")]
		[Token(Token = "0x4000356")]
		[SerializeField]
		protected Color m_fontColor;

		// Token: 0x040003D8 RID: 984
		[Token(Token = "0x4000357")]
		protected static Color32 s_colorWhite;

		// Token: 0x040003D9 RID: 985
		[FieldOffset(Offset = "0xBC")]
		[Token(Token = "0x4000358")]
		protected Color32 m_underlineColor;

		// Token: 0x040003DA RID: 986
		[FieldOffset(Offset = "0xC0")]
		[Token(Token = "0x4000359")]
		protected Color32 m_strikethroughColor;

		// Token: 0x040003DB RID: 987
		[FieldOffset(Offset = "0xC4")]
		[Token(Token = "0x400035A")]
		[SerializeField]
		protected bool m_enableVertexGradient;

		// Token: 0x040003DC RID: 988
		[FieldOffset(Offset = "0xC8")]
		[Token(Token = "0x400035B")]
		[SerializeField]
		protected ColorMode m_colorMode;

		// Token: 0x040003DD RID: 989
		[FieldOffset(Offset = "0xCC")]
		[Token(Token = "0x400035C")]
		[SerializeField]
		protected VertexGradient m_fontColorGradient;

		// Token: 0x040003DE RID: 990
		[FieldOffset(Offset = "0x10C")]
		[Token(Token = "0x400035D")]
		[SerializeField]
		protected TMP_ColorGradient m_fontColorGradientPreset;

		// Token: 0x040003DF RID: 991
		[FieldOffset(Offset = "0x110")]
		[Token(Token = "0x400035E")]
		[SerializeField]
		protected TMP_SpriteAsset m_spriteAsset;

		// Token: 0x040003E0 RID: 992
		[FieldOffset(Offset = "0x114")]
		[Token(Token = "0x400035F")]
		[SerializeField]
		protected bool m_tintAllSprites;

		// Token: 0x040003E1 RID: 993
		[FieldOffset(Offset = "0x115")]
		[Token(Token = "0x4000360")]
		protected bool m_tintSprite;

		// Token: 0x040003E2 RID: 994
		[FieldOffset(Offset = "0x118")]
		[Token(Token = "0x4000361")]
		protected Color32 m_spriteColor;

		// Token: 0x040003E3 RID: 995
		[FieldOffset(Offset = "0x11C")]
		[Token(Token = "0x4000362")]
		[SerializeField]
		protected TMP_StyleSheet m_StyleSheet;

		// Token: 0x040003E4 RID: 996
		[FieldOffset(Offset = "0x120")]
		[Token(Token = "0x4000363")]
		internal TMP_Style m_TextStyle;

		// Token: 0x040003E5 RID: 997
		[FieldOffset(Offset = "0x124")]
		[Token(Token = "0x4000364")]
		[SerializeField]
		protected int m_TextStyleHashCode;

		// Token: 0x040003E6 RID: 998
		[FieldOffset(Offset = "0x128")]
		[Token(Token = "0x4000365")]
		[SerializeField]
		protected bool m_overrideHtmlColors;

		// Token: 0x040003E7 RID: 999
		[FieldOffset(Offset = "0x12C")]
		[Token(Token = "0x4000366")]
		[SerializeField]
		protected Color32 m_faceColor;

		// Token: 0x040003E8 RID: 1000
		[FieldOffset(Offset = "0x130")]
		[Token(Token = "0x4000367")]
		protected Color32 m_outlineColor;

		// Token: 0x040003E9 RID: 1001
		[FieldOffset(Offset = "0x134")]
		[Token(Token = "0x4000368")]
		protected float m_outlineWidth;

		// Token: 0x040003EA RID: 1002
		[FieldOffset(Offset = "0x138")]
		[Token(Token = "0x4000369")]
		[SerializeField]
		protected float m_fontSize;

		// Token: 0x040003EB RID: 1003
		[FieldOffset(Offset = "0x13C")]
		[Token(Token = "0x400036A")]
		protected float m_currentFontSize;

		// Token: 0x040003EC RID: 1004
		[FieldOffset(Offset = "0x140")]
		[Token(Token = "0x400036B")]
		[SerializeField]
		protected float m_fontSizeBase;

		// Token: 0x040003ED RID: 1005
		[FieldOffset(Offset = "0x144")]
		[Token(Token = "0x400036C")]
		protected TMP_TextProcessingStack<float> m_sizeStack;

		// Token: 0x040003EE RID: 1006
		[FieldOffset(Offset = "0x15C")]
		[Token(Token = "0x400036D")]
		[SerializeField]
		protected FontWeight m_fontWeight;

		// Token: 0x040003EF RID: 1007
		[FieldOffset(Offset = "0x160")]
		[Token(Token = "0x400036E")]
		protected FontWeight m_FontWeightInternal;

		// Token: 0x040003F0 RID: 1008
		[FieldOffset(Offset = "0x164")]
		[Token(Token = "0x400036F")]
		protected TMP_TextProcessingStack<FontWeight> m_FontWeightStack;

		// Token: 0x040003F1 RID: 1009
		[FieldOffset(Offset = "0x17C")]
		[Token(Token = "0x4000370")]
		[SerializeField]
		protected bool m_enableAutoSizing;

		// Token: 0x040003F2 RID: 1010
		[FieldOffset(Offset = "0x180")]
		[Token(Token = "0x4000371")]
		protected float m_maxFontSize;

		// Token: 0x040003F3 RID: 1011
		[FieldOffset(Offset = "0x184")]
		[Token(Token = "0x4000372")]
		protected float m_minFontSize;

		// Token: 0x040003F4 RID: 1012
		[FieldOffset(Offset = "0x188")]
		[Token(Token = "0x4000373")]
		protected int m_AutoSizeIterationCount;

		// Token: 0x040003F5 RID: 1013
		[FieldOffset(Offset = "0x18C")]
		[Token(Token = "0x4000374")]
		protected int m_AutoSizeMaxIterationCount;

		// Token: 0x040003F6 RID: 1014
		[FieldOffset(Offset = "0x190")]
		[Token(Token = "0x4000375")]
		protected bool m_IsAutoSizePointSizeSet;

		// Token: 0x040003F7 RID: 1015
		[FieldOffset(Offset = "0x194")]
		[Token(Token = "0x4000376")]
		[SerializeField]
		protected float m_fontSizeMin;

		// Token: 0x040003F8 RID: 1016
		[FieldOffset(Offset = "0x198")]
		[Token(Token = "0x4000377")]
		[SerializeField]
		protected float m_fontSizeMax;

		// Token: 0x040003F9 RID: 1017
		[FieldOffset(Offset = "0x19C")]
		[Token(Token = "0x4000378")]
		[SerializeField]
		protected FontStyles m_fontStyle;

		// Token: 0x040003FA RID: 1018
		[FieldOffset(Offset = "0x1A0")]
		[Token(Token = "0x4000379")]
		protected FontStyles m_FontStyleInternal;

		// Token: 0x040003FB RID: 1019
		[FieldOffset(Offset = "0x1A4")]
		[Token(Token = "0x400037A")]
		protected TMP_FontStyleStack m_fontStyleStack;

		// Token: 0x040003FC RID: 1020
		[FieldOffset(Offset = "0x1AE")]
		[Token(Token = "0x400037B")]
		protected bool m_isUsingBold;

		// Token: 0x040003FD RID: 1021
		[FieldOffset(Offset = "0x1B0")]
		[Token(Token = "0x400037C")]
		[SerializeField]
		protected HorizontalAlignmentOptions m_HorizontalAlignment;

		// Token: 0x040003FE RID: 1022
		[FieldOffset(Offset = "0x1B4")]
		[Token(Token = "0x400037D")]
		[SerializeField]
		protected VerticalAlignmentOptions m_VerticalAlignment;

		// Token: 0x040003FF RID: 1023
		[FieldOffset(Offset = "0x1B8")]
		[Token(Token = "0x400037E")]
		[SerializeField]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x142A0", Offset = "0x136A0")]
		protected TextAlignmentOptions m_textAlignment;

		// Token: 0x04000400 RID: 1024
		[FieldOffset(Offset = "0x1BC")]
		[Token(Token = "0x400037F")]
		protected HorizontalAlignmentOptions m_lineJustification;

		// Token: 0x04000401 RID: 1025
		[FieldOffset(Offset = "0x1C0")]
		[Token(Token = "0x4000380")]
		protected TMP_TextProcessingStack<HorizontalAlignmentOptions> m_lineJustificationStack;

		// Token: 0x04000402 RID: 1026
		[FieldOffset(Offset = "0x1D8")]
		[Token(Token = "0x4000381")]
		protected Vector3[] m_textContainerLocalCorners;

		// Token: 0x04000403 RID: 1027
		[FieldOffset(Offset = "0x1DC")]
		[Token(Token = "0x4000382")]
		[SerializeField]
		protected float m_characterSpacing;

		// Token: 0x04000404 RID: 1028
		[FieldOffset(Offset = "0x1E0")]
		[Token(Token = "0x4000383")]
		protected float m_cSpacing;

		// Token: 0x04000405 RID: 1029
		[FieldOffset(Offset = "0x1E4")]
		[Token(Token = "0x4000384")]
		protected float m_monoSpacing;

		// Token: 0x04000406 RID: 1030
		[FieldOffset(Offset = "0x1E8")]
		[Token(Token = "0x4000385")]
		[SerializeField]
		protected float m_wordSpacing;

		// Token: 0x04000407 RID: 1031
		[FieldOffset(Offset = "0x1EC")]
		[Token(Token = "0x4000386")]
		[SerializeField]
		protected float m_lineSpacing;

		// Token: 0x04000408 RID: 1032
		[FieldOffset(Offset = "0x1F0")]
		[Token(Token = "0x4000387")]
		protected float m_lineSpacingDelta;

		// Token: 0x04000409 RID: 1033
		[FieldOffset(Offset = "0x1F4")]
		[Token(Token = "0x4000388")]
		protected float m_lineHeight;

		// Token: 0x0400040A RID: 1034
		[FieldOffset(Offset = "0x1F8")]
		[Token(Token = "0x4000389")]
		protected bool m_IsDrivenLineSpacing;

		// Token: 0x0400040B RID: 1035
		[FieldOffset(Offset = "0x1FC")]
		[Token(Token = "0x400038A")]
		[SerializeField]
		protected float m_lineSpacingMax;

		// Token: 0x0400040C RID: 1036
		[FieldOffset(Offset = "0x200")]
		[Token(Token = "0x400038B")]
		[SerializeField]
		protected float m_paragraphSpacing;

		// Token: 0x0400040D RID: 1037
		[FieldOffset(Offset = "0x204")]
		[Token(Token = "0x400038C")]
		[SerializeField]
		protected float m_charWidthMaxAdj;

		// Token: 0x0400040E RID: 1038
		[FieldOffset(Offset = "0x208")]
		[Token(Token = "0x400038D")]
		protected float m_charWidthAdjDelta;

		// Token: 0x0400040F RID: 1039
		[FieldOffset(Offset = "0x20C")]
		[Token(Token = "0x400038E")]
		[SerializeField]
		protected bool m_enableWordWrapping;

		// Token: 0x04000410 RID: 1040
		[FieldOffset(Offset = "0x20D")]
		[Token(Token = "0x400038F")]
		protected bool m_isCharacterWrappingEnabled;

		// Token: 0x04000411 RID: 1041
		[FieldOffset(Offset = "0x20E")]
		[Token(Token = "0x4000390")]
		protected bool m_isNonBreakingSpace;

		// Token: 0x04000412 RID: 1042
		[FieldOffset(Offset = "0x20F")]
		[Token(Token = "0x4000391")]
		protected bool m_isIgnoringAlignment;

		// Token: 0x04000413 RID: 1043
		[FieldOffset(Offset = "0x210")]
		[Token(Token = "0x4000392")]
		[SerializeField]
		protected float m_wordWrappingRatios;

		// Token: 0x04000414 RID: 1044
		[FieldOffset(Offset = "0x214")]
		[Token(Token = "0x4000393")]
		[SerializeField]
		protected TextOverflowModes m_overflowMode;

		// Token: 0x04000415 RID: 1045
		[FieldOffset(Offset = "0x218")]
		[Token(Token = "0x4000394")]
		protected int m_firstOverflowCharacterIndex;

		// Token: 0x04000416 RID: 1046
		[FieldOffset(Offset = "0x21C")]
		[Token(Token = "0x4000395")]
		[SerializeField]
		protected TMP_Text m_linkedTextComponent;

		// Token: 0x04000417 RID: 1047
		[FieldOffset(Offset = "0x220")]
		[Token(Token = "0x4000396")]
		[SerializeField]
		internal TMP_Text parentLinkedComponent;

		// Token: 0x04000418 RID: 1048
		[FieldOffset(Offset = "0x224")]
		[Token(Token = "0x4000397")]
		protected bool m_isTextTruncated;

		// Token: 0x04000419 RID: 1049
		[FieldOffset(Offset = "0x225")]
		[Token(Token = "0x4000398")]
		[SerializeField]
		protected bool m_enableKerning;

		// Token: 0x0400041A RID: 1050
		[FieldOffset(Offset = "0x228")]
		[Token(Token = "0x4000399")]
		protected float m_GlyphHorizontalAdvanceAdjustment;

		// Token: 0x0400041B RID: 1051
		[FieldOffset(Offset = "0x22C")]
		[Token(Token = "0x400039A")]
		[SerializeField]
		protected bool m_enableExtraPadding;

		// Token: 0x0400041C RID: 1052
		[FieldOffset(Offset = "0x22D")]
		[Token(Token = "0x400039B")]
		[SerializeField]
		protected bool checkPaddingRequired;

		// Token: 0x0400041D RID: 1053
		[FieldOffset(Offset = "0x22E")]
		[Token(Token = "0x400039C")]
		[SerializeField]
		protected bool m_isRichText;

		// Token: 0x0400041E RID: 1054
		[FieldOffset(Offset = "0x22F")]
		[Token(Token = "0x400039D")]
		[SerializeField]
		protected bool m_parseCtrlCharacters;

		// Token: 0x0400041F RID: 1055
		[FieldOffset(Offset = "0x230")]
		[Token(Token = "0x400039E")]
		protected bool m_isOverlay;

		// Token: 0x04000420 RID: 1056
		[FieldOffset(Offset = "0x231")]
		[Token(Token = "0x400039F")]
		[SerializeField]
		protected bool m_isOrthographic;

		// Token: 0x04000421 RID: 1057
		[FieldOffset(Offset = "0x232")]
		[Token(Token = "0x40003A0")]
		[SerializeField]
		protected bool m_isCullingEnabled;

		// Token: 0x04000422 RID: 1058
		[FieldOffset(Offset = "0x233")]
		[Token(Token = "0x40003A1")]
		protected bool m_isMaskingEnabled;

		// Token: 0x04000423 RID: 1059
		[FieldOffset(Offset = "0x234")]
		[Token(Token = "0x40003A2")]
		protected bool isMaskUpdateRequired;

		// Token: 0x04000424 RID: 1060
		[FieldOffset(Offset = "0x235")]
		[Token(Token = "0x40003A3")]
		protected bool m_ignoreCulling;

		// Token: 0x04000425 RID: 1061
		[FieldOffset(Offset = "0x238")]
		[Token(Token = "0x40003A4")]
		[SerializeField]
		protected TextureMappingOptions m_horizontalMapping;

		// Token: 0x04000426 RID: 1062
		[FieldOffset(Offset = "0x23C")]
		[Token(Token = "0x40003A5")]
		[SerializeField]
		protected TextureMappingOptions m_verticalMapping;

		// Token: 0x04000427 RID: 1063
		[FieldOffset(Offset = "0x240")]
		[Token(Token = "0x40003A6")]
		[SerializeField]
		protected float m_uvLineOffset;

		// Token: 0x04000428 RID: 1064
		[FieldOffset(Offset = "0x244")]
		[Token(Token = "0x40003A7")]
		protected TextRenderFlags m_renderMode;

		// Token: 0x04000429 RID: 1065
		[FieldOffset(Offset = "0x248")]
		[Token(Token = "0x40003A8")]
		[SerializeField]
		protected VertexSortingOrder m_geometrySortingOrder;

		// Token: 0x0400042A RID: 1066
		[FieldOffset(Offset = "0x24C")]
		[Token(Token = "0x40003A9")]
		[SerializeField]
		protected bool m_IsTextObjectScaleStatic;

		// Token: 0x0400042B RID: 1067
		[FieldOffset(Offset = "0x24D")]
		[Token(Token = "0x40003AA")]
		[SerializeField]
		protected bool m_VertexBufferAutoSizeReduction;

		// Token: 0x0400042C RID: 1068
		[FieldOffset(Offset = "0x250")]
		[Token(Token = "0x40003AB")]
		protected int m_firstVisibleCharacter;

		// Token: 0x0400042D RID: 1069
		[FieldOffset(Offset = "0x254")]
		[Token(Token = "0x40003AC")]
		protected int m_maxVisibleCharacters;

		// Token: 0x0400042E RID: 1070
		[FieldOffset(Offset = "0x258")]
		[Token(Token = "0x40003AD")]
		protected int m_maxVisibleWords;

		// Token: 0x0400042F RID: 1071
		[FieldOffset(Offset = "0x25C")]
		[Token(Token = "0x40003AE")]
		protected int m_maxVisibleLines;

		// Token: 0x04000430 RID: 1072
		[FieldOffset(Offset = "0x260")]
		[Token(Token = "0x40003AF")]
		[SerializeField]
		protected bool m_useMaxVisibleDescender;

		// Token: 0x04000431 RID: 1073
		[FieldOffset(Offset = "0x264")]
		[Token(Token = "0x40003B0")]
		[SerializeField]
		protected int m_pageToDisplay;

		// Token: 0x04000432 RID: 1074
		[FieldOffset(Offset = "0x268")]
		[Token(Token = "0x40003B1")]
		protected bool m_isNewPage;

		// Token: 0x04000433 RID: 1075
		[FieldOffset(Offset = "0x26C")]
		[Token(Token = "0x40003B2")]
		[SerializeField]
		protected Vector4 m_margin;

		// Token: 0x04000434 RID: 1076
		[FieldOffset(Offset = "0x27C")]
		[Token(Token = "0x40003B3")]
		protected float m_marginLeft;

		// Token: 0x04000435 RID: 1077
		[FieldOffset(Offset = "0x280")]
		[Token(Token = "0x40003B4")]
		protected float m_marginRight;

		// Token: 0x04000436 RID: 1078
		[FieldOffset(Offset = "0x284")]
		[Token(Token = "0x40003B5")]
		protected float m_marginWidth;

		// Token: 0x04000437 RID: 1079
		[FieldOffset(Offset = "0x288")]
		[Token(Token = "0x40003B6")]
		protected float m_marginHeight;

		// Token: 0x04000438 RID: 1080
		[FieldOffset(Offset = "0x28C")]
		[Token(Token = "0x40003B7")]
		protected float m_width;

		// Token: 0x04000439 RID: 1081
		[FieldOffset(Offset = "0x290")]
		[Token(Token = "0x40003B8")]
		protected TMP_TextInfo m_textInfo;

		// Token: 0x0400043A RID: 1082
		[FieldOffset(Offset = "0x294")]
		[Token(Token = "0x40003B9")]
		protected bool m_havePropertiesChanged;

		// Token: 0x0400043B RID: 1083
		[FieldOffset(Offset = "0x295")]
		[Token(Token = "0x40003BA")]
		[SerializeField]
		protected bool m_isUsingLegacyAnimationComponent;

		// Token: 0x0400043C RID: 1084
		[FieldOffset(Offset = "0x298")]
		[Token(Token = "0x40003BB")]
		protected Transform m_transform;

		// Token: 0x0400043D RID: 1085
		[FieldOffset(Offset = "0x29C")]
		[Token(Token = "0x40003BC")]
		protected RectTransform m_rectTransform;

		// Token: 0x0400043E RID: 1086
		[FieldOffset(Offset = "0x2A0")]
		[Token(Token = "0x40003BD")]
		protected Vector2 m_PreviousRectTransformSize;

		// Token: 0x0400043F RID: 1087
		[FieldOffset(Offset = "0x2A8")]
		[Token(Token = "0x40003BE")]
		protected Vector2 m_PreviousPivotPosition;

		// Token: 0x04000440 RID: 1088
		[FieldOffset(Offset = "0x2B0")]
		[Token(Token = "0x40003BF")]
		[CompilerGenerated]
		private bool <autoSizeTextContainer>k__BackingField;

		// Token: 0x04000441 RID: 1089
		[FieldOffset(Offset = "0x2B1")]
		[Token(Token = "0x40003C0")]
		protected bool m_autoSizeTextContainer;

		// Token: 0x04000442 RID: 1090
		[FieldOffset(Offset = "0x2B4")]
		[Token(Token = "0x40003C1")]
		protected Mesh m_mesh;

		// Token: 0x04000443 RID: 1091
		[FieldOffset(Offset = "0x2B8")]
		[Token(Token = "0x40003C2")]
		[SerializeField]
		protected bool m_isVolumetricText;

		// Token: 0x04000444 RID: 1092
		[Token(Token = "0x40003C3")]
		[CompilerGenerated]
		private static Func<int, string, TMP_FontAsset> OnFontAssetRequest;

		// Token: 0x04000445 RID: 1093
		[Token(Token = "0x40003C4")]
		[CompilerGenerated]
		private static Func<int, string, TMP_SpriteAsset> OnSpriteAssetRequest;

		// Token: 0x04000446 RID: 1094
		[FieldOffset(Offset = "0x2BC")]
		[Token(Token = "0x40003C5")]
		[CompilerGenerated]
		private Action<TMP_TextInfo> OnPreRenderText;

		// Token: 0x04000447 RID: 1095
		[FieldOffset(Offset = "0x2C0")]
		[Token(Token = "0x40003C6")]
		protected TMP_SpriteAnimator m_spriteAnimator;

		// Token: 0x04000448 RID: 1096
		[FieldOffset(Offset = "0x2C4")]
		[Token(Token = "0x40003C7")]
		protected float m_flexibleHeight;

		// Token: 0x04000449 RID: 1097
		[FieldOffset(Offset = "0x2C8")]
		[Token(Token = "0x40003C8")]
		protected float m_flexibleWidth;

		// Token: 0x0400044A RID: 1098
		[FieldOffset(Offset = "0x2CC")]
		[Token(Token = "0x40003C9")]
		protected float m_minWidth;

		// Token: 0x0400044B RID: 1099
		[FieldOffset(Offset = "0x2D0")]
		[Token(Token = "0x40003CA")]
		protected float m_minHeight;

		// Token: 0x0400044C RID: 1100
		[FieldOffset(Offset = "0x2D4")]
		[Token(Token = "0x40003CB")]
		protected float m_maxWidth;

		// Token: 0x0400044D RID: 1101
		[FieldOffset(Offset = "0x2D8")]
		[Token(Token = "0x40003CC")]
		protected float m_maxHeight;

		// Token: 0x0400044E RID: 1102
		[FieldOffset(Offset = "0x2DC")]
		[Token(Token = "0x40003CD")]
		protected LayoutElement m_LayoutElement;

		// Token: 0x0400044F RID: 1103
		[FieldOffset(Offset = "0x2E0")]
		[Token(Token = "0x40003CE")]
		protected float m_preferredWidth;

		// Token: 0x04000450 RID: 1104
		[FieldOffset(Offset = "0x2E4")]
		[Token(Token = "0x40003CF")]
		protected float m_renderedWidth;

		// Token: 0x04000451 RID: 1105
		[FieldOffset(Offset = "0x2E8")]
		[Token(Token = "0x40003D0")]
		protected bool m_isPreferredWidthDirty;

		// Token: 0x04000452 RID: 1106
		[FieldOffset(Offset = "0x2EC")]
		[Token(Token = "0x40003D1")]
		protected float m_preferredHeight;

		// Token: 0x04000453 RID: 1107
		[FieldOffset(Offset = "0x2F0")]
		[Token(Token = "0x40003D2")]
		protected float m_renderedHeight;

		// Token: 0x04000454 RID: 1108
		[FieldOffset(Offset = "0x2F4")]
		[Token(Token = "0x40003D3")]
		protected bool m_isPreferredHeightDirty;

		// Token: 0x04000455 RID: 1109
		[FieldOffset(Offset = "0x2F5")]
		[Token(Token = "0x40003D4")]
		protected bool m_isCalculatingPreferredValues;

		// Token: 0x04000456 RID: 1110
		[FieldOffset(Offset = "0x2F8")]
		[Token(Token = "0x40003D5")]
		protected int m_layoutPriority;

		// Token: 0x04000457 RID: 1111
		[FieldOffset(Offset = "0x2FC")]
		[Token(Token = "0x40003D6")]
		protected bool m_isLayoutDirty;

		// Token: 0x04000458 RID: 1112
		[FieldOffset(Offset = "0x2FD")]
		[Token(Token = "0x40003D7")]
		protected bool m_isAwake;

		// Token: 0x04000459 RID: 1113
		[FieldOffset(Offset = "0x2FE")]
		[Token(Token = "0x40003D8")]
		internal bool m_isWaitingOnResourceLoad;

		// Token: 0x0400045A RID: 1114
		[FieldOffset(Offset = "0x300")]
		[Token(Token = "0x40003D9")]
		internal TMP_Text.TextInputSources m_inputSource;

		// Token: 0x0400045B RID: 1115
		[FieldOffset(Offset = "0x304")]
		[Token(Token = "0x40003DA")]
		protected float m_fontScaleMultiplier;

		// Token: 0x0400045C RID: 1116
		[Token(Token = "0x40003DB")]
		private static char[] m_htmlTag;

		// Token: 0x0400045D RID: 1117
		[Token(Token = "0x40003DC")]
		private static RichTextTagAttribute[] m_xmlAttribute;

		// Token: 0x0400045E RID: 1118
		[Token(Token = "0x40003DD")]
		private static float[] m_attributeParameterValues;

		// Token: 0x0400045F RID: 1119
		[FieldOffset(Offset = "0x308")]
		[Token(Token = "0x40003DE")]
		protected float tag_LineIndent;

		// Token: 0x04000460 RID: 1120
		[FieldOffset(Offset = "0x30C")]
		[Token(Token = "0x40003DF")]
		protected float tag_Indent;

		// Token: 0x04000461 RID: 1121
		[FieldOffset(Offset = "0x310")]
		[Token(Token = "0x40003E0")]
		protected TMP_TextProcessingStack<float> m_indentStack;

		// Token: 0x04000462 RID: 1122
		[FieldOffset(Offset = "0x328")]
		[Token(Token = "0x40003E1")]
		protected bool tag_NoParsing;

		// Token: 0x04000463 RID: 1123
		[FieldOffset(Offset = "0x329")]
		[Token(Token = "0x40003E2")]
		protected bool m_isParsingText;

		// Token: 0x04000464 RID: 1124
		[FieldOffset(Offset = "0x32C")]
		[Token(Token = "0x40003E3")]
		protected Matrix4x4 m_FXMatrix;

		// Token: 0x04000465 RID: 1125
		[FieldOffset(Offset = "0x36C")]
		[Token(Token = "0x40003E4")]
		protected bool m_isFXMatrixSet;

		// Token: 0x04000466 RID: 1126
		[FieldOffset(Offset = "0x370")]
		[Token(Token = "0x40003E5")]
		internal TMP_Text.UnicodeChar[] m_TextProcessingArray;

		// Token: 0x04000467 RID: 1127
		[FieldOffset(Offset = "0x374")]
		[Token(Token = "0x40003E6")]
		internal int m_InternalTextProcessingArraySize;

		// Token: 0x04000468 RID: 1128
		[FieldOffset(Offset = "0x378")]
		[Token(Token = "0x40003E7")]
		private TMP_CharacterInfo[] m_internalCharacterInfo;

		// Token: 0x04000469 RID: 1129
		[FieldOffset(Offset = "0x37C")]
		[Token(Token = "0x40003E8")]
		protected int m_totalCharacterCount;

		// Token: 0x0400046A RID: 1130
		[Token(Token = "0x40003E9")]
		protected static WordWrapState m_SavedWordWrapState;

		// Token: 0x0400046B RID: 1131
		[Token(Token = "0x40003EA")]
		protected static WordWrapState m_SavedLineState;

		// Token: 0x0400046C RID: 1132
		[Token(Token = "0x40003EB")]
		protected static WordWrapState m_SavedEllipsisState;

		// Token: 0x0400046D RID: 1133
		[Token(Token = "0x40003EC")]
		protected static WordWrapState m_SavedLastValidState;

		// Token: 0x0400046E RID: 1134
		[Token(Token = "0x40003ED")]
		protected static WordWrapState m_SavedSoftLineBreakState;

		// Token: 0x0400046F RID: 1135
		[Token(Token = "0x40003EE")]
		internal static TMP_TextProcessingStack<WordWrapState> m_EllipsisInsertionCandidateStack;

		// Token: 0x04000470 RID: 1136
		[FieldOffset(Offset = "0x380")]
		[Token(Token = "0x40003EF")]
		protected int m_characterCount;

		// Token: 0x04000471 RID: 1137
		[FieldOffset(Offset = "0x384")]
		[Token(Token = "0x40003F0")]
		protected int m_firstCharacterOfLine;

		// Token: 0x04000472 RID: 1138
		[FieldOffset(Offset = "0x388")]
		[Token(Token = "0x40003F1")]
		protected int m_firstVisibleCharacterOfLine;

		// Token: 0x04000473 RID: 1139
		[FieldOffset(Offset = "0x38C")]
		[Token(Token = "0x40003F2")]
		protected int m_lastCharacterOfLine;

		// Token: 0x04000474 RID: 1140
		[FieldOffset(Offset = "0x390")]
		[Token(Token = "0x40003F3")]
		protected int m_lastVisibleCharacterOfLine;

		// Token: 0x04000475 RID: 1141
		[FieldOffset(Offset = "0x394")]
		[Token(Token = "0x40003F4")]
		protected int m_lineNumber;

		// Token: 0x04000476 RID: 1142
		[FieldOffset(Offset = "0x398")]
		[Token(Token = "0x40003F5")]
		protected int m_lineVisibleCharacterCount;

		// Token: 0x04000477 RID: 1143
		[FieldOffset(Offset = "0x39C")]
		[Token(Token = "0x40003F6")]
		protected int m_pageNumber;

		// Token: 0x04000478 RID: 1144
		[FieldOffset(Offset = "0x3A0")]
		[Token(Token = "0x40003F7")]
		protected float m_PageAscender;

		// Token: 0x04000479 RID: 1145
		[FieldOffset(Offset = "0x3A4")]
		[Token(Token = "0x40003F8")]
		protected float m_maxTextAscender;

		// Token: 0x0400047A RID: 1146
		[FieldOffset(Offset = "0x3A8")]
		[Token(Token = "0x40003F9")]
		protected float m_maxCapHeight;

		// Token: 0x0400047B RID: 1147
		[FieldOffset(Offset = "0x3AC")]
		[Token(Token = "0x40003FA")]
		protected float m_ElementAscender;

		// Token: 0x0400047C RID: 1148
		[FieldOffset(Offset = "0x3B0")]
		[Token(Token = "0x40003FB")]
		protected float m_ElementDescender;

		// Token: 0x0400047D RID: 1149
		[FieldOffset(Offset = "0x3B4")]
		[Token(Token = "0x40003FC")]
		protected float m_maxLineAscender;

		// Token: 0x0400047E RID: 1150
		[FieldOffset(Offset = "0x3B8")]
		[Token(Token = "0x40003FD")]
		protected float m_maxLineDescender;

		// Token: 0x0400047F RID: 1151
		[FieldOffset(Offset = "0x3BC")]
		[Token(Token = "0x40003FE")]
		protected float m_startOfLineAscender;

		// Token: 0x04000480 RID: 1152
		[FieldOffset(Offset = "0x3C0")]
		[Token(Token = "0x40003FF")]
		protected float m_startOfLineDescender;

		// Token: 0x04000481 RID: 1153
		[FieldOffset(Offset = "0x3C4")]
		[Token(Token = "0x4000400")]
		protected float m_lineOffset;

		// Token: 0x04000482 RID: 1154
		[FieldOffset(Offset = "0x3C8")]
		[Token(Token = "0x4000401")]
		protected Extents m_meshExtents;

		// Token: 0x04000483 RID: 1155
		[FieldOffset(Offset = "0x3D8")]
		[Token(Token = "0x4000402")]
		protected Color32 m_htmlColor;

		// Token: 0x04000484 RID: 1156
		[FieldOffset(Offset = "0x3DC")]
		[Token(Token = "0x4000403")]
		protected TMP_TextProcessingStack<Color32> m_colorStack;

		// Token: 0x04000485 RID: 1157
		[FieldOffset(Offset = "0x3F4")]
		[Token(Token = "0x4000404")]
		protected TMP_TextProcessingStack<Color32> m_underlineColorStack;

		// Token: 0x04000486 RID: 1158
		[FieldOffset(Offset = "0x40C")]
		[Token(Token = "0x4000405")]
		protected TMP_TextProcessingStack<Color32> m_strikethroughColorStack;

		// Token: 0x04000487 RID: 1159
		[FieldOffset(Offset = "0x424")]
		[Token(Token = "0x4000406")]
		protected TMP_TextProcessingStack<HighlightState> m_HighlightStateStack;

		// Token: 0x04000488 RID: 1160
		[FieldOffset(Offset = "0x44C")]
		[Token(Token = "0x4000407")]
		protected TMP_ColorGradient m_colorGradientPreset;

		// Token: 0x04000489 RID: 1161
		[FieldOffset(Offset = "0x450")]
		[Token(Token = "0x4000408")]
		protected TMP_TextProcessingStack<TMP_ColorGradient> m_colorGradientStack;

		// Token: 0x0400048A RID: 1162
		[FieldOffset(Offset = "0x468")]
		[Token(Token = "0x4000409")]
		protected bool m_colorGradientPresetIsTinted;

		// Token: 0x0400048B RID: 1163
		[FieldOffset(Offset = "0x46C")]
		[Token(Token = "0x400040A")]
		protected float m_tabSpacing;

		// Token: 0x0400048C RID: 1164
		[FieldOffset(Offset = "0x470")]
		[Token(Token = "0x400040B")]
		protected float m_spacing;

		// Token: 0x0400048D RID: 1165
		[FieldOffset(Offset = "0x474")]
		[Token(Token = "0x400040C")]
		protected TMP_TextProcessingStack<int>[] m_TextStyleStacks;

		// Token: 0x0400048E RID: 1166
		[FieldOffset(Offset = "0x478")]
		[Token(Token = "0x400040D")]
		protected int m_TextStyleStackDepth;

		// Token: 0x0400048F RID: 1167
		[FieldOffset(Offset = "0x47C")]
		[Token(Token = "0x400040E")]
		protected TMP_TextProcessingStack<int> m_ItalicAngleStack;

		// Token: 0x04000490 RID: 1168
		[FieldOffset(Offset = "0x494")]
		[Token(Token = "0x400040F")]
		protected int m_ItalicAngle;

		// Token: 0x04000491 RID: 1169
		[FieldOffset(Offset = "0x498")]
		[Token(Token = "0x4000410")]
		protected TMP_TextProcessingStack<int> m_actionStack;

		// Token: 0x04000492 RID: 1170
		[FieldOffset(Offset = "0x4B0")]
		[Token(Token = "0x4000411")]
		protected float m_padding;

		// Token: 0x04000493 RID: 1171
		[FieldOffset(Offset = "0x4B4")]
		[Token(Token = "0x4000412")]
		protected float m_baselineOffset;

		// Token: 0x04000494 RID: 1172
		[FieldOffset(Offset = "0x4B8")]
		[Token(Token = "0x4000413")]
		protected TMP_TextProcessingStack<float> m_baselineOffsetStack;

		// Token: 0x04000495 RID: 1173
		[FieldOffset(Offset = "0x4D0")]
		[Token(Token = "0x4000414")]
		protected float m_xAdvance;

		// Token: 0x04000496 RID: 1174
		[FieldOffset(Offset = "0x4D4")]
		[Token(Token = "0x4000415")]
		protected TMP_TextElementType m_textElementType;

		// Token: 0x04000497 RID: 1175
		[FieldOffset(Offset = "0x4D8")]
		[Token(Token = "0x4000416")]
		protected TMP_TextElement m_cached_TextElement;

		// Token: 0x04000498 RID: 1176
		[FieldOffset(Offset = "0x4DC")]
		[Token(Token = "0x4000417")]
		protected TMP_Text.SpecialCharacter m_Ellipsis;

		// Token: 0x04000499 RID: 1177
		[FieldOffset(Offset = "0x4EC")]
		[Token(Token = "0x4000418")]
		protected TMP_Text.SpecialCharacter m_Underline;

		// Token: 0x0400049A RID: 1178
		[FieldOffset(Offset = "0x4FC")]
		[Token(Token = "0x4000419")]
		protected TMP_SpriteAsset m_defaultSpriteAsset;

		// Token: 0x0400049B RID: 1179
		[FieldOffset(Offset = "0x500")]
		[Token(Token = "0x400041A")]
		protected TMP_SpriteAsset m_currentSpriteAsset;

		// Token: 0x0400049C RID: 1180
		[FieldOffset(Offset = "0x504")]
		[Token(Token = "0x400041B")]
		protected int m_spriteCount;

		// Token: 0x0400049D RID: 1181
		[FieldOffset(Offset = "0x508")]
		[Token(Token = "0x400041C")]
		protected int m_spriteIndex;

		// Token: 0x0400049E RID: 1182
		[FieldOffset(Offset = "0x50C")]
		[Token(Token = "0x400041D")]
		protected int m_spriteAnimationID;

		// Token: 0x0400049F RID: 1183
		[Token(Token = "0x400041E")]
		private static ProfilerMarker k_ParseTextMarker;

		// Token: 0x040004A0 RID: 1184
		[Token(Token = "0x400041F")]
		private static ProfilerMarker k_InsertNewLineMarker;

		// Token: 0x040004A1 RID: 1185
		[FieldOffset(Offset = "0x510")]
		[Token(Token = "0x4000420")]
		protected bool m_ignoreActiveState;

		// Token: 0x040004A2 RID: 1186
		[FieldOffset(Offset = "0x514")]
		[Token(Token = "0x4000421")]
		private TMP_Text.TextBackingContainer m_TextBackingArray;

		// Token: 0x040004A3 RID: 1187
		[FieldOffset(Offset = "0x51C")]
		[Token(Token = "0x4000422")]
		private readonly decimal[] k_Power;

		// Token: 0x040004A4 RID: 1188
		[Token(Token = "0x4000423")]
		protected static Vector2 k_LargePositiveVector2;

		// Token: 0x040004A5 RID: 1189
		[Token(Token = "0x4000424")]
		protected static Vector2 k_LargeNegativeVector2;

		// Token: 0x040004A6 RID: 1190
		[Token(Token = "0x4000425")]
		protected static float k_LargePositiveFloat;

		// Token: 0x040004A7 RID: 1191
		[Token(Token = "0x4000426")]
		protected static float k_LargeNegativeFloat;

		// Token: 0x040004A8 RID: 1192
		[Token(Token = "0x4000427")]
		protected static int k_LargePositiveInt;

		// Token: 0x040004A9 RID: 1193
		[Token(Token = "0x4000428")]
		protected static int k_LargeNegativeInt;

		// Token: 0x0200007C RID: 124
		[Token(Token = "0x200009F")]
		protected struct CharacterSubstitution
		{
			// Token: 0x060004DF RID: 1247 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000638")]
			[Address(RVA = "0x1D0760", Offset = "0x1CFB60", VA = "0x101D0760")]
			public CharacterSubstitution(int index, uint unicode)
			{
			}

			// Token: 0x040004AA RID: 1194
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40005F0")]
			public int index;

			// Token: 0x040004AB RID: 1195
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x40005F1")]
			public uint unicode;
		}

		// Token: 0x0200007D RID: 125
		[Token(Token = "0x20000A0")]
		internal enum TextInputSources
		{
			// Token: 0x040004AD RID: 1197
			[Token(Token = "0x40005F3")]
			TextInputBox,
			// Token: 0x040004AE RID: 1198
			[Token(Token = "0x40005F4")]
			SetText,
			// Token: 0x040004AF RID: 1199
			[Token(Token = "0x40005F5")]
			SetTextArray,
			// Token: 0x040004B0 RID: 1200
			[Token(Token = "0x40005F6")]
			TextString
		}

		// Token: 0x0200007E RID: 126
		[Token(Token = "0x20000A1")]
		[Attribute(Name = "DebuggerDisplayAttribute", RVA = "0x17320", Offset = "0x16720")]
		internal struct UnicodeChar
		{
			// Token: 0x040004B1 RID: 1201
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40005F7")]
			public int unicode;

			// Token: 0x040004B2 RID: 1202
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x40005F8")]
			public int stringIndex;

			// Token: 0x040004B3 RID: 1203
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40005F9")]
			public int length;
		}

		// Token: 0x0200007F RID: 127
		[Token(Token = "0x20000A2")]
		protected struct SpecialCharacter
		{
			// Token: 0x060004E0 RID: 1248 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000639")]
			[Address(RVA = "0x3157B0", Offset = "0x314BB0", VA = "0x103157B0")]
			public SpecialCharacter(TMP_Character character, int materialIndex)
			{
			}

			// Token: 0x040004B4 RID: 1204
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40005FA")]
			public TMP_Character character;

			// Token: 0x040004B5 RID: 1205
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x40005FB")]
			public TMP_FontAsset fontAsset;

			// Token: 0x040004B6 RID: 1206
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40005FC")]
			public Material material;

			// Token: 0x040004B7 RID: 1207
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40005FD")]
			public int materialIndex;
		}

		// Token: 0x02000080 RID: 128
		[Token(Token = "0x20000A3")]
		[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
		private struct TextBackingContainer
		{
			// Token: 0x17000143 RID: 323
			// (get) Token: 0x060004E1 RID: 1249 RVA: 0x00004098 File Offset: 0x00002298
			[Token(Token = "0x1700016C")]
			public int Capacity
			{
				[Token(Token = "0x600063A")]
				[Address(RVA = "0x31E590", Offset = "0x31D990", VA = "0x1031E590")]
				get
				{
					return 0;
				}
			}

			// Token: 0x17000144 RID: 324
			// (get) Token: 0x060004E2 RID: 1250 RVA: 0x000040B0 File Offset: 0x000022B0
			// (set) Token: 0x060004E3 RID: 1251 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x1700016D")]
			public int Count
			{
				[Token(Token = "0x600063B")]
				[Address(RVA = "0x31E5B0", Offset = "0x31D9B0", VA = "0x1031E5B0")]
				get
				{
					return 0;
				}
				[Token(Token = "0x600063C")]
				[Address(RVA = "0x31E5F0", Offset = "0x31D9F0", VA = "0x1031E5F0")]
				set
				{
				}
			}

			// Token: 0x17000145 RID: 325
			// (get) Token: 0x060004E4 RID: 1252 RVA: 0x000040C8 File Offset: 0x000022C8
			// (set) Token: 0x060004E5 RID: 1253 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x1700016E")]
			public uint Item
			{
				[Token(Token = "0x600063D")]
				[Address(RVA = "0x31E5C0", Offset = "0x31D9C0", VA = "0x1031E5C0")]
				get
				{
					return 0U;
				}
				[Token(Token = "0x600063E")]
				[Address(RVA = "0x31E600", Offset = "0x31DA00", VA = "0x1031E600")]
				set
				{
				}
			}

			// Token: 0x060004E6 RID: 1254 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600063F")]
			[Address(RVA = "0x31E550", Offset = "0x31D950", VA = "0x1031E550")]
			public TextBackingContainer(int size)
			{
			}

			// Token: 0x060004E7 RID: 1255 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000640")]
			[Address(RVA = "0x31E4F0", Offset = "0x31D8F0", VA = "0x1031E4F0")]
			public void Resize(int size)
			{
			}

			// Token: 0x040004B8 RID: 1208
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40005FE")]
			private uint[] m_Array;

			// Token: 0x040004B9 RID: 1209
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x40005FF")]
			private int m_Count;
		}

		// Token: 0x02000081 RID: 129
		[Token(Token = "0x20000A4")]
		[CompilerGenerated]
		[Serializable]
		private sealed class <>c
		{
			// Token: 0x060004E8 RID: 1256 RVA: 0x00002050 File Offset: 0x00000250
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x6000641")]
			[Address(RVA = "0x333A70", Offset = "0x332E70", VA = "0x10333A70")]
			static <>c()
			{
			}

			// Token: 0x060004E9 RID: 1257 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000642")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c()
			{
			}

			// Token: 0x060004EA RID: 1258 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000643")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
			internal void <.ctor>b__623_0(TMP_TextInfo <p0>)
			{
			}

			// Token: 0x040004BA RID: 1210
			[Token(Token = "0x4000600")]
			public static readonly TMP_Text.<>c <>9;

			// Token: 0x040004BB RID: 1211
			[Token(Token = "0x4000601")]
			public static Action<TMP_TextInfo> <>9__623_0;
		}
	}
}
