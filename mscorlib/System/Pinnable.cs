using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x02000074 RID: 116
	[Token(Token = "0x2000074")]
	[StructLayout(0)]
	internal sealed class Pinnable<T>
	{
		// Token: 0x040001B1 RID: 433
		[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40001B1")]
		public T Data;
	}
}
