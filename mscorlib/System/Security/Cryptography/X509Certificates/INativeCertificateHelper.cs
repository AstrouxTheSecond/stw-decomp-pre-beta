using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography.X509Certificates
{
	// Token: 0x020003E4 RID: 996
	[Token(Token = "0x20003E4")]
	internal interface INativeCertificateHelper
	{
		// Token: 0x0600206D RID: 8301
		[Token(Token = "0x600206D")]
		[Address(Slot = "0")]
		X509CertificateImpl Import(X509Certificate cert);
	}
}
