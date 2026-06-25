using System;
using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;

namespace Mirror.SimpleWeb
{
	// Token: 0x02000003 RID: 3
	[Token(Token = "0x2000003")]
	public abstract class SimpleWebClient
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000001")]
		[Address(RVA = "0xFEF520", Offset = "0xFEE920", VA = "0x10FEF520")]
		public static SimpleWebClient Create(int maxMessageSize, int maxMessagesPerTick, TcpConfig tcpConfig)
		{
			return null;
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000002")]
		[Address(RVA = "0xFEF7D0", Offset = "0xFEEBD0", VA = "0x10FEF7D0")]
		protected SimpleWebClient(int maxMessageSize, int maxMessagesPerTick)
		{
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000003 RID: 3 RVA: 0x00002058 File Offset: 0x00000258
		[Token(Token = "0x17000001")]
		public ClientState ConnectionState
		{
			[Token(Token = "0x6000003")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			get
			{
				return ClientState.NotConnected;
			}
		}

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000004 RID: 4 RVA: 0x00002053 File Offset: 0x00000253
		// (remove) Token: 0x06000005 RID: 5 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x14000001")]
		public event Action onConnect
		{
			[Token(Token = "0x6000004")]
			[Address(RVA = "0xFEF850", Offset = "0xFEEC50", VA = "0x10FEF850")]
			[CompilerGenerated]
			add
			{
			}
			[Token(Token = "0x6000005")]
			[Address(RVA = "0xFEFA50", Offset = "0xFEEE50", VA = "0x10FEFA50")]
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06000006 RID: 6 RVA: 0x00002053 File Offset: 0x00000253
		// (remove) Token: 0x06000007 RID: 7 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x14000002")]
		public event Action onDisconnect
		{
			[Token(Token = "0x6000006")]
			[Address(RVA = "0xFEF950", Offset = "0xFEED50", VA = "0x10FEF950")]
			[CompilerGenerated]
			add
			{
			}
			[Token(Token = "0x6000007")]
			[Address(RVA = "0xFEFB50", Offset = "0xFEEF50", VA = "0x10FEFB50")]
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x06000008 RID: 8 RVA: 0x00002053 File Offset: 0x00000253
		// (remove) Token: 0x06000009 RID: 9 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x14000003")]
		public event Action<ArraySegment<byte>> onData
		{
			[Token(Token = "0x6000008")]
			[Address(RVA = "0xFEF8D0", Offset = "0xFEECD0", VA = "0x10FEF8D0")]
			[CompilerGenerated]
			add
			{
			}
			[Token(Token = "0x6000009")]
			[Address(RVA = "0xFEFAD0", Offset = "0xFEEED0", VA = "0x10FEFAD0")]
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x0600000A RID: 10 RVA: 0x00002053 File Offset: 0x00000253
		// (remove) Token: 0x0600000B RID: 11 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x14000004")]
		public event Action<Exception> onError
		{
			[Token(Token = "0x600000A")]
			[Address(RVA = "0xFEF9D0", Offset = "0xFEEDD0", VA = "0x10FEF9D0")]
			[CompilerGenerated]
			add
			{
			}
			[Token(Token = "0x600000B")]
			[Address(RVA = "0xFEFBD0", Offset = "0xFEEFD0", VA = "0x10FEFBD0")]
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600000C")]
		[Address(RVA = "0xFEF5D0", Offset = "0xFEE9D0", VA = "0x10FEF5D0")]
		public void ProcessMessageQueue()
		{
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600000D")]
		[Address(RVA = "0xFEF5F0", Offset = "0xFEE9F0", VA = "0x10FEF5F0")]
		public void ProcessMessageQueue(MonoBehaviour behaviour)
		{
		}

		// Token: 0x0600000E RID: 14
		[Token(Token = "0x600000E")]
		[Address(Slot = "4")]
		public abstract void Connect(Uri serverAddress);

		// Token: 0x0600000F RID: 15
		[Token(Token = "0x600000F")]
		[Address(Slot = "5")]
		public abstract void Disconnect();

		// Token: 0x06000010 RID: 16
		[Token(Token = "0x6000010")]
		[Address(Slot = "6")]
		public abstract void Send(ArraySegment<byte> segment);

		// Token: 0x04000006 RID: 6
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000006")]
		private readonly int maxMessagesPerTick;

		// Token: 0x04000007 RID: 7
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000007")]
		protected readonly int maxMessageSize;

		// Token: 0x04000008 RID: 8
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000008")]
		public readonly ConcurrentQueue<Message> receiveQueue;

		// Token: 0x04000009 RID: 9
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000009")]
		protected readonly BufferPool bufferPool;

		// Token: 0x0400000A RID: 10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400000A")]
		protected ClientState state;

		// Token: 0x0400000B RID: 11
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400000B")]
		[CompilerGenerated]
		private Action onConnect;

		// Token: 0x0400000C RID: 12
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400000C")]
		[CompilerGenerated]
		private Action onDisconnect;

		// Token: 0x0400000D RID: 13
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400000D")]
		[CompilerGenerated]
		private Action<ArraySegment<byte>> onData;

		// Token: 0x0400000E RID: 14
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400000E")]
		[CompilerGenerated]
		private Action<Exception> onError;
	}
}
