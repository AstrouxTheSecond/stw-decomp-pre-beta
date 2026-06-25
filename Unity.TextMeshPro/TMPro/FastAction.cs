using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace TMPro
{
	// Token: 0x02000002 RID: 2
	[Token(Token = "0x2000002")]
	public class FastAction
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000001")]
		[Address(RVA = "0x2B0530", Offset = "0x2AF930", VA = "0x102B0530")]
		public void Add(Action rhs)
		{
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000002")]
		[Address(RVA = "0x2B0610", Offset = "0x2AFA10", VA = "0x102B0610")]
		public void Remove(Action rhs)
		{
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000003")]
		[Address(RVA = "0x2B05B0", Offset = "0x2AF9B0", VA = "0x102B05B0")]
		public void Call()
		{
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000004")]
		[Address(RVA = "0x2B06A0", Offset = "0x2AFAA0", VA = "0x102B06A0")]
		public FastAction()
		{
		}

		// Token: 0x04000001 RID: 1
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000001")]
		private LinkedList<Action> delegates;

		// Token: 0x04000002 RID: 2
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000002")]
		private Dictionary<Action, LinkedListNode<Action>> lookup;
	}
}
