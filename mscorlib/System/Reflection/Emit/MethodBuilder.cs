using System;
using System.Globalization;
using Cpp2IlInjected;

namespace System.Reflection.Emit
{
	/// <summary>Defines and represents a method (or constructor) on a dynamic class.</summary>
	// Token: 0x02000264 RID: 612
	[Token(Token = "0x2000264")]
	public abstract class MethodBuilder : MethodInfo
	{
		/// <summary>Retrieves the attributes for this method.</summary>
		/// <returns>Read-only. Retrieves the <see langword="MethodAttributes" /> for this method.</returns>
		// Token: 0x17000279 RID: 633
		// (get) Token: 0x06001565 RID: 5477 RVA: 0x0000F438 File Offset: 0x0000D638
		[Token(Token = "0x17000279")]
		public override MethodAttributes Attributes
		{
			[Token(Token = "0x6001565")]
			[Address(RVA = "0xB02BD0", Offset = "0xB01FD0", VA = "0x10B02BD0", Slot = "21")]
			get
			{
				return MethodAttributes.PrivateScope;
			}
		}

		/// <summary>Returns the type that declares this method.</summary>
		/// <returns>Read-only. The type that declares this method.</returns>
		// Token: 0x1700027A RID: 634
		// (get) Token: 0x06001566 RID: 5478 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700027A")]
		public override Type DeclaringType
		{
			[Token(Token = "0x6001566")]
			[Address(RVA = "0xB02C20", Offset = "0xB02020", VA = "0x10B02C20", Slot = "9")]
			get
			{
				return null;
			}
		}

		/// <summary>Retrieves the name of this method.</summary>
		/// <returns>Read-only. Retrieves a string containing the simple name of this method.</returns>
		// Token: 0x1700027B RID: 635
		// (get) Token: 0x06001567 RID: 5479 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700027B")]
		public override string Name
		{
			[Token(Token = "0x6001567")]
			[Address(RVA = "0xB02CA0", Offset = "0xB020A0", VA = "0x10B02CA0", Slot = "8")]
			get
			{
				return null;
			}
		}

		/// <summary>Returns the parameters of this method.</summary>
		/// <returns>An array of <see langword="ParameterInfo" /> objects that represent the parameters of the method.</returns>
		/// <exception cref="T:System.NotSupportedException">This method is not currently supported. Retrieve the method using <see cref="M:System.Type.GetMethod(System.String,System.Reflection.BindingFlags,System.Reflection.Binder,System.Reflection.CallingConventions,System.Type[],System.Reflection.ParameterModifier[])" /> and call <see langword="GetParameters" /> on the returned <see cref="T:System.Reflection.MethodInfo" />.</exception>
		// Token: 0x06001568 RID: 5480 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001568")]
		[Address(RVA = "0xB02B20", Offset = "0xB01F20", VA = "0x10B02B20", Slot = "18")]
		public override ParameterInfo[] GetParameters()
		{
			return null;
		}

		/// <summary>Retrieves the internal handle for the method. Use this handle to access the underlying metadata handle.</summary>
		/// <returns>Read-only. The internal handle for the method. Use this handle to access the underlying metadata handle.</returns>
		/// <exception cref="T:System.NotSupportedException">This method is not currently supported. Retrieve the method using <see cref="M:System.Type.GetMethod(System.String,System.Reflection.BindingFlags,System.Reflection.Binder,System.Reflection.CallingConventions,System.Type[],System.Reflection.ParameterModifier[])" /> and call <see cref="P:System.Reflection.MethodBase.MethodHandle" /> on the returned <see cref="T:System.Reflection.MethodInfo" />.</exception>
		// Token: 0x1700027C RID: 636
		// (get) Token: 0x06001569 RID: 5481 RVA: 0x0000F450 File Offset: 0x0000D650
		[Token(Token = "0x1700027C")]
		public override RuntimeMethodHandle MethodHandle
		{
			[Token(Token = "0x6001569")]
			[Address(RVA = "0xB02C70", Offset = "0xB02070", VA = "0x10B02C70", Slot = "20")]
			get
			{
				return default(RuntimeMethodHandle);
			}
		}

		/// <summary>Retrieves the class that was used in reflection to obtain this object.</summary>
		/// <returns>Read-only. The type used to obtain this method.</returns>
		// Token: 0x1700027D RID: 637
		// (get) Token: 0x0600156A RID: 5482 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700027D")]
		public override Type ReflectedType
		{
			[Token(Token = "0x600156A")]
			[Address(RVA = "0xB02CF0", Offset = "0xB020F0", VA = "0x10B02CF0", Slot = "10")]
			get
			{
				return null;
			}
		}

		/// <summary>Return the base implementation for a method.</summary>
		/// <returns>The base implementation of this method.</returns>
		// Token: 0x0600156B RID: 5483 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600156B")]
		[Address(RVA = "0xB02A60", Offset = "0xB01E60", VA = "0x10B02A60", Slot = "42")]
		public override MethodInfo GetBaseDefinition()
		{
			return null;
		}

		/// <summary>Returns all the custom attributes defined for this method.</summary>
		/// <param name="inherit">Specifies whether to search this member's inheritance chain to find the custom attributes.</param>
		/// <returns>Returns an array of objects representing all the custom attributes of this method.</returns>
		/// <exception cref="T:System.NotSupportedException">This method is not currently supported. Retrieve the method using <see cref="M:System.Type.GetMethod(System.String,System.Reflection.BindingFlags,System.Reflection.Binder,System.Reflection.CallingConventions,System.Type[],System.Reflection.ParameterModifier[])" /> and call <see cref="M:System.Reflection.MemberInfo.GetCustomAttributes(System.Boolean)" /> on the returned <see cref="T:System.Reflection.MethodInfo" />.</exception>
		// Token: 0x0600156C RID: 5484 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600156C")]
		[Address(RVA = "0xB02A90", Offset = "0xB01E90", VA = "0x10B02A90", Slot = "11")]
		public override object[] GetCustomAttributes(bool inherit)
		{
			return null;
		}

