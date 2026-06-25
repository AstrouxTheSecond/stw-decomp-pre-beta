using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200000B RID: 11
	[Token(Token = "0x200000B")]
	[NativeAsStruct]
	[NativeType]
	[UsedByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x2DAB0", Offset = "0x2CEB0")]
	[Attribute(Name = "NativeTypeAttribute", RVA = "0x2DAB0", Offset = "0x2CEB0")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x2DAB0", Offset = "0x2CEB0")]
	[StructLayout(0)]
	public class AnimatorControllerParameter
	{
		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000041 RID: 65 RVA: 0x000021A2 File Offset: 0x000003A2
		[Token(Token = "0x17000008")]
		public string name
		{
			[Token(Token = "0x6000041")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000042 RID: 66 RVA: 0x00002268 File Offset: 0x00000468
		[Token(Token = "0x17000009")]
		public int nameHash
		{
			[Token(Token = "0x6000042")]
			[Address(RVA = "0x1058A30", Offset = "0x1057E30", VA = "0x11058A30")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000043 RID: 67 RVA: 0x00002280 File Offset: 0x00000480
		[Token(Token = "0x1700000A")]
		public AnimatorControllerParameterType type
		{
			[Token(Token = "0x6000043")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return (AnimatorControllerParameterType)0;
			}
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00002298 File Offset: 0x00000498
		[Token(Token = "0x6000044")]
		[Address(RVA = "0x1058950", Offset = "0x1057D50", VA = "0x11058950", Slot = "0")]
		public override bool Equals(object o)
		{
			return default(bool);
		}

		// Token: 0x06000045 RID: 69 RVA: 0x000022B0 File Offset: 0x000004B0
		[Token(Token = "0x6000045")]
		[Address(RVA = "0x34A0A0", Offset = "0x3494A0", VA = "0x1034A0A0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000046")]
		[Address(RVA = "0x10589F0", Offset = "0x1057DF0", VA = "0x110589F0")]
		public AnimatorControllerParameter()
		{
		}

		// Token: 0x0400001E RID: 30
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400001E")]
		internal string m_Name;

		// Token: 0x0400001F RID: 31
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400001F")]
		internal AnimatorControllerParameterType m_Type;

		// Token: 0x04000020 RID: 32
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000020")]
		internal float m_DefaultFloat;

		// Token: 0x04000021 RID: 33
		[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000021")]
		internal int m_DefaultInt;

		// Token: 0x04000022 RID: 34
		[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000022")]
		internal bool m_DefaultBool;
	}
}
