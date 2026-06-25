using System;
using System.Security.Cryptography;
using Cpp2IlInjected;

namespace Mono.Security.Cryptography
{
	// Token: 0x0200003D RID: 61
	[Token(Token = "0x200003D")]
	internal class ARC4Managed : RC4, ICryptoTransform, IDisposable
	{
		// Token: 0x06000156 RID: 342 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000156")]
		[Address(RVA = "0x91FDE0", Offset = "0x91F1E0", VA = "0x1091FDE0")]
		public ARC4Managed()
		{
		}

		// Token: 0x06000157 RID: 343 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000157")]
		[Address(RVA = "0x91F8B0", Offset = "0x91ECB0", VA = "0x1091F8B0", Slot = "1")]
		protected override void Finalize()
		{
		}

		// Token: 0x06000158 RID: 344 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000158")]
		[Address(RVA = "0x91F800", Offset = "0x91EC00", VA = "0x1091F800", Slot = "5")]
		protected override void Dispose(bool disposing)
		{
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000159 RID: 345 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x0600015A RID: 346 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000035")]
		public override byte[] Key
		{
			[Token(Token = "0x6000159")]
			[Address(RVA = "0x91FEC0", Offset = "0x91F2C0", VA = "0x1091FEC0", Slot = "11")]
			get
			{
				return null;
			}
			[Token(Token = "0x600015A")]
			[Address(RVA = "0x91FF50", Offset = "0x91F350", VA = "0x1091FF50", Slot = "12")]
			set
			{
			}
		}

		// Token: 0x0600015B RID: 347 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600015B")]
		[Address(RVA = "0x91F7D0", Offset = "0x91EBD0", VA = "0x1091F7D0", Slot = "21")]
		public override ICryptoTransform CreateEncryptor(byte[] rgbKey, byte[] rgvIV)
		{
			return null;
		}

		// Token: 0x0600015C RID: 348 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600015C")]
		[Address(RVA = "0x91F790", Offset = "0x91EB90", VA = "0x1091F790", Slot = "23")]
		public override ICryptoTransform CreateDecryptor(byte[] rgbKey, byte[] rgvIV)
		{
			return null;
		}

		// Token: 0x0600015D RID: 349 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600015D")]
		[Address(RVA = "0x91F960", Offset = "0x91ED60", VA = "0x1091F960", Slot = "25")]
		public override void GenerateIV()
		{
		}

		// Token: 0x0600015E RID: 350 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600015E")]
		[Address(RVA = "0x91F9B0", Offset = "0x91EDB0", VA = "0x1091F9B0", Slot = "24")]
		public override void GenerateKey()
		{
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x0600015F RID: 351 RVA: 0x00002A60 File Offset: 0x00000C60
		[Token(Token = "0x17000036")]
		public bool CanTransformMultipleBlocks
		{
			[Token(Token = "0x600015F")]
			[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "28")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000160 RID: 352 RVA: 0x00002A78 File Offset: 0x00000C78
		[Token(Token = "0x17000037")]
		public int InputBlockSize
		{
			[Token(Token = "0x6000160")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "26")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000161 RID: 353 RVA: 0x00002A90 File Offset: 0x00000C90
		[Token(Token = "0x17000038")]
		public int OutputBlockSize
		{
			[Token(Token = "0x6000161")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "27")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000162 RID: 354 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000162")]
		[Address(RVA = "0x91FBA0", Offset = "0x91EFA0", VA = "0x1091FBA0")]
		private void KeySetup(byte[] key)
		{
		}

		// Token: 0x06000163 RID: 355 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000163")]
		[Address(RVA = "0x91F690", Offset = "0x91EA90", VA = "0x1091F690")]
		private void CheckInput(byte[] inputBuffer, int inputOffset, int inputCount)
		{
		}

		// Token: 0x06000164 RID: 356 RVA: 0x00002AA8 File Offset: 0x00000CA8
		[Token(Token = "0x6000164")]
		[Address(RVA = "0x91FC60", Offset = "0x91F060", VA = "0x1091FC60", Slot = "29")]
		public int TransformBlock(byte[] inputBuffer, int inputOffset, int inputCount, byte[] outputBuffer, int outputOffset)
		{
			return 0;
		}

		// Token: 0x06000165 RID: 357 RVA: 0x00002AC0 File Offset: 0x00000CC0
		[Token(Token = "0x6000165")]
		[Address(RVA = "0x91FA60", Offset = "0x91EE60", VA = "0x1091FA60")]
		private int InternalTransformBlock(byte[] inputBuffer, int inputOffset, int inputCount, byte[] outputBuffer, int outputOffset)
		{
			return 0;
		}

		// Token: 0x06000166 RID: 358 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000166")]
		[Address(RVA = "0x91FD70", Offset = "0x91F170", VA = "0x1091FD70", Slot = "30")]
		public byte[] TransformFinalBlock(byte[] inputBuffer, int inputOffset, int inputCount)
		{
			return null;
		}

		// Token: 0x04000101 RID: 257
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000101")]
		private byte[] key;

		// Token: 0x04000102 RID: 258
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000102")]
		private byte[] state;

		// Token: 0x04000103 RID: 259
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000103")]
		private byte x;

		// Token: 0x04000104 RID: 260
		[FieldOffset(Offset = "0x35")]
		[Token(Token = "0x4000104")]
		private byte y;

		// Token: 0x04000105 RID: 261
		[FieldOffset(Offset = "0x36")]
		[Token(Token = "0x4000105")]
		private bool m_disposed;
	}
}
