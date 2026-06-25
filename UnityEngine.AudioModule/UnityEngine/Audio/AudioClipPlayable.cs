using System;
using Cpp2IlInjected;
using UnityEngine.Playables;
using UnityEngine.Scripting;

namespace UnityEngine.Audio
{
	// Token: 0x0200000A RID: 10
	[Token(Token = "0x200000A")]
	[RequiredByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0xD310", Offset = "0xC710")]
	[Attribute(Name = "StaticAccessorAttribute", RVA = "0xD310", Offset = "0xC710")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0xD310", Offset = "0xC710")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0xD310", Offset = "0xC710")]
	public struct AudioClipPlayable : IEquatable<AudioClipPlayable>
	{
		// Token: 0x0600001C RID: 28 RVA: 0x00002088 File Offset: 0x00000288
		[Token(Token = "0x600001C")]
		[Address(RVA = "0x690310", Offset = "0x68F710", VA = "0x10690310", Slot = "5")]
		public PlayableHandle GetHandle()
		{
			return default(PlayableHandle);
		}

		// Token: 0x0600001D RID: 29 RVA: 0x000020A0 File Offset: 0x000002A0
		[Token(Token = "0x600001D")]
		[Address(RVA = "0x106FD70", Offset = "0x106F170", VA = "0x1106FD70", Slot = "4")]
		public bool Equals(AudioClipPlayable other)
		{
			return default(bool);
		}

		// Token: 0x04000004 RID: 4
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000004")]
		private PlayableHandle m_Handle;
	}
}
