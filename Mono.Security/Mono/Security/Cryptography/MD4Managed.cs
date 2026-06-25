using System;
using Cpp2IlInjected;

namespace Mono.Security.Cryptography
{
	// Token: 0x02000031 RID: 49
	[Token(Token = "0x2000031")]
	public class MD4Managed : MD4
	{
		// Token: 0x06000128 RID: 296 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000128")]
		[Address(RVA = "0xC00320", Offset = "0xBFF720", VA = "0x10C00320")]
		public MD4Managed()
		{
		}

		// Token: 0x06000129 RID: 297 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000129")]
		[Address(RVA = "0x927140", Offset = "0x926540", VA = "0x10927140", Slot = "16")]
		public override void Initialize()
		{
		}

		// Token: 0x0600012A RID: 298 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600012A")]
		[Address(RVA = "0x926E90", Offset = "0x926290", VA = "0x10926E90", Slot = "17")]
		protected override void HashCore(byte[] array, int ibStart, int cbSize)
		{
		}

		// Token: 0x0600012B RID: 299 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600012B")]
		[Address(RVA = "0xC00180", Offset = "0xBFF580", VA = "0x10C00180", Slot = "18")]
		protected override byte[] HashFinal()
		{
			return null;
		}

		// Token: 0x0600012C RID: 300 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600012C")]
		[Address(RVA = "0xC002C0", Offset = "0xBFF6C0", VA = "0x10C002C0")]
		private byte[] Padding(int nLength)
		{
			return null;
		}

		// Token: 0x0600012D RID: 301 RVA: 0x000023D0 File Offset: 0x000005D0
		[Token(Token = "0x600012D")]
		[Address(RVA = "0x926DB0", Offset = "0x9261B0", VA = "0x10926DB0")]
		private uint F(uint x, uint y, uint z)
		{
			return 0U;
		}

		// Token: 0x0600012E RID: 302 RVA: 0x000023E8 File Offset: 0x000005E8
		[Token(Token = "0x600012E")]
		[Address(RVA = "0x926E20", Offset = "0x926220", VA = "0x10926E20")]
		private uint G(uint x, uint y, uint z)
		{
			return 0U;
		}

		// Token: 0x0600012F RID: 303 RVA: 0x00002400 File Offset: 0x00000600
		[Token(Token = "0x600012F")]
		[Address(RVA = "0x926E80", Offset = "0x926280", VA = "0x10926E80")]
		private uint H(uint x, uint y, uint z)
		{
			return 0U;
		}

		// Token: 0x06000130 RID: 304 RVA: 0x00002418 File Offset: 0x00000618
		[Token(Token = "0x6000130")]
		[Address(RVA = "0x927B60", Offset = "0x926F60", VA = "0x10927B60")]
		private uint ROL(uint x, byte n)
		{
			return 0U;
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000131")]
		[Address(RVA = "0x926D70", Offset = "0x926170", VA = "0x10926D70")]
		private void FF(ref uint a, uint b, uint c, uint d, uint x, byte s)
		{
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000132")]
		[Address(RVA = "0x926DD0", Offset = "0x9261D0", VA = "0x10926DD0")]
		private void GG(ref uint a, uint b, uint c, uint d, uint x, byte s)
		{
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000133")]
		[Address(RVA = "0x926E40", Offset = "0x926240", VA = "0x10926E40")]
		private void HH(ref uint a, uint b, uint c, uint d, uint x, byte s)
		{
		}

		// Token: 0x06000134 RID: 308 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000134")]
		[Address(RVA = "0x926C90", Offset = "0x926090", VA = "0x10926C90")]
		private void Encode(byte[] output, uint[] input)
		{
		}

		// Token: 0x06000135 RID: 309 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000135")]
		[Address(RVA = "0x926BB0", Offset = "0x925FB0", VA = "0x10926BB0")]
		private void Decode(uint[] output, byte[] input, int index)
		{
		}

		// Token: 0x06000136 RID: 310 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000136")]
		[Address(RVA = "0x927250", Offset = "0x926650", VA = "0x10927250")]
		private void MD4Transform(uint[] state, byte[] block, int index)
		{
		}

		// Token: 0x040001CF RID: 463
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40001CF")]
		private uint[] state;

		// Token: 0x040001D0 RID: 464
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40001D0")]
		private byte[] buffer;

		// Token: 0x040001D1 RID: 465
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40001D1")]
		private uint[] count;

		// Token: 0x040001D2 RID: 466
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40001D2")]
		private uint[] x;

		// Token: 0x040001D3 RID: 467
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40001D3")]
		private byte[] digest;
	}
}
