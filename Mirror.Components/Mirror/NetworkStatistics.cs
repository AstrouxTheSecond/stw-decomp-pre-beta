using System;
using Cpp2IlInjected;
using UnityEngine;

namespace Mirror
{
	// Token: 0x02000016 RID: 22
	[Token(Token = "0x2000016")]
	[DisallowMultipleComponent]
	[Attribute(Name = "AddComponentMenu", RVA = "0x4F0D0", Offset = "0x4E4D0")]
	[Attribute(Name = "HelpURLAttribute", RVA = "0x4F0D0", Offset = "0x4E4D0")]
	public class NetworkStatistics : MonoBehaviour
	{
		// Token: 0x060000C3 RID: 195 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000C3")]
		[Address(RVA = "0x3013E0", Offset = "0x3007E0", VA = "0x103013E0")]
		private void Start()
		{
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000C4")]
		[Address(RVA = "0x300C70", Offset = "0x300070", VA = "0x10300C70")]
		private void OnDestroy()
		{
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000C5")]
		[Address(RVA = "0x300BF0", Offset = "0x2FFFF0", VA = "0x10300BF0")]
		private void OnClientReceive(ArraySegment<byte> data, int channelId)
		{
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000C6")]
		[Address(RVA = "0x300C30", Offset = "0x300030", VA = "0x10300C30")]
		private void OnClientSend(ArraySegment<byte> data, int channelId)
		{
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000C7")]
		[Address(RVA = "0x301360", Offset = "0x300760", VA = "0x10301360")]
		private void OnServerReceive(int connectionId, ArraySegment<byte> data, int channelId)
		{
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000C8")]
		[Address(RVA = "0x3013A0", Offset = "0x3007A0", VA = "0x103013A0")]
		private void OnServerSend(int connectionId, ArraySegment<byte> data, int channelId)
		{
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000C9")]
		[Address(RVA = "0x3016C0", Offset = "0x300AC0", VA = "0x103016C0")]
		private void Update()
		{
		}

		// Token: 0x060000CA RID: 202 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000CA")]
		[Address(RVA = "0x3015F0", Offset = "0x3009F0", VA = "0x103015F0")]
		private void UpdateClient()
		{
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000CB")]
		[Address(RVA = "0x301650", Offset = "0x300A50", VA = "0x10301650")]
		private void UpdateServer()
		{
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000CC")]
		[Address(RVA = "0x300E20", Offset = "0x300220", VA = "0x10300E20")]
		private void OnGUI()
		{
		}

		// Token: 0x060000CD RID: 205 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000CD")]
		[Address(RVA = "0x300AC0", Offset = "0x2FFEC0", VA = "0x10300AC0")]
		private void OnClientGUI()
		{
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000CE")]
		[Address(RVA = "0x301220", Offset = "0x300620", VA = "0x10301220")]
		private void OnServerGUI()
		{
		}

		// Token: 0x060000CF RID: 207 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000CF")]
		[Address(RVA = "0x1A6B40", Offset = "0x1A5F40", VA = "0x101A6B40")]
		public NetworkStatistics()
		{
		}

		// Token: 0x04000044 RID: 68
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000044")]
		private double intervalStartTime;

		// Token: 0x04000045 RID: 69
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000045")]
		[HideInInspector]
		public int clientIntervalReceivedPackets;

		// Token: 0x04000046 RID: 70
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000046")]
		[HideInInspector]
		public long clientIntervalReceivedBytes;

		// Token: 0x04000047 RID: 71
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000047")]
		[HideInInspector]
		public int clientIntervalSentPackets;

		// Token: 0x04000048 RID: 72
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000048")]
		[HideInInspector]
		public long clientIntervalSentBytes;

		// Token: 0x04000049 RID: 73
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000049")]
		[HideInInspector]
		public int clientReceivedPacketsPerSecond;

		// Token: 0x0400004A RID: 74
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x400004A")]
		[HideInInspector]
		public long clientReceivedBytesPerSecond;

		// Token: 0x0400004B RID: 75
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x400004B")]
		[HideInInspector]
		public int clientSentPacketsPerSecond;

		// Token: 0x0400004C RID: 76
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x400004C")]
		[HideInInspector]
		public long clientSentBytesPerSecond;

		// Token: 0x0400004D RID: 77
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x400004D")]
		[HideInInspector]
		public int serverIntervalReceivedPackets;

		// Token: 0x0400004E RID: 78
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x400004E")]
		[HideInInspector]
		public long serverIntervalReceivedBytes;

		// Token: 0x0400004F RID: 79
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x400004F")]
		[HideInInspector]
		public int serverIntervalSentPackets;

		// Token: 0x04000050 RID: 80
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x4000050")]
		[HideInInspector]
		public long serverIntervalSentBytes;

		// Token: 0x04000051 RID: 81
		[FieldOffset(Offset = "0x78")]
		[Token(Token = "0x4000051")]
		[HideInInspector]
		public int serverReceivedPacketsPerSecond;

		// Token: 0x04000052 RID: 82
		[FieldOffset(Offset = "0x80")]
		[Token(Token = "0x4000052")]
		[HideInInspector]
		public long serverReceivedBytesPerSecond;

		// Token: 0x04000053 RID: 83
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x4000053")]
		[HideInInspector]
		public int serverSentPacketsPerSecond;

		// Token: 0x04000054 RID: 84
		[FieldOffset(Offset = "0x90")]
		[Token(Token = "0x4000054")]
		[HideInInspector]
		public long serverSentBytesPerSecond;
	}
}
