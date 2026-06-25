using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Internal;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200008B RID: 139
	[Token(Token = "0x200008B")]
	[NativeType]
	[RequiredByNativeCode]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x9990", Offset = "0x8D90")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x9990", Offset = "0x8D90")]
	[Attribute(Name = "NativeClassAttribute", RVA = "0x9990", Offset = "0x8D90")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x9990", Offset = "0x8D90")]
	public struct Vector3 : IEquatable<Vector3>
	{
		// Token: 0x060003B0 RID: 944 RVA: 0x00003E10 File Offset: 0x00002010
		[Token(Token = "0x60003B0")]
		[Address(RVA = "0xCACBB0", Offset = "0xCABFB0", VA = "0x10CACBB0")]
		public static Vector3 Lerp(Vector3 a, Vector3 b, float t)
		{
			return default(Vector3);
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x00003E28 File Offset: 0x00002028
		[Token(Token = "0x60003B1")]
		[Address(RVA = "0xCACB50", Offset = "0xCABF50", VA = "0x10CACB50")]
		public static Vector3 LerpUnclamped(Vector3 a, Vector3 b, float t)
		{
			return default(Vector3);
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x00003E40 File Offset: 0x00002040
		[Token(Token = "0x60003B2")]
		[Address(RVA = "0xCACED0", Offset = "0xCAC2D0", VA = "0x10CACED0")]
		public static Vector3 MoveTowards(Vector3 current, Vector3 target, float maxDistanceDelta)
		{
			return default(Vector3);
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x00003E58 File Offset: 0x00002058
		[Token(Token = "0x60003B3")]
		[Address(RVA = "0xCAD640", Offset = "0xCACA40", VA = "0x10CAD640")]
		[ExcludeFromDocs]
		public static Vector3 SmoothDamp(Vector3 current, Vector3 target, ref Vector3 currentVelocity, float smoothTime)
		{
			return default(Vector3);
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x00003E70 File Offset: 0x00002070
		[Token(Token = "0x60003B4")]
		[Address(RVA = "0xCAD720", Offset = "0xCACB20", VA = "0x10CAD720")]
		public static Vector3 SmoothDamp(Vector3 current, Vector3 target, ref Vector3 currentVelocity, float smoothTime, [Attribute(Name = "DefaultValueAttribute", RVA = "0x9C30", Offset = "0x9030")] float maxSpeed, [Attribute(Name = "DefaultValueAttribute", RVA = "0x9CE0", Offset = "0x90E0")] float deltaTime)
		{
			return default(Vector3);
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x060003B5 RID: 949 RVA: 0x00003E88 File Offset: 0x00002088
		// (set) Token: 0x060003B6 RID: 950 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000EA")]
		public float Item
		{
			[Token(Token = "0x60003B5")]
			[Address(RVA = "0xCADFA0", Offset = "0xCAD3A0", VA = "0x10CADFA0")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x60003B6")]
			[Address(RVA = "0xCAE920", Offset = "0xCADD20", VA = "0x10CAE920")]
			set
			{
			}
		}

		// Token: 0x060003B7 RID: 951 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003B7")]
		[Address(RVA = "0xCADF40", Offset = "0xCAD340", VA = "0x10CADF40")]
		public Vector3(float x, float y, float z)
		{
		}

		// Token: 0x060003B8 RID: 952 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003B8")]
		[Address(RVA = "0xCADF70", Offset = "0xCAD370", VA = "0x10CADF70")]
		public Vector3(float x, float y)
		{
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x00003EA0 File Offset: 0x000020A0
		[Token(Token = "0x60003B9")]
		[Address(RVA = "0xCAC870", Offset = "0xCABC70", VA = "0x10CAC870")]
		public static Vector3 Cross(Vector3 lhs, Vector3 rhs)
		{
			return default(Vector3);
		}

		// Token: 0x060003BA RID: 954 RVA: 0x00003EB8 File Offset: 0x000020B8
		[Token(Token = "0x60003BA")]
		[Address(RVA = "0xCACB00", Offset = "0xCABF00", VA = "0x10CACB00", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x060003BB RID: 955 RVA: 0x00003ED0 File Offset: 0x000020D0
		[Token(Token = "0x60003BB")]
		[Address(RVA = "0xCAC9F0", Offset = "0xCABDF0", VA = "0x10CAC9F0", Slot = "0")]
		public override bool Equals(object other)
		{
			return default(bool);
		}

		// Token: 0x060003BC RID: 956 RVA: 0x00003EE8 File Offset: 0x000020E8
		[Token(Token = "0x60003BC")]
		[Address(RVA = "0xCACAC0", Offset = "0xCABEC0", VA = "0x10CACAC0", Slot = "4")]
		public bool Equals(Vector3 other)
		{
			return default(bool);
		}

		// Token: 0x060003BD RID: 957 RVA: 0x00003F00 File Offset: 0x00002100
		[Token(Token = "0x60003BD")]
		[Address(RVA = "0xCAD1E0", Offset = "0xCAC5E0", VA = "0x10CAD1E0")]
		public static Vector3 Normalize(Vector3 value)
		{
			return default(Vector3);
		}

		// Token: 0x060003BE RID: 958 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003BE")]
		[Address(RVA = "0xCAD040", Offset = "0xCAC440", VA = "0x10CAD040")]
		public void Normalize()
		{
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x060003BF RID: 959 RVA: 0x00003F18 File Offset: 0x00002118
		[Token(Token = "0x170000EB")]
		public Vector3 normalized
		{
			[Token(Token = "0x60003BF")]
			[Address(RVA = "0xCAE2D0", Offset = "0xCAD6D0", VA = "0x10CAE2D0")]
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x060003C0 RID: 960 RVA: 0x00003F30 File Offset: 0x00002130
		[Token(Token = "0x60003C0")]
		[Address(RVA = "0xCAC9B0", Offset = "0xCABDB0", VA = "0x10CAC9B0")]
		public static float Dot(Vector3 lhs, Vector3 rhs)
		{
			return 0f;
		}

		// Token: 0x060003C1 RID: 961 RVA: 0x00003F48 File Offset: 0x00002148
		[Token(Token = "0x60003C1")]
		[Address(RVA = "0xCAD4D0", Offset = "0xCAC8D0", VA = "0x10CAD4D0")]
		public static Vector3 Project(Vector3 vector, Vector3 onNormal)
		{
			return default(Vector3);
		}

		// Token: 0x060003C2 RID: 962 RVA: 0x00003F60 File Offset: 0x00002160
		[Token(Token = "0x60003C2")]
		[Address(RVA = "0xCAD370", Offset = "0xCAC770", VA = "0x10CAD370")]
		public static Vector3 ProjectOnPlane(Vector3 vector, Vector3 planeNormal)
		{
			return default(Vector3);
		}

		// Token: 0x060003C3 RID: 963 RVA: 0x00003F78 File Offset: 0x00002178
		[Token(Token = "0x60003C3")]
		[Address(RVA = "0xCAC580", Offset = "0xCAB980", VA = "0x10CAC580")]
		public static float Angle(Vector3 from, Vector3 to)
		{
			return 0f;
		}

		// Token: 0x060003C4 RID: 964 RVA: 0x00003F90 File Offset: 0x00002190
		[Token(Token = "0x60003C4")]
		[Address(RVA = "0xCAC8D0", Offset = "0xCABCD0", VA = "0x10CAC8D0")]
		public static float Distance(Vector3 a, Vector3 b)
		{
			return 0f;
		}

		// Token: 0x060003C5 RID: 965 RVA: 0x00003FA8 File Offset: 0x000021A8
		[Token(Token = "0x60003C5")]
		[Address(RVA = "0xCAC740", Offset = "0xCABB40", VA = "0x10CAC740")]
		public static Vector3 ClampMagnitude(Vector3 vector, float maxLength)
		{
			return default(Vector3);
		}

		// Token: 0x060003C6 RID: 966 RVA: 0x00003FC0 File Offset: 0x000021C0
		[Token(Token = "0x60003C6")]
		[Address(RVA = "0xCACC70", Offset = "0xCAC070", VA = "0x10CACC70")]
		public static float Magnitude(Vector3 vector)
		{
			return 0f;
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x060003C7 RID: 967 RVA: 0x00003FD8 File Offset: 0x000021D8
		[Token(Token = "0x170000EC")]
		public float magnitude
		{
			[Token(Token = "0x60003C7")]
			[Address(RVA = "0xCAE200", Offset = "0xCAD600", VA = "0x10CAE200")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x060003C8 RID: 968 RVA: 0x00003FF0 File Offset: 0x000021F0
		[Token(Token = "0x60003C8")]
		[Address(RVA = "0xCADA70", Offset = "0xCACE70", VA = "0x10CADA70")]
		public static float SqrMagnitude(Vector3 vector)
		{
			return 0f;
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x060003C9 RID: 969 RVA: 0x00004008 File Offset: 0x00002208
		[Token(Token = "0x170000ED")]
		public float sqrMagnitude
		{
			[Token(Token = "0x60003C9")]
			[Address(RVA = "0xCAE5B0", Offset = "0xCAD9B0", VA = "0x10CAE5B0")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x060003CA RID: 970 RVA: 0x00004020 File Offset: 0x00002220
		[Token(Token = "0x60003CA")]
		[Address(RVA = "0xCACDF0", Offset = "0xCAC1F0", VA = "0x10CACDF0")]
		public static Vector3 Min(Vector3 lhs, Vector3 rhs)
		{
			return default(Vector3);
		}

		// Token: 0x060003CB RID: 971 RVA: 0x00004038 File Offset: 0x00002238
		[Token(Token = "0x60003CB")]
		[Address(RVA = "0xCACD10", Offset = "0xCAC110", VA = "0x10CACD10")]
		public static Vector3 Max(Vector3 lhs, Vector3 rhs)
		{
			return default(Vector3);
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x060003CC RID: 972 RVA: 0x00004050 File Offset: 0x00002250
		[Token(Token = "0x170000EE")]
		public static Vector3 zero
		{
			[Token(Token = "0x60003CC")]
			[Address(RVA = "0xCAE660", Offset = "0xCADA60", VA = "0x10CAE660")]
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x060003CD RID: 973 RVA: 0x00004068 File Offset: 0x00002268
		[Token(Token = "0x170000EF")]
		public static Vector3 one
		{
			[Token(Token = "0x60003CD")]
			[Address(RVA = "0xCAE4D0", Offset = "0xCAD8D0", VA = "0x10CAE4D0")]
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x060003CE RID: 974 RVA: 0x00004080 File Offset: 0x00002280
		[Token(Token = "0x170000F0")]
		public static Vector3 forward
		{
			[Token(Token = "0x60003CE")]
			[Address(RVA = "0xCAE120", Offset = "0xCAD520", VA = "0x10CAE120")]
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x060003CF RID: 975 RVA: 0x00004098 File Offset: 0x00002298
		[Token(Token = "0x170000F1")]
		public static Vector3 back
		{
			[Token(Token = "0x60003CF")]
			[Address(RVA = "0xCAE040", Offset = "0xCAD440", VA = "0x10CAE040")]
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x060003D0 RID: 976 RVA: 0x000040B0 File Offset: 0x000022B0
		[Token(Token = "0x170000F2")]
		public static Vector3 up
		{
			[Token(Token = "0x60003D0")]
			[Address(RVA = "0xCAE5F0", Offset = "0xCAD9F0", VA = "0x10CAE5F0")]
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x060003D1 RID: 977 RVA: 0x000040C8 File Offset: 0x000022C8
		[Token(Token = "0x170000F3")]
		public static Vector3 down
		{
			[Token(Token = "0x60003D1")]
			[Address(RVA = "0xCAE0B0", Offset = "0xCAD4B0", VA = "0x10CAE0B0")]
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x060003D2 RID: 978 RVA: 0x000040E0 File Offset: 0x000022E0
		[Token(Token = "0x170000F4")]
		public static Vector3 left
		{
			[Token(Token = "0x60003D2")]
			[Address(RVA = "0xCAE190", Offset = "0xCAD590", VA = "0x10CAE190")]
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x060003D3 RID: 979 RVA: 0x000040F8 File Offset: 0x000022F8
		[Token(Token = "0x170000F5")]
		public static Vector3 right
		{
			[Token(Token = "0x60003D3")]
			[Address(RVA = "0xCAE540", Offset = "0xCAD940", VA = "0x10CAE540")]
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x060003D4 RID: 980 RVA: 0x00004110 File Offset: 0x00002310
		[Token(Token = "0x60003D4")]
		[Address(RVA = "0xCAE6D0", Offset = "0xCADAD0", VA = "0x10CAE6D0")]
		public static Vector3 operator +(Vector3 a, Vector3 b)
		{
			return default(Vector3);
		}

		// Token: 0x060003D5 RID: 981 RVA: 0x00004128 File Offset: 0x00002328
		[Token(Token = "0x60003D5")]
		[Address(RVA = "0xCAE8A0", Offset = "0xCADCA0", VA = "0x10CAE8A0")]
		public static Vector3 operator -(Vector3 a, Vector3 b)
		{
			return default(Vector3);
		}

		// Token: 0x060003D6 RID: 982 RVA: 0x00004140 File Offset: 0x00002340
		[Token(Token = "0x60003D6")]
		[Address(RVA = "0xCAE8E0", Offset = "0xCADCE0", VA = "0x10CAE8E0")]
		public static Vector3 operator -(Vector3 a)
		{
			return default(Vector3);
		}

		// Token: 0x060003D7 RID: 983 RVA: 0x00004158 File Offset: 0x00002358
		[Token(Token = "0x60003D7")]
		[Address(RVA = "0xCAE820", Offset = "0xCADC20", VA = "0x10CAE820")]
		public static Vector3 operator *(Vector3 a, float d)
		{
			return default(Vector3);
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x00004170 File Offset: 0x00002370
		[Token(Token = "0x60003D8")]
		[Address(RVA = "0xCAE860", Offset = "0xCADC60", VA = "0x10CAE860")]
		public static Vector3 operator *(float d, Vector3 a)
		{
			return default(Vector3);
		}

		// Token: 0x060003D9 RID: 985 RVA: 0x00004188 File Offset: 0x00002388
		[Token(Token = "0x60003D9")]
		[Address(RVA = "0xCAE710", Offset = "0xCADB10", VA = "0x10CAE710")]
		public static Vector3 operator /(Vector3 a, float d)
		{
			return default(Vector3);
		}

		// Token: 0x060003DA RID: 986 RVA: 0x000041A0 File Offset: 0x000023A0
		[Token(Token = "0x60003DA")]
		[Address(RVA = "0xCAE750", Offset = "0xCADB50", VA = "0x10CAE750")]
		public static bool operator ==(Vector3 lhs, Vector3 rhs)
		{
			return default(bool);
		}

		// Token: 0x060003DB RID: 987 RVA: 0x000041B8 File Offset: 0x000023B8
		[Token(Token = "0x60003DB")]
		[Address(RVA = "0xCAE7A0", Offset = "0xCADBA0", VA = "0x10CAE7A0")]
		public static bool operator !=(Vector3 lhs, Vector3 rhs)
		{
			return default(bool);
		}

		// Token: 0x060003DC RID: 988 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60003DC")]
		[Address(RVA = "0xCADAA0", Offset = "0xCACEA0", VA = "0x10CADAA0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x060003DD RID: 989 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60003DD")]
		[Address(RVA = "0xCADC20", Offset = "0xCAD020", VA = "0x10CADC20")]
		public string ToString(string format)
		{
			return null;
		}

		// Token: 0x060003DE RID: 990 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60003DE")]
		[Address(RVA = "0xCADE00", Offset = "0xCAD200", VA = "0x10CADE00")]
		static Vector3()
		{
		}

		// Token: 0x04000313 RID: 787
		[Token(Token = "0x4000313")]
		public const float kEpsilon = 1E-05f;

		// Token: 0x04000314 RID: 788
		[Token(Token = "0x4000314")]
		public const float kEpsilonNormalSqrt = 1E-15f;

		// Token: 0x04000315 RID: 789
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000315")]
		public float x;

		// Token: 0x04000316 RID: 790
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000316")]
		public float y;

		// Token: 0x04000317 RID: 791
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000317")]
		public float z;

		// Token: 0x04000318 RID: 792
		[Token(Token = "0x4000318")]
		private static readonly Vector3 zeroVector;

		// Token: 0x04000319 RID: 793
		[Token(Token = "0x4000319")]
		private static readonly Vector3 oneVector;

		// Token: 0x0400031A RID: 794
		[Token(Token = "0x400031A")]
		private static readonly Vector3 upVector;

		// Token: 0x0400031B RID: 795
		[Token(Token = "0x400031B")]
		private static readonly Vector3 downVector;

		// Token: 0x0400031C RID: 796
		[Token(Token = "0x400031C")]
		private static readonly Vector3 leftVector;

		// Token: 0x0400031D RID: 797
		[Token(Token = "0x400031D")]
		private static readonly Vector3 rightVector;

		// Token: 0x0400031E RID: 798
		[Token(Token = "0x400031E")]
		private static readonly Vector3 forwardVector;

		// Token: 0x0400031F RID: 799
		[Token(Token = "0x400031F")]
		private static readonly Vector3 backVector;

		// Token: 0x04000320 RID: 800
		[Token(Token = "0x4000320")]
		private static readonly Vector3 positiveInfinityVector;

		// Token: 0x04000321 RID: 801
		[Token(Token = "0x4000321")]
		private static readonly Vector3 negativeInfinityVector;
	}
}
