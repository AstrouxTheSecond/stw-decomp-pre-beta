using System;
using System.Security.Cryptography.X509Certificates;
using Cpp2IlInjected;

namespace Mono.Unity
{
	// Token: 0x02000004 RID: 4
	[Token(Token = "0x2000004")]
	internal static class CertHelper
	{
		// Token: 0x06000007 RID: 7 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000007")]
		[Address(RVA = "0x5D6E30", Offset = "0x5D6230", VA = "0x105D6E30")]
		public unsafe static void AddCertificatesToNativeChain(UnityTls.unitytls_x509list* nativeCertificateChain, X509CertificateCollection certificates, UnityTls.unitytls_errorstate* errorState)
		{
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000008")]
		[Address(RVA = "0x5D6CC0", Offset = "0x5D60C0", VA = "0x105D6CC0")]
		public unsafe static void AddCertificateToNativeChain(UnityTls.unitytls_x509list* nativeCertificateChain, X509Certificate certificate, UnityTls.unitytls_errorstate* errorState)
		{
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000009")]
		[Address(RVA = "0x5D6F50", Offset = "0x5D6350", VA = "0x105D6F50")]
		public unsafe static X509CertificateCollection NativeChainToManagedCollection(UnityTls.unitytls_x509list_ref nativeCertificateChain, UnityTls.unitytls_errorstate* errorState)
		{
			return null;
		}
	}
}
