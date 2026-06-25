using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Reflection;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x0200018C RID: 396
	[Token(Token = "0x200018C")]
	internal sealed class LightCompiler
	{
		// Token: 0x0600085B RID: 2139 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600085B")]
		[Address(RVA = "0x6E8B50", Offset = "0x6E7F50", VA = "0x106E8B50")]
		public LightCompiler()
		{
		}

		// Token: 0x0600085C RID: 2140 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600085C")]
		[Address(RVA = "0x6E8C90", Offset = "0x6E8090", VA = "0x106E8C90")]
		private LightCompiler(LightCompiler parent)
		{
		}

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x0600085D RID: 2141 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001CA")]
		public InstructionList Instructions
		{
			[Token(Token = "0x600085D")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600085E RID: 2142 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600085E")]
		[Address(RVA = "0x6E5840", Offset = "0x6E4C40", VA = "0x106E5840")]
		public LightDelegateCreator CompileTop(LambdaExpression node)
		{
			return null;
		}

		// Token: 0x0600085F RID: 2143 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600085F")]
		[Address(RVA = "0x6E8120", Offset = "0x6E7520", VA = "0x106E8120")]
		private Interpreter MakeInterpreter(string lambdaName)
		{
			return null;
		}

		// Token: 0x06000860 RID: 2144 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000860")]
		[Address(RVA = "0x6DE890", Offset = "0x6DDC90", VA = "0x106DE890")]
		private void CompileConstantExpression(Expression expr)
		{
		}

		// Token: 0x06000861 RID: 2145 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000861")]
		[Address(RVA = "0x6DF670", Offset = "0x6DEA70", VA = "0x106DF670")]
		private void CompileDefaultExpression(Expression expr)
		{
		}

		// Token: 0x06000862 RID: 2146 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000862")]
		[Address(RVA = "0x6DF5A0", Offset = "0x6DE9A0", VA = "0x106DF5A0")]
		private void CompileDefaultExpression(Type type)
		{
		}

		// Token: 0x06000863 RID: 2147 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000863")]
		[Address(RVA = "0x6E7D50", Offset = "0x6E7150", VA = "0x106E7D50")]
		private LocalVariable EnsureAvailableForClosure(ParameterExpression expr)
		{
			return null;
		}

		// Token: 0x06000864 RID: 2148 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000864")]
		[Address(RVA = "0x6E85A0", Offset = "0x6E79A0", VA = "0x106E85A0")]
		private LocalVariable ResolveLocal(ParameterExpression variable)
		{
			return null;
		}

		// Token: 0x06000865 RID: 2149 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000865")]
		[Address(RVA = "0x6DF860", Offset = "0x6DEC60", VA = "0x106DF860")]
		private void CompileGetVariable(ParameterExpression variable)
		{
		}

		// Token: 0x06000866 RID: 2150 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000866")]
		[Address(RVA = "0x6E7890", Offset = "0x6E6C90", VA = "0x106E7890")]
		private void EmitCopyValueType(Type valueType)
		{
		}

		// Token: 0x06000867 RID: 2151 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000867")]
		[Address(RVA = "0x6E8010", Offset = "0x6E7410", VA = "0x106E8010")]
		private void LoadLocalNoValueTypeCopy(ParameterExpression variable)
		{
		}

		// Token: 0x06000868 RID: 2152 RVA: 0x00004A88 File Offset: 0x00002C88
		[Token(Token = "0x6000868")]
		[Address(RVA = "0x6E8450", Offset = "0x6E7850", VA = "0x106E8450")]
		private bool MaybeMutableValueType(Type type)
		{
			return default(bool);
		}

		// Token: 0x06000869 RID: 2153 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000869")]
		[Address(RVA = "0x6DF7D0", Offset = "0x6DEBD0", VA = "0x106DF7D0")]
		private void CompileGetBoxedVariable(ParameterExpression variable)
		{
		}

		// Token: 0x0600086A RID: 2154 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600086A")]
		[Address(RVA = "0x6E4810", Offset = "0x6E3C10", VA = "0x106E4810")]
		private void CompileSetVariable(ParameterExpression variable, bool isVoid)
		{
		}

		// Token: 0x0600086B RID: 2155 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600086B")]
		[Address(RVA = "0x6E4260", Offset = "0x6E3660", VA = "0x106E4260")]
		private void CompileParameterExpression(Expression expr)
		{
		}

		// Token: 0x0600086C RID: 2156 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600086C")]
		[Address(RVA = "0x6DD9D0", Offset = "0x6DCDD0", VA = "0x106DD9D0")]
		private void CompileBlockExpression(Expression expr, bool asVoid)
		{
		}

		// Token: 0x0600086D RID: 2157 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600086D")]
		[Address(RVA = "0x6DDB60", Offset = "0x6DCF60", VA = "0x106DDB60")]
		private LocalDefinition[] CompileBlockStart(BlockExpression node)
		{
			return null;
		}

		// Token: 0x0600086E RID: 2158 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600086E")]
		[Address(RVA = "0x6DD920", Offset = "0x6DCD20", VA = "0x106DD920")]
		private void CompileBlockEnd(LocalDefinition[] locals)
		{
		}

		// Token: 0x0600086F RID: 2159 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600086F")]
		[Address(RVA = "0x6DFF10", Offset = "0x6DF310", VA = "0x106DFF10")]
		private void CompileIndexExpression(Expression expr)
		{
		}

		// Token: 0x06000870 RID: 2160 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000870")]
		[Address(RVA = "0x6E7940", Offset = "0x6E6D40", VA = "0x106E7940")]
		private void EmitIndexGet(IndexExpression index)
		{
		}

		// Token: 0x06000871 RID: 2161 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000871")]
		[Address(RVA = "0x6DFBC0", Offset = "0x6DEFC0", VA = "0x106DFBC0")]
		private void CompileIndexAssignment(BinaryExpression node, bool asVoid)
		{
		}

		// Token: 0x06000872 RID: 2162 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000872")]
		[Address(RVA = "0x6E18C0", Offset = "0x6E0CC0", VA = "0x106E18C0")]
		private void CompileMemberAssignment(BinaryExpression node, bool asVoid)
		{
		}

		// Token: 0x06000873 RID: 2163 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000873")]
		[Address(RVA = "0x6E1960", Offset = "0x6E0D60", VA = "0x106E1960")]
		private void CompileMemberAssignment(bool asVoid, MemberInfo refMember, Expression value, bool forBinding)
		{
		}

		// Token: 0x06000874 RID: 2164 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000874")]
		[Address(RVA = "0x6E7640", Offset = "0x6E6A40", VA = "0x106E7640")]
		private void CompileVariableAssignment(BinaryExpression node, bool asVoid)
		{
		}

		// Token: 0x06000875 RID: 2165 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000875")]
		[Address(RVA = "0x6DC350", Offset = "0x6DB750", VA = "0x106DC350")]
		private void CompileAssignBinaryExpression(Expression expr, bool asVoid)
		{
		}

		// Token: 0x06000876 RID: 2166 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000876")]
		[Address(RVA = "0x6DC8A0", Offset = "0x6DBCA0", VA = "0x106DC8A0")]
		private void CompileBinaryExpression(Expression expr)
		{
		}

		// Token: 0x06000877 RID: 2167 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000877")]
		[Address(RVA = "0x6DF760", Offset = "0x6DEB60", VA = "0x106DF760")]
		private void CompileEqual(Expression left, Expression right, bool liftedToNull)
		{
		}

		// Token: 0x06000878 RID: 2168 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000878")]
		[Address(RVA = "0x6E4110", Offset = "0x6E3510", VA = "0x106E4110")]
		private void CompileNotEqual(Expression left, Expression right, bool liftedToNull)
		{
		}

		// Token: 0x06000879 RID: 2169 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000879")]
		[Address(RVA = "0x6DE460", Offset = "0x6DD860", VA = "0x106DE460")]
		private void CompileComparison(BinaryExpression node)
		{
		}

		// Token: 0x0600087A RID: 2170 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600087A")]
		[Address(RVA = "0x6DBD00", Offset = "0x6DB100", VA = "0x106DBD00")]
		private void CompileArithmetic(ExpressionType nodeType, Expression left, Expression right)
		{
		}

		// Token: 0x0600087B RID: 2171 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600087B")]
		[Address(RVA = "0x6DEEC0", Offset = "0x6DE2C0", VA = "0x106DEEC0")]
		private void CompileConvertUnaryExpression(Expression expr)
		{
		}

		// Token: 0x0600087C RID: 2172 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600087C")]
		[Address(RVA = "0x6DE920", Offset = "0x6DDD20", VA = "0x106DE920")]
		private void CompileConvertToType(Type typeFrom, Type typeTo, bool isChecked, bool isLiftedToNull)
		{
		}

		// Token: 0x0600087D RID: 2173 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600087D")]
		[Address(RVA = "0x6E4180", Offset = "0x6E3580", VA = "0x106E4180")]
		private void CompileNotExpression(UnaryExpression node)
		{
		}

		// Token: 0x0600087E RID: 2174 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600087E")]
		[Address(RVA = "0x6E6DD0", Offset = "0x6E61D0", VA = "0x106E6DD0")]
		private void CompileUnaryExpression(Expression expr)
		{
		}

		// Token: 0x0600087F RID: 2175 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600087F")]
		[Address(RVA = "0x6E7C50", Offset = "0x6E7050", VA = "0x106E7C50")]
		private void EmitUnaryMethodCall(UnaryExpression node)
		{
		}

		// Token: 0x06000880 RID: 2176 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000880")]
		[Address(RVA = "0x6E7A40", Offset = "0x6E6E40", VA = "0x106E7A40")]
		private void EmitUnaryBoolCheck(UnaryExpression node)
		{
		}

		// Token: 0x06000881 RID: 2177 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000881")]
		[Address(RVA = "0x6DBC80", Offset = "0x6DB080", VA = "0x106DBC80")]
		private void CompileAndAlsoBinaryExpression(Expression expr)
		{
		}

		// Token: 0x06000882 RID: 2178 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000882")]
		[Address(RVA = "0x6E41E0", Offset = "0x6E35E0", VA = "0x106E41E0")]
		private void CompileOrElseBinaryExpression(Expression expr)
		{
		}

		// Token: 0x06000883 RID: 2179 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000883")]
		[Address(RVA = "0x6E13E0", Offset = "0x6E07E0", VA = "0x106E13E0")]
		private void CompileLogicalBinaryExpression(BinaryExpression b, bool andAlso)
		{
		}

		// Token: 0x06000884 RID: 2180 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000884")]
		[Address(RVA = "0x6E2B80", Offset = "0x6E1F80", VA = "0x106E2B80")]
		private void CompileMethodLogicalBinaryExpression(BinaryExpression expr, bool andAlso)
		{
		}

		// Token: 0x06000885 RID: 2181 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000885")]
		[Address(RVA = "0x6E0830", Offset = "0x6DFC30", VA = "0x106E0830")]
		private void CompileLiftedLogicalBinaryExpression(BinaryExpression node, bool andAlso)
		{
		}

		// Token: 0x06000886 RID: 2182 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000886")]
		[Address(RVA = "0x6E7540", Offset = "0x6E6940", VA = "0x106E7540")]
		private void CompileUnliftedLogicalBinaryExpression(BinaryExpression expr, bool andAlso)
		{
		}

		// Token: 0x06000887 RID: 2183 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000887")]
		[Address(RVA = "0x6DE640", Offset = "0x6DDA40", VA = "0x106DE640")]
		private void CompileConditionalExpression(Expression expr, bool asVoid)
		{
		}

		// Token: 0x06000888 RID: 2184 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000888")]
		[Address(RVA = "0x6E15E0", Offset = "0x6E09E0", VA = "0x106E15E0")]
		private void CompileLoopExpression(Expression expr)
		{
		}

		// Token: 0x06000889 RID: 2185 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000889")]
		[Address(RVA = "0x6E4F70", Offset = "0x6E4370", VA = "0x106E4F70")]
		private void CompileSwitchExpression(Expression expr)
		{
		}

		// Token: 0x0600088A RID: 2186 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600088A")]
		[Address(RVA = "0x5D0B50", Offset = "0x5CFF50", VA = "0x105D0B50")]
		private void CompileIntSwitchExpression<T>(SwitchExpression node)
		{
		}

		// Token: 0x0600088B RID: 2187 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600088B")]
		[Address(RVA = "0x6E4A10", Offset = "0x6E3E10", VA = "0x106E4A10")]
		private void CompileStringSwitchExpression(SwitchExpression node)
		{
		}

		// Token: 0x0600088C RID: 2188 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600088C")]
		[Address(RVA = "0x6E02D0", Offset = "0x6DF6D0", VA = "0x106E02D0")]
		private void CompileLabelExpression(Expression expr)
		{
		}

		// Token: 0x0600088D RID: 2189 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600088D")]
		[Address(RVA = "0x6DF930", Offset = "0x6DED30", VA = "0x106DF930")]
		private void CompileGotoExpression(Expression expr)
		{
		}

		// Token: 0x0600088E RID: 2190 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600088E")]
		[Address(RVA = "0x6E84C0", Offset = "0x6E78C0", VA = "0x106E84C0")]
		private void PushLabelBlock(LabelScopeKind type)
		{
		}

		// Token: 0x0600088F RID: 2191 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600088F")]
		[Address(RVA = "0x6E84A0", Offset = "0x6E78A0", VA = "0x106E84A0")]
		private void PopLabelBlock(LabelScopeKind kind)
		{
		}

		// Token: 0x06000890 RID: 2192 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000890")]
		[Address(RVA = "0x6E7E50", Offset = "0x6E7250", VA = "0x106E7E50")]
		private LabelInfo EnsureLabel(LabelTarget node)
		{
			return null;
		}

		// Token: 0x06000891 RID: 2193 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000891")]
		[Address(RVA = "0x6E8520", Offset = "0x6E7920", VA = "0x106E8520")]
		private LabelInfo ReferenceLabel(LabelTarget node)
		{
			return null;
		}

		// Token: 0x06000892 RID: 2194 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000892")]
		[Address(RVA = "0x6E7810", Offset = "0x6E6C10", VA = "0x106E7810")]
		private LabelInfo DefineLabel(LabelTarget node)
		{
			return null;
		}

		// Token: 0x06000893 RID: 2195 RVA: 0x00004AA0 File Offset: 0x00002CA0
		[Token(Token = "0x6000893")]
		[Address(RVA = "0x6E8770", Offset = "0x6E7B70", VA = "0x106E8770")]
		private bool TryPushLabelBlock(Expression node)
		{
			return default(bool);
		}

		// Token: 0x06000894 RID: 2196 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000894")]
		[Address(RVA = "0x6E7740", Offset = "0x6E6B40", VA = "0x106E7740")]
		private void DefineBlockLabels(Expression node)
		{
		}

		// Token: 0x06000895 RID: 2197 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000895")]
		[Address(RVA = "0x6DB330", Offset = "0x6DA730", VA = "0x106DB330")]
		private void CheckRethrow()
		{
		}

		// Token: 0x06000896 RID: 2198 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000896")]
		[Address(RVA = "0x6E55D0", Offset = "0x6E49D0", VA = "0x106E55D0")]
		private void CompileThrowUnaryExpression(Expression expr, bool asVoid)
		{
		}

		// Token: 0x06000897 RID: 2199 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000897")]
		[Address(RVA = "0x6E5AF0", Offset = "0x6E4EF0", VA = "0x106E5AF0")]
		private void CompileTryExpression(Expression expr)
		{
		}

		// Token: 0x06000898 RID: 2200 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000898")]
		[Address(RVA = "0x6E6510", Offset = "0x6E5910", VA = "0x106E6510")]
		private void CompileTryFaultExpression(TryExpression expr)
		{
		}

		// Token: 0x06000899 RID: 2201 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000899")]
		[Address(RVA = "0x6E2650", Offset = "0x6E1A50", VA = "0x106E2650")]
		private void CompileMethodCallExpression(Expression expr)
		{
		}

		// Token: 0x0600089A RID: 2202 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600089A")]
		[Address(RVA = "0x6E26D0", Offset = "0x6E1AD0", VA = "0x106E26D0")]
		private void CompileMethodCallExpression(Expression @object, MethodInfo method, IArgumentProvider arguments)
		{
		}

		// Token: 0x0600089B RID: 2203 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600089B")]
		[Address(RVA = "0x6DBF90", Offset = "0x6DB390", VA = "0x106DBF90")]
		private ByRefUpdater CompileArrayIndexAddress(Expression array, Expression index, int argumentIndex)
		{
			return null;
		}

		// Token: 0x0600089C RID: 2204 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600089C")]
		[Address(RVA = "0x6E7A20", Offset = "0x6E6E20", VA = "0x106E7A20")]
		private void EmitThisForMethodCall(Expression node)
		{
		}

		// Token: 0x0600089D RID: 2205 RVA: 0x00004AB8 File Offset: 0x00002CB8
		[Token(Token = "0x600089D")]
		[Address(RVA = "0x6E85F0", Offset = "0x6E79F0", VA = "0x106E85F0")]
		private static bool ShouldWritebackNode(Expression node)
		{
			return default(bool);
		}

		// Token: 0x0600089E RID: 2206 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600089E")]
		[Address(RVA = "0x6DB390", Offset = "0x6DA790", VA = "0x106DB390")]
		private ByRefUpdater CompileAddress(Expression node, int index)
		{
			return null;
		}

		// Token: 0x0600089F RID: 2207 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600089F")]
		[Address(RVA = "0x6E2CF0", Offset = "0x6E20F0", VA = "0x106E2CF0")]
		private ByRefUpdater CompileMultiDimArrayAccess(Expression array, IArgumentProvider arguments, int index)
		{
			return null;
		}

		// Token: 0x060008A0 RID: 2208 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008A0")]
		[Address(RVA = "0x6E3370", Offset = "0x6E2770", VA = "0x106E3370")]
		private void CompileNewExpression(Expression expr)
		{
		}

		// Token: 0x060008A1 RID: 2209 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008A1")]
		[Address(RVA = "0x6E1F60", Offset = "0x6E1360", VA = "0x106E1F60")]
		private void CompileMemberExpression(Expression expr)
		{
		}

		// Token: 0x060008A2 RID: 2210 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008A2")]
		[Address(RVA = "0x6E2380", Offset = "0x6E1780", VA = "0x106E2380")]
		private void CompileMember(Expression from, MemberInfo member, bool forBinding)
		{
		}

		// Token: 0x060008A3 RID: 2211 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008A3")]
		[Address(RVA = "0x6E3050", Offset = "0x6E2450", VA = "0x106E3050")]
		private void CompileNewArrayExpression(Expression expr)
		{
		}

		// Token: 0x060008A4 RID: 2212 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008A4")]
		[Address(RVA = "0x6DF470", Offset = "0x6DE870", VA = "0x106DF470")]
		private void CompileDebugInfoExpression(Expression expr)
		{
		}

		// Token: 0x060008A5 RID: 2213 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008A5")]
		[Address(RVA = "0x6E4610", Offset = "0x6E3A10", VA = "0x106E4610")]
		private void CompileRuntimeVariablesExpression(Expression expr)
		{
		}

		// Token: 0x060008A6 RID: 2214 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008A6")]
		[Address(RVA = "0x6E04F0", Offset = "0x6DF8F0", VA = "0x106E04F0")]
		private void CompileLambdaExpression(Expression expr)
		{
		}

		// Token: 0x060008A7 RID: 2215 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008A7")]
		[Address(RVA = "0x6DDFB0", Offset = "0x6DD3B0", VA = "0x106DDFB0")]
		private void CompileCoalesceBinaryExpression(Expression expr)
		{
		}

		// Token: 0x060008A8 RID: 2216 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008A8")]
		[Address(RVA = "0x6E0110", Offset = "0x6DF510", VA = "0x106E0110")]
		private void CompileInvocationExpression(Expression expr)
		{
		}

		// Token: 0x060008A9 RID: 2217 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008A9")]
		[Address(RVA = "0x6E10F0", Offset = "0x6E04F0", VA = "0x106E10F0")]
		private void CompileListInitExpression(Expression expr)
		{
		}

		// Token: 0x060008AA RID: 2218 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008AA")]
		[Address(RVA = "0x6E1160", Offset = "0x6E0560", VA = "0x106E1160")]
		private void CompileListInit(ReadOnlyCollection<ElementInit> initializers)
		{
		}

		// Token: 0x060008AB RID: 2219 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008AB")]
		[Address(RVA = "0x6E1FE0", Offset = "0x6E13E0", VA = "0x106E1FE0")]
		private void CompileMemberInitExpression(Expression expr)
		{
		}

		// Token: 0x060008AC RID: 2220 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008AC")]
		[Address(RVA = "0x6E2050", Offset = "0x6E1450", VA = "0x106E2050")]
		private void CompileMemberInit(ReadOnlyCollection<MemberBinding> bindings)
		{
		}

		// Token: 0x060008AD RID: 2221 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008AD")]
		[Address(RVA = "0x6E7EF0", Offset = "0x6E72F0", VA = "0x106E7EF0")]
		private static Type GetMemberType(MemberInfo member)
		{
			return null;
		}

		// Token: 0x060008AE RID: 2222 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008AE")]
		[Address(RVA = "0x6E4390", Offset = "0x6E3790", VA = "0x106E4390")]
		private void CompileQuoteUnaryExpression(Expression expr)
		{
		}

		// Token: 0x060008AF RID: 2223 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008AF")]
		[Address(RVA = "0x6E7450", Offset = "0x6E6850", VA = "0x106E7450")]
		private void CompileUnboxUnaryExpression(Expression expr)
		{
		}

		// Token: 0x060008B0 RID: 2224 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008B0")]
		[Address(RVA = "0x6E6A10", Offset = "0x6E5E10", VA = "0x106E6A10")]
		private void CompileTypeEqualExpression(Expression expr)
		{
		}

		// Token: 0x060008B1 RID: 2225 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008B1")]
		[Address(RVA = "0x6E6980", Offset = "0x6E5D80", VA = "0x106E6980")]
		private void CompileTypeAsExpression(UnaryExpression node)
		{
		}

		// Token: 0x060008B2 RID: 2226 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008B2")]
		[Address(RVA = "0x6E6B90", Offset = "0x6E5F90", VA = "0x106E6B90")]
		private void CompileTypeIsExpression(Expression expr)
		{
		}

		// Token: 0x060008B3 RID: 2227 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008B3")]
		[Address(RVA = "0x6E7710", Offset = "0x6E6B10", VA = "0x106E7710")]
		private void Compile(Expression expr, bool asVoid)
		{
		}

		// Token: 0x060008B4 RID: 2228 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008B4")]
		[Address(RVA = "0x6DC200", Offset = "0x6DB600", VA = "0x106DC200")]
		private void CompileAsVoid(Expression expr)
		{
		}

		// Token: 0x060008B5 RID: 2229 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008B5")]
		[Address(RVA = "0x6E36C0", Offset = "0x6E2AC0", VA = "0x106E36C0")]
		private void CompileNoLabelPush(Expression expr)
		{
		}

		// Token: 0x060008B6 RID: 2230 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008B6")]
		[Address(RVA = "0x6E76D0", Offset = "0x6E6AD0", VA = "0x106E76D0")]
		private void Compile(Expression expr)
		{
		}

		// Token: 0x060008B7 RID: 2231 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60008B7")]
		[Address(RVA = "0x6E8AA0", Offset = "0x6E7EA0", VA = "0x106E8AA0")]
		static LightCompiler()
		{
		}

		// Token: 0x04000324 RID: 804
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000324")]
		private readonly InstructionList _instructions;

		// Token: 0x04000325 RID: 805
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000325")]
		private readonly LocalVariables _locals;

		// Token: 0x04000326 RID: 806
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000326")]
		private readonly List<DebugInfo> _debugInfos;

		// Token: 0x04000327 RID: 807
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000327")]
		private readonly HybridReferenceDictionary<LabelTarget, LabelInfo> _treeLabels;

		// Token: 0x04000328 RID: 808
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000328")]
		private LabelScopeInfo _labelBlock;

		// Token: 0x04000329 RID: 809
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000329")]
		private readonly Stack<ParameterExpression> _exceptionForRethrowStack;

		// Token: 0x0400032A RID: 810
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400032A")]
		private readonly LightCompiler _parent;

		// Token: 0x0400032B RID: 811
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400032B")]
		private readonly StackGuard _guard;

		// Token: 0x0400032C RID: 812
		[Token(Token = "0x400032C")]
		private static readonly LocalDefinition[] s_emptyLocals;

		// Token: 0x0200018D RID: 397
		[Token(Token = "0x200018D")]
		private sealed class QuoteVisitor : ExpressionVisitor
		{
			// Token: 0x060008B8 RID: 2232 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60008B8")]
			[Address(RVA = "0xA1A090", Offset = "0xA19490", VA = "0x10A1A090", Slot = "22")]
			protected internal override Expression VisitParameter(ParameterExpression node)
			{
				return null;
			}

			// Token: 0x060008B9 RID: 2233 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60008B9")]
			[Address(RVA = "0xA19EF0", Offset = "0xA192F0", VA = "0x10A19EF0", Slot = "6")]
			protected internal override Expression VisitBlock(BlockExpression node)
			{
				return null;
			}

			// Token: 0x060008BA RID: 2234 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60008BA")]
			[Address(RVA = "0xA19F40", Offset = "0xA19340", VA = "0x10A19F40", Slot = "23")]
			protected override CatchBlock VisitCatchBlock(CatchBlock node)
			{
				return null;
			}

			// Token: 0x060008BB RID: 2235 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60008BB")]
			[Address(RVA = "0x5A9630", Offset = "0x5A8A30", VA = "0x105A9630", Slot = "15")]
			protected internal override Expression VisitLambda<T>(Expression<T> node)
			{
				return null;
			}

			// Token: 0x060008BC RID: 2236 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60008BC")]
			[Address(RVA = "0xA19D20", Offset = "0xA19120", VA = "0x10A19D20")]
			private void PushParameters(IEnumerable<ParameterExpression> parameters)
			{
			}

			// Token: 0x060008BD RID: 2237 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60008BD")]
			[Address(RVA = "0xA19B70", Offset = "0xA18F70", VA = "0x10A19B70")]
			private void PopParameters(IEnumerable<ParameterExpression> parameters)
			{
			}

			// Token: 0x060008BE RID: 2238 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60008BE")]
			[Address(RVA = "0xA1A100", Offset = "0xA19500", VA = "0x10A1A100")]
			public QuoteVisitor()
			{
			}

			// Token: 0x0400032D RID: 813
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400032D")]
			private readonly Dictionary<ParameterExpression, int> _definedParameters;

			// Token: 0x0400032E RID: 814
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x400032E")]
			public readonly HashSet<ParameterExpression> _hoistedParameters;
		}

		// Token: 0x0200018E RID: 398
		[Token(Token = "0x200018E")]
		[CompilerGenerated]
		[Serializable]
		private sealed class <>c
		{
			// Token: 0x060008BF RID: 2239 RVA: 0x00002053 File Offset: 0x00000253
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x60008BF")]
			[Address(RVA = "0xA1E500", Offset = "0xA1D900", VA = "0x10A1E500")]
			static <>c()
			{
			}

			// Token: 0x060008C0 RID: 2240 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60008C0")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c()
			{
			}

			// Token: 0x060008C1 RID: 2241 RVA: 0x00004AD0 File Offset: 0x00002CD0
			[Token(Token = "0x60008C1")]
			[Address(RVA = "0xA1E380", Offset = "0xA1D780", VA = "0x10A1E380")]
			internal bool <CompileSwitchExpression>b__56_0(SwitchCase c)
			{
				return default(bool);
			}

			// Token: 0x060008C2 RID: 2242 RVA: 0x00004AE8 File Offset: 0x00002CE8
			[Token(Token = "0x60008C2")]
			[Address(RVA = "0xA1E450", Offset = "0xA1D850", VA = "0x10A1E450")]
			internal bool <CompileSwitchExpression>b__56_1(Expression t)
			{
				return default(bool);
			}

			// Token: 0x060008C3 RID: 2243 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60008C3")]
			[Address(RVA = "0xA1E360", Offset = "0xA1D760", VA = "0x10A1E360")]
			internal void <CompileNoLabelPush>b__101_0(LightCompiler @this, Expression e)
			{
			}

			// Token: 0x0400032F RID: 815
			[Token(Token = "0x400032F")]
			public static readonly LightCompiler.<>c <>9;

			// Token: 0x04000330 RID: 816
			[Token(Token = "0x4000330")]
			public static Func<Expression, bool> <>9__56_1;

			// Token: 0x04000331 RID: 817
			[Token(Token = "0x4000331")]
			public static Func<SwitchCase, bool> <>9__56_0;

			// Token: 0x04000332 RID: 818
			[Token(Token = "0x4000332")]
			public static Action<LightCompiler, Expression> <>9__101_0;
		}
	}
}
