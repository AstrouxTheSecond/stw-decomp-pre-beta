using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;

namespace Mirror
{
	// Token: 0x0200002B RID: 43
	[Token(Token = "0x200002B")]
	[Attribute(Name = "AddComponentMenu", RVA = "0x1CBA0", Offset = "0x1BFA0")]
	[RequireComponent(typeof(NetworkIdentity))]
	[Attribute(Name = "HelpURLAttribute", RVA = "0x1CBA0", Offset = "0x1BFA0")]
	public abstract class NetworkBehaviour : MonoBehaviour
	{
		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000040 RID: 64 RVA: 0x000020E8 File Offset: 0x000002E8
		[Token(Token = "0x17000004")]
		public bool isServer
		{
			[Token(Token = "0x6000040")]
			[Address(RVA = "0x632840", Offset = "0x631C40", VA = "0x10632840")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000041 RID: 65 RVA: 0x00002100 File Offset: 0x00000300
		[Token(Token = "0x17000005")]
		public bool isClient
		{
			[Token(Token = "0x6000041")]
			[Address(RVA = "0x6327D0", Offset = "0x631BD0", VA = "0x106327D0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000042 RID: 66 RVA: 0x00002118 File Offset: 0x00000318
		[Token(Token = "0x17000006")]
		public bool isLocalPlayer
		{
			[Token(Token = "0x6000042")]
			[Address(RVA = "0x6327F0", Offset = "0x631BF0", VA = "0x106327F0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000043 RID: 67 RVA: 0x00002130 File Offset: 0x00000330
		[Token(Token = "0x17000007")]
		public bool isServerOnly
		{
			[Token(Token = "0x6000043")]
			[Address(RVA = "0x632810", Offset = "0x631C10", VA = "0x10632810")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000044 RID: 68 RVA: 0x00002148 File Offset: 0x00000348
		[Token(Token = "0x17000008")]
		public bool isClientOnly
		{
			[Token(Token = "0x6000044")]
			[Address(RVA = "0x6327A0", Offset = "0x631BA0", VA = "0x106327A0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000045 RID: 69 RVA: 0x00002160 File Offset: 0x00000360
		[Token(Token = "0x17000009")]
		public bool isOwned
		{
			[Token(Token = "0x6000045")]
			[Address(RVA = "0x632780", Offset = "0x631B80", VA = "0x10632780")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000046 RID: 70 RVA: 0x00002178 File Offset: 0x00000378
		[Token(Token = "0x1700000A")]
		[Obsolete]
		public bool hasAuthority
		{
			[Token(Token = "0x6000046")]
			[Address(RVA = "0x632780", Offset = "0x631B80", VA = "0x10632780")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000047 RID: 71 RVA: 0x00002190 File Offset: 0x00000390
		[Token(Token = "0x1700000B")]
		public bool authority
		{
			[Token(Token = "0x6000047")]
			[Address(RVA = "0x632710", Offset = "0x631B10", VA = "0x10632710")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000048 RID: 72 RVA: 0x000021A8 File Offset: 0x000003A8
		[Token(Token = "0x1700000C")]
		public uint netId
		{
			[Token(Token = "0x6000048")]
			[Address(RVA = "0x632860", Offset = "0x631C60", VA = "0x10632860")]
			get
			{
				return 0U;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000049 RID: 73 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x1700000D")]
		public NetworkConnection connectionToServer
		{
			[Token(Token = "0x6000049")]
			[Address(RVA = "0x632760", Offset = "0x631B60", VA = "0x10632760")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600004A RID: 74 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x1700000E")]
		public NetworkConnectionToClient connectionToClient
		{
			[Token(Token = "0x600004A")]
			[Address(RVA = "0x632740", Offset = "0x631B40", VA = "0x10632740")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600004B RID: 75 RVA: 0x000021C0 File Offset: 0x000003C0
		[Token(Token = "0x600004B")]
		[Address(RVA = "0x630470", Offset = "0x62F870", VA = "0x10630470")]
		internal bool HasSyncObjects()
		{
			return default(bool);
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600004C RID: 76 RVA: 0x000020B2 File Offset: 0x000002B2
		// (set) Token: 0x0600004D RID: 77 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700000F")]
		public NetworkIdentity netIdentity
		{
			[Token(Token = "0x600004C")]
			[Address(RVA = "0x1A90D0", Offset = "0x1A84D0", VA = "0x101A90D0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x600004D")]
			[Address(RVA = "0x1A9160", Offset = "0x1A8560", VA = "0x101A9160")]
			[CompilerGenerated]
			internal set
			{
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600004E RID: 78 RVA: 0x000021D8 File Offset: 0x000003D8
		// (set) Token: 0x0600004F RID: 79 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000010")]
		public byte ComponentIndex
		{
			[Token(Token = "0x600004E")]
			[Address(RVA = "0x5FDE20", Offset = "0x5FD220", VA = "0x105FDE20")]
			[CompilerGenerated]
			get
			{
				return 0;
			}
			[Token(Token = "0x600004F")]
			[Address(RVA = "0x632880", Offset = "0x631C80", VA = "0x10632880")]
			[CompilerGenerated]
			internal set
			{
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000050 RID: 80 RVA: 0x000021F0 File Offset: 0x000003F0
		// (set) Token: 0x06000051 RID: 81 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000011")]
		private protected ulong syncVarDirtyBits
		{
			[Token(Token = "0x6000050")]
			[Address(RVA = "0x1F1F40", Offset = "0x1F1340", VA = "0x101F1F40")]
			[CompilerGenerated]
			protected get
			{
				return 0UL;
			}
			[Token(Token = "0x6000051")]
			[Address(RVA = "0x2F6A90", Offset = "0x2F5E90", VA = "0x102F6A90")]
			[CompilerGenerated]
			private set
			{
			}
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00002208 File Offset: 0x00000408
		[Token(Token = "0x6000052")]
		[Address(RVA = "0x6303B0", Offset = "0x62F7B0", VA = "0x106303B0")]
		protected bool GetSyncVarHookGuard(ulong dirtyBit)
		{
			return default(bool);
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000053")]
		[Address(RVA = "0x6323F0", Offset = "0x6317F0", VA = "0x106323F0")]
		protected void SetSyncVarHookGuard(ulong dirtyBit, bool value)
		{
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000054")]
		[Address(RVA = "0x6322A0", Offset = "0x6316A0", VA = "0x106322A0")]
		private void SetSyncObjectDirtyBit(ulong dirtyBit)
		{
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000055")]
		[Address(RVA = "0x6322C0", Offset = "0x6316C0", VA = "0x106322C0")]
		public void SetSyncVarDirtyBit(ulong dirtyBit)
		{
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000056")]
		[Address(RVA = "0x632280", Offset = "0x631680", VA = "0x10632280")]
		public void SetDirty()
		{
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00002220 File Offset: 0x00000420
		[Token(Token = "0x6000057")]
		[Address(RVA = "0x6305F0", Offset = "0x62F9F0", VA = "0x106305F0")]
		public bool IsDirty()
		{
			return default(bool);
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000058")]
		[Address(RVA = "0x62F280", Offset = "0x62E680", VA = "0x1062F280")]
		public void ClearAllDirtyBits()
		{
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000059")]
		[Address(RVA = "0x6304B0", Offset = "0x62F8B0", VA = "0x106304B0")]
		protected void InitSyncObject(SyncObject syncObject)
		{
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600005A")]
		[Address(RVA = "0x6308C0", Offset = "0x62FCC0", VA = "0x106308C0")]
		protected void SendCommandInternal(string functionFullName, NetworkWriter writer, int channelId, bool requiresAuthority = true)
		{
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600005B")]
		[Address(RVA = "0x631130", Offset = "0x630530", VA = "0x10631130")]
		protected void SendRPCInternal(string functionFullName, NetworkWriter writer, int channelId, bool includeOwner)
		{
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600005C")]
		[Address(RVA = "0x631560", Offset = "0x630960", VA = "0x10631560")]
		protected void SendTargetRPCInternal(NetworkConnection conn, string functionFullName, NetworkWriter writer, int channelId)
		{
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600005D")]
		[Address(RVA = "0x5A28A0", Offset = "0x5A1CA0", VA = "0x105A28A0")]
		public void GeneratedSyncVarSetter<T>(T value, ref T field, ulong dirtyBit, Action<T, T> OnChanged)
		{
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600005E")]
		[Address(RVA = "0x62FDF0", Offset = "0x62F1F0", VA = "0x1062FDF0")]
		public void GeneratedSyncVarSetter_GameObject(GameObject value, ref GameObject field, ulong dirtyBit, Action<GameObject, GameObject> OnChanged, ref uint netIdField)
		{
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600005F")]
		[Address(RVA = "0x630080", Offset = "0x62F480", VA = "0x10630080")]
		public void GeneratedSyncVarSetter_NetworkIdentity(NetworkIdentity value, ref NetworkIdentity field, ulong dirtyBit, Action<NetworkIdentity, NetworkIdentity> OnChanged, ref uint netIdField)
		{
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000060")]
		[Address(RVA = "0x5A26B0", Offset = "0x5A1AB0", VA = "0x105A26B0")]
		public void GeneratedSyncVarSetter_NetworkBehaviour<T>(T value, ref T field, ulong dirtyBit, Action<T, T> OnChanged, ref NetworkBehaviourSyncVar netIdField) where T : NetworkBehaviour
		{
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00002238 File Offset: 0x00000438
		[Token(Token = "0x6000061")]
		[Address(RVA = "0x632520", Offset = "0x631920", VA = "0x10632520")]
		[Attribute(Name = "EditorBrowsableAttribute", RVA = "0x4460", Offset = "0x3860")]
		public static bool SyncVarGameObjectEqual(GameObject newGameObject, uint netIdField)
		{
			return default(bool);
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000062")]
		[Address(RVA = "0x6322E0", Offset = "0x6316E0", VA = "0x106322E0")]
		protected void SetSyncVarGameObject(GameObject newGameObject, ref GameObject gameObjectField, ulong dirtyBit, ref uint netIdField)
		{
		}

		// Token: 0x06000063 RID: 99 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x6000063")]
		[Address(RVA = "0x6302C0", Offset = "0x62F6C0", VA = "0x106302C0")]
		protected GameObject GetSyncVarGameObject(uint netId, ref GameObject gameObjectField)
		{
			return null;
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00002250 File Offset: 0x00000450
		[Token(Token = "0x6000064")]
		[Address(RVA = "0x632600", Offset = "0x631A00", VA = "0x10632600")]
		[Attribute(Name = "EditorBrowsableAttribute", RVA = "0x4460", Offset = "0x3860")]
		public static bool SyncVarNetworkIdentityEqual(NetworkIdentity newIdentity, uint netIdField)
		{
			return default(bool);
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000065")]
		[Address(RVA = "0x5A2500", Offset = "0x5A1900", VA = "0x105A2500")]
		public void GeneratedSyncVarDeserialize<T>(ref T field, Action<T, T> OnChanged, T value)
		{
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000066")]
		[Address(RVA = "0x62FBA0", Offset = "0x62EFA0", VA = "0x1062FBA0")]
		public void GeneratedSyncVarDeserialize_GameObject(ref GameObject field, Action<GameObject, GameObject> OnChanged, NetworkReader reader, ref uint netIdField)
		{
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000067")]
		[Address(RVA = "0x62FD00", Offset = "0x62F100", VA = "0x1062FD00")]
		public void GeneratedSyncVarDeserialize_NetworkIdentity(ref NetworkIdentity field, Action<NetworkIdentity, NetworkIdentity> OnChanged, NetworkReader reader, ref uint netIdField)
		{
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000068")]
		[Address(RVA = "0x5A2400", Offset = "0x5A1800", VA = "0x105A2400")]
		public void GeneratedSyncVarDeserialize_NetworkBehaviour<T>(ref T field, Action<T, T> OnChanged, NetworkReader reader, ref NetworkBehaviourSyncVar netIdField) where T : NetworkBehaviour
		{
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000069")]
		[Address(RVA = "0x632430", Offset = "0x631830", VA = "0x10632430")]
		protected void SetSyncVarNetworkIdentity(NetworkIdentity newIdentity, ref NetworkIdentity identityField, ulong dirtyBit, ref uint netIdField)
		{
		}

		// Token: 0x0600006A RID: 106 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x600006A")]
		[Address(RVA = "0x6303E0", Offset = "0x62F7E0", VA = "0x106303E0")]
		protected NetworkIdentity GetSyncVarNetworkIdentity(uint netId, ref NetworkIdentity identityField)
		{
			return null;
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00002268 File Offset: 0x00000468
		[Token(Token = "0x600006B")]
		[Address(RVA = "0xB81D50", Offset = "0xB81150", VA = "0x10B81D50")]
		protected static bool SyncVarNetworkBehaviourEqual<T>(T newBehaviour, NetworkBehaviourSyncVar syncField) where T : NetworkBehaviour
		{
			return default(bool);
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600006C")]
		[Address(RVA = "0x5A2F20", Offset = "0x5A2320", VA = "0x105A2F20")]
		protected void SetSyncVarNetworkBehaviour<T>(T newBehaviour, ref T behaviourField, ulong dirtyBit, ref NetworkBehaviourSyncVar syncField) where T : NetworkBehaviour
		{
		}

		// Token: 0x0600006D RID: 109 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x600006D")]
		[Address(RVA = "0x271910", Offset = "0x270D10", VA = "0x10271910")]
		protected T GetSyncVarNetworkBehaviour<T>(NetworkBehaviourSyncVar syncNetBehaviour, ref T behaviourField) where T : NetworkBehaviour
		{
			return null;
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00002280 File Offset: 0x00000480
		[Token(Token = "0x600006E")]
		[Address(RVA = "0xB81C40", Offset = "0xB81040", VA = "0x10B81C40")]
		protected static bool SyncVarEqual<T>(T value, ref T fieldValue)
		{
			return default(bool);
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600006F")]
		[Address(RVA = "0x5A3050", Offset = "0x5A2450", VA = "0x105A3050")]
		protected void SetSyncVar<T>(T value, ref T fieldValue, ulong dirtyBit)
		{
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000070")]
		[Address(RVA = "0x630750", Offset = "0x62FB50", VA = "0x10630750", Slot = "4")]
		public virtual void OnSerialize(NetworkWriter writer, bool initialState)
		{
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000071")]
		[Address(RVA = "0x630710", Offset = "0x62FB10", VA = "0x10630710", Slot = "5")]
		public virtual void OnDeserialize(NetworkReader reader, bool initialState)
		{
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000072")]
		[Address(RVA = "0x631FC0", Offset = "0x6313C0", VA = "0x10631FC0")]
		private void SerializeSyncObjects(NetworkWriter writer, bool initialState)
		{
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000073")]
		[Address(RVA = "0x62F4C0", Offset = "0x62E8C0", VA = "0x1062F4C0")]
		private void DeserializeSyncObjects(NetworkReader reader, bool initialState)
		{
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000074")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "6")]
		protected virtual void SerializeSyncVars(NetworkWriter writer, bool initialState)
		{
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000075")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "7")]
		protected virtual void DeserializeSyncVars(NetworkReader reader, bool initialState)
		{
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000076")]
		[Address(RVA = "0x631E60", Offset = "0x631260", VA = "0x10631E60")]
		public void SerializeObjectsAll(NetworkWriter writer)
		{
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000077")]
		[Address(RVA = "0x631EF0", Offset = "0x6312F0", VA = "0x10631EF0")]
		public void SerializeObjectsDelta(NetworkWriter writer)
		{
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000078")]
		[Address(RVA = "0x62F360", Offset = "0x62E760", VA = "0x1062F360")]
		internal void DeserializeObjectsAll(NetworkReader reader)
		{
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000079")]
		[Address(RVA = "0x62F3F0", Offset = "0x62E7F0", VA = "0x1062F3F0")]
		internal void DeserializeObjectsDelta(NetworkReader reader)
		{
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600007A")]
		[Address(RVA = "0x631FF0", Offset = "0x6313F0", VA = "0x10631FF0")]
		internal void Serialize(NetworkWriter writer, bool initialState)
		{
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00002298 File Offset: 0x00000498
		[Token(Token = "0x600007B")]
		[Address(RVA = "0x62FB80", Offset = "0x62EF80", VA = "0x1062FB80")]
		internal static int ErrorCorrection(int size, byte safety)
		{
			return 0;
		}

		// Token: 0x0600007C RID: 124 RVA: 0x000022B0 File Offset: 0x000004B0
		[Token(Token = "0x600007C")]
		[Address(RVA = "0x62F4F0", Offset = "0x62E8F0", VA = "0x1062F4F0")]
		internal bool Deserialize(NetworkReader reader, bool initialState)
		{
			return default(bool);
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600007D")]
		[Address(RVA = "0x630790", Offset = "0x62FB90", VA = "0x10630790")]
		internal void ResetSyncObjects()
		{
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600007E")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "8")]
		public virtual void OnStartServer()
		{
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600007F")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "9")]
		public virtual void OnStopServer()
		{
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000080")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "10")]
		public virtual void OnStartClient()
		{
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000081")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "11")]
		public virtual void OnStopClient()
		{
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000082")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "12")]
		public virtual void OnStartLocalPlayer()
		{
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000083")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "13")]
		public virtual void OnStopLocalPlayer()
		{
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000084")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "14")]
		public virtual void OnStartAuthority()
		{
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000085")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "15")]
		public virtual void OnStopAuthority()
		{
		}

		// Token: 0x06000086 RID: 134 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000086")]
		[Address(RVA = "0x6326B0", Offset = "0x631AB0", VA = "0x106326B0")]
		protected NetworkBehaviour()
		{
		}

		// Token: 0x0400003E RID: 62
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400003E")]
		[HideInInspector]
		[Attribute(Name = "TooltipAttribute", RVA = "0x1CDC0", Offset = "0x1C1C0")]
		public SyncDirection syncDirection;

		// Token: 0x0400003F RID: 63
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400003F")]
		[HideInInspector]
		[Attribute(Name = "TooltipAttribute", RVA = "0x1CEF0", Offset = "0x1C2F0")]
		public SyncMode syncMode;

		// Token: 0x04000040 RID: 64
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000040")]
		[HideInInspector]
		[Attribute(Name = "TooltipAttribute", RVA = "0x1CF90", Offset = "0x1C390")]
		[Attribute(Name = "RangeAttribute", RVA = "0x1CF90", Offset = "0x1C390")]
		public float syncInterval;

		// Token: 0x04000041 RID: 65
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000041")]
		internal double lastSyncTime;

		// Token: 0x04000042 RID: 66
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000042")]
		protected readonly List<SyncObject> syncObjects;

		// Token: 0x04000043 RID: 67
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000043")]
		[CompilerGenerated]
		private NetworkIdentity <netIdentity>k__BackingField;

		// Token: 0x04000044 RID: 68
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000044")]
		[CompilerGenerated]
		private byte <ComponentIndex>k__BackingField;

		// Token: 0x04000045 RID: 69
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000045")]
		[CompilerGenerated]
		private ulong <syncVarDirtyBits>k__BackingField;

		// Token: 0x04000046 RID: 70
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000046")]
		internal ulong syncObjectDirtyBits;

		// Token: 0x04000047 RID: 71
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000047")]
		private ulong syncVarHookGuard;

		// Token: 0x0200002C RID: 44
		[Token(Token = "0x200006D")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass49_0
		{
			// Token: 0x06000087 RID: 135 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60003CC")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass49_0()
			{
			}

			// Token: 0x06000088 RID: 136 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60003CD")]
			[Address(RVA = "0x6458E0", Offset = "0x644CE0", VA = "0x106458E0")]
			internal void <InitSyncObject>b__0()
			{
			}

			// Token: 0x06000089 RID: 137 RVA: 0x000022C8 File Offset: 0x000004C8
			[Token(Token = "0x60003CE")]
			[Address(RVA = "0x645900", Offset = "0x644D00", VA = "0x10645900")]
			internal bool <InitSyncObject>b__1()
			{
				return default(bool);
			}

			// Token: 0x0600008A RID: 138 RVA: 0x000022E0 File Offset: 0x000004E0
			[Token(Token = "0x60003CF")]
			[Address(RVA = "0x645980", Offset = "0x644D80", VA = "0x10645980")]
			internal bool <InitSyncObject>b__2()
			{
				return default(bool);
			}

			// Token: 0x04000048 RID: 72
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000140")]
			public NetworkBehaviour <>4__this;

			// Token: 0x04000049 RID: 73
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000141")]
			public ulong nthBit;
		}
	}
}
