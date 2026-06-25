using System;
using Cpp2IlInjected;

namespace System.Net.NetworkInformation
{
	// Token: 0x02000218 RID: 536
	[Token(Token = "0x2000218")]
	internal struct Win32_IP_ADDR_STRING
	{
		// Token: 0x04000973 RID: 2419
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000973")]
		public IntPtr Next;

		// Token: 0x04000974 RID: 2420
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000974")]
		public string IpAddress;

		// Token: 0x04000975 RID: 2421
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000975")]
		public string IpMask;

		// Token: 0x04000976 RID: 2422
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000976")]
		public uint Context;
	}
}
