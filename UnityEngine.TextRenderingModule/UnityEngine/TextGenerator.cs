using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000005 RID: 5
	[Token(Token = "0x2000005")]
	[UsedByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x49EF0", Offset = "0x492F0")]
	[StructLayout(0)]
	public sealed class TextGenerator : IDisposable
	{
		// Token: 0x06000004 RID: 4 RVA: 0x00002096 File Offset: 0x00000296
		[Token(Token = "0x6000004")]
		[Address(RVA = "0x1069710", Offset = "0x1068B10", VA = "0x11069710")]
		public TextGenerator()
		{
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002096 File Offset: 0x00000296
		[Token(Token = "0x6000005")]
		[Address(RVA = "0x1069650", Offset = "0x1068A50", VA = "0x11069650")]
		public TextGenerator(int initialCapacity)
		{
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002096 File Offset: 0x00000296
		[Token(Token = "0x6000006")]
		[Address(RVA = "0x1068490", Offset = "0x1067890", VA = "0x11068490", Slot = "1")]
		protected override void Finalize()
		{
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002096 File Offset: 0x00000296
		[Token(Token = "0x6000007")]
		[Address(RVA = "0x1069320", Offset = "0x1068720", VA = "0x11069320", Slot = "4")]
		void IDisposable.Dispose()
		{
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000008 RID: 8 RVA: 0x00002098 File Offset: 0x00000298
		[Token(Token = "0x17000001")]
		public int characterCountVisible
		{
			[Token(Token = "0x6000008")]
			[Address(RVA = "0x10697D0", Offset = "0x1068BD0", VA = "0x110697D0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000020B0 File Offset: 0x000002B0
		[Token(Token = "0x6000009")]
		[Address(RVA = "0x1069390", Offset = "0x1068790", VA = "0x11069390")]
		private TextGenerationSettings ValidatedSettings(TextGenerationSettings settings)
		{
			return default(TextGenerationSettings);
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002096 File Offset: 0x00000296
		[Token(Token = "0x600000A")]
		[Address(RVA = "0x1068790", Offset = "0x1067B90", VA = "0x11068790")]
		public void Invalidate()
		{
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002096 File Offset: 0x00000296
		[Token(Token = "0x600000B")]
		[Address(RVA = "0x1068560", Offset = "0x1067960", VA = "0x11068560")]
		public void GetCharacters(List<UICharInfo> characters)
		{
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002096 File Offset: 0x00000296
		[Token(Token = "0x600000C")]
		[Address(RVA = "0x1068590", Offset = "0x1067990", VA = "0x11068590")]
		public void GetLines(List<UILineInfo> lines)
		{
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002096 File Offset: 0x00000296
		[Token(Token = "0x600000D")]
		[Address(RVA = "0x1068710", Offset = "0x1067B10", VA = "0x11068710")]
		public void GetVertices(List<UIVertex> vertices)
		{
		}

		// Token: 0x0600000E RID: 14 RVA: 0x000020C8 File Offset: 0x000002C8
		[Token(Token = "0x600000E")]
		[Address(RVA = "0x1068660", Offset = "0x1067A60", VA = "0x11068660")]
		public float GetPreferredWidth(string str, TextGenerationSettings settings)
		{
			return 0f;
		}

		// Token: 0x0600000F RID: 15 RVA: 0x000020E0 File Offset: 0x000002E0
		[Token(Token = "0x600000F")]
		[Address(RVA = "0x10685C0", Offset = "0x10679C0", VA = "0x110685C0")]
		public float GetPreferredHeight(string str, TextGenerationSettings settings)
		{
			return 0f;
		}

		// Token: 0x06000010 RID: 16 RVA: 0x000020F8 File Offset: 0x000002F8
		[Token(Token = "0x6000010")]
		[Address(RVA = "0x1068EC0", Offset = "0x10682C0", VA = "0x11068EC0")]
		public bool PopulateWithErrors(string str, TextGenerationSettings settings, GameObject context)
		{
			return default(bool);
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002110 File Offset: 0x00000310
		[Token(Token = "0x6000011")]
		[Address(RVA = "0x10692D0", Offset = "0x10686D0", VA = "0x110692D0")]
		public bool Populate(string str, TextGenerationSettings settings)
		{
			return default(bool);
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002128 File Offset: 0x00000328
		[Token(Token = "0x6000012")]
		[Address(RVA = "0x1068E00", Offset = "0x1068200", VA = "0x11068E00")]
		private TextGenerationError PopulateWithError(string str, TextGenerationSettings settings)
		{
			return TextGenerationError.None;
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002140 File Offset: 0x00000340
		[Token(Token = "0x6000013")]
		[Address(RVA = "0x10687A0", Offset = "0x1067BA0", VA = "0x110687A0")]
		private TextGenerationError PopulateAlways(string str, TextGenerationSettings settings)
		{
			return TextGenerationError.None;
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000014 RID: 20 RVA: 0x00002156 File Offset: 0x00000356
		[Token(Token = "0x17000002")]
		public IList<UIVertex> verts
		{
			[Token(Token = "0x6000014")]
			[Address(RVA = "0x1069950", Offset = "0x1068D50", VA = "0x11069950")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000015 RID: 21 RVA: 0x00002156 File Offset: 0x00000356
		[Token(Token = "0x17000003")]
		public IList<UICharInfo> characters
		{
			[Token(Token = "0x6000015")]
			[Address(RVA = "0x1069830", Offset = "0x1068C30", VA = "0x11069830")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000016 RID: 22 RVA: 0x00002156 File Offset: 0x00000356
		[Token(Token = "0x17000004")]
		public IList<UILineInfo> lines
		{
			[Token(Token = "0x6000016")]
			[Address(RVA = "0x10698A0", Offset = "0x1068CA0", VA = "0x110698A0")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000017 RID: 23 RVA: 0x0000215C File Offset: 0x0000035C
		[Token(Token = "0x17000005")]
		public Rect rectExtents
		{
			[Token(Token = "0x6000017")]
			[Address(RVA = "0x1069910", Offset = "0x1068D10", VA = "0x11069910")]
			get
			{
				return default(Rect);
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000018 RID: 24 RVA: 0x00002174 File Offset: 0x00000374
		[Token(Token = "0x17000006")]
		public int characterCount
		{
			[Token(Token = "0x6000018")]
			[Address(RVA = "0x1069800", Offset = "0x1068C00", VA = "0x11069800")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000019 RID: 25 RVA: 0x0000218C File Offset: 0x0000038C
		[Token(Token = "0x17000007")]
		public int lineCount
		{
			[Token(Token = "0x6000019")]
			[Address(RVA = "0x1069870", Offset = "0x1068C70", VA = "0x11069870")]
			get
			{
				return 0;
			}
		}

		// Token: 0x0600001A RID: 26 RVA: 0x000021A4 File Offset: 0x000003A4
		[Token(Token = "0x600001A")]
		[Address(RVA = "0x1068740", Offset = "0x1067B40", VA = "0x11068740")]
		[NativeMethod]
		private static IntPtr Internal_Create()
		{
			return 0;
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002096 File Offset: 0x00000296
		[Token(Token = "0x600001B")]
		[Address(RVA = "0x1068760", Offset = "0x1067B60", VA = "0x11068760")]
		[NativeMethod]
		private static void Internal_Destroy(IntPtr ptr)
		{
		}

		// Token: 0x0600001C RID: 28 RVA: 0x000021BC File Offset: 0x000003BC
		[Token(Token = "0x600001C")]
		[Address(RVA = "0x1069230", Offset = "0x1068630", VA = "0x11069230")]
		internal bool Populate_Internal(string str, Font font, Color color, int fontSize, float scaleFactor, float lineSpacing, FontStyle style, bool richText, bool resizeTextForBestFit, int resizeTextMinSize, int resizeTextMaxSize, int verticalOverFlow, int horizontalOverflow, bool updateBounds, TextAnchor anchor, float extentsX, float extentsY, float pivotX, float pivotY, bool generateOutOfBounds, bool alignByGeometry, out uint error)
		{
			return default(bool);
		}

		// Token: 0x0600001D RID: 29 RVA: 0x000021D4 File Offset: 0x000003D4
		[Token(Token = "0x600001D")]
		[Address(RVA = "0x1069110", Offset = "0x1068510", VA = "0x11069110")]
		internal bool Populate_Internal(string str, Font font, Color color, int fontSize, float scaleFactor, float lineSpacing, FontStyle style, bool richText, bool resizeTextForBestFit, int resizeTextMinSize, int resizeTextMaxSize, VerticalWrapMode verticalOverFlow, HorizontalWrapMode horizontalOverflow, bool updateBounds, TextAnchor anchor, Vector2 extents, Vector2 pivot, bool generateOutOfBounds, bool alignByGeometry, out TextGenerationError error)
		{
			return default(bool);
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002096 File Offset: 0x00000296
		[Token(Token = "0x600001E")]
		[Address(RVA = "0x1068710", Offset = "0x1067B10", VA = "0x11068710")]
		[NativeThrows]
		private void GetVerticesInternal(object vertices)
		{
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002096 File Offset: 0x00000296
		[Token(Token = "0x600001F")]
		[Address(RVA = "0x1068560", Offset = "0x1067960", VA = "0x11068560")]
		[NativeThrows]
		private void GetCharactersInternal(object characters)
		{
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002096 File Offset: 0x00000296
		[Token(Token = "0x6000020")]
		[Address(RVA = "0x1068590", Offset = "0x1067990", VA = "0x11068590")]
		[NativeThrows]
		private void GetLinesInternal(object lines)
		{
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002096 File Offset: 0x00000296
		[Token(Token = "0x6000021")]
		[Address(RVA = "0x10698E0", Offset = "0x1068CE0", VA = "0x110698E0")]
		private void get_rectExtents_Injected(out Rect ret)
		{
		}

		// Token: 0x06000022 RID: 34 RVA: 0x000021EC File Offset: 0x000003EC
		[Token(Token = "0x6000022")]
		[Address(RVA = "0x1069070", Offset = "0x1068470", VA = "0x11069070")]
		private bool Populate_Internal_Injected(string str, Font font, ref Color color, int fontSize, float scaleFactor, float lineSpacing, FontStyle style, bool richText, bool resizeTextForBestFit, int resizeTextMinSize, int resizeTextMaxSize, int verticalOverFlow, int horizontalOverflow, bool updateBounds, TextAnchor anchor, float extentsX, float extentsY, float pivotX, float pivotY, bool generateOutOfBounds, bool alignByGeometry, out uint error)
		{
			return default(bool);
		}

		// Token: 0x0400001D RID: 29
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400001D")]
		internal IntPtr m_Ptr;

		// Token: 0x0400001E RID: 30
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400001E")]
		private string m_LastString;

		// Token: 0x0400001F RID: 31
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400001F")]
		private TextGenerationSettings m_LastSettings;

		// Token: 0x04000020 RID: 32
		[Cpp2IlInjected.FieldOffset(Offset = "0x68")]
		[Token(Token = "0x4000020")]
		private bool m_HasGenerated;

		// Token: 0x04000021 RID: 33
		[Cpp2IlInjected.FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x4000021")]
		private TextGenerationError m_LastValid;

		// Token: 0x04000022 RID: 34
		[Cpp2IlInjected.FieldOffset(Offset = "0x70")]
		[Token(Token = "0x4000022")]
		private readonly List<UIVertex> m_Verts;

		// Token: 0x04000023 RID: 35
		[Cpp2IlInjected.FieldOffset(Offset = "0x74")]
		[Token(Token = "0x4000023")]
		private readonly List<UICharInfo> m_Characters;

		// Token: 0x04000024 RID: 36
		[Cpp2IlInjected.FieldOffset(Offset = "0x78")]
		[Token(Token = "0x4000024")]
		private readonly List<UILineInfo> m_Lines;

		// Token: 0x04000025 RID: 37
		[Cpp2IlInjected.FieldOffset(Offset = "0x7C")]
		[Token(Token = "0x4000025")]
		private bool m_CachedVerts;

		// Token: 0x04000026 RID: 38
		[Cpp2IlInjected.FieldOffset(Offset = "0x7D")]
		[Token(Token = "0x4000026")]
		private bool m_CachedCharacters;

		// Token: 0x04000027 RID: 39
		[Cpp2IlInjected.FieldOffset(Offset = "0x7E")]
		[Token(Token = "0x4000027")]
		private bool m_CachedLines;
	}
}
