using System;
using Cpp2IlInjected;
using Unity.Jobs;
using UnityEngine.Scripting;

namespace UnityEngine.Rendering
{
	// Token: 0x020001ED RID: 493
	[Token(Token = "0x20001ED")]
	[UsedByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x2DF90", Offset = "0x2D390")]
	internal struct BatchRendererCullingOutput
	{
		// Token: 0x0400059B RID: 1435
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400059B")]
		public JobHandle cullingJobsFence;

		// Token: 0x0400059C RID: 1436
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400059C")]
		public unsafe Plane* cullingPlanes;

		// Token: 0x0400059D RID: 1437
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400059D")]
		public unsafe BatchVisibility* batchVisibility;

		// Token: 0x0400059E RID: 1438
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400059E")]
		public unsafe int* visibleIndices;

		// Token: 0x0400059F RID: 1439
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400059F")]
		public int cullingPlanesCount;

		// Token: 0x040005A0 RID: 1440
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40005A0")]
		public int batchVisibilityCount;

		// Token: 0x040005A1 RID: 1441
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40005A1")]
		public int visibleIndicesCount;
	}
}
