using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;

namespace System.Reflection
{
	/// <summary>Discovers the attributes of a method and provides access to method metadata.</summary>
	// Token: 0x02000222 RID: 546
	[Token(Token = "0x2000222")]
	[Attribute(Name = "ClassInterfaceAttribute", RVA = "0x9270", Offset = "0x8670")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x9270", Offset = "0x8670")]
	[ComDefaultInterface(typeof(_MethodInfo))]
	[Serializable]
	public abstract class MethodInfo : MethodBase, _MethodInfo
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Reflection.MethodInfo" /> class.</summary>
		// Token: 0x06001313 RID: 4883 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001313")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		protected MethodInfo()
		{
		}

		/// <summary>Indicates whether two <see cref="T:System.Reflection.MethodInfo" /> objects are equal.</summary>
		/// <param name="left">The first object to compare.</param>
		/// <param name="right">The second object to compare.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="left" /> is equal to <paramref name="right" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001314 RID: 4884 RVA: 0x0000E790 File Offset: 0x0000C990
		[Token(Token = "0x6001314")]
		[Address(RVA = "0xB02F50", Offset = "0xB02350", VA = "0x10B02F50")]
		public static bool operator ==(MethodInfo left, MethodInfo right)
		{
			return default(bool);
		}

		/// <summary>Indicates whether two <see cref="T:System.Reflection.MethodInfo" /> objects are not equal.</summary>
		/// <param name="left">The first object to compare.</param>
		/// <param name="right">The second object to compare.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="left" /> is not equal to <paramref name="right" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001315 RID: 4885 RVA: 0x0000E7A8 File Offset: 0x0000C9A8
		[Token(Token = "0x6001315")]
		[Address(RVA = "0xB02FE0", Offset = "0xB023E0", VA = "0x10B02FE0")]
		public static bool operator !=(MethodInfo left, MethodInfo right)
		{
			return default(bool);
		}

		/// <summary>Returns a value that indicates whether this instance is equal to a specified object.</summary>
		/// <param name="obj">An object to compare with this instance, or <see langword="null" />.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="obj" /> equals the type and value of this instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001316 RID: 4886 RVA: 0x0000E7C0 File Offset: 0x0000C9C0
		[Token(Token = "0x6001316")]
		[Address(RVA = "0x2C3090", Offset = "0x2C2490", VA = "0x102C3090", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x06001317 RID: 4887 RVA: 0x0000E7D8 File Offset: 0x0000C9D8
		[Token(Token = "0x6001317")]
		[Address(RVA = "0xAFC140", Offset = "0xAFB540", VA = "0x10AFC140", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Gets a <see cref="T:System.Reflection.MemberTypes" /> value indicating that this member is a method.</summary>
		/// <returns>A <see cref="T:System.Reflection.MemberTypes" /> value indicating that this member is a method.</returns>
		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x06001318 RID: 4888 RVA: 0x0000E7F0 File Offset: 0x0000C9F0
		[Token(Token = "0x170001F3")]
		public override MemberTypes MemberType
		{
			[Token(Token = "0x6001318")]
			[Address(RVA = "0x385D80", Offset = "0x385180", VA = "0x10385D80", Slot = "7")]
			get
			{
				return (MemberTypes)0;
			}
		}

		/// <summary>Gets the return type of this method.</summary>
		/// <returns>The return type of this method.</returns>
		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x06001319 RID: 4889 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170001F4")]
		public virtual Type ReturnType
		{
			[Token(Token = "0x6001319")]
			[Address(RVA = "0xB02F00", Offset = "0xB02300", VA = "0x10B02F00", Slot = "41")]
			get
			{
				return null;
			}
		}

		/// <summary>When overridden in a derived class, returns the <see cref="T:System.Reflection.MethodInfo" /> object for the method on the direct or indirect base class in which the method represented by this instance was first declared.</summary>
		/// <returns>A <see cref="T:System.Reflection.MethodInfo" /> object for the first implementation of this method.</returns>
		// Token: 0x0600131A RID: 4890
		[Token(Token = "0x600131A")]
		[Address(Slot = "42")]
		public abstract MethodInfo GetBaseDefinition();

		/// <summary>Returns an array of <see cref="T:System.Type" /> objects that represent the type arguments of a generic method or the type parameters of a generic method definition.</summary>
		/// <returns>An array of <see cref="T:System.Type" /> objects that represent the type arguments of a generic method or the type parameters of a generic method definition. Returns an empty array if the current method is not a generic method.</returns>
		/// <exception cref="T:System.NotSupportedException">This method is not supported.</exception>
		// Token: 0x0600131B RID: 4891 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600131B")]
		[Address(RVA = "0xB02DE0", Offset = "0xB021E0", VA = "0x10B02DE0", Slot = "24")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
		public override Type[] GetGenericArguments()
		{
			return null;
		}

		/// <summary>Returns a <see cref="T:System.Reflection.MethodInfo" /> object that represents a generic method definition from which the current method can be constructed.</summary>
		/// <returns>A <see cref="T:System.Reflection.MethodInfo" /> object representing a generic method definition from which the current method can be constructed.</returns>
		/// <exception cref="T:System.InvalidOperationException">The current method is not a generic method. That is, <see cref="P:System.Reflection.MethodBase.IsGenericMethod" /> returns <see langword="false" />.</exception>
		/// <exception cref="T:System.NotSupportedException">This method is not supported.</exception>
		// Token: 0x0600131C RID: 4892 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600131C")]
		[Address(RVA = "0xB02E40", Offset = "0xB02240", VA = "0x10B02E40", Slot = "43")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
		public virtual MethodInfo GetGenericMethodDefinition()
		{
			return null;
		}

		/// <summary>Substitutes the elements of an array of types for the type parameters of the current generic method definition, and returns a <see cref="T:System.Reflection.MethodInfo" /> object representing the resulting constructed method.</summary>
		/// <param name="typeArguments">An array of types to be substituted for the type parameters of the current generic method definition.</param>
		/// <returns>A <see cref="T:System.Reflection.MethodInfo" /> object that represents the constructed method formed by substituting the elements of <paramref name="typeArguments" /> for the type parameters of the current generic method definition.</returns>
		/// <exception cref="T:System.InvalidOperationException">The current <see cref="T:System.Reflection.MethodInfo" /> does not represent a generic method definition. That is, <see cref="P:System.Reflection.MethodBase.IsGenericMethodDefinition" /> returns <see langword="false" />.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="typeArguments" /> is <see langword="null" />.  
		/// -or-  
		/// Any element of <paramref name="typeArguments" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The number of elements in <paramref name="typeArguments" /> is not the same as the number of type parameters of the current generic method definition.  
		///  -or-  
		///  An element of <paramref name="typeArguments" /> does not satisfy the constraints specified for the corresponding type parameter of the current generic method definition.</exception>
		/// <exception cref="T:System.NotSupportedException">This method is not supported.</exception>
		// Token: 0x0600131D RID: 4893 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600131D")]
		[Address(RVA = "0xB02EA0", Offset = "0xB022A0", VA = "0x10B02EA0", Slot = "44")]
		public virtual MethodInfo MakeGenericMethod(params Type[] typeArguments)
		{
			return null;
		}

		/// <summary>Creates a delegate of the specified type from this method.</summary>
		/// <param name="delegateType">The type of the delegate to create.</param>
		/// <returns>The delegate for this method.</returns>
		// Token: 0x0600131E RID: 4894 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600131E")]
		[Address(RVA = "0xB02D20", Offset = "0xB02120", VA = "0x10B02D20", Slot = "45")]
		public virtual Delegate CreateDelegate(Type delegateType)
		{
			return null;
		}

		/// <summary>Creates a delegate of the specified type with the specified target from this method.</summary>
		/// <param name="delegateType">The type of the delegate to create.</param>
		/// <param name="target">The object targeted by the delegate.</param>
		/// <returns>The delegate for this method.</returns>
		// Token: 0x0600131F RID: 4895 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600131F")]
		[Address(RVA = "0xB02D80", Offset = "0xB02180", VA = "0x10B02D80", Slot = "46")]
		public virtual Delegate CreateDelegate(Type delegateType, object target)
		{
			return null;
		}

		// Token: 0x06001320 RID: 4896 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001320")]
		[Address(RVA = "0x2903E0", Offset = "0x28F7E0", VA = "0x102903E0", Slot = "47")]
		internal virtual MethodInfo GetBaseMethod()
		{
			return null;
		}
	}
}
