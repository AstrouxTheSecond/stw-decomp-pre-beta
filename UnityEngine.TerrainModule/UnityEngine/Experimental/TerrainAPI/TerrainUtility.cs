using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine.Experimental.TerrainAPI
{
	// Token: 0x0200000A RID: 10
	[Token(Token = "0x200000A")]
	public static class TerrainUtility
	{
		// Token: 0x0600001B RID: 27 RVA: 0x000020E4 File Offset: 0x000002E4
		[Token(Token = "0x600001B")]
		[Address(RVA = "0x105D330", Offset = "0x105C730", VA = "0x1105D330")]
		internal static bool HasValidTerrains()
		{
			return default(bool);
		}

		// Token: 0x0600001C RID: 28 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600001C")]
		[Address(RVA = "0x105D020", Offset = "0x105C420", VA = "0x1105D020")]
		internal static void ClearConnectivity()
		{
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600001D")]
		[Address(RVA = "0x105D0C0", Offset = "0x105C4C0", VA = "0x1105D0C0")]
		internal static TerrainUtility.TerrainGroups CollectTerrains(bool onlyAutoConnectedTerrains = true)
		{
			return null;
		}

		// Token: 0x0600001E RID: 30 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600001E")]
		[Address(RVA = "0x105CC40", Offset = "0x105C040", VA = "0x1105CC40")]
		[RequiredByNativeCode]
		public static void AutoConnect()
		{
		}

		// Token: 0x0200000B RID: 11
		[Token(Token = "0x200000B")]
		public class TerrainMap
		{
			// Token: 0x0600001F RID: 31 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600001F")]
			[Address(RVA = "0x105BEE0", Offset = "0x105B2E0", VA = "0x1105BEE0")]
			public Terrain GetTerrain(int tileX, int tileZ)
			{
				return null;
			}

			// Token: 0x06000020 RID: 32 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000020")]
			[Address(RVA = "0x105BBC0", Offset = "0x105AFC0", VA = "0x1105BBC0")]
			public static TerrainUtility.TerrainMap CreateFromPlacement(Terrain originTerrain, [Optional] TerrainUtility.TerrainMap.TerrainFilter filter, bool fullValidation = true)
			{
				return null;
			}

			// Token: 0x06000021 RID: 33 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000021")]
			[Address(RVA = "0x105B8F0", Offset = "0x105ACF0", VA = "0x1105B8F0")]
			public static TerrainUtility.TerrainMap CreateFromPlacement(Vector2 gridOrigin, Vector2 gridSize, [Optional] TerrainUtility.TerrainMap.TerrainFilter filter, bool fullValidation = true)
			{
				return null;
			}

			// Token: 0x06000022 RID: 34 RVA: 0x0000206A File Offset: 0x0000026A
			[Token(Token = "0x6000022")]
			[Address(RVA = "0x105CBE0", Offset = "0x105BFE0", VA = "0x1105CBE0")]
			public TerrainMap()
			{
			}

			// Token: 0x06000023 RID: 35 RVA: 0x0000206A File Offset: 0x0000026A
			[Token(Token = "0x6000023")]
			[Address(RVA = "0x105B740", Offset = "0x105AB40", VA = "0x1105B740")]
			private void AddTerrainInternal(int x, int z, Terrain terrain)
			{
			}

			// Token: 0x06000024 RID: 36 RVA: 0x000020FC File Offset: 0x000002FC
			[Token(Token = "0x6000024")]
			[Address(RVA = "0x105BF40", Offset = "0x105B340", VA = "0x1105BF40")]
			private bool TryToAddTerrain(int tileX, int tileZ, Terrain terrain)
			{
				return default(bool);
			}

			// Token: 0x06000025 RID: 37 RVA: 0x0000206A File Offset: 0x0000026A
			[Token(Token = "0x6000025")]
			[Address(RVA = "0x105C1D0", Offset = "0x105B5D0", VA = "0x1105C1D0")]
			private void ValidateTerrain(int tileX, int tileZ)
			{
			}

			// Token: 0x06000026 RID: 38 RVA: 0x00002114 File Offset: 0x00000314
			[Token(Token = "0x6000026")]
			[Address(RVA = "0x105CA90", Offset = "0x105BE90", VA = "0x1105CA90")]
			private TerrainUtility.TerrainMap.ErrorCode Validate()
			{
				return TerrainUtility.TerrainMap.ErrorCode.OK;
			}

			// Token: 0x04000016 RID: 22
			[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000016")]
			private Vector3 m_patchSize;

			// Token: 0x04000017 RID: 23
			[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4000017")]
			public TerrainUtility.TerrainMap.ErrorCode m_errorCode;

			// Token: 0x04000018 RID: 24
			[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000018")]
			public Dictionary<TerrainUtility.TerrainMap.TileCoord, Terrain> m_terrainTiles;

			// Token: 0x0200000C RID: 12
			// (Invoke) Token: 0x06000028 RID: 40
			[Token(Token = "0x200000C")]
			public delegate bool TerrainFilter(Terrain terrain);

			// Token: 0x0200000D RID: 13
			[Token(Token = "0x200000D")]
			public struct TileCoord
			{
				// Token: 0x0600002B RID: 43 RVA: 0x0000206A File Offset: 0x0000026A
				[Token(Token = "0x600002B")]
				[Address(RVA = "0x1D0760", Offset = "0x1CFB60", VA = "0x101D0760")]
				public TileCoord(int tileX, int tileZ)
				{
				}

				// Token: 0x04000019 RID: 25
				[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
				[Token(Token = "0x4000019")]
				public readonly int tileX;

				// Token: 0x0400001A RID: 26
				[Cpp2IlInjected.FieldOffset(Offset = "0x4")]
				[Token(Token = "0x400001A")]
				public readonly int tileZ;
			}

			// Token: 0x0200000E RID: 14
			[Token(Token = "0x200000E")]
			public enum ErrorCode
			{
				// Token: 0x0400001C RID: 28
				[Token(Token = "0x400001C")]
				OK,
				// Token: 0x0400001D RID: 29
				[Token(Token = "0x400001D")]
				Overlapping,
				// Token: 0x0400001E RID: 30
				[Token(Token = "0x400001E")]
				SizeMismatch = 4,
				// Token: 0x0400001F RID: 31
				[Token(Token = "0x400001F")]
				EdgeAlignmentMismatch = 8
			}

			// Token: 0x0200000F RID: 15
			[Token(Token = "0x200000F")]
			[CompilerGenerated]
			private sealed class <>c__DisplayClass4_0
			{
				// Token: 0x0600002C RID: 44 RVA: 0x0000206A File Offset: 0x0000026A
				[Token(Token = "0x600002C")]
				[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
				public <>c__DisplayClass4_0()
				{
				}

				// Token: 0x0600002D RID: 45 RVA: 0x0000212C File Offset: 0x0000032C
				[Token(Token = "0x600002D")]
				[Address(RVA = "0x105DA20", Offset = "0x105CE20", VA = "0x1105DA20")]
				internal bool <CreateFromPlacement>b__0(Terrain x)
				{
					return default(bool);
				}

				// Token: 0x04000020 RID: 32
				[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
				[Token(Token = "0x4000020")]
				public int groupID;
			}
		}

		// Token: 0x02000010 RID: 16
		[Token(Token = "0x2000010")]
		public class TerrainGroups : Dictionary<int, TerrainUtility.TerrainMap>
		{
			// Token: 0x0600002E RID: 46 RVA: 0x0000206A File Offset: 0x0000026A
			[Token(Token = "0x600002E")]
			[Address(RVA = "0x105B700", Offset = "0x105AB00", VA = "0x1105B700")]
			public TerrainGroups()
			{
			}
		}

		// Token: 0x02000011 RID: 17
		[Token(Token = "0x2000011")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass4_0
		{
			// Token: 0x0600002F RID: 47 RVA: 0x0000206A File Offset: 0x0000026A
			[Token(Token = "0x600002F")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass4_0()
			{
			}

			// Token: 0x04000021 RID: 33
			[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000021")]
			public bool onlyAutoConnectedTerrains;
		}

		// Token: 0x02000012 RID: 18
		[Token(Token = "0x2000012")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass4_1
		{
			// Token: 0x06000030 RID: 48 RVA: 0x0000206A File Offset: 0x0000026A
			[Token(Token = "0x6000030")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass4_1()
			{
			}

			// Token: 0x06000031 RID: 49 RVA: 0x00002144 File Offset: 0x00000344
			[Token(Token = "0x6000031")]
			[Address(RVA = "0x105DA60", Offset = "0x105CE60", VA = "0x1105DA60")]
			internal bool <CollectTerrains>b__0(Terrain x)
			{
				return default(bool);
			}

			// Token: 0x04000022 RID: 34
			[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000022")]
			public Terrain t;

			// Token: 0x04000023 RID: 35
			[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000023")]
			public TerrainUtility.<>c__DisplayClass4_0 CS$<>8__locals1;
		}
	}
}
