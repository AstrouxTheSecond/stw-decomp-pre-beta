using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Internal;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200007E RID: 126
	[Token(Token = "0x200007E")]
	[UsedByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x2C10", Offset = "0x2010")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x2C10", Offset = "0x2010")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x2C10", Offset = "0x2010")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x2C10", Offset = "0x2010")]
	public class RenderTexture : Texture
	{
		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x060002E8 RID: 744 RVA: 0x00003618 File Offset: 0x00001818
		// (set) Token: 0x060002E9 RID: 745 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000B1")]
		public override int width
		{
			[Token(Token = "0x60002E8")]
			[Address(RVA = "0xA30EC0", Offset = "0xA302C0", VA = "0x10A30EC0", Slot = "4")]
			get
			{
				return 0;
			}
			[Token(Token = "0x60002E9")]
			[Address(RVA = "0xA31090", Offset = "0xA30490", VA = "0x10A31090", Slot = "5")]
			set
			{
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x060002EA RID: 746 RVA: 0x00003630 File Offset: 0x00001830
		// (set) Token: 0x060002EB RID: 747 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000B2")]
		public override int height
		{
			[Token(Token = "0x60002EA")]
			[Address(RVA = "0xA30E60", Offset = "0xA30260", VA = "0x10A30E60", Slot = "6")]
			get
			{
				return 0;
			}
			[Token(Token = "0x60002EB")]
			[Address(RVA = "0xA31030", Offset = "0xA30430", VA = "0x10A31030", Slot = "7")]
			set
			{
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x060002EC RID: 748 RVA: 0x00003648 File Offset: 0x00001848
		// (set) Token: 0x060002ED RID: 749 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000B3")]
		[NativeProperty]
		public GraphicsFormat graphicsFormat
		{
			[Token(Token = "0x60002EC")]
			[Address(RVA = "0xA30E30", Offset = "0xA30230", VA = "0x10A30E30")]
			get
			{
				return GraphicsFormat.None;
			}
			[Token(Token = "0x60002ED")]
			[Address(RVA = "0xA31000", Offset = "0xA30400", VA = "0x10A31000")]
			set
			{
			}
		}

		// Token: 0x170000B4 RID: 180
		// (set) Token: 0x060002EE RID: 750 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000B4")]
		[NativeProperty]
		public bool useMipMap
		{
			[Token(Token = "0x60002EE")]
			[Address(RVA = "0xA31060", Offset = "0xA30460", VA = "0x10A31060")]
			set
			{
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x060002EF RID: 751 RVA: 0x00003660 File Offset: 0x00001860
		[Token(Token = "0x170000B5")]
		[NativeProperty]
		public bool sRGB
		{
			[Token(Token = "0x60002EF")]
			[Address(RVA = "0xA30E90", Offset = "0xA30290", VA = "0x10A30E90")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x060002F0 RID: 752 RVA: 0x00003678 File Offset: 0x00001878
		[Token(Token = "0x170000B6")]
		public RenderTextureFormat format
		{
			[Token(Token = "0x60002F0")]
			[Address(RVA = "0xA30DF0", Offset = "0xA301F0", VA = "0x10A30DF0")]
			get
			{
				return RenderTextureFormat.ARGB32;
			}
		}

		// Token: 0x170000B7 RID: 183
		// (set) Token: 0x060002F1 RID: 753 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000B7")]
		public bool autoGenerateMips
		{
			[Token(Token = "0x60002F1")]
			[Address(RVA = "0xA30F20", Offset = "0xA30320", VA = "0x10A30F20")]
			set
			{
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x060002F2 RID: 754 RVA: 0x00003690 File Offset: 0x00001890
		// (set) Token: 0x060002F3 RID: 755 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000B8")]
		public int antiAliasing
		{
			[Token(Token = "0x60002F2")]
			[Address(RVA = "0xA30CA0", Offset = "0xA300A0", VA = "0x10A30CA0")]
			get
			{
				return 0;
			}
			[Token(Token = "0x60002F3")]
			[Address(RVA = "0xA30EF0", Offset = "0xA302F0", VA = "0x10A30EF0")]
			set
			{
			}
		}

		// Token: 0x170000B9 RID: 185
		// (set) Token: 0x060002F4 RID: 756 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000B9")]
		public bool isPowerOfTwo
		{
			[Token(Token = "0x60002F4")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
			set
			{
			}
		}

		// Token: 0x060002F5 RID: 757 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60002F5")]
		[Address(RVA = "0xA2FC90", Offset = "0xA2F090", VA = "0x10A2FC90")]
		[FreeFunction]
		private static RenderTexture GetActive()
		{
			return null;
		}

		// Token: 0x060002F6 RID: 758 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002F6")]
		[Address(RVA = "0xA302B0", Offset = "0xA2F6B0", VA = "0x10A302B0")]
		[FreeFunction]
		private static void SetActive(RenderTexture rt)
		{
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x060002F7 RID: 759 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x060002F8 RID: 760 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000BA")]
		public static RenderTexture active
		{
			[Token(Token = "0x60002F7")]
			[Address(RVA = "0xA2FC90", Offset = "0xA2F090", VA = "0x10A2FC90")]
			get
			{
				return null;
			}
			[Token(Token = "0x60002F8")]
			[Address(RVA = "0xA302B0", Offset = "0xA2F6B0", VA = "0x10A302B0")]
			set
			{
			}
		}

		// Token: 0x060002F9 RID: 761 RVA: 0x000036A8 File Offset: 0x000018A8
		[Token(Token = "0x60002F9")]
		[Address(RVA = "0xA2FCE0", Offset = "0xA2F0E0", VA = "0x10A2FCE0")]
		[FreeFunction]
		private RenderBuffer GetColorBuffer()
		{
			return default(RenderBuffer);
		}

		// Token: 0x060002FA RID: 762 RVA: 0x000036C0 File Offset: 0x000018C0
		[Token(Token = "0x60002FA")]
		[Address(RVA = "0xA2FE70", Offset = "0xA2F270", VA = "0x10A2FE70")]
		[FreeFunction]
		private RenderBuffer GetDepthBuffer()
		{
			return default(RenderBuffer);
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x060002FB RID: 763 RVA: 0x000036D8 File Offset: 0x000018D8
		[Token(Token = "0x170000BB")]
		public RenderBuffer colorBuffer
		{
			[Token(Token = "0x60002FB")]
			[Address(RVA = "0xA30CD0", Offset = "0xA300D0", VA = "0x10A30CD0")]
			get
			{
				return default(RenderBuffer);
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x060002FC RID: 764 RVA: 0x000036F0 File Offset: 0x000018F0
		[Token(Token = "0x170000BC")]
		public RenderBuffer depthBuffer
		{
			[Token(Token = "0x60002FC")]
			[Address(RVA = "0xA30D10", Offset = "0xA30110", VA = "0x10A30D10")]
			get
			{
				return default(RenderBuffer);
			}
		}

		// Token: 0x060002FD RID: 765 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002FD")]
		[Address(RVA = "0xA2FC60", Offset = "0xA2F060", VA = "0x10A2FC60")]
		public void DiscardContents(bool discardColor, bool discardDepth)
		{
		}

		// Token: 0x060002FE RID: 766 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002FE")]
		[Address(RVA = "0xA30220", Offset = "0xA2F620", VA = "0x10A30220")]
		public void MarkRestoreExpected()
		{
		}

		// Token: 0x060002FF RID: 767 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002FF")]
		[Address(RVA = "0xA2FC30", Offset = "0xA2F030", VA = "0x10A2FC30")]
		public void DiscardContents()
		{
		}

		// Token: 0x06000300 RID: 768 RVA: 0x00003708 File Offset: 0x00001908
		[Token(Token = "0x6000300")]
		[Address(RVA = "0xA2FC00", Offset = "0xA2F000", VA = "0x10A2FC00")]
		public bool Create()
		{
			return default(bool);
		}

		// Token: 0x06000301 RID: 769 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000301")]
		[Address(RVA = "0xA30280", Offset = "0xA2F680", VA = "0x10A30280")]
		public void Release()
		{
		}

		// Token: 0x06000302 RID: 770 RVA: 0x00003720 File Offset: 0x00001920
		[Token(Token = "0x6000302")]
		[Address(RVA = "0xA301F0", Offset = "0xA2F5F0", VA = "0x10A301F0")]
		public bool IsCreated()
		{
			return default(bool);
		}

		// Token: 0x06000303 RID: 771 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000303")]
		[Address(RVA = "0xA30340", Offset = "0xA2F740", VA = "0x10A30340")]
		internal void SetSRGBReadWrite(bool srgb)
		{
		}

		// Token: 0x06000304 RID: 772 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000304")]
		[Address(RVA = "0xA301C0", Offset = "0xA2F5C0", VA = "0x10A301C0")]
		[FreeFunction]
		private static void Internal_Create([Writable] RenderTexture rt)
		{
		}

		// Token: 0x06000305 RID: 773 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000305")]
		[Address(RVA = "0xA30310", Offset = "0xA2F710", VA = "0x10A30310")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x41A0", Offset = "0x35A0")]
		private void SetRenderTextureDescriptor(RenderTextureDescriptor desc)
		{
		}

		// Token: 0x06000306 RID: 774 RVA: 0x00003738 File Offset: 0x00001938
		[Token(Token = "0x6000306")]
		[Address(RVA = "0xA2FEE0", Offset = "0xA2F2E0", VA = "0x10A2FEE0")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x4280", Offset = "0x3680")]
		private RenderTextureDescriptor GetDescriptor()
		{
			return default(RenderTextureDescriptor);
		}

		// Token: 0x06000307 RID: 775 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000307")]
		[Address(RVA = "0xA30070", Offset = "0xA2F470", VA = "0x10A30070")]
		[FreeFunction]
		private static RenderTexture GetTemporary_Internal(RenderTextureDescriptor desc)
		{
			return null;
		}

		// Token: 0x06000308 RID: 776 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000308")]
		[Address(RVA = "0xA30250", Offset = "0xA2F650", VA = "0x10A30250")]
		[FreeFunction]
		public static void ReleaseTemporary(RenderTexture temp)
		{
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x06000309 RID: 777 RVA: 0x00003750 File Offset: 0x00001950
		// (set) Token: 0x0600030A RID: 778 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000BD")]
		public int depth
		{
			[Token(Token = "0x6000309")]
			[Address(RVA = "0xA30D50", Offset = "0xA30150", VA = "0x10A30D50")]
			[FreeFunction]
			get
			{
				return 0;
			}
			[Token(Token = "0x600030A")]
			[Address(RVA = "0xA30F50", Offset = "0xA30350", VA = "0x10A30F50")]
			[FreeFunction]
			set
			{
			}
		}

		// Token: 0x0600030B RID: 779 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600030B")]
		[Address(RVA = "0xA30C50", Offset = "0xA30050", VA = "0x10A30C50")]
		[RequiredByNativeCode]
		protected internal RenderTexture()
		{
		}

		// Token: 0x0600030C RID: 780 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600030C")]
		[Address(RVA = "0xA30B60", Offset = "0xA2FF60", VA = "0x10A30B60")]
		public RenderTexture(RenderTextureDescriptor desc)
		{
		}

		// Token: 0x0600030D RID: 781 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600030D")]
		[Address(RVA = "0xA30780", Offset = "0xA2FB80", VA = "0x10A30780")]
		public RenderTexture(RenderTexture textureToCopy)
		{
		}

		// Token: 0x0600030E RID: 782 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600030E")]
		[Address(RVA = "0xA30B10", Offset = "0xA2FF10", VA = "0x10A30B10")]
		public RenderTexture(int width, int height, int depth, DefaultFormat format)
		{
		}

		// Token: 0x0600030F RID: 783 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600030F")]
		[Address(RVA = "0xA30990", Offset = "0xA2FD90", VA = "0x10A30990")]
		public RenderTexture(int width, int height, int depth, GraphicsFormat format)
		{
		}

		// Token: 0x06000310 RID: 784 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000310")]
		[Address(RVA = "0xA30570", Offset = "0xA2F970", VA = "0x10A30570")]
		public RenderTexture(int width, int height, int depth, GraphicsFormat format, int mipCount)
		{
		}

		// Token: 0x06000311 RID: 785 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000311")]
		[Address(RVA = "0xA30750", Offset = "0xA2FB50", VA = "0x10A30750")]
		public RenderTexture(int width, int height, int depth, [Attribute(Name = "DefaultValueAttribute", RVA = "0x48E0", Offset = "0x3CE0")] RenderTextureFormat format, [Attribute(Name = "DefaultValueAttribute", RVA = "0x49A0", Offset = "0x3DA0")] RenderTextureReadWrite readWrite)
		{
		}

		// Token: 0x06000312 RID: 786 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000312")]
		[Address(RVA = "0xA30540", Offset = "0xA2F940", VA = "0x10A30540")]
		[ExcludeFromDocs]
		public RenderTexture(int width, int height, int depth, RenderTextureFormat format)
		{
		}

		// Token: 0x06000313 RID: 787 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000313")]
		[Address(RVA = "0xA30AE0", Offset = "0xA2FEE0", VA = "0x10A30AE0")]
		[ExcludeFromDocs]
		public RenderTexture(int width, int height, int depth)
		{
		}

		// Token: 0x06000314 RID: 788 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000314")]
		[Address(RVA = "0xA30B30", Offset = "0xA2FF30", VA = "0x10A30B30")]
		[ExcludeFromDocs]
		public RenderTexture(int width, int height, int depth, RenderTextureFormat format, int mipCount)
		{
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x06000315 RID: 789 RVA: 0x00003768 File Offset: 0x00001968
		// (set) Token: 0x06000316 RID: 790 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000BE")]
		public RenderTextureDescriptor descriptor
		{
			[Token(Token = "0x6000315")]
			[Address(RVA = "0xA30D80", Offset = "0xA30180", VA = "0x10A30D80")]
			get
			{
				return default(RenderTextureDescriptor);
			}
			[Token(Token = "0x6000316")]
			[Address(RVA = "0xA30F80", Offset = "0xA30380", VA = "0x10A30F80")]
			set
			{
			}
		}

		// Token: 0x06000317 RID: 791 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000317")]
		[Address(RVA = "0xA30370", Offset = "0xA2F770", VA = "0x10A30370")]
		private static void ValidateRenderTextureDesc(RenderTextureDescriptor desc)
		{
		}

		// Token: 0x06000318 RID: 792 RVA: 0x00003780 File Offset: 0x00001980
		[Token(Token = "0x6000318")]
		[Address(RVA = "0xA2FD20", Offset = "0xA2F120", VA = "0x10A2FD20")]
		internal static GraphicsFormat GetCompatibleFormat(RenderTextureFormat renderTextureFormat, RenderTextureReadWrite readWrite)
		{
			return GraphicsFormat.None;
		}

		// Token: 0x06000319 RID: 793 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000319")]
		[Address(RVA = "0xA30130", Offset = "0xA2F530", VA = "0x10A30130")]
		public static RenderTexture GetTemporary(RenderTextureDescriptor desc)
		{
			return null;
		}

		// Token: 0x0600031A RID: 794 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600031A")]
		[Address(RVA = "0xA2FF20", Offset = "0xA2F320", VA = "0x10A2FF20")]
		private static RenderTexture GetTemporaryImpl(int width, int height, int depthBuffer, GraphicsFormat format, int antiAliasing = 1, RenderTextureMemoryless memorylessMode = RenderTextureMemoryless.None, VRTextureUsage vrUsage = VRTextureUsage.None, bool useDynamicScale = false)
		{
			return null;
		}

		// Token: 0x0600031B RID: 795 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600031B")]
		[Address(RVA = "0xA300D0", Offset = "0xA2F4D0", VA = "0x10A300D0")]
		[ExcludeFromDocs]
		public static RenderTexture GetTemporary(int width, int height, int depthBuffer, RenderTextureFormat format, RenderTextureReadWrite readWrite)
		{
			return null;
		}

		// Token: 0x0600031C RID: 796 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600031C")]
		[Address(RVA = "0xA30100", Offset = "0xA2F500", VA = "0x10A30100")]
		[ExcludeFromDocs]
		public static RenderTexture GetTemporary(int width, int height, int depthBuffer, RenderTextureFormat format)
		{
			return null;
		}

		// Token: 0x0600031D RID: 797 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600031D")]
		[Address(RVA = "0xA300A0", Offset = "0xA2F4A0", VA = "0x10A300A0")]
		[ExcludeFromDocs]
		public static RenderTexture GetTemporary(int width, int height, int depthBuffer)
		{
			return null;
		}

		// Token: 0x0600031E RID: 798 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600031E")]
		[Address(RVA = "0xA2FCB0", Offset = "0xA2F0B0", VA = "0x10A2FCB0")]
		private void GetColorBuffer_Injected(out RenderBuffer ret)
		{
		}

		// Token: 0x0600031F RID: 799 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600031F")]
		[Address(RVA = "0xA2FE40", Offset = "0xA2F240", VA = "0x10A2FE40")]
		private void GetDepthBuffer_Injected(out RenderBuffer ret)
		{
		}

		// Token: 0x06000320 RID: 800 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000320")]
		[Address(RVA = "0xA302E0", Offset = "0xA2F6E0", VA = "0x10A302E0")]
		private void SetRenderTextureDescriptor_Injected(ref RenderTextureDescriptor desc)
		{
		}

		// Token: 0x06000321 RID: 801 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000321")]
		[Address(RVA = "0xA2FEB0", Offset = "0xA2F2B0", VA = "0x10A2FEB0")]
		private void GetDescriptor_Injected(out RenderTextureDescriptor ret)
		{
		}

		// Token: 0x06000322 RID: 802 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000322")]
		[Address(RVA = "0xA30040", Offset = "0xA2F440", VA = "0x10A30040")]
		private static RenderTexture GetTemporary_Internal_Injected(ref RenderTextureDescriptor desc)
		{
			return null;
		}
	}
}
