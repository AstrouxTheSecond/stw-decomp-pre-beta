using System;
using Cpp2IlInjected;

namespace UnityEngine.UIElements
{
	// Token: 0x02000062 RID: 98
	[Token(Token = "0x2000062")]
	public class MouseDownEvent : MouseEventBase<MouseDownEvent>
	{
		// Token: 0x060001E1 RID: 481 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x60001E1")]
		[Address(RVA = "0x3700E0", Offset = "0x36F4E0", VA = "0x103700E0")]
		private static MouseDownEvent MakeFromPointerEvent(IPointerEvent pointerEvent)
		{
			return null;
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x60001E2")]
		[Address(RVA = "0x3700D0", Offset = "0x36F4D0", VA = "0x103700D0")]
		internal static MouseDownEvent GetPooled(PointerDownEvent pointerEvent)
		{
			return null;
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x60001E3")]
		[Address(RVA = "0x3700D0", Offset = "0x36F4D0", VA = "0x103700D0")]
		internal static MouseDownEvent GetPooled(PointerMoveEvent pointerEvent)
		{
			return null;
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001E4")]
		[Address(RVA = "0x3701A0", Offset = "0x36F5A0", VA = "0x103701A0")]
		public MouseDownEvent()
		{
		}
	}
}
