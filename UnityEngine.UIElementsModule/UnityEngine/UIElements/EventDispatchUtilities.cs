using System;
using Cpp2IlInjected;

namespace UnityEngine.UIElements
{
	// Token: 0x02000055 RID: 85
	[Token(Token = "0x2000055")]
	internal static class EventDispatchUtilities
	{
		// Token: 0x0600019E RID: 414 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600019E")]
		[Address(RVA = "0x36A100", Offset = "0x369500", VA = "0x1036A100")]
		public static void PropagateEvent(EventBase evt)
		{
		}

		// Token: 0x0600019F RID: 415 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600019F")]
		[Address(RVA = "0x36A760", Offset = "0x369B60", VA = "0x1036A760")]
		internal static void PropagateToIMGUIContainer(VisualElement root, EventBase evt)
		{
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001A0")]
		[Address(RVA = "0x36A020", Offset = "0x369420", VA = "0x1036A020")]
		public static void ExecuteDefaultAction(EventBase evt, IPanel panel)
		{
		}
	}
}
