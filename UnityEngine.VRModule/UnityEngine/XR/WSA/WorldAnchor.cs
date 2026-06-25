using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine.XR.WSA
{
	// Token: 0x02000004 RID: 4
	[Token(Token = "0x2000004")]
	[UsedByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x41050", Offset = "0x40450")]
	[Attribute(Name = "MovedFromAttribute", RVA = "0x41050", Offset = "0x40450")]
	[RequireComponent(typeof(Transform))]
	public class WorldAnchor : Component
	{
		// Token: 0x06000009 RID: 9 RVA: 0x000020C6 File Offset: 0x000002C6
		[Token(Token = "0x6000009")]
		[Address(RVA = "0x1071B40", Offset = "0x1070F40", VA = "0x11071B40")]
		[RequiredByNativeCode]
		private static void Internal_TriggerEventOnTrackingLost(WorldAnchor worldAnchor, bool located)
		{
		}

		// Token: 0x04000002 RID: 2
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000002")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private WorldAnchor.OnTrackingChangedDelegate OnTrackingChanged;

		// Token: 0x02000005 RID: 5
		// (Invoke) Token: 0x0600000B RID: 11
		[Token(Token = "0x2000005")]
		public delegate void OnTrackingChangedDelegate(WorldAnchor worldAnchor, bool located);
	}
}
