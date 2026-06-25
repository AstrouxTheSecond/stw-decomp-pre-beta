using System;
using Cpp2IlInjected;

namespace UnityEngine.UIElements
{
	// Token: 0x0200003B RID: 59
	[Token(Token = "0x200003B")]
	internal class DefaultDispatchingStrategy : IEventDispatchingStrategy
	{
		// Token: 0x06000108 RID: 264 RVA: 0x000027C0 File Offset: 0x000009C0
		[Token(Token = "0x6000108")]
		[Address(RVA = "0x366F00", Offset = "0x366300", VA = "0x10366F00", Slot = "4")]
		public bool CanDispatchEvent(EventBase evt)
		{
			return default(bool);
		}

		// Token: 0x06000109 RID: 265 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000109")]
		[Address(RVA = "0x366F80", Offset = "0x366380", VA = "0x10366F80", Slot = "5")]
		public void DispatchEvent(EventBase evt, IPanel panel)
		{
		}

		// Token: 0x0600010A RID: 266 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600010A")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public DefaultDispatchingStrategy()
		{
		}
	}
}
