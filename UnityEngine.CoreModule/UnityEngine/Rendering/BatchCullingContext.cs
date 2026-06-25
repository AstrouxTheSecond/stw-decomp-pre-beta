using System;
using Cpp2IlInjected;
using Unity.Collections;
using UnityEngine.Scripting;

namespace UnityEngine.Rendering
{
	// Token: 0x020001EC RID: 492
	[Token(Token = "0x20001EC")]
	[UsedByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x2DEE0", Offset = "0x2D2E0")]
	public struct BatchCullingContext
	{
		// Token: 0x06000890 RID: 2192 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000890")]
		[Address(RVA = "0xA1F4C0", Offset = "0xA1E8C0", VA = "0x10A1F4C0")]
		public BatchCullingContext(NativeArray<Plane> inCullingPlanes, NativeArray<BatchVisibility> inOutBatchVisibility, NativeArray<int> outVisibleIndices, LODParameters inLodParameters)
		{
		}

		// Token: 0x04000597 RID: 1431
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000597")]
		public readonly NativeArray<Plane> cullingPlanes;

		// Token: 0x04000598 RID: 1432
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000598")]
		public NativeArray<BatchVisibility> batchVisibility;

		// Token: 0x04000599 RID: 1433
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000599")]
		public NativeArray<int> visibleIndices;

		// Token: 0x0400059A RID: 1434
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400059A")]
		public readonly LODParameters lodParameters;
	}
}
