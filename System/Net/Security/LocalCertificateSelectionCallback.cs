using System;
using System.Security.Cryptography.X509Certificates;
using Cpp2IlInjected;

namespace System.Net.Security
{
	/// <summary>Selects the local Secure Sockets Layer (SSL) certificate used for authentication.</summary>
	/// <param name="sender">An object that contains state information for this validation.</param>
	/// <param name="targetHost">The host server specified by the client.</param>
	/// <param name="localCertificates">An <see cref="T:System.Security.Cryptography.X509Certificates.X509CertificateCollection" /> containing local certificates.</param>
	/// <param name="remoteCertificate">The certificate used to authenticate the remote party.</param>
	/// <param name="acceptableIssuers">A <see cref="T:System.String" /> array of certificate issuers acceptable to the remote party.</param>
	/// <returns>An <see cref="T:System.Security.Cryptography.X509Certificates.X509Certificate" /> used for establishing an SSL connection.</returns>
	// Token: 0x02000208 RID: 520
	// (Invoke) Token: 0x06000C97 RID: 3223
	[Token(Token = "0x2000208")]
	public delegate X509Certificate LocalCertificateSelectionCallback(object sender, string targetHost, X509CertificateCollection localCertificates, X509Certificate remoteCertificate, string[] acceptableIssuers);
}
