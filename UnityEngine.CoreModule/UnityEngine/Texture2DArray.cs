using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200007C RID: 124
	[Token(Token = "0x200007C")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x55900", Offset = "0x54D00")]
	public sealed class Texture2DArray : Texture
	{
		// Token: 0x170000AE RID: 174
		// (get) Token: 0x060002D5 RID: 725 RVA: 0x000035A0 File Offset: 0x000017A0
		[Token(Token = "0x170000AE")]
		public static int allSlices
		{
			[Token(Token = "0x60002D5")]
			[Address(RVA = "0xCA5BB0", Offset = "0xCA4FB0", VA = "0x10CA5BB0")]
			[Attribute(Name = "NativeNameAttribute", RVA = "0x55930", Offset = "0x54D30")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x060002D6 RID: 726 RVA: 0x000035B8 File Offset: 0x000017B8
		[Token(Token = "0x170000AF")]
		public override bool isReadable
		{
			[Token(Token = "0x60002D6")]
			[Address(RVA = "0xCA5BD0", Offset = "0xCA4FD0", VA = "0x10CA5BD0", Slot = "8")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x000035D0 File Offset: 0x000017D0
		[Token(Token = "0x60002D7")]
		[Address(RVA = "0xCA5680", Offset = "0xCA4A80", VA = "0x10CA5680")]
		[FreeFunction]
		private static bool Internal_CreateImpl([Writable] Texture2DArray mono, int w, int h, int d, int mipCount, GraphicsFormat format, TextureCreationFlags flags)
		{
			return default(bool);
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002D8")]
		[Address(RVA = "0xCA56C0", Offset = "0xCA4AC0", VA = "0x10CA56C0")]
		private static void Internal_Create([Writable] Texture2DArray mono, int w, int h, int d, int mipCount, GraphicsFormat format, TextureCreationFlags flags)
		{
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002D9")]
		[Address(RVA = "0xCA5750", Offset = "0xCA4B50", VA = "0x10CA5750")]
		public Texture2DArray(int width, int height, int depth, DefaultFormat format, TextureCreationFlags flags)
		{
		}

		// Token: 0x060002DA RID: 730 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002DA")]
		[Address(RVA = "0xCA5970", Offset = "0xCA4D70", VA = "0x10CA5970")]
		[RequiredByNativeCode]
		public Texture2DArray(int width, int height, int depth, GraphicsFormat format, TextureCreationFlags flags)
		{
		}

		// Token: 0x060002DB RID: 731 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002DB")]
		[Address(RVA = "0xCA5AF0", Offset = "0xCA4EF0", VA = "0x10CA5AF0")]
		public Texture2DArray(int width, int height, int depth, GraphicsFormat format, TextureCreationFlags flags, int mipCount)
		{
		}

		// Token: 0x060002DC RID: 732 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002DC")]
		[Address(RVA = "0xCA5880", Offset = "0xCA4C80", VA = "0x10CA5880")]
		public Texture2DArray(int width, int height, int depth, TextureFormat textureFormat, int mipCount, [Attribute(Name = "DefaultValueAttribute", RVA = "0x2560", Offset = "0x1960")] bool linear)
		{
		}

		// Token: 0x060002DD RID: 733 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002DD")]
		[Address(RVA = "0xCA5AC0", Offset = "0xCA4EC0", VA = "0x10CA5AC0")]
		public Texture2DArray(int width, int height, int depth, TextureFormat textureFormat, bool mipChain, [Attribute(Name = "DefaultValueAttribute", RVA = "0x2560", Offset = "0x1960")] bool linear)
		{
		}

		// Token: 0x060002DE RID: 734 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002DE")]
		[Address(RVA = "0xCA5A80", Offset = "0xCA4E80", VA = "0x10CA5A80")]
		public Texture2DArray(int width, int height, int depth, TextureFormat textureFormat, bool mipChain)
		{
		}
	}
}
