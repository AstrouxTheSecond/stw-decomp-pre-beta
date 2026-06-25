using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200007B RID: 123
	[Token(Token = "0x200007B")]
	[ExcludeFromPreset]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x554D0", Offset = "0x548D0")]
	public sealed class Texture3D : Texture
	{
		// Token: 0x170000AD RID: 173
		// (get) Token: 0x060002CD RID: 717 RVA: 0x00003570 File Offset: 0x00001770
		[Token(Token = "0x170000AD")]
		public override bool isReadable
		{
			[Token(Token = "0x60002CD")]
			[Address(RVA = "0xCA6F70", Offset = "0xCA6370", VA = "0x10CA6F70", Slot = "8")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060002CE RID: 718 RVA: 0x00003588 File Offset: 0x00001788
		[Token(Token = "0x60002CE")]
		[Address(RVA = "0xCA69A0", Offset = "0xCA5DA0", VA = "0x10CA69A0")]
		[FreeFunction]
		private static bool Internal_CreateImpl([Writable] Texture3D mono, int w, int h, int d, int mipCount, GraphicsFormat format, TextureCreationFlags flags)
		{
			return default(bool);
		}

		// Token: 0x060002CF RID: 719 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002CF")]
		[Address(RVA = "0xCA69E0", Offset = "0xCA5DE0", VA = "0x10CA69E0")]
		private static void Internal_Create([Writable] Texture3D mono, int w, int h, int d, int mipCount, GraphicsFormat format, TextureCreationFlags flags)
		{
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002D0")]
		[Address(RVA = "0xCA6C70", Offset = "0xCA6070", VA = "0x10CA6C70")]
		public Texture3D(int width, int height, int depth, DefaultFormat format, TextureCreationFlags flags)
		{
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002D1")]
		[Address(RVA = "0xCA6A70", Offset = "0xCA5E70", VA = "0x10CA6A70")]
		[RequiredByNativeCode]
		public Texture3D(int width, int height, int depth, GraphicsFormat format, TextureCreationFlags flags)
		{
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002D2")]
		[Address(RVA = "0xCA6EB0", Offset = "0xCA62B0", VA = "0x10CA6EB0")]
		public Texture3D(int width, int height, int depth, GraphicsFormat format, TextureCreationFlags flags, int mipCount)
		{
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002D3")]
		[Address(RVA = "0xCA6B80", Offset = "0xCA5F80", VA = "0x10CA6B80")]
		public Texture3D(int width, int height, int depth, TextureFormat textureFormat, int mipCount)
		{
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002D4")]
		[Address(RVA = "0xCA6DA0", Offset = "0xCA61A0", VA = "0x10CA6DA0")]
		public Texture3D(int width, int height, int depth, TextureFormat textureFormat, bool mipChain)
		{
		}
	}
}
