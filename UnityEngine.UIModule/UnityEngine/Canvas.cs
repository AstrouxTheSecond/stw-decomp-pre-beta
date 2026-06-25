using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000008 RID: 8
	[Token(Token = "0x2000008")]
	[Attribute(Name = "NativeClassAttribute", RVA = "0x483A0", Offset = "0x477A0")]
	[RequireComponent(typeof(RectTransform))]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x483A0", Offset = "0x477A0")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x483A0", Offset = "0x477A0")]
	public sealed class Canvas : Behaviour
	{
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x0600003A RID: 58 RVA: 0x00002066 File Offset: 0x00000266
		// (remove) Token: 0x0600003B RID: 59 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x14000001")]
		public static event Canvas.WillRenderCanvases preWillRenderCanvases
		{
			[Token(Token = "0x600003A")]
			[Address(RVA = "0x1066410", Offset = "0x1065810", VA = "0x11066410")]
			[CompilerGenerated]
			add
			{
			}
			[Token(Token = "0x600003B")]
			[Address(RVA = "0x1066800", Offset = "0x1065C00", VA = "0x11066800")]
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x0600003C RID: 60 RVA: 0x00002066 File Offset: 0x00000266
		// (remove) Token: 0x0600003D RID: 61 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x14000002")]
		public static event Canvas.WillRenderCanvases willRenderCanvases
		{
			[Token(Token = "0x600003C")]
			[Address(RVA = "0x1066490", Offset = "0x1065890", VA = "0x11066490")]
			[CompilerGenerated]
			add
			{
			}
			[Token(Token = "0x600003D")]
			[Address(RVA = "0x1066880", Offset = "0x1065C80", VA = "0x11066880")]
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600003E RID: 62 RVA: 0x00002264 File Offset: 0x00000464
		// (set) Token: 0x0600003F RID: 63 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x1700000D")]
		public RenderMode renderMode
		{
			[Token(Token = "0x600003E")]
			[Address(RVA = "0x1066610", Offset = "0x1065A10", VA = "0x11066610")]
			get
			{
				return RenderMode.ScreenSpaceOverlay;
			}
			[Token(Token = "0x600003F")]
			[Address(RVA = "0x10669E0", Offset = "0x1065DE0", VA = "0x110669E0")]
			set
			{
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000040 RID: 64 RVA: 0x0000227C File Offset: 0x0000047C
		[Token(Token = "0x1700000E")]
		public bool isRootCanvas
		{
			[Token(Token = "0x6000040")]
			[Address(RVA = "0x1066550", Offset = "0x1065950", VA = "0x11066550")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000041 RID: 65 RVA: 0x00002294 File Offset: 0x00000494
		// (set) Token: 0x06000042 RID: 66 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x1700000F")]
		public float scaleFactor
		{
			[Token(Token = "0x6000041")]
			[Address(RVA = "0x1066710", Offset = "0x1065B10", VA = "0x11066710")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000042")]
			[Address(RVA = "0x1066A10", Offset = "0x1065E10", VA = "0x11066A10")]
			set
			{
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000043 RID: 67 RVA: 0x000022AC File Offset: 0x000004AC
		// (set) Token: 0x06000044 RID: 68 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x17000010")]
		public float referencePixelsPerUnit
		{
			[Token(Token = "0x6000043")]
			[Address(RVA = "0x10665E0", Offset = "0x10659E0", VA = "0x110665E0")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000044")]
			[Address(RVA = "0x10669A0", Offset = "0x1065DA0", VA = "0x110669A0")]
			set
			{
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000045 RID: 69 RVA: 0x000022C4 File Offset: 0x000004C4
		// (set) Token: 0x06000046 RID: 70 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x17000011")]
		public bool pixelPerfect
		{
			[Token(Token = "0x6000045")]
			[Address(RVA = "0x10665B0", Offset = "0x10659B0", VA = "0x110665B0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000046")]
			[Address(RVA = "0x1066970", Offset = "0x1065D70", VA = "0x11066970")]
			set
			{
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000047 RID: 71 RVA: 0x000022DC File Offset: 0x000004DC
		[Token(Token = "0x17000012")]
		public int renderOrder
		{
			[Token(Token = "0x6000047")]
			[Address(RVA = "0x1066640", Offset = "0x1065A40", VA = "0x11066640")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000048 RID: 72 RVA: 0x000022F4 File Offset: 0x000004F4
		// (set) Token: 0x06000049 RID: 73 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x17000013")]
		public bool overrideSorting
		{
			[Token(Token = "0x6000048")]
			[Address(RVA = "0x1066580", Offset = "0x1065980", VA = "0x11066580")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000049")]
			[Address(RVA = "0x1066940", Offset = "0x1065D40", VA = "0x11066940")]
			set
			{
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600004A RID: 74 RVA: 0x0000230C File Offset: 0x0000050C
		// (set) Token: 0x0600004B RID: 75 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x17000014")]
		public int sortingOrder
		{
			[Token(Token = "0x600004A")]
			[Address(RVA = "0x1066770", Offset = "0x1065B70", VA = "0x11066770")]
			get
			{
				return 0;
			}
			[Token(Token = "0x600004B")]
			[Address(RVA = "0x1066A80", Offset = "0x1065E80", VA = "0x11066A80")]
			set
			{
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600004C RID: 76 RVA: 0x00002324 File Offset: 0x00000524
		[Token(Token = "0x17000015")]
		public int targetDisplay
		{
			[Token(Token = "0x600004C")]
			[Address(RVA = "0x10667A0", Offset = "0x1065BA0", VA = "0x110667A0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600004D RID: 77 RVA: 0x0000233C File Offset: 0x0000053C
		// (set) Token: 0x0600004E RID: 78 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x17000016")]
		public int sortingLayerID
		{
			[Token(Token = "0x600004D")]
			[Address(RVA = "0x1066740", Offset = "0x1065B40", VA = "0x11066740")]
			get
			{
				return 0;
			}
			[Token(Token = "0x600004E")]
			[Address(RVA = "0x1066A50", Offset = "0x1065E50", VA = "0x11066A50")]
			set
			{
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600004F RID: 79 RVA: 0x00002354 File Offset: 0x00000554
		// (set) Token: 0x06000050 RID: 80 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x17000017")]
		public AdditionalCanvasShaderChannels additionalShaderChannels
		{
			[Token(Token = "0x600004F")]
			[Address(RVA = "0x1066520", Offset = "0x1065920", VA = "0x11066520")]
			get
			{
				return AdditionalCanvasShaderChannels.None;
			}
			[Token(Token = "0x6000050")]
			[Address(RVA = "0x1066910", Offset = "0x1065D10", VA = "0x11066910")]
			set
			{
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000051 RID: 81 RVA: 0x00002156 File Offset: 0x00000356
		[Token(Token = "0x17000018")]
		public Canvas rootCanvas
		{
			[Token(Token = "0x6000051")]
			[Address(RVA = "0x10666E0", Offset = "0x1065AE0", VA = "0x110666E0")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000052 RID: 82 RVA: 0x0000236C File Offset: 0x0000056C
		[Token(Token = "0x17000019")]
		public Vector2 renderingDisplaySize
		{
			[Token(Token = "0x6000052")]
			[Address(RVA = "0x10666A0", Offset = "0x1065AA0", VA = "0x110666A0")]
			get
			{
				return default(Vector2);
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000053 RID: 83 RVA: 0x00002156 File Offset: 0x00000356
		// (set) Token: 0x06000054 RID: 84 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x1700001A")]
		[NativeProperty]
		public Camera worldCamera
		{
			[Token(Token = "0x6000053")]
			[Address(RVA = "0x10667D0", Offset = "0x1065BD0", VA = "0x110667D0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000054")]
			[Address(RVA = "0x1066AB0", Offset = "0x1065EB0", VA = "0x11066AB0")]
			set
			{
			}
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00002156 File Offset: 0x00000356
		[Token(Token = "0x6000055")]
		[Address(RVA = "0x1066350", Offset = "0x1065750", VA = "0x11066350")]
		[FreeFunction]
		public static Material GetDefaultCanvasMaterial()
		{
			return null;
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00002156 File Offset: 0x00000356
		[Token(Token = "0x6000056")]
		[Address(RVA = "0x1066370", Offset = "0x1065770", VA = "0x11066370")]
		[FreeFunction]
		public static Material GetETC1SupportedCanvasMaterial()
		{
			return null;
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000057")]
		[Address(RVA = "0x10662E0", Offset = "0x10656E0", VA = "0x110662E0")]
		public static void ForceUpdateCanvases()
		{
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000058")]
		[Address(RVA = "0x1066390", Offset = "0x1065790", VA = "0x11066390")]
		[RequiredByNativeCode]
		private static void SendPreWillRenderCanvases()
		{
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000059")]
		[Address(RVA = "0x10663D0", Offset = "0x10657D0", VA = "0x110663D0")]
		[RequiredByNativeCode]
		private static void SendWillRenderCanvases()
		{
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600005A")]
		[Address(RVA = "0xA24160", Offset = "0xA23560", VA = "0x10A24160")]
		public Canvas()
		{
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600005B")]
		[Address(RVA = "0x1066670", Offset = "0x1065A70", VA = "0x11066670")]
		private void get_renderingDisplaySize_Injected(out Vector2 ret)
		{
		}

		// Token: 0x0400000E RID: 14
		[Token(Token = "0x400000E")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private static Canvas.WillRenderCanvases preWillRenderCanvases;

		// Token: 0x0400000F RID: 15
		[Token(Token = "0x400000F")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private static Canvas.WillRenderCanvases willRenderCanvases;

		// Token: 0x02000009 RID: 9
		// (Invoke) Token: 0x0600005D RID: 93
		[Token(Token = "0x2000009")]
		public delegate void WillRenderCanvases();
	}
}
