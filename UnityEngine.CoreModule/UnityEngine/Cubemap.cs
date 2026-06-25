using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200007A RID: 122
	[Token(Token = "0x200007A")]
	[ExcludeFromPreset]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x55160", Offset = "0x54560")]
	public sealed class Cubemap : Texture
	{
		// Token: 0x060002C3 RID: 707 RVA: 0x00003540 File Offset: 0x00001740
		[Token(Token = "0x60002C3")]
		[Address(RVA = "0xA90810", Offset = "0xA8FC10", VA = "0x10A90810")]
		[FreeFunction]
		private static bool Internal_CreateImpl([Writable] Cubemap mono, int ext, int mipCount, GraphicsFormat format, TextureCreationFlags flags, IntPtr nativeTex)
		{
			return default(bool);
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002C4")]
		[Address(RVA = "0xA90850", Offset = "0xA8FC50", VA = "0x10A90850")]
		private static void Internal_Create([Writable] Cubemap mono, int ext, int mipCount, GraphicsFormat format, TextureCreationFlags flags, IntPtr nativeTex)
		{
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x060002C5 RID: 709 RVA: 0x00003558 File Offset: 0x00001758
		[Token(Token = "0x170000AC")]
		public override bool isReadable
		{
			[Token(Token = "0x60002C5")]
			[Address(RVA = "0xA90C40", Offset = "0xA90040", VA = "0x10A90C40", Slot = "8")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002C6")]
		[Address(RVA = "0xA90950", Offset = "0xA8FD50", VA = "0x10A90950")]
		public Cubemap(int width, DefaultFormat format, TextureCreationFlags flags)
		{
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002C7")]
		[Address(RVA = "0xA90A60", Offset = "0xA8FE60", VA = "0x10A90A60")]
		[RequiredByNativeCode]
		public Cubemap(int width, GraphicsFormat format, TextureCreationFlags flags)
		{
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002C8")]
		[Address(RVA = "0xA90910", Offset = "0xA8FD10", VA = "0x10A90910")]
		public Cubemap(int width, TextureFormat format, int mipCount)
		{
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002C9")]
		[Address(RVA = "0xA90B00", Offset = "0xA8FF00", VA = "0x10A90B00")]
		public Cubemap(int width, GraphicsFormat format, TextureCreationFlags flags, int mipCount)
		{
		}

		// Token: 0x060002CA RID: 714 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002CA")]
		[Address(RVA = "0xA90B80", Offset = "0xA8FF80", VA = "0x10A90B80")]
		internal Cubemap(int width, TextureFormat textureFormat, int mipCount, IntPtr nativeTex)
		{
		}

		// Token: 0x060002CB RID: 715 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002CB")]
		[Address(RVA = "0xA908E0", Offset = "0xA8FCE0", VA = "0x10A908E0")]
		internal Cubemap(int width, TextureFormat textureFormat, bool mipChain, IntPtr nativeTex)
		{
		}

		// Token: 0x060002CC RID: 716 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002CC")]
		[Address(RVA = "0xA90A00", Offset = "0xA8FE00", VA = "0x10A90A00")]
		public Cubemap(int width, TextureFormat textureFormat, bool mipChain)
		{
		}
	}
}
