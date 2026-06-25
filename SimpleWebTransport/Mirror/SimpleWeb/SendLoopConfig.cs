using System;
using Cpp2IlInjected;

namespace Mirror.SimpleWeb
{
	// Token: 0x0200001C RID: 28
	[Token(Token = "0x2000017")]
	public static class SendLoopConfig
	{
		// Token: 0x0600007D RID: 125 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000076")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		static SendLoopConfig()
		{
		}

		// Token: 0x04000058 RID: 88
		[Token(Token = "0x4000045")]
		public static bool batchSend;

		// Token: 0x04000059 RID: 89
		[Token(Token = "0x4000046")]
		public static bool sleepBeforeSend;
	}
}
