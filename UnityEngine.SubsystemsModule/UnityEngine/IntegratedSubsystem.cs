using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200000B RID: 11
	[Token(Token = "0x200000B")]
	[NativeType]
	[UsedByNativeCode]
	[StructLayout(0)]
	public class IntegratedSubsystem : ISubsystem
	{
		// Token: 0x06000015 RID: 21 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000015")]
		[Address(RVA = "0x106F090", Offset = "0x106E490", VA = "0x1106F090")]
		internal void SetHandle(IntegratedSubsystem inst)
		{
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000016")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public IntegratedSubsystem()
		{
		}

		// Token: 0x04000009 RID: 9
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000009")]
		internal IntPtr m_Ptr;

		// Token: 0x0400000A RID: 10
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400000A")]
		internal ISubsystemDescriptor m_subsystemDescriptor;
	}
}
