using System;
using System.Globalization;
using Cpp2IlInjected;

namespace System.Reflection.Emit
{
	/// <summary>Defines and represents a dynamic method that can be compiled, executed, and discarded. Discarded methods are available for garbage collection.</summary>
	// Token: 0x02000681 RID: 1665
	[Token(Token = "0x2000681")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public sealed class DynamicMethod : MethodInfo
	{
		/// <summary>Gets the attributes specified when the dynamic method was created.</summary>
		/// <returns>A bitwise combination of the <see cref="T:System.Reflection.MethodAttributes" /> values representing the attributes for the method.</returns>
		// Token: 0x170006F2 RID: 1778
		// (get) Token: 0x06002DC8 RID: 11720 RVA: 0x00017D30 File Offset: 0x00015F30
		[Token(Token = "0x170006F2")]
		public override MethodAttributes Attributes
		{
			[Token(Token = "0x6002DC8")]
			[Address(RVA = "0xAFEBD0", Offset = "0xAFDFD0", VA = "0x10AFEBD0", Slot = "21")]
			get
			{
				return MethodAttributes.PrivateScope;
			}
		}

		/// <summary>Gets the type that declares the method, which is always <see langword="null" /> for dynamic methods.</summary>
		/// <returns>Always <see langword="null" />.</returns>
		// Token: 0x170006F3 RID: 1779
		// (get) Token: 0x06002DC9 RID: 11721 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170006F3")]
		public override Type DeclaringType
		{
			[Token(Token = "0x6002DC9")]
			[Address(RVA = "0xAFEC00", Offset = "0xAFE000", VA = "0x10AFEC00", Slot = "9")]
			get
			{
				return null;
			}
		}

		/// <summary>Not supported for dynamic methods.</summary>
		/// <returns>Not supported for dynamic methods.</returns>
		/// <exception cref="T:System.InvalidOperationException">Not allowed for dynamic methods.</exception>
		// Token: 0x170006F4 RID: 1780
		// (get) Token: 0x06002DCA RID: 11722 RVA: 0x00017D48 File Offset: 0x00015F48
		[Token(Token = "0x170006F4")]
		public override RuntimeMethodHandle MethodHandle
		{
			[Token(Token = "0x6002DCA")]
			[Address(RVA = "0xAFEC30", Offset = "0xAFE030", VA = "0x10AFEC30", Slot = "20")]
			get
			{
				return default(RuntimeMethodHandle);
			}
		}

		/// <summary>Gets the name of the dynamic method.</summary>
		/// <returns>The simple name of the method.</returns>
		// Token: 0x170006F5 RID: 1781
		// (get) Token: 0x06002DCB RID: 11723 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170006F5")]
		public override string Name
		{
			[Token(Token = "0x6002DCB")]
			[Address(RVA = "0xAFEC60", Offset = "0xAFE060", VA = "0x10AFEC60", Slot = "8")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the class that was used in reflection to obtain the method.</summary>
		/// <returns>Always <see langword="null" />.</returns>
		// Token: 0x170006F6 RID: 1782
		// (get) Token: 0x06002DCC RID: 11724 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170006F6")]
		public override Type ReflectedType
		{
			[Token(Token = "0x6002DCC")]
			[Address(RVA = "0xAFEC90", Offset = "0xAFE090", VA = "0x10AFEC90", Slot = "10")]
			get
			{
				return null;
			}
		}

		/// <summary>Returns the base implementation for the method.</summary>
		/// <returns>The base implementation of the method.</returns>
		// Token: 0x06002DCD RID: 11725 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002DCD")]
		[Address(RVA = "0xAFEA80", Offset = "0xAFDE80", VA = "0x10AFEA80", Slot = "42")]
		public override MethodInfo GetBaseDefinition()
		{
			return null;
		}

		/// <summary>Returns all the custom attributes defined for the method.</summary>
		/// <param name="inherit">
		///   <see langword="true" /> to search the method's inheritance chain to find the custom attributes; <see langword="false" /> to check only the current method.</param>
		/// <returns>An array of objects representing all the custom attributes of the method.</returns>
		// Token: 0x06002DCE RID: 11726 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002DCE")]
		[Address(RVA = "0xAFEAE0", Offset = "0xAFDEE0", VA = "0x10AFEAE0", Slot = "11")]
		public override object[] GetCustomAttributes(bool inherit)
		{
			return null;
		}

		/// <summary>Returns the custom attributes of the specified type that have been applied to the method.</summary>
		/// <param name="attributeType">A <see cref="T:System.Type" /> representing the type of custom attribute to return.</param>
		/// <param name="inherit">
		///   <see langword="true" /> to search the method's inheritance chain to find the custom attributes; <see langword="false" /> to check only the current method.</param>
		/// <returns>An array of objects representing the attributes of the method that are of type <paramref name="attributeType" /> or derive from type <paramref name="attributeType" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="attributeType" /> is <see langword="null" />.</exception>
		// Token: 0x06002DCF RID: 11727 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002DCF")]
		[Address(RVA = "0xAFEAB0", Offset = "0xAFDEB0", VA = "0x10AFEAB0", Slot = "12")]
		public override object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			return null;
		}

		/// <summary>Returns the implementation flags for the method.</summary>
		/// <returns>A bitwise combination of <see cref="T:System.Reflection.MethodImplAttributes" /> values representing the implementation flags for the method.</returns>
		// Token: 0x06002DD0 RID: 11728 RVA: 0x00017D60 File Offset: 0x00015F60
		[Token(Token = "0x6002DD0")]
		[Address(RVA = "0xAFEB10", Offset = "0xAFDF10", VA = "0x10AFEB10", Slot = "19")]
		public override MethodImplAttributes GetMethodImplementationFlags()
		{
			return MethodImplAttributes.IL;
		}

		/// <summary>Returns the parameters of the dynamic method.</summary>
		/// <returns>An array of <see cref="T:System.Reflection.ParameterInfo" /> objects that represent the parameters of the dynamic method.</returns>
		// Token: 0x06002DD1 RID: 11729 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002DD1")]
		[Address(RVA = "0xAFEB40", Offset = "0xAFDF40", VA = "0x10AFEB40", Slot = "18")]
		public override ParameterInfo[] GetParameters()
		{
			return null;
		}

		/// <summary>Invokes the dynamic method using the specified parameters, under the constraints of the specified binder, with the specified culture information.</summary>
		/// <param name="obj">This parameter is ignored for dynamic methods, because they are static. Specify <see langword="null" />.</param>
		/// <param name="invokeAttr">A bitwise combination of <see cref="T:System.Reflection.BindingFlags" /> values.</param>
		/// <param name="binder">A <see cref="T:System.Reflection.Binder" /> object that enables the binding, coercion of argument types, invocation of members, and retrieval of <see cref="T:System.Reflection.MemberInfo" /> objects through reflection. If <paramref name="binder" /> is <see langword="null" />, the default binder is used. For more details, see <see cref="T:System.Reflection.Binder" />.</param>
		/// <param name="parameters">An argument list. This is an array of arguments with the same number, order, and type as the parameters of the method to be invoked. If there are no parameters this parameter should be <see langword="null" />.</param>
		/// <param name="culture">An instance of <see cref="T:System.Globalization.CultureInfo" /> used to govern the coercion of types. If this is <see langword="null" />, the <see cref="T:System.Globalization.CultureInfo" /> for the current thread is used. For example, this information is needed to correctly convert a <see cref="T:System.String" /> that represents 1000 to a <see cref="T:System.Double" /> value, because 1000 is represented differently by different cultures.</param>
		/// <returns>A <see cref="T:System.Object" /> containing the return value of the invoked method.</returns>
		/// <exception cref="T:System.NotSupportedException">The <see cref="F:System.Reflection.CallingConventions.VarArgs" /> calling convention is not supported.</exception>
		/// <exception cref="T:System.Reflection.TargetParameterCountException">The number of elements in <paramref name="parameters" /> does not match the number of parameters in the dynamic method.</exception>
		/// <exception cref="T:System.ArgumentException">The type of one or more elements of <paramref name="parameters" /> does not match the type of the corresponding parameter of the dynamic method.</exception>
		/// <exception cref="T:System.Reflection.TargetInvocationException">The dynamic method is associated with a module, is not anonymously hosted, and was constructed with <paramref name="skipVisibility" /> set to <see langword="false" />, but the dynamic method accesses members that are not <see langword="public" /> or <see langword="internal" /> (<see langword="Friend" /> in Visual Basic).  
		///  -or-  
		///  The dynamic method is anonymously hosted and was constructed with <paramref name="skipVisibility" /> set to <see langword="false" />, but it accesses members that are not <see langword="public" />.  
		///  -or-  
		///  The dynamic method contains unverifiable code. See the "Verification" section in Remarks for <see cref="T:System.Reflection.Emit.DynamicMethod" />.</exception>
		// Token: 0x06002DD2 RID: 11730 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002DD2")]
		[Address(RVA = "0xAFEB70", Offset = "0xAFDF70", VA = "0x10AFEB70", Slot = "22")]
		public override object Invoke(object obj, BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture)
		{
			return null;
		}

		/// <summary>Indicates whether the specified custom attribute type is defined.</summary>
		/// <param name="attributeType">A <see cref="T:System.Type" /> representing the type of custom attribute to search for.</param>
		/// <param name="inherit">
		///   <see langword="true" /> to search the method's inheritance chain to find the custom attributes; <see langword="false" /> to check only the current method.</param>
		/// <returns>
		///   <see langword="true" /> if the specified custom attribute type is defined; otherwise, <see langword="false" />.</returns>
		// Token: 0x06002DD3 RID: 11731 RVA: 0x00017D78 File Offset: 0x00015F78
		[Token(Token = "0x6002DD3")]
		[Address(RVA = "0xAFEBA0", Offset = "0xAFDFA0", VA = "0x10AFEBA0", Slot = "13")]
		public override bool IsDefined(Type attributeType, bool inherit)
		{
			return default(bool);
		}
	}
}
