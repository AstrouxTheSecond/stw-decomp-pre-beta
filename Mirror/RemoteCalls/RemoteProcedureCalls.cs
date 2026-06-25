using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Cpp2IlInjected;

namespace Mirror.RemoteCalls
{
	// Token: 0x0200008B RID: 139
	[Token(Token = "0x200006C")]
	public static class RemoteProcedureCalls
	{
		// Token: 0x06000409 RID: 1033 RVA: 0x000038A0 File Offset: 0x00001AA0
		[Token(Token = "0x60003C2")]
		[Address(RVA = "0x629340", Offset = "0x628740", VA = "0x10629340")]
		private static bool CheckIfDelegateExists(Type componentType, RemoteCallType remoteCallType, RemoteCallDelegate func, ushort functionHash)
		{
			return default(bool);
		}

		// Token: 0x0600040A RID: 1034 RVA: 0x000038B8 File Offset: 0x00001AB8
		[Token(Token = "0x60003C3")]
		[Address(RVA = "0x629960", Offset = "0x628D60", VA = "0x10629960")]
		internal static ushort RegisterDelegate(Type componentType, string functionFullName, RemoteCallType remoteCallType, RemoteCallDelegate func, bool cmdRequiresAuthority = true)
		{
			return 0;
		}

		// Token: 0x0600040B RID: 1035 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003C4")]
		[Address(RVA = "0x629900", Offset = "0x628D00", VA = "0x10629900")]
		public static void RegisterCommand(Type componentType, string functionFullName, RemoteCallDelegate func, bool requiresAuthority)
		{
		}

		// Token: 0x0600040C RID: 1036 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003C5")]
		[Address(RVA = "0x629A50", Offset = "0x628E50", VA = "0x10629A50")]
		public static void RegisterRpc(Type componentType, string functionFullName, RemoteCallDelegate func)
		{
		}

		// Token: 0x0600040D RID: 1037 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003C6")]
		[Address(RVA = "0x629AB0", Offset = "0x628EB0", VA = "0x10629AB0")]
		internal static void RemoveDelegate(ushort hash)
		{
		}

		// Token: 0x0600040E RID: 1038 RVA: 0x000038D0 File Offset: 0x00001AD0
		[Token(Token = "0x60003C7")]
		[Address(RVA = "0x629760", Offset = "0x628B60", VA = "0x10629760")]
		private static bool GetInvokerForHash(ushort functionHash, RemoteCallType remoteCallType, out Invoker invoker)
		{
			return default(bool);
		}

		// Token: 0x0600040F RID: 1039 RVA: 0x000038E8 File Offset: 0x00001AE8
		[Token(Token = "0x60003C8")]
		[Address(RVA = "0x6297F0", Offset = "0x628BF0", VA = "0x106297F0")]
		internal static bool Invoke(ushort functionHash, RemoteCallType remoteCallType, NetworkReader reader, NetworkBehaviour component, [Optional] NetworkConnectionToClient senderConnection)
		{
			return default(bool);
		}

		// Token: 0x06000410 RID: 1040 RVA: 0x00003900 File Offset: 0x00001B00
		[Token(Token = "0x60003C9")]
		[Address(RVA = "0x629600", Offset = "0x628A00", VA = "0x10629600")]
		internal static bool CommandRequiresAuthority(ushort cmdHash)
		{
			return default(bool);
		}

		// Token: 0x06000411 RID: 1041 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x60003CA")]
		[Address(RVA = "0x6296D0", Offset = "0x628AD0", VA = "0x106296D0")]
		public static RemoteCallDelegate GetDelegate(ushort functionHash)
		{
			return null;
		}

		// Token: 0x06000412 RID: 1042 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60003CB")]
		[Address(RVA = "0x629B20", Offset = "0x628F20", VA = "0x10629B20")]
		static RemoteProcedureCalls()
		{
		}

		// Token: 0x04000183 RID: 387
		[Token(Token = "0x400013F")]
		private static readonly Dictionary<ushort, Invoker> remoteCallDelegates;
	}
}
