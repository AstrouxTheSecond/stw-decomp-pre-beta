using System;
using System.Globalization;
using Cpp2IlInjected;

namespace System.Reflection.Emit
{
	/// <summary>Defines and represents a constructor of a dynamic class.</summary>
	// Token: 0x0200025C RID: 604
	[Token(Token = "0x200025C")]
	public abstract class ConstructorBuilder : ConstructorInfo
	{
		/// <summary>Gets the attributes for this constructor.</summary>
		/// <returns>The attributes for this constructor.</returns>
		// Token: 0x1700025E RID: 606
		// (get) Token: 0x06001510 RID: 5392 RVA: 0x0000F210 File Offset: 0x0000D410
		[Token(Token = "0x1700025E")]
		public override MethodAttributes Attributes
		{
			[Token(Token = "0x6001510")]
			[Address(RVA = "0xAFD210", Offset = "0xAFC610", VA = "0x10AFD210", Slot = "21")]
			get
			{
				return MethodAttributes.PrivateScope;
			}
		}

		/// <summary>Gets a reference to the <see cref="T:System.Type" /> object for the type that declares this member.</summary>
		/// <returns>The type that declares this member.</returns>
		// Token: 0x1700025F RID: 607
		// (get) Token: 0x06001511 RID: 5393 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700025F")]
		public override Type DeclaringType
		{
			[Token(Token = "0x6001511")]
			[Address(RVA = "0xAFD260", Offset = "0xAFC660", VA = "0x10AFD260", Slot = "9")]
			get
			{
				return null;
			}
		}

		/// <summary>Retrieves the name of this constructor.</summary>
		/// <returns>The name of this constructor.</returns>
		// Token: 0x17000260 RID: 608
		// (get) Token: 0x06001512 RID: 5394 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000260")]
		public override string Name
		{
			[Token(Token = "0x6001512")]
			[Address(RVA = "0xAFD2E0", Offset = "0xAFC6E0", VA = "0x10AFD2E0", Slot = "8")]
			get
			{
				return null;
			}
		}

		/// <summary>Returns the parameters of this constructor.</summary>
		/// <returns>An array that represents the parameters of this constructor.</returns>
		/// <exception cref="T:System.InvalidOperationException">
		///   <see cref="M:System.Reflection.Emit.TypeBuilder.CreateType" /> has not been called on this constructor's type, in the .NET Framework versions 1.0 and 1.1.</exception>
		/// <exception cref="T:System.NotSupportedException">
		///   <see cref="M:System.Reflection.Emit.TypeBuilder.CreateType" /> has not been called on this constructor's type, in the .NET Framework version 2.0.</exception>
		// Token: 0x06001513 RID: 5395 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001513")]
		[Address(RVA = "0xAFD130", Offset = "0xAFC530", VA = "0x10AFD130", Slot = "18")]
		public override ParameterInfo[] GetParameters()
		{
			return null;
		}

		/// <summary>Gets the internal handle for the method. Use this handle to access the underlying metadata handle.</summary>
		/// <returns>The internal handle for the method. Use this handle to access the underlying metadata handle.</returns>
		/// <exception cref="T:System.NotSupportedException">This property is not supported on this class.</exception>
		// Token: 0x17000261 RID: 609
		// (get) Token: 0x06001514 RID: 5396 RVA: 0x0000F228 File Offset: 0x0000D428
		[Token(Token = "0x17000261")]
		public override RuntimeMethodHandle MethodHandle
		{
			[Token(Token = "0x6001514")]
			[Address(RVA = "0xAFD2B0", Offset = "0xAFC6B0", VA = "0x10AFD2B0", Slot = "20")]
			get
			{
				return default(RuntimeMethodHandle);
			}
		}

		/// <summary>Holds a reference to the <see cref="T:System.Type" /> object from which this object was obtained.</summary>
		/// <returns>The <see langword="Type" /> object from which this object was obtained.</returns>
		// Token: 0x17000262 RID: 610
		// (get) Token: 0x06001515 RID: 5397 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000262")]
		public override Type ReflectedType
		{
			[Token(Token = "0x6001515")]
			[Address(RVA = "0xAFD330", Offset = "0xAFC730", VA = "0x10AFD330", Slot = "10")]
			get
			{
				return null;
			}
		}

		/// <summary>Returns all the custom attributes defined for this constructor.</summary>
		/// <param name="inherit">Controls inheritance of custom attributes from base classes. This parameter is ignored.</param>
		/// <returns>An array of objects representing all the custom attributes of the constructor represented by this <see cref="T:System.Reflection.Emit.ConstructorBuilder" /> instance.</returns>
		/// <exception cref="T:System.NotSupportedException">This method is not currently supported.</exception>
		// Token: 0x06001516 RID: 5398 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001516")]
		[Address(RVA = "0xAFD0A0", Offset = "0xAFC4A0", VA = "0x10AFD0A0", Slot = "11")]
		public override object[] GetCustomAttributes(bool inherit)
		{
			return null;
		}

		/// <summary>Returns the custom attributes identified by the given type.</summary>
		/// <param name="attributeType">The custom attribute type.</param>
		/// <param name="inherit">Controls inheritance of custom attributes from base classes. This parameter is ignored.</param>
		/// <returns>An object array that represents the attributes of this constructor.</returns>
		/// <exception cref="T:System.NotSupportedException">This method is not currently supported.</exception>
		// Token: 0x06001517 RID: 5399 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001517")]
		[Address(RVA = "0xAFD0D0", Offset = "0xAFC4D0", VA = "0x10AFD0D0", Slot = "12")]
		public override object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			return null;
		}

