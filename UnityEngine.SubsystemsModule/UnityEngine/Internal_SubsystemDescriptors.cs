using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000008 RID: 8
	[Token(Token = "0x2000008")]
	internal static class Internal_SubsystemDescriptors
	{
		// Token: 0x0600000C RID: 12 RVA: 0x00002058 File Offset: 0x00000258
		[Token(Token = "0x600000C")]
		[Address(RVA = "0x106F0C0", Offset = "0x106E4C0", VA = "0x1106F0C0")]
		[RequiredByNativeCode]
		internal static bool Internal_AddDescriptor(SubsystemDescriptor descriptor)
		{
			return default(bool);
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600000D")]
		[Address(RVA = "0x106F4A0", Offset = "0x106E8A0", VA = "0x1106F4A0")]
		[RequiredByNativeCode]
		internal static void Internal_InitializeManagedDescriptor(IntPtr ptr, ISubsystemDescriptorImpl desc)
		{
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600000E")]
		[Address(RVA = "0x106F2B0", Offset = "0x106E6B0", VA = "0x1106F2B0")]
		[RequiredByNativeCode]
		internal static void Internal_ClearManagedDescriptors()
		{
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600000F")]
		[Address(RVA = "0x106F530", Offset = "0x106E930", VA = "0x1106F530")]
		static Internal_SubsystemDescriptors()
		{
		}

		// Token: 0x04000005 RID: 5
		[Token(Token = "0x4000005")]
		internal static List<ISubsystemDescriptorImpl> s_IntegratedSubsystemDescriptors;

		// Token: 0x04000006 RID: 6
		[Token(Token = "0x4000006")]
		internal static List<ISubsystemDescriptor> s_StandaloneSubsystemDescriptors;
	}
}
