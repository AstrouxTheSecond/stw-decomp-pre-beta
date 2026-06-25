using System;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x0200063F RID: 1599
	[Token(Token = "0x200063F")]
	internal class EventDispatcher
	{
		// Token: 0x06002DA7 RID: 11687 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002DA7")]
		[Address(RVA = "0x426800", Offset = "0x425C00", VA = "0x10426800")]
		internal EventDispatcher(EventDispatcher next, bool[] eventEnabled, EventListener listener)
		{
		}

		// Token: 0x040019A1 RID: 6561
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40019A1")]
		internal readonly EventListener m_Listener;

		// Token: 0x040019A2 RID: 6562
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40019A2")]
		internal bool[] m_EventEnabled;

		// Token: 0x040019A3 RID: 6563
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40019A3")]
		internal bool m_activityFilteringEnabled;

		// Token: 0x040019A4 RID: 6564
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40019A4")]
		internal EventDispatcher m_Next;
	}
}
