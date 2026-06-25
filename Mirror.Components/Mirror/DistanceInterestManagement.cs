using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace Mirror
{
	// Token: 0x02000004 RID: 4
	[Token(Token = "0x2000004")]
	[Attribute(Name = "AddComponentMenu", RVA = "0x4A7C0", Offset = "0x49BC0")]
	public class DistanceInterestManagement : InterestManagement
	{
		// Token: 0x06000007 RID: 7 RVA: 0x00002054 File Offset: 0x00000254
		[Token(Token = "0x6000007")]
		[Address(RVA = "0x2EE3E0", Offset = "0x2ED7E0", VA = "0x102EE3E0")]
		private int GetVisRange(NetworkIdentity identity)
		{
			return 0;
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000008")]
		[Address(RVA = "0x2EE890", Offset = "0x2EDC90", VA = "0x102EE890", Slot = "5")]
		[ServerCallback]
		public override void Reset()
		{
		}

		// Token: 0x06000009 RID: 9 RVA: 0x0000206C File Offset: 0x0000026C
		[Token(Token = "0x6000009")]
		[Address(RVA = "0x2EE450", Offset = "0x2ED850", VA = "0x102EE450", Slot = "6")]
		public override bool OnCheckObserver(NetworkIdentity identity, NetworkConnectionToClient newObserver)
		{
			return default(bool);
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600000A")]
		[Address(RVA = "0x2EE5B0", Offset = "0x2ED9B0", VA = "0x102EE5B0", Slot = "7")]
		public override void OnRebuildObservers(NetworkIdentity identity, HashSet<NetworkConnectionToClient> newObservers)
		{
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600000B")]
		[Address(RVA = "0x2EE930", Offset = "0x2EDD30", VA = "0x102EE930")]
		[ServerCallback]
		internal void Update()
		{
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600000C")]
		[Address(RVA = "0x2EEA40", Offset = "0x2EDE40", VA = "0x102EEA40")]
		public DistanceInterestManagement()
		{
		}

		// Token: 0x04000009 RID: 9
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000009")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x4A8C0", Offset = "0x49CC0")]
		public int visRange;

		// Token: 0x0400000A RID: 10
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400000A")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x4A930", Offset = "0x49D30")]
		public float rebuildInterval;

		// Token: 0x0400000B RID: 11
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400000B")]
		private double lastRebuildTime;
	}
}
