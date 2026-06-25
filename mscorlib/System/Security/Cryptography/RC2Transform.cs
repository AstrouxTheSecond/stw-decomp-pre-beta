using System;
using Cpp2IlInjected;
using Mono.Security.Cryptography;

namespace System.Security.Cryptography
{
	// Token: 0x020003DB RID: 987
	[Token(Token = "0x20003DB")]
	internal class RC2Transform : SymmetricTransform
	{
		// Token: 0x0600204C RID: 8268 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600204C")]
		[Address(RVA = "0x9CDF70", Offset = "0x9CD370", VA = "0x109CDF70")]
		public RC2Transform(RC2 rc2Algo, bool encryption, byte[] key, byte[] iv)
		{
		}

		// Token: 0x0600204D RID: 8269 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600204D")]
		[Address(RVA = "0x9CD110", Offset = "0x9CC510", VA = "0x109CD110", Slot = "15")]
		protected override void ECB(byte[] input, byte[] output)
		{
		}

		// Token: 0x0600204E RID: 8270 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600204E")]
		[Address(RVA = "0x9CDF20", Offset = "0x9CD320", VA = "0x109CDF20")]
		static RC2Transform()
		{
		}

		// Token: 0x0400124F RID: 4687
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x400124F")]
		private ushort R0;

		// Token: 0x04001250 RID: 4688
		[FieldOffset(Offset = "0x36")]
		[Token(Token = "0x4001250")]
		private ushort R1;

		// Token: 0x04001251 RID: 4689
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4001251")]
		private ushort R2;

		// Token: 0x04001252 RID: 4690
		[FieldOffset(Offset = "0x3A")]
		[Token(Token = "0x4001252")]
		private ushort R3;

		// Token: 0x04001253 RID: 4691
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4001253")]
		private ushort[] K;

		// Token: 0x04001254 RID: 4692
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4001254")]
		private int j;

		// Token: 0x04001255 RID: 4693
		[Token(Token = "0x4001255")]
		private static readonly byte[] pitable;
	}
}
