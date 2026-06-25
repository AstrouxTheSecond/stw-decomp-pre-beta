using System;
using Cpp2IlInjected;

namespace Mirror.SimpleWeb
{
	// Token: 0x0200000B RID: 11
	[Token(Token = "0x200000A")]
	public interface IBufferOwner
	{
		// Token: 0x06000033 RID: 51
		[Token(Token = "0x6000031")]
		[Address(Slot = "0")]
		void Return(ArrayBuffer buffer);
	}
}
