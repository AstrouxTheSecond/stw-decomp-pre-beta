using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine;

namespace Mirror
{
	// Token: 0x02000003 RID: 3
	[Token(Token = "0x2000003")]
	[DisallowMultipleComponent]
	[Attribute(Name = "HelpURLAttribute", RVA = "0x50C30", Offset = "0x50030")]
	public class LatencySimulation : Transport
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000001")]
		[Address(RVA = "0x104D310", Offset = "0x104C710", VA = "0x1104D310")]
		public void Awake()
		{
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000002")]
		[Address(RVA = "0x104D8C0", Offset = "0x104CCC0", VA = "0x1104D8C0")]
		private void OnEnable()
		{
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000003")]
		[Address(RVA = "0x104D890", Offset = "0x104CC90", VA = "0x1104D890")]
		private void OnDisable()
		{
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002054 File Offset: 0x00000254
		[Token(Token = "0x6000004")]
		[Address(RVA = "0x104D830", Offset = "0x104CC30", VA = "0x1104D830", Slot = "25")]
		protected virtual float Noise(float time)
		{
			return 0f;
		}

		// Token: 0x06000005 RID: 5 RVA: 0x0000206C File Offset: 0x0000026C
		[Token(Token = "0x6000005")]
		[Address(RVA = "0x104DDD0", Offset = "0x104D1D0", VA = "0x1104DDD0")]
		private float SimulateLatency(int channeldId)
		{
			return 0f;
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000006")]
		[Address(RVA = "0x104DE90", Offset = "0x104D290", VA = "0x1104DE90")]
		private void SimulateSend(int connectionId, ArraySegment<byte> segment, int channelId, float latency, List<QueuedMessage> reliableQueue, List<QueuedMessage> unreliableQueue)
		{
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002084 File Offset: 0x00000284
		[Token(Token = "0x6000007")]
		[Address(RVA = "0x104D2E0", Offset = "0x104C6E0", VA = "0x1104D2E0", Slot = "4")]
		public override bool Available()
		{
			return default(bool);
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000008")]
		[Address(RVA = "0x104D3A0", Offset = "0x104C7A0", VA = "0x1104D3A0", Slot = "6")]
		public override void ClientConnect(string address)
		{
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000009")]
		[Address(RVA = "0x104D400", Offset = "0x104C800", VA = "0x1104D400", Slot = "7")]
		public override void ClientConnect(Uri uri)
		{
		}

		// Token: 0x0600000A RID: 10 RVA: 0x0000209C File Offset: 0x0000029C
		[Token(Token = "0x600000A")]
		[Address(RVA = "0x104D460", Offset = "0x104C860", VA = "0x1104D460", Slot = "5")]
		public override bool ClientConnected()
		{
			return default(bool);
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600000B")]
		[Address(RVA = "0x104D490", Offset = "0x104C890", VA = "0x1104D490", Slot = "9")]
		public override void ClientDisconnect()
		{
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600000C")]
		[Address(RVA = "0x104D7B0", Offset = "0x104CBB0", VA = "0x1104D7B0", Slot = "8")]
		public override void ClientSend(ArraySegment<byte> segment, int channelId)
		{
		}

		// Token: 0x0600000D RID: 13 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x600000D")]
		[Address(RVA = "0x104DD70", Offset = "0x104D170", VA = "0x1104DD70", Slot = "10")]
		public override Uri ServerUri()
		{
			return null;
		}

		// Token: 0x0600000E RID: 14 RVA: 0x000020B8 File Offset: 0x000002B8
		[Token(Token = "0x600000E")]
		[Address(RVA = "0x104D8F0", Offset = "0x104CCF0", VA = "0x1104D8F0", Slot = "11")]
		public override bool ServerActive()
		{
			return default(bool);
		}

		// Token: 0x0600000F RID: 15 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x600000F")]
		[Address(RVA = "0x104D980", Offset = "0x104CD80", VA = "0x1104D980", Slot = "15")]
		public override string ServerGetClientAddress(int connectionId)
		{
			return null;
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000010")]
		[Address(RVA = "0x104D920", Offset = "0x104CD20", VA = "0x1104D920", Slot = "14")]
		public override void ServerDisconnect(int connectionId)
		{
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000011")]
		[Address(RVA = "0x104DC30", Offset = "0x104D030", VA = "0x1104DC30", Slot = "13")]
		public override void ServerSend(int connectionId, ArraySegment<byte> segment, int channelId)
		{
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000012")]
		[Address(RVA = "0x104DC90", Offset = "0x104D090", VA = "0x1104DC90", Slot = "12")]
		public override void ServerStart()
		{
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000013")]
		[Address(RVA = "0x104DCF0", Offset = "0x104D0F0", VA = "0x1104DCF0", Slot = "16")]
		public override void ServerStop()
		{
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000014")]
		[Address(RVA = "0x104D510", Offset = "0x104C910", VA = "0x1104D510", Slot = "19")]
		public override void ClientEarlyUpdate()
		{
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000015")]
		[Address(RVA = "0x104D950", Offset = "0x104CD50", VA = "0x1104D950", Slot = "20")]
		public override void ServerEarlyUpdate()
		{
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000016")]
		[Address(RVA = "0x104D540", Offset = "0x104C940", VA = "0x1104D540", Slot = "21")]
		public override void ClientLateUpdate()
		{
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000017")]
		[Address(RVA = "0x104D9B0", Offset = "0x104CDB0", VA = "0x1104D9B0", Slot = "22")]
		public override void ServerLateUpdate()
		{
		}

		// Token: 0x06000018 RID: 24 RVA: 0x000020D0 File Offset: 0x000002D0
		[Token(Token = "0x6000018")]
		[Address(RVA = "0x104D800", Offset = "0x104CC00", VA = "0x1104D800", Slot = "18")]
		public override int GetBatchThreshold(int channelId)
		{
			return 0;
		}

		// Token: 0x06000019 RID: 25 RVA: 0x000020E8 File Offset: 0x000002E8
		[Token(Token = "0x6000019")]
		[Address(RVA = "0xC21350", Offset = "0xC20750", VA = "0x10C21350", Slot = "17")]
		public override int GetMaxPacketSize(int channelId = 0)
		{
			return 0;
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600001A")]
		[Address(RVA = "0x104DDA0", Offset = "0x104D1A0", VA = "0x1104DDA0", Slot = "23")]
		public override void Shutdown()
		{
		}

		// Token: 0x0600001B RID: 27 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x600001B")]
		[Address(RVA = "0x104E090", Offset = "0x104D490", VA = "0x1104E090", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600001C")]
		[Address(RVA = "0x104E0D0", Offset = "0x104D4D0", VA = "0x1104E0D0")]
		public LatencySimulation()
		{
		}

		// Token: 0x04000004 RID: 4
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000004")]
		public Transport wrap;

		// Token: 0x04000005 RID: 5
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000005")]
		[Attribute(Name = "HeaderAttribute", RVA = "0x50D60", Offset = "0x50160")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x50D60", Offset = "0x50160")]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x50D60", Offset = "0x50160")]
		[Attribute(Name = "RangeAttribute", RVA = "0x50D60", Offset = "0x50160")]
		public float jitter;

		// Token: 0x04000006 RID: 6
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000006")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x50FE0", Offset = "0x503E0")]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x50FE0", Offset = "0x503E0")]
		public float jitterSpeed;

		// Token: 0x04000007 RID: 7
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000007")]
		[Attribute(Name = "HeaderAttribute", RVA = "0x510B0", Offset = "0x504B0")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x510B0", Offset = "0x504B0")]
		public float reliableLatency;

		// Token: 0x04000008 RID: 8
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000008")]
		[Attribute(Name = "HeaderAttribute", RVA = "0x51130", Offset = "0x50530")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x51130", Offset = "0x50530")]
		[Attribute(Name = "RangeAttribute", RVA = "0x51130", Offset = "0x50530")]
		public float unreliableLoss;

		// Token: 0x04000009 RID: 9
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000009")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x51240", Offset = "0x50640")]
		public float unreliableLatency;

		// Token: 0x0400000A RID: 10
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x400000A")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x512F0", Offset = "0x506F0")]
		[Attribute(Name = "RangeAttribute", RVA = "0x512F0", Offset = "0x506F0")]
		public float unreliableScramble;

		// Token: 0x0400000B RID: 11
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x400000B")]
		private List<QueuedMessage> reliableClientToServer;

		// Token: 0x0400000C RID: 12
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x400000C")]
		private List<QueuedMessage> reliableServerToClient;

		// Token: 0x0400000D RID: 13
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x400000D")]
		private List<QueuedMessage> unreliableClientToServer;

		// Token: 0x0400000E RID: 14
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x400000E")]
		private List<QueuedMessage> unreliableServerToClient;

		// Token: 0x0400000F RID: 15
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x400000F")]
		private System.Random random;
	}
}
