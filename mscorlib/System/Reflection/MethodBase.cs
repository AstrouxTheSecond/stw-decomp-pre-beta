using System;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using Cpp2IlInjected;

namespace System.Reflection
{
	/// <summary>Provides information about methods and constructors.</summary>
	// Token: 0x0200021F RID: 543
	[Token(Token = "0x200021F")]
	[ComDefaultInterface(typeof(_MethodBase))]
	[Attribute(Name = "ClassInterfaceAttribute", RVA = "0x8E10", Offset = "0x8210")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x8E10", Offset = "0x8210")]
	[Serializable]
	public abstract class MethodBase : MemberInfo, _MethodBase
	{
		/// <summary>Gets method information by using the method's internal metadata representation (handle).</summary>
		/// <param name="handle">The method's handle.</param>
		/// <returns>A <see langword="MethodBase" /> containing information about the method.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="handle" /> is invalid.</exception>
		// Token: 0x060012EE RID: 4846 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60012EE")]
		[Address(RVA = "0xB02360", Offset = "0xB01760", VA = "0x10B02360")]
		public static MethodBase GetMethodFromHandle(RuntimeMethodHandle handle)
		{
			return null;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Reflection.MethodBase" /> class.</summary>
		// Token: 0x060012EF RID: 4847 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60012EF")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		protected MethodBase()
		{
		}

		/// <summary>Indicates whether two <see cref="T:System.Reflection.MethodBase" /> objects are equal.</summary>
		/// <param name="left">The first object to compare.</param>
		/// <param name="right">The second object to compare.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="left" /> is equal to <paramref name="right" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x060012F0 RID: 4848 RVA: 0x0000E610 File Offset: 0x0000C810
		[Token(Token = "0x60012F0")]
		[Address(RVA = "0xB02870", Offset = "0xB01C70", VA = "0x10B02870")]
		public static bool operator ==(MethodBase left, MethodBase right)
		{
			return default(bool);
		}

		/// <summary>Indicates whether two <see cref="T:System.Reflection.MethodBase" /> objects are not equal.</summary>
		/// <param name="left">The first object to compare.</param>
		/// <param name="right">The second object to compare.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="left" /> is not equal to <paramref name="right" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x060012F1 RID: 4849 RVA: 0x0000E628 File Offset: 0x0000C828
		[Token(Token = "0x60012F1")]
		[Address(RVA = "0xB02A40", Offset = "0xB01E40", VA = "0x10B02A40")]
		public static bool operator !=(MethodBase left, MethodBase right)
		{
			return default(bool);
		}

		/// <summary>Returns a value that indicates whether this instance is equal to a specified object.</summary>
		/// <param name="obj">An object to compare with this instance, or <see langword="null" />.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="obj" /> equals the type and value of this instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x060012F2 RID: 4850 RVA: 0x0000E640 File Offset: 0x0000C840
		[Token(Token = "0x60012F2")]
		[Address(RVA = "0x2C3090", Offset = "0x2C2490", VA = "0x102C3090", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x060012F3 RID: 4851 RVA: 0x0000E658 File Offset: 0x0000C858
		[Token(Token = "0x60012F3")]
		[Address(RVA = "0xAFC140", Offset = "0xAFB540", VA = "0x10AFC140", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x060012F4 RID: 4852 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60012F4")]
		[Address(RVA = "0xB02650", Offset = "0xB01A50", VA = "0x10B02650", Slot = "17")]
		internal virtual ParameterInfo[] GetParametersNoCopy()
		{
			return null;
		}

		/// <summary>When overridden in a derived class, gets the parameters of the specified method or constructor.</summary>
		/// <returns>An array of type <see langword="ParameterInfo" /> containing information that matches the signature of the method (or constructor) reflected by this <see langword="MethodBase" /> instance.</returns>
		// Token: 0x060012F5 RID: 4853
		[Token(Token = "0x60012F5")]
		[Address(Slot = "18")]
		public abstract ParameterInfo[] GetParameters();

		/// <summary>When overridden in a derived class, returns the <see cref="T:System.Reflection.MethodImplAttributes" /> flags.</summary>
		/// <returns>The <see langword="MethodImplAttributes" /> flags.</returns>
		// Token: 0x060012F6 RID: 4854
		[Token(Token = "0x60012F6")]
		[Address(Slot = "19")]
		public abstract MethodImplAttributes GetMethodImplementationFlags();

		/// <summary>Gets a handle to the internal metadata representation of a method.</summary>
		/// <returns>A <see cref="T:System.RuntimeMethodHandle" /> object.</returns>
		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x060012F7 RID: 4855
		[Token(Token = "0x170001E6")]
		public abstract RuntimeMethodHandle MethodHandle { [Token(Token = "0x60012F7")] [Address(Slot = "20")] get; }

		/// <summary>Gets the attributes associated with this method.</summary>
		/// <returns>One of the <see cref="T:System.Reflection.MethodAttributes" /> values.</returns>
		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x060012F8 RID: 4856
		[Token(Token = "0x170001E7")]
		public abstract MethodAttributes Attributes { [Token(Token = "0x60012F8")] [Address(Slot = "21")] get; }

		/// <summary>When overridden in a derived class, invokes the reflected method or constructor with the given parameters.</summary>
		/// <param name="obj">The object on which to invoke the method or constructor. If a method is static, this argument is ignored. If a constructor is static, this argument must be <see langword="null" /> or an instance of the class that defines the constructor.</param>
		/// <param name="invokeAttr">A bitmask that is a combination of 0 or more bit flags from <see cref="T:System.Reflection.BindingFlags" />. If <paramref name="binder" /> is <see langword="null" />, this parameter is assigned the value <see cref="F:System.Reflection.BindingFlags.Default" />; thus, whatever you pass in is ignored.</param>
		/// <param name="binder">An object that enables the binding, coercion of argument types, invocation of members, and retrieval of <see langword="MemberInfo" /> objects via reflection. If <paramref name="binder" /> is <see langword="null" />, the default binder is used.</param>
		/// <param name="parameters">An argument list for the invoked method or constructor. This is an array of objects with the same number, order, and type as the parameters of the method or constructor to be invoked. If there are no parameters, this should be <see langword="null" />.  
		///  If the method or constructor represented by this instance takes a ByRef parameter, there is no special attribute required for that parameter in order to invoke the method or constructor using this function. Any object in this array that is not explicitly initialized with a value will contain the default value for that object type. For reference-type elements, this value is <see langword="null" />. For value-type elements, this value is 0, 0.0, or <see langword="false" />, depending on the specific element type.</param>
		/// <param name="culture">An instance of <see langword="CultureInfo" /> used to govern the coercion of types. If this is <see langword="null" />, the <see langword="CultureInfo" /> for the current thread is used. (This is necessary to convert a <see langword="String" /> that represents 1000 to a <see langword="Double" /> value, for example, since 1000 is represented differently by different cultures.)</param>
		/// <returns>An <see langword="Object" /> containing the return value of the invoked method, or <see langword="null" /> in the case of a constructor, or <see langword="null" /> if the method's return type is <see langword="void" />. Before calling the method or constructor, <see langword="Invoke" /> checks to see if the user has access permission and verifies that the parameters are valid.</returns>
		/// <exception cref="T:System.Reflection.TargetException">The <paramref name="obj" /> parameter is <see langword="null" /> and the method is not static.  
		///  -or-  
		///  The method is not declared or inherited by the class of <paramref name="obj" />.  
		///  -or-  
		///  A static constructor is invoked, and <paramref name="obj" /> is neither <see langword="null" /> nor an instance of the class that declared the constructor.</exception>
		/// <exception cref="T:System.ArgumentException">The type of the <paramref name="parameters" /> parameter does not match the signature of the method or constructor reflected by this instance.</exception>
		/// <exception cref="T:System.Reflection.TargetParameterCountException">The <paramref name="parameters" /> array does not have the correct number of arguments.</exception>
		/// <exception cref="T:System.Reflection.TargetInvocationException">The invoked method or constructor throws an exception.</exception>
		/// <exception cref="T:System.MethodAccessException">The caller does not have permission to execute the method or constructor that is represented by the current instance.</exception>
		/// <exception cref="T:System.InvalidOperationException">The type that declares the method is an open generic type. That is, the <see cref="P:System.Type.ContainsGenericParameters" /> property returns <see langword="true" /> for the declaring type.</exception>
		// Token: 0x060012F9 RID: 4857
		[Token(Token = "0x60012F9")]
		[Address(Slot = "22")]
		public abstract object Invoke(object obj, BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture);

		/// <summary>Gets a value indicating the calling conventions for this method.</summary>
		/// <returns>The <see cref="T:System.Reflection.CallingConventions" /> for this method.</returns>
		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x060012FA RID: 4858 RVA: 0x0000E670 File Offset: 0x0000C870
		[Token(Token = "0x170001E8")]
		public virtual CallingConventions CallingConvention
		{
			[Token(Token = "0x60012FA")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "23")]
			get
			{
				return (CallingConventions)0;
			}
		}

		/// <summary>Returns an array of <see cref="T:System.Type" /> objects that represent the type arguments of a generic method or the type parameters of a generic method definition.</summary>
		/// <returns>An array of <see cref="T:System.Type" /> objects that represent the type arguments of a generic method or the type parameters of a generic method definition. Returns an empty array if the current method is not a generic method.</returns>
		/// <exception cref="T:System.NotSupportedException">The current object is a <see cref="T:System.Reflection.ConstructorInfo" />. Generic constructors are not supported in the .NET Framework version 2.0. This exception is the default behavior if this method is not overridden in a derived class.</exception>
		// Token: 0x060012FB RID: 4859 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60012FB")]
		[Address(RVA = "0xB02220", Offset = "0xB01620", VA = "0x10B02220", Slot = "24")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
		public virtual Type[] GetGenericArguments()
		{
			return null;
		}

		/// <summary>Gets a value indicating whether the method is a generic method definition.</summary>
		/// <returns>
		///   <see langword="true" /> if the current <see cref="T:System.Reflection.MethodBase" /> object represents the definition of a generic method; otherwise, <see langword="false" />.</returns>
		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x060012FC RID: 4860 RVA: 0x0000E688 File Offset: 0x0000C888
		[Token(Token = "0x170001E9")]
		public virtual bool IsGenericMethodDefinition
		{
			[Token(Token = "0x60012FC")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "25")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value indicating whether the generic method contains unassigned generic type parameters.</summary>
		/// <returns>
		///   <see langword="true" /> if the current <see cref="T:System.Reflection.MethodBase" /> object represents a generic method that contains unassigned generic type parameters; otherwise, <see langword="false" />.</returns>
		// Token: 0x170001EA RID: 490
		// (get) Token: 0x060012FD RID: 4861 RVA: 0x0000E6A0 File Offset: 0x0000C8A0
		[Token(Token = "0x170001EA")]
		public virtual bool ContainsGenericParameters
		{
			[Token(Token = "0x60012FD")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "26")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value indicating whether the method is generic.</summary>
		/// <returns>
		///   <see langword="true" /> if the current <see cref="T:System.Reflection.MethodBase" /> represents a generic method; otherwise, <see langword="false" />.</returns>
		// Token: 0x170001EB RID: 491
		// (get) Token: 0x060012FE RID: 4862 RVA: 0x0000E6B8 File Offset: 0x0000C8B8
		[Token(Token = "0x170001EB")]
		public virtual bool IsGenericMethod
		{
			[Token(Token = "0x60012FE")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "27")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value that indicates whether the current method or constructor is security-critical or security-safe-critical at the current trust level, and therefore can perform critical operations.</summary>
		/// <returns>
		///   <see langword="true" /> if the current method or constructor is security-critical or security-safe-critical at the current trust level; <see langword="false" /> if it is transparent.</returns>
		// Token: 0x170001EC RID: 492
		// (get) Token: 0x060012FF RID: 4863 RVA: 0x0000E6D0 File Offset: 0x0000C8D0
		[Token(Token = "0x170001EC")]
		public virtual bool IsSecurityCritical
		{
			[Token(Token = "0x60012FF")]
			[Address(RVA = "0xB02790", Offset = "0xB01B90", VA = "0x10B02790", Slot = "28")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Invokes the method or constructor represented by the current instance, using the specified parameters.</summary>
		/// <param name="obj">The object on which to invoke the method or constructor. If a method is static, this argument is ignored. If a constructor is static, this argument must be <see langword="null" /> or an instance of the class that defines the constructor.</param>
		/// <param name="parameters">An argument list for the invoked method or constructor. This is an array of objects with the same number, order, and type as the parameters of the method or constructor to be invoked. If there are no parameters, <paramref name="parameters" /> should be <see langword="null" />.  
		///  If the method or constructor represented by this instance takes a <see langword="ref" /> parameter (<see langword="ByRef" /> in Visual Basic), no special attribute is required for that parameter in order to invoke the method or constructor using this function. Any object in this array that is not explicitly initialized with a value will contain the default value for that object type. For reference-type elements, this value is <see langword="null" />. For value-type elements, this value is 0, 0.0, or <see langword="false" />, depending on the specific element type.</param>
		/// <returns>An object containing the return value of the invoked method, or <see langword="null" /> in the case of a constructor.</returns>
		/// <exception cref="T:System.Reflection.TargetException">In the.NET for Windows Store apps or the Portable Class Library, catch <see cref="T:System.Exception" /> instead.  
		///
		///
		///
		///
		///  The <paramref name="obj" /> parameter is <see langword="null" /> and the method is not static.  
		///  -or-  
		///  The method is not declared or inherited by the class of <paramref name="obj" />.  
		///  -or-  
		///  A static constructor is invoked, and <paramref name="obj" /> is neither <see langword="null" /> nor an instance of the class that declared the constructor.</exception>
		/// <exception cref="T:System.ArgumentException">The elements of the <paramref name="parameters" /> array do not match the signature of the method or constructor reflected by this instance.</exception>
		/// <exception cref="T:System.Reflection.TargetInvocationException">The invoked method or constructor throws an exception.  
		///  -or-  
		///  The current instance is a <see cref="T:System.Reflection.Emit.DynamicMethod" /> that contains unverifiable code. See the "Verification" section in Remarks for <see cref="T:System.Reflection.Emit.DynamicMethod" />.</exception>
		/// <exception cref="T:System.Reflection.TargetParameterCountException">The <paramref name="parameters" /> array does not have the correct number of arguments.</exception>
		/// <exception cref="T:System.MethodAccessException">In the .NET for Windows Store apps or the Portable Class Library, catch the base class exception, <see cref="T:System.MemberAccessException" />, instead.  
		///
		///
		///
		///
		///  The caller does not have permission to execute the method or constructor that is represented by the current instance.</exception>
		/// <exception cref="T:System.InvalidOperationException">The type that declares the method is an open generic type. That is, the <see cref="P:System.Type.ContainsGenericParameters" /> property returns <see langword="true" /> for the declaring type.</exception>
		/// <exception cref="T:System.NotSupportedException">The current instance is a <see cref="T:System.Reflection.Emit.MethodBuilder" />.</exception>
		// Token: 0x06001300 RID: 4864 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001300")]
		[Address(RVA = "0xB02670", Offset = "0xB01A70", VA = "0x10B02670", Slot = "29")]
		[DebuggerStepThrough]
		[DebuggerHidden]
		public object Invoke(object obj, object[] parameters)
		{
			return null;
		}

		/// <summary>Gets a value indicating whether this is a public method.</summary>
		/// <returns>
		///   <see langword="true" /> if this method is public; otherwise, <see langword="false" />.</returns>
		// Token: 0x170001ED RID: 493
		// (get) Token: 0x06001301 RID: 4865 RVA: 0x0000E6E8 File Offset: 0x0000C8E8
		[Token(Token = "0x170001ED")]
		public bool IsPublic
		{
			[Token(Token = "0x6001301")]
			[Address(RVA = "0xB02760", Offset = "0xB01B60", VA = "0x10B02760", Slot = "30")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value indicating whether the method is <see langword="static" />.</summary>
		/// <returns>
		///   <see langword="true" /> if this method is <see langword="static" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x170001EE RID: 494
		// (get) Token: 0x06001302 RID: 4866 RVA: 0x0000E700 File Offset: 0x0000C900
		[Token(Token = "0x170001EE")]
		public bool IsStatic
		{
			[Token(Token = "0x6001302")]
			[Address(RVA = "0xB02810", Offset = "0xB01C10", VA = "0x10B02810", Slot = "31")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value indicating whether the method is <see langword="virtual" />.</summary>
		/// <returns>
		///   <see langword="true" /> if this method is <see langword="virtual" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x170001EF RID: 495
		// (get) Token: 0x06001303 RID: 4867 RVA: 0x0000E718 File Offset: 0x0000C918
		[Token(Token = "0x170001EF")]
		public bool IsVirtual
		{
			[Token(Token = "0x6001303")]
			[Address(RVA = "0xB02840", Offset = "0xB01C40", VA = "0x10B02840", Slot = "32")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value indicating whether the method is abstract.</summary>
		/// <returns>
		///   <see langword="true" /> if the method is abstract; otherwise, <see langword="false" />.</returns>
		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x06001304 RID: 4868 RVA: 0x0000E730 File Offset: 0x0000C930
		[Token(Token = "0x170001F0")]
		public bool IsAbstract
		{
			[Token(Token = "0x6001304")]
			[Address(RVA = "0xB026A0", Offset = "0xB01AA0", VA = "0x10B026A0", Slot = "33")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value indicating whether this method has a special name.</summary>
		/// <returns>
		///   <see langword="true" /> if this method has a special name; otherwise, <see langword="false" />.</returns>
		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x06001305 RID: 4869 RVA: 0x0000E748 File Offset: 0x0000C948
		[Token(Token = "0x170001F1")]
		public bool IsSpecialName
		{
			[Token(Token = "0x6001305")]
			[Address(RVA = "0xB027E0", Offset = "0xB01BE0", VA = "0x10B027E0", Slot = "34")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value indicating whether the method is a constructor.</summary>
		/// <returns>
		///   <see langword="true" /> if this method is a constructor represented by a <see cref="T:System.Reflection.ConstructorInfo" /> object (see note in Remarks about <see cref="T:System.Reflection.Emit.ConstructorBuilder" /> objects); otherwise, <see langword="false" />.</returns>
		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x06001306 RID: 4870 RVA: 0x0000E760 File Offset: 0x0000C960
		[Token(Token = "0x170001F2")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
		public bool IsConstructor
		{
			[Token(Token = "0x6001306")]
			[Address(RVA = "0xB026D0", Offset = "0xB01AD0", VA = "0x10B026D0", Slot = "35")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>When overridden in a derived class, gets a <see cref="T:System.Reflection.MethodBody" /> object that provides access to the MSIL stream, local variables, and exceptions for the current method.</summary>
		/// <returns>A <see cref="T:System.Reflection.MethodBody" /> object that provides access to the MSIL stream, local variables, and exceptions for the current method.</returns>
		/// <exception cref="T:System.InvalidOperationException">This method is invalid unless overridden in a derived class.</exception>
		// Token: 0x06001307 RID: 4871 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001307")]
		[Address(RVA = "0xB02290", Offset = "0xB01690", VA = "0x10B02290", Slot = "36")]
		public virtual MethodBody GetMethodBody()
		{
			return null;
		}

		// Token: 0x06001308 RID: 4872 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001308")]
		[Address(RVA = "0xB01FB0", Offset = "0xB013B0", VA = "0x10B01FB0")]
		internal static string ConstructParameters(Type[] parameterTypes, CallingConventions callingConvention, bool serialization)
		{
			return null;
		}

		// Token: 0x06001309 RID: 4873 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001309")]
		[Address(RVA = "0xB02150", Offset = "0xB01550", VA = "0x10B02150", Slot = "37")]
		internal virtual string FormatNameAndSig(bool serialization)
		{
			return null;
		}

		// Token: 0x0600130A RID: 4874 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600130A")]
		[Address(RVA = "0xB02520", Offset = "0xB01920", VA = "0x10B02520", Slot = "38")]
		internal virtual Type[] GetParameterTypes()
		{
			return null;
		}

		// Token: 0x0600130B RID: 4875 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600130B")]
		[Address(RVA = "0xB02650", Offset = "0xB01A50", VA = "0x10B02650", Slot = "39")]
		internal virtual ParameterInfo[] GetParametersInternal()
		{
			return null;
		}

		// Token: 0x0600130C RID: 4876 RVA: 0x0000E778 File Offset: 0x0000C978
		[Token(Token = "0x600130C")]
		[Address(RVA = "0xB02620", Offset = "0xB01A20", VA = "0x10B02620", Slot = "40")]
		internal virtual int GetParametersCount()
		{
			return 0;
		}

		// Token: 0x0600130D RID: 4877 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600130D")]
		[Address(RVA = "0xB02320", Offset = "0xB01720", VA = "0x10B02320")]
		internal static MethodBase GetMethodFromHandleNoGenericCheck(RuntimeMethodHandle handle)
		{
			return null;
		}

		// Token: 0x0600130E RID: 4878 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600130E")]
		[Address(RVA = "0xB02310", Offset = "0xB01710", VA = "0x10B02310")]
		internal static MethodBase GetMethodFromHandleNoGenericCheck(RuntimeMethodHandle handle, RuntimeTypeHandle reflectedType)
		{
			return null;
		}

		// Token: 0x0600130F RID: 4879 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600130F")]
		[Address(RVA = "0xB02280", Offset = "0xB01680", VA = "0x10B02280")]
		internal static MethodBody GetMethodBodyInternal(IntPtr handle)
		{
			return null;
		}

		// Token: 0x06001310 RID: 4880 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001310")]
		[Address(RVA = "0xB02280", Offset = "0xB01680", VA = "0x10B02280")]
		internal static MethodBody GetMethodBody(IntPtr handle)
		{
			return null;
		}

		// Token: 0x06001311 RID: 4881 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001311")]
		[Address(RVA = "0xB022E0", Offset = "0xB016E0", VA = "0x10B022E0")]
		private static MethodBase GetMethodFromHandleInternalType(IntPtr method_handle, IntPtr type_handle)
		{
			return null;
		}

		// Token: 0x06001312 RID: 4882 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001312")]
		[Address(RVA = "0xB022F0", Offset = "0xB016F0", VA = "0x10B022F0")]
		internal static MethodBase GetMethodFromHandleInternalType_native(IntPtr method_handle, IntPtr type_handle, bool genericCheck)
		{
			return null;
		}
	}
}
