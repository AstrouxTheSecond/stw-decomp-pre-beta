using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Rendering;

namespace UnityEngine
{
	// Token: 0x0200004B RID: 75
	[Token(Token = "0x200004B")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x4A6F0", Offset = "0x49AF0")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x4A6F0", Offset = "0x49AF0")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x4A6F0", Offset = "0x49AF0")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x4A6F0", Offset = "0x49AF0")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x4A6F0", Offset = "0x49AF0")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x4A6F0", Offset = "0x49AF0")]
	public class Graphics
	{
		// Token: 0x06000183 RID: 387 RVA: 0x00002DF0 File Offset: 0x00000FF0
		[Token(Token = "0x6000183")]
		[Address(RVA = "0xA93C40", Offset = "0xA93040", VA = "0x10A93C40")]
		[FreeFunction]
		private static int Internal_GetMaxDrawMeshInstanceCount()
		{
			return 0;
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000184 RID: 388 RVA: 0x00002E08 File Offset: 0x00001008
		[Token(Token = "0x17000065")]
		[Attribute(Name = "StaticAccessorAttribute", RVA = "0x4C0F0", Offset = "0x4B4F0")]
		public static GraphicsTier activeTier
		{
			[Token(Token = "0x6000184")]
			[Address(RVA = "0xA93F20", Offset = "0xA93320", VA = "0x10A93F20")]
			get
			{
				return GraphicsTier.Tier1;
			}
		}

		// Token: 0x06000185 RID: 389 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000185")]
		[Address(RVA = "0xA93CA0", Offset = "0xA930A0", VA = "0x10A93CA0")]
		[NativeMethod]
		private static void Internal_SetMRTSimple([NotNull] RenderBuffer[] color, RenderBuffer depth, int mip, CubemapFace face, int depthSlice)
		{
		}

		// Token: 0x06000186 RID: 390 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000186")]
		[Address(RVA = "0xA93C10", Offset = "0xA93010", VA = "0x10A93C10")]
		[FreeFunction]
		[VisibleToOtherModules]
		internal static void Internal_DrawTexture(ref Internal_DrawTextureArguments args)
		{
		}

		// Token: 0x06000187 RID: 391 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000187")]
		[Address(RVA = "0xA93BD0", Offset = "0xA92FD0", VA = "0x10A93BD0")]
		[FreeFunction]
		private static void Internal_BlitMaterial5(Texture source, RenderTexture dest, [NotNull] Material mat, int pass, bool setRT)
		{
		}

		// Token: 0x06000188 RID: 392 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000188")]
		[Address(RVA = "0xA93A10", Offset = "0xA92E10", VA = "0x10A93A10")]
		[FreeFunction]
		private static void Blit2(Texture source, RenderTexture dest)
		{
		}

		// Token: 0x06000189 RID: 393 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000189")]
		[Address(RVA = "0xA93D10", Offset = "0xA93110", VA = "0x10A93D10")]
		internal static void SetRenderTargetImpl(RenderBuffer[] colorBuffers, RenderBuffer depthBuffer, int mipLevel, CubemapFace face, int depthSlice)
		{
		}

		// Token: 0x0600018A RID: 394 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600018A")]
		[Address(RVA = "0xA93DD0", Offset = "0xA931D0", VA = "0x10A93DD0")]
		public static void SetRenderTarget(RenderBuffer[] colorBuffers, RenderBuffer depthBuffer)
		{
		}

		// Token: 0x0600018B RID: 395 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600018B")]
		[Address(RVA = "0xA93AB0", Offset = "0xA92EB0", VA = "0x10A93AB0")]
		public static void Blit(Texture source, RenderTexture dest)
		{
		}

		// Token: 0x0600018C RID: 396 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600018C")]
		[Address(RVA = "0xA93A40", Offset = "0xA92E40", VA = "0x10A93A40")]
		public static void Blit(Texture source, RenderTexture dest, Material mat, [Attribute(Name = "DefaultValueAttribute", RVA = "0x2C540", Offset = "0x2B940")] int pass)
		{
		}

		// Token: 0x0600018D RID: 397 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600018D")]
		[Address(RVA = "0xA93B20", Offset = "0xA92F20", VA = "0x10A93B20")]
		public static void Blit(Texture source, RenderTexture dest, Material mat)
		{
		}

		// Token: 0x0600018E RID: 398 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600018E")]
		[Address(RVA = "0xA93ED0", Offset = "0xA932D0", VA = "0x10A93ED0")]
		static Graphics()
		{
		}

		// Token: 0x0600018F RID: 399 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600018F")]
		[Address(RVA = "0xA93C60", Offset = "0xA93060", VA = "0x10A93C60")]
		private static void Internal_SetMRTSimple_Injected(RenderBuffer[] color, ref RenderBuffer depth, int mip, CubemapFace face, int depthSlice)
		{
		}

		// Token: 0x040000A6 RID: 166
		[Token(Token = "0x40000A6")]
		internal static readonly int kMaxDrawMeshInstanceCount;
	}
}
