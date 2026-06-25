using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using Telepathy;
using UnityEngine;

namespace Mirror
{
	// Token: 0x02000004 RID: 4
	[Token(Token = "0x2000004")]
	[DisallowMultipleComponent]
	[Attribute(Name = "HelpURLAttribute", RVA = "0x51410", Offset = "0x50810")]
	public class TelepathyTransport : Transport
	{
		// Token: 0x0600001D RID: 29 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600001D")]
		[Address(RVA = "0x104E1A0", Offset = "0x104D5A0", VA = "0x1104E1A0")]
		private void Awake()
		{
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002100 File Offset: 0x00000300
		[Token(Token = "0x600001E")]
		[Address(RVA = "0x873820", Offset = "0x872C20", VA = "0x10873820", Slot = "4")]
		public override bool Available()
		{
			return default(bool);
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600001F")]
		[Address(RVA = "0x104E530", Offset = "0x104D930", VA = "0x1104E530")]
		private void CreateClient()
		{
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002118 File Offset: 0x00000318
		[Token(Token = "0x6000020")]
		[Address(RVA = "0x104E400", Offset = "0x104D800", VA = "0x1104E400", Slot = "5")]
		public override bool ClientConnected()
		{
			return default(bool);
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000021")]
		[Address(RVA = "0x104E3C0", Offset = "0x104D7C0", VA = "0x1104E3C0", Slot = "6")]
		public override void ClientConnect(string address)
		{
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000022")]
		[Address(RVA = "0x104E2D0", Offset = "0x104D6D0", VA = "0x1104E2D0", Slot = "7")]
		public override void ClientConnect(Uri uri)
		{
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000023")]
		[Address(RVA = "0x104E4B0", Offset = "0x104D8B0", VA = "0x1104E4B0", Slot = "8")]
		public override void ClientSend(ArraySegment<byte> segment, int channelId)
		{
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000024")]
		[Address(RVA = "0x104E430", Offset = "0x104D830", VA = "0x1104E430", Slot = "9")]
		public override void ClientDisconnect()
		{
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000025")]
		[Address(RVA = "0x104E470", Offset = "0x104D870", VA = "0x1104E470", Slot = "19")]
		public override void ClientEarlyUpdate()
		{
		}

		// Token: 0x06000026 RID: 38 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x6000026")]
		[Address(RVA = "0x104E9B0", Offset = "0x104DDB0", VA = "0x1104E9B0", Slot = "10")]
		public override Uri ServerUri()
		{
			return null;
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002130 File Offset: 0x00000330
		[Token(Token = "0x6000027")]
		[Address(RVA = "0x104E640", Offset = "0x104DA40", VA = "0x1104E640", Slot = "11")]
		public override bool ServerActive()
		{
			return default(bool);
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000028")]
		[Address(RVA = "0x104E840", Offset = "0x104DC40", VA = "0x1104E840", Slot = "12")]
		public override void ServerStart()
		{
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000029")]
		[Address(RVA = "0x104E7C0", Offset = "0x104DBC0", VA = "0x1104E7C0", Slot = "13")]
		public override void ServerSend(int connectionId, ArraySegment<byte> segment, int channelId)
		{
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600002A")]
		[Address(RVA = "0x104E670", Offset = "0x104DA70", VA = "0x1104E670", Slot = "14")]
		public override void ServerDisconnect(int connectionId)
		{
		}

		// Token: 0x0600002B RID: 43 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x600002B")]
		[Address(RVA = "0x104E6D0", Offset = "0x104DAD0", VA = "0x1104E6D0", Slot = "15")]
		public override string ServerGetClientAddress(int connectionId)
		{
			return null;
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600002C")]
		[Address(RVA = "0x104E980", Offset = "0x104DD80", VA = "0x1104E980", Slot = "16")]
		public override void ServerStop()
		{
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600002D")]
		[Address(RVA = "0x104E690", Offset = "0x104DA90", VA = "0x1104E690", Slot = "20")]
		public override void ServerEarlyUpdate()
		{
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600002E")]
		[Address(RVA = "0x104EA30", Offset = "0x104DE30", VA = "0x1104EA30", Slot = "23")]
		public override void Shutdown()
		{
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002148 File Offset: 0x00000348
		[Token(Token = "0x600002F")]
		[Address(RVA = "0x1EC0C0", Offset = "0x1EB4C0", VA = "0x101EC0C0", Slot = "17")]
		public override int GetMaxPacketSize(int channelId)
		{
			return 0;
		}

		// Token: 0x06000030 RID: 48 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x6000030")]
		[Address(RVA = "0x104EAC0", Offset = "0x104DEC0", VA = "0x1104EAC0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000031")]
		[Address(RVA = "0x104ED30", Offset = "0x104E130", VA = "0x1104ED30")]
		public TelepathyTransport()
		{
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00002160 File Offset: 0x00000360
		[Token(Token = "0x6000032")]
		[Address(RVA = "0x104EBA0", Offset = "0x104DFA0", VA = "0x1104EBA0")]
		[CompilerGenerated]
		private bool <Awake>b__16_0()
		{
			return default(bool);
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000033")]
		[Address(RVA = "0x690690", Offset = "0x68FA90", VA = "0x10690690")]
		[CompilerGenerated]
		private void <CreateClient>b__18_0()
		{
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000034")]
		[Address(RVA = "0x104EBB0", Offset = "0x104DFB0", VA = "0x1104EBB0")]
		[CompilerGenerated]
		private void <CreateClient>b__18_1(ArraySegment<byte> segment)
		{
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000035")]
		[Address(RVA = "0x104EC10", Offset = "0x104E010", VA = "0x1104EC10")]
		[CompilerGenerated]
		private void <CreateClient>b__18_2()
		{
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000036")]
		[Address(RVA = "0x104EC30", Offset = "0x104E030", VA = "0x1104EC30")]
		[CompilerGenerated]
		private void <ServerStart>b__27_0(int connectionId)
		{
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000037")]
		[Address(RVA = "0x104EC80", Offset = "0x104E080", VA = "0x1104EC80")]
		[CompilerGenerated]
		private void <ServerStart>b__27_1(int connectionId, ArraySegment<byte> segment)
		{
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000038")]
		[Address(RVA = "0x104ECE0", Offset = "0x104E0E0", VA = "0x1104ECE0")]
		[CompilerGenerated]
		private void <ServerStart>b__27_2(int connectionId)
		{
		}

		// Token: 0x04000010 RID: 16
		[Token(Token = "0x4000010")]
		public const string Scheme = "tcp4";

		// Token: 0x04000011 RID: 17
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000011")]
		public ushort port;

		// Token: 0x04000012 RID: 18
		[FieldOffset(Offset = "0x36")]
		[Token(Token = "0x4000012")]
		[Attribute(Name = "HeaderAttribute", RVA = "0x514E0", Offset = "0x508E0")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x514E0", Offset = "0x508E0")]
		public bool NoDelay;

		// Token: 0x04000013 RID: 19
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000013")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x516E0", Offset = "0x50AE0")]
		public int SendTimeout;

		// Token: 0x04000014 RID: 20
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000014")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x51760", Offset = "0x50B60")]
		public int ReceiveTimeout;

		// Token: 0x04000015 RID: 21
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000015")]
		[Attribute(Name = "HeaderAttribute", RVA = "0x51840", Offset = "0x50C40")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x51840", Offset = "0x50C40")]
		public int serverMaxMessageSize;

		// Token: 0x04000016 RID: 22
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000016")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x51990", Offset = "0x50D90")]
		public int serverMaxReceivesPerTick;

		// Token: 0x04000017 RID: 23
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000017")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x51AD0", Offset = "0x50ED0")]
		public int serverSendQueueLimitPerConnection;

		// Token: 0x04000018 RID: 24
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x4000018")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x51C20", Offset = "0x51020")]
		public int serverReceiveQueueLimitPerConnection;

		// Token: 0x04000019 RID: 25
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000019")]
		[Attribute(Name = "HeaderAttribute", RVA = "0x51D10", Offset = "0x51110")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x51D10", Offset = "0x51110")]
		public int clientMaxMessageSize;

		// Token: 0x0400001A RID: 26
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x400001A")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x51E30", Offset = "0x51230")]
		public int clientMaxReceivesPerTick;

		// Token: 0x0400001B RID: 27
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x400001B")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x51F90", Offset = "0x51390")]
		public int clientSendQueueLimit;

		// Token: 0x0400001C RID: 28
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x400001C")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x52020", Offset = "0x51420")]
		public int clientReceiveQueueLimit;

		// Token: 0x0400001D RID: 29
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x400001D")]
		private Client client;

		// Token: 0x0400001E RID: 30
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x400001E")]
		private Server server;

		// Token: 0x0400001F RID: 31
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x400001F")]
		private Func<bool> enabledCheck;
	}
}
