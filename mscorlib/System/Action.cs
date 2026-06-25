using System;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Encapsulates a method that has a single parameter and does not return a value.</summary>
	/// <param name="obj">The parameter of the method that this delegate encapsulates.</param>
	/// <typeparam name="T">The type of the parameter of the method that this delegate encapsulates.</typeparam>
	// Token: 0x02000093 RID: 147
	// (Invoke) Token: 0x06000422 RID: 1058
	[Token(Token = "0x2000093")]
	public delegate void Action<in T>(T obj);
}
