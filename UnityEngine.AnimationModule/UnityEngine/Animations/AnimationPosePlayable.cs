using System;
using Cpp2IlInjected;
using UnityEngine.Playables;
using UnityEngine.Scripting;

namespace UnityEngine.Animations
{
	// Token: 0x02000022 RID: 34
	[Token(Token = "0x2000022")]
	[RequiredByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x30D30", Offset = "0x30130")]
	[Attribute(Name = "StaticAccessorAttribute", RVA = "0x30D30", Offset = "0x30130")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x30D30", Offset = "0x30130")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x30D30", Offset = "0x30130")]
	internal struct AnimationPosePlayable : IEquatable<AnimationPosePlayable>
	{
		// Token: 0x0600006C RID: 108 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600006C")]
		[Address(RVA = "0x1058440", Offset = "0x1057840", VA = "0x11058440")]
		internal AnimationPosePlayable(PlayableHandle handle)
		{
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00002460 File Offset: 0x00000660
		[Token(Token = "0x600006D")]
		[Address(RVA = "0x690310", Offset = "0x68F710", VA = "0x10690310", Slot = "5")]
		public PlayableHandle GetHandle()
		{
			return default(PlayableHandle);
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00002478 File Offset: 0x00000678
		[Token(Token = "0x600006E")]
		[Address(RVA = "0x1058330", Offset = "0x1057730", VA = "0x11058330", Slot = "4")]
		public bool Equals(AnimationPosePlayable other)
		{
			return default(bool);
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600006F")]
		[Address(RVA = "0x10583C0", Offset = "0x10577C0", VA = "0x110583C0")]
		static AnimationPosePlayable()
		{
		}

		// Token: 0x04000050 RID: 80
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000050")]
		private PlayableHandle m_Handle;

		// Token: 0x04000051 RID: 81
		[Token(Token = "0x4000051")]
		private static readonly AnimationPosePlayable m_NullPlayable;
	}
}
