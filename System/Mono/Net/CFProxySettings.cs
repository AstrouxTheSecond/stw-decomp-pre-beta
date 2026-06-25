using System;
using Cpp2IlInjected;

namespace Mono.Net
{
	// Token: 0x02000049 RID: 73
	[Token(Token = "0x2000049")]
	internal class CFProxySettings
	{
		// Token: 0x06000102 RID: 258 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000102")]
		[Address(RVA = "0x5D4A30", Offset = "0x5D3E30", VA = "0x105D4A30")]
		static CFProxySettings()
		{
		}

		// Token: 0x06000103 RID: 259 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000103")]
		[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
		public CFProxySettings(CFDictionary settings)
		{
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000104 RID: 260 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000018")]
		public CFDictionary Dictionary
		{
			[Token(Token = "0x6000104")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x0400008B RID: 139
		[Token(Token = "0x400008B")]
		private static IntPtr kCFNetworkProxiesHTTPEnable;

		// Token: 0x0400008C RID: 140
		[Token(Token = "0x400008C")]
		private static IntPtr kCFNetworkProxiesHTTPPort;

		// Token: 0x0400008D RID: 141
		[Token(Token = "0x400008D")]
		private static IntPtr kCFNetworkProxiesHTTPProxy;

		// Token: 0x0400008E RID: 142
		[Token(Token = "0x400008E")]
		private static IntPtr kCFNetworkProxiesProxyAutoConfigEnable;

		// Token: 0x0400008F RID: 143
		[Token(Token = "0x400008F")]
		private static IntPtr kCFNetworkProxiesProxyAutoConfigJavaScript;

		// Token: 0x04000090 RID: 144
		[Token(Token = "0x4000090")]
		private static IntPtr kCFNetworkProxiesProxyAutoConfigURLString;

		// Token: 0x04000091 RID: 145
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000091")]
		private CFDictionary settings;
	}
}
