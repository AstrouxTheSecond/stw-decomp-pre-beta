using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x02000048 RID: 72
	[Token(Token = "0x2000048")]
	[Attribute(Name = "StaticAccessorAttribute", RVA = "0x49D50", Offset = "0x49150")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x49D50", Offset = "0x49150")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x49D50", Offset = "0x49150")]
	public sealed class Screen
	{
		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000177 RID: 375 RVA: 0x00002D60 File Offset: 0x00000F60
		[Token(Token = "0x1700005E")]
		public static int width
		{
			[Token(Token = "0x6000177")]
			[Address(RVA = "0xCA2EE0", Offset = "0xCA22E0", VA = "0x10CA2EE0")]
			[NativeMethod]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000178 RID: 376 RVA: 0x00002D78 File Offset: 0x00000F78
		[Token(Token = "0x1700005F")]
		public static int height
		{
			[Token(Token = "0x6000178")]
			[Address(RVA = "0xCA2EA0", Offset = "0xCA22A0", VA = "0x10CA2EA0")]
			[NativeMethod]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000179 RID: 377 RVA: 0x00002D90 File Offset: 0x00000F90
		[Token(Token = "0x17000060")]
		public static float dpi
		{
			[Token(Token = "0x6000179")]
			[Address(RVA = "0xCA2E30", Offset = "0xCA2230", VA = "0x10CA2E30")]
			[Attribute(Name = "NativeNameAttribute", RVA = "0x4A080", Offset = "0x49480")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x0600017A RID: 378 RVA: 0x00002DA8 File Offset: 0x00000FA8
		[Token(Token = "0x17000061")]
		public static Resolution currentResolution
		{
			[Token(Token = "0x600017A")]
			[Address(RVA = "0xCA2DF0", Offset = "0xCA21F0", VA = "0x10CA2DF0")]
			get
			{
				return default(Resolution);
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x0600017B RID: 379 RVA: 0x00002DC0 File Offset: 0x00000FC0
		[Token(Token = "0x17000062")]
		public static bool fullScreen
		{
			[Token(Token = "0x600017B")]
			[Address(RVA = "0xCA2E80", Offset = "0xCA2280", VA = "0x10CA2E80")]
			[Attribute(Name = "NativeNameAttribute", RVA = "0x4A170", Offset = "0x49570")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x0600017C RID: 380 RVA: 0x00002DD8 File Offset: 0x00000FD8
		// (set) Token: 0x0600017D RID: 381 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000063")]
		public static FullScreenMode fullScreenMode
		{
			[Token(Token = "0x600017C")]
			[Address(RVA = "0xCA2E60", Offset = "0xCA2260", VA = "0x10CA2E60")]
			[Attribute(Name = "NativeNameAttribute", RVA = "0x4A1D0", Offset = "0x495D0")]
			get
			{
				return FullScreenMode.ExclusiveFullScreen;
			}
			[Token(Token = "0x600017D")]
			[Address(RVA = "0xCA2F00", Offset = "0xCA2300", VA = "0x10CA2F00")]
			[Attribute(Name = "NativeNameAttribute", RVA = "0x4A250", Offset = "0x49650")]
			set
			{
			}
		}

		// Token: 0x0600017E RID: 382 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600017E")]
		[Address(RVA = "0xCA2D00", Offset = "0xCA2100", VA = "0x10CA2D00")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x4A2B0", Offset = "0x496B0")]
		public static void SetResolution(int width, int height, FullScreenMode fullscreenMode, [Attribute(Name = "DefaultValueAttribute", RVA = "0x1E140", Offset = "0x1D540")] int preferredRefreshRate)
		{
		}

		// Token: 0x0600017F RID: 383 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600017F")]
		[Address(RVA = "0xCA2D40", Offset = "0xCA2140", VA = "0x10CA2D40")]
		public static void SetResolution(int width, int height, bool fullscreen, [Attribute(Name = "DefaultValueAttribute", RVA = "0x1E140", Offset = "0x1D540")] int preferredRefreshRate)
		{
		}

		// Token: 0x06000180 RID: 384 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000180")]
		[Address(RVA = "0xCA2D80", Offset = "0xCA2180", VA = "0x10CA2D80")]
		public static void SetResolution(int width, int height, bool fullscreen)
		{
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000181 RID: 385 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000064")]
		public static Resolution[] resolutions
		{
			[Token(Token = "0x6000181")]
			[Address(RVA = "0xCA2EC0", Offset = "0xCA22C0", VA = "0x10CA2EC0")]
			[FreeFunction]
			get
			{
				return null;
			}
		}

		// Token: 0x06000182 RID: 386 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000182")]
		[Address(RVA = "0xCA2DC0", Offset = "0xCA21C0", VA = "0x10CA2DC0")]
		private static void get_currentResolution_Injected(out Resolution ret)
		{
		}
	}
}
