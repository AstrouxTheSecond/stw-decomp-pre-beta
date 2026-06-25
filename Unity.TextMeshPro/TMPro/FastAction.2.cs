using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace TMPro
{
	// Token: 0x02000003 RID: 3
	[Token(Token = "0x2000003")]
	public class FastAction<A>
	{
		// Token: 0x06000005 RID: 5 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000005")]
		[Address(RVA = "0x94FAA0", Offset = "0x94EEA0", VA = "0x1094FAA0")]
		public void Add(Action<A> rhs)
		{
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000006")]
		[Address(RVA = "0x94FB90", Offset = "0x94EF90", VA = "0x1094FB90")]
		public void Remove(Action<A> rhs)
		{
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000007")]
		[Address(RVA = "0x94FB10", Offset = "0x94EF10", VA = "0x1094FB10")]
		public void Call(A a)
		{
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000008")]
		[Address(RVA = "0x94FC10", Offset = "0x94F010", VA = "0x1094FC10")]
		public FastAction()
		{
		}

		// Token: 0x04000003 RID: 3
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000003")]
		private LinkedList<Action<A>> delegates;

		// Token: 0x04000004 RID: 4
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000004")]
		private Dictionary<Action<A>, LinkedListNode<Action<A>>> lookup;
	}
}
