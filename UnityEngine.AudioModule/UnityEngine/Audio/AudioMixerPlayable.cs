using System;
using Cpp2IlInjected;
using UnityEngine.Playables;
using UnityEngine.Scripting;

namespace UnityEngine.Audio
{
	// Token: 0x0200000B RID: 11
	[Token(Token = "0x200000B")]
	[RequiredByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0xD4C0", Offset = "0xC8C0")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0xD4C0", Offset = "0xC8C0")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0xD4C0", Offset = "0xC8C0")]
	[Attribute(Name = "StaticAccessorAttribute", RVA = "0xD4C0", Offset = "0xC8C0")]
	public struct AudioMixerPlayable : IEquatable<AudioMixerPlayable>
	{
		// Token: 0x0600001E RID: 30 RVA: 0x000020B8 File Offset: 0x000002B8
		[Token(Token = "0x600001E")]
		[Address(RVA = "0x690310", Offset = "0x68F710", VA = "0x10690310", Slot = "5")]
		public PlayableHandle GetHandle()
		{
			return default(PlayableHandle);
		}

		// Token: 0x0600001F RID: 31 RVA: 0x000020D0 File Offset: 0x000002D0
		[Token(Token = "0x600001F")]
		[Address(RVA = "0x1070130", Offset = "0x106F530", VA = "0x11070130", Slot = "4")]
		public bool Equals(AudioMixerPlayable other)
		{
			return default(bool);
		}

		// Token: 0x04000005 RID: 5
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000005")]
		private PlayableHandle m_Handle;
	}
}
