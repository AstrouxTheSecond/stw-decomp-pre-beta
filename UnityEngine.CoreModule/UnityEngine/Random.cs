using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x0200009F RID: 159
	[Token(Token = "0x200009F")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0xEED0", Offset = "0xE2D0")]
	public sealed class Random
	{
		// Token: 0x060004C6 RID: 1222 RVA: 0x00004FE0 File Offset: 0x000031E0
		[Token(Token = "0x60004C6")]
		[Address(RVA = "0xA2B210", Offset = "0xA2A610", VA = "0x10A2B210")]
		[FreeFunction]
		public static float Range(float min, float max)
		{
			return 0f;
		}

		// Token: 0x060004C7 RID: 1223 RVA: 0x00004FF8 File Offset: 0x000031F8
		[Token(Token = "0x60004C7")]
		[Address(RVA = "0xA2B1E0", Offset = "0xA2A5E0", VA = "0x10A2B1E0")]
		public static int Range(int min, int max)
		{
			return 0;
		}

		// Token: 0x060004C8 RID: 1224 RVA: 0x00005010 File Offset: 0x00003210
		[Token(Token = "0x60004C8")]
		[Address(RVA = "0xA2B1E0", Offset = "0xA2A5E0", VA = "0x10A2B1E0")]
		[FreeFunction]
		private static int RandomRangeInt(int min, int max)
		{
			return 0;
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x060004C9 RID: 1225 RVA: 0x00005028 File Offset: 0x00003228
		[Token(Token = "0x17000111")]
		public static float value
		{
			[Token(Token = "0x60004C9")]
			[Address(RVA = "0xA2B2D0", Offset = "0xA2A6D0", VA = "0x10A2B2D0")]
			[FreeFunction]
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x060004CA RID: 1226 RVA: 0x00005040 File Offset: 0x00003240
		[Token(Token = "0x17000112")]
		public static Vector3 insideUnitSphere
		{
			[Token(Token = "0x60004CA")]
			[Address(RVA = "0xA2B290", Offset = "0xA2A690", VA = "0x10A2B290")]
			[FreeFunction]
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x060004CB RID: 1227 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004CB")]
		[Address(RVA = "0xA2B260", Offset = "0xA2A660", VA = "0x10A2B260")]
		private static void get_insideUnitSphere_Injected(out Vector3 ret)
		{
		}
	}
}
