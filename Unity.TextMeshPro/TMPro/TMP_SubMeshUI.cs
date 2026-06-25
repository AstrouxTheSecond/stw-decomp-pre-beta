using System;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.UI;

namespace TMPro
{
	// Token: 0x0200006E RID: 110
	[Token(Token = "0x2000045")]
	[ExecuteAlways]
	public class TMP_SubMeshUI : MaskableGraphic
	{
		// Token: 0x170000DC RID: 220
		// (get) Token: 0x0600037F RID: 895 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000380 RID: 896 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000CB")]
		public TMP_FontAsset fontAsset
		{
			[Token(Token = "0x6000319")]
			[Address(RVA = "0x1AAB40", Offset = "0x1A9F40", VA = "0x101AAB40")]
			get
			{
				return null;
			}
			[Token(Token = "0x600031A")]
			[Address(RVA = "0x1AB050", Offset = "0x1AA450", VA = "0x101AB050")]
			set
			{
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x06000381 RID: 897 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000382 RID: 898 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000CC")]
		public TMP_SpriteAsset spriteAsset
		{
			[Token(Token = "0x600031B")]
			[Address(RVA = "0x1AAE60", Offset = "0x1AA260", VA = "0x101AAE60")]
			get
			{
				return null;
			}
			[Token(Token = "0x600031C")]
			[Address(RVA = "0x1AB190", Offset = "0x1AA590", VA = "0x101AB190")]
			set
			{
			}
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x06000383 RID: 899 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170000CD")]
		public override Texture mainTexture
		{
			[Token(Token = "0x600031D")]
			[Address(RVA = "0x1AAB60", Offset = "0x1A9F60", VA = "0x101AAB60", Slot = "35")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x06000384 RID: 900 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000385 RID: 901 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000CE")]
		public override Material material
		{
			[Token(Token = "0x600031E")]
			[Address(RVA = "0x1AAC60", Offset = "0x1AA060", VA = "0x101AAC60", Slot = "32")]
			get
			{
				return null;
			}
			[Token(Token = "0x600031F")]
			[Address(RVA = "0x1AB080", Offset = "0x1AA480", VA = "0x101AB080", Slot = "33")]
			set
			{
			}
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x06000386 RID: 902 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000387 RID: 903 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000CF")]
		public Material sharedMaterial
		{
			[Token(Token = "0x6000320")]
			[Address(RVA = "0x1AA070", Offset = "0x1A9470", VA = "0x101AA070")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000321")]
			[Address(RVA = "0x1AA7C0", Offset = "0x1A9BC0", VA = "0x101AA7C0")]
			set
			{
			}
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x06000388 RID: 904 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000389 RID: 905 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000D0")]
		public Material fallbackMaterial
		{
			[Token(Token = "0x6000322")]
			[Address(RVA = "0x1AAB30", Offset = "0x1A9F30", VA = "0x101AAB30")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000323")]
			[Address(RVA = "0x1AAEF0", Offset = "0x1AA2F0", VA = "0x101AAEF0")]
			set
			{
			}
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x0600038A RID: 906 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x0600038B RID: 907 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000D1")]
		public Material fallbackSourceMaterial
		{
			[Token(Token = "0x6000324")]
			[Address(RVA = "0x1A90C0", Offset = "0x1A84C0", VA = "0x101A90C0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000325")]
			[Address(RVA = "0x1A9140", Offset = "0x1A8540", VA = "0x101A9140")]
			set
			{
			}
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x0600038C RID: 908 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170000D2")]
		public override Material materialForRendering
		{
			[Token(Token = "0x6000326")]
			[Address(RVA = "0x1AAC00", Offset = "0x1AA000", VA = "0x101AAC00", Slot = "34")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x0600038D RID: 909 RVA: 0x000034C8 File Offset: 0x000016C8
		// (set) Token: 0x0600038E RID: 910 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000D3")]
		public bool isDefaultMaterial
		{
			[Token(Token = "0x6000327")]
			[Address(RVA = "0x1AAB50", Offset = "0x1A9F50", VA = "0x101AAB50")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000328")]
			[Address(RVA = "0x1AB060", Offset = "0x1AA460", VA = "0x101AB060")]
			set
			{
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x0600038F RID: 911 RVA: 0x000034E0 File Offset: 0x000016E0
		// (set) Token: 0x06000390 RID: 912 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000D4")]
		public float padding
		{
			[Token(Token = "0x6000329")]
			[Address(RVA = "0x1AAE50", Offset = "0x1AA250", VA = "0x101AAE50")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x600032A")]
			[Address(RVA = "0x1AB170", Offset = "0x1AA570", VA = "0x101AB170")]
			set
			{
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x06000391 RID: 913 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000392 RID: 914 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000D5")]
		public Mesh mesh
		{
			[Token(Token = "0x600032B")]
			[Address(RVA = "0x1AADB0", Offset = "0x1AA1B0", VA = "0x101AADB0")]
			get
			{
				return null;
			}
			[Token(Token = "0x600032C")]
			[Address(RVA = "0x1AB150", Offset = "0x1AA550", VA = "0x101AB150")]
			set
			{
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x06000393 RID: 915 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170000D6")]
		public TMP_Text textComponent
		{
			[Token(Token = "0x600032D")]
			[Address(RVA = "0x1AAE70", Offset = "0x1AA270", VA = "0x101AAE70")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000394 RID: 916 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600032E")]
		[Address(RVA = "0x1A9B70", Offset = "0x1A8F70", VA = "0x101A9B70")]
		public static TMP_SubMeshUI AddSubTextObject(TextMeshProUGUI textComponent, MaterialReference materialReference)
		{
			return null;
		}

		// Token: 0x06000395 RID: 917 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600032F")]
		[Address(RVA = "0x1AA5F0", Offset = "0x1A99F0", VA = "0x101AA5F0", Slot = "5")]
		protected override void OnEnable()
		{
		}

		// Token: 0x06000396 RID: 918 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000330")]
		[Address(RVA = "0x1AA540", Offset = "0x1A9940", VA = "0x101AA540", Slot = "7")]
		protected override void OnDisable()
		{
		}

		// Token: 0x06000397 RID: 919 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000331")]
		[Address(RVA = "0x1AA340", Offset = "0x1A9740", VA = "0x101AA340", Slot = "8")]
		protected override void OnDestroy()
		{
		}

		// Token: 0x06000398 RID: 920 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000332")]
		[Address(RVA = "0x1AA650", Offset = "0x1A9A50", VA = "0x101AA650", Slot = "12")]
		protected override void OnTransformParentChanged()
		{
		}

		// Token: 0x06000399 RID: 921 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000333")]
		[Address(RVA = "0x1AA080", Offset = "0x1A9480", VA = "0x101AA080", Slot = "58")]
		public override Material GetModifiedMaterial(Material baseMaterial)
		{
			return null;
		}

		// Token: 0x0600039A RID: 922 RVA: 0x000034F8 File Offset: 0x000016F8
		[Token(Token = "0x6000334")]
		[Address(RVA = "0x1AA1E0", Offset = "0x1A95E0", VA = "0x101AA1E0")]
		public float GetPaddingForMaterial()
		{
			return 0f;
		}

		// Token: 0x0600039B RID: 923 RVA: 0x00003510 File Offset: 0x00001710
		[Token(Token = "0x6000335")]
		[Address(RVA = "0x1AA160", Offset = "0x1A9560", VA = "0x101AA160")]
		public float GetPaddingForMaterial(Material mat)
		{
			return 0f;
		}

		// Token: 0x0600039C RID: 924 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000336")]
		[Address(RVA = "0x1AAAC0", Offset = "0x1A9EC0", VA = "0x101AAAC0")]
		public void UpdateMeshPadding(bool isExtraPadding, bool isUsingBold)
		{
		}

		// Token: 0x0600039D RID: 925 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000337")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "26")]
		public override void SetAllDirty()
		{
		}

		// Token: 0x0600039E RID: 926 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000338")]
		[Address(RVA = "0x1AA800", Offset = "0x1A9C00", VA = "0x101AA800", Slot = "28")]
		public override void SetVerticesDirty()
		{
		}

		// Token: 0x0600039F RID: 927 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000339")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "27")]
		public override void SetLayoutDirty()
		{
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600033A")]
		[Address(RVA = "0x1AA710", Offset = "0x1A9B10", VA = "0x101AA710", Slot = "29")]
		public override void SetMaterialDirty()
		{
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600033B")]
		[Address(RVA = "0x1AA750", Offset = "0x1A9B50", VA = "0x101AA750")]
		public void SetPivotDirty()
		{
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600033C")]
		[Address(RVA = "0x1AA260", Offset = "0x1A9660", VA = "0x101AA260")]
		private Transform GetRootCanvasTransform()
		{
			return null;
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600033D")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "59")]
		public override void Cull(Rect clipRect, bool validRect)
		{
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600033E")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "41")]
		protected override void UpdateGeometry()
		{
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600033F")]
		[Address(RVA = "0x1AA6A0", Offset = "0x1A9AA0", VA = "0x101AA6A0", Slot = "37")]
		public override void Rebuild(CanvasUpdate update)
		{
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000340")]
		[Address(RVA = "0x1AA6F0", Offset = "0x1A9AF0", VA = "0x101AA6F0")]
		public void RefreshMaterial()
		{
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000341")]
		[Address(RVA = "0x1AA8D0", Offset = "0x1A9CD0", VA = "0x101AA8D0", Slot = "40")]
		protected override void UpdateMaterial()
		{
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000342")]
		[Address(RVA = "0x1AA6E0", Offset = "0x1A9AE0", VA = "0x101AA6E0", Slot = "63")]
		public override void RecalculateClipping()
		{
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000343")]
		[Address(RVA = "0x1AA070", Offset = "0x1A9470", VA = "0x101AA070")]
		private Material GetMaterial()
		{
			return null;
		}

		// Token: 0x060003AA RID: 938 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000344")]
		[Address(RVA = "0x1A9F20", Offset = "0x1A9320", VA = "0x101A9F20")]
		private Material GetMaterial(Material mat)
		{
			return null;
		}

		// Token: 0x060003AB RID: 939 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000345")]
		[Address(RVA = "0x1A9E90", Offset = "0x1A9290", VA = "0x101A9E90")]
		private Material CreateMaterialInstance(Material source)
		{
			return null;
		}

		// Token: 0x060003AC RID: 940 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000346")]
		[Address(RVA = "0x1AA310", Offset = "0x1A9710", VA = "0x101AA310")]
		private Material GetSharedMaterial()
		{
			return null;
		}

		// Token: 0x060003AD RID: 941 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000347")]
		[Address(RVA = "0x1AA7C0", Offset = "0x1A9BC0", VA = "0x101AA7C0")]
		private void SetSharedMaterial(Material mat)
		{
		}

		// Token: 0x060003AE RID: 942 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000348")]
		[Address(RVA = "0x1A6BF0", Offset = "0x1A5FF0", VA = "0x101A6BF0")]
		public TMP_SubMeshUI()
		{
		}

		// Token: 0x04000353 RID: 851
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x40002D2")]
		[SerializeField]
		private TMP_FontAsset m_fontAsset;

		// Token: 0x04000354 RID: 852
		[FieldOffset(Offset = "0x74")]
		[Token(Token = "0x40002D3")]
		[SerializeField]
		private TMP_SpriteAsset m_spriteAsset;

		// Token: 0x04000355 RID: 853
		[FieldOffset(Offset = "0x78")]
		[Token(Token = "0x40002D4")]
		[SerializeField]
		private Material m_material;

		// Token: 0x04000356 RID: 854
		[FieldOffset(Offset = "0x7C")]
		[Token(Token = "0x40002D5")]
		[SerializeField]
		private Material m_sharedMaterial;

		// Token: 0x04000357 RID: 855
		[FieldOffset(Offset = "0x80")]
		[Token(Token = "0x40002D6")]
		private Material m_fallbackMaterial;

		// Token: 0x04000358 RID: 856
		[FieldOffset(Offset = "0x84")]
		[Token(Token = "0x40002D7")]
		private Material m_fallbackSourceMaterial;

		// Token: 0x04000359 RID: 857
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x40002D8")]
		[SerializeField]
		private bool m_isDefaultMaterial;

		// Token: 0x0400035A RID: 858
		[FieldOffset(Offset = "0x8C")]
		[Token(Token = "0x40002D9")]
		[SerializeField]
		private float m_padding;

		// Token: 0x0400035B RID: 859
		[FieldOffset(Offset = "0x90")]
		[Token(Token = "0x40002DA")]
		private Mesh m_mesh;

		// Token: 0x0400035C RID: 860
		[FieldOffset(Offset = "0x94")]
		[Token(Token = "0x40002DB")]
		[SerializeField]
		private TextMeshProUGUI m_TextComponent;

		// Token: 0x0400035D RID: 861
		[FieldOffset(Offset = "0x98")]
		[Token(Token = "0x40002DC")]
		[NonSerialized]
		private bool m_isRegisteredForEvents;

		// Token: 0x0400035E RID: 862
		[FieldOffset(Offset = "0x99")]
		[Token(Token = "0x40002DD")]
		private bool m_materialDirty;

		// Token: 0x0400035F RID: 863
		[FieldOffset(Offset = "0x9C")]
		[Token(Token = "0x40002DE")]
		[SerializeField]
		private int m_materialReferenceIndex;

		// Token: 0x04000360 RID: 864
		[FieldOffset(Offset = "0xA0")]
		[Token(Token = "0x40002DF")]
		private Transform m_RootCanvasTransform;
	}
}
