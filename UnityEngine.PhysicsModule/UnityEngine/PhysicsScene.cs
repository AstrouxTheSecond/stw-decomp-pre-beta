using System;
using Cpp2IlInjected;

namespace UnityEngine
{
	// Token: 0x02000010 RID: 16
	[Token(Token = "0x2000010")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x10D50", Offset = "0x10150")]
	public struct PhysicsScene : IEquatable<PhysicsScene>
	{
		// Token: 0x06000047 RID: 71 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000047")]
		[Address(RVA = "0x10637B0", Offset = "0x1062BB0", VA = "0x110637B0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x06000048 RID: 72 RVA: 0x000022C4 File Offset: 0x000004C4
		[Token(Token = "0x6000048")]
		[Address(RVA = "0x306660", Offset = "0x305A60", VA = "0x10306660", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x06000049 RID: 73 RVA: 0x000022DC File Offset: 0x000004DC
		[Token(Token = "0x6000049")]
		[Address(RVA = "0x1062F30", Offset = "0x1062330", VA = "0x11062F30", Slot = "0")]
		public override bool Equals(object other)
		{
			return default(bool);
		}

		// Token: 0x0600004A RID: 74 RVA: 0x000022F4 File Offset: 0x000004F4
		[Token(Token = "0x600004A")]
		[Address(RVA = "0x82E9D0", Offset = "0x82DDD0", VA = "0x1082E9D0", Slot = "4")]
		public bool Equals(PhysicsScene other)
		{
			return default(bool);
		}

		// Token: 0x0600004B RID: 75 RVA: 0x0000230C File Offset: 0x0000050C
		[Token(Token = "0x600004B")]
		[Address(RVA = "0x1063450", Offset = "0x1062850", VA = "0x11063450")]
		public bool Raycast(Vector3 origin, Vector3 direction, [Attribute(Name = "DefaultValueAttribute", RVA = "0x9C30", Offset = "0x9030")] float maxDistance = float.PositiveInfinity, [Attribute(Name = "DefaultValueAttribute", RVA = "0x10DB0", Offset = "0x101B0")] int layerMask = -5, [Attribute(Name = "DefaultValueAttribute", RVA = "0x10E10", Offset = "0x10210")] QueryTriggerInteraction queryTriggerInteraction = QueryTriggerInteraction.UseGlobal)
		{
			return default(bool);
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00002324 File Offset: 0x00000524
		[Token(Token = "0x600004C")]
		[Address(RVA = "0x1063070", Offset = "0x1062470", VA = "0x11063070")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x10E70", Offset = "0x10270")]
		[Attribute(Name = "StaticAccessorAttribute", RVA = "0x10E70", Offset = "0x10270")]
		private static bool Internal_RaycastTest(PhysicsScene physicsScene, Ray ray, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return default(bool);
		}

		// Token: 0x0600004D RID: 77 RVA: 0x0000233C File Offset: 0x0000053C
		[Token(Token = "0x600004D")]
		[Address(RVA = "0x1063300", Offset = "0x1062700", VA = "0x11063300")]
		public bool Raycast(Vector3 origin, Vector3 direction, out RaycastHit hitInfo, [Attribute(Name = "DefaultValueAttribute", RVA = "0x9C30", Offset = "0x9030")] float maxDistance = float.PositiveInfinity, [Attribute(Name = "DefaultValueAttribute", RVA = "0x10DB0", Offset = "0x101B0")] int layerMask = -5, [Attribute(Name = "DefaultValueAttribute", RVA = "0x10E10", Offset = "0x10210")] QueryTriggerInteraction queryTriggerInteraction = QueryTriggerInteraction.UseGlobal)
		{
			return default(bool);
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00002354 File Offset: 0x00000554
		[Token(Token = "0x600004E")]
		[Address(RVA = "0x10630F0", Offset = "0x10624F0", VA = "0x110630F0")]
		[Attribute(Name = "StaticAccessorAttribute", RVA = "0x10F90", Offset = "0x10390")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x10F90", Offset = "0x10390")]
		private static bool Internal_Raycast(PhysicsScene physicsScene, Ray ray, float maxDistance, ref RaycastHit hit, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return default(bool);
		}

		// Token: 0x0600004F RID: 79 RVA: 0x0000236C File Offset: 0x0000056C
		[Token(Token = "0x600004F")]
		[Address(RVA = "0x1063590", Offset = "0x1062990", VA = "0x11063590")]
		public int Raycast(Vector3 origin, Vector3 direction, RaycastHit[] raycastHits, [Attribute(Name = "DefaultValueAttribute", RVA = "0x9C30", Offset = "0x9030")] float maxDistance = float.PositiveInfinity, [Attribute(Name = "DefaultValueAttribute", RVA = "0x10DB0", Offset = "0x101B0")] int layerMask = -5, [Attribute(Name = "DefaultValueAttribute", RVA = "0x10E10", Offset = "0x10210")] QueryTriggerInteraction queryTriggerInteraction = QueryTriggerInteraction.UseGlobal)
		{
			return 0;
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00002384 File Offset: 0x00000584
		[Token(Token = "0x6000050")]
		[Address(RVA = "0x1062FE0", Offset = "0x10623E0", VA = "0x11062FE0")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x11110", Offset = "0x10510")]
		[Attribute(Name = "StaticAccessorAttribute", RVA = "0x11110", Offset = "0x10510")]
		private static int Internal_RaycastNonAlloc(PhysicsScene physicsScene, Ray ray, RaycastHit[] raycastHits, float maxDistance, int mask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return 0;
		}

		// Token: 0x06000051 RID: 81 RVA: 0x0000239C File Offset: 0x0000059C
		[Token(Token = "0x6000051")]
		[Address(RVA = "0x10632B0", Offset = "0x10626B0", VA = "0x110632B0")]
		[Attribute(Name = "StaticAccessorAttribute", RVA = "0x111C0", Offset = "0x105C0")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x111C0", Offset = "0x105C0")]
		private static bool Query_SphereCast(PhysicsScene physicsScene, Vector3 origin, float radius, Vector3 direction, float maxDistance, ref RaycastHit hitInfo, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return default(bool);
		}

		// Token: 0x06000052 RID: 82 RVA: 0x000023B4 File Offset: 0x000005B4
		[Token(Token = "0x6000052")]
		[Address(RVA = "0x1063140", Offset = "0x1062540", VA = "0x11063140")]
		private static bool Internal_SphereCast(PhysicsScene physicsScene, Vector3 origin, float radius, Vector3 direction, out RaycastHit hitInfo, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return default(bool);
		}

		// Token: 0x06000053 RID: 83 RVA: 0x000023CC File Offset: 0x000005CC
		[Token(Token = "0x6000053")]
		[Address(RVA = "0x1063670", Offset = "0x1062A70", VA = "0x11063670")]
		public bool SphereCast(Vector3 origin, float radius, Vector3 direction, out RaycastHit hitInfo, [Attribute(Name = "DefaultValueAttribute", RVA = "0x9C30", Offset = "0x9030")] float maxDistance = float.PositiveInfinity, [Attribute(Name = "DefaultValueAttribute", RVA = "0x112F0", Offset = "0x106F0")] int layerMask = -5, [Attribute(Name = "DefaultValueAttribute", RVA = "0x10E10", Offset = "0x10210")] QueryTriggerInteraction queryTriggerInteraction = QueryTriggerInteraction.UseGlobal)
		{
			return default(bool);
		}

		// Token: 0x06000054 RID: 84 RVA: 0x000023E4 File Offset: 0x000005E4
		[Token(Token = "0x6000054")]
		[Address(RVA = "0x1063030", Offset = "0x1062430", VA = "0x11063030")]
		private static bool Internal_RaycastTest_Injected(ref PhysicsScene physicsScene, ref Ray ray, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return default(bool);
		}

		// Token: 0x06000055 RID: 85 RVA: 0x000023FC File Offset: 0x000005FC
		[Token(Token = "0x6000055")]
		[Address(RVA = "0x10630B0", Offset = "0x10624B0", VA = "0x110630B0")]
		private static bool Internal_Raycast_Injected(ref PhysicsScene physicsScene, ref Ray ray, float maxDistance, ref RaycastHit hit, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return default(bool);
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00002414 File Offset: 0x00000614
		[Token(Token = "0x6000056")]
		[Address(RVA = "0x1062FA0", Offset = "0x10623A0", VA = "0x11062FA0")]
		private static int Internal_RaycastNonAlloc_Injected(ref PhysicsScene physicsScene, ref Ray ray, RaycastHit[] raycastHits, float maxDistance, int mask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return 0;
		}

		// Token: 0x06000057 RID: 87 RVA: 0x0000242C File Offset: 0x0000062C
		[Token(Token = "0x6000057")]
		[Address(RVA = "0x1063260", Offset = "0x1062660", VA = "0x11063260")]
		private static bool Query_SphereCast_Injected(ref PhysicsScene physicsScene, ref Vector3 origin, float radius, ref Vector3 direction, float maxDistance, ref RaycastHit hitInfo, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return default(bool);
		}

		// Token: 0x04000026 RID: 38
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000026")]
		private int m_Handle;
	}
}
