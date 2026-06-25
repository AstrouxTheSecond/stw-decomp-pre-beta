using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using UnityEngine;

namespace Mirror
{
	// Token: 0x02000054 RID: 84
	[Token(Token = "0x2000044")]
	public static class NetworkServer
	{
		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000246 RID: 582 RVA: 0x00002EB0 File Offset: 0x000010B0
		[Token(Token = "0x17000043")]
		public static float tickInterval
		{
			[Token(Token = "0x600021B")]
			[Address(RVA = "0x6253F0", Offset = "0x6247F0", VA = "0x106253F0")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000247 RID: 583 RVA: 0x00002EC8 File Offset: 0x000010C8
		[Token(Token = "0x17000044")]
		public static int sendRate
		{
			[Token(Token = "0x600021C")]
			[Address(RVA = "0x6253A0", Offset = "0x6247A0", VA = "0x106253A0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000248 RID: 584 RVA: 0x00002EE0 File Offset: 0x000010E0
		[Token(Token = "0x17000045")]
		public static float sendInterval
		{
			[Token(Token = "0x600021D")]
			[Address(RVA = "0x625270", Offset = "0x624670", VA = "0x10625270")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000249 RID: 585 RVA: 0x000020B2 File Offset: 0x000002B2
		// (set) Token: 0x0600024A RID: 586 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000046")]
		public static LocalConnectionToClient localConnection
		{
			[Token(Token = "0x600021E")]
			[Address(RVA = "0x6251D0", Offset = "0x6245D0", VA = "0x106251D0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x600021F")]
			[Address(RVA = "0x625550", Offset = "0x624950", VA = "0x10625550")]
			[CompilerGenerated]
			private set
			{
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x0600024B RID: 587 RVA: 0x00002EF8 File Offset: 0x000010F8
		[Token(Token = "0x17000047")]
		[Obsolete]
		public static bool localClientActive
		{
			[Token(Token = "0x6000220")]
			[Address(RVA = "0x625180", Offset = "0x624580", VA = "0x10625180")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x0600024C RID: 588 RVA: 0x00002F10 File Offset: 0x00001110
		// (set) Token: 0x0600024D RID: 589 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000048")]
		public static bool active
		{
			[Token(Token = "0x6000221")]
			[Address(RVA = "0x625130", Offset = "0x624530", VA = "0x10625130")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000222")]
			[Address(RVA = "0x625490", Offset = "0x624890", VA = "0x10625490")]
			[CompilerGenerated]
			internal set
			{
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x0600024E RID: 590 RVA: 0x00002F28 File Offset: 0x00001128
		[Token(Token = "0x17000049")]
		public static bool activeHost
		{
			[Token(Token = "0x6000223")]
			[Address(RVA = "0x6250A0", Offset = "0x6244A0", VA = "0x106250A0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x0600024F RID: 591 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000224")]
		[Address(RVA = "0x61FF20", Offset = "0x61F320", VA = "0x1061FF20")]
		private static void Initialize()
		{
		}

		// Token: 0x06000250 RID: 592 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000225")]
		[Address(RVA = "0x61EBC0", Offset = "0x61DFC0", VA = "0x1061EBC0")]
		private static void AddTransportHandlers()
		{
		}

		// Token: 0x06000251 RID: 593 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000226")]
		[Address(RVA = "0x622D80", Offset = "0x622180", VA = "0x10622D80")]
		private static void RemoveTransportHandlers()
		{
		}

		// Token: 0x06000252 RID: 594 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000227")]
		[Address(RVA = "0x61E4C0", Offset = "0x61D8C0", VA = "0x1061E4C0")]
		[Obsolete]
		public static void ActivateHostScene()
		{
		}

		// Token: 0x06000253 RID: 595 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000228")]
		[Address(RVA = "0x622900", Offset = "0x621D00", VA = "0x10622900")]
		internal static void RegisterMessageHandlers()
		{
		}

		// Token: 0x06000254 RID: 596 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000229")]
		[Address(RVA = "0x620310", Offset = "0x61F710", VA = "0x10620310")]
		public static void Listen(int maxConns)
		{
		}

		// Token: 0x06000255 RID: 597 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600022A")]
		[Address(RVA = "0x61F1B0", Offset = "0x61E5B0", VA = "0x1061F1B0")]
		private static void CleanupSpawned()
		{
		}

		// Token: 0x06000256 RID: 598 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600022B")]
		[Address(RVA = "0x623D60", Offset = "0x623160", VA = "0x10623D60")]
		[RuntimeInitializeOnLoadMethod]
		public static void Shutdown()
		{
		}

		// Token: 0x06000257 RID: 599 RVA: 0x00002F40 File Offset: 0x00001140
		[Token(Token = "0x600022C")]
		[Address(RVA = "0x61E7B0", Offset = "0x61DBB0", VA = "0x1061E7B0")]
		public static bool AddConnection(NetworkConnectionToClient conn)
		{
			return default(bool);
		}

		// Token: 0x06000258 RID: 600 RVA: 0x00002F58 File Offset: 0x00001158
		[Token(Token = "0x600022D")]
		[Address(RVA = "0x622A40", Offset = "0x621E40", VA = "0x10622A40")]
		public static bool RemoveConnection(int connectionId)
		{
			return default(bool);
		}

		// Token: 0x06000259 RID: 601 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600022E")]
		[Address(RVA = "0x623C00", Offset = "0x623000", VA = "0x10623C00")]
		internal static void SetLocalConnection(LocalConnectionToClient conn)
		{
		}

		// Token: 0x0600025A RID: 602 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600022F")]
		[Address(RVA = "0x622AB0", Offset = "0x621EB0", VA = "0x10622AB0")]
		internal static void RemoveLocalConnection()
		{
		}

		// Token: 0x0600025B RID: 603 RVA: 0x00002F70 File Offset: 0x00001170
		[Token(Token = "0x6000230")]
		[Address(RVA = "0x61FDF0", Offset = "0x61F1F0", VA = "0x1061FDF0")]
		public static bool HasExternalConnections()
		{
			return default(bool);
		}

		// Token: 0x0600025C RID: 604 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000231")]
		[Address(RVA = "0x2EA520", Offset = "0x2E9920", VA = "0x102EA520")]
		public static void SendToAll<T>(T message, int channelId = 0, bool sendToReadyOnly = false) where T : struct, NetworkMessage
		{
		}

		// Token: 0x0600025D RID: 605 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000232")]
		public static void SendToReady<T>(T message, int channelId = 0) where T : struct, NetworkMessage
		{
		}

		// Token: 0x0600025E RID: 606 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000233")]
		[Address(RVA = "0x2EA900", Offset = "0x2E9D00", VA = "0x102EA900")]
		private static void SendToObservers<T>(NetworkIdentity identity, T message, int channelId = 0) where T : struct, NetworkMessage
		{
		}

		// Token: 0x0600025F RID: 607 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000234")]
		public static void SendToReadyObservers<T>(NetworkIdentity identity, T message, bool includeOwner = true, int channelId = 0) where T : struct, NetworkMessage
		{
		}

		// Token: 0x06000260 RID: 608 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000235")]
		public static void SendToReadyObservers<T>(NetworkIdentity identity, T message, int channelId) where T : struct, NetworkMessage
		{
		}

		// Token: 0x06000261 RID: 609 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000236")]
		[Address(RVA = "0x621600", Offset = "0x620A00", VA = "0x10621600")]
		private static void OnTransportConnected(int connectionId)
		{
		}

		// Token: 0x06000262 RID: 610 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000237")]
		[Address(RVA = "0x621160", Offset = "0x620560", VA = "0x10621160")]
		internal static void OnConnected(NetworkConnectionToClient conn)
		{
		}

		// Token: 0x06000263 RID: 611 RVA: 0x00002F88 File Offset: 0x00001188
		[Token(Token = "0x6000238")]
		[Address(RVA = "0x624E20", Offset = "0x624220", VA = "0x10624E20")]
		private static bool UnpackAndInvoke(NetworkConnectionToClient connection, NetworkReader reader, int channelId)
		{
			return default(bool);
		}

		// Token: 0x06000264 RID: 612 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000239")]
		[Address(RVA = "0x6218D0", Offset = "0x620CD0", VA = "0x106218D0")]
		internal static void OnTransportData(int connectionId, ArraySegment<byte> data, int channelId)
		{
		}

		// Token: 0x06000265 RID: 613 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600023A")]
		[Address(RVA = "0x621EE0", Offset = "0x6212E0", VA = "0x10621EE0")]
		internal static void OnTransportDisconnected(int connectionId)
		{
		}

		// Token: 0x06000266 RID: 614 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600023B")]
		[Address(RVA = "0x622010", Offset = "0x621410", VA = "0x10622010")]
		private static void OnTransportError(int connectionId, TransportError error, string reason)
		{
		}

		// Token: 0x06000267 RID: 615 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600023C")]
		[Address(RVA = "0x2E9880", Offset = "0x2E8C80", VA = "0x102E9880")]
		public static void RegisterHandler<T>(Action<NetworkConnectionToClient, T> handler, bool requireAuthentication = true) where T : struct, NetworkMessage
		{
		}

		// Token: 0x06000268 RID: 616 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600023D")]
		[Address(RVA = "0x2E9D00", Offset = "0x2E9100", VA = "0x102E9D00")]
		public static void RegisterHandler<T>(Action<NetworkConnectionToClient, T, int> handler, bool requireAuthentication = true) where T : struct, NetworkMessage
		{
		}

		// Token: 0x06000269 RID: 617 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600023E")]
		[Address(RVA = "0x2EA480", Offset = "0x2E9880", VA = "0x102EA480")]
		public static void ReplaceHandler<T>(Action<NetworkConnectionToClient, T> handler, bool requireAuthentication = true) where T : struct, NetworkMessage
		{
		}

		// Token: 0x0600026A RID: 618 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600023F")]
		public static void ReplaceHandler<T>(Action<T> handler, bool requireAuthentication = true) where T : struct, NetworkMessage
		{
		}

		// Token: 0x0600026B RID: 619 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000240")]
		[Address(RVA = "0x2EACF0", Offset = "0x2EA0F0", VA = "0x102EACF0")]
		public static void UnregisterHandler<T>() where T : struct, NetworkMessage
		{
		}

		// Token: 0x0600026C RID: 620 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000241")]
		[Address(RVA = "0x61F3F0", Offset = "0x61E7F0", VA = "0x1061F3F0")]
		public static void ClearHandlers()
		{
		}

		// Token: 0x0600026D RID: 621 RVA: 0x00002FA0 File Offset: 0x000011A0
		[Token(Token = "0x6000242")]
		[Address(RVA = "0x61FD50", Offset = "0x61F150", VA = "0x1061FD50")]
		internal static bool GetNetworkIdentity(GameObject go, out NetworkIdentity identity)
		{
			return default(bool);
		}

		// Token: 0x0600026E RID: 622 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000243")]
		[Address(RVA = "0x61FB60", Offset = "0x61EF60", VA = "0x1061FB60")]
		public static void DisconnectAll()
		{
		}

		// Token: 0x0600026F RID: 623 RVA: 0x00002FB8 File Offset: 0x000011B8
		[Token(Token = "0x6000244")]
		[Address(RVA = "0x61E920", Offset = "0x61DD20", VA = "0x1061E920")]
		public static bool AddPlayerForConnection(NetworkConnectionToClient conn, GameObject player)
		{
			return default(bool);
		}

		// Token: 0x06000270 RID: 624 RVA: 0x00002FD0 File Offset: 0x000011D0
		[Token(Token = "0x6000245")]
		[Address(RVA = "0x61E870", Offset = "0x61DC70", VA = "0x1061E870")]
		public static bool AddPlayerForConnection(NetworkConnectionToClient conn, GameObject player, uint assetId)
		{
			return default(bool);
		}

		// Token: 0x06000271 RID: 625 RVA: 0x00002FE8 File Offset: 0x000011E8
		[Token(Token = "0x6000246")]
		[Address(RVA = "0x622F30", Offset = "0x622330", VA = "0x10622F30")]
		public static bool ReplacePlayerForConnection(NetworkConnectionToClient conn, GameObject player, bool keepAuthority = false)
		{
			return default(bool);
		}

		// Token: 0x06000272 RID: 626 RVA: 0x00003000 File Offset: 0x00001200
		[Token(Token = "0x6000247")]
		[Address(RVA = "0x623270", Offset = "0x622670", VA = "0x10623270")]
		public static bool ReplacePlayerForConnection(NetworkConnectionToClient conn, GameObject player, uint assetId, bool keepAuthority = false)
		{
			return default(bool);
		}

		// Token: 0x06000273 RID: 627 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000248")]
		[Address(RVA = "0x623B60", Offset = "0x622F60", VA = "0x10623B60")]
		public static void SetClientReady(NetworkConnectionToClient conn)
		{
		}

		// Token: 0x06000274 RID: 628 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000249")]
		[Address(RVA = "0x623B00", Offset = "0x622F00", VA = "0x10623B00")]
		public static void SetClientNotReady(NetworkConnectionToClient conn)
		{
		}

		// Token: 0x06000275 RID: 629 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600024A")]
		[Address(RVA = "0x623990", Offset = "0x622D90", VA = "0x10623990")]
		public static void SetAllClientsNotReady()
		{
		}

		// Token: 0x06000276 RID: 630 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600024B")]
		[Address(RVA = "0x620DE0", Offset = "0x6201E0", VA = "0x10620DE0")]
		private static void OnClientReadyMessage(NetworkConnectionToClient conn, ReadyMessage msg)
		{
		}

		// Token: 0x06000277 RID: 631 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600024C")]
		[Address(RVA = "0x623CF0", Offset = "0x6230F0", VA = "0x10623CF0")]
		internal static void ShowForConnection(NetworkIdentity identity, NetworkConnection conn)
		{
		}

		// Token: 0x06000278 RID: 632 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600024D")]
		[Address(RVA = "0x61FED0", Offset = "0x61F2D0", VA = "0x1061FED0")]
		internal static void HideForConnection(NetworkIdentity identity, NetworkConnection conn)
		{
		}

		// Token: 0x06000279 RID: 633 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600024E")]
		[Address(RVA = "0x622C00", Offset = "0x622000", VA = "0x10622C00")]
		public static void RemovePlayerForConnection(NetworkConnection conn, bool destroyServerObject)
		{
		}

		// Token: 0x0600027A RID: 634 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600024F")]
		[Address(RVA = "0x620E30", Offset = "0x620230", VA = "0x10620E30")]
		private static void OnCommandMessage(NetworkConnectionToClient conn, CommandMessage msg, int channelId)
		{
		}

		// Token: 0x0600027B RID: 635 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000250")]
		[Address(RVA = "0x621280", Offset = "0x620680", VA = "0x10621280")]
		private static void OnEntityStateMessage(NetworkConnectionToClient connection, EntityStateMessage message)
		{
		}

		// Token: 0x0600027C RID: 636 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000251")]
		[Address(RVA = "0x621570", Offset = "0x620970", VA = "0x10621570")]
		private static void OnTimeSnapshotMessage(NetworkConnectionToClient connection, TimeSnapshotMessage _)
		{
		}

		// Token: 0x0600027D RID: 637 RVA: 0x00003018 File Offset: 0x00001218
		[Token(Token = "0x6000252")]
		[Address(RVA = "0x61F450", Offset = "0x61E850", VA = "0x1061F450")]
		private static ArraySegment<byte> CreateSpawnMessagePayload(bool isOwner, NetworkIdentity identity, NetworkWriterPooled ownerWriter, NetworkWriterPooled observersWriter)
		{
			return default(ArraySegment<byte>);
		}

		// Token: 0x0600027E RID: 638 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000253")]
		[Address(RVA = "0x6234E0", Offset = "0x6228E0", VA = "0x106234E0")]
		internal static void SendSpawnMessage(NetworkIdentity identity, NetworkConnection conn)
		{
		}

		// Token: 0x0600027F RID: 639 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000254")]
		[Address(RVA = "0x623410", Offset = "0x622810", VA = "0x10623410")]
		internal static void SendChangeOwnerMessage(NetworkIdentity identity, NetworkConnectionToClient conn)
		{
		}

		// Token: 0x06000280 RID: 640 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000255")]
		[Address(RVA = "0x624050", Offset = "0x623450", VA = "0x10624050")]
		private static void SpawnObject(GameObject obj, NetworkConnection ownerConnection)
		{
		}

		// Token: 0x06000281 RID: 641 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000256")]
		[Address(RVA = "0x624BD0", Offset = "0x623FD0", VA = "0x10624BD0")]
		public static void Spawn(GameObject obj, [Optional] NetworkConnection ownerConnection)
		{
		}

		// Token: 0x06000282 RID: 642 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000257")]
		[Address(RVA = "0x624CD0", Offset = "0x6240D0", VA = "0x10624CD0")]
		public static void Spawn(GameObject obj, GameObject ownerPlayer)
		{
		}

		// Token: 0x06000283 RID: 643 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000258")]
		[Address(RVA = "0x624C20", Offset = "0x624020", VA = "0x10624C20")]
		public static void Spawn(GameObject obj, uint assetId, [Optional] NetworkConnection ownerConnection)
		{
		}

		// Token: 0x06000284 RID: 644 RVA: 0x00003030 File Offset: 0x00001230
		[Token(Token = "0x6000259")]
		[Address(RVA = "0x6246C0", Offset = "0x623AC0", VA = "0x106246C0")]
		public static bool SpawnObjects()
		{
			return default(bool);
		}

		// Token: 0x06000285 RID: 645 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600025A")]
		[Address(RVA = "0x623320", Offset = "0x622720", VA = "0x10623320")]
		private static void Respawn(NetworkIdentity identity)
		{
		}

		// Token: 0x06000286 RID: 646 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600025B")]
		[Address(RVA = "0x624940", Offset = "0x623D40", VA = "0x10624940")]
		private static void SpawnObserversForConnection(NetworkConnectionToClient conn)
		{
		}

		// Token: 0x06000287 RID: 647 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600025C")]
		[Address(RVA = "0x624DD0", Offset = "0x6241D0", VA = "0x10624DD0")]
		public static void UnSpawn(GameObject obj)
		{
		}

		// Token: 0x06000288 RID: 648 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600025D")]
		[Address(RVA = "0x61FAE0", Offset = "0x61EEE0", VA = "0x1061FAE0")]
		public static void DestroyPlayerForConnection(NetworkConnectionToClient conn)
		{
		}

		// Token: 0x06000289 RID: 649 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600025E")]
		[Address(RVA = "0x61F670", Offset = "0x61EA70", VA = "0x1061F670")]
		private static void DestroyObject(NetworkIdentity identity, NetworkServer.DestroyMode mode)
		{
		}

		// Token: 0x0600028A RID: 650 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600025F")]
		[Address(RVA = "0x61F580", Offset = "0x61E980", VA = "0x1061F580")]
		private static void DestroyObject(GameObject obj, NetworkServer.DestroyMode mode)
		{
		}

		// Token: 0x0600028B RID: 651 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000260")]
		[Address(RVA = "0x61FB10", Offset = "0x61EF10", VA = "0x1061FB10")]
		public static void Destroy(GameObject obj)
		{
		}

		// Token: 0x0600028C RID: 652 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000261")]
		[Address(RVA = "0x61E4D0", Offset = "0x61D8D0", VA = "0x1061E4D0")]
		internal static void AddAllReadyServerConnectionsToObservers(NetworkIdentity identity)
		{
		}

		// Token: 0x0600028D RID: 653 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000262")]
		[Address(RVA = "0x622750", Offset = "0x621B50", VA = "0x10622750")]
		private static void RebuildObserversDefault(NetworkIdentity identity, bool initialize)
		{
		}

		// Token: 0x0600028E RID: 654 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000263")]
		[Address(RVA = "0x622120", Offset = "0x621520", VA = "0x10622120")]
		private static void RebuildObserversCustom(NetworkIdentity identity, bool initialize)
		{
		}

		// Token: 0x0600028F RID: 655 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000264")]
		[Address(RVA = "0x6227C0", Offset = "0x621BC0", VA = "0x106227C0")]
		public static void RebuildObservers(NetworkIdentity identity, bool initialize)
		{
		}

		// Token: 0x06000290 RID: 656 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x6000265")]
		[Address(RVA = "0x623910", Offset = "0x622D10", VA = "0x10623910")]
		private static NetworkWriter SerializeForConnection(NetworkIdentity identity, NetworkConnectionToClient connection)
		{
			return null;
		}

		// Token: 0x06000291 RID: 657 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000266")]
		[Address(RVA = "0x61ED70", Offset = "0x61E170", VA = "0x1061ED70")]
		private static void BroadcastToConnection(NetworkConnectionToClient connection)
		{
		}

		// Token: 0x06000292 RID: 658 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000267")]
		[Address(RVA = "0x61EFA0", Offset = "0x61E3A0", VA = "0x1061EFA0")]
		private static void Broadcast()
		{
		}

		// Token: 0x06000293 RID: 659 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000268")]
		[Address(RVA = "0x620550", Offset = "0x61F950", VA = "0x10620550")]
		internal static void NetworkEarlyUpdate()
		{
		}

		// Token: 0x06000294 RID: 660 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000269")]
		[Address(RVA = "0x6208C0", Offset = "0x61FCC0", VA = "0x106208C0")]
		internal static void NetworkLateUpdate()
		{
		}

		// Token: 0x06000295 RID: 661 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600026A")]
		[Address(RVA = "0x624FA0", Offset = "0x6243A0", VA = "0x10624FA0")]
		static NetworkServer()
		{
		}

		// Token: 0x040000F3 RID: 243
		[Token(Token = "0x40000D3")]
		private static bool initialized;

		// Token: 0x040000F4 RID: 244
		[Token(Token = "0x40000D4")]
		public static int maxConnections;

		// Token: 0x040000F5 RID: 245
		[Token(Token = "0x40000D5")]
		public static int tickRate;

		// Token: 0x040000F6 RID: 246
		[Token(Token = "0x40000D6")]
		private static double lastSendTime;

		// Token: 0x040000F7 RID: 247
		[Token(Token = "0x40000D7")]
		[CompilerGenerated]
		private static LocalConnectionToClient <localConnection>k__BackingField;

		// Token: 0x040000F8 RID: 248
		[Token(Token = "0x40000D8")]
		public static Dictionary<int, NetworkConnectionToClient> connections;

		// Token: 0x040000F9 RID: 249
		[Token(Token = "0x40000D9")]
		internal static Dictionary<ushort, NetworkMessageDelegate> handlers;

		// Token: 0x040000FA RID: 250
		[Token(Token = "0x40000DA")]
		public static readonly Dictionary<uint, NetworkIdentity> spawned;

		// Token: 0x040000FB RID: 251
		[Token(Token = "0x40000DB")]
		public static bool dontListen;

		// Token: 0x040000FC RID: 252
		[Token(Token = "0x40000DC")]
		[CompilerGenerated]
		private static bool <active>k__BackingField;

		// Token: 0x040000FD RID: 253
		[Token(Token = "0x40000DD")]
		public static bool isLoadingScene;

		// Token: 0x040000FE RID: 254
		[Token(Token = "0x40000DE")]
		public static InterestManagement aoi;

		// Token: 0x040000FF RID: 255
		[Token(Token = "0x40000DF")]
		public static Action<NetworkConnectionToClient> OnConnectedEvent;

		// Token: 0x04000100 RID: 256
		[Token(Token = "0x40000E0")]
		public static Action<NetworkConnectionToClient> OnDisconnectedEvent;

		// Token: 0x04000101 RID: 257
		[Token(Token = "0x40000E1")]
		public static Action<NetworkConnectionToClient, TransportError, string> OnErrorEvent;

		// Token: 0x04000102 RID: 258
		[Token(Token = "0x40000E2")]
		public static int actualTickRate;

		// Token: 0x04000103 RID: 259
		[Token(Token = "0x40000E3")]
		private static double actualTickRateStart;

		// Token: 0x04000104 RID: 260
		[Token(Token = "0x40000E4")]
		private static int actualTickRateCounter;

		// Token: 0x04000105 RID: 261
		[Token(Token = "0x40000E5")]
		public static TimeSample earlyUpdateDuration;

		// Token: 0x04000106 RID: 262
		[Token(Token = "0x40000E6")]
		public static TimeSample lateUpdateDuration;

		// Token: 0x04000107 RID: 263
		[Token(Token = "0x40000E7")]
		public static TimeSample fullUpdateDuration;

		// Token: 0x04000108 RID: 264
		[Token(Token = "0x40000E8")]
		internal static readonly HashSet<NetworkConnectionToClient> newObservers;

		// Token: 0x04000109 RID: 265
		[Token(Token = "0x40000E9")]
		internal static readonly List<NetworkConnectionToClient> connectionsCopy;

		// Token: 0x02000055 RID: 85
		[Token(Token = "0x200007D")]
		private enum DestroyMode
		{
			// Token: 0x0400010B RID: 267
			[Token(Token = "0x4000161")]
			Destroy,
			// Token: 0x0400010C RID: 268
			[Token(Token = "0x4000162")]
			Reset
		}

		// Token: 0x02000056 RID: 86
		[Token(Token = "0x200007E")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass64_0<T> where T : struct, NetworkMessage
		{
			// Token: 0x06000296 RID: 662 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60003F7")]
			public <>c__DisplayClass64_0()
			{
			}

			// Token: 0x06000297 RID: 663 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60003F8")]
			internal void <ReplaceHandler>b__0(NetworkConnectionToClient _, T value)
			{
			}

			// Token: 0x0400010D RID: 269
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000163")]
			public Action<T> handler;
		}
	}
}
