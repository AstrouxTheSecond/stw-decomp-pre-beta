using System;
using Cpp2IlInjected;
using UnityEngine.Playables;
using UnityEngine.Scripting;

namespace UnityEngine.Experimental.Playables
{
	// Token: 0x0200021A RID: 538
	[Token(Token = "0x200021A")]
	[RequiredByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x35190", Offset = "0x34590")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x35190", Offset = "0x34590")]
	[Attribute(Name = "StaticAccessorAttribute", RVA = "0x35190", Offset = "0x34590")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x35190", Offset = "0x34590")]
	public struct MaterialEffectPlayable : IEquatable<MaterialEffectPlayable>
	{
		// Token: 0x06000933 RID: 2355 RVA: 0x00006990 File Offset: 0x00004B90
		[Token(Token = "0x6000933")]
		[Address(RVA = "0x690310", Offset = "0x68F710", VA = "0x10690310", Slot = "5")]
		public PlayableHandle GetHandle()
		{
			return default(PlayableHandle);
		}

		// Token: 0x06000934 RID: 2356 RVA: 0x000069A8 File Offset: 0x00004BA8
		[Token(Token = "0x6000934")]
		[Address(RVA = "0xA965B0", Offset = "0xA959B0", VA = "0x10A965B0", Slot = "4")]
		public bool Equals(MaterialEffectPlayable other)
		{
			return default(bool);
		}

		// Token: 0x04000667 RID: 1639
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000667")]
		private PlayableHandle m_Handle;
	}
}
