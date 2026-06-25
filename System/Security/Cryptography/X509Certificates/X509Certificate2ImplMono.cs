using System;
using System.Text;
using Cpp2IlInjected;
using Mono.Security.X509;

namespace System.Security.Cryptography.X509Certificates
{
	// Token: 0x02000146 RID: 326
	[Token(Token = "0x2000146")]
	internal class X509Certificate2ImplMono : X509Certificate2Impl
	{
		// Token: 0x1700011B RID: 283
		// (get) Token: 0x060006EB RID: 1771 RVA: 0x00004848 File Offset: 0x00002A48
		[Token(Token = "0x1700011B")]
		public override bool IsValid
		{
			[Token(Token = "0x60006EB")]
			[Address(RVA = "0x394040", Offset = "0x393440", VA = "0x10394040", Slot = "5")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060006EC RID: 1772 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006EC")]
		[Address(RVA = "0x3A4E20", Offset = "0x3A4220", VA = "0x103A4E20")]
		private X509Certificate2ImplMono(X509Certificate cert)
		{
		}

		// Token: 0x060006ED RID: 1773 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006ED")]
		[Address(RVA = "0x55BB30", Offset = "0x55AF30", VA = "0x1055BB30")]
		private X509Certificate2ImplMono(X509Certificate2ImplMono other)
		{
		}

		// Token: 0x060006EE RID: 1774 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006EE")]
		[Address(RVA = "0x55A990", Offset = "0x559D90", VA = "0x1055A990", Slot = "6")]
		public override X509CertificateImpl Clone()
		{
			return null;
		}

		// Token: 0x060006EF RID: 1775 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006EF")]
		[Address(RVA = "0x55AA80", Offset = "0x559E80", VA = "0x1055AA80", Slot = "7")]
		public override string GetIssuerName(bool legacyV1Mode)
		{
			return null;
		}

		// Token: 0x060006F0 RID: 1776 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006F0")]
		[Address(RVA = "0x55ABA0", Offset = "0x559FA0", VA = "0x1055ABA0", Slot = "8")]
		public override string GetSubjectName(bool legacyV1Mode)
		{
			return null;
		}

		// Token: 0x060006F1 RID: 1777 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006F1")]
		[Address(RVA = "0x55AB20", Offset = "0x559F20", VA = "0x1055AB20", Slot = "9")]
		public override byte[] GetRawCertData()
		{
			return null;
		}

		// Token: 0x060006F2 RID: 1778 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006F2")]
		[Address(RVA = "0x55AA20", Offset = "0x559E20", VA = "0x1055AA20", Slot = "12")]
		protected override byte[] GetCertHash(bool lazy)
		{
			return null;
		}

		// Token: 0x060006F3 RID: 1779 RVA: 0x00004860 File Offset: 0x00002A60
		[Token(Token = "0x60006F3")]
		[Address(RVA = "0x55AC40", Offset = "0x55A040", VA = "0x1055AC40", Slot = "10")]
		public override DateTime GetValidFrom()
		{
			return default(DateTime);
		}

		// Token: 0x060006F4 RID: 1780 RVA: 0x00004878 File Offset: 0x00002A78
		[Token(Token = "0x60006F4")]
		[Address(RVA = "0x55AC80", Offset = "0x55A080", VA = "0x1055AC80", Slot = "11")]
		public override DateTime GetValidUntil()
		{
			return default(DateTime);
		}

		// Token: 0x060006F5 RID: 1781 RVA: 0x00004890 File Offset: 0x00002A90
		[Token(Token = "0x60006F5")]
		[Address(RVA = "0x55AA10", Offset = "0x559E10", VA = "0x1055AA10", Slot = "13")]
		public override bool Equals(X509CertificateImpl other, out bool result)
		{
			return default(bool);
		}

		// Token: 0x060006F6 RID: 1782 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006F6")]
		[Address(RVA = "0x55AB60", Offset = "0x559F60", VA = "0x1055AB60", Slot = "14")]
		public override byte[] GetSerialNumber()
		{
			return null;
		}

		// Token: 0x060006F7 RID: 1783 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006F7")]
		[Address(RVA = "0x55BB10", Offset = "0x55AF10", VA = "0x1055BB10")]
		public X509Certificate2ImplMono()
		{
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x060006F8 RID: 1784 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700011C")]
		public override AsymmetricAlgorithm PrivateKey
		{
			[Token(Token = "0x60006F8")]
			[Address(RVA = "0x55BB70", Offset = "0x55AF70", VA = "0x1055BB70", Slot = "17")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x060006F9 RID: 1785 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700011D")]
		public override PublicKey PublicKey
		{
			[Token(Token = "0x60006F9")]
			[Address(RVA = "0x55BE60", Offset = "0x55B260", VA = "0x1055BE60", Slot = "18")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x060006FA RID: 1786 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700011E")]
		public override Oid SignatureAlgorithm
		{
			[Token(Token = "0x60006FA")]
			[Address(RVA = "0x55BFD0", Offset = "0x55B3D0", VA = "0x1055BFD0", Slot = "19")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x060006FB RID: 1787 RVA: 0x000048A8 File Offset: 0x00002AA8
		[Token(Token = "0x1700011F")]
		public override int Version
		{
			[Token(Token = "0x60006FB")]
			[Address(RVA = "0x55C0B0", Offset = "0x55B4B0", VA = "0x1055C0B0", Slot = "20")]
			get
			{
				return 0;
			}
		}

		// Token: 0x060006FC RID: 1788 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006FC")]
		[Address(RVA = "0x55ACC0", Offset = "0x55A0C0", VA = "0x1055ACC0")]
		private X509Certificate ImportPkcs12(byte[] rawData, string password)
		{
			return null;
		}

		// Token: 0x060006FD RID: 1789 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006FD")]
		[Address(RVA = "0x55B280", Offset = "0x55A680", VA = "0x1055B280", Slot = "22")]
		[MonoTODO]
		public override void Import(byte[] rawData, string password, X509KeyStorageFlags keyStorageFlags)
		{
		}

		// Token: 0x060006FE RID: 1790 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006FE")]
		[Address(RVA = "0x55B460", Offset = "0x55A860", VA = "0x1055B460", Slot = "23")]
		public override void Reset()
		{
		}

		// Token: 0x060006FF RID: 1791 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006FF")]
		[Address(RVA = "0x55BA00", Offset = "0x55AE00", VA = "0x1055BA00", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x06000700 RID: 1792 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000700")]
		[Address(RVA = "0x55B4C0", Offset = "0x55A8C0", VA = "0x1055B4C0", Slot = "15")]
		public override string ToString(bool verbose)
		{
			return null;
		}

		// Token: 0x06000701 RID: 1793 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000701")]
		[Address(RVA = "0x55A8F0", Offset = "0x559CF0", VA = "0x1055A8F0")]
		private static void AppendBuffer(StringBuilder sb, byte[] buffer)
		{
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06000702 RID: 1794 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000120")]
		internal override X509CertificateImplCollection IntermediateCertificates
		{
			[Token(Token = "0x6000702")]
			[Address(RVA = "0x1A90D0", Offset = "0x1A84D0", VA = "0x101A90D0", Slot = "21")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000703 RID: 1795 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000703")]
		[Address(RVA = "0x55BA50", Offset = "0x55AE50", VA = "0x1055BA50")]
		static X509Certificate2ImplMono()
		{
		}

		// Token: 0x04000498 RID: 1176
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000498")]
		private bool _archived;

		// Token: 0x04000499 RID: 1177
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000499")]
		private X509ExtensionCollection _extensions;

		// Token: 0x0400049A RID: 1178
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400049A")]
		private PublicKey _publicKey;

		// Token: 0x0400049B RID: 1179
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400049B")]
		private X500DistinguishedName issuer_name;

		// Token: 0x0400049C RID: 1180
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400049C")]
		private X500DistinguishedName subject_name;

		// Token: 0x0400049D RID: 1181
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400049D")]
		private Oid signature_algorithm;

		// Token: 0x0400049E RID: 1182
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400049E")]
		private X509CertificateImplCollection intermediateCerts;

		// Token: 0x0400049F RID: 1183
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400049F")]
		private X509Certificate _cert;

		// Token: 0x040004A0 RID: 1184
		[Token(Token = "0x40004A0")]
		private static string empty_error;

		// Token: 0x040004A1 RID: 1185
		[Token(Token = "0x40004A1")]
		private static byte[] commonName;

		// Token: 0x040004A2 RID: 1186
		[Token(Token = "0x40004A2")]
		private static byte[] email;

		// Token: 0x040004A3 RID: 1187
		[Token(Token = "0x40004A3")]
		private static byte[] signedData;
	}
}
