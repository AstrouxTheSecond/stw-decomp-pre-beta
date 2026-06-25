using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace System.Runtime.Serialization
{
	/// <summary>Stores all the data needed to serialize or deserialize an object. This class cannot be inherited.</summary>
	// Token: 0x0200040E RID: 1038
	[Token(Token = "0x200040E")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public sealed class SerializationInfo
	{
		/// <summary>Creates a new instance of the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> class.</summary>
		/// <param name="type">The <see cref="T:System.Type" /> of the object to serialize.</param>
		/// <param name="converter">The <see cref="T:System.Runtime.Serialization.IFormatterConverter" /> used during deserialization.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="type" /> or <paramref name="converter" /> is <see langword="null" />.</exception>
		// Token: 0x06002188 RID: 8584 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002188")]
		[Address(RVA = "0x35C6B0", Offset = "0x35BAB0", VA = "0x1035C6B0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public SerializationInfo(Type type, IFormatterConverter converter)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> class.</summary>
		/// <param name="type">The <see cref="T:System.Type" /> of the object to serialize.</param>
		/// <param name="converter">The <see cref="T:System.Runtime.Serialization.IFormatterConverter" /> used during deserialization.</param>
		/// <param name="requireSameTokenInPartialTrust">Indicates whether the object requires same token in partial trust.</param>
		// Token: 0x06002189 RID: 8585 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002189")]
		[Address(RVA = "0x35C6D0", Offset = "0x35BAD0", VA = "0x1035C6D0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public SerializationInfo(Type type, IFormatterConverter converter, bool requireSameTokenInPartialTrust)
		{
		}

		/// <summary>Gets or sets the full name of the <see cref="T:System.Type" /> to serialize.</summary>
		/// <returns>The full name of the type to serialize.</returns>
		/// <exception cref="T:System.ArgumentNullException">The value this property is set to is <see langword="null" />.</exception>
		// Token: 0x17000497 RID: 1175
		// (get) Token: 0x0600218A RID: 8586 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000497")]
		public string FullTypeName
		{
			[Token(Token = "0x600218A")]
			[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the assembly name of the type to serialize during serialization only.</summary>
		/// <returns>The full name of the assembly of the type to serialize.</returns>
		/// <exception cref="T:System.ArgumentNullException">The value the property is set to is <see langword="null" />.</exception>
		// Token: 0x17000498 RID: 1176
		// (get) Token: 0x0600218B RID: 8587 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000498")]
		public string AssemblyName
		{
			[Token(Token = "0x600218B")]
			[Address(RVA = "0x1A90D0", Offset = "0x1A84D0", VA = "0x101A90D0")]
			get
			{
				return null;
			}
		}

		/// <summary>Sets the <see cref="T:System.Type" /> of the object to serialize.</summary>
		/// <param name="type">The <see cref="T:System.Type" /> of the object to serialize.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="type" /> parameter is <see langword="null" />.</exception>
		// Token: 0x0600218C RID: 8588 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600218C")]
		[Address(RVA = "0x35C400", Offset = "0x35B800", VA = "0x1035C400")]
		public void SetType(Type type)
		{
		}

		// Token: 0x0600218D RID: 8589 RVA: 0x000144F0 File Offset: 0x000126F0
		[Token(Token = "0x600218D")]
		[Address(RVA = "0x35B580", Offset = "0x35A980", VA = "0x1035B580")]
		private static bool Compare(byte[] a, byte[] b)
		{
			return default(bool);
		}

		// Token: 0x0600218E RID: 8590 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600218E")]
		[Address(RVA = "0x35B5F0", Offset = "0x35A9F0", VA = "0x1035B5F0")]
		internal static void DemandForUnsafeAssemblyNameAssignments(string originalAssemblyName, string newAssemblyName)
		{
		}

		// Token: 0x0600218F RID: 8591 RVA: 0x00014508 File Offset: 0x00012708
		[Token(Token = "0x600218F")]
		[Address(RVA = "0x35C2C0", Offset = "0x35B6C0", VA = "0x1035C2C0")]
		internal static bool IsAssemblyNameAssignmentSafe(string originalAssemblyName, string newAssemblyName)
		{
			return default(bool);
		}

		/// <summary>Gets the number of members that have been added to the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> store.</summary>
		/// <returns>The number of members that have been added to the current <see cref="T:System.Runtime.Serialization.SerializationInfo" />.</returns>
		// Token: 0x17000499 RID: 1177
		// (get) Token: 0x06002190 RID: 8592 RVA: 0x00014520 File Offset: 0x00012720
		[Token(Token = "0x17000499")]
		public int MemberCount
		{
			[Token(Token = "0x6002190")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			get
			{
				return 0;
			}
		}

		/// <summary>Returns the type of the object to be serialized.</summary>
		/// <returns>The type of the object being serialized.</returns>
		// Token: 0x1700049A RID: 1178
		// (get) Token: 0x06002191 RID: 8593 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700049A")]
		public Type ObjectType
		{
			[Token(Token = "0x6002191")]
			[Address(RVA = "0x1F0220", Offset = "0x1EF620", VA = "0x101F0220")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets whether the full type name has been explicitly set.</summary>
		/// <returns>
		///   <see langword="true" /> if the full type name has been explicitly set; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700049B RID: 1179
		// (get) Token: 0x06002192 RID: 8594 RVA: 0x00014538 File Offset: 0x00012738
		[Token(Token = "0x1700049B")]
		public bool IsFullTypeNameSetExplicit
		{
			[Token(Token = "0x6002192")]
			[Address(RVA = "0x2AFDC0", Offset = "0x2AF1C0", VA = "0x102AFDC0")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets whether the assembly name has been explicitly set.</summary>
		/// <returns>
		///   <see langword="true" /> if the assembly name has been explicitly set; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700049C RID: 1180
		// (get) Token: 0x06002193 RID: 8595 RVA: 0x00014550 File Offset: 0x00012750
		[Token(Token = "0x1700049C")]
		public bool IsAssemblyNameSetExplicit
		{
			[Token(Token = "0x6002193")]
			[Address(RVA = "0x2CC040", Offset = "0x2CB440", VA = "0x102CC040")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Returns a <see cref="T:System.Runtime.Serialization.SerializationInfoEnumerator" /> used to iterate through the name-value pairs in the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> store.</summary>
		/// <returns>A <see cref="T:System.Runtime.Serialization.SerializationInfoEnumerator" /> for parsing the name-value pairs contained in the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> store.</returns>
		// Token: 0x06002194 RID: 8596 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002194")]
		[Address(RVA = "0x35BAF0", Offset = "0x35AEF0", VA = "0x1035BAF0")]
		public SerializationInfoEnumerator GetEnumerator()
		{
			return null;
		}

		// Token: 0x06002195 RID: 8597 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002195")]
		[Address(RVA = "0x35B600", Offset = "0x35AA00", VA = "0x1035B600")]
		private void ExpandArrays()
		{
		}

		/// <summary>Adds a value into the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> store, where <paramref name="value" /> is associated with <paramref name="name" /> and is serialized as being of <see cref="T:System.Type" /><paramref name="type" />.</summary>
		/// <param name="name">The name to associate with the value, so it can be deserialized later.</param>
		/// <param name="value">The value to be serialized. Any children of this object will automatically be serialized.</param>
		/// <param name="type">The <see cref="T:System.Type" /> to associate with the current object. This parameter must always be the type of the object itself or of one of its base classes.</param>
		/// <exception cref="T:System.ArgumentNullException">If <paramref name="name" /> or <paramref name="type" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Runtime.Serialization.SerializationException">A value has already been associated with <paramref name="name" />.</exception>
		// Token: 0x06002196 RID: 8598 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002196")]
		[Address(RVA = "0x35B400", Offset = "0x35A800", VA = "0x1035B400")]
		public void AddValue(string name, object value, Type type)
		{
		}

		/// <summary>Adds the specified object into the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> store, where it is associated with a specified name.</summary>
		/// <param name="name">The name to associate with the value, so it can be deserialized later.</param>
		/// <param name="value">The value to be serialized. Any children of this object will automatically be serialized.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="name" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Runtime.Serialization.SerializationException">A value has already been associated with <paramref name="name" />.</exception>
		// Token: 0x06002197 RID: 8599 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002197")]
		[Address(RVA = "0x35B1D0", Offset = "0x35A5D0", VA = "0x1035B1D0")]
		public void AddValue(string name, object value)
		{
		}

		/// <summary>Adds a Boolean value into the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> store.</summary>
		/// <param name="name">The name to associate with the value, so it can be deserialized later.</param>
		/// <param name="value">The Boolean value to serialize.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="name" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.Runtime.Serialization.SerializationException">A value has already been associated with <paramref name="name" />.</exception>
		// Token: 0x06002198 RID: 8600 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002198")]
		[Address(RVA = "0x35AC10", Offset = "0x35A010", VA = "0x1035AC10")]
		public void AddValue(string name, bool value)
		{
		}

		/// <summary>Adds a Unicode character value into the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> store.</summary>
		/// <param name="name">The name to associate with the value, so it can be deserialized later.</param>
		/// <param name="value">The character value to serialize.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="name" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.Runtime.Serialization.SerializationException">A value has already been associated with <paramref name="name" />.</exception>
		// Token: 0x06002199 RID: 8601 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002199")]
		[Address(RVA = "0x35B490", Offset = "0x35A890", VA = "0x1035B490")]
		public void AddValue(string name, char value)
		{
		}

		/// <summary>Adds an 8-bit unsigned integer value into the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> store.</summary>
		/// <param name="name">The name to associate with the value, so it can be deserialized later.</param>
		/// <param name="value">The byte value to serialize.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="name" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.Runtime.Serialization.SerializationException">A value has already been associated with <paramref name="name" />.</exception>
		// Token: 0x0600219A RID: 8602 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600219A")]
		[Address(RVA = "0x35AD00", Offset = "0x35A100", VA = "0x1035AD00")]
		public void AddValue(string name, byte value)
		{
		}

		/// <summary>Adds a 16-bit signed integer value into the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> store.</summary>
		/// <param name="name">The name to associate with the value, so it can be deserialized later.</param>
		/// <param name="value">The <see langword="Int16" /> value to serialize.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="name" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.Runtime.Serialization.SerializationException">A value has already been associated with <paramref name="name" />.</exception>
		// Token: 0x0600219B RID: 8603 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600219B")]
		[Address(RVA = "0x35ADF0", Offset = "0x35A1F0", VA = "0x1035ADF0")]
		public void AddValue(string name, short value)
		{
		}

		/// <summary>Adds a 32-bit signed integer value into the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> store.</summary>
		/// <param name="name">The name to associate with the value, so it can be deserialized later.</param>
		/// <param name="value">The <see langword="Int32" /> value to serialize.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="name" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.Runtime.Serialization.SerializationException">A value has already been associated with <paramref name="name" />.</exception>
		// Token: 0x0600219C RID: 8604 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600219C")]
		[Address(RVA = "0x35AEE0", Offset = "0x35A2E0", VA = "0x1035AEE0")]
		public void AddValue(string name, int value)
		{
		}

		/// <summary>Adds a 64-bit signed integer value into the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> store.</summary>
		/// <param name="name">The name to associate with the value, so it can be deserialized later.</param>
		/// <param name="value">The Int64 value to serialize.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="name" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.Runtime.Serialization.SerializationException">A value has already been associated with <paramref name="name" />.</exception>
		// Token: 0x0600219D RID: 8605 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600219D")]
		[Address(RVA = "0x35B300", Offset = "0x35A700", VA = "0x1035B300")]
		public void AddValue(string name, long value)
		{
		}

		/// <summary>Adds a 64-bit unsigned integer value into the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> store.</summary>
		/// <param name="name">The name to associate with the value, so it can be deserialized later.</param>
		/// <param name="value">The <see langword="UInt64" /> value to serialize.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="name" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.Runtime.Serialization.SerializationException">A value has already been associated with <paramref name="name" />.</exception>
		// Token: 0x0600219E RID: 8606 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600219E")]
		[Address(RVA = "0x35AFD0", Offset = "0x35A3D0", VA = "0x1035AFD0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public void AddValue(string name, ulong value)
		{
		}

		/// <summary>Adds a single-precision floating-point value into the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> store.</summary>
		/// <param name="name">The name to associate with the value, so it can be deserialized later.</param>
		/// <param name="value">The single value to serialize.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="name" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.Runtime.Serialization.SerializationException">A value has already been associated with <paramref name="name" />.</exception>
		// Token: 0x0600219F RID: 8607 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600219F")]
		[Address(RVA = "0x35AB10", Offset = "0x359F10", VA = "0x1035AB10")]
		public void AddValue(string name, float value)
		{
		}

		/// <summary>Adds a <see cref="T:System.DateTime" /> value into the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> store.</summary>
		/// <param name="name">The name to associate with the value, so it can be deserialized later.</param>
		/// <param name="value">The <see cref="T:System.DateTime" /> value to serialize.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="name" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.Runtime.Serialization.SerializationException">A value has already been associated with <paramref name="name" />.</exception>
		// Token: 0x060021A0 RID: 8608 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60021A0")]
		[Address(RVA = "0x35B0D0", Offset = "0x35A4D0", VA = "0x1035B0D0")]
		public void AddValue(string name, DateTime value)
		{
		}

		// Token: 0x060021A1 RID: 8609 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60021A1")]
		[Address(RVA = "0x35A8B0", Offset = "0x359CB0", VA = "0x1035A8B0")]
		internal void AddValueInternal(string name, object value, Type type)
		{
		}

		// Token: 0x060021A2 RID: 8610 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60021A2")]
		[Address(RVA = "0x35C560", Offset = "0x35B960", VA = "0x1035C560")]
		internal void UpdateValue(string name, object value, Type type)
		{
		}

		// Token: 0x060021A3 RID: 8611 RVA: 0x00014568 File Offset: 0x00012768
		[Token(Token = "0x60021A3")]
		[Address(RVA = "0x35B6B0", Offset = "0x35AAB0", VA = "0x1035B6B0")]
		private int FindElement(string name)
		{
			return 0;
		}

		// Token: 0x060021A4 RID: 8612 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60021A4")]
		[Address(RVA = "0x35B990", Offset = "0x35AD90", VA = "0x1035B990")]
		private object GetElement(string name, out Type foundType)
		{
			return null;
		}

		// Token: 0x060021A5 RID: 8613 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60021A5")]
		[Address(RVA = "0x35B8A0", Offset = "0x35ACA0", VA = "0x1035B8A0")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
		private object GetElementNoThrow(string name, out Type foundType)
		{
			return null;
		}

		/// <summary>Retrieves a value from the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> store.</summary>
		/// <param name="name">The name associated with the value to retrieve.</param>
		/// <param name="type">The <see cref="T:System.Type" /> of the value to retrieve. If the stored value cannot be converted to this type, the system will throw a <see cref="T:System.InvalidCastException" />.</param>
		/// <returns>The object of the specified <see cref="T:System.Type" /> associated with <paramref name="name" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="name" /> or <paramref name="type" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidCastException">The value associated with <paramref name="name" /> cannot be converted to <paramref name="type" />.</exception>
		/// <exception cref="T:System.Runtime.Serialization.SerializationException">An element with the specified name is not found in the current instance.</exception>
		// Token: 0x060021A6 RID: 8614 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60021A6")]
		[Address(RVA = "0x35C170", Offset = "0x35B570", VA = "0x1035C170")]
		public object GetValue(string name, Type type)
		{
			return null;
		}

		// Token: 0x060021A7 RID: 8615 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60021A7")]
		[Address(RVA = "0x35C000", Offset = "0x35B400", VA = "0x1035C000")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
		internal object GetValueNoThrow(string name, Type type)
		{
			return null;
		}

		/// <summary>Retrieves a Boolean value from the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> store.</summary>
		/// <param name="name">The name associated with the value to retrieve.</param>
		/// <returns>The Boolean value associated with <paramref name="name" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="name" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidCastException">The value associated with <paramref name="name" /> cannot be converted to a Boolean value.</exception>
		/// <exception cref="T:System.Runtime.Serialization.SerializationException">An element with the specified name is not found in the current instance.</exception>
		// Token: 0x060021A8 RID: 8616 RVA: 0x00014580 File Offset: 0x00012780
		[Token(Token = "0x60021A8")]
		[Address(RVA = "0x35B750", Offset = "0x35AB50", VA = "0x1035B750")]
		public bool GetBoolean(string name)
		{
			return default(bool);
		}

		/// <summary>Retrieves a 32-bit signed integer value from the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> store.</summary>
		/// <param name="name">The name of the value to retrieve.</param>
		/// <returns>The 32-bit signed integer associated with <paramref name="name" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="name" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidCastException">The value associated with <paramref name="name" /> cannot be converted to a 32-bit signed integer.</exception>
		/// <exception cref="T:System.Runtime.Serialization.SerializationException">An element with the specified name is not found in the current instance.</exception>
		// Token: 0x060021A9 RID: 8617 RVA: 0x00014598 File Offset: 0x00012798
		[Token(Token = "0x60021A9")]
		[Address(RVA = "0x35BB70", Offset = "0x35AF70", VA = "0x1035BB70")]
		public int GetInt32(string name)
		{
			return 0;
		}

		/// <summary>Retrieves a 64-bit signed integer value from the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> store.</summary>
		/// <param name="name">The name associated with the value to retrieve.</param>
		/// <returns>The 64-bit signed integer associated with <paramref name="name" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="name" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidCastException">The value associated with <paramref name="name" /> cannot be converted to a 64-bit signed integer.</exception>
		/// <exception cref="T:System.Runtime.Serialization.SerializationException">An element with the specified name is not found in the current instance.</exception>
		// Token: 0x060021AA RID: 8618 RVA: 0x000145B0 File Offset: 0x000127B0
		[Token(Token = "0x60021AA")]
		[Address(RVA = "0x35BC40", Offset = "0x35B040", VA = "0x1035BC40")]
		public long GetInt64(string name)
		{
			return 0L;
		}

		/// <summary>Retrieves a single-precision floating-point value from the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> store.</summary>
		/// <param name="name">The name of the value to retrieve.</param>
		/// <returns>The single-precision floating-point value associated with <paramref name="name" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="name" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidCastException">The value associated with <paramref name="name" /> cannot be converted to a single-precision floating-point value.</exception>
		/// <exception cref="T:System.Runtime.Serialization.SerializationException">An element with the specified name is not found in the current instance.</exception>
		// Token: 0x060021AB RID: 8619 RVA: 0x000145C8 File Offset: 0x000127C8
		[Token(Token = "0x60021AB")]
		[Address(RVA = "0x35BD80", Offset = "0x35B180", VA = "0x1035BD80")]
		public float GetSingle(string name)
		{
			return 0f;
		}

		/// <summary>Retrieves a <see cref="T:System.String" /> value from the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> store.</summary>
		/// <param name="name">The name associated with the value to retrieve.</param>
		/// <returns>The <see cref="T:System.String" /> associated with <paramref name="name" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="name" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidCastException">The value associated with <paramref name="name" /> cannot be converted to a <see cref="T:System.String" />.</exception>
		/// <exception cref="T:System.Runtime.Serialization.SerializationException">An element with the specified name is not found in the current instance.</exception>
		// Token: 0x060021AC RID: 8620 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60021AC")]
		[Address(RVA = "0x35BEB0", Offset = "0x35B2B0", VA = "0x1035BEB0")]
		public string GetString(string name)
		{
			return null;
		}

		// Token: 0x040012C8 RID: 4808
		[Token(Token = "0x40012C8")]
		private const int defaultSize = 4;

		// Token: 0x040012C9 RID: 4809
		[Token(Token = "0x40012C9")]
		private const string s_mscorlibAssemblySimpleName = "mscorlib";

		// Token: 0x040012CA RID: 4810
		[Token(Token = "0x40012CA")]
		private const string s_mscorlibFileName = "mscorlib.dll";

		// Token: 0x040012CB RID: 4811
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40012CB")]
		internal string[] m_members;

		// Token: 0x040012CC RID: 4812
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40012CC")]
		internal object[] m_data;

		// Token: 0x040012CD RID: 4813
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40012CD")]
		internal Type[] m_types;

		// Token: 0x040012CE RID: 4814
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40012CE")]
		private Dictionary<string, int> m_nameToIndex;

		// Token: 0x040012CF RID: 4815
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40012CF")]
		internal int m_currMember;

		// Token: 0x040012D0 RID: 4816
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40012D0")]
		internal IFormatterConverter m_converter;

		// Token: 0x040012D1 RID: 4817
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40012D1")]
		private string m_fullTypeName;

		// Token: 0x040012D2 RID: 4818
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40012D2")]
		private string m_assemName;

		// Token: 0x040012D3 RID: 4819
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40012D3")]
		private Type objectType;

		// Token: 0x040012D4 RID: 4820
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40012D4")]
		private bool isFullTypeNameSetExplicit;

		// Token: 0x040012D5 RID: 4821
		[FieldOffset(Offset = "0x2D")]
		[Token(Token = "0x40012D5")]
		private bool isAssemblyNameSetExplicit;

		// Token: 0x040012D6 RID: 4822
		[FieldOffset(Offset = "0x2E")]
		[Token(Token = "0x40012D6")]
		private bool requireSameTokenInPartialTrust;
	}
}
