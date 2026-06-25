using System;
using Cpp2IlInjected;

namespace Mono.Net
{
	// Token: 0x02000048 RID: 72
	[Token(Token = "0x2000048")]
	internal class CFProxy
	{
		// Token: 0x060000F8 RID: 248 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000F8")]
		[Address(RVA = "0x5D4D10", Offset = "0x5D4110", VA = "0x105D4D10")]
		static CFProxy()
		{
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000F9")]
		[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
		internal CFProxy(CFDictionary settings)
		{
		}

		// Token: 0x060000FA RID: 250 RVA: 0x00002370 File Offset: 0x00000570
		[Token(Token = "0x60000FA")]
		[Address(RVA = "0x5D4B60", Offset = "0x5D3F60", VA = "0x105D4B60")]
		private static CFProxyType CFProxyTypeToEnum(IntPtr type)
		{
			return CFProxyType.None;
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x060000FB RID: 251 RVA: 0x00002388 File Offset: 0x00000588
		[Token(Token = "0x17000011")]
		public IntPtr AutoConfigurationJavaScript
		{
			[Token(Token = "0x60000FB")]
			[Address(RVA = "0x5D4F00", Offset = "0x5D4300", VA = "0x105D4F00")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x060000FC RID: 252 RVA: 0x000023A0 File Offset: 0x000005A0
		[Token(Token = "0x17000012")]
		public IntPtr AutoConfigurationUrl
		{
			[Token(Token = "0x60000FC")]
			[Address(RVA = "0x5D4FB0", Offset = "0x5D43B0", VA = "0x105D4FB0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x060000FD RID: 253 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000013")]
		public string HostName
		{
			[Token(Token = "0x60000FD")]
			[Address(RVA = "0x5D5060", Offset = "0x5D4460", VA = "0x105D5060")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x060000FE RID: 254 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000014")]
		public string Password
		{
			[Token(Token = "0x60000FE")]
			[Address(RVA = "0x5D5120", Offset = "0x5D4520", VA = "0x105D5120")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x060000FF RID: 255 RVA: 0x000023B8 File Offset: 0x000005B8
		[Token(Token = "0x17000015")]
		public int Port
		{
			[Token(Token = "0x60000FF")]
			[Address(RVA = "0x5D51E0", Offset = "0x5D45E0", VA = "0x105D51E0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000100 RID: 256 RVA: 0x000023D0 File Offset: 0x000005D0
		[Token(Token = "0x17000016")]
		public CFProxyType ProxyType
		{
			[Token(Token = "0x6000100")]
			[Address(RVA = "0x5D5340", Offset = "0x5D4740", VA = "0x105D5340")]
			get
			{
				return CFProxyType.None;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000101 RID: 257 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000017")]
		public string Username
		{
			[Token(Token = "0x6000101")]
			[Address(RVA = "0x5D5400", Offset = "0x5D4800", VA = "0x105D5400")]
			get
			{
				return null;
			}
		}

		// Token: 0x0400007D RID: 125
		[Token(Token = "0x400007D")]
		private static IntPtr kCFProxyAutoConfigurationJavaScriptKey;

		// Token: 0x0400007E RID: 126
		[Token(Token = "0x400007E")]
		private static IntPtr kCFProxyAutoConfigurationURLKey;

		// Token: 0x0400007F RID: 127
		[Token(Token = "0x400007F")]
		private static IntPtr kCFProxyHostNameKey;

		// Token: 0x04000080 RID: 128
		[Token(Token = "0x4000080")]
		private static IntPtr kCFProxyPasswordKey;

		// Token: 0x04000081 RID: 129
		[Token(Token = "0x4000081")]
		private static IntPtr kCFProxyPortNumberKey;

		// Token: 0x04000082 RID: 130
		[Token(Token = "0x4000082")]
		private static IntPtr kCFProxyTypeKey;

		// Token: 0x04000083 RID: 131
		[Token(Token = "0x4000083")]
		private static IntPtr kCFProxyUsernameKey;

		// Token: 0x04000084 RID: 132
		[Token(Token = "0x4000084")]
		private static IntPtr kCFProxyTypeAutoConfigurationURL;

		// Token: 0x04000085 RID: 133
		[Token(Token = "0x4000085")]
		private static IntPtr kCFProxyTypeAutoConfigurationJavaScript;

		// Token: 0x04000086 RID: 134
		[Token(Token = "0x4000086")]
		private static IntPtr kCFProxyTypeFTP;

		// Token: 0x04000087 RID: 135
		[Token(Token = "0x4000087")]
		private static IntPtr kCFProxyTypeHTTP;

		// Token: 0x04000088 RID: 136
		[Token(Token = "0x4000088")]
		private static IntPtr kCFProxyTypeHTTPS;

		// Token: 0x04000089 RID: 137
		[Token(Token = "0x4000089")]
		private static IntPtr kCFProxyTypeSOCKS;

		// Token: 0x0400008A RID: 138
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400008A")]
		private CFDictionary settings;
	}
}
