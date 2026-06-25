using System;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	/// <summary>Describes the command (<see cref="P:System.Diagnostics.Tracing.EventCommandEventArgs.Command" /> property) that is passed to the <see cref="M:System.Diagnostics.Tracing.EventSource.OnEventCommand(System.Diagnostics.Tracing.EventCommandEventArgs)" /> callback.</summary>
	// Token: 0x02000636 RID: 1590
	[Token(Token = "0x2000636")]
	public enum EventCommand
	{
		/// <summary>Update the event.</summary>
		// Token: 0x04001984 RID: 6532
		[Token(Token = "0x4001984")]
		Update,
		/// <summary>Send the manifest.</summary>
		// Token: 0x04001985 RID: 6533
		[Token(Token = "0x4001985")]
		SendManifest = -1,
		/// <summary>Enable the event.</summary>
		// Token: 0x04001986 RID: 6534
		[Token(Token = "0x4001986")]
		Enable = -2,
		/// <summary>Disable the event.</summary>
		// Token: 0x04001987 RID: 6535
		[Token(Token = "0x4001987")]
		Disable = -3
	}
}
