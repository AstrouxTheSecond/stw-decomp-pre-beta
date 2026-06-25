using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using Mirror.RemoteCalls;
using UnityEngine;

namespace Mirror
{
	// Token: 0x0200003D RID: 61
	[Token(Token = "0x2000035")]
	[DisallowMultipleComponent]
	[Attribute(Name = "DefaultExecutionOrder", RVA = "0x1E9E0", Offset = "0x1DDE0")]
	[Attribute(Name = "AddComponentMenu", RVA = "0x1E9E0", Offset = "0x1DDE0")]
	[Attribute(Name = "HelpURLAttribute", RVA = "0x1E9E0", Offset = "0x1DDE0")]
	public sealed class NetworkIdentity : MonoBehaviour
	{
		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000124 RID: 292 RVA: 0x00002508 File Offset: 0x00000708
		// (set) Token: 0x06000125 RID: 293 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000026")]
		public bool isClient
		{
			[Token(Token = "0x600010E")]
			[Address(RVA = "0x31F630", Offset = "0x31EA30", VA = "0x1031F630")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x600010F")]
			[Address(RVA = "0x31F9B0", Offset = "0x31EDB0", VA = "0x1031F9B0")]
			[CompilerGenerated]
			internal set
			{
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000126 RID: 294 RVA: 0x00002520 File Offset: 0x00000720
		// (set) Token: 0x06000127 RID: 295 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000027")]
		public bool isServer
		{
			[Token(Token = "0x6000110")]
			[Address(RVA = "0x640380", Offset = "0x63F780", VA = "0x10640380")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000111")]
			[Address(RVA = "0x6406F0", Offset = "0x63FAF0", VA = "0x106406F0")]
			[CompilerGenerated]
			internal set
			{
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000128 RID: 296 RVA: 0x00002538 File Offset: 0x00000738
		// (set) Token: 0x06000129 RID: 297 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000028")]
		public bool isLocalPlayer
		{
			[Token(Token = "0x6000112")]
			[Address(RVA = "0x640350", Offset = "0x63F750", VA = "0x10640350")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000113")]
			[Address(RVA = "0x6406D0", Offset = "0x63FAD0", VA = "0x106406D0")]
			[CompilerGenerated]
			internal set
			{
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x0600012A RID: 298 RVA: 0x00002550 File Offset: 0x00000750
		[Token(Token = "0x17000029")]
		public bool isServerOnly
		{
			[Token(Token = "0x6000114")]
			[Address(RVA = "0x640360", Offset = "0x63F760", VA = "0x10640360")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x0600012B RID: 299 RVA: 0x00002568 File Offset: 0x00000768
		[Token(Token = "0x1700002A")]
		public bool isClientOnly
		{
			[Token(Token = "0x6000115")]
			[Address(RVA = "0x640330", Offset = "0x63F730", VA = "0x10640330")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600012C RID: 300 RVA: 0x00002580 File Offset: 0x00000780
		// (set) Token: 0x0600012D RID: 301 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700002B")]
		public bool isOwned
		{
			[Token(Token = "0x6000116")]
			[Address(RVA = "0x640320", Offset = "0x63F720", VA = "0x10640320")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000117")]
			[Address(RVA = "0x6406E0", Offset = "0x63FAE0", VA = "0x106406E0")]
			[CompilerGenerated]
			internal set
			{
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600012E RID: 302 RVA: 0x00002598 File Offset: 0x00000798
		[Token(Token = "0x1700002C")]
		[Obsolete]
		public bool hasAuthority
		{
			[Token(Token = "0x6000118")]
			[Address(RVA = "0x640320", Offset = "0x63F720", VA = "0x10640320")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x0600012F RID: 303 RVA: 0x000025B0 File Offset: 0x000007B0
		// (set) Token: 0x06000130 RID: 304 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700002D")]
		public uint netId
		{
			[Token(Token = "0x6000119")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			[CompilerGenerated]
			get
			{
				return 0U;
			}
			[Token(Token = "0x600011A")]
			[Address(RVA = "0x2B00B0", Offset = "0x2AF4B0", VA = "0x102B00B0")]
			[CompilerGenerated]
			internal set
			{
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000131 RID: 305 RVA: 0x000025C8 File Offset: 0x000007C8
		// (set) Token: 0x06000132 RID: 306 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700002E")]
		public uint assetId
		{
			[Token(Token = "0x600011B")]
			[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270")]
			get
			{
				return 0U;
			}
			[Token(Token = "0x600011C")]
			[Address(RVA = "0x6405A0", Offset = "0x63F9A0", VA = "0x106405A0")]
			internal set
			{
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000133 RID: 307 RVA: 0x000020B2 File Offset: 0x000002B2
		// (set) Token: 0x06000134 RID: 308 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700002F")]
		public NetworkConnection connectionToServer
		{
			[Token(Token = "0x600011D")]
			[Address(RVA = "0x1F0220", Offset = "0x1EF620", VA = "0x101F0220")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x600011E")]
			[Address(RVA = "0x2C1E10", Offset = "0x2C1210", VA = "0x102C1E10")]
			[CompilerGenerated]
			internal set
			{
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000135 RID: 309 RVA: 0x000020B2 File Offset: 0x000002B2
		// (set) Token: 0x06000136 RID: 310 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000030")]
		public NetworkConnectionToClient connectionToClient
		{
			[Token(Token = "0x600011F")]
			[Address(RVA = "0x1CA1B0", Offset = "0x1C95B0", VA = "0x101CA1B0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000120")]
			[Address(RVA = "0x640640", Offset = "0x63FA40", VA = "0x10640640")]
			internal set
			{
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000137 RID: 311 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x17000031")]
		[Obsolete]
		public static Dictionary<uint, NetworkIdentity> spawned
		{
			[Token(Token = "0x6000121")]
			[Address(RVA = "0x640390", Offset = "0x63F790", VA = "0x10640390")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000138 RID: 312 RVA: 0x000020B2 File Offset: 0x000002B2
		// (set) Token: 0x06000139 RID: 313 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000032")]
		public NetworkBehaviour[] NetworkBehaviours
		{
			[Token(Token = "0x6000122")]
			[Address(RVA = "0x1EC130", Offset = "0x1EB530", VA = "0x101EC130")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x6000123")]
			[Address(RVA = "0x2799B0", Offset = "0x278DB0", VA = "0x102799B0")]
			[CompilerGenerated]
			private set
			{
			}
		}

		// Token: 0x0600013A RID: 314 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000124")]
		[Address(RVA = "0x63F490", Offset = "0x63E890", VA = "0x1063F490")]
		internal static void ResetClientStatics()
		{
		}

		// Token: 0x0600013B RID: 315 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000125")]
		[Address(RVA = "0x63F540", Offset = "0x63E940", VA = "0x1063F540")]
		internal static void ResetServerStatics()
		{
		}

		// Token: 0x0600013C RID: 316 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000126")]
		[Address(RVA = "0x63F590", Offset = "0x63E990", VA = "0x1063F590")]
		[RuntimeInitializeOnLoadMethod]
		internal static void ResetStatics()
		{
		}

		// Token: 0x0600013D RID: 317 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x6000127")]
		[Address(RVA = "0x63E080", Offset = "0x63D480", VA = "0x1063E080")]
		public static NetworkIdentity GetSceneIdentity(ulong id)
		{
			return null;
		}

		// Token: 0x0600013E RID: 318 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000128")]
		[Address(RVA = "0x63FFC0", Offset = "0x63F3C0", VA = "0x1063FFC0")]
		internal void SetClientOwner(NetworkConnectionToClient conn)
		{
		}

		// Token: 0x0600013F RID: 319 RVA: 0x000025E0 File Offset: 0x000007E0
		[Token(Token = "0x6000129")]
		[Address(RVA = "0x63E030", Offset = "0x63D430", VA = "0x1063E030")]
		internal static uint GetNextNetworkId()
		{
			return 0U;
		}

		// Token: 0x06000140 RID: 320 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600012A")]
		[Address(RVA = "0x63F4F0", Offset = "0x63E8F0", VA = "0x1063F4F0")]
		public static void ResetNextNetworkId()
		{
		}

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x06000141 RID: 321 RVA: 0x00002050 File Offset: 0x00000250
		// (remove) Token: 0x06000142 RID: 322 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x14000003")]
		public static event NetworkIdentity.ClientAuthorityCallback clientAuthorityCallback
		{
			[Token(Token = "0x600012B")]
			[Address(RVA = "0x640250", Offset = "0x63F650", VA = "0x10640250")]
			[CompilerGenerated]
			add
			{
			}
			[Token(Token = "0x600012C")]
			[Address(RVA = "0x6404D0", Offset = "0x63F8D0", VA = "0x106404D0")]
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000143 RID: 323 RVA: 0x000025F8 File Offset: 0x000007F8
		// (set) Token: 0x06000144 RID: 324 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000033")]
		public bool SpawnedFromInstantiate
		{
			[Token(Token = "0x600012D")]
			[Address(RVA = "0x640310", Offset = "0x63F710", VA = "0x10640310")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x600012E")]
			[Address(RVA = "0x640590", Offset = "0x63F990", VA = "0x10640590")]
			[CompilerGenerated]
			private set
			{
			}
		}

		// Token: 0x06000145 RID: 325 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600012F")]
		[Address(RVA = "0x63E4C0", Offset = "0x63D8C0", VA = "0x1063E4C0")]
		internal void InitializeNetworkBehaviours()
		{
		}

		// Token: 0x06000146 RID: 326 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000130")]
		[Address(RVA = "0x640060", Offset = "0x63F460", VA = "0x10640060")]
		private void ValidateComponents()
		{
		}

		// Token: 0x06000147 RID: 327 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000131")]
		[Address(RVA = "0x63D9C0", Offset = "0x63CDC0", VA = "0x1063D9C0")]
		internal void Awake()
		{
		}

		// Token: 0x06000148 RID: 328 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000132")]
		[Address(RVA = "0x63F290", Offset = "0x63E690", VA = "0x1063F290")]
		private void OnValidate()
		{
		}

		// Token: 0x06000149 RID: 329 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000133")]
		[Address(RVA = "0x63E5D0", Offset = "0x63D9D0", VA = "0x1063E5D0")]
		private void OnDestroy()
		{
		}

		// Token: 0x0600014A RID: 330 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000134")]
		[Address(RVA = "0x63EC00", Offset = "0x63E000", VA = "0x1063EC00")]
		internal void OnStartServer()
		{
		}

		// Token: 0x0600014B RID: 331 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000135")]
		[Address(RVA = "0x63F140", Offset = "0x63E540", VA = "0x1063F140")]
		internal void OnStopServer()
		{
		}

		// Token: 0x0600014C RID: 332 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000136")]
		[Address(RVA = "0x63E8E0", Offset = "0x63DCE0", VA = "0x1063E8E0")]
		internal void OnStartClient()
		{
		}

		// Token: 0x0600014D RID: 333 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000137")]
		[Address(RVA = "0x63EEA0", Offset = "0x63E2A0", VA = "0x1063EEA0")]
		internal void OnStopClient()
		{
		}

		// Token: 0x0600014E RID: 334 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000138")]
		[Address(RVA = "0x63EA30", Offset = "0x63DE30", VA = "0x1063EA30")]
		internal void OnStartLocalPlayer()
		{
		}

		// Token: 0x0600014F RID: 335 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000139")]
		[Address(RVA = "0x63EFF0", Offset = "0x63E3F0", VA = "0x1063EFF0")]
		internal void OnStopLocalPlayer()
		{
		}

		// Token: 0x06000150 RID: 336 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600013A")]
		[Address(RVA = "0x63E590", Offset = "0x63D990", VA = "0x1063E590")]
		internal void NotifyAuthority()
		{
		}

		// Token: 0x06000151 RID: 337 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600013B")]
		[Address(RVA = "0x63E790", Offset = "0x63DB90", VA = "0x1063E790")]
		internal void OnStartAuthority()
		{
		}

		// Token: 0x06000152 RID: 338 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600013C")]
		[Address(RVA = "0x63ED50", Offset = "0x63E150", VA = "0x1063ED50")]
		internal void OnStopAuthority()
		{
		}

		// Token: 0x06000153 RID: 339 RVA: 0x00002610 File Offset: 0x00000810
		[Token(Token = "0x600013D")]
		[Address(RVA = "0x63FE20", Offset = "0x63F220", VA = "0x1063FE20")]
		private ValueTuple<ulong, ulong> ServerDirtyMasks(bool initialState)
		{
			return default(ValueTuple<ulong, ulong>);
		}

		// Token: 0x06000154 RID: 340 RVA: 0x00002628 File Offset: 0x00000828
		[Token(Token = "0x600013E")]
		[Address(RVA = "0x63DDE0", Offset = "0x63D1E0", VA = "0x1063DDE0")]
		private ulong ClientDirtyMask()
		{
			return 0UL;
		}

		// Token: 0x06000155 RID: 341 RVA: 0x00002640 File Offset: 0x00000840
		[Token(Token = "0x600013F")]
		[Address(RVA = "0x63E560", Offset = "0x63D960", VA = "0x1063E560")]
		internal static bool IsDirty(ulong mask, int index)
		{
			return default(bool);
		}

		// Token: 0x06000156 RID: 342 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000140")]
		[Address(RVA = "0x63FA00", Offset = "0x63EE00", VA = "0x1063FA00")]
		internal void SerializeServer(bool initialState, NetworkWriter ownerWriter, NetworkWriter observersWriter)
		{
		}

		// Token: 0x06000157 RID: 343 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000141")]
		[Address(RVA = "0x63F890", Offset = "0x63EC90", VA = "0x1063F890")]
		internal void SerializeClient(NetworkWriter writer)
		{
		}

		// Token: 0x06000158 RID: 344 RVA: 0x00002658 File Offset: 0x00000858
		[Token(Token = "0x6000142")]
		[Address(RVA = "0x63DF50", Offset = "0x63D350", VA = "0x1063DF50")]
		internal bool DeserializeServer(NetworkReader reader)
		{
			return default(bool);
		}

		// Token: 0x06000159 RID: 345 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000143")]
		[Address(RVA = "0x63DE80", Offset = "0x63D280", VA = "0x1063DE80")]
		internal void DeserializeClient(NetworkReader reader, bool initialState)
		{
		}

		// Token: 0x0600015A RID: 346 RVA: 0x00002670 File Offset: 0x00000870
		[Token(Token = "0x6000144")]
		[Address(RVA = "0x63E0F0", Offset = "0x63D4F0", VA = "0x1063E0F0")]
		internal NetworkIdentitySerialization GetServerSerializationAtTick(int tick)
		{
			return default(NetworkIdentitySerialization);
		}

		// Token: 0x0600015B RID: 347 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000145")]
		[Address(RVA = "0x63E160", Offset = "0x63D560", VA = "0x1063E160")]
		internal void HandleRemoteCall(byte componentIndex, ushort functionHash, RemoteCallType remoteCallType, NetworkReader reader, [Optional] NetworkConnectionToClient senderConnection)
		{
		}

		// Token: 0x0600015C RID: 348 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000146")]
		[Address(RVA = "0x63D690", Offset = "0x63CA90", VA = "0x1063D690")]
		internal void AddObserver(NetworkConnectionToClient conn)
		{
		}

		// Token: 0x0600015D RID: 349 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000147")]
		[Address(RVA = "0x63F440", Offset = "0x63E840", VA = "0x1063F440")]
		internal void RemoveObserver(NetworkConnection conn)
		{
		}

		// Token: 0x0600015E RID: 350 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000148")]
		[Address(RVA = "0x63DC60", Offset = "0x63D060", VA = "0x1063DC60")]
		internal void ClearObservers()
		{
		}

		// Token: 0x0600015F RID: 351 RVA: 0x00002688 File Offset: 0x00000888
		[Token(Token = "0x6000149")]
		[Address(RVA = "0x63D7F0", Offset = "0x63CBF0", VA = "0x1063D7F0")]
		public bool AssignClientAuthority(NetworkConnectionToClient conn)
		{
			return default(bool);
		}

		// Token: 0x06000160 RID: 352 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600014A")]
		[Address(RVA = "0x63F2A0", Offset = "0x63E6A0", VA = "0x1063F2A0")]
		public void RemoveClientAuthority()
		{
		}

		// Token: 0x06000161 RID: 353 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600014B")]
		[Address(RVA = "0x63F680", Offset = "0x63EA80", VA = "0x1063F680")]
		internal void Reset()
		{
		}

		// Token: 0x06000162 RID: 354 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600014C")]
		[Address(RVA = "0x63DB10", Offset = "0x63CF10", VA = "0x1063DB10")]
		internal void ClearAllComponentsDirtyBits()
		{
		}

		// Token: 0x06000163 RID: 355 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600014D")]
		[Address(RVA = "0x63DB70", Offset = "0x63CF70", VA = "0x1063DB70")]
		internal void ClearDirtyComponentsDirtyBits()
		{
		}

		// Token: 0x06000164 RID: 356 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600014E")]
		[Address(RVA = "0x63F620", Offset = "0x63EA20", VA = "0x1063F620")]
		private void ResetSyncObjects()
		{
		}

		// Token: 0x06000165 RID: 357 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600014F")]
		[Address(RVA = "0x6401B0", Offset = "0x63F5B0", VA = "0x106401B0")]
		public NetworkIdentity()
		{
		}

		// Token: 0x06000166 RID: 358 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000150")]
		[Address(RVA = "0x640140", Offset = "0x63F540", VA = "0x10640140")]
		static NetworkIdentity()
		{
		}

		// Token: 0x0400009F RID: 159
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400008E")]
		[CompilerGenerated]
		private bool <isClient>k__BackingField;

		// Token: 0x040000A0 RID: 160
		[Cpp2IlInjected.FieldOffset(Offset = "0xD")]
		[Token(Token = "0x400008F")]
		[CompilerGenerated]
		private bool <isServer>k__BackingField;

		// Token: 0x040000A1 RID: 161
		[Cpp2IlInjected.FieldOffset(Offset = "0xE")]
		[Token(Token = "0x4000090")]
		[CompilerGenerated]
		private bool <isLocalPlayer>k__BackingField;

		// Token: 0x040000A2 RID: 162
		[Cpp2IlInjected.FieldOffset(Offset = "0xF")]
		[Token(Token = "0x4000091")]
		[CompilerGenerated]
		private bool <isOwned>k__BackingField;

		// Token: 0x040000A3 RID: 163
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000092")]
		public readonly Dictionary<int, NetworkConnectionToClient> observers;

		// Token: 0x040000A4 RID: 164
		[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000093")]
		[CompilerGenerated]
		private uint <netId>k__BackingField;

		// Token: 0x040000A5 RID: 165
		[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000094")]
		[HideInInspector]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x1EEF0", Offset = "0x1E2F0")]
		public ulong sceneId;

		// Token: 0x040000A6 RID: 166
		[Cpp2IlInjected.FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000095")]
		[SerializeField]
		private uint _assetId;

		// Token: 0x040000A7 RID: 167
		[Cpp2IlInjected.FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000096")]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x1F070", Offset = "0x1E470")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x1F070", Offset = "0x1E470")]
		public bool serverOnly;

		// Token: 0x040000A8 RID: 168
		[Cpp2IlInjected.FieldOffset(Offset = "0x25")]
		[Token(Token = "0x4000097")]
		internal bool destroyCalled;

		// Token: 0x040000A9 RID: 169
		[Cpp2IlInjected.FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000098")]
		[CompilerGenerated]
		private NetworkConnection <connectionToServer>k__BackingField;

		// Token: 0x040000AA RID: 170
		[Cpp2IlInjected.FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000099")]
		private NetworkConnectionToClient _connectionToClient;

		// Token: 0x040000AB RID: 171
		[Cpp2IlInjected.FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400009A")]
		[CompilerGenerated]
		private NetworkBehaviour[] <NetworkBehaviours>k__BackingField;

		// Token: 0x040000AC RID: 172
		[Token(Token = "0x400009B")]
		private const int MaxNetworkBehaviours = 64;

		// Token: 0x040000AD RID: 173
		[Cpp2IlInjected.FieldOffset(Offset = "0x34")]
		[Token(Token = "0x400009C")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x1F1F0", Offset = "0x1E5F0")]
		public Visibility visible;

		// Token: 0x040000AE RID: 174
		[Cpp2IlInjected.FieldOffset(Offset = "0x38")]
		[Token(Token = "0x400009D")]
		private NetworkIdentitySerialization lastSerialization;

		// Token: 0x040000AF RID: 175
		[Token(Token = "0x400009E")]
		private static readonly Dictionary<ulong, NetworkIdentity> sceneIds;

		// Token: 0x040000B0 RID: 176
		[Token(Token = "0x400009F")]
		private static uint nextNetworkId;

		// Token: 0x040000B1 RID: 177
		[Token(Token = "0x40000A0")]
		[CompilerGenerated]
		private static NetworkIdentity.ClientAuthorityCallback clientAuthorityCallback;

		// Token: 0x040000B2 RID: 178
		[Cpp2IlInjected.FieldOffset(Offset = "0x44")]
		[Token(Token = "0x40000A1")]
		[SerializeField]
		[HideInInspector]
		private bool hasSpawned;

		// Token: 0x040000B3 RID: 179
		[Cpp2IlInjected.FieldOffset(Offset = "0x45")]
		[Token(Token = "0x40000A2")]
		[CompilerGenerated]
		private bool <SpawnedFromInstantiate>k__BackingField;

		// Token: 0x040000B4 RID: 180
		[Cpp2IlInjected.FieldOffset(Offset = "0x46")]
		[Token(Token = "0x40000A3")]
		private bool clientStarted;

		// Token: 0x040000B5 RID: 181
		[Token(Token = "0x40000A4")]
		internal static NetworkIdentity previousLocalPlayer;

		// Token: 0x040000B6 RID: 182
		[Cpp2IlInjected.FieldOffset(Offset = "0x47")]
		[Token(Token = "0x40000A5")]
		private bool hadAuthority;

		// Token: 0x0200003E RID: 62
		// (Invoke) Token: 0x06000168 RID: 360
		[Token(Token = "0x2000075")]
		public delegate void ClientAuthorityCallback(NetworkConnectionToClient conn, NetworkIdentity identity, bool authorityState);
	}
}
