using System;
using Cpp2IlInjected;

namespace System.Collections
{
	/// <summary>Exposes an enumerator, which supports a simple iteration over a non-generic collection.</summary>
	// Token: 0x02000560 RID: 1376
	[Token(Token = "0x2000560")]
	[Attribute(Name = "GuidAttribute", RVA = "0x30510", Offset = "0x2F910")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x30510", Offset = "0x2F910")]
	public interface IEnumerable
	{
		/// <summary>Returns an enumerator that iterates through a collection.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> object that can be used to iterate through the collection.</returns>
		// Token: 0x0600286A RID: 10346
		[Token(Token = "0x600286A")]
		[Address(Slot = "0")]
		[Attribute(Name = "DispIdAttribute", RVA = "0x305A0", Offset = "0x2F9A0")]
		IEnumerator GetEnumerator();
	}
}
