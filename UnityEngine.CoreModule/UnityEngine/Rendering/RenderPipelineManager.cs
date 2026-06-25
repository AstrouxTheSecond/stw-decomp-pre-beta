using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine.Rendering
{
	// Token: 0x020001F3 RID: 499
	[Token(Token = "0x20001F3")]
	public static class RenderPipelineManager
	{
		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x060008B6 RID: 2230 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x060008B7 RID: 2231 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001B7")]
		public static RenderPipeline currentPipeline
		{
			[Token(Token = "0x60008B6")]
			[Address(RVA = "0xA2EA90", Offset = "0xA2DE90", VA = "0x10A2EA90")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x60008B7")]
			[Address(RVA = "0xA2EB30", Offset = "0xA2DF30", VA = "0x10A2EB30")]
			[CompilerGenerated]
			private set
			{
			}
		}

		// Token: 0x060008B8 RID: 2232 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008B8")]
		[Address(RVA = "0xA2E0E0", Offset = "0xA2D4E0", VA = "0x10A2E0E0")]
		[RequiredByNativeCode]
		internal static void CleanupRenderPipeline()
		{
		}

		// Token: 0x060008B9 RID: 2233 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008B9")]
		[Address(RVA = "0xA2E670", Offset = "0xA2DA70", VA = "0x10A2E670")]
		private static void GetCameras(ScriptableRenderContext context)
		{
		}

		// Token: 0x060008BA RID: 2234 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008BA")]
		[Address(RVA = "0xA2E360", Offset = "0xA2D760", VA = "0x10A2E360")]
		[RequiredByNativeCode]
		private static void DoRenderLoop_Internal(RenderPipelineAsset pipe, IntPtr loopPtr)
		{
		}

		// Token: 0x060008BB RID: 2235 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008BB")]
		[Address(RVA = "0xA2E7C0", Offset = "0xA2DBC0", VA = "0x10A2E7C0")]
		internal static void PrepareRenderPipeline(RenderPipelineAsset pipelineAsset)
		{
		}

		// Token: 0x060008BC RID: 2236 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60008BC")]
		[Address(RVA = "0xA2EA40", Offset = "0xA2DE40", VA = "0x10A2EA40")]
		static RenderPipelineManager()
		{
		}

		// Token: 0x040005AA RID: 1450
		[Token(Token = "0x40005AA")]
		internal static RenderPipelineAsset s_CurrentPipelineAsset;

		// Token: 0x040005AB RID: 1451
		[Token(Token = "0x40005AB")]
		private static Camera[] s_Cameras;

		// Token: 0x040005AC RID: 1452
		[Token(Token = "0x40005AC")]
		private static int s_CameraCapacity;

		// Token: 0x040005AD RID: 1453
		[Token(Token = "0x40005AD")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private static RenderPipeline <currentPipeline>k__BackingField;
	}
}
