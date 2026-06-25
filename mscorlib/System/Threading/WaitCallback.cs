using System;
using Cpp2IlInjected;

namespace System.Threading
{
	/// <summary>Represents a callback method to be executed by a thread pool thread.</summary>
	/// <param name="state">An object containing information to be used by the callback method.</param>
	// Token: 0x02000327 RID: 807
	// (Invoke) Token: 0x06001C66 RID: 7270
	[Token(Token = "0x2000327")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public delegate void WaitCallback(object state);
}
