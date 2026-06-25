using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200004D RID: 77
	[Token(Token = "0x200004D")]
	[UsedByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x4C8B0", Offset = "0x4BCB0")]
	[StructLayout(0)]
	public sealed class LightmapData
	{
		// Token: 0x17000067 RID: 103
		// (set) Token: 0x0600019F RID: 415 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000067")]
		public Texture2D lightmapColor
		{
			[Token(Token = "0x600019F")]
			[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
			set
			{
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060001A0 RID: 416 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x060001A1 RID: 417 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000068")]
		public Texture2D lightmapDir
		{
			[Token(Token = "0x60001A0")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
			[Token(Token = "0x60001A1")]
			[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
			set
			{
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060001A2 RID: 418 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x060001A3 RID: 419 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000069")]
		public Texture2D shadowMask
		{
			[Token(Token = "0x60001A2")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return null;
			}
			[Token(Token = "0x60001A3")]
			[Address(RVA = "0x1AC4F0", Offset = "0x1AB8F0", VA = "0x101AC4F0")]
			set
			{
			}
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001A4")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public LightmapData()
		{
		}

		// Token: 0x040000A7 RID: 167
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000A7")]
		internal Texture2D m_Light;

		// Token: 0x040000A8 RID: 168
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40000A8")]
		internal Texture2D m_Dir;

		// Token: 0x040000A9 RID: 169
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000A9")]
		internal Texture2D m_ShadowMask;
	}
}
