using System;
using System.Dynamic.Utils;
using System.Reflection;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x02000196 RID: 406
	[Token(Token = "0x2000196")]
	internal class LightLambda
	{
		// Token: 0x060008D9 RID: 2265 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008D9")]
		[Address(RVA = "0xA0FCE0", Offset = "0xA0F0E0", VA = "0x10A0FCE0")]
		internal void RunVoid0()
		{
		}

		// Token: 0x060008DA RID: 2266 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008DA")]
		[Address(RVA = "0xA10260", Offset = "0xA0F660", VA = "0x10A10260")]
		internal LightLambda(LightDelegateCreator delegateCreator, IStrongBox[] closure)
		{
		}

		// Token: 0x060008DB RID: 2267 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008DB")]
		[Address(RVA = "0xA0F2D0", Offset = "0xA0E6D0", VA = "0x10A0F2D0")]
		private static Func<LightLambda, Delegate> GetRunDelegateCtor(Type delegateType)
		{
			return null;
		}

		// Token: 0x060008DC RID: 2268 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008DC")]
		[Address(RVA = "0xA0F530", Offset = "0xA0E930", VA = "0x10A0F530")]
		private static Func<LightLambda, Delegate> MakeRunDelegateCtor(Type delegateType)
		{
			return null;
		}

		// Token: 0x060008DD RID: 2269 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008DD")]
		[Address(RVA = "0xA0EC00", Offset = "0xA0E000", VA = "0x10A0EC00")]
		private Delegate CreateCustomDelegate(Type delegateType)
		{
			return null;
		}

		// Token: 0x060008DE RID: 2270 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008DE")]
		[Address(RVA = "0xA0F460", Offset = "0xA0E860", VA = "0x10A0F460")]
		internal Delegate MakeDelegate(Type delegateType)
		{
			return null;
		}

		// Token: 0x060008DF RID: 2271 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008DF")]
		[Address(RVA = "0xA0F4E0", Offset = "0xA0E8E0", VA = "0x10A0F4E0")]
		private InterpretedFrame MakeFrame()
		{
			return null;
		}

		// Token: 0x060008E0 RID: 2272 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008E0")]
		[Address(RVA = "0x5D13F0", Offset = "0x5D07F0", VA = "0x105D13F0")]
		internal void RunVoidRef2<T0, T1>(ref T0 arg0, ref T1 arg1)
		{
		}

		// Token: 0x060008E1 RID: 2273 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008E1")]
		[Address(RVA = "0xA10000", Offset = "0xA0F400", VA = "0x10A10000")]
		public object Run(params object[] arguments)
		{
			return null;
		}

		// Token: 0x060008E2 RID: 2274 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008E2")]
		[Address(RVA = "0xA0FE00", Offset = "0xA0F200", VA = "0x10A0FE00")]
		public object RunVoid(params object[] arguments)
		{
			return null;
		}

		// Token: 0x060008E3 RID: 2275 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60008E3")]
		[Address(RVA = "0xA10210", Offset = "0xA0F610", VA = "0x10A10210")]
		static LightLambda()
		{
		}

		// Token: 0x04000340 RID: 832
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000340")]
		private readonly IStrongBox[] _closure;

		// Token: 0x04000341 RID: 833
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000341")]
		private readonly Interpreter _interpreter;

		// Token: 0x04000342 RID: 834
		[Token(Token = "0x4000342")]
		private static readonly CacheDict<Type, Func<LightLambda, Delegate>> _runCache;

		// Token: 0x04000343 RID: 835
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000343")]
		private readonly LightDelegateCreator _delegateCreator;

		// Token: 0x02000197 RID: 407
		[Token(Token = "0x2000197")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass74_0
		{
			// Token: 0x060008E4 RID: 2276 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60008E4")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass74_0()
			{
			}

			// Token: 0x060008E5 RID: 2277 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60008E5")]
			[Address(RVA = "0xA1E4D0", Offset = "0xA1D8D0", VA = "0x10A1E4D0")]
			internal Delegate <MakeRunDelegateCtor>b__0(LightLambda lambda)
			{
				return null;
			}

			// Token: 0x04000344 RID: 836
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000344")]
			public MethodInfo targetMethod;

			// Token: 0x04000345 RID: 837
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000345")]
			public Type delegateType;
		}
	}
}
