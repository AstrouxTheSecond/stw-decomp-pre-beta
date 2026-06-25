using System;
using Cpp2IlInjected;
using UnityEngine.Playables;
using UnityEngine.Scripting;

namespace UnityEngine.Animations
{
	// Token: 0x0200001E RID: 30
	[Token(Token = "0x200001E")]
	[RequiredByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x305C0", Offset = "0x2F9C0")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x305C0", Offset = "0x2F9C0")]
	[Attribute(Name = "StaticAccessorAttribute", RVA = "0x305C0", Offset = "0x2F9C0")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x305C0", Offset = "0x2F9C0")]
	public struct AnimationMixerPlayable : IEquatable<AnimationMixerPlayable>
	{
		// Token: 0x06000060 RID: 96 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000060")]
		[Address(RVA = "0x1057F90", Offset = "0x1057390", VA = "0x11057F90")]
		internal AnimationMixerPlayable(PlayableHandle handle)
		{
		}

		// Token: 0x06000061 RID: 97 RVA: 0x000023D0 File Offset: 0x000005D0
		[Token(Token = "0x6000061")]
		[Address(RVA = "0x690310", Offset = "0x68F710", VA = "0x10690310", Slot = "5")]
		public PlayableHandle GetHandle()
		{
			return default(PlayableHandle);
		}

		// Token: 0x06000062 RID: 98 RVA: 0x000023E8 File Offset: 0x000005E8
		[Token(Token = "0x6000062")]
		[Address(RVA = "0x1057EB0", Offset = "0x10572B0", VA = "0x11057EB0", Slot = "4")]
		public bool Equals(AnimationMixerPlayable other)
		{
			return default(bool);
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000063")]
		[Address(RVA = "0x1057F10", Offset = "0x1057310", VA = "0x11057F10")]
		static AnimationMixerPlayable()
		{
		}

		// Token: 0x04000049 RID: 73
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000049")]
		private PlayableHandle m_Handle;

		// Token: 0x0400004A RID: 74
		[Token(Token = "0x400004A")]
		private static readonly AnimationMixerPlayable m_NullPlayable;
	}
}
