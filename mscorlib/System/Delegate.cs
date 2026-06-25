using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Represents a delegate, which is a data structure that refers to a static method or to a class instance and an instance method of that class.</summary>
	// Token: 0x02000168 RID: 360
	[Token(Token = "0x2000168")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x50380", Offset = "0x4F780")]
	[Attribute(Name = "ClassInterfaceAttribute", RVA = "0x50380", Offset = "0x4F780")]
	[Serializable]
	[StructLayout(0)]
	public abstract class Delegate : ICloneable, ISerializable
	{
		/// <summary>Gets the method represented by the delegate.</summary>
		/// <returns>A <see cref="T:System.Reflection.MethodInfo" /> describing the method represented by the delegate.</returns>
		/// <exception cref="T:System.MemberAccessException">The caller does not have access to the method represented by the delegate (for example, if the method is private).</exception>
		// Token: 0x17000154 RID: 340
		// (get) Token: 0x06000E28 RID: 3624 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000154")]
		public MethodInfo Method
		{
			[Token(Token = "0x6000E28")]
			[Address(RVA = "0x37D6F0", Offset = "0x37CAF0", VA = "0x1037D6F0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000E29 RID: 3625 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000E29")]
		[Address(RVA = "0x3574A0", Offset = "0x3568A0", VA = "0x103574A0")]
		private MethodInfo GetVirtualMethod_internal()
		{
			return null;
		}

		/// <summary>Gets the class instance on which the current delegate invokes the instance method.</summary>
		/// <returns>The object on which the current delegate invokes the instance method, if the delegate represents an instance method; <see langword="null" /> if the delegate represents a static method.</returns>
		// Token: 0x17000155 RID: 341
		// (get) Token: 0x06000E2A RID: 3626 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000155")]
		public object Target
		{
			[Token(Token = "0x6000E2A")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000E2B RID: 3627 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000E2B")]
		[Address(RVA = "0x4241C0", Offset = "0x4235C0", VA = "0x104241C0")]
		internal static Delegate CreateDelegate_internal(Type type, object target, MethodInfo info, bool throwOnBindFailure)
		{
			return null;
		}

		// Token: 0x06000E2C RID: 3628 RVA: 0x0000BEF8 File Offset: 0x0000A0F8
		[Token(Token = "0x6000E2C")]
		[Address(RVA = "0x425640", Offset = "0x424A40", VA = "0x10425640")]
		private static bool arg_type_match(Type delArgType, Type argType)
		{
			return default(bool);
		}

		// Token: 0x06000E2D RID: 3629 RVA: 0x0000BF10 File Offset: 0x0000A110
		[Token(Token = "0x6000E2D")]
		[Address(RVA = "0x4257D0", Offset = "0x424BD0", VA = "0x104257D0")]
		private static bool arg_type_match_this(Type delArgType, Type argType, bool boxedThis)
		{
			return default(bool);
		}

		// Token: 0x06000E2E RID: 3630 RVA: 0x0000BF28 File Offset: 0x0000A128
		[Token(Token = "0x6000E2E")]
		[Address(RVA = "0x425950", Offset = "0x424D50", VA = "0x10425950")]
		private static bool return_type_match(Type delReturnType, Type returnType)
		{
			return default(bool);
		}

		/// <summary>Creates a delegate of the specified type that represents the specified static or instance method, with the specified first argument and the specified behavior on failure to bind.</summary>
		/// <param name="type">A <see cref="T:System.Type" /> representing the type of delegate to create.</param>
		/// <param name="firstArgument">An <see cref="T:System.Object" /> that is the first argument of the method the delegate represents. For instance methods, it must be compatible with the instance type.</param>
		/// <param name="method">The <see cref="T:System.Reflection.MethodInfo" /> describing the static or instance method the delegate is to represent.</param>
		/// <param name="throwOnBindFailure">
		///   <see langword="true" /> to throw an exception if <paramref name="method" /> cannot be bound; otherwise, <see langword="false" />.</param>
		/// <returns>A delegate of the specified type that represents the specified static or instance method, or <see langword="null" /> if <paramref name="throwOnBindFailure" /> is <see langword="false" /> and the delegate cannot be bound to <paramref name="method" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="type" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="method" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="type" /> does not inherit <see cref="T:System.MulticastDelegate" />.  
		/// -or-  
		/// <paramref name="type" /> is not a <see langword="RuntimeType" />. See Runtime Types in Reflection.  
		/// -or-  
		/// <paramref name="method" /> cannot be bound, and <paramref name="throwOnBindFailure" /> is <see langword="true" />.  
		/// -or-  
		/// <paramref name="method" /> is not a <see langword="RuntimeMethodInfo" />. See Runtime Types in Reflection.</exception>
		/// <exception cref="T:System.MissingMethodException">The <see langword="Invoke" /> method of <paramref name="type" /> is not found.</exception>
		/// <exception cref="T:System.MethodAccessException">The caller does not have the permissions necessary to access <paramref name="method" />.</exception>
		// Token: 0x06000E2F RID: 3631 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000E2F")]
		[Address(RVA = "0x4241E0", Offset = "0x4235E0", VA = "0x104241E0")]
		public static Delegate CreateDelegate(Type type, object firstArgument, MethodInfo method, bool throwOnBindFailure)
		{
			return null;
		}

		// Token: 0x06000E30 RID: 3632 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000E30")]
		[Address(RVA = "0x4242C0", Offset = "0x4236C0", VA = "0x104242C0")]
		private static Delegate CreateDelegate(Type type, object firstArgument, MethodInfo method, bool throwOnBindFailure, bool allowClosed)
		{
			return null;
		}

		/// <summary>Creates a delegate of the specified type that represents the specified static or instance method, with the specified first argument.</summary>
		/// <param name="type">The <see cref="T:System.Type" /> of delegate to create.</param>
		/// <param name="firstArgument">The object to which the delegate is bound, or <see langword="null" /> to treat <paramref name="method" /> as <see langword="static" /> (<see langword="Shared" /> in Visual Basic).</param>
		/// <param name="method">The <see cref="T:System.Reflection.MethodInfo" /> describing the static or instance method the delegate is to represent.</param>
		/// <returns>A delegate of the specified type that represents the specified static or instance method.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="type" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="method" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="type" /> does not inherit <see cref="T:System.MulticastDelegate" />.  
		/// -or-  
		/// <paramref name="type" /> is not a <see langword="RuntimeType" />. See Runtime Types in Reflection.  
		/// -or-  
		/// <paramref name="method" /> cannot be bound.  
		/// -or-  
		/// <paramref name="method" /> is not a <see langword="RuntimeMethodInfo" />. See Runtime Types in Reflection.</exception>
		/// <exception cref="T:System.MissingMethodException">The <see langword="Invoke" /> method of <paramref name="type" /> is not found.</exception>
		/// <exception cref="T:System.MethodAccessException">The caller does not have the permissions necessary to access <paramref name="method" />.</exception>
		// Token: 0x06000E31 RID: 3633 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000E31")]
		[Address(RVA = "0x424200", Offset = "0x423600", VA = "0x10424200")]
		public static Delegate CreateDelegate(Type type, object firstArgument, MethodInfo method)
		{
			return null;
		}

		/// <summary>Creates a delegate of the specified type to represent the specified static method, with the specified behavior on failure to bind.</summary>
		/// <param name="type">The <see cref="T:System.Type" /> of delegate to create.</param>
		/// <param name="method">The <see cref="T:System.Reflection.MethodInfo" /> describing the static or instance method the delegate is to represent.</param>
		/// <param name="throwOnBindFailure">
		///   <see langword="true" /> to throw an exception if <paramref name="method" /> cannot be bound; otherwise, <see langword="false" />.</param>
		/// <returns>A delegate of the specified type to represent the specified static method.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="type" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="method" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="type" /> does not inherit <see cref="T:System.MulticastDelegate" />.  
		/// -or-  
		/// <paramref name="type" /> is not a <see langword="RuntimeType" />. See Runtime Types in Reflection.  
		/// -or-  
		/// <paramref name="method" /> cannot be bound, and <paramref name="throwOnBindFailure" /> is <see langword="true" />.  
		/// -or-  
		/// <paramref name="method" /> is not a <see langword="RuntimeMethodInfo" />. See Runtime Types in Reflection.</exception>
		/// <exception cref="T:System.MissingMethodException">The <see langword="Invoke" /> method of <paramref name="type" /> is not found.</exception>
		/// <exception cref="T:System.MethodAccessException">The caller does not have the permissions necessary to access <paramref name="method" />.</exception>
		// Token: 0x06000E32 RID: 3634 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000E32")]
		[Address(RVA = "0x424CF0", Offset = "0x4240F0", VA = "0x10424CF0")]
		public static Delegate CreateDelegate(Type type, MethodInfo method, bool throwOnBindFailure)
		{
			return null;
		}

		/// <summary>Creates a delegate of the specified type to represent the specified static method.</summary>
		/// <param name="type">The <see cref="T:System.Type" /> of delegate to create.</param>
		/// <param name="method">The <see cref="T:System.Reflection.MethodInfo" /> describing the static or instance method the delegate is to represent. Only static methods are supported in the .NET Framework version 1.0 and 1.1.</param>
		/// <returns>A delegate of the specified type to represent the specified static method.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="type" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="method" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="type" /> does not inherit <see cref="T:System.MulticastDelegate" />.  
		/// -or-  
		/// <paramref name="type" /> is not a <see langword="RuntimeType" />. See Runtime Types in Reflection.  
		/// -or-  
		/// <paramref name="method" /> is not a static method, and the .NET Framework version is 1.0 or 1.1.  
		/// -or-  
		/// <paramref name="method" /> cannot be bound.  
		/// -or-  
		/// <paramref name="method" /> is not a <see langword="RuntimeMethodInfo" />. See Runtime Types in Reflection.</exception>
		/// <exception cref="T:System.MissingMethodException">The <see langword="Invoke" /> method of <paramref name="type" /> is not found.</exception>
		/// <exception cref="T:System.MethodAccessException">The caller does not have the permissions necessary to access <paramref name="method" />.</exception>
		// Token: 0x06000E33 RID: 3635 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000E33")]
		[Address(RVA = "0x424CD0", Offset = "0x4240D0", VA = "0x10424CD0")]
		public static Delegate CreateDelegate(Type type, MethodInfo method)
		{
			return null;
		}

		/// <summary>Creates a delegate of the specified type that represents the specified instance method to invoke on the specified class instance.</summary>
		/// <param name="type">The <see cref="T:System.Type" /> of delegate to create.</param>
		/// <param name="target">The class instance on which <paramref name="method" /> is invoked.</param>
		/// <param name="method">The name of the instance method that the delegate is to represent.</param>
		/// <returns>A delegate of the specified type that represents the specified instance method to invoke on the specified class instance.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="type" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="target" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="method" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="type" /> does not inherit <see cref="T:System.MulticastDelegate" />.  
		/// -or-  
		/// <paramref name="type" /> is not a <see langword="RuntimeType" />. See Runtime Types in Reflection.  
		/// -or-  
		/// <paramref name="method" /> is not an instance method.  
		/// -or-  
		/// <paramref name="method" /> cannot be bound, for example because it cannot be found.</exception>
		/// <exception cref="T:System.MissingMethodException">The <see langword="Invoke" /> method of <paramref name="type" /> is not found.</exception>
		/// <exception cref="T:System.MethodAccessException">The caller does not have the permissions necessary to access <paramref name="method" />.</exception>
		// Token: 0x06000E34 RID: 3636 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000E34")]
		[Address(RVA = "0x424220", Offset = "0x423620", VA = "0x10424220")]
		public static Delegate CreateDelegate(Type type, object target, string method)
		{
			return null;
		}

		// Token: 0x06000E35 RID: 3637 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000E35")]
		[Address(RVA = "0x424F50", Offset = "0x424350", VA = "0x10424F50")]
		private static MethodInfo GetCandidateMethod(Type type, Type target, string method, BindingFlags bflags, bool ignoreCase, bool throwOnBindFailure)
		{
			return null;
		}

		/// <summary>Creates a delegate of the specified type that represents the specified static method of the specified class, with the specified case-sensitivity and the specified behavior on failure to bind.</summary>
		/// <param name="type">The <see cref="T:System.Type" /> of delegate to create.</param>
		/// <param name="target">The <see cref="T:System.Type" /> representing the class that implements <paramref name="method" />.</param>
		/// <param name="method">The name of the static method that the delegate is to represent.</param>
		/// <param name="ignoreCase">A Boolean indicating whether to ignore the case when comparing the name of the method.</param>
		/// <param name="throwOnBindFailure">
		///   <see langword="true" /> to throw an exception if <paramref name="method" /> cannot be bound; otherwise, <see langword="false" />.</param>
		/// <returns>A delegate of the specified type that represents the specified static method of the specified class.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="type" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="target" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="method" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="type" /> does not inherit <see cref="T:System.MulticastDelegate" />.  
		/// -or-  
		/// <paramref name="type" /> is not a <see langword="RuntimeType" />. See Runtime Types in Reflection.  
		/// -or-  
		/// <paramref name="target" /> is not a <see langword="RuntimeType" />.  
		/// -or-  
		/// <paramref name="target" /> is an open generic type. That is, its <see cref="P:System.Type.ContainsGenericParameters" /> property is <see langword="true" />.  
		/// -or-  
		/// <paramref name="method" /> is not a <see langword="static" /> method (<see langword="Shared" /> method in Visual Basic).  
		/// -or-  
		/// <paramref name="method" /> cannot be bound, for example because it cannot be found, and <paramref name="throwOnBindFailure" /> is <see langword="true" />.</exception>
		/// <exception cref="T:System.MissingMethodException">The <see langword="Invoke" /> method of <paramref name="type" /> is not found.</exception>
		/// <exception cref="T:System.MethodAccessException">The caller does not have the permissions necessary to access <paramref name="method" />.</exception>
		// Token: 0x06000E36 RID: 3638 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000E36")]
		[Address(RVA = "0x424D10", Offset = "0x424110", VA = "0x10424D10")]
		public static Delegate CreateDelegate(Type type, Type target, string method, bool ignoreCase, bool throwOnBindFailure)
		{
			return null;
		}

		/// <summary>Creates a delegate of the specified type that represents the specified static method of the specified class.</summary>
		/// <param name="type">The <see cref="T:System.Type" /> of delegate to create.</param>
		/// <param name="target">The <see cref="T:System.Type" /> representing the class that implements <paramref name="method" />.</param>
		/// <param name="method">The name of the static method that the delegate is to represent.</param>
		/// <returns>A delegate of the specified type that represents the specified static method of the specified class.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="type" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="target" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="method" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="type" /> does not inherit <see cref="T:System.MulticastDelegate" />.  
		/// -or-  
		/// <paramref name="type" /> is not a <see langword="RuntimeType" />. See Runtime Types in Reflection.  
		/// -or-  
		/// <paramref name="target" /> is not a <see langword="RuntimeType" />.  
		/// -or-  
		/// <paramref name="target" /> is an open generic type. That is, its <see cref="P:System.Type.ContainsGenericParameters" /> property is <see langword="true" />.  
		/// -or-  
		/// <paramref name="method" /> is not a <see langword="static" /> method (<see langword="Shared" /> method in Visual Basic).  
		/// -or-  
		/// <paramref name="method" /> cannot be bound, for example because it cannot be found, and <paramref name="throwOnBindFailure" /> is <see langword="true" />.</exception>
		/// <exception cref="T:System.MissingMethodException">The <see langword="Invoke" /> method of <paramref name="type" /> is not found.</exception>
		/// <exception cref="T:System.MethodAccessException">The caller does not have the permissions necessary to access <paramref name="method" />.</exception>
		// Token: 0x06000E37 RID: 3639 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000E37")]
		[Address(RVA = "0x424C10", Offset = "0x424010", VA = "0x10424C10")]
		public static Delegate CreateDelegate(Type type, Type target, string method)
		{
			return null;
		}

		/// <summary>Creates a delegate of the specified type that represents the specified instance method to invoke on the specified class instance, with the specified case-sensitivity and the specified behavior on failure to bind.</summary>
		/// <param name="type">The <see cref="T:System.Type" /> of delegate to create.</param>
		/// <param name="target">The class instance on which <paramref name="method" /> is invoked.</param>
		/// <param name="method">The name of the instance method that the delegate is to represent.</param>
		/// <param name="ignoreCase">A Boolean indicating whether to ignore the case when comparing the name of the method.</param>
		/// <param name="throwOnBindFailure">
		///   <see langword="true" /> to throw an exception if <paramref name="method" /> cannot be bound; otherwise, <see langword="false" />.</param>
		/// <returns>A delegate of the specified type that represents the specified instance method to invoke on the specified class instance.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="type" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="target" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="method" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="type" /> does not inherit <see cref="T:System.MulticastDelegate" />.  
		/// -or-  
		/// <paramref name="type" /> is not a <see langword="RuntimeType" />. See Runtime Types in Reflection.  
		/// -or-  
		/// <paramref name="method" /> is not an instance method.  
		/// -or-  
		/// <paramref name="method" /> cannot be bound, for example because it cannot be found, and <paramref name="throwOnBindFailure" /> is <see langword="true" />.</exception>
		/// <exception cref="T:System.MissingMethodException">The <see langword="Invoke" /> method of <paramref name="type" /> is not found.</exception>
		/// <exception cref="T:System.MethodAccessException">The caller does not have the permissions necessary to access <paramref name="method" />.</exception>
		// Token: 0x06000E38 RID: 3640 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000E38")]
		[Address(RVA = "0x424B70", Offset = "0x423F70", VA = "0x10424B70")]
		public static Delegate CreateDelegate(Type type, object target, string method, bool ignoreCase, bool throwOnBindFailure)
		{
			return null;
		}

		/// <summary>Creates a delegate of the specified type that represents the specified instance method to invoke on the specified class instance with the specified case-sensitivity.</summary>
		/// <param name="type">The <see cref="T:System.Type" /> of delegate to create.</param>
		/// <param name="target">The class instance on which <paramref name="method" /> is invoked.</param>
		/// <param name="method">The name of the instance method that the delegate is to represent.</param>
		/// <param name="ignoreCase">A Boolean indicating whether to ignore the case when comparing the name of the method.</param>
		/// <returns>A delegate of the specified type that represents the specified instance method to invoke on the specified class instance.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="type" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="target" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="method" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="type" /> does not inherit <see cref="T:System.MulticastDelegate" />.  
		/// -or-  
		/// <paramref name="type" /> is not a <see langword="RuntimeType" />. See Runtime Types in Reflection.  
		/// -or-  
		/// <paramref name="method" /> is not an instance method.  
		/// -or-  
		/// <paramref name="method" /> cannot be bound, for example because it cannot be found.</exception>
		/// <exception cref="T:System.MissingMethodException">The <see langword="Invoke" /> method of <paramref name="type" /> is not found.</exception>
		/// <exception cref="T:System.MethodAccessException">The caller does not have the permissions necessary to access <paramref name="method" />.</exception>
		// Token: 0x06000E39 RID: 3641 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000E39")]
		[Address(RVA = "0x424AD0", Offset = "0x423ED0", VA = "0x10424AD0")]
		public static Delegate CreateDelegate(Type type, object target, string method, bool ignoreCase)
		{
			return null;
		}

		/// <summary>Creates a shallow copy of the delegate.</summary>
		/// <returns>A shallow copy of the delegate.</returns>
		// Token: 0x06000E3A RID: 3642 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000E3A")]
		[Address(RVA = "0x423E20", Offset = "0x423220", VA = "0x10423E20", Slot = "6")]
		public virtual object Clone()
		{
			return null;
		}

		/// <summary>Determines whether the specified object and the current delegate are of the same type and share the same targets, methods, and invocation list.</summary>
		/// <param name="obj">The object to compare with the current delegate.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="obj" /> and the current delegate have the same targets, methods, and invocation list; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.MemberAccessException">The caller does not have access to the method represented by the delegate (for example, if the method is private).</exception>
		// Token: 0x06000E3B RID: 3643 RVA: 0x0000BF40 File Offset: 0x0000A140
		[Token(Token = "0x6000E3B")]
		[Address(RVA = "0x424DE0", Offset = "0x4241E0", VA = "0x10424DE0", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		/// <summary>Returns a hash code for the delegate.</summary>
		/// <returns>A hash code for the delegate.</returns>
		// Token: 0x06000E3C RID: 3644 RVA: 0x0000BF58 File Offset: 0x0000A158
		[Token(Token = "0x6000E3C")]
		[Address(RVA = "0x4252C0", Offset = "0x4246C0", VA = "0x104252C0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Gets the static method represented by the current delegate.</summary>
		/// <returns>A <see cref="T:System.Reflection.MethodInfo" /> describing the static method represented by the current delegate.</returns>
		/// <exception cref="T:System.MemberAccessException">The caller does not have access to the method represented by the delegate (for example, if the method is private).</exception>
		// Token: 0x06000E3D RID: 3645 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000E3D")]
		[Address(RVA = "0x4253D0", Offset = "0x4247D0", VA = "0x104253D0", Slot = "7")]
		protected virtual MethodInfo GetMethodImpl()
		{
			return null;
		}

		/// <summary>Not supported.</summary>
		/// <param name="info">Not supported.</param>
		/// <param name="context">Not supported.</param>
		/// <exception cref="T:System.NotSupportedException">This method is not supported.</exception>
		// Token: 0x06000E3E RID: 3646 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E3E")]
		[Address(RVA = "0x425490", Offset = "0x424890", VA = "0x10425490", Slot = "8")]
		public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Returns the invocation list of the delegate.</summary>
		/// <returns>An array of delegates representing the invocation list of the current delegate.</returns>
		// Token: 0x06000E3F RID: 3647 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000E3F")]
		[Address(RVA = "0x425340", Offset = "0x424740", VA = "0x10425340", Slot = "9")]
		public virtual Delegate[] GetInvocationList()
		{
			return null;
		}

		/// <summary>Concatenates the invocation lists of two delegates.</summary>
		/// <param name="a">The delegate whose invocation list comes first.</param>
		/// <param name="b">The delegate whose invocation list comes last.</param>
		/// <returns>A new delegate with an invocation list that concatenates the invocation lists of <paramref name="a" /> and <paramref name="b" /> in that order. Returns <paramref name="a" /> if <paramref name="b" /> is <see langword="null" />, returns <paramref name="b" /> if <paramref name="a" /> is a null reference, and returns a null reference if both <paramref name="a" /> and <paramref name="b" /> are null references.</returns>
		/// <exception cref="T:System.ArgumentException">Both <paramref name="a" /> and <paramref name="b" /> are not <see langword="null" />, and <paramref name="a" /> and <paramref name="b" /> are not instances of the same delegate type.</exception>
		// Token: 0x06000E40 RID: 3648 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000E40")]
		[Address(RVA = "0x424050", Offset = "0x423450", VA = "0x10424050")]
		public static Delegate Combine(Delegate a, Delegate b)
		{
			return null;
		}

		/// <summary>Concatenates the invocation lists of an array of delegates.</summary>
		/// <param name="delegates">The array of delegates to combine.</param>
		/// <returns>A new delegate with an invocation list that concatenates the invocation lists of the delegates in the <paramref name="delegates" /> array. Returns <see langword="null" /> if <paramref name="delegates" /> is <see langword="null" />, if <paramref name="delegates" /> contains zero elements, or if every entry in <paramref name="delegates" /> is <see langword="null" />.</returns>
		/// <exception cref="T:System.ArgumentException">Not all the non-null entries in <paramref name="delegates" /> are instances of the same delegate type.</exception>
		// Token: 0x06000E41 RID: 3649 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000E41")]
		[Address(RVA = "0x423E90", Offset = "0x423290", VA = "0x10423E90")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
		public static Delegate Combine(params Delegate[] delegates)
		{
			return null;
		}

		/// <summary>Concatenates the invocation lists of the specified multicast (combinable) delegate and the current multicast (combinable) delegate.</summary>
		/// <param name="d">The multicast (combinable) delegate whose invocation list to append to the end of the invocation list of the current multicast (combinable) delegate.</param>
		/// <returns>A new multicast (combinable) delegate with an invocation list that concatenates the invocation list of the current multicast (combinable) delegate and the invocation list of <paramref name="d" />, or the current multicast (combinable) delegate if <paramref name="d" /> is <see langword="null" />.</returns>
		/// <exception cref="T:System.MulticastNotSupportedException">Always thrown.</exception>
		// Token: 0x06000E42 RID: 3650 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000E42")]
		[Address(RVA = "0x423E30", Offset = "0x423230", VA = "0x10423E30", Slot = "10")]
		protected virtual Delegate CombineImpl(Delegate d)
		{
			return null;
		}

		/// <summary>Removes the last occurrence of the invocation list of a delegate from the invocation list of another delegate.</summary>
		/// <param name="source">The delegate from which to remove the invocation list of <paramref name="value" />.</param>
		/// <param name="value">The delegate that supplies the invocation list to remove from the invocation list of <paramref name="source" />.</param>
		/// <returns>A new delegate with an invocation list formed by taking the invocation list of <paramref name="source" /> and removing the last occurrence of the invocation list of <paramref name="value" />, if the invocation list of <paramref name="value" /> is found within the invocation list of <paramref name="source" />. Returns <paramref name="source" /> if <paramref name="value" /> is <see langword="null" /> or if the invocation list of <paramref name="value" /> is not found within the invocation list of <paramref name="source" />. Returns a null reference if the invocation list of <paramref name="value" /> is equal to the invocation list of <paramref name="source" /> or if <paramref name="source" /> is a null reference.</returns>
		/// <exception cref="T:System.MemberAccessException">The caller does not have access to the method represented by the delegate (for example, if the method is private).</exception>
		/// <exception cref="T:System.ArgumentException">The delegate types do not match.</exception>
		// Token: 0x06000E43 RID: 3651 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000E43")]
		[Address(RVA = "0x4254E0", Offset = "0x4248E0", VA = "0x104254E0")]
		public static Delegate Remove(Delegate source, Delegate value)
		{
			return null;
		}

		/// <summary>Removes the invocation list of a delegate from the invocation list of another delegate.</summary>
		/// <param name="d">The delegate that supplies the invocation list to remove from the invocation list of the current delegate.</param>
		/// <returns>A new delegate with an invocation list formed by taking the invocation list of the current delegate and removing the invocation list of <paramref name="value" />, if the invocation list of <paramref name="value" /> is found within the current delegate's invocation list. Returns the current delegate if <paramref name="value" /> is <see langword="null" /> or if the invocation list of <paramref name="value" /> is not found within the current delegate's invocation list. Returns <see langword="null" /> if the invocation list of <paramref name="value" /> is equal to the current delegate's invocation list.</returns>
		/// <exception cref="T:System.MemberAccessException">The caller does not have access to the method represented by the delegate (for example, if the method is private).</exception>
		// Token: 0x06000E44 RID: 3652 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000E44")]
		[Address(RVA = "0x4254B0", Offset = "0x4248B0", VA = "0x104254B0", Slot = "11")]
		protected virtual Delegate RemoveImpl(Delegate d)
		{
			return null;
		}

		/// <summary>Determines whether the specified delegates are equal.</summary>
		/// <param name="d1">The first delegate to compare.</param>
		/// <param name="d2">The second delegate to compare.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="d1" /> is equal to <paramref name="d2" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000E45 RID: 3653 RVA: 0x0000BF70 File Offset: 0x0000A170
		[Token(Token = "0x6000E45")]
		[Address(RVA = "0x425910", Offset = "0x424D10", VA = "0x10425910")]
		public static bool operator ==(Delegate d1, Delegate d2)
		{
			return default(bool);
		}

		// Token: 0x06000E46 RID: 3654 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000E46")]
		[Address(RVA = "0x4241B0", Offset = "0x4235B0", VA = "0x104241B0")]
		internal static Delegate CreateDelegateNoSecurityCheck(RuntimeType type, object firstArgument, MethodInfo method)
		{
			return null;
		}

		// Token: 0x06000E47 RID: 3655 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000E47")]
		[Address(RVA = "0x423E10", Offset = "0x423210", VA = "0x10423E10")]
		internal static MulticastDelegate AllocDelegateLike_internal(Delegate d)
		{
			return null;
		}

		// Token: 0x040005EF RID: 1519
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40005EF")]
		private IntPtr method_ptr;

		// Token: 0x040005F0 RID: 1520
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40005F0")]
		private IntPtr invoke_impl;

		// Token: 0x040005F1 RID: 1521
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40005F1")]
		private object m_target;

		// Token: 0x040005F2 RID: 1522
		[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40005F2")]
		private IntPtr method;

		// Token: 0x040005F3 RID: 1523
		[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40005F3")]
		private IntPtr delegate_trampoline;

		// Token: 0x040005F4 RID: 1524
		[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40005F4")]
		private IntPtr extra_arg;

		// Token: 0x040005F5 RID: 1525
		[Cpp2IlInjected.FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40005F5")]
		private IntPtr method_code;

		// Token: 0x040005F6 RID: 1526
		[Cpp2IlInjected.FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40005F6")]
		private MethodInfo method_info;

		// Token: 0x040005F7 RID: 1527
		[Cpp2IlInjected.FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40005F7")]
		private MethodInfo original_method_info;

		// Token: 0x040005F8 RID: 1528
		[Cpp2IlInjected.FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40005F8")]
		private DelegateData data;

		// Token: 0x040005F9 RID: 1529
		[Cpp2IlInjected.FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40005F9")]
		private bool method_is_virtual;
	}
}
