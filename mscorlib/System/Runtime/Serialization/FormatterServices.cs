using System;
using System.Collections.Concurrent;
using System.Reflection;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Runtime.Serialization
{
	/// <summary>Provides static methods to aid with the implementation of a <see cref="T:System.Runtime.Serialization.Formatter" /> for serialization. This class cannot be inherited.</summary>
	// Token: 0x020003EE RID: 1006
	[Token(Token = "0x20003EE")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public static class FormatterServices
	{
		// Token: 0x060020CA RID: 8394 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60020CA")]
		[Address(RVA = "0x664E80", Offset = "0x664280", VA = "0x10664E80")]
		static FormatterServices()
		{
		}

		// Token: 0x060020CB RID: 8395 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60020CB")]
		[Address(RVA = "0x663E70", Offset = "0x663270", VA = "0x10663E70")]
		private static MemberInfo[] GetSerializableMembers(RuntimeType type)
		{
			return null;
		}

		// Token: 0x060020CC RID: 8396 RVA: 0x00014118 File Offset: 0x00012318
		[Token(Token = "0x60020CC")]
		[Address(RVA = "0x663350", Offset = "0x662750", VA = "0x10663350")]
		private static bool CheckSerializable(RuntimeType type)
		{
			return default(bool);
		}

		// Token: 0x060020CD RID: 8397 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60020CD")]
		[Address(RVA = "0x664390", Offset = "0x663790", VA = "0x10664390")]
		private static MemberInfo[] InternalGetSerializableMembers(RuntimeType type)
		{
			return null;
		}

		// Token: 0x060020CE RID: 8398 RVA: 0x00014130 File Offset: 0x00012330
		[Token(Token = "0x60020CE")]
		[Address(RVA = "0x663BB0", Offset = "0x662FB0", VA = "0x10663BB0")]
		private static bool GetParentTypes(RuntimeType parentType, out RuntimeType[] parentTypes, out int parentTypeCount)
		{
			return default(bool);
		}

		/// <summary>Gets all the serializable members for a class of the specified <see cref="T:System.Type" /> and in the provided <see cref="T:System.Runtime.Serialization.StreamingContext" />.</summary>
		/// <param name="type">The type being serialized or cloned.</param>
		/// <param name="context">The context where the serialization occurs.</param>
		/// <returns>An array of type <see cref="T:System.Reflection.MemberInfo" /> of the non-transient, non-static members.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="type" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.Security.SecurityException">The caller does not have the required permission.</exception>
		// Token: 0x060020CF RID: 8399 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60020CF")]
		[Address(RVA = "0x664000", Offset = "0x663400", VA = "0x10664000")]
		public static MemberInfo[] GetSerializableMembers(Type type, StreamingContext context)
		{
			return null;
		}

		/// <summary>Creates a new instance of the specified object type.</summary>
		/// <param name="type">The type of object to create.</param>
		/// <returns>A zeroed object of the specified type.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="type" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.Security.SecurityException">The caller does not have the required permission.</exception>
		// Token: 0x060020D0 RID: 8400 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60020D0")]
		[Address(RVA = "0x664250", Offset = "0x663650", VA = "0x10664250")]
		public static object GetUninitializedObject(Type type)
		{
			return null;
		}

		// Token: 0x060020D1 RID: 8401 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60020D1")]
		[Address(RVA = "0x664F90", Offset = "0x664390", VA = "0x10664F90")]
		private static object nativeGetUninitializedObject(RuntimeType type)
		{
			return null;
		}

		// Token: 0x060020D2 RID: 8402 RVA: 0x00014148 File Offset: 0x00012348
		[Token(Token = "0x60020D2")]
		[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0")]
		private static bool GetEnableUnsafeTypeForwarders()
		{
			return default(bool);
		}

		// Token: 0x060020D3 RID: 8403 RVA: 0x00014160 File Offset: 0x00012360
		[Token(Token = "0x60020D3")]
		[Address(RVA = "0x664DC0", Offset = "0x6641C0", VA = "0x10664DC0")]
		internal static bool UnsafeTypeForwardersIsEnabled()
		{
			return default(bool);
		}

		// Token: 0x060020D4 RID: 8404 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60020D4")]
		[Address(RVA = "0x664C50", Offset = "0x664050", VA = "0x10664C50")]
		internal static void SerializationSetValue(MemberInfo fi, object target, object value)
		{
		}

		/// <summary>Populates the specified object with values for each field drawn from the data array of objects.</summary>
		/// <param name="obj">The object to populate.</param>
		/// <param name="members">An array of <see cref="T:System.Reflection.MemberInfo" /> that describes which fields and properties to populate.</param>
		/// <param name="data">An array of <see cref="T:System.Object" /> that specifies the values for each field and property to populate.</param>
		/// <returns>The newly populated object.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="obj" />, <paramref name="members" />, or <paramref name="data" /> parameter is <see langword="null" />.  
		///  An element of <paramref name="members" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The length of <paramref name="members" /> does not match the length of <paramref name="data" />.</exception>
		/// <exception cref="T:System.Runtime.Serialization.SerializationException">An element of <paramref name="members" /> is not an instance of <see cref="T:System.Reflection.FieldInfo" />.</exception>
		/// <exception cref="T:System.Security.SecurityException">The caller does not have the required permission.</exception>
		// Token: 0x060020D5 RID: 8405 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60020D5")]
		[Address(RVA = "0x6649F0", Offset = "0x663DF0", VA = "0x106649F0")]
		public static object PopulateObjectMembers(object obj, MemberInfo[] members, object[] data)
		{
			return null;
		}

		/// <summary>Extracts the data from the specified object and returns it as an array of objects.</summary>
		/// <param name="obj">The object to write to the formatter.</param>
		/// <param name="members">The members to extract from the object.</param>
		/// <returns>An array of <see cref="T:System.Object" /> that contains data stored in <paramref name="members" /> and associated with <paramref name="obj" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="obj" /> or <paramref name="members" /> parameter is <see langword="null" />.  
		///  An element of <paramref name="members" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Runtime.Serialization.SerializationException">An element of <paramref name="members" /> does not represent a field.</exception>
		// Token: 0x060020D6 RID: 8406 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60020D6")]
		[Address(RVA = "0x663920", Offset = "0x662D20", VA = "0x10663920")]
		public static object[] GetObjectData(object obj, MemberInfo[] members)
		{
			return null;
		}

		/// <summary>Looks up the <see cref="T:System.Type" /> of the specified object in the provided <see cref="T:System.Reflection.Assembly" />.</summary>
		/// <param name="assem">The assembly where you want to look up the object.</param>
		/// <param name="name">The name of the object.</param>
		/// <returns>The <see cref="T:System.Type" /> of the named object.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="assem" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.Security.SecurityException">The caller does not have the required permission.</exception>
		// Token: 0x060020D7 RID: 8407 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60020D7")]
		[Address(RVA = "0x6641C0", Offset = "0x6635C0", VA = "0x106641C0")]
		public static Type GetTypeFromAssembly(Assembly assem, string name)
		{
			return null;
		}

		// Token: 0x060020D8 RID: 8408 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60020D8")]
		[Address(RVA = "0x6649E0", Offset = "0x663DE0", VA = "0x106649E0")]
		internal static Assembly LoadAssemblyFromString(string assemblyName)
		{
			return null;
		}

		// Token: 0x060020D9 RID: 8409 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60020D9")]
		[Address(RVA = "0x664900", Offset = "0x663D00", VA = "0x10664900")]
		internal static Assembly LoadAssemblyFromStringNoThrow(string assemblyName)
		{
			return null;
		}

		// Token: 0x060020DA RID: 8410 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60020DA")]
		[Address(RVA = "0x663380", Offset = "0x662780", VA = "0x10663380")]
		internal static string GetClrAssemblyName(Type type, out bool hasTypeForwardedFrom)
		{
			return null;
		}

		// Token: 0x060020DB RID: 8411 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60020DB")]
		[Address(RVA = "0x663890", Offset = "0x662C90", VA = "0x10663890")]
		internal static string GetClrTypeFullName(Type type)
		{
			return null;
		}

		// Token: 0x060020DC RID: 8412 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60020DC")]
		[Address(RVA = "0x6634B0", Offset = "0x6628B0", VA = "0x106634B0")]
		private static string GetClrTypeFullNameForArray(Type type)
		{
			return null;
		}

		// Token: 0x060020DD RID: 8413 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60020DD")]
		[Address(RVA = "0x663660", Offset = "0x662A60", VA = "0x10663660")]
		private static string GetClrTypeFullNameForNonArrayTypes(Type type)
		{
			return null;
		}

		// Token: 0x04001284 RID: 4740
		[Token(Token = "0x4001284")]
		internal static ConcurrentDictionary<MemberHolder, MemberInfo[]> m_MemberInfoTable;

		// Token: 0x04001285 RID: 4741
		[Token(Token = "0x4001285")]
		private static bool unsafeTypeForwardersIsEnabled;

		// Token: 0x04001286 RID: 4742
		[Token(Token = "0x4001286")]
		private static bool unsafeTypeForwardersIsEnabledInitialized;

		// Token: 0x04001287 RID: 4743
		[Token(Token = "0x4001287")]
		private static readonly Type[] advancedTypes;

		// Token: 0x04001288 RID: 4744
		[Token(Token = "0x4001288")]
		private static Binder s_binder;

		// Token: 0x020003EF RID: 1007
		[Token(Token = "0x20003EF")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass9_0
		{
			// Token: 0x060020DE RID: 8414 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60020DE")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass9_0()
			{
			}

			// Token: 0x060020DF RID: 8415 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x60020DF")]
			[Address(RVA = "0x675070", Offset = "0x674470", VA = "0x10675070")]
			internal MemberInfo[] <GetSerializableMembers>b__0(MemberHolder _)
			{
				return null;
			}

			// Token: 0x04001289 RID: 4745
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4001289")]
			public Type type;
		}
	}
}
