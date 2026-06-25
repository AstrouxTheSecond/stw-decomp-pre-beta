using System;
using Cpp2IlInjected;

namespace Mono.Security
{
	// Token: 0x02000004 RID: 4
	[Token(Token = "0x2000004")]
	public static class ASN1Convert
	{
		// Token: 0x06000013 RID: 19 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000013")]
		[Address(RVA = "0xBF7490", Offset = "0xBF6890", VA = "0x10BF7490")]
		public static ASN1 FromInt32(int value)
		{
			return null;
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000014")]
		[Address(RVA = "0xBF7680", Offset = "0xBF6A80", VA = "0x10BF7680")]
		public static ASN1 FromOid(string oid)
		{
			return null;
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000015")]
		[Address(RVA = "0xBF7700", Offset = "0xBF6B00", VA = "0x10BF7700")]
		public static ASN1 FromUnsignedBigInteger(byte[] big)
		{
			return null;
		}

		// Token: 0x06000016 RID: 22 RVA: 0x000020D0 File Offset: 0x000002D0
		[Token(Token = "0x6000016")]
		[Address(RVA = "0xBF7C60", Offset = "0xBF7060", VA = "0x10BF7C60")]
		public static int ToInt32(ASN1 asn1)
		{
			return 0;
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000017")]
		[Address(RVA = "0xBF7D50", Offset = "0xBF7150", VA = "0x10BF7D50")]
		public static string ToOid(ASN1 asn1)
		{
			return null;
		}

		// Token: 0x06000018 RID: 24 RVA: 0x000020E8 File Offset: 0x000002E8
		[Token(Token = "0x6000018")]
		[Address(RVA = "0xBF77C0", Offset = "0xBF6BC0", VA = "0x10BF77C0")]
		public static DateTime ToDateTime(ASN1 time)
		{
			return default(DateTime);
		}
	}
}
