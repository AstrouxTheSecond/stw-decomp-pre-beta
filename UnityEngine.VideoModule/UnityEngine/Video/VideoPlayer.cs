using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine.Video
{
	// Token: 0x0200000B RID: 11
	[Token(Token = "0x200000B")]
	[RequiredByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x3DEE0", Offset = "0x3D2E0")]
	[RequireComponent(typeof(Transform))]
	public sealed class VideoPlayer : Behaviour
	{
		// Token: 0x06000003 RID: 3 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000003")]
		[Address(RVA = "0x1070CE0", Offset = "0x10700E0", VA = "0x11070CE0")]
		[RequiredByNativeCode]
		private static void InvokePrepareCompletedCallback_Internal(VideoPlayer source)
		{
		}

		// Token: 0x06000004 RID: 4 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000004")]
		[Address(RVA = "0x1070C80", Offset = "0x1070080", VA = "0x11070C80")]
		[RequiredByNativeCode]
		private static void InvokeFrameReadyCallback_Internal(VideoPlayer source, long frameIdx)
		{
		}

		// Token: 0x06000005 RID: 5 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000005")]
		[Address(RVA = "0x1070CB0", Offset = "0x10700B0", VA = "0x11070CB0")]
		[RequiredByNativeCode]
		private static void InvokeLoopPointReachedCallback_Internal(VideoPlayer source)
		{
		}

		// Token: 0x06000006 RID: 6 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000006")]
		[Address(RVA = "0x1070D40", Offset = "0x1070140", VA = "0x11070D40")]
		[RequiredByNativeCode]
		private static void InvokeStartedCallback_Internal(VideoPlayer source)
		{
		}

		// Token: 0x06000007 RID: 7 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000007")]
		[Address(RVA = "0x1070C50", Offset = "0x1070050", VA = "0x11070C50")]
		[RequiredByNativeCode]
		private static void InvokeFrameDroppedCallback_Internal(VideoPlayer source)
		{
		}

		// Token: 0x06000008 RID: 8 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000008")]
		[Address(RVA = "0x1070C20", Offset = "0x1070020", VA = "0x11070C20")]
		[RequiredByNativeCode]
		private static void InvokeErrorReceivedCallback_Internal(VideoPlayer source, string errorStr)
		{
		}

		// Token: 0x06000009 RID: 9 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000009")]
		[Address(RVA = "0x1070D10", Offset = "0x1070110", VA = "0x11070D10")]
		[RequiredByNativeCode]
		private static void InvokeSeekCompletedCallback_Internal(VideoPlayer source)
		{
		}

		// Token: 0x0600000A RID: 10 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600000A")]
		[Address(RVA = "0x1070BE0", Offset = "0x106FFE0", VA = "0x11070BE0")]
		[RequiredByNativeCode]
		private static void InvokeClockResyncOccurredCallback_Internal(VideoPlayer source, double seconds)
		{
		}

		// Token: 0x04000022 RID: 34
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000022")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private VideoPlayer.EventHandler prepareCompleted;

		// Token: 0x04000023 RID: 35
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000023")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private VideoPlayer.EventHandler loopPointReached;

		// Token: 0x04000024 RID: 36
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000024")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private VideoPlayer.EventHandler started;

		// Token: 0x04000025 RID: 37
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000025")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private VideoPlayer.EventHandler frameDropped;

		// Token: 0x04000026 RID: 38
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000026")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private VideoPlayer.ErrorEventHandler errorReceived;

		// Token: 0x04000027 RID: 39
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000027")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private VideoPlayer.EventHandler seekCompleted;

		// Token: 0x04000028 RID: 40
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000028")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private VideoPlayer.TimeEventHandler clockResyncOccurred;

		// Token: 0x04000029 RID: 41
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000029")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private VideoPlayer.FrameReadyEventHandler frameReady;

		// Token: 0x0200000C RID: 12
		// (Invoke) Token: 0x0600000C RID: 12
		[Token(Token = "0x200000C")]
		public delegate void EventHandler(VideoPlayer source);

		// Token: 0x0200000D RID: 13
		// (Invoke) Token: 0x06000010 RID: 16
		[Token(Token = "0x200000D")]
		public delegate void ErrorEventHandler(VideoPlayer source, string message);

		// Token: 0x0200000E RID: 14
		// (Invoke) Token: 0x06000014 RID: 20
		[Token(Token = "0x200000E")]
		public delegate void FrameReadyEventHandler(VideoPlayer source, long frameIdx);

		// Token: 0x0200000F RID: 15
		// (Invoke) Token: 0x06000018 RID: 24
		[Token(Token = "0x200000F")]
		public delegate void TimeEventHandler(VideoPlayer source, double seconds);
	}
}
