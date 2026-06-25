using System;
using Cpp2IlInjected;

namespace System.Net.NetworkInformation
{
	// Token: 0x02000214 RID: 532
	[Token(Token = "0x2000214")]
	internal class MibIPGlobalProperties : UnixIPGlobalProperties
	{
		// Token: 0x06000CCC RID: 3276 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000CCC")]
		[Address(RVA = "0x73E8C0", Offset = "0x73DCC0", VA = "0x1073E8C0")]
		public MibIPGlobalProperties(string procDir)
		{
		}

		// Token: 0x06000CCD RID: 3277 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000CCD")]
		[Address(RVA = "0x73E840", Offset = "0x73DC40", VA = "0x1073E840")]
		static MibIPGlobalProperties()
		{
		}

		// Token: 0x04000961 RID: 2401
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000961")]
		public readonly string StatisticsFile;

		// Token: 0x04000962 RID: 2402
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000962")]
		public readonly string StatisticsFileIPv6;

		// Token: 0x04000963 RID: 2403
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000963")]
		public readonly string TcpFile;

		// Token: 0x04000964 RID: 2404
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000964")]
		public readonly string Tcp6File;

		// Token: 0x04000965 RID: 2405
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000965")]
		public readonly string UdpFile;

		// Token: 0x04000966 RID: 2406
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000966")]
		public readonly string Udp6File;

		// Token: 0x04000967 RID: 2407
		[Token(Token = "0x4000967")]
		private static readonly char[] wsChars;
	}
}
