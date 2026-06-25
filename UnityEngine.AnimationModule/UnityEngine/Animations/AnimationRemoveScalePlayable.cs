using System;
using Cpp2IlInjected;
using UnityEngine.Playables;
using UnityEngine.Scripting;

namespace UnityEngine.Animations
{
	// Token: 0x02000023 RID: 35
	[Token(Token = "0x2000023")]
	[RequiredByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x30E40", Offset = "0x30240")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x30E40", Offset = "0x30240")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x30E40", Offset = "0x30240")]
	[Attribute(Name = "StaticAccessorAttribute", RVA = "0x30E40", Offset = "0x30240")]
	internal struct AnimationRemoveScalePlayable : IEquatable<AnimationRemoveScalePlayable>
	{
		// Token: 0x06000070 RID: 112 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000070")]
		[Address(RVA = "0x10585E0", Offset = "0x10579E0", VA = "0x110585E0")]
		internal AnimationRemoveScalePlayable(PlayableHandle handle)
		{
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00002490 File Offset: 0x00000690
		[Token(Token = "0x6000071")]
		[Address(RVA = "0x690310", Offset = "0x68F710", VA = "0x10690310", Slot = "5")]
		public PlayableHandle GetHandle()
		{
			return default(PlayableHandle);
		}

		// Token: 0x06000072 RID: 114 RVA: 0x000024A8 File Offset: 0x000006A8
		[Token(Token = "0x6000072")]
		[Address(RVA = "0x10584D0", Offset = "0x10578D0", VA = "0x110584D0", Slot = "4")]
		public bool Equals(AnimationRemoveScalePlayable other)
		{
			return default(bool);
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000073")]
		[Address(RVA = "0x1058560", Offset = "0x1057960", VA = "0x11058560")]
		static AnimationRemoveScalePlayable()
		{
		}

		// Token: 0x04000052 RID: 82
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000052")]
		private PlayableHandle m_Handle;

		// Token: 0x04000053 RID: 83
		[Token(Token = "0x4000053")]
		private static readonly AnimationRemoveScalePlayable m_NullPlayable;
	}
}
