using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000002 RID: 2
	[Token(Token = "0x2000002")]
	[UsedByNativeCode]
	[Attribute(Name = "StaticAccessorAttribute", RVA = "0x192A0", Offset = "0x186A0")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x192A0", Offset = "0x186A0")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x192A0", Offset = "0x186A0")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x192A0", Offset = "0x186A0")]
	public sealed class Terrain : Behaviour
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000001")]
		public TerrainData terrainData
		{
			[Token(Token = "0x6000001")]
			[Address(RVA = "0x105D480", Offset = "0x105C880", VA = "0x1105D480")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000002 RID: 2 RVA: 0x00002054 File Offset: 0x00000254
		// (set) Token: 0x06000003 RID: 3 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x17000002")]
		public float detailObjectDensity
		{
			[Token(Token = "0x6000002")]
			[Address(RVA = "0x105D420", Offset = "0x105C820", VA = "0x1105D420")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000003")]
			[Address(RVA = "0x105D4B0", Offset = "0x105C8B0", VA = "0x1105D4B0")]
			set
			{
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000004 RID: 4 RVA: 0x0000206C File Offset: 0x0000026C
		[Token(Token = "0x17000003")]
		public bool allowAutoConnect
		{
			[Token(Token = "0x6000004")]
			[Address(RVA = "0x105D3F0", Offset = "0x105C7F0", VA = "0x1105D3F0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000005 RID: 5 RVA: 0x00002084 File Offset: 0x00000284
		[Token(Token = "0x17000004")]
		public int groupingID
		{
			[Token(Token = "0x6000005")]
			[Address(RVA = "0x105D450", Offset = "0x105C850", VA = "0x1105D450")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000006 RID: 6 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000006")]
		[Address(RVA = "0x105D390", Offset = "0x105C790", VA = "0x1105D390")]
		public void SetNeighbors(Terrain left, Terrain top, Terrain right, Terrain bottom)
		{
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000007 RID: 7 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000005")]
		[NativeProperty]
		public static Terrain[] activeTerrains
		{
			[Token(Token = "0x6000007")]
			[Address(RVA = "0x105D3D0", Offset = "0x105C7D0", VA = "0x1105D3D0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000008 RID: 8 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000008")]
		[Address(RVA = "0xA24160", Offset = "0xA23560", VA = "0x10A24160")]
		public Terrain()
		{
		}
	}
}
