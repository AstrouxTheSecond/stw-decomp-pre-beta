using System;
using System.Security.Authentication;
using Cpp2IlInjected;

namespace Mirror.SimpleWeb
{
	// Token: 0x0200002A RID: 42
	[Token(Token = "0x2000022")]
	public class SslConfigLoader
	{
		// Token: 0x060000D5 RID: 213 RVA: 0x00002400 File Offset: 0x00000600
		[Token(Token = "0x60000C8")]
		[Address(RVA = "0xFF1E80", Offset = "0xFF1280", VA = "0x10FF1E80")]
		public static SslConfig Load(bool sslEnabled, string sslCertJson, SslProtocols sslProtocols)
		{
			return default(SslConfig);
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x00002418 File Offset: 0x00000618
		[Token(Token = "0x60000C9")]
		[Address(RVA = "0xFF1DE0", Offset = "0xFF11E0", VA = "0x10FF1DE0")]
		internal static SslConfigLoader.Cert LoadCertJson(string certJsonPath)
		{
			return default(SslConfigLoader.Cert);
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000CA")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public SslConfigLoader()
		{
		}

		// Token: 0x0200002B RID: 43
		[Token(Token = "0x200002C")]
		internal struct Cert
		{
			// Token: 0x0400009A RID: 154
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400009B")]
			public string path;

			// Token: 0x0400009B RID: 155
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x400009C")]
			public string password;
		}
	}
}
