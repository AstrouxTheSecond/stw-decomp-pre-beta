using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace TMPro
{
	// Token: 0x02000004 RID: 4
	[Token(Token = "0x2000004")]
	public class FastAction<A, B>
	{
		// Token: 0x06000009 RID: 9 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000009")]
		[Address(RVA = "0x94FAA0", Offset = "0x94EEA0", VA = "0x1094FAA0")]
		public void Add(Action<A, B> rhs)
		{
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600000A")]
		[Address(RVA = "0x94FB90", Offset = "0x94EF90", VA = "0x1094FB90")]
		public void Remove(Action<A, B> rhs)
		{
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600000B")]
		[Address(RVA = "0x94FCA0", Offset = "0x94F0A0", VA = "0x1094FCA0")]
		public void Call(A a, B b)
		{
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600000C")]
		[Address(RVA = "0x94FC10", Offset = "0x94F010", VA = "0x1094FC10")]
		public FastAction()
		{
		}

		// Token: 0x04000005 RID: 5
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000005")]
		private LinkedList<Action<A, B>> delegates;

		// Token: 0x04000006 RID: 6
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000006")]
		private Dictionary<Action<A, B>, LinkedListNode<Action<A, B>>> lookup;
	}
}
