using System;
using System.IO;
using System.Net.Security;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;
using Cpp2IlInjected;
using Mono.Net.Security;
using Mono.Security.Interface;

namespace Mono.Unity
{
	// Token: 0x0200003D RID: 61
	[Token(Token = "0x200003D")]
	internal class UnityTlsStream : MobileAuthenticatedStream
	{
		// Token: 0x060000C3 RID: 195 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000C3")]
		[Address(RVA = "0x7B4D50", Offset = "0x7B4150", VA = "0x107B4D50")]
		public UnityTlsStream(Stream innerStream, bool leaveInnerStreamOpen, SslStream owner, MonoTlsSettings settings, MonoTlsProvider provider)
		{
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000C4")]
		[Address(RVA = "0x7B4CF0", Offset = "0x7B40F0", VA = "0x107B4CF0", Slot = "52")]
		protected override MobileTlsContext CreateContext(bool serverMode, string targetHost, SslProtocols enabledProtocols, X509Certificate serverCertificate, X509CertificateCollection clientCertificates, bool askForClientCert)
		{
			return null;
		}
	}
}
