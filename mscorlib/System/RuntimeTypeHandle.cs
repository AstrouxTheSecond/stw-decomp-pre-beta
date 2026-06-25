using System;
using System.Reflection;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Represents a type using an internal metadata token.</summary>
	// Token: 0x0200018B RID: 395
	[Token(Token = "0x200018B")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public struct RuntimeTypeHandle : ISerializable
	{
		// Token: 0x06000F19 RID: 3865 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F19")]
		[Address(RVA = "0x306670", Offset = "0x305A70", VA = "0x10306670")]
		internal RuntimeTypeHandle(IntPtr val)
		{
		}

		// Token: 0x06000F1A RID: 3866 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F1A")]
		[Address(RVA = "0x9D19C0", Offset = "0x9D0DC0", VA = "0x109D19C0")]
		internal RuntimeTypeHandle(RuntimeType type)
		{
		}

		// Token: 0x06000F1B RID: 3867 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F1B")]
		[Address(RVA = "0x9D1880", Offset = "0x9D0C80", VA = "0x109D1880")]
		private RuntimeTypeHandle(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Gets a handle to the type represented by this instance.</summary>
		/// <returns>A handle to the type represented by this instance.</returns>
		// Token: 0x1700016A RID: 362
		// (get) Token: 0x06000F1C RID: 3868 RVA: 0x0000C4E0 File Offset: 0x0000A6E0
		[Token(Token = "0x1700016A")]
		public IntPtr Value
		{
			[Token(Token = "0x6000F1C")]
			[Address(RVA = "0x306660", Offset = "0x305A60", VA = "0x10306660")]
			get
			{
				return 0;
			}
		}

		/// <summary>Populates a <see cref="T:System.Runtime.Serialization.SerializationInfo" /> with the data necessary to deserialize the type represented by the current instance.</summary>
		/// <param name="info">The object to be populated with serialization information.</param>
		/// <param name="context">(Reserved) The location where serialized data will be stored and retrieved.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="info" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Runtime.Serialization.SerializationException">
		///   <see cref="P:System.RuntimeTypeHandle.Value" /> is invalid.</exception>
		// Token: 0x06000F1D RID: 3869 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F1D")]
		[Address(RVA = "0x9D1570", Offset = "0x9D0970", VA = "0x109D1570", Slot = "4")]
		public void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Indicates whether the specified object is equal to the current <see cref="T:System.RuntimeTypeHandle" /> structure.</summary>
		/// <param name="obj">An object to compare to the current instance.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="obj" /> is a <see cref="T:System.RuntimeTypeHandle" /> structure and is equal to the value of this instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000F1E RID: 3870 RVA: 0x0000C4F8 File Offset: 0x0000A6F8
		[Token(Token = "0x6000F1E")]
		[Address(RVA = "0x9D1400", Offset = "0x9D0800", VA = "0x109D1400", Slot = "0")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		/// <summary>Returns the hash code for the current instance.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x06000F1F RID: 3871 RVA: 0x0000C510 File Offset: 0x0000A710
		[Token(Token = "0x6000F1F")]
		[Address(RVA = "0x34E500", Offset = "0x34D900", VA = "0x1034E500", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x06000F20 RID: 3872 RVA: 0x0000C528 File Offset: 0x0000A728
		[Token(Token = "0x6000F20")]
		[Address(RVA = "0x9D1500", Offset = "0x9D0900", VA = "0x109D1500")]
		internal static TypeAttributes GetAttributes(RuntimeType type)
		{
			return TypeAttributes.NotPublic;
		}

		// Token: 0x06000F21 RID: 3873 RVA: 0x0000C540 File Offset: 0x0000A740
		[Token(Token = "0x6000F21")]
		[Address(RVA = "0x9D1550", Offset = "0x9D0950", VA = "0x109D1550")]
		private static int GetMetadataToken(RuntimeType type)
		{
			return 0;
		}

		// Token: 0x06000F22 RID: 3874 RVA: 0x0000C558 File Offset: 0x0000A758
		[Token(Token = "0x6000F22")]
		[Address(RVA = "0x9D1550", Offset = "0x9D0950", VA = "0x109D1550")]
		internal static int GetToken(RuntimeType type)
		{
			return 0;
		}

		// Token: 0x06000F23 RID: 3875 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000F23")]
		[Address(RVA = "0x9D1540", Offset = "0x9D0940", VA = "0x109D1540")]
		private static Type GetGenericTypeDefinition_impl(RuntimeType type)
		{
			return null;
		}

		// Token: 0x06000F24 RID: 3876 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000F24")]
		[Address(RVA = "0x9D1540", Offset = "0x9D0940", VA = "0x109D1540")]
		internal static Type GetGenericTypeDefinition(RuntimeType type)
		{
			return null;
		}

		// Token: 0x06000F25 RID: 3877 RVA: 0x0000C570 File Offset: 0x0000A770
		[Token(Token = "0x6000F25")]
		[Address(RVA = "0x9D1690", Offset = "0x9D0A90", VA = "0x109D1690")]
		internal static bool HasElementType(RuntimeType type)
		{
			return default(bool);
		}

		// Token: 0x06000F26 RID: 3878 RVA: 0x0000C588 File Offset: 0x0000A788
		[Token(Token = "0x6000F26")]
		[Address(RVA = "0x9D16D0", Offset = "0x9D0AD0", VA = "0x109D16D0")]
		internal static bool HasInstantiation(RuntimeType type)
		{
			return default(bool);
		}

		// Token: 0x06000F27 RID: 3879 RVA: 0x0000C5A0 File Offset: 0x0000A7A0
		[Token(Token = "0x6000F27")]
		[Address(RVA = "0x9D16F0", Offset = "0x9D0AF0", VA = "0x109D16F0")]
		internal static bool IsArray(RuntimeType type)
		{
			return default(bool);
		}

		// Token: 0x06000F28 RID: 3880 RVA: 0x0000C5B8 File Offset: 0x0000A7B8
		[Token(Token = "0x6000F28")]
		[Address(RVA = "0x9D1700", Offset = "0x9D0B00", VA = "0x109D1700")]
		internal static bool IsByRef(RuntimeType type)
		{
			return default(bool);
		}

		// Token: 0x06000F29 RID: 3881 RVA: 0x0000C5D0 File Offset: 0x0000A7D0
		[Token(Token = "0x6000F29")]
		[Address(RVA = "0x925630", Offset = "0x924A30", VA = "0x10925630")]
		internal static bool IsComObject(RuntimeType type)
		{
			return default(bool);
		}

		// Token: 0x06000F2A RID: 3882 RVA: 0x0000C5E8 File Offset: 0x0000A7E8
		[Token(Token = "0x6000F2A")]
		[Address(RVA = "0x9D17D0", Offset = "0x9D0BD0", VA = "0x109D17D0")]
		internal static bool IsInstanceOfType(RuntimeType type, object o)
		{
			return default(bool);
		}

		// Token: 0x06000F2B RID: 3883 RVA: 0x0000C600 File Offset: 0x0000A800
		[Token(Token = "0x6000F2B")]
		[Address(RVA = "0x9D1820", Offset = "0x9D0C20", VA = "0x109D1820")]
		internal static bool IsPointer(RuntimeType type)
		{
			return default(bool);
		}

		// Token: 0x06000F2C RID: 3884 RVA: 0x0000C618 File Offset: 0x0000A818
		[Token(Token = "0x6000F2C")]
		[Address(RVA = "0x9D1830", Offset = "0x9D0C30", VA = "0x109D1830")]
		internal static bool IsPrimitive(RuntimeType type)
		{
			return default(bool);
		}

		// Token: 0x06000F2D RID: 3885 RVA: 0x0000C630 File Offset: 0x0000A830
		[Token(Token = "0x6000F2D")]
		[Address(RVA = "0x9D16E0", Offset = "0x9D0AE0", VA = "0x109D16E0")]
		internal static bool HasReferences(RuntimeType type)
		{
			return default(bool);
		}

		// Token: 0x06000F2E RID: 3886 RVA: 0x0000C648 File Offset: 0x0000A848
		[Token(Token = "0x6000F2E")]
		[Address(RVA = "0x9D1710", Offset = "0x9D0B10", VA = "0x109D1710")]
		internal static bool IsComObject(RuntimeType type, bool isGenericCOM)
		{
			return default(bool);
		}

		// Token: 0x06000F2F RID: 3887 RVA: 0x0000C660 File Offset: 0x0000A860
		[Token(Token = "0x6000F2F")]
		[Address(RVA = "0x9D1730", Offset = "0x9D0B30", VA = "0x109D1730")]
		internal static bool IsContextful(RuntimeType type)
		{
			return default(bool);
		}

		// Token: 0x06000F30 RID: 3888 RVA: 0x0000C678 File Offset: 0x0000A878
		[Token(Token = "0x6000F30")]
		[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0")]
		internal static bool IsEquivalentTo(RuntimeType rtType1, RuntimeType rtType2)
		{
			return default(bool);
		}

		// Token: 0x06000F31 RID: 3889 RVA: 0x0000C690 File Offset: 0x0000A890
		[Token(Token = "0x6000F31")]
		[Address(RVA = "0x9D1840", Offset = "0x9D0C40", VA = "0x109D1840")]
		internal static bool IsSzArray(RuntimeType type)
		{
			return default(bool);
		}

		// Token: 0x06000F32 RID: 3890 RVA: 0x0000C6A8 File Offset: 0x0000A8A8
		[Token(Token = "0x6000F32")]
		[Address(RVA = "0x9D17F0", Offset = "0x9D0BF0", VA = "0x109D17F0")]
		internal static bool IsInterface(RuntimeType type)
		{
			return default(bool);
		}

		// Token: 0x06000F33 RID: 3891 RVA: 0x0000C6C0 File Offset: 0x0000A8C0
		[Token(Token = "0x6000F33")]
		[Address(RVA = "0x9D14E0", Offset = "0x9D08E0", VA = "0x109D14E0")]
		internal static int GetArrayRank(RuntimeType type)
		{
			return 0;
		}

		// Token: 0x06000F34 RID: 3892 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000F34")]
		[Address(RVA = "0x9D14F0", Offset = "0x9D08F0", VA = "0x109D14F0")]
		internal static RuntimeAssembly GetAssembly(RuntimeType type)
		{
			return null;
		}

		// Token: 0x06000F35 RID: 3893 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000F35")]
		[Address(RVA = "0x9D1520", Offset = "0x9D0920", VA = "0x109D1520")]
		internal static RuntimeType GetElementType(RuntimeType type)
		{
			return null;
		}

		// Token: 0x06000F36 RID: 3894 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000F36")]
		[Address(RVA = "0x9D1560", Offset = "0x9D0960", VA = "0x109D1560")]
		internal static RuntimeModule GetModule(RuntimeType type)
		{
			return null;
		}

		// Token: 0x06000F37 RID: 3895 RVA: 0x0000C6D8 File Offset: 0x0000A8D8
		[Token(Token = "0x6000F37")]
		[Address(RVA = "0x9D17C0", Offset = "0x9D0BC0", VA = "0x109D17C0")]
		internal static bool IsGenericVariable(RuntimeType type)
		{
			return default(bool);
		}

		// Token: 0x06000F38 RID: 3896 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000F38")]
		[Address(RVA = "0x9D1510", Offset = "0x9D0910", VA = "0x109D1510")]
		internal static RuntimeType GetBaseType(RuntimeType type)
		{
			return null;
		}

		// Token: 0x06000F39 RID: 3897 RVA: 0x0000C6F0 File Offset: 0x0000A8F0
		[Token(Token = "0x6000F39")]
		[Address(RVA = "0x9D13E0", Offset = "0x9D07E0", VA = "0x109D13E0")]
		internal static bool CanCastTo(RuntimeType type, RuntimeType target)
		{
			return default(bool);
		}

		// Token: 0x06000F3A RID: 3898 RVA: 0x0000C708 File Offset: 0x0000A908
		[Token(Token = "0x6000F3A")]
		[Address(RVA = "0x9D19E0", Offset = "0x9D0DE0", VA = "0x109D19E0")]
		private static bool type_is_assignable_from(Type a, Type b)
		{
			return default(bool);
		}

		// Token: 0x06000F3B RID: 3899 RVA: 0x0000C720 File Offset: 0x0000A920
		[Token(Token = "0x6000F3B")]
		[Address(RVA = "0x9D17B0", Offset = "0x9D0BB0", VA = "0x109D17B0")]
		internal static bool IsGenericTypeDefinition(RuntimeType type)
		{
			return default(bool);
		}

		// Token: 0x06000F3C RID: 3900 RVA: 0x0000C738 File Offset: 0x0000A938
		[Token(Token = "0x6000F3C")]
		[Address(RVA = "0x9D1530", Offset = "0x9D0930", VA = "0x109D1530")]
		internal static IntPtr GetGenericParameterInfo(RuntimeType type)
		{
			return 0;
		}

		// Token: 0x04000657 RID: 1623
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000657")]
		private IntPtr value;
	}
}
