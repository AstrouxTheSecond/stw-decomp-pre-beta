using System;
using System.Globalization;
using System.Text;
using Cpp2IlInjected;

namespace System.Numerics
{
	// Token: 0x02000006 RID: 6
	[Token(Token = "0x2000006")]
	internal static class BigNumber
	{
		// Token: 0x0600004C RID: 76 RVA: 0x000024A8 File Offset: 0x000006A8
		[Token(Token = "0x600004C")]
		[Address(RVA = "0x101D410", Offset = "0x101C810", VA = "0x1101D410")]
		internal static bool TryValidateParseStyleInteger(NumberStyles style, out ArgumentException e)
		{
			return default(bool);
		}

		// Token: 0x0600004D RID: 77 RVA: 0x000024C0 File Offset: 0x000006C0
		[Token(Token = "0x600004D")]
		[Address(RVA = "0x101D230", Offset = "0x101C630", VA = "0x1101D230")]
		internal static bool TryParseBigInteger(ReadOnlySpan<char> value, NumberStyles style, NumberFormatInfo info, out BigInteger result)
		{
			return default(bool);
		}

		// Token: 0x0600004E RID: 78 RVA: 0x000024D8 File Offset: 0x000006D8
		[Token(Token = "0x600004E")]
		[Address(RVA = "0x101CDE0", Offset = "0x101C1E0", VA = "0x1101CDE0")]
		internal static BigInteger ParseBigInteger(string value, NumberStyles style, NumberFormatInfo info)
		{
			return default(BigInteger);
		}

		// Token: 0x0600004F RID: 79 RVA: 0x000024F0 File Offset: 0x000006F0
		[Token(Token = "0x600004F")]
		[Address(RVA = "0x101BDD0", Offset = "0x101B1D0", VA = "0x1101BDD0")]
		private static ReadOnlySpan<char> AsReadOnlySpan(string s)
		{
			return default(ReadOnlySpan<char>);
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00002508 File Offset: 0x00000708
		[Token(Token = "0x6000050")]
		[Address(RVA = "0x101D020", Offset = "0x101C420", VA = "0x1101D020")]
		internal static BigInteger ParseBigInteger(ReadOnlySpan<char> value, NumberStyles style, NumberFormatInfo info)
		{
			return default(BigInteger);
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00002520 File Offset: 0x00000720
		[Token(Token = "0x6000051")]
		[Address(RVA = "0x101C9E0", Offset = "0x101BDE0", VA = "0x1101C9E0")]
		private static bool HexNumberToBigInteger(ref BigNumber.BigNumberBuffer number, ref BigInteger value)
		{
			return default(bool);
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00002538 File Offset: 0x00000738
		[Token(Token = "0x6000052")]
		[Address(RVA = "0x101CBF0", Offset = "0x101BFF0", VA = "0x1101CBF0")]
		private static bool NumberToBigInteger(ref BigNumber.BigNumberBuffer number, ref BigInteger value)
		{
			return default(bool);
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00002550 File Offset: 0x00000750
		[Token(Token = "0x6000053")]
		[Address(RVA = "0x101D100", Offset = "0x101C500", VA = "0x1101D100")]
		internal static char ParseFormatSpecifier(string format, out int digits)
		{
			return '\0';
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000054")]
		[Address(RVA = "0x101BF20", Offset = "0x101B320", VA = "0x1101BF20")]
		private static string FormatBigIntegerToHexString(BigInteger value, char format, int digits, NumberFormatInfo info)
		{
			return null;
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000055")]
		[Address(RVA = "0x101C160", Offset = "0x101B560", VA = "0x1101C160")]
		internal static string FormatBigInteger(BigInteger value, string format, NumberFormatInfo info)
		{
			return null;
		}

		// Token: 0x02000007 RID: 7
		[Token(Token = "0x2000007")]
		private struct BigNumberBuffer
		{
			// Token: 0x06000056 RID: 86 RVA: 0x00002568 File Offset: 0x00000768
			[Token(Token = "0x6000056")]
			[Address(RVA = "0x101BD80", Offset = "0x101B180", VA = "0x1101BD80")]
			public static BigNumber.BigNumberBuffer Create()
			{
				return default(BigNumber.BigNumberBuffer);
			}

			// Token: 0x04000010 RID: 16
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000010")]
			public StringBuilder digits;

			// Token: 0x04000011 RID: 17
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x4000011")]
			public int precision;

			// Token: 0x04000012 RID: 18
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000012")]
			public int scale;

			// Token: 0x04000013 RID: 19
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000013")]
			public bool sign;
		}
	}
}
