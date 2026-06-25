using System;
using System.IO;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Cryptography.X509Certificates;
using Cpp2IlInjected;

namespace Mirror.SimpleWeb
{
	// Token: 0x02000005 RID: 5
	[Token(Token = "0x2000005")]
	internal class ClientSslHelper
	{
		// Token: 0x06000013 RID: 19 RVA: 0x00002088 File Offset: 0x00000288
		[Token(Token = "0x6000013")]
		[Address(RVA = "0xFEA750", Offset = "0xFE9B50", VA = "0x10FEA750")]
		internal bool TryCreateStream(Connection conn, Uri uri)
		{
			return default(bool);
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000014")]
		[Address(RVA = "0xFEA6B0", Offset = "0xFE9AB0", VA = "0x10FEA6B0")]
		private Stream CreateStream(NetworkStream stream, Uri uri)
		{
			return null;
		}

		// Token: 0x06000015 RID: 21 RVA: 0x000020A0 File Offset: 0x000002A0
		[Token(Token = "0x6000015")]
		[Address(RVA = "0xFEA8F0", Offset = "0xFE9CF0", VA = "0x10FEA8F0")]
		private static bool ValidateServerCertificate(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
		{
			return default(bool);
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000016")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public ClientSslHelper()
		{
		}
	}
}
