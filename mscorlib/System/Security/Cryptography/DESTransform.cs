using System;
using Cpp2IlInjected;
using Mono.Security.Cryptography;

namespace System.Security.Cryptography
{
	// Token: 0x020003D8 RID: 984
	[Token(Token = "0x20003D8")]
	internal class DESTransform : SymmetricTransform
	{
		// Token: 0x0600202F RID: 8239 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600202F")]
		[Address(RVA = "0x9C7D40", Offset = "0x9C7140", VA = "0x109C7D40")]
		internal DESTransform(SymmetricAlgorithm symmAlgo, bool encryption, byte[] key, byte[] iv)
		{
		}

		// Token: 0x06002030 RID: 8240 RVA: 0x00013EF0 File Offset: 0x000120F0
		[Token(Token = "0x6002030")]
		[Address(RVA = "0x9C6BC0", Offset = "0x9C5FC0", VA = "0x109C6BC0")]
		private uint CipherFunct(uint r, int n)
		{
			return 0U;
		}

		// Token: 0x06002031 RID: 8241 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002031")]
		[Address(RVA = "0x9C7050", Offset = "0x9C6450", VA = "0x109C7050")]
		internal static void Permutation(byte[] input, byte[] output, uint[] permTab, bool preSwap)
		{
		}

		// Token: 0x06002032 RID: 8242 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002032")]
		[Address(RVA = "0x9C6B20", Offset = "0x9C5F20", VA = "0x109C6B20")]
		private static void BSwap(byte[] byteBuff)
		{
		}

		// Token: 0x06002033 RID: 8243 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002033")]
		[Address(RVA = "0x9C7890", Offset = "0x9C6C90", VA = "0x109C7890")]
		internal void SetKey(byte[] key)
		{
		}

		// Token: 0x06002034 RID: 8244 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002034")]
		[Address(RVA = "0x9C7550", Offset = "0x9C6950", VA = "0x109C7550")]
		public void ProcessBlock(byte[] input, byte[] output)
		{
		}

		// Token: 0x06002035 RID: 8245 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002035")]
		[Address(RVA = "0x9C6ED0", Offset = "0x9C62D0", VA = "0x109C6ED0", Slot = "15")]
		protected override void ECB(byte[] input, byte[] output)
		{
		}

		// Token: 0x06002036 RID: 8246 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002036")]
		[Address(RVA = "0x9C6F60", Offset = "0x9C6360", VA = "0x109C6F60")]
		internal static byte[] GetStrongKey()
		{
			return null;
		}

		// Token: 0x06002037 RID: 8247 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6002037")]
		[Address(RVA = "0x9C7BD0", Offset = "0x9C6FD0", VA = "0x109C7BD0")]
		static DESTransform()
		{
		}

		// Token: 0x04001235 RID: 4661
		[Token(Token = "0x4001235")]
		internal static readonly int KEY_BIT_SIZE;

		// Token: 0x04001236 RID: 4662
		[Token(Token = "0x4001236")]
		internal static readonly int KEY_BYTE_SIZE;

		// Token: 0x04001237 RID: 4663
		[Token(Token = "0x4001237")]
		internal static readonly int BLOCK_BIT_SIZE;

		// Token: 0x04001238 RID: 4664
		[Token(Token = "0x4001238")]
		internal static readonly int BLOCK_BYTE_SIZE;

		// Token: 0x04001239 RID: 4665
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4001239")]
		private byte[] keySchedule;

		// Token: 0x0400123A RID: 4666
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x400123A")]
		private byte[] byteBuff;

		// Token: 0x0400123B RID: 4667
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x400123B")]
		private uint[] dwordBuff;

		// Token: 0x0400123C RID: 4668
		[Token(Token = "0x400123C")]
		private static readonly uint[] spBoxes;

		// Token: 0x0400123D RID: 4669
		[Token(Token = "0x400123D")]
		private static readonly byte[] PC1;

		// Token: 0x0400123E RID: 4670
		[Token(Token = "0x400123E")]
		private static readonly byte[] leftRotTotal;

		// Token: 0x0400123F RID: 4671
		[Token(Token = "0x400123F")]
		private static readonly byte[] PC2;

		// Token: 0x04001240 RID: 4672
		[Token(Token = "0x4001240")]
		internal static readonly uint[] ipTab;

		// Token: 0x04001241 RID: 4673
		[Token(Token = "0x4001241")]
		internal static readonly uint[] fpTab;
	}
}
