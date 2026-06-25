using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine.Experimental.Rendering
{
	// Token: 0x02000220 RID: 544
	[Token(Token = "0x2000220")]
	[RequiredByNativeCode]
	internal class ScriptableRuntimeReflectionSystemWrapper
	{
		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x06000942 RID: 2370 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000943 RID: 2371 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001C7")]
		internal IScriptableRuntimeReflectionSystem implementation
		{
			[Token(Token = "0x6000942")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x6000943")]
			[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x06000944 RID: 2372 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000944")]
		[Address(RVA = "0xA9C180", Offset = "0xA9B580", VA = "0x10A9C180")]
		[RequiredByNativeCode]
		private void Internal_ScriptableRuntimeReflectionSystemWrapper_TickRealtimeProbes(out bool result)
		{
		}

		// Token: 0x06000945 RID: 2373 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000945")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public ScriptableRuntimeReflectionSystemWrapper()
		{
		}

		// Token: 0x0400066B RID: 1643
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400066B")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private IScriptableRuntimeReflectionSystem <implementation>k__BackingField;
	}
}
