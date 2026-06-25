using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography.X509Certificates
{
	/// <summary>Specifies which X509 certificates in the chain should be checked for revocation.</summary>
	// Token: 0x0200013B RID: 315
	[Token(Token = "0x200013B")]
	public enum X509RevocationFlag
	{
		/// <summary>Only the end certificate is checked for revocation.</summary>
		// Token: 0x04000470 RID: 1136
		[Token(Token = "0x4000470")]
		EndCertificateOnly,
		/// <summary>The entire chain of certificates is checked for revocation.</summary>
		// Token: 0x04000471 RID: 1137
		[Token(Token = "0x4000471")]
		EntireChain,
		/// <summary>The entire chain, except the root certificate, is checked for revocation.</summary>
		// Token: 0x04000472 RID: 1138
		[Token(Token = "0x4000472")]
		ExcludeRoot
	}
}
