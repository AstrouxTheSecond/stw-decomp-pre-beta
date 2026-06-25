using System;
using Cpp2IlInjected;

namespace UnityEngine.UIElements
{
	// Token: 0x0200006A RID: 106
	[Token(Token = "0x200006A")]
	public class MouseLeaveWindowEvent : MouseEventBase<MouseLeaveWindowEvent>
	{
		// Token: 0x060001FC RID: 508 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001FC")]
		[Address(RVA = "0x370C40", Offset = "0x370040", VA = "0x10370C40", Slot = "12")]
		protected override void Init()
		{
		}

		// Token: 0x060001FD RID: 509 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001FD")]
		[Address(RVA = "0x370CB0", Offset = "0x3700B0", VA = "0x10370CB0")]
		private void LocalInit()
		{
		}

		// Token: 0x060001FE RID: 510 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001FE")]
		[Address(RVA = "0x370DC0", Offset = "0x3701C0", VA = "0x10370DC0")]
		public MouseLeaveWindowEvent()
		{
		}

		// Token: 0x060001FF RID: 511 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x60001FF")]
		[Address(RVA = "0x370B40", Offset = "0x36FF40", VA = "0x10370B40")]
		public new static MouseLeaveWindowEvent GetPooled(Event systemEvent)
		{
			return null;
		}

		// Token: 0x06000200 RID: 512 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000200")]
		[Address(RVA = "0x370CF0", Offset = "0x3700F0", VA = "0x10370CF0", Slot = "9")]
		protected internal override void PostDispatch(IPanel panel)
		{
		}
	}
}
