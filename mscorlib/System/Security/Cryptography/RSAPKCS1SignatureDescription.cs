using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography
{
	// Token: 0x020003CD RID: 973
	[Token(Token = "0x20003CD")]
	internal abstract class RSAPKCS1SignatureDescription : SignatureDescription
	{
		// Token: 0x06001FEC RID: 8172 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001FEC")]
		[Address(RVA = "0xAAF230", Offset = "0xAAE630", VA = "0x10AAF230")]
		protected RSAPKCS1SignatureDescription(string hashAlgorithm, string digestAlgorithm)
		{
		}

		// Token: 0x04001228 RID: 4648
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4001228")]
		private string _hashAlgorithm;
	}
}
