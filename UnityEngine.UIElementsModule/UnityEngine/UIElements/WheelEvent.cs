using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace UnityEngine.UIElements
{
	// Token: 0x02000066 RID: 102
	[Token(Token = "0x2000066")]
	public class WheelEvent : MouseEventBase<WheelEvent>
	{
		// Token: 0x17000096 RID: 150
		// (set) Token: 0x060001ED RID: 493 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000096")]
		private Vector3 delta
		{
			[Token(Token = "0x60001ED")]
			[Address(RVA = "0x105FAF0", Offset = "0x105EEF0", VA = "0x1105FAF0")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x060001EE RID: 494 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x60001EE")]
		[Address(RVA = "0x105F950", Offset = "0x105ED50", VA = "0x1105F950")]
		public new static WheelEvent GetPooled(Event systemEvent)
		{
			return null;
		}

		// Token: 0x060001EF RID: 495 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001EF")]
		[Address(RVA = "0x105FA00", Offset = "0x105EE00", VA = "0x1105FA00", Slot = "12")]
		protected override void Init()
		{
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001F0")]
		[Address(RVA = "0x105FA40", Offset = "0x105EE40", VA = "0x1105FA40")]
		private void LocalInit()
		{
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001F1")]
		[Address(RVA = "0x105FAB0", Offset = "0x105EEB0", VA = "0x1105FAB0")]
		public WheelEvent()
		{
		}

		// Token: 0x0400010B RID: 267
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x400010B")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private Vector3 <delta>k__BackingField;
	}
}
