using System;
using Cpp2IlInjected;
using UnityEngine;

namespace TMPro
{
	// Token: 0x0200006D RID: 109
	[Token(Token = "0x2000044")]
	[ExecuteAlways]
	[RequireComponent(typeof(MeshRenderer))]
	public class TMP_SubMesh : MonoBehaviour
	{
		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x0600035B RID: 859 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x0600035C RID: 860 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000BF")]
		public TMP_FontAsset fontAsset
		{
			[Token(Token = "0x60002F5")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
			[Token(Token = "0x60002F6")]
			[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
			set
			{
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x0600035D RID: 861 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x0600035E RID: 862 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000C0")]
		public TMP_SpriteAsset spriteAsset
		{
			[Token(Token = "0x60002F7")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return null;
			}
			[Token(Token = "0x60002F8")]
			[Address(RVA = "0x1AC4F0", Offset = "0x1AB8F0", VA = "0x101AC4F0")]
			set
			{
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x0600035F RID: 863 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000360 RID: 864 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000C1")]
		public Material material
		{
			[Token(Token = "0x60002F9")]
			[Address(RVA = "0x1AC070", Offset = "0x1AB470", VA = "0x101AC070")]
			get
			{
				return null;
			}
			[Token(Token = "0x60002FA")]
			[Address(RVA = "0x1AC450", Offset = "0x1AB850", VA = "0x101AC450")]
			set
			{
			}
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x06000361 RID: 865 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000362 RID: 866 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000C2")]
		public Material sharedMaterial
		{
			[Token(Token = "0x60002FB")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			get
			{
				return null;
			}
			[Token(Token = "0x60002FC")]
			[Address(RVA = "0x1ABD00", Offset = "0x1AB100", VA = "0x101ABD00")]
			set
			{
			}
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x06000363 RID: 867 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000364 RID: 868 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000C3")]
		public Material fallbackMaterial
		{
			[Token(Token = "0x60002FD")]
			[Address(RVA = "0x1A9B00", Offset = "0x1A8F00", VA = "0x101A9B00")]
			get
			{
				return null;
			}
			[Token(Token = "0x60002FE")]
			[Address(RVA = "0x1AC2E0", Offset = "0x1AB6E0", VA = "0x101AC2E0")]
			set
			{
			}
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x06000365 RID: 869 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000366 RID: 870 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000C4")]
		public Material fallbackSourceMaterial
		{
			[Token(Token = "0x60002FF")]
			[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000300")]
			[Address(RVA = "0x1AC420", Offset = "0x1AB820", VA = "0x101AC420")]
			set
			{
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x06000367 RID: 871 RVA: 0x00003480 File Offset: 0x00001680
		// (set) Token: 0x06000368 RID: 872 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000C5")]
		public bool isDefaultMaterial
		{
			[Token(Token = "0x6000301")]
			[Address(RVA = "0x1AC060", Offset = "0x1AB460", VA = "0x101AC060")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000302")]
			[Address(RVA = "0x1AC440", Offset = "0x1AB840", VA = "0x101AC440")]
			set
			{
			}
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x06000369 RID: 873 RVA: 0x00003498 File Offset: 0x00001698
		// (set) Token: 0x0600036A RID: 874 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000C6")]
		public float padding
		{
			[Token(Token = "0x6000303")]
			[Address(RVA = "0x19ACB0", Offset = "0x19A0B0", VA = "0x1019ACB0")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000304")]
			[Address(RVA = "0x1AC4D0", Offset = "0x1AB8D0", VA = "0x101AC4D0")]
			set
			{
			}
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x0600036B RID: 875 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170000C7")]
		public Renderer renderer
		{
			[Token(Token = "0x6000305")]
			[Address(RVA = "0x1AC200", Offset = "0x1AB600", VA = "0x101AC200")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x0600036C RID: 876 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170000C8")]
		public MeshFilter meshFilter
		{
			[Token(Token = "0x6000306")]
			[Address(RVA = "0x1AC090", Offset = "0x1AB490", VA = "0x101AC090")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x0600036D RID: 877 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x0600036E RID: 878 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000C9")]
		public Mesh mesh
		{
			[Token(Token = "0x6000307")]
			[Address(RVA = "0x1AC170", Offset = "0x1AB570", VA = "0x101AC170")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000308")]
			[Address(RVA = "0x1AC4C0", Offset = "0x1AB8C0", VA = "0x101AC4C0")]
			set
			{
			}
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x0600036F RID: 879 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170000CA")]
		public TMP_Text textComponent
		{
			[Token(Token = "0x6000309")]
			[Address(RVA = "0x1AC270", Offset = "0x1AB670", VA = "0x101AC270")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000370 RID: 880 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600030A")]
		[Address(RVA = "0x1AB1A0", Offset = "0x1AA5A0", VA = "0x101AB1A0")]
		public static TMP_SubMesh AddSubTextObject(TextMeshPro textComponent, MaterialReference materialReference)
		{
			return null;
		}

		// Token: 0x06000371 RID: 881 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600030B")]
		[Address(RVA = "0x1ABA70", Offset = "0x1AAE70", VA = "0x101ABA70")]
		private void OnEnable()
		{
		}

		// Token: 0x06000372 RID: 882 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600030C")]
		[Address(RVA = "0x1AB9C0", Offset = "0x1AADC0", VA = "0x101AB9C0")]
		private void OnDisable()
		{
		}

		// Token: 0x06000373 RID: 883 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600030D")]
		[Address(RVA = "0x1AB850", Offset = "0x1AAC50", VA = "0x101AB850")]
		private void OnDestroy()
		{
		}

		// Token: 0x06000374 RID: 884 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600030E")]
		[Address(RVA = "0x1AB550", Offset = "0x1AA950", VA = "0x101AB550")]
		public void DestroySelf()
		{
		}

		// Token: 0x06000375 RID: 885 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600030F")]
		[Address(RVA = "0x1AB5C0", Offset = "0x1AA9C0", VA = "0x101AB5C0")]
		private Material GetMaterial(Material mat)
		{
			return null;
		}

		// Token: 0x06000376 RID: 886 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000310")]
		[Address(RVA = "0x1AB4C0", Offset = "0x1AA8C0", VA = "0x101AB4C0")]
		private Material CreateMaterialInstance(Material source)
		{
			return null;
		}

		// Token: 0x06000377 RID: 887 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000311")]
		[Address(RVA = "0x1AB7C0", Offset = "0x1AABC0", VA = "0x101AB7C0")]
		private Material GetSharedMaterial()
		{
			return null;
		}

		// Token: 0x06000378 RID: 888 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000312")]
		[Address(RVA = "0x1ABD00", Offset = "0x1AB100", VA = "0x101ABD00")]
		private void SetSharedMaterial(Material mat)
		{
		}

		// Token: 0x06000379 RID: 889 RVA: 0x000034B0 File Offset: 0x000016B0
		[Token(Token = "0x6000313")]
		[Address(RVA = "0x1AB740", Offset = "0x1AAB40", VA = "0x101AB740")]
		public float GetPaddingForMaterial()
		{
			return 0f;
		}

		// Token: 0x0600037A RID: 890 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000314")]
		[Address(RVA = "0x1AC000", Offset = "0x1AB400", VA = "0x101AC000")]
		public void UpdateMeshPadding(bool isExtraPadding, bool isUsingBold)
		{
		}

		// Token: 0x0600037B RID: 891 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000315")]
		[Address(RVA = "0x1ABD30", Offset = "0x1AB130", VA = "0x101ABD30")]
		public void SetVerticesDirty()
		{
		}

		// Token: 0x0600037C RID: 892 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000316")]
		[Address(RVA = "0x1ABCF0", Offset = "0x1AB0F0", VA = "0x101ABCF0")]
		public void SetMaterialDirty()
		{
		}

		// Token: 0x0600037D RID: 893 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000317")]
		[Address(RVA = "0x1ABDF0", Offset = "0x1AB1F0", VA = "0x101ABDF0")]
		protected void UpdateMaterial()
		{
		}

		// Token: 0x0600037E RID: 894 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000318")]
		[Address(RVA = "0x1A6B40", Offset = "0x1A5F40", VA = "0x101A6B40")]
		public TMP_SubMesh()
		{
		}

		// Token: 0x04000346 RID: 838
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40002C5")]
		[SerializeField]
		private TMP_FontAsset m_fontAsset;

		// Token: 0x04000347 RID: 839
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40002C6")]
		[SerializeField]
		private TMP_SpriteAsset m_spriteAsset;

		// Token: 0x04000348 RID: 840
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40002C7")]
		[SerializeField]
		private Material m_material;

		// Token: 0x04000349 RID: 841
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40002C8")]
		[SerializeField]
		private Material m_sharedMaterial;

		// Token: 0x0400034A RID: 842
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40002C9")]
		private Material m_fallbackMaterial;

		// Token: 0x0400034B RID: 843
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40002CA")]
		private Material m_fallbackSourceMaterial;

		// Token: 0x0400034C RID: 844
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40002CB")]
		[SerializeField]
		private bool m_isDefaultMaterial;

		// Token: 0x0400034D RID: 845
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40002CC")]
		[SerializeField]
		private float m_padding;

		// Token: 0x0400034E RID: 846
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40002CD")]
		[SerializeField]
		private Renderer m_renderer;

		// Token: 0x0400034F RID: 847
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40002CE")]
		private MeshFilter m_meshFilter;

		// Token: 0x04000350 RID: 848
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x40002CF")]
		private Mesh m_mesh;

		// Token: 0x04000351 RID: 849
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40002D0")]
		[SerializeField]
		private TextMeshPro m_TextComponent;

		// Token: 0x04000352 RID: 850
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x40002D1")]
		[NonSerialized]
		private bool m_isRegisteredForEvents;
	}
}
