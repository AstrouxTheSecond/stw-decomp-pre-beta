using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine.Animations
{
	// Token: 0x02000025 RID: 37
	[Token(Token = "0x2000025")]
	[RequiredByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x312A0", Offset = "0x306A0")]
	[Attribute(Name = "MovedFromAttribute", RVA = "0x312A0", Offset = "0x306A0")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x312A0", Offset = "0x306A0")]
	public struct AnimationStream
	{
		// Token: 0x04000056 RID: 86
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000056")]
		private uint m_AnimatorBindingsVersion;

		// Token: 0x04000057 RID: 87
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000057")]
		private IntPtr constant;

		// Token: 0x04000058 RID: 88
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000058")]
		private IntPtr input;

		// Token: 0x04000059 RID: 89
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000059")]
		private IntPtr output;

		// Token: 0x0400005A RID: 90
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400005A")]
		private IntPtr workspace;

		// Token: 0x0400005B RID: 91
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400005B")]
		private IntPtr inputStreamAccessor;

		// Token: 0x0400005C RID: 92
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400005C")]
		private IntPtr animationHandleBinder;
	}
}
