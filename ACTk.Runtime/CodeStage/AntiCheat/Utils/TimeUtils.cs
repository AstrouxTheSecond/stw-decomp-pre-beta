using System;
using Cpp2IlInjected;

namespace CodeStage.AntiCheat.Utils
{
	// Token: 0x02000006 RID: 6
	[Token(Token = "0x2000006")]
	internal class TimeUtils
	{
		// Token: 0x06000021 RID: 33 RVA: 0x000021A4 File Offset: 0x000003A4
		[Token(Token = "0x6000021")]
		[Address(RVA = "0xFD7CD0", Offset = "0xFD70D0", VA = "0x10FD7CD0")]
		public static long GetReliableTicks()
		{
			return 0L;
		}

		// Token: 0x06000022 RID: 34 RVA: 0x000021BC File Offset: 0x000003BC
		[Token(Token = "0x6000022")]
		[Address(RVA = "0xFD7C80", Offset = "0xFD7080", VA = "0x10FD7C80")]
		public static long GetEnvironmentTicks()
		{
			return 0L;
		}

		// Token: 0x06000023 RID: 35 RVA: 0x000021D4 File Offset: 0x000003D4
		[Token(Token = "0x6000023")]
		[Address(RVA = "0xFD7CA0", Offset = "0xFD70A0", VA = "0x10FD7CA0")]
		public static long GetRealtimeTicks()
		{
			return 0L;
		}

		// Token: 0x06000024 RID: 36 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000024")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public TimeUtils()
		{
		}

		// Token: 0x04000004 RID: 4
		[Token(Token = "0x4000004")]
		public const long TicksPerSecond = 10000000L;
	}
}
