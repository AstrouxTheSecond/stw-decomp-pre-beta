using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200000B RID: 11
	[Token(Token = "0x200000B")]
	[RequiredByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x52480", Offset = "0x51880")]
	[Serializable]
	[StructLayout(0)]
	public class GUIContent
	{
		// Token: 0x17000028 RID: 40
		// (get) Token: 0x0600009D RID: 157 RVA: 0x0000216E File Offset: 0x0000036E
		// (set) Token: 0x0600009E RID: 158 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000028")]
		public string text
		{
			[Token(Token = "0x600009D")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
			[Token(Token = "0x600009E")]
			[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
			set
			{
			}
		}

		// Token: 0x17000029 RID: 41
		// (set) Token: 0x0600009F RID: 159 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000029")]
		public Texture image
		{
			[Token(Token = "0x600009F")]
			[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
			set
			{
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000A0 RID: 160 RVA: 0x0000216E File Offset: 0x0000036E
		// (set) Token: 0x060000A1 RID: 161 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x1700002A")]
		public string tooltip
		{
			[Token(Token = "0x60000A0")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return null;
			}
			[Token(Token = "0x60000A1")]
			[Address(RVA = "0x1AC4F0", Offset = "0x1AB8F0", VA = "0x101AC4F0")]
			set
			{
			}
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60000A2")]
		[Address(RVA = "0xB9D8A0", Offset = "0xB9CCA0", VA = "0x10B9D8A0")]
		public GUIContent()
		{
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60000A3")]
		[Address(RVA = "0xB9D810", Offset = "0xB9CC10", VA = "0x10B9D810")]
		public GUIContent(string text)
		{
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60000A4")]
		[Address(RVA = "0xB9D740", Offset = "0xB9CB40", VA = "0x10B9D740")]
		public GUIContent(string text, Texture image, string tooltip)
		{
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60000A5")]
		[Address(RVA = "0xB9D7A0", Offset = "0xB9CBA0", VA = "0x10B9D7A0")]
		public GUIContent(GUIContent src)
		{
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x0000216E File Offset: 0x0000036E
		[Token(Token = "0x60000A6")]
		[Address(RVA = "0xB9D4F0", Offset = "0xB9C8F0", VA = "0x10B9D4F0")]
		internal static GUIContent Temp(string t)
		{
			return null;
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60000A7")]
		[Address(RVA = "0xB9D410", Offset = "0xB9C810", VA = "0x10B9D410")]
		[VisibleToOtherModules]
		internal static void ClearStaticCache()
		{
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x0000207E File Offset: 0x0000027E
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60000A8")]
		[Address(RVA = "0xB9D570", Offset = "0xB9C970", VA = "0x10B9D570")]
		static GUIContent()
		{
		}

		// Token: 0x04000043 RID: 67
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000043")]
		[SerializeField]
		private string m_Text;

		// Token: 0x04000044 RID: 68
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000044")]
		[SerializeField]
		private Texture m_Image;

		// Token: 0x04000045 RID: 69
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000045")]
		[SerializeField]
		private string m_Tooltip;

		// Token: 0x04000046 RID: 70
		[Token(Token = "0x4000046")]
		private static readonly GUIContent s_Text;

		// Token: 0x04000047 RID: 71
		[Token(Token = "0x4000047")]
		private static readonly GUIContent s_Image;

		// Token: 0x04000048 RID: 72
		[Token(Token = "0x4000048")]
		private static readonly GUIContent s_TextImage;

		// Token: 0x04000049 RID: 73
		[Token(Token = "0x4000049")]
		public static GUIContent none;
	}
}
