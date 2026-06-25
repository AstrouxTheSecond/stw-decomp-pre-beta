using System;
using Cpp2IlInjected;
using UnityEngine.Playables;
using UnityEngine.Scripting;

namespace UnityEngine.Experimental.Playables
{
	// Token: 0x0200021B RID: 539
	[Token(Token = "0x200021B")]
	[RequiredByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x35360", Offset = "0x34760")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x35360", Offset = "0x34760")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x35360", Offset = "0x34760")]
	[Attribute(Name = "StaticAccessorAttribute", RVA = "0x35360", Offset = "0x34760")]
	public struct TextureMixerPlayable : IEquatable<TextureMixerPlayable>
	{
		// Token: 0x06000935 RID: 2357 RVA: 0x000069C0 File Offset: 0x00004BC0
		[Token(Token = "0x6000935")]
		[Address(RVA = "0x690310", Offset = "0x68F710", VA = "0x10690310", Slot = "5")]
		public PlayableHandle GetHandle()
		{
			return default(PlayableHandle);
		}

		// Token: 0x06000936 RID: 2358 RVA: 0x000069D8 File Offset: 0x00004BD8
		[Token(Token = "0x6000936")]
		[Address(RVA = "0xA9C230", Offset = "0xA9B630", VA = "0x10A9C230", Slot = "4")]
		public bool Equals(TextureMixerPlayable other)
		{
			return default(bool);
		}

		// Token: 0x04000668 RID: 1640
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000668")]
		private PlayableHandle m_Handle;
	}
}
