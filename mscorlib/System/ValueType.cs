using System;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Provides the base class for value types.</summary>
	// Token: 0x020001A5 RID: 421
	[Token(Token = "0x20001A5")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public abstract class ValueType
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ValueType" /> class.</summary>
		// Token: 0x06000FB6 RID: 4022 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000FB6")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		protected ValueType()
		{
		}

		// Token: 0x06000FB7 RID: 4023 RVA: 0x0000CA20 File Offset: 0x0000AC20
		[Token(Token = "0x6000FB7")]
		[Address(RVA = "0xFF9E20", Offset = "0xFF9220", VA = "0x10FF9E20")]
		private static bool InternalEquals(object o1, object o2, out object[] fields)
		{
			return default(bool);
		}

		// Token: 0x06000FB8 RID: 4024 RVA: 0x0000CA38 File Offset: 0x0000AC38
		[Token(Token = "0x6000FB8")]
		[Address(RVA = "0xFF9BF0", Offset = "0xFF8FF0", VA = "0x10FF9BF0")]
		internal static bool DefaultEquals(object o1, object o2)
		{
			return default(bool);
		}

		/// <summary>Indicates whether this instance and a specified object are equal.</summary>
		/// <param name="obj">The object to compare with the current instance.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="obj" /> and this instance are the same type and represent the same value; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000FB9 RID: 4025 RVA: 0x0000CA50 File Offset: 0x0000AC50
		[Token(Token = "0x6000FB9")]
		[Address(RVA = "0x3D9990", Offset = "0x3D8D90", VA = "0x103D9990", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x06000FBA RID: 4026 RVA: 0x0000CA68 File Offset: 0x0000AC68
		[Token(Token = "0x6000FBA")]
		[Address(RVA = "0xFF9E40", Offset = "0xFF9240", VA = "0x10FF9E40")]
		internal static int InternalGetHashCode(object o, out object[] fields)
		{
			return 0;
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer that is the hash code for this instance.</returns>
		// Token: 0x06000FBB RID: 4027 RVA: 0x0000CA80 File Offset: 0x0000AC80
		[Token(Token = "0x6000FBB")]
		[Address(RVA = "0xFF9D90", Offset = "0xFF9190", VA = "0x10FF9D90", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Returns the fully qualified type name of this instance.</summary>
		/// <returns>The fully qualified type name.</returns>
		// Token: 0x06000FBC RID: 4028 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000FBC")]
		[Address(RVA = "0xFF9E60", Offset = "0xFF9260", VA = "0x10FF9E60", Slot = "3")]
		public override string ToString()
		{
			return null;
		}
	}
}
