using System;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Represents a method that converts an object from one type to another type.</summary>
	/// <param name="input">The object to convert.</param>
	/// <typeparam name="TInput">The type of object that is to be converted.</typeparam>
	/// <typeparam name="TOutput">The type the input object is to be converted to.</typeparam>
	/// <returns>The <typeparamref name="TOutput" /> that represents the converted <typeparamref name="TInput" />.</returns>
	// Token: 0x020000A6 RID: 166
	// (Invoke) Token: 0x0600046E RID: 1134
	[Token(Token = "0x20000A6")]
	public delegate TOutput Converter<in TInput, out TOutput>(TInput input);
}
