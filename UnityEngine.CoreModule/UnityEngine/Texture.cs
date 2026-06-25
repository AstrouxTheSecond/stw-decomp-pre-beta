using System;
using Cpp2IlInjected;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000078 RID: 120
	[Token(Token = "0x2000078")]
	[UsedByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x54040", Offset = "0x53440")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x54040", Offset = "0x53440")]
	public class Texture : Object
	{
		// Token: 0x0600028B RID: 651 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600028B")]
		[Address(RVA = "0xCA7440", Offset = "0xCA6840", VA = "0x10CA7440")]
		protected Texture()
		{
		}

		// Token: 0x0600028C RID: 652 RVA: 0x00003360 File Offset: 0x00001560
		[Token(Token = "0x600028C")]
		[Address(RVA = "0xCA7090", Offset = "0xCA6490", VA = "0x10CA7090")]
		private int GetDataWidth()
		{
			return 0;
		}

		// Token: 0x0600028D RID: 653 RVA: 0x00003378 File Offset: 0x00001578
		[Token(Token = "0x600028D")]
		[Address(RVA = "0xCA7060", Offset = "0xCA6460", VA = "0x10CA7060")]
		private int GetDataHeight()
		{
			return 0;
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x0600028E RID: 654 RVA: 0x00003390 File Offset: 0x00001590
		// (set) Token: 0x0600028F RID: 655 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000A2")]
		public virtual int width
		{
			[Token(Token = "0x600028E")]
			[Address(RVA = "0xCA7090", Offset = "0xCA6490", VA = "0x10CA7090", Slot = "4")]
			get
			{
				return 0;
			}
			[Token(Token = "0x600028F")]
			[Address(RVA = "0xCA7640", Offset = "0xCA6A40", VA = "0x10CA7640", Slot = "5")]
			set
			{
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000290 RID: 656 RVA: 0x000033A8 File Offset: 0x000015A8
		// (set) Token: 0x06000291 RID: 657 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000A3")]
		public virtual int height
		{
			[Token(Token = "0x6000290")]
			[Address(RVA = "0xCA7060", Offset = "0xCA6460", VA = "0x10CA7060", Slot = "6")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000291")]
			[Address(RVA = "0xCA75F0", Offset = "0xCA69F0", VA = "0x10CA75F0", Slot = "7")]
			set
			{
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x06000292 RID: 658 RVA: 0x000033C0 File Offset: 0x000015C0
		[Token(Token = "0x170000A4")]
		public virtual bool isReadable
		{
			[Token(Token = "0x6000292")]
			[Address(RVA = "0xCA74C0", Offset = "0xCA68C0", VA = "0x10CA74C0", Slot = "8")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000293 RID: 659 RVA: 0x000033D8 File Offset: 0x000015D8
		// (set) Token: 0x06000294 RID: 660 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000A5")]
		public TextureWrapMode wrapMode
		{
			[Token(Token = "0x6000293")]
			[Address(RVA = "0xCA7560", Offset = "0xCA6960", VA = "0x10CA7560")]
			[Attribute(Name = "NativeNameAttribute", RVA = "0x540A0", Offset = "0x534A0")]
			get
			{
				return TextureWrapMode.Repeat;
			}
			[Token(Token = "0x6000294")]
			[Address(RVA = "0xCA7690", Offset = "0xCA6A90", VA = "0x10CA7690")]
			set
			{
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000295 RID: 661 RVA: 0x000033F0 File Offset: 0x000015F0
		// (set) Token: 0x06000296 RID: 662 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000A6")]
		public FilterMode filterMode
		{
			[Token(Token = "0x6000295")]
			[Address(RVA = "0xCA7490", Offset = "0xCA6890", VA = "0x10CA7490")]
			get
			{
				return FilterMode.Point;
			}
			[Token(Token = "0x6000296")]
			[Address(RVA = "0xCA75C0", Offset = "0xCA69C0", VA = "0x10CA75C0")]
			set
			{
			}
		}

		// Token: 0x170000A7 RID: 167
		// (set) Token: 0x06000297 RID: 663 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000A7")]
		public int anisoLevel
		{
			[Token(Token = "0x6000297")]
			[Address(RVA = "0xCA7590", Offset = "0xCA6990", VA = "0x10CA7590")]
			set
			{
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x06000298 RID: 664 RVA: 0x00003408 File Offset: 0x00001608
		[Token(Token = "0x170000A8")]
		public Vector2 texelSize
		{
			[Token(Token = "0x6000298")]
			[Address(RVA = "0xCA7520", Offset = "0xCA6920", VA = "0x10CA7520")]
			[Attribute(Name = "NativeNameAttribute", RVA = "0x540D0", Offset = "0x534D0")]
			get
			{
				return default(Vector2);
			}
		}

		// Token: 0x06000299 RID: 665 RVA: 0x00003420 File Offset: 0x00001620
		[Token(Token = "0x6000299")]
		[Address(RVA = "0xCA70C0", Offset = "0xCA64C0", VA = "0x10CA70C0")]
		internal bool ValidateFormat(TextureFormat format)
		{
			return default(bool);
		}

		// Token: 0x0600029A RID: 666 RVA: 0x00003438 File Offset: 0x00001638
		[Token(Token = "0x600029A")]
		[Address(RVA = "0xCA72F0", Offset = "0xCA66F0", VA = "0x10CA72F0")]
		internal bool ValidateFormat(GraphicsFormat format, FormatUsage usage)
		{
			return default(bool);
		}

		// Token: 0x0600029B RID: 667 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600029B")]
		[Address(RVA = "0xCA6FB0", Offset = "0xCA63B0", VA = "0x10CA6FB0")]
		internal UnityException CreateNonReadableException(Texture t)
		{
			return null;
		}

		// Token: 0x0600029C RID: 668 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600029C")]
		[Address(RVA = "0xCA7410", Offset = "0xCA6810", VA = "0x10CA7410")]
		static Texture()
		{
		}

		// Token: 0x0600029D RID: 669 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600029D")]
		[Address(RVA = "0xCA74F0", Offset = "0xCA68F0", VA = "0x10CA74F0")]
		private void get_texelSize_Injected(out Vector2 ret)
		{
		}

		// Token: 0x0400019A RID: 410
		[Token(Token = "0x400019A")]
		public static readonly int GenerateAllMips;
	}
}
