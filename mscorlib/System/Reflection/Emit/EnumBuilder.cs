using System;
using System.Globalization;
using Cpp2IlInjected;

namespace System.Reflection.Emit
{
	/// <summary>Describes and represents an enumeration type.</summary>
	// Token: 0x0200025E RID: 606
	[Token(Token = "0x200025E")]
	public abstract class EnumBuilder : TypeInfo
	{
		/// <summary>Retrieves the dynamic assembly that contains this enum definition.</summary>
		/// <returns>Read-only. The dynamic assembly that contains this enum definition.</returns>
		// Token: 0x17000263 RID: 611
		// (get) Token: 0x0600151C RID: 5404 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000263")]
		public override Assembly Assembly
		{
			[Token(Token = "0x600151C")]
			[Address(RVA = "0xAFF180", Offset = "0xAFE580", VA = "0x10AFF180", Slot = "24")]
			get
			{
				return null;
			}
		}

		/// <summary>Returns the full path of this enum qualified by the display name of the parent assembly.</summary>
		/// <returns>Read-only. The full path of this enum qualified by the display name of the parent assembly.</returns>
		// Token: 0x17000264 RID: 612
		// (get) Token: 0x0600151D RID: 5405 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000264")]
		public override string AssemblyQualifiedName
		{
			[Token(Token = "0x600151D")]
			[Address(RVA = "0xAFF130", Offset = "0xAFE530", VA = "0x10AFF130", Slot = "28")]
			get
			{
				return null;
			}
		}

		/// <summary>Returns the parent <see cref="T:System.Type" /> of this type which is always <see cref="T:System.Enum" />.</summary>
		/// <returns>Read-only. The parent <see cref="T:System.Type" /> of this type.</returns>
		// Token: 0x17000265 RID: 613
		// (get) Token: 0x0600151E RID: 5406 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000265")]
		public override Type BaseType
		{
			[Token(Token = "0x600151E")]
			[Address(RVA = "0xAFF1D0", Offset = "0xAFE5D0", VA = "0x10AFF1D0", Slot = "30")]
			get
			{
				return null;
			}
		}

		/// <summary>Returns the full path of this enum.</summary>
		/// <returns>Read-only. The full path of this enum.</returns>
		// Token: 0x17000266 RID: 614
		// (get) Token: 0x0600151F RID: 5407 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000266")]
		public override string FullName
		{
			[Token(Token = "0x600151F")]
			[Address(RVA = "0xAFF220", Offset = "0xAFE620", VA = "0x10AFF220", Slot = "26")]
			get
			{
				return null;
			}
		}

		/// <summary>Retrieves the dynamic module that contains this <see cref="T:System.Reflection.Emit.EnumBuilder" /> definition.</summary>
		/// <returns>Read-only. The dynamic module that contains this <see cref="T:System.Reflection.Emit.EnumBuilder" /> definition.</returns>
		// Token: 0x17000267 RID: 615
		// (get) Token: 0x06001520 RID: 5408 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000267")]
		public override Module Module
		{
			[Token(Token = "0x6001520")]
			[Address(RVA = "0xAFF270", Offset = "0xAFE670", VA = "0x10AFF270", Slot = "16")]
			get
			{
				return null;
			}
		}

		/// <summary>Returns the name of this enum.</summary>
		/// <returns>Read-only. The name of this enum.</returns>
		// Token: 0x17000268 RID: 616
		// (get) Token: 0x06001521 RID: 5409 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000268")]
		public override string Name
		{
			[Token(Token = "0x6001521")]
			[Address(RVA = "0xAFF2C0", Offset = "0xAFE6C0", VA = "0x10AFF2C0", Slot = "8")]
			get
			{
				return null;
			}
		}

		/// <summary>Returns the namespace of this enum.</summary>
		/// <returns>Read-only. The namespace of this enum.</returns>
		// Token: 0x17000269 RID: 617
		// (get) Token: 0x06001522 RID: 5410 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000269")]
		public override string Namespace
		{
			[Token(Token = "0x6001522")]
			[Address(RVA = "0xAFF310", Offset = "0xAFE710", VA = "0x10AFF310", Slot = "27")]
			get
			{
				return null;
			}
		}

