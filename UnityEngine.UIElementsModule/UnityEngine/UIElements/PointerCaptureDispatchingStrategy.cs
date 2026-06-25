using System;
using Cpp2IlInjected;

namespace UnityEngine.UIElements
{
	// Token: 0x0200006F RID: 111
	[Token(Token = "0x200006F")]
	internal class PointerCaptureDispatchingStrategy : IEventDispatchingStrategy
	{
		// Token: 0x06000207 RID: 519 RVA: 0x00002BE0 File Offset: 0x00000DE0
		[Token(Token = "0x6000207")]
		[Address(RVA = "0x371E00", Offset = "0x371200", VA = "0x10371E00", Slot = "4")]
		public bool CanDispatchEvent(EventBase evt)
		{
			return default(bool);
		}

		// Token: 0x06000208 RID: 520 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000208")]
		[Address(RVA = "0x371E40", Offset = "0x371240", VA = "0x10371E40", Slot = "5")]
		public void DispatchEvent(EventBase evt, IPanel panel)
		{
		}

		// Token: 0x06000209 RID: 521 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000209")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public PointerCaptureDispatchingStrategy()
		{
		}
	}
}
