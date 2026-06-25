using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Cpp2IlInjected;

namespace System.Reflection
{
	/// <summary>Obtains information about the attributes of a member and provides access to member metadata.</summary>
	// Token: 0x0200021B RID: 539
	[Token(Token = "0x200021B")]
	[Attribute(Name = "ClassInterfaceAttribute", RVA = "0x7790", Offset = "0x6B90")]
	[ComDefaultInterface(typeof(_MemberInfo))]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x7790", Offset = "0x6B90")]
	[Serializable]
	public abstract class MemberInfo : ICustomAttributeProvider, _MemberInfo
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Reflection.MemberInfo" /> class.</summary>
		// Token: 0x060012DA RID: 4826 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60012DA")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		protected MemberInfo()
		{
		}

		/// <summary>When overridden in a derived class, gets a <see cref="T:System.Reflection.MemberTypes" /> value indicating the type of the member - method, constructor, event, and so on.</summary>
		/// <returns>A <see cref="T:System.Reflection.MemberTypes" /> value indicating the type of member.</returns>
		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x060012DB RID: 4827
		[Token(Token = "0x170001E0")]
		public abstract MemberTypes MemberType { [Token(Token = "0x60012DB")] [Address(Slot = "7")] get; }

		/// <summary>Gets the name of the current member.</summary>
		/// <returns>A <see cref="T:System.String" /> containing the name of this member.</returns>
		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x060012DC RID: 4828
		[Token(Token = "0x170001E1")]
		public abstract string Name { [Token(Token = "0x60012DC")] [Address(Slot = "8")] get; }

		/// <summary>Gets the class that declares this member.</summary>
		/// <returns>The <see langword="Type" /> object for the class that declares this member.</returns>
		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x060012DD RID: 4829
		[Token(Token = "0x170001E2")]
		public abstract Type DeclaringType { [Token(Token = "0x60012DD")] [Address(Slot = "9")] get; }

		/// <summary>Gets the class object that was used to obtain this instance of <see langword="MemberInfo" />.</summary>
		/// <returns>The <see langword="Type" /> object through which this <see langword="MemberInfo" /> object was obtained.</returns>
		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x060012DE RID: 4830
		[Token(Token = "0x170001E3")]
		public abstract Type ReflectedType { [Token(Token = "0x60012DE")] [Address(Slot = "10")] get; }

		/// <summary>When overridden in a derived class, returns an array of all custom attributes applied to this member.</summary>
		/// <param name="inherit">
		///   <see langword="true" /> to search this member's inheritance chain to find the attributes; otherwise, <see langword="false" />. This parameter is ignored for properties and events.</param>
		/// <returns>An array that contains all the custom attributes applied to this member, or an array with zero elements if no attributes are defined.</returns>
		/// <exception cref="T:System.InvalidOperationException">This member belongs to a type that is loaded into the reflection-only context. See How to: Load Assemblies into the Reflection-Only Context.</exception>
		/// <exception cref="T:System.TypeLoadException">A custom attribute type could not be loaded.</exception>
		// Token: 0x060012DF RID: 4831
		[Token(Token = "0x60012DF")]
		[Address(Slot = "11")]
		public abstract object[] GetCustomAttributes(bool inherit);

		/// <summary>When overridden in a derived class, returns an array of custom attributes applied to this member and identified by <see cref="T:System.Type" />.</summary>
		/// <param name="attributeType">The type of attribute to search for. Only attributes that are assignable to this type are returned.</param>
		/// <param name="inherit">
		///   <see langword="true" /> to search this member's inheritance chain to find the attributes; otherwise, <see langword="false" />. This parameter is ignored for properties and events.</param>
		/// <returns>An array of custom attributes applied to this member, or an array with zero elements if no attributes assignable to <paramref name="attributeType" /> have been applied.</returns>
		/// <exception cref="T:System.TypeLoadException">A custom attribute type cannot be loaded.</exception>
		/// <exception cref="T:System.ArgumentNullException">If <paramref name="attributeType" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">This member belongs to a type that is loaded into the reflection-only context. See How to: Load Assemblies into the Reflection-Only Context.</exception>
		// Token: 0x060012E0 RID: 4832
		[Token(Token = "0x60012E0")]
		[Address(Slot = "12")]
		public abstract object[] GetCustomAttributes(Type attributeType, bool inherit);

		/// <summary>When overridden in a derived class, indicates whether one or more attributes of the specified type or of its derived types is applied to this member.</summary>
		/// <param name="attributeType">The type of custom attribute to search for. The search includes derived types.</param>
		/// <param name="inherit">
		///   <see langword="true" /> to search this member's inheritance chain to find the attributes; otherwise, <see langword="false" />. This parameter is ignored for properties and events.</param>
		/// <returns>
		///   <see langword="true" /> if one or more instances of <paramref name="attributeType" /> or any of its derived types is applied to this member; otherwise, <see langword="false" />.</returns>
		// Token: 0x060012E1 RID: 4833
		[Token(Token = "0x60012E1")]
		[Address(Slot = "13")]
		public abstract bool IsDefined(Type attributeType, bool inherit);

