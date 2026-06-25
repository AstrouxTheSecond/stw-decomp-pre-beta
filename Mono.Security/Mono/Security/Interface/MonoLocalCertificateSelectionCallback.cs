using System;
using System.Security.Cryptography.X509Certificates;
using Cpp2IlInjected;

namespace Mono.Security.Interface
{
	// Token: 0x02000027 RID: 39
	// (Invoke) Token: 0x060000EF RID: 239
	[Token(Token = "0x2000027")]
	public delegate X509Certificate MonoLocalCertificateSelectionCallback(string targetHost, X509CertificateCollection localCertificates, X509Certificate remoteCertificate, string[] acceptableIssuers);
}
