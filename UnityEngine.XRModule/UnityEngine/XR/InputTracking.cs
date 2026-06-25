using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine.XR
{
	// Token: 0x02000002 RID: 2
	[Token(Token = "0x2000002")]
	[RequiredByNativeCode]
	[Attribute(Name = "NativeConditionalAttribute", RVA = "0x4CA30", Offset = "0x4BE30")]
	[Attribute(Name = "StaticAccessorAttribute", RVA = "0x4CA30", Offset = "0x4BE30")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x4CA30", Offset = "0x4BE30")]
	public static class InputTracking
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000001")]
		[Address(RVA = "0x10602B0", Offset = "0x105F6B0", VA = "0x110602B0")]
		[RequiredByNativeCode]
		private static void InvokeTrackingEvent(InputTracking.TrackingStateEventType eventType, XRNode nodeType, long uniqueID, bool tracked)
		{
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000002")]
		[Address(RVA = "0x1060460", Offset = "0x105F860", VA = "0x11060460")]
		static InputTracking()
		{
		}

		// Token: 0x04000001 RID: 1
		[Token(Token = "0x4000001")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private static Action<XRNodeState> trackingAcquired;

		// Token: 0x04000002 RID: 2
		[Token(Token = "0x4000002")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private static Action<XRNodeState> trackingLost;

		// Token: 0x04000003 RID: 3
		[Token(Token = "0x4000003")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private static Action<XRNodeState> nodeAdded;

		// Token: 0x04000004 RID: 4
		[Token(Token = "0x4000004")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private static Action<XRNodeState> nodeRemoved;

		// Token: 0x02000003 RID: 3
		[Token(Token = "0x2000003")]
		private enum TrackingStateEventType
		{
			// Token: 0x04000006 RID: 6
			[Token(Token = "0x4000006")]
			NodeAdded,
			// Token: 0x04000007 RID: 7
			[Token(Token = "0x4000007")]
			NodeRemoved,
			// Token: 0x04000008 RID: 8
			[Token(Token = "0x4000008")]
			TrackingAcquired,
			// Token: 0x04000009 RID: 9
			[Token(Token = "0x4000009")]
			TrackingLost
		}
	}
}
