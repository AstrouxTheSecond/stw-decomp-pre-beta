using System;
using Cpp2IlInjected;

namespace System.Threading
{
	/// <summary>Represents the method that executes on a <see cref="T:System.Threading.Thread" />.</summary>
	/// <param name="obj">An object that contains data for the thread procedure.</param>
	// Token: 0x02000316 RID: 790
	// (Invoke) Token: 0x06001BFB RID: 7163
	[Token(Token = "0x2000316")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
	public delegate void ParameterizedThreadStart(object obj);
}
