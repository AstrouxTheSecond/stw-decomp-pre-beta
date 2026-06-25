using System;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Provides a mechanism for releasing unmanaged resources.</summary>
	// Token: 0x02000101 RID: 257
	[Token(Token = "0x2000101")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public interface IDisposable
	{
		/// <summary>Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.</summary>
		// Token: 0x06000905 RID: 2309
		[Token(Token = "0x6000905")]
		[Address(Slot = "0")]
		void Dispose();
	}
}
