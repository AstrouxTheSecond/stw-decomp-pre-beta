using System;
using System.Collections.Concurrent;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Threading;
using Cpp2IlInjected;

namespace Mirror.SimpleWeb
{
	// Token: 0x02000026 RID: 38
	[Token(Token = "0x2000020")]
	public class WebSocketServer
	{
		// Token: 0x060000AB RID: 171 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000A2")]
		[Address(RVA = "0xFF3BC0", Offset = "0xFF2FC0", VA = "0x10FF3BC0")]
		public WebSocketServer(TcpConfig tcpConfig, int maxMessageSize, int handshakeMaxSize, SslConfig sslConfig, BufferPool bufferPool)
		{
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000A3")]
		[Address(RVA = "0xFF39A0", Offset = "0xFF2DA0", VA = "0x10FF39A0")]
		public void Listen(int port)
		{
		}

		// Token: 0x060000AD RID: 173 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000A4")]
		[Address(RVA = "0xFF3AE0", Offset = "0xFF2EE0", VA = "0x10FF3AE0")]
		public void Stop()
		{
		}

		// Token: 0x060000AE RID: 174 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000A5")]
		[Address(RVA = "0xFF3D00", Offset = "0xFF3100", VA = "0x10FF3D00")]
		private void acceptLoop()
		{
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000A6")]
		[Address(RVA = "0xFF3560", Offset = "0xFF2960", VA = "0x10FF3560")]
		private void HandshakeAndReceiveLoop(Connection conn)
		{
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000A7")]
		[Address(RVA = "0xFF33B0", Offset = "0xFF27B0", VA = "0x10FF33B0")]
		private void AfterConnectionDisposed(Connection conn)
		{
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000A8")]
		[Address(RVA = "0xFF3A50", Offset = "0xFF2E50", VA = "0x10FF3A50")]
		public void Send(int id, ArrayBuffer buffer)
		{
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00002358 File Offset: 0x00000558
		[Token(Token = "0x60000A9")]
		[Address(RVA = "0xFF3450", Offset = "0xFF2850", VA = "0x10FF3450")]
		public bool CloseConnection(int id)
		{
			return default(bool);
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000AA")]
		[Address(RVA = "0xFF34C0", Offset = "0xFF28C0", VA = "0x10FF34C0")]
		public string GetClientAddress(int id)
		{
			return null;
		}

		// Token: 0x04000078 RID: 120
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000062")]
		public readonly ConcurrentQueue<Message> receiveQueue;

		// Token: 0x04000079 RID: 121
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000063")]
		private readonly TcpConfig tcpConfig;

		// Token: 0x0400007A RID: 122
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000064")]
		private readonly int maxMessageSize;

		// Token: 0x0400007B RID: 123
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000065")]
		private TcpListener listener;

		// Token: 0x0400007C RID: 124
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000066")]
		private Thread acceptThread;

		// Token: 0x0400007D RID: 125
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000067")]
		private bool serverStopped;

		// Token: 0x0400007E RID: 126
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000068")]
		private readonly ServerHandshake handShake;

		// Token: 0x0400007F RID: 127
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000069")]
		private readonly ServerSslHelper sslHelper;

		// Token: 0x04000080 RID: 128
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400006A")]
		private readonly BufferPool bufferPool;

		// Token: 0x04000081 RID: 129
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x400006B")]
		private readonly ConcurrentDictionary<int, Connection> connections;

		// Token: 0x04000082 RID: 130
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x400006C")]
		private int _idCounter;

		// Token: 0x02000027 RID: 39
		[Token(Token = "0x200002A")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass14_0
		{
			// Token: 0x060000B4 RID: 180 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60000D4")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass14_0()
			{
			}

			// Token: 0x060000B5 RID: 181 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60000D5")]
			[Address(RVA = "0xFF1FE0", Offset = "0xFF13E0", VA = "0x10FF1FE0")]
			internal void <acceptLoop>b__0()
			{
			}

			// Token: 0x04000083 RID: 131
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000097")]
			public Connection conn;

			// Token: 0x04000084 RID: 132
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000098")]
			public WebSocketServer <>4__this;
		}

		// Token: 0x02000028 RID: 40
		[Token(Token = "0x200002B")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass15_0
		{
			// Token: 0x060000B6 RID: 182 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60000D6")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass15_0()
			{
			}

			// Token: 0x060000B7 RID: 183 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60000D7")]
			[Address(RVA = "0xFF2010", Offset = "0xFF1410", VA = "0x10FF2010")]
			internal void <HandshakeAndReceiveLoop>b__0()
			{
			}

			// Token: 0x04000085 RID: 133
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000099")]
			public Connection conn;

			// Token: 0x04000086 RID: 134
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x400009A")]
			public WebSocketServer <>4__this;
		}
	}
}
