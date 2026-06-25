using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Scripting;

namespace UnityEngine.Rendering
{
	// Token: 0x020001EA RID: 490
	[Token(Token = "0x20001EA")]
	[NativeType]
	[UsedByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x2C9F0", Offset = "0x2BDF0")]
	[Attribute(Name = "NativeTypeAttribute", RVA = "0x2C9F0", Offset = "0x2BDF0")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x2C9F0", Offset = "0x2BDF0")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x2C9F0", Offset = "0x2BDF0")]
	public class CommandBuffer : IDisposable
	{
		// Token: 0x0600084D RID: 2125 RVA: 0x00006510 File Offset: 0x00004710
		[Token(Token = "0x600084D")]
		[Address(RVA = "0xA207E0", Offset = "0xA1FBE0", VA = "0x10A207E0")]
		[FreeFunction]
		private static IntPtr InitBuffer()
		{
			return 0;
		}

		// Token: 0x0600084E RID: 2126 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600084E")]
		[Address(RVA = "0xA20880", Offset = "0xA1FC80", VA = "0x10A20880")]
		[FreeFunction]
		private void ReleaseBuffer()
		{
		}

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x0600084F RID: 2127 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000850 RID: 2128 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001A3")]
		public string name
		{
			[Token(Token = "0x600084F")]
			[Address(RVA = "0xA21300", Offset = "0xA20700", VA = "0x10A21300")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000850")]
			[Address(RVA = "0xA21330", Offset = "0xA20730", VA = "0x10A21330")]
			set
			{
			}
		}

		// Token: 0x06000851 RID: 2129 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000851")]
		[Address(RVA = "0xA1FCB0", Offset = "0xA1F0B0", VA = "0x10A1FCB0")]
		[NativeMethod]
		public void Clear()
		{
		}

		// Token: 0x06000852 RID: 2130 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000852")]
		[Address(RVA = "0xA20840", Offset = "0xA1FC40", VA = "0x10A20840")]
		[FreeFunction]
		private void Internal_DrawMesh([NotNull] Mesh mesh, Matrix4x4 matrix, Material material, int submeshIndex, int shaderPass, MaterialPropertyBlock properties)
		{
		}

		// Token: 0x06000853 RID: 2131 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000853")]
		[Address(RVA = "0xA1FCE0", Offset = "0xA1F0E0", VA = "0x10A1FCE0")]
		[FreeFunction]
		private void CopyTexture_Internal(ref RenderTargetIdentifier src, int srcElement, int srcMip, int srcX, int srcY, int srcWidth, int srcHeight, ref RenderTargetIdentifier dst, int dstElement, int dstMip, int dstX, int dstY, int mode)
		{
		}

		// Token: 0x06000854 RID: 2132 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000854")]
		[Address(RVA = "0xA1F7F0", Offset = "0xA1EBF0", VA = "0x10A1F7F0")]
		[FreeFunction]
		private void Blit_Texture(Texture source, ref RenderTargetIdentifier dest, Material mat, int pass, Vector2 scale, Vector2 offset, int sourceDepthSlice, int destDepthSlice)
		{
		}

		// Token: 0x06000855 RID: 2133 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000855")]
		[Address(RVA = "0xA1F760", Offset = "0xA1EB60", VA = "0x10A1F760")]
		[FreeFunction]
		private void Blit_Identifier(ref RenderTargetIdentifier source, ref RenderTargetIdentifier dest, Material mat, int pass, Vector2 scale, Vector2 offset, int sourceDepthSlice, int destDepthSlice)
		{
		}

		// Token: 0x06000856 RID: 2134 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000856")]
		[Address(RVA = "0xA205C0", Offset = "0xA1F9C0", VA = "0x10A205C0")]
		[FreeFunction]
		public void GetTemporaryRT(int nameID, int width, int height, int depthBuffer, FilterMode filter, GraphicsFormat format, int antiAliasing, bool enableRandomWrite, RenderTextureMemoryless memorylessMode, bool useDynamicScale)
		{
		}

		// Token: 0x06000857 RID: 2135 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000857")]
		[Address(RVA = "0xA20540", Offset = "0xA1F940", VA = "0x10A20540")]
		public void GetTemporaryRT(int nameID, int width, int height, int depthBuffer, FilterMode filter, GraphicsFormat format, int antiAliasing, bool enableRandomWrite, RenderTextureMemoryless memorylessMode)
		{
		}

		// Token: 0x06000858 RID: 2136 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000858")]
		[Address(RVA = "0xA203D0", Offset = "0xA1F7D0", VA = "0x10A203D0")]
		public void GetTemporaryRT(int nameID, int width, int height, int depthBuffer, FilterMode filter, GraphicsFormat format, int antiAliasing)
		{
		}

		// Token: 0x06000859 RID: 2137 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000859")]
		[Address(RVA = "0xA20570", Offset = "0xA1F970", VA = "0x10A20570")]
		public void GetTemporaryRT(int nameID, int width, int height, int depthBuffer, FilterMode filter, GraphicsFormat format)
		{
		}

		// Token: 0x0600085A RID: 2138 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600085A")]
		[Address(RVA = "0xA20780", Offset = "0xA1FB80", VA = "0x10A20780")]
		public void GetTemporaryRT(int nameID, int width, int height, int depthBuffer, FilterMode filter, RenderTextureFormat format, RenderTextureReadWrite readWrite, int antiAliasing, bool enableRandomWrite, RenderTextureMemoryless memorylessMode, bool useDynamicScale)
		{
		}

		// Token: 0x0600085B RID: 2139 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600085B")]
		[Address(RVA = "0xA204E0", Offset = "0xA1F8E0", VA = "0x10A204E0")]
		public void GetTemporaryRT(int nameID, int width, int height, int depthBuffer, FilterMode filter, RenderTextureFormat format, RenderTextureReadWrite readWrite, int antiAliasing, bool enableRandomWrite, RenderTextureMemoryless memorylessMode)
		{
		}

		// Token: 0x0600085C RID: 2140 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600085C")]
		[Address(RVA = "0xA20720", Offset = "0xA1FB20", VA = "0x10A20720")]
		public void GetTemporaryRT(int nameID, int width, int height, int depthBuffer, FilterMode filter, RenderTextureFormat format, RenderTextureReadWrite readWrite, int antiAliasing, bool enableRandomWrite)
		{
		}

		// Token: 0x0600085D RID: 2141 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600085D")]
		[Address(RVA = "0xA20480", Offset = "0xA1F880", VA = "0x10A20480")]
		public void GetTemporaryRT(int nameID, int width, int height, int depthBuffer, FilterMode filter, RenderTextureFormat format, RenderTextureReadWrite readWrite, int antiAliasing)
		{
		}

		// Token: 0x0600085E RID: 2142 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600085E")]
		[Address(RVA = "0xA206C0", Offset = "0xA1FAC0", VA = "0x10A206C0")]
		public void GetTemporaryRT(int nameID, int width, int height, int depthBuffer, FilterMode filter, RenderTextureFormat format, RenderTextureReadWrite readWrite)
		{
		}

		// Token: 0x0600085F RID: 2143 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600085F")]
		[Address(RVA = "0xA20610", Offset = "0xA1FA10", VA = "0x10A20610")]
		public void GetTemporaryRT(int nameID, int width, int height, int depthBuffer, FilterMode filter, RenderTextureFormat format)
		{
		}

		// Token: 0x06000860 RID: 2144 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000860")]
		[Address(RVA = "0xA20670", Offset = "0xA1FA70", VA = "0x10A20670")]
		public void GetTemporaryRT(int nameID, int width, int height, int depthBuffer, FilterMode filter)
		{
		}

		// Token: 0x06000861 RID: 2145 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000861")]
		[Address(RVA = "0xA20390", Offset = "0xA1F790", VA = "0x10A20390")]
		[FreeFunction]
		private void GetTemporaryRTWithDescriptor(int nameID, RenderTextureDescriptor desc, FilterMode filter)
		{
		}

		// Token: 0x06000862 RID: 2146 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000862")]
		[Address(RVA = "0xA20420", Offset = "0xA1F820", VA = "0x10A20420")]
		public void GetTemporaryRT(int nameID, RenderTextureDescriptor desc, FilterMode filter)
		{
		}

		// Token: 0x06000863 RID: 2147 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000863")]
		[Address(RVA = "0xA208B0", Offset = "0xA1FCB0", VA = "0x10A208B0")]
		[FreeFunction]
		public void ReleaseTemporaryRT(int nameID)
		{
		}

		// Token: 0x06000864 RID: 2148 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000864")]
		[Address(RVA = "0xA1FC00", Offset = "0xA1F000", VA = "0x10A1FC00")]
		[FreeFunction]
		public void ClearRenderTarget(bool clearDepth, bool clearColor, Color backgroundColor, float depth)
		{
		}

		// Token: 0x06000865 RID: 2149 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000865")]
		[Address(RVA = "0xA1FC40", Offset = "0xA1F040", VA = "0x10A1FC40")]
		public void ClearRenderTarget(bool clearDepth, bool clearColor, Color backgroundColor)
		{
		}

		// Token: 0x06000866 RID: 2150 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000866")]
		[Address(RVA = "0xA20940", Offset = "0xA1FD40", VA = "0x10A20940")]
		[FreeFunction]
		public void SetGlobalFloat(int nameID, float value)
		{
		}

		// Token: 0x06000867 RID: 2151 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000867")]
		[Address(RVA = "0xA20BD0", Offset = "0xA1FFD0", VA = "0x10A20BD0")]
		[FreeFunction]
		public void SetGlobalVector(int nameID, Vector4 value)
		{
		}

		// Token: 0x06000868 RID: 2152 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000868")]
		[Address(RVA = "0xA20910", Offset = "0xA1FD10", VA = "0x10A20910")]
		[FreeFunction]
		public void SetGlobalColor(int nameID, Color value)
		{
		}

		// Token: 0x06000869 RID: 2153 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000869")]
		[Address(RVA = "0xA20A00", Offset = "0xA1FE00", VA = "0x10A20A00")]
		[FreeFunction]
		public void SetGlobalMatrix(int nameID, Matrix4x4 value)
		{
		}

		// Token: 0x0600086A RID: 2154 RVA: 0x00006528 File Offset: 0x00004728
		[Token(Token = "0x600086A")]
		[Address(RVA = "0xA21290", Offset = "0xA20690", VA = "0x10A21290")]
		[FreeFunction]
		private bool ValidateAgainstExecutionFlags(CommandBufferExecutionFlags requiredFlags, CommandBufferExecutionFlags invalidFlags)
		{
			return default(bool);
		}

		// Token: 0x0600086B RID: 2155 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600086B")]
		[Address(RVA = "0xA20A30", Offset = "0xA1FE30", VA = "0x10A20A30")]
		[FreeFunction]
		private void SetGlobalTexture_Impl(int nameID, ref RenderTargetIdentifier rt, RenderTextureSubElement element)
		{
		}

		// Token: 0x0600086C RID: 2156 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600086C")]
		[Address(RVA = "0xA1F6F0", Offset = "0xA1EAF0", VA = "0x10A1F6F0")]
		[FreeFunction]
		public void BeginSample(string name)
		{
		}

		// Token: 0x0600086D RID: 2157 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600086D")]
		[Address(RVA = "0xA20240", Offset = "0xA1F640", VA = "0x10A20240")]
		[FreeFunction]
		public void EndSample(string name)
		{
		}

		// Token: 0x0600086E RID: 2158 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600086E")]
		[Address(RVA = "0xA20DA0", Offset = "0xA201A0", VA = "0x10A20DA0")]
		public void SetRenderTarget(RenderTargetIdentifier rt)
		{
		}

		// Token: 0x0600086F RID: 2159 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600086F")]
		[Address(RVA = "0xA20E20", Offset = "0xA20220", VA = "0x10A20E20")]
		public void SetRenderTarget(RenderTargetIdentifier rt, int mipLevel, CubemapFace cubemapFace, int depthSlice)
		{
		}

		// Token: 0x06000870 RID: 2160 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000870")]
		[Address(RVA = "0xA21110", Offset = "0xA20510", VA = "0x10A21110")]
		public void SetRenderTarget(RenderTargetIdentifier[] colors, RenderTargetIdentifier depth)
		{
		}

		// Token: 0x06000871 RID: 2161 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000871")]
		[Address(RVA = "0xA20F80", Offset = "0xA20380", VA = "0x10A20F80")]
		public void SetRenderTarget(RenderTargetIdentifier[] colors, RenderTargetIdentifier depth, int mipLevel, CubemapFace cubemapFace, int depthSlice)
		{
		}

		// Token: 0x06000872 RID: 2162 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000872")]
		[Address(RVA = "0xA20D60", Offset = "0xA20160", VA = "0x10A20D60")]
		private void SetRenderTargetSingle_Internal(RenderTargetIdentifier rt, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction)
		{
		}

		// Token: 0x06000873 RID: 2163 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000873")]
		[Address(RVA = "0xA20CE0", Offset = "0xA200E0", VA = "0x10A20CE0")]
		private void SetRenderTargetMulti_Internal(RenderTargetIdentifier[] colors, RenderTargetIdentifier depth, RenderBufferLoadAction[] colorLoadActions, RenderBufferStoreAction[] colorStoreActions, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction)
		{
		}

		// Token: 0x06000874 RID: 2164 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000874")]
		[Address(RVA = "0xA20C50", Offset = "0xA20050", VA = "0x10A20C50")]
		private void SetRenderTargetMultiSubtarget(RenderTargetIdentifier[] colors, RenderTargetIdentifier depth, RenderBufferLoadAction[] colorLoadActions, RenderBufferStoreAction[] colorStoreActions, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction, int mipLevel, CubemapFace cubemapFace, int depthSlice)
		{
		}

		// Token: 0x06000875 RID: 2165 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000875")]
		[Address(RVA = "0xA20270", Offset = "0xA1F670", VA = "0x10A20270", Slot = "1")]
		protected override void Finalize()
		{
		}

		// Token: 0x06000876 RID: 2166 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000876")]
		[Address(RVA = "0xA1FD80", Offset = "0xA1F180", VA = "0x10A1FD80", Slot = "4")]
		public void Dispose()
		{
		}

		// Token: 0x06000877 RID: 2167 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000877")]
		[Address(RVA = "0xA1FE20", Offset = "0xA1F220", VA = "0x10A1FE20")]
		private void Dispose(bool disposing)
		{
		}

		// Token: 0x06000878 RID: 2168 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000878")]
		[Address(RVA = "0xA212C0", Offset = "0xA206C0", VA = "0x10A212C0")]
		public CommandBuffer()
		{
		}

		// Token: 0x06000879 RID: 2169 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000879")]
		[Address(RVA = "0xA1FEC0", Offset = "0xA1F2C0", VA = "0x10A1FEC0")]
		public void DrawMesh(Mesh mesh, Matrix4x4 matrix, Material material, int submeshIndex, int shaderPass, MaterialPropertyBlock properties)
		{
		}

		// Token: 0x0600087A RID: 2170 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600087A")]
		[Address(RVA = "0xA1FE70", Offset = "0xA1F270", VA = "0x10A1FE70")]
		public void DrawMesh(Mesh mesh, Matrix4x4 matrix, Material material, int submeshIndex, int shaderPass)
		{
		}

		// Token: 0x0600087B RID: 2171 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600087B")]
		[Address(RVA = "0xA1FD30", Offset = "0xA1F130", VA = "0x10A1FD30")]
		public void CopyTexture(RenderTargetIdentifier src, int srcElement, int srcMip, RenderTargetIdentifier dst, int dstElement, int dstMip)
		{
		}

		// Token: 0x0600087C RID: 2172 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600087C")]
		[Address(RVA = "0xA1F840", Offset = "0xA1EC40", VA = "0x10A1F840")]
		public void Blit(Texture source, RenderTargetIdentifier dest, Material mat, int pass)
		{
		}

		// Token: 0x0600087D RID: 2173 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600087D")]
		[Address(RVA = "0xA1FA00", Offset = "0xA1EE00", VA = "0x10A1FA00")]
		public void Blit(RenderTargetIdentifier source, RenderTargetIdentifier dest)
		{
		}

		// Token: 0x0600087E RID: 2174 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600087E")]
		[Address(RVA = "0xA1FAE0", Offset = "0xA1EEE0", VA = "0x10A1FAE0")]
		public void Blit(RenderTargetIdentifier source, RenderTargetIdentifier dest, Material mat)
		{
		}

		// Token: 0x0600087F RID: 2175 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600087F")]
		[Address(RVA = "0xA1F920", Offset = "0xA1ED20", VA = "0x10A1F920")]
		public void Blit(RenderTargetIdentifier source, RenderTargetIdentifier dest, Material mat, int pass)
		{
		}

		// Token: 0x06000880 RID: 2176 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000880")]
		[Address(RVA = "0xA20980", Offset = "0xA1FD80", VA = "0x10A20980")]
		public void SetGlobalFloat(string name, float value)
		{
		}

		// Token: 0x06000881 RID: 2177 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000881")]
		[Address(RVA = "0xA20B80", Offset = "0xA1FF80", VA = "0x10A20B80")]
		public void SetGlobalVector(string name, Vector4 value)
		{
		}

		// Token: 0x06000882 RID: 2178 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000882")]
		[Address(RVA = "0xA20AB0", Offset = "0xA1FEB0", VA = "0x10A20AB0")]
		public void SetGlobalTexture(string name, RenderTargetIdentifier value)
		{
		}

		// Token: 0x06000883 RID: 2179 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000883")]
		[Address(RVA = "0xA20A70", Offset = "0xA1FE70", VA = "0x10A20A70")]
		public void SetGlobalTexture(int nameID, RenderTargetIdentifier value)
		{
		}

		// Token: 0x06000884 RID: 2180 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000884")]
		[Address(RVA = "0xA20B10", Offset = "0xA1FF10", VA = "0x10A20B10")]
		public void SetGlobalTexture(int nameID, RenderTargetIdentifier value, RenderTextureSubElement element)
		{
		}

		// Token: 0x06000885 RID: 2181 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000885")]
		[Address(RVA = "0xA20800", Offset = "0xA1FC00", VA = "0x10A20800")]
		private void Internal_DrawMesh_Injected(Mesh mesh, ref Matrix4x4 matrix, Material material, int submeshIndex, int shaderPass, MaterialPropertyBlock properties)
		{
		}

		// Token: 0x06000886 RID: 2182 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000886")]
		[Address(RVA = "0xA1F7B0", Offset = "0xA1EBB0", VA = "0x10A1F7B0")]
		private void Blit_Texture_Injected(Texture source, ref RenderTargetIdentifier dest, Material mat, int pass, ref Vector2 scale, ref Vector2 offset, int sourceDepthSlice, int destDepthSlice)
		{
		}

		// Token: 0x06000887 RID: 2183 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000887")]
		[Address(RVA = "0xA1F720", Offset = "0xA1EB20", VA = "0x10A1F720")]
		private void Blit_Identifier_Injected(ref RenderTargetIdentifier source, ref RenderTargetIdentifier dest, Material mat, int pass, ref Vector2 scale, ref Vector2 offset, int sourceDepthSlice, int destDepthSlice)
		{
		}

		// Token: 0x06000888 RID: 2184 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000888")]
		[Address(RVA = "0xA20350", Offset = "0xA1F750", VA = "0x10A20350")]
		private void GetTemporaryRTWithDescriptor_Injected(int nameID, ref RenderTextureDescriptor desc, FilterMode filter)
		{
		}

		// Token: 0x06000889 RID: 2185 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000889")]
		[Address(RVA = "0xA1FBC0", Offset = "0xA1EFC0", VA = "0x10A1FBC0")]
		private void ClearRenderTarget_Injected(bool clearDepth, bool clearColor, ref Color backgroundColor, float depth)
		{
		}

		// Token: 0x0600088A RID: 2186 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600088A")]
		[Address(RVA = "0xA20B50", Offset = "0xA1FF50", VA = "0x10A20B50")]
		private void SetGlobalVector_Injected(int nameID, ref Vector4 value)
		{
		}

		// Token: 0x0600088B RID: 2187 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600088B")]
		[Address(RVA = "0xA208E0", Offset = "0xA1FCE0", VA = "0x10A208E0")]
		private void SetGlobalColor_Injected(int nameID, ref Color value)
		{
		}

		// Token: 0x0600088C RID: 2188 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600088C")]
		[Address(RVA = "0xA209D0", Offset = "0xA1FDD0", VA = "0x10A209D0")]
		private void SetGlobalMatrix_Injected(int nameID, ref Matrix4x4 value)
		{
		}

		// Token: 0x0600088D RID: 2189 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600088D")]
		[Address(RVA = "0xA20D20", Offset = "0xA20120", VA = "0x10A20D20")]
		private void SetRenderTargetSingle_Internal_Injected(ref RenderTargetIdentifier rt, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction)
		{
		}

		// Token: 0x0600088E RID: 2190 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600088E")]
		[Address(RVA = "0xA20CA0", Offset = "0xA200A0", VA = "0x10A20CA0")]
		private void SetRenderTargetMulti_Internal_Injected(RenderTargetIdentifier[] colors, ref RenderTargetIdentifier depth, RenderBufferLoadAction[] colorLoadActions, RenderBufferStoreAction[] colorStoreActions, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction)
		{
		}

		// Token: 0x0600088F RID: 2191 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600088F")]
		[Address(RVA = "0xA20C00", Offset = "0xA20000", VA = "0x10A20C00")]
		private void SetRenderTargetMultiSubtarget_Injected(RenderTargetIdentifier[] colors, ref RenderTargetIdentifier depth, RenderBufferLoadAction[] colorLoadActions, RenderBufferStoreAction[] colorStoreActions, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction, int mipLevel, CubemapFace cubemapFace, int depthSlice)
		{
		}

		// Token: 0x04000593 RID: 1427
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000593")]
		internal IntPtr m_Ptr;
	}
}
