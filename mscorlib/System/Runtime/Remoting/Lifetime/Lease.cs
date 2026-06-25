using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Lifetime
{
	// Token: 0x02000479 RID: 1145
	[Token(Token = "0x2000479")]
	internal class Lease : MarshalByRefObject, ILease
	{
		// Token: 0x06002447 RID: 9287 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002447")]
		[Address(RVA = "0x5F19E0", Offset = "0x5F0DE0", VA = "0x105F19E0")]
		public Lease()
		{
		}

		// Token: 0x170004EC RID: 1260
		// (get) Token: 0x06002448 RID: 9288 RVA: 0x00014BF8 File Offset: 0x00012DF8
		[Token(Token = "0x170004EC")]
		public TimeSpan CurrentLeaseTime
		{
			[Token(Token = "0x6002448")]
			[Address(RVA = "0x5F1B70", Offset = "0x5F0F70", VA = "0x105F1B70", Slot = "6")]
			get
			{
				return default(TimeSpan);
			}
		}

		// Token: 0x170004ED RID: 1261
		// (get) Token: 0x06002449 RID: 9289 RVA: 0x00014C10 File Offset: 0x00012E10
		[Token(Token = "0x170004ED")]
		public LeaseState CurrentState
		{
			[Token(Token = "0x6002449")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10", Slot = "7")]
			get
			{
				return LeaseState.Null;
			}
		}

		// Token: 0x0600244A RID: 9290 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600244A")]
		[Address(RVA = "0x5F1250", Offset = "0x5F0650", VA = "0x105F1250")]
		public void Activate()
		{
		}

		// Token: 0x170004EE RID: 1262
		// (get) Token: 0x0600244B RID: 9291 RVA: 0x00014C28 File Offset: 0x00012E28
		[Token(Token = "0x170004EE")]
		public TimeSpan RenewOnCallTime
		{
			[Token(Token = "0x600244B")]
			[Address(RVA = "0x5F1BE0", Offset = "0x5F0FE0", VA = "0x105F1BE0", Slot = "8")]
			get
			{
				return default(TimeSpan);
			}
		}

		// Token: 0x0600244C RID: 9292 RVA: 0x00014C40 File Offset: 0x00012E40
		[Token(Token = "0x600244C")]
		[Address(RVA = "0x5F16B0", Offset = "0x5F0AB0", VA = "0x105F16B0", Slot = "9")]
		public TimeSpan Renew(TimeSpan renewalTime)
		{
			return default(TimeSpan);
		}

		// Token: 0x0600244D RID: 9293 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600244D")]
		[Address(RVA = "0x5F1740", Offset = "0x5F0B40", VA = "0x105F1740", Slot = "10")]
		public void Unregister(ISponsor obj)
		{
		}

		// Token: 0x0600244E RID: 9294 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600244E")]
		[Address(RVA = "0x5F1860", Offset = "0x5F0C60", VA = "0x105F1860")]
		internal void UpdateState()
		{
		}

		// Token: 0x0600244F RID: 9295 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600244F")]
		[Address(RVA = "0x5F1260", Offset = "0x5F0660", VA = "0x105F1260")]
		private void CheckNextSponsor()
		{
		}

		// Token: 0x06002450 RID: 9296 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002450")]
		[Address(RVA = "0x5F1470", Offset = "0x5F0870", VA = "0x105F1470")]
		private void ProcessSponsorResponse(object state, bool timedOut)
		{
		}

		// Token: 0x04001566 RID: 5478
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001566")]
		private DateTime _leaseExpireTime;

		// Token: 0x04001567 RID: 5479
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4001567")]
		private LeaseState _currentState;

		// Token: 0x04001568 RID: 5480
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4001568")]
		private TimeSpan _initialLeaseTime;

		// Token: 0x04001569 RID: 5481
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4001569")]
		private TimeSpan _renewOnCallTime;

		// Token: 0x0400156A RID: 5482
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400156A")]
		private TimeSpan _sponsorshipTimeout;

		// Token: 0x0400156B RID: 5483
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x400156B")]
		private ArrayList _sponsors;

		// Token: 0x0400156C RID: 5484
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x400156C")]
		private Queue _renewingSponsors;

		// Token: 0x0400156D RID: 5485
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x400156D")]
		private Lease.RenewalDelegate _renewalDelegate;

		// Token: 0x0200047A RID: 1146
		// (Invoke) Token: 0x06002452 RID: 9298
		[Token(Token = "0x200047A")]
		private delegate TimeSpan RenewalDelegate(ILease lease);
	}
}
