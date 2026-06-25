using System;
using Cpp2IlInjected;

namespace Mono.Net
{
	// Token: 0x02000042 RID: 66
	[Token(Token = "0x2000042")]
	internal struct CFStreamClientContext
	{
		// Token: 0x0400006D RID: 109
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400006D")]
		public IntPtr Version;

		// Token: 0x0400006E RID: 110
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x400006E")]
		public IntPtr Info;

		// Token: 0x0400006F RID: 111
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400006F")]
		public IntPtr Retain;

		// Token: 0x04000070 RID: 112
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000070")]
		public IntPtr Release;

		// Token: 0x04000071 RID: 113
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000071")]
		public IntPtr CopyDescription;
	}
}
