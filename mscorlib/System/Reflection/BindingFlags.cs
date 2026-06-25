using System;
using Cpp2IlInjected;

namespace System.Reflection
{
	/// <summary>Specifies flags that control binding and the way in which the search for members and types is conducted by reflection.</summary>
	// Token: 0x0200020D RID: 525
	[Token(Token = "0x200020D")]
	[Flags]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x6E50", Offset = "0x6250")]
	[Serializable]
	public enum BindingFlags
	{
		/// <summary>Specifies that no binding flags are defined.</summary>
		// Token: 0x04000A04 RID: 2564
		[Token(Token = "0x4000A04")]
		Default = 0,
		/// <summary>Specifies that the case of the member name should not be considered when binding.</summary>
		// Token: 0x04000A05 RID: 2565
		[Token(Token = "0x4000A05")]
		IgnoreCase = 1,
		/// <summary>Specifies that only members declared at the level of the supplied type's hierarchy should be considered. Inherited members are not considered.</summary>
		// Token: 0x04000A06 RID: 2566
		[Token(Token = "0x4000A06")]
		DeclaredOnly = 2,
		/// <summary>Specifies that instance members are to be included in the search.</summary>
		// Token: 0x04000A07 RID: 2567
		[Token(Token = "0x4000A07")]
		Instance = 4,
		/// <summary>Specifies that static members are to be included in the search.</summary>
		// Token: 0x04000A08 RID: 2568
		[Token(Token = "0x4000A08")]
		Static = 8,
		/// <summary>Specifies that public members are to be included in the search.</summary>
		// Token: 0x04000A09 RID: 2569
		[Token(Token = "0x4000A09")]
		Public = 16,
		/// <summary>Specifies that non-public members are to be included in the search.</summary>
		// Token: 0x04000A0A RID: 2570
		[Token(Token = "0x4000A0A")]
		NonPublic = 32,
		/// <summary>Specifies that public and protected static members up the hierarchy should be returned. Private static members in inherited classes are not returned. Static members include fields, methods, events, and properties. Nested types are not returned.</summary>
		// Token: 0x04000A0B RID: 2571
		[Token(Token = "0x4000A0B")]
		FlattenHierarchy = 64,
		/// <summary>Specifies that a method is to be invoked. This must not be a constructor or a type initializer.  
		///  This flag is passed to an <see langword="InvokeMember" /> method to invoke a method.</summary>
		// Token: 0x04000A0C RID: 2572
		[Token(Token = "0x4000A0C")]
		InvokeMethod = 256,
		/// <summary>Specifies that reflection should create an instance of the specified type. Calls the constructor that matches the given arguments. The supplied member name is ignored. If the type of lookup is not specified, (Instance | Public) will apply. It is not possible to call a type initializer.  
		///  This flag is passed to an <see langword="InvokeMember" /> method to invoke a constructor.</summary>
		// Token: 0x04000A0D RID: 2573
		[Token(Token = "0x4000A0D")]
		CreateInstance = 512,
		/// <summary>Specifies that the value of the specified field should be returned.  
		///  This flag is passed to an <see langword="InvokeMember" /> method to get a field value.</summary>
		// Token: 0x04000A0E RID: 2574
		[Token(Token = "0x4000A0E")]
		GetField = 1024,
		/// <summary>Specifies that the value of the specified field should be set.  
		///  This flag is passed to an <see langword="InvokeMember" /> method to set a field value.</summary>
		// Token: 0x04000A0F RID: 2575
		[Token(Token = "0x4000A0F")]
		SetField = 2048,
		/// <summary>Specifies that the value of the specified property should be returned.  
		///  This flag is passed to an <see langword="InvokeMember" /> method to invoke a property getter.</summary>
		// Token: 0x04000A10 RID: 2576
		[Token(Token = "0x4000A10")]
		GetProperty = 4096,
		/// <summary>Specifies that the value of the specified property should be set. For COM properties, specifying this binding flag is equivalent to specifying <see langword="PutDispProperty" /> and <see langword="PutRefDispProperty" />.  
		///  This flag is passed to an <see langword="InvokeMember" /> method to invoke a property setter.</summary>
		// Token: 0x04000A11 RID: 2577
		[Token(Token = "0x4000A11")]
		SetProperty = 8192,
		/// <summary>Specifies that the <see langword="PROPPUT" /> member on a COM object should be invoked. <see langword="PROPPUT" /> specifies a property-setting function that uses a value. Use <see langword="PutDispProperty" /> if a property has both <see langword="PROPPUT" /> and <see langword="PROPPUTREF" /> and you need to distinguish which one is called.</summary>
		// Token: 0x04000A12 RID: 2578
		[Token(Token = "0x4000A12")]
		PutDispProperty = 16384,
		/// <summary>Specifies that the <see langword="PROPPUTREF" /> member on a COM object should be invoked. <see langword="PROPPUTREF" /> specifies a property-setting function that uses a reference instead of a value. Use <see langword="PutRefDispProperty" /> if a property has both <see langword="PROPPUT" /> and <see langword="PROPPUTREF" /> and you need to distinguish which one is called.</summary>
		// Token: 0x04000A13 RID: 2579
		[Token(Token = "0x4000A13")]
		PutRefDispProperty = 32768,
		/// <summary>Specifies that types of the supplied arguments must exactly match the types of the corresponding formal parameters. Reflection throws an exception if the caller supplies a non-null <see langword="Binder" /> object, since that implies that the caller is supplying <see langword="BindToXXX" /> implementations that will pick the appropriate method.</summary>
		// Token: 0x04000A14 RID: 2580
		[Token(Token = "0x4000A14")]
		ExactBinding = 65536,
		/// <summary>Not implemented.</summary>
		// Token: 0x04000A15 RID: 2581
		[Token(Token = "0x4000A15")]
		SuppressChangeType = 131072,
		/// <summary>Returns the set of members whose parameter count matches the number of supplied arguments. This binding flag is used for methods with parameters that have default values and methods with variable arguments (varargs). This flag should only be used with <see cref="M:System.Type.InvokeMember(System.String,System.Reflection.BindingFlags,System.Reflection.Binder,System.Object,System.Object[],System.Reflection.ParameterModifier[],System.Globalization.CultureInfo,System.String[])" />.</summary>
		// Token: 0x04000A16 RID: 2582
		[Token(Token = "0x4000A16")]
		OptionalParamBinding = 262144,
		/// <summary>Used in COM interop to specify that the return value of the member can be ignored.</summary>
		// Token: 0x04000A17 RID: 2583
		[Token(Token = "0x4000A17")]
		IgnoreReturn = 16777216
	}
}
