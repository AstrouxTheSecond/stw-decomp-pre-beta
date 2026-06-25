using System;
using System.Collections.ObjectModel;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Dynamic
{
	/// <summary>The dynamic call site binder that participates in the <see cref="T:System.Dynamic.DynamicMetaObject" /> binding protocol.</summary>
	// Token: 0x02000255 RID: 597
	[Token(Token = "0x2000255")]
	public abstract class DynamicMetaObjectBinder : CallSiteBinder
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Dynamic.DynamicMetaObjectBinder" /> class.</summary>
		// Token: 0x06000B52 RID: 2898 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B52")]
		[Address(RVA = "0x453AE0", Offset = "0x452EE0", VA = "0x10453AE0")]
		protected DynamicMetaObjectBinder()
		{
		}

		/// <summary>The result type of the operation.</summary>
		/// <returns>The <see cref="T:System.Type" /> object representing the result type of the operation.</returns>
		// Token: 0x17000258 RID: 600
		// (get) Token: 0x06000B53 RID: 2899 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000258")]
		public virtual Type ReturnType
		{
			[Token(Token = "0x6000B53")]
			[Address(RVA = "0x453B30", Offset = "0x452F30", VA = "0x10453B30", Slot = "6")]
			get
			{
				return null;
			}
		}

		/// <summary>Performs the runtime binding of the dynamic operation on a set of arguments.</summary>
		/// <param name="args">An array of arguments to the dynamic operation.</param>
		/// <param name="parameters">The array of <see cref="T:System.Linq.Expressions.ParameterExpression" /> instances that represent the parameters of the call site in the binding process.</param>
		/// <param name="returnLabel">A LabelTarget used to return the result of the dynamic binding.</param>
		/// <returns>An Expression that performs tests on the dynamic operation arguments, and performs the dynamic operation if the tests are valid. If the tests fail on subsequent occurrences of the dynamic operation, Bind will be called again to produce a new <see cref="T:System.Linq.Expressions.Expression" /> for the new argument types.</returns>
		// Token: 0x06000B54 RID: 2900 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B54")]
		[Address(RVA = "0x453180", Offset = "0x452580", VA = "0x10453180", Slot = "4")]
		public sealed override Expression Bind(object[] args, ReadOnlyCollection<ParameterExpression> parameters, LabelTarget returnLabel)
		{
			return null;
		}

		// Token: 0x06000B55 RID: 2901 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B55")]
		[Address(RVA = "0x453990", Offset = "0x452D90", VA = "0x10453990")]
		private static DynamicMetaObject[] CreateArgumentMetaObjects(object[] args, ReadOnlyCollection<ParameterExpression> parameters)
		{
			return null;
		}

		/// <summary>When overridden in the derived class, performs the binding of the dynamic operation.</summary>
		/// <param name="target">The target of the dynamic operation.</param>
		/// <param name="args">An array of arguments of the dynamic operation.</param>
		/// <returns>The <see cref="T:System.Dynamic.DynamicMetaObject" /> representing the result of the binding.</returns>
		// Token: 0x06000B56 RID: 2902
		[Token(Token = "0x6000B56")]
		[Address(Slot = "7")]
		public abstract DynamicMetaObject Bind(DynamicMetaObject target, DynamicMetaObject[] args);

		// Token: 0x17000259 RID: 601
		// (get) Token: 0x06000B57 RID: 2903 RVA: 0x000060D8 File Offset: 0x000042D8
		[Token(Token = "0x17000259")]
		internal virtual bool IsStandardBinder
		{
			[Token(Token = "0x6000B57")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "8")]
			get
			{
				return default(bool);
			}
		}
	}
}
