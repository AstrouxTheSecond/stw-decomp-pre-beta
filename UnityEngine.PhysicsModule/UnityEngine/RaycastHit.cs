using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000007 RID: 7
	[Token(Token = "0x2000007")]
	[UsedByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0xEF50", Offset = "0xE350")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0xEF50", Offset = "0xE350")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0xEF50", Offset = "0xE350")]
	public struct RaycastHit
	{
		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000002 RID: 2 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000002")]
		public Collider collider
		{
			[Token(Token = "0x6000002")]
			[Address(RVA = "0x1065160", Offset = "0x1064560", VA = "0x11065160")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000003 RID: 3 RVA: 0x00002054 File Offset: 0x00000254
		[Token(Token = "0x17000003")]
		public Vector3 point
		{
			[Token(Token = "0x6000003")]
			[Address(RVA = "0xA2B590", Offset = "0xA2A990", VA = "0x10A2B590")]
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000004 RID: 4 RVA: 0x0000206C File Offset: 0x0000026C
		[Token(Token = "0x17000004")]
		public Vector3 normal
		{
			[Token(Token = "0x6000004")]
			[Address(RVA = "0x3B9460", Offset = "0x3B8860", VA = "0x103B9460")]
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000005 RID: 5 RVA: 0x00002084 File Offset: 0x00000284
		[Token(Token = "0x17000005")]
		public float distance
		{
			[Token(Token = "0x6000005")]
			[Address(RVA = "0x1A20E0", Offset = "0x1A14E0", VA = "0x101A20E0")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000006 RID: 6 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000006")]
		public Transform transform
		{
			[Token(Token = "0x6000006")]
			[Address(RVA = "0x10652B0", Offset = "0x10646B0", VA = "0x110652B0")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000007 RID: 7 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000007")]
		public Rigidbody rigidbody
		{
			[Token(Token = "0x6000007")]
			[Address(RVA = "0x1065200", Offset = "0x1064600", VA = "0x11065200")]
			get
			{
				return null;
			}
		}

		// Token: 0x0400001B RID: 27
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400001B")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0xEFD0", Offset = "0xE3D0")]
		internal Vector3 m_Point;

		// Token: 0x0400001C RID: 28
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400001C")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0xF000", Offset = "0xE400")]
		internal Vector3 m_Normal;

		// Token: 0x0400001D RID: 29
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400001D")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x10290", Offset = "0xF690")]
		internal uint m_FaceID;

		// Token: 0x0400001E RID: 30
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400001E")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x10300", Offset = "0xF700")]
		internal float m_Distance;

		// Token: 0x0400001F RID: 31
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400001F")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x103D0", Offset = "0xF7D0")]
		internal Vector2 m_UV;

		// Token: 0x04000020 RID: 32
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000020")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x10430", Offset = "0xF830")]
		internal int m_Collider;
	}
}
