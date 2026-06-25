using System;
using System.Text;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x0200015B RID: 347
	[Token(Token = "0x200015B")]
	internal static class ParseNumbers
	{
		// Token: 0x06000DEE RID: 3566 RVA: 0x0000BD60 File Offset: 0x00009F60
		[Token(Token = "0x6000DEE")]
		[Address(RVA = "0xB09E50", Offset = "0xB09250", VA = "0x10B09E50")]
		public static int StringToInt(string value, int fromBase, int flags)
		{
			return 0;
		}

		// Token: 0x06000DEF RID: 3567 RVA: 0x0000BD78 File Offset: 0x00009F78
		[Token(Token = "0x6000DEF")]
		[Address(RVA = "0xB09E80", Offset = "0xB09280", VA = "0x10B09E80")]
		public unsafe static int StringToInt(string value, int fromBase, int flags, int* parsePos)
		{
			return 0;
		}

		// Token: 0x06000DF0 RID: 3568 RVA: 0x0000BD90 File Offset: 0x00009F90
		[Token(Token = "0x6000DF0")]
		[Address(RVA = "0xB0A5E0", Offset = "0xB099E0", VA = "0x10B0A5E0")]
		public static long StringToLong(string value, int fromBase, int flags)
		{
			return 0L;
		}

		// Token: 0x06000DF1 RID: 3569 RVA: 0x0000BDA8 File Offset: 0x00009FA8
		[Token(Token = "0x6000DF1")]
		[Address(RVA = "0xB0A1D0", Offset = "0xB095D0", VA = "0x10B0A1D0")]
		public unsafe static long StringToLong(string value, int fromBase, int flags, int* parsePos)
		{
			return 0L;
		}

		// Token: 0x06000DF2 RID: 3570 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000DF2")]
		[Address(RVA = "0xB09A30", Offset = "0xB08E30", VA = "0x10B09A30")]
		public static string IntToString(int value, int toBase, int width, char paddingChar, int flags)
		{
			return null;
		}

		// Token: 0x06000DF3 RID: 3571 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DF3")]
		[Address(RVA = "0xB09990", Offset = "0xB08D90", VA = "0x10B09990")]
		private static void EndianSwap(ref byte[] value)
		{
		}

		// Token: 0x06000DF4 RID: 3572 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000DF4")]
		[Address(RVA = "0xB096D0", Offset = "0xB08AD0", VA = "0x10B096D0")]
		private static StringBuilder ConvertToBase2(byte[] value)
		{
			return null;
		}

		// Token: 0x06000DF5 RID: 3573 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000DF5")]
		[Address(RVA = "0xB097E0", Offset = "0xB08BE0", VA = "0x10B097E0")]
		private static StringBuilder ConvertToBase8(byte[] value)
		{
			return null;
		}

		// Token: 0x06000DF6 RID: 3574 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000DF6")]
		[Address(RVA = "0xB09570", Offset = "0xB08970", VA = "0x10B09570")]
		private static StringBuilder ConvertToBase16(byte[] value)
		{
			return null;
		}
	}
}
