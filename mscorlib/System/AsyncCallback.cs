using System;
using Cpp2IlInjected;

namespace System
{
	/// <summary>References a method to be called when a corresponding asynchronous operation completes.</summary>
	/// <param name="ar">The result of the asynchronous operation.</param>
	// Token: 0x020000B2 RID: 178
	// (Invoke) Token: 0x060004BA RID: 1210
	[Token(Token = "0x20000B2")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public delegate void AsyncCallback(IAsyncResult ar);
}
