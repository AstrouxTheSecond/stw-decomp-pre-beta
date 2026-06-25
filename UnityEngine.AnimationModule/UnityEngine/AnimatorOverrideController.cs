using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200000C RID: 12
	[Token(Token = "0x200000C")]
	[UsedByNativeCode]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x2DCE0", Offset = "0x2D0E0")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x2DCE0", Offset = "0x2D0E0")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x2DCE0", Offset = "0x2D0E0")]
	public class AnimatorOverrideController : RuntimeAnimatorController
	{
		// Token: 0x06000047 RID: 71 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000047")]
		[Address(RVA = "0x1058C60", Offset = "0x1058060", VA = "0x11058C60")]
		[RequiredByNativeCode]
		[Attribute(Name = "NativeConditionalAttribute", RVA = "0x2DEA0", Offset = "0x2D2A0")]
		internal static void OnInvalidateOverrideController(AnimatorOverrideController controller)
		{
		}

		// Token: 0x04000023 RID: 35
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000023")]
		internal AnimatorOverrideController.OnOverrideControllerDirtyCallback OnOverrideControllerDirty;

		// Token: 0x0200000D RID: 13
		// (Invoke) Token: 0x06000049 RID: 73
		[Token(Token = "0x200000D")]
		internal delegate void OnOverrideControllerDirtyCallback();
	}
}
