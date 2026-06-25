using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace Mirror
{
	// Token: 0x02000036 RID: 54
	[Token(Token = "0x200002F")]
	public abstract class NetworkConnection
	{
		// Token: 0x1700001D RID: 29
		// (get) Token: 0x060000F4 RID: 244 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x1700001D")]
		[Obsolete]
		public HashSet<NetworkIdentity> observing
		{
			[Token(Token = "0x60000DF")]
			[Address(RVA = "0x63D3A0", Offset = "0x63C7A0", VA = "0x1063D3A0")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x060000F5 RID: 245
		[Token(Token = "0x1700001E")]
		public abstract string address { [Token(Token = "0x60000E0")] [Address(Slot = "4")] get; }

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x060000F6 RID: 246 RVA: 0x000020B2 File Offset: 0x000002B2
		// (set) Token: 0x060000F7 RID: 247 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700001F")]
		public NetworkIdentity identity
		{
			[Token(Token = "0x60000E1")]
			[Address(RVA = "0x1A9B00", Offset = "0x1A8F00", VA = "0x101A9B00")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x60000E2")]
			[Address(RVA = "0x2B0E20", Offset = "0x2B0220", VA = "0x102B0E20")]
			[CompilerGenerated]
			internal set
			{
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x060000F8 RID: 248 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x17000020")]
		[Obsolete]
		public HashSet<NetworkIdentity> clientOwnedObjects
		{
			[Token(Token = "0x60000E3")]
			[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x060000F9 RID: 249 RVA: 0x000024A8 File Offset: 0x000006A8
		// (set) Token: 0x060000FA RID: 250 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000021")]
		public double remoteTimeStamp
		{
			[Token(Token = "0x60000E4")]
			[Address(RVA = "0x63D400", Offset = "0x63C800", VA = "0x1063D400")]
			[CompilerGenerated]
			get
			{
				return 0.0;
			}
			[Token(Token = "0x60000E5")]
			[Address(RVA = "0x63D410", Offset = "0x63C810", VA = "0x1063D410")]
			[CompilerGenerated]
			internal set
			{
			}
		}

		// Token: 0x060000FB RID: 251 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000E6")]
		[Address(RVA = "0x63D300", Offset = "0x63C700", VA = "0x1063D300")]
		internal NetworkConnection()
		{
		}

		// Token: 0x060000FC RID: 252 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000E7")]
		[Address(RVA = "0x63D380", Offset = "0x63C780", VA = "0x1063D380")]
		internal NetworkConnection(int networkConnectionId)
		{
		}

		// Token: 0x060000FD RID: 253 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x60000E8")]
		[Address(RVA = "0x63C4C0", Offset = "0x63B8C0", VA = "0x1063C4C0")]
		protected Batcher GetBatchForChannelId(int channelId)
		{
			return null;
		}

		// Token: 0x060000FE RID: 254 RVA: 0x000024C0 File Offset: 0x000006C0
		[Token(Token = "0x60000E9")]
		[Address(RVA = "0x63D1F0", Offset = "0x63C5F0", VA = "0x1063D1F0")]
		protected static bool ValidatePacketSize(ArraySegment<byte> segment, int channelId)
		{
			return default(bool);
		}

		// Token: 0x060000FF RID: 255 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000EA")]
		[Address(RVA = "0x2E59A0", Offset = "0x2E4DA0", VA = "0x102E59A0")]
		public void Send<T>(T message, int channelId = 0) where T : struct, NetworkMessage
		{
		}

		// Token: 0x06000100 RID: 256 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000EB")]
		[Address(RVA = "0x63CE90", Offset = "0x63C290", VA = "0x1063CE90", Slot = "5")]
		internal virtual void Send(ArraySegment<byte> segment, int channelId = 0)
		{
		}

		// Token: 0x06000101 RID: 257
		[Token(Token = "0x60000EC")]
		[Address(Slot = "6")]
		protected abstract void SendToTransport(ArraySegment<byte> segment, int channelId = 0);

		// Token: 0x06000102 RID: 258 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000ED")]
		[Address(RVA = "0x63CF80", Offset = "0x63C380", VA = "0x1063CF80", Slot = "7")]
		internal virtual void Update()
		{
		}

		// Token: 0x06000103 RID: 259 RVA: 0x000024D8 File Offset: 0x000006D8
		[Token(Token = "0x60000EE")]
		[Address(RVA = "0x63C5D0", Offset = "0x63B9D0", VA = "0x1063C5D0", Slot = "8")]
		internal virtual bool IsAlive(float timeout)
		{
			return default(bool);
		}

		// Token: 0x06000104 RID: 260
		[Token(Token = "0x60000EF")]
		[Address(Slot = "9")]
		public abstract void Disconnect();

		// Token: 0x06000105 RID: 261 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x60000F0")]
		[Address(RVA = "0x63CF30", Offset = "0x63C330", VA = "0x1063CF30", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x0400007D RID: 125
		[Token(Token = "0x4000070")]
		public const int LocalConnectionId = 0;

		// Token: 0x0400007E RID: 126
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000071")]
		public readonly int connectionId;

		// Token: 0x0400007F RID: 127
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000072")]
		public bool isAuthenticated;

		// Token: 0x04000080 RID: 128
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000073")]
		public object authenticationData;

		// Token: 0x04000081 RID: 129
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000074")]
		public bool isReady;

		// Token: 0x04000082 RID: 130
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000075")]
		public float lastMessageTime;

		// Token: 0x04000083 RID: 131
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000076")]
		[CompilerGenerated]
		private NetworkIdentity <identity>k__BackingField;

		// Token: 0x04000084 RID: 132
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000077")]
		public readonly HashSet<NetworkIdentity> owned;

		// Token: 0x04000085 RID: 133
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000078")]
		protected Dictionary<int, Batcher> batches;

		// Token: 0x04000086 RID: 134
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000079")]
		[CompilerGenerated]
		private double <remoteTimeStamp>k__BackingField;
	}
}
