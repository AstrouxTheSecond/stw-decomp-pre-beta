using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine.SceneManagement;

namespace Mirror
{
	// Token: 0x02000008 RID: 8
	[Token(Token = "0x2000008")]
	[Attribute(Name = "AddComponentMenu", RVA = "0x4C150", Offset = "0x4B550")]
	public class SceneInterestManagement : InterestManagement
	{
		// Token: 0x0600001A RID: 26 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600001A")]
		[Address(RVA = "0x10321B0", Offset = "0x10315B0", VA = "0x110321B0", Slot = "9")]
		[ServerCallback]
		public override void OnSpawned(NetworkIdentity identity)
		{
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600001B")]
		[Address(RVA = "0x1031EA0", Offset = "0x10312A0", VA = "0x11031EA0", Slot = "10")]
		[ServerCallback]
		public override void OnDestroyed(NetworkIdentity identity)
		{
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600001C")]
		[Address(RVA = "0x10324B0", Offset = "0x10318B0", VA = "0x110324B0")]
		[ServerCallback]
		internal void Update()
		{
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600001D")]
		[Address(RVA = "0x1032320", Offset = "0x1031720", VA = "0x11032320")]
		private void RebuildSceneObservers(Scene scene)
		{
		}

		// Token: 0x0600001E RID: 30 RVA: 0x0000209C File Offset: 0x0000029C
		[Token(Token = "0x600001E")]
		[Address(RVA = "0x1031E30", Offset = "0x1031230", VA = "0x11031E30", Slot = "6")]
		public override bool OnCheckObserver(NetworkIdentity identity, NetworkConnectionToClient newObserver)
		{
			return default(bool);
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600001F")]
		[Address(RVA = "0x1031FF0", Offset = "0x10313F0", VA = "0x11031FF0", Slot = "7")]
		public override void OnRebuildObservers(NetworkIdentity identity, HashSet<NetworkConnectionToClient> newObservers)
		{
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000020")]
		[Address(RVA = "0x10328F0", Offset = "0x1031CF0", VA = "0x110328F0")]
		public SceneInterestManagement()
		{
		}

		// Token: 0x04000011 RID: 17
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000011")]
		private readonly Dictionary<Scene, HashSet<NetworkIdentity>> sceneObjects;

		// Token: 0x04000012 RID: 18
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000012")]
		private readonly Dictionary<NetworkIdentity, Scene> lastObjectScene;

		// Token: 0x04000013 RID: 19
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000013")]
		private HashSet<Scene> dirtyScenes;
	}
}
