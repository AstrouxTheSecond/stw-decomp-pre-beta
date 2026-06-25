using System;
using Cpp2IlInjected;
using UnityEngine.Playables;
using UnityEngine.Scripting;

namespace UnityEngine.Animations
{
	// Token: 0x0200001D RID: 29
	[Token(Token = "0x200001D")]
	[RequiredByNativeCode]
	[Attribute(Name = "StaticAccessorAttribute", RVA = "0x30470", Offset = "0x2F870")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x30470", Offset = "0x2F870")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x30470", Offset = "0x2F870")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x30470", Offset = "0x2F870")]
	public struct AnimationLayerMixerPlayable : IEquatable<AnimationLayerMixerPlayable>
	{
		// Token: 0x0600005C RID: 92 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600005C")]
		[Address(RVA = "0x1057E20", Offset = "0x1057220", VA = "0x11057E20")]
		internal AnimationLayerMixerPlayable(PlayableHandle handle)
		{
		}

		// Token: 0x0600005D RID: 93 RVA: 0x000023A0 File Offset: 0x000005A0
		[Token(Token = "0x600005D")]
		[Address(RVA = "0x690310", Offset = "0x68F710", VA = "0x10690310", Slot = "5")]
		public PlayableHandle GetHandle()
		{
			return default(PlayableHandle);
		}

		// Token: 0x0600005E RID: 94 RVA: 0x000023B8 File Offset: 0x000005B8
		[Token(Token = "0x600005E")]
		[Address(RVA = "0x1057D40", Offset = "0x1057140", VA = "0x11057D40", Slot = "4")]
		public bool Equals(AnimationLayerMixerPlayable other)
		{
			return default(bool);
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600005F")]
		[Address(RVA = "0x1057DA0", Offset = "0x10571A0", VA = "0x11057DA0")]
		static AnimationLayerMixerPlayable()
		{
		}

		// Token: 0x04000047 RID: 71
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000047")]
		private PlayableHandle m_Handle;

		// Token: 0x04000048 RID: 72
		[Token(Token = "0x4000048")]
		private static readonly AnimationLayerMixerPlayable m_NullPlayable;
	}
}
