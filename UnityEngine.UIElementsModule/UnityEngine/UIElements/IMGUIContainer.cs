using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace UnityEngine.UIElements
{
	// Token: 0x02000012 RID: 18
	[Token(Token = "0x2000012")]
	public class IMGUIContainer : VisualElement, IDisposable
	{
		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600003B RID: 59 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x1700000F")]
		public Action onGUIHandler
		{
			[Token(Token = "0x600003B")]
			[Address(RVA = "0x2DE8D0", Offset = "0x2DDCD0", VA = "0x102DE8D0")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600003C RID: 60 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x17000010")]
		internal ObjectGUIState guiState
		{
			[Token(Token = "0x600003C")]
			[Address(RVA = "0x36E1F0", Offset = "0x36D5F0", VA = "0x1036E1F0")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600003D RID: 61 RVA: 0x00002208 File Offset: 0x00000408
		[Token(Token = "0x17000011")]
		internal Rect lastWorldClip
		{
			[Token(Token = "0x600003D")]
			[Address(RVA = "0x36E280", Offset = "0x36D680", VA = "0x1036E280")]
			[CompilerGenerated]
			get
			{
				return default(Rect);
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600003E RID: 62 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x17000012")]
		private GUILayoutUtility.LayoutCache cache
		{
			[Token(Token = "0x600003E")]
			[Address(RVA = "0x36E170", Offset = "0x36D570", VA = "0x1036E170")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600003F RID: 63 RVA: 0x00002220 File Offset: 0x00000420
		[Token(Token = "0x17000013")]
		private float layoutMeasuredWidth
		{
			[Token(Token = "0x600003F")]
			[Address(RVA = "0x36E380", Offset = "0x36D780", VA = "0x1036E380")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000040 RID: 64 RVA: 0x00002238 File Offset: 0x00000438
		[Token(Token = "0x17000014")]
		private float layoutMeasuredHeight
		{
			[Token(Token = "0x6000040")]
			[Address(RVA = "0x36E2A0", Offset = "0x36D6A0", VA = "0x1036E2A0")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000041 RID: 65 RVA: 0x00002250 File Offset: 0x00000450
		[Token(Token = "0x17000015")]
		public ContextType contextType
		{
			[Token(Token = "0x6000041")]
			[Address(RVA = "0x36E1D0", Offset = "0x36D5D0", VA = "0x1036E1D0")]
			[CompilerGenerated]
			get
			{
				return ContextType.Player;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000042 RID: 66 RVA: 0x00002268 File Offset: 0x00000468
		[Token(Token = "0x17000016")]
		internal bool focusOnlyIfHasFocusableControls
		{
			[Token(Token = "0x6000042")]
			[Address(RVA = "0x36E1E0", Offset = "0x36D5E0", VA = "0x1036E1E0")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000043")]
		[Address(RVA = "0x36DF20", Offset = "0x36D320", VA = "0x1036DF20")]
		private void SaveGlobals()
		{
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000044")]
		[Address(RVA = "0x36DDE0", Offset = "0x36D1E0", VA = "0x1036DDE0")]
		private void RestoreGlobals()
		{
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000045")]
		[Address(RVA = "0x36C8F0", Offset = "0x36BCF0", VA = "0x1036C8F0")]
		private void DoOnGUI(Event evt, Matrix4x4 parentTransform, Rect clippingRect, bool isComputingLayout, Rect layoutSize, Action onGUIHandler, bool canAffectFocus = true)
		{
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000046")]
		[Address(RVA = "0x36DDB0", Offset = "0x36D1B0", VA = "0x1036DDB0")]
		public void MarkDirtyLayout()
		{
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00002280 File Offset: 0x00000480
		[Token(Token = "0x6000047")]
		[Address(RVA = "0x36E030", Offset = "0x36D430", VA = "0x1036E030")]
		internal bool SendEventToIMGUI(EventBase evt, bool canAffectFocus = true)
		{
			return default(bool);
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00002298 File Offset: 0x00000498
		[Token(Token = "0x6000048")]
		[Address(RVA = "0x36DCF0", Offset = "0x36D0F0", VA = "0x1036DCF0")]
		internal bool HandleIMGUIEvent(Event e, bool canAffectFocus)
		{
			return default(bool);
		}

		// Token: 0x06000049 RID: 73 RVA: 0x000022B0 File Offset: 0x000004B0
		[Token(Token = "0x6000049")]
		[Address(RVA = "0x36D900", Offset = "0x36CD00", VA = "0x1036D900")]
		internal bool HandleIMGUIEvent(Event e, Action onGUIHandler, bool canAffectFocus)
		{
			return default(bool);
		}

		// Token: 0x0600004A RID: 74 RVA: 0x000022C8 File Offset: 0x000004C8
		[Token(Token = "0x600004A")]
		[Address(RVA = "0x36D9B0", Offset = "0x36CDB0", VA = "0x1036D9B0")]
		private bool HandleIMGUIEvent(Event e, Matrix4x4 worldTransform, Rect clippingRect, Action onGUIHandler, bool canAffectFocus)
		{
			return default(bool);
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600004B")]
		[Address(RVA = "0x36D620", Offset = "0x36CA20", VA = "0x1036D620")]
		private static void GetCurrentTransformAndClip(IMGUIContainer container, Event evt, out Matrix4x4 transform, out Rect clipRect)
		{
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600004C")]
		[Address(RVA = "0x36C880", Offset = "0x36BC80", VA = "0x1036C880", Slot = "18")]
		public void Dispose()
		{
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600004D")]
		[Address(RVA = "0x36C850", Offset = "0x36BC50", VA = "0x1036C850", Slot = "19")]
		protected virtual void Dispose(bool disposeManaged)
		{
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600004E")]
		[Address(RVA = "0x36E140", Offset = "0x36D540", VA = "0x1036E140")]
		static IMGUIContainer()
		{
		}

		// Token: 0x04000025 RID: 37
		[FieldOffset(Offset = "0x128")]
		[Token(Token = "0x4000025")]
		private Action m_OnGUIHandler;

		// Token: 0x04000026 RID: 38
		[FieldOffset(Offset = "0x12C")]
		[Token(Token = "0x4000026")]
		private ObjectGUIState m_ObjectGUIState;

		// Token: 0x04000027 RID: 39
		[FieldOffset(Offset = "0x130")]
		[Token(Token = "0x4000027")]
		internal bool useOwnerObjectGUIState;

		// Token: 0x04000028 RID: 40
		[FieldOffset(Offset = "0x134")]
		[Token(Token = "0x4000028")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private Rect <lastWorldClip>k__BackingField;

		// Token: 0x04000029 RID: 41
		[FieldOffset(Offset = "0x144")]
		[Token(Token = "0x4000029")]
		private GUILayoutUtility.LayoutCache m_Cache;

		// Token: 0x0400002A RID: 42
		[FieldOffset(Offset = "0x148")]
		[Token(Token = "0x400002A")]
		private Rect m_CachedClippingRect;

		// Token: 0x0400002B RID: 43
		[FieldOffset(Offset = "0x158")]
		[Token(Token = "0x400002B")]
		private Matrix4x4 m_CachedTransform;

		// Token: 0x0400002C RID: 44
		[FieldOffset(Offset = "0x198")]
		[Token(Token = "0x400002C")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private ContextType <contextType>k__BackingField;

		// Token: 0x0400002D RID: 45
		[FieldOffset(Offset = "0x19C")]
		[Token(Token = "0x400002D")]
		private bool lostFocus;

		// Token: 0x0400002E RID: 46
		[FieldOffset(Offset = "0x19D")]
		[Token(Token = "0x400002E")]
		private bool receivedFocus;

		// Token: 0x0400002F RID: 47
		[FieldOffset(Offset = "0x1A0")]
		[Token(Token = "0x400002F")]
		private FocusChangeDirection focusChangeDirection;

		// Token: 0x04000030 RID: 48
		[FieldOffset(Offset = "0x1A4")]
		[Token(Token = "0x4000030")]
		private bool hasFocusableControls;

		// Token: 0x04000031 RID: 49
		[FieldOffset(Offset = "0x1A8")]
		[Token(Token = "0x4000031")]
		private int newKeyboardFocusControlID;

		// Token: 0x04000032 RID: 50
		[FieldOffset(Offset = "0x1AC")]
		[Token(Token = "0x4000032")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private bool <focusOnlyIfHasFocusableControls>k__BackingField;

		// Token: 0x04000033 RID: 51
		[Token(Token = "0x4000033")]
		public static readonly string ussClassName;

		// Token: 0x04000034 RID: 52
		[FieldOffset(Offset = "0x1B0")]
		[Token(Token = "0x4000034")]
		private IMGUIContainer.GUIGlobals m_GUIGlobals;

		// Token: 0x02000013 RID: 19
		[Token(Token = "0x2000013")]
		private struct GUIGlobals
		{
			// Token: 0x04000035 RID: 53
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000035")]
			public Matrix4x4 matrix;

			// Token: 0x04000036 RID: 54
			[FieldOffset(Offset = "0x40")]
			[Token(Token = "0x4000036")]
			public Color color;

			// Token: 0x04000037 RID: 55
			[FieldOffset(Offset = "0x50")]
			[Token(Token = "0x4000037")]
			public Color contentColor;

			// Token: 0x04000038 RID: 56
			[FieldOffset(Offset = "0x60")]
			[Token(Token = "0x4000038")]
			public Color backgroundColor;

			// Token: 0x04000039 RID: 57
			[FieldOffset(Offset = "0x70")]
			[Token(Token = "0x4000039")]
			public bool enabled;

			// Token: 0x0400003A RID: 58
			[FieldOffset(Offset = "0x71")]
			[Token(Token = "0x400003A")]
			public bool changed;

			// Token: 0x0400003B RID: 59
			[FieldOffset(Offset = "0x74")]
			[Token(Token = "0x400003B")]
			public int displayIndex;
		}
	}
}
