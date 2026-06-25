using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Scripting;
using UnityEngineInternal;

namespace UnityEngine
{
	// Token: 0x02000007 RID: 7
	[Token(Token = "0x2000007")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x50910", Offset = "0x4FD10")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x50910", Offset = "0x4FD10")]
	public class GUI
	{
		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000035 RID: 53 RVA: 0x000022DC File Offset: 0x000004DC
		// (set) Token: 0x06000036 RID: 54 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000018")]
		public static Color color
		{
			[Token(Token = "0x6000035")]
			[Address(RVA = "0xBB3360", Offset = "0xBB2760", VA = "0x10BB3360")]
			get
			{
				return default(Color);
			}
			[Token(Token = "0x6000036")]
			[Address(RVA = "0xBB3850", Offset = "0xBB2C50", VA = "0x10BB3850")]
			set
			{
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000037 RID: 55 RVA: 0x000022F4 File Offset: 0x000004F4
		// (set) Token: 0x06000038 RID: 56 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000019")]
		public static Color backgroundColor
		{
			[Token(Token = "0x6000037")]
			[Address(RVA = "0xBB3260", Offset = "0xBB2660", VA = "0x10BB3260")]
			get
			{
				return default(Color);
			}
			[Token(Token = "0x6000038")]
			[Address(RVA = "0xBB3780", Offset = "0xBB2B80", VA = "0x10BB3780")]
			set
			{
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000039 RID: 57 RVA: 0x0000230C File Offset: 0x0000050C
		// (set) Token: 0x0600003A RID: 58 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x1700001A")]
		public static Color contentColor
		{
			[Token(Token = "0x6000039")]
			[Address(RVA = "0xBB3400", Offset = "0xBB2800", VA = "0x10BB3400")]
			get
			{
				return default(Color);
			}
			[Token(Token = "0x600003A")]
			[Address(RVA = "0xBB38F0", Offset = "0xBB2CF0", VA = "0x10BB38F0")]
			set
			{
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600003B RID: 59 RVA: 0x00002324 File Offset: 0x00000524
		// (set) Token: 0x0600003C RID: 60 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x1700001B")]
		public static bool changed
		{
			[Token(Token = "0x600003B")]
			[Address(RVA = "0xBB3310", Offset = "0xBB2710", VA = "0x10BB3310")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x600003C")]
			[Address(RVA = "0xBB37F0", Offset = "0xBB2BF0", VA = "0x10BB37F0")]
			set
			{
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600003D RID: 61 RVA: 0x0000233C File Offset: 0x0000053C
		// (set) Token: 0x0600003E RID: 62 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x1700001C")]
		public static bool enabled
		{
			[Token(Token = "0x600003D")]
			[Address(RVA = "0xBB3470", Offset = "0xBB2870", VA = "0x10BB3470")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x600003E")]
			[Address(RVA = "0xBB3960", Offset = "0xBB2D60", VA = "0x10BB3960")]
			set
			{
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600003F RID: 63 RVA: 0x00002354 File Offset: 0x00000554
		[Token(Token = "0x1700001D")]
		internal static bool usePageScrollbars
		{
			[Token(Token = "0x600003F")]
			[Address(RVA = "0xBB3730", Offset = "0xBB2B30", VA = "0x10BB3730")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000040 RID: 64 RVA: 0x0000216E File Offset: 0x0000036E
		[Token(Token = "0x1700001E")]
		internal static Material blendMaterial
		{
			[Token(Token = "0x6000040")]
			[Address(RVA = "0xBB32D0", Offset = "0xBB26D0", VA = "0x10BB32D0")]
			[FreeFunction]
			get
			{
				return null;
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000041 RID: 65 RVA: 0x0000216E File Offset: 0x0000036E
		[Token(Token = "0x1700001F")]
		internal static Material blitMaterial
		{
			[Token(Token = "0x6000041")]
			[Address(RVA = "0xBB32F0", Offset = "0xBB26F0", VA = "0x10BB32F0")]
			[FreeFunction]
			get
			{
				return null;
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000042 RID: 66 RVA: 0x0000216E File Offset: 0x0000036E
		[Token(Token = "0x17000020")]
		internal static Material roundedRectMaterial
		{
			[Token(Token = "0x6000042")]
			[Address(RVA = "0xBB35A0", Offset = "0xBB29A0", VA = "0x10BB35A0")]
			[FreeFunction]
			get
			{
				return null;
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000043 RID: 67 RVA: 0x0000216E File Offset: 0x0000036E
		[Token(Token = "0x17000021")]
		internal static Material roundedRectWithColorPerBorderMaterial
		{
			[Token(Token = "0x6000043")]
			[Address(RVA = "0xBB35C0", Offset = "0xBB29C0", VA = "0x10BB35C0")]
			[FreeFunction]
			get
			{
				return null;
			}
		}

		// Token: 0x06000044 RID: 68 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000044")]
		[Address(RVA = "0xBB0950", Offset = "0xBAFD50", VA = "0x10BB0950")]
		internal static void GrabMouseControl(int id)
		{
		}

		// Token: 0x06000045 RID: 69 RVA: 0x0000236C File Offset: 0x0000056C
		[Token(Token = "0x6000045")]
		[Address(RVA = "0xBB1630", Offset = "0xBB0A30", VA = "0x10BB1630")]
		internal static bool HasMouseControl(int id)
		{
			return default(bool);
		}

		// Token: 0x06000046 RID: 70 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000046")]
		[Address(RVA = "0xBB1F20", Offset = "0xBB1320", VA = "0x10BB1F20")]
		internal static void ReleaseMouseControl()
		{
		}

		// Token: 0x06000047 RID: 71 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000047")]
		[Address(RVA = "0xBB18F0", Offset = "0xBB0CF0", VA = "0x10BB18F0")]
		internal static void InternalRepaintEditorWindow()
		{
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00002384 File Offset: 0x00000584
		[Token(Token = "0x6000048")]
		[Address(RVA = "0xBB1950", Offset = "0xBB0D50", VA = "0x10BB1950")]
		private static Rect Internal_DoWindow(int id, int instanceID, Rect clientRect, GUI.WindowFunction func, GUIContent title, GUIStyle style, object skin, bool forceRectOnLayout)
		{
			return default(Rect);
		}

		// Token: 0x06000049 RID: 73 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000049")]
		[Address(RVA = "0xBAF550", Offset = "0xBAE950", VA = "0x10BAF550")]
		public static void DragWindow(Rect position)
		{
		}

		// Token: 0x0600004A RID: 74 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600004A")]
		[Address(RVA = "0xBB2FF0", Offset = "0xBB23F0", VA = "0x10BB2FF0")]
		static GUI()
		{
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x0600004B RID: 75 RVA: 0x0000239C File Offset: 0x0000059C
		// (set) Token: 0x0600004C RID: 76 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000022")]
		internal static int scrollTroughSide
		{
			[Token(Token = "0x600004B")]
			[Address(RVA = "0xBB35E0", Offset = "0xBB29E0", VA = "0x10BB35E0")]
			[CompilerGenerated]
			get
			{
				return 0;
			}
			[Token(Token = "0x600004C")]
			[Address(RVA = "0xBB3AA0", Offset = "0xBB2EA0", VA = "0x10BB3AA0")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600004D RID: 77 RVA: 0x000023B4 File Offset: 0x000005B4
		// (set) Token: 0x0600004E RID: 78 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000023")]
		internal static DateTime nextScrollStepTime
		{
			[Token(Token = "0x600004D")]
			[Address(RVA = "0xBB3500", Offset = "0xBB2900", VA = "0x10BB3500")]
			[CompilerGenerated]
			get
			{
				return default(DateTime);
			}
			[Token(Token = "0x600004E")]
			[Address(RVA = "0xBB39E0", Offset = "0xBB2DE0", VA = "0x10BB39E0")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000050 RID: 80 RVA: 0x0000216E File Offset: 0x0000036E
		// (set) Token: 0x0600004F RID: 79 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000024")]
		public static GUISkin skin
		{
			[Token(Token = "0x6000050")]
			[Address(RVA = "0xBB36D0", Offset = "0xBB2AD0", VA = "0x10BB36D0")]
			get
			{
				return null;
			}
			[Token(Token = "0x600004F")]
			[Address(RVA = "0xBB3B60", Offset = "0xBB2F60", VA = "0x10BB3B60")]
			set
			{
			}
		}

		// Token: 0x06000051 RID: 81 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000051")]
		[Address(RVA = "0xBAEF30", Offset = "0xBAE330", VA = "0x10BAEF30")]
		internal static void DoSetSkin(GUISkin newSkin)
		{
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000052 RID: 82 RVA: 0x000023CC File Offset: 0x000005CC
		// (set) Token: 0x06000053 RID: 83 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000025")]
		public static Matrix4x4 matrix
		{
			[Token(Token = "0x6000052")]
			[Address(RVA = "0xBB3490", Offset = "0xBB2890", VA = "0x10BB3490")]
			get
			{
				return default(Matrix4x4);
			}
			[Token(Token = "0x6000053")]
			[Address(RVA = "0xBB3990", Offset = "0xBB2D90", VA = "0x10BB3990")]
			set
			{
			}
		}

		// Token: 0x06000054 RID: 84 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000054")]
		[Address(RVA = "0xBB1A70", Offset = "0xBB0E70", VA = "0x10BB1A70")]
		public static void Label(Rect position, string text)
		{
		}

		// Token: 0x06000055 RID: 85 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000055")]
		[Address(RVA = "0xBB19E0", Offset = "0xBB0DE0", VA = "0x10BB19E0")]
		public static void Label(Rect position, string text, GUIStyle style)
		{
		}

		// Token: 0x06000056 RID: 86 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000056")]
		[Address(RVA = "0xBB1B10", Offset = "0xBB0F10", VA = "0x10BB1B10")]
		public static void Label(Rect position, GUIContent content, GUIStyle style)
		{
		}

		// Token: 0x06000057 RID: 87 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000057")]
		[Address(RVA = "0xBAFD00", Offset = "0xBAF100", VA = "0x10BAFD00")]
		public static void DrawTexture(Rect position, Texture image)
		{
		}

		// Token: 0x06000058 RID: 88 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000058")]
		[Address(RVA = "0xBAFA30", Offset = "0xBAEE30", VA = "0x10BAFA30")]
		public static void DrawTexture(Rect position, Texture image, ScaleMode scaleMode)
		{
		}

		// Token: 0x06000059 RID: 89 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000059")]
		[Address(RVA = "0xBB02F0", Offset = "0xBAF6F0", VA = "0x10BB02F0")]
		public static void DrawTexture(Rect position, Texture image, ScaleMode scaleMode, bool alphaBlend)
		{
		}

		// Token: 0x0600005A RID: 90 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600005A")]
		[Address(RVA = "0xBB0030", Offset = "0xBAF430", VA = "0x10BB0030")]
		public static void DrawTexture(Rect position, Texture image, ScaleMode scaleMode, bool alphaBlend, float imageAspect)
		{
		}

		// Token: 0x0600005B RID: 91 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600005B")]
		[Address(RVA = "0xBAFAE0", Offset = "0xBAEEE0", VA = "0x10BAFAE0")]
		public static void DrawTexture(Rect position, Texture image, ScaleMode scaleMode, bool alphaBlend, float imageAspect, Color color, float borderWidth, float borderRadius)
		{
		}

		// Token: 0x0600005C RID: 92 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600005C")]
		[Address(RVA = "0xBAFEA0", Offset = "0xBAF2A0", VA = "0x10BAFEA0")]
		public static void DrawTexture(Rect position, Texture image, ScaleMode scaleMode, bool alphaBlend, float imageAspect, Color color, Vector4 borderWidths, float borderRadius)
		{
		}

		// Token: 0x0600005D RID: 93 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600005D")]
		[Address(RVA = "0xBB0360", Offset = "0xBAF760", VA = "0x10BB0360")]
		public static void DrawTexture(Rect position, Texture image, ScaleMode scaleMode, bool alphaBlend, float imageAspect, Color color, Vector4 borderWidths, Vector4 borderRadiuses)
		{
		}

		// Token: 0x0600005E RID: 94 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600005E")]
		[Address(RVA = "0xBAFDF0", Offset = "0xBAF1F0", VA = "0x10BAFDF0")]
		internal static void DrawTexture(Rect position, Texture image, ScaleMode scaleMode, bool alphaBlend, float imageAspect, Color color, Vector4 borderWidths, Vector4 borderRadiuses, bool drawSmoothCorners)
		{
		}

		// Token: 0x0600005F RID: 95 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600005F")]
		[Address(RVA = "0xBAF5C0", Offset = "0xBAE9C0", VA = "0x10BAF5C0")]
		internal static void DrawTexture(Rect position, Texture image, ScaleMode scaleMode, bool alphaBlend, float imageAspect, Color leftColor, Color topColor, Color rightColor, Color bottomColor, Vector4 borderWidths, Vector4 borderRadiuses, bool drawSmoothCorners)
		{
		}

		// Token: 0x06000060 RID: 96 RVA: 0x000023E4 File Offset: 0x000005E4
		[Token(Token = "0x6000060")]
		[Address(RVA = "0xBADE70", Offset = "0xBAD270", VA = "0x10BADE70")]
		internal static bool CalculateScaledTextureRects(Rect position, ScaleMode scaleMode, float imageAspect, ref Rect outScreenRect, ref Rect outSourceRect)
		{
			return default(bool);
		}

		// Token: 0x06000061 RID: 97 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000061")]
		[Address(RVA = "0xBADAD0", Offset = "0xBACED0", VA = "0x10BADAD0")]
		public static void Box(Rect position, string text)
		{
		}

		// Token: 0x06000062 RID: 98 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000062")]
		[Address(RVA = "0xBADA40", Offset = "0xBACE40", VA = "0x10BADA40")]
		public static void Box(Rect position, string text, GUIStyle style)
		{
		}

		// Token: 0x06000063 RID: 99 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000063")]
		[Address(RVA = "0xBAD8A0", Offset = "0xBACCA0", VA = "0x10BAD8A0")]
		public static void Box(Rect position, GUIContent content, GUIStyle style)
		{
		}

		// Token: 0x06000064 RID: 100 RVA: 0x000023FC File Offset: 0x000005FC
		[Token(Token = "0x6000064")]
		[Address(RVA = "0xBADCB0", Offset = "0xBAD0B0", VA = "0x10BADCB0")]
		public static bool Button(Rect position, GUIContent content, GUIStyle style)
		{
			return default(bool);
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00002414 File Offset: 0x00000614
		[Token(Token = "0x6000065")]
		[Address(RVA = "0xBADB70", Offset = "0xBACF70", VA = "0x10BADB70")]
		internal static bool Button(Rect position, int id, GUIContent content, GUIStyle style)
		{
			return default(bool);
		}

		// Token: 0x06000066 RID: 102 RVA: 0x0000242C File Offset: 0x0000062C
		[Token(Token = "0x6000066")]
		[Address(RVA = "0xBAEBB0", Offset = "0xBADFB0", VA = "0x10BAEBB0")]
		private static bool DoRepeatButton(Rect position, GUIContent content, GUIStyle style, FocusType focusType)
		{
			return default(bool);
		}

		// Token: 0x06000067 RID: 103 RVA: 0x0000216E File Offset: 0x0000036E
		[Token(Token = "0x6000067")]
		[Address(RVA = "0xBB1C80", Offset = "0xBB1080", VA = "0x10BB1C80")]
		public static string PasswordField(Rect position, string password, char maskChar, int maxLength, GUIStyle style)
		{
			return null;
		}

		// Token: 0x06000068 RID: 104 RVA: 0x0000216E File Offset: 0x0000036E
		[Token(Token = "0x6000068")]
		[Address(RVA = "0xBB1B80", Offset = "0xBB0F80", VA = "0x10BB1B80")]
		internal static string PasswordFieldGetStrToShow(string password, char maskChar)
		{
			return null;
		}

		// Token: 0x06000069 RID: 105 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000069")]
		[Address(RVA = "0xBAF310", Offset = "0xBAE710", VA = "0x10BAF310")]
		internal static void DoTextField(Rect position, int id, GUIContent content, bool multiline, int maxLength, GUIStyle style)
		{
		}

		// Token: 0x0600006A RID: 106 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600006A")]
		[Address(RVA = "0xBAF3C0", Offset = "0xBAE7C0", VA = "0x10BAF3C0")]
		internal static void DoTextField(Rect position, int id, GUIContent content, bool multiline, int maxLength, GUIStyle style, string secureText)
		{
		}

		// Token: 0x0600006B RID: 107 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600006B")]
		[Address(RVA = "0xBAF0A0", Offset = "0xBAE4A0", VA = "0x10BAF0A0")]
		internal static void DoTextField(Rect position, int id, GUIContent content, bool multiline, int maxLength, GUIStyle style, string secureText, char maskChar)
		{
		}

		// Token: 0x0600006C RID: 108 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600006C")]
		[Address(RVA = "0xBB1250", Offset = "0xBB0650", VA = "0x10BB1250")]
		private static void HandleTextFieldEventForTouchscreen(Rect position, int id, GUIContent content, bool multiline, int maxLength, GUIStyle style, string secureText, char maskChar, TextEditor editor)
		{
		}

		// Token: 0x0600006D RID: 109 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600006D")]
		[Address(RVA = "0xBB0C50", Offset = "0xBB0050", VA = "0x10BB0C50")]
		private static void HandleTextFieldEventForDesktop(Rect position, int id, GUIContent content, bool multiline, int maxLength, GUIStyle style, TextEditor editor)
		{
		}

		// Token: 0x0600006E RID: 110 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600006E")]
		[Address(RVA = "0xBB0980", Offset = "0xBAFD80", VA = "0x10BB0980")]
		private static void HandleTextFieldEventForDesktopWithForcedKeyboard(Rect position, int id, GUIContent content, bool multiline, int maxLength, GUIStyle style, string secureText, TextEditor editor)
		{
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00002444 File Offset: 0x00000644
		[Token(Token = "0x600006F")]
		[Address(RVA = "0xBAE660", Offset = "0xBADA60", VA = "0x10BAE660")]
		private static bool DoControl(Rect position, int id, bool on, bool hover, GUIContent content, GUIStyle style)
		{
			return default(bool);
		}

		// Token: 0x06000070 RID: 112 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000070")]
		[Address(RVA = "0xBAE990", Offset = "0xBADD90", VA = "0x10BAE990")]
		private static void DoLabel(Rect position, GUIContent content, GUIStyle style)
		{
		}

		// Token: 0x06000071 RID: 113 RVA: 0x0000245C File Offset: 0x0000065C
		[Token(Token = "0x6000071")]
		[Address(RVA = "0xBAE570", Offset = "0xBAD970", VA = "0x10BAE570")]
		internal static bool DoButton(Rect position, int id, GUIContent content, GUIStyle style)
		{
			return default(bool);
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00002474 File Offset: 0x00000674
		[Token(Token = "0x6000072")]
		[Address(RVA = "0xBB2AA0", Offset = "0xBB1EA0", VA = "0x10BB2AA0")]
		public static float Slider(Rect position, float value, float size, float start, float end, GUIStyle slider, GUIStyle thumb, bool horiz, int id, [Optional] GUIStyle thumbExtent)
		{
			return 0f;
		}

		// Token: 0x06000073 RID: 115 RVA: 0x0000248C File Offset: 0x0000068C
		[Token(Token = "0x6000073")]
		[Address(RVA = "0xBB1660", Offset = "0xBB0A60", VA = "0x10BB1660")]
		public static float HorizontalScrollbar(Rect position, float value, float size, float leftValue, float rightValue, GUIStyle style)
		{
			return 0f;
		}

		// Token: 0x06000074 RID: 116 RVA: 0x000024A4 File Offset: 0x000006A4
		[Token(Token = "0x6000074")]
		[Address(RVA = "0xBB1F40", Offset = "0xBB1340", VA = "0x10BB1F40")]
		internal static bool ScrollerRepeatButton(int scrollerID, Rect rect, GUIStyle style)
		{
			return default(bool);
		}

		// Token: 0x06000075 RID: 117 RVA: 0x000024BC File Offset: 0x000006BC
		[Token(Token = "0x6000075")]
		[Address(RVA = "0xBB2BB0", Offset = "0xBB1FB0", VA = "0x10BB2BB0")]
		public static float VerticalScrollbar(Rect position, float value, float size, float topValue, float bottomValue, GUIStyle style)
		{
			return 0f;
		}

		// Token: 0x06000076 RID: 118 RVA: 0x000024D4 File Offset: 0x000006D4
		[Token(Token = "0x6000076")]
		[Address(RVA = "0xBB21C0", Offset = "0xBB15C0", VA = "0x10BB21C0")]
		internal static float Scroller(Rect position, float value, float size, float leftValue, float rightValue, GUIStyle slider, GUIStyle thumb, GUIStyle leftButton, GUIStyle rightButton, bool horiz)
		{
			return 0f;
		}

		// Token: 0x06000077 RID: 119 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000077")]
		[Address(RVA = "0xBAC4A0", Offset = "0xBAB8A0", VA = "0x10BAC4A0")]
		public static void BeginGroup(Rect position, GUIContent content, GUIStyle style)
		{
		}

		// Token: 0x06000078 RID: 120 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000078")]
		[Address(RVA = "0xBAC530", Offset = "0xBAB930", VA = "0x10BAC530")]
		internal static void BeginGroup(Rect position, GUIContent content, GUIStyle style, Vector2 scrollOffset)
		{
		}

		// Token: 0x06000079 RID: 121 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000079")]
		[Address(RVA = "0xBB0450", Offset = "0xBAF850", VA = "0x10BB0450")]
		public static void EndGroup()
		{
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x0600007A RID: 122 RVA: 0x0000216E File Offset: 0x0000036E
		[Token(Token = "0x17000026")]
		internal static GenericStack scrollViewStates
		{
			[Token(Token = "0x600007A")]
			[Address(RVA = "0xBB3680", Offset = "0xBB2A80", VA = "0x10BB3680")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x0600007B RID: 123 RVA: 0x000024EC File Offset: 0x000006EC
		[Token(Token = "0x600007B")]
		[Address(RVA = "0xBAC7D0", Offset = "0xBABBD0", VA = "0x10BAC7D0")]
		internal static Vector2 BeginScrollView(Rect position, Vector2 scrollPosition, Rect viewRect, bool alwaysShowHorizontal, bool alwaysShowVertical, GUIStyle horizontalScrollbar, GUIStyle verticalScrollbar, GUIStyle background)
		{
			return default(Vector2);
		}

		// Token: 0x0600007C RID: 124 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600007C")]
		[Address(RVA = "0xBB0480", Offset = "0xBAF880", VA = "0x10BB0480")]
		public static void EndScrollView(bool handleScrollWheel)
		{
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00002504 File Offset: 0x00000704
		[Token(Token = "0x600007D")]
		[Address(RVA = "0xBB2E40", Offset = "0xBB2240", VA = "0x10BB2E40")]
		public static Rect Window(int id, Rect clientRect, GUI.WindowFunction func, GUIContent title, GUIStyle style)
		{
			return default(Rect);
		}

		// Token: 0x0600007E RID: 126 RVA: 0x0000251C File Offset: 0x0000071C
		[Token(Token = "0x600007E")]
		[Address(RVA = "0xBAF430", Offset = "0xBAE830", VA = "0x10BAF430")]
		private static Rect DoWindow(int id, Rect clientRect, GUI.WindowFunction func, GUIContent title, GUIStyle style, GUISkin skin, bool forceRectOnLayout)
		{
			return default(Rect);
		}

		// Token: 0x0600007F RID: 127 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600007F")]
		[Address(RVA = "0xBAE170", Offset = "0xBAD570", VA = "0x10BAE170")]
		[RequiredByNativeCode]
		internal static void CallWindowDelegate(GUI.WindowFunction func, int id, int instanceID, GUISkin _skin, int forceRect, float width, float height, GUIStyle style)
		{
		}

		// Token: 0x06000080 RID: 128 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000080")]
		[Address(RVA = "0xBB3330", Offset = "0xBB2730", VA = "0x10BB3330")]
		private static void get_color_Injected(out Color ret)
		{
		}

		// Token: 0x06000081 RID: 129 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000081")]
		[Address(RVA = "0xBB3820", Offset = "0xBB2C20", VA = "0x10BB3820")]
		private static void set_color_Injected(ref Color value)
		{
		}

		// Token: 0x06000082 RID: 130 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000082")]
		[Address(RVA = "0xBB3230", Offset = "0xBB2630", VA = "0x10BB3230")]
		private static void get_backgroundColor_Injected(out Color ret)
		{
		}

		// Token: 0x06000083 RID: 131 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000083")]
		[Address(RVA = "0xBB3750", Offset = "0xBB2B50", VA = "0x10BB3750")]
		private static void set_backgroundColor_Injected(ref Color value)
		{
		}

		// Token: 0x06000084 RID: 132 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000084")]
		[Address(RVA = "0xBB33D0", Offset = "0xBB27D0", VA = "0x10BB33D0")]
		private static void get_contentColor_Injected(out Color ret)
		{
		}

		// Token: 0x06000085 RID: 133 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000085")]
		[Address(RVA = "0xBB38C0", Offset = "0xBB2CC0", VA = "0x10BB38C0")]
		private static void set_contentColor_Injected(ref Color value)
		{
		}

		// Token: 0x06000086 RID: 134 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000086")]
		[Address(RVA = "0xBB1910", Offset = "0xBB0D10", VA = "0x10BB1910")]
		private static void Internal_DoWindow_Injected(int id, int instanceID, ref Rect clientRect, GUI.WindowFunction func, GUIContent title, GUIStyle style, object skin, bool forceRectOnLayout, out Rect ret)
		{
		}

		// Token: 0x06000087 RID: 135 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000087")]
		[Address(RVA = "0xBAF520", Offset = "0xBAE920", VA = "0x10BAF520")]
		private static void DragWindow_Injected(ref Rect position)
		{
		}

		// Token: 0x04000034 RID: 52
		[Token(Token = "0x4000034")]
		private static int s_ScrollControlId;

		// Token: 0x04000035 RID: 53
		[Token(Token = "0x4000035")]
		private static int s_HotTextField;

		// Token: 0x04000036 RID: 54
		[Token(Token = "0x4000036")]
		private static readonly int s_BoxHash;

		// Token: 0x04000037 RID: 55
		[Token(Token = "0x4000037")]
		private static readonly int s_ButonHash;

		// Token: 0x04000038 RID: 56
		[Token(Token = "0x4000038")]
		private static readonly int s_RepeatButtonHash;

		// Token: 0x04000039 RID: 57
		[Token(Token = "0x4000039")]
		private static readonly int s_ToggleHash;

		// Token: 0x0400003A RID: 58
		[Token(Token = "0x400003A")]
		private static readonly int s_ButtonGridHash;

		// Token: 0x0400003B RID: 59
		[Token(Token = "0x400003B")]
		private static readonly int s_SliderHash;

		// Token: 0x0400003C RID: 60
		[Token(Token = "0x400003C")]
		private static readonly int s_BeginGroupHash;

		// Token: 0x0400003D RID: 61
		[Token(Token = "0x400003D")]
		private static readonly int s_ScrollviewHash;

		// Token: 0x0400003E RID: 62
		[Token(Token = "0x400003E")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private static int <scrollTroughSide>k__BackingField;

		// Token: 0x0400003F RID: 63
		[Token(Token = "0x400003F")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private static DateTime <nextScrollStepTime>k__BackingField;

		// Token: 0x04000040 RID: 64
		[Token(Token = "0x4000040")]
		private static GUISkin s_Skin;

		// Token: 0x04000041 RID: 65
		[Token(Token = "0x4000041")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private static GenericStack <scrollViewStates>k__BackingField;

		// Token: 0x02000008 RID: 8
		// (Invoke) Token: 0x06000089 RID: 137
		[Token(Token = "0x2000008")]
		public delegate void WindowFunction(int id);
	}
}
