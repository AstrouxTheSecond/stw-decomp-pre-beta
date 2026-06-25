using System;
using Cpp2IlInjected;

namespace System.Runtime.CompilerServices
{
	/// <summary>Represents state machines that are generated for asynchronous methods. This type is intended for compiler use only.</summary>
	// Token: 0x020004EE RID: 1262
	[Token(Token = "0x20004EE")]
	public interface IAsyncStateMachine
	{
		/// <summary>Moves the state machine to its next state.</summary>
		// Token: 0x0600267C RID: 9852
		[Token(Token = "0x600267C")]
		[Address(Slot = "0")]
		void MoveNext();

		/// <summary>Configures the state machine with a heap-allocated replica.</summary>
		/// <param name="stateMachine">The heap-allocated replica.</param>
		// Token: 0x0600267D RID: 9853
		[Token(Token = "0x600267D")]
		[Address(Slot = "1")]
		void SetStateMachine(IAsyncStateMachine stateMachine);
	}
}
