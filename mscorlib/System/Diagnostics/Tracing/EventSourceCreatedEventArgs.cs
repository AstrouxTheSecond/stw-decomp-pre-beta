using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	/// <summary>Provides data for the <see cref="E:System.Diagnostics.Tracing.EventListener.EventSourceCreated" /> event.</summary>
	// Token: 0x02000631 RID: 1585
	[Token(Token = "0x2000631")]
	public class EventSourceCreatedEventArgs : EventArgs
	{
		/// <summary>Get the event source that is attaching to the listener.</summary>
		/// <returns>The event source that is attaching to the listener.</returns>
		// Token: 0x170006D9 RID: 1753
		// (set) Token: 0x06002D59 RID: 11609 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170006D9")]
		internal EventSource EventSource
		{
			[Token(Token = "0x6002D59")]
			[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
			[CompilerGenerated]
			set
			{
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Diagnostics.Tracing.EventSourceCreatedEventArgs" /> class.</summary>
		// Token: 0x06002D5A RID: 11610 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002D5A")]
		[Address(RVA = "0x3DF0F0", Offset = "0x3DE4F0", VA = "0x103DF0F0")]
		public EventSourceCreatedEventArgs()
		{
		}

		// Token: 0x0400196E RID: 6510
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400196E")]
		[CompilerGenerated]
		private EventSource <EventSource>k__BackingField;
	}
}
