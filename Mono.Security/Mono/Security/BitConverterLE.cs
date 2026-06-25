using System;
using Cpp2IlInjected;

namespace Mono.Security
{
	// Token: 0x02000005 RID: 5
	[Token(Token = "0x2000005")]
	internal sealed class BitConverterLE
	{
		// Token: 0x06000019 RID: 25 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000019")]
		[Address(RVA = "0xBFAA60", Offset = "0xBF9E60", VA = "0x10BFAA60")]
		private unsafe static byte[] GetUIntBytes(byte* bytes)
		{
			return null;
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600001A")]
		[Address(RVA = "0xBFAB90", Offset = "0xBF9F90", VA = "0x10BFAB90")]
		private unsafe static byte[] GetULongBytes(byte* bytes)
		{
			return null;
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600001B")]
		[Address(RVA = "0xBFAA20", Offset = "0xBF9E20", VA = "0x10BFAA20")]
		internal static byte[] GetBytes(int value)
		{
			return null;
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600001C")]
		[Address(RVA = "0xBFAA40", Offset = "0xBF9E40", VA = "0x10BFAA40")]
		internal static byte[] GetBytes(long value)
		{
			return null;
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600001D")]
		[Address(RVA = "0xBFB030", Offset = "0xBFA430", VA = "0x10BFB030")]
		private unsafe static void UShortFromBytes(byte* dst, byte[] src, int startIndex)
		{
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600001E")]
		[Address(RVA = "0xBFAEE0", Offset = "0xBFA2E0", VA = "0x10BFAEE0")]
		private unsafe static void UIntFromBytes(byte* dst, byte[] src, int startIndex)
		{
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002100 File Offset: 0x00000300
		[Token(Token = "0x600001F")]
		[Address(RVA = "0xBFADD0", Offset = "0xBFA1D0", VA = "0x10BFADD0")]
		internal static ushort ToUInt16(byte[] value, int startIndex)
		{
			return 0;
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002118 File Offset: 0x00000318
		[Token(Token = "0x6000020")]
		[Address(RVA = "0xBFAEB0", Offset = "0xBFA2B0", VA = "0x10BFAEB0")]
		internal static uint ToUInt32(byte[] value, int startIndex)
		{
			return 0U;
		}
	}
}
