using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using UnityEngine;

namespace Mirror
{
	// Token: 0x02000018 RID: 24
	[Token(Token = "0x2000018")]
	[StructLayout(3, CharSet = CharSet.Auto)]
	public static class GeneratedNetworkCode
	{
		// Token: 0x060000A2 RID: 162 RVA: 0x00002280 File Offset: 0x00000480
		[Token(Token = "0x60000A2")]
		[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0")]
		public static TimeSnapshotMessage TimeSnapshotMessage(NetworkReader reader)
		{
			return default(TimeSnapshotMessage);
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000A3")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public static void TimeSnapshotMessage(NetworkWriter writer, TimeSnapshotMessage value)
		{
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00002298 File Offset: 0x00000498
		[Token(Token = "0x60000A4")]
		[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0")]
		public static ReadyMessage ReadyMessage(NetworkReader reader)
		{
			return default(ReadyMessage);
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000A5")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public static void ReadyMessage(NetworkWriter writer, ReadyMessage value)
		{
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x000022B0 File Offset: 0x000004B0
		[Token(Token = "0x60000A6")]
		[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0")]
		public static NotReadyMessage NotReadyMessage(NetworkReader reader)
		{
			return default(NotReadyMessage);
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000A7")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public static void NotReadyMessage(NetworkWriter writer, NotReadyMessage value)
		{
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x000022C8 File Offset: 0x000004C8
		[Token(Token = "0x60000A8")]
		[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0")]
		public static AddPlayerMessage AddPlayerMessage(NetworkReader reader)
		{
			return default(AddPlayerMessage);
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000A9")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public static void AddPlayerMessage(NetworkWriter writer, AddPlayerMessage value)
		{
		}

		// Token: 0x060000AA RID: 170 RVA: 0x000022E0 File Offset: 0x000004E0
		[Token(Token = "0x60000AA")]
		[Address(RVA = "0x2F0F30", Offset = "0x2F0330", VA = "0x102F0F30")]
		public static SceneMessage SceneMessage(NetworkReader reader)
		{
			return default(SceneMessage);
		}

		// Token: 0x060000AB RID: 171 RVA: 0x000022F8 File Offset: 0x000004F8
		[Token(Token = "0x60000AB")]
		[Address(RVA = "0x2F0F80", Offset = "0x2F0380", VA = "0x102F0F80")]
		public static SceneOperation SceneOperation(NetworkReader reader)
		{
			return SceneOperation.Normal;
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000AC")]
		[Address(RVA = "0x2F12C0", Offset = "0x2F06C0", VA = "0x102F12C0")]
		public static void SceneMessage(NetworkWriter writer, SceneMessage value)
		{
		}

		// Token: 0x060000AD RID: 173 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000AD")]
		[Address(RVA = "0x2F1300", Offset = "0x2F0700", VA = "0x102F1300")]
		public static void SceneOperation(NetworkWriter writer, SceneOperation value)
		{
		}

		// Token: 0x060000AE RID: 174 RVA: 0x00002310 File Offset: 0x00000510
		[Token(Token = "0x60000AE")]
		[Address(RVA = "0x2F0D90", Offset = "0x2F0190", VA = "0x102F0D90")]
		public static CommandMessage CommandMessage(NetworkReader reader)
		{
			return default(CommandMessage);
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000AF")]
		[Address(RVA = "0x2F1150", Offset = "0x2F0550", VA = "0x102F1150")]
		public static void CommandMessage(NetworkWriter writer, CommandMessage value)
		{
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00002328 File Offset: 0x00000528
		[Token(Token = "0x60000B0")]
		[Address(RVA = "0x2F0D90", Offset = "0x2F0190", VA = "0x102F0D90")]
		public static RpcMessage RpcMessage(NetworkReader reader)
		{
			return default(RpcMessage);
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000B1")]
		[Address(RVA = "0x2F1150", Offset = "0x2F0550", VA = "0x102F1150")]
		public static void RpcMessage(NetworkWriter writer, RpcMessage value)
		{
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00002340 File Offset: 0x00000540
		[Token(Token = "0x60000B2")]
		[Address(RVA = "0x2F0EF0", Offset = "0x2F02F0", VA = "0x102F0EF0")]
		public static RpcBufferMessage RpcBufferMessage(NetworkReader reader)
		{
			return default(RpcBufferMessage);
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000B3")]
		[Address(RVA = "0x2F1290", Offset = "0x2F0690", VA = "0x102F1290")]
		public static void RpcBufferMessage(NetworkWriter writer, RpcBufferMessage value)
		{
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00002358 File Offset: 0x00000558
		[Token(Token = "0x60000B4")]
		[Address(RVA = "0x2F0F90", Offset = "0x2F0390", VA = "0x102F0F90")]
		public static SpawnMessage SpawnMessage(NetworkReader reader)
		{
			return default(SpawnMessage);
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000B5")]
		[Address(RVA = "0x2F1310", Offset = "0x2F0710", VA = "0x102F1310")]
		public static void SpawnMessage(NetworkWriter writer, SpawnMessage value)
		{
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x00002370 File Offset: 0x00000570
		[Token(Token = "0x60000B6")]
		[Address(RVA = "0x2F0D40", Offset = "0x2F0140", VA = "0x102F0D40")]
		public static ChangeOwnerMessage ChangeOwnerMessage(NetworkReader reader)
		{
			return default(ChangeOwnerMessage);
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000B7")]
		[Address(RVA = "0x2F1110", Offset = "0x2F0510", VA = "0x102F1110")]
		public static void ChangeOwnerMessage(NetworkWriter writer, ChangeOwnerMessage value)
		{
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x00002388 File Offset: 0x00000588
		[Token(Token = "0x60000B8")]
		[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0")]
		public static ObjectSpawnStartedMessage ObjectSpawnStartedMessage(NetworkReader reader)
		{
			return default(ObjectSpawnStartedMessage);
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000B9")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public static void ObjectSpawnStartedMessage(NetworkWriter writer, ObjectSpawnStartedMessage value)
		{
		}

		// Token: 0x060000BA RID: 186 RVA: 0x000023A0 File Offset: 0x000005A0
		[Token(Token = "0x60000BA")]
		[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0")]
		public static ObjectSpawnFinishedMessage ObjectSpawnFinishedMessage(NetworkReader reader)
		{
			return default(ObjectSpawnFinishedMessage);
		}

		// Token: 0x060000BB RID: 187 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000BB")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public static void ObjectSpawnFinishedMessage(NetworkWriter writer, ObjectSpawnFinishedMessage value)
		{
		}

		// Token: 0x060000BC RID: 188 RVA: 0x000023B8 File Offset: 0x000005B8
		[Token(Token = "0x60000BC")]
		[Address(RVA = "0x2F0EE0", Offset = "0x2F02E0", VA = "0x102F0EE0")]
		public static ObjectDestroyMessage ObjectDestroyMessage(NetworkReader reader)
		{
			return default(ObjectDestroyMessage);
		}

		// Token: 0x060000BD RID: 189 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000BD")]
		[Address(RVA = "0x2F1280", Offset = "0x2F0680", VA = "0x102F1280")]
		public static void ObjectDestroyMessage(NetworkWriter writer, ObjectDestroyMessage value)
		{
		}

		// Token: 0x060000BE RID: 190 RVA: 0x000023D0 File Offset: 0x000005D0
		[Token(Token = "0x60000BE")]
		[Address(RVA = "0x2F0EE0", Offset = "0x2F02E0", VA = "0x102F0EE0")]
		public static ObjectHideMessage ObjectHideMessage(NetworkReader reader)
		{
			return default(ObjectHideMessage);
		}

		// Token: 0x060000BF RID: 191 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000BF")]
		[Address(RVA = "0x2F1280", Offset = "0x2F0680", VA = "0x102F1280")]
		public static void ObjectHideMessage(NetworkWriter writer, ObjectHideMessage value)
		{
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x000023E8 File Offset: 0x000005E8
		[Token(Token = "0x60000C0")]
		[Address(RVA = "0x2F0E40", Offset = "0x2F0240", VA = "0x102F0E40")]
		public static EntityStateMessage EntityStateMessage(NetworkReader reader)
		{
			return default(EntityStateMessage);
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000C1")]
		[Address(RVA = "0x2F11E0", Offset = "0x2F05E0", VA = "0x102F11E0")]
		public static void EntityStateMessage(NetworkWriter writer, EntityStateMessage value)
		{
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00002400 File Offset: 0x00000600
		[Token(Token = "0x60000C2")]
		[Address(RVA = "0x2F0E90", Offset = "0x2F0290", VA = "0x102F0E90")]
		public static NetworkPingMessage NetworkPingMessage(NetworkReader reader)
		{
			return default(NetworkPingMessage);
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000C3")]
		[Address(RVA = "0x2F1220", Offset = "0x2F0620", VA = "0x102F1220")]
		public static void NetworkPingMessage(NetworkWriter writer, NetworkPingMessage value)
		{
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x00002418 File Offset: 0x00000618
		[Token(Token = "0x60000C4")]
		[Address(RVA = "0x2F0EB0", Offset = "0x2F02B0", VA = "0x102F0EB0")]
		public static NetworkPongMessage NetworkPongMessage(NetworkReader reader)
		{
			return default(NetworkPongMessage);
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000C5")]
		[Address(RVA = "0x2F1240", Offset = "0x2F0640", VA = "0x102F1240")]
		public static void NetworkPongMessage(NetworkWriter writer, NetworkPongMessage value)
		{
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000C6")]
		[Address(RVA = "0xC1C6B0", Offset = "0xC1BAB0", VA = "0x10C1C6B0")]
		[RuntimeInitializeOnLoadMethod]
		public static void InitReadWriters()
		{
		}
	}
}
