using System;
using Cpp2IlInjected;

namespace UnityEngine.UIElements
{
	// Token: 0x02000071 RID: 113
	[Token(Token = "0x2000071")]
	internal class PointerEventDispatchingStrategy : IEventDispatchingStrategy
	{
		// Token: 0x06000212 RID: 530 RVA: 0x00002C40 File Offset: 0x00000E40
		[Token(Token = "0x6000212")]
		[Address(RVA = "0x373A40", Offset = "0x372E40", VA = "0x10373A40", Slot = "4")]
		public bool CanDispatchEvent(EventBase evt)
		{
			return default(bool);
		}

		// Token: 0x06000213 RID: 531 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000213")]
		[Address(RVA = "0x373A80", Offset = "0x372E80", VA = "0x10373A80", Slot = "6")]
		public virtual void DispatchEvent(EventBase evt, IPanel panel)
		{
		}

		// Token: 0x06000214 RID: 532 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000214")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public PointerEventDispatchingStrategy()
		{
		}
	}
}
