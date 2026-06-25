using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	/// <summary>Provides methods for enabling and disabling events from event sources.</summary>
	// Token: 0x0200062F RID: 1583
	[Token(Token = "0x200062F")]
	public class EventListener
	{
		/// <summary>Called for all existing event sources when the event listener is created and when a new event source is attached to the listener.</summary>
		/// <param name="eventSource">The event source.</param>
		// Token: 0x06002D4E RID: 11598 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002D4E")]
		[Address(RVA = "0x426E30", Offset = "0x426230", VA = "0x10426E30", Slot = "4")]
		protected internal virtual void OnEventSourceCreated(EventSource eventSource)
		{
		}

		/// <summary>Called whenever an event has been written by an event source for which the event listener has enabled events.</summary>
		/// <param name="eventData">The event arguments that describe the event.</param>
		// Token: 0x06002D4F RID: 11599 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002D4F")]
		[Address(RVA = "0x426EA0", Offset = "0x4262A0", VA = "0x10426EA0", Slot = "5")]
		protected internal virtual void OnEventWritten(EventWrittenEventArgs eventData)
		{
		}

		// Token: 0x06002D50 RID: 11600 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002D50")]
		[Address(RVA = "0x426830", Offset = "0x425C30", VA = "0x10426830")]
		internal static void AddEventSource(EventSource newEventSource)
		{
		}

		// Token: 0x06002D51 RID: 11601 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002D51")]
		[Address(RVA = "0x426C20", Offset = "0x426020", VA = "0x10426C20")]
		private static void DisposeOnShutdown(object sender, EventArgs e)
		{
		}

		// Token: 0x170006D6 RID: 1750
		// (get) Token: 0x06002D52 RID: 11602 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170006D6")]
		internal static object EventListenersLock
		{
			[Token(Token = "0x6002D52")]
			[Address(RVA = "0x426F40", Offset = "0x426340", VA = "0x10426F40")]
			get
			{
				return null;
			}
		}

		// Token: 0x06002D53 RID: 11603 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6002D53")]
		[Address(RVA = "0x426EE0", Offset = "0x4262E0", VA = "0x10426EE0")]
		static EventListener()
		{
		}

		// Token: 0x0400195A RID: 6490
		[Token(Token = "0x400195A")]
		private static readonly object s_EventSourceCreatedLock;

		// Token: 0x0400195B RID: 6491
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400195B")]
		[CompilerGenerated]
		private EventHandler<EventSourceCreatedEventArgs> _EventSourceCreated;

		// Token: 0x0400195C RID: 6492
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400195C")]
		[CompilerGenerated]
		private EventHandler<EventWrittenEventArgs> EventWritten;

		// Token: 0x0400195D RID: 6493
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400195D")]
		internal EventListener m_Next;

		// Token: 0x0400195E RID: 6494
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400195E")]
		internal ActivityFilter m_activityFilter;

		// Token: 0x0400195F RID: 6495
		[Token(Token = "0x400195F")]
		internal static EventListener s_Listeners;

		// Token: 0x04001960 RID: 6496
		[Token(Token = "0x4001960")]
		internal static List<WeakReference> s_EventSources;

		// Token: 0x04001961 RID: 6497
		[Token(Token = "0x4001961")]
		private static bool s_CreatingListener;

		// Token: 0x04001962 RID: 6498
		[Token(Token = "0x4001962")]
		private static bool s_EventSourceShutdownRegistered;
	}
}
