using System;
using Cpp2IlInjected;

namespace UnityEngine.UIElements
{
	// Token: 0x0200005C RID: 92
	[Token(Token = "0x200005C")]
	internal class MouseCaptureDispatchingStrategy : IEventDispatchingStrategy
	{
		// Token: 0x060001B1 RID: 433 RVA: 0x00002AF0 File Offset: 0x00000CF0
		[Token(Token = "0x60001B1")]
		[Address(RVA = "0x36F900", Offset = "0x36ED00", VA = "0x1036F900", Slot = "4")]
		public bool CanDispatchEvent(EventBase evt)
		{
			return default(bool);
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001B2")]
		[Address(RVA = "0x36F970", Offset = "0x36ED70", VA = "0x1036F970", Slot = "5")]
		public void DispatchEvent(EventBase evt, IPanel panel)
		{
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001B3")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public MouseCaptureDispatchingStrategy()
		{
		}

		// Token: 0x0200005D RID: 93
		[Token(Token = "0x200005D")]
		[Flags]
		private enum EventBehavior
		{
			// Token: 0x040000FE RID: 254
			[Token(Token = "0x40000FE")]
			None = 0,
			// Token: 0x040000FF RID: 255
			[Token(Token = "0x40000FF")]
			IsCapturable = 1,
			// Token: 0x04000100 RID: 256
			[Token(Token = "0x4000100")]
			IsSentExclusivelyToCapturingElement = 2
		}
	}
}
