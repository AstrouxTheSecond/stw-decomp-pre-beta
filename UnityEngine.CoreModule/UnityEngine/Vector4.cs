using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000091 RID: 145
	[Token(Token = "0x2000091")]
	[RequiredByNativeCode]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0xCC90", Offset = "0xC090")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0xCC90", Offset = "0xC090")]
	[Attribute(Name = "NativeClassAttribute", RVA = "0xCC90", Offset = "0xC090")]
	public struct Vector4 : IEquatable<Vector4>
	{
		// Token: 0x1700010D RID: 269
		// (get) Token: 0x0600047C RID: 1148 RVA: 0x00004D28 File Offset: 0x00002F28
		// (set) Token: 0x0600047D RID: 1149 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700010D")]
		public float Item
		{
			[Token(Token = "0x600047C")]
			[Address(RVA = "0xCAED30", Offset = "0xCAE130", VA = "0x10CAED30")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x600047D")]
			[Address(RVA = "0xCAF120", Offset = "0xCAE520", VA = "0x10CAF120")]
			set
			{
			}
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600047E")]
		[Address(RVA = "0x1A6360", Offset = "0x1A5760", VA = "0x101A6360")]
		public Vector4(float x, float y, float z, float w)
		{
		}

		// Token: 0x0600047F RID: 1151 RVA: 0x00004D40 File Offset: 0x00002F40
		[Token(Token = "0x600047F")]
		[Address(RVA = "0xA29B40", Offset = "0xA28F40", VA = "0x10A29B40", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x06000480 RID: 1152 RVA: 0x00004D58 File Offset: 0x00002F58
		[Token(Token = "0x6000480")]
		[Address(RVA = "0xCAE9B0", Offset = "0xCADDB0", VA = "0x10CAE9B0", Slot = "0")]
		public override bool Equals(object other)
		{
			return default(bool);
		}

		// Token: 0x06000481 RID: 1153 RVA: 0x00004D70 File Offset: 0x00002F70
		[Token(Token = "0x6000481")]
		[Address(RVA = "0xCAEA60", Offset = "0xCADE60", VA = "0x10CAEA60", Slot = "4")]
		public bool Equals(Vector4 other)
		{
			return default(bool);
		}

		// Token: 0x06000482 RID: 1154 RVA: 0x00004D88 File Offset: 0x00002F88
		[Token(Token = "0x6000482")]
		[Address(RVA = "0xA29760", Offset = "0xA28B60", VA = "0x10A29760")]
		public static float Dot(Vector4 a, Vector4 b)
		{
			return 0f;
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x06000483 RID: 1155 RVA: 0x00004DA0 File Offset: 0x00002FA0
		[Token(Token = "0x1700010E")]
		public float sqrMagnitude
		{
			[Token(Token = "0x6000483")]
			[Address(RVA = "0xCAEE50", Offset = "0xCAE250", VA = "0x10CAEE50")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x06000484 RID: 1156 RVA: 0x00004DB8 File Offset: 0x00002FB8
		[Token(Token = "0x1700010F")]
		public static Vector4 zero
		{
			[Token(Token = "0x6000484")]
			[Address(RVA = "0xCAEEF0", Offset = "0xCAE2F0", VA = "0x10CAEEF0")]
			get
			{
				return default(Vector4);
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x06000485 RID: 1157 RVA: 0x00004DD0 File Offset: 0x00002FD0
		[Token(Token = "0x17000110")]
		public static Vector4 one
		{
			[Token(Token = "0x6000485")]
			[Address(RVA = "0xCAEDF0", Offset = "0xCAE1F0", VA = "0x10CAEDF0")]
			get
			{
				return default(Vector4);
			}
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x00004DE8 File Offset: 0x00002FE8
		[Token(Token = "0x6000486")]
		[Address(RVA = "0x1A65A0", Offset = "0x1A59A0", VA = "0x101A65A0")]
		public static Vector4 operator *(Vector4 a, float d)
		{
			return default(Vector4);
		}

		// Token: 0x06000487 RID: 1159 RVA: 0x00004E00 File Offset: 0x00003000
		[Token(Token = "0x6000487")]
		[Address(RVA = "0xCAEF50", Offset = "0xCAE350", VA = "0x10CAEF50")]
		public static Vector4 operator /(Vector4 a, float d)
		{
			return default(Vector4);
		}

		// Token: 0x06000488 RID: 1160 RVA: 0x00004E18 File Offset: 0x00003018
		[Token(Token = "0x6000488")]
		[Address(RVA = "0xCAEF70", Offset = "0xCAE370", VA = "0x10CAEF70")]
		public static bool operator ==(Vector4 lhs, Vector4 rhs)
		{
			return default(bool);
		}

		// Token: 0x06000489 RID: 1161 RVA: 0x00004E30 File Offset: 0x00003030
		[Token(Token = "0x6000489")]
		[Address(RVA = "0xCAF080", Offset = "0xCAE480", VA = "0x10CAF080")]
		public static bool operator !=(Vector4 lhs, Vector4 rhs)
		{
			return default(bool);
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x00004E48 File Offset: 0x00003048
		[Token(Token = "0x600048A")]
		[Address(RVA = "0xCAF010", Offset = "0xCAE410", VA = "0x10CAF010")]
		public static implicit operator Vector4(Vector3 v)
		{
			return default(Vector4);
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x00004E60 File Offset: 0x00003060
		[Token(Token = "0x600048B")]
		[Address(RVA = "0xCAF050", Offset = "0xCAE450", VA = "0x10CAF050")]
		public static implicit operator Vector3(Vector4 v)
		{
			return default(Vector3);
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x00004E78 File Offset: 0x00003078
		[Token(Token = "0x600048C")]
		[Address(RVA = "0xCAEFD0", Offset = "0xCAE3D0", VA = "0x10CAEFD0")]
		public static implicit operator Vector4(Vector2 v)
		{
			return default(Vector4);
		}

		// Token: 0x0600048D RID: 1165 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600048D")]
		[Address(RVA = "0xCAEAB0", Offset = "0xCADEB0", VA = "0x10CAEAB0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600048E")]
		[Address(RVA = "0xCAEC80", Offset = "0xCAE080", VA = "0x10CAEC80")]
		static Vector4()
		{
		}

		// Token: 0x04000346 RID: 838
		[Token(Token = "0x4000346")]
		public const float kEpsilon = 1E-05f;

		// Token: 0x04000347 RID: 839
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000347")]
		public float x;

		// Token: 0x04000348 RID: 840
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000348")]
		public float y;

		// Token: 0x04000349 RID: 841
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000349")]
		public float z;

		// Token: 0x0400034A RID: 842
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400034A")]
		public float w;

		// Token: 0x0400034B RID: 843
		[Token(Token = "0x400034B")]
		private static readonly Vector4 zeroVector;

		// Token: 0x0400034C RID: 844
		[Token(Token = "0x400034C")]
		private static readonly Vector4 oneVector;

		// Token: 0x0400034D RID: 845
		[Token(Token = "0x400034D")]
		private static readonly Vector4 positiveInfinityVector;

		// Token: 0x0400034E RID: 846
		[Token(Token = "0x400034E")]
		private static readonly Vector4 negativeInfinityVector;
	}
}
