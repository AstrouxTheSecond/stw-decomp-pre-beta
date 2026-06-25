using System;
using Cpp2IlInjected;

namespace UnityEngine.UIElements
{
	// Token: 0x02000036 RID: 54
	[Token(Token = "0x2000036")]
	internal class CommandEventDispatchingStrategy : IEventDispatchingStrategy
	{
		// Token: 0x060000FE RID: 254 RVA: 0x000027A8 File Offset: 0x000009A8
		[Token(Token = "0x60000FE")]
		[Address(RVA = "0x366AA0", Offset = "0x365EA0", VA = "0x10366AA0", Slot = "4")]
		public bool CanDispatchEvent(EventBase evt)
		{
			return default(bool);
		}

		// Token: 0x060000FF RID: 255 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000FF")]
		[Address(RVA = "0x366AE0", Offset = "0x365EE0", VA = "0x10366AE0", Slot = "5")]
		public void DispatchEvent(EventBase evt, IPanel panel)
		{
		}

		// Token: 0x06000100 RID: 256 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000100")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public CommandEventDispatchingStrategy()
		{
		}
	}
}
