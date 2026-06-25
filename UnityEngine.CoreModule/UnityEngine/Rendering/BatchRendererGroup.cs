using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using Unity.Jobs;
using UnityEngine.Scripting;

namespace UnityEngine.Rendering
{
	// Token: 0x020001EE RID: 494
	[Token(Token = "0x20001EE")]
	[RequiredByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x2E120", Offset = "0x2D520")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x2E120", Offset = "0x2D520")]
	[StructLayout(0)]
	public class BatchRendererGroup
	{
		// Token: 0x06000891 RID: 2193 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000891")]
		[Address(RVA = "0xA1F510", Offset = "0xA1E910", VA = "0x10A1F510")]
		[RequiredByNativeCode]
		private static void InvokeOnPerformCulling(BatchRendererGroup group, ref BatchRendererCullingOutput context, ref LODParameters lodParameters)
		{
		}

		// Token: 0x040005A2 RID: 1442
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40005A2")]
		private IntPtr m_GroupHandle;

		// Token: 0x040005A3 RID: 1443
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40005A3")]
		private BatchRendererGroup.OnPerformCulling m_PerformCulling;

		// Token: 0x020001EF RID: 495
		// (Invoke) Token: 0x06000893 RID: 2195
		[Token(Token = "0x20001EF")]
		public delegate JobHandle OnPerformCulling(BatchRendererGroup rendererGroup, BatchCullingContext cullingContext);
	}
}
