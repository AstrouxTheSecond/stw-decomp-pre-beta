using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200008A RID: 138
	[Token(Token = "0x200008A")]
	[RequiredByNativeCode]
	[NativeType]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x7860", Offset = "0x6C60")]
	[Attribute(Name = "NativeClassAttribute", RVA = "0x7860", Offset = "0x6C60")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7860", Offset = "0x6C60")]
	public struct Matrix4x4 : IEquatable<Matrix4x4>
	{
		// Token: 0x06000393 RID: 915 RVA: 0x00003C48 File Offset: 0x00001E48
		[Token(Token = "0x6000393")]
		[Address(RVA = "0xA98E90", Offset = "0xA98290", VA = "0x10A98E90")]
		[ThreadSafe]
		private Vector3 GetLossyScale()
		{
			return default(Vector3);
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x06000394 RID: 916 RVA: 0x00003C60 File Offset: 0x00001E60
		[Token(Token = "0x170000E4")]
		public Vector3 lossyScale
		{
			[Token(Token = "0x6000394")]
			[Address(RVA = "0xA9A360", Offset = "0xA99760", VA = "0x10A9A360")]
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x06000395 RID: 917 RVA: 0x00003C78 File Offset: 0x00001E78
		[Token(Token = "0x6000395")]
		[Address(RVA = "0xA993C0", Offset = "0xA987C0", VA = "0x10A993C0")]
		[FreeFunction]
		public static Matrix4x4 TRS(Vector3 pos, Quaternion q, Vector3 s)
		{
			return default(Matrix4x4);
		}

		// Token: 0x06000396 RID: 918 RVA: 0x00003C90 File Offset: 0x00001E90
		[Token(Token = "0x6000396")]
		[Address(RVA = "0xA98F40", Offset = "0xA98340", VA = "0x10A98F40")]
		[FreeFunction]
		public static Matrix4x4 Inverse(Matrix4x4 m)
		{
			return default(Matrix4x4);
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x06000397 RID: 919 RVA: 0x00003CA8 File Offset: 0x00001EA8
		[Token(Token = "0x170000E5")]
		public Matrix4x4 inverse
		{
			[Token(Token = "0x6000397")]
			[Address(RVA = "0xA9A210", Offset = "0xA99610", VA = "0x10A9A210")]
			get
			{
				return default(Matrix4x4);
			}
		}

		// Token: 0x06000398 RID: 920 RVA: 0x00003CC0 File Offset: 0x00001EC0
		[Token(Token = "0x6000398")]
		[Address(RVA = "0xA99240", Offset = "0xA98640", VA = "0x10A99240")]
		[FreeFunction]
		public static Matrix4x4 Ortho(float left, float right, float bottom, float top, float zNear, float zFar)
		{
			return default(Matrix4x4);
		}

		// Token: 0x06000399 RID: 921 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000399")]
		[Address(RVA = "0xA99F10", Offset = "0xA99310", VA = "0x10A99F10")]
		public Matrix4x4(Vector4 column0, Vector4 column1, Vector4 column2, Vector4 column3)
		{
		}

		// Token: 0x170000E6 RID: 230
		// (set) Token: 0x0600039A RID: 922 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000E6")]
		public int Item
		{
			[Token(Token = "0x600039A")]
			[Address(RVA = "0xA9AA50", Offset = "0xA99E50", VA = "0x10A9AA50")]
			set
			{
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x0600039B RID: 923 RVA: 0x00003CD8 File Offset: 0x00001ED8
		// (set) Token: 0x0600039C RID: 924 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000E7")]
		public float Item
		{
			[Token(Token = "0x600039B")]
			[Address(RVA = "0xA99FC0", Offset = "0xA993C0", VA = "0x10A99FC0")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x600039C")]
			[Address(RVA = "0xA9A8B0", Offset = "0xA99CB0", VA = "0x10A9A8B0")]
			set
			{
			}
		}

		// Token: 0x0600039D RID: 925 RVA: 0x00003CF0 File Offset: 0x00001EF0
		[Token(Token = "0x600039D")]
		[Address(RVA = "0xA98CF0", Offset = "0xA980F0", VA = "0x10A98CF0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x0600039E RID: 926 RVA: 0x00003D08 File Offset: 0x00001F08
		[Token(Token = "0x600039E")]
		[Address(RVA = "0xA988E0", Offset = "0xA97CE0", VA = "0x10A988E0", Slot = "0")]
		public override bool Equals(object other)
		{
			return default(bool);
		}

		// Token: 0x0600039F RID: 927 RVA: 0x00003D20 File Offset: 0x00001F20
		[Token(Token = "0x600039F")]
		[Address(RVA = "0xA98970", Offset = "0xA97D70", VA = "0x10A98970", Slot = "4")]
		public bool Equals(Matrix4x4 other)
		{
			return default(bool);
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x00003D38 File Offset: 0x00001F38
		[Token(Token = "0x60003A0")]
		[Address(RVA = "0xA9A520", Offset = "0xA99920", VA = "0x10A9A520")]
		public static Matrix4x4 operator *(Matrix4x4 lhs, Matrix4x4 rhs)
		{
			return default(Matrix4x4);
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x00003D50 File Offset: 0x00001F50
		[Token(Token = "0x60003A1")]
		[Address(RVA = "0xA9A420", Offset = "0xA99820", VA = "0x10A9A420")]
		public static Vector4 operator *(Matrix4x4 lhs, Vector4 vector)
		{
			return default(Vector4);
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x00003D68 File Offset: 0x00001F68
		[Token(Token = "0x60003A2")]
		[Address(RVA = "0xA98C20", Offset = "0xA98020", VA = "0x10A98C20")]
		public Vector4 GetColumn(int index)
		{
			return default(Vector4);
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003A3")]
		[Address(RVA = "0xA99300", Offset = "0xA98700", VA = "0x10A99300")]
		public void SetRow(int index, Vector4 row)
		{
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x00003D80 File Offset: 0x00001F80
		[Token(Token = "0x60003A4")]
		[Address(RVA = "0xA99060", Offset = "0xA98460", VA = "0x10A99060")]
		public Vector3 MultiplyPoint(Vector3 point)
		{
			return default(Vector3);
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x00003D98 File Offset: 0x00001F98
		[Token(Token = "0x60003A5")]
		[Address(RVA = "0xA98FC0", Offset = "0xA983C0", VA = "0x10A98FC0")]
		public Vector3 MultiplyPoint3x4(Vector3 point)
		{
			return default(Vector3);
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x00003DB0 File Offset: 0x00001FB0
		[Token(Token = "0x60003A6")]
		[Address(RVA = "0xA99140", Offset = "0xA98540", VA = "0x10A99140")]
		public Vector3 MultiplyVector(Vector3 vector)
		{
			return default(Vector3);
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x00003DC8 File Offset: 0x00001FC8
		[Token(Token = "0x60003A7")]
		[Address(RVA = "0xA99AA0", Offset = "0xA98EA0", VA = "0x10A99AA0")]
		public static Matrix4x4 Translate(Vector3 vector)
		{
			return default(Matrix4x4);
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x060003A8 RID: 936 RVA: 0x00003DE0 File Offset: 0x00001FE0
		[Token(Token = "0x170000E8")]
		public static Matrix4x4 zero
		{
			[Token(Token = "0x60003A8")]
			[Address(RVA = "0xA9A3A0", Offset = "0xA997A0", VA = "0x10A9A3A0")]
			get
			{
				return default(Matrix4x4);
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x060003A9 RID: 937 RVA: 0x00003DF8 File Offset: 0x00001FF8
		[Token(Token = "0x170000E9")]
		public static Matrix4x4 identity
		{
			[Token(Token = "0x60003A9")]
			[Address(RVA = "0xA9A190", Offset = "0xA99590", VA = "0x10A9A190")]
			get
			{
				return default(Matrix4x4);
			}
		}

		// Token: 0x060003AA RID: 938 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60003AA")]
		[Address(RVA = "0xA99450", Offset = "0xA98850", VA = "0x10A99450", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x060003AB RID: 939 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60003AB")]
		[Address(RVA = "0xA99B50", Offset = "0xA98F50", VA = "0x10A99B50")]
		static Matrix4x4()
		{
		}

		// Token: 0x060003AC RID: 940 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003AC")]
		[Address(RVA = "0xA98E60", Offset = "0xA98260", VA = "0x10A98E60")]
		private static void GetLossyScale_Injected(ref Matrix4x4 _unity_self, out Vector3 ret)
		{
		}

		// Token: 0x060003AD RID: 941 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003AD")]
		[Address(RVA = "0xA99380", Offset = "0xA98780", VA = "0x10A99380")]
		private static void TRS_Injected(ref Vector3 pos, ref Quaternion q, ref Vector3 s, out Matrix4x4 ret)
		{
		}

		// Token: 0x060003AE RID: 942 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003AE")]
		[Address(RVA = "0xA98F10", Offset = "0xA98310", VA = "0x10A98F10")]
		private static void Inverse_Injected(ref Matrix4x4 m, out Matrix4x4 ret)
		{
		}

		// Token: 0x060003AF RID: 943 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003AF")]
		[Address(RVA = "0xA991D0", Offset = "0xA985D0", VA = "0x10A991D0")]
		private static void Ortho_Injected(float left, float right, float bottom, float top, float zNear, float zFar, out Matrix4x4 ret)
		{
		}

		// Token: 0x04000301 RID: 769
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000301")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x7AB0", Offset = "0x6EB0")]
		public float m00;

		// Token: 0x04000302 RID: 770
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000302")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x8D90", Offset = "0x8190")]
		public float m10;

		// Token: 0x04000303 RID: 771
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000303")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x8E80", Offset = "0x8280")]
		public float m20;

		// Token: 0x04000304 RID: 772
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000304")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x8F50", Offset = "0x8350")]
		public float m30;

		// Token: 0x04000305 RID: 773
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000305")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x8FE0", Offset = "0x83E0")]
		public float m01;

		// Token: 0x04000306 RID: 774
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000306")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x9030", Offset = "0x8430")]
		public float m11;

		// Token: 0x04000307 RID: 775
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000307")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x9090", Offset = "0x8490")]
		public float m21;

		// Token: 0x04000308 RID: 776
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000308")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x90C0", Offset = "0x84C0")]
		public float m31;

		// Token: 0x04000309 RID: 777
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000309")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x9140", Offset = "0x8540")]
		public float m02;

		// Token: 0x0400030A RID: 778
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400030A")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x9240", Offset = "0x8640")]
		public float m12;

		// Token: 0x0400030B RID: 779
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400030B")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x92E0", Offset = "0x86E0")]
		public float m22;

		// Token: 0x0400030C RID: 780
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x400030C")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x9370", Offset = "0x8770")]
		public float m32;

		// Token: 0x0400030D RID: 781
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400030D")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x93A0", Offset = "0x87A0")]
		public float m03;

		// Token: 0x0400030E RID: 782
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x400030E")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x94A0", Offset = "0x88A0")]
		public float m13;

		// Token: 0x0400030F RID: 783
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x400030F")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x9520", Offset = "0x8920")]
		public float m23;

		// Token: 0x04000310 RID: 784
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000310")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x9580", Offset = "0x8980")]
		public float m33;

		// Token: 0x04000311 RID: 785
		[Token(Token = "0x4000311")]
		private static readonly Matrix4x4 zeroMatrix;

		// Token: 0x04000312 RID: 786
		[Token(Token = "0x4000312")]
		private static readonly Matrix4x4 identityMatrix;
	}
}
