using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.Yoga
{
	// Token: 0x02000005 RID: 5
	[Token(Token = "0x2000005")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x222C0", Offset = "0x216C0")]
	internal static class Native
	{
		// Token: 0x06000009 RID: 9 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000009")]
		[Address(RVA = "0x105E9D0", Offset = "0x105DDD0", VA = "0x1105E9D0")]
		[RequiredByNativeCode]
		public static void YGNodeMeasureInvoke(YogaNode node, float width, YogaMeasureMode widthMode, float height, YogaMeasureMode heightMode, IntPtr returnValueAddress)
		{
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600000A")]
		[Address(RVA = "0x105E870", Offset = "0x105DC70", VA = "0x1105E870")]
		[RequiredByNativeCode]
		public static void YGNodeBaselineInvoke(YogaNode node, float width, float height, IntPtr returnValueAddress)
		{
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002054 File Offset: 0x00000254
		[Token(Token = "0x600000B")]
		[Address(RVA = "0x105E940", Offset = "0x105DD40", VA = "0x1105E940")]
		[FreeFunction]
		public static float YGNodeLayoutGetLeft(IntPtr node)
		{
			return 0f;
		}

		// Token: 0x0600000C RID: 12 RVA: 0x0000206C File Offset: 0x0000026C
		[Token(Token = "0x600000C")]
		[Address(RVA = "0x105E970", Offset = "0x105DD70", VA = "0x1105E970")]
		[FreeFunction]
		public static float YGNodeLayoutGetTop(IntPtr node)
		{
			return 0f;
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002084 File Offset: 0x00000284
		[Token(Token = "0x600000D")]
		[Address(RVA = "0x105E9A0", Offset = "0x105DDA0", VA = "0x1105E9A0")]
		[FreeFunction]
		public static float YGNodeLayoutGetWidth(IntPtr node)
		{
			return 0f;
		}

		// Token: 0x0600000E RID: 14 RVA: 0x0000209C File Offset: 0x0000029C
		[Token(Token = "0x600000E")]
		[Address(RVA = "0x105E910", Offset = "0x105DD10", VA = "0x1105E910")]
		[FreeFunction]
		public static float YGNodeLayoutGetHeight(IntPtr node)
		{
			return 0f;
		}
	}
}
