using System;
using Cpp2IlInjected;

namespace System.Net.Security
{
	/// <summary>Enumerates Secure Socket Layer (SSL) policy errors.</summary>
	// Token: 0x0200020A RID: 522
	[Token(Token = "0x200020A")]
	[Flags]
	public enum SslPolicyErrors
	{
		/// <summary>No SSL policy errors.</summary>
		// Token: 0x04000951 RID: 2385
		[Token(Token = "0x4000951")]
		None = 0,
		/// <summary>Certificate not available.</summary>
		// Token: 0x04000952 RID: 2386
		[Token(Token = "0x4000952")]
		RemoteCertificateNotAvailable = 1,
		/// <summary>Certificate name mismatch.</summary>
		// Token: 0x04000953 RID: 2387
		[Token(Token = "0x4000953")]
		RemoteCertificateNameMismatch = 2,
		/// <summary>
		///   <see cref="P:System.Security.Cryptography.X509Certificates.X509Chain.ChainStatus" /> has returned a non empty array.</summary>
		// Token: 0x04000954 RID: 2388
		[Token(Token = "0x4000954")]
		RemoteCertificateChainErrors = 4
	}
}
