using System;
using Cpp2IlInjected;

namespace UnityEngine.UIElements
{
	// Token: 0x0200003D RID: 61
	[Token(Token = "0x200003D")]
	public class DragExitedEvent : DragAndDropEventBase<DragExitedEvent>
	{
		// Token: 0x0600010C RID: 268 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600010C")]
		[Address(RVA = "0x367230", Offset = "0x366630", VA = "0x10367230", Slot = "12")]
		protected override void Init()
		{
		}

		// Token: 0x0600010D RID: 269 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600010D")]
		[Address(RVA = "0x367270", Offset = "0x366670", VA = "0x10367270")]
		private void LocalInit()
		{
		}

		// Token: 0x0600010E RID: 270 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600010E")]
		[Address(RVA = "0x367350", Offset = "0x366750", VA = "0x10367350")]
		public DragExitedEvent()
		{
		}

		// Token: 0x0600010F RID: 271 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x600010F")]
		[Address(RVA = "0x367190", Offset = "0x366590", VA = "0x10367190")]
		public new static DragExitedEvent GetPooled(Event systemEvent)
		{
			return null;
		}

		// Token: 0x06000110 RID: 272 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000110")]
		[Address(RVA = "0x367280", Offset = "0x366680", VA = "0x10367280", Slot = "9")]
		protected internal override void PostDispatch(IPanel panel)
		{
		}
	}
}
