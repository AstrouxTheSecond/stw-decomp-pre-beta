using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography.X509Certificates
{
	/// <summary>Defines the status of an X509 chain.</summary>
	// Token: 0x02000139 RID: 313
	[Token(Token = "0x2000139")]
	[Flags]
	public enum X509ChainStatusFlags
	{
		/// <summary>Specifies that the X509 chain has no errors.</summary>
		// Token: 0x0400044A RID: 1098
		[Token(Token = "0x400044A")]
		NoError = 0,
		/// <summary>Specifies that the X509 chain is not valid due to an invalid time value, such as a value that indicates an expired certificate.</summary>
		// Token: 0x0400044B RID: 1099
		[Token(Token = "0x400044B")]
		NotTimeValid = 1,
		/// <summary>Deprecated. Specifies that the CA (certificate authority) certificate and the issued certificate have validity periods that are not nested. For example, the CA cert can be valid from January 1 to December 1 and the issued certificate from January 2 to December 2, which would mean the validity periods are not nested.</summary>
		// Token: 0x0400044C RID: 1100
		[Token(Token = "0x400044C")]
		NotTimeNested = 2,
		/// <summary>Specifies that the X509 chain is invalid due to a revoked certificate.</summary>
		// Token: 0x0400044D RID: 1101
		[Token(Token = "0x400044D")]
		Revoked = 4,
		/// <summary>Specifies that the X509 chain is invalid due to an invalid certificate signature.</summary>
		// Token: 0x0400044E RID: 1102
		[Token(Token = "0x400044E")]
		NotSignatureValid = 8,
		/// <summary>Specifies that the key usage is not valid.</summary>
		// Token: 0x0400044F RID: 1103
		[Token(Token = "0x400044F")]
		NotValidForUsage = 16,
		/// <summary>Specifies that the X509 chain is invalid due to an untrusted root certificate.</summary>
		// Token: 0x04000450 RID: 1104
		[Token(Token = "0x4000450")]
		UntrustedRoot = 32,
		/// <summary>Specifies that it is not possible to determine whether the certificate has been revoked. This can be due to the certificate revocation list (CRL) being offline or unavailable.</summary>
		// Token: 0x04000451 RID: 1105
		[Token(Token = "0x4000451")]
		RevocationStatusUnknown = 64,
		/// <summary>Specifies that the X509 chain could not be built.</summary>
		// Token: 0x04000452 RID: 1106
		[Token(Token = "0x4000452")]
		Cyclic = 128,
		/// <summary>Specifies that the X509 chain is invalid due to an invalid extension.</summary>
		// Token: 0x04000453 RID: 1107
		[Token(Token = "0x4000453")]
		InvalidExtension = 256,
		/// <summary>Specifies that the X509 chain is invalid due to invalid policy constraints.</summary>
		// Token: 0x04000454 RID: 1108
		[Token(Token = "0x4000454")]
		InvalidPolicyConstraints = 512,
		/// <summary>Specifies that the X509 chain is invalid due to invalid basic constraints.</summary>
		// Token: 0x04000455 RID: 1109
		[Token(Token = "0x4000455")]
		InvalidBasicConstraints = 1024,
		/// <summary>Specifies that the X509 chain is invalid due to invalid name constraints.</summary>
		// Token: 0x04000456 RID: 1110
		[Token(Token = "0x4000456")]
		InvalidNameConstraints = 2048,
		/// <summary>Specifies that the certificate does not have a supported name constraint or has a name constraint that is unsupported.</summary>
		// Token: 0x04000457 RID: 1111
		[Token(Token = "0x4000457")]
		HasNotSupportedNameConstraint = 4096,
		/// <summary>Specifies that the certificate has an undefined name constraint.</summary>
		// Token: 0x04000458 RID: 1112
		[Token(Token = "0x4000458")]
		HasNotDefinedNameConstraint = 8192,
		/// <summary>Specifies that the certificate has an impermissible name constraint.</summary>
		// Token: 0x04000459 RID: 1113
		[Token(Token = "0x4000459")]
		HasNotPermittedNameConstraint = 16384,
		/// <summary>Specifies that the X509 chain is invalid because a certificate has excluded a name constraint.</summary>
		// Token: 0x0400045A RID: 1114
		[Token(Token = "0x400045A")]
		HasExcludedNameConstraint = 32768,
		/// <summary>Specifies that the X509 chain could not be built up to the root certificate.</summary>
		// Token: 0x0400045B RID: 1115
		[Token(Token = "0x400045B")]
		PartialChain = 65536,
		/// <summary>Specifies that the certificate trust list (CTL) is not valid because of an invalid time value, such as one that indicates that the CTL has expired.</summary>
		// Token: 0x0400045C RID: 1116
		[Token(Token = "0x400045C")]
		CtlNotTimeValid = 131072,
		/// <summary>Specifies that the certificate trust list (CTL) contains an invalid signature.</summary>
		// Token: 0x0400045D RID: 1117
		[Token(Token = "0x400045D")]
		CtlNotSignatureValid = 262144,
		/// <summary>Specifies that the certificate trust list (CTL) is not valid for this use.</summary>
		// Token: 0x0400045E RID: 1118
		[Token(Token = "0x400045E")]
		CtlNotValidForUsage = 524288,
		/// <summary>Specifies that the online certificate revocation list (CRL) the X509 chain relies on is currently offline.</summary>
		// Token: 0x0400045F RID: 1119
		[Token(Token = "0x400045F")]
		OfflineRevocation = 16777216,
		/// <summary>Specifies that there is no certificate policy extension in the certificate. This error would occur if a group policy has specified that all certificates must have a certificate policy.</summary>
		// Token: 0x04000460 RID: 1120
		[Token(Token = "0x4000460")]
		NoIssuanceChainPolicy = 33554432,
		/// <summary>Specifies that the certificate is explicitly distrusted.</summary>
		// Token: 0x04000461 RID: 1121
		[Token(Token = "0x4000461")]
		ExplicitDistrust = 67108864,
		/// <summary>Specifies that the certificate does not support a critical extension.</summary>
		// Token: 0x04000462 RID: 1122
		[Token(Token = "0x4000462")]
		HasNotSupportedCriticalExtension = 134217728,
		/// <summary>Specifies that the certificate has not been strong signed. Typically, this indicates that the MD2 or MD5 hashing algorithms were used to create a hash of the certificate.</summary>
		// Token: 0x04000463 RID: 1123
		[Token(Token = "0x4000463")]
		HasWeakSignature = 1048576
	}
}
