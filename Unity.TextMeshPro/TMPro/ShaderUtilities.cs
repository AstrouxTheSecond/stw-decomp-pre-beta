using System;
using Cpp2IlInjected;
using UnityEngine;

namespace TMPro
{
	// Token: 0x02000063 RID: 99
	[Token(Token = "0x200003C")]
	public static class ShaderUtilities
	{
		// Token: 0x170000BD RID: 189
		// (get) Token: 0x06000309 RID: 777 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170000AE")]
		internal static Shader ShaderRef_MobileSDF
		{
			[Token(Token = "0x60002AD")]
			[Address(RVA = "0x2B5020", Offset = "0x2B4420", VA = "0x102B5020")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x0600030A RID: 778 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170000AF")]
		internal static Shader ShaderRef_MobileBitmap
		{
			[Token(Token = "0x60002AE")]
			[Address(RVA = "0x2B4F30", Offset = "0x2B4330", VA = "0x102B4F30")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600030B RID: 779 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002AF")]
		[Address(RVA = "0x2B4E20", Offset = "0x2B4220", VA = "0x102B4E20")]
		static ShaderUtilities()
		{
		}

		// Token: 0x0600030C RID: 780 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002B0")]
		[Address(RVA = "0x2B3EF0", Offset = "0x2B32F0", VA = "0x102B3EF0")]
		public static void GetShaderPropertyIDs()
		{
		}

		// Token: 0x0600030D RID: 781 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002B1")]
		[Address(RVA = "0x2B4780", Offset = "0x2B3B80", VA = "0x102B4780")]
		public static void UpdateShaderRatios(Material mat)
		{
		}

		// Token: 0x0600030E RID: 782 RVA: 0x00003348 File Offset: 0x00001548
		[Token(Token = "0x60002B2")]
		[Address(RVA = "0x2B27F0", Offset = "0x2B1BF0", VA = "0x102B27F0")]
		public static Vector4 GetFontExtent(Material material)
		{
			return default(Vector4);
		}

		// Token: 0x0600030F RID: 783 RVA: 0x00003360 File Offset: 0x00001560
		[Token(Token = "0x60002B3")]
		[Address(RVA = "0x2B45E0", Offset = "0x2B39E0", VA = "0x102B45E0")]
		public static bool IsMaskingEnabled(Material material)
		{
			return default(bool);
		}

		// Token: 0x06000310 RID: 784 RVA: 0x00003378 File Offset: 0x00001578
		[Token(Token = "0x60002B4")]
		[Address(RVA = "0x2B3460", Offset = "0x2B2860", VA = "0x102B3460")]
		public static float GetPadding(Material material, bool enableExtraPadding, bool isBold)
		{
			return 0f;
		}

		// Token: 0x06000311 RID: 785 RVA: 0x00003390 File Offset: 0x00001590
		[Token(Token = "0x60002B5")]
		[Address(RVA = "0x2B2850", Offset = "0x2B1C50", VA = "0x102B2850")]
		public static float GetPadding(Material[] materials, bool enableExtraPadding, bool isBold)
		{
			return 0f;
		}

		// Token: 0x040002CF RID: 719
		[Token(Token = "0x4000261")]
		public static int ID_MainTex;

		// Token: 0x040002D0 RID: 720
		[Token(Token = "0x4000262")]
		public static int ID_FaceTex;

		// Token: 0x040002D1 RID: 721
		[Token(Token = "0x4000263")]
		public static int ID_FaceColor;

		// Token: 0x040002D2 RID: 722
		[Token(Token = "0x4000264")]
		public static int ID_FaceDilate;

		// Token: 0x040002D3 RID: 723
		[Token(Token = "0x4000265")]
		public static int ID_Shininess;

		// Token: 0x040002D4 RID: 724
		[Token(Token = "0x4000266")]
		public static int ID_UnderlayColor;

		// Token: 0x040002D5 RID: 725
		[Token(Token = "0x4000267")]
		public static int ID_UnderlayOffsetX;

		// Token: 0x040002D6 RID: 726
		[Token(Token = "0x4000268")]
		public static int ID_UnderlayOffsetY;

		// Token: 0x040002D7 RID: 727
		[Token(Token = "0x4000269")]
		public static int ID_UnderlayDilate;

		// Token: 0x040002D8 RID: 728
		[Token(Token = "0x400026A")]
		public static int ID_UnderlaySoftness;

		// Token: 0x040002D9 RID: 729
		[Token(Token = "0x400026B")]
		public static int ID_WeightNormal;

		// Token: 0x040002DA RID: 730
		[Token(Token = "0x400026C")]
		public static int ID_WeightBold;

		// Token: 0x040002DB RID: 731
		[Token(Token = "0x400026D")]
		public static int ID_OutlineTex;

		// Token: 0x040002DC RID: 732
		[Token(Token = "0x400026E")]
		public static int ID_OutlineWidth;

		// Token: 0x040002DD RID: 733
		[Token(Token = "0x400026F")]
		public static int ID_OutlineSoftness;

		// Token: 0x040002DE RID: 734
		[Token(Token = "0x4000270")]
		public static int ID_OutlineColor;

		// Token: 0x040002DF RID: 735
		[Token(Token = "0x4000271")]
		public static int ID_Outline2Color;

		// Token: 0x040002E0 RID: 736
		[Token(Token = "0x4000272")]
		public static int ID_Outline2Width;

		// Token: 0x040002E1 RID: 737
		[Token(Token = "0x4000273")]
		public static int ID_Padding;

		// Token: 0x040002E2 RID: 738
		[Token(Token = "0x4000274")]
		public static int ID_GradientScale;

		// Token: 0x040002E3 RID: 739
		[Token(Token = "0x4000275")]
		public static int ID_ScaleX;

		// Token: 0x040002E4 RID: 740
		[Token(Token = "0x4000276")]
		public static int ID_ScaleY;

		// Token: 0x040002E5 RID: 741
		[Token(Token = "0x4000277")]
		public static int ID_PerspectiveFilter;

		// Token: 0x040002E6 RID: 742
		[Token(Token = "0x4000278")]
		public static int ID_Sharpness;

		// Token: 0x040002E7 RID: 743
		[Token(Token = "0x4000279")]
		public static int ID_TextureWidth;

		// Token: 0x040002E8 RID: 744
		[Token(Token = "0x400027A")]
		public static int ID_TextureHeight;

		// Token: 0x040002E9 RID: 745
		[Token(Token = "0x400027B")]
		public static int ID_BevelAmount;

		// Token: 0x040002EA RID: 746
		[Token(Token = "0x400027C")]
		public static int ID_GlowColor;

		// Token: 0x040002EB RID: 747
		[Token(Token = "0x400027D")]
		public static int ID_GlowOffset;

		// Token: 0x040002EC RID: 748
		[Token(Token = "0x400027E")]
		public static int ID_GlowPower;

		// Token: 0x040002ED RID: 749
		[Token(Token = "0x400027F")]
		public static int ID_GlowOuter;

		// Token: 0x040002EE RID: 750
		[Token(Token = "0x4000280")]
		public static int ID_GlowInner;

		// Token: 0x040002EF RID: 751
		[Token(Token = "0x4000281")]
		public static int ID_LightAngle;

		// Token: 0x040002F0 RID: 752
		[Token(Token = "0x4000282")]
		public static int ID_EnvMap;

		// Token: 0x040002F1 RID: 753
		[Token(Token = "0x4000283")]
		public static int ID_EnvMatrix;

		// Token: 0x040002F2 RID: 754
		[Token(Token = "0x4000284")]
		public static int ID_EnvMatrixRotation;

		// Token: 0x040002F3 RID: 755
		[Token(Token = "0x4000285")]
		public static int ID_MaskCoord;

		// Token: 0x040002F4 RID: 756
		[Token(Token = "0x4000286")]
		public static int ID_ClipRect;

		// Token: 0x040002F5 RID: 757
		[Token(Token = "0x4000287")]
		public static int ID_MaskSoftnessX;

		// Token: 0x040002F6 RID: 758
		[Token(Token = "0x4000288")]
		public static int ID_MaskSoftnessY;

		// Token: 0x040002F7 RID: 759
		[Token(Token = "0x4000289")]
		public static int ID_VertexOffsetX;

		// Token: 0x040002F8 RID: 760
		[Token(Token = "0x400028A")]
		public static int ID_VertexOffsetY;

		// Token: 0x040002F9 RID: 761
		[Token(Token = "0x400028B")]
		public static int ID_UseClipRect;

		// Token: 0x040002FA RID: 762
		[Token(Token = "0x400028C")]
		public static int ID_StencilID;

		// Token: 0x040002FB RID: 763
		[Token(Token = "0x400028D")]
		public static int ID_StencilOp;

		// Token: 0x040002FC RID: 764
		[Token(Token = "0x400028E")]
		public static int ID_StencilComp;

		// Token: 0x040002FD RID: 765
		[Token(Token = "0x400028F")]
		public static int ID_StencilReadMask;

		// Token: 0x040002FE RID: 766
		[Token(Token = "0x4000290")]
		public static int ID_StencilWriteMask;

		// Token: 0x040002FF RID: 767
		[Token(Token = "0x4000291")]
		public static int ID_ShaderFlags;

		// Token: 0x04000300 RID: 768
		[Token(Token = "0x4000292")]
		public static int ID_ScaleRatio_A;

		// Token: 0x04000301 RID: 769
		[Token(Token = "0x4000293")]
		public static int ID_ScaleRatio_B;

		// Token: 0x04000302 RID: 770
		[Token(Token = "0x4000294")]
		public static int ID_ScaleRatio_C;

		// Token: 0x04000303 RID: 771
		[Token(Token = "0x4000295")]
		public static string Keyword_Bevel;

		// Token: 0x04000304 RID: 772
		[Token(Token = "0x4000296")]
		public static string Keyword_Glow;

		// Token: 0x04000305 RID: 773
		[Token(Token = "0x4000297")]
		public static string Keyword_Underlay;

		// Token: 0x04000306 RID: 774
		[Token(Token = "0x4000298")]
		public static string Keyword_Ratios;

		// Token: 0x04000307 RID: 775
		[Token(Token = "0x4000299")]
		public static string Keyword_MASK_SOFT;

		// Token: 0x04000308 RID: 776
		[Token(Token = "0x400029A")]
		public static string Keyword_MASK_HARD;

		// Token: 0x04000309 RID: 777
		[Token(Token = "0x400029B")]
		public static string Keyword_MASK_TEX;

		// Token: 0x0400030A RID: 778
		[Token(Token = "0x400029C")]
		public static string Keyword_Outline;

		// Token: 0x0400030B RID: 779
		[Token(Token = "0x400029D")]
		public static string ShaderTag_ZTestMode;

		// Token: 0x0400030C RID: 780
		[Token(Token = "0x400029E")]
		public static string ShaderTag_CullMode;

		// Token: 0x0400030D RID: 781
		[Token(Token = "0x400029F")]
		private static float m_clamp;

		// Token: 0x0400030E RID: 782
		[Token(Token = "0x40002A0")]
		public static bool isInitialized;

		// Token: 0x0400030F RID: 783
		[Token(Token = "0x40002A1")]
		private static Shader k_ShaderRef_MobileSDF;

		// Token: 0x04000310 RID: 784
		[Token(Token = "0x40002A2")]
		private static Shader k_ShaderRef_MobileBitmap;
	}
}
