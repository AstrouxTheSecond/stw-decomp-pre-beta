using System;
using System.Security.Authentication;
using Cpp2IlInjected;

namespace Mirror.SimpleWeb
{
	// Token: 0x02000023 RID: 35
	[Token(Token = "0x200001D")]
	public struct SslConfig
	{
		// Token: 0x06000093 RID: 147 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600008A")]
		[Address(RVA = "0xFF1F60", Offset = "0xFF1360", VA = "0x10FF1F60")]
		public SslConfig(bool enabled, string certPath, string certPassword, SslProtocols sslProtocols)
		{
		}

		// Token: 0x0400006A RID: 106
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000054")]
		public readonly bool enabled;

		// Token: 0x0400006B RID: 107
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000055")]
		public readonly string certPath;

		// Token: 0x0400006C RID: 108
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000056")]
		public readonly string certPassword;

		// Token: 0x0400006D RID: 109
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000057")]
		public readonly SslProtocols sslProtocols;
	}
}
