using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cpp2IlInjected;

namespace Telepathy
{
	// Token: 0x02000003 RID: 3
	[Token(Token = "0x2000003")]
	public class Client : Common
	{
		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000004 RID: 4 RVA: 0x00002068 File Offset: 0x00000268
		[Token(Token = "0x17000002")]
		public bool Connected
		{
			[Token(Token = "0x6000004")]
			[Address(RVA = "0x1043C50", Offset = "0x1043050", VA = "0x11043C50")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000005 RID: 5 RVA: 0x00002080 File Offset: 0x00000280
		[Token(Token = "0x17000003")]
		public bool Connecting
		{
			[Token(Token = "0x6000005")]
			[Address(RVA = "0x1043C80", Offset = "0x1043080", VA = "0x11043C80")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000006 RID: 6 RVA: 0x00002098 File Offset: 0x00000298
		[Token(Token = "0x17000004")]
		public int ReceivePipeCount
		{
			[Token(Token = "0x6000006")]
			[Address(RVA = "0x1043CA0", Offset = "0x10430A0", VA = "0x11043CA0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000007")]
		[Address(RVA = "0x1043C10", Offset = "0x1043010", VA = "0x11043C10")]
		public Client(int MaxMessageSize)
		{
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000008")]
		[Address(RVA = "0x1043200", Offset = "0x1042600", VA = "0x11043200")]
		private static void ReceiveThreadFunction(ClientConnectionState state, string ip, int port, int MaxMessageSize, bool NoDelay, int SendTimeout, int ReceiveTimeout, int ReceiveQueueLimit)
		{
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000009")]
		[Address(RVA = "0x1042F60", Offset = "0x1042360", VA = "0x11042F60")]
		public void Connect(string ip, int port)
		{
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600000A")]
		[Address(RVA = "0x1043170", Offset = "0x1042570", VA = "0x11043170")]
		public void Disconnect()
		{
		}

		// Token: 0x0600000B RID: 11 RVA: 0x000020B0 File Offset: 0x000002B0
		[Token(Token = "0x600000B")]
		[Address(RVA = "0x1043730", Offset = "0x1042B30", VA = "0x11043730")]
		public bool Send(ArraySegment<byte> message)
		{
			return default(bool);
		}

		// Token: 0x0600000C RID: 12 RVA: 0x000020C8 File Offset: 0x000002C8
		[Token(Token = "0x600000C")]
		[Address(RVA = "0x1043AB0", Offset = "0x1042EB0", VA = "0x11043AB0")]
		public int Tick(int processLimit, [Optional] Func<bool> checkEnabled)
		{
			return 0;
		}

		// Token: 0x04000004 RID: 4
		[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000004")]
		public Action OnConnected;

		// Token: 0x04000005 RID: 5
		[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000005")]
		public Action<ArraySegment<byte>> OnData;

		// Token: 0x04000006 RID: 6
		[Cpp2IlInjected.FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000006")]
		public Action OnDisconnected;

		// Token: 0x04000007 RID: 7
		[Cpp2IlInjected.FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000007")]
		public int SendQueueLimit;

		// Token: 0x04000008 RID: 8
		[Cpp2IlInjected.FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000008")]
		public int ReceiveQueueLimit;

		// Token: 0x04000009 RID: 9
		[Cpp2IlInjected.FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000009")]
		private ClientConnectionState state;

		// Token: 0x02000004 RID: 4
		[Token(Token = "0x200000F")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass13_0
		{
			// Token: 0x0600000D RID: 13 RVA: 0x00002066 File Offset: 0x00000266
			[Token(Token = "0x6000036")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass13_0()
			{
			}

			// Token: 0x0600000E RID: 14 RVA: 0x00002066 File Offset: 0x00000266
			[Token(Token = "0x6000037")]
			[Address(RVA = "0x1047020", Offset = "0x1046420", VA = "0x11047020")]
			internal void <ReceiveThreadFunction>b__0()
			{
			}

			// Token: 0x0400000A RID: 10
			[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000029")]
			public ClientConnectionState state;
		}

		// Token: 0x02000005 RID: 5
		[Token(Token = "0x2000010")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass14_0
		{
			// Token: 0x0600000F RID: 15 RVA: 0x00002066 File Offset: 0x00000266
			[Token(Token = "0x6000038")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass14_0()
			{
			}

			// Token: 0x06000010 RID: 16 RVA: 0x00002066 File Offset: 0x00000266
			[Token(Token = "0x6000039")]
			[Address(RVA = "0x1047050", Offset = "0x1046450", VA = "0x11047050")]
			internal void <Connect>b__0()
			{
			}

			// Token: 0x0400000B RID: 11
			[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400002A")]
			public Client <>4__this;

			// Token: 0x0400000C RID: 12
			[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
			[Token(Token = "0x400002B")]
			public string ip;

			// Token: 0x0400000D RID: 13
			[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
			[Token(Token = "0x400002C")]
			public int port;
		}
	}
}
