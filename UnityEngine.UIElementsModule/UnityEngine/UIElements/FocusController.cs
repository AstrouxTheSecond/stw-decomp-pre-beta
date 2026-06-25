using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace UnityEngine.UIElements
{
	// Token: 0x02000010 RID: 16
	[Token(Token = "0x2000010")]
	public class FocusController
	{
		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600002F RID: 47 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x1700000D")]
		private IFocusRing focusRing
		{
			[Token(Token = "0x600002F")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x06000030 RID: 48 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x6000030")]
		[Address(RVA = "0x36BEE0", Offset = "0x36B2E0", VA = "0x1036BEE0")]
		internal Focusable GetLeafFocusedElement()
		{
			return null;
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000031")]
		[Address(RVA = "0x36BE00", Offset = "0x36B200", VA = "0x1036BE00")]
		internal void DoFocusChange(Focusable f)
		{
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000032")]
		[Address(RVA = "0x36BD00", Offset = "0x36B100", VA = "0x1036BD00")]
		private void AboutToReleaseFocus(Focusable focusable, Focusable willGiveFocusTo, FocusChangeDirection direction)
		{
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000033")]
		[Address(RVA = "0x36C040", Offset = "0x36B440", VA = "0x1036C040")]
		private void ReleaseFocus(Focusable focusable, Focusable willGiveFocusTo, FocusChangeDirection direction)
		{
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000034")]
		[Address(RVA = "0x36BC00", Offset = "0x36B000", VA = "0x1036BC00")]
		private void AboutToGrabFocus(Focusable focusable, Focusable willTakeFocusFrom, FocusChangeDirection direction)
		{
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000035")]
		[Address(RVA = "0x36BF40", Offset = "0x36B340", VA = "0x1036BF40")]
		private void GrabFocus(Focusable focusable, Focusable willTakeFocusFrom, FocusChangeDirection direction)
		{
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000036")]
		[Address(RVA = "0x36C340", Offset = "0x36B740", VA = "0x1036C340")]
		private void SwitchFocus(Focusable newFocusedElement, FocusChangeDirection direction)
		{
		}

		// Token: 0x06000037 RID: 55 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x6000037")]
		[Address(RVA = "0x36C140", Offset = "0x36B540", VA = "0x1036C140")]
		internal Focusable SwitchFocusOnEvent(EventBase e)
		{
			return null;
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000038 RID: 56 RVA: 0x000021F0 File Offset: 0x000003F0
		// (set) Token: 0x06000039 RID: 57 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700000E")]
		internal int imguiKeyboardControl
		{
			[Token(Token = "0x6000038")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			[CompilerGenerated]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000039")]
			[Address(RVA = "0x1AC4F0", Offset = "0x1AB8F0", VA = "0x101AC4F0")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600003A")]
		[Address(RVA = "0x36C550", Offset = "0x36B950", VA = "0x1036C550")]
		internal void SyncIMGUIFocus(int imguiKeyboardControlID, Focusable imguiContainerHavingKeyboardControl, bool forceSwitch)
		{
		}

		// Token: 0x04000020 RID: 32
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000020")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private readonly IFocusRing <focusRing>k__BackingField;

		// Token: 0x04000021 RID: 33
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000021")]
		private List<FocusController.FocusedElement> m_FocusedElements;

		// Token: 0x04000022 RID: 34
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000022")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private int <imguiKeyboardControl>k__BackingField;

		// Token: 0x02000011 RID: 17
		[Token(Token = "0x2000011")]
		private struct FocusedElement
		{
			// Token: 0x04000023 RID: 35
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000023")]
			public VisualElement m_SubTreeRoot;

			// Token: 0x04000024 RID: 36
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x4000024")]
			public Focusable m_FocusedElement;
		}
	}
}
