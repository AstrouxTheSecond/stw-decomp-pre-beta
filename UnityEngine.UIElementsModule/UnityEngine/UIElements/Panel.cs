using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using Unity.Profiling;

namespace UnityEngine.UIElements
{
	// Token: 0x0200001C RID: 28
	[Token(Token = "0x200001C")]
	internal class Panel : BaseVisualElementPanel
	{
		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000079 RID: 121 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x1700002C")]
		public override VisualElement visualTree
		{
			[Token(Token = "0x6000079")]
			[Address(RVA = "0x1A9B00", Offset = "0x1A8F00", VA = "0x101A9B00", Slot = "20")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x0600007A RID: 122 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x1700002D")]
		public override EventDispatcher dispatcher
		{
			[Token(Token = "0x600007A")]
			[Address(RVA = "0x1EC130", Offset = "0x1EB530", VA = "0x101EC130", Slot = "21")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x0600007B RID: 123 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x1700002E")]
		public override ScriptableObject ownerObject
		{
			[Token(Token = "0x600007B")]
			[Address(RVA = "0x1CE980", Offset = "0x1CDD80", VA = "0x101CE980", Slot = "10")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x0600007C RID: 124 RVA: 0x00002370 File Offset: 0x00000570
		[Token(Token = "0x1700002F")]
		public override ContextType contextType
		{
			[Token(Token = "0x600007C")]
			[Address(RVA = "0x1CE970", Offset = "0x1CDD70", VA = "0x101CE970", Slot = "22")]
			[CompilerGenerated]
			get
			{
				return ContextType.Player;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x0600007D RID: 125 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x17000030")]
		public override FocusController focusController
		{
			[Token(Token = "0x600007D")]
			[Address(RVA = "0x1F1F00", Offset = "0x1F1300", VA = "0x101F1F00", Slot = "13")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x0600007E RID: 126 RVA: 0x00002388 File Offset: 0x00000588
		[Token(Token = "0x17000031")]
		public override EventInterests IMGUIEventInterests
		{
			[Token(Token = "0x600007E")]
			[Address(RVA = "0x371A70", Offset = "0x370E70", VA = "0x10371A70", Slot = "9")]
			[CompilerGenerated]
			get
			{
				return default(EventInterests);
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600007F RID: 127 RVA: 0x000023A0 File Offset: 0x000005A0
		[Token(Token = "0x17000032")]
		public override int IMGUIContainersCount
		{
			[Token(Token = "0x600007F")]
			[Address(RVA = "0x1DD2D0", Offset = "0x1DC6D0", VA = "0x101DD2D0", Slot = "11")]
			[CompilerGenerated]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000080 RID: 128 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x17000033")]
		public override IMGUIContainer rootIMGUIContainer
		{
			[Token(Token = "0x6000080")]
			[Address(RVA = "0x1DD2E0", Offset = "0x1DC6E0", VA = "0x101DD2E0", Slot = "12")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000081 RID: 129 RVA: 0x000023B8 File Offset: 0x000005B8
		[Token(Token = "0x17000034")]
		internal override uint version
		{
			[Token(Token = "0x6000081")]
			[Address(RVA = "0x1A90D0", Offset = "0x1A84D0", VA = "0x101A90D0", Slot = "17")]
			get
			{
				return 0U;
			}
		}

		// Token: 0x06000082 RID: 130 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x6000082")]
		[Address(RVA = "0x371430", Offset = "0x370830", VA = "0x10371430")]
		private static VisualElement PickAll(VisualElement root, Vector2 point, [Optional] List<VisualElement> picked)
		{
			return null;
		}

		// Token: 0x06000083 RID: 131 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x6000083")]
		[Address(RVA = "0x371070", Offset = "0x370470", VA = "0x10371070")]
		private static VisualElement PerformPick(VisualElement root, Vector2 point, [Optional] List<VisualElement> picked)
		{
			return null;
		}

		// Token: 0x06000084 RID: 132 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x6000084")]
		[Address(RVA = "0x371490", Offset = "0x370890", VA = "0x10371490", Slot = "23")]
		public override VisualElement Pick(Vector2 point)
		{
			return null;
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000085")]
		[Address(RVA = "0x3719D0", Offset = "0x370DD0", VA = "0x103719D0", Slot = "16")]
		public override void ValidateLayout()
		{
		}

		// Token: 0x06000086 RID: 134 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000086")]
		[Address(RVA = "0x371950", Offset = "0x370D50", VA = "0x10371950")]
		private void UpdateForRepaint()
		{
		}

		// Token: 0x06000087 RID: 135 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000087")]
		[Address(RVA = "0x371690", Offset = "0x370A90", VA = "0x10371690", Slot = "15")]
		public override void Repaint(Event e)
		{
		}

		// Token: 0x06000088 RID: 136 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000088")]
		[Address(RVA = "0x371040", Offset = "0x370440", VA = "0x10371040", Slot = "18")]
		internal override void OnVersionChanged(VisualElement ve, VersionChangeType versionChangeType)
		{
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000089")]
		[Address(RVA = "0x371A30", Offset = "0x370E30", VA = "0x10371A30")]
		static Panel()
		{
		}

		// Token: 0x04000058 RID: 88
		[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000058")]
		private VisualElement m_RootContainer;

		// Token: 0x04000059 RID: 89
		[Cpp2IlInjected.FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000059")]
		private VisualTreeUpdater m_VisualTreeUpdater;

		// Token: 0x0400005A RID: 90
		[Cpp2IlInjected.FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400005A")]
		private uint m_Version;

		// Token: 0x0400005B RID: 91
		[Cpp2IlInjected.FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400005B")]
		private uint m_RepaintVersion;

		// Token: 0x0400005C RID: 92
		[Cpp2IlInjected.FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x400005C")]
		private ProfilerMarker m_MarkerUpdate;

		// Token: 0x0400005D RID: 93
		[Token(Token = "0x400005D")]
		private static ProfilerMarker s_MarkerPickAll;

		// Token: 0x0400005E RID: 94
		[Cpp2IlInjected.FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400005E")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private EventDispatcher <dispatcher>k__BackingField;

		// Token: 0x0400005F RID: 95
		[Cpp2IlInjected.FieldOffset(Offset = "0x34")]
		[Token(Token = "0x400005F")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private ScriptableObject <ownerObject>k__BackingField;

		// Token: 0x04000060 RID: 96
		[Cpp2IlInjected.FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000060")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private ContextType <contextType>k__BackingField;

		// Token: 0x04000061 RID: 97
		[Cpp2IlInjected.FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000061")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private FocusController <focusController>k__BackingField;

		// Token: 0x04000062 RID: 98
		[Cpp2IlInjected.FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000062")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private EventInterests <IMGUIEventInterests>k__BackingField;

		// Token: 0x04000063 RID: 99
		[Cpp2IlInjected.FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000063")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private int <IMGUIContainersCount>k__BackingField;

		// Token: 0x04000064 RID: 100
		[Cpp2IlInjected.FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000064")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private IMGUIContainer <rootIMGUIContainer>k__BackingField;

		// Token: 0x04000065 RID: 101
		[Cpp2IlInjected.FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x4000065")]
		private bool m_ValidatingLayout;
	}
}
