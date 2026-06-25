using System;
using Cpp2IlInjected;

namespace Mono.Math.Prime.Generator
{
	// Token: 0x02000055 RID: 85
	[Token(Token = "0x2000055")]
	internal abstract class PrimeGeneratorBase
	{
		// Token: 0x17000052 RID: 82
		// (get) Token: 0x0600023C RID: 572 RVA: 0x00003000 File Offset: 0x00001200
		[Token(Token = "0x17000052")]
		public virtual ConfidenceFactor Confidence
		{
			[Token(Token = "0x600023C")]
			[Address(RVA = "0x383DA0", Offset = "0x3831A0", VA = "0x10383DA0", Slot = "4")]
			get
			{
				return ConfidenceFactor.ExtraLow;
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x0600023D RID: 573 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000053")]
		public virtual PrimalityTest PrimalityTest
		{
			[Token(Token = "0x600023D")]
			[Address(RVA = "0x8A4720", Offset = "0x8A3B20", VA = "0x108A4720", Slot = "5")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x0600023E RID: 574 RVA: 0x00003018 File Offset: 0x00001218
		[Token(Token = "0x17000054")]
		public virtual int TrialDivisionBounds
		{
			[Token(Token = "0x600023E")]
			[Address(RVA = "0x8A4770", Offset = "0x8A3B70", VA = "0x108A4770", Slot = "6")]
			get
			{
				return 0;
			}
		}

		// Token: 0x0600023F RID: 575
		[Token(Token = "0x600023F")]
		[Address(Slot = "7")]
		public abstract BigInteger GenerateNewPrime(int bits);

		// Token: 0x06000240 RID: 576 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000240")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		protected PrimeGeneratorBase()
		{
		}
	}
}
