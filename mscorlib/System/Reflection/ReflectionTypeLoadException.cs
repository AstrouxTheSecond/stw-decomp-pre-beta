using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Reflection
{
	/// <summary>The exception that is thrown by the <see cref="M:System.Reflection.Module.GetTypes" /> method if any of the classes in a module cannot be loaded. This class cannot be inherited.</summary>
	// Token: 0x02000228 RID: 552
	[Token(Token = "0x2000228")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public sealed class ReflectionTypeLoadException : SystemException, ISerializable
	{
		// Token: 0x06001328 RID: 4904 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001328")]
		[Address(RVA = "0x696240", Offset = "0x695640", VA = "0x10696240")]
		private ReflectionTypeLoadException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Reflection.ReflectionTypeLoadException" /> class with the given classes and their associated exceptions.</summary>
		/// <param name="classes">An array of type <see langword="Type" /> containing the classes that were defined in the module and loaded. This array can contain null reference (<see langword="Nothing" /> in Visual Basic) values.</param>
		/// <param name="exceptions">An array of type <see langword="Exception" /> containing the exceptions that were thrown by the class loader. The null reference (<see langword="Nothing" /> in Visual Basic) values in the <paramref name="classes" /> array line up with the exceptions in this <paramref name="exceptions" /> array.</param>
		// Token: 0x06001329 RID: 4905 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001329")]
		[Address(RVA = "0x696290", Offset = "0x695690", VA = "0x10696290")]
		public ReflectionTypeLoadException(Type[] classes, Exception[] exceptions)
		{
		}

		// Token: 0x0600132A RID: 4906 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600132A")]
		[Address(RVA = "0x6962C0", Offset = "0x6956C0", VA = "0x106962C0")]
		internal ReflectionTypeLoadException(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Provides an <see cref="T:System.Runtime.Serialization.ISerializable" /> implementation for serialized objects.</summary>
		/// <param name="info">The information and data needed to serialize or deserialize an object.</param>
		/// <param name="context">The context for the serialization.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <see langword="info" /> is <see langword="null" />.</exception>
		// Token: 0x0600132B RID: 4907 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600132B")]
		[Address(RVA = "0x696160", Offset = "0x695560", VA = "0x10696160", Slot = "10")]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x04000AB7 RID: 2743
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000AB7")]
		private Type[] _classes;

		// Token: 0x04000AB8 RID: 2744
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000AB8")]
		private Exception[] _exceptions;
	}
}
