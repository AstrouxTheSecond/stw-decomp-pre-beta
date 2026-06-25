using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace Mirror
{
	// Token: 0x02000037 RID: 55
	[Token(Token = "0x2000030")]
	public class NetworkConnectionToClient : NetworkConnection
	{
		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000106 RID: 262 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x17000022")]
		public override string address
		{
			[Token(Token = "0x60000F1")]
			[Address(RVA = "0x63C2D0", Offset = "0x63B6D0", VA = "0x1063C2D0", Slot = "4")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000107 RID: 263 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x17000023")]
		[Obsolete]
		public new HashSet<NetworkIdentity> clientOwnedObjects
		{
			[Token(Token = "0x60000F2")]
			[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000108 RID: 264 RVA: 0x000024F0 File Offset: 0x000006F0
		[Token(Token = "0x17000024")]
		private double bufferTime
		{
			[Token(Token = "0x60000F3")]
			[Address(RVA = "0x63C330", Offset = "0x63B730", VA = "0x1063C330")]
			get
			{
				return 0.0;
			}
		}

		// Token: 0x06000109 RID: 265 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000F4")]
		[Address(RVA = "0x63C030", Offset = "0x63B430", VA = "0x1063C030")]
		public NetworkConnectionToClient(int networkConnectionId)
		{
		}

		// Token: 0x0600010A RID: 266 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000F5")]
		[Address(RVA = "0x63BA60", Offset = "0x63AE60", VA = "0x1063BA60")]
		public void OnTimeSnapshot(TimeSnapshot snapshot)
		{
		}

		// Token: 0x0600010B RID: 267 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000F6")]
		[Address(RVA = "0x63BF50", Offset = "0x63B350", VA = "0x1063BF50")]
		public void UpdateTimeInterpolation()
		{
		}

		// Token: 0x0600010C RID: 268 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000F7")]
		[Address(RVA = "0x63BEE0", Offset = "0x63B2E0", VA = "0x1063BEE0", Slot = "6")]
		protected override void SendToTransport(ArraySegment<byte> segment, int channelId = 0)
		{
		}

		// Token: 0x0600010D RID: 269 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000F8")]
		[Address(RVA = "0x63B9A0", Offset = "0x63ADA0", VA = "0x1063B9A0")]
		private void FlushRpcs(NetworkWriter buffer, int channelId)
		{
		}

		// Token: 0x0600010E RID: 270 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000F9")]
		[Address(RVA = "0x63B400", Offset = "0x63A800", VA = "0x1063B400")]
		private void BufferRpc(RpcMessage message, NetworkWriter buffer, int channelId, int maxMessageSize)
		{
		}

		// Token: 0x0600010F RID: 271 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000FA")]
		[Address(RVA = "0x63B6D0", Offset = "0x63AAD0", VA = "0x1063B6D0")]
		internal void BufferRpc(RpcMessage message, int channelId)
		{
		}

		// Token: 0x06000110 RID: 272 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000FB")]
		[Address(RVA = "0x63C000", Offset = "0x63B400", VA = "0x1063C000", Slot = "7")]
		internal override void Update()
		{
		}

		// Token: 0x06000111 RID: 273 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000FC")]
		[Address(RVA = "0x63B920", Offset = "0x63AD20", VA = "0x1063B920", Slot = "9")]
		public override void Disconnect()
		{
		}

		// Token: 0x06000112 RID: 274 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000FD")]
		[Address(RVA = "0x63B380", Offset = "0x63A780", VA = "0x1063B380")]
		internal void AddToObserving(NetworkIdentity netIdentity)
		{
		}

		// Token: 0x06000113 RID: 275 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000FE")]
		[Address(RVA = "0x63BCA0", Offset = "0x63B0A0", VA = "0x1063BCA0")]
		internal void RemoveFromObserving(NetworkIdentity netIdentity, bool isDestroyed)
		{
		}

		// Token: 0x06000114 RID: 276 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000FF")]
		[Address(RVA = "0x63BD20", Offset = "0x63B120", VA = "0x1063BD20")]
		internal void RemoveFromObservingsObservers()
		{
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000100")]
		[Address(RVA = "0x63B330", Offset = "0x63A730", VA = "0x1063B330")]
		internal void AddOwnedObject(NetworkIdentity obj)
		{
		}

		// Token: 0x06000116 RID: 278 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000101")]
		[Address(RVA = "0x63BE90", Offset = "0x63B290", VA = "0x1063BE90")]
		internal void RemoveOwnedObject(NetworkIdentity obj)
		{
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000102")]
		[Address(RVA = "0x63B760", Offset = "0x63AB60", VA = "0x1063B760")]
		internal void DestroyOwnedObjects()
		{
		}

		// Token: 0x04000087 RID: 135
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400007A")]
		private readonly NetworkWriter reliableRpcs;

		// Token: 0x04000088 RID: 136
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x400007B")]
		private readonly NetworkWriter unreliableRpcs;

		// Token: 0x04000089 RID: 137
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x400007C")]
		public new readonly HashSet<NetworkIdentity> observing;

		// Token: 0x0400008A RID: 138
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x400007D")]
		public Unbatcher unbatcher;

		// Token: 0x0400008B RID: 139
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x400007E")]
		private ExponentialMovingAverage driftEma;

		// Token: 0x0400008C RID: 140
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x400007F")]
		private ExponentialMovingAverage deliveryTimeEma;

		// Token: 0x0400008D RID: 141
		[FieldOffset(Offset = "0x80")]
		[Token(Token = "0x4000080")]
		public double remoteTimeline;

		// Token: 0x0400008E RID: 142
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x4000081")]
		public double remoteTimescale;

		// Token: 0x0400008F RID: 143
		[FieldOffset(Offset = "0x90")]
		[Token(Token = "0x4000082")]
		private double bufferTimeMultiplier;

		// Token: 0x04000090 RID: 144
		[FieldOffset(Offset = "0x98")]
		[Token(Token = "0x4000083")]
		private readonly SortedList<double, TimeSnapshot> snapshots;

		// Token: 0x04000091 RID: 145
		[FieldOffset(Offset = "0x9C")]
		[Token(Token = "0x4000084")]
		public int snapshotBufferSizeLimit;
	}
}