		/// <summary>Returns the custom attributes identified by the given type.</summary>
		/// <param name="attributeType">The custom attribute type.</param>
		/// <param name="inherit">Specifies whether to search this member's inheritance chain to find the custom attributes.</param>
		/// <returns>Returns an array of objects representing the attributes of this method that are of type <paramref name="attributeType" />.</returns>
		/// <exception cref="T:System.NotSupportedException">This method is not currently supported. Retrieve the method using <see cref="M:System.Type.GetMethod(System.String,System.Reflection.BindingFlags,System.Reflection.Binder,System.Reflection.CallingConventions,System.Type[],System.Reflection.ParameterModifier[])" /> and call <see cref="M:System.Reflection.MemberInfo.GetCustomAttributes(System.Boolean)" /> on the returned <see cref="T:System.Reflection.MethodInfo" />.</exception>
		// Token: 0x0600156D RID: 5485 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600156D")]
		[Address(RVA = "0xB02AC0", Offset = "0xB01EC0", VA = "0x10B02AC0", Slot = "12")]
		public override object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			return null;
		}

		/// <summary>Returns the implementation flags for the method.</summary>
		/// <returns>Returns the implementation flags for the method.</returns>
		// Token: 0x0600156E RID: 5486 RVA: 0x0000F468 File Offset: 0x0000D668
		[Token(Token = "0x600156E")]
		[Address(RVA = "0xB02AF0", Offset = "0xB01EF0", VA = "0x10B02AF0", Slot = "19")]
		public override MethodImplAttributes GetMethodImplementationFlags()
		{
			return MethodImplAttributes.IL;
		}

		/// <summary>Dynamically invokes the method reflected by this instance on the given object, passing along the specified parameters, and under the constraints of the given binder.</summary>
		/// <param name="obj">The object on which to invoke the specified method. If the method is static, this parameter is ignored.</param>
		/// <param name="invokeAttr">This must be a bit flag from <see cref="T:System.Reflection.BindingFlags" /> : <see langword="InvokeMethod" />, <see langword="NonPublic" />, and so on.</param>
		/// <param name="binder">An object that enables the binding, coercion of argument types, invocation of members, and retrieval of MemberInfo objects via reflection. If binder is <see langword="null" />, the default binder is used. For more details, see <see cref="T:System.Reflection.Binder" />.</param>
		/// <param name="parameters">An argument list. This is an array of arguments with the same number, order, and type as the parameters of the method to be invoked. If there are no parameters this should be <see langword="null" />.</param>
		/// <param name="culture">An instance of <see cref="T:System.Globalization.CultureInfo" /> used to govern the coercion of types. If this is null, the <see cref="T:System.Globalization.CultureInfo" /> for the current thread is used. (Note that this is necessary to, for example, convert a <see cref="T:System.String" /> that represents 1000 to a <see cref="T:System.Double" /> value, since 1000 is represented differently by different cultures.)</param>
		/// <returns>Returns an object containing the return value of the invoked method.</returns>
		/// <exception cref="T:System.NotSupportedException">This method is not currently supported. Retrieve the method using <see cref="M:System.Type.GetMethod(System.String,System.Reflection.BindingFlags,System.Reflection.Binder,System.Reflection.CallingConventions,System.Type[],System.Reflection.ParameterModifier[])" /> and call <see cref="M:System.Type.InvokeMember(System.String,System.Reflection.BindingFlags,System.Reflection.Binder,System.Object,System.Object[],System.Reflection.ParameterModifier[],System.Globalization.CultureInfo,System.String[])" /> on the returned <see cref="T:System.Reflection.MethodInfo" />.</exception>
		// Token: 0x0600156F RID: 5487 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600156F")]
		[Address(RVA = "0xB02B70", Offset = "0xB01F70", VA = "0x10B02B70", Slot = "22")]
		public override object Invoke(object obj, BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture)
		{
			return null;
		}

		/// <summary>Checks if the specified custom attribute type is defined.</summary>
		/// <param name="attributeType">The custom attribute type.</param>
		/// <param name="inherit">Specifies whether to search this member's inheritance chain to find the custom attributes.</param>
		/// <returns>
		///   <see langword="true" /> if the specified custom attribute type is defined; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.NotSupportedException">This method is not currently supported. Retrieve the method using <see cref="M:System.Type.GetMethod(System.String,System.Reflection.BindingFlags,System.Reflection.Binder,System.Reflection.CallingConventions,System.Type[],System.Reflection.ParameterModifier[])" /> and call <see cref="M:System.Reflection.MemberInfo.IsDefined(System.Type,System.Boolean)" /> on the returned <see cref="T:System.Reflection.MethodInfo" />.</exception>
		// Token: 0x06001570 RID: 5488 RVA: 0x0000F480 File Offset: 0x0000D680
		[Token(Token = "0x6001570")]
		[Address(RVA = "0xB02BA0", Offset = "0xB01FA0", VA = "0x10B02BA0", Slot = "13")]
		public override bool IsDefined(Type attributeType, bool inherit)
		{
			return default(bool);
		}
	}
}
