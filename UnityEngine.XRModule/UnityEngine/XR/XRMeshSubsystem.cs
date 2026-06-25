using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine.XR
{
	// Token: 0x0200001A RID: 26
	[Token(Token = "0x200001A")]
	[UsedByNativeCode]
	[Attribute(Name = "NativeConditionalAttribute", RVA = "0x4FB20", Offset = "0x4EF20")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x4FB20", Offset = "0x4EF20")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x4FB20", Offset = "0x4EF20")]
	public class XRMeshSubsystem : IntegratedSubsystem<XRMeshSubsystemDescriptor>
	{
		// Token: 0x06000035 RID: 53 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000035")]
		[Address(RVA = "0x1060C00", Offset = "0x1060000", VA = "0x11060C00")]
		[RequiredByNativeCode]
		private void InvokeMeshReadyDelegate(MeshGenerationResult result, Action<MeshGenerationResult> onMeshGenerationComplete)
		{
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000036")]
		[Address(RVA = "0x1060C50", Offset = "0x1060050", VA = "0x11060C50")]
		public XRMeshSubsystem()
		{
		}
	}
}
