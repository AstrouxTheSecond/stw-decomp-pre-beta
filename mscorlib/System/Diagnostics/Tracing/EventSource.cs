using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	/// <summary>Provides the ability to create events for event tracing for Windows (ETW).</summary>
	// Token: 0x02000615 RID: 1557
	[Token(Token = "0x2000615")]
	public class EventSource : IDisposable
	{
		// Token: 0x06002C73 RID: 11379 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C73")]
		[Address(RVA = "0x4348A0", Offset = "0x433CA0", VA = "0x104348A0")]
		private unsafe void WriteMultiMerge(string eventName, ref EventSourceOptions options, TraceLoggingEventTypes eventTypes, Guid* activityID, Guid* childActivityID, params object[] values)
		{
		}

		// Token: 0x06002C74 RID: 11380 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C74")]
		[Address(RVA = "0x434440", Offset = "0x433840", VA = "0x10434440")]
		private unsafe void WriteMultiMergeInner(string eventName, ref EventSourceOptions options, TraceLoggingEventTypes eventTypes, Guid* activityID, Guid* childActivityID, params object[] values)
		{
		}

		// Token: 0x06002C75 RID: 11381 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C75")]
		[Address(RVA = "0x434940", Offset = "0x433D40", VA = "0x10434940")]
		internal unsafe void WriteMultiMerge(string eventName, ref EventSourceOptions options, TraceLoggingEventTypes eventTypes, Guid* activityID, Guid* childActivityID, EventSource.EventData* data)
		{
		}

		// Token: 0x06002C76 RID: 11382 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C76")]
		[Address(RVA = "0x432570", Offset = "0x431970", VA = "0x10432570")]
		[NonEvent]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x3A900", Offset = "0x39D00")]
		private unsafe void WriteCleanup(GCHandle* pPins, int cPins)
		{
		}

		// Token: 0x06002C77 RID: 11383 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C77")]
		[Address(RVA = "0x42FEB0", Offset = "0x42F2B0", VA = "0x1042FEB0")]
		private void InitializeProviderMetadata()
		{
		}

		// Token: 0x06002C78 RID: 11384 RVA: 0x00017418 File Offset: 0x00015618
		[Token(Token = "0x6002C78")]
		[Address(RVA = "0x42AB80", Offset = "0x429F80", VA = "0x1042AB80")]
		private static int AddValueToMetaData(List<byte> metaData, string value)
		{
			return 0;
		}

		// Token: 0x06002C79 RID: 11385 RVA: 0x00017430 File Offset: 0x00015630
		[Token(Token = "0x6002C79")]
		[Address(RVA = "0x42FDC0", Offset = "0x42F1C0", VA = "0x1042FDC0")]
		private static int HexDigit(char c)
		{
			return 0;
		}

		// Token: 0x06002C7A RID: 11386 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002C7A")]
		[Address(RVA = "0x432030", Offset = "0x431430", VA = "0x10432030")]
		private NameInfo UpdateDescriptor(string name, TraceLoggingEventTypes eventInfo, ref EventSourceOptions options, out EventDescriptor descriptor)
		{
			return null;
		}

		/// <summary>The friendly name of the class that is derived from the event source.</summary>
		/// <returns>The friendly name of the derived class.  The default is the simple name of the class.</returns>
		// Token: 0x170006B2 RID: 1714
		// (get) Token: 0x06002C7B RID: 11387 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170006B2")]
		public string Name
		{
			[Token(Token = "0x6002C7B")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
		}

		/// <summary>The unique identifier for the event source.</summary>
		/// <returns>A unique identifier for the event source.</returns>
		// Token: 0x170006B3 RID: 1715
		// (get) Token: 0x06002C7C RID: 11388 RVA: 0x00017448 File Offset: 0x00015648
		[Token(Token = "0x170006B3")]
		public Guid Guid
		{
			[Token(Token = "0x6002C7C")]
			[Address(RVA = "0x2AFED0", Offset = "0x2AF2D0", VA = "0x102AFED0")]
			get
			{
				return default(Guid);
			}
		}

		/// <summary>Determines whether the current event source is enabled.</summary>
		/// <returns>
		///   <see langword="true" /> if the current event source is enabled; otherwise, <see langword="false" />.</returns>
		// Token: 0x06002C7D RID: 11389 RVA: 0x00017460 File Offset: 0x00015660
		[Token(Token = "0x6002C7D")]
		[Address(RVA = "0x2B0DF0", Offset = "0x2B01F0", VA = "0x102B0DF0")]
		public bool IsEnabled()
		{
			return default(bool);
		}

		/// <summary>Determines whether the current event source that has the specified level and keyword is enabled.</summary>
		/// <param name="level">The level of the event source.</param>
		/// <param name="keywords">The keyword of the event source.</param>
		/// <returns>
		///   <see langword="true" /> if the event source is enabled; otherwise, <see langword="false" />.</returns>
		// Token: 0x06002C7E RID: 11390 RVA: 0x00017478 File Offset: 0x00015678
		[Token(Token = "0x6002C7E")]
		[Address(RVA = "0x4308A0", Offset = "0x42FCA0", VA = "0x104308A0")]
		public bool IsEnabled(EventLevel level, EventKeywords keywords)
		{
			return default(bool);
		}

		/// <summary>Determines whether the current event source is enabled for events with the specified level, keywords and channel.</summary>
		/// <param name="level">The event level to check. An event source will be considered enabled when its level is greater than or equal to <paramref name="level" />.</param>
		/// <param name="keywords">The event keywords to check.</param>
		/// <param name="channel">The event channel to check.</param>
		/// <returns>
		///   <see langword="true" /> if the event source is enabled for the specified event level, keywords and channel; otherwise, <see langword="false" />.  
		/// The result of this method is only an approximation of whether a particular event is active.  Use it to avoid expensive computation for logging when logging is disabled. Event sources may have additional filtering that determines their activity.</returns>
		// Token: 0x06002C7F RID: 11391 RVA: 0x00017490 File Offset: 0x00015690
		[Token(Token = "0x6002C7F")]
		[Address(RVA = "0x4308A0", Offset = "0x42FCA0", VA = "0x104308A0")]
		public bool IsEnabled(EventLevel level, EventKeywords keywords, EventChannel channel)
		{
			return default(bool);
		}

		/// <summary>Gets the unique identifier for this implementation of the event source.</summary>
		/// <param name="eventSourceType">The type of the event source.</param>
		/// <returns>A unique identifier for this event source type.</returns>
		// Token: 0x06002C80 RID: 11392 RVA: 0x000174A8 File Offset: 0x000156A8
		[Token(Token = "0x6002C80")]
		[Address(RVA = "0x42F520", Offset = "0x42E920", VA = "0x1042F520")]
		public static Guid GetGuid(Type eventSourceType)
		{
			return default(Guid);
		}

		/// <summary>Gets the friendly name of the event source.</summary>
		/// <param name="eventSourceType">The type of the event source.</param>
		/// <returns>The friendly name of the event source. The default is the simple name of the class.</returns>
		// Token: 0x06002C81 RID: 11393 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002C81")]
		[Address(RVA = "0x42FAF0", Offset = "0x42EEF0", VA = "0x1042FAF0")]
		public static string GetName(Type eventSourceType)
		{
			return null;
		}

		/// <summary>Sets the activity ID on the current thread.</summary>
		/// <param name="activityId">The current thread's new activity ID, or <see cref="F:System.Guid.Empty" /> to indicate that work on the current thread is not associated with any activity.</param>
		// Token: 0x06002C82 RID: 11394 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C82")]
		[Address(RVA = "0x4317D0", Offset = "0x430BD0", VA = "0x104317D0")]
		public static void SetCurrentThreadActivityId(Guid activityId)
		{
		}

		/// <summary>Gets the activity ID of the current thread.</summary>
		/// <returns>The activity ID of the current thread.</returns>
		// Token: 0x170006B4 RID: 1716
		// (get) Token: 0x06002C83 RID: 11395 RVA: 0x000174C0 File Offset: 0x000156C0
		[Token(Token = "0x170006B4")]
		public static Guid CurrentThreadActivityId
		{
			[Token(Token = "0x6002C83")]
			[Address(RVA = "0x435960", Offset = "0x434D60", VA = "0x10435960")]
			get
			{
				return default(Guid);
			}
		}

		// Token: 0x170006B5 RID: 1717
		// (get) Token: 0x06002C84 RID: 11396 RVA: 0x000174D8 File Offset: 0x000156D8
		[Token(Token = "0x170006B5")]
		internal static Guid InternalCurrentThreadActivityId
		{
			[Token(Token = "0x6002C84")]
			[Address(RVA = "0x435A20", Offset = "0x434E20", VA = "0x10435A20")]
			get
			{
				return default(Guid);
			}
		}

		// Token: 0x170006B6 RID: 1718
		// (get) Token: 0x06002C85 RID: 11397 RVA: 0x000174F0 File Offset: 0x000156F0
		[Token(Token = "0x170006B6")]
		internal static Guid FallbackActivityId
		{
			[Token(Token = "0x6002C85")]
			[Address(RVA = "0x435980", Offset = "0x434D80", VA = "0x10435980")]
			get
			{
				return default(Guid);
			}
		}

		/// <summary>Obtains a string representation of the current event source instance.</summary>
		/// <returns>The name and unique identifier that identify the current event source.</returns>
		// Token: 0x06002C86 RID: 11398 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002C86")]
		[Address(RVA = "0x431EA0", Offset = "0x4312A0", VA = "0x10431EA0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		/// <summary>Creates a new instance of the <see cref="T:System.Diagnostics.Tracing.EventSource" /> class.</summary>
		// Token: 0x06002C87 RID: 11399 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C87")]
		[Address(RVA = "0x435590", Offset = "0x434990", VA = "0x10435590")]
		protected EventSource()
		{
		}

		/// <summary>Creates a new instance of the <see cref="T:System.Diagnostics.Tracing.EventSource" /> class with the specified configuration settings.</summary>
		/// <param name="settings">A bitwise combination of the enumeration values that specify the configuration settings to apply to the event source.</param>
		// Token: 0x06002C88 RID: 11400 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C88")]
		[Address(RVA = "0x4356A0", Offset = "0x434AA0", VA = "0x104356A0")]
		protected EventSource(EventSourceSettings settings)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Diagnostics.Tracing.EventSource" /> to be used with non-contract events that contains the specified settings and traits.</summary>
		/// <param name="settings">A bitwise combination of the enumeration values that specify the configuration settings to apply to the event source.</param>
		/// <param name="traits">The key-value pairs that specify traits for the event source.</param>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="traits" /> is not specified in key-value pairs.</exception>
		// Token: 0x06002C89 RID: 11401 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C89")]
		[Address(RVA = "0x435800", Offset = "0x434C00", VA = "0x10435800")]
		protected EventSource(EventSourceSettings settings, params string[] traits)
		{
		}

		/// <summary>Called when the current event source is updated by the controller.</summary>
		/// <param name="command">The arguments for the event.</param>
		// Token: 0x06002C8A RID: 11402 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C8A")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
		protected virtual void OnEventCommand(EventCommandEventArgs command)
		{
		}

		/// <summary>Writes an event by using the provided event identifier and 32-bit integer argument.</summary>
		/// <param name="eventId">The event identifier.  This value should be between 0 and 65535.</param>
		/// <param name="arg1">An integer argument.</param>
		// Token: 0x06002C8B RID: 11403 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C8B")]
		[Address(RVA = "0x434130", Offset = "0x433530", VA = "0x10434130")]
		protected void WriteEvent(int eventId, int arg1)
		{
		}

		/// <summary>Writes an event by using the provided event identifier and 64-bit integer argument.</summary>
		/// <param name="eventId">The event identifier.  This value should be between 0 and 65535.</param>
		/// <param name="arg1">A 64 bit integer argument.</param>
		// Token: 0x06002C8C RID: 11404 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C8C")]
		[Address(RVA = "0x4340B0", Offset = "0x4334B0", VA = "0x104340B0")]
		protected void WriteEvent(int eventId, long arg1)
		{
		}

		/// <summary>Writes an event by using the provided event identifier and string argument.</summary>
		/// <param name="eventId">The event identifier.  This value should be between 0 and 65535.</param>
		/// <param name="arg1">A string argument.</param>
		// Token: 0x06002C8D RID: 11405 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C8D")]
		[Address(RVA = "0x434280", Offset = "0x433680", VA = "0x10434280")]
		protected void WriteEvent(int eventId, string arg1)
		{
		}

		/// <summary>Writes an event by using the provided event identifier and string arguments.</summary>
		/// <param name="eventId">The event identifier.  This value should be between 0 and 65535.</param>
		/// <param name="arg1">A string argument.</param>
		/// <param name="arg2">A string argument.</param>
		// Token: 0x06002C8E RID: 11406 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C8E")]
		[Address(RVA = "0x434330", Offset = "0x433730", VA = "0x10434330")]
		protected void WriteEvent(int eventId, string arg1, string arg2)
		{
		}

		/// <summary>Writes an event by using the provided event identifier and string arguments.</summary>
		/// <param name="eventId">The event identifier.  This value should be between 0 and 65535.</param>
		/// <param name="arg1">A string argument.</param>
		/// <param name="arg2">A string argument.</param>
		/// <param name="arg3">A string argument.</param>
		// Token: 0x06002C8F RID: 11407 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C8F")]
		[Address(RVA = "0x433F50", Offset = "0x433350", VA = "0x10433F50")]
		protected void WriteEvent(int eventId, string arg1, string arg2, string arg3)
		{
		}

		/// <summary>Writes an event by using the provided event identifier and 64-bit integer, and string arguments.</summary>
		/// <param name="eventId">The event identifier.  This value should be between 0 and 65535.</param>
		/// <param name="arg1">A 64-bit integer argument.</param>
		/// <param name="arg2">A string argument.</param>
		// Token: 0x06002C90 RID: 11408 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C90")]
		[Address(RVA = "0x4341B0", Offset = "0x4335B0", VA = "0x104341B0")]
		protected void WriteEvent(int eventId, long arg1, string arg2)
		{
		}

		/// <summary>Creates a new <see cref="Overload:System.Diagnostics.Tracing.EventSource.WriteEvent" /> overload by using the provided event identifier and event data.</summary>
		/// <param name="eventId">The event identifier.</param>
		/// <param name="eventDataCount">The number of event data items.</param>
		/// <param name="data">The structure that contains the event data.</param>
		// Token: 0x06002C91 RID: 11409 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C91")]
		[Address(RVA = "0x432600", Offset = "0x431A00", VA = "0x10432600")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		protected unsafe void WriteEventCore(int eventId, int eventDataCount, EventSource.EventData* data)
		{
		}

		/// <summary>Writes an event that indicates that the current activity is related to another activity.</summary>
		/// <param name="eventId">An identifier that uniquely identifies this event within the <see cref="T:System.Diagnostics.Tracing.EventSource" />.</param>
		/// <param name="relatedActivityId">A pointer to the GUID of the related activity ID.</param>
		/// <param name="eventDataCount">The number of items in the <paramref name="data" /> field.</param>
		/// <param name="data">A pointer to the first item in the event data field.</param>
		// Token: 0x06002C92 RID: 11410 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C92")]
		[Address(RVA = "0x433540", Offset = "0x432940", VA = "0x10433540")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		protected unsafe void WriteEventWithRelatedActivityIdCore(int eventId, Guid* relatedActivityId, int eventDataCount, EventSource.EventData* data)
		{
		}

		/// <summary>Writes an event by using the provided event identifier and array of arguments.</summary>
		/// <param name="eventId">The event identifier.  This value should be between 0 and 65535.</param>
		/// <param name="args">An array of objects.</param>
		// Token: 0x06002C93 RID: 11411 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C93")]
		[Address(RVA = "0x433F30", Offset = "0x433330", VA = "0x10433F30")]
		protected void WriteEvent(int eventId, params object[] args)
		{
		}

		/// <summary>Releases all resources used by the current instance of the <see cref="T:System.Diagnostics.Tracing.EventSource" /> class.</summary>
		// Token: 0x06002C94 RID: 11412 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C94")]
		[Address(RVA = "0x42D630", Offset = "0x42CA30", VA = "0x1042D630", Slot = "4")]
		public void Dispose()
		{
		}

		/// <summary>Releases the unmanaged resources used by the <see cref="T:System.Diagnostics.Tracing.EventSource" /> class and optionally releases the managed resources.</summary>
		/// <param name="disposing">
		///   <see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to release only unmanaged resources.</param>
		// Token: 0x06002C95 RID: 11413 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C95")]
		[Address(RVA = "0x42D6A0", Offset = "0x42CAA0", VA = "0x1042D6A0", Slot = "6")]
		protected virtual void Dispose(bool disposing)
		{
		}

		/// <summary>Allows the <see cref="T:System.Diagnostics.Tracing.EventSource" /> object to attempt to free resources and perform other cleanup operations before the  object is reclaimed by garbage collection.</summary>
		// Token: 0x06002C96 RID: 11414 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C96")]
		[Address(RVA = "0x42E820", Offset = "0x42DC20", VA = "0x1042E820", Slot = "1")]
		protected override void Finalize()
		{
		}

		// Token: 0x06002C97 RID: 11415 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C97")]
		[Address(RVA = "0x434F90", Offset = "0x434390", VA = "0x10434F90")]
		internal void WriteStringToListener(EventListener listener, string msg, SessionMask m)
		{
		}

		// Token: 0x06002C98 RID: 11416 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C98")]
		[Address(RVA = "0x432620", Offset = "0x431A20", VA = "0x10432620")]
		private unsafe void WriteEventRaw(string eventName, ref EventDescriptor eventDescriptor, Guid* activityID, Guid* relatedActivityID, int dataCount, IntPtr data)
		{
		}

		// Token: 0x06002C99 RID: 11417 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C99")]
		[Address(RVA = "0x4302B0", Offset = "0x42F6B0", VA = "0x104302B0")]
		private void Initialize(Guid eventSourceGuid, string eventSourceName, string[] traits)
		{
		}

		// Token: 0x06002C9A RID: 11418 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002C9A")]
		[Address(RVA = "0x42FB40", Offset = "0x42EF40", VA = "0x1042FB40")]
		private static string GetName(Type eventSourceType, EventManifestOptions flags)
		{
			return null;
		}

		// Token: 0x06002C9B RID: 11419 RVA: 0x00017508 File Offset: 0x00015708
		[Token(Token = "0x6002C9B")]
		[Address(RVA = "0x42E8D0", Offset = "0x42DCD0", VA = "0x1042E8D0")]
		private static Guid GenerateGuidFromName(string name)
		{
			return default(Guid);
		}

		// Token: 0x06002C9C RID: 11420 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002C9C")]
		[Address(RVA = "0x42CB80", Offset = "0x42BF80", VA = "0x1042CB80")]
		private unsafe object DecodeObject(int eventId, int parameterId, ref EventSource.EventData* data)
		{
			return null;
		}

		// Token: 0x06002C9D RID: 11421 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002C9D")]
		[Address(RVA = "0x42F060", Offset = "0x42E460", VA = "0x1042F060")]
		private EventDispatcher GetDispatcher(EventListener listener)
		{
			return null;
		}

		// Token: 0x06002C9E RID: 11422 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C9E")]
		[Address(RVA = "0x432A40", Offset = "0x431E40", VA = "0x10432A40")]
		private unsafe void WriteEventVarargs(int eventId, Guid* childActivityID, object[] args)
		{
		}

		// Token: 0x06002C9F RID: 11423 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002C9F")]
		[Address(RVA = "0x4315D0", Offset = "0x4309D0", VA = "0x104315D0")]
		private object[] SerializeEventArgs(int eventId, object[] args)
		{
			return null;
		}

		// Token: 0x06002CA0 RID: 11424 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002CA0")]
		[Address(RVA = "0x4308E0", Offset = "0x42FCE0", VA = "0x104308E0")]
		private void LogEventArgsMismatches(ParameterInfo[] infos, object[] args)
		{
		}

		// Token: 0x06002CA1 RID: 11425 RVA: 0x00017520 File Offset: 0x00015720
		[Token(Token = "0x6002CA1")]
		[Address(RVA = "0x42FCE0", Offset = "0x42F0E0", VA = "0x1042FCE0")]
		private int GetParamLengthIncludingByteArray(ParameterInfo[] parameters)
		{
			return 0;
		}

		// Token: 0x06002CA2 RID: 11426 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002CA2")]
		[Address(RVA = "0x435190", Offset = "0x434590", VA = "0x10435190")]
		private unsafe void WriteToAllListeners(int eventId, Guid* childActivityID, int eventDataCount, EventSource.EventData* data)
		{
		}

		// Token: 0x06002CA3 RID: 11427 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002CA3")]
		[Address(RVA = "0x435090", Offset = "0x434490", VA = "0x10435090")]
		private unsafe void WriteToAllListeners(int eventId, Guid* childActivityID, params object[] args)
		{
		}

		// Token: 0x06002CA4 RID: 11428 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002CA4")]
		[Address(RVA = "0x42D450", Offset = "0x42C850", VA = "0x1042D450")]
		private unsafe void DispatchToAllListeners(int eventId, Guid* childActivityID, EventWrittenEventArgs eventCallbackArgs)
		{
		}

		// Token: 0x06002CA5 RID: 11429 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002CA5")]
		[Address(RVA = "0x4326F0", Offset = "0x431AF0", VA = "0x104326F0")]
		private void WriteEventString(EventLevel level, long keywords, string msgString)
		{
		}

		// Token: 0x06002CA6 RID: 11430 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002CA6")]
		[Address(RVA = "0x434D80", Offset = "0x434180", VA = "0x10434D80")]
		private void WriteStringToAllListeners(string eventName, string msg)
		{
		}

		// Token: 0x06002CA7 RID: 11431 RVA: 0x00017538 File Offset: 0x00015738
		[Token(Token = "0x6002CA7")]
		[Address(RVA = "0x42F090", Offset = "0x42E490", VA = "0x1042F090")]
		private unsafe SessionMask GetEtwSessionMask(int eventId, Guid* childActivityID)
		{
			return default(SessionMask);
		}

		// Token: 0x06002CA8 RID: 11432 RVA: 0x00017550 File Offset: 0x00015750
		[Token(Token = "0x6002CA8")]
		[Address(RVA = "0x430780", Offset = "0x42FB80", VA = "0x10430780")]
		private bool IsEnabledByDefault(int eventNum, bool enable, EventLevel currentLevel, EventKeywords currentMatchAnyKeyword)
		{
			return default(bool);
		}

		// Token: 0x06002CA9 RID: 11433 RVA: 0x00017568 File Offset: 0x00015768
		[Token(Token = "0x6002CA9")]
		[Address(RVA = "0x430860", Offset = "0x42FC60", VA = "0x10430860")]
		private bool IsEnabledCommon(bool enabled, EventLevel currentLevel, EventKeywords currentMatchAnyKeyword, EventLevel eventLevel, EventKeywords eventKeywords, EventChannel eventChannel)
		{
			return default(bool);
		}

		// Token: 0x06002CAA RID: 11434 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002CAA")]
		[Address(RVA = "0x4319B0", Offset = "0x430DB0", VA = "0x104319B0")]
		private void ThrowEventSourceException(string eventName, [Optional] Exception innerEx)
		{
		}

		// Token: 0x06002CAB RID: 11435 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002CAB")]
		[Address(RVA = "0x4324C0", Offset = "0x4318C0", VA = "0x104324C0")]
		private void ValidateEventOpcodeForTransfer(ref EventSource.EventMetadata eventData, string eventName)
		{
		}

		// Token: 0x06002CAC RID: 11436 RVA: 0x00017580 File Offset: 0x00015780
		[Token(Token = "0x6002CAC")]
		[Address(RVA = "0x42FC70", Offset = "0x42F070", VA = "0x1042FC70")]
		internal static EventOpcode GetOpcodeWithDefault(EventOpcode opcode, string eventName)
		{
			return EventOpcode.Info;
		}

		// Token: 0x06002CAD RID: 11437 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002CAD")]
		[Address(RVA = "0x4311D0", Offset = "0x4305D0", VA = "0x104311D0")]
		internal void SendCommand(EventListener listener, int perEventSourceSessionId, int etwSessionId, EventCommand command, bool enable, EventLevel level, EventKeywords matchAnyKeyword, IDictionary<string, string> commandArguments)
		{
		}

		// Token: 0x06002CAE RID: 11438 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002CAE")]
		[Address(RVA = "0x42D810", Offset = "0x42CC10", VA = "0x1042D810")]
		internal void DoCommand(EventCommandEventArgs commandArgs)
		{
		}

		// Token: 0x06002CAF RID: 11439 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002CAF")]
		[Address(RVA = "0x432150", Offset = "0x431550", VA = "0x10432150")]
		internal void UpdateEtwSession(int sessionIdBit, int etwSessionId, bool bEnable, string activityFilters, bool participateInSampling)
		{
		}

		// Token: 0x06002CB0 RID: 11440 RVA: 0x00017598 File Offset: 0x00015798
		[Token(Token = "0x6002CB0")]
		[Address(RVA = "0x430AC0", Offset = "0x42FEC0", VA = "0x10430AC0")]
		internal static bool ParseCommandArgs(IDictionary<string, string> commandArguments, out bool participateInSampling, out string activityFilters, out int sessionIdBit)
		{
			return default(bool);
		}

		// Token: 0x06002CB1 RID: 11441 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002CB1")]
		[Address(RVA = "0x432400", Offset = "0x431800", VA = "0x10432400")]
		internal void UpdateKwdTriggers(bool enable)
		{
		}

		// Token: 0x06002CB2 RID: 11442 RVA: 0x000175B0 File Offset: 0x000157B0
		[Token(Token = "0x6002CB2")]
		[Address(RVA = "0x42E3A0", Offset = "0x42D7A0", VA = "0x1042E3A0")]
		internal bool EnableEventForDispatcher(EventDispatcher dispatcher, int eventId, bool value)
		{
			return default(bool);
		}

		// Token: 0x06002CB3 RID: 11443 RVA: 0x000175C8 File Offset: 0x000157C8
		[Token(Token = "0x6002CB3")]
		[Address(RVA = "0x42AE00", Offset = "0x42A200", VA = "0x1042AE00")]
		private bool AnyEventEnabled()
		{
			return default(bool);
		}

		// Token: 0x170006B7 RID: 1719
		// (get) Token: 0x06002CB4 RID: 11444 RVA: 0x000175E0 File Offset: 0x000157E0
		[Token(Token = "0x170006B7")]
		private bool IsDisposed
		{
			[Token(Token = "0x6002CB4")]
			[Address(RVA = "0x435B10", Offset = "0x434F10", VA = "0x10435B10")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06002CB5 RID: 11445 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002CB5")]
		[Address(RVA = "0x42E480", Offset = "0x42D880", VA = "0x1042E480")]
		private void EnsureDescriptorsInitialized()
		{
		}

		// Token: 0x06002CB6 RID: 11446 RVA: 0x000175F8 File Offset: 0x000157F8
		[Token(Token = "0x6002CB6")]
		[Address(RVA = "0x431390", Offset = "0x430790", VA = "0x10431390")]
		private bool SendManifest(byte[] rawManifest)
		{
			return default(bool);
		}

		// Token: 0x06002CB7 RID: 11447 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002CB7")]
		[Address(RVA = "0x42E9E0", Offset = "0x42DDE0", VA = "0x1042E9E0")]
		internal static Attribute GetCustomAttributeHelper(MemberInfo member, Type attributeType, EventManifestOptions flags = EventManifestOptions.None)
		{
			return null;
		}

		// Token: 0x06002CB8 RID: 11448 RVA: 0x00017610 File Offset: 0x00015810
		[Token(Token = "0x6002CB8")]
		[Address(RVA = "0x42AEA0", Offset = "0x42A2A0", VA = "0x1042AEA0")]
		private static bool AttributeTypeNamesMatch(Type attributeType, Type reflectedAttributeType)
		{
			return default(bool);
		}

		// Token: 0x06002CB9 RID: 11449 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002CB9")]
		[Address(RVA = "0x42F330", Offset = "0x42E730", VA = "0x1042F330")]
		private static Type GetEventSourceBaseType(Type eventSourceType, bool allowEventSourceOverride, bool reflectionOnly)
		{
			return null;
		}

		// Token: 0x06002CBA RID: 11450 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002CBA")]
		[Address(RVA = "0x42AFF0", Offset = "0x42A3F0", VA = "0x1042AFF0")]
		private static byte[] CreateManifestAndDescriptors(Type eventSourceType, string eventSourceDllName, EventSource source, EventManifestOptions flags = EventManifestOptions.None)
		{
			return null;
		}

		// Token: 0x06002CBB RID: 11451 RVA: 0x00017628 File Offset: 0x00015828
		[Token(Token = "0x6002CBB")]
		[Address(RVA = "0x430BE0", Offset = "0x42FFE0", VA = "0x10430BE0")]
		private static bool RemoveFirstArgIfRelatedActivityId(ref ParameterInfo[] args)
		{
			return default(bool);
		}

		// Token: 0x06002CBC RID: 11452 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002CBC")]
		[Address(RVA = "0x42A630", Offset = "0x429A30", VA = "0x1042A630")]
		private static void AddProviderEnumKind(ManifestBuilder manifest, FieldInfo staticField, string providerEnumKind)
		{
		}

		// Token: 0x06002CBD RID: 11453 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002CBD")]
		[Address(RVA = "0x42A220", Offset = "0x429620", VA = "0x1042A220")]
		private static void AddEventDescriptor(ref EventSource.EventMetadata[] eventData, string eventName, EventAttribute eventAttribute, ParameterInfo[] eventParameters, bool hasRelatedActivityID)
		{
		}

		// Token: 0x06002CBE RID: 11454 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002CBE")]
		[Address(RVA = "0x431F90", Offset = "0x431390", VA = "0x10431F90")]
		private static void TrimEventDescriptors(ref EventSource.EventMetadata[] eventData)
		{
		}

		// Token: 0x06002CBF RID: 11455 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002CBF")]
		[Address(RVA = "0x42A490", Offset = "0x429890", VA = "0x1042A490")]
		internal void AddListener(EventListener listener)
		{
		}

		// Token: 0x06002CC0 RID: 11456 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002CC0")]
		[Address(RVA = "0x42C480", Offset = "0x42B880", VA = "0x1042C480")]
		private static void DebugCheckEvent(ref Dictionary<string, string> eventsByName, EventSource.EventMetadata[] eventData, MethodInfo method, EventAttribute eventAttribute, ManifestBuilder manifest, EventManifestOptions options)
		{
		}

		// Token: 0x06002CC1 RID: 11457 RVA: 0x00017640 File Offset: 0x00015840
		[Token(Token = "0x6002CC1")]
		[Address(RVA = "0x42F830", Offset = "0x42EC30", VA = "0x1042F830")]
		private static int GetHelperCallFirstArg(MethodInfo method)
		{
			return 0;
		}

		// Token: 0x06002CC2 RID: 11458 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002CC2")]
		[Address(RVA = "0x431090", Offset = "0x430490", VA = "0x10431090")]
		internal void ReportOutOfBandMessage(string msg, bool flush)
		{
		}

		// Token: 0x06002CC3 RID: 11459 RVA: 0x00017658 File Offset: 0x00015858
		[Token(Token = "0x6002CC3")]
		[Address(RVA = "0x4324F0", Offset = "0x4318F0", VA = "0x104324F0")]
		private EventSourceSettings ValidateSettings(EventSourceSettings settings)
		{
			return EventSourceSettings.Default;
		}

		// Token: 0x170006B8 RID: 1720
		// (get) Token: 0x06002CC4 RID: 11460 RVA: 0x00017670 File Offset: 0x00015870
		[Token(Token = "0x170006B8")]
		private bool ThrowOnEventWriteErrors
		{
			[Token(Token = "0x6002CC4")]
			[Address(RVA = "0x435B60", Offset = "0x434F60", VA = "0x10435B60")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170006B9 RID: 1721
		// (get) Token: 0x06002CC5 RID: 11461 RVA: 0x00017688 File Offset: 0x00015888
		[Token(Token = "0x170006B9")]
		private bool SelfDescribingEvents
		{
			[Token(Token = "0x6002CC5")]
			[Address(RVA = "0x435B50", Offset = "0x434F50", VA = "0x10435B50")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06002CC6 RID: 11462 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002CC6")]
		[Address(RVA = "0x430D10", Offset = "0x430110", VA = "0x10430D10")]
		private void ReportActivitySamplingInfo(EventListener listener, SessionMask sessions)
		{
		}

		// Token: 0x06002CC7 RID: 11463 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6002CC7")]
		[Address(RVA = "0x435500", Offset = "0x434900", VA = "0x10435500")]
		static EventSource()
		{
		}

		// Token: 0x040018C6 RID: 6342
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40018C6")]
		private byte[] providerMetadata;

		// Token: 0x040018C7 RID: 6343
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40018C7")]
		private string m_name;

		// Token: 0x040018C8 RID: 6344
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40018C8")]
		internal int m_id;

		// Token: 0x040018C9 RID: 6345
		[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40018C9")]
		private Guid m_guid;

		// Token: 0x040018CA RID: 6346
		[Cpp2IlInjected.FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40018CA")]
		internal EventSource.EventMetadata[] m_eventData;

		// Token: 0x040018CB RID: 6347
		[Cpp2IlInjected.FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40018CB")]
		private byte[] m_rawManifest;

		// Token: 0x040018CC RID: 6348
		[Cpp2IlInjected.FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40018CC")]
		private EventHandler<EventCommandEventArgs> m_eventCommandExecuted;

		// Token: 0x040018CD RID: 6349
		[Cpp2IlInjected.FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40018CD")]
		private EventSourceSettings m_config;

		// Token: 0x040018CE RID: 6350
		[Cpp2IlInjected.FieldOffset(Offset = "0x34")]
		[Token(Token = "0x40018CE")]
		private bool m_eventSourceEnabled;

		// Token: 0x040018CF RID: 6351
		[Cpp2IlInjected.FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40018CF")]
		internal EventLevel m_level;

		// Token: 0x040018D0 RID: 6352
		[Cpp2IlInjected.FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40018D0")]
		internal EventKeywords m_matchAnyKeyword;

		// Token: 0x040018D1 RID: 6353
		[Cpp2IlInjected.FieldOffset(Offset = "0x48")]
		[Token(Token = "0x40018D1")]
		internal EventDispatcher m_Dispatchers;

		// Token: 0x040018D2 RID: 6354
		[Cpp2IlInjected.FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x40018D2")]
		private EventSource.OverideEventProvider m_provider;

		// Token: 0x040018D3 RID: 6355
		[Cpp2IlInjected.FieldOffset(Offset = "0x50")]
		[Token(Token = "0x40018D3")]
		private bool m_completelyInited;

		// Token: 0x040018D4 RID: 6356
		[Cpp2IlInjected.FieldOffset(Offset = "0x54")]
		[Token(Token = "0x40018D4")]
		private Exception m_constructionException;

		// Token: 0x040018D5 RID: 6357
		[Cpp2IlInjected.FieldOffset(Offset = "0x58")]
		[Token(Token = "0x40018D5")]
		private byte m_outOfBandMessageCount;

		// Token: 0x040018D6 RID: 6358
		[Cpp2IlInjected.FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x40018D6")]
		private EventCommandEventArgs m_deferredCommands;

		// Token: 0x040018D7 RID: 6359
		[Cpp2IlInjected.FieldOffset(Offset = "0x60")]
		[Token(Token = "0x40018D7")]
		private string[] m_traits;

		// Token: 0x040018D8 RID: 6360
		[Token(Token = "0x40018D8")]
		internal static uint s_currentPid;

		// Token: 0x040018D9 RID: 6361
		[Token(Token = "0x40018D9")]
		[ThreadStatic]
		private static byte m_EventSourceExceptionRecurenceCount;

		// Token: 0x040018DA RID: 6362
		[Cpp2IlInjected.FieldOffset(Offset = "0x64")]
		[Token(Token = "0x40018DA")]
		private SessionMask m_curLiveSessions;

		// Token: 0x040018DB RID: 6363
		[Cpp2IlInjected.FieldOffset(Offset = "0x68")]
		[Token(Token = "0x40018DB")]
		private EtwSession[] m_etwSessionIdMap;

		// Token: 0x040018DC RID: 6364
		[Cpp2IlInjected.FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x40018DC")]
		private List<EtwSession> m_legacySessions;

		// Token: 0x040018DD RID: 6365
		[Cpp2IlInjected.FieldOffset(Offset = "0x70")]
		[Token(Token = "0x40018DD")]
		internal long m_keywordTriggers;

		// Token: 0x040018DE RID: 6366
		[Cpp2IlInjected.FieldOffset(Offset = "0x78")]
		[Token(Token = "0x40018DE")]
		internal SessionMask m_activityFilteringForETWEnabled;

		// Token: 0x040018DF RID: 6367
		[Token(Token = "0x40018DF")]
		internal static Action<Guid> s_activityDying;

		// Token: 0x040018E0 RID: 6368
		[Cpp2IlInjected.FieldOffset(Offset = "0x7C")]
		[Token(Token = "0x40018E0")]
		private ActivityTracker m_activityTracker;

		// Token: 0x040018E1 RID: 6369
		[Token(Token = "0x40018E1")]
		private static readonly byte[] namespaceBytes;

		// Token: 0x040018E2 RID: 6370
		[Token(Token = "0x40018E2")]
		private static readonly Guid AspNetEventSourceGuid;

		/// <summary>Provides the event data for creating fast <see cref="Overload:System.Diagnostics.Tracing.EventSource.WriteEvent" /> overloads by using the <see cref="M:System.Diagnostics.Tracing.EventSource.WriteEventCore(System.Int32,System.Int32,System.Diagnostics.Tracing.EventSource.EventData*)" /> method.</summary>
		// Token: 0x02000616 RID: 1558
		[Token(Token = "0x2000616")]
		protected internal struct EventData
		{
			/// <summary>Gets or sets the pointer to the data for the new <see cref="Overload:System.Diagnostics.Tracing.EventSource.WriteEvent" /> overload.</summary>
			/// <returns>The pointer to the data.</returns>
			// Token: 0x170006BA RID: 1722
			// (get) Token: 0x06002CC8 RID: 11464 RVA: 0x000176A0 File Offset: 0x000158A0
			// (set) Token: 0x06002CC9 RID: 11465 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170006BA")]
			public IntPtr DataPointer
			{
				[Token(Token = "0x6002CC8")]
				[Address(RVA = "0x3DF0B0", Offset = "0x3DE4B0", VA = "0x103DF0B0")]
				get
				{
					return 0;
				}
				[Token(Token = "0x6002CC9")]
				[Address(RVA = "0x3DF0D0", Offset = "0x3DE4D0", VA = "0x103DF0D0")]
				set
				{
				}
			}

			/// <summary>Gets or sets the number of payload items in the new <see cref="Overload:System.Diagnostics.Tracing.EventSource.WriteEvent" /> overload.</summary>
			/// <returns>The number of payload items in the new overload.</returns>
			// Token: 0x170006BB RID: 1723
			// (set) Token: 0x06002CCA RID: 11466 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170006BB")]
			public int Size
			{
				[Token(Token = "0x6002CCA")]
				[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
				set
				{
				}
			}

			// Token: 0x06002CCB RID: 11467 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002CCB")]
			[Address(RVA = "0x3DF040", Offset = "0x3DE440", VA = "0x103DF040")]
			internal unsafe void SetMetadata(byte* pointer, int size, int reserved)
			{
			}

			// Token: 0x040018E3 RID: 6371
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40018E3")]
			internal long m_Ptr;

			// Token: 0x040018E4 RID: 6372
			[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40018E4")]
			internal int m_Size;

			// Token: 0x040018E5 RID: 6373
			[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40018E5")]
			internal int m_Reserved;
		}

		// Token: 0x02000617 RID: 1559
		[Token(Token = "0x2000617")]
		private struct Sha1ForNonSecretPurposes
		{
			// Token: 0x06002CCC RID: 11468 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002CCC")]
			[Address(RVA = "0x3E70B0", Offset = "0x3E64B0", VA = "0x103E70B0")]
			public void Start()
			{
			}

			// Token: 0x06002CCD RID: 11469 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002CCD")]
			[Address(RVA = "0x3E67F0", Offset = "0x3E5BF0", VA = "0x103E67F0")]
			public void Append(byte input)
			{
			}

			// Token: 0x06002CCE RID: 11470 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002CCE")]
			[Address(RVA = "0x3E6850", Offset = "0x3E5C50", VA = "0x103E6850")]
			public void Append(byte[] input)
			{
			}

			// Token: 0x06002CCF RID: 11471 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002CCF")]
			[Address(RVA = "0x3E6C40", Offset = "0x3E6040", VA = "0x103E6C40")]
			public void Finish(byte[] output)
			{
			}

			// Token: 0x06002CD0 RID: 11472 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002CD0")]
			[Address(RVA = "0x3E68E0", Offset = "0x3E5CE0", VA = "0x103E68E0")]
			private void Drain()
			{
			}

			// Token: 0x06002CD1 RID: 11473 RVA: 0x000176B8 File Offset: 0x000158B8
			[Token(Token = "0x6002CD1")]
			[Address(RVA = "0x3E7050", Offset = "0x3E6450", VA = "0x103E7050")]
			private static uint Rol1(uint input)
			{
				return 0U;
			}

			// Token: 0x06002CD2 RID: 11474 RVA: 0x000176D0 File Offset: 0x000158D0
			[Token(Token = "0x6002CD2")]
			[Address(RVA = "0x3E7090", Offset = "0x3E6490", VA = "0x103E7090")]
			private static uint Rol5(uint input)
			{
				return 0U;
			}

			// Token: 0x06002CD3 RID: 11475 RVA: 0x000176E8 File Offset: 0x000158E8
			[Token(Token = "0x6002CD3")]
			[Address(RVA = "0x3E7070", Offset = "0x3E6470", VA = "0x103E7070")]
			private static uint Rol30(uint input)
			{
				return 0U;
			}

			// Token: 0x040018E6 RID: 6374
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40018E6")]
			private long length;

			// Token: 0x040018E7 RID: 6375
			[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40018E7")]
			private uint[] w;

			// Token: 0x040018E8 RID: 6376
			[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40018E8")]
			private int pos;
		}

		// Token: 0x02000618 RID: 1560
		[Token(Token = "0x2000618")]
		private class OverideEventProvider : EventProvider
		{
			// Token: 0x06002CD4 RID: 11476 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002CD4")]
			[Address(RVA = "0x3E6430", Offset = "0x3E5830", VA = "0x103E6430")]
			public OverideEventProvider(EventSource eventSource)
			{
			}

			// Token: 0x06002CD5 RID: 11477 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002CD5")]
			[Address(RVA = "0x3E63F0", Offset = "0x3E57F0", VA = "0x103E63F0", Slot = "6")]
			protected override void OnControllerCommand(ControllerCommand command, IDictionary<string, string> arguments, int perEventSourceSessionId, int etwSessionId)
			{
			}

			// Token: 0x040018E9 RID: 6377
			[Cpp2IlInjected.FieldOffset(Offset = "0x50")]
			[Token(Token = "0x40018E9")]
			private EventSource m_eventSource;
		}

		// Token: 0x02000619 RID: 1561
		[Token(Token = "0x2000619")]
		internal struct EventMetadata
		{
			// Token: 0x040018EA RID: 6378
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40018EA")]
			public EventDescriptor Descriptor;

			// Token: 0x040018EB RID: 6379
			[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
			[Token(Token = "0x40018EB")]
			public EventTags Tags;

			// Token: 0x040018EC RID: 6380
			[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
			[Token(Token = "0x40018EC")]
			public bool EnabledForAnyListener;

			// Token: 0x040018ED RID: 6381
			[Cpp2IlInjected.FieldOffset(Offset = "0x15")]
			[Token(Token = "0x40018ED")]
			public bool EnabledForETW;

			// Token: 0x040018EE RID: 6382
			[Cpp2IlInjected.FieldOffset(Offset = "0x16")]
			[Token(Token = "0x40018EE")]
			public bool HasRelatedActivityID;

			// Token: 0x040018EF RID: 6383
			[Cpp2IlInjected.FieldOffset(Offset = "0x17")]
			[Token(Token = "0x40018EF")]
			public byte TriggersActivityTracking;

			// Token: 0x040018F0 RID: 6384
			[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
			[Token(Token = "0x40018F0")]
			public string Name;

			// Token: 0x040018F1 RID: 6385
			[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x40018F1")]
			public string Message;

			// Token: 0x040018F2 RID: 6386
			[Cpp2IlInjected.FieldOffset(Offset = "0x20")]
			[Token(Token = "0x40018F2")]
			public ParameterInfo[] Parameters;

			// Token: 0x040018F3 RID: 6387
			[Cpp2IlInjected.FieldOffset(Offset = "0x24")]
			[Token(Token = "0x40018F3")]
			public TraceLoggingEventTypes TraceLoggingEventTypes;

			// Token: 0x040018F4 RID: 6388
			[Cpp2IlInjected.FieldOffset(Offset = "0x28")]
			[Token(Token = "0x40018F4")]
			public EventActivityOptions ActivityOptions;
		}
	}
}
