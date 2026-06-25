using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.UI;

namespace TMPro
{
	// Token: 0x02000050 RID: 80
	[Token(Token = "0x2000030")]
	public static class TMP_MaterialManager
	{
		// Token: 0x0600029B RID: 667 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600024A")]
		[Address(RVA = "0x346BF0", Offset = "0x345FF0", VA = "0x10346BF0")]
		static TMP_MaterialManager()
		{
		}

		// Token: 0x0600029C RID: 668 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600024B")]
		[Address(RVA = "0x345DB0", Offset = "0x3451B0", VA = "0x10345DB0")]
		private static void OnPreRender()
		{
		}

		// Token: 0x0600029D RID: 669 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600024C")]
		[Address(RVA = "0x345A70", Offset = "0x344E70", VA = "0x10345A70")]
		public static Material GetStencilMaterial(Material baseMaterial, int stencilID)
		{
			return null;
		}

		// Token: 0x0600029E RID: 670 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600024D")]
		[Address(RVA = "0x346670", Offset = "0x345A70", VA = "0x10346670")]
		public static void ReleaseStencilMaterial(Material stencilMaterial)
		{
		}

		// Token: 0x0600029F RID: 671 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600024E")]
		[Address(RVA = "0x344CF0", Offset = "0x3440F0", VA = "0x10344CF0")]
		public static Material GetBaseMaterial(Material stencilMaterial)
		{
			return null;
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600024F")]
		[Address(RVA = "0x346B00", Offset = "0x345F00", VA = "0x10346B00")]
		public static Material SetStencil(Material material, int stencilID)
		{
			return null;
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000250")]
		[Address(RVA = "0x344450", Offset = "0x343850", VA = "0x10344450")]
		public static void AddMaskingMaterial(Material baseMaterial, Material stencilMaterial, int stencilID)
		{
		}

		// Token: 0x060002A2 RID: 674 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000251")]
		[Address(RVA = "0x346A00", Offset = "0x345E00", VA = "0x10346A00")]
		public static void RemoveStencilMaterial(Material stencilMaterial)
		{
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000252")]
		[Address(RVA = "0x345E30", Offset = "0x345230", VA = "0x10345E30")]
		public static void ReleaseBaseMaterial(Material baseMaterial)
		{
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000253")]
		[Address(RVA = "0x3447E0", Offset = "0x343BE0", VA = "0x103447E0")]
		public static void ClearMaterials()
		{
		}

		// Token: 0x060002A5 RID: 677 RVA: 0x00003090 File Offset: 0x00001290
		[Token(Token = "0x6000254")]
		[Address(RVA = "0x3456B0", Offset = "0x344AB0", VA = "0x103456B0")]
		public static int GetStencilID(GameObject obj)
		{
			return 0;
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000255")]
		[Address(RVA = "0x345510", Offset = "0x344910", VA = "0x10345510")]
		public static Material GetMaterialForRendering(MaskableGraphic graphic, Material baseMaterial)
		{
			return null;
		}

		// Token: 0x060002A7 RID: 679 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000256")]
		[Address(RVA = "0x344BA0", Offset = "0x343FA0", VA = "0x10344BA0")]
		private static Transform FindRootSortOverrideCanvas(Transform start)
		{
			return null;
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000257")]
		[Address(RVA = "0x345250", Offset = "0x344650", VA = "0x10345250")]
		internal static Material GetFallbackMaterial(TMP_FontAsset fontAsset, Material sourceMaterial, int atlasIndex)
		{
			return null;
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000258")]
		[Address(RVA = "0x344E00", Offset = "0x344200", VA = "0x10344E00")]
		public static Material GetFallbackMaterial(Material sourceMaterial, Material targetMaterial)
		{
			return null;
		}

		// Token: 0x060002AA RID: 682 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000259")]
		[Address(RVA = "0x344330", Offset = "0x343730", VA = "0x10344330")]
		public static void AddFallbackMaterialReference(Material targetMaterial)
		{
		}

		// Token: 0x060002AB RID: 683 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600025A")]
		[Address(RVA = "0x346880", Offset = "0x345C80", VA = "0x10346880")]
		public static void RemoveFallbackMaterialReference(Material targetMaterial)
		{
		}

		// Token: 0x060002AC RID: 684 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600025B")]
		[Address(RVA = "0x344610", Offset = "0x343A10", VA = "0x10344610")]
		public static void CleanupFallbackMaterials()
		{
		}

		// Token: 0x060002AD RID: 685 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600025C")]
		[Address(RVA = "0x3464C0", Offset = "0x3458C0", VA = "0x103464C0")]
		public static void ReleaseFallbackMaterial(Material fallbackMaterial)
		{
		}

		// Token: 0x060002AE RID: 686 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600025D")]
		[Address(RVA = "0x344960", Offset = "0x343D60", VA = "0x10344960")]
		public static void CopyMaterialPresetProperties(Material source, Material destination)
		{
		}

		// Token: 0x040001E5 RID: 485
		[Token(Token = "0x4000186")]
		private static List<TMP_MaterialManager.MaskingMaterial> m_materialList;

		// Token: 0x040001E6 RID: 486
		[Token(Token = "0x4000187")]
		private static Dictionary<long, TMP_MaterialManager.FallbackMaterial> m_fallbackMaterials;

		// Token: 0x040001E7 RID: 487
		[Token(Token = "0x4000188")]
		private static Dictionary<int, long> m_fallbackMaterialLookup;

		// Token: 0x040001E8 RID: 488
		[Token(Token = "0x4000189")]
		private static List<TMP_MaterialManager.FallbackMaterial> m_fallbackCleanupList;

		// Token: 0x040001E9 RID: 489
		[Token(Token = "0x400018A")]
		private static bool isFallbackListDirty;

		// Token: 0x02000051 RID: 81
		[Token(Token = "0x2000096")]
		private class FallbackMaterial
		{
			// Token: 0x060002AF RID: 687 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000623")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public FallbackMaterial()
			{
			}

			// Token: 0x040001EA RID: 490
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40005CE")]
			public long fallbackID;

			// Token: 0x040001EB RID: 491
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x40005CF")]
			public Material sourceMaterial;

			// Token: 0x040001EC RID: 492
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x40005D0")]
			internal int sourceMaterialCRC;

			// Token: 0x040001ED RID: 493
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x40005D1")]
			public Material fallbackMaterial;

			// Token: 0x040001EE RID: 494
			[FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x40005D2")]
			public int count;
		}

		// Token: 0x02000052 RID: 82
		[Token(Token = "0x2000097")]
		private class MaskingMaterial
		{
			// Token: 0x060002B0 RID: 688 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000624")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public MaskingMaterial()
			{
			}

			// Token: 0x040001EF RID: 495
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40005D3")]
			public Material baseMaterial;

			// Token: 0x040001F0 RID: 496
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40005D4")]
			public Material stencilMaterial;

			// Token: 0x040001F1 RID: 497
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x40005D5")]
			public int count;

			// Token: 0x040001F2 RID: 498
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x40005D6")]
			public int stencilID;
		}

		// Token: 0x02000053 RID: 83
		[Token(Token = "0x2000098")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass9_0
		{
			// Token: 0x060002B1 RID: 689 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000625")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass9_0()
			{
			}

			// Token: 0x060002B2 RID: 690 RVA: 0x000030A8 File Offset: 0x000012A8
			[Token(Token = "0x6000626")]
			[Address(RVA = "0x349BA0", Offset = "0x348FA0", VA = "0x10349BA0")]
			internal bool <GetBaseMaterial>b__0(TMP_MaterialManager.MaskingMaterial item)
			{
				return default(bool);
			}

			// Token: 0x040001F3 RID: 499
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40005D7")]
			public Material stencilMaterial;
		}

		// Token: 0x02000054 RID: 84
		[Token(Token = "0x2000099")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass11_0
		{
			// Token: 0x060002B3 RID: 691 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000627")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass11_0()
			{
			}

			// Token: 0x060002B4 RID: 692 RVA: 0x000030C0 File Offset: 0x000012C0
			[Token(Token = "0x6000628")]
			[Address(RVA = "0x349A50", Offset = "0x348E50", VA = "0x10349A50")]
			internal bool <AddMaskingMaterial>b__0(TMP_MaterialManager.MaskingMaterial item)
			{
				return default(bool);
			}

			// Token: 0x040001F4 RID: 500
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40005D8")]
			public Material stencilMaterial;
		}

		// Token: 0x02000055 RID: 85
		[Token(Token = "0x200009A")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass12_0
		{
			// Token: 0x060002B5 RID: 693 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000629")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass12_0()
			{
			}

			// Token: 0x060002B6 RID: 694 RVA: 0x000030D8 File Offset: 0x000012D8
			[Token(Token = "0x600062A")]
			[Address(RVA = "0x349AC0", Offset = "0x348EC0", VA = "0x10349AC0")]
			internal bool <RemoveStencilMaterial>b__0(TMP_MaterialManager.MaskingMaterial item)
			{
				return default(bool);
			}

			// Token: 0x040001F5 RID: 501
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40005D9")]
			public Material stencilMaterial;
		}

		// Token: 0x02000056 RID: 86
		[Token(Token = "0x200009B")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass13_0
		{
			// Token: 0x060002B7 RID: 695 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600062B")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass13_0()
			{
			}

			// Token: 0x060002B8 RID: 696 RVA: 0x000030F0 File Offset: 0x000012F0
			[Token(Token = "0x600062C")]
			[Address(RVA = "0x349B30", Offset = "0x348F30", VA = "0x10349B30")]
			internal bool <ReleaseBaseMaterial>b__0(TMP_MaterialManager.MaskingMaterial item)
			{
				return default(bool);
			}

			// Token: 0x040001F6 RID: 502
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40005DA")]
			public Material baseMaterial;
		}
	}
}
