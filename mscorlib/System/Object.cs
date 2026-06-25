using System;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Supports all classes in the .NET Framework class hierarchy and provides low-level services to derived classes. This is the ultimate base class of all classes in the .NET Framework; it is the root of the type hierarchy.</summary>
	// Token: 0x02000183 RID: 387
	[Token(Token = "0x2000183")]
	[Attribute(Name = "ClassInterfaceAttribute", RVA = "0x6D00", Offset = "0x6100")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x6D00", Offset = "0x6100")]
	[Serializable]
	public class Object
	{
		/// <summary>Determines whether the specified object is equal to the current object.</summary>
		/// <param name="obj">The object to compare with the current object.</param>
		/// <returns>
		///   <see langword="true" /> if the specified object  is equal to the current object; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000EEF RID: 3823 RVA: 0x0000C3C0 File Offset: 0x0000A5C0
		[Token(Token = "0x6000EEF")]
		[Address(RVA = "0x2C3090", Offset = "0x2C2490", VA = "0x102C3090", Slot = "0")]
		public virtual bool Equals(object obj)
		{
			return default(bool);
		}

		/// <summary>Determines whether the specified object instances are considered equal.</summary>
		/// <param name="objA">The first object to compare.</param>
		/// <param name="objB">The second object to compare.</param>
		/// <returns>
		///   <see langword="true" /> if the objects are considered equal; otherwise, <see langword="false" />. If both <paramref name="objA" /> and <paramref name="objB" /> are null, the method returns <see langword="true" />.</returns>
		// Token: 0x06000EF0 RID: 3824 RVA: 0x0000C3D8 File Offset: 0x0000A5D8
		[Token(Token = "0x6000EF0")]
		[Address(RVA = "0xB071C0", Offset = "0xB065C0", VA = "0x10B071C0")]
		public static bool Equals(object objA, object objB)
		{
			return default(bool);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Object" /> class.</summary>
		// Token: 0x06000EF1 RID: 3825 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EF1")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B740", Offset = "0x1AB40")]
		public Object()
		{
		}

		/// <summary>Allows an object to try to free resources and perform other cleanup operations before it is reclaimed by garbage collection.</summary>
		// Token: 0x06000EF2 RID: 3826 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EF2")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "1")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		protected virtual void Finalize()
		{
		}

		/// <summary>Serves as the default hash function.</summary>
		/// <returns>A hash code for the current object.</returns>
		// Token: 0x06000EF3 RID: 3827 RVA: 0x0000C3F0 File Offset: 0x0000A5F0
		[Token(Token = "0x6000EF3")]
		[Address(RVA = "0xAFC140", Offset = "0xAFB540", VA = "0x10AFC140", Slot = "2")]
		public virtual int GetHashCode()
		{
			return 0;
		}

		/// <summary>Gets the <see cref="T:System.Type" /> of the current instance.</summary>
		/// <returns>The exact runtime type of the current instance.</returns>
		// Token: 0x06000EF4 RID: 3828 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000EF4")]
		[Address(RVA = "0xB07200", Offset = "0xB06600", VA = "0x10B07200")]
		public Type GetType()
		{
			return null;
		}

		/// <summary>Creates a shallow copy of the current <see cref="T:System.Object" />.</summary>
		/// <returns>A shallow copy of the current <see cref="T:System.Object" />.</returns>
		// Token: 0x06000EF5 RID: 3829 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000EF5")]
		[Address(RVA = "0xB07210", Offset = "0xB06610", VA = "0x10B07210")]
		protected object MemberwiseClone()
		{
			return null;
		}

		/// <summary>Returns a string that represents the current object.</summary>
		/// <returns>A string that represents the current object.</returns>
		// Token: 0x06000EF6 RID: 3830 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000EF6")]
		[Address(RVA = "0xB07220", Offset = "0xB06620", VA = "0x10B07220", Slot = "3")]
		public virtual string ToString()
		{
			return null;
		}

		// Token: 0x06000EF7 RID: 3831 RVA: 0x0000C408 File Offset: 0x0000A608
		[Token(Token = "0x6000EF7")]
		[Address(RVA = "0xAFC140", Offset = "0xAFB540", VA = "0x10AFC140")]
		internal static int InternalGetHashCode(object o)
		{
			return 0;
		}

		// Token: 0x06000EF8 RID: 3832 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EF8")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		private void FieldGetter(string typeName, string fieldName, ref object val)
		{
		}

		// Token: 0x06000EF9 RID: 3833 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EF9")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		private void FieldSetter(string typeName, string fieldName, object val)
		{
		}
	}
}
