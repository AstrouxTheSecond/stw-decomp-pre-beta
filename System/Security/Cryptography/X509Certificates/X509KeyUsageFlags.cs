using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography.X509Certificates
{
	/// <summary>Defines how the certificate key can be used. If this value is not defined, the key can be used for any purpose.</summary>
	// Token: 0x0200013A RID: 314
	[Token(Token = "0x200013A")]
	[Flags]
	public enum X509KeyUsageFlags
	{
		/// <summary>No key usage parameters.</summary>
		// Token: 0x04000465 RID: 1125
		[Token(Token = "0x4000465")]
		None = 0,
		/// <summary>The key can be used for encryption only.</summary>
		// Token: 0x04000466 RID: 1126
		[Token(Token = "0x4000466")]
		EncipherOnly = 1,
		/// <summary>The key can be used to sign a certificate revocation list (CRL).</summary>
		// Token: 0x04000467 RID: 1127
		[Token(Token = "0x4000467")]
		CrlSign = 2,
		/// <summary>The key can be used to sign certificates.</summary>
		// Token: 0x04000468 RID: 1128
		[Token(Token = "0x4000468")]
		KeyCertSign = 4,
		/// <summary>The key can be used to determine key agreement, such as a key created using the Diffie-Hellman key agreement algorithm.</summary>
		// Token: 0x04000469 RID: 1129
		[Token(Token = "0x4000469")]
		KeyAgreement = 8,
		/// <summary>The key can be used for data encryption.</summary>
		// Token: 0x0400046A RID: 1130
		[Token(Token = "0x400046A")]
		DataEncipherment = 16,
		/// <summary>The key can be used for key encryption.</summary>
		// Token: 0x0400046B RID: 1131
		[Token(Token = "0x400046B")]
		KeyEncipherment = 32,
		/// <summary>The key can be used for authentication.</summary>
		// Token: 0x0400046C RID: 1132
		[Token(Token = "0x400046C")]
		NonRepudiation = 64,
		/// <summary>The key can be used as a digital signature.</summary>
		// Token: 0x0400046D RID: 1133
		[Token(Token = "0x400046D")]
		DigitalSignature = 128,
		/// <summary>The key can be used for decryption only.</summary>
		// Token: 0x0400046E RID: 1134
		[Token(Token = "0x400046E")]
		DecipherOnly = 32768
	}
}
