using System;
using System.Globalization;
using Cpp2IlInjected;

namespace System.Reflection.Emit
{
	/// <summary>Defines and creates new instances of classes during run time.</summary>
	// Token: 0x02000269 RID: 617
	[Token(Token = "0x2000269")]
	public abstract class TypeBuilder : TypeInfo
	{
		/// <summary>Retrieves the dynamic assembly that contains this type definition.</summary>
		/// <returns>Read-only. Retrieves the dynamic assembly that contains this type definition.</returns>
		// Token: 0x17000285 RID: 645
		// (get) Token: 0x06001581 RID: 5505 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000285")]
		public override Assembly Assembly
		{
			[Token(Token = "0x6001581")]
			[Address(RVA = "0xB0B9E0", Offset = "0xB0ADE0", VA = "0x10B0B9E0", Slot = "24")]
			get
			{
				return null;
			}
		}

		/// <summary>Returns the full name of this type qualified by the display name of the assembly.</summary>
		/// <returns>Read-only. The full name of this type qualified by the display name of the assembly.</returns>
		// Token: 0x17000286 RID: 646
		// (get) Token: 0x06001582 RID: 5506 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000286")]
		public override string AssemblyQualifiedName
		{
			[Token(Token = "0x6001582")]
			[Address(RVA = "0xB0B990", Offset = "0xB0AD90", VA = "0x10B0B990", Slot = "28")]
			get
			{
				return null;
			}
		}

		/// <summary>Retrieves the base type of this type.</summary>
		/// <returns>Read-only. Retrieves the base type of this type.</returns>
		// Token: 0x17000287 RID: 647
		// (get) Token: 0x06001583 RID: 5507 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000287")]
		public override Type BaseType
		{
			[Token(Token = "0x6001583")]
			[Address(RVA = "0xB0BA30", Offset = "0xB0AE30", VA = "0x10B0BA30", Slot = "30")]
			get
			{
				return null;
			}
		}

		/// <summary>Retrieves the full path of this type.</summary>
		/// <returns>Read-only. Retrieves the full path of this type.</returns>
		// Token: 0x17000288 RID: 648
		// (get) Token: 0x06001584 RID: 5508 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000288")]
		public override string FullName
		{
			[Token(Token = "0x6001584")]
			[Address(RVA = "0xB0BA80", Offset = "0xB0AE80", VA = "0x10B0BA80", Slot = "26")]
			get
			{
				return null;
			}
		}

		/// <summary>Retrieves the dynamic module that contains this type definition.</summary>
		/// <returns>Read-only. Retrieves the dynamic module that contains this type definition.</returns>
		// Token: 0x17000289 RID: 649
		// (get) Token: 0x06001585 RID: 5509 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000289")]
		public override Module Module
		{
			[Token(Token = "0x6001585")]
			[Address(RVA = "0xB0BAD0", Offset = "0xB0AED0", VA = "0x10B0BAD0", Slot = "16")]
			get
			{
				return null;
			}
		}

		/// <summary>Retrieves the name of this type.</summary>
		/// <returns>Read-only. Retrieves the <see cref="T:System.String" /> name of this type.</returns>
		// Token: 0x1700028A RID: 650
		// (get) Token: 0x06001586 RID: 5510 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700028A")]
		public override string Name
		{
			[Token(Token = "0x6001586")]
			[Address(RVA = "0xB0BB20", Offset = "0xB0AF20", VA = "0x10B0BB20", Slot = "8")]
			get
			{
				return null;
			}
		}

		/// <summary>Retrieves the namespace where this <see langword="TypeBuilder" /> is defined.</summary>
		/// <returns>Read-only. Retrieves the namespace where this <see langword="TypeBuilder" /> is defined.</returns>
		// Token: 0x1700028B RID: 651
		// (get) Token: 0x06001587 RID: 5511 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700028B")]
		public override string Namespace
		{
			[Token(Token = "0x6001587")]
			[Address(RVA = "0xB0BB70", Offset = "0xB0AF70", VA = "0x10B0BB70", Slot = "27")]
			get
			{
				return null;
			}
		}

