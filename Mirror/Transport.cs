using System;
using Cpp2IlInjected;
using UnityEngine;

namespace Mirror
{
	// Token: 0x02000086 RID: 134
	[Token(Token = "0x2000067")]
	public abstract class Transport : MonoBehaviour
	{
		// Token: 0x060003EB RID: 1003
		[Token(Token = "0x60003A4")]
		[Address(Slot = "4")]
		public abstract bool Available();

		// Token: 0x060003EC RID: 1004
		[Token(Token = "0x60003A5")]
		[Address(Slot = "5")]
		public abstract bool ClientConnected();

		// Token: 0x060003ED RID: 1005
		[Token(Token = "0x60003A6")]
		[Address(Slot = "6")]
		public abstract void ClientConnect(string address);

		// Token: 0x060003EE RID: 1006 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003A7")]
		[Address(RVA = "0x62A6B0", Offset = "0x629AB0", VA = "0x1062A6B0", Slot = "7")]
		public virtual void ClientConnect(Uri uri)
		{
		}

		// Token: 0x060003EF RID: 1007
		[Token(Token = "0x60003A8")]
		[Address(Slot = "8")]
		public abstract void ClientSend(ArraySegment<byte> segment, int channelId = 0);

		// Token: 0x060003F0 RID: 1008
		[Token(Token = "0x60003A9")]
		[Address(Slot = "9")]
		public abstract void ClientDisconnect();

		// Token: 0x060003F1 RID: 1009
		[Token(Token = "0x60003AA")]
		[Address(Slot = "10")]
		public abstract Uri ServerUri();

		// Token: 0x060003F2 RID: 1010
		[Token(Token = "0x60003AB")]
		[Address(Slot = "11")]
		public abstract bool ServerActive();

		// Token: 0x060003F3 RID: 1011
		[Token(Token = "0x60003AC")]
		[Address(Slot = "12")]
		public abstract void ServerStart();

		// Token: 0x060003F4 RID: 1012
		[Token(Token = "0x60003AD")]
		[Address(Slot = "13")]
		public abstract void ServerSend(int connectionId, ArraySegment<byte> segment, int channelId = 0);

		// Token: 0x060003F5 RID: 1013
		[Token(Token = "0x60003AE")]
		[Address(Slot = "14")]
		public abstract void ServerDisconnect(int connectionId);

		// Token: 0x060003F6 RID: 1014
		[Token(Token = "0x60003AF")]
		[Address(Slot = "15")]
		public abstract string ServerGetClientAddress(int connectionId);

		// Token: 0x060003F7 RID: 1015
		[Token(Token = "0x60003B0")]
		[Address(Slot = "16")]
		public abstract void ServerStop();

		// Token: 0x060003F8 RID: 1016
		[Token(Token = "0x60003B1")]
		[Address(Slot = "17")]
		public abstract int GetMaxPacketSize(int channelId = 0);

		// Token: 0x060003F9 RID: 1017 RVA: 0x00003870 File Offset: 0x00001A70
		[Token(Token = "0x60003B2")]
		[Address(RVA = "0x62A6F0", Offset = "0x629AF0", VA = "0x1062A6F0", Slot = "18")]
		public virtual int GetBatchThreshold(int channelId = 0)
		{
			return 0;
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003B3")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public void Update()
		{
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003B4")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public void LateUpdate()
		{
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003B5")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "19")]
		public virtual void ClientEarlyUpdate()
		{
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003B6")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "20")]
		public virtual void ServerEarlyUpdate()
		{
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003B7")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "21")]
		public virtual void ClientLateUpdate()
		{
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003B8")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "22")]
		public virtual void ServerLateUpdate()
		{
		}

		// Token: 0x06000400 RID: 1024
		[Token(Token = "0x60003B9")]
		[Address(Slot = "23")]
		public abstract void Shutdown();

		// Token: 0x06000401 RID: 1025 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003BA")]
		[Address(RVA = "0x37F3C0", Offset = "0x37E7C0", VA = "0x1037F3C0", Slot = "24")]
		public virtual void OnApplicationQuit()
		{
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003BB")]
		[Address(RVA = "0x1A6B40", Offset = "0x1A5F40", VA = "0x101A6B40")]
		protected Transport()
		{
		}

		// Token: 0x04000167 RID: 359
		[Token(Token = "0x4000123")]
		[Obsolete]
		public static Transport activeTransport;

		// Token: 0x04000168 RID: 360
		[Token(Token = "0x4000124")]
		public static Transport active;

		// Token: 0x04000169 RID: 361
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000125")]
		public Action OnClientConnected;

		// Token: 0x0400016A RID: 362
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000126")]
		public Action<ArraySegment<byte>, int> OnClientDataReceived;

		// Token: 0x0400016B RID: 363
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000127")]
		public Action<ArraySegment<byte>, int> OnClientDataSent;

		// Token: 0x0400016C RID: 364
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000128")]
		public Action<TransportError, string> OnClientError;

		// Token: 0x0400016D RID: 365
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000129")]
		public Action OnClientDisconnected;

		// Token: 0x0400016E RID: 366
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400012A")]
		public Action<int> OnServerConnected;

		// Token: 0x0400016F RID: 367
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400012B")]
		public Action<int, ArraySegment<byte>, int> OnServerDataReceived;

		// Token: 0x04000170 RID: 368
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400012C")]
		public Action<int, ArraySegment<byte>, int> OnServerDataSent;

		// Token: 0x04000171 RID: 369
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x400012D")]
		public Action<int, TransportError, string> OnServerError;

		// Token: 0x04000172 RID: 370
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400012E")]
		public Action<int> OnServerDisconnected;
	}
}