		/// <summary>Calling this method always throws <see cref="T:System.NotSupportedException" />.</summary>
		/// <returns>This method is not supported. No value is returned.</returns>
		/// <exception cref="T:System.NotSupportedException">This method is not currently supported.</exception>
		// Token: 0x06001523 RID: 5411 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001523")]
		[Address(RVA = "0xAFEDB0", Offset = "0xAFE1B0", VA = "0x10AFEDB0", Slot = "103")]
		public override Type GetElementType()
		{
			return null;
		}

		/// <summary>Returns the underlying system type for this enum.</summary>
		/// <returns>Read-only. Returns the underlying system type.</returns>
		// Token: 0x1700026A RID: 618
		// (get) Token: 0x06001524 RID: 5412 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700026A")]
		public override Type UnderlyingSystemType
		{
			[Token(Token = "0x6001524")]
			[Address(RVA = "0xAFF360", Offset = "0xAFE760", VA = "0x10AFF360", Slot = "112")]
			get
			{
				return null;
			}
		}

		// Token: 0x06001525 RID: 5413 RVA: 0x0000F270 File Offset: 0x0000D470
		[Token(Token = "0x6001525")]
		[Address(RVA = "0xAFECC0", Offset = "0xAFE0C0", VA = "0x10AFECC0", Slot = "94")]
		protected override TypeAttributes GetAttributeFlagsImpl()
		{
			return TypeAttributes.NotPublic;
		}

		// Token: 0x06001526 RID: 5414 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001526")]
		[Address(RVA = "0xAFECF0", Offset = "0xAFE0F0", VA = "0x10AFECF0", Slot = "34")]
		protected override ConstructorInfo GetConstructorImpl(BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers)
		{
			return null;
		}

		/// <summary>Returns an array of <see cref="T:System.Reflection.ConstructorInfo" /> objects representing the public and non-public constructors defined for this class, as specified.</summary>
		/// <param name="bindingAttr">This must be a bit flag from <see cref="T:System.Reflection.BindingFlags" /> : <see langword="InvokeMethod" />, <see langword="NonPublic" />, and so on.</param>
		/// <returns>Returns an array of <see cref="T:System.Reflection.ConstructorInfo" /> objects representing the specified constructors defined for this class. If no constructors are defined, an empty array is returned.</returns>
		/// <exception cref="T:System.NotSupportedException">This method is not currently supported in types that are not complete.</exception>
		// Token: 0x06001527 RID: 5415 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001527")]
		[Address(RVA = "0xAFED20", Offset = "0xAFE120", VA = "0x10AFED20", Slot = "36")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
		public override ConstructorInfo[] GetConstructors(BindingFlags bindingAttr)
		{
			return null;
		}

		/// <summary>Returns all the custom attributes defined for this constructor.</summary>
		/// <param name="inherit">Specifies whether to search this member's inheritance chain to find the attributes.</param>
		/// <returns>Returns an array of objects representing all the custom attributes of the constructor represented by this <see cref="T:System.Reflection.Emit.ConstructorBuilder" /> instance.</returns>
		/// <exception cref="T:System.NotSupportedException">This method is not currently supported in types that are not complete.</exception>
		// Token: 0x06001528 RID: 5416 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001528")]
		[Address(RVA = "0xAFED80", Offset = "0xAFE180", VA = "0x10AFED80", Slot = "11")]
		public override object[] GetCustomAttributes(bool inherit)
		{
			return null;
		}

		/// <summary>Returns the custom attributes identified by the given type.</summary>
		/// <param name="attributeType">The <see langword="Type" /> object to which the custom attributes are applied.</param>
		/// <param name="inherit">Specifies whether to search this member's inheritance chain to find the attributes.</param>
		/// <returns>Returns an array of objects representing the attributes of this constructor that are of <see cref="T:System.Type" /><paramref name="attributeType" />.</returns>
		/// <exception cref="T:System.NotSupportedException">This method is not currently supported in types that are not complete.</exception>
		// Token: 0x06001529 RID: 5417 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001529")]
		[Address(RVA = "0xAFED50", Offset = "0xAFE150", VA = "0x10AFED50", Slot = "12")]
		public override object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			return null;
		}

