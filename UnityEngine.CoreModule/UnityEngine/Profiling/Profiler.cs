using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.Profiling
{
	// Token: 0x020000F8 RID: 248
	[Token(Token = "0x20000F8")]
	[UsedByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x218B0", Offset = "0x20CB0")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x218B0", Offset = "0x20CB0")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x218B0", Offset = "0x20CB0")]
	[Attribute(Name = "MovedFromAttribute", RVA = "0x218B0", Offset = "0x20CB0")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x218B0", Offset = "0x20CB0")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x218B0", Offset = "0x20CB0")]
	public sealed class Profiler
	{
		// Token: 0x060006DD RID: 1757 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006DD")]
		[Address(RVA = "0xA29160", Offset = "0xA28560", VA = "0x10A29160")]
		[NativeMethod]
		[Attribute(Name = "NativeConditionalAttribute", RVA = "0x21D00", Offset = "0x21100")]
		public static void EndThreadProfiling()
		{
		}

		// Token: 0x060006DE RID: 1758 RVA: 0x00005F40 File Offset: 0x00004140
		[Token(Token = "0x60006DE")]
		[Address(RVA = "0xA29180", Offset = "0xA28580", VA = "0x10A29180")]
		[NativeMethod]
		[Attribute(Name = "StaticAccessorAttribute", RVA = "0x21E20", Offset = "0x21220")]
		[Attribute(Name = "NativeConditionalAttribute", RVA = "0x21E20", Offset = "0x21220")]
		public static long GetTotalAllocatedMemoryLong()
		{
			return 0L;
		}

		// Token: 0x060006DF RID: 1759 RVA: 0x00005F58 File Offset: 0x00004158
		[Token(Token = "0x60006DF")]
		[Address(RVA = "0xA291A0", Offset = "0xA285A0", VA = "0x10A291A0")]
		[NativeMethod]
		[Attribute(Name = "StaticAccessorAttribute", RVA = "0x21F40", Offset = "0x21340")]
		[Attribute(Name = "NativeConditionalAttribute", RVA = "0x21F40", Offset = "0x21340")]
		public static long GetTotalReservedMemoryLong()
		{
			return 0L;
		}
	}
}
