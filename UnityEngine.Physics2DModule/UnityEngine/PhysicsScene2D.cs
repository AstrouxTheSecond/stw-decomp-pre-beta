using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x02000002 RID: 2
	[Token(Token = "0x2000002")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x40B70", Offset = "0x3FF70")]
	public struct PhysicsScene2D : IEquatable<PhysicsScene2D>
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000001")]
		[Address(RVA = "0x106CD30", Offset = "0x106C130", VA = "0x1106CD30", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002054 File Offset: 0x00000254
		[Token(Token = "0x6000002")]
		[Address(RVA = "0x306660", Offset = "0x305A60", VA = "0x10306660", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x06000003 RID: 3 RVA: 0x0000206C File Offset: 0x0000026C
		[Token(Token = "0x6000003")]
		[Address(RVA = "0x106C720", Offset = "0x106BB20", VA = "0x1106C720", Slot = "0")]
		public override bool Equals(object other)
		{
			return default(bool);
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002084 File Offset: 0x00000284
		[Token(Token = "0x6000004")]
		[Address(RVA = "0x82E9D0", Offset = "0x82DDD0", VA = "0x1082E9D0", Slot = "4")]
		public bool Equals(PhysicsScene2D other)
		{
			return default(bool);
		}

		// Token: 0x06000005 RID: 5 RVA: 0x0000209C File Offset: 0x0000029C
		[Token(Token = "0x6000005")]
		[Address(RVA = "0x106CA80", Offset = "0x106BE80", VA = "0x1106CA80")]
		public RaycastHit2D Raycast(Vector2 origin, Vector2 direction, float distance, [Attribute(Name = "DefaultValueAttribute", RVA = "0x40CD0", Offset = "0x400D0")] int layerMask = -5)
		{
			return default(RaycastHit2D);
		}

		// Token: 0x06000006 RID: 6 RVA: 0x000020B4 File Offset: 0x000002B4
		[Token(Token = "0x6000006")]
		[Address(RVA = "0x106CC70", Offset = "0x106C070", VA = "0x1106CC70")]
		public RaycastHit2D Raycast(Vector2 origin, Vector2 direction, float distance, ContactFilter2D contactFilter)
		{
			return default(RaycastHit2D);
		}

		// Token: 0x06000007 RID: 7 RVA: 0x000020CC File Offset: 0x000002CC
		[Token(Token = "0x6000007")]
		[Address(RVA = "0x106CA20", Offset = "0x106BE20", VA = "0x1106CA20")]
		[NativeMethod]
		[Attribute(Name = "StaticAccessorAttribute", RVA = "0x40DE0", Offset = "0x401E0")]
		[Attribute(Name = "NativeMethodAttribute", RVA = "0x40DE0", Offset = "0x401E0")]
		private static RaycastHit2D Raycast_Internal(PhysicsScene2D physicsScene, Vector2 origin, Vector2 direction, float distance, ContactFilter2D contactFilter)
		{
			return default(RaycastHit2D);
		}

		// Token: 0x06000008 RID: 8 RVA: 0x000020E4 File Offset: 0x000002E4
		[Token(Token = "0x6000008")]
		[Address(RVA = "0x106CBF0", Offset = "0x106BFF0", VA = "0x1106CBF0")]
		public int Raycast(Vector2 origin, Vector2 direction, float distance, ContactFilter2D contactFilter, RaycastHit2D[] results)
		{
			return 0;
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000020FC File Offset: 0x000002FC
		[Token(Token = "0x6000009")]
		[Address(RVA = "0x106C900", Offset = "0x106BD00", VA = "0x1106C900")]
		[NativeMethod]
		[Attribute(Name = "StaticAccessorAttribute", RVA = "0x40F40", Offset = "0x40340")]
		[Attribute(Name = "NativeMethodAttribute", RVA = "0x40F40", Offset = "0x40340")]
		private static int RaycastArray_Internal(PhysicsScene2D physicsScene, Vector2 origin, Vector2 direction, float distance, ContactFilter2D contactFilter, [NotNull] RaycastHit2D[] results)
		{
			return 0;
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002114 File Offset: 0x00000314
		[Token(Token = "0x600000A")]
		[Address(RVA = "0x106CB70", Offset = "0x106BF70", VA = "0x1106CB70")]
		public int Raycast(Vector2 origin, Vector2 direction, float distance, ContactFilter2D contactFilter, List<RaycastHit2D> results)
		{
			return 0;
		}

		// Token: 0x0600000B RID: 11 RVA: 0x0000212C File Offset: 0x0000032C
		[Token(Token = "0x600000B")]
		[Address(RVA = "0x106C990", Offset = "0x106BD90", VA = "0x1106C990")]
		[NativeMethod]
		[Attribute(Name = "NativeMethodAttribute", RVA = "0x41130", Offset = "0x40530")]
		[Attribute(Name = "StaticAccessorAttribute", RVA = "0x41130", Offset = "0x40530")]
		private static int RaycastList_Internal(PhysicsScene2D physicsScene, Vector2 origin, Vector2 direction, float distance, ContactFilter2D contactFilter, [NotNull] List<RaycastHit2D> results)
		{
			return 0;
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002144 File Offset: 0x00000344
		[Token(Token = "0x600000C")]
		[Address(RVA = "0x106C820", Offset = "0x106BC20", VA = "0x1106C820")]
		public int GetRayIntersection(Ray ray, float distance, RaycastHit2D[] results, [Attribute(Name = "DefaultValueAttribute", RVA = "0x40CD0", Offset = "0x400D0")] int layerMask = -5)
		{
			return 0;
		}

		// Token: 0x0600000D RID: 13 RVA: 0x0000215C File Offset: 0x0000035C
		[Token(Token = "0x600000D")]
		[Address(RVA = "0x106C7D0", Offset = "0x106BBD0", VA = "0x1106C7D0")]
		[NativeMethod]
		[Attribute(Name = "NativeMethodAttribute", RVA = "0x414B0", Offset = "0x408B0")]
		[Attribute(Name = "StaticAccessorAttribute", RVA = "0x414B0", Offset = "0x408B0")]
		private static int GetRayIntersectionArray_Internal(PhysicsScene2D physicsScene, Vector3 origin, Vector3 direction, float distance, int layerMask, [NotNull] RaycastHit2D[] results)
		{
			return 0;
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002172 File Offset: 0x00000372
		[Token(Token = "0x600000E")]
		[Address(RVA = "0x106C9E0", Offset = "0x106BDE0", VA = "0x1106C9E0")]
		private static void Raycast_Internal_Injected(ref PhysicsScene2D physicsScene, ref Vector2 origin, ref Vector2 direction, float distance, ref ContactFilter2D contactFilter, out RaycastHit2D ret)
		{
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002174 File Offset: 0x00000374
		[Token(Token = "0x600000F")]
		[Address(RVA = "0x106C8C0", Offset = "0x106BCC0", VA = "0x1106C8C0")]
		private static int RaycastArray_Internal_Injected(ref PhysicsScene2D physicsScene, ref Vector2 origin, ref Vector2 direction, float distance, ref ContactFilter2D contactFilter, RaycastHit2D[] results)
		{
			return 0;
		}

		// Token: 0x06000010 RID: 16 RVA: 0x0000218C File Offset: 0x0000038C
		[Token(Token = "0x6000010")]
		[Address(RVA = "0x106C950", Offset = "0x106BD50", VA = "0x1106C950")]
		private static int RaycastList_Internal_Injected(ref PhysicsScene2D physicsScene, ref Vector2 origin, ref Vector2 direction, float distance, ref ContactFilter2D contactFilter, List<RaycastHit2D> results)
		{
			return 0;
		}

		// Token: 0x06000011 RID: 17 RVA: 0x000021A4 File Offset: 0x000003A4
		[Token(Token = "0x6000011")]
		[Address(RVA = "0x106C790", Offset = "0x106BB90", VA = "0x1106C790")]
		private static int GetRayIntersectionArray_Internal_Injected(ref PhysicsScene2D physicsScene, ref Vector3 origin, ref Vector3 direction, float distance, int layerMask, RaycastHit2D[] results)
		{
			return 0;
		}

		// Token: 0x04000001 RID: 1
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000001")]
		private int m_Handle;
	}
}
