using System;
using Cpp2IlInjected;

namespace Mono.Net
{
	// Token: 0x02000040 RID: 64
	[Token(Token = "0x2000040")]
	internal class CFNumber : CFObject
	{
		// Token: 0x060000DA RID: 218
		[Token(Token = "0x60000DA")]
		[Address(RVA = "0x5D41A0", Offset = "0x5D35A0", VA = "0x105D41A0")]
		private static extern bool CFNumberGetValue(IntPtr handle, IntPtr type, out int value);

		// Token: 0x060000DB RID: 219 RVA: 0x00002310 File Offset: 0x00000510
		[Token(Token = "0x60000DB")]
		[Address(RVA = "0x5D40F0", Offset = "0x5D34F0", VA = "0x105D40F0")]
		public static int AsInt32(IntPtr handle)
		{
			return 0;
		}
	}
}
