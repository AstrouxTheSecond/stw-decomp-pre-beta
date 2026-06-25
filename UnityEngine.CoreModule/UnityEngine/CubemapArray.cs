using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200007D RID: 125
	[Token(Token = "0x200007D")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x2610", Offset = "0x1A10")]
	public sealed class CubemapArray : Texture
	{
		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x060002DF RID: 735 RVA: 0x000035E8 File Offset: 0x000017E8
		[Token(Token = "0x170000B0")]
		public override bool isReadable
		{
			[Token(Token = "0x60002DF")]
			[Address(RVA = "0xA907E0", Offset = "0xA8FBE0", VA = "0x10A907E0", Slot = "8")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x00003600 File Offset: 0x00001800
		[Token(Token = "0x60002E0")]
		[Address(RVA = "0xA903B0", Offset = "0xA8F7B0", VA = "0x10A903B0")]
		[FreeFunction]
		private static bool Internal_CreateImpl([Writable] CubemapArray mono, int ext, int count, int mipCount, GraphicsFormat format, TextureCreationFlags flags)
		{
			return default(bool);
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002E1")]
		[Address(RVA = "0xA903F0", Offset = "0xA8F7F0", VA = "0x10A903F0")]
		private static void Internal_Create([Writable] CubemapArray mono, int ext, int count, int mipCount, GraphicsFormat format, TextureCreationFlags flags)
		{
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002E2")]
		[Address(RVA = "0xA90620", Offset = "0xA8FA20", VA = "0x10A90620")]
		public CubemapArray(int width, int cubemapCount, DefaultFormat format, TextureCreationFlags flags)
		{
		}

		// Token: 0x060002E3 RID: 739 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002E3")]
		[Address(RVA = "0xA90550", Offset = "0xA8F950", VA = "0x10A90550")]
		[RequiredByNativeCode]
		public CubemapArray(int width, int cubemapCount, GraphicsFormat format, TextureCreationFlags flags)
		{
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002E4")]
		[Address(RVA = "0xA906F0", Offset = "0xA8FAF0", VA = "0x10A906F0")]
		public CubemapArray(int width, int cubemapCount, GraphicsFormat format, TextureCreationFlags flags, int mipCount)
		{
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002E5")]
		[Address(RVA = "0xA90480", Offset = "0xA8F880", VA = "0x10A90480")]
		public CubemapArray(int width, int cubemapCount, TextureFormat textureFormat, int mipCount, [Attribute(Name = "DefaultValueAttribute", RVA = "0x2560", Offset = "0x1960")] bool linear)
		{
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002E6")]
		[Address(RVA = "0xA907B0", Offset = "0xA8FBB0", VA = "0x10A907B0")]
		public CubemapArray(int width, int cubemapCount, TextureFormat textureFormat, bool mipChain, [Attribute(Name = "DefaultValueAttribute", RVA = "0x2560", Offset = "0x1960")] bool linear)
		{
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002E7")]
		[Address(RVA = "0xA90770", Offset = "0xA8FB70", VA = "0x10A90770")]
		public CubemapArray(int width, int cubemapCount, TextureFormat textureFormat, bool mipChain)
		{
		}
	}
}
