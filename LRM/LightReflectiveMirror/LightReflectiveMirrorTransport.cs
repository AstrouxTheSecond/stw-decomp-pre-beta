using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using Mirror;
using UnityEngine.Events;
using UnityEngine.Networking;

namespace LightReflectiveMirror
{
	// Token: 0x0200000A RID: 10
	[Token(Token = "0x200000A")]
	[Attribute(Name = "DefaultExecutionOrder", RVA = "0xC580", Offset = "0xB980")]
	public class LightReflectiveMirrorTransport : Transport
	{
		// Token: 0x06000031 RID: 49 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000031")]
		[Address(RVA = "0xC20EE0", Offset = "0xC202E0", VA = "0x10C20EE0")]
		public void DirectAddClient(int clientID)
		{
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000032")]
		[Address(RVA = "0xC211C0", Offset = "0xC205C0", VA = "0x10C211C0")]
		public void DirectRemoveClient(int clientID)
		{
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000033")]
		[Address(RVA = "0xC21100", Offset = "0xC20500", VA = "0x10C21100")]
		public void DirectReceiveData(ArraySegment<byte> data, int channel, int clientID = -1)
		{
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000034")]
		[Address(RVA = "0xC20F60", Offset = "0xC20360", VA = "0x10C20F60")]
		public void DirectClientConnected()
		{
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000035")]
		[Address(RVA = "0xC20F90", Offset = "0xC20390", VA = "0x10C20F90")]
		public void DirectDisconnected()
		{
		}

		// Token: 0x06000036 RID: 54 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x6000036")]
		[Address(RVA = "0xC215D0", Offset = "0xC209D0", VA = "0x10C215D0")]
		private IEnumerator NATPunch(IPEndPoint remoteAddress)
		{
			return null;
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000037")]
		[Address(RVA = "0xC21660", Offset = "0xC20A60", VA = "0x10C21660")]
		private void RecvData(IAsyncResult result)
		{
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000038")]
		[Address(RVA = "0xC22830", Offset = "0xC21C30", VA = "0x10C22830")]
		private void ServerProcessProxyData(IPEndPoint remoteEndpoint, byte[] data)
		{
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000039")]
		[Address(RVA = "0xC1FD10", Offset = "0xC1F110", VA = "0x10C1FD10")]
		private void ClientProcessProxyData(IPEndPoint _, byte[] data)
		{
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00002148 File Offset: 0x00000348
		[Token(Token = "0x600003A")]
		[Address(RVA = "0xC22460", Offset = "0xC21860", VA = "0x10C22460", Slot = "11")]
		public override bool ServerActive()
		{
			return default(bool);
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00002160 File Offset: 0x00000360
		[Token(Token = "0x600003B")]
		[Address(RVA = "0x1A2340", Offset = "0x1A1740", VA = "0x101A2340", Slot = "4")]
		public override bool Available()
		{
			return default(bool);
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600003C")]
		[Address(RVA = "0x62A6B0", Offset = "0x629AB0", VA = "0x1062A6B0", Slot = "7")]
		public override void ClientConnect(Uri uri)
		{
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00002178 File Offset: 0x00000378
		[Token(Token = "0x600003D")]
		[Address(RVA = "0xC21350", Offset = "0xC20750", VA = "0x10C21350", Slot = "17")]
		public override int GetMaxPacketSize(int channelId = 0)
		{
			return 0;
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00002190 File Offset: 0x00000390
		[Token(Token = "0x600003E")]
		[Address(RVA = "0xC1FA60", Offset = "0xC1EE60", VA = "0x10C1FA60", Slot = "5")]
		public override bool ClientConnected()
		{
			return default(bool);
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600003F")]
		[Address(RVA = "0xC227A0", Offset = "0xC21BA0", VA = "0x10C227A0", Slot = "22")]
		public override void ServerLateUpdate()
		{
		}

		// Token: 0x06000040 RID: 64 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x6000040")]
		[Address(RVA = "0xC226D0", Offset = "0xC21AD0", VA = "0x10C226D0", Slot = "15")]
		public override string ServerGetClientAddress(int connectionId)
		{
			return null;
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000041")]
		[Address(RVA = "0xC1FBB0", Offset = "0xC1EFB0", VA = "0x10C1FBB0", Slot = "19")]
		public override void ClientEarlyUpdate()
		{
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000042")]
		[Address(RVA = "0xC1FC60", Offset = "0xC1F060", VA = "0x10C1FC60", Slot = "21")]
		public override void ClientLateUpdate()
		{
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000043")]
		[Address(RVA = "0xC22640", Offset = "0xC21A40", VA = "0x10C22640", Slot = "20")]
		public override void ServerEarlyUpdate()
		{
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000044")]
		[Address(RVA = "0xC1F770", Offset = "0xC1EB70", VA = "0x10C1F770", Slot = "6")]
		public override void ClientConnect(string address)
		{
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000045")]
		[Address(RVA = "0xC1FA70", Offset = "0xC1EE70", VA = "0x10C1FA70", Slot = "9")]
		public override void ClientDisconnect()
		{
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000046")]
		[Address(RVA = "0xC1FD50", Offset = "0xC1F150", VA = "0x10C1FD50", Slot = "8")]
		public override void ClientSend(ArraySegment<byte> segment, int channelId)
		{
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000047")]
		[Address(RVA = "0xC22470", Offset = "0xC21870", VA = "0x10C22470", Slot = "14")]
		public override void ServerDisconnect(int connectionId)
		{
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000048")]
		[Address(RVA = "0xC22860", Offset = "0xC21C60", VA = "0x10C22860", Slot = "13")]
		public override void ServerSend(int connectionId, ArraySegment<byte> segment, int channelId)
		{
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000049")]
		[Address(RVA = "0xC22AB0", Offset = "0xC21EB0", VA = "0x10C22AB0", Slot = "12")]
		public override void ServerStart()
		{
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600004A")]
		[Address(RVA = "0xC23410", Offset = "0xC22810", VA = "0x10C23410", Slot = "16")]
		public override void ServerStop()
		{
		}

		// Token: 0x0600004B RID: 75 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x600004B")]
		[Address(RVA = "0xC23640", Offset = "0xC22A40", VA = "0x10C23640", Slot = "10")]
		public override Uri ServerUri()
		{
			return null;
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600004C")]
		[Address(RVA = "0xC23900", Offset = "0xC22D00", VA = "0x10C23900", Slot = "23")]
		public override void Shutdown()
		{
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600004D")]
		[Address(RVA = "0xC21F40", Offset = "0xC21340", VA = "0x10C21F40")]
		public void RequestServerList(LRMRegions searchRegion = LRMRegions.Any)
		{
		}

		// Token: 0x0600004E RID: 78 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x600004E")]
		[Address(RVA = "0xC21BA0", Offset = "0xC20FA0", VA = "0x10C21BA0")]
		private IEnumerator RelayConnect()
		{
			return null;
		}

		// Token: 0x0600004F RID: 79 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x600004F")]
		[Address(RVA = "0xC21550", Offset = "0xC20950", VA = "0x10C21550")]
		private IEnumerator JoinOtherRelayAndMatch(Room? roomValue, string ID)
		{
			return null;
		}

		// Token: 0x06000050 RID: 80 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x6000050")]
		[Address(RVA = "0xC214F0", Offset = "0xC208F0", VA = "0x10C214F0")]
		private IEnumerator GetServerList(LRMRegions region)
		{
			return null;
		}

		// Token: 0x06000051 RID: 81 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x6000051")]
		[Address(RVA = "0xC22000", Offset = "0xC21400", VA = "0x10C22000")]
		private IEnumerator RetrieveMasterServerListFromLoadBalancer(LRMRegions region)
		{
			return null;
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000053 RID: 83 RVA: 0x000020B2 File Offset: 0x000002B2
		// (set) Token: 0x06000052 RID: 82 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000001")]
		public List<Room> relayServerList
		{
			[Token(Token = "0x6000053")]
			[Address(RVA = "0x1C6F00", Offset = "0x1C6300", VA = "0x101C6F00")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x6000052")]
			[Address(RVA = "0x1C85C0", Offset = "0x1C79C0", VA = "0x101C85C0")]
			[CompilerGenerated]
			private set
			{
			}
		}

		// Token: 0x06000054 RID: 84 RVA: 0x000021A8 File Offset: 0x000003A8
		[Token(Token = "0x6000054")]
		[Address(RVA = "0x390220", Offset = "0x38F620", VA = "0x10390220")]
		public bool IsAuthenticated()
		{
			return default(bool);
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000055")]
		[Address(RVA = "0xC1F3F0", Offset = "0xC1E7F0", VA = "0x10C1F3F0")]
		private void Awake()
		{
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000056")]
		[Address(RVA = "0xC237A0", Offset = "0xC22BA0", VA = "0x10C237A0")]
		private void SetupCallbacks()
		{
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000057")]
		[Address(RVA = "0xC21290", Offset = "0xC20690", VA = "0x10C21290")]
		private void Disconnected()
		{
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000058")]
		[Address(RVA = "0xC21630", Offset = "0xC20A30", VA = "0x10C21630")]
		private void OnConnectedToRelay()
		{
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000059")]
		[Address(RVA = "0xC1FF10", Offset = "0xC1F310", VA = "0x10C1FF10")]
		public void ConnectToRelay()
		{
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600005A")]
		[Address(RVA = "0xC1FFE0", Offset = "0xC1F3E0", VA = "0x10C1FFE0")]
		private void Connect(string serverIP, ushort port = 7777)
		{
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600005B")]
		[Address(RVA = "0xC21250", Offset = "0xC20650", VA = "0x10C21250")]
		public void DisconnectFromRelay()
		{
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600005C")]
		[Address(RVA = "0xC22150", Offset = "0xC21550", VA = "0x10C22150")]
		private void SendHeartbeat()
		{
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600005D")]
		[Address(RVA = "0xC201B0", Offset = "0xC1F5B0", VA = "0x10C201B0")]
		private void DataReceived(ArraySegment<byte> segmentData, int channel)
		{
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600005E")]
		[Address(RVA = "0xC236D0", Offset = "0xC22AD0", VA = "0x10C236D0")]
		public void SetTransportPort(ushort port)
		{
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600005F")]
		[Address(RVA = "0xC23AD0", Offset = "0xC22ED0", VA = "0x10C23AD0")]
		public void UpdateRoomName(string newServerName = "My Awesome Server!")
		{
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000060")]
		[Address(RVA = "0xC23940", Offset = "0xC22D40", VA = "0x10C23940")]
		public void UpdateRoomData(string newServerData = "Extra Data!")
		{
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000061")]
		[Address(RVA = "0xC23DF0", Offset = "0xC231F0", VA = "0x10C23DF0")]
		public void UpdateRoomVisibility(bool isPublic = true)
		{
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000062")]
		[Address(RVA = "0xC23C60", Offset = "0xC23060", VA = "0x10C23C60")]
		public void UpdateRoomPlayerCount(int maxPlayers = 16)
		{
		}

		// Token: 0x06000063 RID: 99 RVA: 0x000021C0 File Offset: 0x000003C0
		[Token(Token = "0x6000063")]
		[Address(RVA = "0xC21380", Offset = "0xC20780", VA = "0x10C21380")]
		private Room? GetServerForID(string serverID)
		{
			return null;
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000064")]
		[Address(RVA = "0xC22060", Offset = "0xC21460", VA = "0x10C22060")]
		private void SendAuthKey()
		{
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000065")]
		[Address(RVA = "0xC21BF0", Offset = "0xC20FF0", VA = "0x10C21BF0")]
		private void RequestClientID()
		{
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000066")]
		[Address(RVA = "0xC21D80", Offset = "0xC21180", VA = "0x10C21D80")]
		public void RequestPlayerInfo(int playerClientID)
		{
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000067")]
		[Address(RVA = "0xC21E60", Offset = "0xC21260", VA = "0x10C21E60")]
		public void RequestRoomShutdown(string serverid)
		{
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000068")]
		[Address(RVA = "0xC21CA0", Offset = "0xC210A0", VA = "0x10C21CA0")]
		public void RequestKickPlayer(int playerClientID)
		{
		}

		// Token: 0x06000069 RID: 105 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x6000069")]
		[Address(RVA = "0xC212E0", Offset = "0xC206E0", VA = "0x10C212E0")]
		private static string GetLocalIp()
		{
			return null;
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600006A")]
		[Address(RVA = "0xC23F80", Offset = "0xC23380", VA = "0x10C23F80")]
		public LightReflectiveMirrorTransport()
		{
		}

		// Token: 0x0600006B RID: 107 RVA: 0x000021D8 File Offset: 0x000003D8
		[Token(Token = "0x600006B")]
		[Address(RVA = "0x1A2530", Offset = "0x1A1930", VA = "0x101A2530")]
		[CompilerGenerated]
		private bool <JoinOtherRelayAndMatch>b__30_0()
		{
			return default(bool);
		}

		// Token: 0x0400000E RID: 14
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x400000E")]
		public Transport clientToServerTransport;

		// Token: 0x0400000F RID: 15
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x400000F")]
		public string serverIP;

		// Token: 0x04000010 RID: 16
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000010")]
		public ushort serverPort;

		// Token: 0x04000011 RID: 17
		[FieldOffset(Offset = "0x3E")]
		[Token(Token = "0x4000011")]
		public ushort endpointServerPort;

		// Token: 0x04000012 RID: 18
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000012")]
		public float heartBeatInterval;

		// Token: 0x04000013 RID: 19
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000013")]
		public bool connectOnAwake;

		// Token: 0x04000014 RID: 20
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000014")]
		public string authenticationKey;

		// Token: 0x04000015 RID: 21
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x4000015")]
		public UnityEvent disconnectedFromRelay;

		// Token: 0x04000016 RID: 22
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000016")]
		public UnityEvent connectedToRelay;

		// Token: 0x04000017 RID: 23
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x4000017")]
		public bool useNATPunch;

		// Token: 0x04000018 RID: 24
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000018")]
		public int NATPunchtroughPort;

		// Token: 0x04000019 RID: 25
		[Token(Token = "0x4000019")]
		private const int NAT_PUNCH_ATTEMPTS = 3;

		// Token: 0x0400001A RID: 26
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x400001A")]
		public bool useLoadBalancer;

		// Token: 0x0400001B RID: 27
		[FieldOffset(Offset = "0x5E")]
		[Token(Token = "0x400001B")]
		public ushort loadBalancerPort;

		// Token: 0x0400001C RID: 28
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x400001C")]
		public string loadBalancerAddress;

		// Token: 0x0400001D RID: 29
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x400001D")]
		public string serverName;

		// Token: 0x0400001E RID: 30
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x400001E")]
		public string extraServerData;

		// Token: 0x0400001F RID: 31
		[FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x400001F")]
		public int maxServerPlayers;

		// Token: 0x04000020 RID: 32
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x4000020")]
		public bool isPublicServer;

		// Token: 0x04000021 RID: 33
		[Token(Token = "0x4000021")]
		private const string LOCALHOST = "127.0.0.1";

		// Token: 0x04000022 RID: 34
		[FieldOffset(Offset = "0x74")]
		[Token(Token = "0x4000022")]
		public UnityEvent serverListUpdated;

		// Token: 0x04000023 RID: 35
		[FieldOffset(Offset = "0x78")]
		[Token(Token = "0x4000023")]
		[CompilerGenerated]
		private List<Room> <relayServerList>k__BackingField;

		// Token: 0x04000024 RID: 36
		[FieldOffset(Offset = "0x7C")]
		[Token(Token = "0x4000024")]
		public string serverStatus;

		// Token: 0x04000025 RID: 37
		[FieldOffset(Offset = "0x80")]
		[Token(Token = "0x4000025")]
		public string serverId;

		// Token: 0x04000026 RID: 38
		[FieldOffset(Offset = "0x84")]
		[Token(Token = "0x4000026")]
		private LRMDirectConnectModule _directConnectModule;

		// Token: 0x04000027 RID: 39
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x4000027")]
		public LRMRegions region;

		// Token: 0x04000028 RID: 40
		[FieldOffset(Offset = "0x8C")]
		[Token(Token = "0x4000028")]
		private byte[] _clientSendBuffer;

		// Token: 0x04000029 RID: 41
		[FieldOffset(Offset = "0x90")]
		[Token(Token = "0x4000029")]
		public bool _connectedToRelay;

		// Token: 0x0400002A RID: 42
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400002A")]
		private bool _isClient;

		// Token: 0x0400002B RID: 43
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400002B")]
		private bool _isServer;

		// Token: 0x0400002C RID: 44
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400002C")]
		private bool _directConnected;

		// Token: 0x0400002D RID: 45
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400002D")]
		private bool _isAuthenticated;

		// Token: 0x0400002E RID: 46
		[FieldOffset(Offset = "0x98")]
		[Token(Token = "0x400002E")]
		private int _currentMemberId;

		// Token: 0x0400002F RID: 47
		[FieldOffset(Offset = "0x9C")]
		[Token(Token = "0x400002F")]
		private bool _callbacksInitialized;

		// Token: 0x04000030 RID: 48
		[FieldOffset(Offset = "0xA0")]
		[Token(Token = "0x4000030")]
		private string _cachedHostID;

		// Token: 0x04000031 RID: 49
		[FieldOffset(Offset = "0xA4")]
		[Token(Token = "0x4000031")]
		private UdpClient _NATPuncher;

		// Token: 0x04000032 RID: 50
		[FieldOffset(Offset = "0xA8")]
		[Token(Token = "0x4000032")]
		private IPEndPoint _NATIP;

		// Token: 0x04000033 RID: 51
		[FieldOffset(Offset = "0xAC")]
		[Token(Token = "0x4000033")]
		private IPEndPoint _relayPuncherIP;

		// Token: 0x04000034 RID: 52
		[FieldOffset(Offset = "0xB0")]
		[Token(Token = "0x4000034")]
		private byte[] _punchData;

		// Token: 0x04000035 RID: 53
		[FieldOffset(Offset = "0xB4")]
		[Token(Token = "0x4000035")]
		private IPEndPoint _directConnectEndpoint;

		// Token: 0x04000036 RID: 54
		[FieldOffset(Offset = "0xB8")]
		[Token(Token = "0x4000036")]
		private SocketProxy _clientProxy;

		// Token: 0x04000037 RID: 55
		[FieldOffset(Offset = "0xBC")]
		[Token(Token = "0x4000037")]
		private BiDictionary<IPEndPoint, SocketProxy> _serverProxies;

		// Token: 0x04000038 RID: 56
		[FieldOffset(Offset = "0xC0")]
		[Token(Token = "0x4000038")]
		public BiDictionary<int, int> _connectedRelayClients;

		// Token: 0x04000039 RID: 57
		[FieldOffset(Offset = "0xC4")]
		[Token(Token = "0x4000039")]
		private BiDictionary<int, int> _connectedDirectClients;

		// Token: 0x0400003A RID: 58
		[FieldOffset(Offset = "0xC8")]
		[Token(Token = "0x400003A")]
		private bool _serverListUpdated;

		// Token: 0x0400003B RID: 59
		[FieldOffset(Offset = "0xCC")]
		[Token(Token = "0x400003B")]
		public string lobbyName;

		// Token: 0x0400003C RID: 60
		[FieldOffset(Offset = "0xD0")]
		[Token(Token = "0x400003C")]
		public int clientID;

		// Token: 0x0400003D RID: 61
		[FieldOffset(Offset = "0xD4")]
		[Token(Token = "0x400003D")]
		public string authenticationCredentials;

		// Token: 0x0200000B RID: 11
		[Token(Token = "0x200000B")]
		public enum OpCodes
		{
			// Token: 0x0400003F RID: 63
			[Token(Token = "0x400003F")]
			Default,
			// Token: 0x04000040 RID: 64
			[Token(Token = "0x4000040")]
			RequestID,
			// Token: 0x04000041 RID: 65
			[Token(Token = "0x4000041")]
			JoinServer,
			// Token: 0x04000042 RID: 66
			[Token(Token = "0x4000042")]
			SendData,
			// Token: 0x04000043 RID: 67
			[Token(Token = "0x4000043")]
			GetID,
			// Token: 0x04000044 RID: 68
			[Token(Token = "0x4000044")]
			ServerJoined,
			// Token: 0x04000045 RID: 69
			[Token(Token = "0x4000045")]
			GetData,
			// Token: 0x04000046 RID: 70
			[Token(Token = "0x4000046")]
			CreateRoom,
			// Token: 0x04000047 RID: 71
			[Token(Token = "0x4000047")]
			ServerLeft,
			// Token: 0x04000048 RID: 72
			[Token(Token = "0x4000048")]
			PlayerDisconnected,
			// Token: 0x04000049 RID: 73
			[Token(Token = "0x4000049")]
			RoomCreated,
			// Token: 0x0400004A RID: 74
			[Token(Token = "0x400004A")]
			LeaveRoom,
			// Token: 0x0400004B RID: 75
			[Token(Token = "0x400004B")]
			KickPlayer,
			// Token: 0x0400004C RID: 76
			[Token(Token = "0x400004C")]
			AuthenticationRequest,
			// Token: 0x0400004D RID: 77
			[Token(Token = "0x400004D")]
			AuthenticationResponse,
			// Token: 0x0400004E RID: 78
			[Token(Token = "0x400004E")]
			Authenticated = 17,
			// Token: 0x0400004F RID: 79
			[Token(Token = "0x400004F")]
			UpdateRoomData,
			// Token: 0x04000050 RID: 80
			[Token(Token = "0x4000050")]
			ServerConnectionData,
			// Token: 0x04000051 RID: 81
			[Token(Token = "0x4000051")]
			RequestNATConnection,
			// Token: 0x04000052 RID: 82
			[Token(Token = "0x4000052")]
			DirectConnectIP,
			// Token: 0x04000053 RID: 83
			[Token(Token = "0x4000053")]
			RequestPlayerInfo,
			// Token: 0x04000054 RID: 84
			[Token(Token = "0x4000054")]
			GetPlayerInfo,
			// Token: 0x04000055 RID: 85
			[Token(Token = "0x4000055")]
			RequestRoomShutdown,
			// Token: 0x04000056 RID: 86
			[Token(Token = "0x4000056")]
			RequestKickPlayer
		}

		// Token: 0x0200000C RID: 12
		[Token(Token = "0x200000C")]
		[CompilerGenerated]
		private sealed class <NATPunch>d__5 : IEnumerator<object>, IEnumerator, IDisposable
		{
			// Token: 0x0600006C RID: 108 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600006C")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			[DebuggerHidden]
			public <NATPunch>d__5(int <>1__state)
			{
			}

			// Token: 0x0600006D RID: 109 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600006D")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			// Token: 0x0600006E RID: 110 RVA: 0x000021F0 File Offset: 0x000003F0
			[Token(Token = "0x600006E")]
			[Address(RVA = "0xC25340", Offset = "0xC24740", VA = "0x10C25340", Slot = "6")]
			private bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x17000002 RID: 2
			// (get) Token: 0x0600006F RID: 111 RVA: 0x000020B2 File Offset: 0x000002B2
			[Token(Token = "0x17000002")]
			object IEnumerator<object>.Current
			{
				[Token(Token = "0x600006F")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x06000070 RID: 112 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000070")]
			[Address(RVA = "0xC253F0", Offset = "0xC247F0", VA = "0x10C253F0", Slot = "8")]
			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			// Token: 0x17000003 RID: 3
			// (get) Token: 0x06000071 RID: 113 RVA: 0x000020B2 File Offset: 0x000002B2
			[Token(Token = "0x17000003")]
			object IEnumerator.Current
			{
				[Token(Token = "0x6000071")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "7")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x04000057 RID: 87
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000057")]
			private int <>1__state;

			// Token: 0x04000058 RID: 88
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000058")]
			private object <>2__current;

			// Token: 0x04000059 RID: 89
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000059")]
			public LightReflectiveMirrorTransport <>4__this;

			// Token: 0x0400005A RID: 90
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x400005A")]
			public IPEndPoint remoteAddress;

			// Token: 0x0400005B RID: 91
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x400005B")]
			private int <i>5__2;
		}

		// Token: 0x0200000D RID: 13
		[Token(Token = "0x200000D")]
		[CompilerGenerated]
		private sealed class <RelayConnect>d__29 : IEnumerator<object>, IEnumerator, IDisposable
		{
			// Token: 0x06000072 RID: 114 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000072")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			[DebuggerHidden]
			public <RelayConnect>d__29(int <>1__state)
			{
			}

			// Token: 0x06000073 RID: 115 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000073")]
			[Address(RVA = "0xC257B0", Offset = "0xC24BB0", VA = "0x10C257B0", Slot = "5")]
			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			// Token: 0x06000074 RID: 116 RVA: 0x00002208 File Offset: 0x00000408
			[Token(Token = "0x6000074")]
			[Address(RVA = "0xC25440", Offset = "0xC24840", VA = "0x10C25440", Slot = "6")]
			private bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x06000075 RID: 117 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000075")]
			[Address(RVA = "0xC25820", Offset = "0xC24C20", VA = "0x10C25820")]
			private void <>m__Finally1()
			{
			}

			// Token: 0x17000004 RID: 4
			// (get) Token: 0x06000076 RID: 118 RVA: 0x000020B2 File Offset: 0x000002B2
			[Token(Token = "0x17000004")]
			object IEnumerator<object>.Current
			{
				[Token(Token = "0x6000076")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x06000077 RID: 119 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000077")]
			[Address(RVA = "0xC25760", Offset = "0xC24B60", VA = "0x10C25760", Slot = "8")]
			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			// Token: 0x17000005 RID: 5
			// (get) Token: 0x06000078 RID: 120 RVA: 0x000020B2 File Offset: 0x000002B2
			[Token(Token = "0x17000005")]
			object IEnumerator.Current
			{
				[Token(Token = "0x6000078")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "7")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x0400005C RID: 92
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400005C")]
			private int <>1__state;

			// Token: 0x0400005D RID: 93
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x400005D")]
			private object <>2__current;

			// Token: 0x0400005E RID: 94
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x400005E")]
			public LightReflectiveMirrorTransport <>4__this;

			// Token: 0x0400005F RID: 95
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x400005F")]
			private UnityWebRequest <webRequest>5__2;
		}

		// Token: 0x0200000E RID: 14
		[Token(Token = "0x200000E")]
		[CompilerGenerated]
		private sealed class <JoinOtherRelayAndMatch>d__30 : IEnumerator<object>, IEnumerator, IDisposable
		{
			// Token: 0x06000079 RID: 121 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000079")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			[DebuggerHidden]
			public <JoinOtherRelayAndMatch>d__30(int <>1__state)
			{
			}

			// Token: 0x0600007A RID: 122 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600007A")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			// Token: 0x0600007B RID: 123 RVA: 0x00002220 File Offset: 0x00000420
			[Token(Token = "0x600007B")]
			[Address(RVA = "0xC24F30", Offset = "0xC24330", VA = "0x10C24F30", Slot = "6")]
			private bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x17000006 RID: 6
			// (get) Token: 0x0600007C RID: 124 RVA: 0x000020B2 File Offset: 0x000002B2
			[Token(Token = "0x17000006")]
			object IEnumerator<object>.Current
			{
				[Token(Token = "0x600007C")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x0600007D RID: 125 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600007D")]
			[Address(RVA = "0xC252F0", Offset = "0xC246F0", VA = "0x10C252F0", Slot = "8")]
			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			// Token: 0x17000007 RID: 7
			// (get) Token: 0x0600007E RID: 126 RVA: 0x000020B2 File Offset: 0x000002B2
			[Token(Token = "0x17000007")]
			object IEnumerator.Current
			{
				[Token(Token = "0x600007E")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "7")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x04000060 RID: 96
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000060")]
			private int <>1__state;

			// Token: 0x04000061 RID: 97
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000061")]
			private object <>2__current;

			// Token: 0x04000062 RID: 98
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000062")]
			public Room? roomValue;

			// Token: 0x04000063 RID: 99
			[FieldOffset(Offset = "0x3C")]
			[Token(Token = "0x4000063")]
			public LightReflectiveMirrorTransport <>4__this;

			// Token: 0x04000064 RID: 100
			[FieldOffset(Offset = "0x40")]
			[Token(Token = "0x4000064")]
			public string ID;

			// Token: 0x04000065 RID: 101
			[FieldOffset(Offset = "0x44")]
			[Token(Token = "0x4000065")]
			private Room <room>5__2;
		}

		// Token: 0x0200000F RID: 15
		[Token(Token = "0x200000F")]
		[CompilerGenerated]
		private sealed class <GetServerList>d__31 : IEnumerator<object>, IEnumerator, IDisposable
		{
			// Token: 0x0600007F RID: 127 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600007F")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			[DebuggerHidden]
			public <GetServerList>d__31(int <>1__state)
			{
			}

			// Token: 0x06000080 RID: 128 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000080")]
			[Address(RVA = "0xC24E70", Offset = "0xC24270", VA = "0x10C24E70", Slot = "5")]
			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			// Token: 0x06000081 RID: 129 RVA: 0x00002238 File Offset: 0x00000438
			[Token(Token = "0x6000081")]
			[Address(RVA = "0xC24A80", Offset = "0xC23E80", VA = "0x10C24A80", Slot = "6")]
			private bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x06000082 RID: 130 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000082")]
			[Address(RVA = "0xC24EE0", Offset = "0xC242E0", VA = "0x10C24EE0")]
			private void <>m__Finally1()
			{
			}

			// Token: 0x17000008 RID: 8
			// (get) Token: 0x06000083 RID: 131 RVA: 0x000020B2 File Offset: 0x000002B2
			[Token(Token = "0x17000008")]
			object IEnumerator<object>.Current
			{
				[Token(Token = "0x6000083")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x06000084 RID: 132 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000084")]
			[Address(RVA = "0xC24E20", Offset = "0xC24220", VA = "0x10C24E20", Slot = "8")]
			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			// Token: 0x17000009 RID: 9
			// (get) Token: 0x06000085 RID: 133 RVA: 0x000020B2 File Offset: 0x000002B2
			[Token(Token = "0x17000009")]
			object IEnumerator.Current
			{
				[Token(Token = "0x6000085")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "7")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x04000066 RID: 102
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000066")]
			private int <>1__state;

			// Token: 0x04000067 RID: 103
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000067")]
			private object <>2__current;

			// Token: 0x04000068 RID: 104
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000068")]
			public LightReflectiveMirrorTransport <>4__this;

			// Token: 0x04000069 RID: 105
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4000069")]
			public LRMRegions region;

			// Token: 0x0400006A RID: 106
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x400006A")]
			private UnityWebRequest <webRequest>5__2;
		}

		// Token: 0x02000010 RID: 16
		[Token(Token = "0x2000010")]
		[CompilerGenerated]
		private sealed class <RetrieveMasterServerListFromLoadBalancer>d__32 : IEnumerator<object>, IEnumerator, IDisposable
		{
			// Token: 0x06000086 RID: 134 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000086")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			[DebuggerHidden]
			public <RetrieveMasterServerListFromLoadBalancer>d__32(int <>1__state)
			{
			}

			// Token: 0x06000087 RID: 135 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000087")]
			[Address(RVA = "0xC25B60", Offset = "0xC24F60", VA = "0x10C25B60", Slot = "5")]
			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			// Token: 0x06000088 RID: 136 RVA: 0x00002250 File Offset: 0x00000450
			[Token(Token = "0x6000088")]
			[Address(RVA = "0xC25870", Offset = "0xC24C70", VA = "0x10C25870", Slot = "6")]
			private bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x06000089 RID: 137 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000089")]
			[Address(RVA = "0xC25BD0", Offset = "0xC24FD0", VA = "0x10C25BD0")]
			private void <>m__Finally1()
			{
			}

			// Token: 0x1700000A RID: 10
			// (get) Token: 0x0600008A RID: 138 RVA: 0x000020B2 File Offset: 0x000002B2
			[Token(Token = "0x1700000A")]
			object IEnumerator<object>.Current
			{
				[Token(Token = "0x600008A")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x0600008B RID: 139 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600008B")]
			[Address(RVA = "0xC25B10", Offset = "0xC24F10", VA = "0x10C25B10", Slot = "8")]
			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			// Token: 0x1700000B RID: 11
			// (get) Token: 0x0600008C RID: 140 RVA: 0x000020B2 File Offset: 0x000002B2
			[Token(Token = "0x1700000B")]
			object IEnumerator.Current
			{
				[Token(Token = "0x600008C")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "7")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x0400006B RID: 107
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400006B")]
			private int <>1__state;

			// Token: 0x0400006C RID: 108
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x400006C")]
			private object <>2__current;

			// Token: 0x0400006D RID: 109
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x400006D")]
			public LightReflectiveMirrorTransport <>4__this;

			// Token: 0x0400006E RID: 110
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x400006E")]
			public LRMRegions region;

			// Token: 0x0400006F RID: 111
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x400006F")]
			private UnityWebRequest <webRequest>5__2;
		}

		// Token: 0x02000011 RID: 17
		[Token(Token = "0x2000011")]
		[CompilerGenerated]
		[Serializable]
		private sealed class <>c
		{
			// Token: 0x0600008D RID: 141 RVA: 0x00002050 File Offset: 0x00000250
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x600008D")]
			[Address(RVA = "0xC25CA0", Offset = "0xC250A0", VA = "0x10C25CA0")]
			static <>c()
			{
			}

			// Token: 0x0600008E RID: 142 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600008E")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c()
			{
			}

			// Token: 0x0600008F RID: 143 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600008F")]
			[Address(RVA = "0xC25C20", Offset = "0xC25020", VA = "0x10C25C20")]
			internal void <SetupCallbacks>b__85_0(TransportError transportError, string reason)
			{
			}

			// Token: 0x04000070 RID: 112
			[Token(Token = "0x4000070")]
			public static readonly LightReflectiveMirrorTransport.<>c <>9;

			// Token: 0x04000071 RID: 113
			[Token(Token = "0x4000071")]
			public static Action<TransportError, string> <>9__85_0;
		}
	}
}
