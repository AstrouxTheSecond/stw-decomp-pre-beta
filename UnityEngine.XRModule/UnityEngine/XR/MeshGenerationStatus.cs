using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine.XR
{
	// Token: 0x02000016 RID: 22
	[Token(Token = "0x2000016")]
	[RequiredByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x4F090", Offset = "0x4E490")]
	public enum MeshGenerationStatus
	{
		// Token: 0x04000054 RID: 84
		[Token(Token = "0x4000054")]
		Success,
		// Token: 0x04000055 RID: 85
		[Token(Token = "0x4000055")]
		InvalidMeshId,
		// Token: 0x04000056 RID: 86
		[Token(Token = "0x4000056")]
		GenerationAlreadyInProgress,
		// Token: 0x04000057 RID: 87
		[Token(Token = "0x4000057")]
		Canceled,
		// Token: 0x04000058 RID: 88
		[Token(Token = "0x4000058")]
		UnknownError
	}
}
