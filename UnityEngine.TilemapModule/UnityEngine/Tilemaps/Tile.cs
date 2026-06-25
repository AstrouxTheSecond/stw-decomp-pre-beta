using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine.Tilemaps
{
	// Token: 0x02000003 RID: 3
	[Token(Token = "0x2000003")]
	[RequiredByNativeCode]
	[Serializable]
	public class Tile : TileBase
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000004 RID: 4 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000005 RID: 5 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000001")]
		public Sprite sprite
		{
			[Token(Token = "0x6000004")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000005")]
			[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
			set
			{
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000006 RID: 6 RVA: 0x00002058 File Offset: 0x00000258
		// (set) Token: 0x06000007 RID: 7 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000002")]
		public Color color
		{
			[Token(Token = "0x6000006")]
			[Address(RVA = "0x48FAC0", Offset = "0x48EEC0", VA = "0x1048FAC0")]
			get
			{
				return default(Color);
			}
			[Token(Token = "0x6000007")]
			[Address(RVA = "0x48FC30", Offset = "0x48F030", VA = "0x1048FC30")]
			set
			{
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000008 RID: 8 RVA: 0x00002070 File Offset: 0x00000270
		// (set) Token: 0x06000009 RID: 9 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000003")]
		public Matrix4x4 transform
		{
			[Token(Token = "0x6000008")]
			[Address(RVA = "0x10708D0", Offset = "0x106FCD0", VA = "0x110708D0")]
			get
			{
				return default(Matrix4x4);
			}
			[Token(Token = "0x6000009")]
			[Address(RVA = "0x1070900", Offset = "0x106FD00", VA = "0x11070900")]
			set
			{
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600000A RID: 10 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x0600000B RID: 11 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000004")]
		public GameObject gameObject
		{
			[Token(Token = "0x600000A")]
			[Address(RVA = "0x2A2E60", Offset = "0x2A2260", VA = "0x102A2E60")]
			get
			{
				return null;
			}
			[Token(Token = "0x600000B")]
			[Address(RVA = "0x285090", Offset = "0x284490", VA = "0x10285090")]
			set
			{
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600000C RID: 12 RVA: 0x00002088 File Offset: 0x00000288
		// (set) Token: 0x0600000D RID: 13 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000005")]
		public TileFlags flags
		{
			[Token(Token = "0x600000C")]
			[Address(RVA = "0x2A2E50", Offset = "0x2A2250", VA = "0x102A2E50")]
			get
			{
				return TileFlags.None;
			}
			[Token(Token = "0x600000D")]
			[Address(RVA = "0x1DBE80", Offset = "0x1DB280", VA = "0x101DBE80")]
			set
			{
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600000E RID: 14 RVA: 0x000020A0 File Offset: 0x000002A0
		// (set) Token: 0x0600000F RID: 15 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000006")]
		public Tile.ColliderType colliderType
		{
			[Token(Token = "0x600000E")]
			[Address(RVA = "0x1FDED0", Offset = "0x1FD2D0", VA = "0x101FDED0")]
			get
			{
				return Tile.ColliderType.None;
			}
			[Token(Token = "0x600000F")]
			[Address(RVA = "0x4A5ED0", Offset = "0x4A52D0", VA = "0x104A5ED0")]
			set
			{
			}
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000010")]
		[Address(RVA = "0x10707D0", Offset = "0x106FBD0", VA = "0x110707D0", Slot = "5")]
		public override void GetTileData(Vector3Int position, ITilemap tilemap, ref TileData tileData)
		{
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000011")]
		[Address(RVA = "0x1070820", Offset = "0x106FC20", VA = "0x11070820")]
		public Tile()
		{
		}

		// Token: 0x04000003 RID: 3
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000003")]
		[SerializeField]
		private Sprite m_Sprite;

		// Token: 0x04000004 RID: 4
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000004")]
		[SerializeField]
		private Color m_Color;

		// Token: 0x04000005 RID: 5
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000005")]
		[SerializeField]
		private Matrix4x4 m_Transform;

		// Token: 0x04000006 RID: 6
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x4000006")]
		[SerializeField]
		private GameObject m_InstancedGameObject;

		// Token: 0x04000007 RID: 7
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x4000007")]
		[SerializeField]
		private TileFlags m_Flags;

		// Token: 0x04000008 RID: 8
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x4000008")]
		[SerializeField]
		private Tile.ColliderType m_ColliderType;

		// Token: 0x02000004 RID: 4
		[Token(Token = "0x2000004")]
		public enum ColliderType
		{
			// Token: 0x0400000A RID: 10
			[Token(Token = "0x400000A")]
			None,
			// Token: 0x0400000B RID: 11
			[Token(Token = "0x400000B")]
			Sprite,
			// Token: 0x0400000C RID: 12
			[Token(Token = "0x400000C")]
			Grid
		}
	}
}
