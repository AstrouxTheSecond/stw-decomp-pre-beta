using System;
using Cpp2IlInjected;

namespace UnityEngine.UIElements
{
	// Token: 0x0200001E RID: 30
	[Token(Token = "0x200001E")]
	public static class PointerCaptureHelper
	{
		// Token: 0x0600008A RID: 138 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x600008A")]
		[Address(RVA = "0x3723C0", Offset = "0x3717C0", VA = "0x103723C0")]
		private static PointerDispatchState GetStateFor(IEventHandler handler)
		{
			return null;
		}

		// Token: 0x0600008B RID: 139 RVA: 0x000023D0 File Offset: 0x000005D0
		[Token(Token = "0x600008B")]
		[Address(RVA = "0x372440", Offset = "0x371840", VA = "0x10372440")]
		public static bool HasPointerCapture(this IEventHandler handler, int pointerId)
		{
			return default(bool);
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600008C")]
		[Address(RVA = "0x3721B0", Offset = "0x3715B0", VA = "0x103721B0")]
		public static void CapturePointer(this IEventHandler handler, int pointerId)
		{
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600008D")]
		[Address(RVA = "0x372630", Offset = "0x371A30", VA = "0x10372630")]
		public static void ReleasePointer(this IEventHandler handler, int pointerId)
		{
		}

		// Token: 0x0600008E RID: 142 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x600008E")]
		[Address(RVA = "0x372350", Offset = "0x371750", VA = "0x10372350")]
		public static IEventHandler GetCapturingElement(this IPanel panel, int pointerId)
		{
			return null;
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600008F")]
		[Address(RVA = "0x3725C0", Offset = "0x3719C0", VA = "0x103725C0")]
		public static void ReleasePointer(this IPanel panel, int pointerId)
		{
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000090")]
		[Address(RVA = "0x372140", Offset = "0x371540", VA = "0x10372140")]
		internal static void ActivateCompatibilityMouseEvents(this IPanel panel, int pointerId)
		{
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000091")]
		[Address(RVA = "0x3724F0", Offset = "0x3718F0", VA = "0x103724F0")]
		internal static void PreventCompatibilityMouseEvents(this IPanel panel, int pointerId)
		{
		}

		// Token: 0x06000092 RID: 146 RVA: 0x000023E8 File Offset: 0x000005E8
		[Token(Token = "0x6000092")]
		[Address(RVA = "0x3726E0", Offset = "0x371AE0", VA = "0x103726E0")]
		internal static bool ShouldSendCompatibilityMouseEvents(this IPanel panel, IPointerEvent evt)
		{
			return default(bool);
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000093")]
		[Address(RVA = "0x372560", Offset = "0x371960", VA = "0x10372560")]
		internal static void ProcessPointerCapture(this IPanel panel, int pointerId)
		{
		}
	}
}
