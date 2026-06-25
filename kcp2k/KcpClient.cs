using System;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace kcp2k
{
	// Token: 0x02000006 RID: 6
	[Token(Token = "0x2000006")]
	public class KcpClient
	{
		// Token: 0x06000005 RID: 5 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000005")]
		[Address(RVA = "0x1021E90", Offset = "0x1021290", VA = "0x11021E90")]
		public KcpClient(Action OnConnected, Action<ArraySegment<byte>, KcpChannel> OnData, Action OnDisconnected, Action<ErrorCode, string> OnError)
		{
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000006")]
		[Address(RVA = "0x1021470", Offset = "0x1020870", VA = "0x11021470")]
		public void Connect(string address, ushort port, KcpConfig config)
		{
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002068 File Offset: 0x00000268
		[Token(Token = "0x6000007")]
		[Address(RVA = "0x1021880", Offset = "0x1020C80", VA = "0x11021880", Slot = "4")]
		protected virtual bool RawReceive(out ArraySegment<byte> segment)
		{
			return default(bool);
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000008")]
		[Address(RVA = "0x1021A40", Offset = "0x1020E40", VA = "0x11021A40", Slot = "5")]
		protected virtual void RawSend(ArraySegment<byte> data)
		{
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000009")]
		[Address(RVA = "0x1021A90", Offset = "0x1020E90", VA = "0x11021A90")]
		public void Send(ArraySegment<byte> segment, KcpChannel channel)
		{
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600000A")]
		[Address(RVA = "0x1021850", Offset = "0x1020C50", VA = "0x11021850")]
		public void Disconnect()
		{
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600000B")]
		[Address(RVA = "0x1021B30", Offset = "0x1020F30", VA = "0x11021B30")]
		public void TickIncoming()
		{
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600000C")]
		[Address(RVA = "0x1021BD0", Offset = "0x1020FD0", VA = "0x11021BD0")]
		public void TickOutgoing()
		{
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600000D")]
		[Address(RVA = "0x1021BF0", Offset = "0x1020FF0", VA = "0x11021BF0")]
		public void Tick()
		{
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600000E")]
		[Address(RVA = "0x1021CA0", Offset = "0x10210A0", VA = "0x11021CA0")]
		[CompilerGenerated]
		private void <Connect>b__10_0()
		{
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600000F")]
		[Address(RVA = "0x1021D30", Offset = "0x1021130", VA = "0x11021D30")]
		[CompilerGenerated]
		private void <Connect>b__10_1(ArraySegment<byte> message, KcpChannel channel)
		{
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000010")]
		[Address(RVA = "0x1021D90", Offset = "0x1021190", VA = "0x11021D90")]
		[CompilerGenerated]
		private void <Connect>b__10_2()
		{
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000011")]
		[Address(RVA = "0x1021E40", Offset = "0x1021240", VA = "0x11021E40")]
		[CompilerGenerated]
		private void <Connect>b__10_3(ErrorCode error, string reason)
		{
		}

		// Token: 0x0400000C RID: 12
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400000C")]
		public KcpPeer peer;

		// Token: 0x0400000D RID: 13
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400000D")]
		protected Socket socket;

		// Token: 0x0400000E RID: 14
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400000E")]
		public EndPoint remoteEndPoint;

		// Token: 0x0400000F RID: 15
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400000F")]
		protected readonly byte[] rawReceiveBuffer;

		// Token: 0x04000010 RID: 16
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000010")]
		public Action OnConnected;

		// Token: 0x04000011 RID: 17
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000011")]
		public Action<ArraySegment<byte>, KcpChannel> OnData;

		// Token: 0x04000012 RID: 18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000012")]
		public Action OnDisconnected;

		// Token: 0x04000013 RID: 19
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000013")]
		public Action<ErrorCode, string> OnError;

		// Token: 0x04000014 RID: 20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000014")]
		public bool connected;
	}
}
