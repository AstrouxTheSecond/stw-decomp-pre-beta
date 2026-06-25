using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x0200000B RID: 11
	[Token(Token = "0x200000B")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x35C70", Offset = "0x35070")]
	internal class CameraRaycastHelper
	{
		// Token: 0x06000009 RID: 9 RVA: 0x000020AE File Offset: 0x000002AE
		[Token(Token = "0x6000009")]
		[Address(RVA = "0x1069C60", Offset = "0x1069060", VA = "0x11069C60")]
		[FreeFunction]
		internal static GameObject RaycastTry(Camera cam, Ray ray, float distance, int layerMask)
		{
			return null;
		}

		// Token: 0x0600000A RID: 10 RVA: 0x000020AE File Offset: 0x000002AE
		[Token(Token = "0x600000A")]
		[Address(RVA = "0x1069BE0", Offset = "0x1068FE0", VA = "0x11069BE0")]
		[FreeFunction]
		internal static GameObject RaycastTry2D(Camera cam, Ray ray, float distance, int layerMask)
		{
			return null;
		}

		// Token: 0x0600000B RID: 11 RVA: 0x000020AE File Offset: 0x000002AE
		[Token(Token = "0x600000B")]
		[Address(RVA = "0x1069C20", Offset = "0x1069020", VA = "0x11069C20")]
		private static GameObject RaycastTry_Injected(Camera cam, ref Ray ray, float distance, int layerMask)
		{
			return null;
		}

		// Token: 0x0600000C RID: 12 RVA: 0x000020AE File Offset: 0x000002AE
		[Token(Token = "0x600000C")]
		[Address(RVA = "0x1069BA0", Offset = "0x1068FA0", VA = "0x11069BA0")]
		private static GameObject RaycastTry2D_Injected(Camera cam, ref Ray ray, float distance, int layerMask)
		{
			return null;
		}
	}
}
