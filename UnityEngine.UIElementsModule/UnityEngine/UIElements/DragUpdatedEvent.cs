using System;
using Cpp2IlInjected;

namespace UnityEngine.UIElements
{
	// Token: 0x02000040 RID: 64
	[Token(Token = "0x2000040")]
	public class DragUpdatedEvent : DragAndDropEventBase<DragUpdatedEvent>
	{
		// Token: 0x06000117 RID: 279 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x6000117")]
		[Address(RVA = "0x367450", Offset = "0x366850", VA = "0x10367450")]
		public new static DragUpdatedEvent GetPooled(Event systemEvent)
		{
			return null;
		}

		// Token: 0x06000118 RID: 280 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000118")]
		[Address(RVA = "0x367500", Offset = "0x366900", VA = "0x10367500", Slot = "9")]
		protected internal override void PostDispatch(IPanel panel)
		{
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000119")]
		[Address(RVA = "0x3675D0", Offset = "0x3669D0", VA = "0x103675D0")]
		public DragUpdatedEvent()
		{
		}
	}
}
