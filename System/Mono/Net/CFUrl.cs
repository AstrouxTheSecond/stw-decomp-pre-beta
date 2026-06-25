using System;
using Cpp2IlInjected;

namespace Mono.Net
{
	// Token: 0x02000045 RID: 69
	[Token(Token = "0x2000045")]
	internal class CFUrl : CFObject
	{
		// Token: 0x060000EA RID: 234 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000EA")]
		[Address(RVA = "0x5D2650", Offset = "0x5D1A50", VA = "0x105D2650")]
		public CFUrl(IntPtr handle, bool own)
		{
		}

		// Token: 0x060000EB RID: 235
		[Token(Token = "0x60000EB")]
		[Address(RVA = "0x5D5E70", Offset = "0x5D5270", VA = "0x105D5E70")]
		private static extern IntPtr CFURLCreateWithString(IntPtr allocator, IntPtr str, IntPtr baseURL);

		// Token: 0x060000EC RID: 236 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000EC")]
		[Address(RVA = "0x5D5ED0", Offset = "0x5D52D0", VA = "0x105D5ED0")]
		public static CFUrl Create(string absolute)
		{
			return null;
		}
	}
}
