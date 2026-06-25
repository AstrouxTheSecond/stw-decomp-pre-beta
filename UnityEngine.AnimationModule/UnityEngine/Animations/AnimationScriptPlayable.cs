using System;
using Cpp2IlInjected;
using UnityEngine.Playables;
using UnityEngine.Scripting;

namespace UnityEngine.Animations
{
	// Token: 0x02000024 RID: 36
	[Token(Token = "0x2000024")]
	[RequiredByNativeCode]
	[Attribute(Name = "MovedFromAttribute", RVA = "0x310B0", Offset = "0x304B0")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x310B0", Offset = "0x304B0")]
	[Attribute(Name = "StaticAccessorAttribute", RVA = "0x310B0", Offset = "0x304B0")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x310B0", Offset = "0x304B0")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x310B0", Offset = "0x304B0")]
	public struct AnimationScriptPlayable : IEquatable<AnimationScriptPlayable>
	{
		// Token: 0x06000074 RID: 116 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000074")]
		[Address(RVA = "0x1058750", Offset = "0x1057B50", VA = "0x11058750")]
		internal AnimationScriptPlayable(PlayableHandle handle)
		{
		}

		// Token: 0x06000075 RID: 117 RVA: 0x000024C0 File Offset: 0x000006C0
		[Token(Token = "0x6000075")]
		[Address(RVA = "0x690310", Offset = "0x68F710", VA = "0x10690310", Slot = "5")]
		public PlayableHandle GetHandle()
		{
			return default(PlayableHandle);
		}

		// Token: 0x06000076 RID: 118 RVA: 0x000024D8 File Offset: 0x000006D8
		[Token(Token = "0x6000076")]
		[Address(RVA = "0x1058670", Offset = "0x1057A70", VA = "0x11058670", Slot = "4")]
		public bool Equals(AnimationScriptPlayable other)
		{
			return default(bool);
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000077")]
		[Address(RVA = "0x10586D0", Offset = "0x1057AD0", VA = "0x110586D0")]
		static AnimationScriptPlayable()
		{
		}

		// Token: 0x04000054 RID: 84
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000054")]
		private PlayableHandle m_Handle;

		// Token: 0x04000055 RID: 85
		[Token(Token = "0x4000055")]
		private static readonly AnimationScriptPlayable m_NullPlayable;
	}
}
