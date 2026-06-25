using System;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x02000166 RID: 358
	[Token(Token = "0x2000166")]
	internal static class ConsoleDriver
	{
		// Token: 0x06000E1D RID: 3613 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E1D")]
		[Address(RVA = "0x723F60", Offset = "0x723360", VA = "0x10723F60")]
		static ConsoleDriver()
		{
		}

		// Token: 0x06000E1E RID: 3614 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000E1E")]
		[Address(RVA = "0x723D70", Offset = "0x723170", VA = "0x10723D70")]
		private static IConsoleDriver CreateNullConsoleDriver()
		{
			return null;
		}

		// Token: 0x06000E1F RID: 3615 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000E1F")]
		[Address(RVA = "0x723E00", Offset = "0x723200", VA = "0x10723E00")]
		private static IConsoleDriver CreateWindowsConsoleDriver()
		{
			return null;
		}

		// Token: 0x06000E20 RID: 3616 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000E20")]
		[Address(RVA = "0x723DB0", Offset = "0x7231B0", VA = "0x10723DB0")]
		private static IConsoleDriver CreateTermInfoDriver(string term)
		{
			return null;
		}

		// Token: 0x06000E21 RID: 3617 RVA: 0x0000BE68 File Offset: 0x0000A068
		[Token(Token = "0x6000E21")]
		[Address(RVA = "0x723E60", Offset = "0x723260", VA = "0x10723E60")]
		public static ConsoleKeyInfo ReadKey(bool intercept)
		{
			return default(ConsoleKeyInfo);
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x06000E22 RID: 3618 RVA: 0x0000BE80 File Offset: 0x0000A080
		[Token(Token = "0x17000153")]
		public static bool IsConsole
		{
			[Token(Token = "0x6000E22")]
			[Address(RVA = "0x724030", Offset = "0x723430", VA = "0x10724030")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000E23 RID: 3619 RVA: 0x0000BE98 File Offset: 0x0000A098
		[Token(Token = "0x6000E23")]
		[Address(RVA = "0x723E50", Offset = "0x723250", VA = "0x10723E50")]
		private static bool Isatty(IntPtr handle)
		{
			return default(bool);
		}

		// Token: 0x06000E24 RID: 3620 RVA: 0x0000BEB0 File Offset: 0x0000A0B0
		[Token(Token = "0x6000E24")]
		[Address(RVA = "0x723E40", Offset = "0x723240", VA = "0x10723E40")]
		internal static int InternalKeyAvailable(int ms_timeout)
		{
			return 0;
		}

		// Token: 0x06000E25 RID: 3621 RVA: 0x0000BEC8 File Offset: 0x0000A0C8
		[Token(Token = "0x6000E25")]
		[Address(RVA = "0x723F40", Offset = "0x723340", VA = "0x10723F40")]
		internal unsafe static bool TtySetup(string keypadXmit, string teardown, out byte[] control_characters, out int* address)
		{
			return default(bool);
		}

		// Token: 0x06000E26 RID: 3622 RVA: 0x0000BEE0 File Offset: 0x0000A0E0
		[Token(Token = "0x6000E26")]
		[Address(RVA = "0x723F30", Offset = "0x723330", VA = "0x10723F30")]
		internal static bool SetEcho(bool wantEcho)
		{
			return default(bool);
		}

		// Token: 0x040005E9 RID: 1513
		[Token(Token = "0x40005E9")]
		internal static IConsoleDriver driver;

		// Token: 0x040005EA RID: 1514
		[Token(Token = "0x40005EA")]
		private static bool is_console;

		// Token: 0x040005EB RID: 1515
		[Token(Token = "0x40005EB")]
		private static bool called_isatty;
	}
}
