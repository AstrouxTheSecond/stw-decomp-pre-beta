using System;
using Cpp2IlInjected;

namespace System.Threading
{
	/// <summary>Represents a method to be called when a <see cref="T:System.Threading.WaitHandle" /> is signaled or times out.</summary>
	/// <param name="state">An object containing information to be used by the callback method each time it executes.</param>
	/// <param name="timedOut">
	///   <see langword="true" /> if the <see cref="T:System.Threading.WaitHandle" /> timed out; <see langword="false" /> if it was signaled.</param>
	// Token: 0x02000328 RID: 808
	// (Invoke) Token: 0x06001C6A RID: 7274
	[Token(Token = "0x2000328")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public delegate void WaitOrTimerCallback(object state, bool timedOut);
}
