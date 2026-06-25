using System;
using Cpp2IlInjected;
using UnityEngine.Playables;
using UnityEngine.Scripting;

namespace UnityEngine.Animations
{
	// Token: 0x0200001F RID: 31
	[Token(Token = "0x200001F")]
	[RequiredByNativeCode]
	[Attribute(Name = "StaticAccessorAttribute", RVA = "0x307D0", Offset = "0x2FBD0")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x307D0", Offset = "0x2FBD0")]
	internal struct AnimationMotionXToDeltaPlayable : IEquatable<AnimationMotionXToDeltaPlayable>
	{
		// Token: 0x06000064 RID: 100 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000064")]
		[Address(RVA = "0x1058100", Offset = "0x1057500", VA = "0x11058100")]
		private AnimationMotionXToDeltaPlayable(PlayableHandle handle)
		{
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00002400 File Offset: 0x00000600
		[Token(Token = "0x6000065")]
		[Address(RVA = "0x690310", Offset = "0x68F710", VA = "0x10690310", Slot = "5")]
		public PlayableHandle GetHandle()
		{
			return default(PlayableHandle);
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00002418 File Offset: 0x00000618
		[Token(Token = "0x6000066")]
		[Address(RVA = "0x1058020", Offset = "0x1057420", VA = "0x11058020", Slot = "4")]
		public bool Equals(AnimationMotionXToDeltaPlayable other)
		{
			return default(bool);
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000067")]
		[Address(RVA = "0x1058080", Offset = "0x1057480", VA = "0x11058080")]
		static AnimationMotionXToDeltaPlayable()
		{
		}

		// Token: 0x0400004B RID: 75
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400004B")]
		private PlayableHandle m_Handle;

		// Token: 0x0400004C RID: 76
		[Token(Token = "0x400004C")]
		private static readonly AnimationMotionXToDeltaPlayable m_NullPlayable;
	}
}
