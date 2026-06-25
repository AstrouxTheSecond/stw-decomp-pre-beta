using System;
using Cpp2IlInjected;

namespace System.Collections
{
	/// <summary>Supports a simple iteration over a non-generic collection.</summary>
	// Token: 0x02000561 RID: 1377
	[Token(Token = "0x2000561")]
	[Attribute(Name = "GuidAttribute", RVA = "0x30660", Offset = "0x2FA60")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x30660", Offset = "0x2FA60")]
	public interface IEnumerator
	{
		/// <summary>Advances the enumerator to the next element of the collection.</summary>
		/// <returns>
		///   <see langword="true" /> if the enumerator was successfully advanced to the next element; <see langword="false" /> if the enumerator has passed the end of the collection.</returns>
		/// <exception cref="T:System.InvalidOperationException">The collection was modified after the enumerator was created.</exception>
		// Token: 0x0600286B RID: 10347
		[Token(Token = "0x600286B")]
		[Address(Slot = "0")]
		bool MoveNext();

		/// <summary>Gets the element in the collection at the current position of the enumerator.</summary>
		/// <returns>The element in the collection at the current position of the enumerator.</returns>
		// Token: 0x17000605 RID: 1541
		// (get) Token: 0x0600286C RID: 10348
		[Token(Token = "0x17000605")]
		object Current { [Token(Token = "0x600286C")] [Address(Slot = "1")] get; }

		/// <summary>Sets the enumerator to its initial position, which is before the first element in the collection.</summary>
		/// <exception cref="T:System.InvalidOperationException">The collection was modified after the enumerator was created.</exception>
		// Token: 0x0600286D RID: 10349
		[Token(Token = "0x600286D")]
		[Address(Slot = "2")]
		void Reset();
	}
}
