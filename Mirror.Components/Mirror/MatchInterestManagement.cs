using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace Mirror
{
	// Token: 0x02000006 RID: 6
	[Token(Token = "0x2000006")]
	[Attribute(Name = "AddComponentMenu", RVA = "0x4BF00", Offset = "0x4B300")]
	public class MatchInterestManagement : InterestManagement
	{
		// Token: 0x0600000F RID: 15 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600000F")]
		[Address(RVA = "0x2F1A70", Offset = "0x2F0E70", VA = "0x102F1A70", Slot = "9")]
		[ServerCallback]
		public override void OnSpawned(NetworkIdentity identity)
		{
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000010")]
		[Address(RVA = "0x2F1680", Offset = "0x2F0A80", VA = "0x102F1680", Slot = "10")]
		[ServerCallback]
		public override void OnDestroyed(NetworkIdentity identity)
		{
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000011")]
		[Address(RVA = "0x2F2050", Offset = "0x2F1450", VA = "0x102F2050")]
		[ServerCallback]
		internal void Update()
		{
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000012")]
		[Address(RVA = "0x2F1E00", Offset = "0x2F1200", VA = "0x102F1E00")]
		private void UpdateDirtyMatches(Guid newMatch, Guid currentMatch)
		{
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000013")]
		[Address(RVA = "0x2F1EC0", Offset = "0x2F12C0", VA = "0x102F1EC0")]
		private void UpdateMatchObjects(NetworkIdentity netIdentity, Guid newMatch, Guid currentMatch)
		{
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000014")]
		[Address(RVA = "0x2F1C70", Offset = "0x2F1070", VA = "0x102F1C70")]
		private void RebuildMatchObservers(Guid matchId)
		{
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002084 File Offset: 0x00000284
		[Token(Token = "0x6000015")]
		[Address(RVA = "0x2F14C0", Offset = "0x2F08C0", VA = "0x102F14C0", Slot = "6")]
		public override bool OnCheckObserver(NetworkIdentity identity, NetworkConnectionToClient newObserver)
		{
			return default(bool);
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000016")]
		[Address(RVA = "0x2F1830", Offset = "0x2F0C30", VA = "0x102F1830", Slot = "7")]
		public override void OnRebuildObservers(NetworkIdentity identity, HashSet<NetworkConnectionToClient> newObservers)
		{
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000017")]
		[Address(RVA = "0x2F2490", Offset = "0x2F1890", VA = "0x102F2490")]
		public MatchInterestManagement()
		{
		}

		// Token: 0x0400000D RID: 13
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400000D")]
		private readonly Dictionary<Guid, HashSet<NetworkIdentity>> matchObjects;

		// Token: 0x0400000E RID: 14
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400000E")]
		private readonly Dictionary<NetworkIdentity, Guid> lastObjectMatch;

		// Token: 0x0400000F RID: 15
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400000F")]
		private readonly HashSet<Guid> dirtyMatches;
	}
}
