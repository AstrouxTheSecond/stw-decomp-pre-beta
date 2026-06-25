using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000004 RID: 4
	[Token(Token = "0x2000004")]
	[UsedByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x194B0", Offset = "0x188B0")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x194B0", Offset = "0x188B0")]
	public sealed class TerrainData : Object
	{
		// Token: 0x06000009 RID: 9 RVA: 0x0000209C File Offset: 0x0000029C
		[Token(Token = "0x6000009")]
		[Address(RVA = "0x105B3B0", Offset = "0x105A7B0", VA = "0x1105B3B0")]
		[ThreadSafe]
		[Attribute(Name = "StaticAccessorAttribute", RVA = "0x19680", Offset = "0x18A80")]
		private static int GetBoundaryValue(TerrainData.BoundaryValueType type)
		{
			return 0;
		}

		// Token: 0x0600000A RID: 10 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600000A")]
		[Address(RVA = "0x105B5D0", Offset = "0x105A9D0", VA = "0x1105B5D0")]
		public TerrainData()
		{
		}

		// Token: 0x0600000B RID: 11 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600000B")]
		[Address(RVA = "0x105B3E0", Offset = "0x105A7E0", VA = "0x1105B3E0")]
		[FreeFunction]
		private static void Internal_Create([Writable] TerrainData terrainData)
		{
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600000C RID: 12 RVA: 0x000020B4 File Offset: 0x000002B4
		[Token(Token = "0x17000006")]
		public Vector3 size
		{
			[Token(Token = "0x600000C")]
			[Address(RVA = "0x105B690", Offset = "0x105AA90", VA = "0x1105B690")]
			[Attribute(Name = "NativeNameAttribute", RVA = "0x19720", Offset = "0x18B20")]
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x0600000D RID: 13 RVA: 0x000020CC File Offset: 0x000002CC
		[Token(Token = "0x600000D")]
		[Address(RVA = "0x105B380", Offset = "0x105A780", VA = "0x1105B380")]
		[RequiredByNativeCode]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x197A0", Offset = "0x18BA0")]
		internal float GetAlphamapResolutionInternal()
		{
			return 0f;
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600000E RID: 14 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000007")]
		internal Terrain[] users
		{
			[Token(Token = "0x600000E")]
			[Address(RVA = "0x105B6D0", Offset = "0x105AAD0", VA = "0x1105B6D0")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600000F RID: 15 RVA: 0x0000206A File Offset: 0x0000026A
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600000F")]
		[Address(RVA = "0x105B410", Offset = "0x105A810", VA = "0x1105B410")]
		static TerrainData()
		{
		}

		// Token: 0x06000010 RID: 16 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000010")]
		[Address(RVA = "0x105B660", Offset = "0x105AA60", VA = "0x1105B660")]
		private void get_size_Injected(out Vector3 ret)
		{
		}

		// Token: 0x04000001 RID: 1
		[Token(Token = "0x4000001")]
		internal static readonly int k_MaximumResolution;

		// Token: 0x04000002 RID: 2
		[Token(Token = "0x4000002")]
		internal static readonly int k_MinimumDetailResolutionPerPatch;

		// Token: 0x04000003 RID: 3
		[Token(Token = "0x4000003")]
		internal static readonly int k_MaximumDetailResolutionPerPatch;

		// Token: 0x04000004 RID: 4
		[Token(Token = "0x4000004")]
		internal static readonly int k_MaximumDetailPatchCount;

		// Token: 0x04000005 RID: 5
		[Token(Token = "0x4000005")]
		internal static readonly int k_MaximumDetailsPerRes;

		// Token: 0x04000006 RID: 6
		[Token(Token = "0x4000006")]
		internal static readonly int k_MinimumAlphamapResolution;

		// Token: 0x04000007 RID: 7
		[Token(Token = "0x4000007")]
		internal static readonly int k_MaximumAlphamapResolution;

		// Token: 0x04000008 RID: 8
		[Token(Token = "0x4000008")]
		internal static readonly int k_MinimumBaseMapResolution;

		// Token: 0x04000009 RID: 9
		[Token(Token = "0x4000009")]
		internal static readonly int k_MaximumBaseMapResolution;

		// Token: 0x02000005 RID: 5
		[Token(Token = "0x2000005")]
		private enum BoundaryValueType
		{
			// Token: 0x0400000B RID: 11
			[Token(Token = "0x400000B")]
			MaxHeightmapRes,
			// Token: 0x0400000C RID: 12
			[Token(Token = "0x400000C")]
			MinDetailResPerPatch,
			// Token: 0x0400000D RID: 13
			[Token(Token = "0x400000D")]
			MaxDetailResPerPatch,
			// Token: 0x0400000E RID: 14
			[Token(Token = "0x400000E")]
			MaxDetailPatchCount,
			// Token: 0x0400000F RID: 15
			[Token(Token = "0x400000F")]
			MaxDetailsPerRes,
			// Token: 0x04000010 RID: 16
			[Token(Token = "0x4000010")]
			MinAlphamapRes,
			// Token: 0x04000011 RID: 17
			[Token(Token = "0x4000011")]
			MaxAlphamapRes,
			// Token: 0x04000012 RID: 18
			[Token(Token = "0x4000012")]
			MinBaseMapRes,
			// Token: 0x04000013 RID: 19
			[Token(Token = "0x4000013")]
			MaxBaseMapRes
		}
	}
}
