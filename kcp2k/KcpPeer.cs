using System;
using System.Diagnostics;
using Cpp2IlInjected;

namespace kcp2k
{
	// Token: 0x0200000A RID: 10
	[Token(Token = "0x200000A")]
	public class KcpPeer
	{
		// Token: 0x06000013 RID: 19 RVA: 0x00002080 File Offset: 0x00000280
		[Token(Token = "0x6000013")]
		[Address(RVA = "0x1022A70", Offset = "0x1021E70", VA = "0x11022A70")]
		private static int ReliableMaxMessageSize_Unconstrained(uint rcv_wnd)
		{
			return 0;
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002098 File Offset: 0x00000298
		[Token(Token = "0x6000014")]
		[Address(RVA = "0x1022A90", Offset = "0x1021E90", VA = "0x11022A90")]
		public static int ReliableMaxMessageSize(uint rcv_wnd)
		{
			return 0;
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000015 RID: 21 RVA: 0x000020B0 File Offset: 0x000002B0
		[Token(Token = "0x17000001")]
		public int SendQueueCount
		{
			[Token(Token = "0x6000015")]
			[Address(RVA = "0x1023C50", Offset = "0x1023050", VA = "0x11023C50")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000016 RID: 22 RVA: 0x000020C8 File Offset: 0x000002C8
		[Token(Token = "0x17000002")]
		public int ReceiveQueueCount
		{
			[Token(Token = "0x6000016")]
			[Address(RVA = "0x1023BD0", Offset = "0x1022FD0", VA = "0x11023BD0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000017 RID: 23 RVA: 0x000020E0 File Offset: 0x000002E0
		[Token(Token = "0x17000003")]
		public int SendBufferCount
		{
			[Token(Token = "0x6000017")]
			[Address(RVA = "0x1023C10", Offset = "0x1023010", VA = "0x11023C10")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000018 RID: 24 RVA: 0x000020F8 File Offset: 0x000002F8
		[Token(Token = "0x17000004")]
		public int ReceiveBufferCount
		{
			[Token(Token = "0x6000018")]
			[Address(RVA = "0x1023B90", Offset = "0x1022F90", VA = "0x11023B90")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000019 RID: 25 RVA: 0x00002110 File Offset: 0x00000310
		[Token(Token = "0x17000005")]
		public uint MaxSendRate
		{
			[Token(Token = "0x6000019")]
			[Address(RVA = "0x1023B60", Offset = "0x1022F60", VA = "0x11023B60")]
			get
			{
				return 0U;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600001A RID: 26 RVA: 0x00002128 File Offset: 0x00000328
		[Token(Token = "0x17000006")]
		public uint MaxReceiveRate
		{
			[Token(Token = "0x600001A")]
			[Address(RVA = "0x1023B30", Offset = "0x1022F30", VA = "0x11023B30")]
			get
			{
				return 0U;
			}
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600001B")]
		[Address(RVA = "0x10238F0", Offset = "0x1022CF0", VA = "0x110238F0")]
		public KcpPeer(Action<ArraySegment<byte>> output, KcpConfig config)
		{
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600001C")]
		[Address(RVA = "0x1022530", Offset = "0x1021930", VA = "0x11022530")]
		private void HandleTimeout(uint time)
		{
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600001D")]
		[Address(RVA = "0x1022460", Offset = "0x1021860", VA = "0x11022460")]
		private void HandleDeadLink()
		{
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600001E")]
		[Address(RVA = "0x10224F0", Offset = "0x10218F0", VA = "0x110224F0")]
		private void HandlePing(uint time)
		{
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600001F")]
		[Address(RVA = "0x10220C0", Offset = "0x10214C0", VA = "0x110220C0")]
		private void HandleChoked()
		{
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002140 File Offset: 0x00000340
		[Token(Token = "0x6000020")]
		[Address(RVA = "0x10228A0", Offset = "0x1021CA0", VA = "0x110228A0")]
		private bool ReceiveNextReliable(out KcpHeader header, out ArraySegment<byte> message)
		{
			return default(bool);
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000021")]
		[Address(RVA = "0x1023250", Offset = "0x1022650", VA = "0x11023250")]
		private void TickIncoming_Connected(uint time)
		{
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000022")]
		[Address(RVA = "0x1023050", Offset = "0x1022450", VA = "0x11023050")]
		private void TickIncoming_Authenticated(uint time)
		{
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000023")]
		[Address(RVA = "0x10233D0", Offset = "0x10227D0", VA = "0x110233D0")]
		public void TickIncoming()
		{
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000024")]
		[Address(RVA = "0x10236F0", Offset = "0x1022AF0", VA = "0x110236F0")]
		public void TickOutgoing()
		{
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000025")]
		[Address(RVA = "0x10225D0", Offset = "0x10219D0", VA = "0x110225D0")]
		public void RawInput(ArraySegment<byte> segment)
		{
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000026")]
		[Address(RVA = "0x10227E0", Offset = "0x1021BE0", VA = "0x110227E0")]
		private void RawSendReliable(byte[] data, int length)
		{
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000027")]
		[Address(RVA = "0x1022DC0", Offset = "0x10221C0", VA = "0x11022DC0")]
		private void SendReliable(KcpHeader header, ArraySegment<byte> content)
		{
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000028")]
		[Address(RVA = "0x1022F00", Offset = "0x1022300", VA = "0x11022F00")]
		private void SendUnreliable(ArraySegment<byte> message)
		{
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000029")]
		[Address(RVA = "0x1022D00", Offset = "0x1022100", VA = "0x11022D00")]
		public void SendHandshake()
		{
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600002A")]
		[Address(RVA = "0x1022AF0", Offset = "0x1021EF0", VA = "0x11022AF0")]
		public void SendData(ArraySegment<byte> data, KcpChannel channel)
		{
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600002B")]
		[Address(RVA = "0x1022D90", Offset = "0x1022190", VA = "0x11022D90")]
		private void SendPing()
		{
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600002C")]
		[Address(RVA = "0x1022CD0", Offset = "0x10220D0", VA = "0x11022CD0")]
		private void SendDisconnect()
		{
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600002D")]
		[Address(RVA = "0x1021F50", Offset = "0x1021350", VA = "0x11021F50")]
		public void Disconnect()
		{
		}

		// Token: 0x04000028 RID: 40
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000028")]
		internal Kcp kcp;

		// Token: 0x04000029 RID: 41
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000029")]
		private readonly Action<ArraySegment<byte>> RawSend;

		// Token: 0x0400002A RID: 42
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400002A")]
		private KcpState state;

		// Token: 0x0400002B RID: 43
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400002B")]
		public Action OnAuthenticated;

		// Token: 0x0400002C RID: 44
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400002C")]
		public Action<ArraySegment<byte>, KcpChannel> OnData;

		// Token: 0x0400002D RID: 45
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400002D")]
		public Action OnDisconnected;

		// Token: 0x0400002E RID: 46
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400002E")]
		public Action<ErrorCode, string> OnError;

		// Token: 0x0400002F RID: 47
		[Token(Token = "0x400002F")]
		public const int DEFAULT_TIMEOUT = 10000;

		// Token: 0x04000030 RID: 48
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000030")]
		public int timeout;

		// Token: 0x04000031 RID: 49
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000031")]
		private uint lastReceiveTime;

		// Token: 0x04000032 RID: 50
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000032")]
		private readonly Stopwatch watch;

		// Token: 0x04000033 RID: 51
		[Token(Token = "0x4000033")]
		private const int CHANNEL_HEADER_SIZE = 1;

		// Token: 0x04000034 RID: 52
		[Token(Token = "0x4000034")]
		public const int UnreliableMaxMessageSize = 1199;

		// Token: 0x04000035 RID: 53
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000035")]
		private readonly byte[] kcpMessageBuffer;

		// Token: 0x04000036 RID: 54
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000036")]
		private readonly byte[] kcpSendBuffer;

		// Token: 0x04000037 RID: 55
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000037")]
		private readonly byte[] rawSendBuffer;

		// Token: 0x04000038 RID: 56
		[Token(Token = "0x4000038")]
		public const int PING_INTERVAL = 1000;

		// Token: 0x04000039 RID: 57
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000039")]
		private uint lastPingTime;

		// Token: 0x0400003A RID: 58
		[Token(Token = "0x400003A")]
		internal const int QueueDisconnectThreshold = 10000;
	}
}
