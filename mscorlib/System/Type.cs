using System;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Represents type declarations: class types, interface types, array types, value types, enumeration types, type parameters, generic type definitions, and open or closed constructed generic types.</summary>
	// Token: 0x02000146 RID: 326
	[Token(Token = "0x2000146")]
	[ComDefaultInterface(typeof(_Type))]
	[Attribute(Name = "ClassInterfaceAttribute", RVA = "0x4D0B0", Offset = "0x4C4B0")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x4D0B0", Offset = "0x4C4B0")]
	[Serializable]
	public abstract class Type : MemberInfo, _Type
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Type" /> class.</summary>
		// Token: 0x06000C7B RID: 3195 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C7B")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		protected Type()
		{
		}

		/// <summary>Gets a <see cref="T:System.Reflection.MemberTypes" /> value indicating that this member is a type or a nested type.</summary>
		/// <returns>A <see cref="T:System.Reflection.MemberTypes" /> value indicating that this member is a type or a nested type.</returns>
		// Token: 0x1700010A RID: 266
		// (get) Token: 0x06000C7C RID: 3196 RVA: 0x0000AE48 File Offset: 0x00009048
		[Token(Token = "0x1700010A")]
		public override MemberTypes MemberType
		{
			[Token(Token = "0x6000C7C")]
			[Address(RVA = "0x823C40", Offset = "0x823040", VA = "0x10823C40", Slot = "7")]
			get
			{
				return (MemberTypes)0;
			}
		}

		/// <summary>Gets the type that declares the current nested type or generic type parameter.</summary>
		/// <returns>A <see cref="T:System.Type" /> object representing the enclosing type, if the current type is a nested type; or the generic type definition, if the current type is a type parameter of a generic type; or the type that declares the generic method, if the current type is a type parameter of a generic method; otherwise, <see langword="null" />.</returns>
		// Token: 0x1700010B RID: 267
		// (get) Token: 0x06000C7D RID: 3197 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700010B")]
		public override Type DeclaringType
		{
			[Token(Token = "0x6000C7D")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "9")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets a <see cref="T:System.Reflection.MethodBase" /> that represents the declaring method, if the current <see cref="T:System.Type" /> represents a type parameter of a generic method.</summary>
		/// <returns>If the current <see cref="T:System.Type" /> represents a type parameter of a generic method, a <see cref="T:System.Reflection.MethodBase" /> that represents declaring method; otherwise, <see langword="null" />.</returns>
		// Token: 0x1700010C RID: 268
		// (get) Token: 0x06000C7E RID: 3198 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700010C")]
		public virtual MethodBase DeclaringMethod
		{
			[Token(Token = "0x6000C7E")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "17")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the class object that was used to obtain this member.</summary>
		/// <returns>The <see langword="Type" /> object through which this <see cref="T:System.Type" /> object was obtained.</returns>
		// Token: 0x1700010D RID: 269
		// (get) Token: 0x06000C7F RID: 3199 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700010D")]
		public override Type ReflectedType
		{
			[Token(Token = "0x6000C7F")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "10")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the type with the specified name, specifying whether to throw an exception if the type is not found, and optionally providing custom methods to resolve the assembly and the type.</summary>
		/// <param name="typeName">The name of the type to get. If the <paramref name="typeResolver" /> parameter is provided, the type name can be any string that <paramref name="typeResolver" /> is capable of resolving. If the <paramref name="assemblyResolver" /> parameter is provided or if standard type resolution is used, <paramref name="typeName" /> must be an assembly-qualified name (see <see cref="P:System.Type.AssemblyQualifiedName" />), unless the type is in the currently executing assembly or in Mscorlib.dll, in which case it is sufficient to supply the type name qualified by its namespace.</param>
		/// <param name="assemblyResolver">A method that locates and returns the assembly that is specified in <paramref name="typeName" />. The assembly name is passed to <paramref name="assemblyResolver" /> as an <see cref="T:System.Reflection.AssemblyName" /> object. If <paramref name="typeName" /> does not contain the name of an assembly, <paramref name="assemblyResolver" /> is not called. If <paramref name="assemblyResolver" /> is not supplied, standard assembly resolution is performed.  
		///  Caution   Do not pass methods from unknown or untrusted callers. Doing so could result in elevation of privilege for malicious code. Use only methods that you provide or that you are familiar with.</param>
		/// <param name="typeResolver">A method that locates and returns the type that is specified by <paramref name="typeName" /> from the assembly that is returned by <paramref name="assemblyResolver" /> or by standard assembly resolution. If no assembly is provided, the method can provide one. The method also takes a parameter that specifies whether to perform a case-insensitive search; <see langword="false" /> is passed to that parameter.  
		///  Caution   Do not pass methods from unknown or untrusted callers.</param>
		/// <param name="throwOnError">
		///   <see langword="true" /> to throw an exception if the type cannot be found; <see langword="false" /> to return <see langword="null" />. Specifying <see langword="false" /> also suppresses some other exception conditions, but not all of them. See the Exceptions section.</param>
		/// <returns>The type with the specified name. If the type is not found, the <paramref name="throwOnError" /> parameter specifies whether <see langword="null" /> is returned or an exception is thrown. In some cases, an exception is thrown regardless of the value of <paramref name="throwOnError" />. See the Exceptions section.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="typeName" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Reflection.TargetInvocationException">A class initializer is invoked and throws an exception.</exception>
		/// <exception cref="T:System.TypeLoadException">
		///   <paramref name="throwOnError" /> is <see langword="true" /> and the type is not found.  
		/// -or-  
		/// <paramref name="throwOnError" /> is <see langword="true" /> and <paramref name="typeName" /> contains invalid characters, such as an embedded tab.  
		/// -or-  
		/// <paramref name="throwOnError" /> is <see langword="true" /> and <paramref name="typeName" /> is an empty string.  
		/// -or-  
		/// <paramref name="throwOnError" /> is <see langword="true" /> and <paramref name="typeName" /> represents an array type with an invalid size.  
		/// -or-  
		/// <paramref name="typeName" /> represents an array of <see cref="T:System.TypedReference" />.</exception>
		/// <exception cref="T:System.ArgumentException">An error occurs when <paramref name="typeName" /> is parsed into a type name and an assembly name (for example, when the simple type name includes an unescaped special character).  
		///  -or-  
		///  <paramref name="throwOnError" /> is <see langword="true" /> and <paramref name="typeName" /> contains invalid syntax (for example, "MyType[,*,]").  
		///  -or-  
		///  <paramref name="typeName" /> represents a generic type that has a pointer type, a <see langword="ByRef" /> type, or <see cref="T:System.Void" /> as one of its type arguments.  
		///  -or-  
		///  <paramref name="typeName" /> represents a generic type that has an incorrect number of type arguments.  
		///  -or-  
		///  <paramref name="typeName" /> represents a generic type, and one of its type arguments does not satisfy the constraints for the corresponding type parameter.</exception>
		/// <exception cref="T:System.IO.FileNotFoundException">
		///   <paramref name="throwOnError" /> is <see langword="true" /> and the assembly or one of its dependencies was not found.  
		/// -or-  
		/// <paramref name="typeName" /> contains an invalid assembly name.  
		/// -or-  
		/// <paramref name="typeName" /> is a valid assembly name without a type name.</exception>
		/// <exception cref="T:System.IO.FileLoadException">The assembly or one of its dependencies was found, but could not be loaded.</exception>
		/// <exception cref="T:System.BadImageFormatException">The assembly or one of its dependencies is not valid.  
		///  -or-  
		///  The assembly was compiled with a later version of the common language runtime than the version that is currently loaded.</exception>
		// Token: 0x06000C80 RID: 3200 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000C80")]
		[Address(RVA = "0x9E7060", Offset = "0x9E6460", VA = "0x109E7060")]
		public static Type GetType(string typeName, Func<AssemblyName, Assembly> assemblyResolver, Func<Assembly, string, bool, Type> typeResolver, bool throwOnError)
		{
			return null;
		}

		/// <summary>Returns a <see cref="T:System.Type" /> object that represents a pointer to the current type.</summary>
		/// <returns>A <see cref="T:System.Type" /> object that represents a pointer to the current type.</returns>
		/// <exception cref="T:System.NotSupportedException">The invoked method is not supported in the base class.</exception>
		/// <exception cref="T:System.TypeLoadException">The current type is <see cref="T:System.TypedReference" />.  
		///  -or-  
		///  The current type is a <see langword="ByRef" /> type. That is, <see cref="P:System.Type.IsByRef" /> returns <see langword="true" />.</exception>
		// Token: 0x06000C81 RID: 3201 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000C81")]
		[Address(RVA = "0x9E7E60", Offset = "0x9E7260", VA = "0x109E7E60", Slot = "18")]
		public virtual Type MakePointerType()
		{
			return null;
		}

		/// <summary>Returns a <see cref="T:System.Type" /> object that represents the current type when passed as a <see langword="ref" /> parameter (<see langword="ByRef" /> parameter in Visual Basic).</summary>
		/// <returns>A <see cref="T:System.Type" /> object that represents the current type when passed as a <see langword="ref" /> parameter (<see langword="ByRef" /> parameter in Visual Basic).</returns>
		/// <exception cref="T:System.NotSupportedException">The invoked method is not supported in the base class.</exception>
		/// <exception cref="T:System.TypeLoadException">The current type is <see cref="T:System.TypedReference" />.  
		///  -or-  
		///  The current type is a <see langword="ByRef" /> type. That is, <see cref="P:System.Type.IsByRef" /> returns <see langword="true" />.</exception>
		// Token: 0x06000C82 RID: 3202 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000C82")]
		[Address(RVA = "0x9E7DB0", Offset = "0x9E71B0", VA = "0x109E7DB0", Slot = "19")]
		public virtual Type MakeByRefType()
		{
			return null;
		}

		/// <summary>Returns a <see cref="T:System.Type" /> object representing a one-dimensional array of the current type, with a lower bound of zero.</summary>
		/// <returns>A <see cref="T:System.Type" /> object representing a one-dimensional array of the current type, with a lower bound of zero.</returns>
		/// <exception cref="T:System.NotSupportedException">The invoked method is not supported in the base class. Derived classes must provide an implementation.</exception>
		/// <exception cref="T:System.TypeLoadException">The current type is <see cref="T:System.TypedReference" />.  
		///  -or-  
		///  The current type is a <see langword="ByRef" /> type. That is, <see cref="P:System.Type.IsByRef" /> returns <see langword="true" />.</exception>
		// Token: 0x06000C83 RID: 3203 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000C83")]
		[Address(RVA = "0x9E7D10", Offset = "0x9E7110", VA = "0x109E7D10", Slot = "20")]
		public virtual Type MakeArrayType()
		{
			return null;
		}

		/// <summary>Returns a <see cref="T:System.Type" /> object representing an array of the current type, with the specified number of dimensions.</summary>
		/// <param name="rank">The number of dimensions for the array. This number must be less than or equal to 32.</param>
		/// <returns>An object representing an array of the current type, with the specified number of dimensions.</returns>
		/// <exception cref="T:System.IndexOutOfRangeException">
		///   <paramref name="rank" /> is invalid. For example, 0 or negative.</exception>
		/// <exception cref="T:System.NotSupportedException">The invoked method is not supported in the base class.</exception>
		/// <exception cref="T:System.TypeLoadException">The current type is <see cref="T:System.TypedReference" />.  
		///  -or-  
		///  The current type is a <see langword="ByRef" /> type. That is, <see cref="P:System.Type.IsByRef" /> returns <see langword="true" />.  
		///  -or-  
		///  <paramref name="rank" /> is greater than 32.</exception>
		// Token: 0x06000C84 RID: 3204 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000C84")]
		[Address(RVA = "0x9E7D60", Offset = "0x9E7160", VA = "0x109E7D60", Slot = "21")]
		public virtual Type MakeArrayType(int rank)
		{
			return null;
		}

		/// <summary>Gets the underlying type code of the specified <see cref="T:System.Type" />.</summary>
		/// <param name="type">The type whose underlying type code to get.</param>
		/// <returns>The code of the underlying type, or <see cref="F:System.TypeCode.Empty" /> if <paramref name="type" /> is <see langword="null" />.</returns>
		// Token: 0x06000C85 RID: 3205 RVA: 0x0000AE60 File Offset: 0x00009060
		[Token(Token = "0x6000C85")]
		[Address(RVA = "0x9E6BB0", Offset = "0x9E5FB0", VA = "0x109E6BB0")]
		public static TypeCode GetTypeCode(Type type)
		{
			return TypeCode.Empty;
		}

		/// <summary>Returns the underlying type code of this <see cref="T:System.Type" /> instance.</summary>
		/// <returns>The type code of the underlying type.</returns>
		// Token: 0x06000C86 RID: 3206 RVA: 0x0000AE78 File Offset: 0x00009078
		[Token(Token = "0x6000C86")]
		[Address(RVA = "0x9E6A70", Offset = "0x9E5E70", VA = "0x109E6A70", Slot = "22")]
		protected virtual TypeCode GetTypeCodeImpl()
		{
			return TypeCode.Empty;
		}

		/// <summary>Gets a reference to the default binder, which implements internal rules for selecting the appropriate members to be called by <see cref="M:System.Type.InvokeMember(System.String,System.Reflection.BindingFlags,System.Reflection.Binder,System.Object,System.Object[],System.Reflection.ParameterModifier[],System.Globalization.CultureInfo,System.String[])" />.</summary>
		/// <returns>A reference to the default binder used by the system.</returns>
		// Token: 0x1700010E RID: 270
		// (get) Token: 0x06000C87 RID: 3207 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700010E")]
		public static Binder DefaultBinder
		{
			[Token(Token = "0x6000C87")]
			[Address(RVA = "0x9E81E0", Offset = "0x9E75E0", VA = "0x109E81E0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000C88 RID: 3208 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C88")]
		[Address(RVA = "0x9E51C0", Offset = "0x9E45C0", VA = "0x109E51C0")]
		private static void CreateBinder()
		{
		}

		/// <summary>When overridden in a derived class, invokes the specified member, using the specified binding constraints and matching the specified argument list, modifiers and culture.</summary>
		/// <param name="name">The string containing the name of the constructor, method, property, or field member to invoke.  
		///  -or-  
		///  An empty string ("") to invoke the default member.  
		///  -or-  
		///  For <see langword="IDispatch" /> members, a string representing the DispID, for example "[DispID=3]".</param>
		/// <param name="invokeAttr">A bitmask comprised of one or more <see cref="T:System.Reflection.BindingFlags" /> that specify how the search is conducted. The access can be one of the <see langword="BindingFlags" /> such as <see langword="Public" />, <see langword="NonPublic" />, <see langword="Private" />, <see langword="InvokeMethod" />, <see langword="GetField" />, and so on. The type of lookup need not be specified. If the type of lookup is omitted, <see langword="BindingFlags.Public" /> | <see langword="BindingFlags.Instance" /> | <see langword="BindingFlags.Static" /> are used.</param>
		/// <param name="binder">An object that defines a set of properties and enables binding, which can involve selection of an overloaded method, coercion of argument types, and invocation of a member through reflection.  
		///  -or-  
		///  A null reference (Nothing in Visual Basic), to use the <see cref="P:System.Type.DefaultBinder" />. Note that explicitly defining a <see cref="T:System.Reflection.Binder" /> object may be required for successfully invoking method overloads with variable arguments.</param>
		/// <param name="target">The object on which to invoke the specified member.</param>
		/// <param name="args">An array containing the arguments to pass to the member to invoke.</param>
		/// <param name="modifiers">An array of <see cref="T:System.Reflection.ParameterModifier" /> objects representing the attributes associated with the corresponding element in the <paramref name="args" /> array. A parameter's associated attributes are stored in the member's signature.  
		///  The default binder processes this parameter only when calling a COM component.</param>
		/// <param name="culture">The <see cref="T:System.Globalization.CultureInfo" /> object representing the globalization locale to use, which may be necessary for locale-specific conversions, such as converting a numeric String to a Double.  
		///  -or-  
		///  A null reference (<see langword="Nothing" /> in Visual Basic) to use the current thread's <see cref="T:System.Globalization.CultureInfo" />.</param>
		/// <param name="namedParameters">An array containing the names of the parameters to which the values in the <paramref name="args" /> array are passed.</param>
		/// <returns>An object representing the return value of the invoked member.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="invokeAttr" /> does not contain <see langword="CreateInstance" /> and <paramref name="name" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="args" /> and <paramref name="modifiers" /> do not have the same length.  
		/// -or-  
		/// <paramref name="invokeAttr" /> is not a valid <see cref="T:System.Reflection.BindingFlags" /> attribute.  
		/// -or-  
		/// <paramref name="invokeAttr" /> does not contain one of the following binding flags: <see langword="InvokeMethod" />, <see langword="CreateInstance" />, <see langword="GetField" />, <see langword="SetField" />, <see langword="GetProperty" />, or <see langword="SetProperty" />.  
		/// -or-  
		/// <paramref name="invokeAttr" /> contains <see langword="CreateInstance" /> combined with <see langword="InvokeMethod" />, <see langword="GetField" />, <see langword="SetField" />, <see langword="GetProperty" />, or <see langword="SetProperty" />.  
		/// -or-  
		/// <paramref name="invokeAttr" /> contains both <see langword="GetField" /> and <see langword="SetField" />.  
		/// -or-  
		/// <paramref name="invokeAttr" /> contains both <see langword="GetProperty" /> and <see langword="SetProperty" />.  
		/// -or-  
		/// <paramref name="invokeAttr" /> contains <see langword="InvokeMethod" /> combined with <see langword="SetField" /> or <see langword="SetProperty" />.  
		/// -or-  
		/// <paramref name="invokeAttr" /> contains <see langword="SetField" /> and <paramref name="args" /> has more than one element.  
		/// -or-  
		/// The named parameter array is larger than the argument array.  
		/// -or-  
		/// This method is called on a COM object and one of the following binding flags was not passed in: <see langword="BindingFlags.InvokeMethod" />, <see langword="BindingFlags.GetProperty" />, <see langword="BindingFlags.SetProperty" />, <see langword="BindingFlags.PutDispProperty" />, or <see langword="BindingFlags.PutRefDispProperty" />.  
		/// -or-  
		/// One of the named parameter arrays contains a string that is <see langword="null" />.</exception>
		/// <exception cref="T:System.MethodAccessException">The specified member is a class initializer.</exception>
		/// <exception cref="T:System.MissingFieldException">The field or property cannot be found.</exception>
		/// <exception cref="T:System.MissingMethodException">No method can be found that matches the arguments in <paramref name="args" />.  
		///  -or-  
		///  No member can be found that has the argument names supplied in <paramref name="namedParameters" />.  
		///  -or-  
		///  The current <see cref="T:System.Type" /> object represents a type that contains open type parameters, that is, <see cref="P:System.Type.ContainsGenericParameters" /> returns <see langword="true" />.</exception>
		/// <exception cref="T:System.Reflection.TargetException">The specified member cannot be invoked on <paramref name="target" />.</exception>
		/// <exception cref="T:System.Reflection.AmbiguousMatchException">More than one method matches the binding criteria.</exception>
		/// <exception cref="T:System.InvalidOperationException">The method represented by <paramref name="name" /> has one or more unspecified generic type parameters. That is, the method's <see cref="P:System.Reflection.MethodInfo.ContainsGenericParameters" /> property returns <see langword="true" />.</exception>
		// Token: 0x06000C89 RID: 3209
		[Token(Token = "0x6000C89")]
		[Address(Slot = "23")]
		public abstract object InvokeMember(string name, BindingFlags invokeAttr, Binder binder, object target, object[] args, ParameterModifier[] modifiers, CultureInfo culture, string[] namedParameters);

		/// <summary>Gets the module (the DLL) in which the current <see cref="T:System.Type" /> is defined.</summary>
		/// <returns>The module in which the current <see cref="T:System.Type" /> is defined.</returns>
		// Token: 0x1700010F RID: 271
		// (get) Token: 0x06000C8A RID: 3210
		[Token(Token = "0x1700010F")]
		public abstract override Module Module { [Token(Token = "0x6000C8A")] [Address(Slot = "16")] get; }

		/// <summary>Gets the <see cref="T:System.Reflection.Assembly" /> in which the type is declared. For generic types, gets the <see cref="T:System.Reflection.Assembly" /> in which the generic type is defined.</summary>
		/// <returns>An <see cref="T:System.Reflection.Assembly" /> instance that describes the assembly containing the current type. For generic types, the instance describes the assembly that contains the generic type definition, not the assembly that creates and uses a particular constructed type.</returns>
		// Token: 0x17000110 RID: 272
		// (get) Token: 0x06000C8B RID: 3211
		[Token(Token = "0x17000110")]
		public abstract Assembly Assembly { [Token(Token = "0x6000C8B")] [Address(Slot = "24")] get; }

		/// <summary>Gets the handle for the current <see cref="T:System.Type" />.</summary>
		/// <returns>The handle for the current <see cref="T:System.Type" />.</returns>
		/// <exception cref="T:System.NotSupportedException">The .NET Compact Framework does not currently support this property.</exception>
		// Token: 0x17000111 RID: 273
		// (get) Token: 0x06000C8C RID: 3212 RVA: 0x0000AE90 File Offset: 0x00009090
		[Token(Token = "0x17000111")]
		public virtual RuntimeTypeHandle TypeHandle
		{
			[Token(Token = "0x6000C8C")]
			[Address(RVA = "0x9E8B20", Offset = "0x9E7F20", VA = "0x109E8B20", Slot = "25")]
			get
			{
				return default(RuntimeTypeHandle);
			}
		}

		/// <summary>Gets the handle for the <see cref="T:System.Type" /> of a specified object.</summary>
		/// <param name="o">The object for which to get the type handle.</param>
		/// <returns>The handle for the <see cref="T:System.Type" /> of the specified <see cref="T:System.Object" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="o" /> is <see langword="null" />.</exception>
		// Token: 0x06000C8D RID: 3213 RVA: 0x0000AEA8 File Offset: 0x000090A8
		[Token(Token = "0x6000C8D")]
		[Address(RVA = "0x9E6C80", Offset = "0x9E6080", VA = "0x109E6C80")]
		public static RuntimeTypeHandle GetTypeHandle(object o)
		{
			return default(RuntimeTypeHandle);
		}

		/// <summary>Gets the fully qualified name of the type, including its namespace but not its assembly.</summary>
		/// <returns>The fully qualified name of the type, including its namespace but not its assembly; or <see langword="null" /> if the current instance represents a generic type parameter, an array type, pointer type, or <see langword="byref" /> type based on a type parameter, or a generic type that is not a generic type definition but contains unresolved type parameters.</returns>
		// Token: 0x17000112 RID: 274
		// (get) Token: 0x06000C8E RID: 3214
		[Token(Token = "0x17000112")]
		public abstract string FullName { [Token(Token = "0x6000C8E")] [Address(Slot = "26")] get; }

		/// <summary>Gets the namespace of the <see cref="T:System.Type" />.</summary>
		/// <returns>The namespace of the <see cref="T:System.Type" />; <see langword="null" /> if the current instance has no namespace or represents a generic parameter.</returns>
		// Token: 0x17000113 RID: 275
		// (get) Token: 0x06000C8F RID: 3215
		[Token(Token = "0x17000113")]
		public abstract string Namespace { [Token(Token = "0x6000C8F")] [Address(Slot = "27")] get; }

		/// <summary>Gets the assembly-qualified name of the type, which includes the name of the assembly from which this <see cref="T:System.Type" /> object was loaded.</summary>
		/// <returns>The assembly-qualified name of the <see cref="T:System.Type" />, which includes the name of the assembly from which the <see cref="T:System.Type" /> was loaded, or <see langword="null" /> if the current instance represents a generic type parameter.</returns>
		// Token: 0x17000114 RID: 276
		// (get) Token: 0x06000C90 RID: 3216
		[Token(Token = "0x17000114")]
		public abstract string AssemblyQualifiedName { [Token(Token = "0x6000C90")] [Address(Slot = "28")] get; }

		/// <summary>Gets the number of dimensions in an array.</summary>
		/// <returns>An integer that contains the number of dimensions in the current type.</returns>
		/// <exception cref="T:System.NotSupportedException">The functionality of this method is unsupported in the base class and must be implemented in a derived class instead.</exception>
		/// <exception cref="T:System.ArgumentException">The current type is not an array.</exception>
		// Token: 0x06000C91 RID: 3217 RVA: 0x0000AEC0 File Offset: 0x000090C0
		[Token(Token = "0x6000C91")]
		[Address(RVA = "0x9E5580", Offset = "0x9E4980", VA = "0x109E5580", Slot = "29")]
		public virtual int GetArrayRank()
		{
			return 0;
		}

		/// <summary>Gets the type from which the current <see cref="T:System.Type" /> directly inherits.</summary>
		/// <returns>The <see cref="T:System.Type" /> from which the current <see cref="T:System.Type" /> directly inherits, or <see langword="null" /> if the current <see langword="Type" /> represents the <see cref="T:System.Object" /> class or an interface.</returns>
		// Token: 0x17000115 RID: 277
		// (get) Token: 0x06000C92 RID: 3218
		[Token(Token = "0x17000115")]
		public abstract Type BaseType { [Token(Token = "0x6000C92")] [Address(Slot = "30")] get; }

		/// <summary>Searches for a constructor whose parameters match the specified argument types and modifiers, using the specified binding constraints and the specified calling convention.</summary>
		/// <param name="bindingAttr">A bitmask comprised of one or more <see cref="T:System.Reflection.BindingFlags" /> that specify how the search is conducted.  
		///  -or-  
		///  Zero, to return <see langword="null" />.</param>
		/// <param name="binder">An object that defines a set of properties and enables binding, which can involve selection of an overloaded method, coercion of argument types, and invocation of a member through reflection.  
		///  -or-  
		///  A null reference (<see langword="Nothing" /> in Visual Basic), to use the <see cref="P:System.Type.DefaultBinder" />.</param>
		/// <param name="callConvention">The object that specifies the set of rules to use regarding the order and layout of arguments, how the return value is passed, what registers are used for arguments, and the stack is cleaned up.</param>
		/// <param name="types">An array of <see cref="T:System.Type" /> objects representing the number, order, and type of the parameters for the constructor to get.  
		///  -or-  
		///  An empty array of the type <see cref="T:System.Type" /> (that is, Type[] types = new Type[0]) to get a constructor that takes no parameters.</param>
		/// <param name="modifiers">An array of <see cref="T:System.Reflection.ParameterModifier" /> objects representing the attributes associated with the corresponding element in the <paramref name="types" /> array. The default binder does not process this parameter.</param>
		/// <returns>An object representing the constructor that matches the specified requirements, if found; otherwise, <see langword="null" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="types" /> is <see langword="null" />.  
		/// -or-  
		/// One of the elements in <paramref name="types" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="types" /> is multidimensional.  
		/// -or-  
		/// <paramref name="modifiers" /> is multidimensional.  
		/// -or-  
		/// <paramref name="types" /> and <paramref name="modifiers" /> do not have the same length.</exception>
		// Token: 0x06000C93 RID: 3219 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000C93")]
		[Address(RVA = "0x9E5790", Offset = "0x9E4B90", VA = "0x109E5790", Slot = "31")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
		public ConstructorInfo GetConstructor(BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers)
		{
			return null;
		}

		/// <summary>Searches for a constructor whose parameters match the specified argument types and modifiers, using the specified binding constraints.</summary>
		/// <param name="bindingAttr">A bitmask comprised of one or more <see cref="T:System.Reflection.BindingFlags" /> that specify how the search is conducted.  
		///  -or-  
		///  Zero, to return <see langword="null" />.</param>
		/// <param name="binder">An object that defines a set of properties and enables binding, which can involve selection of an overloaded method, coercion of argument types, and invocation of a member through reflection.  
		///  -or-  
		///  A null reference (<see langword="Nothing" /> in Visual Basic), to use the <see cref="P:System.Type.DefaultBinder" />.</param>
		/// <param name="types">An array of <see cref="T:System.Type" /> objects representing the number, order, and type of the parameters for the constructor to get.  
		///  -or-  
		///  An empty array of the type <see cref="T:System.Type" /> (that is, Type[] types = new Type[0]) to get a constructor that takes no parameters.  
		///  -or-  
		///  <see cref="F:System.Type.EmptyTypes" />.</param>
		/// <param name="modifiers">An array of <see cref="T:System.Reflection.ParameterModifier" /> objects representing the attributes associated with the corresponding element in the parameter type array. The default binder does not process this parameter.</param>
		/// <returns>A <see cref="T:System.Reflection.ConstructorInfo" /> object representing the constructor that matches the specified requirements, if found; otherwise, <see langword="null" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="types" /> is <see langword="null" />.  
		/// -or-  
		/// One of the elements in <paramref name="types" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="types" /> is multidimensional.  
		/// -or-  
		/// <paramref name="modifiers" /> is multidimensional.  
		/// -or-  
		/// <paramref name="types" /> and <paramref name="modifiers" /> do not have the same length.</exception>
		// Token: 0x06000C94 RID: 3220 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000C94")]
		[Address(RVA = "0x9E56B0", Offset = "0x9E4AB0", VA = "0x109E56B0", Slot = "32")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
		public ConstructorInfo GetConstructor(BindingFlags bindingAttr, Binder binder, Type[] types, ParameterModifier[] modifiers)
		{
			return null;
		}

		/// <summary>Searches for a public instance constructor whose parameters match the types in the specified array.</summary>
		/// <param name="types">An array of <see cref="T:System.Type" /> objects representing the number, order, and type of the parameters for the desired constructor.  
		///  -or-  
		///  An empty array of <see cref="T:System.Type" /> objects, to get a constructor that takes no parameters. Such an empty array is provided by the <see langword="static" /> field <see cref="F:System.Type.EmptyTypes" />.</param>
		/// <returns>An object representing the public instance constructor whose parameters match the types in the parameter type array, if found; otherwise, <see langword="null" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="types" /> is <see langword="null" />.  
		/// -or-  
		/// One of the elements in <paramref name="types" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="types" /> is multidimensional.</exception>
		// Token: 0x06000C95 RID: 3221 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000C95")]
		[Address(RVA = "0x9E55E0", Offset = "0x9E49E0", VA = "0x109E55E0", Slot = "33")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
		public ConstructorInfo GetConstructor(Type[] types)
		{
			return null;
		}

		/// <summary>When overridden in a derived class, searches for a constructor whose parameters match the specified argument types and modifiers, using the specified binding constraints and the specified calling convention.</summary>
		/// <param name="bindingAttr">A bitmask comprised of one or more <see cref="T:System.Reflection.BindingFlags" /> that specify how the search is conducted.  
		///  -or-  
		///  Zero, to return <see langword="null" />.</param>
		/// <param name="binder">An object that defines a set of properties and enables binding, which can involve selection of an overloaded method, coercion of argument types, and invocation of a member through reflection.  
		///  -or-  
		///  A null reference (<see langword="Nothing" /> in Visual Basic), to use the <see cref="P:System.Type.DefaultBinder" />.</param>
		/// <param name="callConvention">The object that specifies the set of rules to use regarding the order and layout of arguments, how the return value is passed, what registers are used for arguments, and the stack is cleaned up.</param>
		/// <param name="types">An array of <see cref="T:System.Type" /> objects representing the number, order, and type of the parameters for the constructor to get.  
		///  -or-  
		///  An empty array of the type <see cref="T:System.Type" /> (that is, Type[] types = new Type[0]) to get a constructor that takes no parameters.</param>
		/// <param name="modifiers">An array of <see cref="T:System.Reflection.ParameterModifier" /> objects representing the attributes associated with the corresponding element in the <paramref name="types" /> array. The default binder does not process this parameter.</param>
		/// <returns>A <see cref="T:System.Reflection.ConstructorInfo" /> object representing the constructor that matches the specified requirements, if found; otherwise, <see langword="null" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="types" /> is <see langword="null" />.  
		/// -or-  
		/// One of the elements in <paramref name="types" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="types" /> is multidimensional.  
		/// -or-  
		/// <paramref name="modifiers" /> is multidimensional.  
		/// -or-  
		/// <paramref name="types" /> and <paramref name="modifiers" /> do not have the same length.</exception>
		/// <exception cref="T:System.NotSupportedException">The current type is a <see cref="T:System.Reflection.Emit.TypeBuilder" /> or <see cref="T:System.Reflection.Emit.GenericTypeParameterBuilder" />.</exception>
		// Token: 0x06000C96 RID: 3222
		[Token(Token = "0x6000C96")]
		[Address(Slot = "34")]
		protected abstract ConstructorInfo GetConstructorImpl(BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers);

		/// <summary>Returns all the public constructors defined for the current <see cref="T:System.Type" />.</summary>
		/// <returns>An array of <see cref="T:System.Reflection.ConstructorInfo" /> objects representing all the public instance constructors defined for the current <see cref="T:System.Type" />, but not including the type initializer (static constructor). If no public instance constructors are defined for the current <see cref="T:System.Type" />, or if the current <see cref="T:System.Type" /> represents a type parameter in the definition of a generic type or generic method, an empty array of type <see cref="T:System.Reflection.ConstructorInfo" /> is returned.</returns>
		// Token: 0x06000C97 RID: 3223 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000C97")]
		[Address(RVA = "0x9E5870", Offset = "0x9E4C70", VA = "0x109E5870", Slot = "35")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
		public ConstructorInfo[] GetConstructors()
		{
			return null;
		}

		/// <summary>When overridden in a derived class, searches for the constructors defined for the current <see cref="T:System.Type" />, using the specified <see langword="BindingFlags" />.</summary>
		/// <param name="bindingAttr">A bitmask comprised of one or more <see cref="T:System.Reflection.BindingFlags" /> that specify how the search is conducted.  
		///  -or-  
		///  Zero, to return <see langword="null" />.</param>
		/// <returns>An array of <see cref="T:System.Reflection.ConstructorInfo" /> objects representing all constructors defined for the current <see cref="T:System.Type" /> that match the specified binding constraints, including the type initializer if it is defined. Returns an empty array of type <see cref="T:System.Reflection.ConstructorInfo" /> if no constructors are defined for the current <see cref="T:System.Type" />, if none of the defined constructors match the binding constraints, or if the current <see cref="T:System.Type" /> represents a type parameter in the definition of a generic type or generic method.</returns>
		// Token: 0x06000C98 RID: 3224
		[Token(Token = "0x6000C98")]
		[Address(Slot = "36")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
		public abstract ConstructorInfo[] GetConstructors(BindingFlags bindingAttr);

		/// <summary>Searches for the specified method whose parameters match the specified argument types and modifiers, using the specified binding constraints.</summary>
		/// <param name="name">The string containing the name of the method to get.</param>
		/// <param name="bindingAttr">A bitmask comprised of one or more <see cref="T:System.Reflection.BindingFlags" /> that specify how the search is conducted.  
		///  -or-  
		///  Zero, to return <see langword="null" />.</param>
		/// <param name="binder">An object that defines a set of properties and enables binding, which can involve selection of an overloaded method, coercion of argument types, and invocation of a member through reflection.  
		///  -or-  
		///  A null reference (<see langword="Nothing" /> in Visual Basic), to use the <see cref="P:System.Type.DefaultBinder" />.</param>
		/// <param name="types">An array of <see cref="T:System.Type" /> objects representing the number, order, and type of the parameters for the method to get.  
		///  -or-  
		///  An empty array of <see cref="T:System.Type" /> objects (as provided by the <see cref="F:System.Type.EmptyTypes" /> field) to get a method that takes no parameters.</param>
		/// <param name="modifiers">An array of <see cref="T:System.Reflection.ParameterModifier" /> objects representing the attributes associated with the corresponding element in the <paramref name="types" /> array. To be only used when calling through COM interop, and only parameters that are passed by reference are handled. The default binder does not process this parameter.</param>
		/// <returns>An object representing the method that matches the specified requirements, if found; otherwise, <see langword="null" />.</returns>
		/// <exception cref="T:System.Reflection.AmbiguousMatchException">More than one method is found with the specified name and matching the specified binding constraints.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="name" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="types" /> is <see langword="null" />.  
		/// -or-  
		/// One of the elements in <paramref name="types" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="types" /> is multidimensional.  
		/// -or-  
		/// <paramref name="modifiers" /> is multidimensional.</exception>
		// Token: 0x06000C99 RID: 3225 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000C99")]
		[Address(RVA = "0x9E64A0", Offset = "0x9E58A0", VA = "0x109E64A0", Slot = "37")]
		public MethodInfo GetMethod(string name, BindingFlags bindingAttr, Binder binder, Type[] types, ParameterModifier[] modifiers)
		{
			return null;
		}

		/// <summary>Searches for the specified public method whose parameters match the specified argument types.</summary>
		/// <param name="name">The string containing the name of the public method to get.</param>
		/// <param name="types">An array of <see cref="T:System.Type" /> objects representing the number, order, and type of the parameters for the method to get.  
		///  -or-  
		///  An empty array of <see cref="T:System.Type" /> objects (as provided by the <see cref="F:System.Type.EmptyTypes" /> field) to get a method that takes no parameters.</param>
		/// <returns>An object representing the public method whose parameters match the specified argument types, if found; otherwise, <see langword="null" />.</returns>
		/// <exception cref="T:System.Reflection.AmbiguousMatchException">More than one method is found with the specified name and specified parameters.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="name" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="types" /> is <see langword="null" />.  
		/// -or-  
		/// One of the elements in <paramref name="types" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="types" /> is multidimensional.</exception>
		// Token: 0x06000C9A RID: 3226 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000C9A")]
		[Address(RVA = "0x9E63A0", Offset = "0x9E57A0", VA = "0x109E63A0", Slot = "38")]
		public MethodInfo GetMethod(string name, Type[] types)
		{
			return null;
		}

		/// <summary>Searches for the specified method, using the specified binding constraints.</summary>
		/// <param name="name">The string containing the name of the method to get.</param>
		/// <param name="bindingAttr">A bitmask comprised of one or more <see cref="T:System.Reflection.BindingFlags" /> that specify how the search is conducted.  
		///  -or-  
		///  Zero, to return <see langword="null" />.</param>
		/// <returns>An object representing the method that matches the specified requirements, if found; otherwise, <see langword="null" />.</returns>
		/// <exception cref="T:System.Reflection.AmbiguousMatchException">More than one method is found with the specified name and matching the specified binding constraints.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="name" /> is <see langword="null" />.</exception>
		// Token: 0x06000C9B RID: 3227 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000C9B")]
		[Address(RVA = "0x9E65A0", Offset = "0x9E59A0", VA = "0x109E65A0", Slot = "39")]
		public MethodInfo GetMethod(string name, BindingFlags bindingAttr)
		{
			return null;
		}

		/// <summary>Searches for the public method with the specified name.</summary>
		/// <param name="name">The string containing the name of the public method to get.</param>
		/// <returns>An object that represents the public method with the specified name, if found; otherwise, <see langword="null" />.</returns>
		/// <exception cref="T:System.Reflection.AmbiguousMatchException">More than one method is found with the specified name.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="name" /> is <see langword="null" />.</exception>
		// Token: 0x06000C9C RID: 3228 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000C9C")]
		[Address(RVA = "0x9E6620", Offset = "0x9E5A20", VA = "0x109E6620", Slot = "40")]
		public MethodInfo GetMethod(string name)
		{
			return null;
		}

		/// <summary>When overridden in a derived class, searches for the specified method whose parameters match the specified argument types and modifiers, using the specified binding constraints and the specified calling convention.</summary>
		/// <param name="name">The string containing the name of the method to get.</param>
		/// <param name="bindingAttr">A bitmask comprised of one or more <see cref="T:System.Reflection.BindingFlags" /> that specify how the search is conducted.  
		///  -or-  
		///  Zero, to return <see langword="null" />.</param>
		/// <param name="binder">An object that defines a set of properties and enables binding, which can involve selection of an overloaded method, coercion of argument types, and invocation of a member through reflection.  
		///  -or-  
		///  A null reference (<see langword="Nothing" /> in Visual Basic), to use the <see cref="P:System.Type.DefaultBinder" />.</param>
		/// <param name="callConvention">The object that specifies the set of rules to use regarding the order and layout of arguments, how the return value is passed, what registers are used for arguments, and what process cleans up the stack.</param>
		/// <param name="types">An array of <see cref="T:System.Type" /> objects representing the number, order, and type of the parameters for the method to get.  
		///  -or-  
		///  An empty array of the type <see cref="T:System.Type" /> (that is, Type[] types = new Type[0]) to get a method that takes no parameters.  
		///  -or-  
		///  <see langword="null" />. If <paramref name="types" /> is <see langword="null" />, arguments are not matched.</param>
		/// <param name="modifiers">An array of <see cref="T:System.Reflection.ParameterModifier" /> objects representing the attributes associated with the corresponding element in the <paramref name="types" /> array. The default binder does not process this parameter.</param>
		/// <returns>An object representing the method that matches the specified requirements, if found; otherwise, <see langword="null" />.</returns>
		/// <exception cref="T:System.Reflection.AmbiguousMatchException">More than one method is found with the specified name and matching the specified binding constraints.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="name" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="types" /> is multidimensional.  
		/// -or-  
		/// <paramref name="modifiers" /> is multidimensional.  
		/// -or-  
		/// <paramref name="types" /> and <paramref name="modifiers" /> do not have the same length.</exception>
		/// <exception cref="T:System.NotSupportedException">The current type is a <see cref="T:System.Reflection.Emit.TypeBuilder" /> or <see cref="T:System.Reflection.Emit.GenericTypeParameterBuilder" />.</exception>
		// Token: 0x06000C9D RID: 3229
		[Token(Token = "0x6000C9D")]
		[Address(Slot = "41")]
		protected abstract MethodInfo GetMethodImpl(string name, BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers);

		/// <summary>Returns all the public methods of the current <see cref="T:System.Type" />.</summary>
		/// <returns>An array of <see cref="T:System.Reflection.MethodInfo" /> objects representing all the public methods defined for the current <see cref="T:System.Type" />.  
		///  -or-  
		///  An empty array of type <see cref="T:System.Reflection.MethodInfo" />, if no public methods are defined for the current <see cref="T:System.Type" />.</returns>
		// Token: 0x06000C9E RID: 3230 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000C9E")]
		[Address(RVA = "0x9E66A0", Offset = "0x9E5AA0", VA = "0x109E66A0", Slot = "42")]
		public MethodInfo[] GetMethods()
		{
			return null;
		}

		/// <summary>When overridden in a derived class, searches for the methods defined for the current <see cref="T:System.Type" />, using the specified binding constraints.</summary>
		/// <param name="bindingAttr">A bitmask comprised of one or more <see cref="T:System.Reflection.BindingFlags" /> that specify how the search is conducted.  
		///  -or-  
		///  Zero, to return <see langword="null" />.</param>
		/// <returns>An array of <see cref="T:System.Reflection.MethodInfo" /> objects representing all methods defined for the current <see cref="T:System.Type" /> that match the specified binding constraints.  
		///  -or-  
		///  An empty array of type <see cref="T:System.Reflection.MethodInfo" />, if no methods are defined for the current <see cref="T:System.Type" />, or if none of the defined methods match the binding constraints.</returns>
		// Token: 0x06000C9F RID: 3231
		[Token(Token = "0x6000C9F")]
		[Address(Slot = "43")]
		public abstract MethodInfo[] GetMethods(BindingFlags bindingAttr);

		/// <summary>Searches for the specified field, using the specified binding constraints.</summary>
		/// <param name="name">The string containing the name of the data field to get.</param>
		/// <param name="bindingAttr">A bitmask comprised of one or more <see cref="T:System.Reflection.BindingFlags" /> that specify how the search is conducted.  
		///  -or-  
		///  Zero, to return <see langword="null" />.</param>
		/// <returns>An object representing the field that matches the specified requirements, if found; otherwise, <see langword="null" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="name" /> is <see langword="null" />.</exception>
		// Token: 0x06000CA0 RID: 3232
		[Token(Token = "0x6000CA0")]
		[Address(Slot = "44")]
		public abstract FieldInfo GetField(string name, BindingFlags bindingAttr);

		/// <summary>Searches for the public field with the specified name.</summary>
		/// <param name="name">The string containing the name of the data field to get.</param>
		/// <returns>An object representing the public field with the specified name, if found; otherwise, <see langword="null" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="name" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.NotSupportedException">This <see cref="T:System.Type" /> object is a <see cref="T:System.Reflection.Emit.TypeBuilder" /> whose <see cref="M:System.Reflection.Emit.TypeBuilder.CreateType" /> method has not yet been called.</exception>
		// Token: 0x06000CA1 RID: 3233 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000CA1")]
		[Address(RVA = "0x9E6100", Offset = "0x9E5500", VA = "0x109E6100", Slot = "45")]
		public FieldInfo GetField(string name)
		{
			return null;
		}

		/// <summary>When overridden in a derived class, searches for the fields defined for the current <see cref="T:System.Type" />, using the specified binding constraints.</summary>
		/// <param name="bindingAttr">A bitmask comprised of one or more <see cref="T:System.Reflection.BindingFlags" /> that specify how the search is conducted.  
		///  -or-  
		///  Zero, to return <see langword="null" />.</param>
		/// <returns>An array of <see cref="T:System.Reflection.FieldInfo" /> objects representing all fields defined for the current <see cref="T:System.Type" /> that match the specified binding constraints.  
		///  -or-  
		///  An empty array of type <see cref="T:System.Reflection.FieldInfo" />, if no fields are defined for the current <see cref="T:System.Type" />, or if none of the defined fields match the binding constraints.</returns>
		// Token: 0x06000CA2 RID: 3234
		[Token(Token = "0x6000CA2")]
		[Address(Slot = "46")]
		public abstract FieldInfo[] GetFields(BindingFlags bindingAttr);

		/// <summary>When overridden in a derived class, gets all the interfaces implemented or inherited by the current <see cref="T:System.Type" />.</summary>
		/// <returns>An array of <see cref="T:System.Type" /> objects representing all the interfaces implemented or inherited by the current <see cref="T:System.Type" />.  
		///  -or-  
		///  An empty array of type <see cref="T:System.Type" />, if no interfaces are implemented or inherited by the current <see cref="T:System.Type" />.</returns>
		/// <exception cref="T:System.Reflection.TargetInvocationException">A static initializer is invoked and throws an exception.</exception>
		// Token: 0x06000CA3 RID: 3235
		[Token(Token = "0x6000CA3")]
		[Address(Slot = "47")]
		public abstract Type[] GetInterfaces();

		/// <summary>Returns an array of <see cref="T:System.Type" /> objects representing a filtered list of interfaces implemented or inherited by the current <see cref="T:System.Type" />.</summary>
		/// <param name="filter">The delegate that compares the interfaces against <paramref name="filterCriteria" />.</param>
		/// <param name="filterCriteria">The search criteria that determines whether an interface should be included in the returned array.</param>
		/// <returns>An array of <see cref="T:System.Type" /> objects representing a filtered list of the interfaces implemented or inherited by the current <see cref="T:System.Type" />, or an empty array of type <see cref="T:System.Type" /> if no interfaces matching the filter are implemented or inherited by the current <see cref="T:System.Type" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="filter" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Reflection.TargetInvocationException">A static initializer is invoked and throws an exception.</exception>
		// Token: 0x06000CA4 RID: 3236 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000CA4")]
		[Address(RVA = "0x9E5330", Offset = "0x9E4730", VA = "0x109E5330", Slot = "48")]
		public virtual Type[] FindInterfaces(TypeFilter filter, object filterCriteria)
		{
			return null;
		}

		/// <summary>When overridden in a derived class, returns the <see cref="T:System.Reflection.EventInfo" /> object representing the specified event, using the specified binding constraints.</summary>
		/// <param name="name">The string containing the name of an event which is declared or inherited by the current <see cref="T:System.Type" />.</param>
		/// <param name="bindingAttr">A bitmask comprised of one or more <see cref="T:System.Reflection.BindingFlags" /> that specify how the search is conducted.  
		///  -or-  
		///  Zero, to return <see langword="null" />.</param>
		/// <returns>The object representing the specified event that is declared or inherited by the current <see cref="T:System.Type" />, if found; otherwise, <see langword="null" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="name" /> is <see langword="null" />.</exception>
		// Token: 0x06000CA5 RID: 3237
		[Token(Token = "0x6000CA5")]
		[Address(Slot = "49")]
		public abstract EventInfo GetEvent(string name, BindingFlags bindingAttr);

		/// <summary>Searches for the specified property whose parameters match the specified argument types and modifiers, using the specified binding constraints.</summary>
		/// <param name="name">The string containing the name of the property to get.</param>
		/// <param name="bindingAttr">A bitmask comprised of one or more <see cref="T:System.Reflection.BindingFlags" /> that specify how the search is conducted.  
		///  -or-  
		///  Zero, to return <see langword="null" />.</param>
		/// <param name="binder">An object that defines a set of properties and enables binding, which can involve selection of an overloaded method, coercion of argument types, and invocation of a member through reflection.  
		///  -or-  
		///  A null reference (<see langword="Nothing" /> in Visual Basic), to use the <see cref="P:System.Type.DefaultBinder" />.</param>
		/// <param name="returnType">The return type of the property.</param>
		/// <param name="types">An array of <see cref="T:System.Type" /> objects representing the number, order, and type of the parameters for the indexed property to get.  
		///  -or-  
		///  An empty array of the type <see cref="T:System.Type" /> (that is, Type[] types = new Type[0]) to get a property that is not indexed.</param>
		/// <param name="modifiers">An array of <see cref="T:System.Reflection.ParameterModifier" /> objects representing the attributes associated with the corresponding element in the <paramref name="types" /> array. The default binder does not process this parameter.</param>
		/// <returns>An object representing the property that matches the specified requirements, if found; otherwise, <see langword="null" />.</returns>
		/// <exception cref="T:System.Reflection.AmbiguousMatchException">More than one property is found with the specified name and matching the specified binding constraints.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="name" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="types" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="types" /> is multidimensional.  
		/// -or-  
		/// <paramref name="modifiers" /> is multidimensional.  
		/// -or-  
		/// <paramref name="types" /> and <paramref name="modifiers" /> do not have the same length.</exception>
		/// <exception cref="T:System.NullReferenceException">An element of <paramref name="types" /> is <see langword="null" />.</exception>
		// Token: 0x06000CA6 RID: 3238 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000CA6")]
		[Address(RVA = "0x9E6790", Offset = "0x9E5B90", VA = "0x109E6790", Slot = "50")]
		public PropertyInfo GetProperty(string name, BindingFlags bindingAttr, Binder binder, Type returnType, Type[] types, ParameterModifier[] modifiers)
		{
			return null;
		}

		/// <summary>Searches for the specified property, using the specified binding constraints.</summary>
		/// <param name="name">The string containing the name of the property to get.</param>
		/// <param name="bindingAttr">A bitmask comprised of one or more <see cref="T:System.Reflection.BindingFlags" /> that specify how the search is conducted.  
		///  -or-  
		///  Zero, to return <see langword="null" />.</param>
		/// <returns>An object representing the property that matches the specified requirements, if found; otherwise, <see langword="null" />.</returns>
		/// <exception cref="T:System.Reflection.AmbiguousMatchException">More than one property is found with the specified name and matching the specified binding constraints.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="name" /> is <see langword="null" />.</exception>
		// Token: 0x06000CA7 RID: 3239 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000CA7")]
		[Address(RVA = "0x9E68D0", Offset = "0x9E5CD0", VA = "0x109E68D0", Slot = "51")]
		public PropertyInfo GetProperty(string name, BindingFlags bindingAttr)
		{
			return null;
		}

		/// <summary>Searches for the specified public property whose parameters match the specified argument types.</summary>
		/// <param name="name">The string containing the name of the public property to get.</param>
		/// <param name="returnType">The return type of the property.</param>
		/// <param name="types">An array of <see cref="T:System.Type" /> objects representing the number, order, and type of the parameters for the indexed property to get.  
		///  -or-  
		///  An empty array of the type <see cref="T:System.Type" /> (that is, Type[] types = new Type[0]) to get a property that is not indexed.</param>
		/// <returns>An object representing the public property whose parameters match the specified argument types, if found; otherwise, <see langword="null" />.</returns>
		/// <exception cref="T:System.Reflection.AmbiguousMatchException">More than one property is found with the specified name and matching the specified argument types.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="name" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="types" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="types" /> is multidimensional.</exception>
		/// <exception cref="T:System.NullReferenceException">An element of <paramref name="types" /> is <see langword="null" />.</exception>
		// Token: 0x06000CA8 RID: 3240 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000CA8")]
		[Address(RVA = "0x9E6830", Offset = "0x9E5C30", VA = "0x109E6830", Slot = "52")]
		public PropertyInfo GetProperty(string name, Type returnType, Type[] types)
		{
			return null;
		}

		/// <summary>Searches for the public property with the specified name and return type.</summary>
		/// <param name="name">The string containing the name of the public property to get.</param>
		/// <param name="returnType">The return type of the property.</param>
		/// <returns>An object representing the public property with the specified name, if found; otherwise, <see langword="null" />.</returns>
		/// <exception cref="T:System.Reflection.AmbiguousMatchException">More than one property is found with the specified name.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="name" /> is <see langword="null" />, or <paramref name="returnType" /> is <see langword="null" />.</exception>
		// Token: 0x06000CA9 RID: 3241 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000CA9")]
		[Address(RVA = "0x9E6950", Offset = "0x9E5D50", VA = "0x109E6950", Slot = "53")]
		public PropertyInfo GetProperty(string name, Type returnType)
		{
			return null;
		}

		/// <summary>Searches for the public property with the specified name.</summary>
		/// <param name="name">The string containing the name of the public property to get.</param>
		/// <returns>An object representing the public property with the specified name, if found; otherwise, <see langword="null" />.</returns>
		/// <exception cref="T:System.Reflection.AmbiguousMatchException">More than one property is found with the specified name.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="name" /> is <see langword="null" />.</exception>
		// Token: 0x06000CAA RID: 3242 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000CAA")]
		[Address(RVA = "0x9E6710", Offset = "0x9E5B10", VA = "0x109E6710", Slot = "54")]
		public PropertyInfo GetProperty(string name)
		{
			return null;
		}

		/// <summary>When overridden in a derived class, searches for the specified property whose parameters match the specified argument types and modifiers, using the specified binding constraints.</summary>
		/// <param name="name">The string containing the name of the property to get.</param>
		/// <param name="bindingAttr">A bitmask comprised of one or more <see cref="T:System.Reflection.BindingFlags" /> that specify how the search is conducted.  
		///  -or-  
		///  Zero, to return <see langword="null" />.</param>
		/// <param name="binder">An object that defines a set of properties and enables binding, which can involve selection of an overloaded member, coercion of argument types, and invocation of a member through reflection.  
		///  -or-  
		///  A null reference (<see langword="Nothing" /> in Visual Basic), to use the <see cref="P:System.Type.DefaultBinder" />.</param>
		/// <param name="returnType">The return type of the property.</param>
		/// <param name="types">An array of <see cref="T:System.Type" /> objects representing the number, order, and type of the parameters for the indexed property to get.  
		///  -or-  
		///  An empty array of the type <see cref="T:System.Type" /> (that is, Type[] types = new Type[0]) to get a property that is not indexed.</param>
		/// <param name="modifiers">An array of <see cref="T:System.Reflection.ParameterModifier" /> objects representing the attributes associated with the corresponding element in the <paramref name="types" /> array. The default binder does not process this parameter.</param>
		/// <returns>An object representing the property that matches the specified requirements, if found; otherwise, <see langword="null" />.</returns>
		/// <exception cref="T:System.Reflection.AmbiguousMatchException">More than one property is found with the specified name and matching the specified binding constraints.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="name" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="types" /> is <see langword="null" />.  
		/// -or-  
		/// One of the elements in <paramref name="types" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="types" /> is multidimensional.  
		/// -or-  
		/// <paramref name="modifiers" /> is multidimensional.  
		/// -or-  
		/// <paramref name="types" /> and <paramref name="modifiers" /> do not have the same length.</exception>
		/// <exception cref="T:System.NotSupportedException">The current type is a <see cref="T:System.Reflection.Emit.TypeBuilder" />, <see cref="T:System.Reflection.Emit.EnumBuilder" />, or <see cref="T:System.Reflection.Emit.GenericTypeParameterBuilder" />.</exception>
		// Token: 0x06000CAB RID: 3243
		[Token(Token = "0x6000CAB")]
		[Address(Slot = "55")]
		protected abstract PropertyInfo GetPropertyImpl(string name, BindingFlags bindingAttr, Binder binder, Type returnType, Type[] types, ParameterModifier[] modifiers);

		/// <summary>When overridden in a derived class, searches for the properties of the current <see cref="T:System.Type" />, using the specified binding constraints.</summary>
		/// <param name="bindingAttr">A bitmask comprised of one or more <see cref="T:System.Reflection.BindingFlags" /> that specify how the search is conducted.  
		///  -or-  
		///  Zero, to return <see langword="null" />.</param>
		/// <returns>An array of <see cref="T:System.Reflection.PropertyInfo" /> objects representing all properties of the current <see cref="T:System.Type" /> that match the specified binding constraints.  
		///  -or-  
		///  An empty array of type <see cref="T:System.Reflection.PropertyInfo" />, if the current <see cref="T:System.Type" /> does not have properties, or if none of the properties match the binding constraints.</returns>
		// Token: 0x06000CAC RID: 3244
		[Token(Token = "0x6000CAC")]
		[Address(Slot = "56")]
		public abstract PropertyInfo[] GetProperties(BindingFlags bindingAttr);

		/// <summary>Returns all the public properties of the current <see cref="T:System.Type" />.</summary>
		/// <returns>An array of <see cref="T:System.Reflection.PropertyInfo" /> objects representing all public properties of the current <see cref="T:System.Type" />.  
		///  -or-  
		///  An empty array of type <see cref="T:System.Reflection.PropertyInfo" />, if the current <see cref="T:System.Type" /> does not have public properties.</returns>
		// Token: 0x06000CAD RID: 3245 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000CAD")]
		[Address(RVA = "0x9E66F0", Offset = "0x9E5AF0", VA = "0x109E66F0", Slot = "57")]
		public PropertyInfo[] GetProperties()
		{
			return null;
		}

		/// <summary>Searches for the public nested type with the specified name.</summary>
		/// <param name="name">The string containing the name of the nested type to get.</param>
		/// <returns>An object representing the public nested type with the specified name, if found; otherwise, <see langword="null" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="name" /> is <see langword="null" />.</exception>
		// Token: 0x06000CAE RID: 3246 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000CAE")]
		[Address(RVA = "0x9E66C0", Offset = "0x9E5AC0", VA = "0x109E66C0", Slot = "58")]
		public Type GetNestedType(string name)
		{
			return null;
		}

		/// <summary>When overridden in a derived class, searches for the specified nested type, using the specified binding constraints.</summary>
		/// <param name="name">The string containing the name of the nested type to get.</param>
		/// <param name="bindingAttr">A bitmask comprised of one or more <see cref="T:System.Reflection.BindingFlags" /> that specify how the search is conducted.  
		///  -or-  
		///  Zero, to return <see langword="null" />.</param>
		/// <returns>An object representing the nested type that matches the specified requirements, if found; otherwise, <see langword="null" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="name" /> is <see langword="null" />.</exception>
		// Token: 0x06000CAF RID: 3247
		[Token(Token = "0x6000CAF")]
		[Address(Slot = "59")]
		public abstract Type GetNestedType(string name, BindingFlags bindingAttr);

		/// <summary>Searches for the public members with the specified name.</summary>
		/// <param name="name">The string containing the name of the public members to get.</param>
		/// <returns>An array of <see cref="T:System.Reflection.MemberInfo" /> objects representing the public members with the specified name, if found; otherwise, an empty array.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="name" /> is <see langword="null" />.</exception>
		// Token: 0x06000CB0 RID: 3248 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000CB0")]
		[Address(RVA = "0x9E6340", Offset = "0x9E5740", VA = "0x109E6340", Slot = "60")]
		public MemberInfo[] GetMember(string name)
		{
			return null;
		}

		/// <summary>Searches for the specified members, using the specified binding constraints.</summary>
		/// <param name="name">The string containing the name of the members to get.</param>
		/// <param name="bindingAttr">A bitmask comprised of one or more <see cref="T:System.Reflection.BindingFlags" /> that specify how the search is conducted.  
		///  -or-  
		///  Zero, to return an empty array.</param>
		/// <returns>An array of <see cref="T:System.Reflection.MemberInfo" /> objects representing the public members with the specified name, if found; otherwise, an empty array.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="name" /> is <see langword="null" />.</exception>
		// Token: 0x06000CB1 RID: 3249 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000CB1")]
		[Address(RVA = "0x9E6370", Offset = "0x9E5770", VA = "0x109E6370", Slot = "61")]
		public virtual MemberInfo[] GetMember(string name, BindingFlags bindingAttr)
		{
			return null;
		}

		/// <summary>Searches for the specified members of the specified member type, using the specified binding constraints.</summary>
		/// <param name="name">The string containing the name of the members to get.</param>
		/// <param name="type">The value to search for.</param>
		/// <param name="bindingAttr">A bitmask comprised of one or more <see cref="T:System.Reflection.BindingFlags" /> that specify how the search is conducted.  
		///  -or-  
		///  Zero, to return an empty array.</param>
		/// <returns>An array of <see cref="T:System.Reflection.MemberInfo" /> objects representing the public members with the specified name, if found; otherwise, an empty array.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="name" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.NotSupportedException">A derived class must provide an implementation.</exception>
		// Token: 0x06000CB2 RID: 3250 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000CB2")]
		[Address(RVA = "0x9E62E0", Offset = "0x9E56E0", VA = "0x109E62E0", Slot = "62")]
		public virtual MemberInfo[] GetMember(string name, MemberTypes type, BindingFlags bindingAttr)
		{
			return null;
		}

		/// <summary>Gets a value indicating whether the current <see cref="T:System.Type" /> object represents a type whose definition is nested inside the definition of another type.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Type" /> is nested inside another type; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000116 RID: 278
		// (get) Token: 0x06000CB3 RID: 3251 RVA: 0x0000AED8 File Offset: 0x000090D8
		[Token(Token = "0x17000116")]
		public bool IsNested
		{
			[Token(Token = "0x6000CB3")]
			[Address(RVA = "0x9E8710", Offset = "0x9E7B10", VA = "0x109E8710")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets the attributes associated with the <see cref="T:System.Type" />.</summary>
		/// <returns>A <see cref="T:System.Reflection.TypeAttributes" /> object representing the attribute set of the <see cref="T:System.Type" />, unless the <see cref="T:System.Type" /> represents a generic type parameter, in which case the value is unspecified.</returns>
		// Token: 0x17000117 RID: 279
		// (get) Token: 0x06000CB4 RID: 3252 RVA: 0x0000AEF0 File Offset: 0x000090F0
		[Token(Token = "0x17000117")]
		public TypeAttributes Attributes
		{
			[Token(Token = "0x6000CB4")]
			[Address(RVA = "0x9E8080", Offset = "0x9E7480", VA = "0x109E8080", Slot = "63")]
			get
			{
				return TypeAttributes.NotPublic;
			}
		}

		/// <summary>Gets a combination of <see cref="T:System.Reflection.GenericParameterAttributes" /> flags that describe the covariance and special constraints of the current generic type parameter.</summary>
		/// <returns>A bitwise combination of <see cref="T:System.Reflection.GenericParameterAttributes" /> values that describes the covariance and special constraints of the current generic type parameter.</returns>
		/// <exception cref="T:System.InvalidOperationException">The current <see cref="T:System.Type" /> object is not a generic type parameter. That is, the <see cref="P:System.Type.IsGenericParameter" /> property returns <see langword="false" />.</exception>
		/// <exception cref="T:System.NotSupportedException">The invoked method is not supported in the base class.</exception>
		// Token: 0x17000118 RID: 280
		// (get) Token: 0x06000CB5 RID: 3253 RVA: 0x0000AF08 File Offset: 0x00009108
		[Token(Token = "0x17000118")]
		public virtual GenericParameterAttributes GenericParameterAttributes
		{
			[Token(Token = "0x6000CB5")]
			[Address(RVA = "0x9E8320", Offset = "0x9E7720", VA = "0x109E8320", Slot = "64")]
			get
			{
				return GenericParameterAttributes.None;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Type" /> can be accessed by code outside the assembly.</summary>
		/// <returns>
		///   <see langword="true" /> if the current <see cref="T:System.Type" /> is a public type or a public nested type such that all the enclosing types are public; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000119 RID: 281
		// (get) Token: 0x06000CB6 RID: 3254 RVA: 0x0000AF20 File Offset: 0x00009120
		[Token(Token = "0x17000119")]
		public bool IsVisible
		{
			[Token(Token = "0x6000CB6")]
			[Address(RVA = "0x9E8980", Offset = "0x9E7D80", VA = "0x109E8980")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Type" /> is not declared public.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Type" /> is not declared public and is not a nested type; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700011A RID: 282
		// (get) Token: 0x06000CB7 RID: 3255 RVA: 0x0000AF38 File Offset: 0x00009138
		[Token(Token = "0x1700011A")]
		public bool IsNotPublic
		{
			[Token(Token = "0x6000CB7")]
			[Address(RVA = "0x9E8780", Offset = "0x9E7B80", VA = "0x109E8780", Slot = "65")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Type" /> is declared public.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Type" /> is declared public and is not a nested type; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700011B RID: 283
		// (get) Token: 0x06000CB8 RID: 3256 RVA: 0x0000AF50 File Offset: 0x00009150
		[Token(Token = "0x1700011B")]
		public bool IsPublic
		{
			[Token(Token = "0x6000CB8")]
			[Address(RVA = "0x9E87F0", Offset = "0x9E7BF0", VA = "0x109E87F0", Slot = "66")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value indicating whether a class is nested and declared public.</summary>
		/// <returns>
		///   <see langword="true" /> if the class is nested and declared public; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700011C RID: 284
		// (get) Token: 0x06000CB9 RID: 3257 RVA: 0x0000AF68 File Offset: 0x00009168
		[Token(Token = "0x1700011C")]
		public bool IsNestedPublic
		{
			[Token(Token = "0x6000CB9")]
			[Address(RVA = "0x9E86E0", Offset = "0x9E7AE0", VA = "0x109E86E0", Slot = "67")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Type" /> is nested and visible only within its own assembly.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Type" /> is nested and visible only within its own assembly; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700011D RID: 285
		// (get) Token: 0x06000CBA RID: 3258 RVA: 0x0000AF80 File Offset: 0x00009180
		[Token(Token = "0x1700011D")]
		public bool IsNestedAssembly
		{
			[Token(Token = "0x6000CBA")]
			[Address(RVA = "0x9E86B0", Offset = "0x9E7AB0", VA = "0x109E86B0", Slot = "68")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value indicating whether the fields of the current type are laid out at explicitly specified offsets.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="P:System.Type.Attributes" /> property of the current type includes <see cref="F:System.Reflection.TypeAttributes.ExplicitLayout" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700011E RID: 286
		// (get) Token: 0x06000CBB RID: 3259 RVA: 0x0000AF98 File Offset: 0x00009198
		[Token(Token = "0x1700011E")]
		public bool IsExplicitLayout
		{
			[Token(Token = "0x6000CBB")]
			[Address(RVA = "0x9E85A0", Offset = "0x9E79A0", VA = "0x109E85A0", Slot = "69")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Type" /> is a class or a delegate; that is, not a value type or interface.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Type" /> is a class; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700011F RID: 287
		// (get) Token: 0x06000CBC RID: 3260 RVA: 0x0000AFB0 File Offset: 0x000091B0
		[Token(Token = "0x1700011F")]
		public bool IsClass
		{
			[Token(Token = "0x6000CBC")]
			[Address(RVA = "0x9E8480", Offset = "0x9E7880", VA = "0x109E8480", Slot = "70")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Type" /> is an interface; that is, not a class or a value type.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Type" /> is an interface; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06000CBD RID: 3261 RVA: 0x0000AFC8 File Offset: 0x000091C8
		[Token(Token = "0x17000120")]
		public bool IsInterface
		{
			[Token(Token = "0x6000CBD")]
			[Address(RVA = "0x9E85D0", Offset = "0x9E79D0", VA = "0x109E85D0", Slot = "71")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Type" /> is a value type.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Type" /> is a value type; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06000CBE RID: 3262 RVA: 0x0000AFE0 File Offset: 0x000091E0
		[Token(Token = "0x17000121")]
		public bool IsValueType
		{
			[Token(Token = "0x6000CBE")]
			[Address(RVA = "0x1C6690", Offset = "0x1C5A90", VA = "0x101C6690", Slot = "72")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Type" /> is abstract and must be overridden.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Type" /> is abstract; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000122 RID: 290
		// (get) Token: 0x06000CBF RID: 3263 RVA: 0x0000AFF8 File Offset: 0x000091F8
		[Token(Token = "0x17000122")]
		public bool IsAbstract
		{
			[Token(Token = "0x6000CBF")]
			[Address(RVA = "0x9E83F0", Offset = "0x9E77F0", VA = "0x109E83F0", Slot = "73")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Type" /> is declared sealed.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Type" /> is declared sealed; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000CC0 RID: 3264 RVA: 0x0000B010 File Offset: 0x00009210
		[Token(Token = "0x17000123")]
		public bool IsSealed
		{
			[Token(Token = "0x6000CC0")]
			[Address(RVA = "0x9E8870", Offset = "0x9E7C70", VA = "0x109E8870", Slot = "74")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value indicating whether the current <see cref="T:System.Type" /> represents an enumeration.</summary>
		/// <returns>
		///   <see langword="true" /> if the current <see cref="T:System.Type" /> represents an enumeration; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000CC1 RID: 3265 RVA: 0x0000B028 File Offset: 0x00009228
		[Token(Token = "0x17000124")]
		public virtual bool IsEnum
		{
			[Token(Token = "0x6000CC1")]
			[Address(RVA = "0x9E8530", Offset = "0x9E7930", VA = "0x109E8530", Slot = "75")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Type" /> is serializable.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Type" /> is serializable; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06000CC2 RID: 3266 RVA: 0x0000B040 File Offset: 0x00009240
		[Token(Token = "0x17000125")]
		public virtual bool IsSerializable
		{
			[Token(Token = "0x6000CC2")]
			[Address(RVA = "0x9E88A0", Offset = "0x9E7CA0", VA = "0x109E88A0", Slot = "76")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value that indicates whether the type is an array.</summary>
		/// <returns>
		///   <see langword="true" /> if the current type is an array; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000126 RID: 294
		// (get) Token: 0x06000CC3 RID: 3267 RVA: 0x0000B058 File Offset: 0x00009258
		[Token(Token = "0x17000126")]
		public bool IsArray
		{
			[Token(Token = "0x6000CC3")]
			[Address(RVA = "0x9E8420", Offset = "0x9E7820", VA = "0x109E8420", Slot = "77")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x06000CC4 RID: 3268 RVA: 0x0000B070 File Offset: 0x00009270
		[Token(Token = "0x17000127")]
		internal virtual bool IsSzArray
		{
			[Token(Token = "0x6000CC4")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "78")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value indicating whether the current type is a generic type.</summary>
		/// <returns>
		///   <see langword="true" /> if the current type is a generic type; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000128 RID: 296
		// (get) Token: 0x06000CC5 RID: 3269 RVA: 0x0000B088 File Offset: 0x00009288
		[Token(Token = "0x17000128")]
		public virtual bool IsGenericType
		{
			[Token(Token = "0x6000CC5")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "79")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value indicating whether the current <see cref="T:System.Type" /> represents a generic type definition, from which other generic types can be constructed.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Type" /> object represents a generic type definition; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000129 RID: 297
		// (get) Token: 0x06000CC6 RID: 3270 RVA: 0x0000B0A0 File Offset: 0x000092A0
		[Token(Token = "0x17000129")]
		public virtual bool IsGenericTypeDefinition
		{
			[Token(Token = "0x6000CC6")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "80")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value that indicates whether this object represents a constructed generic type. You can create instances of a constructed generic type.</summary>
		/// <returns>
		///   <see langword="true" /> if this object represents a constructed generic type; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700012A RID: 298
		// (get) Token: 0x06000CC7 RID: 3271 RVA: 0x0000B0B8 File Offset: 0x000092B8
		[Token(Token = "0x1700012A")]
		public virtual bool IsConstructedGenericType
		{
			[Token(Token = "0x6000CC7")]
			[Address(RVA = "0x9E84C0", Offset = "0x9E78C0", VA = "0x109E84C0", Slot = "81")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value indicating whether the current <see cref="T:System.Type" /> represents a type parameter in the definition of a generic type or method.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Type" /> object represents a type parameter of a generic type definition or generic method definition; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06000CC8 RID: 3272 RVA: 0x0000B0D0 File Offset: 0x000092D0
		[Token(Token = "0x1700012B")]
		public virtual bool IsGenericParameter
		{
			[Token(Token = "0x6000CC8")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "82")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets the position of the type parameter in the type parameter list of the generic type or method that declared the parameter, when the <see cref="T:System.Type" /> object represents a type parameter of a generic type or a generic method.</summary>
		/// <returns>The position of a type parameter in the type parameter list of the generic type or method that defines the parameter. Position numbers begin at 0.</returns>
		/// <exception cref="T:System.InvalidOperationException">The current type does not represent a type parameter. That is, <see cref="P:System.Type.IsGenericParameter" /> returns <see langword="false" />.</exception>
		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06000CC9 RID: 3273 RVA: 0x0000B0E8 File Offset: 0x000092E8
		[Token(Token = "0x1700012C")]
		public virtual int GenericParameterPosition
		{
			[Token(Token = "0x6000CC9")]
			[Address(RVA = "0x9E8370", Offset = "0x9E7770", VA = "0x109E8370", Slot = "83")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets a value indicating whether the current <see cref="T:System.Type" /> object has type parameters that have not been replaced by specific types.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Type" /> object is itself a generic type parameter or has type parameters for which specific types have not been supplied; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700012D RID: 301
		// (get) Token: 0x06000CCA RID: 3274 RVA: 0x0000B100 File Offset: 0x00009300
		[Token(Token = "0x1700012D")]
		public virtual bool ContainsGenericParameters
		{
			[Token(Token = "0x6000CCA")]
			[Address(RVA = "0x9E80A0", Offset = "0x9E74A0", VA = "0x109E80A0", Slot = "84")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Returns an array of <see cref="T:System.Type" /> objects that represent the constraints on the current generic type parameter.</summary>
		/// <returns>An array of <see cref="T:System.Type" /> objects that represent the constraints on the current generic type parameter.</returns>
		/// <exception cref="T:System.InvalidOperationException">The current <see cref="T:System.Type" /> object is not a generic type parameter. That is, the <see cref="P:System.Type.IsGenericParameter" /> property returns <see langword="false" />.</exception>
		// Token: 0x06000CCB RID: 3275 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000CCB")]
		[Address(RVA = "0x9E6190", Offset = "0x9E5590", VA = "0x109E6190", Slot = "85")]
		public virtual Type[] GetGenericParameterConstraints()
		{
			return null;
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Type" /> is passed by reference.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Type" /> is passed by reference; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700012E RID: 302
		// (get) Token: 0x06000CCC RID: 3276 RVA: 0x0000B118 File Offset: 0x00009318
		[Token(Token = "0x1700012E")]
		public bool IsByRef
		{
			[Token(Token = "0x6000CCC")]
			[Address(RVA = "0x9E8440", Offset = "0x9E7840", VA = "0x109E8440", Slot = "86")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Type" /> is a pointer.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Type" /> is a pointer; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700012F RID: 303
		// (get) Token: 0x06000CCD RID: 3277 RVA: 0x0000B130 File Offset: 0x00009330
		[Token(Token = "0x1700012F")]
		public bool IsPointer
		{
			[Token(Token = "0x6000CCD")]
			[Address(RVA = "0x9E87B0", Offset = "0x9E7BB0", VA = "0x109E87B0", Slot = "87")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Type" /> is one of the primitive types.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Type" /> is one of the primitive types; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000130 RID: 304
		// (get) Token: 0x06000CCE RID: 3278 RVA: 0x0000B148 File Offset: 0x00009348
		[Token(Token = "0x17000130")]
		public bool IsPrimitive
		{
			[Token(Token = "0x6000CCE")]
			[Address(RVA = "0x9E87D0", Offset = "0x9E7BD0", VA = "0x109E87D0", Slot = "88")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Type" /> is a COM object.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Type" /> is a COM object; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000131 RID: 305
		// (get) Token: 0x06000CCF RID: 3279 RVA: 0x0000B160 File Offset: 0x00009360
		[Token(Token = "0x17000131")]
		public bool IsCOMObject
		{
			[Token(Token = "0x6000CCF")]
			[Address(RVA = "0x9E8460", Offset = "0x9E7860", VA = "0x109E8460", Slot = "89")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value indicating whether the current <see cref="T:System.Type" /> encompasses or refers to another type; that is, whether the current <see cref="T:System.Type" /> is an array, a pointer, or is passed by reference.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Type" /> is an array, a pointer, or is passed by reference; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000132 RID: 306
		// (get) Token: 0x06000CD0 RID: 3280 RVA: 0x0000B178 File Offset: 0x00009378
		[Token(Token = "0x17000132")]
		public bool HasElementType
		{
			[Token(Token = "0x6000CD0")]
			[Address(RVA = "0x9E83D0", Offset = "0x9E77D0", VA = "0x109E83D0", Slot = "90")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Type" /> can be hosted in a context.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Type" /> can be hosted in a context; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000133 RID: 307
		// (get) Token: 0x06000CD1 RID: 3281 RVA: 0x0000B190 File Offset: 0x00009390
		[Token(Token = "0x17000133")]
		public bool IsContextful
		{
			[Token(Token = "0x6000CD1")]
			[Address(RVA = "0x9E8510", Offset = "0x9E7910", VA = "0x109E8510", Slot = "91")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Type" /> is marshaled by reference.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Type" /> is marshaled by reference; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000134 RID: 308
		// (get) Token: 0x06000CD2 RID: 3282 RVA: 0x0000B1A8 File Offset: 0x000093A8
		[Token(Token = "0x17000134")]
		public bool IsMarshalByRef
		{
			[Token(Token = "0x6000CD2")]
			[Address(RVA = "0x9E8690", Offset = "0x9E7A90", VA = "0x109E8690", Slot = "92")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Implements the <see cref="P:System.Type.IsValueType" /> property and determines whether the <see cref="T:System.Type" /> is a value type; that is, not a class or an interface.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Type" /> is a value type; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000CD3 RID: 3283 RVA: 0x0000B1C0 File Offset: 0x000093C0
		[Token(Token = "0x6000CD3")]
		[Address(RVA = "0x9E7CA0", Offset = "0x9E70A0", VA = "0x109E7CA0", Slot = "93")]
		protected virtual bool IsValueTypeImpl()
		{
			return default(bool);
		}

		/// <summary>When overridden in a derived class, implements the <see cref="P:System.Type.Attributes" /> property and gets a bitmask indicating the attributes associated with the <see cref="T:System.Type" />.</summary>
		/// <returns>A <see cref="T:System.Reflection.TypeAttributes" /> object representing the attribute set of the <see cref="T:System.Type" />.</returns>
		// Token: 0x06000CD4 RID: 3284
		[Token(Token = "0x6000CD4")]
		[Address(Slot = "94")]
		protected abstract TypeAttributes GetAttributeFlagsImpl();

		/// <summary>When overridden in a derived class, implements the <see cref="P:System.Type.IsArray" /> property and determines whether the <see cref="T:System.Type" /> is an array.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Type" /> is an array; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000CD5 RID: 3285
		[Token(Token = "0x6000CD5")]
		[Address(Slot = "95")]
		protected abstract bool IsArrayImpl();

		/// <summary>When overridden in a derived class, implements the <see cref="P:System.Type.IsByRef" /> property and determines whether the <see cref="T:System.Type" /> is passed by reference.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Type" /> is passed by reference; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000CD6 RID: 3286
		[Token(Token = "0x6000CD6")]
		[Address(Slot = "96")]
		protected abstract bool IsByRefImpl();

		/// <summary>When overridden in a derived class, implements the <see cref="P:System.Type.IsPointer" /> property and determines whether the <see cref="T:System.Type" /> is a pointer.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Type" /> is a pointer; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000CD7 RID: 3287
		[Token(Token = "0x6000CD7")]
		[Address(Slot = "97")]
		protected abstract bool IsPointerImpl();

		/// <summary>When overridden in a derived class, implements the <see cref="P:System.Type.IsPrimitive" /> property and determines whether the <see cref="T:System.Type" /> is one of the primitive types.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Type" /> is one of the primitive types; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000CD8 RID: 3288
		[Token(Token = "0x6000CD8")]
		[Address(Slot = "98")]
		protected abstract bool IsPrimitiveImpl();

		/// <summary>When overridden in a derived class, implements the <see cref="P:System.Type.IsCOMObject" /> property and determines whether the <see cref="T:System.Type" /> is a COM object.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Type" /> is a COM object; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000CD9 RID: 3289
		[Token(Token = "0x6000CD9")]
		[Address(Slot = "99")]
		protected abstract bool IsCOMObjectImpl();

		/// <summary>Substitutes the elements of an array of types for the type parameters of the current generic type definition and returns a <see cref="T:System.Type" /> object representing the resulting constructed type.</summary>
		/// <param name="typeArguments">An array of types to be substituted for the type parameters of the current generic type.</param>
		/// <returns>A <see cref="T:System.Type" /> representing the constructed type formed by substituting the elements of <paramref name="typeArguments" /> for the type parameters of the current generic type.</returns>
		/// <exception cref="T:System.InvalidOperationException">The current type does not represent a generic type definition. That is, <see cref="P:System.Type.IsGenericTypeDefinition" /> returns <see langword="false" />.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="typeArguments" /> is <see langword="null" />.  
		/// -or-  
		/// Any element of <paramref name="typeArguments" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The number of elements in <paramref name="typeArguments" /> is not the same as the number of type parameters in the current generic type definition.  
		///  -or-  
		///  Any element of <paramref name="typeArguments" /> does not satisfy the constraints specified for the corresponding type parameter of the current generic type.  
		///  -or-  
		///  <paramref name="typeArguments" /> contains an element that is a pointer type (<see cref="P:System.Type.IsPointer" /> returns <see langword="true" />), a by-ref type (<see cref="P:System.Type.IsByRef" /> returns <see langword="true" />), or <see cref="T:System.Void" />.</exception>
		/// <exception cref="T:System.NotSupportedException">The invoked method is not supported in the base class. Derived classes must provide an implementation.</exception>
		// Token: 0x06000CDA RID: 3290 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000CDA")]
		[Address(RVA = "0x9E7E00", Offset = "0x9E7200", VA = "0x109E7E00", Slot = "100")]
		public virtual Type MakeGenericType(params Type[] typeArguments)
		{
			return null;
		}

		/// <summary>Implements the <see cref="P:System.Type.IsContextful" /> property and determines whether the <see cref="T:System.Type" /> can be hosted in a context.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Type" /> can be hosted in a context; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000CDB RID: 3291 RVA: 0x0000B1D8 File Offset: 0x000093D8
		[Token(Token = "0x6000CDB")]
		[Address(RVA = "0x9E7420", Offset = "0x9E6820", VA = "0x109E7420", Slot = "101")]
		protected virtual bool IsContextfulImpl()
		{
			return default(bool);
		}

		/// <summary>Implements the <see cref="P:System.Type.IsMarshalByRef" /> property and determines whether the <see cref="T:System.Type" /> is marshaled by reference.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Type" /> is marshaled by reference; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000CDC RID: 3292 RVA: 0x0000B1F0 File Offset: 0x000093F0
		[Token(Token = "0x6000CDC")]
		[Address(RVA = "0x9E7B70", Offset = "0x9E6F70", VA = "0x109E7B70", Slot = "102")]
		protected virtual bool IsMarshalByRefImpl()
		{
			return default(bool);
		}

		/// <summary>When overridden in a derived class, returns the <see cref="T:System.Type" /> of the object encompassed or referred to by the current array, pointer or reference type.</summary>
		/// <returns>The <see cref="T:System.Type" /> of the object encompassed or referred to by the current array, pointer, or reference type, or <see langword="null" /> if the current <see cref="T:System.Type" /> is not an array or a pointer, or is not passed by reference, or represents a generic type or a type parameter in the definition of a generic type or generic method.</returns>
		// Token: 0x06000CDD RID: 3293
		[Token(Token = "0x6000CDD")]
		[Address(Slot = "103")]
		public abstract Type GetElementType();

		/// <summary>Returns an array of <see cref="T:System.Type" /> objects that represent the type arguments of a closed generic type or the type parameters of a generic type definition.</summary>
		/// <returns>An array of <see cref="T:System.Type" /> objects that represent the type arguments of a generic type. Returns an empty array if the current type is not a generic type.</returns>
		/// <exception cref="T:System.NotSupportedException">The invoked method is not supported in the base class. Derived classes must provide an implementation.</exception>
		// Token: 0x06000CDE RID: 3294 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000CDE")]
		[Address(RVA = "0x9E6130", Offset = "0x9E5530", VA = "0x109E6130", Slot = "104")]
		public virtual Type[] GetGenericArguments()
		{
			return null;
		}

		/// <summary>Returns a <see cref="T:System.Type" /> object that represents a generic type definition from which the current generic type can be constructed.</summary>
		/// <returns>A <see cref="T:System.Type" /> object representing a generic type from which the current type can be constructed.</returns>
		/// <exception cref="T:System.InvalidOperationException">The current type is not a generic type.  That is, <see cref="P:System.Type.IsGenericType" /> returns <see langword="false" />.</exception>
		/// <exception cref="T:System.NotSupportedException">The invoked method is not supported in the base class. Derived classes must provide an implementation.</exception>
		// Token: 0x06000CDF RID: 3295 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000CDF")]
		[Address(RVA = "0x9E6230", Offset = "0x9E5630", VA = "0x109E6230", Slot = "105")]
		public virtual Type GetGenericTypeDefinition()
		{
			return null;
		}

		/// <summary>When overridden in a derived class, implements the <see cref="P:System.Type.HasElementType" /> property and determines whether the current <see cref="T:System.Type" /> encompasses or refers to another type; that is, whether the current <see cref="T:System.Type" /> is an array, a pointer, or is passed by reference.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Type" /> is an array, a pointer, or is passed by reference; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000CE0 RID: 3296
		[Token(Token = "0x6000CE0")]
		[Address(Slot = "106")]
		protected abstract bool HasElementTypeImpl();

		// Token: 0x06000CE1 RID: 3297 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000CE1")]
		[Address(RVA = "0x9E6A10", Offset = "0x9E5E10", VA = "0x109E6A10")]
		internal Type GetRootElementType()
		{
			return null;
		}

		/// <summary>Returns the names of the members of the current enumeration type.</summary>
		/// <returns>An array that contains the names of the members of the enumeration.</returns>
		/// <exception cref="T:System.ArgumentException">The current type is not an enumeration.</exception>
		// Token: 0x06000CE2 RID: 3298 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000CE2")]
		[Address(RVA = "0x9E5E80", Offset = "0x9E5280", VA = "0x109E5E80", Slot = "107")]
		public virtual string[] GetEnumNames()
		{
			return null;
		}

		/// <summary>Returns an array of the values of the constants in the current enumeration type.</summary>
		/// <returns>An array that contains the values. The elements of the array are sorted by the binary values (that is, the unsigned values) of the enumeration constants.</returns>
		/// <exception cref="T:System.ArgumentException">The current type is not an enumeration.</exception>
		// Token: 0x06000CE3 RID: 3299 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000CE3")]
		[Address(RVA = "0x9E6060", Offset = "0x9E5460", VA = "0x109E6060", Slot = "108")]
		public virtual Array GetEnumValues()
		{
			return null;
		}

		// Token: 0x06000CE4 RID: 3300 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000CE4")]
		[Address(RVA = "0x9E5F30", Offset = "0x9E5330", VA = "0x109E5F30")]
		private Array GetEnumRawConstantValues()
		{
			return null;
		}

		// Token: 0x06000CE5 RID: 3301 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000CE5")]
		[Address(RVA = "0x9E5890", Offset = "0x9E4C90", VA = "0x109E5890")]
		private void GetEnumData(out string[] enumNames, out Array enumValues)
		{
		}

		/// <summary>Returns the underlying type of the current enumeration type.</summary>
		/// <returns>The underlying type of the current enumeration.</returns>
		/// <exception cref="T:System.ArgumentException">The current type is not an enumeration.  
		///  -or-  
		///  The enumeration type is not valid, because it contains more than one instance field.</exception>
		// Token: 0x06000CE6 RID: 3302 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000CE6")]
		[Address(RVA = "0x9E5F60", Offset = "0x9E5360", VA = "0x109E5F60", Slot = "109")]
		public virtual Type GetEnumUnderlyingType()
		{
			return null;
		}

		/// <summary>Returns a value that indicates whether the specified value exists in the current enumeration type.</summary>
		/// <param name="value">The value to be tested.</param>
		/// <returns>
		///   <see langword="true" /> if the specified value is a member of the current enumeration type; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentException">The current type is not an enumeration.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="value" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">
		///   <paramref name="value" /> is of a type that cannot be the underlying type of an enumeration.</exception>
		// Token: 0x06000CE7 RID: 3303 RVA: 0x0000B208 File Offset: 0x00009408
		[Token(Token = "0x6000CE7")]
		[Address(RVA = "0x9E74A0", Offset = "0x9E68A0", VA = "0x109E74A0", Slot = "110")]
		public virtual bool IsEnumDefined(object value)
		{
			return default(bool);
		}

		/// <summary>Returns the name of the constant that has the specified value, for the current enumeration type.</summary>
		/// <param name="value">The value whose name is to be retrieved.</param>
		/// <returns>The name of the member of the current enumeration type that has the specified value, or <see langword="null" /> if no such constant is found.</returns>
		/// <exception cref="T:System.ArgumentException">The current type is not an enumeration.  
		///  -or-  
		///  <paramref name="value" /> is neither of the current type nor does it have the same underlying type as the current type.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="value" /> is <see langword="null" />.</exception>
		// Token: 0x06000CE8 RID: 3304 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000CE8")]
		[Address(RVA = "0x9E5BD0", Offset = "0x9E4FD0", VA = "0x109E5BD0", Slot = "111")]
		public virtual string GetEnumName(object value)
		{
			return null;
		}

		// Token: 0x06000CE9 RID: 3305 RVA: 0x0000B220 File Offset: 0x00009420
		[Token(Token = "0x6000CE9")]
		[Address(RVA = "0x9E50D0", Offset = "0x9E44D0", VA = "0x109E50D0")]
		private static int BinarySearch(Array array, object value)
		{
			return 0;
		}

		// Token: 0x06000CEA RID: 3306 RVA: 0x0000B238 File Offset: 0x00009438
		[Token(Token = "0x6000CEA")]
		[Address(RVA = "0x9E7920", Offset = "0x9E6D20", VA = "0x109E7920")]
		internal static bool IsIntegerType(Type t)
		{
			return default(bool);
		}

		/// <summary>Indicates the type provided by the common language runtime that represents this type.</summary>
		/// <returns>The underlying system type for the <see cref="T:System.Type" />.</returns>
		// Token: 0x17000135 RID: 309
		// (get) Token: 0x06000CEB RID: 3307
		[Token(Token = "0x17000135")]
		public abstract Type UnderlyingSystemType { [Token(Token = "0x6000CEB")] [Address(Slot = "112")] get; }

		/// <summary>Determines whether the current <see cref="T:System.Type" /> derives from the specified <see cref="T:System.Type" />.</summary>
		/// <param name="c">The type to compare with the current type.</param>
		/// <returns>
		///   <see langword="true" /> if the current <see langword="Type" /> derives from <paramref name="c" />; otherwise, <see langword="false" />. This method also returns <see langword="false" /> if <paramref name="c" /> and the current <see langword="Type" /> are equal.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="c" /> is <see langword="null" />.</exception>
		// Token: 0x06000CEC RID: 3308 RVA: 0x0000B250 File Offset: 0x00009450
		[Token(Token = "0x6000CEC")]
		[Address(RVA = "0x9E7BF0", Offset = "0x9E6FF0", VA = "0x109E7BF0", Slot = "113")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
		public virtual bool IsSubclassOf(Type c)
		{
			return default(bool);
		}

		/// <summary>Determines whether the specified object is an instance of the current <see cref="T:System.Type" />.</summary>
		/// <param name="o">The object to compare with the current type.</param>
		/// <returns>
		///   <see langword="true" /> if the current <see langword="Type" /> is in the inheritance hierarchy of the object represented by <paramref name="o" />, or if the current <see langword="Type" /> is an interface that <paramref name="o" /> implements. <see langword="false" /> if neither of these conditions is the case, if <paramref name="o" /> is <see langword="null" />, or if the current <see langword="Type" /> is an open generic type (that is, <see cref="P:System.Type.ContainsGenericParameters" /> returns <see langword="true" />).</returns>
		// Token: 0x06000CED RID: 3309 RVA: 0x0000B268 File Offset: 0x00009468
		[Token(Token = "0x6000CED")]
		[Address(RVA = "0x9E78F0", Offset = "0x9E6CF0", VA = "0x109E78F0", Slot = "114")]
		public virtual bool IsInstanceOfType(object o)
		{
			return default(bool);
		}

		/// <summary>Determines whether an instance of a specified type can be assigned to an instance of the current type.</summary>
		/// <param name="c">The type to compare with the current type.</param>
		/// <returns>
		///   <see langword="true" /> if any of the following conditions is true:  
		///
		/// <paramref name="c" /> and the current instance represent the same type.  
		///
		/// <paramref name="c" /> is derived either directly or indirectly from the current instance. <paramref name="c" /> is derived directly from the current instance if it inherits from the current instance; <paramref name="c" /> is derived indirectly from the current instance if it inherits from a succession of one or more classes that inherit from the current instance.  
		///
		/// The current instance is an interface that <paramref name="c" /> implements.  
		///
		/// <paramref name="c" /> is a generic type parameter, and the current instance represents one of the constraints of <paramref name="c" />.  
		///  In the following example, the current instance is a <see cref="T:System.Type" /> object that represents the <see cref="T:System.IO.Stream" /> class. GenericWithConstraint is a generic type whose generic type parameter must be of type    <see cref="T:System.IO.Stream" />. Passing its generic type parameter to the <see cref="M:System.Type.IsAssignableFrom(System.Type)" /> indicates that  an instance of the generic type parameter can be assigned to an <see cref="T:System.IO.Stream" /> object.  
		/// using System;
		/// using System.IO;
		///
		/// public class Example
		/// {
		///    public static void Main()
		///    {
		/// Type t = typeof(Stream);
		/// Type genericT = typeof(GenericWithConstraint&lt;&gt;);
		/// Type genericParam = genericT.GetGenericArguments()[0];
		/// Console.WriteLine(t.IsAssignableFrom(genericParam));  
		/// // Displays True.
		///    }
		/// }
		///
		/// public class GenericWithConstraint&lt;T&gt; where T : Stream
		/// {}
		/// Imports System.IO
		///
		/// Module Example
		///    Public Sub Main()
		/// Dim t As Type = GetType(Stream)
		/// Dim genericT As Type = GetType(GenericWithConstraint(Of ))
		/// Dim genericParam As Type = genericT.GetGenericArguments()(0)
		/// Console.WriteLine(t.IsAssignableFrom(genericParam))  
		/// ' Displays True.
		///    End Sub
		/// End Module
		///
		/// Public Class GenericWithConstraint(Of T As Stream)
		/// End Class
		///
		/// <paramref name="c" /> represents a value type, and the current instance represents Nullable&lt;c&gt; (Nullable(Of c) in Visual Basic).  
		///
		///
		///  <see langword="false" /> if none of these conditions are true, or if <paramref name="c" /> is <see langword="null" />.</returns>
		// Token: 0x06000CEE RID: 3310 RVA: 0x0000B280 File Offset: 0x00009480
		[Token(Token = "0x6000CEE")]
		[Address(RVA = "0x9E71B0", Offset = "0x9E65B0", VA = "0x109E71B0", Slot = "115")]
		public virtual bool IsAssignableFrom(Type c)
		{
			return default(bool);
		}

		/// <summary>Determines whether two COM types have the same identity and are eligible for type equivalence.</summary>
		/// <param name="other">The COM type that is tested for equivalence with the current type.</param>
		/// <returns>
		///   <see langword="true" /> if the COM types are equivalent; otherwise, <see langword="false" />. This method also returns <see langword="false" /> if one type is in an assembly that is loaded for execution, and the other is in an assembly that is loaded into the reflection-only context.</returns>
		// Token: 0x06000CEF RID: 3311 RVA: 0x0000B298 File Offset: 0x00009498
		[Token(Token = "0x6000CEF")]
		[Address(RVA = "0x9E78A0", Offset = "0x9E6CA0", VA = "0x109E78A0", Slot = "116")]
		public virtual bool IsEquivalentTo(Type other)
		{
			return default(bool);
		}

		// Token: 0x06000CF0 RID: 3312 RVA: 0x0000B2B0 File Offset: 0x000094B0
		[Token(Token = "0x6000CF0")]
		[Address(RVA = "0x9E7090", Offset = "0x9E6490", VA = "0x109E7090")]
		internal bool ImplementInterface(Type ifaceType)
		{
			return default(bool);
		}

		// Token: 0x06000CF1 RID: 3313 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000CF1")]
		[Address(RVA = "0x9E5510", Offset = "0x9E4910", VA = "0x109E5510")]
		internal string FormatTypeName()
		{
			return null;
		}

		// Token: 0x06000CF2 RID: 3314 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000CF2")]
		[Address(RVA = "0x9E5530", Offset = "0x9E4930", VA = "0x109E5530", Slot = "117")]
		internal virtual string FormatTypeName(bool serialization)
		{
			return null;
		}

		/// <summary>Returns a <see langword="String" /> representing the name of the current <see langword="Type" />.</summary>
		/// <returns>A <see cref="T:System.String" /> representing the name of the current <see cref="T:System.Type" />.</returns>
		// Token: 0x06000CF3 RID: 3315 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000CF3")]
		[Address(RVA = "0x9E7EB0", Offset = "0x9E72B0", VA = "0x109E7EB0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		/// <summary>Determines if the underlying system type of the current <see cref="T:System.Type" /> object is the same as the underlying system type of the specified <see cref="T:System.Object" />.</summary>
		/// <param name="o">The object whose underlying system type is to be compared with the underlying system type of the current <see cref="T:System.Type" />. For the comparison to succeed, <paramref name="o" /> must be able to be cast or converted to an object of type   <see cref="T:System.Type" />.</param>
		/// <returns>
		///   <see langword="true" /> if the underlying system type of <paramref name="o" /> is the same as the underlying system type of the current <see cref="T:System.Type" />; otherwise, <see langword="false" />. This method also returns <see langword="false" /> if: .  
		///
		/// <paramref name="o" /> is <see langword="null" />.  
		///
		/// <paramref name="o" /> cannot be cast or converted to a <see cref="T:System.Type" /> object.</returns>
		// Token: 0x06000CF4 RID: 3316 RVA: 0x0000B2C8 File Offset: 0x000094C8
		[Token(Token = "0x6000CF4")]
		[Address(RVA = "0x9E52B0", Offset = "0x9E46B0", VA = "0x109E52B0", Slot = "0")]
		public override bool Equals(object o)
		{
			return default(bool);
		}

		/// <summary>Determines if the underlying system type of the current <see cref="T:System.Type" /> is the same as the underlying system type of the specified <see cref="T:System.Type" />.</summary>
		/// <param name="o">The object whose underlying system type is to be compared with the underlying system type of the current <see cref="T:System.Type" />.</param>
		/// <returns>
		///   <see langword="true" /> if the underlying system type of <paramref name="o" /> is the same as the underlying system type of the current <see cref="T:System.Type" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000CF5 RID: 3317 RVA: 0x0000B2E0 File Offset: 0x000094E0
		[Token(Token = "0x6000CF5")]
		[Address(RVA = "0x9E5260", Offset = "0x9E4660", VA = "0x109E5260", Slot = "118")]
		public virtual bool Equals(Type o)
		{
			return default(bool);
		}

		/// <summary>Indicates whether two <see cref="T:System.Type" /> objects are equal.</summary>
		/// <param name="left">The first object to compare.</param>
		/// <param name="right">The second object to compare.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="left" /> is equal to <paramref name="right" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000CF6 RID: 3318 RVA: 0x0000B2F8 File Offset: 0x000094F8
		[Token(Token = "0x6000CF6")]
		[Address(RVA = "0x2C3090", Offset = "0x2C2490", VA = "0x102C3090")]
		public static bool operator ==(Type left, Type right)
		{
			return default(bool);
		}

		/// <summary>Indicates whether two <see cref="T:System.Type" /> objects are not equal.</summary>
		/// <param name="left">The first object to compare.</param>
		/// <param name="right">The second object to compare.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="left" /> is not equal to <paramref name="right" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000CF7 RID: 3319 RVA: 0x0000B310 File Offset: 0x00009510
		[Token(Token = "0x6000CF7")]
		[Address(RVA = "0x3578E0", Offset = "0x356CE0", VA = "0x103578E0")]
		public static bool operator !=(Type left, Type right)
		{
			return default(bool);
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>The hash code for this instance.</returns>
		// Token: 0x06000CF8 RID: 3320 RVA: 0x0000B328 File Offset: 0x00009528
		[Token(Token = "0x6000CF8")]
		[Address(RVA = "0x9E6290", Offset = "0x9E5690", VA = "0x109E6290", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Gets the current <see cref="T:System.Type" />.</summary>
		/// <returns>The current <see cref="T:System.Type" />.</returns>
		/// <exception cref="T:System.Reflection.TargetInvocationException">A class initializer is invoked and throws an exception.</exception>
		// Token: 0x06000CF9 RID: 3321 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000CF9")]
		[Address(RVA = "0x3DF930", Offset = "0x3DED30", VA = "0x103DF930", Slot = "119")]
		public new Type GetType()
		{
			return null;
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x06000CFA RID: 3322 RVA: 0x0000B340 File Offset: 0x00009540
		[Token(Token = "0x17000136")]
		public virtual bool IsSZArray
		{
			[Token(Token = "0x6000CFA")]
			[Address(RVA = "0x9E8820", Offset = "0x9E7C20", VA = "0x109E8820", Slot = "120")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000CFB RID: 3323 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000CFB")]
		[Address(RVA = "0x9E8B80", Offset = "0x9E7F80", VA = "0x109E8B80")]
		private static Type internal_from_name(string name, bool throwOnError, bool ignoreCase)
		{
			return null;
		}

		/// <summary>Gets the <see cref="T:System.Type" /> with the specified name, performing a case-sensitive search.</summary>
		/// <param name="typeName">The assembly-qualified name of the type to get. See <see cref="P:System.Type.AssemblyQualifiedName" />. If the type is in the currently executing assembly or in Mscorlib.dll, it is sufficient to supply the type name qualified by its namespace.</param>
		/// <returns>The type with the specified name, if found; otherwise, <see langword="null" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="typeName" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Reflection.TargetInvocationException">A class initializer is invoked and throws an exception.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="typeName" /> represents a generic type that has a pointer type, a <see langword="ByRef" /> type, or <see cref="T:System.Void" /> as one of its type arguments.  
		/// -or-  
		/// <paramref name="typeName" /> represents a generic type that has an incorrect number of type arguments.  
		/// -or-  
		/// <paramref name="typeName" /> represents a generic type, and one of its type arguments does not satisfy the constraints for the corresponding type parameter.</exception>
		/// <exception cref="T:System.TypeLoadException">
		///   <paramref name="typeName" /> represents an array of <see cref="T:System.TypedReference" />.</exception>
		/// <exception cref="T:System.IO.FileLoadException">In the .NET for Windows Store apps or the Portable Class Library, catch the base class exception, <see cref="T:System.IO.IOException" />, instead.  
		///
		///
		///
		///
		///  The assembly or one of its dependencies was found, but could not be loaded.</exception>
		/// <exception cref="T:System.BadImageFormatException">The assembly or one of its dependencies is not valid.  
		///  -or-  
		///  Version 2.0 or later of the common language runtime is currently loaded, and the assembly was compiled with a later version.</exception>
		// Token: 0x06000CFC RID: 3324 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000CFC")]
		[Address(RVA = "0x9E6F00", Offset = "0x9E6300", VA = "0x109E6F00")]
		public static Type GetType(string typeName)
		{
			return null;
		}

		/// <summary>Gets the <see cref="T:System.Type" /> with the specified name, performing a case-sensitive search and specifying whether to throw an exception if the type is not found.</summary>
		/// <param name="typeName">The assembly-qualified name of the type to get. See <see cref="P:System.Type.AssemblyQualifiedName" />. If the type is in the currently executing assembly or in Mscorlib.dll, it is sufficient to supply the type name qualified by its namespace.</param>
		/// <param name="throwOnError">
		///   <see langword="true" /> to throw an exception if the type cannot be found; <see langword="false" /> to return <see langword="null" />. Specifying <see langword="false" /> also suppresses some other exception conditions, but not all of them. See the Exceptions section.</param>
		/// <returns>The type with the specified name. If the type is not found, the <paramref name="throwOnError" /> parameter specifies whether <see langword="null" /> is returned or an exception is thrown. In some cases, an exception is thrown regardless of the value of <paramref name="throwOnError" />. See the Exceptions section.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="typeName" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Reflection.TargetInvocationException">A class initializer is invoked and throws an exception.</exception>
		/// <exception cref="T:System.TypeLoadException">
		///   <paramref name="throwOnError" /> is <see langword="true" /> and the type is not found.  
		/// -or-  
		/// <paramref name="throwOnError" /> is <see langword="true" /> and <paramref name="typeName" /> contains invalid characters, such as an embedded tab.  
		/// -or-  
		/// <paramref name="throwOnError" /> is <see langword="true" /> and <paramref name="typeName" /> is an empty string.  
		/// -or-  
		/// <paramref name="throwOnError" /> is <see langword="true" /> and <paramref name="typeName" /> represents an array type with an invalid size.  
		/// -or-  
		/// <paramref name="typeName" /> represents an array of <see cref="T:System.TypedReference" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="throwOnError" /> is <see langword="true" /> and <paramref name="typeName" /> contains invalid syntax. For example, "MyType[,*,]".  
		/// -or-  
		/// <paramref name="typeName" /> represents a generic type that has a pointer type, a <see langword="ByRef" /> type, or <see cref="T:System.Void" /> as one of its type arguments.  
		/// -or-  
		/// <paramref name="typeName" /> represents a generic type that has an incorrect number of type arguments.  
		/// -or-  
		/// <paramref name="typeName" /> represents a generic type, and one of its type arguments does not satisfy the constraints for the corresponding type parameter.</exception>
		/// <exception cref="T:System.IO.FileNotFoundException">
		///   <paramref name="throwOnError" /> is <see langword="true" /> and the assembly or one of its dependencies was not found.</exception>
		/// <exception cref="T:System.IO.FileLoadException">In the .NET for Windows Store apps or the Portable Class Library, catch the base class exception, <see cref="T:System.IO.IOException" />, instead.  
		///
		///
		///
		///
		///  The assembly or one of its dependencies was found, but could not be loaded.</exception>
		/// <exception cref="T:System.BadImageFormatException">The assembly or one of its dependencies is not valid.  
		///  -or-  
		///  Version 2.0 or later of the common language runtime is currently loaded, and the assembly was compiled with a later version.</exception>
		// Token: 0x06000CFD RID: 3325 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000CFD")]
		[Address(RVA = "0x9E6E80", Offset = "0x9E6280", VA = "0x109E6E80")]
		public static Type GetType(string typeName, bool throwOnError)
		{
			return null;
		}

		/// <summary>Gets the <see cref="T:System.Type" /> with the specified name, specifying whether to throw an exception if the type is not found and whether to perform a case-sensitive search.</summary>
		/// <param name="typeName">The assembly-qualified name of the type to get. See <see cref="P:System.Type.AssemblyQualifiedName" />. If the type is in the currently executing assembly or in Mscorlib.dll, it is sufficient to supply the type name qualified by its namespace.</param>
		/// <param name="throwOnError">
		///   <see langword="true" /> to throw an exception if the type cannot be found; <see langword="false" /> to return <see langword="null" />. Specifying <see langword="false" /> also suppresses some other exception conditions, but not all of them. See the Exceptions section.</param>
		/// <param name="ignoreCase">
		///   <see langword="true" /> to perform a case-insensitive search for <paramref name="typeName" />, <see langword="false" /> to perform a case-sensitive search for <paramref name="typeName" />.</param>
		/// <returns>The type with the specified name. If the type is not found, the <paramref name="throwOnError" /> parameter specifies whether <see langword="null" /> is returned or an exception is thrown. In some cases, an exception is thrown regardless of the value of <paramref name="throwOnError" />. See the Exceptions section.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="typeName" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Reflection.TargetInvocationException">A class initializer is invoked and throws an exception.</exception>
		/// <exception cref="T:System.TypeLoadException">
		///   <paramref name="throwOnError" /> is <see langword="true" /> and the type is not found.  
		/// -or-  
		/// <paramref name="throwOnError" /> is <see langword="true" /> and <paramref name="typeName" /> contains invalid characters, such as an embedded tab.  
		/// -or-  
		/// <paramref name="throwOnError" /> is <see langword="true" /> and <paramref name="typeName" /> is an empty string.  
		/// -or-  
		/// <paramref name="throwOnError" /> is <see langword="true" /> and <paramref name="typeName" /> represents an array type with an invalid size.  
		/// -or-  
		/// <paramref name="typeName" /> represents an array of <see cref="T:System.TypedReference" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="throwOnError" /> is <see langword="true" /> and <paramref name="typeName" /> contains invalid syntax. For example, "MyType[,*,]".  
		/// -or-  
		/// <paramref name="typeName" /> represents a generic type that has a pointer type, a <see langword="ByRef" /> type, or <see cref="T:System.Void" /> as one of its type arguments.  
		/// -or-  
		/// <paramref name="typeName" /> represents a generic type that has an incorrect number of type arguments.  
		/// -or-  
		/// <paramref name="typeName" /> represents a generic type, and one of its type arguments does not satisfy the constraints for the corresponding type parameter.</exception>
		/// <exception cref="T:System.IO.FileNotFoundException">
		///   <paramref name="throwOnError" /> is <see langword="true" /> and the assembly or one of its dependencies was not found.</exception>
		/// <exception cref="T:System.IO.FileLoadException">The assembly or one of its dependencies was found, but could not be loaded.</exception>
		/// <exception cref="T:System.BadImageFormatException">The assembly or one of its dependencies is not valid.  
		///  -or-  
		///  Version 2.0 or later of the common language runtime is currently loaded, and the assembly was compiled with a later version.</exception>
		// Token: 0x06000CFE RID: 3326 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000CFE")]
		[Address(RVA = "0x9E6D40", Offset = "0x9E6140", VA = "0x109E6D40")]
		public static Type GetType(string typeName, bool throwOnError, bool ignoreCase)
		{
			return null;
		}

		/// <summary>Gets the type referenced by the specified type handle.</summary>
		/// <param name="handle">The object that refers to the type.</param>
		/// <returns>The type referenced by the specified <see cref="T:System.RuntimeTypeHandle" />, or <see langword="null" /> if the <see cref="P:System.RuntimeTypeHandle.Value" /> property of <paramref name="handle" /> is <see langword="null" />.</returns>
		/// <exception cref="T:System.Reflection.TargetInvocationException">A class initializer is invoked and throws an exception.</exception>
		// Token: 0x06000CFF RID: 3327 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000CFF")]
		[Address(RVA = "0x9E6C10", Offset = "0x9E6010", VA = "0x109E6C10")]
		public static Type GetTypeFromHandle(RuntimeTypeHandle handle)
		{
			return null;
		}

		// Token: 0x06000D00 RID: 3328 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000D00")]
		[Address(RVA = "0x9E8B70", Offset = "0x9E7F70", VA = "0x109E8B70")]
		private static Type internal_from_handle(IntPtr handle)
		{
			return null;
		}

		// Token: 0x06000D01 RID: 3329 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000D01")]
		[Address(RVA = "0x9E7F00", Offset = "0x9E7300", VA = "0x109E7F00")]
		static Type()
		{
		}

		/// <summary>Represents the member filter used on attributes. This field is read-only.</summary>
		// Token: 0x0400053A RID: 1338
		[Token(Token = "0x400053A")]
		public static readonly MemberFilter FilterAttribute;

		/// <summary>Represents the case-sensitive member filter used on names. This field is read-only.</summary>
		// Token: 0x0400053B RID: 1339
		[Token(Token = "0x400053B")]
		public static readonly MemberFilter FilterName;

		/// <summary>Represents the case-insensitive member filter used on names. This field is read-only.</summary>
		// Token: 0x0400053C RID: 1340
		[Token(Token = "0x400053C")]
		public static readonly MemberFilter FilterNameIgnoreCase;

		/// <summary>Represents a missing value in the <see cref="T:System.Type" /> information. This field is read-only.</summary>
		// Token: 0x0400053D RID: 1341
		[Token(Token = "0x400053D")]
		public static readonly object Missing;

		/// <summary>Separates names in the namespace of the <see cref="T:System.Type" />. This field is read-only.</summary>
		// Token: 0x0400053E RID: 1342
		[Token(Token = "0x400053E")]
		public static readonly char Delimiter;

		/// <summary>Represents an empty array of type <see cref="T:System.Type" />. This field is read-only.</summary>
		// Token: 0x0400053F RID: 1343
		[Token(Token = "0x400053F")]
		public static readonly Type[] EmptyTypes;

		// Token: 0x04000540 RID: 1344
		[Token(Token = "0x4000540")]
		private static Binder defaultBinder;

		// Token: 0x04000541 RID: 1345
		[Token(Token = "0x4000541")]
		private const BindingFlags DefaultLookup = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public;

		// Token: 0x04000542 RID: 1346
		[Token(Token = "0x4000542")]
		internal const BindingFlags DeclaredOnlyLookup = BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

		// Token: 0x04000543 RID: 1347
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000543")]
		internal RuntimeTypeHandle _impl;
	}
}
