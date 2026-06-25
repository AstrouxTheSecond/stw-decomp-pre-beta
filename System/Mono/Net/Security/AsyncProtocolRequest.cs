using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Cpp2IlInjected;

namespace Mono.Net.Security
{
	// Token: 0x02000053 RID: 83
	[Token(Token = "0x2000053")]
	internal abstract class AsyncProtocolRequest
	{
		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000131 RID: 305 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700001E")]
		public MobileAuthenticatedStream Parent
		{
			[Token(Token = "0x6000131")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000132 RID: 306 RVA: 0x00002460 File Offset: 0x00000660
		[Token(Token = "0x1700001F")]
		public bool RunSynchronously
		{
			[Token(Token = "0x6000132")]
			[Address(RVA = "0x31F630", Offset = "0x31EA30", VA = "0x1031F630")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000133 RID: 307 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000020")]
		public string Name
		{
			[Token(Token = "0x6000133")]
			[Address(RVA = "0x5D1DF0", Offset = "0x5D11F0", VA = "0x105D1DF0")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000134 RID: 308 RVA: 0x00002478 File Offset: 0x00000678
		// (set) Token: 0x06000135 RID: 309 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000021")]
		public int UserResult
		{
			[Token(Token = "0x6000134")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			[CompilerGenerated]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000135")]
			[Address(RVA = "0x1AC4F0", Offset = "0x1AB8F0", VA = "0x101AC4F0")]
			[CompilerGenerated]
			protected set
			{
			}
		}

		// Token: 0x06000136 RID: 310 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000136")]
		[Address(RVA = "0x5D1A20", Offset = "0x5D0E20", VA = "0x105D1A20")]
		public AsyncProtocolRequest(MobileAuthenticatedStream parent, bool sync)
		{
		}

		// Token: 0x06000137 RID: 311 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000137")]
		[Address(RVA = "0x5D1C10", Offset = "0x5D1010", VA = "0x105D1C10")]
		internal void RequestRead(int size)
		{
		}

		// Token: 0x06000138 RID: 312 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000138")]
		[Address(RVA = "0x5D1CC0", Offset = "0x5D10C0", VA = "0x105D1CC0")]
		internal void RequestWrite()
		{
		}

		// Token: 0x06000139 RID: 313 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000139")]
		[Address(RVA = "0x5D1CD0", Offset = "0x5D10D0", VA = "0x105D1CD0")]
		internal Task<AsyncProtocolResult> StartOperation(CancellationToken cancellationToken)
		{
			return null;
		}

		// Token: 0x0600013A RID: 314 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600013A")]
		[Address(RVA = "0x5D1B50", Offset = "0x5D0F50", VA = "0x105D1B50")]
		private Task ProcessOperation(CancellationToken cancellationToken)
		{
			return null;
		}

		// Token: 0x0600013B RID: 315 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600013B")]
		[Address(RVA = "0x5D1A80", Offset = "0x5D0E80", VA = "0x105D1A80")]
		private Task<int?> InnerRead(CancellationToken cancellationToken)
		{
			return null;
		}

		// Token: 0x0600013C RID: 316
		[Token(Token = "0x600013C")]
		[Address(Slot = "4")]
		protected abstract AsyncOperationStatus Run(AsyncOperationStatus status);

		// Token: 0x0600013D RID: 317 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600013D")]
		[Address(RVA = "0x5D1D90", Offset = "0x5D1190", VA = "0x105D1D90", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x040000AB RID: 171
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000AB")]
		[CompilerGenerated]
		private readonly MobileAuthenticatedStream <Parent>k__BackingField;

		// Token: 0x040000AC RID: 172
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40000AC")]
		[CompilerGenerated]
		private readonly bool <RunSynchronously>k__BackingField;

		// Token: 0x040000AD RID: 173
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000AD")]
		[CompilerGenerated]
		private int <UserResult>k__BackingField;

		// Token: 0x040000AE RID: 174
		[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40000AE")]
		private int Started;

		// Token: 0x040000AF RID: 175
		[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40000AF")]
		private int RequestedSize;

		// Token: 0x040000B0 RID: 176
		[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40000B0")]
		private int WriteRequested;

		// Token: 0x040000B1 RID: 177
		[Cpp2IlInjected.FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40000B1")]
		private readonly object locker;

		// Token: 0x02000054 RID: 84
		[Token(Token = "0x2000054")]
		[CompilerGenerated]
		[StructLayout(3)]
		private struct <StartOperation>d__23 : IAsyncStateMachine
		{
			// Token: 0x0600013E RID: 318 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600013E")]
			[Address(RVA = "0x5DD900", Offset = "0x5DCD00", VA = "0x105DD900", Slot = "4")]
			private void MoveNext()
			{
			}

			// Token: 0x0600013F RID: 319 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600013F")]
			[Address(RVA = "0x5DDC80", Offset = "0x5DD080", VA = "0x105DDC80", Slot = "5")]
			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			// Token: 0x040000B2 RID: 178
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40000B2")]
			public int <>1__state;

			// Token: 0x040000B3 RID: 179
			[Cpp2IlInjected.FieldOffset(Offset = "0x4")]
			[Token(Token = "0x40000B3")]
			public AsyncTaskMethodBuilder<AsyncProtocolResult> <>t__builder;

			// Token: 0x040000B4 RID: 180
			[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
			[Token(Token = "0x40000B4")]
			public AsyncProtocolRequest <>4__this;

			// Token: 0x040000B5 RID: 181
			[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
			[Token(Token = "0x40000B5")]
			public CancellationToken cancellationToken;

			// Token: 0x040000B6 RID: 182
			[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
			[Token(Token = "0x40000B6")]
			private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter <>u__1;
		}

		// Token: 0x02000055 RID: 85
		[Token(Token = "0x2000055")]
		[CompilerGenerated]
		[StructLayout(3)]
		private struct <ProcessOperation>d__24 : IAsyncStateMachine
		{
			// Token: 0x06000140 RID: 320 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000140")]
			[Address(RVA = "0x5DD420", Offset = "0x5DC820", VA = "0x105DD420", Slot = "4")]
			private void MoveNext()
			{
			}

			// Token: 0x06000141 RID: 321 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000141")]
			[Address(RVA = "0x5DCC70", Offset = "0x5DC070", VA = "0x105DCC70", Slot = "5")]
			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			// Token: 0x040000B7 RID: 183
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40000B7")]
			public int <>1__state;

			// Token: 0x040000B8 RID: 184
			[Cpp2IlInjected.FieldOffset(Offset = "0x4")]
			[Token(Token = "0x40000B8")]
			public AsyncTaskMethodBuilder <>t__builder;

			// Token: 0x040000B9 RID: 185
			[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
			[Token(Token = "0x40000B9")]
			public CancellationToken cancellationToken;

			// Token: 0x040000BA RID: 186
			[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
			[Token(Token = "0x40000BA")]
			public AsyncProtocolRequest <>4__this;

			// Token: 0x040000BB RID: 187
			[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
			[Token(Token = "0x40000BB")]
			private AsyncOperationStatus <status>5__1;

			// Token: 0x040000BC RID: 188
			[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x40000BC")]
			private AsyncOperationStatus <newStatus>5__2;

			// Token: 0x040000BD RID: 189
			[Cpp2IlInjected.FieldOffset(Offset = "0x20")]
			[Token(Token = "0x40000BD")]
			private ConfiguredTaskAwaitable<int?>.ConfiguredTaskAwaiter <>u__1;

			// Token: 0x040000BE RID: 190
			[Cpp2IlInjected.FieldOffset(Offset = "0x28")]
			[Token(Token = "0x40000BE")]
			private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter <>u__2;
		}

		// Token: 0x02000056 RID: 86
		[Token(Token = "0x2000056")]
		[CompilerGenerated]
		[StructLayout(3)]
		private struct <InnerRead>d__25 : IAsyncStateMachine
		{
			// Token: 0x06000142 RID: 322 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000142")]
			[Address(RVA = "0x5DC2A0", Offset = "0x5DB6A0", VA = "0x105DC2A0", Slot = "4")]
			private void MoveNext()
			{
			}

			// Token: 0x06000143 RID: 323 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000143")]
			[Address(RVA = "0x5DC610", Offset = "0x5DBA10", VA = "0x105DC610", Slot = "5")]
			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			// Token: 0x040000BF RID: 191
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40000BF")]
			public int <>1__state;

			// Token: 0x040000C0 RID: 192
			[Cpp2IlInjected.FieldOffset(Offset = "0x4")]
			[Token(Token = "0x40000C0")]
			public AsyncTaskMethodBuilder<int?> <>t__builder;

			// Token: 0x040000C1 RID: 193
			[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
			[Token(Token = "0x40000C1")]
			public AsyncProtocolRequest <>4__this;

			// Token: 0x040000C2 RID: 194
			[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
			[Token(Token = "0x40000C2")]
			public CancellationToken cancellationToken;

			// Token: 0x040000C3 RID: 195
			[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
			[Token(Token = "0x40000C3")]
			private int <requestedSize>5__1;

			// Token: 0x040000C4 RID: 196
			[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x40000C4")]
			private int? <totalRead>5__2;

			// Token: 0x040000C5 RID: 197
			[Cpp2IlInjected.FieldOffset(Offset = "0x24")]
			[Token(Token = "0x40000C5")]
			private ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter <>u__1;
		}
	}
}
