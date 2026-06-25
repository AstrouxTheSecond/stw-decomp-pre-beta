using System;
using Cpp2IlInjected;

namespace System.Net.NetworkInformation
{
	// Token: 0x02000216 RID: 534
	[Token(Token = "0x2000216")]
	internal class Win32NetworkInterface
	{
		// Token: 0x06000CD0 RID: 3280
		[Token(Token = "0x6000CD0")]
		[Address(RVA = "0x752400", Offset = "0x751800", VA = "0x10752400")]
		private static extern int GetNetworkParams(IntPtr ptr, ref int size);

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x06000CD1 RID: 3281 RVA: 0x00006A80 File Offset: 0x00004C80
		[Token(Token = "0x17000289")]
		public static Win32_FIXED_INFO FixedInfo
		{
			[Token(Token = "0x6000CD1")]
			[Address(RVA = "0x752470", Offset = "0x751870", VA = "0x10752470")]
			get
			{
				return default(Win32_FIXED_INFO);
			}
		}

		// Token: 0x04000968 RID: 2408
		[Token(Token = "0x4000968")]
		private static Win32_FIXED_INFO fixedInfo;

		// Token: 0x04000969 RID: 2409
		[Token(Token = "0x4000969")]
		private static bool initialized;
	}
}
