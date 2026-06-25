using System;
using System.Security.Cryptography;
using Cpp2IlInjected;

namespace Mono.Math
{
	// Token: 0x02000038 RID: 56
	[Token(Token = "0x2000038")]
	public class BigInteger
	{
		// Token: 0x06000154 RID: 340 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000154")]
		[Address(RVA = "0xBFA1D0", Offset = "0xBF95D0", VA = "0x10BFA1D0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public BigInteger(BigInteger.Sign sign, uint len)
		{
		}

		// Token: 0x06000155 RID: 341 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000155")]
		[Address(RVA = "0xBFA0C0", Offset = "0xBF94C0", VA = "0x10BFA0C0")]
		public BigInteger(BigInteger bi)
		{
		}

		// Token: 0x06000156 RID: 342 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000156")]
		[Address(RVA = "0xBFA020", Offset = "0xBF9420", VA = "0x10BFA020")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public BigInteger(BigInteger bi, uint len)
		{
		}

		// Token: 0x06000157 RID: 343 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000157")]
		[Address(RVA = "0xBF9D30", Offset = "0xBF9130", VA = "0x10BF9D30")]
		public BigInteger(byte[] inData)
		{
		}

		// Token: 0x06000158 RID: 344 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000158")]
		[Address(RVA = "0xBFA160", Offset = "0xBF9560", VA = "0x10BFA160")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public BigInteger(uint ui)
		{
		}

		// Token: 0x06000159 RID: 345 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000159")]
		[Address(RVA = "0xBFA3E0", Offset = "0xBF97E0", VA = "0x10BFA3E0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static implicit operator BigInteger(uint value)
		{
			return null;
		}

		// Token: 0x0600015A RID: 346 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600015A")]
		[Address(RVA = "0xBFA430", Offset = "0xBF9830", VA = "0x10BFA430")]
		public static implicit operator BigInteger(int value)
		{
			return null;
		}

		// Token: 0x0600015B RID: 347 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600015B")]
		[Address(RVA = "0xBFA810", Offset = "0xBF9C10", VA = "0x10BFA810")]
		public static BigInteger operator -(BigInteger bi1, BigInteger bi2)
		{
			return null;
		}

		// Token: 0x0600015C RID: 348 RVA: 0x00002478 File Offset: 0x00000678
		[Token(Token = "0x600015C")]
		[Address(RVA = "0x89A160", Offset = "0x899560", VA = "0x1089A160")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static uint operator %(BigInteger bi, uint ui)
		{
			return 0U;
		}

		// Token: 0x0600015D RID: 349 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600015D")]
		[Address(RVA = "0xBFA570", Offset = "0xBF9970", VA = "0x10BFA570")]
		public static BigInteger operator %(BigInteger bi1, BigInteger bi2)
		{
			return null;
		}

		// Token: 0x0600015E RID: 350 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600015E")]
		[Address(RVA = "0xBFA2F0", Offset = "0xBF96F0", VA = "0x10BFA2F0")]
		public static BigInteger operator /(BigInteger bi1, BigInteger bi2)
		{
			return null;
		}

		// Token: 0x0600015F RID: 351 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600015F")]
		[Address(RVA = "0xBFA5B0", Offset = "0xBF99B0", VA = "0x10BFA5B0")]
		public static BigInteger operator *(BigInteger bi1, BigInteger bi2)
		{
			return null;
		}

		// Token: 0x06000160 RID: 352 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000160")]
		[Address(RVA = "0xBFA560", Offset = "0xBF9960", VA = "0x10BFA560")]
		public static BigInteger operator <<(BigInteger bi1, int shiftVal)
		{
			return null;
		}

		// Token: 0x06000161 RID: 353 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000161")]
		[Address(RVA = "0xBFA800", Offset = "0xBF9C00", VA = "0x10BFA800")]
		public static BigInteger operator >>(BigInteger bi1, int shiftVal)
		{
			return null;
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000162 RID: 354 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000061")]
		private static RandomNumberGenerator Rng
		{
			[Token(Token = "0x6000162")]
			[Address(RVA = "0xBFA230", Offset = "0xBF9630", VA = "0x10BFA230")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000163 RID: 355 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000163")]
		[Address(RVA = "0xBF94C0", Offset = "0xBF88C0", VA = "0x10BF94C0")]
		public static BigInteger GenerateRandom(int bits, RandomNumberGenerator rng)
		{
			return null;
		}

		// Token: 0x06000164 RID: 356 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000164")]
		[Address(RVA = "0xBF93C0", Offset = "0xBF87C0", VA = "0x10BF93C0")]
		public static BigInteger GenerateRandom(int bits)
		{
			return null;
		}

		// Token: 0x06000165 RID: 357 RVA: 0x00002490 File Offset: 0x00000690
		[Token(Token = "0x6000165")]
		[Address(RVA = "0x8983E0", Offset = "0x8977E0", VA = "0x108983E0")]
		public int BitCount()
		{
			return 0;
		}

		// Token: 0x06000166 RID: 358 RVA: 0x000024A8 File Offset: 0x000006A8
		[Token(Token = "0x6000166")]
		[Address(RVA = "0xBF9870", Offset = "0xBF8C70", VA = "0x10BF9870")]
		public bool TestBit(int bitNum)
		{
			return default(bool);
		}

		// Token: 0x06000167 RID: 359 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000167")]
		[Address(RVA = "0x899280", Offset = "0x898680", VA = "0x10899280")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public void SetBit(uint bitNum)
		{
		}

		// Token: 0x06000168 RID: 360 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000168")]
		[Address(RVA = "0x899210", Offset = "0x898610", VA = "0x10899210")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public void SetBit(uint bitNum, bool value)
		{
		}

		// Token: 0x06000169 RID: 361 RVA: 0x000024C0 File Offset: 0x000006C0
		[Token(Token = "0x6000169")]
		[Address(RVA = "0xBF97A0", Offset = "0xBF8BA0", VA = "0x10BF97A0")]
		public int LowestSetBit()
		{
			return 0;
		}

		// Token: 0x0600016A RID: 362 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600016A")]
		[Address(RVA = "0xBF9640", Offset = "0xBF8A40", VA = "0x10BF9640")]
		public byte[] GetBytes()
		{
			return null;
		}

		// Token: 0x0600016B RID: 363 RVA: 0x000024D8 File Offset: 0x000006D8
		[Token(Token = "0x600016B")]
		[Address(RVA = "0x899DE0", Offset = "0x8991E0", VA = "0x10899DE0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static bool operator ==(BigInteger bi1, uint ui)
		{
			return default(bool);
		}

		// Token: 0x0600016C RID: 364 RVA: 0x000024F0 File Offset: 0x000006F0
		[Token(Token = "0x600016C")]
		[Address(RVA = "0x89A0B0", Offset = "0x8994B0", VA = "0x1089A0B0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static bool operator !=(BigInteger bi1, uint ui)
		{
			return default(bool);
		}

		// Token: 0x0600016D RID: 365 RVA: 0x00002508 File Offset: 0x00000708
		[Token(Token = "0x600016D")]
		[Address(RVA = "0xBFA330", Offset = "0xBF9730", VA = "0x10BFA330")]
		public static bool operator ==(BigInteger bi1, BigInteger bi2)
		{
			return default(bool);
		}

		// Token: 0x0600016E RID: 366 RVA: 0x00002520 File Offset: 0x00000720
		[Token(Token = "0x600016E")]
		[Address(RVA = "0xBFA4B0", Offset = "0xBF98B0", VA = "0x10BFA4B0")]
		public static bool operator !=(BigInteger bi1, BigInteger bi2)
		{
			return default(bool);
		}

		// Token: 0x0600016F RID: 367 RVA: 0x00002538 File Offset: 0x00000738
		[Token(Token = "0x600016F")]
		[Address(RVA = "0x899F10", Offset = "0x899310", VA = "0x10899F10")]
		public static bool operator >(BigInteger bi1, BigInteger bi2)
		{
			return default(bool);
		}

		// Token: 0x06000170 RID: 368 RVA: 0x00002550 File Offset: 0x00000750
		[Token(Token = "0x6000170")]
		[Address(RVA = "0x89A140", Offset = "0x899540", VA = "0x1089A140")]
		public static bool operator <(BigInteger bi1, BigInteger bi2)
		{
			return default(bool);
		}

		// Token: 0x06000171 RID: 369 RVA: 0x00002568 File Offset: 0x00000768
		[Token(Token = "0x6000171")]
		[Address(RVA = "0x899EF0", Offset = "0x8992F0", VA = "0x10899EF0")]
		public static bool operator >=(BigInteger bi1, BigInteger bi2)
		{
			return default(bool);
		}

		// Token: 0x06000172 RID: 370 RVA: 0x00002580 File Offset: 0x00000780
		[Token(Token = "0x6000172")]
		[Address(RVA = "0x89A120", Offset = "0x899520", VA = "0x1089A120")]
		public static bool operator <=(BigInteger bi1, BigInteger bi2)
		{
			return default(bool);
		}

		// Token: 0x06000173 RID: 371 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000173")]
		[Address(RVA = "0xBF9910", Offset = "0xBF8D10", VA = "0x10BF9910")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public string ToString(uint radix)
		{
			return null;
		}

		// Token: 0x06000174 RID: 372 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000174")]
		[Address(RVA = "0xBF9990", Offset = "0xBF8D90", VA = "0x10BF9990")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public string ToString(uint radix, string characterSet)
		{
			return null;
		}

		// Token: 0x06000175 RID: 373 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000175")]
		[Address(RVA = "0x898FC0", Offset = "0x8983C0", VA = "0x10898FC0")]
		private void Normalize()
		{
		}

		// Token: 0x06000176 RID: 374 RVA: 0x00002598 File Offset: 0x00000798
		[Token(Token = "0x6000176")]
		[Address(RVA = "0x898B60", Offset = "0x897F60", VA = "0x10898B60", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x06000177 RID: 375 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000177")]
		[Address(RVA = "0xBF9950", Offset = "0xBF8D50", VA = "0x10BF9950", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x06000178 RID: 376 RVA: 0x000025B0 File Offset: 0x000007B0
		[Token(Token = "0x6000178")]
		[Address(RVA = "0xBF9030", Offset = "0xBF8430", VA = "0x10BF9030", Slot = "0")]
		public override bool Equals(object o)
		{
			return default(bool);
		}

		// Token: 0x06000179 RID: 377 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000179")]
		[Address(RVA = "0xBF9860", Offset = "0xBF8C60", VA = "0x10BF9860")]
		public BigInteger ModInverse(BigInteger modulus)
		{
			return null;
		}

		// Token: 0x0600017A RID: 378 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600017A")]
		[Address(RVA = "0xBF9360", Offset = "0xBF8760", VA = "0x10BF9360")]
		public static BigInteger GeneratePseudoPrime(int bits)
		{
			return null;
		}

		// Token: 0x0600017B RID: 379 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600017B")]
		[Address(RVA = "0x898BB0", Offset = "0x897FB0", VA = "0x10898BB0")]
		public void Incr2()
		{
		}

		// Token: 0x0600017C RID: 380 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600017C")]
		[Address(RVA = "0xBF9CE0", Offset = "0xBF90E0", VA = "0x10BF9CE0")]
		static BigInteger()
		{
		}

		// Token: 0x040001EC RID: 492
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40001EC")]
		private uint length;

		// Token: 0x040001ED RID: 493
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40001ED")]
		private uint[] data;

		// Token: 0x040001EE RID: 494
		[Token(Token = "0x40001EE")]
		internal static readonly uint[] smallPrimes;

		// Token: 0x040001EF RID: 495
		[Token(Token = "0x40001EF")]
		private static RandomNumberGenerator rng;

		// Token: 0x02000039 RID: 57
		[Token(Token = "0x2000039")]
		public enum Sign
		{
			// Token: 0x040001F1 RID: 497
			[Token(Token = "0x40001F1")]
			Negative = -1,
			// Token: 0x040001F2 RID: 498
			[Token(Token = "0x40001F2")]
			Zero,
			// Token: 0x040001F3 RID: 499
			[Token(Token = "0x40001F3")]
			Positive
		}

		// Token: 0x0200003A RID: 58
		[Token(Token = "0x200003A")]
		public sealed class ModulusRing
		{
			// Token: 0x0600017D RID: 381 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600017D")]
			[Address(RVA = "0xC012E0", Offset = "0xC006E0", VA = "0x10C012E0")]
			public ModulusRing(BigInteger modulus)
			{
			}

			// Token: 0x0600017E RID: 382 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600017E")]
			[Address(RVA = "0xC008D0", Offset = "0xBFFCD0", VA = "0x10C008D0")]
			public void BarrettReduction(BigInteger x)
			{
			}

			// Token: 0x0600017F RID: 383 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600017F")]
			[Address(RVA = "0xC00E20", Offset = "0xC00220", VA = "0x10C00E20")]
			public BigInteger Multiply(BigInteger a, BigInteger b)
			{
				return null;
			}

			// Token: 0x06000180 RID: 384 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000180")]
			[Address(RVA = "0xC00C30", Offset = "0xC00030", VA = "0x10C00C30")]
			public BigInteger Difference(BigInteger a, BigInteger b)
			{
				return null;
			}

			// Token: 0x06000181 RID: 385 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000181")]
			[Address(RVA = "0xC010A0", Offset = "0xC004A0", VA = "0x10C010A0")]
			public BigInteger Pow(BigInteger a, BigInteger k)
			{
				return null;
			}

			// Token: 0x06000182 RID: 386 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000182")]
			[Address(RVA = "0xC01290", Offset = "0xC00690", VA = "0x10C01290")]
			[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
			public BigInteger Pow(uint b, BigInteger exp)
			{
				return null;
			}

			// Token: 0x040001F4 RID: 500
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40001F4")]
			private BigInteger mod;

			// Token: 0x040001F5 RID: 501
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40001F5")]
			private BigInteger constant;
		}

		// Token: 0x0200003B RID: 59
		[Token(Token = "0x200003B")]
		private sealed class Kernel
		{
			// Token: 0x06000183 RID: 387 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000183")]
			[Address(RVA = "0xBFEB00", Offset = "0xBFDF00", VA = "0x10BFEB00")]
			public static BigInteger Subtract(BigInteger big, BigInteger small)
			{
				return null;
			}

			// Token: 0x06000184 RID: 388 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000184")]
			[Address(RVA = "0x89B8C0", Offset = "0x89ACC0", VA = "0x1089B8C0")]
			public static void MinusEq(BigInteger big, BigInteger small)
			{
			}

			// Token: 0x06000185 RID: 389 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000185")]
			[Address(RVA = "0x89BD00", Offset = "0x89B100", VA = "0x1089BD00")]
			public static void PlusEq(BigInteger bi1, BigInteger bi2)
			{
			}

			// Token: 0x06000186 RID: 390 RVA: 0x000025C8 File Offset: 0x000007C8
			[Token(Token = "0x6000186")]
			[Address(RVA = "0x89B1E0", Offset = "0x89A5E0", VA = "0x1089B1E0")]
			public static BigInteger.Sign Compare(BigInteger bi1, BigInteger bi2)
			{
				return BigInteger.Sign.Zero;
			}

			// Token: 0x06000187 RID: 391 RVA: 0x000025E0 File Offset: 0x000007E0
			[Token(Token = "0x6000187")]
			[Address(RVA = "0x89C0A0", Offset = "0x89B4A0", VA = "0x1089C0A0")]
			public static uint SingleByteDivideInPlace(BigInteger n, uint d)
			{
				return 0U;
			}

			// Token: 0x06000188 RID: 392 RVA: 0x000025F8 File Offset: 0x000007F8
			[Token(Token = "0x6000188")]
			[Address(RVA = "0x89A160", Offset = "0x899560", VA = "0x1089A160")]
			public static uint DwordMod(BigInteger n, uint d)
			{
				return 0U;
			}

			// Token: 0x06000189 RID: 393 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000189")]
			[Address(RVA = "0xBFE340", Offset = "0xBFD740", VA = "0x10BFE340")]
			public static BigInteger[] DwordDivMod(BigInteger n, uint d)
			{
				return null;
			}

			// Token: 0x0600018A RID: 394 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600018A")]
			[Address(RVA = "0xBFF510", Offset = "0xBFE910", VA = "0x10BFF510")]
			public static BigInteger[] multiByteDivide(BigInteger bi1, BigInteger bi2)
			{
				return null;
			}

			// Token: 0x0600018B RID: 395 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600018B")]
			[Address(RVA = "0xBFE5E0", Offset = "0xBFD9E0", VA = "0x10BFE5E0")]
			public static BigInteger LeftShift(BigInteger bi, int n)
			{
				return null;
			}

			// Token: 0x0600018C RID: 396 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600018C")]
			[Address(RVA = "0xBFE8E0", Offset = "0xBFDCE0", VA = "0x10BFE8E0")]
			public static BigInteger RightShift(BigInteger bi, int n)
			{
				return null;
			}

			// Token: 0x0600018D RID: 397 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600018D")]
			[Address(RVA = "0x89BC00", Offset = "0x89B000", VA = "0x1089BC00")]
			public static void Multiply(uint[] x, uint xOffset, uint xLen, uint[] y, uint yOffset, uint yLen, uint[] d, uint dOffset)
			{
			}

			// Token: 0x0600018E RID: 398 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600018E")]
			[Address(RVA = "0x89BAE0", Offset = "0x89AEE0", VA = "0x1089BAE0")]
			public static void MultiplyMod2p32pmod(uint[] x, int xOffset, int xLen, uint[] y, int yOffest, int yLen, uint[] d, int dOffset, int mod)
			{
			}

			// Token: 0x0600018F RID: 399 RVA: 0x00002610 File Offset: 0x00000810
			[Token(Token = "0x600018F")]
			[Address(RVA = "0xBFECB0", Offset = "0xBFE0B0", VA = "0x10BFECB0")]
			public static uint modInverse(BigInteger bi, uint modulus)
			{
				return 0U;
			}

			// Token: 0x06000190 RID: 400 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000190")]
			[Address(RVA = "0xBFED60", Offset = "0xBFE160", VA = "0x10BFED60")]
			public static BigInteger modInverse(BigInteger bi, BigInteger modulus)
			{
				return null;
			}
		}
	}
}
