using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000009 RID: 9
	[Token(Token = "0x2000009")]
	[NativeType]
	public static class SubsystemManager
	{
		// Token: 0x06000010 RID: 16 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000010")]
		[Address(RVA = "0x106FD50", Offset = "0x106F150", VA = "0x1106FD50")]
		static SubsystemManager()
		{
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000011")]
		[Address(RVA = "0x106FD20", Offset = "0x106F120", VA = "0x1106FD20")]
		internal static void ReportSingleSubsystemAnalytics(string id)
		{
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000012")]
		[Address(RVA = "0x106FD50", Offset = "0x106F150", VA = "0x1106FD50")]
		internal static void StaticConstructScriptingClassMap()
		{
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000013")]
		[Address(RVA = "0x106FC90", Offset = "0x106F090", VA = "0x1106FC90")]
		[RequiredByNativeCode]
		private static void Internal_ReloadSubsystemsStarted()
		{
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000014")]
		[Address(RVA = "0x106FC00", Offset = "0x106F000", VA = "0x1106FC00")]
		[RequiredByNativeCode]
		private static void Internal_ReloadSubsystemsCompleted()
		{
		}

		// Token: 0x04000007 RID: 7
		[Token(Token = "0x4000007")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private static Action reloadSubsytemsStarted;

		// Token: 0x04000008 RID: 8
		[Token(Token = "0x4000008")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private static Action reloadSubsytemsCompleted;
	}
}
