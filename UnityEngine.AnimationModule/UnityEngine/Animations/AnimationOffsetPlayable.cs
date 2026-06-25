using System;
using Cpp2IlInjected;
using UnityEngine.Playables;
using UnityEngine.Scripting;

namespace UnityEngine.Animations
{
	// Token: 0x02000020 RID: 32
	[Token(Token = "0x2000020")]
	[RequiredByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x30910", Offset = "0x2FD10")]
	[Attribute(Name = "StaticAccessorAttribute", RVA = "0x30910", Offset = "0x2FD10")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x30910", Offset = "0x2FD10")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x30910", Offset = "0x2FD10")]
	internal struct AnimationOffsetPlayable : IEquatable<AnimationOffsetPlayable>
	{
		// Token: 0x06000068 RID: 104 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000068")]
		[Address(RVA = "0x10582A0", Offset = "0x10576A0", VA = "0x110582A0")]
		internal AnimationOffsetPlayable(PlayableHandle handle)
		{
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00002430 File Offset: 0x00000630
		[Token(Token = "0x6000069")]
		[Address(RVA = "0x690310", Offset = "0x68F710", VA = "0x10690310", Slot = "5")]
		public PlayableHandle GetHandle()
		{
			return default(PlayableHandle);
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00002448 File Offset: 0x00000648
		[Token(Token = "0x600006A")]
		[Address(RVA = "0x1058190", Offset = "0x1057590", VA = "0x11058190", Slot = "4")]
		public bool Equals(AnimationOffsetPlayable other)
		{
			return default(bool);
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600006B")]
		[Address(RVA = "0x1058220", Offset = "0x1057620", VA = "0x11058220")]
		static AnimationOffsetPlayable()
		{
		}

		// Token: 0x0400004D RID: 77
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400004D")]
		private PlayableHandle m_Handle;

		// Token: 0x0400004E RID: 78
		[Token(Token = "0x400004E")]
		private static readonly AnimationOffsetPlayable m_NullPlayable;
	}
}
