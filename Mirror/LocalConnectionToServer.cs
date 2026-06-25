using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace Mirror
{
	// Token: 0x02000014 RID: 20
	[Token(Token = "0x2000014")]
	public class LocalConnectionToServer : NetworkConnectionToServer
	{
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000029 RID: 41 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x17000003")]
		public override string address
		{
			[Token(Token = "0x6000029")]
			[Address(RVA = "0x62EEB0", Offset = "0x62E2B0", VA = "0x1062EEB0", Slot = "4")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600002A")]
		[Address(RVA = "0x34A680", Offset = "0x349A80", VA = "0x1034A680")]
		internal void QueueConnectedEvent()
		{
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600002B")]
		[Address(RVA = "0x62E8B0", Offset = "0x62DCB0", VA = "0x1062E8B0")]
		internal void QueueDisconnectedEvent()
		{
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600002C")]
		[Address(RVA = "0x62E8C0", Offset = "0x62DCC0", VA = "0x1062E8C0", Slot = "5")]
		internal override void Send(ArraySegment<byte> segment, int channelId = 0)
		{
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600002D")]
		[Address(RVA = "0x62EB10", Offset = "0x62DF10", VA = "0x1062EB10", Slot = "7")]
		internal override void Update()
		{
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600002E")]
		[Address(RVA = "0x62E600", Offset = "0x62DA00", VA = "0x1062E600")]
		internal void DisconnectInternal()
		{
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600002F")]
		[Address(RVA = "0x62E660", Offset = "0x62DA60", VA = "0x1062E660", Slot = "9")]
		public override void Disconnect()
		{
		}

		// Token: 0x06000030 RID: 48 RVA: 0x000020D0 File Offset: 0x000002D0
		[Token(Token = "0x6000030")]
		[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "8")]
		internal override bool IsAlive(float timeout)
		{
			return default(bool);
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000031")]
		[Address(RVA = "0x62EE50", Offset = "0x62E250", VA = "0x1062EE50")]
		public LocalConnectionToServer()
		{
		}

		// Token: 0x0400000F RID: 15
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400000F")]
		internal LocalConnectionToClient connectionToClient;

		// Token: 0x04000010 RID: 16
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000010")]
		internal readonly Queue<NetworkWriterPooled> queue;

		// Token: 0x04000011 RID: 17
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000011")]
		private bool connectedEventPending;

		// Token: 0x04000012 RID: 18
		[FieldOffset(Offset = "0x39")]
		[Token(Token = "0x4000012")]
		private bool disconnectedEventPending;
	}
}
