using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace kcp2k
{
	// Token: 0x0200000B RID: 11
	[Token(Token = "0x200000B")]
	public class KcpServer
	{
		// Token: 0x0600002E RID: 46 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600002E")]
		[Address(RVA = "0x1024C50", Offset = "0x1024050", VA = "0x11024C50")]
		public KcpServer(Action<int> OnConnected, Action<int, ArraySegment<byte>, KcpChannel> OnData, Action<int> OnDisconnected, Action<int, ErrorCode, string> OnError, KcpConfig config)
		{
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002158 File Offset: 0x00000358
		[Token(Token = "0x600002F")]
		[Address(RVA = "0x7458E0", Offset = "0x744CE0", VA = "0x107458E0", Slot = "4")]
		public virtual bool IsActive()
		{
			return default(bool);
		}

		// Token: 0x06000030 RID: 48 RVA: 0x0000216E File Offset: 0x0000036E
		[Token(Token = "0x6000030")]
		[Address(RVA = "0x1023D30", Offset = "0x1023130", VA = "0x11023D30")]
		private static Socket CreateServerSocket(bool DualMode, ushort port)
		{
			return null;
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000031")]
		[Address(RVA = "0x1024430", Offset = "0x1023830", VA = "0x11024430", Slot = "5")]
		public virtual void Start(ushort port)
		{
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000032")]
		[Address(RVA = "0x10243A0", Offset = "0x10237A0", VA = "0x110243A0")]
		public void Send(int connectionId, ArraySegment<byte> segment, KcpChannel channel)
		{
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000033")]
		[Address(RVA = "0x1023E60", Offset = "0x1023260", VA = "0x11023E60")]
		public void Disconnect(int connectionId)
		{
		}

		// Token: 0x06000034 RID: 52 RVA: 0x0000216E File Offset: 0x0000036E
		[Token(Token = "0x6000034")]
		[Address(RVA = "0x1023ED0", Offset = "0x10232D0", VA = "0x11023ED0")]
		public IPEndPoint GetClientEndPoint(int connectionId)
		{
			return null;
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00002174 File Offset: 0x00000374
		[Token(Token = "0x6000035")]
		[Address(RVA = "0x10240E0", Offset = "0x10234E0", VA = "0x110240E0", Slot = "6")]
		protected virtual bool RawReceiveFrom(out ArraySegment<byte> segment, out int connectionId)
		{
			return default(bool);
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000036")]
		[Address(RVA = "0x10242C0", Offset = "0x10236C0", VA = "0x110242C0", Slot = "7")]
		protected virtual void RawSend(int connectionId, ArraySegment<byte> data)
		{
		}

		// Token: 0x06000037 RID: 55 RVA: 0x0000218C File Offset: 0x0000038C
		[Token(Token = "0x6000037")]
		[Address(RVA = "0x1023C90", Offset = "0x1023090", VA = "0x11023C90", Slot = "8")]
		protected virtual KcpServerConnection CreateConnection(int connectionId)
		{
			return default(KcpServerConnection);
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000038")]
		[Address(RVA = "0x1023F80", Offset = "0x1023380", VA = "0x11023F80")]
		private void ProcessMessage(ArraySegment<byte> segment, int connectionId)
		{
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000039")]
		[Address(RVA = "0x10246E0", Offset = "0x1023AE0", VA = "0x110246E0", Slot = "9")]
		public virtual void TickIncoming()
		{
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600003A")]
		[Address(RVA = "0x1024AE0", Offset = "0x1023EE0", VA = "0x11024AE0", Slot = "10")]
		public virtual void TickOutgoing()
		{
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600003B")]
		[Address(RVA = "0x1024C20", Offset = "0x1024020", VA = "0x11024C20", Slot = "11")]
		public virtual void Tick()
		{
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600003C")]
		[Address(RVA = "0x10246B0", Offset = "0x1023AB0", VA = "0x110246B0", Slot = "12")]
		public virtual void Stop()
		{
		}

		// Token: 0x0400003B RID: 59
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400003B")]
		public Action<int> OnConnected;

		// Token: 0x0400003C RID: 60
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400003C")]
		public Action<int, ArraySegment<byte>, KcpChannel> OnData;

		// Token: 0x0400003D RID: 61
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400003D")]
		public Action<int> OnDisconnected;

		// Token: 0x0400003E RID: 62
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400003E")]
		public Action<int, ErrorCode, string> OnError;

		// Token: 0x0400003F RID: 63
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400003F")]
		private readonly KcpConfig config;

		// Token: 0x04000040 RID: 64
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000040")]
		protected Socket socket;

		// Token: 0x04000041 RID: 65
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000041")]
		private EndPoint newClientEP;

		// Token: 0x04000042 RID: 66
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000042")]
		protected readonly byte[] rawReceiveBuffer;

		// Token: 0x04000043 RID: 67
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000043")]
		public Dictionary<int, KcpServerConnection> connections;

		// Token: 0x04000044 RID: 68
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000044")]
		private readonly HashSet<int> connectionsToRemove;

		// Token: 0x0200000C RID: 12
		[Token(Token = "0x2000012")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass18_0
		{
			// Token: 0x0600003D RID: 61 RVA: 0x00002066 File Offset: 0x00000266
			[Token(Token = "0x600006A")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass18_0()
			{
			}

			// Token: 0x0600003E RID: 62 RVA: 0x00002066 File Offset: 0x00000266
			[Token(Token = "0x600006B")]
			[Address(RVA = "0x1027C20", Offset = "0x1027020", VA = "0x11027C20")]
			internal void <CreateConnection>b__0(ArraySegment<byte> data)
			{
			}

			// Token: 0x04000045 RID: 69
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000096")]
			public KcpServer <>4__this;

			// Token: 0x04000046 RID: 70
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000097")]
			public int connectionId;
		}

		// Token: 0x0200000D RID: 13
		[Token(Token = "0x2000013")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass19_0
		{
			// Token: 0x0600003F RID: 63 RVA: 0x00002066 File Offset: 0x00000266
			[Token(Token = "0x600006C")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass19_0()
			{
			}

			// Token: 0x06000040 RID: 64 RVA: 0x00002066 File Offset: 0x00000266
			[Token(Token = "0x600006D")]
			[Address(RVA = "0x1027C70", Offset = "0x1027070", VA = "0x11027C70")]
			internal void <ProcessMessage>b__0(ErrorCode error, string reason)
			{
			}

			// Token: 0x06000041 RID: 65 RVA: 0x00002066 File Offset: 0x00000266
			[Token(Token = "0x600006E")]
			[Address(RVA = "0x1027CD0", Offset = "0x10270D0", VA = "0x11027CD0")]
			internal void <ProcessMessage>b__1()
			{
			}

			// Token: 0x06000042 RID: 66 RVA: 0x00002066 File Offset: 0x00000266
			[Token(Token = "0x600006F")]
			[Address(RVA = "0x1027EA0", Offset = "0x10272A0", VA = "0x11027EA0")]
			internal void <ProcessMessage>b__2(ArraySegment<byte> message, KcpChannel channel)
			{
			}

			// Token: 0x06000043 RID: 67 RVA: 0x00002066 File Offset: 0x00000266
			[Token(Token = "0x6000070")]
			[Address(RVA = "0x1027F10", Offset = "0x1027310", VA = "0x11027F10")]
			internal void <ProcessMessage>b__3()
			{
			}

			// Token: 0x04000047 RID: 71
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000098")]
			public KcpServer <>4__this;

			// Token: 0x04000048 RID: 72
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000099")]
			public int connectionId;

			// Token: 0x04000049 RID: 73
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x400009A")]
			public KcpServerConnection connection;

			// Token: 0x0400004A RID: 74
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x400009B")]
			public Action<ArraySegment<byte>, KcpChannel> <>9__2;

			// Token: 0x0400004B RID: 75
			[FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x400009C")]
			public Action <>9__3;
		}
	}
}
