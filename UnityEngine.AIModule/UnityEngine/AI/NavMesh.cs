using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine.AI
{
	// Token: 0x02000005 RID: 5
	[Token(Token = "0x2000005")]
	[Attribute(Name = "MovedFromAttribute", RVA = "0x2B50", Offset = "0x1F50")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x2B50", Offset = "0x1F50")]
	[Attribute(Name = "StaticAccessorAttribute", RVA = "0x2B50", Offset = "0x1F50")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x2B50", Offset = "0x1F50")]
	public static class NavMesh
	{
		// Token: 0x06000008 RID: 8 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000008")]
		[Address(RVA = "0x1072B70", Offset = "0x1071F70", VA = "0x11072B70")]
		[RequiredByNativeCode]
		private static void Internal_CallOnNavMeshPreUpdate()
		{
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000020B0 File Offset: 0x000002B0
		[Token(Token = "0x6000009")]
		[Address(RVA = "0x1072BF0", Offset = "0x1071FF0", VA = "0x11072BF0")]
		public static bool SamplePosition(Vector3 sourcePosition, out NavMeshHit hit, float maxDistance, int areaMask)
		{
			return default(bool);
		}

		// Token: 0x0600000A RID: 10 RVA: 0x000020C8 File Offset: 0x000002C8
		[Token(Token = "0x600000A")]
		[Address(RVA = "0x1072BB0", Offset = "0x1071FB0", VA = "0x11072BB0")]
		private static bool SamplePosition_Injected(ref Vector3 sourcePosition, out NavMeshHit hit, float maxDistance, int areaMask)
		{
			return default(bool);
		}

		// Token: 0x04000006 RID: 6
		[Token(Token = "0x4000006")]
		public static NavMesh.OnNavMeshPreUpdate onPreUpdate;

		// Token: 0x02000006 RID: 6
		// (Invoke) Token: 0x0600000C RID: 12
		[Token(Token = "0x2000006")]
		public delegate void OnNavMeshPreUpdate();
	}
}
