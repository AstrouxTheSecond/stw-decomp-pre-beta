using System;
using System.Runtime.CompilerServices;
using System.Security.Authentication;
using Cpp2IlInjected;
using UnityEngine;

namespace Mirror.SimpleWeb
{
	// Token: 0x02000029 RID: 41
	[Token(Token = "0x2000021")]
	[DisallowMultipleComponent]
	public class SimpleWebTransport : Transport
	{
		// Token: 0x17000004 RID: 4
		// (get) Token: 0x060000B8 RID: 184 RVA: 0x00002370 File Offset: 0x00000570
		// (set) Token: 0x060000B9 RID: 185 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000004")]
		public Log.Levels LogLevels
		{
			[Token(Token = "0x60000AB")]
			[Address(RVA = "0x2A2E60", Offset = "0x2A2260", VA = "0x102A2E60")]
			get
			{
				return Log.Levels.none;
			}
			[Token(Token = "0x60000AC")]
			[Address(RVA = "0xFF1D80", Offset = "0xFF1180", VA = "0x10FF1D80")]
			set
			{
			}
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000AD")]
		[Address(RVA = "0xFF10F0", Offset = "0xFF04F0", VA = "0x10FF10F0")]
		private void OnValidate()
		{
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x060000BB RID: 187 RVA: 0x00002388 File Offset: 0x00000588
		[Token(Token = "0x17000005")]
		private TcpConfig TcpConfig
		{
			[Token(Token = "0x60000AE")]
			[Address(RVA = "0xFF1D50", Offset = "0xFF1150", VA = "0x10FF1D50")]
			get
			{
				return default(TcpConfig);
			}
		}

		// Token: 0x060000BC RID: 188 RVA: 0x000023A0 File Offset: 0x000005A0
		[Token(Token = "0x60000AF")]
		[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "4")]
		public override bool Available()
		{
			return default(bool);
		}

		// Token: 0x060000BD RID: 189 RVA: 0x000023B8 File Offset: 0x000005B8
		[Token(Token = "0x60000B0")]
		[Address(RVA = "0x1CE970", Offset = "0x1CDD70", VA = "0x101CE970", Slot = "17")]
		public override int GetMaxPacketSize(int channelId = 0)
		{
			return 0;
		}

		// Token: 0x060000BE RID: 190 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000B1")]
		[Address(RVA = "0xFF0A70", Offset = "0xFEFE70", VA = "0x10FF0A70")]
		private void Awake()
		{
		}

		// Token: 0x060000BF RID: 191 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000B2")]
		[Address(RVA = "0xFF1AA0", Offset = "0xFF0EA0", VA = "0x10FF1AA0", Slot = "23")]
		public override void Shutdown()
		{
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000B3")]
		[Address(RVA = "0xFF1070", Offset = "0xFF0470", VA = "0x10FF1070")]
		private string GetClientScheme()
		{
			return null;
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000B4")]
		[Address(RVA = "0xFF10B0", Offset = "0xFF04B0", VA = "0x10FF10B0")]
		private string GetServerScheme()
		{
			return null;
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x000023D0 File Offset: 0x000005D0
		[Token(Token = "0x60000B5")]
		[Address(RVA = "0xFF0F10", Offset = "0xFF0310", VA = "0x10FF0F10", Slot = "5")]
		public override bool ClientConnected()
		{
			return default(bool);
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000B6")]
		[Address(RVA = "0xFF0AD0", Offset = "0xFEFED0", VA = "0x10FF0AD0", Slot = "6")]
		public override void ClientConnect(string hostname)
		{
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000B7")]
		[Address(RVA = "0xFF0F30", Offset = "0xFF0330", VA = "0x10FF0F30", Slot = "9")]
		public override void ClientDisconnect()
		{
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000B8")]
		[Address(RVA = "0xFF0F80", Offset = "0xFF0380", VA = "0x10FF0F80", Slot = "8")]
		public override void ClientSend(ArraySegment<byte> segment, int channelId)
		{
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000B9")]
		[Address(RVA = "0xFF0F60", Offset = "0xFF0360", VA = "0x10FF0F60", Slot = "19")]
		public override void ClientEarlyUpdate()
		{
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x000023E8 File Offset: 0x000005E8
		[Token(Token = "0x60000BA")]
		[Address(RVA = "0xFF1150", Offset = "0xFF0550", VA = "0x10FF1150", Slot = "11")]
		public override bool ServerActive()
		{
			return default(bool);
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000BB")]
		[Address(RVA = "0xFF1440", Offset = "0xFF0840", VA = "0x10FF1440", Slot = "12")]
		public override void ServerStart()
		{
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000BC")]
		[Address(RVA = "0xFF1960", Offset = "0xFF0D60", VA = "0x10FF1960", Slot = "16")]
		public override void ServerStop()
		{
		}

		// Token: 0x060000CA RID: 202 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000BD")]
		[Address(RVA = "0xFF1170", Offset = "0xFF0570", VA = "0x10FF1170", Slot = "14")]
		public override void ServerDisconnect(int connectionId)
		{
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000BE")]
		[Address(RVA = "0xFF1320", Offset = "0xFF0720", VA = "0x10FF1320", Slot = "13")]
		public override void ServerSend(int connectionId, ArraySegment<byte> segment, int channelId)
		{
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000BF")]
		[Address(RVA = "0xFF1270", Offset = "0xFF0670", VA = "0x10FF1270", Slot = "15")]
		public override string ServerGetClientAddress(int connectionId)
		{
			return null;
		}

		// Token: 0x060000CD RID: 205 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000C0")]
		[Address(RVA = "0xFF19F0", Offset = "0xFF0DF0", VA = "0x10FF19F0", Slot = "10")]
		public override Uri ServerUri()
		{
			return null;
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000C1")]
		[Address(RVA = "0xFF1250", Offset = "0xFF0650", VA = "0x10FF1250", Slot = "20")]
		public override void ServerEarlyUpdate()
		{
		}

		// Token: 0x060000CF RID: 207 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000C2")]
		[Address(RVA = "0xFF1CD0", Offset = "0xFF10D0", VA = "0x10FF1CD0")]
		public SimpleWebTransport()
		{
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000C3")]
		[Address(RVA = "0xFF1AF0", Offset = "0xFF0EF0", VA = "0x10FF1AF0")]
		[CompilerGenerated]
		private void <ClientConnect>b__32_0()
		{
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000C4")]
		[Address(RVA = "0xFF1B20", Offset = "0xFF0F20", VA = "0x10FF1B20")]
		[CompilerGenerated]
		private void <ClientConnect>b__32_1(ArraySegment<byte> data)
		{
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000C5")]
		[Address(RVA = "0xFF1B80", Offset = "0xFF0F80", VA = "0x10FF1B80")]
		[CompilerGenerated]
		private void <ClientConnect>b__32_2(Exception e)
		{
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000C6")]
		[Address(RVA = "0xFF1C00", Offset = "0xFF1000", VA = "0x10FF1C00")]
		[CompilerGenerated]
		private void <ServerStart>b__37_0(int connId, ArraySegment<byte> data)
		{
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000C7")]
		[Address(RVA = "0xFF1C60", Offset = "0xFF1060", VA = "0x10FF1C60")]
		[CompilerGenerated]
		private void <ServerStart>b__37_1(int connId, Exception exception)
		{
		}

		// Token: 0x04000087 RID: 135
		[Token(Token = "0x400006D")]
		public const string NormalScheme = "ws";

		// Token: 0x04000088 RID: 136
		[Token(Token = "0x400006E")]
		public const string SecureScheme = "wss";

		// Token: 0x04000089 RID: 137
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x400006F")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x4230", Offset = "0x3630")]
		public ushort port;

		// Token: 0x0400008A RID: 138
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000070")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x4310", Offset = "0x3710")]
		public int maxMessageSize;

		// Token: 0x0400008B RID: 139
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000071")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x43A0", Offset = "0x37A0")]
		public int handshakeMaxSize;

		// Token: 0x0400008C RID: 140
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000072")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x4430", Offset = "0x3830")]
		public bool noDelay;

		// Token: 0x0400008D RID: 141
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000073")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x44E0", Offset = "0x38E0")]
		public int sendTimeout;

		// Token: 0x0400008E RID: 142
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000074")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x4600", Offset = "0x3A00")]
		public int receiveTimeout;

		// Token: 0x0400008F RID: 143
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x4000075")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x48B0", Offset = "0x3CB0")]
		public int serverMaxMessagesPerTick;

		// Token: 0x04000090 RID: 144
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000076")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x4970", Offset = "0x3D70")]
		public int clientMaxMessagesPerTick;

		// Token: 0x04000091 RID: 145
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x4000077")]
		[Attribute(Name = "HeaderAttribute", RVA = "0x4A00", Offset = "0x3E00")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x4A00", Offset = "0x3E00")]
		public bool batchSend;

		// Token: 0x04000092 RID: 146
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000078")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x4B60", Offset = "0x3F60")]
		public bool waitBeforeSend;

		// Token: 0x04000093 RID: 147
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000079")]
		[Attribute(Name = "HeaderAttribute", RVA = "0x4BC0", Offset = "0x3FC0")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x4BC0", Offset = "0x3FC0")]
		public bool clientUseWss;

		// Token: 0x04000094 RID: 148
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400007A")]
		public bool sslEnabled;

		// Token: 0x04000095 RID: 149
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400007B")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x4C70", Offset = "0x4070")]
		public string sslCertJson;

		// Token: 0x04000096 RID: 150
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x400007C")]
		public SslProtocols sslProtocols;

		// Token: 0x04000097 RID: 151
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x400007D")]
		[SerializeField]
		[Attribute(Name = "HeaderAttribute", RVA = "0x4CD0", Offset = "0x40D0")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x4CD0", Offset = "0x40D0")]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x4CD0", Offset = "0x40D0")]
		private Log.Levels _logLevels;

		// Token: 0x04000098 RID: 152
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x400007E")]
		private SimpleWebClient client;

		// Token: 0x04000099 RID: 153
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x400007F")]
		private SimpleWebServer server;
	}
}
