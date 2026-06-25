using System;
using Cpp2IlInjected;

namespace CodeStage.AntiCheat.Utils
{
	// Token: 0x02000004 RID: 4
	[Token(Token = "0x2000004")]
	internal static class StringUtils
	{
		// Token: 0x06000010 RID: 16 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000010")]
		[Address(RVA = "0xFD7040", Offset = "0xFD6440", VA = "0x10FD7040")]
		public static byte[] CharsToBytes(char[] input)
		{
			return null;
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000011")]
		[Address(RVA = "0xFD71A0", Offset = "0xFD65A0", VA = "0x10FD71A0")]
		public static byte[] StringToBytes(string input)
		{
			return null;
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000012")]
		[Address(RVA = "0xFD6F80", Offset = "0xFD6380", VA = "0x10FD6F80")]
		public static char[] BytesToChars(byte[] input)
		{
			return null;
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000013")]
		[Address(RVA = "0xFD7000", Offset = "0xFD6400", VA = "0x10FD7000")]
		public static string BytesToString(byte[] input)
		{
			return null;
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000014")]
		[Address(RVA = "0xFD6FC0", Offset = "0xFD63C0", VA = "0x10FD6FC0")]
		public static string BytesToString(byte[] input, int index, int count)
		{
			return null;
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000015")]
		[Address(RVA = "0xFD7080", Offset = "0xFD6480", VA = "0x10FD7080")]
		public static string HashBytesToHexString(byte[] input)
		{
			return null;
		}

		// Token: 0x06000016 RID: 22 RVA: 0x0000212A File Offset: 0x0000032A
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000016")]
		[Address(RVA = "0xFD71E0", Offset = "0xFD65E0", VA = "0x10FD71E0")]
		static StringUtils()
		{
		}

		// Token: 0x04000001 RID: 1
		[Token(Token = "0x4000001")]
		private static readonly char[] HexArray;
	}
}
