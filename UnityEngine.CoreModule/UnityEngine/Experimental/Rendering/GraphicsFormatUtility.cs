using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;

namespace UnityEngine.Experimental.Rendering
{
	// Token: 0x02000225 RID: 549
	[Token(Token = "0x2000225")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x37460", Offset = "0x36860")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x37460", Offset = "0x36860")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x37460", Offset = "0x36860")]
	public class GraphicsFormatUtility
	{
		// Token: 0x06000946 RID: 2374 RVA: 0x00006A20 File Offset: 0x00004C20
		[Token(Token = "0x6000946")]
		[Address(RVA = "0xA938D0", Offset = "0xA92CD0", VA = "0x10A938D0")]
		public static GraphicsFormat GetGraphicsFormat(TextureFormat format, bool isSRGB)
		{
			return GraphicsFormat.None;
		}

		// Token: 0x06000947 RID: 2375 RVA: 0x00006A38 File Offset: 0x00004C38
		[Token(Token = "0x6000947")]
		[Address(RVA = "0xA938D0", Offset = "0xA92CD0", VA = "0x10A938D0")]
		[FreeFunction]
		private static GraphicsFormat GetGraphicsFormat_Native_TextureFormat(TextureFormat format, bool isSRGB)
		{
			return GraphicsFormat.None;
		}

		// Token: 0x06000948 RID: 2376 RVA: 0x00006A50 File Offset: 0x00004C50
		[Token(Token = "0x6000948")]
		[Address(RVA = "0xA938A0", Offset = "0xA92CA0", VA = "0x10A938A0")]
		public static GraphicsFormat GetGraphicsFormat(RenderTextureFormat format, bool isSRGB)
		{
			return GraphicsFormat.None;
		}

		// Token: 0x06000949 RID: 2377 RVA: 0x00006A68 File Offset: 0x00004C68
		[Token(Token = "0x6000949")]
		[Address(RVA = "0xA938A0", Offset = "0xA92CA0", VA = "0x10A938A0")]
		[FreeFunction]
		private static GraphicsFormat GetGraphicsFormat_Native_RenderTextureFormat(RenderTextureFormat format, bool isSRGB)
		{
			return GraphicsFormat.None;
		}

		// Token: 0x0600094A RID: 2378 RVA: 0x00006A80 File Offset: 0x00004C80
		[Token(Token = "0x600094A")]
		[Address(RVA = "0xA93900", Offset = "0xA92D00", VA = "0x10A93900")]
		public static GraphicsFormat GetGraphicsFormat(RenderTextureFormat format, RenderTextureReadWrite readWrite)
		{
			return GraphicsFormat.None;
		}

		// Token: 0x0600094B RID: 2379 RVA: 0x00006A98 File Offset: 0x00004C98
		[Token(Token = "0x600094B")]
		[Address(RVA = "0xA939E0", Offset = "0xA92DE0", VA = "0x10A939E0")]
		[FreeFunction]
		public static bool IsSRGBFormat(GraphicsFormat format)
		{
			return default(bool);
		}

		// Token: 0x0600094C RID: 2380 RVA: 0x00006AB0 File Offset: 0x00004CB0
		[Token(Token = "0x600094C")]
		[Address(RVA = "0xA93950", Offset = "0xA92D50", VA = "0x10A93950")]
		[FreeFunction]
		public static RenderTextureFormat GetRenderTextureFormat(GraphicsFormat format)
		{
			return RenderTextureFormat.ARGB32;
		}

		// Token: 0x0600094D RID: 2381 RVA: 0x00006AC8 File Offset: 0x00004CC8
		[Token(Token = "0x600094D")]
		[Address(RVA = "0xA93980", Offset = "0xA92D80", VA = "0x10A93980")]
		[FreeFunction]
		internal static bool IsCompressedTextureFormat(TextureFormat format)
		{
			return default(bool);
		}

		// Token: 0x0600094E RID: 2382 RVA: 0x00006AE0 File Offset: 0x00004CE0
		[Token(Token = "0x600094E")]
		[Address(RVA = "0xA939B0", Offset = "0xA92DB0", VA = "0x10A939B0")]
		public static bool IsCrunchFormat(TextureFormat format)
		{
			return default(bool);
		}
	}
}
