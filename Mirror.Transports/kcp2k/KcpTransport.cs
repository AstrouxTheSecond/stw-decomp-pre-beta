using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using Mirror;
using Unity.Collections;
using UnityEngine;

namespace kcp2k
{
	// Token: 0x02000005 RID: 5
	[Token(Token = "0x2000005")]
	[DisallowMultipleComponent]
	[Attribute(Name = "HelpURLAttribute", RVA = "0x52590", Offset = "0x51990")]
	public class KcpTransport : Transport
	{
		// Token: 0x06000039 RID: 57 RVA: 0x00002178 File Offset: 0x00000378
		[Token(Token = "0x6000039")]
		[Address(RVA = "0x104B9F0", Offset = "0x104ADF0", VA = "0x1104B9F0")]
		public static int FromKcpChannel(KcpChannel channel)
		{
			return 0;
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00002190 File Offset: 0x00000390
		[Token(Token = "0x600003A")]
		[Address(RVA = "0x104CF20", Offset = "0x104C320", VA = "0x1104CF20")]
		public static KcpChannel ToKcpChannel(int channel)
		{
			return (KcpChannel)0;
		}

		// Token: 0x0600003B RID: 59 RVA: 0x000021A8 File Offset: 0x000003A8
		[Token(Token = "0x600003B")]
		[Address(RVA = "0x104CF60", Offset = "0x104C360", VA = "0x1104CF60")]
		public static TransportError ToTransportError(ErrorCode error)
		{
			return TransportError.DnsResolve;
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600003C")]
		[Address(RVA = "0x104B3B0", Offset = "0x104A7B0", VA = "0x1104B3B0")]
		private void Awake()
		{
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600003D")]
		[Address(RVA = "0x104CB00", Offset = "0x104BF00", VA = "0x1104CB00")]
		private void OnValidate()
		{
		}

		// Token: 0x0600003E RID: 62 RVA: 0x000021C0 File Offset: 0x000003C0
		[Token(Token = "0x600003E")]
		[Address(RVA = "0x873820", Offset = "0x872C20", VA = "0x10873820", Slot = "4")]
		public override bool Available()
		{
			return default(bool);
		}

		// Token: 0x0600003F RID: 63 RVA: 0x000021D8 File Offset: 0x000003D8
		[Token(Token = "0x600003F")]
		[Address(RVA = "0x104B8A0", Offset = "0x104ACA0", VA = "0x1104B8A0", Slot = "5")]
		public override bool ClientConnected()
		{
			return default(bool);
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000040")]
		[Address(RVA = "0x104B870", Offset = "0x104AC70", VA = "0x1104B870", Slot = "6")]
		public override void ClientConnect(string address)
		{
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000041")]
		[Address(RVA = "0x104B780", Offset = "0x104AB80", VA = "0x1104B780", Slot = "7")]
		public override void ClientConnect(Uri uri)
		{
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000042")]
		[Address(RVA = "0x104B960", Offset = "0x104AD60", VA = "0x1104B960", Slot = "8")]
		public override void ClientSend(ArraySegment<byte> segment, int channelId)
		{
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000043")]
		[Address(RVA = "0x104B8C0", Offset = "0x104ACC0", VA = "0x1104B8C0", Slot = "9")]
		public override void ClientDisconnect()
		{
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000044")]
		[Address(RVA = "0x104B8F0", Offset = "0x104ACF0", VA = "0x1104B8F0", Slot = "19")]
		public override void ClientEarlyUpdate()
		{
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000045")]
		[Address(RVA = "0x104B930", Offset = "0x104AD30", VA = "0x1104B930", Slot = "21")]
		public override void ClientLateUpdate()
		{
		}

		// Token: 0x06000046 RID: 70 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x6000046")]
		[Address(RVA = "0x104CEA0", Offset = "0x104C2A0", VA = "0x1104CEA0", Slot = "10")]
		public override Uri ServerUri()
		{
			return null;
		}

		// Token: 0x06000047 RID: 71 RVA: 0x000021F0 File Offset: 0x000003F0
		[Token(Token = "0x6000047")]
		[Address(RVA = "0x104CC60", Offset = "0x104C060", VA = "0x1104CC60", Slot = "11")]
		public override bool ServerActive()
		{
			return default(bool);
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000048")]
		[Address(RVA = "0x104CE40", Offset = "0x104C240", VA = "0x1104CE40", Slot = "12")]
		public override void ServerStart()
		{
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000049")]
		[Address(RVA = "0x104CDA0", Offset = "0x104C1A0", VA = "0x1104CDA0", Slot = "13")]
		public override void ServerSend(int connectionId, ArraySegment<byte> segment, int channelId)
		{
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600004A")]
		[Address(RVA = "0x104CC90", Offset = "0x104C090", VA = "0x1104CC90", Slot = "14")]
		public override void ServerDisconnect(int connectionId)
		{
		}

		// Token: 0x0600004B RID: 75 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x600004B")]
		[Address(RVA = "0x104CD00", Offset = "0x104C100", VA = "0x1104CD00", Slot = "15")]
		public override string ServerGetClientAddress(int connectionId)
		{
			return null;
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600004C")]
		[Address(RVA = "0x104CE70", Offset = "0x104C270", VA = "0x1104CE70", Slot = "16")]
		public override void ServerStop()
		{
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600004D")]
		[Address(RVA = "0x104CCC0", Offset = "0x104C0C0", VA = "0x1104CCC0", Slot = "20")]
		public override void ServerEarlyUpdate()
		{
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600004E")]
		[Address(RVA = "0x104CD70", Offset = "0x104C170", VA = "0x1104CD70", Slot = "22")]
		public override void ServerLateUpdate()
		{
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600004F")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "23")]
		public override void Shutdown()
		{
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00002208 File Offset: 0x00000408
		[Token(Token = "0x6000050")]
		[Address(RVA = "0x104BCB0", Offset = "0x104B0B0", VA = "0x1104BCB0", Slot = "17")]
		public override int GetMaxPacketSize(int channelId = 0)
		{
			return 0;
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00002220 File Offset: 0x00000420
		[Token(Token = "0x6000051")]
		[Address(RVA = "0x104BCA0", Offset = "0x104B0A0", VA = "0x1104BCA0", Slot = "18")]
		public override int GetBatchThreshold(int channelId)
		{
			return 0;
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00002238 File Offset: 0x00000438
		[Token(Token = "0x6000052")]
		[Address(RVA = "0x104BB50", Offset = "0x104AF50", VA = "0x1104BB50")]
		public long GetAverageMaxSendRate()
		{
			return 0L;
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00002250 File Offset: 0x00000450
		[Token(Token = "0x6000053")]
		[Address(RVA = "0x104BA00", Offset = "0x104AE00", VA = "0x1104BA00")]
		public long GetAverageMaxReceiveRate()
		{
			return 0L;
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00002268 File Offset: 0x00000468
		[Token(Token = "0x6000054")]
		[Address(RVA = "0x104BFB0", Offset = "0x104B3B0", VA = "0x1104BFB0")]
		private long GetTotalSendQueue()
		{
			return 0L;
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00002280 File Offset: 0x00000480
		[Token(Token = "0x6000055")]
		[Address(RVA = "0x104BDD0", Offset = "0x104B1D0", VA = "0x1104BDD0")]
		private long GetTotalReceiveQueue()
		{
			return 0L;
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00002298 File Offset: 0x00000498
		[Token(Token = "0x6000056")]
		[Address(RVA = "0x104BEC0", Offset = "0x104B2C0", VA = "0x1104BEC0")]
		private long GetTotalSendBuffer()
		{
			return 0L;
		}

		// Token: 0x06000057 RID: 87 RVA: 0x000022B0 File Offset: 0x000004B0
		[Token(Token = "0x6000057")]
		[Address(RVA = "0x104BCE0", Offset = "0x104B0E0", VA = "0x1104BCE0")]
		private long GetTotalReceiveBuffer()
		{
			return 0L;
		}

		// Token: 0x06000058 RID: 88 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x6000058")]
		[Address(RVA = "0x104CB30", Offset = "0x104BF30", VA = "0x1104CB30")]
		public static string PrettyBytes(long bytes)
		{
			return null;
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000059")]
		[Address(RVA = "0x104C0A0", Offset = "0x104B4A0", VA = "0x1104C0A0")]
		private void OnLogStatistics()
		{
		}

		// Token: 0x0600005A RID: 90 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x600005A")]
		[Address(RVA = "0x104CF30", Offset = "0x104C330", VA = "0x1104CF30", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600005B")]
		[Address(RVA = "0x104D290", Offset = "0x104C690", VA = "0x1104D290")]
		public KcpTransport()
		{
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600005C")]
		[Address(RVA = "0x690690", Offset = "0x68FA90", VA = "0x10690690")]
		[CompilerGenerated]
		private void <Awake>b__23_1()
		{
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600005D")]
		[Address(RVA = "0x104D030", Offset = "0x104C430", VA = "0x1104D030")]
		[CompilerGenerated]
		private void <Awake>b__23_2(ArraySegment<byte> message, KcpChannel channel)
		{
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600005E")]
		[Address(RVA = "0x104D090", Offset = "0x104C490", VA = "0x1104D090")]
		[CompilerGenerated]
		private void <Awake>b__23_3()
		{
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600005F")]
		[Address(RVA = "0x104D0C0", Offset = "0x104C4C0", VA = "0x1104D0C0")]
		[CompilerGenerated]
		private void <Awake>b__23_4(ErrorCode error, string reason)
		{
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000060")]
		[Address(RVA = "0x104D120", Offset = "0x104C520", VA = "0x1104D120")]
		[CompilerGenerated]
		private void <Awake>b__23_5(int connectionId)
		{
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000061")]
		[Address(RVA = "0x104D170", Offset = "0x104C570", VA = "0x1104D170")]
		[CompilerGenerated]
		private void <Awake>b__23_6(int connectionId, ArraySegment<byte> message, KcpChannel channel)
		{
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000062")]
		[Address(RVA = "0x104D1E0", Offset = "0x104C5E0", VA = "0x1104D1E0")]
		[CompilerGenerated]
		private void <Awake>b__23_7(int connectionId)
		{
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000063")]
		[Address(RVA = "0x104D230", Offset = "0x104C630", VA = "0x1104D230")]
		[CompilerGenerated]
		private void <Awake>b__23_8(int connectionId, ErrorCode error, string reason)
		{
		}

		// Token: 0x04000020 RID: 32
		[Token(Token = "0x4000020")]
		public const string Scheme = "kcp";

		// Token: 0x04000021 RID: 33
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000021")]
		[Attribute(Name = "HeaderAttribute", RVA = "0x526B0", Offset = "0x51AB0")]
		public ushort Port;

		// Token: 0x04000022 RID: 34
		[FieldOffset(Offset = "0x36")]
		[Token(Token = "0x4000022")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x52710", Offset = "0x51B10")]
		public bool DualMode;

		// Token: 0x04000023 RID: 35
		[FieldOffset(Offset = "0x37")]
		[Token(Token = "0x4000023")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x52890", Offset = "0x51C90")]
		public bool NoDelay;

		// Token: 0x04000024 RID: 36
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000024")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x52950", Offset = "0x51D50")]
		public uint Interval;

		// Token: 0x04000025 RID: 37
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000025")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x52A50", Offset = "0x51E50")]
		public int Timeout;

		// Token: 0x04000026 RID: 38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000026")]
		[Attribute(Name = "HeaderAttribute", RVA = "0x52AE0", Offset = "0x51EE0")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x52AE0", Offset = "0x51EE0")]
		public int FastResend;

		// Token: 0x04000027 RID: 39
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000027")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x52BC0", Offset = "0x51FC0")]
		private bool CongestionWindow;

		// Token: 0x04000028 RID: 40
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000028")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x52C20", Offset = "0x52020")]
		public uint SendWindowSize;

		// Token: 0x04000029 RID: 41
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x4000029")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x52C80", Offset = "0x52080")]
		public uint ReceiveWindowSize;

		// Token: 0x0400002A RID: 42
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x400002A")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x52CE0", Offset = "0x520E0")]
		public uint MaxRetransmit;

		// Token: 0x0400002B RID: 43
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x400002B")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x52D40", Offset = "0x52140")]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x52D40", Offset = "0x52140")]
		public bool MaximizeSocketBuffers;

		// Token: 0x0400002C RID: 44
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x400002C")]
		[ReadOnly]
		[Attribute(Name = "HeaderAttribute", RVA = "0x52DC0", Offset = "0x521C0")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x52DC0", Offset = "0x521C0")]
		public int ReliableMaxMessageSize;

		// Token: 0x0400002D RID: 45
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x400002D")]
		[ReadOnly]
		[Attribute(Name = "TooltipAttribute", RVA = "0x52E50", Offset = "0x52250")]
		public int UnreliableMaxMessageSize;

		// Token: 0x0400002E RID: 46
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x400002E")]
		private KcpConfig config;

		// Token: 0x0400002F RID: 47
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x400002F")]
		private KcpServer server;

		// Token: 0x04000030 RID: 48
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x4000030")]
		private KcpClient client;

		// Token: 0x04000031 RID: 49
		[FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x4000031")]
		[Attribute(Name = "HeaderAttribute", RVA = "0x224B0", Offset = "0x218B0")]
		public bool debugLog;

		// Token: 0x04000032 RID: 50
		[FieldOffset(Offset = "0x6D")]
		[Token(Token = "0x4000032")]
		public bool statisticsGUI;

		// Token: 0x04000033 RID: 51
		[FieldOffset(Offset = "0x6E")]
		[Token(Token = "0x4000033")]
		public bool statisticsLog;

		// Token: 0x02000006 RID: 6
		[Token(Token = "0x2000006")]
		[CompilerGenerated]
		[Serializable]
		private sealed class <>c
		{
			// Token: 0x06000064 RID: 100 RVA: 0x00002050 File Offset: 0x00000250
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x6000064")]
			[Address(RVA = "0x104EE60", Offset = "0x104E260", VA = "0x1104EE60")]
			static <>c()
			{
			}

			// Token: 0x06000065 RID: 101 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000065")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c()
			{
			}

			// Token: 0x06000066 RID: 102 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000066")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
			internal void <Awake>b__23_0(string _)
			{
			}

			// Token: 0x06000067 RID: 103 RVA: 0x000022C8 File Offset: 0x000004C8
			[Token(Token = "0x6000067")]
			[Address(RVA = "0x104EDC0", Offset = "0x104E1C0", VA = "0x1104EDC0")]
			internal long <GetAverageMaxSendRate>b__45_0(KcpServerConnection conn)
			{
				return 0L;
			}

			// Token: 0x06000068 RID: 104 RVA: 0x000022E0 File Offset: 0x000004E0
			[Token(Token = "0x6000068")]
			[Address(RVA = "0x104EDA0", Offset = "0x104E1A0", VA = "0x1104EDA0")]
			internal long <GetAverageMaxReceiveRate>b__46_0(KcpServerConnection conn)
			{
				return 0L;
			}

			// Token: 0x06000069 RID: 105 RVA: 0x000022F8 File Offset: 0x000004F8
			[Token(Token = "0x6000069")]
			[Address(RVA = "0x104EE40", Offset = "0x104E240", VA = "0x1104EE40")]
			internal int <GetTotalSendQueue>b__47_0(KcpServerConnection conn)
			{
				return 0;
			}

			// Token: 0x0600006A RID: 106 RVA: 0x00002310 File Offset: 0x00000510
			[Token(Token = "0x600006A")]
			[Address(RVA = "0x104EE00", Offset = "0x104E200", VA = "0x1104EE00")]
			internal int <GetTotalReceiveQueue>b__48_0(KcpServerConnection conn)
			{
				return 0;
			}

			// Token: 0x0600006B RID: 107 RVA: 0x00002328 File Offset: 0x00000528
			[Token(Token = "0x600006B")]
			[Address(RVA = "0x104EE20", Offset = "0x104E220", VA = "0x1104EE20")]
			internal int <GetTotalSendBuffer>b__49_0(KcpServerConnection conn)
			{
				return 0;
			}

			// Token: 0x0600006C RID: 108 RVA: 0x00002340 File Offset: 0x00000540
			[Token(Token = "0x600006C")]
			[Address(RVA = "0x104EDE0", Offset = "0x104E1E0", VA = "0x1104EDE0")]
			internal int <GetTotalReceiveBuffer>b__50_0(KcpServerConnection conn)
			{
				return 0;
			}

			// Token: 0x04000034 RID: 52
			[Token(Token = "0x4000034")]
			public static readonly KcpTransport.<>c <>9;

			// Token: 0x04000035 RID: 53
			[Token(Token = "0x4000035")]
			public static Action<string> <>9__23_0;

			// Token: 0x04000036 RID: 54
			[Token(Token = "0x4000036")]
			public static Func<KcpServerConnection, long> <>9__45_0;

			// Token: 0x04000037 RID: 55
			[Token(Token = "0x4000037")]
			public static Func<KcpServerConnection, long> <>9__46_0;

			// Token: 0x04000038 RID: 56
			[Token(Token = "0x4000038")]
			public static Func<KcpServerConnection, int> <>9__47_0;

			// Token: 0x04000039 RID: 57
			[Token(Token = "0x4000039")]
			public static Func<KcpServerConnection, int> <>9__48_0;

			// Token: 0x0400003A RID: 58
			[Token(Token = "0x400003A")]
			public static Func<KcpServerConnection, int> <>9__49_0;

			// Token: 0x0400003B RID: 59
			[Token(Token = "0x400003B")]
			public static Func<KcpServerConnection, int> <>9__50_0;
		}
	}
}
