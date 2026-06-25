using System;
using Cpp2IlInjected;

namespace System
{
	/// <summary>References a variable-length argument list.</summary>
	// Token: 0x02000188 RID: 392
	[Token(Token = "0x2000188")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public struct RuntimeArgumentHandle
	{
		// Token: 0x04000654 RID: 1620
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000654")]
		internal IntPtr args;
	}
}
