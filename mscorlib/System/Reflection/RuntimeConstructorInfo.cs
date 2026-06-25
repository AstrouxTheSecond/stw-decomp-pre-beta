using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Reflection
{
	// Token: 0x0200024B RID: 587
	[Token(Token = "0x200024B")]
	internal abstract class RuntimeConstructorInfo : ConstructorInfo, ISerializable
	{
		// Token: 0x17000236 RID: 566
		// (get) Token: 0x06001476 RID: 5238 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000236")]
		public override Module Module
		{
			[Token(Token = "0x6001476")]
			[Address(RVA = "0x69DA10", Offset = "0x69CE10", VA = "0x1069DA10", Slot = "16")]
			get
			{
				return null;
			}
		}

		// Token: 0x06001477 RID: 5239 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001477")]
		[Address(RVA = "0x69DA10", Offset = "0x69CE10", VA = "0x1069DA10")]
		internal RuntimeModule GetRuntimeModule()
		{
			return null;
		}

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x06001478 RID: 5240 RVA: 0x0000EF28 File Offset: 0x0000D128
		[Token(Token = "0x17000237")]
		internal BindingFlags BindingFlags
		{
			[Token(Token = "0x6001478")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20")]
			get
			{
				return BindingFlags.Default;
			}
		}

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x06001479 RID: 5241 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000238")]
		private RuntimeType ReflectedTypeInternal
		{
			[Token(Token = "0x6001479")]
			[Address(RVA = "0x69DC00", Offset = "0x69D000", VA = "0x1069DC00")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600147A RID: 5242 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600147A")]
		[Address(RVA = "0x69D8E0", Offset = "0x69CCE0", VA = "0x1069D8E0", Slot = "42")]
		public void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x0600147B RID: 5243 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600147B")]
		[Address(RVA = "0x69DB90", Offset = "0x69CF90", VA = "0x1069DB90")]
		internal string SerializationToString()
		{
			return null;
		}

		// Token: 0x0600147C RID: 5244 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600147C")]
		[Address(RVA = "0x69DAA0", Offset = "0x69CEA0", VA = "0x1069DAA0")]
		internal void SerializationInvoke(object target, SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x0600147D RID: 5245 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600147D")]
		[Address(RVA = "0x69DBB0", Offset = "0x69CFB0", VA = "0x1069DBB0")]
		protected RuntimeConstructorInfo()
		{
		}
	}
}
