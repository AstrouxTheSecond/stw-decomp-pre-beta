using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace UnityEngine.UIElements
{
	// Token: 0x02000061 RID: 97
	[Token(Token = "0x2000061")]
	public abstract class MouseEventBase<T> : EventBase<T>, IMouseEvent, IMouseEventInternal where T : MouseEventBase<T>, new()
	{
		// Token: 0x1700008B RID: 139
		// (get) Token: 0x060001C3 RID: 451 RVA: 0x00002B20 File Offset: 0x00000D20
		// (set) Token: 0x060001C4 RID: 452 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700008B")]
		public EventModifiers modifiers
		{
			[Token(Token = "0x60001C3")]
			[Address(RVA = "0x2A2E40", Offset = "0x2A2240", VA = "0x102A2E40", Slot = "15")]
			[CompilerGenerated]
			get
			{
				return EventModifiers.None;
			}
			[Token(Token = "0x60001C4")]
			[Address(RVA = "0x1DBE60", Offset = "0x1DB260", VA = "0x101DBE60")]
			[CompilerGenerated]
			protected set
			{
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x060001C5 RID: 453 RVA: 0x00002B38 File Offset: 0x00000D38
		// (set) Token: 0x060001C6 RID: 454 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700008C")]
		public Vector2 mousePosition
		{
			[Token(Token = "0x60001C5")]
			[Address(RVA = "0xFA0680", Offset = "0xF9FA80", VA = "0x10FA0680", Slot = "16")]
			[CompilerGenerated]
			get
			{
				return default(Vector2);
			}
			[Token(Token = "0x60001C6")]
			[Address(RVA = "0x440560", Offset = "0x43F960", VA = "0x10440560")]
			[CompilerGenerated]
			protected set
			{
			}
		}

		// Token: 0x1700008D RID: 141
		// (set) Token: 0x060001C7 RID: 455 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700008D")]
		internal Vector2 localMousePosition
		{
			[Token(Token = "0x60001C7")]
			[Address(RVA = "0x440580", Offset = "0x43F980", VA = "0x10440580")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x060001C8 RID: 456 RVA: 0x00002B50 File Offset: 0x00000D50
		// (set) Token: 0x060001C9 RID: 457 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700008E")]
		public Vector2 mouseDelta
		{
			[Token(Token = "0x60001C8")]
			[Address(RVA = "0xFA0650", Offset = "0xF9FA50", VA = "0x10FA0650", Slot = "17")]
			[CompilerGenerated]
			get
			{
				return default(Vector2);
			}
			[Token(Token = "0x60001C9")]
			[Address(RVA = "0xFA0760", Offset = "0xF9FB60", VA = "0x10FA0760")]
			[CompilerGenerated]
			protected set
			{
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x060001CA RID: 458 RVA: 0x00002B68 File Offset: 0x00000D68
		// (set) Token: 0x060001CB RID: 459 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700008F")]
		public int clickCount
		{
			[Token(Token = "0x60001CA")]
			[Address(RVA = "0x1AAE60", Offset = "0x1AA260", VA = "0x101AAE60", Slot = "18")]
			[CompilerGenerated]
			get
			{
				return 0;
			}
			[Token(Token = "0x60001CB")]
			[Address(RVA = "0x1AB190", Offset = "0x1AA590", VA = "0x101AB190")]
			[CompilerGenerated]
			protected set
			{
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x060001CC RID: 460 RVA: 0x00002B80 File Offset: 0x00000D80
		// (set) Token: 0x060001CD RID: 461 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000090")]
		public int button
		{
			[Token(Token = "0x60001CC")]
			[Address(RVA = "0x1C6F00", Offset = "0x1C6300", VA = "0x101C6F00", Slot = "19")]
			[CompilerGenerated]
			get
			{
				return 0;
			}
			[Token(Token = "0x60001CD")]
			[Address(RVA = "0x1C85C0", Offset = "0x1C79C0", VA = "0x101C85C0")]
			[CompilerGenerated]
			protected set
			{
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x060001CE RID: 462 RVA: 0x00002B98 File Offset: 0x00000D98
		// (set) Token: 0x060001CF RID: 463 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000091")]
		public int pressedButtons
		{
			[Token(Token = "0x60001CE")]
			[Address(RVA = "0x1AA070", Offset = "0x1A9470", VA = "0x101AA070", Slot = "20")]
			[CompilerGenerated]
			get
			{
				return 0;
			}
			[Token(Token = "0x60001CF")]
			[Address(RVA = "0x1A9130", Offset = "0x1A8530", VA = "0x101A9130")]
			[CompilerGenerated]
			protected set
			{
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x060001D0 RID: 464 RVA: 0x00002BB0 File Offset: 0x00000DB0
		// (set) Token: 0x060001D1 RID: 465 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000092")]
		bool IMouseEventInternal.triggeredByOS
		{
			[Token(Token = "0x60001D0")]
			[Address(RVA = "0x1A28D0", Offset = "0x1A1CD0", VA = "0x101A28D0", Slot = "21")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60001D1")]
			[Address(RVA = "0xFA0560", Offset = "0xF9F960", VA = "0x10FA0560", Slot = "22")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x060001D2 RID: 466 RVA: 0x00002BC8 File Offset: 0x00000DC8
		// (set) Token: 0x060001D3 RID: 467 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000093")]
		bool IMouseEventInternal.recomputeTopElementUnderMouse
		{
			[Token(Token = "0x60001D2")]
			[Address(RVA = "0x54F5A0", Offset = "0x54E9A0", VA = "0x1054F5A0", Slot = "23")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60001D3")]
			[Address(RVA = "0xFA0540", Offset = "0xF9F940", VA = "0x10FA0540", Slot = "24")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x060001D4 RID: 468 RVA: 0x0000218A File Offset: 0x0000038A
		// (set) Token: 0x060001D5 RID: 469 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000094")]
		IPointerEvent IMouseEventInternal.sourcePointerEvent
		{
			[Token(Token = "0x60001D4")]
			[Address(RVA = "0x1A90C0", Offset = "0x1A84C0", VA = "0x101A90C0", Slot = "25")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x60001D5")]
			[Address(RVA = "0x1A9140", Offset = "0x1A8540", VA = "0x101A9140", Slot = "26")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001D6")]
		[Address(RVA = "0xF9B560", Offset = "0xF9A960", VA = "0x10F9B560", Slot = "12")]
		protected override void Init()
		{
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001D7")]
		[Address(RVA = "0xFA01E0", Offset = "0xF9F5E0", VA = "0x10FA01E0")]
		private void LocalInit()
		{
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x060001D8 RID: 472 RVA: 0x0000218A File Offset: 0x0000038A
		// (set) Token: 0x060001D9 RID: 473 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000095")]
		public override IEventHandler currentTarget
		{
			[Token(Token = "0x60001D8")]
			[Address(RVA = "0xFA0630", Offset = "0xF9FA30", VA = "0x10FA0630", Slot = "10")]
			get
			{
				return null;
			}
			[Token(Token = "0x60001D9")]
			[Address(RVA = "0xFA06B0", Offset = "0xF9FAB0", VA = "0x10FA06B0", Slot = "11")]
			internal set
			{
			}
		}

		// Token: 0x060001DA RID: 474 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001DA")]
		[Address(RVA = "0xFA0470", Offset = "0xF9F870", VA = "0x10FA0470", Slot = "7")]
		protected internal override void PreDispatch(IPanel panel)
		{
		}

		// Token: 0x060001DB RID: 475 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001DB")]
		[Address(RVA = "0xFA0310", Offset = "0xF9F710", VA = "0x10FA0310", Slot = "9")]
		protected internal override void PostDispatch(IPanel panel)
		{
		}

		// Token: 0x060001DC RID: 476 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x60001DC")]
		[Address(RVA = "0xF9F180", Offset = "0xF9E580", VA = "0x10F9F180")]
		public static T GetPooled(Event systemEvent)
		{
			return null;
		}

		// Token: 0x060001DD RID: 477 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x60001DD")]
		[Address(RVA = "0xF9FA10", Offset = "0xF9EE10", VA = "0x10F9FA10")]
		internal static T GetPooled(IMouseEvent triggerEvent, Vector2 mousePosition, bool recomputeTopElementUnderMouse)
		{
			return null;
		}

		// Token: 0x060001DE RID: 478 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x60001DE")]
		[Address(RVA = "0xF9F5C0", Offset = "0xF9E9C0", VA = "0x10F9F5C0")]
		public static T GetPooled(IMouseEvent triggerEvent)
		{
			return null;
		}

		// Token: 0x060001DF RID: 479 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x60001DF")]
		[Address(RVA = "0xF9FC30", Offset = "0xF9F030", VA = "0x10F9FC30")]
		protected static T GetPooled(IPointerEvent pointerEvent)
		{
			return null;
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001E0")]
		[Address(RVA = "0xFA0580", Offset = "0xF9F980", VA = "0x10FA0580")]
		protected MouseEventBase()
		{
		}

		// Token: 0x04000101 RID: 257
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000101")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private EventModifiers <modifiers>k__BackingField;

		// Token: 0x04000102 RID: 258
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000102")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private Vector2 <mousePosition>k__BackingField;

		// Token: 0x04000103 RID: 259
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000103")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private Vector2 <localMousePosition>k__BackingField;

		// Token: 0x04000104 RID: 260
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000104")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private Vector2 <mouseDelta>k__BackingField;

		// Token: 0x04000105 RID: 261
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000105")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private int <clickCount>k__BackingField;

		// Token: 0x04000106 RID: 262
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000106")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private int <button>k__BackingField;

		// Token: 0x04000107 RID: 263
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000107")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private int <pressedButtons>k__BackingField;

		// Token: 0x04000108 RID: 264
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000108")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private bool <UnityEngine.UIElements.IMouseEventInternal.triggeredByOS>k__BackingField;

		// Token: 0x04000109 RID: 265
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000109")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private bool <UnityEngine.UIElements.IMouseEventInternal.recomputeTopElementUnderMouse>k__BackingField;

		// Token: 0x0400010A RID: 266
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400010A")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private IPointerEvent <UnityEngine.UIElements.IMouseEventInternal.sourcePointerEvent>k__BackingField;
	}
}
