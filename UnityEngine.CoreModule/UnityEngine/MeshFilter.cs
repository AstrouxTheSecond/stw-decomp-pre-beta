using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200005C RID: 92
	[Token(Token = "0x200005C")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x50F10", Offset = "0x50310")]
	[RequireComponent(typeof(Transform))]
	public sealed class MeshFilter : Component
	{
		// Token: 0x0600023C RID: 572 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600023C")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		[RequiredByNativeCode]
		private void DontStripMeshFilter()
		{
		}

		// Token: 0x17000094 RID: 148
		// (set) Token: 0x0600023D RID: 573 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000094")]
		public Mesh sharedMesh
		{
			[Token(Token = "0x600023D")]
			[Address(RVA = "0xA21DA0", Offset = "0xA211A0", VA = "0x10A21DA0")]
			set
			{
			}
		}
	}
}
