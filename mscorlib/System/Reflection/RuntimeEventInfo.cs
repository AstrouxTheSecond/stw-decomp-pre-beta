using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Reflection
{
	// Token: 0x02000243 RID: 579
	[Token(Token = "0x2000243")]
	internal abstract class RuntimeEventInfo : EventInfo, ISerializable
	{
		// Token: 0x17000219 RID: 537
		// (get) Token: 0x06001409 RID: 5129 RVA: 0x0000ECE8 File Offset: 0x0000CEE8
		[Token(Token = "0x17000219")]
		internal BindingFlags BindingFlags
		{
			[Token(Token = "0x6001409")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20")]
			get
			{
				return BindingFlags.Default;
			}
		}

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x0600140A RID: 5130 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700021A")]
		public override Module Module
		{
			[Token(Token = "0x600140A")]
			[Address(RVA = "0x69DDF0", Offset = "0x69D1F0", VA = "0x1069DDF0", Slot = "16")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600140B RID: 5131 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600140B")]
		[Address(RVA = "0x69DC80", Offset = "0x69D080", VA = "0x1069DC80")]
		internal RuntimeType GetDeclaringTypeInternal()
		{
			return null;
		}

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x0600140C RID: 5132 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700021B")]
		private RuntimeType ReflectedTypeInternal
		{
			[Token(Token = "0x600140C")]
			[Address(RVA = "0x69DE70", Offset = "0x69D270", VA = "0x1069DE70")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600140D RID: 5133 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600140D")]
		[Address(RVA = "0x69DDF0", Offset = "0x69D1F0", VA = "0x1069DDF0")]
		internal RuntimeModule GetRuntimeModule()
		{
			return null;
		}

		// Token: 0x0600140E RID: 5134 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600140E")]
		[Address(RVA = "0x69DD00", Offset = "0x69D100", VA = "0x1069DD00", Slot = "21")]
		public void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x0600140F RID: 5135 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600140F")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		protected RuntimeEventInfo()
		{
		}
	}
}
