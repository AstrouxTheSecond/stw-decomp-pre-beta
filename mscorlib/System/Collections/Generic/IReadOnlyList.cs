using System;
using Cpp2IlInjected;

namespace System.Collections.Generic
{
	/// <summary>Represents a read-only collection of elements that can be accessed by index.</summary>
	/// <typeparam name="T">The type of elements in the read-only list.</typeparam>
	// Token: 0x020005B8 RID: 1464
	[Token(Token = "0x20005B8")]
	[Attribute(Name = "TypeDependencyAttribute", RVA = "0x35310", Offset = "0x34710")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x35310", Offset = "0x34710")]
	public interface IReadOnlyList<out T> : IReadOnlyCollection<T>, IEnumerable<!0>, IEnumerable
	{
		/// <summary>Gets the element at the specified index in the read-only list.</summary>
		/// <param name="index">The zero-based index of the element to get.</param>
		/// <returns>The element at the specified index in the read-only list.</returns>
		// Token: 0x17000693 RID: 1683
		// (get) Token: 0x06002AD9 RID: 10969
		[Token(Token = "0x17000693")]
		T Item { [Token(Token = "0x6002AD9")] [Address(Slot = "0")] get; }
	}
}