		/// <summary>Returns the event with the specified name.</summary>
		/// <param name="name">The name of the event to get.</param>
		/// <param name="bindingAttr">This invocation attribute. This must be a bit flag from <see cref="T:System.Reflection.BindingFlags" /> : <see langword="InvokeMethod" />, <see langword="NonPublic" />, and so on.</param>
		/// <returns>Returns an <see cref="T:System.Reflection.EventInfo" /> object representing the event declared or inherited by this type with the specified name. If there are no matches, <see langword="null" /> is returned.</returns>
		/// <exception cref="T:System.NotSupportedException">This method is not currently supported in types that are not complete.</exception>
		// Token: 0x0600152A RID: 5418 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600152A")]
		[Address(RVA = "0xAFEE00", Offset = "0xAFE200", VA = "0x10AFEE00", Slot = "49")]
		public override EventInfo GetEvent(string name, BindingFlags bindingAttr)
		{
			return null;
		}

		/// <summary>Returns the field specified by the given name.</summary>
		/// <param name="name">The name of the field to get.</param>
		/// <param name="bindingAttr">This must be a bit flag from <see cref="T:System.Reflection.BindingFlags" /> : <see langword="InvokeMethod" />, <see langword="NonPublic" />, and so on.</param>
		/// <returns>Returns the <see cref="T:System.Reflection.FieldInfo" /> object representing the field declared or inherited by this type with the specified name and public or non-public modifier. If there are no matches, then null is returned.</returns>
		/// <exception cref="T:System.NotSupportedException">This method is not currently supported in types that are not complete.</exception>
		// Token: 0x0600152B RID: 5419 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600152B")]
		[Address(RVA = "0xAFEE30", Offset = "0xAFE230", VA = "0x10AFEE30", Slot = "44")]
		public override FieldInfo GetField(string name, BindingFlags bindingAttr)
		{
			return null;
		}

		/// <summary>Returns the public and non-public fields that are declared by this type.</summary>
		/// <param name="bindingAttr">This must be a bit flag from <see cref="T:System.Reflection.BindingFlags" />, such as InvokeMethod, NonPublic, and so on.</param>
		/// <returns>Returns an array of <see cref="T:System.Reflection.FieldInfo" /> objects representing the public and non-public fields declared or inherited by this type. An empty array is returned if there are no fields, as specified.</returns>
		/// <exception cref="T:System.NotSupportedException">This method is not currently supported in types that are not complete.</exception>
		// Token: 0x0600152C RID: 5420 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600152C")]
		[Address(RVA = "0xAFEE60", Offset = "0xAFE260", VA = "0x10AFEE60", Slot = "46")]
		public override FieldInfo[] GetFields(BindingFlags bindingAttr)
		{
			return null;
		}

		/// <summary>Returns an array of all the interfaces implemented on this a class and its base classes.</summary>
		/// <returns>Returns an array of <see cref="T:System.Type" /> objects representing the implemented interfaces. If none are defined, an empty array is returned.</returns>
		// Token: 0x0600152D RID: 5421 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600152D")]
		[Address(RVA = "0xAFEE90", Offset = "0xAFE290", VA = "0x10AFEE90", Slot = "47")]
		public override Type[] GetInterfaces()
		{
			return null;
		}

		// Token: 0x0600152E RID: 5422 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600152E")]
		[Address(RVA = "0xAFEEC0", Offset = "0xAFE2C0", VA = "0x10AFEEC0", Slot = "41")]
		protected override MethodInfo GetMethodImpl(string name, BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers)
		{
			return null;
		}

		/// <summary>Returns all the public and non-public methods declared or inherited by this type, as specified.</summary>
		/// <param name="bindingAttr">This must be a bit flag from <see cref="T:System.Reflection.BindingFlags" />, such as <see langword="InvokeMethod" />, <see langword="NonPublic" />, and so on.</param>
		/// <returns>Returns an array of <see cref="T:System.Reflection.MethodInfo" /> objects representing the public and non-public methods defined on this type if <paramref name="nonPublic" /> is used; otherwise, only the public methods are returned.</returns>
		/// <exception cref="T:System.NotSupportedException">This method is not currently supported in types that are not complete.</exception>
		// Token: 0x0600152F RID: 5423 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600152F")]
		[Address(RVA = "0xAFEEF0", Offset = "0xAFE2F0", VA = "0x10AFEEF0", Slot = "43")]
		public override MethodInfo[] GetMethods(BindingFlags bindingAttr)
		{
			return null;
		}

