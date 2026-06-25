using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography.X509Certificates
{
	/// <summary>Represents the chain policy to be applied when building an X509 certificate chain. This class cannot be inherited.</summary>
	// Token: 0x0200014F RID: 335
	[Token(Token = "0x200014F")]
	public sealed class X509ChainPolicy
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.X509Certificates.X509ChainPolicy" /> class.</summary>
		// Token: 0x06000734 RID: 1844 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000734")]
		[Address(RVA = "0x94CDB0", Offset = "0x94C1B0", VA = "0x1094CDB0")]
		public X509ChainPolicy()
		{
		}

		// Token: 0x06000735 RID: 1845 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000735")]
		[Address(RVA = "0x94CD80", Offset = "0x94C180", VA = "0x1094CD80")]
		internal X509ChainPolicy(X509CertificateCollection store)
		{
		}

		/// <summary>Resets the <see cref="T:System.Security.Cryptography.X509Certificates.X509ChainPolicy" /> members to their default values.</summary>
		// Token: 0x06000736 RID: 1846 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000736")]
		[Address(RVA = "0x94CCA0", Offset = "0x94C0A0", VA = "0x1094CCA0")]
		public void Reset()
		{
		}

		// Token: 0x040004AD RID: 1197
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40004AD")]
		private OidCollection apps;

		// Token: 0x040004AE RID: 1198
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40004AE")]
		private OidCollection cert;

		// Token: 0x040004AF RID: 1199
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40004AF")]
		private X509CertificateCollection store;

		// Token: 0x040004B0 RID: 1200
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40004B0")]
		private X509Certificate2Collection store2;

		// Token: 0x040004B1 RID: 1201
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40004B1")]
		private X509RevocationFlag rflag;

		// Token: 0x040004B2 RID: 1202
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40004B2")]
		private X509RevocationMode mode;

		// Token: 0x040004B3 RID: 1203
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40004B3")]
		private TimeSpan timeout;

		// Token: 0x040004B4 RID: 1204
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40004B4")]
		private X509VerificationFlags vflags;

		// Token: 0x040004B5 RID: 1205
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40004B5")]
		private DateTime vtime;
	}
}
