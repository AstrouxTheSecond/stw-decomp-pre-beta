using System;
using Cpp2IlInjected;
using Mono.Security.X509;

namespace System.Security.Cryptography.X509Certificates
{
	// Token: 0x020003E8 RID: 1000
	[Token(Token = "0x20003E8")]
	internal static class X509Helper
	{
		// Token: 0x060020AA RID: 8362 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60020AA")]
		[Address(RVA = "0xAC1D90", Offset = "0xAC1190", VA = "0x10AC1D90")]
		internal static void InstallNativeHelper(INativeCertificateHelper helper)
		{
		}

		// Token: 0x060020AB RID: 8363 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60020AB")]
		[Address(RVA = "0xAC1A40", Offset = "0xAC0E40", VA = "0x10AC1A40")]
		private static X509CertificateImpl Import(byte[] rawData)
		{
			return null;
		}

		// Token: 0x060020AC RID: 8364 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60020AC")]
		[Address(RVA = "0xAC1C70", Offset = "0xAC1070", VA = "0x10AC1C70")]
		public static X509CertificateImpl InitFromCertificate(X509Certificate cert)
		{
			return null;
		}

		// Token: 0x060020AD RID: 8365 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60020AD")]
		[Address(RVA = "0xAC1B80", Offset = "0xAC0F80", VA = "0x10AC1B80")]
		public static X509CertificateImpl InitFromCertificate(X509CertificateImpl impl)
		{
			return null;
		}

		// Token: 0x060020AE RID: 8366 RVA: 0x00014088 File Offset: 0x00012288
		[Token(Token = "0x60020AE")]
		[Address(RVA = "0x94DCC0", Offset = "0x94D0C0", VA = "0x1094DCC0")]
		public static bool IsValid(X509CertificateImpl impl)
		{
			return default(bool);
		}

		// Token: 0x060020AF RID: 8367 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60020AF")]
		[Address(RVA = "0xAC1EB0", Offset = "0xAC12B0", VA = "0x10AC1EB0")]
		internal static void ThrowIfContextInvalid(X509CertificateImpl impl)
		{
		}

		// Token: 0x060020B0 RID: 8368 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60020B0")]
		[Address(RVA = "0xAC1510", Offset = "0xAC0910", VA = "0x10AC1510")]
		internal static Exception GetInvalidContextException()
		{
			return null;
		}

		// Token: 0x060020B1 RID: 8369 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60020B1")]
		[Address(RVA = "0xAC16D0", Offset = "0xAC0AD0", VA = "0x10AC16D0")]
		internal static X509Certificate ImportPkcs12(byte[] rawData, string password)
		{
			return null;
		}

		// Token: 0x060020B2 RID: 8370 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60020B2")]
		[Address(RVA = "0xAC1DD0", Offset = "0xAC11D0", VA = "0x10AC1DD0")]
		private static byte[] PEM(string type, byte[] data)
		{
			return null;
		}

		// Token: 0x060020B3 RID: 8371 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60020B3")]
		[Address(RVA = "0xAC1350", Offset = "0xAC0750", VA = "0x10AC1350")]
		private static byte[] ConvertData(byte[] data)
		{
			return null;
		}

		// Token: 0x060020B4 RID: 8372 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60020B4")]
		[Address(RVA = "0xAC1560", Offset = "0xAC0960", VA = "0x10AC1560")]
		private static X509CertificateImpl ImportCore(byte[] rawData)
		{
			return null;
		}

		// Token: 0x060020B5 RID: 8373 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60020B5")]
		[Address(RVA = "0xAC1A50", Offset = "0xAC0E50", VA = "0x10AC1A50")]
		public static X509CertificateImpl Import(byte[] rawData, string password, X509KeyStorageFlags keyStorageFlags)
		{
			return null;
		}

		// Token: 0x060020B6 RID: 8374 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60020B6")]
		[Address(RVA = "0xAC1F10", Offset = "0xAC1310", VA = "0x10AC1F10")]
		public static string ToHexString(byte[] data)
		{
			return null;
		}

		// Token: 0x0400127F RID: 4735
		[Token(Token = "0x400127F")]
		private static INativeCertificateHelper nativeHelper;
	}
}
