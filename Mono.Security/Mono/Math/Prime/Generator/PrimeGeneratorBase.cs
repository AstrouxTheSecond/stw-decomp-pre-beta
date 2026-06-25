using System;
using Cpp2IlInjected;

namespace Mono.Math.Prime.Generator
{
	// Token: 0x0200003F RID: 63
	[Token(Token = "0x200003F")]
	public abstract class PrimeGeneratorBase
	{
		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000197 RID: 407 RVA: 0x00002658 File Offset: 0x00000858
		[Token(Token = "0x17000062")]
		public virtual ConfidenceFactor Confidence
		{
			[Token(Token = "0x6000197")]
			[Address(RVA = "0x383DA0", Offset = "0x3831A0", VA = "0x10383DA0", Slot = "4")]
			get
			{
				return ConfidenceFactor.ExtraLow;
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000198 RID: 408 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000063")]
		public virtual PrimalityTest PrimalityTest
		{
			[Token(Token = "0x6000198")]
			[Address(RVA = "0xC08170", Offset = "0xC07570", VA = "0x10C08170", Slot = "5")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000199 RID: 409 RVA: 0x00002670 File Offset: 0x00000870
		[Token(Token = "0x17000064")]
		public virtual int TrialDivisionBounds
		{
			[Token(Token = "0x6000199")]
			[Address(RVA = "0x8A4770", Offset = "0x8A3B70", VA = "0x108A4770", Slot = "6")]
			get
			{
				return 0;
			}
		}

		// Token: 0x0600019A RID: 410
		[Token(Token = "0x600019A")]
		[Address(Slot = "7")]
		public abstract BigInteger GenerateNewPrime(int bits);

		// Token: 0x0600019B RID: 411 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600019B")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		protected PrimeGeneratorBase()
		{
		}
	}
}
