using System;
using Cpp2IlInjected;
using UnityEngine.Playables;
using UnityEngine.Scripting;

namespace UnityEngine.Experimental.Video
{
	// Token: 0x02000002 RID: 2
	[Token(Token = "0x2000002")]
	[RequiredByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x3C960", Offset = "0x3BD60")]
	[Attribute(Name = "StaticAccessorAttribute", RVA = "0x3C960", Offset = "0x3BD60")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x3C960", Offset = "0x3BD60")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x3C960", Offset = "0x3BD60")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x3C960", Offset = "0x3BD60")]
	public struct VideoClipPlayable : IEquatable<VideoClipPlayable>
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000001")]
		[Address(RVA = "0x690310", Offset = "0x68F710", VA = "0x10690310", Slot = "5")]
		public PlayableHandle GetHandle()
		{
			return default(PlayableHandle);
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002068 File Offset: 0x00000268
		[Token(Token = "0x6000002")]
		[Address(RVA = "0x1070B80", Offset = "0x106FF80", VA = "0x11070B80", Slot = "4")]
		public bool Equals(VideoClipPlayable other)
		{
			return default(bool);
		}

		// Token: 0x04000001 RID: 1
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000001")]
		private PlayableHandle m_Handle;
	}
}
