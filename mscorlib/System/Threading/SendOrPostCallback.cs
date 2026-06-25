using System;
using Cpp2IlInjected;

namespace System.Threading
{
	/// <summary>Represents a method to be called when a message is to be dispatched to a synchronization context.</summary>
	/// <param name="state">The object passed to the delegate.</param>
	// Token: 0x02000318 RID: 792
	// (Invoke) Token: 0x06001C01 RID: 7169
	[Token(Token = "0x2000318")]
	public delegate void SendOrPostCallback(object state);
}
