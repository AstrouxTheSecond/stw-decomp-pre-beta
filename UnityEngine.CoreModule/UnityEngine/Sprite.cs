using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020000F2 RID: 242
	[Token(Token = "0x20000F2")]
	[ExcludeFromPreset]
	[NativeType]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x20600", Offset = "0x1FA00")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x20600", Offset = "0x1FA00")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x20600", Offset = "0x1FA00")]
	[Attribute(Name = "NativeTypeAttribute", RVA = "0x20600", Offset = "0x1FA00")]
	public sealed class Sprite : Object
	{
		// Token: 0x060006AC RID: 1708 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006AC")]
		[Address(RVA = "0xCA41B0", Offset = "0xCA35B0", VA = "0x10CA41B0")]
		[RequiredByNativeCode]
		private Sprite()
		{
		}

		// Token: 0x060006AD RID: 1709 RVA: 0x00005D30 File Offset: 0x00003F30
		[Token(Token = "0x60006AD")]
		[Address(RVA = "0xCA40A0", Offset = "0xCA34A0", VA = "0x10CA40A0")]
		internal int GetPackingMode()
		{
			return 0;
		}

		// Token: 0x060006AE RID: 1710 RVA: 0x00005D48 File Offset: 0x00003F48
		[Token(Token = "0x60006AE")]
		[Address(RVA = "0xCA4070", Offset = "0xCA3470", VA = "0x10CA4070")]
		internal int GetPacked()
		{
			return 0;
		}

		// Token: 0x060006AF RID: 1711 RVA: 0x00005D60 File Offset: 0x00003F60
		[Token(Token = "0x60006AF")]
		[Address(RVA = "0xCA4170", Offset = "0xCA3570", VA = "0x10CA4170")]
		internal Rect GetTextureRect()
		{
			return default(Rect);
		}

		// Token: 0x060006B0 RID: 1712 RVA: 0x00005D78 File Offset: 0x00003F78
		[Token(Token = "0x60006B0")]
		[Address(RVA = "0xCA3FC0", Offset = "0xCA33C0", VA = "0x10CA3FC0")]
		internal Vector4 GetInnerUVs()
		{
			return default(Vector4);
		}

		// Token: 0x060006B1 RID: 1713 RVA: 0x00005D90 File Offset: 0x00003F90
		[Token(Token = "0x60006B1")]
		[Address(RVA = "0xCA4030", Offset = "0xCA3430", VA = "0x10CA4030")]
		internal Vector4 GetOuterUVs()
		{
			return default(Vector4);
		}

		// Token: 0x060006B2 RID: 1714 RVA: 0x00005DA8 File Offset: 0x00003FA8
		[Token(Token = "0x60006B2")]
		[Address(RVA = "0xCA4100", Offset = "0xCA3500", VA = "0x10CA4100")]
		internal Vector4 GetPadding()
		{
			return default(Vector4);
		}

		// Token: 0x060006B3 RID: 1715 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60006B3")]
		[Address(RVA = "0xCA3890", Offset = "0xCA2C90", VA = "0x10CA3890")]
		[FreeFunction]
		internal static Sprite CreateSprite(Texture2D texture, Rect rect, Vector2 pivot, float pixelsPerUnit, uint extrude, SpriteMeshType meshType, Vector4 border, bool generateFallbackPhysicsShape)
		{
			return null;
		}

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x060006B4 RID: 1716 RVA: 0x00005DC0 File Offset: 0x00003FC0
		[Token(Token = "0x17000178")]
		public Bounds bounds
		{
			[Token(Token = "0x60006B4")]
			[Address(RVA = "0xCA42D0", Offset = "0xCA36D0", VA = "0x10CA42D0")]
			get
			{
				return default(Bounds);
			}
		}

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x060006B5 RID: 1717 RVA: 0x00005DD8 File Offset: 0x00003FD8
		[Token(Token = "0x17000179")]
		public Rect rect
		{
			[Token(Token = "0x60006B5")]
			[Address(RVA = "0xCA4410", Offset = "0xCA3810", VA = "0x10CA4410")]
			get
			{
				return default(Rect);
			}
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x060006B6 RID: 1718 RVA: 0x00005DF0 File Offset: 0x00003FF0
		[Token(Token = "0x1700017A")]
		public Vector4 border
		{
			[Token(Token = "0x60006B6")]
			[Address(RVA = "0xCA4260", Offset = "0xCA3660", VA = "0x10CA4260")]
			get
			{
				return default(Vector4);
			}
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x060006B7 RID: 1719 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700017B")]
		public Texture2D texture
		{
			[Token(Token = "0x60006B7")]
			[Address(RVA = "0xCA4510", Offset = "0xCA3910", VA = "0x10CA4510")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x060006B8 RID: 1720 RVA: 0x00005E08 File Offset: 0x00004008
		[Token(Token = "0x1700017C")]
		public float pixelsPerUnit
		{
			[Token(Token = "0x60006B8")]
			[Address(RVA = "0xCA43B0", Offset = "0xCA37B0", VA = "0x10CA43B0")]
			[NativeMethod]
			get
			{
				return 0f;
			}
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x060006B9 RID: 1721 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700017D")]
		public Texture2D associatedAlphaSplitTexture
		{
			[Token(Token = "0x60006B9")]
			[Address(RVA = "0xCA4200", Offset = "0xCA3600", VA = "0x10CA4200")]
			[NativeMethod]
			get
			{
				return null;
			}
		}

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x060006BA RID: 1722 RVA: 0x00005E20 File Offset: 0x00004020
		[Token(Token = "0x1700017E")]
		public Vector2 pivot
		{
			[Token(Token = "0x60006BA")]
			[Address(RVA = "0xCA4370", Offset = "0xCA3770", VA = "0x10CA4370")]
			[NativeMethod]
			get
			{
				return default(Vector2);
			}
		}

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x060006BB RID: 1723 RVA: 0x00005E38 File Offset: 0x00004038
		[Token(Token = "0x1700017F")]
		public bool packed
		{
			[Token(Token = "0x60006BB")]
			[Address(RVA = "0xCA4310", Offset = "0xCA3710", VA = "0x10CA4310")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x060006BC RID: 1724 RVA: 0x00005E50 File Offset: 0x00004050
		[Token(Token = "0x17000180")]
		public SpritePackingMode packingMode
		{
			[Token(Token = "0x60006BC")]
			[Address(RVA = "0xCA40A0", Offset = "0xCA34A0", VA = "0x10CA40A0")]
			get
			{
				return SpritePackingMode.Tight;
			}
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x060006BD RID: 1725 RVA: 0x00005E68 File Offset: 0x00004068
		[Token(Token = "0x17000181")]
		public Rect textureRect
		{
			[Token(Token = "0x60006BD")]
			[Address(RVA = "0xCA4450", Offset = "0xCA3850", VA = "0x10CA4450")]
			get
			{
				return default(Rect);
			}
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x060006BE RID: 1726 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000182")]
		public Vector2[] vertices
		{
			[Token(Token = "0x60006BE")]
			[Address(RVA = "0xCA45A0", Offset = "0xCA39A0", VA = "0x10CA45A0")]
			[FreeFunction]
			get
			{
				return null;
			}
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x060006BF RID: 1727 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000183")]
		public ushort[] triangles
		{
			[Token(Token = "0x60006BF")]
			[Address(RVA = "0xCA4540", Offset = "0xCA3940", VA = "0x10CA4540")]
			[FreeFunction]
			get
			{
				return null;
			}
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x060006C0 RID: 1728 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000184")]
		public Vector2[] uv
		{
			[Token(Token = "0x60006C0")]
			[Address(RVA = "0xCA4570", Offset = "0xCA3970", VA = "0x10CA4570")]
			[FreeFunction]
			get
			{
				return null;
			}
		}

		// Token: 0x060006C1 RID: 1729 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60006C1")]
		[Address(RVA = "0xCA3C60", Offset = "0xCA3060", VA = "0x10CA3C60")]
		public static Sprite Create(Texture2D texture, Rect rect, Vector2 pivot, float pixelsPerUnit, uint extrude, SpriteMeshType meshType, Vector4 border, bool generateFallbackPhysicsShape)
		{
			return null;
		}

		// Token: 0x060006C2 RID: 1730 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60006C2")]
		[Address(RVA = "0xCA38E0", Offset = "0xCA2CE0", VA = "0x10CA38E0")]
		public static Sprite Create(Texture2D texture, Rect rect, Vector2 pivot, float pixelsPerUnit, uint extrude, SpriteMeshType meshType, Vector4 border)
		{
			return null;
		}

		// Token: 0x060006C3 RID: 1731 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60006C3")]
		[Address(RVA = "0xCA3AC0", Offset = "0xCA2EC0", VA = "0x10CA3AC0")]
		public static Sprite Create(Texture2D texture, Rect rect, Vector2 pivot, float pixelsPerUnit, uint extrude, SpriteMeshType meshType)
		{
			return null;
		}

		// Token: 0x060006C4 RID: 1732 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60006C4")]
		[Address(RVA = "0xCA3B90", Offset = "0xCA2F90", VA = "0x10CA3B90")]
		public static Sprite Create(Texture2D texture, Rect rect, Vector2 pivot, float pixelsPerUnit, uint extrude)
		{
			return null;
		}

		// Token: 0x060006C5 RID: 1733 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60006C5")]
		[Address(RVA = "0xCA3930", Offset = "0xCA2D30", VA = "0x10CA3930")]
		public static Sprite Create(Texture2D texture, Rect rect, Vector2 pivot, float pixelsPerUnit)
		{
			return null;
		}

		// Token: 0x060006C6 RID: 1734 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60006C6")]
		[Address(RVA = "0xCA3A00", Offset = "0xCA2E00", VA = "0x10CA3A00")]
		public static Sprite Create(Texture2D texture, Rect rect, Vector2 pivot)
		{
			return null;
		}

		// Token: 0x060006C7 RID: 1735 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006C7")]
		[Address(RVA = "0xCA4140", Offset = "0xCA3540", VA = "0x10CA4140")]
		private void GetTextureRect_Injected(out Rect ret)
		{
		}

		// Token: 0x060006C8 RID: 1736 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006C8")]
		[Address(RVA = "0xCA3F90", Offset = "0xCA3390", VA = "0x10CA3F90")]
		private void GetInnerUVs_Injected(out Vector4 ret)
		{
		}

		// Token: 0x060006C9 RID: 1737 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006C9")]
		[Address(RVA = "0xCA4000", Offset = "0xCA3400", VA = "0x10CA4000")]
		private void GetOuterUVs_Injected(out Vector4 ret)
		{
		}

		// Token: 0x060006CA RID: 1738 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006CA")]
		[Address(RVA = "0xCA40D0", Offset = "0xCA34D0", VA = "0x10CA40D0")]
		private void GetPadding_Injected(out Vector4 ret)
		{
		}

		// Token: 0x060006CB RID: 1739 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60006CB")]
		[Address(RVA = "0xCA3840", Offset = "0xCA2C40", VA = "0x10CA3840")]
		private static Sprite CreateSprite_Injected(Texture2D texture, ref Rect rect, ref Vector2 pivot, float pixelsPerUnit, uint extrude, SpriteMeshType meshType, ref Vector4 border, bool generateFallbackPhysicsShape)
		{
			return null;
		}

		// Token: 0x060006CC RID: 1740 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006CC")]
		[Address(RVA = "0xCA42A0", Offset = "0xCA36A0", VA = "0x10CA42A0")]
		private void get_bounds_Injected(out Bounds ret)
		{
		}

		// Token: 0x060006CD RID: 1741 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006CD")]
		[Address(RVA = "0xCA43E0", Offset = "0xCA37E0", VA = "0x10CA43E0")]
		private void get_rect_Injected(out Rect ret)
		{
		}

		// Token: 0x060006CE RID: 1742 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006CE")]
		[Address(RVA = "0xCA4230", Offset = "0xCA3630", VA = "0x10CA4230")]
		private void get_border_Injected(out Vector4 ret)
		{
		}

		// Token: 0x060006CF RID: 1743 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006CF")]
		[Address(RVA = "0xCA4340", Offset = "0xCA3740", VA = "0x10CA4340")]
		private void get_pivot_Injected(out Vector2 ret)
		{
		}
	}
}
