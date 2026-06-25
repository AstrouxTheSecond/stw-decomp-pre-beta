using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cpp2IlInjected;

namespace kcp2k
{
	// Token: 0x02000010 RID: 16
	[Token(Token = "0x200000E")]
	public class Kcp
	{
		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000046 RID: 70 RVA: 0x000021A4 File Offset: 0x000003A4
		[Token(Token = "0x17000007")]
		public int WaitSnd
		{
			[Token(Token = "0x600003F")]
			[Address(RVA = "0x10277B0", Offset = "0x1026BB0", VA = "0x110277B0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000040")]
		[Address(RVA = "0x1027520", Offset = "0x1026920", VA = "0x11027520")]
		public Kcp(uint conv, Action<byte[], int> output)
		{
		}

		// Token: 0x06000048 RID: 72 RVA: 0x0000216E File Offset: 0x0000036E
		[Token(Token = "0x6000041")]
		[Address(RVA = "0x1026EB0", Offset = "0x10262B0", VA = "0x11026EB0")]
		private Segment SegmentNew()
		{
			return null;
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000042")]
		[Address(RVA = "0x1026E60", Offset = "0x1026260", VA = "0x11026E60")]
		private void SegmentDelete(Segment seg)
		{
		}

		// Token: 0x0600004A RID: 74 RVA: 0x000021BC File Offset: 0x000003BC
		[Token(Token = "0x6000043")]
		[Address(RVA = "0x1026A80", Offset = "0x1025E80", VA = "0x11026A80")]
		public int Receive(byte[] buffer, int len)
		{
			return 0;
		}

		// Token: 0x0600004B RID: 75 RVA: 0x000021D4 File Offset: 0x000003D4
		[Token(Token = "0x6000044")]
		[Address(RVA = "0x1026870", Offset = "0x1025C70", VA = "0x11026870")]
		public int PeekSize()
		{
			return 0;
		}

		// Token: 0x0600004C RID: 76 RVA: 0x000021EC File Offset: 0x000003EC
		[Token(Token = "0x6000045")]
		[Address(RVA = "0x1026F00", Offset = "0x1026300", VA = "0x11026F00")]
		public int Send(byte[] buffer, int offset, int len)
		{
			return 0;
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000046")]
		[Address(RVA = "0x1027370", Offset = "0x1026770", VA = "0x11027370")]
		private void UpdateAck(int rtt)
		{
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000047")]
		[Address(RVA = "0x1027240", Offset = "0x1026640", VA = "0x11027240")]
		internal void ShrinkBuf()
		{
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000048")]
		[Address(RVA = "0x1026390", Offset = "0x1025790", VA = "0x11026390")]
		internal void ParseAck(uint sn)
		{
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000049")]
		[Address(RVA = "0x1026710", Offset = "0x1025B10", VA = "0x11026710")]
		private void ParseUna(uint una)
		{
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600004A")]
		[Address(RVA = "0x10265D0", Offset = "0x10259D0", VA = "0x110265D0")]
		private void ParseFastack(uint sn, uint ts)
		{
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600004B")]
		[Address(RVA = "0x1024D70", Offset = "0x1024170", VA = "0x11024D70")]
		private void AckPush(uint sn, uint ts)
		{
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600004C")]
		[Address(RVA = "0x1026470", Offset = "0x1025870", VA = "0x11026470")]
		private void ParseData(Segment newseg)
		{
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600004D")]
		[Address(RVA = "0x1026130", Offset = "0x1025530", VA = "0x11026130")]
		internal void InsertSegmentInReceiveBuffer(Segment newseg)
		{
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600004E")]
		[Address(RVA = "0x1026200", Offset = "0x1025600", VA = "0x11026200")]
		private void MoveReceiveBufferDataToReceiveQueue()
		{
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00002204 File Offset: 0x00000404
		[Token(Token = "0x600004F")]
		[Address(RVA = "0x10258C0", Offset = "0x1024CC0", VA = "0x110258C0")]
		public int Input(byte[] data, int offset, int size)
		{
			return 0;
		}

		// Token: 0x06000057 RID: 87 RVA: 0x0000221C File Offset: 0x0000041C
		[Token(Token = "0x6000050")]
		[Address(RVA = "0x10274C0", Offset = "0x10268C0", VA = "0x110274C0")]
		private uint WndUnused()
		{
			return 0U;
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000051")]
		[Address(RVA = "0x1024FB0", Offset = "0x10243B0", VA = "0x11024FB0")]
		public void Flush()
		{
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000052")]
		[Address(RVA = "0x1027460", Offset = "0x1026860", VA = "0x11027460")]
		public void Update(uint currentTimeMilliSeconds)
		{
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00002234 File Offset: 0x00000434
		[Token(Token = "0x6000053")]
		[Address(RVA = "0x1024DC0", Offset = "0x10241C0", VA = "0x11024DC0")]
		public uint Check(uint current_)
		{
			return 0U;
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000054")]
		[Address(RVA = "0x1027100", Offset = "0x1026500", VA = "0x11027100")]
		public void SetMtu(uint mtu)
		{
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000055")]
		[Address(RVA = "0x10270D0", Offset = "0x10264D0", VA = "0x110270D0")]
		public void SetInterval(uint interval)
		{
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000056")]
		[Address(RVA = "0x1027180", Offset = "0x1026580", VA = "0x11027180")]
		public void SetNoDelay(uint nodelay, uint interval = 100U, int resend = 0, bool nocwnd = false)
		{
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000057")]
		[Address(RVA = "0x10271D0", Offset = "0x10265D0", VA = "0x110271D0")]
		public void SetWindowSize(uint sendWindow, uint receiveWindow)
		{
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000058")]
		[Address(RVA = "0x1027300", Offset = "0x1026700", VA = "0x11027300")]
		[CompilerGenerated]
		private void <Flush>g__MakeSpace|81_0(int space, ref Kcp.<>c__DisplayClass81_0 A_2)
		{
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000059")]
		[Address(RVA = "0x10272A0", Offset = "0x10266A0", VA = "0x110272A0")]
		[CompilerGenerated]
		private void <Flush>g__FlushBuffer|81_1(ref Kcp.<>c__DisplayClass81_0 A_1)
		{
		}

		// Token: 0x04000051 RID: 81
		[Token(Token = "0x400004A")]
		public const int RTO_NDL = 30;

		// Token: 0x04000052 RID: 82
		[Token(Token = "0x400004B")]
		public const int RTO_MIN = 100;

		// Token: 0x04000053 RID: 83
		[Token(Token = "0x400004C")]
		public const int RTO_DEF = 200;

		// Token: 0x04000054 RID: 84
		[Token(Token = "0x400004D")]
		public const int RTO_MAX = 60000;

		// Token: 0x04000055 RID: 85
		[Token(Token = "0x400004E")]
		public const int CMD_PUSH = 81;

		// Token: 0x04000056 RID: 86
		[Token(Token = "0x400004F")]
		public const int CMD_ACK = 82;

		// Token: 0x04000057 RID: 87
		[Token(Token = "0x4000050")]
		public const int CMD_WASK = 83;

		// Token: 0x04000058 RID: 88
		[Token(Token = "0x4000051")]
		public const int CMD_WINS = 84;

		// Token: 0x04000059 RID: 89
		[Token(Token = "0x4000052")]
		public const int ASK_SEND = 1;

		// Token: 0x0400005A RID: 90
		[Token(Token = "0x4000053")]
		public const int ASK_TELL = 2;

		// Token: 0x0400005B RID: 91
		[Token(Token = "0x4000054")]
		public const int WND_SND = 32;

		// Token: 0x0400005C RID: 92
		[Token(Token = "0x4000055")]
		public const int WND_RCV = 128;

		// Token: 0x0400005D RID: 93
		[Token(Token = "0x4000056")]
		public const int MTU_DEF = 1200;

		// Token: 0x0400005E RID: 94
		[Token(Token = "0x4000057")]
		public const int ACK_FAST = 3;

		// Token: 0x0400005F RID: 95
		[Token(Token = "0x4000058")]
		public const int INTERVAL = 100;

		// Token: 0x04000060 RID: 96
		[Token(Token = "0x4000059")]
		public const int OVERHEAD = 24;

		// Token: 0x04000061 RID: 97
		[Token(Token = "0x400005A")]
		public const int FRG_MAX = 255;

		// Token: 0x04000062 RID: 98
		[Token(Token = "0x400005B")]
		public const int DEADLINK = 20;

		// Token: 0x04000063 RID: 99
		[Token(Token = "0x400005C")]
		public const int THRESH_INIT = 2;

		// Token: 0x04000064 RID: 100
		[Token(Token = "0x400005D")]
		public const int THRESH_MIN = 2;

		// Token: 0x04000065 RID: 101
		[Token(Token = "0x400005E")]
		public const int PROBE_INIT = 7000;

		// Token: 0x04000066 RID: 102
		[Token(Token = "0x400005F")]
		public const int PROBE_LIMIT = 120000;

		// Token: 0x04000067 RID: 103
		[Token(Token = "0x4000060")]
		public const int FASTACK_LIMIT = 5;

		// Token: 0x04000068 RID: 104
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000061")]
		internal int state;

		// Token: 0x04000069 RID: 105
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000062")]
		private readonly uint conv;

		// Token: 0x0400006A RID: 106
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000063")]
		internal uint mtu;

		// Token: 0x0400006B RID: 107
		[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000064")]
		internal uint mss;

		// Token: 0x0400006C RID: 108
		[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000065")]
		internal uint snd_una;

		// Token: 0x0400006D RID: 109
		[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000066")]
		internal uint snd_nxt;

		// Token: 0x0400006E RID: 110
		[Cpp2IlInjected.FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000067")]
		internal uint rcv_nxt;

		// Token: 0x0400006F RID: 111
		[Cpp2IlInjected.FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000068")]
		internal uint ssthresh;

		// Token: 0x04000070 RID: 112
		[Cpp2IlInjected.FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000069")]
		internal int rx_rttval;

		// Token: 0x04000071 RID: 113
		[Cpp2IlInjected.FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x400006A")]
		internal int rx_srtt;

		// Token: 0x04000072 RID: 114
		[Cpp2IlInjected.FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400006B")]
		internal int rx_rto;

		// Token: 0x04000073 RID: 115
		[Cpp2IlInjected.FieldOffset(Offset = "0x34")]
		[Token(Token = "0x400006C")]
		internal int rx_minrto;

		// Token: 0x04000074 RID: 116
		[Cpp2IlInjected.FieldOffset(Offset = "0x38")]
		[Token(Token = "0x400006D")]
		internal uint snd_wnd;

		// Token: 0x04000075 RID: 117
		[Cpp2IlInjected.FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x400006E")]
		internal uint rcv_wnd;

		// Token: 0x04000076 RID: 118
		[Cpp2IlInjected.FieldOffset(Offset = "0x40")]
		[Token(Token = "0x400006F")]
		internal uint rmt_wnd;

		// Token: 0x04000077 RID: 119
		[Cpp2IlInjected.FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000070")]
		internal uint cwnd;

		// Token: 0x04000078 RID: 120
		[Cpp2IlInjected.FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000071")]
		internal uint probe;

		// Token: 0x04000079 RID: 121
		[Cpp2IlInjected.FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x4000072")]
		internal uint interval;

		// Token: 0x0400007A RID: 122
		[Cpp2IlInjected.FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000073")]
		internal uint ts_flush;

		// Token: 0x0400007B RID: 123
		[Cpp2IlInjected.FieldOffset(Offset = "0x54")]
		[Token(Token = "0x4000074")]
		internal uint xmit;

		// Token: 0x0400007C RID: 124
		[Cpp2IlInjected.FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000075")]
		internal uint nodelay;

		// Token: 0x0400007D RID: 125
		[Cpp2IlInjected.FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x4000076")]
		internal bool updated;

		// Token: 0x0400007E RID: 126
		[Cpp2IlInjected.FieldOffset(Offset = "0x60")]
		[Token(Token = "0x4000077")]
		internal uint ts_probe;

		// Token: 0x0400007F RID: 127
		[Cpp2IlInjected.FieldOffset(Offset = "0x64")]
		[Token(Token = "0x4000078")]
		internal uint probe_wait;

		// Token: 0x04000080 RID: 128
		[Cpp2IlInjected.FieldOffset(Offset = "0x68")]
		[Token(Token = "0x4000079")]
		internal uint dead_link;

		// Token: 0x04000081 RID: 129
		[Cpp2IlInjected.FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x400007A")]
		internal uint incr;

		// Token: 0x04000082 RID: 130
		[Cpp2IlInjected.FieldOffset(Offset = "0x70")]
		[Token(Token = "0x400007B")]
		internal uint current;

		// Token: 0x04000083 RID: 131
		[Cpp2IlInjected.FieldOffset(Offset = "0x74")]
		[Token(Token = "0x400007C")]
		internal int fastresend;

		// Token: 0x04000084 RID: 132
		[Cpp2IlInjected.FieldOffset(Offset = "0x78")]
		[Token(Token = "0x400007D")]
		internal int fastlimit;

		// Token: 0x04000085 RID: 133
		[Cpp2IlInjected.FieldOffset(Offset = "0x7C")]
		[Token(Token = "0x400007E")]
		internal bool nocwnd;

		// Token: 0x04000086 RID: 134
		[Cpp2IlInjected.FieldOffset(Offset = "0x80")]
		[Token(Token = "0x400007F")]
		internal readonly Queue<Segment> snd_queue;

		// Token: 0x04000087 RID: 135
		[Cpp2IlInjected.FieldOffset(Offset = "0x84")]
		[Token(Token = "0x4000080")]
		internal readonly Queue<Segment> rcv_queue;

		// Token: 0x04000088 RID: 136
		[Cpp2IlInjected.FieldOffset(Offset = "0x88")]
		[Token(Token = "0x4000081")]
		internal readonly List<Segment> snd_buf;

		// Token: 0x04000089 RID: 137
		[Cpp2IlInjected.FieldOffset(Offset = "0x8C")]
		[Token(Token = "0x4000082")]
		internal readonly List<Segment> rcv_buf;

		// Token: 0x0400008A RID: 138
		[Cpp2IlInjected.FieldOffset(Offset = "0x90")]
		[Token(Token = "0x4000083")]
		internal readonly List<Kcp.AckItem> acklist;

		// Token: 0x0400008B RID: 139
		[Cpp2IlInjected.FieldOffset(Offset = "0x94")]
		[Token(Token = "0x4000084")]
		internal byte[] buffer;

		// Token: 0x0400008C RID: 140
		[Cpp2IlInjected.FieldOffset(Offset = "0x98")]
		[Token(Token = "0x4000085")]
		private readonly Action<byte[], int> output;

		// Token: 0x0400008D RID: 141
		[Cpp2IlInjected.FieldOffset(Offset = "0x9C")]
		[Token(Token = "0x4000086")]
		private readonly Pool<Segment> SegmentPool;

		// Token: 0x02000011 RID: 17
		[Token(Token = "0x2000014")]
		internal struct AckItem
		{
			// Token: 0x0400008E RID: 142
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400009D")]
			internal uint serialNumber;

			// Token: 0x0400008F RID: 143
			[Cpp2IlInjected.FieldOffset(Offset = "0x4")]
			[Token(Token = "0x400009E")]
			internal uint timestamp;
		}

		// Token: 0x02000012 RID: 18
		[Token(Token = "0x2000015")]
		[CompilerGenerated]
		[Serializable]
		private sealed class <>c
		{
			// Token: 0x06000061 RID: 97 RVA: 0x00002066 File Offset: 0x00000266
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x6000071")]
			[Address(RVA = "0x1027FF0", Offset = "0x10273F0", VA = "0x11027FF0")]
			static <>c()
			{
			}

			// Token: 0x06000062 RID: 98 RVA: 0x00002066 File Offset: 0x00000266
			[Token(Token = "0x6000072")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c()
			{
			}

			// Token: 0x06000063 RID: 99 RVA: 0x0000216E File Offset: 0x0000036E
			[Token(Token = "0x6000073")]
			[Address(RVA = "0x1027B20", Offset = "0x1026F20", VA = "0x11027B20")]
			internal Segment <.ctor>b__64_0()
			{
				return null;
			}

			// Token: 0x06000064 RID: 100 RVA: 0x00002066 File Offset: 0x00000266
			[Token(Token = "0x6000074")]
			[Address(RVA = "0x1027BA0", Offset = "0x1026FA0", VA = "0x11027BA0")]
			internal void <.ctor>b__64_1(Segment segment)
			{
			}

			// Token: 0x04000090 RID: 144
			[Token(Token = "0x400009F")]
			public static readonly Kcp.<>c <>9;

			// Token: 0x04000091 RID: 145
			[Token(Token = "0x40000A0")]
			public static Func<Segment> <>9__64_0;

			// Token: 0x04000092 RID: 146
			[Token(Token = "0x40000A1")]
			public static Action<Segment> <>9__64_1;
		}

		// Token: 0x02000013 RID: 19
		[Token(Token = "0x2000016")]
		[CompilerGenerated]
		[StructLayout(3)]
		private struct <>c__DisplayClass81_0
		{
			// Token: 0x04000093 RID: 147
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40000A2")]
			public int size;

			// Token: 0x04000094 RID: 148
			[Cpp2IlInjected.FieldOffset(Offset = "0x4")]
			[Token(Token = "0x40000A3")]
			public Kcp <>4__this;
		}
	}
}
