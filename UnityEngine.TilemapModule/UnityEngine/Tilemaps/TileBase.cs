using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine.Tilemaps
{
	// Token: 0x02000005 RID: 5
	[Token(Token = "0x2000005")]
	[RequiredByNativeCode]
	public abstract class TileBase : ScriptableObject
	{
		// Token: 0x06000012 RID: 18 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000012")]
		[Address(RVA = "0x1070740", Offset = "0x106FB40", VA = "0x11070740", Slot = "4")]
		[RequiredByNativeCode]
		public virtual void RefreshTile(Vector3Int position, ITilemap tilemap)
		{
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000013")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
		[RequiredByNativeCode]
		public virtual void GetTileData(Vector3Int position, ITilemap tilemap, ref TileData tileData)
		{
		}

		// Token: 0x06000014 RID: 20 RVA: 0x000020B8 File Offset: 0x000002B8
		[Token(Token = "0x6000014")]
		[Address(RVA = "0x10706B0", Offset = "0x106FAB0", VA = "0x110706B0")]
		private TileData GetTileDataNoRef(Vector3Int position, ITilemap tilemap)
		{
			return default(TileData);
		}

		// Token: 0x06000015 RID: 21 RVA: 0x000020D0 File Offset: 0x000002D0
		[Token(Token = "0x6000015")]
		[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "6")]
		[RequiredByNativeCode]
		public virtual bool GetTileAnimationData(Vector3Int position, ITilemap tilemap, ref TileAnimationData tileAnimationData)
		{
			return default(bool);
		}

		// Token: 0x06000016 RID: 22 RVA: 0x000020E8 File Offset: 0x000002E8
		[Token(Token = "0x6000016")]
		[Address(RVA = "0x1070640", Offset = "0x106FA40", VA = "0x11070640")]
		private TileAnimationData GetTileAnimationDataNoRef(Vector3Int position, ITilemap tilemap)
		{
			return default(TileAnimationData);
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002100 File Offset: 0x00000300
		[Token(Token = "0x6000017")]
		[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "7")]
		[RequiredByNativeCode]
		public virtual bool StartUp(Vector3Int position, ITilemap tilemap, GameObject go)
		{
			return default(bool);
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000018")]
		[Address(RVA = "0x2B5460", Offset = "0x2B4860", VA = "0x102B5460")]
		protected TileBase()
		{
		}
	}
}
