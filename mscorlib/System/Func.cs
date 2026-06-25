using System;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Encapsulates a method that has no parameters and returns a value of the type specified by the <typeparamref name="TResult" /> parameter.</summary>
	/// <typeparam name="TResult">The type of the return value of the method that this delegate encapsulates.</typeparam>
	/// <returns>The return value of the method that this delegate encapsulates.</returns>
	// Token: 0x02000098 RID: 152
	// (Invoke) Token: 0x06000436 RID: 1078
	[Token(Token = "0x2000098")]
	[Attribute(Name = "TypeForwardedFromAttribute", RVA = "0x225D0", Offset = "0x219D0")]
	public delegate TResult Func<out TResult>();
}
