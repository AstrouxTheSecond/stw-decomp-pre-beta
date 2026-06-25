using System;
using Cpp2IlInjected;

namespace UnityEngine.UIElements
{
	// Token: 0x0200004D RID: 77
	[Token(Token = "0x200004D")]
	public abstract class CallbackEventHandler : IEventHandler
	{
		// Token: 0x06000182 RID: 386
		[Token(Token = "0x6000182")]
		[Address(Slot = "6")]
		public abstract void SendEvent(EventBase e);

		// Token: 0x06000183 RID: 387 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000183")]
		[Address(RVA = "0x3668C0", Offset = "0x365CC0", VA = "0x103668C0")]
		internal void HandleEventAtTargetPhase(EventBase evt)
		{
		}

		// Token: 0x06000184 RID: 388 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000184")]
		[Address(RVA = "0x366910", Offset = "0x365D10", VA = "0x10366910", Slot = "7")]
		public virtual void HandleEvent(EventBase evt)
		{
		}

		// Token: 0x06000185 RID: 389 RVA: 0x00002A90 File Offset: 0x00000C90
		[Token(Token = "0x6000185")]
		[Address(RVA = "0x366A70", Offset = "0x365E70", VA = "0x10366A70", Slot = "8")]
		public bool HasTrickleDownHandlers()
		{
			return default(bool);
		}

		// Token: 0x06000186 RID: 390 RVA: 0x00002AA8 File Offset: 0x00000CA8
		[Token(Token = "0x6000186")]
		[Address(RVA = "0x366A40", Offset = "0x365E40", VA = "0x10366A40", Slot = "9")]
		public bool HasBubbleUpHandlers()
		{
			return default(bool);
		}

		// Token: 0x06000187 RID: 391 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000187")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "10")]
		protected virtual void ExecuteDefaultActionAtTarget(EventBase evt)
		{
		}

		// Token: 0x06000188 RID: 392 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000188")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "11")]
		protected virtual void ExecuteDefaultAction(EventBase evt)
		{
		}

		// Token: 0x040000EF RID: 239
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000EF")]
		private EventCallbackRegistry m_CallbackRegistry;
	}
}
