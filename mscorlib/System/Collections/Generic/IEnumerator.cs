using System;
using Cpp2IlInjected;

namespace System.Collections.Generic
{
	/// <summary>Supports a simple iteration over a generic collection.</summary>
	/// <typeparam name="T">The type of objects to enumerate.</typeparam>
	// Token: 0x020005B3 RID: 1459
	[Token(Token = "0x20005B3")]
	public interface IEnumerator<out T> : IDisposable, IEnumerator
	{
		/// <summary>Gets the element in the collection at the current position of the enumerator.</summary>
		/// <returns>The element in the collection at the current position of the enumerator.</returns>
		// Token: 0x1700068D RID: 1677
		// (get) Token: 0x06002ACB RID: 10955
		[Token(Token = "0x1700068D")]
		T Current { [Token(Token = "0x6002ACB")] [Address(Slot = "0")] get; }
	}
}
