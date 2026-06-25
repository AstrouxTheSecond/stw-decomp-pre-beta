using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000087 RID: 135
	[Token(Token = "0x2000087")]
	[RequiredByNativeCode]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7170", Offset = "0x6570")]
	[Attribute(Name = "NativeClassAttribute", RVA = "0x7170", Offset = "0x6570")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x7170", Offset = "0x6570")]
	public struct Color : IEquatable<Color>
	{
		// Token: 0x0600036C RID: 876 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600036C")]
		[Address(RVA = "0x1A6360", Offset = "0x1A5760", VA = "0x101A6360")]
		public Color(float r, float g, float b, float a)
		{
		}

		// Token: 0x0600036D RID: 877 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600036D")]
		[Address(RVA = "0xA8F1A0", Offset = "0xA8E5A0", VA = "0x10A8F1A0")]
		public Color(float r, float g, float b)
		{
		}

		// Token: 0x0600036E RID: 878 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600036E")]
		[Address(RVA = "0xA8EFD0", Offset = "0xA8E3D0", VA = "0x10A8EFD0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x0600036F RID: 879 RVA: 0x00003960 File Offset: 0x00001B60
		[Token(Token = "0x600036F")]
		[Address(RVA = "0xA8EE30", Offset = "0xA8E230", VA = "0x10A8EE30", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x06000370 RID: 880 RVA: 0x00003978 File Offset: 0x00001B78
		[Token(Token = "0x6000370")]
		[Address(RVA = "0xA8EDB0", Offset = "0xA8E1B0", VA = "0x10A8EDB0", Slot = "0")]
		public override bool Equals(object other)
		{
			return default(bool);
		}

		// Token: 0x06000371 RID: 881 RVA: 0x00003990 File Offset: 0x00001B90
		[Token(Token = "0x6000371")]
		[Address(RVA = "0xA29830", Offset = "0xA28C30", VA = "0x10A29830", Slot = "4")]
		public bool Equals(Color other)
		{
			return default(bool);
		}

		// Token: 0x06000372 RID: 882 RVA: 0x000039A8 File Offset: 0x00001BA8
		[Token(Token = "0x6000372")]
		[Address(RVA = "0xA8F500", Offset = "0xA8E900", VA = "0x10A8F500")]
		public static Color operator +(Color a, Color b)
		{
			return default(Color);
		}

		// Token: 0x06000373 RID: 883 RVA: 0x000039C0 File Offset: 0x00001BC0
		[Token(Token = "0x6000373")]
		[Address(RVA = "0xA8F720", Offset = "0xA8EB20", VA = "0x10A8F720")]
		public static Color operator *(Color a, Color b)
		{
			return default(Color);
		}

		// Token: 0x06000374 RID: 884 RVA: 0x000039D8 File Offset: 0x00001BD8
		[Token(Token = "0x6000374")]
		[Address(RVA = "0x1A65A0", Offset = "0x1A59A0", VA = "0x101A65A0")]
		public static Color operator *(Color a, float b)
		{
			return default(Color);
		}

		// Token: 0x06000375 RID: 885 RVA: 0x000039F0 File Offset: 0x00001BF0
		[Token(Token = "0x6000375")]
		[Address(RVA = "0xA8F700", Offset = "0xA8EB00", VA = "0x10A8F700")]
		public static Color operator *(float b, Color a)
		{
			return default(Color);
		}

		// Token: 0x06000376 RID: 886 RVA: 0x00003A08 File Offset: 0x00001C08
		[Token(Token = "0x6000376")]
		[Address(RVA = "0xA8F550", Offset = "0xA8E950", VA = "0x10A8F550")]
		public static bool operator ==(Color lhs, Color rhs)
		{
			return default(bool);
		}

		// Token: 0x06000377 RID: 887 RVA: 0x00003A20 File Offset: 0x00001C20
		[Token(Token = "0x6000377")]
		[Address(RVA = "0xA8F640", Offset = "0xA8EA40", VA = "0x10A8F640")]
		public static bool operator !=(Color lhs, Color rhs)
		{
			return default(bool);
		}

		// Token: 0x06000378 RID: 888 RVA: 0x00003A38 File Offset: 0x00001C38
		[Token(Token = "0x6000378")]
		[Address(RVA = "0xA8EEA0", Offset = "0xA8E2A0", VA = "0x10A8EEA0")]
		public static Color Lerp(Color a, Color b, float t)
		{
			return default(Color);
		}

		// Token: 0x06000379 RID: 889 RVA: 0x00003A50 File Offset: 0x00001C50
		[Token(Token = "0x6000379")]
		[Address(RVA = "0xA8EF70", Offset = "0xA8E370", VA = "0x10A8EF70")]
		internal Color RGBMultiplied(float multiplier)
		{
			return default(Color);
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x0600037A RID: 890 RVA: 0x00003A68 File Offset: 0x00001C68
		[Token(Token = "0x170000D9")]
		public static Color red
		{
			[Token(Token = "0x600037A")]
			[Address(RVA = "0xA8F470", Offset = "0xA8E870", VA = "0x10A8F470")]
			get
			{
				return default(Color);
			}
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x0600037B RID: 891 RVA: 0x00003A80 File Offset: 0x00001C80
		[Token(Token = "0x170000DA")]
		public static Color green
		{
			[Token(Token = "0x600037B")]
			[Address(RVA = "0xA8F260", Offset = "0xA8E660", VA = "0x10A8F260")]
			get
			{
				return default(Color);
			}
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x0600037C RID: 892 RVA: 0x00003A98 File Offset: 0x00001C98
		[Token(Token = "0x170000DB")]
		public static Color blue
		{
			[Token(Token = "0x600037C")]
			[Address(RVA = "0xA8F200", Offset = "0xA8E600", VA = "0x10A8F200")]
			get
			{
				return default(Color);
			}
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x0600037D RID: 893 RVA: 0x00003AB0 File Offset: 0x00001CB0
		[Token(Token = "0x170000DC")]
		public static Color white
		{
			[Token(Token = "0x600037D")]
			[Address(RVA = "0xA8F4A0", Offset = "0xA8E8A0", VA = "0x10A8F4A0")]
			get
			{
				return default(Color);
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x0600037E RID: 894 RVA: 0x00003AC8 File Offset: 0x00001CC8
		[Token(Token = "0x170000DD")]
		public static Color black
		{
			[Token(Token = "0x600037E")]
			[Address(RVA = "0xA8F1D0", Offset = "0xA8E5D0", VA = "0x10A8F1D0")]
			get
			{
				return default(Color);
			}
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x0600037F RID: 895 RVA: 0x00003AE0 File Offset: 0x00001CE0
		[Token(Token = "0x170000DE")]
		public static Color yellow
		{
			[Token(Token = "0x600037F")]
			[Address(RVA = "0xA8F4D0", Offset = "0xA8E8D0", VA = "0x10A8F4D0")]
			get
			{
				return default(Color);
			}
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x06000380 RID: 896 RVA: 0x00003AF8 File Offset: 0x00001CF8
		[Token(Token = "0x170000DF")]
		public static Color cyan
		{
			[Token(Token = "0x6000380")]
			[Address(RVA = "0xA8F230", Offset = "0xA8E630", VA = "0x10A8F230")]
			get
			{
				return default(Color);
			}
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x06000381 RID: 897 RVA: 0x00003B10 File Offset: 0x00001D10
		[Token(Token = "0x170000E0")]
		public static Color magenta
		{
			[Token(Token = "0x6000381")]
			[Address(RVA = "0xA8F3C0", Offset = "0xA8E7C0", VA = "0x10A8F3C0")]
			get
			{
				return default(Color);
			}
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x06000382 RID: 898 RVA: 0x00003B28 File Offset: 0x00001D28
		[Token(Token = "0x170000E1")]
		public static Color clear
		{
			[Token(Token = "0x6000382")]
			[Address(RVA = "0xA2DA90", Offset = "0xA2CE90", VA = "0x10A2DA90")]
			get
			{
				return default(Color);
			}
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x06000383 RID: 899 RVA: 0x00003B40 File Offset: 0x00001D40
		[Token(Token = "0x170000E2")]
		public Color linear
		{
			[Token(Token = "0x6000383")]
			[Address(RVA = "0xA8F290", Offset = "0xA8E690", VA = "0x10A8F290")]
			get
			{
				return default(Color);
			}
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x06000384 RID: 900 RVA: 0x00003B58 File Offset: 0x00001D58
		[Token(Token = "0x170000E3")]
		public float maxColorComponent
		{
			[Token(Token = "0x6000384")]
			[Address(RVA = "0xA8F3F0", Offset = "0xA8E7F0", VA = "0x10A8F3F0")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x06000385 RID: 901 RVA: 0x00003B70 File Offset: 0x00001D70
		[Token(Token = "0x6000385")]
		[Address(RVA = "0xA8F600", Offset = "0xA8EA00", VA = "0x10A8F600")]
		public static implicit operator Vector4(Color c)
		{
			return default(Vector4);
		}

		// Token: 0x06000386 RID: 902 RVA: 0x00003B88 File Offset: 0x00001D88
		[Token(Token = "0x6000386")]
		[Address(RVA = "0x335630", Offset = "0x334A30", VA = "0x10335630")]
		public static implicit operator Color(Vector4 v)
		{
			return default(Color);
		}

		// Token: 0x040002F7 RID: 759
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40002F7")]
		public float r;

		// Token: 0x040002F8 RID: 760
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x40002F8")]
		public float g;

		// Token: 0x040002F9 RID: 761
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40002F9")]
		public float b;

		// Token: 0x040002FA RID: 762
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40002FA")]
		public float a;
	}
}
