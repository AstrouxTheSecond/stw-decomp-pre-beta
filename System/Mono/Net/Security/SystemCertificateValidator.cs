using System;
using System.Security.Cryptography.X509Certificates;
using Cpp2IlInjected;
using Mono.Security.Interface;

namespace Mono.Net.Security
{
	// Token: 0x02000068 RID: 104
	[Token(Token = "0x2000068")]
	internal static class SystemCertificateValidator
	{
		// Token: 0x060001BC RID: 444 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001BC")]
		[Address(RVA = "0x5DC230", Offset = "0x5DB630", VA = "0x105DC230")]
		static SystemCertificateValidator()
		{
		}

		// Token: 0x060001BD RID: 445 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001BD")]
		[Address(RVA = "0x5DC180", Offset = "0x5DB580", VA = "0x105DC180")]
		public static X509Chain CreateX509Chain(X509CertificateCollection certs)
		{
			return null;
		}

		// Token: 0x060001BE RID: 446 RVA: 0x00002760 File Offset: 0x00000960
		[Token(Token = "0x60001BE")]
		[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0")]
		internal static bool NeedsChain(MonoTlsSettings settings)
		{
			return default(bool);
		}

		// Token: 0x0400011E RID: 286
		[Token(Token = "0x400011E")]
		private static bool is_macosx;

		// Token: 0x0400011F RID: 287
		[Token(Token = "0x400011F")]
		private static X509KeyUsageFlags s_flags;
	}
}