		/// <summary>Returns a list of <see cref="T:System.Reflection.CustomAttributeData" /> objects representing data about the attributes that have been applied to the target member.</summary>
		/// <returns>A generic list of <see cref="T:System.Reflection.CustomAttributeData" /> objects representing data about the attributes that have been applied to the target member.</returns>
		// Token: 0x060012E2 RID: 4834 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60012E2")]
		[Address(RVA = "0xB01BD0", Offset = "0xB00FD0", VA = "0x10B01BD0", Slot = "14")]
		public virtual IList<CustomAttributeData> GetCustomAttributesData()
		{
			return null;
		}

		/// <summary>Gets a value that identifies a metadata element.</summary>
		/// <returns>A value which, in combination with <see cref="P:System.Reflection.MemberInfo.Module" />, uniquely identifies a metadata element.</returns>
		/// <exception cref="T:System.InvalidOperationException">The current <see cref="T:System.Reflection.MemberInfo" /> represents an array method, such as <see langword="Address" />, on an array type whose element type is a dynamic type that has not been completed. To get a metadata token in this case, pass the <see cref="T:System.Reflection.MemberInfo" /> object to the <see cref="M:System.Reflection.Emit.ModuleBuilder.GetMethodToken(System.Reflection.MethodInfo)" /> method; or use the <see cref="M:System.Reflection.Emit.ModuleBuilder.GetArrayMethodToken(System.Type,System.String,System.Reflection.CallingConventions,System.Type,System.Type[])" /> method to get the token directly, instead of using the <see cref="M:System.Reflection.Emit.ModuleBuilder.GetArrayMethod(System.Type,System.String,System.Reflection.CallingConventions,System.Type,System.Type[])" /> method to get a <see cref="T:System.Reflection.MethodInfo" /> first.</exception>
		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x060012E3 RID: 4835 RVA: 0x0000E598 File Offset: 0x0000C798
		[Token(Token = "0x170001E4")]
		public virtual int MetadataToken
		{
			[Token(Token = "0x60012E3")]
			[Address(RVA = "0xB01C20", Offset = "0xB01020", VA = "0x10B01C20", Slot = "15")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets the module in which the type that declares the member represented by the current <see cref="T:System.Reflection.MemberInfo" /> is defined.</summary>
		/// <returns>The <see cref="T:System.Reflection.Module" /> in which the type that declares the member represented by the current <see cref="T:System.Reflection.MemberInfo" /> is defined.</returns>
		/// <exception cref="T:System.NotImplementedException">This method is not implemented.</exception>
		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x060012E4 RID: 4836 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170001E5")]
		public virtual Module Module
		{
			[Token(Token = "0x60012E4")]
			[Address(RVA = "0xB01C30", Offset = "0xB01030", VA = "0x10B01C30", Slot = "16")]
			get
			{
				return null;
			}
		}

		/// <summary>Indicates whether two <see cref="T:System.Reflection.MemberInfo" /> objects are equal.</summary>
		/// <param name="left">The <see cref="T:System.Reflection.MemberInfo" /> to compare to <paramref name="right" />.</param>
		/// <param name="right">The <see cref="T:System.Reflection.MemberInfo" /> to compare to <paramref name="left" />.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="left" /> is equal to <paramref name="right" />; otherwise <see langword="false" />.</returns>
		// Token: 0x060012E5 RID: 4837 RVA: 0x0000E5B0 File Offset: 0x0000C7B0
		[Token(Token = "0x60012E5")]
		[Address(RVA = "0xB01CE0", Offset = "0xB010E0", VA = "0x10B01CE0")]
		public static bool operator ==(MemberInfo left, MemberInfo right)
		{
			return default(bool);
		}

		/// <summary>Indicates whether two <see cref="T:System.Reflection.MemberInfo" /> objects are not equal.</summary>
		/// <param name="left">The <see cref="T:System.Reflection.MemberInfo" /> to compare to <paramref name="right" />.</param>
		/// <param name="right">The <see cref="T:System.Reflection.MemberInfo" /> to compare to <paramref name="left" />.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="left" /> is not equal to <paramref name="right" />; otherwise <see langword="false" />.</returns>
		// Token: 0x060012E6 RID: 4838 RVA: 0x0000E5C8 File Offset: 0x0000C7C8
		[Token(Token = "0x60012E6")]
		[Address(RVA = "0xB01F90", Offset = "0xB01390", VA = "0x10B01F90")]
		public static bool operator !=(MemberInfo left, MemberInfo right)
		{
			return default(bool);
		}

		/// <summary>Returns a value that indicates whether this instance is equal to a specified object.</summary>
		/// <param name="obj">An object to compare with this instance, or <see langword="null" />.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="obj" /> equals the type and value of this instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x060012E7 RID: 4839 RVA: 0x0000E5E0 File Offset: 0x0000C7E0
		[Token(Token = "0x60012E7")]
		[Address(RVA = "0x2C3090", Offset = "0x2C2490", VA = "0x102C3090", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x060012E8 RID: 4840 RVA: 0x0000E5F8 File Offset: 0x0000C7F8
		[Token(Token = "0x60012E8")]
		[Address(RVA = "0xAFC140", Offset = "0xAFB540", VA = "0x10AFC140", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}
	}
}
