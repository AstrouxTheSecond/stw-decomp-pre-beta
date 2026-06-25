using System;
using Cpp2IlInjected;

namespace System.Threading
{
	/// <summary>Represents the method that handles calls from a <see cref="T:System.Threading.Timer" />.</summary>
	/// <param name="state">An object containing application-specific information relevant to the method invoked by this delegate, or <see langword="null" />.</param>
	// Token: 0x02000344 RID: 836
	// (Invoke) Token: 0x06001D02 RID: 7426
	[Token(Token = "0x2000344")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public delegate void TimerCallback(object state);
}
