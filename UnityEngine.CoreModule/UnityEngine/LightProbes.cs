using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200004F RID: 79
	[Token(Token = "0x200004F")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x4CB40", Offset = "0x4BF40")]
	[StructLayout(0)]
	public sealed class LightProbes : Object
	{
		// Token: 0x060001A7 RID: 423 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001A7")]
		[Address(RVA = "0xA94AD0", Offset = "0xA93ED0", VA = "0x10A94AD0")]
		[RequiredByNativeCode]
		private static void Internal_CallTetrahedralizationCompletedFunction()
		{
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001A8")]
		[Address(RVA = "0xA94A90", Offset = "0xA93E90", VA = "0x10A94A90")]
		[RequiredByNativeCode]
		private static void Internal_CallNeedsRetetrahedralizationFunction()
		{
		}

		// Token: 0x040000AA RID: 170
		[Token(Token = "0x40000AA")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private static Action tetrahedralizationCompleted;

		// Token: 0x040000AB RID: 171
		[Token(Token = "0x40000AB")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private static Action needsRetetrahedralization;
	}
}