		/// <summary>Calling this method always throws <see cref="T:System.NotSupportedException" />.</summary>
		/// <returns>This method is not supported. No value is returned.</returns>
		/// <exception cref="T:System.NotSupportedException">This method is not supported.</exception>
		// Token: 0x06001588 RID: 5512 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001588")]
		[Address(RVA = "0xB0B610", Offset = "0xB0AA10", VA = "0x10B0B610", Slot = "103")]
		public override Type GetElementType()
		{
			return null;
		}

		/// <summary>Returns the underlying system type for this <see langword="TypeBuilder" />.</summary>
		/// <returns>Read-only. Returns the underlying system type.</returns>
		/// <exception cref="T:System.InvalidOperationException">This type is an enumeration, but there is no underlying system type.</exception>
		// Token: 0x1700028C RID: 652
		// (get) Token: 0x06001589 RID: 5513 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700028C")]
		public override Type UnderlyingSystemType
		{
			[Token(Token = "0x6001589")]
			[Address(RVA = "0xB0BBC0", Offset = "0xB0AFC0", VA = "0x10B0BBC0", Slot = "112")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600158A RID: 5514 RVA: 0x0000F4F8 File Offset: 0x0000D6F8
		[Token(Token = "0x600158A")]
		[Address(RVA = "0xB0B520", Offset = "0xB0A920", VA = "0x10B0B520", Slot = "94")]
		protected override TypeAttributes GetAttributeFlagsImpl()
		{
			return TypeAttributes.NotPublic;
		}

		// Token: 0x0600158B RID: 5515 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600158B")]
		[Address(RVA = "0xB0B550", Offset = "0xB0A950", VA = "0x10B0B550", Slot = "34")]
		protected override ConstructorInfo GetConstructorImpl(BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers)
		{
			return null;
		}

		/// <summary>Returns an array of <see cref="T:System.Reflection.ConstructorInfo" /> objects representing the public and non-public constructors defined for this class, as specified.</summary>
		/// <param name="bindingAttr">This must be a bit flag from <see cref="T:System.Reflection.BindingFlags" /> as in <see langword="InvokeMethod" />, <see langword="NonPublic" />, and so on.</param>
		/// <returns>Returns an array of <see cref="T:System.Reflection.ConstructorInfo" /> objects representing the specified constructors defined for this class. If no constructors are defined, an empty array is returned.</returns>
		/// <exception cref="T:System.NotSupportedException">This method is not implemented for incomplete types.</exception>
		// Token: 0x0600158C RID: 5516 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600158C")]
		[Address(RVA = "0xB0B580", Offset = "0xB0A980", VA = "0x10B0B580", Slot = "36")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
		public override ConstructorInfo[] GetConstructors(BindingFlags bindingAttr)
		{
			return null;
		}

		/// <summary>Returns all the custom attributes defined for this type.</summary>
		/// <param name="inherit">Specifies whether to search this member's inheritance chain to find the attributes.</param>
		/// <returns>Returns an array of objects representing all the custom attributes of this type.</returns>
		/// <exception cref="T:System.NotSupportedException">This method is not currently supported for incomplete types. Retrieve the type using <see cref="M:System.Type.GetType" /> and call <see cref="M:System.Reflection.MemberInfo.GetCustomAttributes(System.Boolean)" /> on the returned <see cref="T:System.Type" />.</exception>
		// Token: 0x0600158D RID: 5517 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600158D")]
		[Address(RVA = "0xB0B5B0", Offset = "0xB0A9B0", VA = "0x10B0B5B0", Slot = "11")]
		public override object[] GetCustomAttributes(bool inherit)
		{
			return null;
		}

		/// <summary>Returns all the custom attributes of the current type that are assignable to a specified type.</summary>
		/// <param name="attributeType">The type of attribute to search for. Only attributes that are assignable to this type are returned.</param>
		/// <param name="inherit">Specifies whether to search this member's inheritance chain to find the attributes.</param>
		/// <returns>An array of custom attributes defined on the current type.</returns>
		/// <exception cref="T:System.NotSupportedException">This method is not currently supported for incomplete types. Retrieve the type using <see cref="M:System.Type.GetType" /> and call <see cref="M:System.Reflection.MemberInfo.GetCustomAttributes(System.Boolean)" /> on the returned <see cref="T:System.Type" />.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="attributeType" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The type must be a type provided by the underlying runtime system.</exception>
		// Token: 0x0600158E RID: 5518 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600158E")]
		[Address(RVA = "0xB0B5E0", Offset = "0xB0A9E0", VA = "0x10B0B5E0", Slot = "12")]
		public override object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			return null;
		}

		/// <summary>Returns the event with the specified name.</summary>
		/// <param name="name">The name of the event to search for.</param>
		/// <param name="bindingAttr">A bitwise combination of <see cref="T:System.Reflection.BindingFlags" /> values that limits the search.</param>
		/// <returns>An <see cref="T:System.Reflection.EventInfo" /> object representing the event declared or inherited by this type with the specified name, or <see langword="null" /> if there are no matches.</returns>
		/// <exception cref="T:System.NotSupportedException">This method is not implemented for incomplete types.</exception>
		// Token: 0x0600158F RID: 5519 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600158F")]
		[Address(RVA = "0xB0B660", Offset = "0xB0AA60", VA = "0x10B0B660", Slot = "49")]
		public override EventInfo GetEvent(string name, BindingFlags bindingAttr)
		{
			return null;
		}

		/// <summary>Returns the field specified by the given name.</summary>
		/// <param name="name">The name of the field to get.</param>
		/// <param name="bindingAttr">This must be a bit flag from <see cref="T:System.Reflection.BindingFlags" /> as in <see langword="InvokeMethod" />, <see langword="NonPublic" />, and so on.</param>
		/// <returns>Returns the <see cref="T:System.Reflection.FieldInfo" /> object representing the field declared or inherited by this type with the specified name and public or non-public modifier. If there are no matches then <see langword="null" /> is returned.</returns>
		/// <exception cref="T:System.NotSupportedException">This method is not implemented for incomplete types.</exception>
		// Token: 0x06001590 RID: 5520 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001590")]
		[Address(RVA = "0xB0B690", Offset = "0xB0AA90", VA = "0x10B0B690", Slot = "44")]
		public override FieldInfo GetField(string name, BindingFlags bindingAttr)
		{
			return null;
		}

		/// <summary>Returns the public and non-public fields that are declared by this type.</summary>
		/// <param name="bindingAttr">This must be a bit flag from <see cref="T:System.Reflection.BindingFlags" /> : <see langword="InvokeMethod" />, <see langword="NonPublic" />, and so on.</param>
		/// <returns>Returns an array of <see cref="T:System.Reflection.FieldInfo" /> objects representing the public and non-public fields declared or inherited by this type. An empty array is returned if there are no fields, as specified.</returns>
		/// <exception cref="T:System.NotSupportedException">This method is not implemented for incomplete types.</exception>
		// Token: 0x06001591 RID: 5521 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001591")]
		[Address(RVA = "0xB0B6C0", Offset = "0xB0AAC0", VA = "0x10B0B6C0", Slot = "46")]
		public override FieldInfo[] GetFields(BindingFlags bindingAttr)
		{
			return null;
		}

		/// <summary>Returns an array of all the interfaces implemented on this type and its base types.</summary>
		/// <returns>Returns an array of <see cref="T:System.Type" /> objects representing the implemented interfaces. If none are defined, an empty array is returned.</returns>
		// Token: 0x06001592 RID: 5522 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001592")]
		[Address(RVA = "0xB0B6F0", Offset = "0xB0AAF0", VA = "0x10B0B6F0", Slot = "47")]
		public override Type[] GetInterfaces()
		{
			return null;
		}

		// Token: 0x06001593 RID: 5523 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001593")]
		[Address(RVA = "0xB0B720", Offset = "0xB0AB20", VA = "0x10B0B720", Slot = "41")]
		protected override MethodInfo GetMethodImpl(string name, BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers)
		{
			return null;
		}

		/// <summary>Returns all the public and non-public methods declared or inherited by this type, as specified.</summary>
		/// <param name="bindingAttr">This must be a bit flag from <see cref="T:System.Reflection.BindingFlags" /> as in <see langword="InvokeMethod" />, <see langword="NonPublic" />, and so on.</param>
		/// <returns>Returns an array of <see cref="T:System.Reflection.MethodInfo" /> objects representing the public and non-public methods defined on this type if <paramref name="nonPublic" /> is used; otherwise, only the public methods are returned.</returns>
		/// <exception cref="T:System.NotSupportedException">This method is not implemented for incomplete types.</exception>
		// Token: 0x06001594 RID: 5524 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001594")]
		[Address(RVA = "0xB0B750", Offset = "0xB0AB50", VA = "0x10B0B750", Slot = "43")]
		public override MethodInfo[] GetMethods(BindingFlags bindingAttr)
		{
			return null;
		}

		/// <summary>Returns the public and non-public nested types that are declared by this type.</summary>
		/// <param name="name">The <see cref="T:System.String" /> containing the name of the nested type to get.</param>
		/// <param name="bindingAttr">A bitmask comprised of one or more <see cref="T:System.Reflection.BindingFlags" /> that specify how the search is conducted.  
		///  -or-  
		///  Zero, to conduct a case-sensitive search for public methods.</param>
		/// <returns>A <see cref="T:System.Type" /> object representing the nested type that matches the specified requirements, if found; otherwise, <see langword="null" />.</returns>
		/// <exception cref="T:System.NotSupportedException">This method is not implemented for incomplete types.</exception>
		// Token: 0x06001595 RID: 5525 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001595")]
		[Address(RVA = "0xB0B780", Offset = "0xB0AB80", VA = "0x10B0B780", Slot = "59")]
		public override Type GetNestedType(string name, BindingFlags bindingAttr)
		{
			return null;
		}

		/// <summary>Returns all the public and non-public properties declared or inherited by this type, as specified.</summary>
		/// <param name="bindingAttr">This invocation attribute. This must be a bit flag from <see cref="T:System.Reflection.BindingFlags" /> : <see langword="InvokeMethod" />, <see langword="NonPublic" />, and so on.</param>
		/// <returns>Returns an array of <see langword="PropertyInfo" /> objects representing the public and non-public properties defined on this type if <paramref name="nonPublic" /> is used; otherwise, only the public properties are returned.</returns>
		/// <exception cref="T:System.NotSupportedException">This method is not implemented for incomplete types.</exception>
		// Token: 0x06001596 RID: 5526 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001596")]
		[Address(RVA = "0xB0B7B0", Offset = "0xB0ABB0", VA = "0x10B0B7B0", Slot = "56")]
		public override PropertyInfo[] GetProperties(BindingFlags bindingAttr)
		{
			return null;
		}

		// Token: 0x06001597 RID: 5527 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001597")]
		[Address(RVA = "0xB0B7E0", Offset = "0xB0ABE0", VA = "0x10B0B7E0", Slot = "55")]
		protected override PropertyInfo GetPropertyImpl(string name, BindingFlags bindingAttr, Binder binder, Type returnType, Type[] types, ParameterModifier[] modifiers)
		{
			return null;
		}

		// Token: 0x06001598 RID: 5528 RVA: 0x0000F510 File Offset: 0x0000D710
		[Token(Token = "0x6001598")]
		[Address(RVA = "0xB0B810", Offset = "0xB0AC10", VA = "0x10B0B810", Slot = "106")]
		protected override bool HasElementTypeImpl()
		{
			return default(bool);
		}

		/// <summary>Invokes the specified member. The method that is to be invoked must be accessible and provide the most specific match with the specified argument list, under the constraints of the specified binder and invocation attributes.</summary>
		/// <param name="name">The name of the member to invoke. This can be a constructor, method, property, or field. A suitable invocation attribute must be specified. Note that it is possible to invoke the default member of a class by passing an empty string as the name of the member.</param>
		/// <param name="invokeAttr">The invocation attribute. This must be a bit flag from <see langword="BindingFlags" />.</param>
		/// <param name="binder">An object that enables the binding, coercion of argument types, invocation of members, and retrieval of <see langword="MemberInfo" /> objects using reflection. If binder is <see langword="null" />, the default binder is used. See <see cref="T:System.Reflection.Binder" />.</param>
		/// <param name="target">The object on which to invoke the specified member. If the member is static, this parameter is ignored.</param>
		/// <param name="args">An argument list. This is an array of Objects that contains the number, order, and type of the parameters of the member to be invoked. If there are no parameters this should be null.</param>
		/// <param name="modifiers">An array of the same length as <paramref name="args" /> with elements that represent the attributes associated with the arguments of the member to be invoked. A parameter has attributes associated with it in the metadata. They are used by various interoperability services. See the metadata specs for more details.</param>
		/// <param name="culture">An instance of <see langword="CultureInfo" /> used to govern the coercion of types. If this is null, the <see langword="CultureInfo" /> for the current thread is used. (Note that this is necessary to, for example, convert a String that represents 1000 to a Double value, since 1000 is represented differently by different cultures.)</param>
		/// <param name="namedParameters">Each parameter in the <paramref name="namedParameters" /> array gets the value in the corresponding element in the <paramref name="args" /> array. If the length of <paramref name="args" /> is greater than the length of <paramref name="namedParameters" />, the remaining argument values are passed in order.</param>
		/// <returns>Returns the return value of the invoked member.</returns>
		/// <exception cref="T:System.NotSupportedException">This method is not currently supported for incomplete types.</exception>
		// Token: 0x06001599 RID: 5529 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001599")]
		[Address(RVA = "0xB0B840", Offset = "0xB0AC40", VA = "0x10B0B840", Slot = "23")]
		public override object InvokeMember(string name, BindingFlags invokeAttr, Binder binder, object target, object[] args, ParameterModifier[] modifiers, CultureInfo culture, string[] namedParameters)
		{
			return null;
		}

		// Token: 0x0600159A RID: 5530 RVA: 0x0000F528 File Offset: 0x0000D728
		[Token(Token = "0x600159A")]
		[Address(RVA = "0xB0B870", Offset = "0xB0AC70", VA = "0x10B0B870", Slot = "95")]
		protected override bool IsArrayImpl()
		{
			return default(bool);
		}

		// Token: 0x0600159B RID: 5531 RVA: 0x0000F540 File Offset: 0x0000D740
		[Token(Token = "0x600159B")]
		[Address(RVA = "0xB0B8A0", Offset = "0xB0ACA0", VA = "0x10B0B8A0", Slot = "96")]
		protected override bool IsByRefImpl()
		{
			return default(bool);
		}

		// Token: 0x0600159C RID: 5532 RVA: 0x0000F558 File Offset: 0x0000D758
		[Token(Token = "0x600159C")]
		[Address(RVA = "0xB0B8D0", Offset = "0xB0ACD0", VA = "0x10B0B8D0", Slot = "99")]
		protected override bool IsCOMObjectImpl()
		{
			return default(bool);
		}

		/// <summary>Determines whether a custom attribute is applied to the current type.</summary>
		/// <param name="attributeType">The type of attribute to search for. Only attributes that are assignable to this type are returned.</param>
		/// <param name="inherit">Specifies whether to search this member's inheritance chain to find the attributes.</param>
		/// <returns>
		///   <see langword="true" /> if one or more instances of <paramref name="attributeType" />, or an attribute derived from <paramref name="attributeType" />, is defined on this type; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.NotSupportedException">This method is not currently supported for incomplete types. Retrieve the type using <see cref="M:System.Type.GetType" /> and call <see cref="M:System.Reflection.MemberInfo.IsDefined(System.Type,System.Boolean)" /> on the returned <see cref="T:System.Type" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="attributeType" /> is not defined.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="attributeType" /> is <see langword="null" />.</exception>
		// Token: 0x0600159D RID: 5533 RVA: 0x0000F570 File Offset: 0x0000D770
		[Token(Token = "0x600159D")]
		[Address(RVA = "0xB0B900", Offset = "0xB0AD00", VA = "0x10B0B900", Slot = "13")]
		public override bool IsDefined(Type attributeType, bool inherit)
		{
			return default(bool);
		}

		// Token: 0x0600159E RID: 5534 RVA: 0x0000F588 File Offset: 0x0000D788
		[Token(Token = "0x600159E")]
		[Address(RVA = "0xB0B930", Offset = "0xB0AD30", VA = "0x10B0B930", Slot = "97")]
		protected override bool IsPointerImpl()
		{
			return default(bool);
		}

		// Token: 0x0600159F RID: 5535 RVA: 0x0000F5A0 File Offset: 0x0000D7A0
		[Token(Token = "0x600159F")]
		[Address(RVA = "0xB0B960", Offset = "0xB0AD60", VA = "0x10B0B960", Slot = "98")]
		protected override bool IsPrimitiveImpl()
		{
			return default(bool);
		}

		/// <summary>Represents that total size for the type is not specified.</summary>
		// Token: 0x04000B58 RID: 2904
		[Token(Token = "0x4000B58")]
		public const int UnspecifiedTypeSize = 0;
	}
}
