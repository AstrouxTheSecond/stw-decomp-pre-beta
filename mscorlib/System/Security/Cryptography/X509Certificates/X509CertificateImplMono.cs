using System;
using Cpp2IlInjected;
using Mono.Security.X509;

namespace System.Security.Cryptography.X509Certificates
{
	// Token: 0x020003E7 RID: 999
	[Token(Token = "0x20003E7")]
	internal sealed class X509CertificateImplMono : X509CertificateImpl
	{
		// Token: 0x0600209D RID: 8349 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600209D")]
		[Address(RVA = "0x2B2780", Offset = "0x2B1B80", VA = "0x102B2780")]
		public X509CertificateImplMono(X509Certificate x509)
		{
		}

		// Token: 0x1700046A RID: 1130
		// (get) Token: 0x0600209E RID: 8350 RVA: 0x00014028 File Offset: 0x00012228
		[Token(Token = "0x1700046A")]
		public override bool IsValid
		{
			[Token(Token = "0x600209E")]
			[Address(RVA = "0xA36640", Offset = "0xA35A40", VA = "0x10A36640", Slot = "5")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x0600209F RID: 8351 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600209F")]
		[Address(RVA = "0xABFD30", Offset = "0xABF130", VA = "0x10ABFD30", Slot = "6")]
		public override X509CertificateImpl Clone()
		{
			return null;
		}

		// Token: 0x060020A0 RID: 8352 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60020A0")]
		[Address(RVA = "0xABFF30", Offset = "0xABF330", VA = "0x10ABFF30", Slot = "7")]
		public override string GetIssuerName(bool legacyV1Mode)
		{
			return null;
		}

		// Token: 0x060020A1 RID: 8353 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60020A1")]
		[Address(RVA = "0xAC0110", Offset = "0xABF510", VA = "0x10AC0110", Slot = "8")]
		public override string GetSubjectName(bool legacyV1Mode)
		{
			return null;
		}

		// Token: 0x060020A2 RID: 8354 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60020A2")]
		[Address(RVA = "0xAC0010", Offset = "0xABF410", VA = "0x10AC0010", Slot = "9")]
		public override byte[] GetRawCertData()
		{
			return null;
		}

		// Token: 0x060020A3 RID: 8355 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60020A3")]
		[Address(RVA = "0xABFDD0", Offset = "0xABF1D0", VA = "0x10ABFDD0", Slot = "12")]
		protected override byte[] GetCertHash(bool lazy)
		{
			return null;
		}

		// Token: 0x060020A4 RID: 8356 RVA: 0x00014040 File Offset: 0x00012240
		[Token(Token = "0x60020A4")]
		[Address(RVA = "0xAC01F0", Offset = "0xABF5F0", VA = "0x10AC01F0", Slot = "10")]
		public override DateTime GetValidFrom()
		{
			return default(DateTime);
		}

		// Token: 0x060020A5 RID: 8357 RVA: 0x00014058 File Offset: 0x00012258
		[Token(Token = "0x60020A5")]
		[Address(RVA = "0xAC0270", Offset = "0xABF670", VA = "0x10AC0270", Slot = "11")]
		public override DateTime GetValidUntil()
		{
			return default(DateTime);
		}

		// Token: 0x060020A6 RID: 8358 RVA: 0x00014070 File Offset: 0x00012270
		[Token(Token = "0x60020A6")]
		[Address(RVA = "0x55AA10", Offset = "0x559E10", VA = "0x1055AA10", Slot = "13")]
		public override bool Equals(X509CertificateImpl other, out bool result)
		{
			return default(bool);
		}

		// Token: 0x060020A7 RID: 8359 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60020A7")]
		[Address(RVA = "0xAC0090", Offset = "0xABF490", VA = "0x10AC0090", Slot = "14")]
		public override byte[] GetSerialNumber()
		{
			return null;
		}

		// Token: 0x060020A8 RID: 8360 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60020A8")]
		[Address(RVA = "0xAC02F0", Offset = "0xABF6F0", VA = "0x10AC02F0", Slot = "15")]
		public override string ToString(bool full)
		{
			return null;
		}

		// Token: 0x060020A9 RID: 8361 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60020A9")]
		[Address(RVA = "0x48C850", Offset = "0x48BC50", VA = "0x1048C850", Slot = "16")]
		protected override void Dispose(bool disposing)
		{
		}

		// Token: 0x0400127E RID: 4734
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400127E")]
		private X509Certificate x509;
	}
}
