using System;
using Cpp2IlInjected;

namespace Telepathy
{
	// Token: 0x02000009 RID: 9
	[Token(Token = "0x2000007")]
	public static class Log
	{
		// Token: 0x06000013 RID: 19 RVA: 0x00002066 File Offset: 0x00000266
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600000F")]
		[Address(RVA = "0x1043E50", Offset = "0x1043250", VA = "0x11043E50")]
		static Log()
		{
		}

		// Token: 0x04000019 RID: 25
		[Token(Token = "0x4000015")]
		public static Action<string> Info;

		// Token: 0x0400001A RID: 26
		[Token(Token = "0x4000016")]
		public static Action<string> Warning;

		// Token: 0x0400001B RID: 27
		[Token(Token = "0x4000017")]
		public static Action<string> Error;
	}
}
