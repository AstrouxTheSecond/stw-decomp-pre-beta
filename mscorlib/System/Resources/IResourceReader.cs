using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Resources
{
	/// <summary>Provides the base functionality for reading data from resource files.</summary>
	// Token: 0x020001E8 RID: 488
	[Token(Token = "0x20001E8")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public interface IResourceReader : IEnumerable, IDisposable
	{
		/// <summary>Closes the resource reader after releasing any resources associated with it.</summary>
		// Token: 0x06001224 RID: 4644
		[Token(Token = "0x6001224")]
		[Address(Slot = "0")]
		void Close();

		/// <summary>Returns a dictionary enumerator of the resources for this reader.</summary>
		/// <returns>A dictionary enumerator for the resources for this reader.</returns>
		// Token: 0x06001225 RID: 4645
		[Token(Token = "0x6001225")]
		[Address(Slot = "1")]
		IDictionaryEnumerator GetEnumerator();
	}
}
