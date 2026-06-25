using System;
using System.Collections.Concurrent;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cpp2IlInjected;

namespace Telepathy
{
	// Token: 0x02000011 RID: 17
	[Token(Token = "0x200000C")]
	public class Server : Common
	{
		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600002E RID: 46 RVA: 0x000021EC File Offset: 0x000003EC
		[Token(Token = "0x17000009")]
		public int ReceivePipeTotalCount
		{
			[Token(Token = "0x6000025")]
			[Address(RVA = "0x10464F0", Offset = "0x10458F0", VA = "0x110464F0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002204 File Offset: 0x00000404
		[Token(Token = "0x6000026")]
		[Address(RVA = "0x10459C0", Offset = "0x1044DC0", VA = "0x110459C0")]
		public int NextConnectionId()
		{
			return 0;
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000030 RID: 48 RVA: 0x0000221C File Offset: 0x0000041C
		[Token(Token = "0x1700000A")]
		public bool Active
		{
			[Token(Token = "0x6000027")]
			[Address(RVA = "0x10464C0", Offset = "0x10458C0", VA = "0x110464C0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000028")]
		[Address(RVA = "0x1046450", Offset = "0x1045850", VA = "0x11046450")]
		public Server(int MaxMessageSize)
		{
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000029")]
		[Address(RVA = "0x1045510", Offset = "0x1044910", VA = "0x11045510")]
		private void Listen(int port)
		{
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00002234 File Offset: 0x00000434
		[Token(Token = "0x600002A")]
		[Address(RVA = "0x1045DA0", Offset = "0x10451A0", VA = "0x11045DA0")]
		public bool Start(int port)
		{
			return default(bool);
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600002B")]
		[Address(RVA = "0x1045F20", Offset = "0x1045320", VA = "0x11045F20")]
		public void Stop()
		{
		}

		// Token: 0x06000035 RID: 53 RVA: 0x0000224C File Offset: 0x0000044C
		[Token(Token = "0x600002C")]
		[Address(RVA = "0x1045A50", Offset = "0x1044E50", VA = "0x11045A50")]
		public bool Send(int connectionId, ArraySegment<byte> message)
		{
			return default(bool);
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00002156 File Offset: 0x00000356
		[Token(Token = "0x600002D")]
		[Address(RVA = "0x1045430", Offset = "0x1044830", VA = "0x11045430")]
		public string GetClientAddress(int connectionId)
		{
			return null;
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00002264 File Offset: 0x00000464
		[Token(Token = "0x600002E")]
		[Address(RVA = "0x1045350", Offset = "0x1044750", VA = "0x11045350")]
		public bool Disconnect(int connectionId)
		{
			return default(bool);
		}

		// Token: 0x06000038 RID: 56 RVA: 0x0000227C File Offset: 0x0000047C
		[Token(Token = "0x600002F")]
		[Address(RVA = "0x10462C0", Offset = "0x10456C0", VA = "0x110462C0")]
		public int Tick(int processLimit, [Optional] Func<bool> checkEnabled)
		{
			return 0;
		}

		// Token: 0x04000028 RID: 40
		[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400001F")]
		public Action<int> OnConnected;

		// Token: 0x04000029 RID: 41
		[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000020")]
		public Action<int, ArraySegment<byte>> OnData;

		// Token: 0x0400002A RID: 42
		[Cpp2IlInjected.FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000021")]
		public Action<int> OnDisconnected;

		// Token: 0x0400002B RID: 43
		[Cpp2IlInjected.FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000022")]
		public TcpListener listener;

		// Token: 0x0400002C RID: 44
		[Cpp2IlInjected.FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000023")]
		private Thread listenerThread;

		// Token: 0x0400002D RID: 45
		[Cpp2IlInjected.FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000024")]
		public int SendQueueLimit;

		// Token: 0x0400002E RID: 46
		[Cpp2IlInjected.FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000025")]
		public int ReceiveQueueLimit;

		// Token: 0x0400002F RID: 47
		[Cpp2IlInjected.FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000026")]
		protected MagnificentReceivePipe receivePipe;

		// Token: 0x04000030 RID: 48
		[Cpp2IlInjected.FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000027")]
		private readonly ConcurrentDictionary<int, ConnectionState> clients;

		// Token: 0x04000031 RID: 49
		[Cpp2IlInjected.FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000028")]
		private int counter;

		// Token: 0x02000012 RID: 18
		[Token(Token = "0x2000014")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass16_0
		{
			// Token: 0x06000039 RID: 57 RVA: 0x00002066 File Offset: 0x00000266
			[Token(Token = "0x600003F")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass16_0()
			{
			}

			// Token: 0x0600003A RID: 58 RVA: 0x00002066 File Offset: 0x00000266
			[Token(Token = "0x6000040")]
			[Address(RVA = "0x1047090", Offset = "0x1046490", VA = "0x11047090")]
			internal void <Listen>b__0()
			{
			}

			// Token: 0x0600003B RID: 59 RVA: 0x00002066 File Offset: 0x00000266
			[Token(Token = "0x6000041")]
			[Address(RVA = "0x1047200", Offset = "0x1046600", VA = "0x11047200")]
			internal void <Listen>b__1()
			{
			}

			// Token: 0x04000032 RID: 50
			[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000032")]
			public int connectionId;

			// Token: 0x04000033 RID: 51
			[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000033")]
			public TcpClient client;

			// Token: 0x04000034 RID: 52
			[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000034")]
			public ConnectionState connection;

			// Token: 0x04000035 RID: 53
			[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4000035")]
			public Thread sendThread;

			// Token: 0x04000036 RID: 54
			[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000036")]
			public Server <>4__this;
		}

		// Token: 0x02000013 RID: 19
		[Token(Token = "0x2000015")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass17_0
		{
			// Token: 0x0600003C RID: 60 RVA: 0x00002066 File Offset: 0x00000266
			[Token(Token = "0x6000042")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass17_0()
			{
			}

			// Token: 0x0600003D RID: 61 RVA: 0x00002066 File Offset: 0x00000266
			[Token(Token = "0x6000043")]
			[Address(RVA = "0x1047350", Offset = "0x1046750", VA = "0x11047350")]
			internal void <Start>b__0()
			{
			}

			// Token: 0x04000037 RID: 55
			[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000037")]
			public Server <>4__this;

			// Token: 0x04000038 RID: 56
			[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000038")]
			public int port;
		}
	}
}
