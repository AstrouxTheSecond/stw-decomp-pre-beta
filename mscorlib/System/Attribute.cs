using System;
using System.Reflection;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Represents the base class for custom attributes.</summary>
	// Token: 0x020000B3 RID: 179
	[Token(Token = "0x20000B3")]
	[AttributeUsage(AttributeTargets.All)]
	[Serializable]
	public abstract class Attribute
	{
		// Token: 0x060004BD RID: 1213 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60004BD")]
		[Address(RVA = "0x992AB0", Offset = "0x991EB0", VA = "0x10992AB0")]
		private static Attribute[] InternalGetCustomAttributes(PropertyInfo element, Type type, bool inherit)
		{
			return null;
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60004BE")]
		[Address(RVA = "0x992A30", Offset = "0x991E30", VA = "0x10992A30")]
		private static Attribute[] InternalGetCustomAttributes(EventInfo element, Type type, bool inherit)
		{
			return null;
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60004BF")]
		[Address(RVA = "0x992BD0", Offset = "0x991FD0", VA = "0x10992BD0")]
		private static Attribute[] InternalParamGetCustomAttributes(ParameterInfo parameter, Type attributeType, bool inherit)
		{
			return null;
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x00003F48 File Offset: 0x00002148
		[Token(Token = "0x60004C0")]
		[Address(RVA = "0x992B30", Offset = "0x991F30", VA = "0x10992B30")]
		private static bool InternalIsDefined(PropertyInfo element, Type attributeType, bool inherit)
		{
			return default(bool);
		}

		// Token: 0x060004C1 RID: 1217 RVA: 0x00003F60 File Offset: 0x00002160
		[Token(Token = "0x60004C1")]
		[Address(RVA = "0x992B80", Offset = "0x991F80", VA = "0x10992B80")]
		private static bool InternalIsDefined(EventInfo element, Type attributeType, bool inherit)
		{
			return default(bool);
		}

		/// <summary>Retrieves an array of the custom attributes applied to a member of a type. Parameters specify the member, the type of the custom attribute to search for, and whether to search ancestors of the member.</summary>
		/// <param name="element">An object derived from the <see cref="T:System.Reflection.MemberInfo" /> class that describes a constructor, event, field, method, or property member of a class.</param>
		/// <param name="type">The type, or a base type, of the custom attribute to search for.</param>
		/// <param name="inherit">If <see langword="true" />, specifies to also search the ancestors of <paramref name="element" /> for custom attributes.</param>
		/// <returns>An <see cref="T:System.Attribute" /> array that contains the custom attributes of type <paramref name="type" /> applied to <paramref name="element" />, or an empty array if no such custom attributes exist.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="element" /> or <paramref name="type" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="type" /> is not derived from <see cref="T:System.Attribute" />.</exception>
		/// <exception cref="T:System.NotSupportedException">
		///   <paramref name="element" /> is not a constructor, method, property, event, type, or field.</exception>
		/// <exception cref="T:System.TypeLoadException">A custom attribute type cannot be loaded.</exception>
		// Token: 0x060004C2 RID: 1218 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60004C2")]
		[Address(RVA = "0x991E50", Offset = "0x991250", VA = "0x10991E50")]
		public static Attribute[] GetCustomAttributes(MemberInfo element, Type type, bool inherit)
		{
			return null;
		}

		/// <summary>Retrieves an array of the custom attributes applied to a member of a type. Parameters specify the member, the type of the custom attribute to search for, and whether to search ancestors of the member.</summary>
		/// <param name="element">An object derived from the <see cref="T:System.Reflection.MemberInfo" /> class that describes a constructor, event, field, method, or property member of a class.</param>
		/// <param name="inherit">If <see langword="true" />, specifies to also search the ancestors of <paramref name="element" /> for custom attributes.</param>
		/// <returns>An <see cref="T:System.Attribute" /> array that contains the custom attributes applied to <paramref name="element" />, or an empty array if no such custom attributes exist.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="element" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.NotSupportedException">
		///   <paramref name="element" /> is not a constructor, method, property, event, type, or field.</exception>
		/// <exception cref="T:System.TypeLoadException">A custom attribute type cannot be loaded.</exception>
		// Token: 0x060004C3 RID: 1219 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60004C3")]
		[Address(RVA = "0x992090", Offset = "0x991490", VA = "0x10992090")]
		public static Attribute[] GetCustomAttributes(MemberInfo element, bool inherit)
		{
			return null;
		}

		/// <summary>Determines whether any custom attributes are applied to a member of a type. Parameters specify the member, and the type of the custom attribute to search for.</summary>
		/// <param name="element">An object derived from the <see cref="T:System.Reflection.MemberInfo" /> class that describes a constructor, event, field, method, type, or property member of a class.</param>
		/// <param name="attributeType">The type, or a base type, of the custom attribute to search for.</param>
		/// <returns>
		///   <see langword="true" /> if a custom attribute of type <paramref name="attributeType" /> is applied to <paramref name="element" />; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="element" /> or <paramref name="attributeType" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="attributeType" /> is not derived from <see cref="T:System.Attribute" />.</exception>
		/// <exception cref="T:System.NotSupportedException">
		///   <paramref name="element" /> is not a constructor, method, property, event, type, or field.</exception>
		// Token: 0x060004C4 RID: 1220 RVA: 0x00003F78 File Offset: 0x00002178
		[Token(Token = "0x60004C4")]
		[Address(RVA = "0x993260", Offset = "0x992660", VA = "0x10993260")]
		public static bool IsDefined(MemberInfo element, Type attributeType)
		{
			return default(bool);
		}

		/// <summary>Determines whether any custom attributes are applied to a member of a type. Parameters specify the member, the type of the custom attribute to search for, and whether to search ancestors of the member.</summary>
		/// <param name="element">An object derived from the <see cref="T:System.Reflection.MemberInfo" /> class that describes a constructor, event, field, method, type, or property member of a class.</param>
		/// <param name="attributeType">The type, or a base type, of the custom attribute to search for.</param>
		/// <param name="inherit">If <see langword="true" />, specifies to also search the ancestors of <paramref name="element" /> for custom attributes.</param>
		/// <returns>
		///   <see langword="true" /> if a custom attribute of type <paramref name="attributeType" /> is applied to <paramref name="element" />; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="element" /> or <paramref name="attributeType" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="attributeType" /> is not derived from <see cref="T:System.Attribute" />.</exception>
		/// <exception cref="T:System.NotSupportedException">
		///   <paramref name="element" /> is not a constructor, method, property, event, type, or field.</exception>
		// Token: 0x060004C5 RID: 1221 RVA: 0x00003F90 File Offset: 0x00002190
		[Token(Token = "0x60004C5")]
		[Address(RVA = "0x992FD0", Offset = "0x9923D0", VA = "0x10992FD0")]
		public static bool IsDefined(MemberInfo element, Type attributeType, bool inherit)
		{
			return default(bool);
		}

		/// <summary>Retrieves a custom attribute applied to a member of a type. Parameters specify the member, and the type of the custom attribute to search for.</summary>
		/// <param name="element">An object derived from the <see cref="T:System.Reflection.MemberInfo" /> class that describes a constructor, event, field, method, or property member of a class.</param>
		/// <param name="attributeType">The type, or a base type, of the custom attribute to search for.</param>
		/// <returns>A reference to the single custom attribute of type <paramref name="attributeType" /> that is applied to <paramref name="element" />, or <see langword="null" /> if there is no such attribute.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="element" /> or <paramref name="attributeType" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="attributeType" /> is not derived from <see cref="T:System.Attribute" />.</exception>
		/// <exception cref="T:System.NotSupportedException">
		///   <paramref name="element" /> is not a constructor, method, property, event, type, or field.</exception>
		/// <exception cref="T:System.Reflection.AmbiguousMatchException">More than one of the requested attributes was found.</exception>
		/// <exception cref="T:System.TypeLoadException">A custom attribute type cannot be loaded.</exception>
		// Token: 0x060004C6 RID: 1222 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60004C6")]
		[Address(RVA = "0x991970", Offset = "0x990D70", VA = "0x10991970")]
		public static Attribute GetCustomAttribute(MemberInfo element, Type attributeType)
		{
			return null;
		}

		/// <summary>Retrieves a custom attribute applied to a member of a type. Parameters specify the member, the type of the custom attribute to search for, and whether to search ancestors of the member.</summary>
		/// <param name="element">An object derived from the <see cref="T:System.Reflection.MemberInfo" /> class that describes a constructor, event, field, method, or property member of a class.</param>
		/// <param name="attributeType">The type, or a base type, of the custom attribute to search for.</param>
		/// <param name="inherit">If <see langword="true" />, specifies to also search the ancestors of <paramref name="element" /> for custom attributes.</param>
		/// <returns>A reference to the single custom attribute of type <paramref name="attributeType" /> that is applied to <paramref name="element" />, or <see langword="null" /> if there is no such attribute.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="element" /> or <paramref name="attributeType" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="attributeType" /> is not derived from <see cref="T:System.Attribute" />.</exception>
		/// <exception cref="T:System.NotSupportedException">
		///   <paramref name="element" /> is not a constructor, method, property, event, type, or field.</exception>
		/// <exception cref="T:System.Reflection.AmbiguousMatchException">More than one of the requested attributes was found.</exception>
		/// <exception cref="T:System.TypeLoadException">A custom attribute type cannot be loaded.</exception>
		// Token: 0x060004C7 RID: 1223 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60004C7")]
		[Address(RVA = "0x991850", Offset = "0x990C50", VA = "0x10991850")]
		public static Attribute GetCustomAttribute(MemberInfo element, Type attributeType, bool inherit)
		{
			return null;
		}

		/// <summary>Retrieves an array of the custom attributes applied to a method parameter. Parameters specify the method parameter, the type of the custom attribute to search for, and whether to search ancestors of the method parameter.</summary>
		/// <param name="element">An object derived from the <see cref="T:System.Reflection.ParameterInfo" /> class that describes a parameter of a member of a class.</param>
		/// <param name="attributeType">The type, or a base type, of the custom attribute to search for.</param>
		/// <param name="inherit">If <see langword="true" />, specifies to also search the ancestors of <paramref name="element" /> for custom attributes.</param>
		/// <returns>An <see cref="T:System.Attribute" /> array that contains the custom attributes of type <paramref name="attributeType" /> applied to <paramref name="element" />, or an empty array if no such custom attributes exist.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="element" /> or <paramref name="attributeType" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="attributeType" /> is not derived from <see cref="T:System.Attribute" />.</exception>
		/// <exception cref="T:System.TypeLoadException">A custom attribute type cannot be loaded.</exception>
		// Token: 0x060004C8 RID: 1224 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60004C8")]
		[Address(RVA = "0x992320", Offset = "0x991720", VA = "0x10992320")]
		public static Attribute[] GetCustomAttributes(ParameterInfo element, Type attributeType, bool inherit)
		{
			return null;
		}

		/// <summary>Retrieves an array of the custom attributes applied to a method parameter. Parameters specify the method parameter, and whether to search ancestors of the method parameter.</summary>
		/// <param name="element">An object derived from the <see cref="T:System.Reflection.ParameterInfo" /> class that describes a parameter of a member of a class.</param>
		/// <param name="inherit">If <see langword="true" />, specifies to also search the ancestors of <paramref name="element" /> for custom attributes.</param>
		/// <returns>An <see cref="T:System.Attribute" /> array that contains the custom attributes applied to <paramref name="element" />, or an empty array if no such custom attributes exist.</returns>
		/// <exception cref="T:System.ArgumentException">The <see cref="P:System.Reflection.ParameterInfo.Member" /> property of <paramref name="element" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="element" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.TypeLoadException">A custom attribute type cannot be loaded.</exception>
		// Token: 0x060004C9 RID: 1225 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60004C9")]
		[Address(RVA = "0x992750", Offset = "0x991B50", VA = "0x10992750")]
		public static Attribute[] GetCustomAttributes(ParameterInfo element, bool inherit)
		{
			return null;
		}

		/// <summary>Retrieves an array of the custom attributes applied to a module. Parameters specify the module, and an ignored search option.</summary>
		/// <param name="element">An object derived from the <see cref="T:System.Reflection.Module" /> class that describes a portable executable file.</param>
		/// <param name="inherit">This parameter is ignored, and does not affect the operation of this method.</param>
		/// <returns>An <see cref="T:System.Attribute" /> array that contains the custom attributes applied to <paramref name="element" />, or an empty array if no such custom attributes exist.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="element" /> or <paramref name="attributeType" /> is <see langword="null" />.</exception>
		// Token: 0x060004CA RID: 1226 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60004CA")]
		[Address(RVA = "0x992650", Offset = "0x991A50", VA = "0x10992650")]
		public static Attribute[] GetCustomAttributes(Module element, bool inherit)
		{
			return null;
		}

		/// <summary>Retrieves an array of the custom attributes applied to a module. Parameters specify the module, the type of the custom attribute to search for, and an ignored search option.</summary>
		/// <param name="element">An object derived from the <see cref="T:System.Reflection.Module" /> class that describes a portable executable file.</param>
		/// <param name="attributeType">The type, or a base type, of the custom attribute to search for.</param>
		/// <param name="inherit">This parameter is ignored, and does not affect the operation of this method.</param>
		/// <returns>An <see cref="T:System.Attribute" /> array that contains the custom attributes of type <paramref name="attributeType" /> applied to <paramref name="element" />, or an empty array if no such custom attributes exist.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="element" /> or <paramref name="attributeType" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="attributeType" /> is not derived from <see cref="T:System.Attribute" />.</exception>
		// Token: 0x060004CB RID: 1227 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60004CB")]
		[Address(RVA = "0x991C60", Offset = "0x991060", VA = "0x10991C60")]
		public static Attribute[] GetCustomAttributes(Module element, Type attributeType, bool inherit)
		{
			return null;
		}

		/// <summary>Retrieves an array of the custom attributes applied to an assembly. Parameters specify the assembly, and the type of the custom attribute to search for.</summary>
		/// <param name="element">An object derived from the <see cref="T:System.Reflection.Assembly" /> class that describes a reusable collection of modules.</param>
		/// <param name="attributeType">The type, or a base type, of the custom attribute to search for.</param>
		/// <returns>An <see cref="T:System.Attribute" /> array that contains the custom attributes of type <paramref name="attributeType" /> applied to <paramref name="element" />, or an empty array if no such custom attributes exist.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="element" /> or <paramref name="attributeType" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="attributeType" /> is not derived from <see cref="T:System.Attribute" />.</exception>
		// Token: 0x060004CC RID: 1228 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60004CC")]
		[Address(RVA = "0x9928C0", Offset = "0x991CC0", VA = "0x109928C0")]
		public static Attribute[] GetCustomAttributes(Assembly element, Type attributeType)
		{
			return null;
		}

		/// <summary>Retrieves an array of the custom attributes applied to an assembly. Parameters specify the assembly, the type of the custom attribute to search for, and an ignored search option.</summary>
		/// <param name="element">An object derived from the <see cref="T:System.Reflection.Assembly" /> class that describes a reusable collection of modules.</param>
		/// <param name="attributeType">The type, or a base type, of the custom attribute to search for.</param>
		/// <param name="inherit">This parameter is ignored, and does not affect the operation of this method.</param>
		/// <returns>An <see cref="T:System.Attribute" /> array that contains the custom attributes of type <paramref name="attributeType" /> applied to <paramref name="element" />, or an empty array if no such custom attributes exist.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="element" /> or <paramref name="attributeType" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="attributeType" /> is not derived from <see cref="T:System.Attribute" />.</exception>
		// Token: 0x060004CD RID: 1229 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60004CD")]
		[Address(RVA = "0x991A90", Offset = "0x990E90", VA = "0x10991A90")]
		public static Attribute[] GetCustomAttributes(Assembly element, Type attributeType, bool inherit)
		{
			return null;
		}

		/// <summary>Retrieves an array of the custom attributes applied to an assembly. A parameter specifies the assembly.</summary>
		/// <param name="element">An object derived from the <see cref="T:System.Reflection.Assembly" /> class that describes a reusable collection of modules.</param>
		/// <returns>An <see cref="T:System.Attribute" /> array that contains the custom attributes applied to <paramref name="element" />, or an empty array if no such custom attributes exist.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="element" /> is <see langword="null" />.</exception>
		// Token: 0x060004CE RID: 1230 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60004CE")]
		[Address(RVA = "0x992570", Offset = "0x991970", VA = "0x10992570")]
		public static Attribute[] GetCustomAttributes(Assembly element)
		{
			return null;
		}

		/// <summary>Retrieves an array of the custom attributes applied to an assembly. Parameters specify the assembly, and an ignored search option.</summary>
		/// <param name="element">An object derived from the <see cref="T:System.Reflection.Assembly" /> class that describes a reusable collection of modules.</param>
		/// <param name="inherit">This parameter is ignored, and does not affect the operation of this method.</param>
		/// <returns>An <see cref="T:System.Attribute" /> array that contains the custom attributes applied to <paramref name="element" />, or an empty array if no such custom attributes exist.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="element" /> or <paramref name="attributeType" /> is <see langword="null" />.</exception>
		// Token: 0x060004CF RID: 1231 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60004CF")]
		[Address(RVA = "0x992240", Offset = "0x991640", VA = "0x10992240")]
		public static Attribute[] GetCustomAttributes(Assembly element, bool inherit)
		{
			return null;
		}

		/// <summary>Retrieves a custom attribute applied to a specified assembly. Parameters specify the assembly and the type of the custom attribute to search for.</summary>
		/// <param name="element">An object derived from the <see cref="T:System.Reflection.Assembly" /> class that describes a reusable collection of modules.</param>
		/// <param name="attributeType">The type, or a base type, of the custom attribute to search for.</param>
		/// <returns>A reference to the single custom attribute of type <paramref name="attributeType" /> that is applied to <paramref name="element" />, or <see langword="null" /> if there is no such attribute.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="element" /> or <paramref name="attributeType" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="attributeType" /> is not derived from <see cref="T:System.Attribute" />.</exception>
		/// <exception cref="T:System.Reflection.AmbiguousMatchException">More than one of the requested attributes was found.</exception>
		// Token: 0x060004D0 RID: 1232 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60004D0")]
		[Address(RVA = "0x9918E0", Offset = "0x990CE0", VA = "0x109918E0")]
		public static Attribute GetCustomAttribute(Assembly element, Type attributeType)
		{
			return null;
		}

		/// <summary>Retrieves a custom attribute applied to an assembly. Parameters specify the assembly, the type of the custom attribute to search for, and an ignored search option.</summary>
		/// <param name="element">An object derived from the <see cref="T:System.Reflection.Assembly" /> class that describes a reusable collection of modules.</param>
		/// <param name="attributeType">The type, or a base type, of the custom attribute to search for.</param>
		/// <param name="inherit">This parameter is ignored, and does not affect the operation of this method.</param>
		/// <returns>A reference to the single custom attribute of type <paramref name="attributeType" /> that is applied to <paramref name="element" />, or <see langword="null" /> if there is no such attribute.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="element" /> or <paramref name="attributeType" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="attributeType" /> is not derived from <see cref="T:System.Attribute" />.</exception>
		/// <exception cref="T:System.Reflection.AmbiguousMatchException">More than one of the requested attributes was found.</exception>
		// Token: 0x060004D1 RID: 1233 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60004D1")]
		[Address(RVA = "0x991A00", Offset = "0x990E00", VA = "0x10991A00")]
		public static Attribute GetCustomAttribute(Assembly element, Type attributeType, bool inherit)
		{
			return null;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Attribute" /> class.</summary>
		// Token: 0x060004D2 RID: 1234 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004D2")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		protected Attribute()
		{
		}

		/// <summary>Returns a value that indicates whether this instance is equal to a specified object.</summary>
		/// <param name="obj">An <see cref="T:System.Object" /> to compare with this instance or <see langword="null" />.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="obj" /> and this instance are of the same type and have identical field values; otherwise, <see langword="false" />.</returns>
		// Token: 0x060004D3 RID: 1235 RVA: 0x00003FA8 File Offset: 0x000021A8
		[Token(Token = "0x60004D3")]
		[Address(RVA = "0x991640", Offset = "0x990A40", VA = "0x10991640", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x060004D4 RID: 1236 RVA: 0x00003FC0 File Offset: 0x000021C0
		[Token(Token = "0x60004D4")]
		[Address(RVA = "0x9914A0", Offset = "0x9908A0", VA = "0x109914A0")]
		private static bool AreFieldValuesEqual(object thisValue, object thatValue)
		{
			return default(bool);
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x060004D5 RID: 1237 RVA: 0x00003FD8 File Offset: 0x000021D8
		[Token(Token = "0x60004D5")]
		[Address(RVA = "0x9928E0", Offset = "0x991CE0", VA = "0x109928E0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>When implemented in a derived class, gets a unique identifier for this <see cref="T:System.Attribute" />.</summary>
		/// <returns>An <see cref="T:System.Object" /> that is a unique identifier for the attribute.</returns>
		// Token: 0x1700008C RID: 140
		// (get) Token: 0x060004D6 RID: 1238 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700008C")]
		public virtual object TypeId
		{
			[Token(Token = "0x60004D6")]
			[Address(RVA = "0x3DF930", Offset = "0x3DED30", VA = "0x103DF930", Slot = "4")]
			get
			{
				return null;
			}
		}

		/// <summary>When overridden in a derived class, returns a value that indicates whether this instance equals a specified object.</summary>
		/// <param name="obj">An <see cref="T:System.Object" /> to compare with this instance of <see cref="T:System.Attribute" />.</param>
		/// <returns>
		///   <see langword="true" /> if this instance equals <paramref name="obj" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x060004D7 RID: 1239 RVA: 0x00003FF0 File Offset: 0x000021F0
		[Token(Token = "0x60004D7")]
		[Address(RVA = "0x993280", Offset = "0x992680", VA = "0x10993280", Slot = "5")]
		public virtual bool Match(object obj)
		{
			return default(bool);
		}

		/// <summary>When overridden in a derived class, indicates whether the value of this instance is the default value for the derived class.</summary>
		/// <returns>
		///   <see langword="true" /> if this instance is the default attribute for the class; otherwise, <see langword="false" />.</returns>
		// Token: 0x060004D8 RID: 1240 RVA: 0x00004008 File Offset: 0x00002208
		[Token(Token = "0x60004D8")]
		[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "6")]
		public virtual bool IsDefaultAttribute()
		{
			return default(bool);
		}
	}
}
