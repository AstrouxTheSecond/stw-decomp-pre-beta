using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000004 RID: 4
	[Token(Token = "0x2000004")]
	[UsedByNativeCode]
	[StructLayout(0)]
	public abstract class IntegratedSubsystemDescriptor : ISubsystemDescriptorImpl, ISubsystemDescriptor
	{
		// Token: 0x17000002 RID: 2
		// (set) Token: 0x06000002 RID: 2 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000002")]
		IntPtr ISubsystemDescriptorImpl.ptr
		{
			[Token(Token = "0x6000002")]
			[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0", Slot = "4")]
			set
			{
			}
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000003")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		protected IntegratedSubsystemDescriptor()
		{
		}

		// Token: 0x04000001 RID: 1
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000001")]
		internal IntPtr m_Ptr;
	}
}
