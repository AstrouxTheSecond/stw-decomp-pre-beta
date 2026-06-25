using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200000C RID: 12
	[Token(Token = "0x200000C")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x4A3A0", Offset = "0x497A0")]
	[Attribute(Name = "NativeClassAttribute", RVA = "0x4A3A0", Offset = "0x497A0")]
	[Attribute(Name = "StaticAccessorAttribute", RVA = "0x4A3A0", Offset = "0x497A0")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x4A3A0", Offset = "0x497A0")]
	public sealed class Font : Object
	{
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000024 RID: 36 RVA: 0x00002096 File Offset: 0x00000296
		// (remove) Token: 0x06000025 RID: 37 RVA: 0x00002096 File Offset: 0x00000296
		[Token(Token = "0x14000001")]
		public static event Action<Font> textureRebuilt
		{
			[Token(Token = "0x6000024")]
			[Address(RVA = "0x1067EB0", Offset = "0x10672B0", VA = "0x11067EB0")]
			[CompilerGenerated]
			add
			{
			}
			[Token(Token = "0x6000025")]
			[Address(RVA = "0x1067FD0", Offset = "0x10673D0", VA = "0x11067FD0")]
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000026 RID: 38 RVA: 0x00002156 File Offset: 0x00000356
		[Token(Token = "0x17000008")]
		public Material material
		{
			[Token(Token = "0x6000026")]
			[Address(RVA = "0x1067F90", Offset = "0x1067390", VA = "0x11067F90")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000027 RID: 39 RVA: 0x00002204 File Offset: 0x00000404
		[Token(Token = "0x17000009")]
		public bool dynamic
		{
			[Token(Token = "0x6000027")]
			[Address(RVA = "0x1067F30", Offset = "0x1067330", VA = "0x11067F30")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000028 RID: 40 RVA: 0x0000221C File Offset: 0x0000041C
		[Token(Token = "0x1700000A")]
		public int fontSize
		{
			[Token(Token = "0x6000028")]
			[Address(RVA = "0x1067F60", Offset = "0x1067360", VA = "0x11067F60")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002096 File Offset: 0x00000296
		[Token(Token = "0x6000029")]
		[Address(RVA = "0x1067E40", Offset = "0x1067240", VA = "0x11067E40")]
		public Font()
		{
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002096 File Offset: 0x00000296
		[Token(Token = "0x600002A")]
		[Address(RVA = "0x1067DD0", Offset = "0x10671D0", VA = "0x11067DD0")]
		[RequiredByNativeCode]
		internal static void InvokeTextureRebuilt_Internal(Font font)
		{
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00002234 File Offset: 0x00000434
		[Token(Token = "0x600002B")]
		[Address(RVA = "0x1067D40", Offset = "0x1067140", VA = "0x11067D40")]
		public bool HasCharacter(char c)
		{
			return default(bool);
		}

		// Token: 0x0600002C RID: 44 RVA: 0x0000224C File Offset: 0x0000044C
		[Token(Token = "0x600002C")]
		[Address(RVA = "0x1067D70", Offset = "0x1067170", VA = "0x11067D70")]
		private bool HasCharacter(int c)
		{
			return default(bool);
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00002096 File Offset: 0x00000296
		[Token(Token = "0x600002D")]
		[Address(RVA = "0x1067DA0", Offset = "0x10671A0", VA = "0x11067DA0")]
		private static void Internal_CreateFont([Writable] Font self, string name)
		{
		}

		// Token: 0x04000049 RID: 73
		[Token(Token = "0x4000049")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private static Action<Font> textureRebuilt;

		// Token: 0x0400004A RID: 74
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400004A")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private Font.FontTextureRebuildCallback m_FontTextureRebuildCallback;

		// Token: 0x0200000D RID: 13
		// (Invoke) Token: 0x0600002F RID: 47
		[Token(Token = "0x200000D")]
		public delegate void FontTextureRebuildCallback();
	}
}
