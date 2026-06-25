using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine.U2D
{
	// Token: 0x020000F6 RID: 246
	[Token(Token = "0x20000F6")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x211E0", Offset = "0x205E0")]
	[Attribute(Name = "StaticAccessorAttribute", RVA = "0x211E0", Offset = "0x205E0")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x211E0", Offset = "0x205E0")]
	public class SpriteAtlasManager
	{
		// Token: 0x060006D6 RID: 1750 RVA: 0x00005F10 File Offset: 0x00004110
		[Token(Token = "0x60006D6")]
		[Address(RVA = "0xCA3590", Offset = "0xCA2990", VA = "0x10CA3590")]
		[RequiredByNativeCode]
		private static bool RequestAtlas(string tag)
		{
			return default(bool);
		}

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x060006D7 RID: 1751 RVA: 0x00002050 File Offset: 0x00000250
		// (remove) Token: 0x060006D8 RID: 1752 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x14000003")]
		public static event Action<SpriteAtlas> atlasRegistered
		{
			[Token(Token = "0x60006D7")]
			[Address(RVA = "0xCA3690", Offset = "0xCA2A90", VA = "0x10CA3690")]
			[CompilerGenerated]
			add
			{
			}
			[Token(Token = "0x60006D8")]
			[Address(RVA = "0xCA3750", Offset = "0xCA2B50", VA = "0x10CA3750")]
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x060006D9 RID: 1753 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006D9")]
		[Address(RVA = "0xCA34F0", Offset = "0xCA28F0", VA = "0x10CA34F0")]
		[RequiredByNativeCode]
		private static void PostRegisteredAtlas(SpriteAtlas spriteAtlas)
		{
		}

		// Token: 0x060006DA RID: 1754 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006DA")]
		[Address(RVA = "0xCA3560", Offset = "0xCA2960", VA = "0x10CA3560")]
		internal static void Register(SpriteAtlas spriteAtlas)
		{
		}

		// Token: 0x060006DB RID: 1755 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60006DB")]
		[Address(RVA = "0xCA3650", Offset = "0xCA2A50", VA = "0x10CA3650")]
		static SpriteAtlasManager()
		{
		}

		// Token: 0x040003EA RID: 1002
		[Token(Token = "0x40003EA")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private static Action<string, Action<SpriteAtlas>> atlasRequested;

		// Token: 0x040003EB RID: 1003
		[Token(Token = "0x40003EB")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private static Action<SpriteAtlas> atlasRegistered;
	}
}
