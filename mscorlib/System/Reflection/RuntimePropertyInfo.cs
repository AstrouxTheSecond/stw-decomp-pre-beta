using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Reflection
{
	// Token: 0x02000253 RID: 595
	[Token(Token = "0x2000253")]
	internal abstract class RuntimePropertyInfo : PropertyInfo, ISerializable
	{
		// Token: 0x17000245 RID: 581
		// (get) Token: 0x060014AB RID: 5291 RVA: 0x0000F078 File Offset: 0x0000D278
		[Token(Token = "0x17000245")]
		internal BindingFlags BindingFlags
		{
			[Token(Token = "0x60014AB")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20")]
			get
			{
				return BindingFlags.Default;
			}
		}

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x060014AC RID: 5292 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000246")]
		public override Module Module
		{
			[Token(Token = "0x60014AC")]
			[Address(RVA = "0x69EA90", Offset = "0x69DE90", VA = "0x1069EA90", Slot = "16")]
			get
			{
				return null;
			}
		}

		// Token: 0x060014AD RID: 5293 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60014AD")]
		[Address(RVA = "0x69E8F0", Offset = "0x69DCF0", VA = "0x1069E8F0")]
		internal RuntimeType GetDeclaringTypeInternal()
		{
			return null;
		}

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x060014AE RID: 5294 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000247")]
		private RuntimeType ReflectedTypeInternal
		{
			[Token(Token = "0x60014AE")]
			[Address(RVA = "0x69EB50", Offset = "0x69DF50", VA = "0x1069EB50")]
			get
			{
				return null;
			}
		}

		// Token: 0x060014AF RID: 5295 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60014AF")]
		[Address(RVA = "0x69EA90", Offset = "0x69DE90", VA = "0x1069EA90")]
		internal RuntimeModule GetRuntimeModule()
		{
			return null;
		}

		// Token: 0x060014B0 RID: 5296 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60014B0")]
		[Address(RVA = "0x69EB30", Offset = "0x69DF30", VA = "0x1069EB30", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x060014B1 RID: 5297 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60014B1")]
		[Address(RVA = "0x69E7E0", Offset = "0x69DBE0", VA = "0x1069E7E0")]
		private string FormatNameAndSig(bool serialization)
		{
			return null;
		}

		// Token: 0x060014B2 RID: 5298 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60014B2")]
		[Address(RVA = "0x69E970", Offset = "0x69DD70", VA = "0x1069E970", Slot = "35")]
		public void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x060014B3 RID: 5299 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60014B3")]
		[Address(RVA = "0x69EB10", Offset = "0x69DF10", VA = "0x1069EB10")]
		internal string SerializationToString()
		{
			return null;
		}

		// Token: 0x060014B4 RID: 5300 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60014B4")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		protected RuntimePropertyInfo()
		{
		}
	}
}
