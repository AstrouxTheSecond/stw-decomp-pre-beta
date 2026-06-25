using System;
using System.Text;
using Cpp2IlInjected;

namespace Mono.Security.X509
{
	// Token: 0x0200000C RID: 12
	[Token(Token = "0x200000C")]
	public sealed class X501
	{
		// Token: 0x0600005B RID: 91 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600005B")]
		[Address(RVA = "0xC0C590", Offset = "0xC0B990", VA = "0x10C0C590")]
		public static string ToString(ASN1 seq)
		{
			return null;
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600005C")]
		[Address(RVA = "0xC0C6A0", Offset = "0xC0BAA0", VA = "0x10C0C6A0")]
		public static string ToString(ASN1 seq, bool reversed, string separator, bool quotes)
		{
			return null;
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600005D")]
		[Address(RVA = "0xC0BE80", Offset = "0xC0B280", VA = "0x10C0BE80")]
		private static void AppendEntry(StringBuilder sb, ASN1 entry, bool quotes)
		{
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600005E")]
		[Address(RVA = "0xC0C830", Offset = "0xC0BC30", VA = "0x10C0C830")]
		static X501()
		{
		}

		// Token: 0x0400001E RID: 30
		[Token(Token = "0x400001E")]
		private static byte[] countryName;

		// Token: 0x0400001F RID: 31
		[Token(Token = "0x400001F")]
		private static byte[] organizationName;

		// Token: 0x04000020 RID: 32
		[Token(Token = "0x4000020")]
		private static byte[] organizationalUnitName;

		// Token: 0x04000021 RID: 33
		[Token(Token = "0x4000021")]
		private static byte[] commonName;

		// Token: 0x04000022 RID: 34
		[Token(Token = "0x4000022")]
		private static byte[] localityName;

		// Token: 0x04000023 RID: 35
		[Token(Token = "0x4000023")]
		private static byte[] stateOrProvinceName;

		// Token: 0x04000024 RID: 36
		[Token(Token = "0x4000024")]
		private static byte[] streetAddress;

		// Token: 0x04000025 RID: 37
		[Token(Token = "0x4000025")]
		private static byte[] domainComponent;

		// Token: 0x04000026 RID: 38
		[Token(Token = "0x4000026")]
		private static byte[] userid;

		// Token: 0x04000027 RID: 39
		[Token(Token = "0x4000027")]
		private static byte[] email;

		// Token: 0x04000028 RID: 40
		[Token(Token = "0x4000028")]
		private static byte[] dnQualifier;

		// Token: 0x04000029 RID: 41
		[Token(Token = "0x4000029")]
		private static byte[] title;

		// Token: 0x0400002A RID: 42
		[Token(Token = "0x400002A")]
		private static byte[] surname;

		// Token: 0x0400002B RID: 43
		[Token(Token = "0x400002B")]
		private static byte[] givenName;

		// Token: 0x0400002C RID: 44
		[Token(Token = "0x400002C")]
		private static byte[] initial;
	}
}
