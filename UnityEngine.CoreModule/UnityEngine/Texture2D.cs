using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000079 RID: 121
	[Token(Token = "0x2000079")]
	[UsedByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x54240", Offset = "0x53640")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x54240", Offset = "0x53640")]
	public sealed class Texture2D : Texture
	{
		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x0600029E RID: 670 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170000A9")]
		[Attribute(Name = "StaticAccessorAttribute", RVA = "0x550B0", Offset = "0x544B0")]
		public static Texture2D whiteTexture
		{
			[Token(Token = "0x600029E")]
			[Address(RVA = "0xCA6980", Offset = "0xCA5D80", VA = "0x10CA6980")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x0600029F RID: 671 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170000AA")]
		[Attribute(Name = "StaticAccessorAttribute", RVA = "0x550B0", Offset = "0x544B0")]
		public static Texture2D blackTexture
		{
			[Token(Token = "0x600029F")]
			[Address(RVA = "0xCA6930", Offset = "0xCA5D30", VA = "0x10CA6930")]
			get
			{
				return null;
			}
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x00003450 File Offset: 0x00001650
		[Token(Token = "0x60002A0")]
		[Address(RVA = "0xCA6030", Offset = "0xCA5430", VA = "0x10CA6030")]
		[FreeFunction]
		private static bool Internal_CreateImpl([Writable] Texture2D mono, int w, int h, int mipCount, GraphicsFormat format, TextureCreationFlags flags, IntPtr nativeTex)
		{
			return default(bool);
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002A1")]
		[Address(RVA = "0xCA6070", Offset = "0xCA5470", VA = "0x10CA6070")]
		private static void Internal_Create([Writable] Texture2D mono, int w, int h, int mipCount, GraphicsFormat format, TextureCreationFlags flags, IntPtr nativeTex)
		{
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x060002A2 RID: 674 RVA: 0x00003468 File Offset: 0x00001668
		[Token(Token = "0x170000AB")]
		public override bool isReadable
		{
			[Token(Token = "0x60002A2")]
			[Address(RVA = "0xCA6950", Offset = "0xCA5D50", VA = "0x10CA6950", Slot = "8")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002A3")]
		[Address(RVA = "0xCA5C00", Offset = "0xCA5000", VA = "0x10CA5C00")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x54440", Offset = "0x53840")]
		private void ApplyImpl(bool updateMipmaps, bool makeNoLongerReadable)
		{
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x00003480 File Offset: 0x00001680
		[Token(Token = "0x60002A4")]
		[Address(RVA = "0xCA6220", Offset = "0xCA5620", VA = "0x10CA6220")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x54610", Offset = "0x53A10")]
		private bool ResizeImpl(int width, int height)
		{
			return default(bool);
		}

		// Token: 0x060002A5 RID: 677 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002A5")]
		[Address(RVA = "0xCA6410", Offset = "0xCA5810", VA = "0x10CA6410")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x54640", Offset = "0x53A40")]
		private void SetPixelImpl(int image, int x, int y, Color color)
		{
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x00003498 File Offset: 0x00001698
		[Token(Token = "0x60002A6")]
		[Address(RVA = "0xCA5EE0", Offset = "0xCA52E0", VA = "0x10CA5EE0")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x54700", Offset = "0x53B00")]
		private Color GetPixelImpl(int image, int x, int y)
		{
			return default(Color);
		}

		// Token: 0x060002A7 RID: 679 RVA: 0x000034B0 File Offset: 0x000016B0
		[Token(Token = "0x60002A7")]
		[Address(RVA = "0xCA5D80", Offset = "0xCA5180", VA = "0x10CA5D80")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x54790", Offset = "0x53B90")]
		private Color GetPixelBilinearImpl(int image, float u, float v)
		{
			return default(Color);
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x000034C8 File Offset: 0x000016C8
		[Token(Token = "0x60002A8")]
		[Address(RVA = "0xCA6250", Offset = "0xCA5650", VA = "0x10CA6250")]
		[FreeFunction]
		private bool ResizeWithFormatImpl(int width, int height, TextureFormat format, bool hasMipMap)
		{
			return default(bool);
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002A9")]
		[Address(RVA = "0xCA6140", Offset = "0xCA5540", VA = "0x10CA6140")]
		[FreeFunction]
		private void ReadPixelsImpl(Rect source, int destX, int destY, bool recalculateMipMaps)
		{
		}

		// Token: 0x060002AA RID: 682 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002AA")]
		[Address(RVA = "0xCA6520", Offset = "0xCA5920", VA = "0x10CA6520")]
		[FreeFunction]
		private void SetPixelsImpl(int x, int y, int w, int h, Color[] pixel, int miplevel, int frame)
		{
		}

		// Token: 0x060002AB RID: 683 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002AB")]
		[Address(RVA = "0xCA63A0", Offset = "0xCA57A0", VA = "0x10CA63A0")]
		[FreeFunction]
		private void SetAllPixels32(Color32[] colors, int miplevel)
		{
		}

		// Token: 0x060002AC RID: 684 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60002AC")]
		[Address(RVA = "0xCA6000", Offset = "0xCA5400", VA = "0x10CA6000")]
		[FreeFunction]
		public Color32[] GetPixels32(int miplevel)
		{
			return null;
		}

		// Token: 0x060002AD RID: 685 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60002AD")]
		[Address(RVA = "0xCA5FD0", Offset = "0xCA53D0", VA = "0x10CA5FD0")]
		public Color32[] GetPixels32()
		{
			return null;
		}

		// Token: 0x060002AE RID: 686 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002AE")]
		[Address(RVA = "0xCA67E0", Offset = "0xCA5BE0", VA = "0x10CA67E0")]
		internal Texture2D(int width, int height, TextureFormat textureFormat, int mipCount, bool linear, IntPtr nativeTex)
		{
		}

		// Token: 0x060002AF RID: 687 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002AF")]
		[Address(RVA = "0xCA66B0", Offset = "0xCA5AB0", VA = "0x10CA66B0")]
		public Texture2D(int width, int height, [Attribute(Name = "DefaultValueAttribute", RVA = "0x54D50", Offset = "0x54150")] TextureFormat textureFormat, [Attribute(Name = "DefaultValueAttribute", RVA = "0x2560", Offset = "0x1960")] bool mipChain, [Attribute(Name = "DefaultValueAttribute", RVA = "0x6C80", Offset = "0x6080")] bool linear)
		{
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002B0")]
		[Address(RVA = "0xCA6780", Offset = "0xCA5B80", VA = "0x10CA6780")]
		public Texture2D(int width, int height, TextureFormat textureFormat, bool mipChain)
		{
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002B1")]
		[Address(RVA = "0xCA6710", Offset = "0xCA5B10", VA = "0x10CA6710")]
		public Texture2D(int width, int height)
		{
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002B2")]
		[Address(RVA = "0xCA6450", Offset = "0xCA5850", VA = "0x10CA6450")]
		public void SetPixel(int x, int y, Color color)
		{
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002B3")]
		[Address(RVA = "0xCA6560", Offset = "0xCA5960", VA = "0x10CA6560")]
		public void SetPixels(int x, int y, int blockWidth, int blockHeight, Color[] colors, [Attribute(Name = "DefaultValueAttribute", RVA = "0x1E140", Offset = "0x1D540")] int miplevel)
		{
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002B4")]
		[Address(RVA = "0xCA6640", Offset = "0xCA5A40", VA = "0x10CA6640")]
		public void SetPixels(Color[] colors, [Attribute(Name = "DefaultValueAttribute", RVA = "0x1E140", Offset = "0x1D540")] int miplevel)
		{
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002B5")]
		[Address(RVA = "0xCA65F0", Offset = "0xCA59F0", VA = "0x10CA65F0")]
		public void SetPixels(Color[] colors)
		{
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x000034E0 File Offset: 0x000016E0
		[Token(Token = "0x60002B6")]
		[Address(RVA = "0xCA5F20", Offset = "0xCA5320", VA = "0x10CA5F20")]
		public Color GetPixel(int x, int y)
		{
			return default(Color);
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x000034F8 File Offset: 0x000016F8
		[Token(Token = "0x60002B7")]
		[Address(RVA = "0xCA5DE0", Offset = "0xCA51E0", VA = "0x10CA5DE0")]
		public Color GetPixelBilinear(float u, float v)
		{
			return default(Color);
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002B8")]
		[Address(RVA = "0xCA5CB0", Offset = "0xCA50B0", VA = "0x10CA5CB0")]
		public void Apply([Attribute(Name = "DefaultValueAttribute", RVA = "0x2560", Offset = "0x1960")] bool updateMipmaps, [Attribute(Name = "DefaultValueAttribute", RVA = "0x6C80", Offset = "0x6080")] bool makeNoLongerReadable)
		{
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002B9")]
		[Address(RVA = "0xCA5C30", Offset = "0xCA5030", VA = "0x10CA5C30")]
		public void Apply()
		{
		}

		// Token: 0x060002BA RID: 698 RVA: 0x00003510 File Offset: 0x00001710
		[Token(Token = "0x60002BA")]
		[Address(RVA = "0xCA6320", Offset = "0xCA5720", VA = "0x10CA6320")]
		public bool Resize(int width, int height)
		{
			return default(bool);
		}

		// Token: 0x060002BB RID: 699 RVA: 0x00003528 File Offset: 0x00001728
		[Token(Token = "0x60002BB")]
		[Address(RVA = "0xCA6290", Offset = "0xCA5690", VA = "0x10CA6290")]
		public bool Resize(int width, int height, TextureFormat format, bool hasMipMap)
		{
			return default(bool);
		}

		// Token: 0x060002BC RID: 700 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002BC")]
		[Address(RVA = "0xCA6180", Offset = "0xCA5580", VA = "0x10CA6180")]
		public void ReadPixels(Rect source, int destX, int destY, [Attribute(Name = "DefaultValueAttribute", RVA = "0x2560", Offset = "0x1960")] bool recalculateMipMaps)
		{
		}

		// Token: 0x060002BD RID: 701 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002BD")]
		[Address(RVA = "0xCA63A0", Offset = "0xCA57A0", VA = "0x10CA63A0")]
		public void SetPixels32(Color32[] colors, int miplevel)
		{
		}

		// Token: 0x060002BE RID: 702 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002BE")]
		[Address(RVA = "0xCA64F0", Offset = "0xCA58F0", VA = "0x10CA64F0")]
		public void SetPixels32(Color32[] colors)
		{
		}

		// Token: 0x060002BF RID: 703 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002BF")]
		[Address(RVA = "0xCA63D0", Offset = "0xCA57D0", VA = "0x10CA63D0")]
		private void SetPixelImpl_Injected(int image, int x, int y, ref Color color)
		{
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002C0")]
		[Address(RVA = "0xCA5EA0", Offset = "0xCA52A0", VA = "0x10CA5EA0")]
		private void GetPixelImpl_Injected(int image, int x, int y, out Color ret)
		{
		}

		// Token: 0x060002C1 RID: 705 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002C1")]
		[Address(RVA = "0xCA5D30", Offset = "0xCA5130", VA = "0x10CA5D30")]
		private void GetPixelBilinearImpl_Injected(int image, float u, float v, out Color ret)
		{
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002C2")]
		[Address(RVA = "0xCA6100", Offset = "0xCA5500", VA = "0x10CA6100")]
		private void ReadPixelsImpl_Injected(ref Rect source, int destX, int destY, bool recalculateMipMaps)
		{
		}
	}
}
