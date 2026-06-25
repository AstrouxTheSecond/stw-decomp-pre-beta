using System;
using System.Net;
using System.Net.Sockets;
using Cpp2IlInjected;

namespace LightReflectiveMirror
{
	// Token: 0x02000017 RID: 23
	[Token(Token = "0x2000017")]
	public class SocketProxy
	{
		// Token: 0x0600009C RID: 156 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600009C")]
		[Address(RVA = "0xC24910", Offset = "0xC23D10", VA = "0x10C24910")]
		public SocketProxy(int port, IPEndPoint remoteEndpoint)
		{
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600009D")]
		[Address(RVA = "0xC24810", Offset = "0xC23C10", VA = "0x10C24810")]
		public SocketProxy(int port)
		{
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600009E")]
		[Address(RVA = "0xC24790", Offset = "0xC23B90", VA = "0x10C24790")]
		public void RelayData(byte[] data, int length)
		{
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600009F")]
		[Address(RVA = "0xC24600", Offset = "0xC23A00", VA = "0x10C24600")]
		public void ClientRelayData(byte[] data, int length)
		{
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000A0")]
		[Address(RVA = "0xC24680", Offset = "0xC23A80", VA = "0x10C24680")]
		public void Dispose()
		{
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000A1")]
		[Address(RVA = "0xC246B0", Offset = "0xC23AB0", VA = "0x10C246B0")]
		private void RecvData(IAsyncResult result)
		{
		}

		// Token: 0x0400008E RID: 142
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400008E")]
		public DateTime lastInteractionTime;

		// Token: 0x0400008F RID: 143
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400008F")]
		public Action<IPEndPoint, byte[]> dataReceived;

		// Token: 0x04000090 RID: 144
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000090")]
		private UdpClient _udpClient;

		// Token: 0x04000091 RID: 145
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000091")]
		private IPEndPoint _recvEndpoint;

		// Token: 0x04000092 RID: 146
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000092")]
		private IPEndPoint _remoteEndpoint;

		// Token: 0x04000093 RID: 147
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000093")]
		private bool _clientInitialRecv;
	}
}
