using System;
using System.Net.Sockets;
using Cpp2IlInjected;

namespace Mirror.SimpleWeb
{
	// Token: 0x02000020 RID: 32
	[Token(Token = "0x200001A")]
	[Serializable]
	public struct TcpConfig
	{
		// Token: 0x06000086 RID: 134 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600007D")]
		[Address(RVA = "0xFF1FC0", Offset = "0xFF13C0", VA = "0x10FF1FC0")]
		public TcpConfig(bool noDelay, int sendTimeout, int receiveTimeout)
		{
		}

		// Token: 0x06000087 RID: 135 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600007E")]
		[Address(RVA = "0xFF1F80", Offset = "0xFF1380", VA = "0x10FF1F80")]
		public void ApplyTo(TcpClient client)
		{
		}

		// Token: 0x0400005F RID: 95
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000049")]
		public readonly bool noDelay;

		// Token: 0x04000060 RID: 96
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x400004A")]
		public readonly int sendTimeout;

		// Token: 0x04000061 RID: 97
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400004B")]
		public readonly int receiveTimeout;
	}
}
