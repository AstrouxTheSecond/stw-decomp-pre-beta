using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine.U2D;

namespace UnityEngine.UI
{
	// Token: 0x02000024 RID: 36
	[Token(Token = "0x2000017")]
	[Attribute(Name = "AddComponentMenu", RVA = "0x24910", Offset = "0x23D10")]
	public class Image : MaskableGraphic, ISerializationCallbackReceiver, ILayoutElement, ICanvasRaycastFilter
	{
		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000130 RID: 304 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000131 RID: 305 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000040")]
		public Sprite sprite
		{
			[Token(Token = "0x6000103")]
			[Address(RVA = "0x1AAB40", Offset = "0x1A9F40", VA = "0x101AAB40")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000104")]
			[Address(RVA = "0x80AEC0", Offset = "0x80A2C0", VA = "0x1080AEC0")]
			set
			{
			}
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000105")]
		[Address(RVA = "0x803030", Offset = "0x802430", VA = "0x10803030")]
		public void DisableSpriteOptimizations()
		{
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000133 RID: 307 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000134 RID: 308 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000041")]
		public Sprite overrideSprite
		{
			[Token(Token = "0x6000106")]
			[Address(RVA = "0x80A810", Offset = "0x809C10", VA = "0x1080A810")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000107")]
			[Address(RVA = "0x80AD90", Offset = "0x80A190", VA = "0x1080AD90")]
			set
			{
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000135 RID: 309 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000042")]
		private Sprite activeSprite
		{
			[Token(Token = "0x6000108")]
			[Address(RVA = "0x80A210", Offset = "0x809610", VA = "0x1080A210")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000136 RID: 310 RVA: 0x00002538 File Offset: 0x00000738
		// (set) Token: 0x06000137 RID: 311 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000043")]
		public Image.Type type
		{
			[Token(Token = "0x6000109")]
			[Address(RVA = "0x1C6F00", Offset = "0x1C6300", VA = "0x101C6F00")]
			get
			{
				return Image.Type.Simple;
			}
			[Token(Token = "0x600010A")]
			[Address(RVA = "0x80B190", Offset = "0x80A590", VA = "0x1080B190")]
			set
			{
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000138 RID: 312 RVA: 0x00002550 File Offset: 0x00000750
		// (set) Token: 0x06000139 RID: 313 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000044")]
		public bool preserveAspect
		{
			[Token(Token = "0x600010B")]
			[Address(RVA = "0x1C6740", Offset = "0x1C5B40", VA = "0x101C6740")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x600010C")]
			[Address(RVA = "0x80AE60", Offset = "0x80A260", VA = "0x1080AE60")]
			set
			{
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x0600013A RID: 314 RVA: 0x00002568 File Offset: 0x00000768
		// (set) Token: 0x0600013B RID: 315 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000045")]
		public bool fillCenter
		{
			[Token(Token = "0x600010D")]
			[Address(RVA = "0x80A370", Offset = "0x809770", VA = "0x1080A370")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x600010E")]
			[Address(RVA = "0x80AC00", Offset = "0x80A000", VA = "0x1080AC00")]
			set
			{
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x0600013C RID: 316 RVA: 0x00002580 File Offset: 0x00000780
		// (set) Token: 0x0600013D RID: 317 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000046")]
		public Image.FillMethod fillMethod
		{
			[Token(Token = "0x600010F")]
			[Address(RVA = "0x1AAB30", Offset = "0x1A9F30", VA = "0x101AAB30")]
			get
			{
				return Image.FillMethod.Horizontal;
			}
			[Token(Token = "0x6000110")]
			[Address(RVA = "0x80ACC0", Offset = "0x80A0C0", VA = "0x1080ACC0")]
			set
			{
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x0600013E RID: 318 RVA: 0x00002598 File Offset: 0x00000798
		// (set) Token: 0x0600013F RID: 319 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000047")]
		public float fillAmount
		{
			[Token(Token = "0x6000111")]
			[Address(RVA = "0x1A28B0", Offset = "0x1A1CB0", VA = "0x101A28B0")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000112")]
			[Address(RVA = "0x80AB60", Offset = "0x809F60", VA = "0x1080AB60")]
			set
			{
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000140 RID: 320 RVA: 0x000025B0 File Offset: 0x000007B0
		// (set) Token: 0x06000141 RID: 321 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000048")]
		public bool fillClockwise
		{
			[Token(Token = "0x6000113")]
			[Address(RVA = "0x1AAB50", Offset = "0x1A9F50", VA = "0x101AAB50")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000114")]
			[Address(RVA = "0x80AC60", Offset = "0x80A060", VA = "0x1080AC60")]
			set
			{
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000142 RID: 322 RVA: 0x000025C8 File Offset: 0x000007C8
		// (set) Token: 0x06000143 RID: 323 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000049")]
		public int fillOrigin
		{
			[Token(Token = "0x6000115")]
			[Address(RVA = "0x1A2910", Offset = "0x1A1D10", VA = "0x101A2910")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000116")]
			[Address(RVA = "0x80AD30", Offset = "0x80A130", VA = "0x1080AD30")]
			set
			{
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000144 RID: 324 RVA: 0x000025E0 File Offset: 0x000007E0
		// (set) Token: 0x06000145 RID: 325 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700004A")]
		[Obsolete]
		public float eventAlphaThreshold
		{
			[Token(Token = "0x6000117")]
			[Address(RVA = "0x80A360", Offset = "0x809760", VA = "0x1080A360")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000118")]
			[Address(RVA = "0x80AB40", Offset = "0x809F40", VA = "0x1080AB40")]
			set
			{
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000146 RID: 326 RVA: 0x000025F8 File Offset: 0x000007F8
		// (set) Token: 0x06000147 RID: 327 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700004B")]
		public float alphaHitTestMinimumThreshold
		{
			[Token(Token = "0x6000119")]
			[Address(RVA = "0x80A280", Offset = "0x809680", VA = "0x1080A280")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x600011A")]
			[Address(RVA = "0x80AB20", Offset = "0x809F20", VA = "0x1080AB20")]
			set
			{
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000148 RID: 328 RVA: 0x00002610 File Offset: 0x00000810
		// (set) Token: 0x06000149 RID: 329 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700004C")]
		public bool useSpriteMesh
		{
			[Token(Token = "0x600011B")]
			[Address(RVA = "0x80AB10", Offset = "0x809F10", VA = "0x1080AB10")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x600011C")]
			[Address(RVA = "0x80B1F0", Offset = "0x80A5F0", VA = "0x1080B1F0")]
			set
			{
			}
		}

		// Token: 0x0600014A RID: 330 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600011D")]
		[Address(RVA = "0x80A1C0", Offset = "0x8095C0", VA = "0x1080A1C0")]
		protected Image()
		{
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x0600014B RID: 331 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700004D")]
		public static Material defaultETC1GraphicMaterial
		{
			[Token(Token = "0x600011E")]
			[Address(RVA = "0x80A290", Offset = "0x809690", VA = "0x1080A290")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x0600014C RID: 332 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700004E")]
		public override Texture mainTexture
		{
			[Token(Token = "0x600011F")]
			[Address(RVA = "0x80A440", Offset = "0x809840", VA = "0x1080A440", Slot = "35")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x0600014D RID: 333 RVA: 0x00002628 File Offset: 0x00000828
		[Token(Token = "0x1700004F")]
		public bool hasBorder
		{
			[Token(Token = "0x6000120")]
			[Address(RVA = "0x80A380", Offset = "0x809780", VA = "0x1080A380")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x0600014E RID: 334 RVA: 0x00002640 File Offset: 0x00000840
		// (set) Token: 0x0600014F RID: 335 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000050")]
		public float pixelsPerUnitMultiplier
		{
			[Token(Token = "0x6000121")]
			[Address(RVA = "0x80A820", Offset = "0x809C20", VA = "0x1080A820")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000122")]
			[Address(RVA = "0x80ADF0", Offset = "0x80A1F0", VA = "0x1080ADF0")]
			set
			{
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000150 RID: 336 RVA: 0x00002658 File Offset: 0x00000858
		[Token(Token = "0x17000051")]
		public float pixelsPerUnit
		{
			[Token(Token = "0x6000123")]
			[Address(RVA = "0x80A830", Offset = "0x809C30", VA = "0x1080A830")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000151 RID: 337 RVA: 0x00002670 File Offset: 0x00000870
		[Token(Token = "0x17000052")]
		protected float multipliedPixelsPerUnit
		{
			[Token(Token = "0x6000124")]
			[Address(RVA = "0x80A7E0", Offset = "0x809BE0", VA = "0x1080A7E0")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000152 RID: 338 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000153 RID: 339 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000053")]
		public override Material material
		{
			[Token(Token = "0x6000125")]
			[Address(RVA = "0x80A5D0", Offset = "0x8099D0", VA = "0x1080A5D0", Slot = "32")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000126")]
			[Address(RVA = "0x800F60", Offset = "0x800360", VA = "0x10800F60", Slot = "33")]
			set
			{
			}
		}

		// Token: 0x06000154 RID: 340 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000127")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "77")]
		public virtual void OnBeforeSerialize()
		{
		}

		// Token: 0x06000155 RID: 341 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000128")]
		[Address(RVA = "0x808880", Offset = "0x807C80", VA = "0x10808880", Slot = "78")]
		public virtual void OnAfterDeserialize()
		{
		}

		// Token: 0x06000156 RID: 342 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000129")]
		[Address(RVA = "0x808C60", Offset = "0x808060", VA = "0x10808C60")]
		private void PreserveSpriteAspectRatio(ref Rect rect, Vector2 spriteSize)
		{
		}

		// Token: 0x06000157 RID: 343 RVA: 0x00002688 File Offset: 0x00000888
		[Token(Token = "0x600012A")]
		[Address(RVA = "0x807B30", Offset = "0x806F30", VA = "0x10807B30")]
		private Vector4 GetDrawingDimensions(bool shouldPreserveAspect)
		{
			return default(Vector4);
		}

		// Token: 0x06000158 RID: 344 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600012B")]
		[Address(RVA = "0x8098E0", Offset = "0x808CE0", VA = "0x108098E0", Slot = "45")]
		public override void SetNativeSize()
		{
		}

		// Token: 0x06000159 RID: 345 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600012C")]
		[Address(RVA = "0x808B60", Offset = "0x807F60", VA = "0x10808B60", Slot = "44")]
		protected override void OnPopulateMesh(VertexHelper toFill)
		{
		}

		// Token: 0x0600015A RID: 346 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600012D")]
		[Address(RVA = "0x809C20", Offset = "0x809020", VA = "0x10809C20")]
		private void TrackSprite()
		{
		}

		// Token: 0x0600015B RID: 347 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600012E")]
		[Address(RVA = "0x808B40", Offset = "0x807F40", VA = "0x10808B40", Slot = "5")]
		protected override void OnEnable()
		{
		}

		// Token: 0x0600015C RID: 348 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600012F")]
		[Address(RVA = "0x808A80", Offset = "0x807E80", VA = "0x10808A80", Slot = "7")]
		protected override void OnDisable()
		{
		}

		// Token: 0x0600015D RID: 349 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000130")]
		[Address(RVA = "0x809E80", Offset = "0x809280", VA = "0x10809E80", Slot = "40")]
		protected override void UpdateMaterial()
		{
		}

		// Token: 0x0600015E RID: 350 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000131")]
		[Address(RVA = "0x808940", Offset = "0x807D40", VA = "0x10808940", Slot = "15")]
		protected override void OnCanvasHierarchyChanged()
		{
		}

		// Token: 0x0600015F RID: 351 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000132")]
		[Address(RVA = "0x804540", Offset = "0x803940", VA = "0x10804540")]
		private void GenerateSimpleSprite(VertexHelper vh, bool lPreserveAspect)
		{
		}

		// Token: 0x06000160 RID: 352 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000133")]
		[Address(RVA = "0x805260", Offset = "0x804660", VA = "0x10805260")]
		private void GenerateSprite(VertexHelper vh, bool lPreserveAspect)
		{
		}

		// Token: 0x06000161 RID: 353 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000134")]
		[Address(RVA = "0x804900", Offset = "0x803D00", VA = "0x10804900")]
		private void GenerateSlicedSprite(VertexHelper toFill)
		{
		}

		// Token: 0x06000162 RID: 354 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000135")]
		[Address(RVA = "0x805790", Offset = "0x804B90", VA = "0x10805790")]
		private void GenerateTiledSprite(VertexHelper toFill)
		{
		}

		// Token: 0x06000163 RID: 355 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000136")]
		[Address(RVA = "0x802EE0", Offset = "0x8022E0", VA = "0x10802EE0")]
		private static void AddQuad(VertexHelper vertexHelper, Vector3[] quadPositions, Color32 color, Vector3[] quadUVs)
		{
		}

		// Token: 0x06000164 RID: 356 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000137")]
		[Address(RVA = "0x802C40", Offset = "0x802040", VA = "0x10802C40")]
		private static void AddQuad(VertexHelper vertexHelper, Vector2 posMin, Vector2 posMax, Color32 color, Vector2 uvMin, Vector2 uvMax)
		{
		}

		// Token: 0x06000165 RID: 357 RVA: 0x000026A0 File Offset: 0x000008A0
		[Token(Token = "0x6000138")]
		[Address(RVA = "0x8078D0", Offset = "0x806CD0", VA = "0x108078D0")]
		private Vector4 GetAdjustedBorders(Vector4 border, Rect adjustedRect)
		{
			return default(Vector4);
		}

		// Token: 0x06000166 RID: 358 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000139")]
		[Address(RVA = "0x803040", Offset = "0x802440", VA = "0x10803040")]
		private void GenerateFilledSprite(VertexHelper toFill, bool preserveAspect)
		{
		}

		// Token: 0x06000167 RID: 359 RVA: 0x000026B8 File Offset: 0x000008B8
		[Token(Token = "0x600013A")]
		[Address(RVA = "0x808E40", Offset = "0x808240", VA = "0x10808E40")]
		private static bool RadialCut(Vector3[] xy, Vector3[] uv, float fill, bool invert, int corner)
		{
			return default(bool);
		}

		// Token: 0x06000168 RID: 360 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600013B")]
		[Address(RVA = "0x808FD0", Offset = "0x8083D0", VA = "0x10808FD0")]
		private static void RadialCut(Vector3[] xy, float cos, float sin, bool invert, int corner)
		{
		}

		// Token: 0x06000169 RID: 361 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600013C")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "79")]
		public virtual void CalculateLayoutInputHorizontal()
		{
		}

		// Token: 0x0600016A RID: 362 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600013D")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "80")]
		public virtual void CalculateLayoutInputVertical()
		{
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x0600016B RID: 363 RVA: 0x000026D0 File Offset: 0x000008D0
		[Token(Token = "0x17000054")]
		public virtual float minWidth
		{
			[Token(Token = "0x600013E")]
			[Address(RVA = "0x342520", Offset = "0x341920", VA = "0x10342520", Slot = "81")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x0600016C RID: 364 RVA: 0x000026E8 File Offset: 0x000008E8
		[Token(Token = "0x17000055")]
		public virtual float preferredWidth
		{
			[Token(Token = "0x600013F")]
			[Address(RVA = "0x80AA20", Offset = "0x809E20", VA = "0x1080AA20", Slot = "82")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x0600016D RID: 365 RVA: 0x00002700 File Offset: 0x00000900
		[Token(Token = "0x17000056")]
		public virtual float flexibleWidth
		{
			[Token(Token = "0x6000140")]
			[Address(RVA = "0x342270", Offset = "0x341670", VA = "0x10342270", Slot = "83")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x0600016E RID: 366 RVA: 0x00002718 File Offset: 0x00000918
		[Token(Token = "0x17000057")]
		public virtual float minHeight
		{
			[Token(Token = "0x6000141")]
			[Address(RVA = "0x342520", Offset = "0x341920", VA = "0x10342520", Slot = "84")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x0600016F RID: 367 RVA: 0x00002730 File Offset: 0x00000930
		[Token(Token = "0x17000058")]
		public virtual float preferredHeight
		{
			[Token(Token = "0x6000142")]
			[Address(RVA = "0x80A930", Offset = "0x809D30", VA = "0x1080A930", Slot = "85")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000170 RID: 368 RVA: 0x00002748 File Offset: 0x00000948
		[Token(Token = "0x17000059")]
		public virtual float flexibleHeight
		{
			[Token(Token = "0x6000143")]
			[Address(RVA = "0x342270", Offset = "0x341670", VA = "0x10342270", Slot = "86")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000171 RID: 369 RVA: 0x00002760 File Offset: 0x00000960
		[Token(Token = "0x1700005A")]
		public virtual int layoutPriority
		{
			[Token(Token = "0x6000144")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "87")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000172 RID: 370 RVA: 0x00002778 File Offset: 0x00000978
		[Token(Token = "0x6000145")]
		[Address(RVA = "0x807F10", Offset = "0x807310", VA = "0x10807F10", Slot = "88")]
		public virtual bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera)
		{
			return default(bool);
		}

		// Token: 0x06000173 RID: 371 RVA: 0x00002790 File Offset: 0x00000990
		[Token(Token = "0x6000146")]
		[Address(RVA = "0x808340", Offset = "0x807740", VA = "0x10808340")]
		private Vector2 MapCoordinate(Vector2 local, Rect rect)
		{
			return default(Vector2);
		}

		// Token: 0x06000174 RID: 372 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000147")]
		[Address(RVA = "0x809770", Offset = "0x808B70", VA = "0x10809770")]
		private static void RebuildImage(SpriteAtlas spriteAtlas)
		{
		}

		// Token: 0x06000175 RID: 373 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000148")]
		[Address(RVA = "0x809B10", Offset = "0x808F10", VA = "0x10809B10")]
		private static void TrackImage(Image g)
		{
		}

		// Token: 0x06000176 RID: 374 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000149")]
		[Address(RVA = "0x809E10", Offset = "0x809210", VA = "0x10809E10")]
		private static void UnTrackImage(Image g)
		{
		}

		// Token: 0x06000177 RID: 375 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600014A")]
		[Address(RVA = "0x808A50", Offset = "0x807E50", VA = "0x10808A50", Slot = "13")]
		protected override void OnDidApplyAnimationProperties()
		{
		}

		// Token: 0x06000178 RID: 376 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600014B")]
		[Address(RVA = "0x80A100", Offset = "0x809500", VA = "0x1080A100")]
		static Image()
		{
		}

		// Token: 0x0400008D RID: 141
		[Token(Token = "0x400006C")]
		protected static Material s_ETC1DefaultUI;

		// Token: 0x0400008E RID: 142
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x400006D")]
		[SerializeField]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x24980", Offset = "0x23D80")]
		private Sprite m_Sprite;

		// Token: 0x0400008F RID: 143
		[FieldOffset(Offset = "0x74")]
		[Token(Token = "0x400006E")]
		[NonSerialized]
		private Sprite m_OverrideSprite;

		// Token: 0x04000090 RID: 144
		[FieldOffset(Offset = "0x78")]
		[Token(Token = "0x400006F")]
		[SerializeField]
		private Image.Type m_Type;

		// Token: 0x04000091 RID: 145
		[FieldOffset(Offset = "0x7C")]
		[Token(Token = "0x4000070")]
		[SerializeField]
		private bool m_PreserveAspect;

		// Token: 0x04000092 RID: 146
		[FieldOffset(Offset = "0x7D")]
		[Token(Token = "0x4000071")]
		[SerializeField]
		private bool m_FillCenter;

		// Token: 0x04000093 RID: 147
		[FieldOffset(Offset = "0x80")]
		[Token(Token = "0x4000072")]
		[SerializeField]
		private Image.FillMethod m_FillMethod;

		// Token: 0x04000094 RID: 148
		[FieldOffset(Offset = "0x84")]
		[Token(Token = "0x4000073")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x24BA0", Offset = "0x23FA0")]
		private float m_FillAmount;

		// Token: 0x04000095 RID: 149
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x4000074")]
		[SerializeField]
		private bool m_FillClockwise;

		// Token: 0x04000096 RID: 150
		[FieldOffset(Offset = "0x8C")]
		[Token(Token = "0x4000075")]
		[SerializeField]
		private int m_FillOrigin;

		// Token: 0x04000097 RID: 151
		[FieldOffset(Offset = "0x90")]
		[Token(Token = "0x4000076")]
		private float m_AlphaHitTestMinimumThreshold;

		// Token: 0x04000098 RID: 152
		[FieldOffset(Offset = "0x94")]
		[Token(Token = "0x4000077")]
		private bool m_Tracked;

		// Token: 0x04000099 RID: 153
		[FieldOffset(Offset = "0x95")]
		[Token(Token = "0x4000078")]
		[SerializeField]
		private bool m_UseSpriteMesh;

		// Token: 0x0400009A RID: 154
		[FieldOffset(Offset = "0x98")]
		[Token(Token = "0x4000079")]
		[SerializeField]
		private float m_PixelsPerUnitMultiplier;

		// Token: 0x0400009B RID: 155
		[FieldOffset(Offset = "0x9C")]
		[Token(Token = "0x400007A")]
		private float m_CachedReferencePixelsPerUnit;

		// Token: 0x0400009C RID: 156
		[Token(Token = "0x400007B")]
		private static readonly Vector2[] s_VertScratch;

		// Token: 0x0400009D RID: 157
		[Token(Token = "0x400007C")]
		private static readonly Vector2[] s_UVScratch;

		// Token: 0x0400009E RID: 158
		[Token(Token = "0x400007D")]
		private static readonly Vector3[] s_Xy;

		// Token: 0x0400009F RID: 159
		[Token(Token = "0x400007E")]
		private static readonly Vector3[] s_Uv;

		// Token: 0x040000A0 RID: 160
		[Token(Token = "0x400007F")]
		private static List<Image> m_TrackedTexturelessImages;

		// Token: 0x040000A1 RID: 161
		[Token(Token = "0x4000080")]
		private static bool s_Initialized;

		// Token: 0x02000025 RID: 37
		[Token(Token = "0x2000081")]
		public enum Type
		{
			// Token: 0x040000A3 RID: 163
			[Token(Token = "0x4000247")]
			Simple,
			// Token: 0x040000A4 RID: 164
			[Token(Token = "0x4000248")]
			Sliced,
			// Token: 0x040000A5 RID: 165
			[Token(Token = "0x4000249")]
			Tiled,
			// Token: 0x040000A6 RID: 166
			[Token(Token = "0x400024A")]
			Filled
		}

		// Token: 0x02000026 RID: 38
		[Token(Token = "0x2000082")]
		public enum FillMethod
		{
			// Token: 0x040000A8 RID: 168
			[Token(Token = "0x400024C")]
			Horizontal,
			// Token: 0x040000A9 RID: 169
			[Token(Token = "0x400024D")]
			Vertical,
			// Token: 0x040000AA RID: 170
			[Token(Token = "0x400024E")]
			Radial90,
			// Token: 0x040000AB RID: 171
			[Token(Token = "0x400024F")]
			Radial180,
			// Token: 0x040000AC RID: 172
			[Token(Token = "0x4000250")]
			Radial360
		}

		// Token: 0x02000027 RID: 39
		[Token(Token = "0x2000083")]
		public enum OriginHorizontal
		{
			// Token: 0x040000AE RID: 174
			[Token(Token = "0x4000252")]
			Left,
			// Token: 0x040000AF RID: 175
			[Token(Token = "0x4000253")]
			Right
		}

		// Token: 0x02000028 RID: 40
		[Token(Token = "0x2000084")]
		public enum OriginVertical
		{
			// Token: 0x040000B1 RID: 177
			[Token(Token = "0x4000255")]
			Bottom,
			// Token: 0x040000B2 RID: 178
			[Token(Token = "0x4000256")]
			Top
		}

		// Token: 0x02000029 RID: 41
		[Token(Token = "0x2000085")]
		public enum Origin90
		{
			// Token: 0x040000B4 RID: 180
			[Token(Token = "0x4000258")]
			BottomLeft,
			// Token: 0x040000B5 RID: 181
			[Token(Token = "0x4000259")]
			TopLeft,
			// Token: 0x040000B6 RID: 182
			[Token(Token = "0x400025A")]
			TopRight,
			// Token: 0x040000B7 RID: 183
			[Token(Token = "0x400025B")]
			BottomRight
		}

		// Token: 0x0200002A RID: 42
		[Token(Token = "0x2000086")]
		public enum Origin180
		{
			// Token: 0x040000B9 RID: 185
			[Token(Token = "0x400025D")]
			Bottom,
			// Token: 0x040000BA RID: 186
			[Token(Token = "0x400025E")]
			Left,
			// Token: 0x040000BB RID: 187
			[Token(Token = "0x400025F")]
			Top,
			// Token: 0x040000BC RID: 188
			[Token(Token = "0x4000260")]
			Right
		}

		// Token: 0x0200002B RID: 43
		[Token(Token = "0x2000087")]
		public enum Origin360
		{
			// Token: 0x040000BE RID: 190
			[Token(Token = "0x4000262")]
			Bottom,
			// Token: 0x040000BF RID: 191
			[Token(Token = "0x4000263")]
			Right,
			// Token: 0x040000C0 RID: 192
			[Token(Token = "0x4000264")]
			Top,
			// Token: 0x040000C1 RID: 193
			[Token(Token = "0x4000265")]
			Left
		}
	}
}
