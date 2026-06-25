using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Reflection
{
	// Token: 0x02000245 RID: 581
	[Token(Token = "0x2000245")]
	internal abstract class RuntimeFieldInfo : FieldInfo, ISerializable
	{
		// Token: 0x1700021F RID: 543
		// (get) Token: 0x0600141C RID: 5148 RVA: 0x0000ED18 File Offset: 0x0000CF18
		[Token(Token = "0x1700021F")]
		internal BindingFlags BindingFlags
		{
			[Token(Token = "0x600141C")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20")]
			get
			{
				return BindingFlags.Default;
			}
		}

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x0600141D RID: 5149 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000220")]
		public override Module Module
		{
			[Token(Token = "0x600141D")]
			[Address(RVA = "0x69E080", Offset = "0x69D480", VA = "0x1069E080", Slot = "16")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600141E RID: 5150 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600141E")]
		[Address(RVA = "0x69DEF0", Offset = "0x69D2F0", VA = "0x1069DEF0")]
		internal RuntimeType GetDeclaringTypeInternal()
		{
			return null;
		}

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x0600141F RID: 5151 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000221")]
		private RuntimeType ReflectedTypeInternal
		{
			[Token(Token = "0x600141F")]
			[Address(RVA = "0x69E100", Offset = "0x69D500", VA = "0x1069E100")]
			get
			{
				return null;
			}
		}

		// Token: 0x06001420 RID: 5152 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001420")]
		[Address(RVA = "0x69E080", Offset = "0x69D480", VA = "0x1069E080")]
		internal RuntimeModule GetRuntimeModule()
		{
			return null;
		}

		// Token: 0x06001421 RID: 5153 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001421")]
		[Address(RVA = "0x69DF70", Offset = "0x69D370", VA = "0x1069DF70", Slot = "32")]
		public void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x06001422 RID: 5154 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001422")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		protected RuntimeFieldInfo()
		{
		}
	}
}
