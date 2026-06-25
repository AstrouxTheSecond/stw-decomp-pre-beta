using System;
using System.Security.Cryptography;
using Cpp2IlInjected;

namespace Mono.Security.Cryptography
{
	// Token: 0x0200004B RID: 75
	[Token(Token = "0x200004B")]
	internal abstract class SymmetricTransform : ICryptoTransform, IDisposable
	{
		// Token: 0x060001C6 RID: 454 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001C6")]
		[Address(RVA = "0x932C80", Offset = "0x932080", VA = "0x10932C80")]
		public SymmetricTransform(SymmetricAlgorithm symmAlgo, bool encryption, byte[] rgbIV)
		{
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001C7")]
		[Address(RVA = "0x932420", Offset = "0x931820", VA = "0x10932420", Slot = "1")]
		protected override void Finalize()
		{
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001C8")]
		[Address(RVA = "0x932730", Offset = "0x931B30", VA = "0x10932730", Slot = "9")]
		void IDisposable.Dispose()
		{
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001C9")]
		[Address(RVA = "0x931E90", Offset = "0x931290", VA = "0x10931E90", Slot = "10")]
		protected virtual void Dispose(bool disposing)
		{
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060001CA RID: 458 RVA: 0x00002CE8 File Offset: 0x00000EE8
		[Token(Token = "0x1700004A")]
		public virtual bool CanTransformMultipleBlocks
		{
			[Token(Token = "0x60001CA")]
			[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "11")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060001CB RID: 459 RVA: 0x00002D00 File Offset: 0x00000F00
		[Token(Token = "0x1700004B")]
		public virtual int InputBlockSize
		{
			[Token(Token = "0x60001CB")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0", Slot = "12")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060001CC RID: 460 RVA: 0x00002D18 File Offset: 0x00000F18
		[Token(Token = "0x1700004C")]
		public virtual int OutputBlockSize
		{
			[Token(Token = "0x60001CC")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0", Slot = "13")]
			get
			{
				return 0;
			}
		}

		// Token: 0x060001CD RID: 461 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001CD")]
		[Address(RVA = "0x932AF0", Offset = "0x931EF0", VA = "0x10932AF0", Slot = "14")]
		protected virtual void Transform(byte[] input, byte[] output)
		{
		}

		// Token: 0x060001CE RID: 462
		[Token(Token = "0x60001CE")]
		[Address(Slot = "15")]
		protected abstract void ECB(byte[] input, byte[] output);

		// Token: 0x060001CF RID: 463 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001CF")]
		[Address(RVA = "0x931AA0", Offset = "0x930EA0", VA = "0x10931AA0", Slot = "16")]
		protected virtual void CBC(byte[] input, byte[] output)
		{
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001D0")]
		[Address(RVA = "0x931BC0", Offset = "0x930FC0", VA = "0x10931BC0", Slot = "17")]
		protected virtual void CFB(byte[] input, byte[] output)
		{
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001D1")]
		[Address(RVA = "0x932650", Offset = "0x931A50", VA = "0x10932650", Slot = "18")]
		protected virtual void OFB(byte[] input, byte[] output)
		{
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001D2")]
		[Address(RVA = "0x931D40", Offset = "0x931140", VA = "0x10931D40", Slot = "19")]
		protected virtual void CTS(byte[] input, byte[] output)
		{
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001D3")]
		[Address(RVA = "0x931D90", Offset = "0x931190", VA = "0x10931D90")]
		private void CheckInput(byte[] inputBuffer, int inputOffset, int inputCount)
		{
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x00002D30 File Offset: 0x00000F30
		[Token(Token = "0x60001D4")]
		[Address(RVA = "0x9328A0", Offset = "0x931CA0", VA = "0x109328A0", Slot = "20")]
		public virtual int TransformBlock(byte[] inputBuffer, int inputOffset, int inputCount, byte[] outputBuffer, int outputOffset)
		{
			return 0;
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060001D5 RID: 469 RVA: 0x00002D48 File Offset: 0x00000F48
		[Token(Token = "0x1700004D")]
		private bool KeepLastBlock
		{
			[Token(Token = "0x60001D5")]
			[Address(RVA = "0x932F60", Offset = "0x932360", VA = "0x10932F60")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x00002D60 File Offset: 0x00000F60
		[Token(Token = "0x60001D6")]
		[Address(RVA = "0x9324D0", Offset = "0x9318D0", VA = "0x109324D0")]
		private int InternalTransformBlock(byte[] inputBuffer, int inputOffset, int inputCount, byte[] outputBuffer, int outputOffset)
		{
			return 0;
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001D7")]
		[Address(RVA = "0x9326A0", Offset = "0x931AA0", VA = "0x109326A0")]
		private void Random(byte[] buffer, int start, int length)
		{
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001D8")]
		[Address(RVA = "0x9327A0", Offset = "0x931BA0", VA = "0x109327A0")]
		private void ThrowBadPaddingException(PaddingMode padding, int length, int position)
		{
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60001D9")]
		[Address(RVA = "0x932160", Offset = "0x931560", VA = "0x10932160", Slot = "21")]
		protected virtual byte[] FinalEncrypt(byte[] inputBuffer, int inputOffset, int inputCount)
		{
			return null;
		}

		// Token: 0x060001DA RID: 474 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60001DA")]
		[Address(RVA = "0x931EE0", Offset = "0x9312E0", VA = "0x10931EE0", Slot = "22")]
		protected virtual byte[] FinalDecrypt(byte[] inputBuffer, int inputOffset, int inputCount)
		{
			return null;
		}

		// Token: 0x060001DB RID: 475 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60001DB")]
		[Address(RVA = "0x932A40", Offset = "0x931E40", VA = "0x10932A40", Slot = "23")]
		public virtual byte[] TransformFinalBlock(byte[] inputBuffer, int inputOffset, int inputCount)
		{
			return null;
		}

		// Token: 0x04000136 RID: 310
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000136")]
		protected SymmetricAlgorithm algo;

		// Token: 0x04000137 RID: 311
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000137")]
		protected bool encrypt;

		// Token: 0x04000138 RID: 312
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000138")]
		protected int BlockSizeByte;

		// Token: 0x04000139 RID: 313
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000139")]
		protected byte[] temp;

		// Token: 0x0400013A RID: 314
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400013A")]
		protected byte[] temp2;

		// Token: 0x0400013B RID: 315
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400013B")]
		private byte[] workBuff;

		// Token: 0x0400013C RID: 316
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400013C")]
		private byte[] workout;

		// Token: 0x0400013D RID: 317
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400013D")]
		protected PaddingMode padmode;

		// Token: 0x0400013E RID: 318
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400013E")]
		protected int FeedBackByte;

		// Token: 0x0400013F RID: 319
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x400013F")]
		private bool m_disposed;

		// Token: 0x04000140 RID: 320
		[FieldOffset(Offset = "0x2D")]
		[Token(Token = "0x4000140")]
		protected bool lastBlock;

		// Token: 0x04000141 RID: 321
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000141")]
		private RandomNumberGenerator _rng;
	}
}
