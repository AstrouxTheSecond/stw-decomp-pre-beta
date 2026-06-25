using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000038 RID: 56
	[Token(Token = "0x2000038")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x358F0", Offset = "0x34CF0")]
	public sealed class ReflectionProbe : Behaviour
	{
		// Token: 0x060000E5 RID: 229 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000E5")]
		[Address(RVA = "0xA2DC30", Offset = "0xA2D030", VA = "0x10A2DC30")]
		[RequiredByNativeCode]
		private static void CallReflectionProbeEvent(ReflectionProbe probe, ReflectionProbe.ReflectionProbeEvent probeEvent)
		{
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000E6")]
		[Address(RVA = "0xA2DC80", Offset = "0xA2D080", VA = "0x10A2DC80")]
		[RequiredByNativeCode]
		private static void CallSetDefaultReflection(Cubemap defaultReflectionCubemap)
		{
		}

		// Token: 0x0400007A RID: 122
		[Token(Token = "0x400007A")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private static Action<ReflectionProbe, ReflectionProbe.ReflectionProbeEvent> reflectionProbeChanged;

		// Token: 0x0400007B RID: 123
		[Token(Token = "0x400007B")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private static Action<Cubemap> defaultReflectionSet;

		// Token: 0x02000039 RID: 57
		[Token(Token = "0x2000039")]
		public enum ReflectionProbeEvent
		{
			// Token: 0x0400007D RID: 125
			[Token(Token = "0x400007D")]
			ReflectionProbeAdded,
			// Token: 0x0400007E RID: 126
			[Token(Token = "0x400007E")]
			ReflectionProbeRemoved
		}
	}
}
