using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	/// <summary>Describes the node types for the nodes of an expression tree.</summary>
	// Token: 0x02000079 RID: 121
	[Token(Token = "0x2000079")]
	public enum ExpressionType
	{
		/// <summary>An addition operation, such as a + b, without overflow checking, for numeric operands.</summary>
		// Token: 0x040000E8 RID: 232
		[Token(Token = "0x40000E8")]
		Add,
		/// <summary>An addition operation, such as (a + b), with overflow checking, for numeric operands.</summary>
		// Token: 0x040000E9 RID: 233
		[Token(Token = "0x40000E9")]
		AddChecked,
		/// <summary>A bitwise or logical <see langword="AND" /> operation, such as (a &amp; b) in C# and (a And b) in Visual Basic.</summary>
		// Token: 0x040000EA RID: 234
		[Token(Token = "0x40000EA")]
		And,
		/// <summary>A conditional <see langword="AND" /> operation that evaluates the second operand only if the first operand evaluates to <see langword="true" />. It corresponds to (a &amp;&amp; b) in C# and (a AndAlso b) in Visual Basic.</summary>
		// Token: 0x040000EB RID: 235
		[Token(Token = "0x40000EB")]
		AndAlso,
		/// <summary>An operation that obtains the length of a one-dimensional array, such as array.Length.</summary>
		// Token: 0x040000EC RID: 236
		[Token(Token = "0x40000EC")]
		ArrayLength,
		/// <summary>An indexing operation in a one-dimensional array, such as array[index] in C# or array(index) in Visual Basic.</summary>
		// Token: 0x040000ED RID: 237
		[Token(Token = "0x40000ED")]
		ArrayIndex,
		/// <summary>A method call, such as in the obj.sampleMethod() expression.</summary>
		// Token: 0x040000EE RID: 238
		[Token(Token = "0x40000EE")]
		Call,
		/// <summary>A node that represents a null coalescing operation, such as (a ?? b) in C# or If(a, b) in Visual Basic.</summary>
		// Token: 0x040000EF RID: 239
		[Token(Token = "0x40000EF")]
		Coalesce,
		/// <summary>A conditional operation, such as a &gt; b ? a : b in C# or If(a &gt; b, a, b) in Visual Basic.</summary>
		// Token: 0x040000F0 RID: 240
		[Token(Token = "0x40000F0")]
		Conditional,
		/// <summary>A constant value.</summary>
		// Token: 0x040000F1 RID: 241
		[Token(Token = "0x40000F1")]
		Constant,
		/// <summary>A cast or conversion operation, such as (SampleType)obj in C#or CType(obj, SampleType) in Visual Basic. For a numeric conversion, if the converted value is too large for the destination type, no exception is thrown.</summary>
		// Token: 0x040000F2 RID: 242
		[Token(Token = "0x40000F2")]
		Convert,
		/// <summary>A cast or conversion operation, such as (SampleType)obj in C#or CType(obj, SampleType) in Visual Basic. For a numeric conversion, if the converted value does not fit the destination type, an exception is thrown.</summary>
		// Token: 0x040000F3 RID: 243
		[Token(Token = "0x40000F3")]
		ConvertChecked,
		/// <summary>A division operation, such as (a / b), for numeric operands.</summary>
		// Token: 0x040000F4 RID: 244
		[Token(Token = "0x40000F4")]
		Divide,
		/// <summary>A node that represents an equality comparison, such as (a == b) in C# or (a = b) in Visual Basic.</summary>
		// Token: 0x040000F5 RID: 245
		[Token(Token = "0x40000F5")]
		Equal,
		/// <summary>A bitwise or logical <see langword="XOR" /> operation, such as (a ^ b) in C# or (a Xor b) in Visual Basic.</summary>
		// Token: 0x040000F6 RID: 246
		[Token(Token = "0x40000F6")]
		ExclusiveOr,
		/// <summary>A "greater than" comparison, such as (a &gt; b).</summary>
		// Token: 0x040000F7 RID: 247
		[Token(Token = "0x40000F7")]
		GreaterThan,
		/// <summary>A "greater than or equal to" comparison, such as (a &gt;= b).</summary>
		// Token: 0x040000F8 RID: 248
		[Token(Token = "0x40000F8")]
		GreaterThanOrEqual,
		/// <summary>An operation that invokes a delegate or lambda expression, such as sampleDelegate.Invoke().</summary>
		// Token: 0x040000F9 RID: 249
		[Token(Token = "0x40000F9")]
		Invoke,
		/// <summary>A lambda expression, such as a =&gt; a + a in C# or Function(a) a + a in Visual Basic.</summary>
		// Token: 0x040000FA RID: 250
		[Token(Token = "0x40000FA")]
		Lambda,
		/// <summary>A bitwise left-shift operation, such as (a &lt;&lt; b).</summary>
		// Token: 0x040000FB RID: 251
		[Token(Token = "0x40000FB")]
		LeftShift,
		/// <summary>A "less than" comparison, such as (a &lt; b).</summary>
		// Token: 0x040000FC RID: 252
		[Token(Token = "0x40000FC")]
		LessThan,
		/// <summary>A "less than or equal to" comparison, such as (a &lt;= b).</summary>
		// Token: 0x040000FD RID: 253
		[Token(Token = "0x40000FD")]
		LessThanOrEqual,
		/// <summary>An operation that creates a new <see cref="T:System.Collections.IEnumerable" /> object and initializes it from a list of elements, such as new List&lt;SampleType&gt;(){ a, b, c } in C# or Dim sampleList = { a, b, c } in Visual Basic.</summary>
		// Token: 0x040000FE RID: 254
		[Token(Token = "0x40000FE")]
		ListInit,
		/// <summary>An operation that reads from a field or property, such as obj.SampleProperty.</summary>
		// Token: 0x040000FF RID: 255
		[Token(Token = "0x40000FF")]
		MemberAccess,
		/// <summary>An operation that creates a new object and initializes one or more of its members, such as new Point { X = 1, Y = 2 } in C# or New Point With {.X = 1, .Y = 2} in Visual Basic.</summary>
		// Token: 0x04000100 RID: 256
		[Token(Token = "0x4000100")]
		MemberInit,
		/// <summary>An arithmetic remainder operation, such as (a % b) in C# or (a Mod b) in Visual Basic.</summary>
		// Token: 0x04000101 RID: 257
		[Token(Token = "0x4000101")]
		Modulo,
		/// <summary>A multiplication operation, such as (a * b), without overflow checking, for numeric operands.</summary>
		// Token: 0x04000102 RID: 258
		[Token(Token = "0x4000102")]
		Multiply,
		/// <summary>An multiplication operation, such as (a * b), that has overflow checking, for numeric operands.</summary>
		// Token: 0x04000103 RID: 259
		[Token(Token = "0x4000103")]
		MultiplyChecked,
		/// <summary>An arithmetic negation operation, such as (-a). The object a should not be modified in place.</summary>
		// Token: 0x04000104 RID: 260
		[Token(Token = "0x4000104")]
		Negate,
		/// <summary>A unary plus operation, such as (+a). The result of a predefined unary plus operation is the value of the operand, but user-defined implementations might have unusual results.</summary>
		// Token: 0x04000105 RID: 261
		[Token(Token = "0x4000105")]
		UnaryPlus,
		/// <summary>An arithmetic negation operation, such as (-a), that has overflow checking. The object a should not be modified in place.</summary>
		// Token: 0x04000106 RID: 262
		[Token(Token = "0x4000106")]
		NegateChecked,
		/// <summary>An operation that calls a constructor to create a new object, such as new SampleType().</summary>
		// Token: 0x04000107 RID: 263
		[Token(Token = "0x4000107")]
		New,
		/// <summary>An operation that creates a new one-dimensional array and initializes it from a list of elements, such as new SampleType[]{a, b, c} in C# or New SampleType(){a, b, c} in Visual Basic.</summary>
		// Token: 0x04000108 RID: 264
		[Token(Token = "0x4000108")]
		NewArrayInit,
		/// <summary>An operation that creates a new array, in which the bounds for each dimension are specified, such as new SampleType[dim1, dim2] in C# or New SampleType(dim1, dim2) in Visual Basic.</summary>
		// Token: 0x04000109 RID: 265
		[Token(Token = "0x4000109")]
		NewArrayBounds,
		/// <summary>A bitwise complement or logical negation operation. In C#, it is equivalent to (~a) for integral types and to (!a) for Boolean values. In Visual Basic, it is equivalent to (Not a). The object a should not be modified in place.</summary>
		// Token: 0x0400010A RID: 266
		[Token(Token = "0x400010A")]
		Not,
		/// <summary>An inequality comparison, such as (a != b) in C# or (a &lt;&gt; b) in Visual Basic.</summary>
		// Token: 0x0400010B RID: 267
		[Token(Token = "0x400010B")]
		NotEqual,
		/// <summary>A bitwise or logical <see langword="OR" /> operation, such as (a | b) in C# or (a Or b) in Visual Basic.</summary>
		// Token: 0x0400010C RID: 268
		[Token(Token = "0x400010C")]
		Or,
		/// <summary>A short-circuiting conditional <see langword="OR" /> operation, such as (a || b) in C# or (a OrElse b) in Visual Basic.</summary>
		// Token: 0x0400010D RID: 269
		[Token(Token = "0x400010D")]
		OrElse,
		/// <summary>A reference to a parameter or variable that is defined in the context of the expression. For more information, see <see cref="T:System.Linq.Expressions.ParameterExpression" />.</summary>
		// Token: 0x0400010E RID: 270
		[Token(Token = "0x400010E")]
		Parameter,
		/// <summary>A mathematical operation that raises a number to a power, such as (a ^ b) in Visual Basic.</summary>
		// Token: 0x0400010F RID: 271
		[Token(Token = "0x400010F")]
		Power,
		/// <summary>An expression that has a constant value of type <see cref="T:System.Linq.Expressions.Expression" />. A <see cref="F:System.Linq.Expressions.ExpressionType.Quote" /> node can contain references to parameters that are defined in the context of the expression it represents.</summary>
		// Token: 0x04000110 RID: 272
		[Token(Token = "0x4000110")]
		Quote,
		/// <summary>A bitwise right-shift operation, such as (a &gt;&gt; b).</summary>
		// Token: 0x04000111 RID: 273
		[Token(Token = "0x4000111")]
		RightShift,
		/// <summary>A subtraction operation, such as (a - b), without overflow checking, for numeric operands.</summary>
		// Token: 0x04000112 RID: 274
		[Token(Token = "0x4000112")]
		Subtract,
		/// <summary>An arithmetic subtraction operation, such as (a - b), that has overflow checking, for numeric operands.</summary>
		// Token: 0x04000113 RID: 275
		[Token(Token = "0x4000113")]
		SubtractChecked,
		/// <summary>An explicit reference or boxing conversion in which <see langword="null" /> is supplied if the conversion fails, such as (obj as SampleType) in C# or TryCast(obj, SampleType) in Visual Basic.</summary>
		// Token: 0x04000114 RID: 276
		[Token(Token = "0x4000114")]
		TypeAs,
		/// <summary>A type test, such as obj is SampleType in C# or TypeOf obj is SampleType in Visual Basic.</summary>
		// Token: 0x04000115 RID: 277
		[Token(Token = "0x4000115")]
		TypeIs,
		/// <summary>An assignment operation, such as (a = b).</summary>
		// Token: 0x04000116 RID: 278
		[Token(Token = "0x4000116")]
		Assign,
		/// <summary>A block of expressions.</summary>
		// Token: 0x04000117 RID: 279
		[Token(Token = "0x4000117")]
		Block,
		/// <summary>Debugging information.</summary>
		// Token: 0x04000118 RID: 280
		[Token(Token = "0x4000118")]
		DebugInfo,
		/// <summary>A unary decrement operation, such as (a - 1) in C# and Visual Basic. The object a should not be modified in place.</summary>
		// Token: 0x04000119 RID: 281
		[Token(Token = "0x4000119")]
		Decrement,
		/// <summary>A dynamic operation.</summary>
		// Token: 0x0400011A RID: 282
		[Token(Token = "0x400011A")]
		Dynamic,
		/// <summary>A default value.</summary>
		// Token: 0x0400011B RID: 283
		[Token(Token = "0x400011B")]
		Default,
		/// <summary>An extension expression.</summary>
		// Token: 0x0400011C RID: 284
		[Token(Token = "0x400011C")]
		Extension,
		/// <summary>A "go to" expression, such as goto Label in C# or GoTo Label in Visual Basic.</summary>
		// Token: 0x0400011D RID: 285
		[Token(Token = "0x400011D")]
		Goto,
		/// <summary>A unary increment operation, such as (a + 1) in C# and Visual Basic. The object a should not be modified in place.</summary>
		// Token: 0x0400011E RID: 286
		[Token(Token = "0x400011E")]
		Increment,
		/// <summary>An index operation or an operation that accesses a property that takes arguments. </summary>
		// Token: 0x0400011F RID: 287
		[Token(Token = "0x400011F")]
		Index,
		/// <summary>A label.</summary>
		// Token: 0x04000120 RID: 288
		[Token(Token = "0x4000120")]
		Label,
		/// <summary>A list of run-time variables. For more information, see <see cref="T:System.Linq.Expressions.RuntimeVariablesExpression" />.</summary>
		// Token: 0x04000121 RID: 289
		[Token(Token = "0x4000121")]
		RuntimeVariables,
		/// <summary>A loop, such as for or while.</summary>
		// Token: 0x04000122 RID: 290
		[Token(Token = "0x4000122")]
		Loop,
		/// <summary>A switch operation, such as <see langword="switch" /> in C# or <see langword="Select Case" /> in Visual Basic.</summary>
		// Token: 0x04000123 RID: 291
		[Token(Token = "0x4000123")]
		Switch,
		/// <summary>An operation that throws an exception, such as throw new Exception().</summary>
		// Token: 0x04000124 RID: 292
		[Token(Token = "0x4000124")]
		Throw,
		/// <summary>A <see langword="try-catch" /> expression.</summary>
		// Token: 0x04000125 RID: 293
		[Token(Token = "0x4000125")]
		Try,
		/// <summary>An unbox value type operation, such as <see langword="unbox" /> and <see langword="unbox.any" /> instructions in MSIL. </summary>
		// Token: 0x04000126 RID: 294
		[Token(Token = "0x4000126")]
		Unbox,
		/// <summary>An addition compound assignment operation, such as (a += b), without overflow checking, for numeric operands.</summary>
		// Token: 0x04000127 RID: 295
		[Token(Token = "0x4000127")]
		AddAssign,
		/// <summary>A bitwise or logical <see langword="AND" /> compound assignment operation, such as (a &amp;= b) in C#.</summary>
		// Token: 0x04000128 RID: 296
		[Token(Token = "0x4000128")]
		AndAssign,
		/// <summary>An division compound assignment operation, such as (a /= b), for numeric operands.</summary>
		// Token: 0x04000129 RID: 297
		[Token(Token = "0x4000129")]
		DivideAssign,
		/// <summary>A bitwise or logical <see langword="XOR" /> compound assignment operation, such as (a ^= b) in C#.</summary>
		// Token: 0x0400012A RID: 298
		[Token(Token = "0x400012A")]
		ExclusiveOrAssign,
		/// <summary>A bitwise left-shift compound assignment, such as (a &lt;&lt;= b).</summary>
		// Token: 0x0400012B RID: 299
		[Token(Token = "0x400012B")]
		LeftShiftAssign,
		/// <summary>An arithmetic remainder compound assignment operation, such as (a %= b) in C#.</summary>
		// Token: 0x0400012C RID: 300
		[Token(Token = "0x400012C")]
		ModuloAssign,
		/// <summary>A multiplication compound assignment operation, such as (a *= b), without overflow checking, for numeric operands.</summary>
		// Token: 0x0400012D RID: 301
		[Token(Token = "0x400012D")]
		MultiplyAssign,
		/// <summary>A bitwise or logical <see langword="OR" /> compound assignment, such as (a |= b) in C#.</summary>
		// Token: 0x0400012E RID: 302
		[Token(Token = "0x400012E")]
		OrAssign,
		/// <summary>A compound assignment operation that raises a number to a power, such as (a ^= b) in Visual Basic.</summary>
		// Token: 0x0400012F RID: 303
		[Token(Token = "0x400012F")]
		PowerAssign,
		/// <summary>A bitwise right-shift compound assignment operation, such as (a &gt;&gt;= b).</summary>
		// Token: 0x04000130 RID: 304
		[Token(Token = "0x4000130")]
		RightShiftAssign,
		/// <summary>A subtraction compound assignment operation, such as (a -= b), without overflow checking, for numeric operands.</summary>
		// Token: 0x04000131 RID: 305
		[Token(Token = "0x4000131")]
		SubtractAssign,
		/// <summary>An addition compound assignment operation, such as (a += b), with overflow checking, for numeric operands.</summary>
		// Token: 0x04000132 RID: 306
		[Token(Token = "0x4000132")]
		AddAssignChecked,
		/// <summary>A multiplication compound assignment operation, such as (a *= b), that has overflow checking, for numeric operands.</summary>
		// Token: 0x04000133 RID: 307
		[Token(Token = "0x4000133")]
		MultiplyAssignChecked,
		/// <summary>A subtraction compound assignment operation, such as (a -= b), that has overflow checking, for numeric operands.</summary>
		// Token: 0x04000134 RID: 308
		[Token(Token = "0x4000134")]
		SubtractAssignChecked,
		/// <summary>A unary prefix increment, such as (++a). The object a should be modified in place.</summary>
		// Token: 0x04000135 RID: 309
		[Token(Token = "0x4000135")]
		PreIncrementAssign,
		/// <summary>A unary prefix decrement, such as (--a). The object a should be modified in place.</summary>
		// Token: 0x04000136 RID: 310
		[Token(Token = "0x4000136")]
		PreDecrementAssign,
		/// <summary>A unary postfix increment, such as (a++). The object a should be modified in place.</summary>
		// Token: 0x04000137 RID: 311
		[Token(Token = "0x4000137")]
		PostIncrementAssign,
		/// <summary>A unary postfix decrement, such as (a--). The object a should be modified in place.</summary>
		// Token: 0x04000138 RID: 312
		[Token(Token = "0x4000138")]
		PostDecrementAssign,
		/// <summary>An exact type test.</summary>
		// Token: 0x04000139 RID: 313
		[Token(Token = "0x4000139")]
		TypeEqual,
		/// <summary>A ones complement operation, such as (~a) in C#.</summary>
		// Token: 0x0400013A RID: 314
		[Token(Token = "0x400013A")]
		OnesComplement,
		/// <summary>A <see langword="true" /> condition value.</summary>
		// Token: 0x0400013B RID: 315
		[Token(Token = "0x400013B")]
		IsTrue,
		/// <summary>A <see langword="false" /> condition value.</summary>
		// Token: 0x0400013C RID: 316
		[Token(Token = "0x400013C")]
		IsFalse
	}
}
