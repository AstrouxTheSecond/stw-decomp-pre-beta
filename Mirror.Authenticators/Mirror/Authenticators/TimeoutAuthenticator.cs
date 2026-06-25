using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace Mirror.Authenticators
{
	// Token: 0x02000009 RID: 9
	[Token(Token = "0x2000009")]
	[Attribute(Name = "AddComponentMenu", RVA = "0x49D20", Offset = "0x49120")]
	public class TimeoutAuthenticator : NetworkAuthenticator
	{
		// Token: 0x0600001A RID: 26 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600001A")]
		[Address(RVA = "0xFE91A0", Offset = "0xFE85A0", VA = "0x10FE91A0")]
		public void Awake()
		{
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600001B")]
		[Address(RVA = "0xFE9460", Offset = "0xFE8860", VA = "0x10FE9460", Slot = "4")]
		public override void OnStartServer()
		{
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600001C")]
		[Address(RVA = "0xFE9490", Offset = "0xFE8890", VA = "0x10FE9490", Slot = "5")]
		public override void OnStopServer()
		{
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600001D")]
		[Address(RVA = "0x1F4770", Offset = "0x1F3B70", VA = "0x101F4770", Slot = "7")]
		public override void OnStartClient()
		{
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600001E")]
		[Address(RVA = "0x1F47A0", Offset = "0x1F3BA0", VA = "0x101F47A0", Slot = "8")]
		public override void OnStopClient()
		{
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600001F")]
		[Address(RVA = "0xFE93D0", Offset = "0xFE87D0", VA = "0x10FE93D0", Slot = "6")]
		public override void OnServerAuthenticate(NetworkConnectionToClient conn)
		{
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000020")]
		[Address(RVA = "0xFE92B0", Offset = "0xFE86B0", VA = "0x10FE92B0", Slot = "9")]
		public override void OnClientAuthenticate()
		{
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000021")]
		[Address(RVA = "0xFE9250", Offset = "0xFE8650", VA = "0x10FE9250")]
		private IEnumerator BeginAuthentication(NetworkConnection conn)
		{
			return null;
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000022")]
		[Address(RVA = "0xFE9510", Offset = "0xFE8910", VA = "0x10FE9510")]
		public TimeoutAuthenticator()
		{
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000023")]
		[Address(RVA = "0xFE94C0", Offset = "0xFE88C0", VA = "0x10FE94C0")]
		[CompilerGenerated]
		private void <Awake>b__2_0(NetworkConnectionToClient connection)
		{
		}

		// Token: 0x04000010 RID: 16
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000010")]
		public NetworkAuthenticator authenticator;

		// Token: 0x04000011 RID: 17
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000011")]
		[Attribute(Name = "RangeAttribute", RVA = "0x49DC0", Offset = "0x491C0")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x49DC0", Offset = "0x491C0")]
		public float timeout;

		// Token: 0x0200000A RID: 10
		[Token(Token = "0x200000A")]
		[CompilerGenerated]
		private sealed class <BeginAuthentication>d__9 : IEnumerator<object>, IEnumerator, IDisposable
		{
			// Token: 0x06000024 RID: 36 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000024")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			[DebuggerHidden]
			public <BeginAuthentication>d__9(int <>1__state)
			{
			}

			// Token: 0x06000025 RID: 37 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000025")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			// Token: 0x06000026 RID: 38 RVA: 0x00002070 File Offset: 0x00000270
			[Token(Token = "0x6000026")]
			[Address(RVA = "0xFE9530", Offset = "0xFE8930", VA = "0x10FE9530", Slot = "6")]
			private bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x17000003 RID: 3
			// (get) Token: 0x06000027 RID: 39 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x17000003")]
			object IEnumerator<object>.Current
			{
				[Token(Token = "0x6000027")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x06000028 RID: 40 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000028")]
			[Address(RVA = "0xFE9630", Offset = "0xFE8A30", VA = "0x10FE9630", Slot = "8")]
			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			// Token: 0x17000004 RID: 4
			// (get) Token: 0x06000029 RID: 41 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x17000004")]
			object IEnumerator.Current
			{
				[Token(Token = "0x6000029")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "7")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x04000012 RID: 18
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000012")]
			private int <>1__state;

			// Token: 0x04000013 RID: 19
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000013")]
			private object <>2__current;

			// Token: 0x04000014 RID: 20
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000014")]
			public TimeoutAuthenticator <>4__this;

			// Token: 0x04000015 RID: 21
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4000015")]
			public NetworkConnection conn;
		}
	}
}
