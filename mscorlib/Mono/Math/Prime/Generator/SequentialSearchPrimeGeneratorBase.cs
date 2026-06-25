using System;
using Cpp2IlInjected;

namespace Mono.Math.Prime.Generator
{
	// Token: 0x02000056 RID: 86
	[Token(Token = "0x2000056")]
	internal class SequentialSearchPrimeGeneratorBase : PrimeGeneratorBase
	{
		// Token: 0x06000241 RID: 577 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000241")]
		[Address(RVA = "0x8A6D40", Offset = "0x8A6140", VA = "0x108A6D40", Slot = "8")]
		protected virtual BigInteger GenerateSearchBase(int bits, object context)
		{
			return null;
		}

		// Token: 0x06000242 RID: 578 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000242")]
		[Address(RVA = "0x471920", Offset = "0x470D20", VA = "0x10471920", Slot = "7")]
		public override BigInteger GenerateNewPrime(int bits)
		{
			return null;
		}

		// Token: 0x06000243 RID: 579 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000243")]
		[Address(RVA = "0x8A6A20", Offset = "0x8A5E20", VA = "0x108A6A20", Slot = "9")]
		public virtual BigInteger GenerateNewPrime(int bits, object context)
		{
			return null;
		}

		// Token: 0x06000244 RID: 580 RVA: 0x00003030 File Offset: 0x00001230
		[Token(Token = "0x6000244")]
		[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "10")]
		protected virtual bool IsPrimeAcceptable(BigInteger bi, object context)
		{
			return default(bool);
		}

		// Token: 0x06000245 RID: 581 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000245")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public SequentialSearchPrimeGeneratorBase()
		{
		}
	}
}
