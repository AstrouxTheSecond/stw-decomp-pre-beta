using System;
using Cpp2IlInjected;

namespace Mono.Security.X509
{
	// Token: 0x02000034 RID: 52
	[Token(Token = "0x2000034")]
	internal class SafeBag
	{
		// Token: 0x06000100 RID: 256 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000100")]
		[Address(RVA = "0x1DD030", Offset = "0x1DC430", VA = "0x101DD030")]
		public SafeBag(string bagOID, ASN1 asn1)
		{
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000101 RID: 257 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700001D")]
		public string BagOID
		{
			[Token(Token = "0x6000101")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000102 RID: 258 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700001E")]
		public ASN1 ASN1
		{
			[Token(Token = "0x6000102")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
		}

		// Token: 0x040000C3 RID: 195
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000C3")]
		private string _bagOID;

		// Token: 0x040000C4 RID: 196
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40000C4")]
		private ASN1 _asn1;
	}
}
