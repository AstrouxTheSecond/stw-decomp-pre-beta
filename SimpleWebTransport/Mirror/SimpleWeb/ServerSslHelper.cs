using System;
using System.IO;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Cryptography.X509Certificates;
using Cpp2IlInjected;

namespace Mirror.SimpleWeb
{
	// Token: 0x02000024 RID: 36
	[Token(Token = "0x200001E")]
	internal class ServerSslHelper
	{
		// Token: 0x06000094 RID: 148 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600008B")]
		[Address(RVA = "0xFEF4B0", Offset = "0xFEE8B0", VA = "0x10FEF4B0")]
		public ServerSslHelper(SslConfig sslConfig)
		{
		}

		// Token: 0x06000095 RID: 149 RVA: 0x000022F8 File Offset: 0x000004F8
		[Token(Token = "0x600008C")]
		[Address(RVA = "0xFEF330", Offset = "0xFEE730", VA = "0x10FEF330")]
		internal bool TryCreateStream(Connection conn)
		{
			return default(bool);
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600008D")]
		[Address(RVA = "0xFEF2A0", Offset = "0xFEE6A0", VA = "0x10FEF2A0")]
		private Stream CreateStream(NetworkStream stream)
		{
			return null;
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00002310 File Offset: 0x00000510
		[Token(Token = "0x600008E")]
		[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160")]
		private bool acceptClient(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
		{
			return default(bool);
		}

		// Token: 0x0400006E RID: 110
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000058")]
		private readonly SslConfig config;

		// Token: 0x0400006F RID: 111
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000059")]
		private readonly X509Certificate2 certificate;
	}
}
