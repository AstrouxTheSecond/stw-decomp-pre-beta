using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using Unity.Profiling;
using UnityEngine.Scripting;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x02000092 RID: 146
	[Token(Token = "0x2000092")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x2A820", Offset = "0x29C20")]
	internal class Utility
	{
		// Token: 0x060002D5 RID: 725 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002D5")]
		[Address(RVA = "0x379B20", Offset = "0x378F20", VA = "0x10379B20")]
		[RequiredByNativeCode]
		internal static void RaiseGraphicsResourcesRecreate(bool recreate)
		{
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002D6")]
		[Address(RVA = "0x379A30", Offset = "0x378E30", VA = "0x10379A30")]
		[RequiredByNativeCode]
		internal static void RaiseEngineUpdate()
		{
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002D7")]
		[Address(RVA = "0x379AC0", Offset = "0x378EC0", VA = "0x10379AC0")]
		[RequiredByNativeCode]
		internal static void RaiseFlushPendingResources()
		{
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60002D8")]
		[Address(RVA = "0x379B80", Offset = "0x378F80", VA = "0x10379B80")]
		static Utility()
		{
		}

		// Token: 0x04000154 RID: 340
		[Token(Token = "0x4000154")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private static Action<bool> GraphicsResourcesRecreate;

		// Token: 0x04000155 RID: 341
		[Token(Token = "0x4000155")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private static Action EngineUpdate;

		// Token: 0x04000156 RID: 342
		[Token(Token = "0x4000156")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private static Action FlushPendingResources;

		// Token: 0x04000157 RID: 343
		[Token(Token = "0x4000157")]
		private static ProfilerMarker s_MarkerRaiseEngineUpdate;

		// Token: 0x02000093 RID: 147
		[Token(Token = "0x2000093")]
		public class GPUBuffer<T> where T : struct
		{
			// Token: 0x04000158 RID: 344
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000158")]
			private IntPtr buffer;
		}
	}
}
