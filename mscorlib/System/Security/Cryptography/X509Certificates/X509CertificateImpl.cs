using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography.X509Certificates
{
	// Token: 0x020003E6 RID: 998
	[Token(Token = "0x20003E6")]
	internal abstract class X509CertificateImpl : IDisposable
	{
		// Token: 0x17000469 RID: 1129
		// (get) Token: 0x0600208A RID: 8330
		[Token(Token = "0x17000469")]
		public abstract bool IsValid { [Token(Token = "0x600208A")] [Address(Slot = "5")] get; }

		// Token: 0x0600208B RID: 8331 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600208B")]
		[Address(RVA = "0xAC07E0", Offset = "0xABFBE0", VA = "0x10AC07E0")]
		protected void ThrowIfContextInvalid()
		{
		}

		// Token: 0x0600208C RID: 8332
		[Token(Token = "0x600208C")]
		[Address(Slot = "6")]
		public abstract X509CertificateImpl Clone();

		// Token: 0x0600208D RID: 8333
		[Token(Token = "0x600208D")]
		[Address(Slot = "7")]
		public abstract string GetIssuerName(bool legacyV1Mode);

		// Token: 0x0600208E RID: 8334
		[Token(Token = "0x600208E")]
		[Address(Slot = "8")]
		public abstract string GetSubjectName(bool legacyV1Mode);

		// Token: 0x0600208F RID: 8335
		[Token(Token = "0x600208F")]
		[Address(Slot = "9")]
		public abstract byte[] GetRawCertData();

		// Token: 0x06002090 RID: 8336
		[Token(Token = "0x6002090")]
		[Address(Slot = "10")]
		public abstract DateTime GetValidFrom();

		// Token: 0x06002091 RID: 8337
		[Token(Token = "0x6002091")]
		[Address(Slot = "11")]
		public abstract DateTime GetValidUntil();

		// Token: 0x06002092 RID: 8338 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002092")]
		[Address(RVA = "0xAC0690", Offset = "0xABFA90", VA = "0x10AC0690")]
		public byte[] GetCertHash()
		{
			return null;
		}

		// Token: 0x06002093 RID: 8339
		[Token(Token = "0x6002093")]
		[Address(Slot = "12")]
		protected abstract byte[] GetCertHash(bool lazy);

		// Token: 0x06002094 RID: 8340 RVA: 0x00013FF8 File Offset: 0x000121F8
		[Token(Token = "0x6002094")]
		[Address(RVA = "0xAC0710", Offset = "0xABFB10", VA = "0x10AC0710", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x06002095 RID: 8341
		[Token(Token = "0x6002095")]
		[Address(Slot = "13")]
		public abstract bool Equals(X509CertificateImpl other, out bool result);

		// Token: 0x06002096 RID: 8342
		[Token(Token = "0x6002096")]
		[Address(Slot = "14")]
		public abstract byte[] GetSerialNumber();

		// Token: 0x06002097 RID: 8343
		[Token(Token = "0x6002097")]
		[Address(Slot = "15")]
		public abstract string ToString(bool full);

		// Token: 0x06002098 RID: 8344 RVA: 0x00014010 File Offset: 0x00012210
		[Token(Token = "0x6002098")]
		[Address(RVA = "0xAC0530", Offset = "0xABF930", VA = "0x10AC0530", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x06002099 RID: 8345 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002099")]
		[Address(RVA = "0xAC04C0", Offset = "0xABF8C0", VA = "0x10AC04C0", Slot = "4")]
		public void Dispose()
		{
		}

		// Token: 0x0600209A RID: 8346 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600209A")]
		[Address(RVA = "0x3D7DB0", Offset = "0x3D71B0", VA = "0x103D7DB0", Slot = "16")]
		protected virtual void Dispose(bool disposing)
		{
		}

		// Token: 0x0600209B RID: 8347 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600209B")]
		[Address(RVA = "0x609A30", Offset = "0x608E30", VA = "0x10609A30", Slot = "1")]
		protected override void Finalize()
		{
		}

		// Token: 0x0600209C RID: 8348 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600209C")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		protected X509CertificateImpl()
		{
		}

		// Token: 0x0400127D RID: 4733
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400127D")]
		private byte[] cachedCertificateHash;
	}
}
