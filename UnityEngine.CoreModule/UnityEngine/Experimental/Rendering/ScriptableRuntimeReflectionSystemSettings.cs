using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine.Experimental.Rendering
{
	// Token: 0x0200021F RID: 543
	[Token(Token = "0x200021F")]
	[RequiredByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x35B10", Offset = "0x34F10")]
	public static class ScriptableRuntimeReflectionSystemSettings
	{
		// Token: 0x170001C5 RID: 453
		// (set) Token: 0x0600093E RID: 2366 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001C5")]
		private static IScriptableRuntimeReflectionSystem Internal_ScriptableRuntimeReflectionSystemSettings_system
		{
			[Token(Token = "0x600093E")]
			[Address(RVA = "0xA9C080", Offset = "0xA9B480", VA = "0x10A9C080")]
			[RequiredByNativeCode]
			set
			{
			}
		}

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x0600093F RID: 2367 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170001C6")]
		private static ScriptableRuntimeReflectionSystemWrapper Internal_ScriptableRuntimeReflectionSystemSettings_instance
		{
			[Token(Token = "0x600093F")]
			[Address(RVA = "0xA9C030", Offset = "0xA9B430", VA = "0x10A9C030")]
			[RequiredByNativeCode]
			get
			{
				return null;
			}
		}

		// Token: 0x06000940 RID: 2368 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000940")]
		[Address(RVA = "0xA9BFC0", Offset = "0xA9B3C0", VA = "0x10A9BFC0")]
		[RuntimeInitializeOnLoadMethod]
		[Attribute(Name = "StaticAccessorAttribute", RVA = "0x35CD0", Offset = "0x350D0")]
		private static void ScriptingDirtyReflectionSystemInstance()
		{
		}

		// Token: 0x06000941 RID: 2369 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000941")]
		[Address(RVA = "0xA9BFE0", Offset = "0xA9B3E0", VA = "0x10A9BFE0")]
		static ScriptableRuntimeReflectionSystemSettings()
		{
		}

		// Token: 0x0400066A RID: 1642
		[Token(Token = "0x400066A")]
		private static ScriptableRuntimeReflectionSystemWrapper s_Instance;
	}
}
