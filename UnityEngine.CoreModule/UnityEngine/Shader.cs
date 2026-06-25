using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x02000057 RID: 87
	[Token(Token = "0x2000057")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x4E650", Offset = "0x4DA50")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x4E650", Offset = "0x4DA50")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x4E650", Offset = "0x4DA50")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x4E650", Offset = "0x4DA50")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x4E650", Offset = "0x4DA50")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x4E650", Offset = "0x4DA50")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x4E650", Offset = "0x4DA50")]
	public sealed class Shader : Object
	{
		// Token: 0x060001DA RID: 474 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60001DA")]
		[Address(RVA = "0xCA31E0", Offset = "0xCA25E0", VA = "0x10CA31E0")]
		[FreeFunction]
		public static Shader Find(string name)
		{
			return null;
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x060001DB RID: 475 RVA: 0x00003030 File Offset: 0x00001230
		[Token(Token = "0x17000085")]
		public bool isSupported
		{
			[Token(Token = "0x60001DB")]
			[Address(RVA = "0xCA3470", Offset = "0xCA2870", VA = "0x10CA3470")]
			[NativeMethod]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060001DC RID: 476 RVA: 0x00003048 File Offset: 0x00001248
		[Token(Token = "0x60001DC")]
		[Address(RVA = "0xCA3210", Offset = "0xCA2610", VA = "0x10CA3210")]
		[FreeFunction]
		public static int PropertyToID(string name)
		{
			return 0;
		}

		// Token: 0x060001DD RID: 477 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001DD")]
		[Address(RVA = "0xCA3240", Offset = "0xCA2640", VA = "0x10CA3240")]
		[FreeFunction]
		private static void SetGlobalFloatImpl(int name, float value)
		{
		}

		// Token: 0x060001DE RID: 478 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001DE")]
		[Address(RVA = "0xCA3390", Offset = "0xCA2790", VA = "0x10CA3390")]
		[FreeFunction]
		private static void SetGlobalVectorImpl(int name, Vector4 value)
		{
		}

		// Token: 0x060001DF RID: 479 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001DF")]
		[Address(RVA = "0xCA32E0", Offset = "0xCA26E0", VA = "0x10CA32E0")]
		[FreeFunction]
		private static void SetGlobalTextureImpl(int name, Texture value)
		{
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001E0")]
		[Address(RVA = "0xCA3280", Offset = "0xCA2680", VA = "0x10CA3280")]
		public static void SetGlobalFloat(string name, float value)
		{
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001E1")]
		[Address(RVA = "0xCA33C0", Offset = "0xCA27C0", VA = "0x10CA33C0")]
		public static void SetGlobalVector(string name, Vector4 value)
		{
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001E2")]
		[Address(RVA = "0xCA3310", Offset = "0xCA2710", VA = "0x10CA3310")]
		public static void SetGlobalTexture(string name, Texture value)
		{
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001E3")]
		[Address(RVA = "0xCA3420", Offset = "0xCA2820", VA = "0x10CA3420")]
		private Shader()
		{
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001E4")]
		[Address(RVA = "0xCA3360", Offset = "0xCA2760", VA = "0x10CA3360")]
		private static void SetGlobalVectorImpl_Injected(int name, ref Vector4 value)
		{
		}
	}
}
