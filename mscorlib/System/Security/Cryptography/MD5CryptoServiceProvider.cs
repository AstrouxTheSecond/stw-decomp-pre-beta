using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography
{
	/// <summary>Computes the <see cref="T:System.Security.Cryptography.MD5" /> hash value for the input data using the implementation provided by the cryptographic service provider (CSP). This class cannot be inherited.</summary>
	// Token: 0x020003DA RID: 986
	[Token(Token = "0x20003DA")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public sealed class MD5CryptoServiceProvider : MD5
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.MD5CryptoServiceProvider" /> class.</summary>
		/// <exception cref="T:System.InvalidOperationException">A FIPS-compliant algorithm policy is not being used.</exception>
		// Token: 0x06002042 RID: 8258 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002042")]
		[Address(RVA = "0x9CCC60", Offset = "0x9CC060", VA = "0x109CCC60")]
		public MD5CryptoServiceProvider()
		{
		}

		// Token: 0x06002043 RID: 8259 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002043")]
		[Address(RVA = "0x9CB620", Offset = "0x9CAA20", VA = "0x109CB620", Slot = "1")]
		protected override void Finalize()
		{
		}

		// Token: 0x06002044 RID: 8260 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002044")]
		[Address(RVA = "0x9CB5A0", Offset = "0x9CA9A0", VA = "0x109CB5A0", Slot = "15")]
		protected override void Dispose(bool disposing)
		{
		}

		// Token: 0x06002045 RID: 8261 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002045")]
		[Address(RVA = "0x9CB6D0", Offset = "0x9CAAD0", VA = "0x109CB6D0", Slot = "17")]
		protected override void HashCore(byte[] rgb, int ibStart, int cbSize)
		{
		}

		// Token: 0x06002046 RID: 8262 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002046")]
		[Address(RVA = "0x9CB7B0", Offset = "0x9CABB0", VA = "0x109CB7B0", Slot = "18")]
		protected override byte[] HashFinal()
		{
			return null;
		}

		/// <summary>Initializes an instance of <see cref="T:System.Security.Cryptography.MD5CryptoServiceProvider" />.</summary>
		// Token: 0x06002047 RID: 8263 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002047")]
		[Address(RVA = "0x9CB860", Offset = "0x9CAC60", VA = "0x109CB860", Slot = "16")]
		public override void Initialize()
		{
		}

		// Token: 0x06002048 RID: 8264 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002048")]
		[Address(RVA = "0x9CB910", Offset = "0x9CAD10", VA = "0x109CB910")]
		private void ProcessBlock(byte[] inputBuffer, int inputOffset)
		{
		}

		// Token: 0x06002049 RID: 8265 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002049")]
		[Address(RVA = "0x9CC9F0", Offset = "0x9CBDF0", VA = "0x109CC9F0")]
		private void ProcessFinalBlock(byte[] inputBuffer, int inputOffset, int inputCount)
		{
		}

		// Token: 0x0600204A RID: 8266 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600204A")]
		[Address(RVA = "0x9CB490", Offset = "0x9CA890", VA = "0x109CB490")]
		internal void AddLength(ulong length, byte[] buffer, int position)
		{
		}

		// Token: 0x0600204B RID: 8267 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600204B")]
		[Address(RVA = "0x9CCC10", Offset = "0x9CC010", VA = "0x109CCC10")]
		static MD5CryptoServiceProvider()
		{
		}

		// Token: 0x04001249 RID: 4681
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4001249")]
		private uint[] _H;

		// Token: 0x0400124A RID: 4682
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400124A")]
		private uint[] buff;

		// Token: 0x0400124B RID: 4683
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400124B")]
		private ulong count;

		// Token: 0x0400124C RID: 4684
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400124C")]
		private byte[] _ProcessingBuffer;

		// Token: 0x0400124D RID: 4685
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x400124D")]
		private int _ProcessingBufferCount;

		// Token: 0x0400124E RID: 4686
		[Token(Token = "0x400124E")]
		private static readonly uint[] K;
	}
}
