using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine;

namespace Mirror
{
	// Token: 0x0200000A RID: 10
	[Token(Token = "0x200000A")]
	[Attribute(Name = "AddComponentMenu", RVA = "0x4C360", Offset = "0x4B760")]
	public class SpatialHashingInterestManagement : InterestManagement
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000026 RID: 38 RVA: 0x000020B4 File Offset: 0x000002B4
		[Token(Token = "0x17000001")]
		public int resolution
		{
			[Token(Token = "0x6000026")]
			[Address(RVA = "0x1033030", Offset = "0x1032430", VA = "0x11033030")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000027 RID: 39 RVA: 0x000020CC File Offset: 0x000002CC
		[Token(Token = "0x6000027")]
		[Address(RVA = "0x1032B40", Offset = "0x1031F40", VA = "0x11032B40")]
		private Vector2Int ProjectToGrid(Vector3 position)
		{
			return default(Vector2Int);
		}

		// Token: 0x06000028 RID: 40 RVA: 0x000020E4 File Offset: 0x000002E4
		[Token(Token = "0x6000028")]
		[Address(RVA = "0x1032980", Offset = "0x1031D80", VA = "0x11032980", Slot = "6")]
		public override bool OnCheckObserver(NetworkIdentity identity, NetworkConnectionToClient newObserver)
		{
			return default(bool);
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000029")]
		[Address(RVA = "0x1032AB0", Offset = "0x1031EB0", VA = "0x11032AB0", Slot = "7")]
		public override void OnRebuildObservers(NetworkIdentity identity, HashSet<NetworkConnectionToClient> newObservers)
		{
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600002A")]
		[Address(RVA = "0x1032C20", Offset = "0x1032020", VA = "0x11032C20", Slot = "5")]
		[ServerCallback]
		public override void Reset()
		{
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600002B")]
		[Address(RVA = "0x1032CC0", Offset = "0x10320C0", VA = "0x11032CC0")]
		[ServerCallback]
		internal void Update()
		{
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600002C")]
		[Address(RVA = "0x1032FC0", Offset = "0x10323C0", VA = "0x11032FC0")]
		public SpatialHashingInterestManagement()
		{
		}

		// Token: 0x04000016 RID: 22
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000016")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x4BE00", Offset = "0x4B200")]
		public int visRange;

		// Token: 0x04000017 RID: 23
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000017")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x4A930", Offset = "0x49D30")]
		public float rebuildInterval;

		// Token: 0x04000018 RID: 24
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000018")]
		private double lastRebuildTime;

		// Token: 0x04000019 RID: 25
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000019")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x4C4B0", Offset = "0x4B8B0")]
		public SpatialHashingInterestManagement.CheckMethod checkMethod;

		// Token: 0x0400001A RID: 26
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400001A")]
		public bool showSlider;

		// Token: 0x0400001B RID: 27
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400001B")]
		private Grid2D<NetworkConnectionToClient> grid;

		// Token: 0x0200000B RID: 11
		[Token(Token = "0x200000B")]
		public enum CheckMethod
		{
			// Token: 0x0400001D RID: 29
			[Token(Token = "0x400001D")]
			XZ_FOR_3D,
			// Token: 0x0400001E RID: 30
			[Token(Token = "0x400001E")]
			XY_FOR_2D
		}
	}
}
