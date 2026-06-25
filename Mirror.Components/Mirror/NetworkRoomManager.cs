using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;

namespace Mirror
{
	// Token: 0x02000012 RID: 18
	[Token(Token = "0x2000012")]
	[Attribute(Name = "AddComponentMenu", RVA = "0x4DD90", Offset = "0x4D190")]
	[Attribute(Name = "HelpURLAttribute", RVA = "0x4DD90", Offset = "0x4D190")]
	public class NetworkRoomManager : NetworkManager
	{
		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600007D RID: 125 RVA: 0x000021C0 File Offset: 0x000003C0
		// (set) Token: 0x0600007E RID: 126 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000006")]
		public bool allPlayersReady
		{
			[Token(Token = "0x600007D")]
			[Address(RVA = "0x2FF840", Offset = "0x2FEC40", VA = "0x102FF840")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x600007E")]
			[Address(RVA = "0x2FF850", Offset = "0x2FEC50", VA = "0x102FF850")]
			set
			{
			}
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600007F")]
		[Address(RVA = "0x2FEC70", Offset = "0x2FE070", VA = "0x102FEC70", Slot = "4")]
		public override void OnValidate()
		{
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000080")]
		[Address(RVA = "0x2FEDA0", Offset = "0x2FE1A0", VA = "0x102FEDA0")]
		public void ReadyStatusChanged()
		{
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000081")]
		[Address(RVA = "0x2FE630", Offset = "0x2FDA30", VA = "0x102FE630", Slot = "17")]
		public override void OnServerReady(NetworkConnectionToClient conn)
		{
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000082")]
		[Address(RVA = "0x2FF2F0", Offset = "0x2FE6F0", VA = "0x102FF2F0")]
		private void SceneLoadedForPlayer(NetworkConnectionToClient conn, GameObject roomPlayer)
		{
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000083")]
		[Address(RVA = "0x2FDB40", Offset = "0x2FCF40", VA = "0x102FDB40")]
		public void CheckReadyToBegin()
		{
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000084")]
		[Address(RVA = "0x2FD880", Offset = "0x2FCC80", VA = "0x102FD880")]
		internal void CallOnClientEnterRoom()
		{
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000085")]
		[Address(RVA = "0x2FD9E0", Offset = "0x2FCDE0", VA = "0x102FD9E0")]
		internal void CallOnClientExitRoom()
		{
		}

		// Token: 0x06000086 RID: 134 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000086")]
		[Address(RVA = "0x2FE1D0", Offset = "0x2FD5D0", VA = "0x102FE1D0", Slot = "15")]
		public override void OnServerConnect(NetworkConnectionToClient conn)
		{
		}

		// Token: 0x06000087 RID: 135 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000087")]
		[Address(RVA = "0x2FE290", Offset = "0x2FD690", VA = "0x102FE290", Slot = "16")]
		public override void OnServerDisconnect(NetworkConnectionToClient conn)
		{
		}

		// Token: 0x06000088 RID: 136 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000088")]
		[Address(RVA = "0x2FDFC0", Offset = "0x2FD3C0", VA = "0x102FDFC0", Slot = "18")]
		public override void OnServerAddPlayer(NetworkConnectionToClient conn)
		{
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000089")]
		[Address(RVA = "0x2FF080", Offset = "0x2FE480", VA = "0x102FF080")]
		[Server]
		public void RecalculateRoomPlayerIndices()
		{
		}

		// Token: 0x0600008A RID: 138 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600008A")]
		[Address(RVA = "0x2FF5F0", Offset = "0x2FE9F0", VA = "0x102FF5F0", Slot = "13")]
		public override void ServerChangeScene(string newSceneName)
		{
		}

		// Token: 0x0600008B RID: 139 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600008B")]
		[Address(RVA = "0x2FE790", Offset = "0x2FDB90", VA = "0x102FE790", Slot = "22")]
		public override void OnServerSceneChanged(string sceneName)
		{
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600008C")]
		[Address(RVA = "0x2FEAD0", Offset = "0x2FDED0", VA = "0x102FEAD0", Slot = "31")]
		public override void OnStartServer()
		{
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600008D")]
		[Address(RVA = "0x2FEAB0", Offset = "0x2FDEB0", VA = "0x102FEAB0", Slot = "30")]
		public override void OnStartHost()
		{
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600008E")]
		[Address(RVA = "0x2FEC10", Offset = "0x2FE010", VA = "0x102FEC10", Slot = "33")]
		public override void OnStopServer()
		{
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600008F")]
		[Address(RVA = "0x2FEBF0", Offset = "0x2FDFF0", VA = "0x102FEBF0", Slot = "35")]
		public override void OnStopHost()
		{
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000090")]
		[Address(RVA = "0x2FE920", Offset = "0x2FDD20", VA = "0x102FE920", Slot = "32")]
		public override void OnStartClient()
		{
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000091")]
		[Address(RVA = "0x2FDCB0", Offset = "0x2FD0B0", VA = "0x102FDCB0", Slot = "23")]
		public override void OnClientConnect()
		{
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000092")]
		[Address(RVA = "0x2FDCE0", Offset = "0x2FD0E0", VA = "0x102FDCE0", Slot = "24")]
		public override void OnClientDisconnect()
		{
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000093")]
		[Address(RVA = "0x2FEB90", Offset = "0x2FDF90", VA = "0x102FEB90", Slot = "34")]
		public override void OnStopClient()
		{
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000094")]
		[Address(RVA = "0x2FDD10", Offset = "0x2FD110", VA = "0x102FDD10", Slot = "29")]
		public override void OnClientSceneChanged()
		{
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000095")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "36")]
		public virtual void OnRoomStartHost()
		{
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000096")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "37")]
		public virtual void OnRoomStopHost()
		{
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000097")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "38")]
		public virtual void OnRoomStartServer()
		{
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000098")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "39")]
		public virtual void OnRoomStopServer()
		{
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000099")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "40")]
		public virtual void OnRoomServerConnect(NetworkConnectionToClient conn)
		{
		}

		// Token: 0x0600009A RID: 154 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600009A")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "41")]
		public virtual void OnRoomServerDisconnect(NetworkConnectionToClient conn)
		{
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600009B")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "42")]
		public virtual void OnRoomServerSceneChanged(string sceneName)
		{
		}

		// Token: 0x0600009C RID: 156 RVA: 0x000020FA File Offset: 0x000002FA
		[Token(Token = "0x600009C")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "43")]
		public virtual GameObject OnRoomServerCreateRoomPlayer(NetworkConnectionToClient conn)
		{
			return null;
		}

		// Token: 0x0600009D RID: 157 RVA: 0x000020FA File Offset: 0x000002FA
		[Token(Token = "0x600009D")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "44")]
		public virtual GameObject OnRoomServerCreateGamePlayer(NetworkConnectionToClient conn, GameObject roomPlayer)
		{
			return null;
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600009E")]
		[Address(RVA = "0x2FDF90", Offset = "0x2FD390", VA = "0x102FDF90", Slot = "45")]
		public virtual void OnRoomServerAddPlayer(NetworkConnectionToClient conn)
		{
		}

		// Token: 0x0600009F RID: 159 RVA: 0x000021D8 File Offset: 0x000003D8
		[Token(Token = "0x600009F")]
		[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "46")]
		public virtual bool OnRoomServerSceneLoadedForPlayer(NetworkConnectionToClient conn, GameObject roomPlayer, GameObject gamePlayer)
		{
			return default(bool);
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000A0")]
		[Address(RVA = "0x2FDFA0", Offset = "0x2FD3A0", VA = "0x102FDFA0", Slot = "47")]
		public virtual void OnRoomServerPlayersReady()
		{
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000A1")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "48")]
		public virtual void OnRoomServerPlayersNotReady()
		{
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000A2")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "49")]
		public virtual void OnRoomClientEnter()
		{
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000A3")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "50")]
		public virtual void OnRoomClientExit()
		{
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000A4")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "51")]
		public virtual void OnRoomClientConnect()
		{
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000A5")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "52")]
		public virtual void OnRoomClientDisconnect()
		{
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000A6")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "53")]
		public virtual void OnRoomStartClient()
		{
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000A7")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "54")]
		public virtual void OnRoomStopClient()
		{
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000A8")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "55")]
		public virtual void OnRoomClientSceneChanged()
		{
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000A9")]
		[Address(RVA = "0x2FDDB0", Offset = "0x2FD1B0", VA = "0x102FDDB0", Slot = "56")]
		public virtual void OnGUI()
		{
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000AA")]
		[Address(RVA = "0x2F7920", Offset = "0x2F6D20", VA = "0x102F7920")]
		public NetworkRoomManager()
		{
		}

		// Token: 0x04000034 RID: 52
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000034")]
		[SerializeField]
		[Attribute(Name = "HeaderAttribute", RVA = "0x4DE80", Offset = "0x4D280")]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x4DE80", Offset = "0x4D280")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x4DE80", Offset = "0x4D280")]
		public bool showRoomGUI;

		// Token: 0x04000035 RID: 53
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x4000035")]
		[SerializeField]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x4E0C0", Offset = "0x4D4C0")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x4E0C0", Offset = "0x4D4C0")]
		public int minPlayers;

		// Token: 0x04000036 RID: 54
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000036")]
		[SerializeField]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x4E2B0", Offset = "0x4D6B0")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x4E2B0", Offset = "0x4D6B0")]
		public NetworkRoomPlayer roomPlayerPrefab;

		// Token: 0x04000037 RID: 55
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x4000037")]
		[Scene]
		public string RoomScene;

		// Token: 0x04000038 RID: 56
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000038")]
		[Scene]
		public string GameplayScene;

		// Token: 0x04000039 RID: 57
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x4000039")]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x4E620", Offset = "0x4DA20")]
		public List<NetworkRoomManager.PendingPlayer> pendingPlayers;

		// Token: 0x0400003A RID: 58
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x400003A")]
		[SerializeField]
		[Attribute(Name = "HeaderAttribute", RVA = "0x4E840", Offset = "0x4DC40")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x4E840", Offset = "0x4DC40")]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x4E840", Offset = "0x4DC40")]
		private bool _allPlayersReady;

		// Token: 0x0400003B RID: 59
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x400003B")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x4E8F0", Offset = "0x4DCF0")]
		public List<NetworkRoomPlayer> roomSlots;

		// Token: 0x0400003C RID: 60
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x400003C")]
		public int clientIndex;

		// Token: 0x02000013 RID: 19
		[Token(Token = "0x2000013")]
		public struct PendingPlayer
		{
			// Token: 0x0400003D RID: 61
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400003D")]
			public NetworkConnectionToClient conn;

			// Token: 0x0400003E RID: 62
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x400003E")]
			public GameObject roomPlayer;
		}

		// Token: 0x02000014 RID: 20
		[Token(Token = "0x2000014")]
		[CompilerGenerated]
		[Serializable]
		private sealed class <>c
		{
			// Token: 0x060000AB RID: 171 RVA: 0x00002050 File Offset: 0x00000250
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x60000AB")]
			[Address(RVA = "0x3066E0", Offset = "0x305AE0", VA = "0x103066E0")]
			static <>c()
			{
			}

			// Token: 0x060000AC RID: 172 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60000AC")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c()
			{
			}

			// Token: 0x060000AD RID: 173 RVA: 0x000021F0 File Offset: 0x000003F0
			[Token(Token = "0x60000AD")]
			[Address(RVA = "0x306680", Offset = "0x305A80", VA = "0x10306680")]
			internal bool <CheckReadyToBegin>b__16_0(KeyValuePair<int, NetworkConnectionToClient> conn)
			{
				return default(bool);
			}

			// Token: 0x0400003F RID: 63
			[Token(Token = "0x400003F")]
			public static readonly NetworkRoomManager.<>c <>9;

			// Token: 0x04000040 RID: 64
			[Token(Token = "0x4000040")]
			public static Func<KeyValuePair<int, NetworkConnectionToClient>, bool> <>9__16_0;
		}
	}
}
