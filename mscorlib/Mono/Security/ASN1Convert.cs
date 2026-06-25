using System;
using Cpp2IlInjected;

namespace Mono.Security
{
	// Token: 0x0200002F RID: 47
	[Token(Token = "0x200002F")]
	internal static class ASN1Convert
	{
		// Token: 0x060000E4 RID: 228 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60000E4")]
		[Address(RVA = "0x9200B0", Offset = "0x91F4B0", VA = "0x109200B0")]
		public static ASN1 FromInt32(int value)
		{
			return null;
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60000E5")]
		[Address(RVA = "0x9201C0", Offset = "0x91F5C0", VA = "0x109201C0")]
		public static ASN1 FromOid(string oid)
		{
			return null;
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x000028E0 File Offset: 0x00000AE0
		[Token(Token = "0x60000E6")]
		[Address(RVA = "0x9206E0", Offset = "0x91FAE0", VA = "0x109206E0")]
		public static int ToInt32(ASN1 asn1)
		{
			return 0;
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60000E7")]
		[Address(RVA = "0x9207D0", Offset = "0x91FBD0", VA = "0x109207D0")]
		public static string ToOid(ASN1 asn1)
		{
			return null;
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x000028F8 File Offset: 0x00000AF8
		[Token(Token = "0x60000E8")]
		[Address(RVA = "0x920240", Offset = "0x91F640", VA = "0x10920240")]
		public static DateTime ToDateTime(ASN1 time)
		{
			return default(DateTime);
		}
	}
}
