using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography.X509Certificates
{
	/// <summary>Specifies the mode used to check for X509 certificate revocation.</summary>
	// Token: 0x0200013C RID: 316
	[Token(Token = "0x200013C")]
	public enum X509RevocationMode
	{
		/// <summary>No revocation check is performed on the certificate.</summary>
		// Token: 0x04000474 RID: 1140
		[Token(Token = "0x4000474")]
		NoCheck,
		/// <summary>A revocation check is made using an online certificate revocation list (CRL).</summary>
		// Token: 0x04000475 RID: 1141
		[Token(Token = "0x4000475")]
		Online,
		/// <summary>A revocation check is made using a cached certificate revocation list (CRL).</summary>
		// Token: 0x04000476 RID: 1142
		[Token(Token = "0x4000476")]
		Offline
	}
}
