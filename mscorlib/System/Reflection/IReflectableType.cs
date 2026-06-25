using System;
using Cpp2IlInjected;

namespace System.Reflection
{
	/// <summary>Represents a type that you can reflect over.</summary>
	// Token: 0x02000216 RID: 534
	[Token(Token = "0x2000216")]
	public interface IReflectableType
	{
		/// <summary>Retrieves an object that represents this type.</summary>
		/// <returns>An object that represents this type.</returns>
		// Token: 0x060012D1 RID: 4817
		[Token(Token = "0x60012D1")]
		[Address(Slot = "0")]
		TypeInfo GetTypeInfo();
	}
}
