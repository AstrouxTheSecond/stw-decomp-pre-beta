using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Internal;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000003 RID: 3
	[Token(Token = "0x2000003")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x41680", Offset = "0x40A80")]
	[Attribute(Name = "StaticAccessorAttribute", RVA = "0x41680", Offset = "0x40A80")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x41680", Offset = "0x40A80")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x41680", Offset = "0x40A80")]
	public class Physics2D
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000012 RID: 18 RVA: 0x000021BC File Offset: 0x000003BC
		[Token(Token = "0x17000001")]
		public static PhysicsScene2D defaultPhysicsScene
		{
			[Token(Token = "0x6000012")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20")]
			get
			{
				return default(PhysicsScene2D);
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000013 RID: 19 RVA: 0x000021D4 File Offset: 0x000003D4
		[Token(Token = "0x17000002")]
		[Attribute(Name = "StaticAccessorAttribute", RVA = "0x42370", Offset = "0x41770")]
		public static bool queriesHitTriggers
		{
			[Token(Token = "0x6000013")]
			[Address(RVA = "0x106C700", Offset = "0x106BB00", VA = "0x1106C700")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000014 RID: 20 RVA: 0x000021EC File Offset: 0x000003EC
		[Token(Token = "0x6000014")]
		[Address(RVA = "0x106C610", Offset = "0x106BA10", VA = "0x1106C610")]
		[ExcludeFromDocs]
		public static RaycastHit2D Raycast(Vector2 origin, Vector2 direction)
		{
			return default(RaycastHit2D);
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002204 File Offset: 0x00000404
		[Token(Token = "0x6000015")]
		[Address(RVA = "0x106C140", Offset = "0x106B540", VA = "0x1106C140")]
		[ExcludeFromDocs]
		public static RaycastHit2D Raycast(Vector2 origin, Vector2 direction, float distance)
		{
			return default(RaycastHit2D);
		}

		// Token: 0x06000016 RID: 22 RVA: 0x0000221C File Offset: 0x0000041C
		[Token(Token = "0x6000016")]
		[Address(RVA = "0x106C510", Offset = "0x106B910", VA = "0x1106C510")]
		[RequiredByNativeCode]
		[ExcludeFromDocs]
		public static RaycastHit2D Raycast(Vector2 origin, Vector2 direction, float distance, int layerMask)
		{
			return default(RaycastHit2D);
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002234 File Offset: 0x00000434
		[Token(Token = "0x6000017")]
		[Address(RVA = "0x106C410", Offset = "0x106B810", VA = "0x1106C410")]
		[ExcludeFromDocs]
		public static RaycastHit2D Raycast(Vector2 origin, Vector2 direction, float distance, int layerMask, float minDepth)
		{
			return default(RaycastHit2D);
		}

		// Token: 0x06000018 RID: 24 RVA: 0x0000224C File Offset: 0x0000044C
		[Token(Token = "0x6000018")]
		[Address(RVA = "0x106C1F0", Offset = "0x106B5F0", VA = "0x1106C1F0")]
		public static RaycastHit2D Raycast(Vector2 origin, Vector2 direction, [Attribute(Name = "DefaultValueAttribute", RVA = "0x9C30", Offset = "0x9030")] float distance, [Attribute(Name = "DefaultValueAttribute", RVA = "0x112F0", Offset = "0x106F0")] int layerMask, [Attribute(Name = "DefaultValueAttribute", RVA = "0x41950", Offset = "0x40D50")] float minDepth, [Attribute(Name = "DefaultValueAttribute", RVA = "0x9C30", Offset = "0x9030")] float maxDepth)
		{
			return default(RaycastHit2D);
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00002264 File Offset: 0x00000464
		[Token(Token = "0x6000019")]
		[Address(RVA = "0x106C0B0", Offset = "0x106B4B0", VA = "0x1106C0B0")]
		[ExcludeFromDocs]
		public static int Raycast(Vector2 origin, Vector2 direction, ContactFilter2D contactFilter, RaycastHit2D[] results)
		{
			return 0;
		}

		// Token: 0x0600001A RID: 26 RVA: 0x0000227C File Offset: 0x0000047C
		[Token(Token = "0x600001A")]
		[Address(RVA = "0x106C2F0", Offset = "0x106B6F0", VA = "0x1106C2F0")]
		public static int Raycast(Vector2 origin, Vector2 direction, ContactFilter2D contactFilter, RaycastHit2D[] results, [Attribute(Name = "DefaultValueAttribute", RVA = "0x9C30", Offset = "0x9030")] float distance)
		{
			return 0;
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002294 File Offset: 0x00000494
		[Token(Token = "0x600001B")]
		[Address(RVA = "0x106C380", Offset = "0x106B780", VA = "0x1106C380")]
		public static int Raycast(Vector2 origin, Vector2 direction, ContactFilter2D contactFilter, List<RaycastHit2D> results, [Attribute(Name = "DefaultValueAttribute", RVA = "0x9C30", Offset = "0x9030")] float distance = float.PositiveInfinity)
		{
			return 0;
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600001C")]
		[Address(RVA = "0x106BE80", Offset = "0x106B280", VA = "0x1106BE80")]
		[ExcludeFromDocs]
		public static RaycastHit2D[] GetRayIntersectionAll(Ray ray)
		{
			return null;
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600001D")]
		[Address(RVA = "0x106BDC0", Offset = "0x106B1C0", VA = "0x1106BDC0")]
		[ExcludeFromDocs]
		public static RaycastHit2D[] GetRayIntersectionAll(Ray ray, float distance)
		{
			return null;
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600001E")]
		[Address(RVA = "0x106BD00", Offset = "0x106B100", VA = "0x1106BD00")]
		[RequiredByNativeCode]
		public static RaycastHit2D[] GetRayIntersectionAll(Ray ray, [Attribute(Name = "DefaultValueAttribute", RVA = "0x9C30", Offset = "0x9030")] float distance, [Attribute(Name = "DefaultValueAttribute", RVA = "0x112F0", Offset = "0x106F0")] int layerMask)
		{
			return null;
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600001F")]
		[Address(RVA = "0x106BC80", Offset = "0x106B080", VA = "0x1106BC80")]
		[NativeMethod]
		[Attribute(Name = "NativeMethodAttribute", RVA = "0x41EA0", Offset = "0x412A0")]
		[Attribute(Name = "StaticAccessorAttribute", RVA = "0x41EA0", Offset = "0x412A0")]
		private static RaycastHit2D[] GetRayIntersectionAll_Internal(PhysicsScene2D physicsScene, Vector3 origin, Vector3 direction, float distance, int layerMask)
		{
			return null;
		}

		// Token: 0x06000020 RID: 32 RVA: 0x000022AC File Offset: 0x000004AC
		[Token(Token = "0x6000020")]
		[Address(RVA = "0x106C030", Offset = "0x106B430", VA = "0x1106C030")]
		[ExcludeFromDocs]
		public static int GetRayIntersectionNonAlloc(Ray ray, RaycastHit2D[] results)
		{
			return 0;
		}

		// Token: 0x06000021 RID: 33 RVA: 0x000022C4 File Offset: 0x000004C4
		[Token(Token = "0x6000021")]
		[Address(RVA = "0x106BF30", Offset = "0x106B330", VA = "0x1106BF30")]
		[ExcludeFromDocs]
		public static int GetRayIntersectionNonAlloc(Ray ray, RaycastHit2D[] results, float distance)
		{
			return 0;
		}

		// Token: 0x06000022 RID: 34 RVA: 0x000022DC File Offset: 0x000004DC
		[Token(Token = "0x6000022")]
		[Address(RVA = "0x106BFB0", Offset = "0x106B3B0", VA = "0x1106BFB0")]
		[RequiredByNativeCode]
		public static int GetRayIntersectionNonAlloc(Ray ray, RaycastHit2D[] results, [Attribute(Name = "DefaultValueAttribute", RVA = "0x9C30", Offset = "0x9030")] float distance, [Attribute(Name = "DefaultValueAttribute", RVA = "0x112F0", Offset = "0x106F0")] int layerMask)
		{
			return 0;
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002172 File Offset: 0x00000372
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000023")]
		[Address(RVA = "0x106C6B0", Offset = "0x106BAB0", VA = "0x1106C6B0")]
		static Physics2D()
		{
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000024")]
		[Address(RVA = "0x106BC40", Offset = "0x106B040", VA = "0x1106BC40")]
		private static RaycastHit2D[] GetRayIntersectionAll_Internal_Injected(ref PhysicsScene2D physicsScene, ref Vector3 origin, ref Vector3 direction, float distance, int layerMask)
		{
			return null;
		}

		// Token: 0x04000002 RID: 2
		[Token(Token = "0x4000002")]
		private static List<Rigidbody2D> m_LastDisabledRigidbody2D;
	}
}
