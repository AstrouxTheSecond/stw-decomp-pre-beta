using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.XR
{
	// Token: 0x02000013 RID: 19
	[Token(Token = "0x2000013")]
	[UsedByNativeCode]
	[NativeType]
	[Attribute(Name = "NativeConditionalAttribute", RVA = "0x4EA50", Offset = "0x4DE50")]
	public class XRInputSubsystem : IntegratedSubsystem<XRInputSubsystemDescriptor>
	{
		// Token: 0x06000023 RID: 35 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000023")]
		[Address(RVA = "0x1060AE0", Offset = "0x105FEE0", VA = "0x11060AE0")]
		[RequiredByNativeCode]
		private static void InvokeTrackingOriginUpdatedEvent(IntPtr internalPtr)
		{
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000024")]
		[Address(RVA = "0x1060A40", Offset = "0x105FE40", VA = "0x11060A40")]
		[RequiredByNativeCode]
		private static void InvokeBoundaryChangedEvent(IntPtr internalPtr)
		{
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000025")]
		[Address(RVA = "0x1060B80", Offset = "0x105FF80", VA = "0x11060B80")]
		public XRInputSubsystem()
		{
		}

		// Token: 0x0400004E RID: 78
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400004E")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private Action<XRInputSubsystem> trackingOriginUpdated;

		// Token: 0x0400004F RID: 79
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400004F")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private Action<XRInputSubsystem> boundaryChanged;
	}
}
