using System;
using Cpp2IlInjected;

namespace kcp2k
{
	// Token: 0x0200000F RID: 15
	[Token(Token = "0x200000D")]
	public static class Log
	{
		// Token: 0x06000045 RID: 69 RVA: 0x00002066 File Offset: 0x00000266
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600003E")]
		[Address(RVA = "0x1027800", Offset = "0x1026C00", VA = "0x11027800")]
		static Log()
		{
		}

		// Token: 0x0400004E RID: 78
		[Token(Token = "0x4000047")]
		public static Action<string> Info;

		// Token: 0x0400004F RID: 79
		[Token(Token = "0x4000048")]
		public static Action<string> Warning;

		// Token: 0x04000050 RID: 80
		[Token(Token = "0x4000049")]
		public static Action<string> Error;
	}
}
