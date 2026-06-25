using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace Mirror.Authenticators
{
	// Token: 0x02000002 RID: 2
	[Token(Token = "0x2000002")]
	[Attribute(Name = "AddComponentMenu", RVA = "0x48660", Offset = "0x47A60")]
	[Attribute(Name = "HelpURLAttribute", RVA = "0x48660", Offset = "0x47A60")]
	public class BasicAuthenticator : NetworkAuthenticator
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000001")]
		[Address(RVA = "0xFE6A60", Offset = "0xFE5E60", VA = "0x10FE6A60", Slot = "4")]
		public override void OnStartServer()
		{
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000002")]
		[Address(RVA = "0xFE6B30", Offset = "0xFE5F30", VA = "0x10FE6B30", Slot = "5")]
		public override void OnStopServer()
		{
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000003")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "6")]
		public override void OnServerAuthenticate(NetworkConnectionToClient conn)
		{
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000004")]
		[Address(RVA = "0xFE6790", Offset = "0xFE5B90", VA = "0x10FE6790")]
		public void OnAuthRequestMessage(NetworkConnectionToClient conn, BasicAuthenticator.AuthRequestMessage msg)
		{
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000005")]
		[Address(RVA = "0xFE6730", Offset = "0xFE5B30", VA = "0x10FE6730")]
		private IEnumerator DelayedDisconnect(NetworkConnectionToClient conn, float waitTime)
		{
			return null;
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000006")]
		[Address(RVA = "0xFE69E0", Offset = "0xFE5DE0", VA = "0x10FE69E0", Slot = "7")]
		public override void OnStartClient()
		{
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000007")]
		[Address(RVA = "0xFE6AE0", Offset = "0xFE5EE0", VA = "0x10FE6AE0", Slot = "8")]
		public override void OnStopClient()
		{
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000008")]
		[Address(RVA = "0xFE6980", Offset = "0xFE5D80", VA = "0x10FE6980", Slot = "9")]
		public override void OnClientAuthenticate()
		{
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000009")]
		[Address(RVA = "0xFE68F0", Offset = "0xFE5CF0", VA = "0x10FE68F0")]
		public void OnAuthResponseMessage(BasicAuthenticator.AuthResponseMessage msg)
		{
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600000A")]
		[Address(RVA = "0xFE6B80", Offset = "0xFE5F80", VA = "0x10FE6B80")]
		public BasicAuthenticator()
		{
		}

		// Token: 0x04000001 RID: 1
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000001")]
		[Attribute(Name = "HeaderAttribute", RVA = "0x48750", Offset = "0x47B50")]
		public string serverUsername;

		// Token: 0x04000002 RID: 2
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000002")]
		public string serverPassword;

		// Token: 0x04000003 RID: 3
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000003")]
		[Attribute(Name = "HeaderAttribute", RVA = "0x487B0", Offset = "0x47BB0")]
		public string username;

		// Token: 0x04000004 RID: 4
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000004")]
		public string password;

		// Token: 0x04000005 RID: 5
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000005")]
		private readonly HashSet<NetworkConnection> connectionsPendingDisconnect;

		// Token: 0x02000003 RID: 3
		[Token(Token = "0x2000003")]
		public struct AuthRequestMessage : NetworkMessage
		{
			// Token: 0x04000006 RID: 6
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000006")]
			public string authUsername;

			// Token: 0x04000007 RID: 7
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x4000007")]
			public string authPassword;
		}

		// Token: 0x02000004 RID: 4
		[Token(Token = "0x2000004")]
		public struct AuthResponseMessage : NetworkMessage
		{
			// Token: 0x04000008 RID: 8
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000008")]
			public byte code;

			// Token: 0x04000009 RID: 9
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x4000009")]
			public string message;
		}

		// Token: 0x02000005 RID: 5
		[Token(Token = "0x2000005")]
		[CompilerGenerated]
		private sealed class <DelayedDisconnect>d__11 : IEnumerator<object>, IEnumerator, IDisposable
		{
			// Token: 0x0600000B RID: 11 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600000B")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			[DebuggerHidden]
			public <DelayedDisconnect>d__11(int <>1__state)
			{
			}

			// Token: 0x0600000C RID: 12 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600000C")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			// Token: 0x0600000D RID: 13 RVA: 0x00002058 File Offset: 0x00000258
			[Token(Token = "0x600000D")]
			[Address(RVA = "0xFE9680", Offset = "0xFE8A80", VA = "0x10FE9680", Slot = "6")]
			private bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x17000001 RID: 1
			// (get) Token: 0x0600000E RID: 14 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x17000001")]
			object IEnumerator<object>.Current
			{
				[Token(Token = "0x600000E")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x0600000F RID: 15 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600000F")]
			[Address(RVA = "0xFE9770", Offset = "0xFE8B70", VA = "0x10FE9770", Slot = "8")]
			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			// Token: 0x17000002 RID: 2
			// (get) Token: 0x06000010 RID: 16 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x17000002")]
			object IEnumerator.Current
			{
				[Token(Token = "0x6000010")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "7")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x0400000A RID: 10
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400000A")]
			private int <>1__state;

			// Token: 0x0400000B RID: 11
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x400000B")]
			private object <>2__current;

			// Token: 0x0400000C RID: 12
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x400000C")]
			public float waitTime;

			// Token: 0x0400000D RID: 13
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x400000D")]
			public BasicAuthenticator <>4__this;

			// Token: 0x0400000E RID: 14
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x400000E")]
			public NetworkConnectionToClient conn;
		}
	}
}
