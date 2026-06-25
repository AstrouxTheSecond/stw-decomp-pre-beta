using System;
using Cpp2IlInjected;

namespace System.Collections.Generic
{
	/// <summary>Represents a strongly-typed, read-only collection of elements.</summary>
	/// <typeparam name="T">The type of the elements.</typeparam>
	// Token: 0x020005B6 RID: 1462
	[Token(Token = "0x20005B6")]
	[Attribute(Name = "TypeDependencyAttribute", RVA = "0x34F60", Offset = "0x34360")]
	public interface IReadOnlyCollection<out T> : IEnumerable<!0>, IEnumerable
	{
		/// <summary>Gets the number of elements in the collection.</summary>
		/// <returns>The number of elements in the collection.</returns>
		// Token: 0x1700068F RID: 1679
		// (get) Token: 0x06002AD3 RID: 10963
		[Token(Token = "0x1700068F")]
		int Count { [Token(Token = "0x6002AD3")] [Address(Slot = "0")] get; }
	}
}
