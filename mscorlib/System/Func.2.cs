using System;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Encapsulates a method that has one parameter and returns a value of the type specified by the <typeparamref name="TResult" /> parameter.</summary>
	/// <param name="arg">The parameter of the method that this delegate encapsulates.</param>
	/// <typeparam name="T">The type of the parameter of the method that this delegate encapsulates.</typeparam>
	/// <typeparam name="TResult">The type of the return value of the method that this delegate encapsulates.</typeparam>
	/// <returns>The return value of the method that this delegate encapsulates.</returns>
	// Token: 0x02000099 RID: 153
	// (Invoke) Token: 0x0600043A RID: 1082
	[Token(Token = "0x2000099")]
	[Attribute(Name = "TypeForwardedFromAttribute", RVA = "0x225D0", Offset = "0x219D0")]
	public delegate TResult Func<in T, out TResult>(T arg);
}
