using System;
using System.Security.Cryptography.X509Certificates;
using Cpp2IlInjected;

namespace System.Net.Security
{
	// Token: 0x0200020B RID: 523
	// (Invoke) Token: 0x06000C9F RID: 3231
	[Token(Token = "0x200020B")]
	internal delegate X509Certificate LocalCertSelectionCallback(string targetHost, X509CertificateCollection localCertificates, X509Certificate remoteCertificate, string[] acceptableIssuers);
}
