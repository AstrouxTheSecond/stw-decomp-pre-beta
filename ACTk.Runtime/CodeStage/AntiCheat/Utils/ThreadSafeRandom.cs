using System;
using Cpp2IlInjected;

namespace CodeStage.AntiCheat.Utils
{
	// Token: 0x02000005 RID: 5
	[Token(Token = "0x2000005")]
	internal class ThreadSafeRandom
	{
		// Token: 0x06000017 RID: 23 RVA: 0x0000212C File Offset: 0x0000032C
		[Token(Token = "0x6000017")]
		[Address(RVA = "0xFD7A40", Offset = "0xFD6E40", VA = "0x10FD7A40")]
		public static int Next(int minInclusive, int maxExclusive)
		{
			return 0;
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002144 File Offset: 0x00000344
		[Token(Token = "0x6000018")]
		[Address(RVA = "0xFD7720", Offset = "0xFD6B20", VA = "0x10FD7720")]
		public static long NextLong(long minInclusive, long maxExclusive)
		{
			return 0L;
		}

		// Token: 0x06000019 RID: 25 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000019")]
		[Address(RVA = "0xFD7230", Offset = "0xFD6630", VA = "0x10FD7230")]
		public static void NextBytes(byte[] buffer)
		{
		}

		// Token: 0x0600001A RID: 26 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x600001A")]
		[Address(RVA = "0xFD7420", Offset = "0xFD6820", VA = "0x10FD7420")]
		public static void NextChars(char[] buffer)
		{
		}

		// Token: 0x0600001B RID: 27 RVA: 0x0000215C File Offset: 0x0000035C
		[Token(Token = "0x600001B")]
		[Address(RVA = "0xFD79A0", Offset = "0xFD6DA0", VA = "0x10FD79A0")]
		public static int Next()
		{
			return 0;
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00002174 File Offset: 0x00000374
		[Token(Token = "0x600001C")]
		[Address(RVA = "0xFD79F0", Offset = "0xFD6DF0", VA = "0x10FD79F0")]
		public static int Next(int maxExclusive)
		{
			return 0;
		}

		// Token: 0x0600001D RID: 29 RVA: 0x0000218C File Offset: 0x0000038C
		[Token(Token = "0x600001D")]
		[Address(RVA = "0xFD7940", Offset = "0xFD6D40", VA = "0x10FD7940")]
		private static long NextLong(Random random, long minInclusive, long maxExclusive)
		{
			return 0L;
		}

		// Token: 0x0600001E RID: 30 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x600001E")]
		[Address(RVA = "0xFD76B0", Offset = "0xFD6AB0", VA = "0x10FD76B0")]
		private static void NextChars(Random random, char[] buffer)
		{
		}

		// Token: 0x0600001F RID: 31 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x600001F")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public ThreadSafeRandom()
		{
		}

		// Token: 0x06000020 RID: 32 RVA: 0x0000212A File Offset: 0x0000032A
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000020")]
		[Address(RVA = "0xFD7C30", Offset = "0xFD7030", VA = "0x10FD7C30")]
		static ThreadSafeRandom()
		{
		}

		// Token: 0x04000002 RID: 2
		[Token(Token = "0x4000002")]
		private static readonly Random Global;

		// Token: 0x04000003 RID: 3
		[Token(Token = "0x4000003")]
		[ThreadStatic]
		private static Random local;
	}
}
