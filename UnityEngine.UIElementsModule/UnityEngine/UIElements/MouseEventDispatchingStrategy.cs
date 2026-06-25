using System;
using Cpp2IlInjected;

namespace UnityEngine.UIElements
{
	// Token: 0x0200005E RID: 94
	[Token(Token = "0x200005E")]
	internal class MouseEventDispatchingStrategy : IEventDispatchingStrategy
	{
		// Token: 0x060001B4 RID: 436 RVA: 0x00002B08 File Offset: 0x00000D08
		[Token(Token = "0x60001B4")]
		[Address(RVA = "0x3703D0", Offset = "0x36F7D0", VA = "0x103703D0", Slot = "4")]
		public bool CanDispatchEvent(EventBase evt)
		{
			return default(bool);
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001B5")]
		[Address(RVA = "0x370410", Offset = "0x36F810", VA = "0x10370410", Slot = "5")]
		public void DispatchEvent(EventBase evt, IPanel panel)
		{
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001B6")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public MouseEventDispatchingStrategy()
		{
		}
	}
}
