using System;
using Cpp2IlInjected;

namespace Mono.Math.Prime.Generator
{
	// Token: 0x02000040 RID: 64
	[Token(Token = "0x2000040")]
	public class SequentialSearchPrimeGeneratorBase : PrimeGeneratorBase
	{
		// Token: 0x0600019C RID: 412 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600019C")]
		[Address(RVA = "0xC0A310", Offset = "0xC09710", VA = "0x10C0A310", Slot = "8")]
		protected virtual BigInteger GenerateSearchBase(int bits, object context)
		{
			return null;
		}

		// Token: 0x0600019D RID: 413 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600019D")]
		[Address(RVA = "0x471920", Offset = "0x470D20", VA = "0x10471920", Slot = "7")]
		public override BigInteger GenerateNewPrime(int bits)
		{
			return null;
		}

		// Token: 0x0600019E RID: 414 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600019E")]
		[Address(RVA = "0xC09FF0", Offset = "0xC093F0", VA = "0x10C09FF0", Slot = "9")]
		public virtual BigInteger GenerateNewPrime(int bits, object context)
		{
			return null;
		}

		// Token: 0x0600019F RID: 415 RVA: 0x00002688 File Offset: 0x00000888
		[Token(Token = "0x600019F")]
		[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "10")]
		protected virtual bool IsPrimeAcceptable(BigInteger bi, object context)
		{
			return default(bool);
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001A0")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public SequentialSearchPrimeGeneratorBase()
		{
		}
	}
}
