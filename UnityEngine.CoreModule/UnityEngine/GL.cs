using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x0200004C RID: 76
	[Token(Token = "0x200004C")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x4C180", Offset = "0x4B580")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x4C180", Offset = "0x4B580")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x4C180", Offset = "0x4B580")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x4C180", Offset = "0x4B580")]
	[Attribute(Name = "StaticAccessorAttribute", RVA = "0x4C180", Offset = "0x4B580")]
	public sealed class GL
	{
		// Token: 0x06000190 RID: 400 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000190")]
		[Address(RVA = "0xA92D80", Offset = "0xA92180", VA = "0x10A92D80")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x4C330", Offset = "0x4B730")]
		public static void Vertex3(float x, float y, float z)
		{
		}

		// Token: 0x06000191 RID: 401 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000191")]
		[Address(RVA = "0xA92D30", Offset = "0xA92130", VA = "0x10A92D30")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x4C390", Offset = "0x4B790")]
		public static void TexCoord3(float x, float y, float z)
		{
		}

		// Token: 0x06000192 RID: 402 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000192")]
		[Address(RVA = "0xA92CE0", Offset = "0xA920E0", VA = "0x10A92CE0")]
		public static void TexCoord2(float x, float y)
		{
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000193 RID: 403 RVA: 0x00002E20 File Offset: 0x00001020
		// (set) Token: 0x06000194 RID: 404 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000066")]
		[NativeProperty]
		public static bool invertCulling
		{
			[Token(Token = "0x6000193")]
			[Address(RVA = "0xA92DD0", Offset = "0xA921D0", VA = "0x10A92DD0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000194")]
			[Address(RVA = "0xA92DF0", Offset = "0xA921F0", VA = "0x10A92DF0")]
			set
			{
			}
		}

		// Token: 0x06000195 RID: 405 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000195")]
		[Address(RVA = "0xA92CC0", Offset = "0xA920C0", VA = "0x10A92CC0")]
		[FreeFunction]
		public static void PushMatrix()
		{
		}

		// Token: 0x06000196 RID: 406 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000196")]
		[Address(RVA = "0xA92CA0", Offset = "0xA920A0", VA = "0x10A92CA0")]
		[FreeFunction]
		public static void PopMatrix()
		{
		}

		// Token: 0x06000197 RID: 407 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000197")]
		[Address(RVA = "0xA92C80", Offset = "0xA92080", VA = "0x10A92C80")]
		[FreeFunction]
		public static void LoadOrtho()
		{
		}

		// Token: 0x06000198 RID: 408 RVA: 0x00002E38 File Offset: 0x00001038
		[Token(Token = "0x6000198")]
		[Address(RVA = "0xA92C30", Offset = "0xA92030", VA = "0x10A92C30")]
		[FreeFunction]
		public static Matrix4x4 GetGPUProjectionMatrix(Matrix4x4 proj, bool renderIntoTexture)
		{
			return default(Matrix4x4);
		}

		// Token: 0x06000199 RID: 409 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000199")]
		[Address(RVA = "0xA92AF0", Offset = "0xA91EF0", VA = "0x10A92AF0")]
		[FreeFunction]
		public static void Begin(int mode)
		{
		}

		// Token: 0x0600019A RID: 410 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600019A")]
		[Address(RVA = "0xA92B60", Offset = "0xA91F60", VA = "0x10A92B60")]
		[FreeFunction]
		public static void End()
		{
		}

		// Token: 0x0600019B RID: 411 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600019B")]
		[Address(RVA = "0xA92BC0", Offset = "0xA91FC0", VA = "0x10A92BC0")]
		[FreeFunction]
		private static void GLClear(bool clearDepth, bool clearColor, Color backgroundColor, float depth)
		{
		}

		// Token: 0x0600019C RID: 412 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600019C")]
		[Address(RVA = "0xA92B20", Offset = "0xA91F20", VA = "0x10A92B20")]
		public static void Clear(bool clearDepth, bool clearColor, Color backgroundColor)
		{
		}

		// Token: 0x0600019D RID: 413 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600019D")]
		[Address(RVA = "0xA92C00", Offset = "0xA92000", VA = "0x10A92C00")]
		private static void GetGPUProjectionMatrix_Injected(ref Matrix4x4 proj, bool renderIntoTexture, out Matrix4x4 ret)
		{
		}

		// Token: 0x0600019E RID: 414 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600019E")]
		[Address(RVA = "0xA92B80", Offset = "0xA91F80", VA = "0x10A92B80")]
		private static void GLClear_Injected(bool clearDepth, bool clearColor, ref Color backgroundColor, float depth)
		{
		}
	}
}
