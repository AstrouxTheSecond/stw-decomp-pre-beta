using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Internal;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000011 RID: 17
	[Token(Token = "0x2000011")]
	[Attribute(Name = "StaticAccessorAttribute", RVA = "0x11390", Offset = "0x10790")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x11390", Offset = "0x10790")]
	public class Physics
	{
		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000058 RID: 88 RVA: 0x00002444 File Offset: 0x00000644
		[Token(Token = "0x1700001D")]
		[NativeProperty]
		public static PhysicsScene defaultPhysicsScene
		{
			[Token(Token = "0x6000058")]
			[Address(RVA = "0x1065120", Offset = "0x1064520", VA = "0x11065120")]
			get
			{
				return default(PhysicsScene);
			}
		}

		// Token: 0x06000059 RID: 89 RVA: 0x0000245C File Offset: 0x0000065C
		[Token(Token = "0x6000059")]
		[Address(RVA = "0x1063860", Offset = "0x1062C60", VA = "0x11063860")]
		public static bool GetIgnoreLayerCollision(int layer1, int layer2)
		{
			return default(bool);
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00002474 File Offset: 0x00000674
		[Token(Token = "0x600005A")]
		[Address(RVA = "0x1064540", Offset = "0x1063940", VA = "0x11064540")]
		public static bool Raycast(Vector3 origin, Vector3 direction, [Attribute(Name = "DefaultValueAttribute", RVA = "0x9C30", Offset = "0x9030")] float maxDistance, [Attribute(Name = "DefaultValueAttribute", RVA = "0x112F0", Offset = "0x106F0")] int layerMask, [Attribute(Name = "DefaultValueAttribute", RVA = "0x10E10", Offset = "0x10210")] QueryTriggerInteraction queryTriggerInteraction)
		{
			return default(bool);
		}

		// Token: 0x0600005B RID: 91 RVA: 0x0000248C File Offset: 0x0000068C
		[Token(Token = "0x600005B")]
		[Address(RVA = "0x10648F0", Offset = "0x1063CF0", VA = "0x110648F0")]
		[ExcludeFromDocs]
		public static bool Raycast(Vector3 origin, Vector3 direction, float maxDistance, int layerMask)
		{
			return default(bool);
		}

		// Token: 0x0600005C RID: 92 RVA: 0x000024A4 File Offset: 0x000006A4
		[Token(Token = "0x600005C")]
		[Address(RVA = "0x1064380", Offset = "0x1063780", VA = "0x11064380")]
		[ExcludeFromDocs]
		public static bool Raycast(Vector3 origin, Vector3 direction, float maxDistance)
		{
			return default(bool);
		}

		// Token: 0x0600005D RID: 93 RVA: 0x000024BC File Offset: 0x000006BC
		[Token(Token = "0x600005D")]
		[Address(RVA = "0x1064720", Offset = "0x1063B20", VA = "0x11064720")]
		[ExcludeFromDocs]
		public static bool Raycast(Vector3 origin, Vector3 direction)
		{
			return default(bool);
		}

		// Token: 0x0600005E RID: 94 RVA: 0x000024D4 File Offset: 0x000006D4
		[Token(Token = "0x600005E")]
		[Address(RVA = "0x10644B0", Offset = "0x10638B0", VA = "0x110644B0")]
		public static bool Raycast(Vector3 origin, Vector3 direction, out RaycastHit hitInfo, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return default(bool);
		}

		// Token: 0x0600005F RID: 95 RVA: 0x000024EC File Offset: 0x000006EC
		[Token(Token = "0x600005F")]
		[Address(RVA = "0x1064C30", Offset = "0x1064030", VA = "0x11064C30")]
		[ExcludeFromDocs]
		[RequiredByNativeCode]
		public static bool Raycast(Vector3 origin, Vector3 direction, out RaycastHit hitInfo, float maxDistance, int layerMask)
		{
			return default(bool);
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00002504 File Offset: 0x00000704
		[Token(Token = "0x6000060")]
		[Address(RVA = "0x1064860", Offset = "0x1063C60", VA = "0x11064860")]
		[ExcludeFromDocs]
		public static bool Raycast(Vector3 origin, Vector3 direction, out RaycastHit hitInfo, float maxDistance)
		{
			return default(bool);
		}

		// Token: 0x06000061 RID: 97 RVA: 0x0000251C File Offset: 0x0000071C
		[Token(Token = "0x6000061")]
		[Address(RVA = "0x1064300", Offset = "0x1063700", VA = "0x11064300")]
		[ExcludeFromDocs]
		public static bool Raycast(Vector3 origin, Vector3 direction, out RaycastHit hitInfo)
		{
			return default(bool);
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00002534 File Offset: 0x00000734
		[Token(Token = "0x6000062")]
		[Address(RVA = "0x1064B80", Offset = "0x1063F80", VA = "0x11064B80")]
		public static bool Raycast(Ray ray, [Attribute(Name = "DefaultValueAttribute", RVA = "0x9C30", Offset = "0x9030")] float maxDistance, [Attribute(Name = "DefaultValueAttribute", RVA = "0x112F0", Offset = "0x106F0")] int layerMask, [Attribute(Name = "DefaultValueAttribute", RVA = "0x10E10", Offset = "0x10210")] QueryTriggerInteraction queryTriggerInteraction)
		{
			return default(bool);
		}

		// Token: 0x06000063 RID: 99 RVA: 0x0000254C File Offset: 0x0000074C
		[Token(Token = "0x6000063")]
		[Address(RVA = "0x10645C0", Offset = "0x10639C0", VA = "0x110645C0")]
		[ExcludeFromDocs]
		public static bool Raycast(Ray ray, float maxDistance, int layerMask)
		{
			return default(bool);
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00002564 File Offset: 0x00000764
		[Token(Token = "0x6000064")]
		[Address(RVA = "0x1064400", Offset = "0x1063800", VA = "0x11064400")]
		[ExcludeFromDocs]
		public static bool Raycast(Ray ray, float maxDistance)
		{
			return default(bool);
		}

		// Token: 0x06000065 RID: 101 RVA: 0x0000257C File Offset: 0x0000077C
		[Token(Token = "0x6000065")]
		[Address(RVA = "0x1064AD0", Offset = "0x1063ED0", VA = "0x11064AD0")]
		[ExcludeFromDocs]
		public static bool Raycast(Ray ray)
		{
			return default(bool);
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00002594 File Offset: 0x00000794
		[Token(Token = "0x6000066")]
		[Address(RVA = "0x1064670", Offset = "0x1063A70", VA = "0x11064670")]
		public static bool Raycast(Ray ray, out RaycastHit hitInfo, [Attribute(Name = "DefaultValueAttribute", RVA = "0x9C30", Offset = "0x9030")] float maxDistance, [Attribute(Name = "DefaultValueAttribute", RVA = "0x112F0", Offset = "0x106F0")] int layerMask, [Attribute(Name = "DefaultValueAttribute", RVA = "0x10E10", Offset = "0x10210")] QueryTriggerInteraction queryTriggerInteraction)
		{
			return default(bool);
		}

		// Token: 0x06000067 RID: 103 RVA: 0x000025AC File Offset: 0x000007AC
		[Token(Token = "0x6000067")]
		[Address(RVA = "0x10647A0", Offset = "0x1063BA0", VA = "0x110647A0")]
		[ExcludeFromDocs]
		public static bool Raycast(Ray ray, out RaycastHit hitInfo, float maxDistance, int layerMask)
		{
			return default(bool);
		}

		// Token: 0x06000068 RID: 104 RVA: 0x000025C4 File Offset: 0x000007C4
		[Token(Token = "0x6000068")]
		[Address(RVA = "0x1064A20", Offset = "0x1063E20", VA = "0x11064A20")]
		[ExcludeFromDocs]
		public static bool Raycast(Ray ray, out RaycastHit hitInfo, float maxDistance)
		{
			return default(bool);
		}

		// Token: 0x06000069 RID: 105 RVA: 0x000025DC File Offset: 0x000007DC
		[Token(Token = "0x6000069")]
		[Address(RVA = "0x1064970", Offset = "0x1063D70", VA = "0x11064970")]
		[ExcludeFromDocs]
		public static bool Raycast(Ray ray, out RaycastHit hitInfo)
		{
			return default(bool);
		}

		// Token: 0x0600006A RID: 106 RVA: 0x000025F4 File Offset: 0x000007F4
		[Token(Token = "0x600006A")]
		[Address(RVA = "0x1064F90", Offset = "0x1064390", VA = "0x11064F90")]
		public static bool SphereCast(Vector3 origin, float radius, Vector3 direction, out RaycastHit hitInfo, [Attribute(Name = "DefaultValueAttribute", RVA = "0x9C30", Offset = "0x9030")] float maxDistance, [Attribute(Name = "DefaultValueAttribute", RVA = "0x112F0", Offset = "0x106F0")] int layerMask, [Attribute(Name = "DefaultValueAttribute", RVA = "0x10E10", Offset = "0x10210")] QueryTriggerInteraction queryTriggerInteraction)
		{
			return default(bool);
		}

		// Token: 0x0600006B RID: 107 RVA: 0x0000260C File Offset: 0x0000080C
		[Token(Token = "0x600006B")]
		[Address(RVA = "0x1065020", Offset = "0x1064420", VA = "0x11065020")]
		public static bool SphereCast(Ray ray, float radius, out RaycastHit hitInfo, [Attribute(Name = "DefaultValueAttribute", RVA = "0x9C30", Offset = "0x9030")] float maxDistance, [Attribute(Name = "DefaultValueAttribute", RVA = "0x112F0", Offset = "0x106F0")] int layerMask, [Attribute(Name = "DefaultValueAttribute", RVA = "0x10E10", Offset = "0x10210")] QueryTriggerInteraction queryTriggerInteraction)
		{
			return default(bool);
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600006C")]
		[Address(RVA = "0x10638D0", Offset = "0x1062CD0", VA = "0x110638D0")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x13E50", Offset = "0x13250")]
		[Attribute(Name = "StaticAccessorAttribute", RVA = "0x13E50", Offset = "0x13250")]
		private static RaycastHit[] Internal_RaycastAll(PhysicsScene physicsScene, Ray ray, float maxDistance, int mask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return null;
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600006D")]
		[Address(RVA = "0x1063A80", Offset = "0x1062E80", VA = "0x11063A80")]
		public static RaycastHit[] RaycastAll(Vector3 origin, Vector3 direction, [Attribute(Name = "DefaultValueAttribute", RVA = "0x9C30", Offset = "0x9030")] float maxDistance, [Attribute(Name = "DefaultValueAttribute", RVA = "0x112F0", Offset = "0x106F0")] int layerMask, [Attribute(Name = "DefaultValueAttribute", RVA = "0x10E10", Offset = "0x10210")] QueryTriggerInteraction queryTriggerInteraction)
		{
			return null;
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600006E")]
		[Address(RVA = "0x1063A30", Offset = "0x1062E30", VA = "0x11063A30")]
		[ExcludeFromDocs]
		public static RaycastHit[] RaycastAll(Vector3 origin, Vector3 direction, float maxDistance, int layerMask)
		{
			return null;
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600006F")]
		[Address(RVA = "0x1063C70", Offset = "0x1063070", VA = "0x11063C70")]
		[ExcludeFromDocs]
		public static RaycastHit[] RaycastAll(Vector3 origin, Vector3 direction, float maxDistance)
		{
			return null;
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000070")]
		[Address(RVA = "0x1063CC0", Offset = "0x10630C0", VA = "0x11063CC0")]
		[ExcludeFromDocs]
		public static RaycastHit[] RaycastAll(Vector3 origin, Vector3 direction)
		{
			return null;
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000071")]
		[Address(RVA = "0x1063D90", Offset = "0x1063190", VA = "0x11063D90")]
		public static RaycastHit[] RaycastAll(Ray ray, [Attribute(Name = "DefaultValueAttribute", RVA = "0x9C30", Offset = "0x9030")] float maxDistance, [Attribute(Name = "DefaultValueAttribute", RVA = "0x112F0", Offset = "0x106F0")] int layerMask, [Attribute(Name = "DefaultValueAttribute", RVA = "0x10E10", Offset = "0x10210")] QueryTriggerInteraction queryTriggerInteraction)
		{
			return null;
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000072")]
		[Address(RVA = "0x1063D10", Offset = "0x1063110", VA = "0x11063D10")]
		[ExcludeFromDocs]
		[RequiredByNativeCode]
		public static RaycastHit[] RaycastAll(Ray ray, float maxDistance, int layerMask)
		{
			return null;
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000073")]
		[Address(RVA = "0x1063BF0", Offset = "0x1062FF0", VA = "0x11063BF0")]
		[ExcludeFromDocs]
		public static RaycastHit[] RaycastAll(Ray ray, float maxDistance)
		{
			return null;
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000074")]
		[Address(RVA = "0x10639B0", Offset = "0x1062DB0", VA = "0x110639B0")]
		[ExcludeFromDocs]
		public static RaycastHit[] RaycastAll(Ray ray)
		{
			return null;
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00002624 File Offset: 0x00000824
		[Token(Token = "0x6000075")]
		[Address(RVA = "0x1063F50", Offset = "0x1063350", VA = "0x11063F50")]
		public static int RaycastNonAlloc(Ray ray, RaycastHit[] results, [Attribute(Name = "DefaultValueAttribute", RVA = "0x9C30", Offset = "0x9030")] float maxDistance, [Attribute(Name = "DefaultValueAttribute", RVA = "0x112F0", Offset = "0x106F0")] int layerMask, [Attribute(Name = "DefaultValueAttribute", RVA = "0x10E10", Offset = "0x10210")] QueryTriggerInteraction queryTriggerInteraction)
		{
			return 0;
		}

		// Token: 0x06000076 RID: 118 RVA: 0x0000263C File Offset: 0x0000083C
		[Token(Token = "0x6000076")]
		[Address(RVA = "0x10641D0", Offset = "0x10635D0", VA = "0x110641D0")]
		[RequiredByNativeCode]
		[ExcludeFromDocs]
		public static int RaycastNonAlloc(Ray ray, RaycastHit[] results, float maxDistance, int layerMask)
		{
			return 0;
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00002654 File Offset: 0x00000854
		[Token(Token = "0x6000077")]
		[Address(RVA = "0x1063E10", Offset = "0x1063210", VA = "0x11063E10")]
		[ExcludeFromDocs]
		public static int RaycastNonAlloc(Ray ray, RaycastHit[] results, float maxDistance)
		{
			return 0;
		}

		// Token: 0x06000078 RID: 120 RVA: 0x0000266C File Offset: 0x0000086C
		[Token(Token = "0x6000078")]
		[Address(RVA = "0x1064090", Offset = "0x1063490", VA = "0x11064090")]
		[ExcludeFromDocs]
		public static int RaycastNonAlloc(Ray ray, RaycastHit[] results)
		{
			return 0;
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00002684 File Offset: 0x00000884
		[Token(Token = "0x6000079")]
		[Address(RVA = "0x1063EC0", Offset = "0x10632C0", VA = "0x11063EC0")]
		public static int RaycastNonAlloc(Vector3 origin, Vector3 direction, RaycastHit[] results, [Attribute(Name = "DefaultValueAttribute", RVA = "0x9C30", Offset = "0x9030")] float maxDistance, [Attribute(Name = "DefaultValueAttribute", RVA = "0x112F0", Offset = "0x106F0")] int layerMask, [Attribute(Name = "DefaultValueAttribute", RVA = "0x10E10", Offset = "0x10210")] QueryTriggerInteraction queryTriggerInteraction)
		{
			return 0;
		}

		// Token: 0x0600007A RID: 122 RVA: 0x0000269C File Offset: 0x0000089C
		[Token(Token = "0x600007A")]
		[Address(RVA = "0x1064140", Offset = "0x1063540", VA = "0x11064140")]
		[ExcludeFromDocs]
		public static int RaycastNonAlloc(Vector3 origin, Vector3 direction, RaycastHit[] results, float maxDistance, int layerMask)
		{
			return 0;
		}

		// Token: 0x0600007B RID: 123 RVA: 0x000026B4 File Offset: 0x000008B4
		[Token(Token = "0x600007B")]
		[Address(RVA = "0x1064000", Offset = "0x1063400", VA = "0x11064000")]
		[ExcludeFromDocs]
		public static int RaycastNonAlloc(Vector3 origin, Vector3 direction, RaycastHit[] results, float maxDistance)
		{
			return 0;
		}

		// Token: 0x0600007C RID: 124 RVA: 0x000026CC File Offset: 0x000008CC
		[Token(Token = "0x600007C")]
		[Address(RVA = "0x1064280", Offset = "0x1063680", VA = "0x11064280")]
		[ExcludeFromDocs]
		public static int RaycastNonAlloc(Vector3 origin, Vector3 direction, RaycastHit[] results)
		{
			return 0;
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600007D")]
		[Address(RVA = "0x1063960", Offset = "0x1062D60", VA = "0x11063960")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x14530", Offset = "0x13930")]
		[Attribute(Name = "StaticAccessorAttribute", RVA = "0x14530", Offset = "0x13930")]
		private static RaycastHit[] Query_SphereCastAll(PhysicsScene physicsScene, Vector3 origin, float radius, Vector3 direction, float maxDistance, int mask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return null;
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600007E")]
		[Address(RVA = "0x1064CC0", Offset = "0x10640C0", VA = "0x11064CC0")]
		public static RaycastHit[] SphereCastAll(Vector3 origin, float radius, Vector3 direction, [Attribute(Name = "DefaultValueAttribute", RVA = "0x9C30", Offset = "0x9030")] float maxDistance, [Attribute(Name = "DefaultValueAttribute", RVA = "0x112F0", Offset = "0x106F0")] int layerMask, [Attribute(Name = "DefaultValueAttribute", RVA = "0x10E10", Offset = "0x10210")] QueryTriggerInteraction queryTriggerInteraction)
		{
			return null;
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600007F")]
		[Address(RVA = "0x1064E20", Offset = "0x1064220", VA = "0x11064E20")]
		[ExcludeFromDocs]
		public static RaycastHit[] SphereCastAll(Vector3 origin, float radius, Vector3 direction, float maxDistance)
		{
			return null;
		}

		// Token: 0x06000080 RID: 128 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x6000080")]
		[Address(RVA = "0x10650F0", Offset = "0x10644F0", VA = "0x110650F0")]
		private static void get_defaultPhysicsScene_Injected(out PhysicsScene ret)
		{
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000081")]
		[Address(RVA = "0x1063890", Offset = "0x1062C90", VA = "0x11063890")]
		private static RaycastHit[] Internal_RaycastAll_Injected(ref PhysicsScene physicsScene, ref Ray ray, float maxDistance, int mask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return null;
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000082")]
		[Address(RVA = "0x1063910", Offset = "0x1062D10", VA = "0x11063910")]
		private static RaycastHit[] Query_SphereCastAll_Injected(ref PhysicsScene physicsScene, ref Vector3 origin, float radius, ref Vector3 direction, float maxDistance, int mask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return null;
		}
	}
}
