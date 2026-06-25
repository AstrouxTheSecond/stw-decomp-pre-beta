using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.Playables
{
	// Token: 0x02000205 RID: 517
	[Token(Token = "0x2000205")]
	[RequiredByNativeCode]
	public struct PlayableOutput : IEquatable<PlayableOutput>
	{
		// Token: 0x0600090B RID: 2315 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600090B")]
		[Address(RVA = "0x649B60", Offset = "0x648F60", VA = "0x10649B60")]
		[VisibleToOtherModules]
		internal PlayableOutput(PlayableOutputHandle handle)
		{
		}

		// Token: 0x0600090C RID: 2316 RVA: 0x00006840 File Offset: 0x00004A40
		[Token(Token = "0x600090C")]
		[Address(RVA = "0x690310", Offset = "0x68F710", VA = "0x10690310", Slot = "5")]
		public PlayableOutputHandle GetHandle()
		{
			return default(PlayableOutputHandle);
		}

		// Token: 0x0600090D RID: 2317 RVA: 0x00006858 File Offset: 0x00004A58
		[Token(Token = "0x600090D")]
		[Address(RVA = "0xA26DF0", Offset = "0xA261F0", VA = "0x10A26DF0", Slot = "4")]
		public bool Equals(PlayableOutput other)
		{
			return default(bool);
		}

		// Token: 0x0600090E RID: 2318 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600090E")]
		[Address(RVA = "0xA26EA0", Offset = "0xA262A0", VA = "0x10A26EA0")]
		static PlayableOutput()
		{
		}

		// Token: 0x040005F4 RID: 1524
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40005F4")]
		private PlayableOutputHandle m_Handle;

		// Token: 0x040005F5 RID: 1525
		[Token(Token = "0x40005F5")]
		private static readonly PlayableOutput m_NullPlayableOutput;
	}
}
