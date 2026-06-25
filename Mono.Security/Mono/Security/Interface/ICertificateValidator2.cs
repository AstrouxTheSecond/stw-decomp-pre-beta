using System;
using System.Security.Cryptography.X509Certificates;
using Cpp2IlInjected;

namespace Mono.Security.Interface
{
	// Token: 0x02000020 RID: 32
	[Token(Token = "0x2000020")]
	internal interface ICertificateValidator2 : ICertificateValidator
	{
		// Token: 0x060000CD RID: 205
		[Token(Token = "0x60000CD")]
		[Address(Slot = "0")]
		ValidationResult ValidateCertificate(string targetHost, bool serverMode, X509Certificate leaf, X509Chain chain);
	}
}
