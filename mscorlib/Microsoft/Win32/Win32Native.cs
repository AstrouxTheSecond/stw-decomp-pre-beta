using System;
using Cpp2IlInjected;

namespace Microsoft.Win32
{
	// Token: 0x0200006D RID: 109
	[Token(Token = "0x200006D")]
	internal static class Win32Native
	{
		// Token: 0x060002BA RID: 698 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60002BA")]
		[Address(RVA = "0x8ACF50", Offset = "0x8AC350", VA = "0x108ACF50")]
		public static string GetMessage(int hr)
		{
			return null;
		}

		// Token: 0x060002BB RID: 699 RVA: 0x00003258 File Offset: 0x00001458
		[Token(Token = "0x60002BB")]
		[Address(RVA = "0x8ACFA0", Offset = "0x8AC3A0", VA = "0x108ACFA0")]
		public static int MakeHRFromErrorCode(int errorCode)
		{
			return 0;
		}

		// Token: 0x060002BC RID: 700
		[Token(Token = "0x60002BC")]
		[Address(RVA = "0x8ACEF0", Offset = "0x8AC2F0", VA = "0x108ACEF0")]
		internal static extern uint GetCurrentProcessId();

		// Token: 0x0200006E RID: 110
		[Token(Token = "0x200006E")]
		internal class WIN32_FIND_DATA
		{
			// Token: 0x060002BD RID: 701 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60002BD")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public WIN32_FIND_DATA()
			{
			}

			// Token: 0x040001AF RID: 431
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40001AF")]
			internal int dwFileAttributes;

			// Token: 0x040001B0 RID: 432
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40001B0")]
			internal string cFileName;
		}
	}
}
