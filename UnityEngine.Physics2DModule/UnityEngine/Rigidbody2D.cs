using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x02000009 RID: 9
	[Token(Token = "0x2000009")]
	[RequireComponent(typeof(Transform))]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x43F10", Offset = "0x43310")]
	public sealed class Rigidbody2D : Component
	{
		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600002E RID: 46 RVA: 0x00002354 File Offset: 0x00000554
		// (set) Token: 0x0600002F RID: 47 RVA: 0x00002172 File Offset: 0x00000372
		[Token(Token = "0x17000007")]
		public Vector2 velocity
		{
			[Token(Token = "0x600002E")]
			[Address(RVA = "0x106D030", Offset = "0x106C430", VA = "0x1106D030")]
			get
			{
				return default(Vector2);
			}
			[Token(Token = "0x600002F")]
			[Address(RVA = "0x106D210", Offset = "0x106C610", VA = "0x1106D210")]
			set
			{
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000030 RID: 48 RVA: 0x0000236C File Offset: 0x0000056C
		// (set) Token: 0x06000031 RID: 49 RVA: 0x00002172 File Offset: 0x00000372
		[Token(Token = "0x17000008")]
		public float angularVelocity
		{
			[Token(Token = "0x6000030")]
			[Address(RVA = "0x106CF10", Offset = "0x106C310", VA = "0x1106CF10")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000031")]
			[Address(RVA = "0x106D0B0", Offset = "0x106C4B0", VA = "0x1106D0B0")]
			set
			{
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000032 RID: 50 RVA: 0x00002384 File Offset: 0x00000584
		// (set) Token: 0x06000033 RID: 51 RVA: 0x00002172 File Offset: 0x00000372
		[Token(Token = "0x17000009")]
		public float drag
		{
			[Token(Token = "0x6000032")]
			[Address(RVA = "0x106CF70", Offset = "0x106C370", VA = "0x1106CF70")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000033")]
			[Address(RVA = "0x106D120", Offset = "0x106C520", VA = "0x1106D120")]
			set
			{
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000034 RID: 52 RVA: 0x0000239C File Offset: 0x0000059C
		// (set) Token: 0x06000035 RID: 53 RVA: 0x00002172 File Offset: 0x00000372
		[Token(Token = "0x1700000A")]
		public float angularDrag
		{
			[Token(Token = "0x6000034")]
			[Address(RVA = "0x106CEE0", Offset = "0x106C2E0", VA = "0x1106CEE0")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000035")]
			[Address(RVA = "0x106D070", Offset = "0x106C470", VA = "0x1106D070")]
			set
			{
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000036 RID: 54 RVA: 0x000023B4 File Offset: 0x000005B4
		// (set) Token: 0x06000037 RID: 55 RVA: 0x00002172 File Offset: 0x00000372
		[Token(Token = "0x1700000B")]
		public float gravityScale
		{
			[Token(Token = "0x6000036")]
			[Address(RVA = "0x106CFA0", Offset = "0x106C3A0", VA = "0x1106CFA0")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000037")]
			[Address(RVA = "0x106D160", Offset = "0x106C560", VA = "0x1106D160")]
			set
			{
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000038 RID: 56 RVA: 0x000023CC File Offset: 0x000005CC
		// (set) Token: 0x06000039 RID: 57 RVA: 0x00002172 File Offset: 0x00000372
		[Token(Token = "0x1700000C")]
		public RigidbodyType2D bodyType
		{
			[Token(Token = "0x6000038")]
			[Address(RVA = "0x106CF40", Offset = "0x106C340", VA = "0x1106CF40")]
			get
			{
				return RigidbodyType2D.Dynamic;
			}
			[Token(Token = "0x6000039")]
			[Address(RVA = "0x106D0F0", Offset = "0x106C4F0", VA = "0x1106D0F0")]
			[NativeMethod]
			set
			{
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600003A RID: 58 RVA: 0x000023E4 File Offset: 0x000005E4
		// (set) Token: 0x0600003B RID: 59 RVA: 0x00002172 File Offset: 0x00000372
		[Token(Token = "0x1700000D")]
		public bool isKinematic
		{
			[Token(Token = "0x600003A")]
			[Address(RVA = "0x106CFD0", Offset = "0x106C3D0", VA = "0x1106CFD0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x600003B")]
			[Address(RVA = "0x106D1A0", Offset = "0x106C5A0", VA = "0x1106D1A0")]
			set
			{
			}
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00002172 File Offset: 0x00000372
		[Token(Token = "0x600003C")]
		[Address(RVA = "0x106D000", Offset = "0x106C400", VA = "0x1106D000")]
		private void get_velocity_Injected(out Vector2 ret)
		{
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00002172 File Offset: 0x00000372
		[Token(Token = "0x600003D")]
		[Address(RVA = "0x106D1E0", Offset = "0x106C5E0", VA = "0x1106D1E0")]
		private void set_velocity_Injected(ref Vector2 value)
		{
		}
	}
}
