using System;
using Cpp2IlInjected;

namespace System.Threading
{
	/// <summary>Represents a method to be called within a new context.</summary>
	/// <param name="state">An object containing information to be used by the callback method each time it executes.</param>
	// Token: 0x0200030D RID: 781
	// (Invoke) Token: 0x06001BB0 RID: 7088
	[Token(Token = "0x200030D")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public delegate void ContextCallback(object state);
}
