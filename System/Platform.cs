using System;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x02000091 RID: 145
	[Token(Token = "0x2000091")]
	internal static class Platform
	{
		// Token: 0x060002BA RID: 698
		[Token(Token = "0x60002BA")]
		[Address(RVA = "0x5485D0", Offset = "0x5479D0", VA = "0x105485D0")]
		private static extern int uname(IntPtr buf);

		// Token: 0x060002BB RID: 699 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002BB")]
		[Address(RVA = "0x548300", Offset = "0x547700", VA = "0x10548300")]
		private static void CheckOS()
		{
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060002BC RID: 700 RVA: 0x00003060 File Offset: 0x00001260
		[Token(Token = "0x17000070")]
		public static bool IsMacOS
		{
			[Token(Token = "0x60002BC")]
			[Address(RVA = "0x548500", Offset = "0x547900", VA = "0x10548500")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x04000240 RID: 576
		[Token(Token = "0x4000240")]
		private static bool checkedOS;

		// Token: 0x04000241 RID: 577
		[Token(Token = "0x4000241")]
		private static bool isMacOS;

		// Token: 0x04000242 RID: 578
		[Token(Token = "0x4000242")]
		private static bool isFreeBSD;
	}
}
