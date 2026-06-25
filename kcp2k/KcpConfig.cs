using System;
using Cpp2IlInjected;

namespace kcp2k
{
	// Token: 0x02000007 RID: 7
	[Token(Token = "0x2000007")]
	[Serializable]
	public class KcpConfig
	{
		// Token: 0x06000012 RID: 18 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000012")]
		[Address(RVA = "0x1021EF0", Offset = "0x10212F0", VA = "0x11021EF0")]
		public KcpConfig(bool DualMode = true, bool MaximizeSocketBuffers = false, bool NoDelay = true, uint Interval = 10U, int FastResend = 0, bool CongestionWindow = false, uint SendWindowSize = 32U, uint ReceiveWindowSize = 128U, int Timeout = 10000, uint MaxRetransmits = 20U)
		{
		}

		// Token: 0x04000015 RID: 21
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000015")]
		public bool DualMode;

		// Token: 0x04000016 RID: 22
		[FieldOffset(Offset = "0x9")]
		[Token(Token = "0x4000016")]
		public bool MaximizeSocketBuffers;

		// Token: 0x04000017 RID: 23
		[FieldOffset(Offset = "0xA")]
		[Token(Token = "0x4000017")]
		public bool NoDelay;

		// Token: 0x04000018 RID: 24
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000018")]
		public uint Interval;

		// Token: 0x04000019 RID: 25
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000019")]
		public int FastResend;

		// Token: 0x0400001A RID: 26
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400001A")]
		public bool CongestionWindow;

		// Token: 0x0400001B RID: 27
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400001B")]
		public uint SendWindowSize;

		// Token: 0x0400001C RID: 28
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400001C")]
		public uint ReceiveWindowSize;

		// Token: 0x0400001D RID: 29
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400001D")]
		public int Timeout;

		// Token: 0x0400001E RID: 30
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400001E")]
		public uint MaxRetransmits;
	}
}
