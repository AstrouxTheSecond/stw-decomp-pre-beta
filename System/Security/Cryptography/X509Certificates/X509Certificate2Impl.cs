using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography.X509Certificates
{
	// Token: 0x02000145 RID: 325
	[Token(Token = "0x2000145")]
	internal abstract class X509Certificate2Impl : X509CertificateImpl
	{
		// Token: 0x17000116 RID: 278
		// (get) Token: 0x060006E3 RID: 1763
		[Token(Token = "0x17000116")]
		public abstract AsymmetricAlgorithm PrivateKey { [Token(Token = "0x60006E3")] [Address(Slot = "17")] get; }

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x060006E4 RID: 1764
		[Token(Token = "0x17000117")]
		public abstract PublicKey PublicKey { [Token(Token = "0x60006E4")] [Address(Slot = "18")] get; }

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x060006E5 RID: 1765
		[Token(Token = "0x17000118")]
		public abstract Oid SignatureAlgorithm { [Token(Token = "0x60006E5")] [Address(Slot = "19")] get; }

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x060006E6 RID: 1766
		[Token(Token = "0x17000119")]
		public abstract int Version { [Token(Token = "0x60006E6")] [Address(Slot = "20")] get; }

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x060006E7 RID: 1767
		[Token(Token = "0x1700011A")]
		internal abstract X509CertificateImplCollection IntermediateCertificates { [Token(Token = "0x60006E7")] [Address(Slot = "21")] get; }

		// Token: 0x060006E8 RID: 1768
		[Token(Token = "0x60006E8")]
		[Address(Slot = "22")]
		public abstract void Import(byte[] rawData, string password, X509KeyStorageFlags keyStorageFlags);

		// Token: 0x060006E9 RID: 1769
		[Token(Token = "0x60006E9")]
		[Address(Slot = "23")]
		public abstract void Reset();

		// Token: 0x060006EA RID: 1770 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006EA")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		protected X509Certificate2Impl()
		{
		}
	}
}
