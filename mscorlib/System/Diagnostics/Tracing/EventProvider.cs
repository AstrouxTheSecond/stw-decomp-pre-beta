using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using Microsoft.Win32;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000628 RID: 1576
	[Token(Token = "0x2000628")]
	internal class EventProvider : IDisposable
	{
		// Token: 0x06002D2C RID: 11564 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002D2C")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		internal EventProvider()
		{
		}

		// Token: 0x06002D2D RID: 11565 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002D2D")]
		[Address(RVA = "0x429250", Offset = "0x428650", VA = "0x10429250")]
		internal void Register(Guid providerGuid)
		{
		}

		// Token: 0x06002D2E RID: 11566 RVA: 0x00017958 File Offset: 0x00015B58
		[Token(Token = "0x6002D2E")]
		[Address(RVA = "0x4293D0", Offset = "0x4287D0", VA = "0x104293D0")]
		internal unsafe int SetInformation(UnsafeNativeMethods.ManifestEtw.EVENT_INFO_CLASS eventInfoClass, void* data, int dataSize)
		{
			return 0;
		}

		// Token: 0x06002D2F RID: 11567 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002D2F")]
		[Address(RVA = "0x4279E0", Offset = "0x426DE0", VA = "0x104279E0", Slot = "4")]
		public void Dispose()
		{
		}

		// Token: 0x06002D30 RID: 11568 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002D30")]
		[Address(RVA = "0x4278A0", Offset = "0x426CA0", VA = "0x104278A0", Slot = "5")]
		protected virtual void Dispose(bool disposing)
		{
		}

		// Token: 0x06002D31 RID: 11569 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002D31")]
		[Address(RVA = "0x428810", Offset = "0x427C10", VA = "0x10428810", Slot = "1")]
		protected override void Finalize()
		{
		}

		// Token: 0x06002D32 RID: 11570 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002D32")]
		[Address(RVA = "0x427860", Offset = "0x426C60", VA = "0x10427860")]
		private void Deregister()
		{
		}

		// Token: 0x06002D33 RID: 11571 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002D33")]
		[Address(RVA = "0x428740", Offset = "0x427B40", VA = "0x10428740")]
		[EventProvider.MonoPInvokeCallbackAttribute(typeof(UnsafeNativeMethods.ManifestEtw.EtwEnableCallback))]
		private unsafe static void EtwEnableCallBack([In] ref Guid sourceId, [In] int controlCode, [In] byte setLevel, [In] long anyKeyword, [In] long allKeyword, [In] UnsafeNativeMethods.ManifestEtw.EVENT_FILTER_DESCRIPTOR* filterData, [In] void* callbackContext)
		{
		}

		// Token: 0x06002D34 RID: 11572 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002D34")]
		[Address(RVA = "0x428270", Offset = "0x427670", VA = "0x10428270")]
		private unsafe void EtwEnableCallBackImpl([In] int controlCode, [In] byte setLevel, [In] long anyKeyword, [In] long allKeyword, [In] UnsafeNativeMethods.ManifestEtw.EVENT_FILTER_DESCRIPTOR* filterData)
		{
		}

		// Token: 0x06002D35 RID: 11573 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002D35")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "6")]
		protected virtual void OnControllerCommand(ControllerCommand command, IDictionary<string, string> arguments, int sessionId, int etwSessionId)
		{
		}

		// Token: 0x170006D4 RID: 1748
		// (get) Token: 0x06002D36 RID: 11574 RVA: 0x00017970 File Offset: 0x00015B70
		[Token(Token = "0x170006D4")]
		protected EventLevel Level
		{
			[Token(Token = "0x6002D36")]
			[Address(RVA = "0x42A200", Offset = "0x429600", VA = "0x1042A200")]
			get
			{
				return EventLevel.LogAlways;
			}
		}

		// Token: 0x170006D5 RID: 1749
		// (get) Token: 0x06002D37 RID: 11575 RVA: 0x00017988 File Offset: 0x00015B88
		[Token(Token = "0x170006D5")]
		protected EventKeywords MatchAnyKeyword
		{
			[Token(Token = "0x6002D37")]
			[Address(RVA = "0x42A210", Offset = "0x429610", VA = "0x1042A210")]
			get
			{
				return EventKeywords.None;
			}
		}

		// Token: 0x06002D38 RID: 11576 RVA: 0x000179A0 File Offset: 0x00015BA0
		[Token(Token = "0x6002D38")]
		[Address(RVA = "0x4288C0", Offset = "0x427CC0", VA = "0x104288C0")]
		private static int FindNull(byte[] buffer, int idx)
		{
			return 0;
		}

		// Token: 0x06002D39 RID: 11577 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002D39")]
		[Address(RVA = "0x428D90", Offset = "0x428190", VA = "0x10428D90")]
		private List<Tuple<EventProvider.SessionInfo, bool>> GetSessions()
		{
			return null;
		}

		// Token: 0x06002D3A RID: 11578 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002D3A")]
		[Address(RVA = "0x428A70", Offset = "0x427E70", VA = "0x10428A70")]
		private static void GetSessionInfoCallback(int etwSessionId, long matchAllKeywords, ref List<EventProvider.SessionInfo> sessionList)
		{
		}

		// Token: 0x06002D3B RID: 11579 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002D3B")]
		[Address(RVA = "0x428BF0", Offset = "0x427FF0", VA = "0x10428BF0")]
		private void GetSessionInfo(Action<int, long> action)
		{
		}

		// Token: 0x06002D3C RID: 11580 RVA: 0x000179B8 File Offset: 0x00015BB8
		[Token(Token = "0x6002D3C")]
		[Address(RVA = "0x429170", Offset = "0x428570", VA = "0x10429170")]
		private static int IndexOfSessionInList(List<EventProvider.SessionInfo> sessions, int etwSessionId)
		{
			return 0;
		}

		// Token: 0x06002D3D RID: 11581 RVA: 0x000179D0 File Offset: 0x00015BD0
		[Token(Token = "0x6002D3D")]
		[Address(RVA = "0x428900", Offset = "0x427D00", VA = "0x10428900")]
		private unsafe bool GetDataFromController(int etwSessionId, UnsafeNativeMethods.ManifestEtw.EVENT_FILTER_DESCRIPTOR* filterData, out ControllerCommand command, out byte[] data, out int dataStart)
		{
			return default(bool);
		}

		// Token: 0x06002D3E RID: 11582 RVA: 0x000179E8 File Offset: 0x00015BE8
		[Token(Token = "0x6002D3E")]
		[Address(RVA = "0x2B0DF0", Offset = "0x2B01F0", VA = "0x102B0DF0")]
		public bool IsEnabled()
		{
			return default(bool);
		}

		// Token: 0x06002D3F RID: 11583 RVA: 0x00017A00 File Offset: 0x00015C00
		[Token(Token = "0x6002D3F")]
		[Address(RVA = "0x4291F0", Offset = "0x4285F0", VA = "0x104291F0")]
		public bool IsEnabled(byte level, long keywords)
		{
			return default(bool);
		}

		// Token: 0x06002D40 RID: 11584 RVA: 0x00017A18 File Offset: 0x00015C18
		[Token(Token = "0x6002D40")]
		[Address(RVA = "0x4289D0", Offset = "0x427DD0", VA = "0x104289D0")]
		public static EventProvider.WriteEventErrorCode GetLastWriteEventError()
		{
			return EventProvider.WriteEventErrorCode.NoError;
		}

		// Token: 0x06002D41 RID: 11585 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002D41")]
		[Address(RVA = "0x429500", Offset = "0x428900", VA = "0x10429500")]
		private static void SetLastError(int error)
		{
		}

		// Token: 0x06002D42 RID: 11586 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002D42")]
		[Address(RVA = "0x427A60", Offset = "0x426E60", VA = "0x10427A60")]
		private unsafe static object EncodeObject(ref object data, ref EventProvider.EventData* dataDescriptor, ref byte* dataBuffer, ref uint totalEventSize)
		{
			return null;
		}

		// Token: 0x06002D43 RID: 11587 RVA: 0x00017A30 File Offset: 0x00015C30
		[Token(Token = "0x6002D43")]
		[Address(RVA = "0x4296C0", Offset = "0x428AC0", VA = "0x104296C0")]
		internal unsafe bool WriteEvent(ref EventDescriptor eventDescriptor, Guid* activityID, Guid* childActivityID, params object[] eventPayload)
		{
			return default(bool);
		}

		// Token: 0x06002D44 RID: 11588 RVA: 0x00017A48 File Offset: 0x00015C48
		[Token(Token = "0x6002D44")]
		[Address(RVA = "0x429630", Offset = "0x428A30", VA = "0x10429630")]
		protected internal unsafe bool WriteEvent(ref EventDescriptor eventDescriptor, Guid* activityID, Guid* childActivityID, int dataCount, IntPtr data)
		{
			return default(bool);
		}

		// Token: 0x06002D45 RID: 11589 RVA: 0x00017A60 File Offset: 0x00015C60
		[Token(Token = "0x6002D45")]
		[Address(RVA = "0x4295A0", Offset = "0x4289A0", VA = "0x104295A0")]
		internal unsafe bool WriteEventRaw(ref EventDescriptor eventDescriptor, Guid* activityID, Guid* relatedActivityID, int dataCount, IntPtr data)
		{
			return default(bool);
		}

		// Token: 0x06002D46 RID: 11590 RVA: 0x00017A78 File Offset: 0x00015C78
		[Token(Token = "0x6002D46")]
		[Address(RVA = "0x4287E0", Offset = "0x427BE0", VA = "0x104287E0")]
		private uint EventUnregister()
		{
			return 0U;
		}

		// Token: 0x06002D47 RID: 11591 RVA: 0x00017A90 File Offset: 0x00015C90
		[Token(Token = "0x6002D47")]
		[Address(RVA = "0x42A150", Offset = "0x429550", VA = "0x1042A150")]
		private static int bitcount(uint n)
		{
			return 0;
		}

		// Token: 0x06002D48 RID: 11592 RVA: 0x00017AA8 File Offset: 0x00015CA8
		[Token(Token = "0x6002D48")]
		[Address(RVA = "0x42A1D0", Offset = "0x4295D0", VA = "0x1042A1D0")]
		private static int bitindex(uint n)
		{
			return 0;
		}

		// Token: 0x06002D49 RID: 11593 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6002D49")]
		[Address(RVA = "0x42A100", Offset = "0x429500", VA = "0x1042A100")]
		static EventProvider()
		{
		}

		// Token: 0x0400193B RID: 6459
		[Token(Token = "0x400193B")]
		private static bool m_setInformationMissing;

		// Token: 0x0400193C RID: 6460
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400193C")]
		private UnsafeNativeMethods.ManifestEtw.EtwEnableCallback m_etwCallback;

		// Token: 0x0400193D RID: 6461
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400193D")]
		private GCHandle m_thisGCHandle;

		// Token: 0x0400193E RID: 6462
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400193E")]
		private long m_regHandle;

		// Token: 0x0400193F RID: 6463
		[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400193F")]
		private byte m_level;

		// Token: 0x04001940 RID: 6464
		[Cpp2IlInjected.FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4001940")]
		private long m_anyKeywordMask;

		// Token: 0x04001941 RID: 6465
		[Cpp2IlInjected.FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4001941")]
		private long m_allKeywordMask;

		// Token: 0x04001942 RID: 6466
		[Cpp2IlInjected.FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4001942")]
		private List<EventProvider.SessionInfo> m_liveSessions;

		// Token: 0x04001943 RID: 6467
		[Cpp2IlInjected.FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4001943")]
		private bool m_enabled;

		// Token: 0x04001944 RID: 6468
		[Cpp2IlInjected.FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4001944")]
		private Guid m_providerId;

		// Token: 0x04001945 RID: 6469
		[Cpp2IlInjected.FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4001945")]
		internal bool m_disposed;

		// Token: 0x04001946 RID: 6470
		[Token(Token = "0x4001946")]
		[ThreadStatic]
		private static EventProvider.WriteEventErrorCode s_returnCode;

		// Token: 0x04001947 RID: 6471
		[Token(Token = "0x4001947")]
		private static int[] nibblebits;

		// Token: 0x02000629 RID: 1577
		[Token(Token = "0x2000629")]
		public struct EventData
		{
			// Token: 0x04001948 RID: 6472
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4001948")]
			internal ulong Ptr;

			// Token: 0x04001949 RID: 6473
			[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4001949")]
			internal uint Size;

			// Token: 0x0400194A RID: 6474
			[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
			[Token(Token = "0x400194A")]
			internal uint Reserved;
		}

		// Token: 0x0200062A RID: 1578
		[Token(Token = "0x200062A")]
		public struct SessionInfo
		{
			// Token: 0x06002D4A RID: 11594 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002D4A")]
			[Address(RVA = "0x1D0760", Offset = "0x1CFB60", VA = "0x101D0760")]
			internal SessionInfo(int sessionIdBit_, int etwSessionId_)
			{
			}

			// Token: 0x0400194B RID: 6475
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400194B")]
			internal int sessionIdBit;

			// Token: 0x0400194C RID: 6476
			[Cpp2IlInjected.FieldOffset(Offset = "0x4")]
			[Token(Token = "0x400194C")]
			internal int etwSessionId;
		}

		// Token: 0x0200062B RID: 1579
		[Token(Token = "0x200062B")]
		public enum WriteEventErrorCode
		{
			// Token: 0x0400194E RID: 6478
			[Token(Token = "0x400194E")]
			NoError,
			// Token: 0x0400194F RID: 6479
			[Token(Token = "0x400194F")]
			NoFreeBuffers,
			// Token: 0x04001950 RID: 6480
			[Token(Token = "0x4001950")]
			EventTooBig,
			// Token: 0x04001951 RID: 6481
			[Token(Token = "0x4001951")]
			NullInput,
			// Token: 0x04001952 RID: 6482
			[Token(Token = "0x4001952")]
			TooManyArgs,
			// Token: 0x04001953 RID: 6483
			[Token(Token = "0x4001953")]
			Other
		}

		// Token: 0x0200062C RID: 1580
		[Token(Token = "0x200062C")]
		private sealed class MonoPInvokeCallbackAttribute : Attribute
		{
			// Token: 0x06002D4B RID: 11595 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002D4B")]
			[Address(RVA = "0x435B70", Offset = "0x434F70", VA = "0x10435B70")]
			public MonoPInvokeCallbackAttribute(Type t)
			{
			}
		}

		// Token: 0x0200062D RID: 1581
		[Token(Token = "0x200062D")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass44_0
		{
			// Token: 0x06002D4C RID: 11596 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002D4C")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass44_0()
			{
			}

			// Token: 0x06002D4D RID: 11597 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002D4D")]
			[Address(RVA = "0x4370F0", Offset = "0x4364F0", VA = "0x104370F0")]
			internal void <GetSessions>b__0(int etwSessionId, long matchAllKeywords)
			{
			}

			// Token: 0x04001954 RID: 6484
			[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4001954")]
			public List<EventProvider.SessionInfo> liveSessionList;
		}
	}
}
