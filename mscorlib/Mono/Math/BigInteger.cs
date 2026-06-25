using System;
using System.Security.Cryptography;
using Cpp2IlInjected;

namespace Mono.Math
{
	// Token: 0x0200004E RID: 78
	[Token(Token = "0x200004E")]
	internal class BigInteger
	{
		// Token: 0x060001EF RID: 495 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001EF")]
		[Address(RVA = "0x899C80", Offset = "0x899080", VA = "0x10899C80")]
		public BigInteger(BigInteger.Sign sign, uint len)
		{
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001F0")]
		[Address(RVA = "0x899BE0", Offset = "0x898FE0", VA = "0x10899BE0")]
		public BigInteger(BigInteger bi)
		{
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001F1")]
		[Address(RVA = "0x8997E0", Offset = "0x898BE0", VA = "0x108997E0")]
		public BigInteger(BigInteger bi, uint len)
		{
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001F2")]
		[Address(RVA = "0x8998F0", Offset = "0x898CF0", VA = "0x108998F0")]
		public BigInteger(byte[] inData)
		{
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001F3")]
		[Address(RVA = "0x899880", Offset = "0x898C80", VA = "0x10899880")]
		public BigInteger(uint ui)
		{
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60001F4")]
		[Address(RVA = "0x899F30", Offset = "0x899330", VA = "0x10899F30")]
		public static implicit operator BigInteger(uint value)
		{
			return null;
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60001F5")]
		[Address(RVA = "0x899F80", Offset = "0x899380", VA = "0x10899F80")]
		public static implicit operator BigInteger(int value)
		{
			return null;
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60001F6")]
		[Address(RVA = "0x89A6A0", Offset = "0x899AA0", VA = "0x1089A6A0")]
		public static BigInteger operator -(BigInteger bi1, BigInteger bi2)
		{
			return null;
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x00002DC0 File Offset: 0x00000FC0
		[Token(Token = "0x60001F7")]
		[Address(RVA = "0x89A160", Offset = "0x899560", VA = "0x1089A160")]
		public static uint operator %(BigInteger bi, uint ui)
		{
			return 0U;
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60001F8")]
		[Address(RVA = "0x89A1E0", Offset = "0x8995E0", VA = "0x1089A1E0")]
		public static BigInteger operator %(BigInteger bi1, BigInteger bi2)
		{
			return null;
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60001F9")]
		[Address(RVA = "0x899DA0", Offset = "0x8991A0", VA = "0x10899DA0")]
		public static BigInteger operator /(BigInteger bi1, BigInteger bi2)
		{
			return null;
		}

		// Token: 0x060001FA RID: 506 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60001FA")]
		[Address(RVA = "0x89A220", Offset = "0x899620", VA = "0x1089A220")]
		public static BigInteger operator *(BigInteger bi1, BigInteger bi2)
		{
			return null;
		}

		// Token: 0x060001FB RID: 507 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60001FB")]
		[Address(RVA = "0x89A470", Offset = "0x899870", VA = "0x1089A470")]
		public static BigInteger operator *(BigInteger bi, int i)
		{
			return null;
		}

		// Token: 0x060001FC RID: 508 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60001FC")]
		[Address(RVA = "0x89A110", Offset = "0x899510", VA = "0x1089A110")]
		public static BigInteger operator <<(BigInteger bi1, int shiftVal)
		{
			return null;
		}

		// Token: 0x060001FD RID: 509 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60001FD")]
		[Address(RVA = "0x89A690", Offset = "0x899A90", VA = "0x1089A690")]
		public static BigInteger operator >>(BigInteger bi1, int shiftVal)
		{
			return null;
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060001FE RID: 510 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000051")]
		private static RandomNumberGenerator Rng
		{
			[Token(Token = "0x60001FE")]
			[Address(RVA = "0x899CE0", Offset = "0x8990E0", VA = "0x10899CE0")]
			get
			{
				return null;
			}
		}

		// Token: 0x060001FF RID: 511 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60001FF")]
		[Address(RVA = "0x898820", Offset = "0x897C20", VA = "0x10898820")]
		public static BigInteger GenerateRandom(int bits, RandomNumberGenerator rng)
		{
			return null;
		}

		// Token: 0x06000200 RID: 512 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000200")]
		[Address(RVA = "0x8989A0", Offset = "0x897DA0", VA = "0x108989A0")]
		public static BigInteger GenerateRandom(int bits)
		{
			return null;
		}

		// Token: 0x06000201 RID: 513 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000201")]
		[Address(RVA = "0x899010", Offset = "0x898410", VA = "0x10899010")]
		public void Randomize(RandomNumberGenerator rng)
		{
		}

		// Token: 0x06000202 RID: 514 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000202")]
		[Address(RVA = "0x8991B0", Offset = "0x8985B0", VA = "0x108991B0")]
		public void Randomize()
		{
		}

		// Token: 0x06000203 RID: 515 RVA: 0x00002DD8 File Offset: 0x00000FD8
		[Token(Token = "0x6000203")]
		[Address(RVA = "0x8983E0", Offset = "0x8977E0", VA = "0x108983E0")]
		public int BitCount()
		{
			return 0;
		}

		// Token: 0x06000204 RID: 516 RVA: 0x00002DF0 File Offset: 0x00000FF0
		[Token(Token = "0x6000204")]
		[Address(RVA = "0x8992D0", Offset = "0x8986D0", VA = "0x108992D0")]
		public bool TestBit(uint bitNum)
		{
			return default(bool);
		}

		// Token: 0x06000205 RID: 517 RVA: 0x00002E08 File Offset: 0x00001008
		[Token(Token = "0x6000205")]
		[Address(RVA = "0x899320", Offset = "0x898720", VA = "0x10899320")]
		public bool TestBit(int bitNum)
		{
			return default(bool);
		}

		// Token: 0x06000206 RID: 518 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000206")]
		[Address(RVA = "0x899280", Offset = "0x898680", VA = "0x10899280")]
		public void SetBit(uint bitNum)
		{
		}

		// Token: 0x06000207 RID: 519 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000207")]
		[Address(RVA = "0x899210", Offset = "0x898610", VA = "0x10899210")]
		public void SetBit(uint bitNum, bool value)
		{
		}

		// Token: 0x06000208 RID: 520 RVA: 0x00002E20 File Offset: 0x00001020
		[Token(Token = "0x6000208")]
		[Address(RVA = "0x898E90", Offset = "0x898290", VA = "0x10898E90")]
		public int LowestSetBit()
		{
			return 0;
		}

		// Token: 0x06000209 RID: 521 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000209")]
		[Address(RVA = "0x898A00", Offset = "0x897E00", VA = "0x10898A00")]
		public byte[] GetBytes()
		{
			return null;
		}

		// Token: 0x0600020A RID: 522 RVA: 0x00002E38 File Offset: 0x00001038
		[Token(Token = "0x600020A")]
		[Address(RVA = "0x899DE0", Offset = "0x8991E0", VA = "0x10899DE0")]
		public static bool operator ==(BigInteger bi1, uint ui)
		{
			return default(bool);
		}

		// Token: 0x0600020B RID: 523 RVA: 0x00002E50 File Offset: 0x00001050
		[Token(Token = "0x600020B")]
		[Address(RVA = "0x89A0B0", Offset = "0x8994B0", VA = "0x1089A0B0")]
		public static bool operator !=(BigInteger bi1, uint ui)
		{
			return default(bool);
		}

		// Token: 0x0600020C RID: 524 RVA: 0x00002E68 File Offset: 0x00001068
		[Token(Token = "0x600020C")]
		[Address(RVA = "0x899E40", Offset = "0x899240", VA = "0x10899E40")]
		public static bool operator ==(BigInteger bi1, BigInteger bi2)
		{
			return default(bool);
		}

		// Token: 0x0600020D RID: 525 RVA: 0x00002E80 File Offset: 0x00001080
		[Token(Token = "0x600020D")]
		[Address(RVA = "0x89A000", Offset = "0x899400", VA = "0x1089A000")]
		public static bool operator !=(BigInteger bi1, BigInteger bi2)
		{
			return default(bool);
		}

		// Token: 0x0600020E RID: 526 RVA: 0x00002E98 File Offset: 0x00001098
		[Token(Token = "0x600020E")]
		[Address(RVA = "0x899F10", Offset = "0x899310", VA = "0x10899F10")]
		public static bool operator >(BigInteger bi1, BigInteger bi2)
		{
			return default(bool);
		}

		// Token: 0x0600020F RID: 527 RVA: 0x00002EB0 File Offset: 0x000010B0
		[Token(Token = "0x600020F")]
		[Address(RVA = "0x89A140", Offset = "0x899540", VA = "0x1089A140")]
		public static bool operator <(BigInteger bi1, BigInteger bi2)
		{
			return default(bool);
		}

		// Token: 0x06000210 RID: 528 RVA: 0x00002EC8 File Offset: 0x000010C8
		[Token(Token = "0x6000210")]
		[Address(RVA = "0x899EF0", Offset = "0x8992F0", VA = "0x10899EF0")]
		public static bool operator >=(BigInteger bi1, BigInteger bi2)
		{
			return default(bool);
		}

		// Token: 0x06000211 RID: 529 RVA: 0x00002EE0 File Offset: 0x000010E0
		[Token(Token = "0x6000211")]
		[Address(RVA = "0x89A120", Offset = "0x899520", VA = "0x1089A120")]
		public static bool operator <=(BigInteger bi1, BigInteger bi2)
		{
			return default(bool);
		}

		// Token: 0x06000212 RID: 530 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000212")]
		[Address(RVA = "0x899710", Offset = "0x898B10", VA = "0x10899710")]
		public string ToString(uint radix)
		{
			return null;
		}

		// Token: 0x06000213 RID: 531 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000213")]
		[Address(RVA = "0x8993C0", Offset = "0x8987C0", VA = "0x108993C0")]
		public string ToString(uint radix, string characterSet)
		{
			return null;
		}

		// Token: 0x06000214 RID: 532 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000214")]
		[Address(RVA = "0x898FC0", Offset = "0x8983C0", VA = "0x10898FC0")]
		private void Normalize()
		{
		}

		// Token: 0x06000215 RID: 533 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000215")]
		[Address(RVA = "0x898440", Offset = "0x897840", VA = "0x10898440")]
		public void Clear()
		{
		}

		// Token: 0x06000216 RID: 534 RVA: 0x00002EF8 File Offset: 0x000010F8
		[Token(Token = "0x6000216")]
		[Address(RVA = "0x898B60", Offset = "0x897F60", VA = "0x10898B60", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x06000217 RID: 535 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000217")]
		[Address(RVA = "0x899750", Offset = "0x898B50", VA = "0x10899750", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x06000218 RID: 536 RVA: 0x00002F10 File Offset: 0x00001110
		[Token(Token = "0x6000218")]
		[Address(RVA = "0x898490", Offset = "0x897890", VA = "0x10898490", Slot = "0")]
		public override bool Equals(object o)
		{
			return default(bool);
		}

		// Token: 0x06000219 RID: 537 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000219")]
		[Address(RVA = "0x898F50", Offset = "0x898350", VA = "0x10898F50")]
		public BigInteger ModInverse(BigInteger modulus)
		{
			return null;
		}

		// Token: 0x0600021A RID: 538 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600021A")]
		[Address(RVA = "0x898F60", Offset = "0x898360", VA = "0x10898F60")]
		public BigInteger ModPow(BigInteger exp, BigInteger n)
		{
			return null;
		}

		// Token: 0x0600021B RID: 539 RVA: 0x00002F28 File Offset: 0x00001128
		[Token(Token = "0x600021B")]
		[Address(RVA = "0x898C70", Offset = "0x898070", VA = "0x10898C70")]
		public bool IsProbablePrime()
		{
			return default(bool);
		}

		// Token: 0x0600021C RID: 540 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600021C")]
		[Address(RVA = "0x8987C0", Offset = "0x897BC0", VA = "0x108987C0")]
		public static BigInteger GeneratePseudoPrime(int bits)
		{
			return null;
		}

		// Token: 0x0600021D RID: 541 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600021D")]
		[Address(RVA = "0x898BB0", Offset = "0x897FB0", VA = "0x10898BB0")]
		public void Incr2()
		{
		}

		// Token: 0x0600021E RID: 542 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600021E")]
		[Address(RVA = "0x899790", Offset = "0x898B90", VA = "0x10899790")]
		static BigInteger()
		{
		}

		// Token: 0x0400014F RID: 335
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400014F")]
		private uint length;

		// Token: 0x04000150 RID: 336
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000150")]
		private uint[] data;

		// Token: 0x04000151 RID: 337
		[Token(Token = "0x4000151")]
		internal static readonly uint[] smallPrimes;

		// Token: 0x04000152 RID: 338
		[Token(Token = "0x4000152")]
		private static RandomNumberGenerator rng;

		// Token: 0x0200004F RID: 79
		[Token(Token = "0x200004F")]
		public enum Sign
		{
			// Token: 0x04000154 RID: 340
			[Token(Token = "0x4000154")]
			Negative = -1,
			// Token: 0x04000155 RID: 341
			[Token(Token = "0x4000155")]
			Zero,
			// Token: 0x04000156 RID: 342
			[Token(Token = "0x4000156")]
			Positive
		}

		// Token: 0x02000050 RID: 80
		[Token(Token = "0x2000050")]
		internal sealed class ModulusRing
		{
			// Token: 0x0600021F RID: 543 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600021F")]
			[Address(RVA = "0x8A36F0", Offset = "0x8A2AF0", VA = "0x108A36F0")]
			public ModulusRing(BigInteger modulus)
			{
			}

			// Token: 0x06000220 RID: 544 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000220")]
			[Address(RVA = "0x8A2CE0", Offset = "0x8A20E0", VA = "0x108A2CE0")]
			public void BarrettReduction(BigInteger x)
			{
			}

			// Token: 0x06000221 RID: 545 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x6000221")]
			[Address(RVA = "0x8A3230", Offset = "0x8A2630", VA = "0x108A3230")]
			public BigInteger Multiply(BigInteger a, BigInteger b)
			{
				return null;
			}

			// Token: 0x06000222 RID: 546 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x6000222")]
			[Address(RVA = "0x8A3040", Offset = "0x8A2440", VA = "0x108A3040")]
			public BigInteger Difference(BigInteger a, BigInteger b)
			{
				return null;
			}

			// Token: 0x06000223 RID: 547 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x6000223")]
			[Address(RVA = "0x8A3500", Offset = "0x8A2900", VA = "0x108A3500")]
			public BigInteger Pow(BigInteger a, BigInteger k)
			{
				return null;
			}

			// Token: 0x06000224 RID: 548 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x6000224")]
			[Address(RVA = "0x8A34B0", Offset = "0x8A28B0", VA = "0x108A34B0")]
			public BigInteger Pow(uint b, BigInteger exp)
			{
				return null;
			}

			// Token: 0x04000157 RID: 343
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000157")]
			private BigInteger mod;

			// Token: 0x04000158 RID: 344
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000158")]
			private BigInteger constant;
		}

		// Token: 0x02000051 RID: 81
		[Token(Token = "0x2000051")]
		private sealed class Kernel
		{
			// Token: 0x06000225 RID: 549 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x6000225")]
			[Address(RVA = "0x89C180", Offset = "0x89B580", VA = "0x1089C180")]
			public static BigInteger Subtract(BigInteger big, BigInteger small)
			{
				return null;
			}

			// Token: 0x06000226 RID: 550 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000226")]
			[Address(RVA = "0x89B8C0", Offset = "0x89ACC0", VA = "0x1089B8C0")]
			public static void MinusEq(BigInteger big, BigInteger small)
			{
			}

			// Token: 0x06000227 RID: 551 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000227")]
			[Address(RVA = "0x89BD00", Offset = "0x89B100", VA = "0x1089BD00")]
			public static void PlusEq(BigInteger bi1, BigInteger bi2)
			{
			}

			// Token: 0x06000228 RID: 552 RVA: 0x00002F40 File Offset: 0x00001140
			[Token(Token = "0x6000228")]
			[Address(RVA = "0x89B1E0", Offset = "0x89A5E0", VA = "0x1089B1E0")]
			public static BigInteger.Sign Compare(BigInteger bi1, BigInteger bi2)
			{
				return BigInteger.Sign.Zero;
			}

			// Token: 0x06000229 RID: 553 RVA: 0x00002F58 File Offset: 0x00001158
			[Token(Token = "0x6000229")]
			[Address(RVA = "0x89C0A0", Offset = "0x89B4A0", VA = "0x1089C0A0")]
			public static uint SingleByteDivideInPlace(BigInteger n, uint d)
			{
				return 0U;
			}

			// Token: 0x0600022A RID: 554 RVA: 0x00002F70 File Offset: 0x00001170
			[Token(Token = "0x600022A")]
			[Address(RVA = "0x89A160", Offset = "0x899560", VA = "0x1089A160")]
			public static uint DwordMod(BigInteger n, uint d)
			{
				return 0U;
			}

			// Token: 0x0600022B RID: 555 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x600022B")]
			[Address(RVA = "0x89B320", Offset = "0x89A720", VA = "0x1089B320")]
			public static BigInteger[] DwordDivMod(BigInteger n, uint d)
			{
				return null;
			}

			// Token: 0x0600022C RID: 556 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x600022C")]
			[Address(RVA = "0x89CB90", Offset = "0x89BF90", VA = "0x1089CB90")]
			public static BigInteger[] multiByteDivide(BigInteger bi1, BigInteger bi2)
			{
				return null;
			}

			// Token: 0x0600022D RID: 557 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x600022D")]
			[Address(RVA = "0x89B5C0", Offset = "0x89A9C0", VA = "0x1089B5C0")]
			public static BigInteger LeftShift(BigInteger bi, int n)
			{
				return null;
			}

			// Token: 0x0600022E RID: 558 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x600022E")]
			[Address(RVA = "0x89BE80", Offset = "0x89B280", VA = "0x1089BE80")]
			public static BigInteger RightShift(BigInteger bi, int n)
			{
				return null;
			}

			// Token: 0x0600022F RID: 559 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x600022F")]
			[Address(RVA = "0x89B9C0", Offset = "0x89ADC0", VA = "0x1089B9C0")]
			public static BigInteger MultiplyByDword(BigInteger n, uint f)
			{
				return null;
			}

			// Token: 0x06000230 RID: 560 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000230")]
			[Address(RVA = "0x89BC00", Offset = "0x89B000", VA = "0x1089BC00")]
			public static void Multiply(uint[] x, uint xOffset, uint xLen, uint[] y, uint yOffset, uint yLen, uint[] d, uint dOffset)
			{
			}

			// Token: 0x06000231 RID: 561 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000231")]
			[Address(RVA = "0x89BAE0", Offset = "0x89AEE0", VA = "0x1089BAE0")]
			public static void MultiplyMod2p32pmod(uint[] x, int xOffset, int xLen, uint[] y, int yOffest, int yLen, uint[] d, int dOffset, int mod)
			{
			}

			// Token: 0x06000232 RID: 562 RVA: 0x00002F88 File Offset: 0x00001188
			[Token(Token = "0x6000232")]
			[Address(RVA = "0x89C330", Offset = "0x89B730", VA = "0x1089C330")]
			public static uint modInverse(BigInteger bi, uint modulus)
			{
				return 0U;
			}

			// Token: 0x06000233 RID: 563 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x6000233")]
			[Address(RVA = "0x89C3E0", Offset = "0x89B7E0", VA = "0x1089C3E0")]
			public static BigInteger modInverse(BigInteger bi, BigInteger modulus)
			{
				return null;
			}
		}
	}
}
