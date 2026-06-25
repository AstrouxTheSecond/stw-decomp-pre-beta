using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

namespace UnityEngine
{
	// Token: 0x0200007F RID: 127
	[Token(Token = "0x200007F")]
	public struct RenderTextureDescriptor
	{
		// Token: 0x170000BF RID: 191
		// (get) Token: 0x06000323 RID: 803 RVA: 0x00003798 File Offset: 0x00001998
		// (set) Token: 0x06000324 RID: 804 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000BF")]
		public int width
		{
			[Token(Token = "0x6000323")]
			[Address(RVA = "0x306660", Offset = "0x305A60", VA = "0x10306660")]
			[CompilerGenerated]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000324")]
			[Address(RVA = "0x306670", Offset = "0x305A70", VA = "0x10306670")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000325 RID: 805 RVA: 0x000037B0 File Offset: 0x000019B0
		// (set) Token: 0x06000326 RID: 806 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000C0")]
		public int height
		{
			[Token(Token = "0x6000325")]
			[Address(RVA = "0x31E5B0", Offset = "0x31D9B0", VA = "0x1031E5B0")]
			[CompilerGenerated]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000326")]
			[Address(RVA = "0x31E5F0", Offset = "0x31D9F0", VA = "0x1031E5F0")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000327 RID: 807 RVA: 0x000037C8 File Offset: 0x000019C8
		// (set) Token: 0x06000328 RID: 808 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000C1")]
		public int msaaSamples
		{
			[Token(Token = "0x6000327")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			[CompilerGenerated]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000328")]
			[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x06000329 RID: 809 RVA: 0x000037E0 File Offset: 0x000019E0
		// (set) Token: 0x0600032A RID: 810 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000C2")]
		public int volumeDepth
		{
			[Token(Token = "0x6000329")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			[CompilerGenerated]
			get
			{
				return 0;
			}
			[Token(Token = "0x600032A")]
			[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x170000C3 RID: 195
		// (set) Token: 0x0600032B RID: 811 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000C3")]
		public int mipCount
		{
			[Token(Token = "0x600032B")]
			[Address(RVA = "0x1AC4F0", Offset = "0x1AB8F0", VA = "0x101AC4F0")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x0600032C RID: 812 RVA: 0x000037F8 File Offset: 0x000019F8
		// (set) Token: 0x0600032D RID: 813 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000C4")]
		public GraphicsFormat graphicsFormat
		{
			[Token(Token = "0x600032C")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			get
			{
				return GraphicsFormat.None;
			}
			[Token(Token = "0x600032D")]
			[Address(RVA = "0xA2FB20", Offset = "0xA2EF20", VA = "0x10A2FB20")]
			set
			{
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x0600032E RID: 814 RVA: 0x00003810 File Offset: 0x00001A10
		// (set) Token: 0x0600032F RID: 815 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000C5")]
		public RenderTextureFormat colorFormat
		{
			[Token(Token = "0x600032E")]
			[Address(RVA = "0xA2F960", Offset = "0xA2ED60", VA = "0x10A2F960")]
			get
			{
				return RenderTextureFormat.ARGB32;
			}
			[Token(Token = "0x600032F")]
			[Address(RVA = "0xA2FA50", Offset = "0xA2EE50", VA = "0x10A2FA50")]
			set
			{
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000330 RID: 816 RVA: 0x00003828 File Offset: 0x00001A28
		// (set) Token: 0x06000331 RID: 817 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000C6")]
		public bool sRGB
		{
			[Token(Token = "0x6000330")]
			[Address(RVA = "0xA2FA00", Offset = "0xA2EE00", VA = "0x10A2FA00")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000331")]
			[Address(RVA = "0xA2FB60", Offset = "0xA2EF60", VA = "0x10A2FB60")]
			set
			{
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000332 RID: 818 RVA: 0x00003840 File Offset: 0x00001A40
		// (set) Token: 0x06000333 RID: 819 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000C7")]
		public int depthBufferBits
		{
			[Token(Token = "0x6000332")]
			[Address(RVA = "0xA2F980", Offset = "0xA2ED80", VA = "0x10A2F980")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000333")]
			[Address(RVA = "0xA2FAD0", Offset = "0xA2EED0", VA = "0x10A2FAD0")]
			set
			{
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x06000334 RID: 820 RVA: 0x00003858 File Offset: 0x00001A58
		// (set) Token: 0x06000335 RID: 821 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000C8")]
		public TextureDimension dimension
		{
			[Token(Token = "0x6000334")]
			[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270")]
			[CompilerGenerated]
			get
			{
				return TextureDimension.None;
			}
			[Token(Token = "0x6000335")]
			[Address(RVA = "0x1AC420", Offset = "0x1AB820", VA = "0x101AC420")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x06000336 RID: 822 RVA: 0x00003870 File Offset: 0x00001A70
		// (set) Token: 0x06000337 RID: 823 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000C9")]
		public ShadowSamplingMode shadowSamplingMode
		{
			[Token(Token = "0x6000336")]
			[Address(RVA = "0x1A90D0", Offset = "0x1A84D0", VA = "0x101A90D0")]
			[CompilerGenerated]
			get
			{
				return ShadowSamplingMode.CompareDepths;
			}
			[Token(Token = "0x6000337")]
			[Address(RVA = "0x1A9160", Offset = "0x1A8560", VA = "0x101A9160")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x06000338 RID: 824 RVA: 0x00003888 File Offset: 0x00001A88
		// (set) Token: 0x06000339 RID: 825 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000CA")]
		public VRTextureUsage vrUsage
		{
			[Token(Token = "0x6000338")]
			[Address(RVA = "0x1F0220", Offset = "0x1EF620", VA = "0x101F0220")]
			[CompilerGenerated]
			get
			{
				return VRTextureUsage.None;
			}
			[Token(Token = "0x6000339")]
			[Address(RVA = "0x2C1E10", Offset = "0x2C1210", VA = "0x102C1E10")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x0600033A RID: 826 RVA: 0x000038A0 File Offset: 0x00001AA0
		// (set) Token: 0x0600033B RID: 827 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000CB")]
		public RenderTextureMemoryless memoryless
		{
			[Token(Token = "0x600033A")]
			[Address(RVA = "0x1EC130", Offset = "0x1EB530", VA = "0x101EC130")]
			[CompilerGenerated]
			get
			{
				return RenderTextureMemoryless.None;
			}
			[Token(Token = "0x600033B")]
			[Address(RVA = "0x2799B0", Offset = "0x278DB0", VA = "0x102799B0")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x0600033C RID: 828 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600033C")]
		[Address(RVA = "0xA2F880", Offset = "0xA2EC80", VA = "0x10A2F880")]
		public RenderTextureDescriptor(int width, int height)
		{
		}

		// Token: 0x0600033D RID: 829 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600033D")]
		[Address(RVA = "0xA2F850", Offset = "0xA2EC50", VA = "0x10A2F850")]
		public RenderTextureDescriptor(int width, int height, RenderTextureFormat colorFormat, int depthBufferBits)
		{
		}

		// Token: 0x0600033E RID: 830 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600033E")]
		[Address(RVA = "0xA2F8F0", Offset = "0xA2ECF0", VA = "0x10A2F8F0")]
		public RenderTextureDescriptor(int width, int height, GraphicsFormat colorFormat, int depthBufferBits)
		{
		}

		// Token: 0x0600033F RID: 831 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600033F")]
		[Address(RVA = "0xA2F790", Offset = "0xA2EB90", VA = "0x10A2F790")]
		public RenderTextureDescriptor(int width, int height, GraphicsFormat colorFormat, int depthBufferBits, int mipCount)
		{
		}

		// Token: 0x06000340 RID: 832 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000340")]
		[Address(RVA = "0xA2F6E0", Offset = "0xA2EAE0", VA = "0x10A2F6E0")]
		private void SetOrClearRenderTextureCreationFlag(bool value, RenderTextureCreationFlags flag)
		{
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000341 RID: 833 RVA: 0x000038B8 File Offset: 0x00001AB8
		// (set) Token: 0x06000342 RID: 834 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000CC")]
		public bool useMipMap
		{
			[Token(Token = "0x6000341")]
			[Address(RVA = "0xA2FA20", Offset = "0xA2EE20", VA = "0x10A2FA20")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000342")]
			[Address(RVA = "0xA2FBE0", Offset = "0xA2EFE0", VA = "0x10A2FBE0")]
			set
			{
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000343 RID: 835 RVA: 0x000038D0 File Offset: 0x00001AD0
		// (set) Token: 0x06000344 RID: 836 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000CD")]
		public bool autoGenerateMips
		{
			[Token(Token = "0x6000343")]
			[Address(RVA = "0x393B40", Offset = "0x392F40", VA = "0x10393B40")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000344")]
			[Address(RVA = "0xA2FA30", Offset = "0xA2EE30", VA = "0x10A2FA30")]
			set
			{
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x06000345 RID: 837 RVA: 0x000038E8 File Offset: 0x00001AE8
		// (set) Token: 0x06000346 RID: 838 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000CE")]
		public bool enableRandomWrite
		{
			[Token(Token = "0x6000345")]
			[Address(RVA = "0xA2F9F0", Offset = "0xA2EDF0", VA = "0x10A2F9F0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000346")]
			[Address(RVA = "0xA2FB00", Offset = "0xA2EF00", VA = "0x10A2FB00")]
			set
			{
			}
		}

		// Token: 0x170000CF RID: 207
		// (set) Token: 0x06000347 RID: 839 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000CF")]
		internal bool createdFromScript
		{
			[Token(Token = "0x6000347")]
			[Address(RVA = "0xA2FAB0", Offset = "0xA2EEB0", VA = "0x10A2FAB0")]
			set
			{
			}
		}

		// Token: 0x170000D0 RID: 208
		// (set) Token: 0x06000348 RID: 840 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000D0")]
		public bool useDynamicScale
		{
			[Token(Token = "0x6000348")]
			[Address(RVA = "0xA2FBB0", Offset = "0xA2EFB0", VA = "0x10A2FBB0")]
			set
			{
			}
		}

		// Token: 0x06000349 RID: 841 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000349")]
		[Address(RVA = "0xA2F710", Offset = "0xA2EB10", VA = "0x10A2F710")]
		static RenderTextureDescriptor()
		{
		}

		// Token: 0x0400019B RID: 411
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400019B")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private int <width>k__BackingField;

		// Token: 0x0400019C RID: 412
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x400019C")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private int <height>k__BackingField;

		// Token: 0x0400019D RID: 413
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400019D")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private int <msaaSamples>k__BackingField;

		// Token: 0x0400019E RID: 414
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400019E")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private int <volumeDepth>k__BackingField;

		// Token: 0x0400019F RID: 415
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400019F")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private int <mipCount>k__BackingField;

		// Token: 0x040001A0 RID: 416
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40001A0")]
		private GraphicsFormat _graphicsFormat;

		// Token: 0x040001A1 RID: 417
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40001A1")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private GraphicsFormat <stencilFormat>k__BackingField;

		// Token: 0x040001A2 RID: 418
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40001A2")]
		private int _depthBufferBits;

		// Token: 0x040001A3 RID: 419
		[Token(Token = "0x40001A3")]
		private static int[] depthFormatBits;

		// Token: 0x040001A4 RID: 420
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40001A4")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private TextureDimension <dimension>k__BackingField;

		// Token: 0x040001A5 RID: 421
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40001A5")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private ShadowSamplingMode <shadowSamplingMode>k__BackingField;

		// Token: 0x040001A6 RID: 422
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40001A6")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private VRTextureUsage <vrUsage>k__BackingField;

		// Token: 0x040001A7 RID: 423
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40001A7")]
		private RenderTextureCreationFlags _flags;

		// Token: 0x040001A8 RID: 424
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40001A8")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private RenderTextureMemoryless <memoryless>k__BackingField;
	}
}