		/// <summary>Returns the specified nested type that is declared by this type.</summary>
		/// <param name="name">The <see cref="T:System.String" /> containing the name of the nested type to get.</param>
		/// <param name="bindingAttr">A bitmask comprised of one or more <see cref="T:System.Reflection.BindingFlags" /> that specify how the search is conducted.  
		///  -or-  
		///  Zero, to conduct a case-sensitive search for public methods.</param>
		/// <returns>A <see cref="T:System.Type" /> object representing the nested type that matches the specified requirements, if found; otherwise, <see langword="null" />.</returns>
		/// <exception cref="T:System.NotSupportedException">This method is not currently supported in types that are not complete.</exception>
		// Token: 0x06001530 RID: 5424 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001530")]
		[Address(RVA = "0xAFEF20", Offset = "0xAFE320", VA = "0x10AFEF20", Slot = "59")]
		public override Type GetNestedType(string name, BindingFlags bindingAttr)
		{
			return null;
		}

		/// <summary>Returns all the public and non-public properties declared or inherited by this type, as specified.</summary>
		/// <param name="bindingAttr">This invocation attribute. This must be a bit flag from <see cref="T:System.Reflection.BindingFlags" /> : <see langword="InvokeMethod" />, <see langword="NonPublic" />, and so on.</param>
		/// <returns>Returns an array of <see cref="T:System.Reflection.PropertyInfo" /> objects representing the public and non-public properties defined on this type if <paramref name="nonPublic" /> is used; otherwise, only the public properties are returned.</returns>
		/// <exception cref="T:System.NotSupportedException">This method is not currently supported in types that are not complete.</exception>
		// Token: 0x06001531 RID: 5425 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001531")]
		[Address(RVA = "0xAFEF50", Offset = "0xAFE350", VA = "0x10AFEF50", Slot = "56")]
		public override PropertyInfo[] GetProperties(BindingFlags bindingAttr)
		{
			return null;
		}

		// Token: 0x06001532 RID: 5426 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001532")]
		[Address(RVA = "0xAFEF80", Offset = "0xAFE380", VA = "0x10AFEF80", Slot = "55")]
		protected override PropertyInfo GetPropertyImpl(string name, BindingFlags bindingAttr, Binder binder, Type returnType, Type[] types, ParameterModifier[] modifiers)
		{
			return null;
		}

		// Token: 0x06001533 RID: 5427 RVA: 0x0000F288 File Offset: 0x0000D488
		[Token(Token = "0x6001533")]
		[Address(RVA = "0xAFEFB0", Offset = "0xAFE3B0", VA = "0x10AFEFB0", Slot = "106")]
		protected override bool HasElementTypeImpl()
		{
			return default(bool);
		}

