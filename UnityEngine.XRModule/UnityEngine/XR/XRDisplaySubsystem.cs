using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Rendering;
using UnityEngine.Scripting;

namespace UnityEngine.XR
{
	// Token: 0x0200000F RID: 15
	[Token(Token = "0x200000F")]
	[NativeType]
	[UsedByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x4E310", Offset = "0x4D710")]
	[Attribute(Name = "NativeConditionalAttribute", RVA = "0x4E310", Offset = "0x4D710")]
	public class XRDisplaySubsystem : IntegratedSubsystem<XRDisplaySubsystemDescriptor>
	{
		// Token: 0x06000020 RID: 32 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000020")]
		[Address(RVA = "0x1060970", Offset = "0x105FD70", VA = "0x11060970")]
		[RequiredByNativeCode]
		private static void InvokeDisplayFocusChanged(bool focus)
		{
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000021")]
		[Address(RVA = "0x10609C0", Offset = "0x105FDC0", VA = "0x110609C0")]
		public XRDisplaySubsystem()
		{
		}

		// Token: 0x04000043 RID: 67
		[Token(Token = "0x4000043")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private static Action<bool> displayFocusChanged;

		// Token: 0x02000010 RID: 16
		[Token(Token = "0x2000010")]
		[Attribute(Name = "NativeHeaderAttribute", RVA = "0x4E740", Offset = "0x4DB40")]
		[Attribute(Name = "NativeHeaderAttribute", RVA = "0x4E740", Offset = "0x4DB40")]
		[Attribute(Name = "NativeHeaderAttribute", RVA = "0x4E740", Offset = "0x4DB40")]
		public struct XRRenderPass
		{
			// Token: 0x04000044 RID: 68
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000044")]
			private IntPtr displaySubsystemInstance;

			// Token: 0x04000045 RID: 69
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x4000045")]
			public int renderPassIndex;

			// Token: 0x04000046 RID: 70
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000046")]
			public RenderTargetIdentifier renderTarget;

			// Token: 0x04000047 RID: 71
			[FieldOffset(Offset = "0x24")]
			[Token(Token = "0x4000047")]
			public RenderTextureDescriptor renderTargetDesc;

			// Token: 0x04000048 RID: 72
			[FieldOffset(Offset = "0x58")]
			[Token(Token = "0x4000048")]
			public bool shouldFillOutDepth;

			// Token: 0x04000049 RID: 73
			[FieldOffset(Offset = "0x5C")]
			[Token(Token = "0x4000049")]
			public int cullingPassIndex;
		}

		// Token: 0x02000011 RID: 17
		[Token(Token = "0x2000011")]
		[Attribute(Name = "NativeHeaderAttribute", RVA = "0x4E8C0", Offset = "0x4DCC0")]
		public struct XRMirrorViewBlitDesc
		{
			// Token: 0x0400004A RID: 74
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400004A")]
			private IntPtr displaySubsystemInstance;

			// Token: 0x0400004B RID: 75
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x400004B")]
			public bool nativeBlitAvailable;

			// Token: 0x0400004C RID: 76
			[FieldOffset(Offset = "0x5")]
			[Token(Token = "0x400004C")]
			public bool nativeBlitInvalidStates;

			// Token: 0x0400004D RID: 77
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400004D")]
			public int blitParamsCount;
		}
	}
}
