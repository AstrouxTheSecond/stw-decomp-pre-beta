using System;
using Cpp2IlInjected;

namespace UnityEngine.UIElements
{
	// Token: 0x02000057 RID: 87
	[Token(Token = "0x2000057")]
	internal class KeyboardEventDispatchingStrategy : IEventDispatchingStrategy
	{
		// Token: 0x060001A4 RID: 420 RVA: 0x00002AD8 File Offset: 0x00000CD8
		[Token(Token = "0x60001A4")]
		[Address(RVA = "0x36EF70", Offset = "0x36E370", VA = "0x1036EF70", Slot = "4")]
		public bool CanDispatchEvent(EventBase evt)
		{
			return default(bool);
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001A5")]
		[Address(RVA = "0x36EFB0", Offset = "0x36E3B0", VA = "0x1036EFB0", Slot = "5")]
		public void DispatchEvent(EventBase evt, IPanel panel)
		{
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001A6")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public KeyboardEventDispatchingStrategy()
		{
		}
	}
}
