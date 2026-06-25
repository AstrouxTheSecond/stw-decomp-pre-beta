using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine.Analytics
{
	// Token: 0x02000009 RID: 9
	[Token(Token = "0x2000009")]
	[RequiredByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x2EC40", Offset = "0x2E040")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x2EC40", Offset = "0x2E040")]
	public static class AnalyticsSessionInfo
	{
		// Token: 0x06000009 RID: 9 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000009")]
		[Address(RVA = "0x1071280", Offset = "0x1070680", VA = "0x11071280")]
		[RequiredByNativeCode]
		internal static void CallSessionStateChanged(AnalyticsSessionState sessionState, long sessionId, long sessionElapsedTime, bool sessionChanged)
		{
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600000A")]
		[Address(RVA = "0x1071240", Offset = "0x1070640", VA = "0x11071240")]
		[RequiredByNativeCode]
		internal static void CallIdentityTokenChanged(string token)
		{
		}

		// Token: 0x04000017 RID: 23
		[Token(Token = "0x4000017")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private static AnalyticsSessionInfo.SessionStateChanged sessionStateChanged;

		// Token: 0x04000018 RID: 24
		[Token(Token = "0x4000018")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private static AnalyticsSessionInfo.IdentityTokenChanged identityTokenChanged;

		// Token: 0x0200000A RID: 10
		// (Invoke) Token: 0x0600000C RID: 12
		[Token(Token = "0x200000A")]
		public delegate void SessionStateChanged(AnalyticsSessionState sessionState, long sessionId, long sessionElapsedTime, bool sessionChanged);

		// Token: 0x0200000B RID: 11
		// (Invoke) Token: 0x06000010 RID: 16
		[Token(Token = "0x200000B")]
		public delegate void IdentityTokenChanged(string token);
	}
}
