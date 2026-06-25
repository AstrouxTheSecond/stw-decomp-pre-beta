using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography
{
	// Token: 0x020003D6 RID: 982
	[Token(Token = "0x20003D6")]
	internal static class Utils
	{
		// Token: 0x17000461 RID: 1121
		// (get) Token: 0x06002019 RID: 8217 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000461")]
		internal static RNGCryptoServiceProvider StaticRandomNumberGenerator
		{
			[Token(Token = "0x6002019")]
			[Address(RVA = "0xABFCC0", Offset = "0xABF0C0", VA = "0x10ABFCC0")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600201A RID: 8218 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600201A")]
		[Address(RVA = "0xABF9D0", Offset = "0xABEDD0", VA = "0x10ABF9D0")]
		internal static byte[] GenerateRandom(int keySize)
		{
			return null;
		}

		// Token: 0x0600201B RID: 8219 RVA: 0x00013E90 File Offset: 0x00012090
		[Token(Token = "0x600201B")]
		[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160")]
		internal static bool HasAlgorithm(int dwCalg, int dwKeySize)
		{
			return default(bool);
		}

		// Token: 0x0600201C RID: 8220 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600201C")]
		[Address(RVA = "0xABF7B0", Offset = "0xABEBB0", VA = "0x10ABF7B0")]
		internal static string DiscardWhiteSpaces(string inputBuffer)
		{
			return null;
		}

		// Token: 0x0600201D RID: 8221 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600201D")]
		[Address(RVA = "0xABF630", Offset = "0xABEA30", VA = "0x10ABF630")]
		internal static string DiscardWhiteSpaces(string inputBuffer, int inputOffset, int inputCount)
		{
			return null;
		}

		// Token: 0x0600201E RID: 8222 RVA: 0x00013EA8 File Offset: 0x000120A8
		[Token(Token = "0x600201E")]
		[Address(RVA = "0xABF2D0", Offset = "0xABE6D0", VA = "0x10ABF2D0")]
		internal static int ConvertByteArrayToInt(byte[] input)
		{
			return 0;
		}

		// Token: 0x0600201F RID: 8223 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600201F")]
		[Address(RVA = "0xABF320", Offset = "0xABE720", VA = "0x10ABF320")]
		internal static byte[] ConvertIntToByteArray(int dwInput)
		{
			return null;
		}

		// Token: 0x06002020 RID: 8224 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002020")]
		[Address(RVA = "0xABF910", Offset = "0xABED10", VA = "0x10ABF910")]
		internal static byte[] FixupKeyParity(byte[] key)
		{
			return null;
		}

		// Token: 0x06002021 RID: 8225 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002021")]
		[Address(RVA = "0xABF440", Offset = "0xABE840", VA = "0x10ABF440")]
		internal unsafe static void DWORDFromLittleEndian(uint* x, int digits, byte* block)
		{
		}

		// Token: 0x06002022 RID: 8226 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002022")]
		[Address(RVA = "0xABF560", Offset = "0xABE960", VA = "0x10ABF560")]
		internal static void DWORDToLittleEndian(byte[] block, uint[] x, int digits)
		{
		}

		// Token: 0x06002023 RID: 8227 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002023")]
		[Address(RVA = "0xABF3F0", Offset = "0xABE7F0", VA = "0x10ABF3F0")]
		internal unsafe static void DWORDFromBigEndian(uint* x, int digits, byte* block)
		{
		}

		// Token: 0x06002024 RID: 8228 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002024")]
		[Address(RVA = "0xABF490", Offset = "0xABE890", VA = "0x10ABF490")]
		internal static void DWORDToBigEndian(byte[] block, uint[] x, int digits)
		{
		}

		// Token: 0x06002025 RID: 8229 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002025")]
		[Address(RVA = "0xABFA40", Offset = "0xABEE40", VA = "0x10ABFA40")]
		internal unsafe static void QuadWordFromBigEndian(ulong* x, int digits, byte* block)
		{
		}

		// Token: 0x06002026 RID: 8230 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002026")]
		[Address(RVA = "0xABFB00", Offset = "0xABEF00", VA = "0x10ABFB00")]
		internal static void QuadWordToBigEndian(byte[] block, ulong[] x, int digits)
		{
		}

		// Token: 0x06002027 RID: 8231 RVA: 0x00013EC0 File Offset: 0x000120C0
		[Token(Token = "0x6002027")]
		[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0")]
		internal static bool _ProduceLegacyHmacValues()
		{
			return default(bool);
		}

		// Token: 0x04001234 RID: 4660
		[Token(Token = "0x4001234")]
		private static RNGCryptoServiceProvider _rng;
	}
}
