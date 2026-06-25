using System;
using Cpp2IlInjected;

namespace Mono.Security
{
	// Token: 0x02000030 RID: 48
	[Token(Token = "0x2000030")]
	internal sealed class BitConverterLE
	{
		// Token: 0x060000E9 RID: 233 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60000E9")]
		[Address(RVA = "0x921F90", Offset = "0x921390", VA = "0x10921F90")]
		private unsafe static byte[] GetUIntBytes(byte* bytes)
		{
			return null;
		}

		// Token: 0x060000EA RID: 234 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60000EA")]
		[Address(RVA = "0x9220C0", Offset = "0x9214C0", VA = "0x109220C0")]
		private unsafe static byte[] GetULongBytes(byte* bytes)
		{
			return null;
		}

		// Token: 0x060000EB RID: 235 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60000EB")]
		[Address(RVA = "0x921F70", Offset = "0x921370", VA = "0x10921F70")]
		internal static byte[] GetBytes(int value)
		{
			return null;
		}

		// Token: 0x060000EC RID: 236 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60000EC")]
		[Address(RVA = "0x921F70", Offset = "0x921370", VA = "0x10921F70")]
		internal static byte[] GetBytes(float value)
		{
			return null;
		}

		// Token: 0x060000ED RID: 237 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60000ED")]
		[Address(RVA = "0x921F50", Offset = "0x921350", VA = "0x10921F50")]
		internal static byte[] GetBytes(double value)
		{
			return null;
		}

		// Token: 0x060000EE RID: 238 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000EE")]
		[Address(RVA = "0x9223F0", Offset = "0x9217F0", VA = "0x109223F0")]
		private unsafe static void UIntFromBytes(byte* dst, byte[] src, int startIndex)
		{
		}

		// Token: 0x060000EF RID: 239 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000EF")]
		[Address(RVA = "0x922540", Offset = "0x921940", VA = "0x10922540")]
		private unsafe static void ULongFromBytes(byte* dst, byte[] src, int startIndex)
		{
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x00002910 File Offset: 0x00000B10
		[Token(Token = "0x60000F0")]
		[Address(RVA = "0x9223C0", Offset = "0x9217C0", VA = "0x109223C0")]
		internal static float ToSingle(byte[] value, int startIndex)
		{
			return 0f;
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x00002928 File Offset: 0x00000B28
		[Token(Token = "0x60000F1")]
		[Address(RVA = "0x922300", Offset = "0x921700", VA = "0x10922300")]
		internal static double ToDouble(byte[] value, int startIndex)
		{
			return 0.0;
		}
	}
}
