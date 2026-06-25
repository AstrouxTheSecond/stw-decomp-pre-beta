using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200001C RID: 28
	[Token(Token = "0x200001C")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x63E0", Offset = "0x57E0")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x63E0", Offset = "0x57E0")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x63E0", Offset = "0x57E0")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x63E0", Offset = "0x57E0")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x63E0", Offset = "0x57E0")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x63E0", Offset = "0x57E0")]
	public class GUIUtility
	{
		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000188 RID: 392 RVA: 0x000029FC File Offset: 0x00000BFC
		[Token(Token = "0x17000061")]
		[NativeProperty]
		internal static float pixelsPerPoint
		{
			[Token(Token = "0x6000188")]
			[Address(RVA = "0xBAC020", Offset = "0xBAB420", VA = "0x10BAC020")]
			[VisibleToOtherModules]
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000189 RID: 393 RVA: 0x00002A14 File Offset: 0x00000C14
		[Token(Token = "0x17000062")]
		[NativeProperty]
		internal static int guiDepth
		{
			[Token(Token = "0x6000189")]
			[Address(RVA = "0xBAC000", Offset = "0xBAB400", VA = "0x10BAC000")]
			[VisibleToOtherModules]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000063 RID: 99
		// (set) Token: 0x0600018A RID: 394 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000063")]
		[NativeProperty]
		internal static bool mouseUsed
		{
			[Token(Token = "0x600018A")]
			[Address(RVA = "0xBAC110", Offset = "0xBAB510", VA = "0x10BAC110")]
			set
			{
			}
		}

		// Token: 0x17000064 RID: 100
		// (set) Token: 0x0600018B RID: 395 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000064")]
		[Attribute(Name = "StaticAccessorAttribute", RVA = "0x9810", Offset = "0x8C10")]
		internal static bool textFieldInput
		{
			[Token(Token = "0x600018B")]
			[Address(RVA = "0xBAC170", Offset = "0xBAB570", VA = "0x10BAC170")]
			set
			{
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x0600018C RID: 396 RVA: 0x0000216E File Offset: 0x0000036E
		// (set) Token: 0x0600018D RID: 397 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000065")]
		public static string systemCopyBuffer
		{
			[Token(Token = "0x600018C")]
			[Address(RVA = "0xBAC050", Offset = "0xBAB450", VA = "0x10BAC050")]
			[FreeFunction]
			get
			{
				return null;
			}
			[Token(Token = "0x600018D")]
			[Address(RVA = "0xBAC140", Offset = "0xBAB540", VA = "0x10BAC140")]
			[FreeFunction]
			set
			{
			}
		}

		// Token: 0x0600018E RID: 398 RVA: 0x00002A2C File Offset: 0x00000C2C
		[Token(Token = "0x600018E")]
		[Address(RVA = "0xBAB670", Offset = "0xBAAA70", VA = "0x10BAB670")]
		[Attribute(Name = "StaticAccessorAttribute", RVA = "0x6B50", Offset = "0x5F50")]
		public static int GetControlID(int hint, FocusType focusType, Rect rect)
		{
			return 0;
		}

		// Token: 0x0600018F RID: 399 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600018F")]
		[Address(RVA = "0xBAAF10", Offset = "0xBAA310", VA = "0x10BAAF10")]
		[VisibleToOtherModules]
		internal static void BeginContainerFromOwner(ScriptableObject owner)
		{
		}

		// Token: 0x06000190 RID: 400 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000190")]
		[Address(RVA = "0xBAAF40", Offset = "0xBAA340", VA = "0x10BAAF40")]
		[VisibleToOtherModules]
		internal static void BeginContainer(ObjectGUIState objectGUIState)
		{
		}

		// Token: 0x06000191 RID: 401 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000191")]
		[Address(RVA = "0xBABB70", Offset = "0xBAAF70", VA = "0x10BABB70")]
		[NativeMethod]
		internal static void Internal_EndContainer()
		{
		}

		// Token: 0x06000192 RID: 402 RVA: 0x00002A44 File Offset: 0x00000C44
		[Token(Token = "0x6000192")]
		[Address(RVA = "0xBAB0F0", Offset = "0xBAA4F0", VA = "0x10BAB0F0")]
		[VisibleToOtherModules]
		internal static int CheckForTabEvent(Event evt)
		{
			return 0;
		}

		// Token: 0x06000193 RID: 403 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000193")]
		[Address(RVA = "0xBABEF0", Offset = "0xBAB2F0", VA = "0x10BABEF0")]
		[VisibleToOtherModules]
		internal static void SetKeyboardControlToFirstControlId()
		{
		}

		// Token: 0x06000194 RID: 404 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000194")]
		[Address(RVA = "0xBABF10", Offset = "0xBAB310", VA = "0x10BABF10")]
		[VisibleToOtherModules]
		internal static void SetKeyboardControlToLastControlId()
		{
		}

		// Token: 0x06000195 RID: 405 RVA: 0x00002A5C File Offset: 0x00000C5C
		[Token(Token = "0x6000195")]
		[Address(RVA = "0xBAB870", Offset = "0xBAAC70", VA = "0x10BAB870")]
		[VisibleToOtherModules]
		internal static bool HasFocusableControls()
		{
			return default(bool);
		}

		// Token: 0x06000196 RID: 406 RVA: 0x00002A74 File Offset: 0x00000C74
		[Token(Token = "0x6000196")]
		[Address(RVA = "0xBABD30", Offset = "0xBAB130", VA = "0x10BABD30")]
		[VisibleToOtherModules]
		internal static bool OwnsId(int id)
		{
			return default(bool);
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000197 RID: 407 RVA: 0x0000216E File Offset: 0x0000036E
		[Token(Token = "0x17000066")]
		[Attribute(Name = "StaticAccessorAttribute", RVA = "0x98C0", Offset = "0x8CC0")]
		internal static string compositionString
		{
			[Token(Token = "0x6000197")]
			[Address(RVA = "0xBABFE0", Offset = "0xBAB3E0", VA = "0x10BABFE0")]
			[VisibleToOtherModules]
			get
			{
				return null;
			}
		}

		// Token: 0x17000067 RID: 103
		// (set) Token: 0x06000198 RID: 408 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000067")]
		[Attribute(Name = "StaticAccessorAttribute", RVA = "0x98C0", Offset = "0x8CC0")]
		internal static Vector2 compositionCursorPos
		{
			[Token(Token = "0x6000198")]
			[Address(RVA = "0xBAC0A0", Offset = "0xBAB4A0", VA = "0x10BAC0A0")]
			[VisibleToOtherModules]
			set
			{
			}
		}

		// Token: 0x06000199 RID: 409 RVA: 0x00002A8C File Offset: 0x00000C8C
		[Token(Token = "0x6000199")]
		[Address(RVA = "0xBABBE0", Offset = "0xBAAFE0", VA = "0x10BABBE0")]
		private static int Internal_GetHotControl()
		{
			return 0;
		}

		// Token: 0x0600019A RID: 410 RVA: 0x00002AA4 File Offset: 0x00000CA4
		[Token(Token = "0x600019A")]
		[Address(RVA = "0xBABC00", Offset = "0xBAB000", VA = "0x10BABC00")]
		private static int Internal_GetKeyboardControl()
		{
			return 0;
		}

		// Token: 0x0600019B RID: 411 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600019B")]
		[Address(RVA = "0xBABC20", Offset = "0xBAB020", VA = "0x10BABC20")]
		private static void Internal_SetHotControl(int value)
		{
		}

		// Token: 0x0600019C RID: 412 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600019C")]
		[Address(RVA = "0xBABC50", Offset = "0xBAB050", VA = "0x10BABC50")]
		private static void Internal_SetKeyboardControl(int value)
		{
		}

		// Token: 0x0600019D RID: 413 RVA: 0x0000216E File Offset: 0x0000036E
		[Token(Token = "0x600019D")]
		[Address(RVA = "0xBABBB0", Offset = "0xBAAFB0", VA = "0x10BABBB0")]
		private static object Internal_GetDefaultSkin(int skinMode)
		{
			return null;
		}

		// Token: 0x0600019E RID: 414 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600019E")]
		[Address(RVA = "0xBABB90", Offset = "0xBAAF90", VA = "0x10BABB90")]
		private static void Internal_ExitGUI()
		{
		}

		// Token: 0x0600019F RID: 415 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600019F")]
		[Address(RVA = "0xBABCF0", Offset = "0xBAB0F0", VA = "0x10BABCF0")]
		[RequiredByNativeCode]
		private static void MarkGUIChanged()
		{
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x00002ABC File Offset: 0x00000CBC
		[Token(Token = "0x60001A0")]
		[Address(RVA = "0xBAB620", Offset = "0xBAAA20", VA = "0x10BAB620")]
		public static int GetControlID(FocusType focus)
		{
			return 0;
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x00002AD4 File Offset: 0x00000CD4
		[Token(Token = "0x60001A1")]
		[Address(RVA = "0xBAB6A0", Offset = "0xBAAAA0", VA = "0x10BAB6A0")]
		public static int GetControlID(FocusType focus, Rect position)
		{
			return 0;
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x00002AEC File Offset: 0x00000CEC
		[Token(Token = "0x60001A2")]
		[Address(RVA = "0xBAB5D0", Offset = "0xBAA9D0", VA = "0x10BAB5D0")]
		public static int GetControlID(int hint, FocusType focus)
		{
			return 0;
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x0000216E File Offset: 0x0000036E
		[Token(Token = "0x60001A3")]
		[Address(RVA = "0xBAB740", Offset = "0xBAAB40", VA = "0x10BAB740")]
		public static object GetStateObject(Type t, int controlID)
		{
			return null;
		}

		// Token: 0x17000068 RID: 104
		// (set) Token: 0x060001A4 RID: 420 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000068")]
		internal static bool guiIsExiting
		{
			[Token(Token = "0x60001A4")]
			[Address(RVA = "0xBAC0D0", Offset = "0xBAB4D0", VA = "0x10BAC0D0")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060001A5 RID: 421 RVA: 0x00002B04 File Offset: 0x00000D04
		// (set) Token: 0x060001A6 RID: 422 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000069")]
		public static int hotControl
		{
			[Token(Token = "0x60001A5")]
			[Address(RVA = "0xBABBE0", Offset = "0xBAAFE0", VA = "0x10BABBE0")]
			get
			{
				return 0;
			}
			[Token(Token = "0x60001A6")]
			[Address(RVA = "0xBABC20", Offset = "0xBAB020", VA = "0x10BABC20")]
			set
			{
			}
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60001A7")]
		[Address(RVA = "0xBABFA0", Offset = "0xBAB3A0", VA = "0x10BABFA0")]
		[RequiredByNativeCode]
		internal static void TakeCapture()
		{
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60001A8")]
		[Address(RVA = "0xBABDB0", Offset = "0xBAB1B0", VA = "0x10BABDB0")]
		[RequiredByNativeCode]
		internal static void RemoveCapture()
		{
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060001A9 RID: 425 RVA: 0x00002B1C File Offset: 0x00000D1C
		// (set) Token: 0x060001AA RID: 426 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x1700006A")]
		public static int keyboardControl
		{
			[Token(Token = "0x60001A9")]
			[Address(RVA = "0xBABC00", Offset = "0xBAB000", VA = "0x10BABC00")]
			get
			{
				return 0;
			}
			[Token(Token = "0x60001AA")]
			[Address(RVA = "0xBABC50", Offset = "0xBAB050", VA = "0x10BABC50")]
			set
			{
			}
		}

		// Token: 0x060001AB RID: 427 RVA: 0x00002B34 File Offset: 0x00000D34
		[Token(Token = "0x60001AB")]
		[Address(RVA = "0xBAB890", Offset = "0xBAAC90", VA = "0x10BAB890")]
		internal static bool HasKeyFocus(int controlID)
		{
			return default(bool);
		}

		// Token: 0x060001AC RID: 428 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60001AC")]
		[Address(RVA = "0xBAB550", Offset = "0xBAA950", VA = "0x10BAB550")]
		public static void ExitGUI()
		{
		}

		// Token: 0x060001AD RID: 429 RVA: 0x0000216E File Offset: 0x0000036E
		[Token(Token = "0x60001AD")]
		[Address(RVA = "0xBAB6E0", Offset = "0xBAAAE0", VA = "0x10BAB6E0")]
		internal static GUISkin GetDefaultSkin()
		{
			return null;
		}

		// Token: 0x060001AE RID: 430 RVA: 0x00002B4C File Offset: 0x00000D4C
		[Token(Token = "0x60001AE")]
		[Address(RVA = "0xBABD60", Offset = "0xBAB160", VA = "0x10BABD60")]
		[RequiredByNativeCode]
		internal static bool ProcessEvent(int instanceID, IntPtr nativeEventPtr)
		{
			return default(bool);
		}

		// Token: 0x060001AF RID: 431 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60001AF")]
		[Address(RVA = "0xBAB1E0", Offset = "0xBAA5E0", VA = "0x10BAB1E0")]
		[VisibleToOtherModules]
		internal static void EndContainer()
		{
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60001B0")]
		[Address(RVA = "0xBAAF80", Offset = "0xBAA380", VA = "0x10BAAF80")]
		[RequiredByNativeCode]
		internal static void BeginGUI(int skinMode, int instanceID, int useGUILayout)
		{
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60001B1")]
		[Address(RVA = "0xBAB2B0", Offset = "0xBAA6B0", VA = "0x10BAB2B0")]
		[RequiredByNativeCode]
		internal static void EndGUI(int layoutType)
		{
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x00002B64 File Offset: 0x00000D64
		[Token(Token = "0x60001B2")]
		[Address(RVA = "0xBAB220", Offset = "0xBAA620", VA = "0x10BAB220")]
		[RequiredByNativeCode]
		internal static bool EndGUIFromException(Exception exception)
		{
			return default(bool);
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x00002B7C File Offset: 0x00000D7C
		[Token(Token = "0x60001B3")]
		[Address(RVA = "0xBAB190", Offset = "0xBAA590", VA = "0x10BAB190")]
		[RequiredByNativeCode]
		internal static bool EndContainerGUIFromException(Exception exception)
		{
			return default(bool);
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60001B4")]
		[Address(RVA = "0xBABDF0", Offset = "0xBAB1F0", VA = "0x10BABDF0")]
		[VisibleToOtherModules]
		internal static void ResetGlobalState()
		{
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x00002B94 File Offset: 0x00000D94
		[Token(Token = "0x60001B5")]
		[Address(RVA = "0xBABC80", Offset = "0xBAB080", VA = "0x10BABC80")]
		[VisibleToOtherModules]
		internal static bool IsExitGUIException(Exception exception)
		{
			return default(bool);
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x00002BAC File Offset: 0x00000DAC
		[Token(Token = "0x60001B6")]
		[Address(RVA = "0xBABF30", Offset = "0xBAB330", VA = "0x10BABF30")]
		[VisibleToOtherModules]
		internal static bool ShouldRethrowException(Exception exception)
		{
			return default(bool);
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60001B7")]
		[Address(RVA = "0xBAB120", Offset = "0xBAA520", VA = "0x10BAB120")]
		internal static void CheckOnGUI()
		{
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x00002BC4 File Offset: 0x00000DC4
		[Token(Token = "0x60001B8")]
		[Address(RVA = "0xBAB900", Offset = "0xBAAD00", VA = "0x10BAB900")]
		internal static bool HitTest(Rect rect, Vector2 point, int offset)
		{
			return default(bool);
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x00002BDC File Offset: 0x00000DDC
		[Token(Token = "0x60001B9")]
		[Address(RVA = "0xBAB9A0", Offset = "0xBAADA0", VA = "0x10BAB9A0")]
		internal static bool HitTest(Rect rect, Vector2 point, bool isDirectManipulationDevice)
		{
			return default(bool);
		}

		// Token: 0x060001BA RID: 442 RVA: 0x00002BF4 File Offset: 0x00000DF4
		[Token(Token = "0x60001BA")]
		[Address(RVA = "0xBABA40", Offset = "0xBAAE40", VA = "0x10BABA40")]
		internal static bool HitTest(Rect rect, Event evt)
		{
			return default(bool);
		}

		// Token: 0x060001BB RID: 443 RVA: 0x00002C0C File Offset: 0x00000E0C
		[Token(Token = "0x60001BB")]
		[Address(RVA = "0xBAB5A0", Offset = "0xBAA9A0", VA = "0x10BAB5A0")]
		private static int GetControlID_Injected(int hint, FocusType focusType, ref Rect rect)
		{
			return 0;
		}

		// Token: 0x060001BC RID: 444 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60001BC")]
		[Address(RVA = "0xBAC070", Offset = "0xBAB470", VA = "0x10BAC070")]
		private static void set_compositionCursorPos_Injected(ref Vector2 value)
		{
		}

		// Token: 0x040000AA RID: 170
		[Token(Token = "0x40000AA")]
		[VisibleToOtherModules]
		internal static int s_SkinMode;

		// Token: 0x040000AB RID: 171
		[Token(Token = "0x40000AB")]
		[VisibleToOtherModules]
		internal static int s_OriginalID;

		// Token: 0x040000AC RID: 172
		[Token(Token = "0x40000AC")]
		[VisibleToOtherModules]
		internal static Action takeCapture;

		// Token: 0x040000AD RID: 173
		[Token(Token = "0x40000AD")]
		[VisibleToOtherModules]
		internal static Action releaseCapture;

		// Token: 0x040000AE RID: 174
		[Token(Token = "0x40000AE")]
		[VisibleToOtherModules]
		internal static Func<int, IntPtr, bool> processEvent;

		// Token: 0x040000AF RID: 175
		[Token(Token = "0x40000AF")]
		[VisibleToOtherModules]
		internal static Action cleanupRoots;

		// Token: 0x040000B0 RID: 176
		[Token(Token = "0x40000B0")]
		[VisibleToOtherModules]
		internal static Func<Exception, bool> endContainerGUIFromException;

		// Token: 0x040000B1 RID: 177
		[Token(Token = "0x40000B1")]
		[VisibleToOtherModules]
		internal static Action guiChanged;

		// Token: 0x040000B2 RID: 178
		[Token(Token = "0x40000B2")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private static bool <guiIsExiting>k__BackingField;

		// Token: 0x040000B3 RID: 179
		[Token(Token = "0x40000B3")]
		internal static Func<bool> s_HasCurrentWindowKeyFocusFunc;
	}
}
