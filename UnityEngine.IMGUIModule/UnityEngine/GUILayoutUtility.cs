using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngineInternal;

namespace UnityEngine
{
	// Token: 0x02000012 RID: 18
	[Token(Token = "0x2000012")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x54210", Offset = "0x53610")]
	public class GUILayoutUtility
	{
		// Token: 0x060000CE RID: 206 RVA: 0x00002654 File Offset: 0x00000854
		[Token(Token = "0x60000CE")]
		[Address(RVA = "0xBA2DE0", Offset = "0xBA21E0", VA = "0x10BA2DE0")]
		private static Rect Internal_GetWindowRect(int windowID)
		{
			return default(Rect);
		}

		// Token: 0x060000CF RID: 207 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60000CF")]
		[Address(RVA = "0xBA2E90", Offset = "0xBA2290", VA = "0x10BA2E90")]
		private static void Internal_MoveWindow(int windowID, Rect r)
		{
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x0000216E File Offset: 0x0000036E
		[Token(Token = "0x60000D0")]
		[Address(RVA = "0xBA3F00", Offset = "0xBA3300", VA = "0x10BA3F00")]
		[VisibleToOtherModules]
		internal static GUILayoutUtility.LayoutCache SelectIDList(int instanceID, bool isWindow)
		{
			return null;
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60000D1")]
		[Address(RVA = "0xBA2020", Offset = "0xBA1420", VA = "0x10BA2020")]
		internal static void Begin(int instanceID)
		{
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60000D2")]
		[Address(RVA = "0xBA16A0", Offset = "0xBA0AA0", VA = "0x10BA16A0")]
		[VisibleToOtherModules]
		internal static void BeginContainer(GUILayoutUtility.LayoutCache cache)
		{
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60000D3")]
		[Address(RVA = "0xBA1D50", Offset = "0xBA1150", VA = "0x10BA1D50")]
		internal static void BeginWindow(int windowID, GUIStyle style, GUILayoutOption[] options)
		{
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60000D4")]
		[Address(RVA = "0xBA3C10", Offset = "0xBA3010", VA = "0x10BA3C10")]
		internal static void Layout()
		{
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60000D5")]
		[Address(RVA = "0xBA3610", Offset = "0xBA2A10", VA = "0x10BA3610")]
		internal static void LayoutFromEditorWindow()
		{
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60000D6")]
		[Address(RVA = "0xBA3460", Offset = "0xBA2860", VA = "0x10BA3460")]
		[VisibleToOtherModules]
		internal static void LayoutFromContainer(float w, float h)
		{
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60000D7")]
		[Address(RVA = "0xBA2F00", Offset = "0xBA2300", VA = "0x10BA2F00")]
		internal static void LayoutFreeGroup(GUILayoutGroup toplevel)
		{
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60000D8")]
		[Address(RVA = "0xBA3840", Offset = "0xBA2C40", VA = "0x10BA3840")]
		private static void LayoutSingleGroup(GUILayoutGroup i)
		{
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x0000216E File Offset: 0x0000036E
		[Token(Token = "0x60000D9")]
		[Address(RVA = "0xBA2220", Offset = "0xBA1620", VA = "0x10BA2220")]
		private static GUILayoutGroup CreateGUILayoutGroupInstanceOfType(Type LayoutType)
		{
			return null;
		}

		// Token: 0x060000DA RID: 218 RVA: 0x0000216E File Offset: 0x0000036E
		[Token(Token = "0x60000DA")]
		[Address(RVA = "0xBA1A90", Offset = "0xBA0E90", VA = "0x10BA1A90")]
		internal static GUILayoutGroup BeginLayoutGroup(GUIStyle style, GUILayoutOption[] options, Type layoutType)
		{
			return null;
		}

		// Token: 0x060000DB RID: 219 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60000DB")]
		[Address(RVA = "0xBA2AA0", Offset = "0xBA1EA0", VA = "0x10BA2AA0")]
		internal static void EndLayoutGroup()
		{
		}

		// Token: 0x060000DC RID: 220 RVA: 0x0000216E File Offset: 0x0000036E
		[Token(Token = "0x60000DC")]
		[Address(RVA = "0xBA1810", Offset = "0xBA0C10", VA = "0x10BA1810")]
		internal static GUILayoutGroup BeginLayoutArea(GUIStyle style, Type layoutType)
		{
			return null;
		}

		// Token: 0x060000DD RID: 221 RVA: 0x0000266C File Offset: 0x0000086C
		[Token(Token = "0x60000DD")]
		[Address(RVA = "0xBA2CB0", Offset = "0xBA20B0", VA = "0x10BA2CB0")]
		public static Rect GetRect(GUIContent content, GUIStyle style, params GUILayoutOption[] options)
		{
			return default(Rect);
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00002684 File Offset: 0x00000884
		[Token(Token = "0x60000DE")]
		[Address(RVA = "0xBA2310", Offset = "0xBA1710", VA = "0x10BA2310")]
		private static Rect DoGetRect(GUIContent content, GUIStyle style, GUILayoutOption[] options)
		{
			return default(Rect);
		}

		// Token: 0x060000DF RID: 223 RVA: 0x0000269C File Offset: 0x0000089C
		[Token(Token = "0x60000DF")]
		[Address(RVA = "0xBA2D20", Offset = "0xBA2120", VA = "0x10BA2D20")]
		public static Rect GetRect(float width, float height, GUIStyle style, params GUILayoutOption[] options)
		{
			return default(Rect);
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x000026B4 File Offset: 0x000008B4
		[Token(Token = "0x60000E0")]
		[Address(RVA = "0xBA28B0", Offset = "0xBA1CB0", VA = "0x10BA28B0")]
		private static Rect DoGetRect(float minWidth, float maxWidth, float minHeight, float maxHeight, GUIStyle style, GUILayoutOption[] options)
		{
			return default(Rect);
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000E1 RID: 225 RVA: 0x0000216E File Offset: 0x0000036E
		[Token(Token = "0x1700002B")]
		internal static GUIStyle spaceStyle
		{
			[Token(Token = "0x60000E1")]
			[Address(RVA = "0xBA4130", Offset = "0xBA3530", VA = "0x10BA4130")]
			get
			{
				return null;
			}
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x0000207E File Offset: 0x0000027E
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60000E2")]
		[Address(RVA = "0xBA4050", Offset = "0xBA3450", VA = "0x10BA4050")]
		static GUILayoutUtility()
		{
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60000E3")]
		[Address(RVA = "0xBA2DB0", Offset = "0xBA21B0", VA = "0x10BA2DB0")]
		private static void Internal_GetWindowRect_Injected(int windowID, out Rect ret)
		{
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60000E4")]
		[Address(RVA = "0xBA2E60", Offset = "0xBA2260", VA = "0x10BA2E60")]
		private static void Internal_MoveWindow_Injected(int windowID, ref Rect r)
		{
		}

		// Token: 0x04000067 RID: 103
		[Token(Token = "0x4000067")]
		private static readonly Dictionary<int, GUILayoutUtility.LayoutCache> s_StoredLayouts;

		// Token: 0x04000068 RID: 104
		[Token(Token = "0x4000068")]
		private static readonly Dictionary<int, GUILayoutUtility.LayoutCache> s_StoredWindows;

		// Token: 0x04000069 RID: 105
		[Token(Token = "0x4000069")]
		internal static GUILayoutUtility.LayoutCache current;

		// Token: 0x0400006A RID: 106
		[Token(Token = "0x400006A")]
		internal static readonly Rect kDummyRect;

		// Token: 0x0400006B RID: 107
		[Token(Token = "0x400006B")]
		private static GUIStyle s_SpaceStyle;

		// Token: 0x02000013 RID: 19
		[Token(Token = "0x2000013")]
		[VisibleToOtherModules]
		internal sealed class LayoutCache
		{
			// Token: 0x060000E5 RID: 229 RVA: 0x0000207E File Offset: 0x0000027E
			[Token(Token = "0x60000E5")]
			[Address(RVA = "0xBB3D20", Offset = "0xBB3120", VA = "0x10BB3D20")]
			[VisibleToOtherModules]
			internal LayoutCache()
			{
			}

			// Token: 0x0400006C RID: 108
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400006C")]
			[VisibleToOtherModules]
			internal GUILayoutGroup topLevel;

			// Token: 0x0400006D RID: 109
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x400006D")]
			internal GenericStack layoutGroups;

			// Token: 0x0400006E RID: 110
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x400006E")]
			internal GUILayoutGroup windows;
		}
	}
}
