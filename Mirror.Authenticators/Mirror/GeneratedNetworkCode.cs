using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using Mirror.Authenticators;
using UnityEngine;

namespace Mirror
{
	// Token: 0x0200000B RID: 11
	[Token(Token = "0x200000B")]
	[StructLayout(3, CharSet = CharSet.Auto)]
	public static class GeneratedNetworkCode
	{
		// Token: 0x0600002A RID: 42 RVA: 0x00002088 File Offset: 0x00000288
		[Token(Token = "0x600002A")]
		[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0")]
		public static TimeSnapshotMessage TimeSnapshotMessage(NetworkReader reader)
		{
			return default(TimeSnapshotMessage);
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600002B")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public static void TimeSnapshotMessage(NetworkWriter writer, TimeSnapshotMessage value)
		{
		}

		// Token: 0x0600002C RID: 44 RVA: 0x000020A0 File Offset: 0x000002A0
		[Token(Token = "0x600002C")]
		[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0")]
		public static ReadyMessage ReadyMessage(NetworkReader reader)
		{
			return default(ReadyMessage);
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600002D")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public static void ReadyMessage(NetworkWriter writer, ReadyMessage value)
		{
		}

		// Token: 0x0600002E RID: 46 RVA: 0x000020B8 File Offset: 0x000002B8
		[Token(Token = "0x600002E")]
		[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0")]
		public static NotReadyMessage NotReadyMessage(NetworkReader reader)
		{
			return default(NotReadyMessage);
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600002F")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public static void NotReadyMessage(NetworkWriter writer, NotReadyMessage value)
		{
		}

		// Token: 0x06000030 RID: 48 RVA: 0x000020D0 File Offset: 0x000002D0
		[Token(Token = "0x6000030")]
		[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0")]
		public static AddPlayerMessage AddPlayerMessage(NetworkReader reader)
		{
			return default(AddPlayerMessage);
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000031")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public static void AddPlayerMessage(NetworkWriter writer, AddPlayerMessage value)
		{
		}

		// Token: 0x06000032 RID: 50 RVA: 0x000020E8 File Offset: 0x000002E8
		[Token(Token = "0x6000032")]
		[Address(RVA = "0x2F0F30", Offset = "0x2F0330", VA = "0x102F0F30")]
		public static SceneMessage SceneMessage(NetworkReader reader)
		{
			return default(SceneMessage);
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00002100 File Offset: 0x00000300
		[Token(Token = "0x6000033")]
		[Address(RVA = "0x2F0F80", Offset = "0x2F0380", VA = "0x102F0F80")]
		public static SceneOperation SceneOperation(NetworkReader reader)
		{
			return SceneOperation.Normal;
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000034")]
		[Address(RVA = "0x2F12C0", Offset = "0x2F06C0", VA = "0x102F12C0")]
		public static void SceneMessage(NetworkWriter writer, SceneMessage value)
		{
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000035")]
		[Address(RVA = "0x2F1300", Offset = "0x2F0700", VA = "0x102F1300")]
		public static void SceneOperation(NetworkWriter writer, SceneOperation value)
		{
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00002118 File Offset: 0x00000318
		[Token(Token = "0x6000036")]
		[Address(RVA = "0x2F0D90", Offset = "0x2F0190", VA = "0x102F0D90")]
		public static CommandMessage CommandMessage(NetworkReader reader)
		{
			return default(CommandMessage);
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000037")]
		[Address(RVA = "0x2F1150", Offset = "0x2F0550", VA = "0x102F1150")]
		public static void CommandMessage(NetworkWriter writer, CommandMessage value)
		{
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00002130 File Offset: 0x00000330
		[Token(Token = "0x6000038")]
		[Address(RVA = "0x2F0D90", Offset = "0x2F0190", VA = "0x102F0D90")]
		public static RpcMessage RpcMessage(NetworkReader reader)
		{
			return default(RpcMessage);
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000039")]
		[Address(RVA = "0x2F1150", Offset = "0x2F0550", VA = "0x102F1150")]
		public static void RpcMessage(NetworkWriter writer, RpcMessage value)
		{
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00002148 File Offset: 0x00000348
		[Token(Token = "0x600003A")]
		[Address(RVA = "0x2F0EF0", Offset = "0x2F02F0", VA = "0x102F0EF0")]
		public static RpcBufferMessage RpcBufferMessage(NetworkReader reader)
		{
			return default(RpcBufferMessage);
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600003B")]
		[Address(RVA = "0x2F1290", Offset = "0x2F0690", VA = "0x102F1290")]
		public static void RpcBufferMessage(NetworkWriter writer, RpcBufferMessage value)
		{
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00002160 File Offset: 0x00000360
		[Token(Token = "0x600003C")]
		[Address(RVA = "0x2F0F90", Offset = "0x2F0390", VA = "0x102F0F90")]
		public static SpawnMessage SpawnMessage(NetworkReader reader)
		{
			return default(SpawnMessage);
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600003D")]
		[Address(RVA = "0x2F1310", Offset = "0x2F0710", VA = "0x102F1310")]
		public static void SpawnMessage(NetworkWriter writer, SpawnMessage value)
		{
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00002178 File Offset: 0x00000378
		[Token(Token = "0x600003E")]
		[Address(RVA = "0x2F0D40", Offset = "0x2F0140", VA = "0x102F0D40")]
		public static ChangeOwnerMessage ChangeOwnerMessage(NetworkReader reader)
		{
			return default(ChangeOwnerMessage);
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600003F")]
		[Address(RVA = "0x2F1110", Offset = "0x2F0510", VA = "0x102F1110")]
		public static void ChangeOwnerMessage(NetworkWriter writer, ChangeOwnerMessage value)
		{
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00002190 File Offset: 0x00000390
		[Token(Token = "0x6000040")]
		[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0")]
		public static ObjectSpawnStartedMessage ObjectSpawnStartedMessage(NetworkReader reader)
		{
			return default(ObjectSpawnStartedMessage);
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000041")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public static void ObjectSpawnStartedMessage(NetworkWriter writer, ObjectSpawnStartedMessage value)
		{
		}

		// Token: 0x06000042 RID: 66 RVA: 0x000021A8 File Offset: 0x000003A8
		[Token(Token = "0x6000042")]
		[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0")]
		public static ObjectSpawnFinishedMessage ObjectSpawnFinishedMessage(NetworkReader reader)
		{
			return default(ObjectSpawnFinishedMessage);
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000043")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public static void ObjectSpawnFinishedMessage(NetworkWriter writer, ObjectSpawnFinishedMessage value)
		{
		}

		// Token: 0x06000044 RID: 68 RVA: 0x000021C0 File Offset: 0x000003C0
		[Token(Token = "0x6000044")]
		[Address(RVA = "0x2F0EE0", Offset = "0x2F02E0", VA = "0x102F0EE0")]
		public static ObjectDestroyMessage ObjectDestroyMessage(NetworkReader reader)
		{
			return default(ObjectDestroyMessage);
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000045")]
		[Address(RVA = "0x2F1280", Offset = "0x2F0680", VA = "0x102F1280")]
		public static void ObjectDestroyMessage(NetworkWriter writer, ObjectDestroyMessage value)
		{
		}

		// Token: 0x06000046 RID: 70 RVA: 0x000021D8 File Offset: 0x000003D8
		[Token(Token = "0x6000046")]
		[Address(RVA = "0x2F0EE0", Offset = "0x2F02E0", VA = "0x102F0EE0")]
		public static ObjectHideMessage ObjectHideMessage(NetworkReader reader)
		{
			return default(ObjectHideMessage);
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000047")]
		[Address(RVA = "0x2F1280", Offset = "0x2F0680", VA = "0x102F1280")]
		public static void ObjectHideMessage(NetworkWriter writer, ObjectHideMessage value)
		{
		}

		// Token: 0x06000048 RID: 72 RVA: 0x000021F0 File Offset: 0x000003F0
		[Token(Token = "0x6000048")]
		[Address(RVA = "0x2F0E40", Offset = "0x2F0240", VA = "0x102F0E40")]
		public static EntityStateMessage EntityStateMessage(NetworkReader reader)
		{
			return default(EntityStateMessage);
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000049")]
		[Address(RVA = "0x2F11E0", Offset = "0x2F05E0", VA = "0x102F11E0")]
		public static void EntityStateMessage(NetworkWriter writer, EntityStateMessage value)
		{
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00002208 File Offset: 0x00000408
		[Token(Token = "0x600004A")]
		[Address(RVA = "0x2F0E90", Offset = "0x2F0290", VA = "0x102F0E90")]
		public static NetworkPingMessage NetworkPingMessage(NetworkReader reader)
		{
			return default(NetworkPingMessage);
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600004B")]
		[Address(RVA = "0x2F1220", Offset = "0x2F0620", VA = "0x102F1220")]
		public static void NetworkPingMessage(NetworkWriter writer, NetworkPingMessage value)
		{
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00002220 File Offset: 0x00000420
		[Token(Token = "0x600004C")]
		[Address(RVA = "0x2F0EB0", Offset = "0x2F02B0", VA = "0x102F0EB0")]
		public static NetworkPongMessage NetworkPongMessage(NetworkReader reader)
		{
			return default(NetworkPongMessage);
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600004D")]
		[Address(RVA = "0x2F1240", Offset = "0x2F0640", VA = "0x102F1240")]
		public static void NetworkPongMessage(NetworkWriter writer, NetworkPongMessage value)
		{
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00002238 File Offset: 0x00000438
		[Token(Token = "0x600004E")]
		[Address(RVA = "0xFE8D60", Offset = "0xFE8160", VA = "0x10FE8D60")]
		public static BasicAuthenticator.AuthRequestMessage BasicAuthenticator/AuthRequestMessage(NetworkReader reader)
		{
			return default(BasicAuthenticator.AuthRequestMessage);
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600004F")]
		[Address(RVA = "0xFE8DE0", Offset = "0xFE81E0", VA = "0x10FE8DE0")]
		public static void BasicAuthenticator/AuthRequestMessage(NetworkWriter writer, BasicAuthenticator.AuthRequestMessage value)
		{
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00002250 File Offset: 0x00000450
		[Token(Token = "0x6000050")]
		[Address(RVA = "0xFE8D90", Offset = "0xFE8190", VA = "0x10FE8D90")]
		public static BasicAuthenticator.AuthResponseMessage BasicAuthenticator/AuthResponseMessage(NetworkReader reader)
		{
			return default(BasicAuthenticator.AuthResponseMessage);
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000051")]
		[Address(RVA = "0xFE8E10", Offset = "0xFE8210", VA = "0x10FE8E10")]
		public static void BasicAuthenticator/AuthResponseMessage(NetworkWriter writer, BasicAuthenticator.AuthResponseMessage value)
		{
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00002268 File Offset: 0x00000468
		[Token(Token = "0x6000052")]
		[Address(RVA = "0xFE8DD0", Offset = "0xFE81D0", VA = "0x10FE8DD0")]
		public static DeviceAuthenticator.AuthRequestMessage DeviceAuthenticator/AuthRequestMessage(NetworkReader reader)
		{
			return default(DeviceAuthenticator.AuthRequestMessage);
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000053")]
		[Address(RVA = "0xFE8E40", Offset = "0xFE8240", VA = "0x10FE8E40")]
		public static void DeviceAuthenticator/AuthRequestMessage(NetworkWriter writer, DeviceAuthenticator.AuthRequestMessage value)
		{
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00002280 File Offset: 0x00000480
		[Token(Token = "0x6000054")]
		[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0")]
		public static DeviceAuthenticator.AuthResponseMessage DeviceAuthenticator/AuthResponseMessage(NetworkReader reader)
		{
			return default(DeviceAuthenticator.AuthResponseMessage);
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000055")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public static void DeviceAuthenticator/AuthResponseMessage(NetworkWriter writer, DeviceAuthenticator.AuthResponseMessage value)
		{
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000056")]
		[Address(RVA = "0xFE6FA0", Offset = "0xFE63A0", VA = "0x10FE6FA0")]
		[RuntimeInitializeOnLoadMethod]
		public static void InitReadWriters()
		{
		}
	}
}
