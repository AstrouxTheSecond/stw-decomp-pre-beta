using System;
using System.Collections.Concurrent;
using System.IO;
using System.Net.Sockets;
using System.Threading;
using Cpp2IlInjected;

namespace Mirror.SimpleWeb
{
	// Token: 0x0200000F RID: 15
	[Token(Token = "0x200000E")]
	internal sealed class Connection : IDisposable
	{
		// Token: 0x06000048 RID: 72 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000046")]
		[Address(RVA = "0xFEAD70", Offset = "0xFEA170", VA = "0x10FEAD70")]
		public Connection(TcpClient client, Action<Connection> onDispose)
		{
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000047")]
		[Address(RVA = "0xFEAA70", Offset = "0xFE9E70", VA = "0x10FEAA70", Slot = "4")]
		public void Dispose()
		{
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000048")]
		[Address(RVA = "0xFEACC0", Offset = "0xFEA0C0", VA = "0x10FEACC0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x04000023 RID: 35
		[Token(Token = "0x4000021")]
		public const int IdNotSet = -1;

		// Token: 0x04000024 RID: 36
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000022")]
		private readonly object disposedLock;

		// Token: 0x04000025 RID: 37
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000023")]
		public TcpClient client;

		// Token: 0x04000026 RID: 38
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000024")]
		public int connId;

		// Token: 0x04000027 RID: 39
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000025")]
		public Stream stream;

		// Token: 0x04000028 RID: 40
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000026")]
		public Thread receiveThread;

		// Token: 0x04000029 RID: 41
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000027")]
		public Thread sendThread;

		// Token: 0x0400002A RID: 42
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000028")]
		public ManualResetEventSlim sendPending;

		// Token: 0x0400002B RID: 43
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000029")]
		public ConcurrentQueue<ArrayBuffer> sendQueue;

		// Token: 0x0400002C RID: 44
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400002A")]
		public Action<Connection> onDispose;

		// Token: 0x0400002D RID: 45
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x400002B")]
		private bool hasDisposed;
	}
}
