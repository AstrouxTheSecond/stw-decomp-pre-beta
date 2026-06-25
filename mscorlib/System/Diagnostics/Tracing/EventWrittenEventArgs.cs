using System;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	/// <summary>Provides data for the <see cref="M:System.Diagnostics.Tracing.EventListener.OnEventWritten(System.Diagnostics.Tracing.EventWrittenEventArgs)" /> callback.</summary>
	// Token: 0x02000632 RID: 1586
	[Token(Token = "0x2000632")]
	public class EventWrittenEventArgs : EventArgs
	{
		/// <summary>Gets the name of the event.</summary>
		/// <returns>The name of the event.</returns>
		// Token: 0x170006DA RID: 1754
		// (set) Token: 0x06002D5B RID: 11611 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170006DA")]
		internal string EventName
		{
			[Token(Token = "0x6002D5B")]
			[Address(RVA = "0x1A9160", Offset = "0x1A8560", VA = "0x101A9160")]
			set
			{
			}
		}

		/// <summary>Gets the event identifier.</summary>
		/// <returns>The event identifier.</returns>
		// Token: 0x170006DB RID: 1755
		// (set) Token: 0x06002D5C RID: 11612 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170006DB")]
		internal int EventId
		{
			[Token(Token = "0x6002D5C")]
			[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
			[CompilerGenerated]
			set
			{
			}
		}

		/// <summary>Gets the identifier of an activity that is related to the activity represented by the current instance.</summary>
		/// <returns>The identifier of the related activity, or <see cref="F:System.Guid.Empty" /> if there is no related activity.</returns>
		// Token: 0x170006DC RID: 1756
		// (set) Token: 0x06002D5D RID: 11613 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170006DC")]
		internal Guid RelatedActivityId
		{
			[Token(Token = "0x6002D5D")]
			[Address(RVA = "0x3DF410", Offset = "0x3DE810", VA = "0x103DF410")]
			[CompilerGenerated]
			set
			{
			}
		}

		/// <summary>Gets the payload for the event.</summary>
		/// <returns>The payload for the event.</returns>
		// Token: 0x170006DD RID: 1757
		// (set) Token: 0x06002D5E RID: 11614 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170006DD")]
		internal ReadOnlyCollection<object> Payload
		{
			[Token(Token = "0x6002D5E")]
			[Address(RVA = "0x2B0E20", Offset = "0x2B0220", VA = "0x102B0E20")]
			[CompilerGenerated]
			set
			{
			}
		}

		/// <summary>Returns a list of strings that represent the property names of the event.</summary>
		/// <returns>Returns <see cref="T:System.Collections.ObjectModel.ReadOnlyCollection`1" />.</returns>
		// Token: 0x170006DE RID: 1758
		// (set) Token: 0x06002D5F RID: 11615 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170006DE")]
		internal ReadOnlyCollection<string> PayloadNames
		{
			[Token(Token = "0x6002D5F")]
			[Address(RVA = "0x1CA1C0", Offset = "0x1C95C0", VA = "0x101CA1C0")]
			set
			{
			}
		}

		/// <summary>Gets the message for the event.</summary>
		/// <returns>The message for the event.</returns>
		// Token: 0x170006DF RID: 1759
		// (set) Token: 0x06002D60 RID: 11616 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170006DF")]
		internal string Message
		{
			[Token(Token = "0x6002D60")]
			[Address(RVA = "0x1AC420", Offset = "0x1AB820", VA = "0x101AC420")]
			set
			{
			}
		}

		// Token: 0x06002D61 RID: 11617 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002D61")]
		[Address(RVA = "0x3DF3B0", Offset = "0x3DE7B0", VA = "0x103DF3B0")]
		internal EventWrittenEventArgs(EventSource eventSource)
		{
		}

		// Token: 0x0400196F RID: 6511
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400196F")]
		[CompilerGenerated]
		private int <EventId>k__BackingField;

		// Token: 0x04001970 RID: 6512
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4001970")]
		[CompilerGenerated]
		private Guid <RelatedActivityId>k__BackingField;

		// Token: 0x04001971 RID: 6513
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4001971")]
		[CompilerGenerated]
		private ReadOnlyCollection<object> <Payload>k__BackingField;

		// Token: 0x04001972 RID: 6514
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4001972")]
		private string m_message;

		// Token: 0x04001973 RID: 6515
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4001973")]
		private string m_eventName;

		// Token: 0x04001974 RID: 6516
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4001974")]
		private EventSource m_eventSource;

		// Token: 0x04001975 RID: 6517
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4001975")]
		private ReadOnlyCollection<string> m_payloadNames;
	}
}
