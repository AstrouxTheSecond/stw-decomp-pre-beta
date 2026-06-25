using System;
using Cpp2IlInjected;

namespace System.Collections.Generic
{
	/// <summary>Exposes the enumerator, which supports a simple iteration over a collection of a specified type.</summary>
	/// <typeparam name="T">The type of objects to enumerate.</typeparam>
	// Token: 0x020005B2 RID: 1458
	[Token(Token = "0x20005B2")]
	[Attribute(Name = "TypeDependencyAttribute", RVA = "0x34F60", Offset = "0x34360")]
	public interface IEnumerable<out T> : IEnumerable
	{
		/// <summary>Returns an enumerator that iterates through the collection.</summary>
		/// <returns>An enumerator that can be used to iterate through the collection.</returns>
		// Token: 0x06002ACA RID: 10954
		[Token(Token = "0x6002ACA")]
		[Address(Slot = "0")]
		IEnumerator<T> GetEnumerator();
	}
}
