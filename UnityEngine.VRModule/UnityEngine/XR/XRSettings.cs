using System;
using Cpp2IlInjected;

namespace UnityEngine.XR
{
	// Token: 0x02000002 RID: 2
	[Token(Token = "0x2000002")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x40660", Offset = "0x3FA60")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x40660", Offset = "0x3FA60")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x40660", Offset = "0x3FA60")]
	[Attribute(Name = "NativeConditionalAttribute", RVA = "0x40660", Offset = "0x3FA60")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x40660", Offset = "0x3FA60")]
	public static class XRSettings
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000001")]
		public static bool enabled
		{
			[Token(Token = "0x6000001")]
			[Address(RVA = "0x1071C80", Offset = "0x1071080", VA = "0x11071C80")]
			[Attribute(Name = "StaticAccessorAttribute", RVA = "0x408C0", Offset = "0x3FCC0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000002 RID: 2 RVA: 0x00002068 File Offset: 0x00000268
		[Token(Token = "0x17000002")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x409C0", Offset = "0x3FDC0")]
		[Attribute(Name = "StaticAccessorAttribute", RVA = "0x409C0", Offset = "0x3FDC0")]
		public static float eyeTextureResolutionScale
		{
			[Token(Token = "0x6000002")]
			[Address(RVA = "0x1071D30", Offset = "0x1071130", VA = "0x11071D30")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000003 RID: 3 RVA: 0x00002080 File Offset: 0x00000280
		[Token(Token = "0x17000003")]
		[Attribute(Name = "StaticAccessorAttribute", RVA = "0x408C0", Offset = "0x3FCC0")]
		public static int eyeTextureWidth
		{
			[Token(Token = "0x6000003")]
			[Address(RVA = "0x1071D60", Offset = "0x1071160", VA = "0x11071D60")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000004 RID: 4 RVA: 0x00002098 File Offset: 0x00000298
		[Token(Token = "0x17000004")]
		[Attribute(Name = "StaticAccessorAttribute", RVA = "0x408C0", Offset = "0x3FCC0")]
		public static int eyeTextureHeight
		{
			[Token(Token = "0x6000004")]
			[Address(RVA = "0x1071D10", Offset = "0x1071110", VA = "0x11071D10")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000005 RID: 5 RVA: 0x000020B0 File Offset: 0x000002B0
		[Token(Token = "0x17000005")]
		[Attribute(Name = "StaticAccessorAttribute", RVA = "0x40BA0", Offset = "0x3FFA0")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x40BA0", Offset = "0x3FFA0")]
		public static RenderTextureDescriptor eyeTextureDesc
		{
			[Token(Token = "0x6000005")]
			[Address(RVA = "0x1071CD0", Offset = "0x10710D0", VA = "0x11071CD0")]
			get
			{
				return default(RenderTextureDescriptor);
			}
		}

		// Token: 0x06000006 RID: 6 RVA: 0x000020C6 File Offset: 0x000002C6
		[Token(Token = "0x6000006")]
		[Address(RVA = "0x1071CA0", Offset = "0x10710A0", VA = "0x11071CA0")]
		private static void get_eyeTextureDesc_Injected(out RenderTextureDescriptor ret)
		{
		}
	}
}
