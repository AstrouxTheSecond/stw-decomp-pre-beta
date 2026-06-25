using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine.Playables
{
	// Token: 0x02000002 RID: 2
	[Token(Token = "0x2000002")]
	[RequiredByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0xEE40", Offset = "0xE240")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0xEE40", Offset = "0xE240")]
	public class PlayableDirector : Behaviour
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000001")]
		[Address(RVA = "0x1073210", Offset = "0x1072610", VA = "0x11073210")]
		[RequiredByNativeCode]
		private void SendOnPlayableDirectorPlay()
		{
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000002")]
		[Address(RVA = "0x10731D0", Offset = "0x10725D0", VA = "0x110731D0")]
		[RequiredByNativeCode]
		private void SendOnPlayableDirectorPause()
		{
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000003")]
		[Address(RVA = "0x1073250", Offset = "0x1072650", VA = "0x11073250")]
		[RequiredByNativeCode]
		private void SendOnPlayableDirectorStop()
		{
		}

		// Token: 0x04000001 RID: 1
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000001")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private Action<PlayableDirector> played;

		// Token: 0x04000002 RID: 2
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000002")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private Action<PlayableDirector> paused;

		// Token: 0x04000003 RID: 3
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000003")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private Action<PlayableDirector> stopped;
	}
}