		/// <summary>Invokes the specified member. The method that is to be invoked must be accessible and provide the most specific match with the specified argument list, under the contraints of the specified binder and invocation attributes.</summary>
		/// <param name="name">The name of the member to invoke. This can be a constructor, method, property, or field. A suitable invocation attribute must be specified. Note that it is possible to invoke the default member of a class by passing an empty string as the name of the member.</param>
		/// <param name="invokeAttr">The invocation attribute. This must be a bit flag from <see langword="BindingFlags" />.</param>
		/// <param name="binder">An object that enables the binding, coercion of argument types, invocation of members, and retrieval of <see langword="MemberInfo" /> objects using reflection. If binder is <see langword="null" />, the default binder is used. See <see cref="T:System.Reflection.Binder" />.</param>
		/// <param name="target">The object on which to invoke the specified member. If the member is static, this parameter is ignored.</param>
		/// <param name="args">An argument list. This is an array of objects that contains the number, order, and type of the parameters of the member to be invoked. If there are no parameters this should be null.</param>
		/// <param name="modifiers">An array of the same length as <paramref name="args" /> with elements that represent the attributes associated with the arguments of the member to be invoked. A parameter has attributes associated with it in the metadata. They are used by various interoperability services. See the metadata specs for details such as this.</param>
		/// <param name="culture">An instance of <see langword="CultureInfo" /> used to govern the coercion of types. If this is null, the <see langword="CultureInfo" /> for the current thread is used. (Note that this is necessary to, for example, convert a string that represents 1000 to a double value, since 1000 is represented differently by different cultures.)</param>
		/// <param name="namedParameters">Each parameter in the <paramref name="namedParameters" /> array gets the value in the corresponding element in the <paramref name="args" /> array. If the length of <paramref name="args" /> is greater than the length of <paramref name="namedParameters" />, the remaining argument values are passed in order.</param>
		/// <returns>Returns the return value of the invoked member.</returns>
		/// <exception cref="T:System.NotSupportedException">This method is not currently supported in types that are not complete.</exception>
		// Token: 0x06001534 RID: 5428 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001534")]
		[Address(RVA = "0xAFEFE0", Offset = "0xAFE3E0", VA = "0x10AFEFE0", Slot = "23")]
		public override object InvokeMember(string name, BindingFlags invokeAttr, Binder binder, object target, object[] args, ParameterModifier[] modifiers, CultureInfo culture, string[] namedParameters)
		{
			return null;
		}

		// Token: 0x06001535 RID: 5429 RVA: 0x0000F2A0 File Offset: 0x0000D4A0
		[Token(Token = "0x6001535")]
		[Address(RVA = "0xAFF010", Offset = "0xAFE410", VA = "0x10AFF010", Slot = "95")]
		protected override bool IsArrayImpl()
		{
			return default(bool);
		}

		// Token: 0x06001536 RID: 5430 RVA: 0x0000F2B8 File Offset: 0x0000D4B8
		[Token(Token = "0x6001536")]
		[Address(RVA = "0xAFF040", Offset = "0xAFE440", VA = "0x10AFF040", Slot = "96")]
		protected override bool IsByRefImpl()
		{
			return default(bool);
		}

		// Token: 0x06001537 RID: 5431 RVA: 0x0000F2D0 File Offset: 0x0000D4D0
		[Token(Token = "0x6001537")]
		[Address(RVA = "0xAFF070", Offset = "0xAFE470", VA = "0x10AFF070", Slot = "99")]
		protected override bool IsCOMObjectImpl()
		{
			return default(bool);
		}

		/// <summary>Checks if the specified custom attribute type is defined.</summary>
		/// <param name="attributeType">The <see langword="Type" /> object to which the custom attributes are applied.</param>
		/// <param name="inherit">Specifies whether to search this member's inheritance chain to find the attributes.</param>
		/// <returns>
		///   <see langword="true" /> if one or more instance of <paramref name="attributeType" /> is defined on this member; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.NotSupportedException">This method is not currently supported in types that are not complete.</exception>
		// Token: 0x06001538 RID: 5432 RVA: 0x0000F2E8 File Offset: 0x0000D4E8
		[Token(Token = "0x6001538")]
		[Address(RVA = "0xAFF0A0", Offset = "0xAFE4A0", VA = "0x10AFF0A0", Slot = "13")]
		public override bool IsDefined(Type attributeType, bool inherit)
		{
			return default(bool);
		}

		// Token: 0x06001539 RID: 5433 RVA: 0x0000F300 File Offset: 0x0000D500
		[Token(Token = "0x6001539")]
		[Address(RVA = "0xAFF0D0", Offset = "0xAFE4D0", VA = "0x10AFF0D0", Slot = "97")]
		protected override bool IsPointerImpl()
		{
			return default(bool);
		}

		// Token: 0x0600153A RID: 5434 RVA: 0x0000F318 File Offset: 0x0000D518
		[Token(Token = "0x600153A")]
		[Address(RVA = "0xAFF100", Offset = "0xAFE500", VA = "0x10AFF100", Slot = "98")]
		protected override bool IsPrimitiveImpl()
		{
			return default(bool);
		}
	}
}
