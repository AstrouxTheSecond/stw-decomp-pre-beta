using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography
{
	// Token: 0x020003DF RID: 991
	[Token(Token = "0x20003DF")]
	internal class SHA1Internal
	{
		// Token: 0x0600205B RID: 8283 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600205B")]
		[Address(RVA = "0xAB3F90", Offset = "0xAB3390", VA = "0x10AB3F90")]
		public SHA1Internal()
		{
		}

		// Token: 0x0600205C RID: 8284 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600205C")]
		[Address(RVA = "0xAB2940", Offset = "0xAB1D40", VA = "0x10AB2940")]
		public void HashCore(byte[] rgb, int ibStart, int cbSize)
		{
		}

		// Token: 0x0600205D RID: 8285 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600205D")]
		[Address(RVA = "0xAB2A20", Offset = "0xAB1E20", VA = "0x10AB2A20")]
		public byte[] HashFinal()
		{
			return null;
		}

		// Token: 0x0600205E RID: 8286 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600205E")]
		[Address(RVA = "0xAB3670", Offset = "0xAB2A70", VA = "0x10AB3670")]
		public void Initialize()
		{
		}

		// Token: 0x0600205F RID: 8287 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600205F")]
		[Address(RVA = "0xAB3740", Offset = "0xAB2B40", VA = "0x10AB3740")]
		private void ProcessBlock(byte[] inputBuffer, uint inputOffset)
		{
		}

		// Token: 0x06002060 RID: 8288 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002060")]
		[Address(RVA = "0xAB2AD0", Offset = "0xAB1ED0", VA = "0x10AB2AD0")]
		private static void InitialiseBuff(uint[] buff, byte[] input, uint inputOffset)
		{
		}

		// Token: 0x06002061 RID: 8289 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002061")]
		[Address(RVA = "0xAB26B0", Offset = "0xAB1AB0", VA = "0x10AB26B0")]
		private static void FillBuff(uint[] buff)
		{
		}

		// Token: 0x06002062 RID: 8290 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002062")]
		[Address(RVA = "0xAB3D50", Offset = "0xAB3150", VA = "0x10AB3D50")]
		private void ProcessFinalBlock(byte[] inputBuffer, int inputOffset, int inputCount)
		{
		}

		// Token: 0x06002063 RID: 8291 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002063")]
		[Address(RVA = "0xAB2590", Offset = "0xAB1990", VA = "0x10AB2590")]
		internal void AddLength(ulong length, byte[] buffer, int position)
		{
		}

		// Token: 0x04001258 RID: 4696
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001258")]
		private uint[] _H;

		// Token: 0x04001259 RID: 4697
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001259")]
		private ulong count;

		// Token: 0x0400125A RID: 4698
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400125A")]
		private byte[] _ProcessingBuffer;

		// Token: 0x0400125B RID: 4699
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400125B")]
		private int _ProcessingBufferCount;

		// Token: 0x0400125C RID: 4700
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400125C")]
		private uint[] buff;
	}
}
