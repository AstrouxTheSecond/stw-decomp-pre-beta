using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000002 RID: 2
	[Token(Token = "0x2000002")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x2E030", Offset = "0x2D430")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x2E030", Offset = "0x2D430")]
	public static class RemoteSettings
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000001")]
		[Address(RVA = "0x10713B0", Offset = "0x10707B0", VA = "0x110713B0")]
		[RequiredByNativeCode]
		internal static void RemoteSettingsUpdated(bool wasLastUpdatedFromServer)
		{
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000002")]
		[Address(RVA = "0x1071320", Offset = "0x1070720", VA = "0x11071320")]
		[RequiredByNativeCode]
		internal static void RemoteSettingsBeforeFetchFromServer()
		{
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000003")]
		[Address(RVA = "0x1071360", Offset = "0x1070760", VA = "0x11071360")]
		[RequiredByNativeCode]
		internal static void RemoteSettingsUpdateCompleted(bool wasLastUpdatedFromServer, bool settingsChanged, int response)
		{
		}

		// Token: 0x04000001 RID: 1
		[Token(Token = "0x4000001")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private static RemoteSettings.UpdatedEventHandler Updated;

		// Token: 0x04000002 RID: 2
		[Token(Token = "0x4000002")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private static Action BeforeFetchFromServer;

		// Token: 0x04000003 RID: 3
		[Token(Token = "0x4000003")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private static Action<bool, bool, int> Completed;

		// Token: 0x02000003 RID: 3
		// (Invoke) Token: 0x06000005 RID: 5
		[Token(Token = "0x2000003")]
		public delegate void UpdatedEventHandler();
	}
}
