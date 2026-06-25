using System;
using Cpp2IlInjected;

namespace UnityEngine
{
	// Token: 0x0200000E RID: 14
	[Token(Token = "0x200000E")]
	public class GUILayout
	{
		// Token: 0x060000A9 RID: 169 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60000A9")]
		[Address(RVA = "0xBA6450", Offset = "0xBA5850", VA = "0x10BA6450")]
		public static void Label(string text, params GUILayoutOption[] options)
		{
		}

		// Token: 0x060000AA RID: 170 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60000AA")]
		[Address(RVA = "0xBA54B0", Offset = "0xBA48B0", VA = "0x10BA54B0")]
		private static void DoLabel(GUIContent content, GUIStyle style, GUILayoutOption[] options)
		{
		}

		// Token: 0x060000AB RID: 171 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60000AB")]
		[Address(RVA = "0xBA4F90", Offset = "0xBA4390", VA = "0x10BA4F90")]
		public static void Box(string text, params GUILayoutOption[] options)
		{
		}

		// Token: 0x060000AC RID: 172 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60000AC")]
		[Address(RVA = "0xBA51E0", Offset = "0xBA45E0", VA = "0x10BA51E0")]
		private static void DoBox(GUIContent content, GUIStyle style, GUILayoutOption[] options)
		{
		}

		// Token: 0x060000AD RID: 173 RVA: 0x0000257C File Offset: 0x0000077C
		[Token(Token = "0x60000AD")]
		[Address(RVA = "0xBA5100", Offset = "0xBA4500", VA = "0x10BA5100")]
		public static bool Button(string text, params GUILayoutOption[] options)
		{
			return default(bool);
		}

		// Token: 0x060000AE RID: 174 RVA: 0x00002594 File Offset: 0x00000794
		[Token(Token = "0x60000AE")]
		[Address(RVA = "0xBA5280", Offset = "0xBA4680", VA = "0x10BA5280")]
		private static bool DoButton(GUIContent content, GUIStyle style, GUILayoutOption[] options)
		{
			return default(bool);
		}

