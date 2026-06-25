using System;
using Cpp2IlInjected;
using UnityEngine.Playables;
using UnityEngine.Scripting;

namespace UnityEngine.Animations
{
	// Token: 0x0200001B RID: 27
	[Token(Token = "0x200001B")]
	[RequiredByNativeCode]
	[Attribute(Name = "StaticAccessorAttribute", RVA = "0x30270", Offset = "0x2F670")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x30270", Offset = "0x2F670")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x30270", Offset = "0x2F670")]
	public struct AnimationClipPlayable : IEquatable<AnimationClipPlayable>
	{
		// Token: 0x0600005A RID: 90 RVA: 0x00002370 File Offset: 0x00000570
		[Token(Token = "0x600005A")]
		[Address(RVA = "0x690310", Offset = "0x68F710", VA = "0x10690310", Slot = "5")]
		public PlayableHandle GetHandle()
		{
			return default(PlayableHandle);
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00002388 File Offset: 0x00000588
		[Token(Token = "0x600005B")]
		[Address(RVA = "0x1057C60", Offset = "0x1057060", VA = "0x11057C60", Slot = "4")]
		public bool Equals(AnimationClipPlayable other)
		{
			return default(bool);
		}

		// Token: 0x04000045 RID: 69
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000045")]
		private PlayableHandle m_Handle;
	}
}
