using System;
using Cpp2IlInjected;

namespace kcp2k
{
	// Token: 0x02000016 RID: 22
	[Token(Token = "0x2000011")]
	public static class Utils
	{
		// Token: 0x0600006D RID: 109 RVA: 0x0000227C File Offset: 0x0000047C
		[Token(Token = "0x6000062")]
		[Address(RVA = "0x1028040", Offset = "0x1027440", VA = "0x11028040")]
		public static int Clamp(int value, int min, int max)
		{
			return 0;
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00002294 File Offset: 0x00000494
		[Token(Token = "0x6000063")]
		[Address(RVA = "0x1028280", Offset = "0x1027680", VA = "0x11028280")]
		public static int Encode8u(byte[] p, int offset, byte c)
		{
			return 0;
		}

		// Token: 0x0600006F RID: 111 RVA: 0x000022AC File Offset: 0x000004AC
		[Token(Token = "0x6000064")]
		[Address(RVA = "0x1028160", Offset = "0x1027560", VA = "0x11028160")]
		public static int Decode8u(byte[] p, int offset, ref byte c)
		{
			return 0;
		}

		// Token: 0x06000070 RID: 112 RVA: 0x000022C4 File Offset: 0x000004C4
		[Token(Token = "0x6000065")]
		[Address(RVA = "0x10281A0", Offset = "0x10275A0", VA = "0x110281A0")]
		public static int Encode16U(byte[] p, int offset, ushort w)
		{
			return 0;
		}

		// Token: 0x06000071 RID: 113 RVA: 0x000022DC File Offset: 0x000004DC
		[Token(Token = "0x6000066")]
		[Address(RVA = "0x1028060", Offset = "0x1027460", VA = "0x11028060")]
		public static int Decode16U(byte[] p, int offset, ref ushort c)
		{
			return 0;
		}

		// Token: 0x06000072 RID: 114 RVA: 0x000022F4 File Offset: 0x000004F4
		[Token(Token = "0x6000067")]
		[Address(RVA = "0x10281F0", Offset = "0x10275F0", VA = "0x110281F0")]
		public static int Encode32U(byte[] p, int offset, uint l)
		{
			return 0;
		}

		// Token: 0x06000073 RID: 115 RVA: 0x0000230C File Offset: 0x0000050C
		[Token(Token = "0x6000068")]
		[Address(RVA = "0x10280C0", Offset = "0x10274C0", VA = "0x110280C0")]
		public static int Decode32U(byte[] p, int offset, ref uint c)
		{
			return 0;
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00002324 File Offset: 0x00000524
		[Token(Token = "0x6000069")]
		[Address(RVA = "0xB97330", Offset = "0xB96730", VA = "0x10B97330")]
		public static int TimeDiff(uint later, uint earlier)
		{
			return 0;
		}
	}
}
