using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000075 RID: 117
	[Token(Token = "0x2000075")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x51960", Offset = "0x50D60")]
	public class MeshRenderer : Renderer
	{
		// Token: 0x0600023E RID: 574 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600023E")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		[RequiredByNativeCode]
		private void DontStripMeshRenderer()
		{
		}
	}
}
