using System;
using Cpp2IlInjected;
using UnityEngine;

namespace Mirror
{
	// Token: 0x02000002 RID: 2
	[Token(Token = "0x2000002")]
	[DisallowMultipleComponent]
	public abstract class MiddlewareTransport : Transport
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000001")]
		[Address(RVA = "0x104D2E0", Offset = "0x104C6E0", VA = "0x1104D2E0", Slot = "4")]
		public override bool Available()
		{
			return default(bool);
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002068 File Offset: 0x00000268
		[Token(Token = "0x6000002")]
		[Address(RVA = "0xC21350", Offset = "0xC20750", VA = "0x10C21350", Slot = "17")]
		public override int GetMaxPacketSize(int channelId = 0)
		{
			return 0;
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002080 File Offset: 0x00000280
		[Token(Token = "0x6000003")]
		[Address(RVA = "0x104D800", Offset = "0x104CC00", VA = "0x1104D800", Slot = "18")]
		public override int GetBatchThreshold(int channelId = 0)
		{
			return 0;
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002096 File Offset: 0x00000296
		[Token(Token = "0x6000004")]
		[Address(RVA = "0x104DDA0", Offset = "0x104D1A0", VA = "0x1104DDA0", Slot = "23")]
		public override void Shutdown()
		{
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002096 File Offset: 0x00000296
		[Token(Token = "0x6000005")]
		[Address(RVA = "0x10718C0", Offset = "0x1070CC0", VA = "0x110718C0", Slot = "6")]
		public override void ClientConnect(string address)
		{
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002098 File Offset: 0x00000298
		[Token(Token = "0x6000006")]
		[Address(RVA = "0x104D460", Offset = "0x104C860", VA = "0x1104D460", Slot = "5")]
		public override bool ClientConnected()
		{
			return default(bool);
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002096 File Offset: 0x00000296
		[Token(Token = "0x6000007")]
		[Address(RVA = "0x1071920", Offset = "0x1070D20", VA = "0x11071920", Slot = "9")]
		public override void ClientDisconnect()
		{
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002096 File Offset: 0x00000296
		[Token(Token = "0x6000008")]
		[Address(RVA = "0x1071980", Offset = "0x1070D80", VA = "0x11071980", Slot = "8")]
		public override void ClientSend(ArraySegment<byte> segment, int channelId)
		{
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002096 File Offset: 0x00000296
		[Token(Token = "0x6000009")]
		[Address(RVA = "0x104D510", Offset = "0x104C910", VA = "0x1104D510", Slot = "19")]
		public override void ClientEarlyUpdate()
		{
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002096 File Offset: 0x00000296
		[Token(Token = "0x600000A")]
		[Address(RVA = "0x1071950", Offset = "0x1070D50", VA = "0x11071950", Slot = "21")]
		public override void ClientLateUpdate()
		{
		}

		// Token: 0x0600000B RID: 11 RVA: 0x000020B0 File Offset: 0x000002B0
		[Token(Token = "0x600000B")]
		[Address(RVA = "0x104D8F0", Offset = "0x104CCF0", VA = "0x1104D8F0", Slot = "11")]
		public override bool ServerActive()
		{
			return default(bool);
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002096 File Offset: 0x00000296
		[Token(Token = "0x600000C")]
		[Address(RVA = "0x1071A50", Offset = "0x1070E50", VA = "0x11071A50", Slot = "12")]
		public override void ServerStart()
		{
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002096 File Offset: 0x00000296
		[Token(Token = "0x600000D")]
		[Address(RVA = "0x1071AB0", Offset = "0x1070EB0", VA = "0x11071AB0", Slot = "16")]
		public override void ServerStop()
		{
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002096 File Offset: 0x00000296
		[Token(Token = "0x600000E")]
		[Address(RVA = "0x1071A00", Offset = "0x1070E00", VA = "0x11071A00", Slot = "13")]
		public override void ServerSend(int connectionId, ArraySegment<byte> segment, int channelId)
		{
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002096 File Offset: 0x00000296
		[Token(Token = "0x600000F")]
		[Address(RVA = "0x104D920", Offset = "0x104CD20", VA = "0x1104D920", Slot = "14")]
		public override void ServerDisconnect(int connectionId)
		{
		}

		// Token: 0x06000010 RID: 16 RVA: 0x000020C6 File Offset: 0x000002C6
		[Token(Token = "0x6000010")]
		[Address(RVA = "0x104D980", Offset = "0x104CD80", VA = "0x1104D980", Slot = "15")]
		public override string ServerGetClientAddress(int connectionId)
		{
			return null;
		}

		// Token: 0x06000011 RID: 17 RVA: 0x000020C6 File Offset: 0x000002C6
		[Token(Token = "0x6000011")]
		[Address(RVA = "0x104DD70", Offset = "0x104D170", VA = "0x1104DD70", Slot = "10")]
		public override Uri ServerUri()
		{
			return null;
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002096 File Offset: 0x00000296
		[Token(Token = "0x6000012")]
		[Address(RVA = "0x104D950", Offset = "0x104CD50", VA = "0x1104D950", Slot = "20")]
		public override void ServerEarlyUpdate()
		{
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002096 File Offset: 0x00000296
		[Token(Token = "0x6000013")]
		[Address(RVA = "0x10719D0", Offset = "0x1070DD0", VA = "0x110719D0", Slot = "22")]
		public override void ServerLateUpdate()
		{
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002096 File Offset: 0x00000296
		[Token(Token = "0x6000014")]
		[Address(RVA = "0x8E1930", Offset = "0x8E0D30", VA = "0x108E1930")]
		protected MiddlewareTransport()
		{
		}

		// Token: 0x04000001 RID: 1
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000001")]
		public Transport inner;
	}
}
