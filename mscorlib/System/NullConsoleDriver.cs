using System;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x0200017E RID: 382
	[Token(Token = "0x200017E")]
	internal class NullConsoleDriver : IConsoleDriver
	{
		// Token: 0x06000E8B RID: 3723 RVA: 0x0000C150 File Offset: 0x0000A350
		[Token(Token = "0x6000E8B")]
		[Address(RVA = "0x8351B0", Offset = "0x8345B0", VA = "0x108351B0", Slot = "4")]
		public ConsoleKeyInfo ReadKey(bool intercept)
		{
			return default(ConsoleKeyInfo);
		}

		// Token: 0x06000E8C RID: 3724 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E8C")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public NullConsoleDriver()
		{
		}

		// Token: 0x06000E8D RID: 3725 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000E8D")]
		[Address(RVA = "0x835210", Offset = "0x834610", VA = "0x10835210")]
		static NullConsoleDriver()
		{
		}

		// Token: 0x0400061C RID: 1564
		[Token(Token = "0x400061C")]
		private static readonly ConsoleKeyInfo EmptyConsoleKeyInfo;
	}
}
