using System;
using Cpp2IlInjected;
using UnityEngine.Playables;
using UnityEngine.Scripting;

namespace UnityEngine.Experimental.Playables
{
	// Token: 0x02000219 RID: 537
	[Token(Token = "0x2000219")]
	[RequiredByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x34F90", Offset = "0x34390")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x34F90", Offset = "0x34390")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x34F90", Offset = "0x34390")]
	[Attribute(Name = "StaticAccessorAttribute", RVA = "0x34F90", Offset = "0x34390")]
	public struct CameraPlayable : IEquatable<CameraPlayable>
	{
		// Token: 0x06000931 RID: 2353 RVA: 0x00006960 File Offset: 0x00004B60
		[Token(Token = "0x6000931")]
		[Address(RVA = "0x690310", Offset = "0x68F710", VA = "0x10690310", Slot = "5")]
		public PlayableHandle GetHandle()
		{
			return default(PlayableHandle);
		}

		// Token: 0x06000932 RID: 2354 RVA: 0x00006978 File Offset: 0x00004B78
		[Token(Token = "0x6000932")]
		[Address(RVA = "0xA8D020", Offset = "0xA8C420", VA = "0x10A8D020", Slot = "4")]
		public bool Equals(CameraPlayable other)
		{
			return default(bool);
		}

		// Token: 0x04000666 RID: 1638
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000666")]
		private PlayableHandle m_Handle;
	}
}
