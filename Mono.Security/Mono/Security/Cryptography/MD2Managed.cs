using System;
using Cpp2IlInjected;

namespace Mono.Security.Cryptography
{
	// Token: 0x0200002F RID: 47
	[Token(Token = "0x200002F")]
	public class MD2Managed : MD2
	{
		// Token: 0x0600011F RID: 287 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600011F")]
		[Address(RVA = "0xBFFF60", Offset = "0xBFF360", VA = "0x10BFFF60")]
		private byte[] Padding(int nLength)
		{
			return null;
		}

		// Token: 0x06000120 RID: 288 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000120")]
		[Address(RVA = "0xC00030", Offset = "0xBFF430", VA = "0x10C00030")]
		public MD2Managed()
		{
		}

		// Token: 0x06000121 RID: 289 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000121")]
		[Address(RVA = "0x926730", Offset = "0x925B30", VA = "0x10926730", Slot = "16")]
		public override void Initialize()
		{
		}

		// Token: 0x06000122 RID: 290 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000122")]
		[Address(RVA = "0xBFFBA0", Offset = "0xBFEFA0", VA = "0x10BFFBA0", Slot = "17")]
		protected override void HashCore(byte[] array, int ibStart, int cbSize)
		{
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000123")]
		[Address(RVA = "0xBFFC50", Offset = "0xBFF050", VA = "0x10BFFC50", Slot = "18")]
		protected override byte[] HashFinal()
		{
			return null;
		}

		// Token: 0x06000124 RID: 292 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000124")]
		[Address(RVA = "0xBFFD70", Offset = "0xBFF170", VA = "0x10BFFD70")]
		private void MD2Transform(byte[] state, byte[] checksum, byte[] block, int index)
		{
		}

		// Token: 0x06000125 RID: 293 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000125")]
		[Address(RVA = "0xBFFFE0", Offset = "0xBFF3E0", VA = "0x10BFFFE0")]
		static MD2Managed()
		{
		}

		// Token: 0x040001C9 RID: 457
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40001C9")]
		private byte[] state;

		// Token: 0x040001CA RID: 458
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40001CA")]
		private byte[] checksum;

		// Token: 0x040001CB RID: 459
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40001CB")]
		private byte[] buffer;

		// Token: 0x040001CC RID: 460
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40001CC")]
		private int count;

		// Token: 0x040001CD RID: 461
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40001CD")]
		private byte[] x;

		// Token: 0x040001CE RID: 462
		[Token(Token = "0x40001CE")]
		private static readonly byte[] PI_SUBST;
	}
}
