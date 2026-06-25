using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	/// <summary>Provides the arguments for the <see cref="M:System.Diagnostics.Tracing.EventSource.OnEventCommand(System.Diagnostics.Tracing.EventCommandEventArgs)" /> callback.</summary>
	// Token: 0x02000630 RID: 1584
	[Token(Token = "0x2000630")]
	public class EventCommandEventArgs : EventArgs
	{
		/// <summary>Gets the command for the callback.</summary>
		/// <returns>The callback command.</returns>
		// Token: 0x170006D7 RID: 1751
		// (get) Token: 0x06002D54 RID: 11604 RVA: 0x00017AC0 File Offset: 0x00015CC0
		// (set) Token: 0x06002D55 RID: 11605 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170006D7")]
		public EventCommand Command
		{
			[Token(Token = "0x6002D54")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			[CompilerGenerated]
			get
			{
				return EventCommand.Update;
			}
			[Token(Token = "0x6002D55")]
			[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
			[CompilerGenerated]
			internal set
			{
			}
		}

		/// <summary>Gets the array of arguments for the callback.</summary>
		/// <returns>An array of callback arguments.</returns>
		// Token: 0x170006D8 RID: 1752
		// (get) Token: 0x06002D56 RID: 11606 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x06002D57 RID: 11607 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170006D8")]
		public IDictionary<string, string> Arguments
		{
			[Token(Token = "0x6002D56")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x6002D57")]
			[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
			[CompilerGenerated]
			internal set
			{
			}
		}

		// Token: 0x06002D58 RID: 11608 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002D58")]
		[Address(RVA = "0x426310", Offset = "0x425710", VA = "0x10426310")]
		internal EventCommandEventArgs(EventCommand command, IDictionary<string, string> arguments, EventSource eventSource, EventListener listener, int perEventSourceSessionId, int etwSessionId, bool enable, EventLevel level, EventKeywords matchAnyKeyword)
		{
		}

		// Token: 0x04001963 RID: 6499
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001963")]
		[CompilerGenerated]
		private EventCommand <Command>k__BackingField;

		// Token: 0x04001964 RID: 6500
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4001964")]
		[CompilerGenerated]
		private IDictionary<string, string> <Arguments>k__BackingField;

		// Token: 0x04001965 RID: 6501
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001965")]
		internal EventSource eventSource;

		// Token: 0x04001966 RID: 6502
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4001966")]
		internal EventDispatcher dispatcher;

		// Token: 0x04001967 RID: 6503
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4001967")]
		internal EventListener listener;

		// Token: 0x04001968 RID: 6504
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4001968")]
		internal int perEventSourceSessionId;

		// Token: 0x04001969 RID: 6505
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4001969")]
		internal int etwSessionId;

		// Token: 0x0400196A RID: 6506
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400196A")]
		internal bool enable;

		// Token: 0x0400196B RID: 6507
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400196B")]
		internal EventLevel level;

		// Token: 0x0400196C RID: 6508
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400196C")]
		internal EventKeywords matchAnyKeyword;

		// Token: 0x0400196D RID: 6509
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x400196D")]
		internal EventCommandEventArgs nextCommand;
	}
}
