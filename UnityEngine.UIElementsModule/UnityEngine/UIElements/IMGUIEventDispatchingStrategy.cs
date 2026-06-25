using System;
using Cpp2IlInjected;

namespace UnityEngine.UIElements
{
	// Token: 0x02000056 RID: 86
	[Token(Token = "0x2000056")]
	internal class IMGUIEventDispatchingStrategy : IEventDispatchingStrategy
	{
		// Token: 0x060001A1 RID: 417 RVA: 0x00002AC0 File Offset: 0x00000CC0
		[Token(Token = "0x60001A1")]
		[Address(RVA = "0x36E460", Offset = "0x36D860", VA = "0x1036E460", Slot = "4")]
		public bool CanDispatchEvent(EventBase evt)
		{
			return default(bool);
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001A2")]
		[Address(RVA = "0x36E4E0", Offset = "0x36D8E0", VA = "0x1036E4E0", Slot = "5")]
		public void DispatchEvent(EventBase evt, IPanel panel)
		{
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001A3")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public IMGUIEventDispatchingStrategy()
		{
		}
	}
}
