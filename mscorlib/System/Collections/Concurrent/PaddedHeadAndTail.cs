using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;

namespace System.Collections.Concurrent
{
	// Token: 0x02000588 RID: 1416
	[Token(Token = "0x2000588")]
	[Attribute(Name = "DebuggerDisplayAttribute", RVA = "0x344E0", Offset = "0x338E0")]
	[StructLayout(2, Pack = 1, Size = 384)]
	internal struct PaddedHeadAndTail
	{
		// Token: 0x040017F6 RID: 6134
		[Cpp2IlInjected.FieldOffset(Offset = "0x80")]
		[Token(Token = "0x40017F6")]
		public int Head;

		// Token: 0x040017F7 RID: 6135
		[Cpp2IlInjected.FieldOffset(Offset = "0x100")]
		[Token(Token = "0x40017F7")]
		public int Tail;
	}
}
