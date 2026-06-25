using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000019 RID: 25
	[Token(Token = "0x2000019")]
	[RequiredByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x2A30", Offset = "0x1E30")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x2A30", Offset = "0x1E30")]
	[Serializable]
	[StructLayout(0)]
	public sealed class GUIStyle
	{
		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000136 RID: 310 RVA: 0x0000216E File Offset: 0x0000036E
		// (set) Token: 0x06000137 RID: 311 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x1700004C")]
		[NativeProperty]
		internal string rawName
		{
			[Token(Token = "0x6000136")]
			[Address(RVA = "0xBAA9F0", Offset = "0xBA9DF0", VA = "0x10BAA9F0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000137")]
			[Address(RVA = "0xBAAD00", Offset = "0xBAA100", VA = "0x10BAAD00")]
			set
			{
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000138 RID: 312 RVA: 0x0000216E File Offset: 0x0000036E
		[Token(Token = "0x1700004D")]
		[NativeProperty]
		public Font font
		{
			[Token(Token = "0x6000138")]
			[Address(RVA = "0xBAA5F0", Offset = "0xBA99F0", VA = "0x10BAA5F0")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000139 RID: 313 RVA: 0x00002774 File Offset: 0x00000974
		[Token(Token = "0x1700004E")]
		[NativeProperty]
		public ImagePosition imagePosition
		{
			[Token(Token = "0x6000139")]
			[Address(RVA = "0xBAA620", Offset = "0xBA9A20", VA = "0x10BAA620")]
			get
			{
				return ImagePosition.ImageLeft;
			}
		}

		// Token: 0x1700004F RID: 79
		// (set) Token: 0x0600013A RID: 314 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x1700004F")]
		[NativeProperty]
		public TextAnchor alignment
		{
			[Token(Token = "0x600013A")]
			[Address(RVA = "0xBAABD0", Offset = "0xBA9FD0", VA = "0x10BAABD0")]
			set
			{
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x0600013B RID: 315 RVA: 0x0000278C File Offset: 0x0000098C
		// (set) Token: 0x0600013C RID: 316 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000050")]
		[NativeProperty]
		public bool wordWrap
		{
			[Token(Token = "0x600013B")]
			[Address(RVA = "0xBAAA80", Offset = "0xBA9E80", VA = "0x10BAAA80")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x600013C")]
			[Address(RVA = "0xBAADC0", Offset = "0xBAA1C0", VA = "0x10BAADC0")]
			set
			{
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x0600013D RID: 317 RVA: 0x000027A4 File Offset: 0x000009A4
		// (set) Token: 0x0600013E RID: 318 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000051")]
		[NativeProperty]
		public Vector2 contentOffset
		{
			[Token(Token = "0x600013D")]
			[Address(RVA = "0xBAA550", Offset = "0xBA9950", VA = "0x10BAA550")]
			get
			{
				return default(Vector2);
			}
			[Token(Token = "0x600013E")]
			[Address(RVA = "0xBAAC30", Offset = "0xBAA030", VA = "0x10BAAC30")]
			set
			{
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x0600013F RID: 319 RVA: 0x000027BC File Offset: 0x000009BC
		[Token(Token = "0x17000052")]
		[NativeProperty]
		public float fixedWidth
		{
			[Token(Token = "0x600013F")]
			[Address(RVA = "0xBAA5C0", Offset = "0xBA99C0", VA = "0x10BAA5C0")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000140 RID: 320 RVA: 0x000027D4 File Offset: 0x000009D4
		[Token(Token = "0x17000053")]
		[NativeProperty]
		public float fixedHeight
		{
			[Token(Token = "0x6000140")]
			[Address(RVA = "0xBAA590", Offset = "0xBA9990", VA = "0x10BAA590")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000141 RID: 321 RVA: 0x000027EC File Offset: 0x000009EC
		// (set) Token: 0x06000142 RID: 322 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000054")]
		[NativeProperty]
		public bool stretchWidth
		{
			[Token(Token = "0x6000141")]
			[Address(RVA = "0xBAAA50", Offset = "0xBA9E50", VA = "0x10BAAA50")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000142")]
			[Address(RVA = "0xBAAD90", Offset = "0xBAA190", VA = "0x10BAAD90")]
			set
			{
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000143 RID: 323 RVA: 0x00002804 File Offset: 0x00000A04
		// (set) Token: 0x06000144 RID: 324 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000055")]
		[NativeProperty]
		public bool stretchHeight
		{
			[Token(Token = "0x6000143")]
			[Address(RVA = "0xBAAA20", Offset = "0xBA9E20", VA = "0x10BAAA20")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000144")]
			[Address(RVA = "0xBAAD60", Offset = "0xBAA160", VA = "0x10BAAD60")]
			set
			{
			}
		}

		// Token: 0x17000056 RID: 86
		// (set) Token: 0x06000145 RID: 325 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000056")]
		[NativeProperty]
		public int fontSize
		{
			[Token(Token = "0x6000145")]
			[Address(RVA = "0xBAAC60", Offset = "0xBAA060", VA = "0x10BAAC60")]
			set
			{
			}
		}

		// Token: 0x17000057 RID: 87
		// (set) Token: 0x06000146 RID: 326 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000057")]
		[NativeProperty]
		public FontStyle fontStyle
		{
			[Token(Token = "0x6000146")]
			[Address(RVA = "0xBAAC90", Offset = "0xBAA090", VA = "0x10BAAC90")]
			set
			{
			}
		}

		// Token: 0x17000058 RID: 88
		// (set) Token: 0x06000147 RID: 327 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000058")]
		[NativeProperty]
		public bool richText
		{
			[Token(Token = "0x6000147")]
			[Address(RVA = "0xBAAD30", Offset = "0xBAA130", VA = "0x10BAAD30")]
			set
			{
			}
		}

		// Token: 0x17000059 RID: 89
		// (set) Token: 0x06000148 RID: 328 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000059")]
		[NativeProperty]
		internal Vector2 Internal_clipOffset
		{
			[Token(Token = "0x6000148")]
			[Address(RVA = "0xBAABA0", Offset = "0xBA9FA0", VA = "0x10BAABA0")]
			set
			{
			}
		}

		// Token: 0x06000149 RID: 329 RVA: 0x0000281C File Offset: 0x00000A1C
		[Token(Token = "0x6000149")]
		[Address(RVA = "0xBA9E70", Offset = "0xBA9270", VA = "0x10BA9E70")]
		[FreeFunction]
		private static IntPtr Internal_Create(GUIStyle self)
		{
			return 0;
		}

		// Token: 0x0600014A RID: 330 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600014A")]
		[Address(RVA = "0xBA9EA0", Offset = "0xBA92A0", VA = "0x10BA9EA0")]
		[FreeFunction]
		private static void Internal_Destroy(IntPtr self)
		{
		}

		// Token: 0x0600014B RID: 331 RVA: 0x00002834 File Offset: 0x00000A34
		[Token(Token = "0x600014B")]
		[Address(RVA = "0xBA9CB0", Offset = "0xBA90B0", VA = "0x10BA9CB0")]
		[FreeFunction]
		private IntPtr GetStyleStatePtr(int idx)
		{
			return 0;
		}

		// Token: 0x0600014C RID: 332 RVA: 0x0000284C File Offset: 0x00000A4C
		[Token(Token = "0x600014C")]
		[Address(RVA = "0xBA9C80", Offset = "0xBA9080", VA = "0x10BA9C80")]
		[FreeFunction]
		private IntPtr GetRectOffsetPtr(int idx)
		{
			return 0;
		}

		// Token: 0x0600014D RID: 333 RVA: 0x00002864 File Offset: 0x00000A64
		[Token(Token = "0x600014D")]
		[Address(RVA = "0xBAA230", Offset = "0xBA9630", VA = "0x10BAA230")]
		[FreeFunction]
		private static float Internal_GetLineHeight(IntPtr target)
		{
			return 0f;
		}

		// Token: 0x0600014E RID: 334 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600014E")]
		[Address(RVA = "0xBAA0B0", Offset = "0xBA94B0", VA = "0x10BAA0B0")]
		[FreeFunction]
		private void Internal_Draw(Rect screenRect, GUIContent content, bool isHover, bool isActive, bool on, bool hasKeyboardFocus)
		{
		}

		// Token: 0x0600014F RID: 335 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600014F")]
		[Address(RVA = "0xBA9F10", Offset = "0xBA9310", VA = "0x10BA9F10")]
		[FreeFunction]
		private void Internal_Draw2(Rect position, GUIContent content, int controlID, bool on)
		{
		}

		// Token: 0x06000150 RID: 336 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000150")]
		[Address(RVA = "0xBA9F90", Offset = "0xBA9390", VA = "0x10BA9F90")]
		[FreeFunction]
		private void Internal_DrawCursor(Rect position, GUIContent content, int pos, Color cursorColor)
		{
		}

		// Token: 0x06000151 RID: 337 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000151")]
		[Address(RVA = "0xBAA020", Offset = "0xBA9420", VA = "0x10BAA020")]
		[FreeFunction]
		private void Internal_DrawWithTextSelection(Rect screenRect, GUIContent content, bool isHover, bool isActive, bool on, bool hasKeyboardFocus, bool drawSelectionAsComposition, int cursorFirst, int cursorLast, Color cursorColor, Color selectionColor)
		{
		}

		// Token: 0x06000152 RID: 338 RVA: 0x0000287C File Offset: 0x00000A7C
		[Token(Token = "0x6000152")]
		[Address(RVA = "0xBAA160", Offset = "0xBA9560", VA = "0x10BAA160")]
		[FreeFunction]
		internal Vector2 Internal_GetCursorPixelPosition(Rect position, GUIContent content, int cursorStringIndex)
		{
			return default(Vector2);
		}

		// Token: 0x06000153 RID: 339 RVA: 0x00002894 File Offset: 0x00000A94
		[Token(Token = "0x6000153")]
		[Address(RVA = "0xBAA1F0", Offset = "0xBA95F0", VA = "0x10BAA1F0")]
		[FreeFunction]
		internal int Internal_GetCursorStringIndex(Rect position, GUIContent content, Vector2 cursorPixelPosition)
		{
			return 0;
		}

		// Token: 0x06000154 RID: 340 RVA: 0x0000216E File Offset: 0x0000036E
		[Token(Token = "0x6000154")]
		[Address(RVA = "0xBAA2A0", Offset = "0xBA96A0", VA = "0x10BAA2A0")]
		[FreeFunction]
		internal string Internal_GetSelectedRenderedText(Rect localPosition, GUIContent mContent, int selectIndex, int cursorIndex)
		{
			return null;
		}

		// Token: 0x06000155 RID: 341 RVA: 0x000028AC File Offset: 0x00000AAC
		[Token(Token = "0x6000155")]
		[Address(RVA = "0xBA9E20", Offset = "0xBA9220", VA = "0x10BA9E20")]
		[FreeFunction]
		internal Vector2 Internal_CalcSize(GUIContent content)
		{
			return default(Vector2);
		}

		// Token: 0x06000156 RID: 342 RVA: 0x000028C4 File Offset: 0x00000AC4
		[Token(Token = "0x6000156")]
		[Address(RVA = "0xBA9DA0", Offset = "0xBA91A0", VA = "0x10BA9DA0")]
		[FreeFunction]
		internal Vector2 Internal_CalcSizeWithConstraints(GUIContent content, Vector2 maxSize)
		{
			return default(Vector2);
		}

		// Token: 0x06000157 RID: 343 RVA: 0x000028DC File Offset: 0x00000ADC
		[Token(Token = "0x6000157")]
		[Address(RVA = "0xBA8E90", Offset = "0xBA8290", VA = "0x10BA8E90")]
		[FreeFunction]
		private float Internal_CalcHeight(GUIContent content, float width)
		{
			return 0f;
		}

		// Token: 0x06000158 RID: 344 RVA: 0x000028F4 File Offset: 0x00000AF4
		[Token(Token = "0x6000158")]
		[Address(RVA = "0xBA9D10", Offset = "0xBA9110", VA = "0x10BA9D10")]
		[FreeFunction]
		private Vector2 Internal_CalcMinMaxWidth(GUIContent content)
		{
			return default(Vector2);
		}

		// Token: 0x06000159 RID: 345 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000159")]
		[Address(RVA = "0xBAA340", Offset = "0xBA9740", VA = "0x10BAA340")]
		[FreeFunction]
		internal static void SetMouseTooltip(string tooltip, Rect screenRect)
		{
		}

		// Token: 0x0600015A RID: 346 RVA: 0x0000290C File Offset: 0x00000B0C
		[Token(Token = "0x600015A")]
		[Address(RVA = "0xBAA0F0", Offset = "0xBA94F0", VA = "0x10BAA0F0")]
		[FreeFunction]
		private static float Internal_GetCursorFlashOffset()
		{
			return 0f;
		}

		// Token: 0x0600015B RID: 347 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600015B")]
		[Address(RVA = "0xBAA2E0", Offset = "0xBA96E0", VA = "0x10BAA2E0")]
		[FreeFunction]
		internal static void SetDefaultFont(Font font)
		{
		}

		// Token: 0x0600015C RID: 348 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600015C")]
		[Address(RVA = "0xBAA4A0", Offset = "0xBA98A0", VA = "0x10BAA4A0")]
		public GUIStyle()
		{
		}

		// Token: 0x0600015D RID: 349 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600015D")]
		[Address(RVA = "0xBA9AB0", Offset = "0xBA8EB0", VA = "0x10BA9AB0", Slot = "1")]
		protected override void Finalize()
		{
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x0600015E RID: 350 RVA: 0x0000216E File Offset: 0x0000036E
		// (set) Token: 0x0600015F RID: 351 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x1700005A")]
		public string name
		{
			[Token(Token = "0x600015E")]
			[Address(RVA = "0xBAA820", Offset = "0xBA9C20", VA = "0x10BAA820")]
			get
			{
				return null;
			}
			[Token(Token = "0x600015F")]
			[Address(RVA = "0xBAACC0", Offset = "0xBAA0C0", VA = "0x10BAACC0")]
			set
			{
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000160 RID: 352 RVA: 0x0000216E File Offset: 0x0000036E
		[Token(Token = "0x1700005B")]
		public GUIStyleState normal
		{
			[Token(Token = "0x6000160")]
			[Address(RVA = "0xBAA8F0", Offset = "0xBA9CF0", VA = "0x10BAA8F0")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000161 RID: 353 RVA: 0x0000216E File Offset: 0x0000036E
		[Token(Token = "0x1700005C")]
		public RectOffset margin
		{
			[Token(Token = "0x6000161")]
			[Address(RVA = "0xBAA7A0", Offset = "0xBA9BA0", VA = "0x10BAA7A0")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000162 RID: 354 RVA: 0x0000216E File Offset: 0x0000036E
		[Token(Token = "0x1700005D")]
		public RectOffset padding
		{
			[Token(Token = "0x6000162")]
			[Address(RVA = "0xBAA970", Offset = "0xBA9D70", VA = "0x10BAA970")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000163 RID: 355 RVA: 0x00002924 File Offset: 0x00000B24
		[Token(Token = "0x1700005E")]
		public float lineHeight
		{
			[Token(Token = "0x6000163")]
			[Address(RVA = "0xBAA700", Offset = "0xBA9B00", VA = "0x10BAA700")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x06000164 RID: 356 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000164")]
		[Address(RVA = "0xBA9810", Offset = "0xBA8C10", VA = "0x10BA9810")]
		public void Draw(Rect position, bool isHover, bool isActive, bool on, bool hasKeyboardFocus)
		{
		}

		// Token: 0x06000165 RID: 357 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000165")]
		[Address(RVA = "0xBA99A0", Offset = "0xBA8DA0", VA = "0x10BA99A0")]
		public void Draw(Rect position, GUIContent content, bool isHover, bool isActive, bool on, bool hasKeyboardFocus)
		{
		}

		// Token: 0x06000166 RID: 358 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000166")]
		[Address(RVA = "0xBA9A80", Offset = "0xBA8E80", VA = "0x10BA9A80")]
		public void Draw(Rect position, GUIContent content, int controlID)
		{
		}

		// Token: 0x06000167 RID: 359 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000167")]
		[Address(RVA = "0xBA9970", Offset = "0xBA8D70", VA = "0x10BA9970")]
		public void Draw(Rect position, GUIContent content, int controlID, bool on)
		{
		}

		// Token: 0x06000168 RID: 360 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000168")]
		[Address(RVA = "0xBA98A0", Offset = "0xBA8CA0", VA = "0x10BA98A0")]
		public void Draw(Rect position, GUIContent content, int controlID, bool on, bool hover)
		{
		}

		// Token: 0x06000169 RID: 361 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000169")]
		[Address(RVA = "0xBA99F0", Offset = "0xBA8DF0", VA = "0x10BA99F0")]
		private void Draw(Rect position, GUIContent content, int controlId, bool isHover, bool isActive, bool on, bool hasKeyboardFocus)
		{
		}

		// Token: 0x0600016A RID: 362 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600016A")]
		[Address(RVA = "0xBA8FF0", Offset = "0xBA83F0", VA = "0x10BA8FF0")]
		public void DrawCursor(Rect position, GUIContent content, int controlID, int character)
		{
		}

		// Token: 0x0600016B RID: 363 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600016B")]
		[Address(RVA = "0xBA93C0", Offset = "0xBA87C0", VA = "0x10BA93C0")]
		internal void DrawWithTextSelection(Rect position, GUIContent content, bool isActive, bool hasKeyboardFocus, int firstSelectedCharacter, int lastSelectedCharacter, bool drawSelectionAsComposition, Color selectionColor)
		{
		}

		// Token: 0x0600016C RID: 364 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600016C")]
		[Address(RVA = "0xBA9260", Offset = "0xBA8660", VA = "0x10BA9260")]
		internal void DrawWithTextSelection(Rect position, GUIContent content, int controlID, int firstSelectedCharacter, int lastSelectedCharacter, bool drawSelectionAsComposition)
		{
		}

		// Token: 0x0600016D RID: 365 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600016D")]
		[Address(RVA = "0xBA96B0", Offset = "0xBA8AB0", VA = "0x10BA96B0")]
		public void DrawWithTextSelection(Rect position, GUIContent content, int controlID, int firstSelectedCharacter, int lastSelectedCharacter)
		{
		}

		// Token: 0x0600016E RID: 366 RVA: 0x0000216E File Offset: 0x0000036E
		[Token(Token = "0x600016E")]
		[Address(RVA = "0xBAAAB0", Offset = "0xBA9EB0", VA = "0x10BAAAB0")]
		public static implicit operator GUIStyle(string str)
		{
			return null;
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x0600016F RID: 367 RVA: 0x0000216E File Offset: 0x0000036E
		[Token(Token = "0x1700005F")]
		public static GUIStyle none
		{
			[Token(Token = "0x600016F")]
			[Address(RVA = "0xBAA860", Offset = "0xBA9C60", VA = "0x10BAA860")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000170 RID: 368 RVA: 0x0000293C File Offset: 0x00000B3C
		[Token(Token = "0x6000170")]
		[Address(RVA = "0xBA9BD0", Offset = "0xBA8FD0", VA = "0x10BA9BD0")]
		public Vector2 GetCursorPixelPosition(Rect position, GUIContent content, int cursorStringIndex)
		{
			return default(Vector2);
		}

		// Token: 0x06000171 RID: 369 RVA: 0x00002954 File Offset: 0x00000B54
		[Token(Token = "0x6000171")]
		[Address(RVA = "0xBA9C30", Offset = "0xBA9030", VA = "0x10BA9C30")]
		public int GetCursorStringIndex(Rect position, GUIContent content, Vector2 cursorPixelPosition)
		{
			return 0;
		}

		// Token: 0x06000172 RID: 370 RVA: 0x0000296C File Offset: 0x00000B6C
		[Token(Token = "0x6000172")]
		[Address(RVA = "0xBA8F90", Offset = "0xBA8390", VA = "0x10BA8F90")]
		public Vector2 CalcSize(GUIContent content)
		{
			return default(Vector2);
		}

		// Token: 0x06000173 RID: 371 RVA: 0x00002984 File Offset: 0x00000B84
		[Token(Token = "0x6000173")]
		[Address(RVA = "0xBA8F30", Offset = "0xBA8330", VA = "0x10BA8F30")]
		internal Vector2 CalcSizeWithConstraints(GUIContent content, Vector2 constraints)
		{
			return default(Vector2);
		}

		// Token: 0x06000174 RID: 372 RVA: 0x0000299C File Offset: 0x00000B9C
		[Token(Token = "0x6000174")]
		[Address(RVA = "0xBA8E90", Offset = "0xBA8290", VA = "0x10BA8E90")]
		public float CalcHeight(GUIContent content, float width)
		{
			return 0f;
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000175 RID: 373 RVA: 0x000029B4 File Offset: 0x00000BB4
		[Token(Token = "0x17000060")]
		public bool isHeightDependantOnWidth
		{
			[Token(Token = "0x6000175")]
			[Address(RVA = "0xBAA650", Offset = "0xBA9A50", VA = "0x10BAA650")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000176 RID: 374 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000176")]
		[Address(RVA = "0xBA8ED0", Offset = "0xBA82D0", VA = "0x10BA8ED0")]
		public void CalcMinMaxWidth(GUIContent content, out float minWidth, out float maxWidth)
		{
		}

		// Token: 0x06000177 RID: 375 RVA: 0x0000216E File Offset: 0x0000036E
		[Token(Token = "0x6000177")]
		[Address(RVA = "0xBAA3B0", Offset = "0xBA97B0", VA = "0x10BAA3B0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x06000178 RID: 376 RVA: 0x0000207E File Offset: 0x0000027E
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000178")]
		[Address(RVA = "0xBAA470", Offset = "0xBA9870", VA = "0x10BAA470")]
		static GUIStyle()
		{
		}

		// Token: 0x06000179 RID: 377 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000179")]
		[Address(RVA = "0xBAA520", Offset = "0xBA9920", VA = "0x10BAA520")]
		private void get_contentOffset_Injected(out Vector2 ret)
		{
		}

		// Token: 0x0600017A RID: 378 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600017A")]
		[Address(RVA = "0xBAAC00", Offset = "0xBAA000", VA = "0x10BAAC00")]
		private void set_contentOffset_Injected(ref Vector2 value)
		{
		}

		// Token: 0x0600017B RID: 379 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600017B")]
		[Address(RVA = "0xBAAB70", Offset = "0xBA9F70", VA = "0x10BAAB70")]
		private void set_Internal_clipOffset_Injected(ref Vector2 value)
		{
		}

		// Token: 0x0600017C RID: 380 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600017C")]
		[Address(RVA = "0xBAA070", Offset = "0xBA9470", VA = "0x10BAA070")]
		private void Internal_Draw_Injected(ref Rect screenRect, GUIContent content, bool isHover, bool isActive, bool on, bool hasKeyboardFocus)
		{
		}

		// Token: 0x0600017D RID: 381 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600017D")]
		[Address(RVA = "0xBA9ED0", Offset = "0xBA92D0", VA = "0x10BA9ED0")]
		private void Internal_Draw2_Injected(ref Rect position, GUIContent content, int controlID, bool on)
		{
		}

		// Token: 0x0600017E RID: 382 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600017E")]
		[Address(RVA = "0xBA9F50", Offset = "0xBA9350", VA = "0x10BA9F50")]
		private void Internal_DrawCursor_Injected(ref Rect position, GUIContent content, int pos, ref Color cursorColor)
		{
		}

		// Token: 0x0600017F RID: 383 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600017F")]
		[Address(RVA = "0xBA9FD0", Offset = "0xBA93D0", VA = "0x10BA9FD0")]
		private void Internal_DrawWithTextSelection_Injected(ref Rect screenRect, GUIContent content, bool isHover, bool isActive, bool on, bool hasKeyboardFocus, bool drawSelectionAsComposition, int cursorFirst, int cursorLast, ref Color cursorColor, ref Color selectionColor)
		{
		}

		// Token: 0x06000180 RID: 384 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000180")]
		[Address(RVA = "0xBAA120", Offset = "0xBA9520", VA = "0x10BAA120")]
		private void Internal_GetCursorPixelPosition_Injected(ref Rect position, GUIContent content, int cursorStringIndex, out Vector2 ret)
		{
		}

		// Token: 0x06000181 RID: 385 RVA: 0x000029CC File Offset: 0x00000BCC
		[Token(Token = "0x6000181")]
		[Address(RVA = "0xBAA1B0", Offset = "0xBA95B0", VA = "0x10BAA1B0")]
		private int Internal_GetCursorStringIndex_Injected(ref Rect position, GUIContent content, ref Vector2 cursorPixelPosition)
		{
			return 0;
		}

		// Token: 0x06000182 RID: 386 RVA: 0x0000216E File Offset: 0x0000036E
		[Token(Token = "0x6000182")]
		[Address(RVA = "0xBAA260", Offset = "0xBA9660", VA = "0x10BAA260")]
		private string Internal_GetSelectedRenderedText_Injected(ref Rect localPosition, GUIContent mContent, int selectIndex, int cursorIndex)
		{
			return null;
		}

		// Token: 0x06000183 RID: 387 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000183")]
		[Address(RVA = "0xBA9DF0", Offset = "0xBA91F0", VA = "0x10BA9DF0")]
		private void Internal_CalcSize_Injected(GUIContent content, out Vector2 ret)
		{
		}

		// Token: 0x06000184 RID: 388 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000184")]
		[Address(RVA = "0xBA9D60", Offset = "0xBA9160", VA = "0x10BA9D60")]
		private void Internal_CalcSizeWithConstraints_Injected(GUIContent content, ref Vector2 maxSize, out Vector2 ret)
		{
		}

		// Token: 0x06000185 RID: 389 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000185")]
		[Address(RVA = "0xBA9CE0", Offset = "0xBA90E0", VA = "0x10BA9CE0")]
		private void Internal_CalcMinMaxWidth_Injected(GUIContent content, out Vector2 ret)
		{
		}

		// Token: 0x06000186 RID: 390 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000186")]
		[Address(RVA = "0xBAA310", Offset = "0xBA9710", VA = "0x10BAA310")]
		private static void SetMouseTooltip_Injected(string tooltip, ref Rect screenRect)
		{
		}

		// Token: 0x04000094 RID: 148
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000094")]
		[NonSerialized]
		internal IntPtr m_Ptr;

		// Token: 0x04000095 RID: 149
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000095")]
		[NonSerialized]
		private GUIStyleState m_Normal;

		// Token: 0x04000096 RID: 150
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000096")]
		[NonSerialized]
		private GUIStyleState m_Hover;

		// Token: 0x04000097 RID: 151
		[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000097")]
		[NonSerialized]
		private GUIStyleState m_Active;

		// Token: 0x04000098 RID: 152
		[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000098")]
		[NonSerialized]
		private GUIStyleState m_Focused;

		// Token: 0x04000099 RID: 153
		[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000099")]
		[NonSerialized]
		private GUIStyleState m_OnNormal;

		// Token: 0x0400009A RID: 154
		[Cpp2IlInjected.FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400009A")]
		[NonSerialized]
		private GUIStyleState m_OnHover;

		// Token: 0x0400009B RID: 155
		[Cpp2IlInjected.FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400009B")]
		[NonSerialized]
		private GUIStyleState m_OnActive;

		// Token: 0x0400009C RID: 156
		[Cpp2IlInjected.FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400009C")]
		[NonSerialized]
		private GUIStyleState m_OnFocused;

		// Token: 0x0400009D RID: 157
		[Cpp2IlInjected.FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x400009D")]
		[NonSerialized]
		private RectOffset m_Border;

		// Token: 0x0400009E RID: 158
		[Cpp2IlInjected.FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400009E")]
		[NonSerialized]
		private RectOffset m_Padding;

		// Token: 0x0400009F RID: 159
		[Cpp2IlInjected.FieldOffset(Offset = "0x34")]
		[Token(Token = "0x400009F")]
		[NonSerialized]
		private RectOffset m_Margin;

		// Token: 0x040000A0 RID: 160
		[Cpp2IlInjected.FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40000A0")]
		[NonSerialized]
		private RectOffset m_Overflow;

		// Token: 0x040000A1 RID: 161
		[Cpp2IlInjected.FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x40000A1")]
		[NonSerialized]
		private string m_Name;

		// Token: 0x040000A2 RID: 162
		[Token(Token = "0x40000A2")]
		internal static bool showKeyboardFocus;

		// Token: 0x040000A3 RID: 163
		[Token(Token = "0x40000A3")]
		private static GUIStyle s_None;
	}
}
