using System;
using Cpp2IlInjected;
using UnityEngine.Playables;
using UnityEngine.Scripting;

namespace UnityEngine.Animations
{
	// Token: 0x02000026 RID: 38
	[Token(Token = "0x2000026")]
	[RequiredByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x31410", Offset = "0x30810")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x31410", Offset = "0x30810")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x31410", Offset = "0x30810")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x31410", Offset = "0x30810")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x31410", Offset = "0x30810")]
	[Attribute(Name = "StaticAccessorAttribute", RVA = "0x31410", Offset = "0x30810")]
	public struct AnimatorControllerPlayable : IEquatable<AnimatorControllerPlayable>
	{
		// Token: 0x06000078 RID: 120 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000078")]
		[Address(RVA = "0x1058C00", Offset = "0x1058000", VA = "0x11058C00")]
		internal AnimatorControllerPlayable(PlayableHandle handle)
		{
		}

		// Token: 0x06000079 RID: 121 RVA: 0x000024F0 File Offset: 0x000006F0
		[Token(Token = "0x6000079")]
		[Address(RVA = "0x690310", Offset = "0x68F710", VA = "0x10690310", Slot = "5")]
		public PlayableHandle GetHandle()
		{
			return default(PlayableHandle);
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600007A")]
		[Address(RVA = "0x1058AC0", Offset = "0x1057EC0", VA = "0x11058AC0")]
		public void SetHandle(PlayableHandle handle)
		{
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00002508 File Offset: 0x00000708
		[Token(Token = "0x600007B")]
		[Address(RVA = "0x1058A60", Offset = "0x1057E60", VA = "0x11058A60", Slot = "4")]
		public bool Equals(AnimatorControllerPlayable other)
		{
			return default(bool);
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600007C")]
		[Address(RVA = "0x1058B80", Offset = "0x1057F80", VA = "0x11058B80")]
		static AnimatorControllerPlayable()
		{
		}

		// Token: 0x0400005D RID: 93
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400005D")]
		private PlayableHandle m_Handle;

		// Token: 0x0400005E RID: 94
		[Token(Token = "0x400005E")]
		private static readonly AnimatorControllerPlayable m_NullPlayable;
	}
}
