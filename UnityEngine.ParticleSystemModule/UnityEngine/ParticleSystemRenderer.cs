using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000006 RID: 6
	[Token(Token = "0x2000006")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x178A0", Offset = "0x16CA0")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x178A0", Offset = "0x16CA0")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x178A0", Offset = "0x16CA0")]
	[RequireComponent(typeof(Transform))]
	public sealed class ParticleSystemRenderer : Renderer
	{
		// Token: 0x06000017 RID: 23 RVA: 0x0000206C File Offset: 0x0000026C
		[Token(Token = "0x6000017")]
		[Address(RVA = "0x1070DA0", Offset = "0x10701A0", VA = "0x11070DA0")]
		[FreeFunction]
		[RequiredByNativeCode]
		public int GetMeshes([NotNull] [Out] Mesh[] meshes)
		{
			return 0;
		}
	}
}