		/// <summary>Returns the method implementation flags for this constructor.</summary>
		/// <returns>The method implementation flags for this constructor.</returns>
		// Token: 0x06001518 RID: 5400 RVA: 0x0000F240 File Offset: 0x0000D440
		[Token(Token = "0x6001518")]
		[Address(RVA = "0xAFD100", Offset = "0xAFC500", VA = "0x10AFD100", Slot = "19")]
		public override MethodImplAttributes GetMethodImplementationFlags()
		{
			return MethodImplAttributes.IL;
		}

		/// <summary>Dynamically invokes the constructor reflected by this instance with the specified arguments, under the constraints of the specified <see langword="Binder" />.</summary>
		/// <param name="obj">The object that needs to be reinitialized.</param>
		/// <param name="invokeAttr">One of the <see langword="BindingFlags" /> values that specifies the type of binding that is desired.</param>
		/// <param name="binder">A <see langword="Binder" /> that defines a set of properties and enables the binding, coercion of argument types, and invocation of members using reflection. If <paramref name="binder" /> is <see langword="null" />, then Binder.DefaultBinding is used.</param>
		/// <param name="parameters">An argument list. This is an array of arguments with the same number, order, and type as the parameters of the constructor to be invoked. If there are no parameters, this should be a null reference (<see langword="Nothing" /> in Visual Basic).</param>
		/// <param name="culture">A <see cref="T:System.Globalization.CultureInfo" /> used to govern the coercion of types. If this is null, the <see cref="T:System.Globalization.CultureInfo" /> for the current thread is used.</param>
		/// <returns>An instance of the class associated with the constructor.</returns>
		/// <exception cref="T:System.NotSupportedException">This method is not currently supported. You can retrieve the constructor using <see cref="M:System.Type.GetConstructor(System.Reflection.BindingFlags,System.Reflection.Binder,System.Reflection.CallingConventions,System.Type[],System.Reflection.ParameterModifier[])" /> and call <see cref="M:System.Reflection.ConstructorInfo.Invoke(System.Reflection.BindingFlags,System.Reflection.Binder,System.Object[],System.Globalization.CultureInfo)" /> on the returned <see cref="T:System.Reflection.ConstructorInfo" />.</exception>
		// Token: 0x06001519 RID: 5401 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001519")]
		[Address(RVA = "0xAFD180", Offset = "0xAFC580", VA = "0x10AFD180", Slot = "22")]
		public override object Invoke(object obj, BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture)
		{
			return null;
		}

		/// <summary>Dynamically invokes the constructor represented by this instance on the given object, passing along the specified parameters, and under the constraints of the given binder.</summary>
		/// <param name="invokeAttr">This must be a bit flag from <see cref="T:System.Reflection.BindingFlags" />, such as InvokeMethod, NonPublic, and so on.</param>
		/// <param name="binder">An object that enables the binding, coercion of argument types, invocation of members, and retrieval of <see langword="MemberInfo" /> objects using reflection. If binder is <see langword="null" />, the default binder is used. See <see cref="T:System.Reflection.Binder" />.</param>
		/// <param name="parameters">An argument list. This is an array of arguments with the same number, order, and type as the parameters of the constructor to be invoked. If there are no parameters this should be <see langword="null" />.</param>
		/// <param name="culture">An instance of <see cref="T:System.Globalization.CultureInfo" /> used to govern the coercion of types. If this is null, the <see cref="T:System.Globalization.CultureInfo" /> for the current thread is used. (For example, this is necessary to convert a <see cref="T:System.String" /> that represents 1000 to a <see cref="T:System.Double" /> value, since 1000 is represented differently by different cultures.)</param>
		/// <returns>The value returned by the invoked constructor.</returns>
		/// <exception cref="T:System.NotSupportedException">This method is not currently supported. You can retrieve the constructor using <see cref="M:System.Type.GetConstructor(System.Reflection.BindingFlags,System.Reflection.Binder,System.Reflection.CallingConventions,System.Type[],System.Reflection.ParameterModifier[])" /> and call <see cref="M:System.Reflection.ConstructorInfo.Invoke(System.Reflection.BindingFlags,System.Reflection.Binder,System.Object[],System.Globalization.CultureInfo)" /> on the returned <see cref="T:System.Reflection.ConstructorInfo" />.</exception>
		// Token: 0x0600151A RID: 5402 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600151A")]
		[Address(RVA = "0xAFD1B0", Offset = "0xAFC5B0", VA = "0x10AFD1B0", Slot = "41")]
		public override object Invoke(BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture)
		{
			return null;
		}

		/// <summary>Checks if the specified custom attribute type is defined.</summary>
		/// <param name="attributeType">A custom attribute type.</param>
		/// <param name="inherit">Controls inheritance of custom attributes from base classes. This parameter is ignored.</param>
		/// <returns>
		///   <see langword="true" /> if the specified custom attribute type is defined; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.NotSupportedException">This method is not currently supported. You can retrieve the constructor using <see cref="M:System.Type.GetConstructor(System.Reflection.BindingFlags,System.Reflection.Binder,System.Reflection.CallingConventions,System.Type[],System.Reflection.ParameterModifier[])" /> and call <see cref="M:System.Reflection.MemberInfo.IsDefined(System.Type,System.Boolean)" /> on the returned <see cref="T:System.Reflection.ConstructorInfo" />.</exception>
		// Token: 0x0600151B RID: 5403 RVA: 0x0000F258 File Offset: 0x0000D458
		[Token(Token = "0x600151B")]
		[Address(RVA = "0xAFD1E0", Offset = "0xAFC5E0", VA = "0x10AFD1E0", Slot = "13")]
		public override bool IsDefined(Type attributeType, bool inherit)
		{
			return default(bool);
		}
	}
}
