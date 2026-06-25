using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x02000178 RID: 376
	[Token(Token = "0x2000178")]
	[StructLayout(0)]
	internal class MonoAsyncCall
	{
		// Token: 0x06000E6D RID: 3693 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E6D")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public MonoAsyncCall()
		{
		}

		// Token: 0x0400060E RID: 1550
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400060E")]
		private object msg;

		// Token: 0x0400060F RID: 1551
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400060F")]
		private IntPtr cb_method;

		// Token: 0x04000610 RID: 1552
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000610")]
		private object cb_target;

		// Token: 0x04000611 RID: 1553
		[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000611")]
		private object state;

		// Token: 0x04000612 RID: 1554
		[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000612")]
		private object res;

		// Token: 0x04000613 RID: 1555
		[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000613")]
		private object out_args;
	}
}
