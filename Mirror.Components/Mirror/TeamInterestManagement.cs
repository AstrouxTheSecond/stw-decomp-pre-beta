using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace Mirror
{
	// Token: 0x0200000D RID: 13
	[Token(Token = "0x200000D")]
	[Attribute(Name = "AddComponentMenu", RVA = "0x4C920", Offset = "0x4BD20")]
	public class TeamInterestManagement : InterestManagement
	{
		// Token: 0x06000035 RID: 53 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000035")]
		[Address(RVA = "0x10336D0", Offset = "0x1032AD0", VA = "0x110336D0", Slot = "9")]
		[ServerCallback]
		public override void OnSpawned(NetworkIdentity identity)
		{
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000036")]
		[Address(RVA = "0x1033360", Offset = "0x1032760", VA = "0x11033360", Slot = "10")]
		[ServerCallback]
		public override void OnDestroyed(NetworkIdentity identity)
		{
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000037")]
		[Address(RVA = "0x1033BA0", Offset = "0x1032FA0", VA = "0x11033BA0")]
		[ServerCallback]
		internal void Update()
		{
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000038")]
		[Address(RVA = "0x10339F0", Offset = "0x1032DF0", VA = "0x110339F0")]
		private void UpdateDirtyTeams(string newTeam, string currentTeam)
		{
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000039")]
		[Address(RVA = "0x1033A70", Offset = "0x1032E70", VA = "0x11033A70")]
		private void UpdateTeamObjects(NetworkIdentity netIdentity, string newTeam, string currentTeam)
		{
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600003A")]
		[Address(RVA = "0x1033860", Offset = "0x1032C60", VA = "0x11033860")]
		private void RebuildTeamObservers(string teamId)
		{
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00002118 File Offset: 0x00000318
		[Token(Token = "0x600003B")]
		[Address(RVA = "0x1033270", Offset = "0x1032670", VA = "0x11033270", Slot = "6")]
		public override bool OnCheckObserver(NetworkIdentity identity, NetworkConnectionToClient newObserver)
		{
			return default(bool);
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600003C")]
		[Address(RVA = "0x10334B0", Offset = "0x10328B0", VA = "0x110334B0", Slot = "7")]
		public override void OnRebuildObservers(NetworkIdentity identity, HashSet<NetworkConnectionToClient> newObservers)
		{
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600003D")]
		[Address(RVA = "0x10330C0", Offset = "0x10324C0", VA = "0x110330C0")]
		private void AddAllConnections(HashSet<NetworkConnectionToClient> newObservers)
		{
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600003E")]
		[Address(RVA = "0x1033F00", Offset = "0x1033300", VA = "0x11033F00")]
		public TeamInterestManagement()
		{
		}

		// Token: 0x04000021 RID: 33
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000021")]
		private readonly Dictionary<string, HashSet<NetworkIdentity>> teamObjects;

		// Token: 0x04000022 RID: 34
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000022")]
		private readonly Dictionary<NetworkIdentity, string> lastObjectTeam;

		// Token: 0x04000023 RID: 35
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000023")]
		private readonly HashSet<string> dirtyTeams;
	}
}
