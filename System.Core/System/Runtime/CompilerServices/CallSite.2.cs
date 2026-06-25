using System;
using System.Linq.Expressions;
using System.Reflection;
using Cpp2IlInjected;

namespace System.Runtime.CompilerServices
{
	/// <summary>Dynamic site type.</summary>
	/// <typeparam name="T">The delegate type.</typeparam>
	// Token: 0x02000244 RID: 580
	[Token(Token = "0x2000244")]
	public class CallSite<T> : CallSite where T : class
	{
		/// <summary>The update delegate. Called when the dynamic site experiences cache miss.</summary>
		/// <returns>The update delegate.</returns>
		// Token: 0x17000245 RID: 581
		// (get) Token: 0x06000AE4 RID: 2788 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000245")]
		public T Update
		{
			[Token(Token = "0x6000AE4")]
			[Address(RVA = "0xB3FEA0", Offset = "0xB3F2A0", VA = "0x10B3FEA0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000AE5 RID: 2789 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000AE5")]
		[Address(RVA = "0xB3FE40", Offset = "0xB3F240", VA = "0x10B3FE40")]
		private CallSite(CallSiteBinder binder)
		{
		}

		// Token: 0x06000AE6 RID: 2790 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000AE6")]
		[Address(RVA = "0xB3FE80", Offset = "0xB3F280", VA = "0x10B3FE80")]
		private CallSite()
		{
		}

		// Token: 0x06000AE7 RID: 2791 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000AE7")]
		[Address(RVA = "0xB3FA80", Offset = "0xB3EE80", VA = "0x10B3FA80")]
		internal CallSite<T> CreateMatchMaker()
		{
			return null;
		}

		/// <summary>Creates an instance of the dynamic call site, initialized with the binder responsible for the runtime binding of the dynamic operations at this call site.</summary>
		/// <param name="binder">The binder responsible for the runtime binding of the dynamic operations at this call site.</param>
		/// <returns>The new instance of dynamic call site.</returns>
		// Token: 0x06000AE8 RID: 2792 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000AE8")]
		[Address(RVA = "0xB3FAD0", Offset = "0xB3EED0", VA = "0x10B3FAD0")]
		public static CallSite<T> Create(CallSiteBinder binder)
		{
			return null;
		}

		// Token: 0x06000AE9 RID: 2793 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000AE9")]
		[Address(RVA = "0xB3FC30", Offset = "0xB3F030", VA = "0x10B3FC30")]
		private T GetUpdateDelegate()
		{
			return null;
		}

		// Token: 0x06000AEA RID: 2794 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000AEA")]
		[Address(RVA = "0xB3FC80", Offset = "0xB3F080", VA = "0x10B3FC80")]
		private T GetUpdateDelegate(ref T addr)
		{
			return null;
		}

		// Token: 0x06000AEB RID: 2795 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000AEB")]
		[Address(RVA = "0xB3E4F0", Offset = "0xB3D8F0", VA = "0x10B3E4F0")]
		internal void AddRule(T newRule)
		{
		}

		// Token: 0x06000AEC RID: 2796 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000AEC")]
		[Address(RVA = "0xB3FD90", Offset = "0xB3F190", VA = "0x10B3FD90")]
		internal void MoveRule(int i)
		{
		}

		// Token: 0x06000AED RID: 2797 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000AED")]
		[Address(RVA = "0xB3FCC0", Offset = "0xB3F0C0", VA = "0x10B3FCC0")]
		internal T MakeUpdateDelegate()
		{
			return null;
		}

		// Token: 0x06000AEE RID: 2798 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000AEE")]
		[Address(RVA = "0xB3E980", Offset = "0xB3DD80", VA = "0x10B3E980")]
		private T CreateCustomUpdateDelegate(MethodInfo invoke)
		{
			return null;
		}

		// Token: 0x06000AEF RID: 2799 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000AEF")]
		[Address(RVA = "0xB3E670", Offset = "0xB3DA70", VA = "0x10B3E670")]
		private T CreateCustomNoMatchDelegate(MethodInfo invoke)
		{
			return null;
		}

		// Token: 0x06000AF0 RID: 2800 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000AF0")]
		[Address(RVA = "0xB3E5E0", Offset = "0xB3D9E0", VA = "0x10B3E5E0")]
		private static Expression Convert(Expression arg, Type type)
		{
			return null;
		}

		/// <summary>The Level 0 cache - a delegate specialized based on the site history.</summary>
		// Token: 0x040003F0 RID: 1008
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40003F0")]
		public T Target;

		// Token: 0x040003F1 RID: 1009
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40003F1")]
		internal T[] Rules;

		// Token: 0x040003F2 RID: 1010
		[Token(Token = "0x40003F2")]
		private static T s_cachedUpdate;

		// Token: 0x040003F3 RID: 1011
		[Token(Token = "0x40003F3")]
		private static T s_cachedNoMatch;

		// Token: 0x02000245 RID: 581
		[Token(Token = "0x2000245")]
		[CompilerGenerated]
		[Serializable]
		private sealed class <>c
		{
			// Token: 0x06000AF1 RID: 2801 RVA: 0x00002053 File Offset: 0x00000253
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x6000AF1")]
			[Address(RVA = "0x880D00", Offset = "0x880100", VA = "0x10880D00")]
			static <>c()
			{
			}

			// Token: 0x06000AF2 RID: 2802 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000AF2")]
			[Address(RVA = "0x4BAF50", Offset = "0x4BA350", VA = "0x104BAF50")]
			public <>c()
			{
			}

			// Token: 0x06000AF3 RID: 2803 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000AF3")]
			[Address(RVA = "0xB4C4C0", Offset = "0xB4B8C0", VA = "0x10B4C4C0")]
			internal ParameterExpression <CreateCustomUpdateDelegate>b__17_0(ParameterInfo p)
			{
				return null;
			}

			// Token: 0x06000AF4 RID: 2804 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000AF4")]
			[Address(RVA = "0xB4C550", Offset = "0xB4B950", VA = "0x10B4C550")]
			internal Expression <CreateCustomUpdateDelegate>b__17_1(ParameterExpression p)
			{
				return null;
			}

			// Token: 0x06000AF5 RID: 2805 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000AF5")]
			[Address(RVA = "0xB4C430", Offset = "0xB4B830", VA = "0x10B4C430")]
			internal ParameterExpression <CreateCustomNoMatchDelegate>b__18_0(ParameterInfo p)
			{
				return null;
			}

			// Token: 0x040003F4 RID: 1012
			[Token(Token = "0x40003F4")]
			public static readonly CallSite<T>.<>c <>9;

			// Token: 0x040003F5 RID: 1013
			[Token(Token = "0x40003F5")]
			public static Converter<ParameterInfo, ParameterExpression> <>9__17_0;

			// Token: 0x040003F6 RID: 1014
			[Token(Token = "0x40003F6")]
			public static Converter<ParameterExpression, Expression> <>9__17_1;

			// Token: 0x040003F7 RID: 1015
			[Token(Token = "0x40003F7")]
			public static Converter<ParameterInfo, ParameterExpression> <>9__18_0;
		}
	}
}
