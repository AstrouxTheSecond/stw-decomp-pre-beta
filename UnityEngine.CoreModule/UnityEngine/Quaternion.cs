using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Internal;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200008C RID: 140
	[Token(Token = "0x200008C")]
	[UsedByNativeCode]
	[NativeType]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x9D50", Offset = "0x9150")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x9D50", Offset = "0x9150")]
	public struct Quaternion : IEquatable<Quaternion>
	{
		// Token: 0x060003DF RID: 991 RVA: 0x000041D0 File Offset: 0x000023D0
		[Token(Token = "0x60003DF")]
		[Address(RVA = "0xA29AC0", Offset = "0xA28EC0", VA = "0x10A29AC0")]
		[FreeFunction]
		public static Quaternion FromToRotation(Vector3 fromDirection, Vector3 toDirection)
		{
			return default(Quaternion);
		}

		// Token: 0x060003E0 RID: 992 RVA: 0x000041E8 File Offset: 0x000023E8
		[Token(Token = "0x60003E0")]
		[Address(RVA = "0xA29E60", Offset = "0xA29260", VA = "0x10A29E60")]
		[FreeFunction]
		public static Quaternion Inverse(Quaternion rotation)
		{
			return default(Quaternion);
		}

		// Token: 0x060003E1 RID: 993 RVA: 0x00004200 File Offset: 0x00002400
		[Token(Token = "0x60003E1")]
		[Address(RVA = "0xA2A460", Offset = "0xA29860", VA = "0x10A2A460")]
		[FreeFunction]
		public static Quaternion Slerp(Quaternion a, Quaternion b, float t)
		{
			return default(Quaternion);
		}

		// Token: 0x060003E2 RID: 994 RVA: 0x00004218 File Offset: 0x00002418
		[Token(Token = "0x60003E2")]
		[Address(RVA = "0xA2A390", Offset = "0xA29790", VA = "0x10A2A390")]
		[FreeFunction]
		public static Quaternion SlerpUnclamped(Quaternion a, Quaternion b, float t)
		{
			return default(Quaternion);
		}

		// Token: 0x060003E3 RID: 995 RVA: 0x00004230 File Offset: 0x00002430
		[Token(Token = "0x60003E3")]
		[Address(RVA = "0xA29F40", Offset = "0xA29340", VA = "0x10A29F40")]
		[FreeFunction]
		public static Quaternion Lerp(Quaternion a, Quaternion b, float t)
		{
			return default(Quaternion);
		}

		// Token: 0x060003E4 RID: 996 RVA: 0x00004248 File Offset: 0x00002448
		[Token(Token = "0x60003E4")]
		[Address(RVA = "0xA29BD0", Offset = "0xA28FD0", VA = "0x10A29BD0")]
		[FreeFunction]
		private static Quaternion Internal_FromEulerRad(Vector3 euler)
		{
			return default(Quaternion);
		}

		// Token: 0x060003E5 RID: 997 RVA: 0x00004260 File Offset: 0x00002460
		[Token(Token = "0x60003E5")]
		[Address(RVA = "0xA29DB0", Offset = "0xA291B0", VA = "0x10A29DB0")]
		[FreeFunction]
		private static Vector3 Internal_ToEulerRad(Quaternion rotation)
		{
			return default(Vector3);
		}

		// Token: 0x060003E6 RID: 998 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003E6")]
		[Address(RVA = "0xA29D10", Offset = "0xA29110", VA = "0x10A29D10")]
		[FreeFunction]
		private static void Internal_ToAxisAngleRad(Quaternion q, out Vector3 axis, out float angle)
		{
		}

		// Token: 0x060003E7 RID: 999 RVA: 0x00004278 File Offset: 0x00002478
		[Token(Token = "0x60003E7")]
		[Address(RVA = "0xA295E0", Offset = "0xA289E0", VA = "0x10A295E0")]
		[FreeFunction]
		public static Quaternion AngleAxis(float angle, Vector3 axis)
		{
			return default(Quaternion);
		}

		// Token: 0x060003E8 RID: 1000 RVA: 0x00004290 File Offset: 0x00002490
		[Token(Token = "0x60003E8")]
		[Address(RVA = "0xA2A0D0", Offset = "0xA294D0", VA = "0x10A2A0D0")]
		[FreeFunction]
		public static Quaternion LookRotation(Vector3 forward, [Attribute(Name = "DefaultValueAttribute", RVA = "0xC550", Offset = "0xB950")] Vector3 upwards)
		{
			return default(Quaternion);
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x000042A8 File Offset: 0x000024A8
		[Token(Token = "0x60003E9")]
		[Address(RVA = "0xA2A000", Offset = "0xA29400", VA = "0x10A2A000")]
		[ExcludeFromDocs]
		public static Quaternion LookRotation(Vector3 forward)
		{
			return default(Quaternion);
		}

		// Token: 0x060003EA RID: 1002 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003EA")]
		[Address(RVA = "0x1A6360", Offset = "0x1A5760", VA = "0x101A6360")]
		public Quaternion(float x, float y, float z, float w)
		{
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x060003EB RID: 1003 RVA: 0x000042C0 File Offset: 0x000024C0
		[Token(Token = "0x170000F6")]
		public static Quaternion identity
		{
			[Token(Token = "0x60003EB")]
			[Address(RVA = "0xA2AC00", Offset = "0xA2A000", VA = "0x10A2AC00")]
			get
			{
				return default(Quaternion);
			}
		}

		// Token: 0x060003EC RID: 1004 RVA: 0x000042D8 File Offset: 0x000024D8
		[Token(Token = "0x60003EC")]
		[Address(RVA = "0xA2B0F0", Offset = "0xA2A4F0", VA = "0x10A2B0F0")]
		public static Quaternion operator *(Quaternion lhs, Quaternion rhs)
		{
			return default(Quaternion);
		}

		// Token: 0x060003ED RID: 1005 RVA: 0x000042F0 File Offset: 0x000024F0
		[Token(Token = "0x60003ED")]
		[Address(RVA = "0xA2AF70", Offset = "0xA2A370", VA = "0x10A2AF70")]
		public static Vector3 operator *(Quaternion rotation, Vector3 point)
		{
			return default(Vector3);
		}

		// Token: 0x060003EE RID: 1006 RVA: 0x00004308 File Offset: 0x00002508
		[Token(Token = "0x60003EE")]
		[Address(RVA = "0xA29EE0", Offset = "0xA292E0", VA = "0x10A29EE0")]
		private static bool IsEqualUsingDot(float dot)
		{
			return default(bool);
		}

		// Token: 0x060003EF RID: 1007 RVA: 0x00004320 File Offset: 0x00002520
		[Token(Token = "0x60003EF")]
		[Address(RVA = "0xA2AE30", Offset = "0xA2A230", VA = "0x10A2AE30")]
		public static bool operator ==(Quaternion lhs, Quaternion rhs)
		{
			return default(bool);
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x00004338 File Offset: 0x00002538
		[Token(Token = "0x60003F0")]
		[Address(RVA = "0xA2AEB0", Offset = "0xA2A2B0", VA = "0x10A2AEB0")]
		public static bool operator !=(Quaternion lhs, Quaternion rhs)
		{
			return default(bool);
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x00004350 File Offset: 0x00002550
		[Token(Token = "0x60003F1")]
		[Address(RVA = "0xA29760", Offset = "0xA28B60", VA = "0x10A29760")]
		public static float Dot(Quaternion a, Quaternion b)
		{
			return 0f;
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003F2")]
		[Address(RVA = "0xA2A2C0", Offset = "0xA296C0", VA = "0x10A2A2C0")]
		public void SetLookRotation(Vector3 view, [Attribute(Name = "DefaultValueAttribute", RVA = "0xC550", Offset = "0xB950")] Vector3 up)
		{
		}

		// Token: 0x060003F3 RID: 1011 RVA: 0x00004368 File Offset: 0x00002568
		[Token(Token = "0x60003F3")]
		[Address(RVA = "0xA29660", Offset = "0xA28A60", VA = "0x10A29660")]
		public static float Angle(Quaternion a, Quaternion b)
		{
			return 0f;
		}

		// Token: 0x060003F4 RID: 1012 RVA: 0x00004380 File Offset: 0x00002580
		[Token(Token = "0x60003F4")]
		[Address(RVA = "0xA29C50", Offset = "0xA29050", VA = "0x10A29C50")]
		private static Vector3 Internal_MakePositive(Vector3 euler)
		{
			return default(Vector3);
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x060003F5 RID: 1013 RVA: 0x00004398 File Offset: 0x00002598
		[Token(Token = "0x170000F7")]
		public Vector3 eulerAngles
		{
			[Token(Token = "0x60003F5")]
			[Address(RVA = "0xA2AA40", Offset = "0xA29E40", VA = "0x10A2AA40")]
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x000043B0 File Offset: 0x000025B0
		[Token(Token = "0x60003F6")]
		[Address(RVA = "0xA298B0", Offset = "0xA28CB0", VA = "0x10A298B0")]
		public static Quaternion Euler(float x, float y, float z)
		{
			return default(Quaternion);
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x000043C8 File Offset: 0x000025C8
		[Token(Token = "0x60003F7")]
		[Address(RVA = "0xA299C0", Offset = "0xA28DC0", VA = "0x10A299C0")]
		public static Quaternion Euler(Vector3 euler)
		{
			return default(Quaternion);
		}

		// Token: 0x060003F8 RID: 1016 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003F8")]
		[Address(RVA = "0xA2A4F0", Offset = "0xA298F0", VA = "0x10A2A4F0")]
		public void ToAngleAxis(out float angle, out Vector3 axis)
		{
		}

		// Token: 0x060003F9 RID: 1017 RVA: 0x000043E0 File Offset: 0x000025E0
		[Token(Token = "0x60003F9")]
		[Address(RVA = "0xA2A150", Offset = "0xA29550", VA = "0x10A2A150")]
		public static Quaternion Normalize(Quaternion q)
		{
			return default(Quaternion);
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x060003FA RID: 1018 RVA: 0x000043F8 File Offset: 0x000025F8
		[Token(Token = "0x170000F8")]
		public Quaternion normalized
		{
			[Token(Token = "0x60003FA")]
			[Address(RVA = "0xA2AC60", Offset = "0xA2A060", VA = "0x10A2AC60")]
			get
			{
				return default(Quaternion);
			}
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x00004410 File Offset: 0x00002610
		[Token(Token = "0x60003FB")]
		[Address(RVA = "0xA29B40", Offset = "0xA28F40", VA = "0x10A29B40", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x00004428 File Offset: 0x00002628
		[Token(Token = "0x60003FC")]
		[Address(RVA = "0xA297B0", Offset = "0xA28BB0", VA = "0x10A297B0", Slot = "0")]
		public override bool Equals(object other)
		{
			return default(bool);
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x00004440 File Offset: 0x00002640
		[Token(Token = "0x60003FD")]
		[Address(RVA = "0xA29830", Offset = "0xA28C30", VA = "0x10A29830", Slot = "4")]
		public bool Equals(Quaternion other)
		{
			return default(bool);
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60003FE")]
		[Address(RVA = "0xA2A5D0", Offset = "0xA299D0", VA = "0x10A2A5D0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60003FF")]
		[Address(RVA = "0xA2A7A0", Offset = "0xA29BA0", VA = "0x10A2A7A0")]
		public string ToString(string format)
		{
			return null;
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000400")]
		[Address(RVA = "0xA2A9F0", Offset = "0xA29DF0", VA = "0x10A2A9F0")]
		static Quaternion()
		{
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000401")]
		[Address(RVA = "0xA29A90", Offset = "0xA28E90", VA = "0x10A29A90")]
		private static void FromToRotation_Injected(ref Vector3 fromDirection, ref Vector3 toDirection, out Quaternion ret)
		{
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000402")]
		[Address(RVA = "0xA29E30", Offset = "0xA29230", VA = "0x10A29E30")]
		private static void Inverse_Injected(ref Quaternion rotation, out Quaternion ret)
		{
		}

		// Token: 0x06000403 RID: 1027 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000403")]
		[Address(RVA = "0xA2A420", Offset = "0xA29820", VA = "0x10A2A420")]
		private static void Slerp_Injected(ref Quaternion a, ref Quaternion b, float t, out Quaternion ret)
		{
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000404")]
		[Address(RVA = "0xA2A350", Offset = "0xA29750", VA = "0x10A2A350")]
		private static void SlerpUnclamped_Injected(ref Quaternion a, ref Quaternion b, float t, out Quaternion ret)
		{
		}

		// Token: 0x06000405 RID: 1029 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000405")]
		[Address(RVA = "0xA29F00", Offset = "0xA29300", VA = "0x10A29F00")]
		private static void Lerp_Injected(ref Quaternion a, ref Quaternion b, float t, out Quaternion ret)
		{
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000406")]
		[Address(RVA = "0xA29BA0", Offset = "0xA28FA0", VA = "0x10A29BA0")]
		private static void Internal_FromEulerRad_Injected(ref Vector3 euler, out Quaternion ret)
		{
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000407")]
		[Address(RVA = "0xA29D80", Offset = "0xA29180", VA = "0x10A29D80")]
		private static void Internal_ToEulerRad_Injected(ref Quaternion rotation, out Vector3 ret)
		{
		}

		// Token: 0x06000408 RID: 1032 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000408")]
		[Address(RVA = "0xA29CE0", Offset = "0xA290E0", VA = "0x10A29CE0")]
		private static void Internal_ToAxisAngleRad_Injected(ref Quaternion q, out Vector3 axis, out float angle)
		{
		}

		// Token: 0x06000409 RID: 1033 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000409")]
		[Address(RVA = "0xA295A0", Offset = "0xA289A0", VA = "0x10A295A0")]
		private static void AngleAxis_Injected(float angle, ref Vector3 axis, out Quaternion ret)
		{
		}

		// Token: 0x0600040A RID: 1034 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600040A")]
		[Address(RVA = "0xA29FD0", Offset = "0xA293D0", VA = "0x10A29FD0")]
		private static void LookRotation_Injected(ref Vector3 forward, [Attribute(Name = "DefaultValueAttribute", RVA = "0xC550", Offset = "0xB950")] ref Vector3 upwards, out Quaternion ret)
		{
		}

		// Token: 0x04000322 RID: 802
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000322")]
		public float x;

		// Token: 0x04000323 RID: 803
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000323")]
		public float y;

		// Token: 0x04000324 RID: 804
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000324")]
		public float z;

		// Token: 0x04000325 RID: 805
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000325")]
		public float w;

		// Token: 0x04000326 RID: 806
		[Token(Token = "0x4000326")]
		private static readonly Quaternion identityQuaternion;

		// Token: 0x04000327 RID: 807
		[Token(Token = "0x4000327")]
		public const float kEpsilon = 1E-06f;
	}
}
