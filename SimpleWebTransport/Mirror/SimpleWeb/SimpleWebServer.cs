using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;

namespace Mirror.SimpleWeb
{
	// Token: 0x02000025 RID: 37
	[Token(Token = "0x200001F")]
	public class SimpleWebServer
	{
		// Token: 0x06000098 RID: 152 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600008F")]
		[Address(RVA = "0xFF04A0", Offset = "0xFEF8A0", VA = "0x10FF04A0")]
		public SimpleWebServer(int maxMessagesPerTick, TcpConfig tcpConfig, int maxMessageSize, int handshakeMaxSize, SslConfig sslConfig)
		{
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000099 RID: 153 RVA: 0x00002328 File Offset: 0x00000528
		// (set) Token: 0x0600009A RID: 154 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000003")]
		public bool Active
		{
			[Token(Token = "0x6000090")]
			[Address(RVA = "0x29FC70", Offset = "0x29F070", VA = "0x1029FC70")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000091")]
			[Address(RVA = "0x366740", Offset = "0x365B40", VA = "0x10366740")]
			[CompilerGenerated]
			private set
			{
			}
		}

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x0600009B RID: 155 RVA: 0x00002053 File Offset: 0x00000253
		// (remove) Token: 0x0600009C RID: 156 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x14000005")]
		public event Action<int> onConnect
		{
			[Token(Token = "0x6000092")]
			[Address(RVA = "0xFF0670", Offset = "0xFEFA70", VA = "0x10FF0670")]
			[CompilerGenerated]
			add
			{
			}
			[Token(Token = "0x6000093")]
			[Address(RVA = "0xFF0870", Offset = "0xFEFC70", VA = "0x10FF0870")]
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x0600009D RID: 157 RVA: 0x00002053 File Offset: 0x00000253
		// (remove) Token: 0x0600009E RID: 158 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x14000006")]
		public event Action<int> onDisconnect
		{
			[Token(Token = "0x6000094")]
			[Address(RVA = "0xFF0770", Offset = "0xFEFB70", VA = "0x10FF0770")]
			[CompilerGenerated]
			add
			{
			}
			[Token(Token = "0x6000095")]
			[Address(RVA = "0xFF0970", Offset = "0xFEFD70", VA = "0x10FF0970")]
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x0600009F RID: 159 RVA: 0x00002053 File Offset: 0x00000253
		// (remove) Token: 0x060000A0 RID: 160 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x14000007")]
		public event Action<int, ArraySegment<byte>> onData
		{
			[Token(Token = "0x6000096")]
			[Address(RVA = "0xFF06F0", Offset = "0xFEFAF0", VA = "0x10FF06F0")]
			[CompilerGenerated]
			add
			{
			}
			[Token(Token = "0x6000097")]
			[Address(RVA = "0xFF08F0", Offset = "0xFEFCF0", VA = "0x10FF08F0")]
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x060000A1 RID: 161 RVA: 0x00002053 File Offset: 0x00000253
		// (remove) Token: 0x060000A2 RID: 162 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x14000008")]
		public event Action<int, Exception> onError
		{
			[Token(Token = "0x6000098")]
			[Address(RVA = "0xFF07F0", Offset = "0xFEFBF0", VA = "0x10FF07F0")]
			[CompilerGenerated]
			add
			{
			}
			[Token(Token = "0x6000099")]
			[Address(RVA = "0xFF09F0", Offset = "0xFEFDF0", VA = "0x10FF09F0")]
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600009A")]
		[Address(RVA = "0xFF02F0", Offset = "0xFEF6F0", VA = "0x10FF02F0")]
		public void Start(ushort port)
		{
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600009B")]
		[Address(RVA = "0xFF03B0", Offset = "0xFEF7B0", VA = "0x10FF03B0")]
		public void Stop()
		{
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600009C")]
		[Address(RVA = "0xFF00C0", Offset = "0xFEF4C0", VA = "0x10FF00C0")]
		public void SendAll(List<int> connectionIds, ArraySegment<byte> source)
		{
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600009D")]
		[Address(RVA = "0xFF0250", Offset = "0xFEF650", VA = "0x10FF0250")]
		public void SendOne(int connectionId, ArraySegment<byte> source)
		{
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00002340 File Offset: 0x00000540
		[Token(Token = "0x600009E")]
		[Address(RVA = "0xFEFE30", Offset = "0xFEF230", VA = "0x10FEFE30")]
		public bool KickClient(int connectionId)
		{
			return default(bool);
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600009F")]
		[Address(RVA = "0xFEFD90", Offset = "0xFEF190", VA = "0x10FEFD90")]
		public string GetClientAddress(int connectionId)
		{
			return null;
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000A0")]
		[Address(RVA = "0xFF00A0", Offset = "0xFEF4A0", VA = "0x10FF00A0")]
		public void ProcessMessageQueue()
		{
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000A1")]
		[Address(RVA = "0xFEFEB0", Offset = "0xFEF2B0", VA = "0x10FEFEB0")]
		public void ProcessMessageQueue(MonoBehaviour behaviour)
		{
		}

		// Token: 0x04000070 RID: 112
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400005A")]
		private readonly int maxMessagesPerTick;

		// Token: 0x04000071 RID: 113
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400005B")]
		private readonly WebSocketServer server;

		// Token: 0x04000072 RID: 114
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400005C")]
		private readonly BufferPool bufferPool;

		// Token: 0x04000073 RID: 115
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400005D")]
		[CompilerGenerated]
		private bool <Active>k__BackingField;

		// Token: 0x04000074 RID: 116
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400005E")]
		[CompilerGenerated]
		private Action<int> onConnect;

		// Token: 0x04000075 RID: 117
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400005F")]
		[CompilerGenerated]
		private Action<int> onDisconnect;

		// Token: 0x04000076 RID: 118
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000060")]
		[CompilerGenerated]
		private Action<int, ArraySegment<byte>> onData;

		// Token: 0x04000077 RID: 119
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000061")]
		[CompilerGenerated]
		private Action<int, Exception> onError;
	}
}
