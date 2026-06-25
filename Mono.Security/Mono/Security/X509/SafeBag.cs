using System;
using Cpp2IlInjected;

namespace Mono.Security.X509
{
	// Token: 0x02000009 RID: 9
	[Token(Token = "0x2000009")]
	internal class SafeBag
	{
		// Token: 0x0600002F RID: 47 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600002F")]
		[Address(RVA = "0x1DD030", Offset = "0x1DC430", VA = "0x101DD030")]
		public SafeBag(string bagOID, ASN1 asn1)
		{
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000030 RID: 48 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700000B")]
		public string BagOID
		{
			[Token(Token = "0x6000030")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000031 RID: 49 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700000C")]
		public ASN1 ASN1
		{
			[Token(Token = "0x6000031")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
		}

		// Token: 0x0400000A RID: 10
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400000A")]
		private string _bagOID;

		// Token: 0x0400000B RID: 11
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400000B")]
		private ASN1 _asn1;
	}
}
