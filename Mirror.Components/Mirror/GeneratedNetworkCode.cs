using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using Mirror.Discovery;
using UnityEngine;

namespace Mirror
{
	// Token: 0x0200002D RID: 45
	[Token(Token = "0x200002D")]
	[StructLayout(3, CharSet = CharSet.Auto)]
	public static class GeneratedNetworkCode
	{
		// Token: 0x060001D4 RID: 468 RVA: 0x00002580 File Offset: 0x00000780
		[Token(Token = "0x60001D4")]
		[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0")]
		public static TimeSnapshotMessage TimeSnapshotMessage(NetworkReader reader)
		{
			return default(TimeSnapshotMessage);
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001D5")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public static void TimeSnapshotMessage(NetworkWriter writer, TimeSnapshotMessage value)
		{
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x00002598 File Offset: 0x00000798
		[Token(Token = "0x60001D6")]
		[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0")]
		public static ReadyMessage ReadyMessage(NetworkReader reader)
		{
			return default(ReadyMessage);
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001D7")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public static void ReadyMessage(NetworkWriter writer, ReadyMessage value)
		{
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x000025B0 File Offset: 0x000007B0
		[Token(Token = "0x60001D8")]
		[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0")]
		public static NotReadyMessage NotReadyMessage(NetworkReader reader)
		{
			return default(NotReadyMessage);
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001D9")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public static void NotReadyMessage(NetworkWriter writer, NotReadyMessage value)
		{
		}

		// Token: 0x060001DA RID: 474 RVA: 0x000025C8 File Offset: 0x000007C8
		[Token(Token = "0x60001DA")]
		[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0")]
		public static AddPlayerMessage AddPlayerMessage(NetworkReader reader)
		{
			return default(AddPlayerMessage);
		}

		// Token: 0x060001DB RID: 475 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001DB")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public static void AddPlayerMessage(NetworkWriter writer, AddPlayerMessage value)
		{
		}

		// Token: 0x060001DC RID: 476 RVA: 0x000025E0 File Offset: 0x000007E0
		[Token(Token = "0x60001DC")]
		[Address(RVA = "0x2F0F30", Offset = "0x2F0330", VA = "0x102F0F30")]
		public static SceneMessage SceneMessage(NetworkReader reader)
		{
			return default(SceneMessage);
		}

		// Token: 0x060001DD RID: 477 RVA: 0x000025F8 File Offset: 0x000007F8
		[Token(Token = "0x60001DD")]
		[Address(RVA = "0x2F0F80", Offset = "0x2F0380", VA = "0x102F0F80")]
		public static SceneOperation SceneOperation(NetworkReader reader)
		{
			return SceneOperation.Normal;
		}

		// Token: 0x060001DE RID: 478 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001DE")]
		[Address(RVA = "0x2F12C0", Offset = "0x2F06C0", VA = "0x102F12C0")]
		public static void SceneMessage(NetworkWriter writer, SceneMessage value)
		{
		}

		// Token: 0x060001DF RID: 479 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001DF")]
		[Address(RVA = "0x2F1300", Offset = "0x2F0700", VA = "0x102F1300")]
		public static void SceneOperation(NetworkWriter writer, SceneOperation value)
		{
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x00002610 File Offset: 0x00000810
		[Token(Token = "0x60001E0")]
		[Address(RVA = "0x2F0D90", Offset = "0x2F0190", VA = "0x102F0D90")]
		public static CommandMessage CommandMessage(NetworkReader reader)
		{
			return default(CommandMessage);
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001E1")]
		[Address(RVA = "0x2F1150", Offset = "0x2F0550", VA = "0x102F1150")]
		public static void CommandMessage(NetworkWriter writer, CommandMessage value)
		{
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x00002628 File Offset: 0x00000828
		[Token(Token = "0x60001E2")]
		[Address(RVA = "0x2F0D90", Offset = "0x2F0190", VA = "0x102F0D90")]
		public static RpcMessage RpcMessage(NetworkReader reader)
		{
			return default(RpcMessage);
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001E3")]
		[Address(RVA = "0x2F1150", Offset = "0x2F0550", VA = "0x102F1150")]
		public static void RpcMessage(NetworkWriter writer, RpcMessage value)
		{
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x00002640 File Offset: 0x00000840
		[Token(Token = "0x60001E4")]
		[Address(RVA = "0x2F0EF0", Offset = "0x2F02F0", VA = "0x102F0EF0")]
		public static RpcBufferMessage RpcBufferMessage(NetworkReader reader)
		{
			return default(RpcBufferMessage);
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001E5")]
		[Address(RVA = "0x2F1290", Offset = "0x2F0690", VA = "0x102F1290")]
		public static void RpcBufferMessage(NetworkWriter writer, RpcBufferMessage value)
		{
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x00002658 File Offset: 0x00000858
		[Token(Token = "0x60001E6")]
		[Address(RVA = "0x2F0F90", Offset = "0x2F0390", VA = "0x102F0F90")]
		public static SpawnMessage SpawnMessage(NetworkReader reader)
		{
			return default(SpawnMessage);
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001E7")]
		[Address(RVA = "0x2F1310", Offset = "0x2F0710", VA = "0x102F1310")]
		public static void SpawnMessage(NetworkWriter writer, SpawnMessage value)
		{
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x00002670 File Offset: 0x00000870
		[Token(Token = "0x60001E8")]
		[Address(RVA = "0x2F0D40", Offset = "0x2F0140", VA = "0x102F0D40")]
		public static ChangeOwnerMessage ChangeOwnerMessage(NetworkReader reader)
		{
			return default(ChangeOwnerMessage);
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001E9")]
		[Address(RVA = "0x2F1110", Offset = "0x2F0510", VA = "0x102F1110")]
		public static void ChangeOwnerMessage(NetworkWriter writer, ChangeOwnerMessage value)
		{
		}

		// Token: 0x060001EA RID: 490 RVA: 0x00002688 File Offset: 0x00000888
		[Token(Token = "0x60001EA")]
		[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0")]
		public static ObjectSpawnStartedMessage ObjectSpawnStartedMessage(NetworkReader reader)
		{
			return default(ObjectSpawnStartedMessage);
		}

		// Token: 0x060001EB RID: 491 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001EB")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public static void ObjectSpawnStartedMessage(NetworkWriter writer, ObjectSpawnStartedMessage value)
		{
		}

		// Token: 0x060001EC RID: 492 RVA: 0x000026A0 File Offset: 0x000008A0
		[Token(Token = "0x60001EC")]
		[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0")]
		public static ObjectSpawnFinishedMessage ObjectSpawnFinishedMessage(NetworkReader reader)
		{
			return default(ObjectSpawnFinishedMessage);
		}

		// Token: 0x060001ED RID: 493 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001ED")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public static void ObjectSpawnFinishedMessage(NetworkWriter writer, ObjectSpawnFinishedMessage value)
		{
		}

		// Token: 0x060001EE RID: 494 RVA: 0x000026B8 File Offset: 0x000008B8
		[Token(Token = "0x60001EE")]
		[Address(RVA = "0x2F0EE0", Offset = "0x2F02E0", VA = "0x102F0EE0")]
		public static ObjectDestroyMessage ObjectDestroyMessage(NetworkReader reader)
		{
			return default(ObjectDestroyMessage);
		}

		// Token: 0x060001EF RID: 495 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001EF")]
		[Address(RVA = "0x2F1280", Offset = "0x2F0680", VA = "0x102F1280")]
		public static void ObjectDestroyMessage(NetworkWriter writer, ObjectDestroyMessage value)
		{
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x000026D0 File Offset: 0x000008D0
		[Token(Token = "0x60001F0")]
		[Address(RVA = "0x2F0EE0", Offset = "0x2F02E0", VA = "0x102F0EE0")]
		public static ObjectHideMessage ObjectHideMessage(NetworkReader reader)
		{
			return default(ObjectHideMessage);
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001F1")]
		[Address(RVA = "0x2F1280", Offset = "0x2F0680", VA = "0x102F1280")]
		public static void ObjectHideMessage(NetworkWriter writer, ObjectHideMessage value)
		{
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x000026E8 File Offset: 0x000008E8
		[Token(Token = "0x60001F2")]
		[Address(RVA = "0x2F0E40", Offset = "0x2F0240", VA = "0x102F0E40")]
		public static EntityStateMessage EntityStateMessage(NetworkReader reader)
		{
			return default(EntityStateMessage);
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001F3")]
		[Address(RVA = "0x2F11E0", Offset = "0x2F05E0", VA = "0x102F11E0")]
		public static void EntityStateMessage(NetworkWriter writer, EntityStateMessage value)
		{
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x00002700 File Offset: 0x00000900
		[Token(Token = "0x60001F4")]
		[Address(RVA = "0x2F0E90", Offset = "0x2F0290", VA = "0x102F0E90")]
		public static NetworkPingMessage NetworkPingMessage(NetworkReader reader)
		{
			return default(NetworkPingMessage);
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001F5")]
		[Address(RVA = "0x2F1220", Offset = "0x2F0620", VA = "0x102F1220")]
		public static void NetworkPingMessage(NetworkWriter writer, NetworkPingMessage value)
		{
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x00002718 File Offset: 0x00000918
		[Token(Token = "0x60001F6")]
		[Address(RVA = "0x2F0EB0", Offset = "0x2F02B0", VA = "0x102F0EB0")]
		public static NetworkPongMessage NetworkPongMessage(NetworkReader reader)
		{
			return default(NetworkPongMessage);
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001F7")]
		[Address(RVA = "0x2F1240", Offset = "0x2F0640", VA = "0x102F1240")]
		public static void NetworkPongMessage(NetworkWriter writer, NetworkPongMessage value)
		{
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x00002730 File Offset: 0x00000930
		[Token(Token = "0x60001F8")]
		[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0")]
		public static ServerRequest ServerRequest(NetworkReader reader)
		{
			return default(ServerRequest);
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001F9")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public static void ServerRequest(NetworkWriter writer, ServerRequest value)
		{
		}

		// Token: 0x060001FA RID: 506 RVA: 0x00002748 File Offset: 0x00000948
		[Token(Token = "0x60001FA")]
		[Address(RVA = "0x2F0E00", Offset = "0x2F0200", VA = "0x102F0E00")]
		public static ServerResponse ServerResponse(NetworkReader reader)
		{
			return default(ServerResponse);
		}

		// Token: 0x060001FB RID: 507 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001FB")]
		[Address(RVA = "0x2F11B0", Offset = "0x2F05B0", VA = "0x102F11B0")]
		public static void ServerResponse(NetworkWriter writer, ServerResponse value)
		{
		}

		// Token: 0x060001FC RID: 508 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001FC")]
		[Address(RVA = "0x2F13D0", Offset = "0x2F07D0", VA = "0x102F13D0")]
		public static void Stats(NetworkWriter writer, Stats value)
		{
		}

		// Token: 0x060001FD RID: 509 RVA: 0x00002760 File Offset: 0x00000960
		[Token(Token = "0x60001FD")]
		[Address(RVA = "0x2F1060", Offset = "0x2F0460", VA = "0x102F1060")]
		public static Stats Stats(NetworkReader reader)
		{
			return default(Stats);
		}

		// Token: 0x060001FE RID: 510 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001FE")]
		[Address(RVA = "0x2EEFD0", Offset = "0x2EE3D0", VA = "0x102EEFD0")]
		[RuntimeInitializeOnLoadMethod]
		public static void InitReadWriters()
		{
		}
	}
}
