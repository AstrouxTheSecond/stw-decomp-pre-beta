using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace UnityEngine.UIElements
{
	// Token: 0x02000049 RID: 73
	[Token(Token = "0x2000049")]
	internal class EventCallbackListPool
	{
		// Token: 0x0600016D RID: 365 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x600016D")]
		[Address(RVA = "0x369500", Offset = "0x368900", VA = "0x10369500")]
		public EventCallbackList Get(EventCallbackList initializer)
		{
			return null;
		}

		// Token: 0x0600016E RID: 366 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600016E")]
		[Address(RVA = "0x369630", Offset = "0x368A30", VA = "0x10369630")]
		public void Release(EventCallbackList element)
		{
		}

		// Token: 0x0600016F RID: 367 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600016F")]
		[Address(RVA = "0x3696C0", Offset = "0x368AC0", VA = "0x103696C0")]
		public EventCallbackListPool()
		{
		}

		// Token: 0x040000E7 RID: 231
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000E7")]
		private readonly Stack<EventCallbackList> m_Stack;
	}
}
