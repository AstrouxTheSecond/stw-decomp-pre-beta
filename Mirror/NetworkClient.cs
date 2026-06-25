using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;

namespace Mirror
{
	// Token: 0x0200002F RID: 47
	[Token(Token = "0x200002E")]
	public static class NetworkClient
	{
		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600008F RID: 143 RVA: 0x00002328 File Offset: 0x00000528
		[Token(Token = "0x17000012")]
		public static int sendRate
		{
			[Token(Token = "0x600008B")]
			[Address(RVA = "0x63B070", Offset = "0x63A470", VA = "0x1063B070")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000090 RID: 144 RVA: 0x00002340 File Offset: 0x00000540
		[Token(Token = "0x17000013")]
		public static float sendInterval
		{
			[Token(Token = "0x600008C")]
			[Address(RVA = "0x63AFD0", Offset = "0x63A3D0", VA = "0x1063AFD0")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000091 RID: 145 RVA: 0x000020B2 File Offset: 0x000002B2
		// (set) Token: 0x06000092 RID: 146 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000014")]
		public static NetworkConnection connection
		{
			[Token(Token = "0x600008D")]
			[Address(RVA = "0x63AD70", Offset = "0x63A170", VA = "0x1063AD70")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x600008E")]
			[Address(RVA = "0x63B1B0", Offset = "0x63A5B0", VA = "0x1063B1B0")]
			[CompilerGenerated]
			internal set
			{
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000093 RID: 147 RVA: 0x000020B2 File Offset: 0x000002B2
		// (set) Token: 0x06000094 RID: 148 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000015")]
		public static NetworkIdentity localPlayer
		{
			[Token(Token = "0x600008F")]
			[Address(RVA = "0x63AF80", Offset = "0x63A380", VA = "0x1063AF80")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x6000090")]
			[Address(RVA = "0x63B270", Offset = "0x63A670", VA = "0x1063B270")]
			[CompilerGenerated]
			internal set
			{
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000095 RID: 149 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x17000016")]
		public static string serverIp
		{
			[Token(Token = "0x6000091")]
			[Address(RVA = "0x63B100", Offset = "0x63A500", VA = "0x1063B100")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000096 RID: 150 RVA: 0x00002358 File Offset: 0x00000558
		[Token(Token = "0x17000017")]
		public static bool active
		{
			[Token(Token = "0x6000092")]
			[Address(RVA = "0x63AC70", Offset = "0x63A070", VA = "0x1063AC70")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000097 RID: 151 RVA: 0x00002370 File Offset: 0x00000570
		[Token(Token = "0x17000018")]
		public static bool activeHost
		{
			[Token(Token = "0x6000093")]
			[Address(RVA = "0x63AB90", Offset = "0x639F90", VA = "0x1063AB90")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000098 RID: 152 RVA: 0x00002388 File Offset: 0x00000588
		[Token(Token = "0x17000019")]
		public static bool isConnecting
		{
			[Token(Token = "0x6000094")]
			[Address(RVA = "0x63AE10", Offset = "0x63A210", VA = "0x1063AE10")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000099 RID: 153 RVA: 0x000023A0 File Offset: 0x000005A0
		[Token(Token = "0x1700001A")]
		public static bool isConnected
		{
			[Token(Token = "0x6000095")]
			[Address(RVA = "0x63ADC0", Offset = "0x63A1C0", VA = "0x1063ADC0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600009A RID: 154 RVA: 0x000023B8 File Offset: 0x000005B8
		[Token(Token = "0x1700001B")]
		[Obsolete]
		public static bool isHostClient
		{
			[Token(Token = "0x6000096")]
			[Address(RVA = "0x63AE60", Offset = "0x63A260", VA = "0x1063AE60")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000097")]
		[Address(RVA = "0x632AA0", Offset = "0x631EA0", VA = "0x10632AA0")]
		private static void AddTransportHandlers()
		{
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000098")]
		[Address(RVA = "0x639A90", Offset = "0x638E90", VA = "0x10639A90")]
		private static void RemoveTransportHandlers()
		{
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000099")]
		[Address(RVA = "0x6376D0", Offset = "0x636AD0", VA = "0x106376D0")]
		internal static void RegisterMessageHandlers(bool hostMode)
		{
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600009A")]
		[Address(RVA = "0x634B40", Offset = "0x633F40", VA = "0x10634B40")]
		private static void Initialize(bool hostMode)
		{
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600009B")]
		[Address(RVA = "0x633B50", Offset = "0x632F50", VA = "0x10633B50")]
		public static void Connect(string address)
		{
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600009C")]
		[Address(RVA = "0x633A60", Offset = "0x632E60", VA = "0x10633A60")]
		public static void Connect(Uri uri)
		{
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600009D")]
		[Address(RVA = "0x633910", Offset = "0x632D10", VA = "0x10633910")]
		public static void ConnectHost()
		{
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600009E")]
		[Address(RVA = "0x633A50", Offset = "0x632E50", VA = "0x10633A50")]
		[Obsolete]
		public static void ConnectLocalServer()
		{
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600009F")]
		[Address(RVA = "0x634280", Offset = "0x633680", VA = "0x10634280")]
		public static void Disconnect()
		{
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000A0")]
		[Address(RVA = "0x636AC0", Offset = "0x635EC0", VA = "0x10636AC0")]
		private static void OnTransportConnected()
		{
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x000023D0 File Offset: 0x000005D0
		[Token(Token = "0x60000A1")]
		[Address(RVA = "0x63A490", Offset = "0x639890", VA = "0x1063A490")]
		private static bool UnpackAndInvoke(NetworkReader reader, int channelId)
		{
			return default(bool);
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000A2")]
		[Address(RVA = "0x636C20", Offset = "0x636020", VA = "0x10636C20")]
		internal static void OnTransportData(ArraySegment<byte> data, int channelId)
		{
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000A3")]
		[Address(RVA = "0x637040", Offset = "0x636440", VA = "0x10637040")]
		internal static void OnTransportDisconnected()
		{
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000A4")]
		[Address(RVA = "0x6371B0", Offset = "0x6365B0", VA = "0x106371B0")]
		private static void OnTransportError(TransportError error, string reason)
		{
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000A5")]
		[Address(RVA = "0x2E53C0", Offset = "0x2E47C0", VA = "0x102E53C0")]
		public static void Send<T>(T message, int channelId = 0) where T : struct, NetworkMessage
		{
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000A6")]
		[Address(RVA = "0x5A3340", Offset = "0x5A2740", VA = "0x105A3340")]
		public static void RegisterHandler<T>(Action<T> handler, bool requireAuthentication = true) where T : struct, NetworkMessage
		{
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000A7")]
		public static void ReplaceHandler<T>(Action<NetworkConnection, T> handler, bool requireAuthentication = true) where T : struct, NetworkMessage
		{
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000A8")]
		public static void ReplaceHandler<T>(Action<T> handler, bool requireAuthentication = true) where T : struct, NetworkMessage
		{
		}

		// Token: 0x060000AD RID: 173 RVA: 0x000023E8 File Offset: 0x000005E8
		[Token(Token = "0x60000A9")]
		[Address(RVA = "0xB81EA0", Offset = "0xB812A0", VA = "0x10B81EA0")]
		public static bool UnregisterHandler<T>() where T : struct, NetworkMessage
		{
			return default(bool);
		}

		// Token: 0x060000AE RID: 174 RVA: 0x00002400 File Offset: 0x00000600
		[Token(Token = "0x60000AA")]
		[Address(RVA = "0x6348B0", Offset = "0x633CB0", VA = "0x106348B0")]
		public static bool GetPrefab(uint assetId, out GameObject prefab)
		{
			return default(bool);
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000AB")]
		[Address(RVA = "0x637C90", Offset = "0x637090", VA = "0x10637C90")]
		private static void RegisterPrefabIdentity(NetworkIdentity prefab)
		{
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000AC")]
		[Address(RVA = "0x638440", Offset = "0x637840", VA = "0x10638440")]
		public static void RegisterPrefab(GameObject prefab, uint newAssetId)
		{
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000AD")]
		[Address(RVA = "0x638000", Offset = "0x637400", VA = "0x10638000")]
		public static void RegisterPrefab(GameObject prefab)
		{
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000AE")]
		[Address(RVA = "0x638EB0", Offset = "0x6382B0", VA = "0x10638EB0")]
		public static void RegisterPrefab(GameObject prefab, uint newAssetId, SpawnDelegate spawnHandler, UnSpawnDelegate unspawnHandler)
		{
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000AF")]
		[Address(RVA = "0x638FB0", Offset = "0x6383B0", VA = "0x10638FB0")]
		public static void RegisterPrefab(GameObject prefab, SpawnDelegate spawnHandler, UnSpawnDelegate unspawnHandler)
		{
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000B0")]
		[Address(RVA = "0x638950", Offset = "0x637D50", VA = "0x10638950")]
		public static void RegisterPrefab(GameObject prefab, uint newAssetId, SpawnHandlerDelegate spawnHandler, UnSpawnDelegate unspawnHandler)
		{
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000B1")]
		[Address(RVA = "0x6391C0", Offset = "0x6385C0", VA = "0x106391C0")]
		public static void RegisterPrefab(GameObject prefab, SpawnHandlerDelegate spawnHandler, UnSpawnDelegate unspawnHandler)
		{
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000B2")]
		[Address(RVA = "0x63A650", Offset = "0x639A50", VA = "0x1063A650")]
		public static void UnregisterPrefab(GameObject prefab)
		{
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000B3")]
		[Address(RVA = "0x639660", Offset = "0x638A60", VA = "0x10639660")]
		public static void RegisterSpawnHandler(uint assetId, SpawnDelegate spawnHandler, UnSpawnDelegate unspawnHandler)
		{
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000B4")]
		[Address(RVA = "0x639760", Offset = "0x638B60", VA = "0x10639760")]
		public static void RegisterSpawnHandler(uint assetId, SpawnHandlerDelegate spawnHandler, UnSpawnDelegate unspawnHandler)
		{
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000B5")]
		[Address(RVA = "0x63A800", Offset = "0x639C00", VA = "0x1063A800")]
		public static void UnregisterSpawnHandler(uint assetId)
		{
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000B6")]
		[Address(RVA = "0x633870", Offset = "0x632C70", VA = "0x10633870")]
		public static void ClearSpawners()
		{
		}

		// Token: 0x060000BB RID: 187 RVA: 0x00002418 File Offset: 0x00000618
		[Token(Token = "0x60000B7")]
		[Address(RVA = "0x634D30", Offset = "0x634130", VA = "0x10634D30")]
		internal static bool InvokeUnSpawnHandler(uint assetId, GameObject obj)
		{
			return default(bool);
		}

		// Token: 0x060000BC RID: 188 RVA: 0x00002430 File Offset: 0x00000630
		[Token(Token = "0x60000B8")]
		[Address(RVA = "0x637530", Offset = "0x636930", VA = "0x10637530")]
		public static bool Ready()
		{
			return default(bool);
		}

		// Token: 0x060000BD RID: 189 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000B9")]
		[Address(RVA = "0x634BC0", Offset = "0x633FC0", VA = "0x10634BC0")]
		internal static void InternalAddPlayer(NetworkIdentity identity)
		{
		}

		// Token: 0x060000BE RID: 190 RVA: 0x00002448 File Offset: 0x00000648
		[Token(Token = "0x60000BA")]
		[Address(RVA = "0x632890", Offset = "0x631C90", VA = "0x10632890")]
		public static bool AddPlayer()
		{
			return default(bool);
		}

		// Token: 0x060000BF RID: 191 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000BB")]
		[Address(RVA = "0x632C70", Offset = "0x632070", VA = "0x10632C70")]
		internal static void ApplySpawnPayload(NetworkIdentity identity, SpawnMessage message)
		{
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00002460 File Offset: 0x00000660
		[Token(Token = "0x60000BC")]
		[Address(RVA = "0x634390", Offset = "0x633790", VA = "0x10634390")]
		internal static bool FindOrSpawnObject(SpawnMessage message, out NetworkIdentity identity)
		{
			return default(bool);
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x60000BD")]
		[Address(RVA = "0x634830", Offset = "0x633C30", VA = "0x10634830")]
		private static NetworkIdentity GetExistingObject(uint netid)
		{
			return null;
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x60000BE")]
		[Address(RVA = "0x639FE0", Offset = "0x6393E0", VA = "0x10639FE0")]
		private static NetworkIdentity SpawnPrefab(SpawnMessage message)
		{
			return null;
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x60000BF")]
		[Address(RVA = "0x63A2F0", Offset = "0x6396F0", VA = "0x1063A2F0")]
		private static NetworkIdentity SpawnSceneObject(ulong sceneId)
		{
			return null;
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x60000C0")]
		[Address(RVA = "0x634760", Offset = "0x633B60", VA = "0x10634760")]
		private static NetworkIdentity GetAndRemoveSceneObject(ulong sceneId)
		{
			return null;
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000C1")]
		[Address(RVA = "0x637270", Offset = "0x636670", VA = "0x10637270")]
		public static void PrepareToSpawnSceneObjects()
		{
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000C2")]
		[Address(RVA = "0x636260", Offset = "0x635660", VA = "0x10636260")]
		internal static void OnObjectSpawnStarted(ObjectSpawnStartedMessage _)
		{
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000C3")]
		[Address(RVA = "0x635F60", Offset = "0x635360", VA = "0x10635F60")]
		internal static void OnObjectSpawnFinished(ObjectSpawnFinishedMessage _)
		{
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000C4")]
		[Address(RVA = "0x635950", Offset = "0x634D50", VA = "0x10635950")]
		private static void OnHostClientObjectDestroy(ObjectDestroyMessage message)
		{
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000C5")]
		[Address(RVA = "0x635AA0", Offset = "0x634EA0", VA = "0x10635AA0")]
		private static void OnHostClientObjectHide(ObjectHideMessage message)
		{
		}

		// Token: 0x060000CA RID: 202 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000C6")]
		[Address(RVA = "0x635C00", Offset = "0x635000", VA = "0x10635C00")]
		internal static void OnHostClientSpawn(SpawnMessage message)
		{
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000C7")]
		[Address(RVA = "0x635450", Offset = "0x634850", VA = "0x10635450")]
		private static void OnEntityStateMessage(EntityStateMessage message)
		{
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000C8")]
		[Address(RVA = "0x636510", Offset = "0x635910", VA = "0x10636510")]
		private static void OnRPCMessage(RpcMessage message)
		{
		}

		// Token: 0x060000CD RID: 205 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000C9")]
		[Address(RVA = "0x6362C0", Offset = "0x6356C0", VA = "0x106362C0")]
		private static void OnRPCBufferMessage(RpcBufferMessage message)
		{
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000CA")]
		[Address(RVA = "0x635F00", Offset = "0x635300", VA = "0x10635F00")]
		private static void OnObjectHide(ObjectHideMessage message)
		{
		}

		// Token: 0x060000CF RID: 207 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000CB")]
		[Address(RVA = "0x635EB0", Offset = "0x6352B0", VA = "0x10635EB0")]
		internal static void OnObjectDestroy(ObjectDestroyMessage message)
		{
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000CC")]
		[Address(RVA = "0x636680", Offset = "0x635A80", VA = "0x10636680")]
		internal static void OnSpawn(SpawnMessage message)
		{
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000CD")]
		[Address(RVA = "0x635340", Offset = "0x634740", VA = "0x10635340")]
		internal static void OnChangeOwner(ChangeOwnerMessage message)
		{
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000CE")]
		[Address(RVA = "0x6334A0", Offset = "0x6328A0", VA = "0x106334A0")]
		internal static void ChangeOwner(NetworkIdentity identity, ChangeOwnerMessage message)
		{
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000CF")]
		[Address(RVA = "0x633790", Offset = "0x632B90", VA = "0x10633790")]
		internal static void CheckForStartClient(NetworkIdentity identity)
		{
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000D0")]
		[Address(RVA = "0x633640", Offset = "0x632A40", VA = "0x10633640")]
		internal static void CheckForLocalPlayer(NetworkIdentity identity)
		{
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000D1")]
		[Address(RVA = "0x634000", Offset = "0x633400", VA = "0x10634000")]
		private static void DestroyObject(uint netId)
		{
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000D2")]
		[Address(RVA = "0x633000", Offset = "0x632400", VA = "0x10633000")]
		private static void BroadcastTimeSnapshot()
		{
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000D3")]
		[Address(RVA = "0x633060", Offset = "0x632460", VA = "0x10633060")]
		private static void Broadcast()
		{
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000D4")]
		[Address(RVA = "0x634DD0", Offset = "0x6341D0", VA = "0x10634DD0")]
		internal static void NetworkEarlyUpdate()
		{
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000D5")]
		[Address(RVA = "0x634F60", Offset = "0x634360", VA = "0x10634F60")]
		internal static void NetworkLateUpdate()
		{
		}

		// Token: 0x060000DA RID: 218 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000D6")]
		[Address(RVA = "0x633C40", Offset = "0x633040", VA = "0x10633C40")]
		public static void DestroyAllClientObjects()
		{
		}

		// Token: 0x060000DB RID: 219 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000D7")]
		[Address(RVA = "0x639C40", Offset = "0x639040", VA = "0x10639C40")]
		[RuntimeInitializeOnLoadMethod]
		public static void Shutdown()
		{
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000D8")]
		[Address(RVA = "0x635670", Offset = "0x634A70", VA = "0x10635670")]
		internal static void OnGUI()
		{
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x060000DD RID: 221 RVA: 0x00002478 File Offset: 0x00000678
		[Token(Token = "0x1700001C")]
		public static double bufferTime
		{
			[Token(Token = "0x60000D9")]
			[Address(RVA = "0x63ACF0", Offset = "0x63A0F0", VA = "0x1063ACF0")]
			get
			{
				return 0.0;
			}
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000DA")]
		[Address(RVA = "0x634960", Offset = "0x633D60", VA = "0x10634960")]
		private static void InitTimeInterpolation()
		{
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000DB")]
		[Address(RVA = "0x636770", Offset = "0x635B70", VA = "0x10636770")]
		private static void OnTimeSnapshotMessage(TimeSnapshotMessage _)
		{
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000DC")]
		[Address(RVA = "0x636890", Offset = "0x635C90", VA = "0x10636890")]
		public static void OnTimeSnapshot(TimeSnapshot snap)
		{
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000DD")]
		[Address(RVA = "0x63A890", Offset = "0x639C90", VA = "0x1063A890")]
		private static void UpdateTimeInterpolation()
		{
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60000DE")]
		[Address(RVA = "0x63A980", Offset = "0x639D80", VA = "0x1063A980")]
		static NetworkClient()
		{
		}

		// Token: 0x04000052 RID: 82
		[Token(Token = "0x4000050")]
		private static double lastSendTime;

		// Token: 0x04000053 RID: 83
		[Token(Token = "0x4000051")]
		internal static readonly Dictionary<ushort, NetworkMessageDelegate> handlers;

		// Token: 0x04000054 RID: 84
		[Token(Token = "0x4000052")]
		public static readonly Dictionary<uint, NetworkIdentity> spawned;

		// Token: 0x04000055 RID: 85
		[Token(Token = "0x4000053")]
		[CompilerGenerated]
		private static NetworkConnection <connection>k__BackingField;

		// Token: 0x04000056 RID: 86
		[Token(Token = "0x4000054")]
		public static bool ready;

		// Token: 0x04000057 RID: 87
		[Token(Token = "0x4000055")]
		[CompilerGenerated]
		private static NetworkIdentity <localPlayer>k__BackingField;

		// Token: 0x04000058 RID: 88
		[Token(Token = "0x4000056")]
		internal static ConnectState connectState;

		// Token: 0x04000059 RID: 89
		[Token(Token = "0x4000057")]
		public static Action OnConnectedEvent;

		// Token: 0x0400005A RID: 90
		[Token(Token = "0x4000058")]
		public static Action OnDisconnectedEvent;

		// Token: 0x0400005B RID: 91
		[Token(Token = "0x4000059")]
		public static Action<TransportError, string> OnErrorEvent;

		// Token: 0x0400005C RID: 92
		[Token(Token = "0x400005A")]
		public static readonly Dictionary<uint, GameObject> prefabs;

		// Token: 0x0400005D RID: 93
		[Token(Token = "0x400005B")]
		internal static readonly Dictionary<uint, SpawnHandlerDelegate> spawnHandlers;

		// Token: 0x0400005E RID: 94
		[Token(Token = "0x400005C")]
		internal static readonly Dictionary<uint, UnSpawnDelegate> unspawnHandlers;

		// Token: 0x0400005F RID: 95
		[Token(Token = "0x400005D")]
		internal static bool isSpawnFinished;

		// Token: 0x04000060 RID: 96
		[Token(Token = "0x400005E")]
		internal static readonly Dictionary<ulong, NetworkIdentity> spawnableObjects;

		// Token: 0x04000061 RID: 97
		[Token(Token = "0x400005F")]
		private static Unbatcher unbatcher;

		// Token: 0x04000062 RID: 98
		[Token(Token = "0x4000060")]
		public static InterestManagement aoi;

		// Token: 0x04000063 RID: 99
		[Token(Token = "0x4000061")]
		public static bool isLoadingScene;

		// Token: 0x04000064 RID: 100
		[Token(Token = "0x4000062")]
		[Attribute(Name = "HeaderAttribute", RVA = "0x1D560", Offset = "0x1C960")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x1D560", Offset = "0x1C960")]
		public static double bufferTimeMultiplier;

		// Token: 0x04000065 RID: 101
		[Token(Token = "0x4000063")]
		public static SortedList<double, TimeSnapshot> snapshots;

		// Token: 0x04000066 RID: 102
		[Token(Token = "0x4000064")]
		internal static double localTimeline;

		// Token: 0x04000067 RID: 103
		[Token(Token = "0x4000065")]
		internal static double localTimescale;

		// Token: 0x04000068 RID: 104
		[Token(Token = "0x4000066")]
		[Attribute(Name = "HeaderAttribute", RVA = "0x1D660", Offset = "0x1CA60")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x1D660", Offset = "0x1CA60")]
		public static float catchupNegativeThreshold;

		// Token: 0x04000069 RID: 105
		[Token(Token = "0x4000067")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x1D6B0", Offset = "0x1CAB0")]
		public static float catchupPositiveThreshold;

		// Token: 0x0400006A RID: 106
		[Token(Token = "0x4000068")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x1D780", Offset = "0x1CB80")]
		[Attribute(Name = "RangeAttribute", RVA = "0x1D780", Offset = "0x1CB80")]
		public static double catchupSpeed;

		// Token: 0x0400006B RID: 107
		[Token(Token = "0x4000069")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x1D850", Offset = "0x1CC50")]
		[Attribute(Name = "RangeAttribute", RVA = "0x1D850", Offset = "0x1CC50")]
		public static double slowdownSpeed;

		// Token: 0x0400006C RID: 108
		[Token(Token = "0x400006A")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x1D960", Offset = "0x1CD60")]
		public static int driftEmaDuration;

		// Token: 0x0400006D RID: 109
		[Token(Token = "0x400006B")]
		private static ExponentialMovingAverage driftEma;

		// Token: 0x0400006E RID: 110
		[Token(Token = "0x400006C")]
		[Attribute(Name = "HeaderAttribute", RVA = "0x1DA60", Offset = "0x1CE60")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x1DA60", Offset = "0x1CE60")]
		public static bool dynamicAdjustment;

		// Token: 0x0400006F RID: 111
		[Token(Token = "0x400006D")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x1DB60", Offset = "0x1CF60")]
		public static float dynamicAdjustmentTolerance;

		// Token: 0x04000070 RID: 112
		[Token(Token = "0x400006E")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x1DC20", Offset = "0x1D020")]
		public static int deliveryTimeEmaDuration;

		// Token: 0x04000071 RID: 113
		[Token(Token = "0x400006F")]
		private static ExponentialMovingAverage deliveryTimeEma;

		// Token: 0x02000030 RID: 48
		[Token(Token = "0x200006E")]
		[CompilerGenerated]
		[Serializable]
		private sealed class <>c
		{
			// Token: 0x060000E3 RID: 227 RVA: 0x00002050 File Offset: 0x00000250
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x60003D0")]
			[Address(RVA = "0x645A80", Offset = "0x644E80", VA = "0x10645A80")]
			static <>c()
			{
			}

			// Token: 0x060000E4 RID: 228 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60003D1")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c()
			{
			}

			// Token: 0x060000E5 RID: 229 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60003D2")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
			internal void <RegisterMessageHandlers>b__42_0(NetworkPongMessage _)
			{
			}

			// Token: 0x060000E6 RID: 230 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60003D3")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
			internal void <RegisterMessageHandlers>b__42_1(ObjectSpawnStartedMessage _)
			{
			}

			// Token: 0x060000E7 RID: 231 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60003D4")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
			internal void <RegisterMessageHandlers>b__42_2(ObjectSpawnFinishedMessage _)
			{
			}

			// Token: 0x060000E8 RID: 232 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60003D5")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
			internal void <RegisterMessageHandlers>b__42_3(EntityStateMessage _)
			{
			}

			// Token: 0x060000E9 RID: 233 RVA: 0x00002490 File Offset: 0x00000690
			[Token(Token = "0x60003D6")]
			[Address(RVA = "0x6458C0", Offset = "0x644CC0", VA = "0x106458C0")]
			internal uint <OnObjectSpawnFinished>b__84_0(NetworkIdentity uv)
			{
				return 0U;
			}

			// Token: 0x04000072 RID: 114
			[Token(Token = "0x4000142")]
			public static readonly NetworkClient.<>c <>9;

			// Token: 0x04000073 RID: 115
			[Token(Token = "0x4000143")]
			public static Action<NetworkPongMessage> <>9__42_0;

			// Token: 0x04000074 RID: 116
			[Token(Token = "0x4000144")]
			public static Action<ObjectSpawnStartedMessage> <>9__42_1;

			// Token: 0x04000075 RID: 117
			[Token(Token = "0x4000145")]
			public static Action<ObjectSpawnFinishedMessage> <>9__42_2;

			// Token: 0x04000076 RID: 118
			[Token(Token = "0x4000146")]
			public static Action<EntityStateMessage> <>9__42_3;

			// Token: 0x04000077 RID: 119
			[Token(Token = "0x4000147")]
			public static Func<NetworkIdentity, uint> <>9__84_0;
		}

		// Token: 0x02000031 RID: 49
		[Token(Token = "0x200006F")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass55_0<T> where T : struct, NetworkMessage
		{
			// Token: 0x060000EA RID: 234 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60003D7")]
			[Address(RVA = "0x4BAF50", Offset = "0x4BA350", VA = "0x104BAF50")]
			public <>c__DisplayClass55_0()
			{
			}

			// Token: 0x060000EB RID: 235 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60003D8")]
			[Address(RVA = "0x87A880", Offset = "0x879C80", VA = "0x1087A880")]
			internal void <RegisterHandler>g__HandlerWrapped|0(NetworkConnection _, T value)
			{
			}

			// Token: 0x04000078 RID: 120
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000148")]
			public Action<T> handler;
		}

		// Token: 0x02000032 RID: 50
		[Token(Token = "0x2000070")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass57_0<T> where T : struct, NetworkMessage
		{
			// Token: 0x060000EC RID: 236 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60003D9")]
			public <>c__DisplayClass57_0()
			{
			}

			// Token: 0x060000ED RID: 237 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60003DA")]
			internal void <ReplaceHandler>b__0(NetworkConnection _, T value)
			{
			}

			// Token: 0x04000079 RID: 121
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000149")]
			public Action<T> handler;
		}

		// Token: 0x02000033 RID: 51
		[Token(Token = "0x2000071")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass63_0
		{
			// Token: 0x060000EE RID: 238 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60003DB")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass63_0()
			{
			}

			// Token: 0x060000EF RID: 239 RVA: 0x000020B2 File Offset: 0x000002B2
			[Token(Token = "0x60003DC")]
			[Address(RVA = "0x645A40", Offset = "0x644E40", VA = "0x10645A40")]
			internal GameObject <RegisterPrefab>b__0(SpawnMessage msg)
			{
				return null;
			}

			// Token: 0x0400007A RID: 122
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400014A")]
			public SpawnDelegate spawnHandler;
		}

		// Token: 0x02000034 RID: 52
		[Token(Token = "0x2000072")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass64_0
		{
			// Token: 0x060000F0 RID: 240 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60003DD")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass64_0()
			{
			}

			// Token: 0x060000F1 RID: 241 RVA: 0x000020B2 File Offset: 0x000002B2
			[Token(Token = "0x60003DE")]
			[Address(RVA = "0x645A40", Offset = "0x644E40", VA = "0x10645A40")]
			internal GameObject <RegisterPrefab>b__0(SpawnMessage msg)
			{
				return null;
			}

			// Token: 0x0400007B RID: 123
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400014B")]
			public SpawnDelegate spawnHandler;
		}

		// Token: 0x02000035 RID: 53
		[Token(Token = "0x2000073")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass68_0
		{
			// Token: 0x060000F2 RID: 242 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60003DF")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass68_0()
			{
			}

			// Token: 0x060000F3 RID: 243 RVA: 0x000020B2 File Offset: 0x000002B2
			[Token(Token = "0x60003E0")]
			[Address(RVA = "0x645A40", Offset = "0x644E40", VA = "0x10645A40")]
			internal GameObject <RegisterSpawnHandler>b__0(SpawnMessage msg)
			{
				return null;
			}

			// Token: 0x0400007C RID: 124
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400014C")]
			public SpawnDelegate spawnHandler;
		}
	}
}
