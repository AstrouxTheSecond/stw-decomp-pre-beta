using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;

namespace System.Numerics
{
	// Token: 0x02000008 RID: 8
	[Token(Token = "0x2000008")]
	[StructLayout(2)]
	internal struct DoubleUlong
	{
		// Token: 0x04000014 RID: 20
		[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000014")]
		public double dbl;

		// Token: 0x04000015 RID: 21
		[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000015")]
		public ulong uu;
	}
}
