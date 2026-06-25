using System;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using Newtonsoft.Json.Serialization;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000050 RID: 80
	[Token(Token = "0x2000050")]
	[Attribute(Name = "NullableAttribute", RVA = "0x13BD0", Offset = "0x12FD0")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x13BD0", Offset = "0x12FD0")]
	internal class ExpressionReflectionDelegateFactory : ReflectionDelegateFactory
	{
		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000194 RID: 404 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700005A")]
		internal static ReflectionDelegateFactory Instance
		{
			[Token(Token = "0x6000194")]
			[Address(RVA = "0x43D330", Offset = "0x43C730", VA = "0x1043D330")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000195 RID: 405 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000195")]
		[Address(RVA = "0x43CE80", Offset = "0x43C280", VA = "0x1043CE80", Slot = "5")]
		public override ObjectConstructor<object> CreateParameterizedConstructor(MethodBase method)
		{
			return null;
		}

		// Token: 0x06000196 RID: 406 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000196")]
		[Address(RVA = "0xB80C90", Offset = "0xB80090", VA = "0x10B80C90", Slot = "4")]
		public override MethodCall<T, object> CreateMethodCall<T>(MethodBase method)
		{
			return null;
		}

		// Token: 0x06000197 RID: 407 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000197")]
		[Address(RVA = "0x43C770", Offset = "0x43BB70", VA = "0x1043C770")]
		private Expression BuildMethodCall(MethodBase method, Type type, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] ParameterExpression targetParameterExpression, ParameterExpression argsParameterExpression)
		{
			return null;
		}

		// Token: 0x06000198 RID: 408 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000198")]
		[Address(RVA = "0xEFC900", Offset = "0xEFBD00", VA = "0x10EFC900", Slot = "6")]
		public override Func<T> CreateDefaultConstructor<T>(Type type)
		{
			return null;
		}

		// Token: 0x06000199 RID: 409 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000199")]
		[Address(RVA = "0xEFCE40", Offset = "0xEFC240", VA = "0x10EFCE40", Slot = "7")]
		public override Func<T, object> CreateGet<T>(PropertyInfo propertyInfo)
		{
			return null;
		}

		// Token: 0x0600019A RID: 410 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600019A")]
		[Address(RVA = "0xEFCC20", Offset = "0xEFC020", VA = "0x10EFCC20", Slot = "8")]
		public override Func<T, object> CreateGet<T>(FieldInfo fieldInfo)
		{
			return null;
		}

		// Token: 0x0600019B RID: 411 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600019B")]
		[Address(RVA = "0xB80E80", Offset = "0xB80280", VA = "0x10B80E80", Slot = "9")]
		public override Action<T, object> CreateSet<T>(FieldInfo fieldInfo)
		{
			return null;
		}

		// Token: 0x0600019C RID: 412 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600019C")]
		[Address(RVA = "0xB81240", Offset = "0xB80640", VA = "0x10B81240", Slot = "10")]
		public override Action<T, object> CreateSet<T>(PropertyInfo propertyInfo)
		{
			return null;
		}

		// Token: 0x0600019D RID: 413 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600019D")]
		[Address(RVA = "0x43CFF0", Offset = "0x43C3F0", VA = "0x1043CFF0")]
		private Expression EnsureCastExpression(Expression expression, Type targetType, bool allowWidening = false)
		{
			return null;
		}

		// Token: 0x0600019E RID: 414 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600019E")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		public ExpressionReflectionDelegateFactory()
		{
		}

		// Token: 0x0600019F RID: 415 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600019F")]
		[Address(RVA = "0x43D2E0", Offset = "0x43C6E0", VA = "0x1043D2E0")]
		static ExpressionReflectionDelegateFactory()
		{
		}

		// Token: 0x0400016B RID: 363
		[Token(Token = "0x400016B")]
		private static readonly ExpressionReflectionDelegateFactory _instance;

		// Token: 0x02000051 RID: 81
		[Token(Token = "0x2000051")]
		[Attribute(Name = "NullableAttribute", RVA = "0x106E0", Offset = "0xFAE0")]
		private class ByRefParameter
		{
			// Token: 0x060001A0 RID: 416 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60001A0")]
			[Address(RVA = "0x358650", Offset = "0x357A50", VA = "0x10358650")]
			public ByRefParameter(Expression value, ParameterExpression variable, bool isOut)
			{
			}

			// Token: 0x0400016C RID: 364
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400016C")]
			public Expression Value;

			// Token: 0x0400016D RID: 365
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x400016D")]
			public ParameterExpression Variable;

			// Token: 0x0400016E RID: 366
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x400016E")]
			public bool IsOut;
		}

		// Token: 0x02000052 RID: 82
		[Token(Token = "0x2000052")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass7_0<T>
		{
			// Token: 0x060001A1 RID: 417 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60001A1")]
			[Address(RVA = "0x4BAF50", Offset = "0x4BA350", VA = "0x104BAF50")]
			public <>c__DisplayClass7_0()
			{
			}

			// Token: 0x060001A2 RID: 418 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x60001A2")]
			[Address(RVA = "0xE75260", Offset = "0xE74660", VA = "0x10E75260")]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x2A10", Offset = "0x1E10")]
			internal T <CreateDefaultConstructor>b__0()
			{
				return null;
			}

			// Token: 0x060001A3 RID: 419 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x60001A3")]
			[Address(RVA = "0xE75260", Offset = "0xE74660", VA = "0x10E75260")]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x2A10", Offset = "0x1E10")]
			internal T <CreateDefaultConstructor>b__1()
			{
				return null;
			}

			// Token: 0x0400016F RID: 367
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400016F")]
			[Attribute(Name = "NullableAttribute", RVA = "0x106E0", Offset = "0xFAE0")]
			public Type type;
		}
	}
}
