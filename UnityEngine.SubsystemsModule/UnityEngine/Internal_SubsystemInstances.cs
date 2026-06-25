using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000007 RID: 7
	[Token(Token = "0x2000007")]
	internal static class Internal_SubsystemInstances
	{
		// Token: 0x06000007 RID: 7 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000007")]
		[Address(RVA = "0x106F950", Offset = "0x106ED50", VA = "0x1106F950")]
		[RequiredByNativeCode]
		internal static void Internal_InitializeManagedInstance(IntPtr ptr, IntegratedSubsystem inst)
		{
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000008")]
		[Address(RVA = "0x106F5A0", Offset = "0x106E9A0", VA = "0x1106F5A0")]
		[RequiredByNativeCode]
		internal static void Internal_ClearManagedInstances()
		{
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000009")]
		[Address(RVA = "0x106F9F0", Offset = "0x106EDF0", VA = "0x1106F9F0")]
		[RequiredByNativeCode]
		internal static void Internal_RemoveInstanceByPtr(IntPtr ptr)
		{
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600000A")]
		[Address(RVA = "0x106F780", Offset = "0x106EB80", VA = "0x1106F780")]
		internal static IntegratedSubsystem Internal_GetInstanceByPtr(IntPtr ptr)
		{
			return null;
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600000B")]
		[Address(RVA = "0x106FB90", Offset = "0x106EF90", VA = "0x1106FB90")]
		static Internal_SubsystemInstances()
		{
		}

		// Token: 0x04000003 RID: 3
		[Token(Token = "0x4000003")]
		internal static List<ISubsystem> s_IntegratedSubsystemInstances;

		// Token: 0x04000004 RID: 4
		[Token(Token = "0x4000004")]
		internal static List<ISubsystem> s_StandaloneSubsystemInstances;
	}
}
