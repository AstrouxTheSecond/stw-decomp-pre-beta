using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;

namespace UnityEngine.UIElements
{
	// Token: 0x0200004B RID: 75
	[Token(Token = "0x200004B")]
	internal class EventCallbackRegistry
	{
		// Token: 0x0600017A RID: 378 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x600017A")]
		[Address(RVA = "0x369A50", Offset = "0x368E50", VA = "0x10369A50")]
		private static EventCallbackList GetCallbackList([Optional] EventCallbackList initializer)
		{
			return null;
		}

		// Token: 0x0600017B RID: 379 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600017B")]
		[Address(RVA = "0x369EB0", Offset = "0x3692B0", VA = "0x10369EB0")]
		private static void ReleaseCallbackList(EventCallbackList toRelease)
		{
		}

		// Token: 0x0600017C RID: 380 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600017C")]
		[Address(RVA = "0x369C10", Offset = "0x369010", VA = "0x10369C10")]
		public void InvokeCallbacks(EventBase evt)
		{
		}

		// Token: 0x0600017D RID: 381 RVA: 0x00002A60 File Offset: 0x00000C60
		[Token(Token = "0x600017D")]
		[Address(RVA = "0x369BF0", Offset = "0x368FF0", VA = "0x10369BF0")]
		public bool HasTrickleDownHandlers()
		{
			return default(bool);
		}

		// Token: 0x0600017E RID: 382 RVA: 0x00002A78 File Offset: 0x00000C78
		[Token(Token = "0x600017E")]
		[Address(RVA = "0x369BD0", Offset = "0x368FD0", VA = "0x10369BD0")]
		public bool HasBubbleHandlers()
		{
			return default(bool);
		}

		// Token: 0x0600017F RID: 383 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600017F")]
		[Address(RVA = "0x369F90", Offset = "0x369390", VA = "0x10369F90")]
		static EventCallbackRegistry()
		{
		}

		// Token: 0x040000EB RID: 235
		[Token(Token = "0x40000EB")]
		private static readonly EventCallbackListPool s_ListPool;

		// Token: 0x040000EC RID: 236
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000EC")]
		private EventCallbackList m_Callbacks;

		// Token: 0x040000ED RID: 237
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40000ED")]
		private EventCallbackList m_TemporaryCallbacks;

		// Token: 0x040000EE RID: 238
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000EE")]
		private int m_IsInvoking;
	}
}