		// Token: 0x060000AF RID: 175 RVA: 0x0000216E File Offset: 0x0000036E
		[Token(Token = "0x60000AF")]
		[Address(RVA = "0xBA68D0", Offset = "0xBA5CD0", VA = "0x10BA68D0")]
		public static string TextField(string text, params GUILayoutOption[] options)
		{
			return null;
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x0000216E File Offset: 0x0000036E
		[Token(Token = "0x60000B0")]
		[Address(RVA = "0xBA65C0", Offset = "0xBA59C0", VA = "0x10BA65C0")]
		public static string PasswordField(string password, char maskChar, params GUILayoutOption[] options)
		{
			return null;
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x0000216E File Offset: 0x0000036E
		[Token(Token = "0x60000B1")]
		[Address(RVA = "0xBA6790", Offset = "0xBA5B90", VA = "0x10BA6790")]
		public static string PasswordField(string password, char maskChar, int maxLength, GUIStyle style, params GUILayoutOption[] options)
		{
			return null;
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x0000216E File Offset: 0x0000036E
		[Token(Token = "0x60000B2")]
		[Address(RVA = "0xBA5550", Offset = "0xBA4950", VA = "0x10BA5550")]
		private static string DoTextField(string text, int maxLength, bool multiline, GUIStyle style, GUILayoutOption[] options)
		{
			return null;
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x000025AC File Offset: 0x000007AC
		[Token(Token = "0x60000B3")]
		[Address(RVA = "0xBA62C0", Offset = "0xBA56C0", VA = "0x10BA62C0")]
		public static float HorizontalScrollbar(float value, float size, float leftValue, float rightValue, params GUILayoutOption[] options)
		{
			return 0f;
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x000025C4 File Offset: 0x000007C4
		[Token(Token = "0x60000B4")]
		[Address(RVA = "0xBA61C0", Offset = "0xBA55C0", VA = "0x10BA61C0")]
		public static float HorizontalScrollbar(float value, float size, float leftValue, float rightValue, GUIStyle style, params GUILayoutOption[] options)
		{
			return 0f;
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60000B5")]
		[Address(RVA = "0xBA5D70", Offset = "0xBA5170", VA = "0x10BA5D70")]
		public static void FlexibleSpace()
		{
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60000B6")]
		[Address(RVA = "0xBA4650", Offset = "0xBA3A50", VA = "0x10BA4650")]
		public static void BeginHorizontal(params GUILayoutOption[] options)
		{
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60000B7")]
		[Address(RVA = "0xBA46D0", Offset = "0xBA3AD0", VA = "0x10BA46D0")]
		public static void BeginHorizontal(GUIStyle style, params GUILayoutOption[] options)
		{
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60000B8")]
		[Address(RVA = "0xBA4510", Offset = "0xBA3910", VA = "0x10BA4510")]
		public static void BeginHorizontal(GUIContent content, GUIStyle style, params GUILayoutOption[] options)
		{
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60000B9")]
		[Address(RVA = "0xBA5B00", Offset = "0xBA4F00", VA = "0x10BA5B00")]
		public static void EndHorizontal()
		{
		}

		// Token: 0x060000BA RID: 186 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60000BA")]
		[Address(RVA = "0xBA4E10", Offset = "0xBA4210", VA = "0x10BA4E10")]
		public static void BeginVertical(GUIStyle style, params GUILayoutOption[] options)
		{
		}

		// Token: 0x060000BB RID: 187 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60000BB")]
		[Address(RVA = "0xBA4CD0", Offset = "0xBA40D0", VA = "0x10BA4CD0")]
		public static void BeginVertical(GUIContent content, GUIStyle style, params GUILayoutOption[] options)
		{
		}

		// Token: 0x060000BC RID: 188 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60000BC")]
		[Address(RVA = "0xBA5C40", Offset = "0xBA5040", VA = "0x10BA5C40")]
		public static void EndVertical()
		{
		}

		// Token: 0x060000BD RID: 189 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60000BD")]
		[Address(RVA = "0xBA4480", Offset = "0xBA3880", VA = "0x10BA4480")]
		public static void BeginArea(Rect screenRect)
		{
		}

		// Token: 0x060000BE RID: 190 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60000BE")]
		[Address(RVA = "0xBA4220", Offset = "0xBA3620", VA = "0x10BA4220")]
		public static void BeginArea(Rect screenRect, GUIContent content, GUIStyle style)
		{
		}

		// Token: 0x060000BF RID: 191 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60000BF")]
		[Address(RVA = "0xBA5970", Offset = "0xBA4D70", VA = "0x10BA5970")]
		public static void EndArea()
		{
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x000025DC File Offset: 0x000007DC
		[Token(Token = "0x60000C0")]
		[Address(RVA = "0xBA4B60", Offset = "0xBA3F60", VA = "0x10BA4B60")]
		public static Vector2 BeginScrollView(Vector2 scrollPosition, params GUILayoutOption[] options)
		{
			return default(Vector2);
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x000025F4 File Offset: 0x000007F4
		[Token(Token = "0x60000C1")]
		[Address(RVA = "0xBA4940", Offset = "0xBA3D40", VA = "0x10BA4940")]
		public static Vector2 BeginScrollView(Vector2 scrollPosition, GUIStyle style, params GUILayoutOption[] options)
		{
			return default(Vector2);
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x0000260C File Offset: 0x0000080C
		[Token(Token = "0x60000C2")]
		[Address(RVA = "0xBA4730", Offset = "0xBA3B30", VA = "0x10BA4730")]
		public static Vector2 BeginScrollView(Vector2 scrollPosition, bool alwaysShowHorizontal, bool alwaysShowVertical, GUIStyle horizontalScrollbar, GUIStyle verticalScrollbar, GUIStyle background, params GUILayoutOption[] options)
		{
			return default(Vector2);
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60000C3")]
		[Address(RVA = "0xBA5BD0", Offset = "0xBA4FD0", VA = "0x10BA5BD0")]
		public static void EndScrollView()
		{
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60000C4")]
		[Address(RVA = "0xBA5B50", Offset = "0xBA4F50", VA = "0x10BA5B50")]
		internal static void EndScrollView(bool handleScrollWheel)
		{
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x00002624 File Offset: 0x00000824
		[Token(Token = "0x60000C5")]
		[Address(RVA = "0xBA69F0", Offset = "0xBA5DF0", VA = "0x10BA69F0")]
		public static Rect Window(int id, Rect screenRect, GUI.WindowFunction func, string text, params GUILayoutOption[] options)
		{
			return default(Rect);
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x0000263C File Offset: 0x0000083C
		[Token(Token = "0x60000C6")]
		[Address(RVA = "0xBA5750", Offset = "0xBA4B50", VA = "0x10BA5750")]
		private static Rect DoWindow(int id, Rect screenRect, GUI.WindowFunction func, GUIContent content, GUIStyle style, GUILayoutOption[] options)
		{
			return default(Rect);
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x0000216E File Offset: 0x0000036E
		[Token(Token = "0x60000C7")]
		[Address(RVA = "0xBA6980", Offset = "0xBA5D80", VA = "0x10BA6980")]
		public static GUILayoutOption Width(float width)
		{
			return null;
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x0000216E File Offset: 0x0000036E
		[Token(Token = "0x60000C8")]
		[Address(RVA = "0xBA6150", Offset = "0xBA5550", VA = "0x10BA6150")]
		public static GUILayoutOption Height(float height)
		{
			return null;
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x0000216E File Offset: 0x0000036E
		[Token(Token = "0x60000C9")]
		[Address(RVA = "0xBA5D00", Offset = "0xBA5100", VA = "0x10BA5D00")]
		public static GUILayoutOption ExpandWidth(bool expand)
		{
			return null;
		}

		// Token: 0x060000CA RID: 202 RVA: 0x0000216E File Offset: 0x0000036E
		[Token(Token = "0x60000CA")]
		[Address(RVA = "0xBA5C90", Offset = "0xBA5090", VA = "0x10BA5C90")]
		public static GUILayoutOption ExpandHeight(bool expand)
		{
			return null;
		}

		// Token: 0x0200000F RID: 15
		[Token(Token = "0x200000F")]
		private sealed class LayoutedWindow
		{
			// Token: 0x060000CB RID: 203 RVA: 0x0000207E File Offset: 0x0000027E
			[Token(Token = "0x60000CB")]
			[Address(RVA = "0xBB3F00", Offset = "0xBB3300", VA = "0x10BB3F00")]
			internal LayoutedWindow(GUI.WindowFunction f, Rect screenRect, GUIContent content, GUILayoutOption[] options, GUIStyle style)
			{
			}

			// Token: 0x060000CC RID: 204 RVA: 0x0000207E File Offset: 0x0000027E
			[Token(Token = "0x60000CC")]
			[Address(RVA = "0xBB3DD0", Offset = "0xBB31D0", VA = "0x10BB3DD0")]
			public void DoWindow(int windowID)
			{
			}

			// Token: 0x04000052 RID: 82
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000052")]
			private readonly GUI.WindowFunction m_Func;

			// Token: 0x04000053 RID: 83
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000053")]
			private readonly Rect m_ScreenRect;

			// Token: 0x04000054 RID: 84
			[FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x4000054")]
			private readonly GUILayoutOption[] m_Options;

			// Token: 0x04000055 RID: 85
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x4000055")]
			private readonly GUIStyle m_Style;
		}
	}
}
