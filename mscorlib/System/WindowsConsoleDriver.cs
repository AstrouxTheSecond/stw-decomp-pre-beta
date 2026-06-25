using System;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x020001B0 RID: 432
	[Token(Token = "0x20001B0")]
	internal class WindowsConsoleDriver : IConsoleDriver
	{
		// Token: 0x06000FCF RID: 4047 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000FCF")]
		[Address(RVA = "0xFFC130", Offset = "0xFFB530", VA = "0x10FFC130")]
		public WindowsConsoleDriver()
		{
		}

		// Token: 0x06000FD0 RID: 4048 RVA: 0x0000CAE0 File Offset: 0x0000ACE0
		[Token(Token = "0x6000FD0")]
		[Address(RVA = "0xFFBF40", Offset = "0xFFB340", VA = "0x10FFBF40", Slot = "4")]
		public ConsoleKeyInfo ReadKey(bool intercept)
		{
			return default(ConsoleKeyInfo);
		}

		// Token: 0x06000FD1 RID: 4049 RVA: 0x0000CAF8 File Offset: 0x0000ACF8
		[Token(Token = "0x6000FD1")]
		[Address(RVA = "0xFFBE50", Offset = "0xFFB250", VA = "0x10FFBE50")]
		private static bool IsModifierKey(short virtualKeyCode)
		{
			return default(bool);
		}

		// Token: 0x06000FD2 RID: 4050
		[Token(Token = "0x6000FD2")]
		[Address(RVA = "0xFFBDE0", Offset = "0xFFB1E0", VA = "0x10FFBDE0")]
		private static extern IntPtr GetStdHandle(Handles handle);

		// Token: 0x06000FD3 RID: 4051
		[Token(Token = "0x6000FD3")]
		[Address(RVA = "0xFFBD70", Offset = "0xFFB170", VA = "0x10FFBD70")]
		private static extern bool GetConsoleScreenBufferInfo(IntPtr handle, out ConsoleScreenBufferInfo info);

		// Token: 0x06000FD4 RID: 4052
		[Token(Token = "0x6000FD4")]
		[Address(RVA = "0xFFBE80", Offset = "0xFFB280", VA = "0x10FFBE80")]
		private static extern bool ReadConsoleInput(IntPtr handle, out InputRecord record, int length, out int nread);

		// Token: 0x040008A2 RID: 2210
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40008A2")]
		private IntPtr inputHandle;

		// Token: 0x040008A3 RID: 2211
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40008A3")]
		private IntPtr outputHandle;

		// Token: 0x040008A4 RID: 2212
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40008A4")]
		private short defaultAttribute;
	}
}
