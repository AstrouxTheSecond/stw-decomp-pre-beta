using System;
using Cpp2IlInjected;

namespace Mono.Security.Cryptography
{
	// Token: 0x02000041 RID: 65
	[Token(Token = "0x2000041")]
	internal class MD2Managed : MD2
	{
		// Token: 0x06000188 RID: 392 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000188")]
		[Address(RVA = "0x926970", Offset = "0x925D70", VA = "0x10926970")]
		private byte[] Padding(int nLength)
		{
			return null;
		}

		// Token: 0x06000189 RID: 393 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000189")]
		[Address(RVA = "0x926A40", Offset = "0x925E40", VA = "0x10926A40")]
		public MD2Managed()
		{
		}

		// Token: 0x0600018A RID: 394 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600018A")]
		[Address(RVA = "0x926730", Offset = "0x925B30", VA = "0x10926730", Slot = "16")]
		public override void Initialize()
		{
		}

		// Token: 0x0600018B RID: 395 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600018B")]
		[Address(RVA = "0x926560", Offset = "0x925960", VA = "0x10926560", Slot = "17")]
		protected override void HashCore(byte[] array, int ibStart, int cbSize)
		{
		}

		// Token: 0x0600018C RID: 396 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600018C")]
		[Address(RVA = "0x926610", Offset = "0x925A10", VA = "0x10926610", Slot = "18")]
		protected override byte[] HashFinal()
		{
			return null;
		}

		// Token: 0x0600018D RID: 397 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600018D")]
		[Address(RVA = "0x926780", Offset = "0x925B80", VA = "0x10926780")]
		private void MD2Transform(byte[] state, byte[] checksum, byte[] block, int index)
		{
		}

		// Token: 0x0600018E RID: 398 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600018E")]
		[Address(RVA = "0x9269F0", Offset = "0x925DF0", VA = "0x109269F0")]
		static MD2Managed()
		{
		}

		// Token: 0x04000110 RID: 272
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000110")]
		private byte[] state;

		// Token: 0x04000111 RID: 273
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000111")]
		private byte[] checksum;

		// Token: 0x04000112 RID: 274
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000112")]
		private byte[] buffer;

		// Token: 0x04000113 RID: 275
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000113")]
		private int count;

		// Token: 0x04000114 RID: 276
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000114")]
		private byte[] x;

		// Token: 0x04000115 RID: 277
		[Token(Token = "0x4000115")]
		private static readonly byte[] PI_SUBST;
	}
}
