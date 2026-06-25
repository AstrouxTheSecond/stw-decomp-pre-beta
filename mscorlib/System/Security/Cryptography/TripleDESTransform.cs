using System;
using Cpp2IlInjected;
using Mono.Security.Cryptography;

namespace System.Security.Cryptography
{
	// Token: 0x020003E1 RID: 993
	[Token(Token = "0x20003E1")]
	internal class TripleDESTransform : SymmetricTransform
	{
		// Token: 0x0600206A RID: 8298 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600206A")]
		[Address(RVA = "0xABE820", Offset = "0xABDC20", VA = "0x10ABE820")]
		public TripleDESTransform(TripleDES algo, bool encryption, byte[] key, byte[] iv)
		{
		}

		// Token: 0x0600206B RID: 8299 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600206B")]
		[Address(RVA = "0xABE3F0", Offset = "0xABD7F0", VA = "0x10ABE3F0", Slot = "15")]
		protected override void ECB(byte[] input, byte[] output)
		{
		}

		// Token: 0x0600206C RID: 8300 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600206C")]
		[Address(RVA = "0xABE510", Offset = "0xABD910", VA = "0x10ABE510")]
		internal static byte[] GetStrongKey()
		{
			return null;
		}

		// Token: 0x0400125E RID: 4702
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x400125E")]
		private DESTransform E1;

		// Token: 0x0400125F RID: 4703
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x400125F")]
		private DESTransform D2;

		// Token: 0x04001260 RID: 4704
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4001260")]
		private DESTransform E3;

		// Token: 0x04001261 RID: 4705
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4001261")]
		private DESTransform D1;

		// Token: 0x04001262 RID: 4706
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4001262")]
		private DESTransform E2;

		// Token: 0x04001263 RID: 4707
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4001263")]
		private DESTransform D3;
	}
}
