using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace Mirror.SimpleWeb
{
	// Token: 0x02000006 RID: 6
	[Token(Token = "0x2000006")]
	public class WebSocketClientStandAlone : SimpleWebClient
	{
		// Token: 0x06000017 RID: 23 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000017")]
		[Address(RVA = "0xFF28E0", Offset = "0xFF1CE0", VA = "0x10FF28E0")]
		internal WebSocketClientStandAlone(int maxMessageSize, int maxMessagesPerTick, TcpConfig tcpConfig)
		{
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000018")]
		[Address(RVA = "0xFF2600", Offset = "0xFF1A00", VA = "0x10FF2600", Slot = "4")]
		public override void Connect(Uri serverAddress)
		{
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000019")]
		[Address(RVA = "0xFF21C0", Offset = "0xFF15C0", VA = "0x10FF21C0")]
		private void ConnectAndReceiveLoop(Uri serverAddress)
		{
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600001A")]
		[Address(RVA = "0xFF2150", Offset = "0xFF1550", VA = "0x10FF2150")]
		private void AfterConnectionDisposed(Connection conn)
		{
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600001B")]
		[Address(RVA = "0xFF2750", Offset = "0xFF1B50", VA = "0x10FF2750", Slot = "5")]
		public override void Disconnect()
		{
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600001C")]
		[Address(RVA = "0xFF2780", Offset = "0xFF1B80", VA = "0x10FF2780", Slot = "6")]
		public override void Send(ArraySegment<byte> segment)
		{
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600001D")]
		[Address(RVA = "0xFF2840", Offset = "0xFF1C40", VA = "0x10FF2840")]
		[CompilerGenerated]
		private void <ConnectAndReceiveLoop>b__6_0()
		{
		}

		// Token: 0x0400000F RID: 15
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x400000F")]
		private readonly ClientSslHelper sslHelper;

		// Token: 0x04000010 RID: 16
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000010")]
		private readonly ClientHandshake handshake;

		// Token: 0x04000011 RID: 17
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000011")]
		private readonly TcpConfig tcpConfig;

		// Token: 0x04000012 RID: 18
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000012")]
		private Connection conn;

		// Token: 0x02000007 RID: 7
		[Token(Token = "0x2000024")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass5_0
		{
			// Token: 0x0600001E RID: 30 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60000CB")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass5_0()
			{
			}

			// Token: 0x0600001F RID: 31 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60000CC")]
			[Address(RVA = "0xFF20C0", Offset = "0xFF14C0", VA = "0x10FF20C0")]
			internal void <Connect>b__0()
			{
			}

			// Token: 0x04000013 RID: 19
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000081")]
			public WebSocketClientStandAlone <>4__this;

			// Token: 0x04000014 RID: 20
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000082")]
			public Uri serverAddress;
		}
	}
}
