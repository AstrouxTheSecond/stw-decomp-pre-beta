using System;
using Cpp2IlInjected;

namespace System.Net.NetworkInformation
{
	// Token: 0x02000217 RID: 535
	[Token(Token = "0x2000217")]
	internal struct Win32_FIXED_INFO
	{
		// Token: 0x0400096A RID: 2410
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400096A")]
		public string HostName;

		// Token: 0x0400096B RID: 2411
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x400096B")]
		public string DomainName;

		// Token: 0x0400096C RID: 2412
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400096C")]
		public IntPtr CurrentDnsServer;

		// Token: 0x0400096D RID: 2413
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400096D")]
		public Win32_IP_ADDR_STRING DnsServerList;

		// Token: 0x0400096E RID: 2414
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400096E")]
		public NetBiosNodeType NodeType;

		// Token: 0x0400096F RID: 2415
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400096F")]
		public string ScopeId;

		// Token: 0x04000970 RID: 2416
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000970")]
		public uint EnableRouting;

		// Token: 0x04000971 RID: 2417
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000971")]
		public uint EnableProxy;

		// Token: 0x04000972 RID: 2418
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000972")]
		public uint EnableDns;
	}
}
