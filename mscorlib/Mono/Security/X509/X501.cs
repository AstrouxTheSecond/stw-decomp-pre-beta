using System;
using System.Text;
using Cpp2IlInjected;

namespace Mono.Security.X509
{
	// Token: 0x02000037 RID: 55
	[Token(Token = "0x2000037")]
	internal sealed class X501
	{
		// Token: 0x0600012C RID: 300 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600012C")]
		[Address(RVA = "0x933800", Offset = "0x932C00", VA = "0x10933800")]
		public static string ToString(ASN1 seq)
		{
			return null;
		}

		// Token: 0x0600012D RID: 301 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600012D")]
		[Address(RVA = "0x933690", Offset = "0x932A90", VA = "0x10933690")]
		public static string ToString(ASN1 seq, bool reversed, string separator, bool quotes)
		{
			return null;
		}

		// Token: 0x0600012E RID: 302 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600012E")]
		[Address(RVA = "0x932F80", Offset = "0x932380", VA = "0x10932F80")]
		private static void AppendEntry(StringBuilder sb, ASN1 entry, bool quotes)
		{
		}

		// Token: 0x0600012F RID: 303 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600012F")]
		[Address(RVA = "0x9338F0", Offset = "0x932CF0", VA = "0x109338F0")]
		static X501()
		{
		}

		// Token: 0x040000D7 RID: 215
		[Token(Token = "0x40000D7")]
		private static byte[] countryName;

		// Token: 0x040000D8 RID: 216
		[Token(Token = "0x40000D8")]
		private static byte[] organizationName;

		// Token: 0x040000D9 RID: 217
		[Token(Token = "0x40000D9")]
		private static byte[] organizationalUnitName;

		// Token: 0x040000DA RID: 218
		[Token(Token = "0x40000DA")]
		private static byte[] commonName;

		// Token: 0x040000DB RID: 219
		[Token(Token = "0x40000DB")]
		private static byte[] localityName;

		// Token: 0x040000DC RID: 220
		[Token(Token = "0x40000DC")]
		private static byte[] stateOrProvinceName;

		// Token: 0x040000DD RID: 221
		[Token(Token = "0x40000DD")]
		private static byte[] streetAddress;

		// Token: 0x040000DE RID: 222
		[Token(Token = "0x40000DE")]
		private static byte[] domainComponent;

		// Token: 0x040000DF RID: 223
		[Token(Token = "0x40000DF")]
		private static byte[] userid;

		// Token: 0x040000E0 RID: 224
		[Token(Token = "0x40000E0")]
		private static byte[] email;

		// Token: 0x040000E1 RID: 225
		[Token(Token = "0x40000E1")]
		private static byte[] dnQualifier;

		// Token: 0x040000E2 RID: 226
		[Token(Token = "0x40000E2")]
		private static byte[] title;

		// Token: 0x040000E3 RID: 227
		[Token(Token = "0x40000E3")]
		private static byte[] surname;

		// Token: 0x040000E4 RID: 228
		[Token(Token = "0x40000E4")]
		private static byte[] givenName;

		// Token: 0x040000E5 RID: 229
		[Token(Token = "0x40000E5")]
		private static byte[] initial;
	}
}
