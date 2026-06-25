using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using UnityEngine;

namespace Mirror
{
	// Token: 0x02000166 RID: 358
	[Token(Token = "0x2000166")]
	[StructLayout(3, CharSet = CharSet.Auto)]
	public static class GeneratedNetworkCode
	{
		// Token: 0x06003ADE RID: 15070 RVA: 0x0015AEF0 File Offset: 0x001590F0
		[Token(Token = "0x6003ADE")]
		[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0")]
		public static TimeSnapshotMessage HAKMCPMNIEC(NetworkReader AFFOKNMECNJ)
		{
		}

		// Token: 0x06003ADF RID: 15071 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6003ADF")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public static void OIGEGHIGPBL(NetworkWriter CJOBAGJEJOE, TimeSnapshotMessage JEHJNPJOLCO)
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06003AE0 RID: 15072 RVA: 0x0015AF00 File Offset: 0x00159100
		[Token(Token = "0x6003AE0")]
		[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0")]
		public static ReadyMessage LEKPGGBFDIO(NetworkReader AFFOKNMECNJ)
		{
		}

		// Token: 0x06003AE1 RID: 15073 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6003AE1")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public static void IKLKPIGMJII(NetworkWriter CJOBAGJEJOE, ReadyMessage JEHJNPJOLCO)
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06003AE2 RID: 15074 RVA: 0x0015AF10 File Offset: 0x00159110
		[Token(Token = "0x6003AE2")]
		[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0")]
		public static NotReadyMessage BBDHBGOLIJK(NetworkReader AFFOKNMECNJ)
		{
		}

		// Token: 0x06003AE3 RID: 15075 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6003AE3")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public static void AHKKCMMLANP(NetworkWriter CJOBAGJEJOE, NotReadyMessage JEHJNPJOLCO)
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06003AE4 RID: 15076 RVA: 0x0015AF20 File Offset: 0x00159120
		[Token(Token = "0x6003AE4")]
		[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0")]
		public static AddPlayerMessage PJGCKDFNKKG(NetworkReader AFFOKNMECNJ)
		{
		}

		// Token: 0x06003AE5 RID: 15077 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6003AE5")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public static void IKBGEJLHNMD(NetworkWriter CJOBAGJEJOE, AddPlayerMessage JEHJNPJOLCO)
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06003AE6 RID: 15078 RVA: 0x0015AF30 File Offset: 0x00159130
		[Token(Token = "0x6003AE6")]
		[Address(RVA = "0x2F0F30", Offset = "0x2F0330", VA = "0x102F0F30")]
		public static SceneMessage AHIJIFNKODP(NetworkReader AFFOKNMECNJ)
		{
			/*
An exception occurred when decompiling this method (06003AE6)

ICSharpCode.Decompiler.DecompilerException: Error decompiling Mirror.SceneMessage Mirror.GeneratedNetworkCode::AHIJIFNKODP(Mirror.NetworkReader)

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:string(var_0_06, call:string(NetworkReaderExtensions::ReadString, ldloc:NetworkReader(AFFOKNMECNJ))); 	stloc:uint8(var_1_0D, call:uint8(NetworkReaderExtensions::ReadByte, ldloc:NetworkReader(AFFOKNMECNJ))); 	stloc:bool(var_2_14, call:bool(NetworkReaderExtensions::ReadBool, ldloc:NetworkReader(AFFOKNMECNJ))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
		}

		// Token: 0x06003AE7 RID: 15079 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6003AE7")]
		[Address(RVA = "0x2F0F80", Offset = "0x2F0380", VA = "0x102F0F80")]
		public static SceneOperation NADFMDFDNGP(NetworkReader AFFOKNMECNJ)
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06003AE8 RID: 15080 RVA: 0x0015AF54 File Offset: 0x00159154
		[Token(Token = "0x6003AE8")]
		[Address(RVA = "0x2F12C0", Offset = "0x2F06C0", VA = "0x102F12C0")]
		public static void LGADPFOJFBJ(NetworkWriter CJOBAGJEJOE, SceneMessage JEHJNPJOLCO)
		{
		}

		// Token: 0x06003AE9 RID: 15081 RVA: 0x0015AF64 File Offset: 0x00159164
		[Token(Token = "0x6003AE9")]
		[Address(RVA = "0x2F1300", Offset = "0x2F0700", VA = "0x102F1300")]
		public static void BCKAIGKFPJM(NetworkWriter CJOBAGJEJOE, SceneOperation JEHJNPJOLCO)
		{
		}

		// Token: 0x06003AEA RID: 15082 RVA: 0x0015AF74 File Offset: 0x00159174
		[Token(Token = "0x6003AEA")]
		[Address(RVA = "0x2F0D90", Offset = "0x2F0190", VA = "0x102F0D90")]
		public static CommandMessage DIOKDODNCOH(NetworkReader AFFOKNMECNJ)
		{
			/*
An exception occurred when decompiling this method (06003AEA)

ICSharpCode.Decompiler.DecompilerException: Error decompiling Mirror.CommandMessage Mirror.GeneratedNetworkCode::DIOKDODNCOH(Mirror.NetworkReader)

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stfld:int32(ArraySegment`1::_count, ldfld:valuetype [mscorlib]System.ArraySegment`1<uint8>[exp:valuetype [mscorlib]System.ArraySegment`1&](NetworkReader::buffer, ldloc:NetworkReader(AFFOKNMECNJ)), conv.u8:uint64[exp:int32](ldc.i8:int64[exp:uint64](0))); 	stloc:int32(var_4_16, ldfld:int32(ArraySegment`1::_count, ldloc:valuetype [mscorlib]System.ArraySegment`1<uint8>[exp:valuetype [mscorlib]System.ArraySegment`1&](var_3))); 	stfld:int32(ArraySegment`1::_count, ldfld:valuetype [mscorlib]System.ArraySegment`1<uint8>[exp:valuetype [mscorlib]System.ArraySegment`1&](NetworkReader::buffer, ldloc:NetworkReader(AFFOKNMECNJ)), ldloc:int32(var_4_16)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
		}

		// Token: 0x06003AEB RID: 15083 RVA: 0x0015AFA8 File Offset: 0x001591A8
		[Token(Token = "0x6003AEB")]
		[Address(RVA = "0x2F1150", Offset = "0x2F0550", VA = "0x102F1150")]
		public static void DDKMLKIHCLJ(NetworkWriter CJOBAGJEJOE, CommandMessage JEHJNPJOLCO)
		{
		}

		// Token: 0x06003AEC RID: 15084 RVA: 0x0015AFB8 File Offset: 0x001591B8
		[Token(Token = "0x6003AEC")]
		[Address(RVA = "0x2F0D90", Offset = "0x2F0190", VA = "0x102F0D90")]
		public static RpcMessage FBBCMPOJBDP(NetworkReader AFFOKNMECNJ)
		{
			/*
An exception occurred when decompiling this method (06003AEC)

ICSharpCode.Decompiler.DecompilerException: Error decompiling Mirror.RpcMessage Mirror.GeneratedNetworkCode::FBBCMPOJBDP(Mirror.NetworkReader)

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stfld:int32(ArraySegment`1::_count, ldfld:valuetype [mscorlib]System.ArraySegment`1<uint8>[exp:valuetype [mscorlib]System.ArraySegment`1&](NetworkReader::buffer, ldloc:NetworkReader(AFFOKNMECNJ)), conv.u8:uint64[exp:int32](ldc.i8:int64[exp:uint64](0))); 	stloc:int32(var_4_16, ldfld:int32(ArraySegment`1::_count, ldloc:valuetype [mscorlib]System.ArraySegment`1<uint8>[exp:valuetype [mscorlib]System.ArraySegment`1&](var_3))); 	stfld:int32(ArraySegment`1::_count, ldfld:valuetype [mscorlib]System.ArraySegment`1<uint8>[exp:valuetype [mscorlib]System.ArraySegment`1&](NetworkReader::buffer, ldloc:NetworkReader(AFFOKNMECNJ)), ldloc:int32(var_4_16)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
		}

		// Token: 0x06003AED RID: 15085 RVA: 0x0015AFEC File Offset: 0x001591EC
		[Token(Token = "0x6003AED")]
		[Address(RVA = "0x2F1150", Offset = "0x2F0550", VA = "0x102F1150")]
		public static void BOHHHJDLPAB(NetworkWriter CJOBAGJEJOE, RpcMessage JEHJNPJOLCO)
		{
		}

		// Token: 0x06003AEE RID: 15086 RVA: 0x0015AFFC File Offset: 0x001591FC
		[Token(Token = "0x6003AEE")]
		[Address(RVA = "0x2F0EF0", Offset = "0x2F02F0", VA = "0x102F0EF0")]
		public static RpcBufferMessage OONJIHNHCPB(NetworkReader AFFOKNMECNJ)
		{
			/*
An exception occurred when decompiling this method (06003AEE)

ICSharpCode.Decompiler.DecompilerException: Error decompiling Mirror.RpcBufferMessage Mirror.GeneratedNetworkCode::OONJIHNHCPB(Mirror.NetworkReader)

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stfld:valuetype [mscorlib]System.ArraySegment`1<uint8>(NetworkReader::buffer, ldloc:NetworkReader(AFFOKNMECNJ), conv.u8:uint64[exp:valuetype [mscorlib]System.ArraySegment`1<uint8>](ldc.i8:int64[exp:uint64](0))); 	stloc:int32(var_1_0F, ldfld:int32(ArraySegment`1::_count, ldloc:valuetype [mscorlib]System.ArraySegment`1<uint8>[exp:valuetype [mscorlib]System.ArraySegment`1&](var_0))); 	stfld:valuetype [mscorlib]System.ArraySegment`1<uint8>(NetworkReader::buffer, ldloc:NetworkReader(AFFOKNMECNJ), ldloc:int32[exp:valuetype [mscorlib]System.ArraySegment`1<uint8>](var_1_0F)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
		}

		// Token: 0x06003AEF RID: 15087 RVA: 0x0015B020 File Offset: 0x00159220
		[Token(Token = "0x6003AEF")]
		[Address(RVA = "0x2F1290", Offset = "0x2F0690", VA = "0x102F1290")]
		public static void EMPGNEHCKFO(NetworkWriter CJOBAGJEJOE, RpcBufferMessage JEHJNPJOLCO)
		{
		}

		// Token: 0x06003AF0 RID: 15088 RVA: 0x0015B030 File Offset: 0x00159230
		[Token(Token = "0x6003AF0")]
		[Address(RVA = "0x2F0F90", Offset = "0x2F0390", VA = "0x102F0F90")]
		public static SpawnMessage FOOIPAONBOG(NetworkReader AFFOKNMECNJ)
		{
			/*
An exception occurred when decompiling this method (06003AF0)

ICSharpCode.Decompiler.DecompilerException: Error decompiling Mirror.SpawnMessage Mirror.GeneratedNetworkCode::FOOIPAONBOG(Mirror.NetworkReader)

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stfld:valuetype [mscorlib]System.ArraySegment`1<uint8>(NetworkReader::buffer, ldloc:NetworkReader(AFFOKNMECNJ), ldloc:uint64[exp:valuetype [mscorlib]System.ArraySegment`1<uint8>](var_3)); 	stfld:int32(ArraySegment`1::_count, ldfld:valuetype [mscorlib]System.ArraySegment`1<uint8>[exp:valuetype [mscorlib]System.ArraySegment`1&](NetworkReader::buffer, ldloc:NetworkReader(AFFOKNMECNJ)), ldloc:uint32[exp:int32](var_4)); 	stloc:float32(var_6_1B, ldfld:float32(Vector3::z, ldloc:Vector3[exp:valuetype [UnityEngine.CoreModule]UnityEngine.Vector3&](var_5))); 	stloc:float32(var_9_24, ldfld:float32(Vector3::z, ldloc:Vector3[exp:valuetype [UnityEngine.CoreModule]UnityEngine.Vector3&](var_8))); 	stloc:int32(var_11_2D, ldfld:int32(ArraySegment`1::_count, ldloc:valuetype [mscorlib]System.ArraySegment`1<uint8>[exp:valuetype [mscorlib]System.ArraySegment`1&](var_10))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
		}

		// Token: 0x06003AF1 RID: 15089 RVA: 0x0015B06C File Offset: 0x0015926C
		[Token(Token = "0x6003AF1")]
		[Address(RVA = "0x2F1310", Offset = "0x2F0710", VA = "0x102F1310")]
		public static void HFKCFFCAOJP(NetworkWriter CJOBAGJEJOE, SpawnMessage JEHJNPJOLCO)
		{
			CJOBAGJEJOE.WriteULong((ulong)0L);
			CJOBAGJEJOE.WriteUInt((uint)0);
		}

		// Token: 0x06003AF2 RID: 15090 RVA: 0x0015B08C File Offset: 0x0015928C
		[Token(Token = "0x6003AF2")]
		[Address(RVA = "0x2F0D40", Offset = "0x2F0140", VA = "0x102F0D40")]
		public static ChangeOwnerMessage GMDEPLKEIFE(NetworkReader AFFOKNMECNJ)
		{
			/*
An exception occurred when decompiling this method (06003AF2)

ICSharpCode.Decompiler.DecompilerException: Error decompiling Mirror.ChangeOwnerMessage Mirror.GeneratedNetworkCode::GMDEPLKEIFE(Mirror.NetworkReader)

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:uint32(var_0_06, call:uint32(NetworkReaderExtensions::ReadUInt, ldloc:NetworkReader(AFFOKNMECNJ))); 	stloc:bool(var_1_0D, call:bool(NetworkReaderExtensions::ReadBool, ldloc:NetworkReader(AFFOKNMECNJ))); 	stloc:bool(var_2_14, call:bool(NetworkReaderExtensions::ReadBool, ldloc:NetworkReader(AFFOKNMECNJ))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
		}

		// Token: 0x06003AF3 RID: 15091 RVA: 0x0015B0B0 File Offset: 0x001592B0
		[Token(Token = "0x6003AF3")]
		[Address(RVA = "0x2F1110", Offset = "0x2F0510", VA = "0x102F1110")]
		public static void PGGBKHAHGLJ(NetworkWriter CJOBAGJEJOE, ChangeOwnerMessage JEHJNPJOLCO)
		{
		}

		// Token: 0x06003AF4 RID: 15092 RVA: 0x0015B0C0 File Offset: 0x001592C0
		[Token(Token = "0x6003AF4")]
		[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0")]
		public static ObjectSpawnStartedMessage LADHPABHKKB(NetworkReader AFFOKNMECNJ)
		{
		}

		// Token: 0x06003AF5 RID: 15093 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6003AF5")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public static void IBFJAFDEGPH(NetworkWriter CJOBAGJEJOE, ObjectSpawnStartedMessage JEHJNPJOLCO)
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06003AF6 RID: 15094 RVA: 0x0015B0D0 File Offset: 0x001592D0
		[Token(Token = "0x6003AF6")]
		[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0")]
		public static ObjectSpawnFinishedMessage EDPOBBNIJJC(NetworkReader AFFOKNMECNJ)
		{
		}

		// Token: 0x06003AF7 RID: 15095 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6003AF7")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public static void CGOOIKCGNGO(NetworkWriter CJOBAGJEJOE, ObjectSpawnFinishedMessage JEHJNPJOLCO)
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06003AF8 RID: 15096 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6003AF8")]
		[Address(RVA = "0x2F0EE0", Offset = "0x2F02E0", VA = "0x102F0EE0")]
		public static ObjectDestroyMessage MIDDCCMHLCD(NetworkReader AFFOKNMECNJ)
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06003AF9 RID: 15097 RVA: 0x0015B0E0 File Offset: 0x001592E0
		[Token(Token = "0x6003AF9")]
		[Address(RVA = "0x2F1280", Offset = "0x2F0680", VA = "0x102F1280")]
		public static void EJBFFNPMBDF(NetworkWriter CJOBAGJEJOE, ObjectDestroyMessage JEHJNPJOLCO)
		{
		}

		// Token: 0x06003AFA RID: 15098 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6003AFA")]
		[Address(RVA = "0x2F0EE0", Offset = "0x2F02E0", VA = "0x102F0EE0")]
		public static ObjectHideMessage JDKBMIPEHBD(NetworkReader AFFOKNMECNJ)
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06003AFB RID: 15099 RVA: 0x0015B0F0 File Offset: 0x001592F0
		[Token(Token = "0x6003AFB")]
		[Address(RVA = "0x2F1280", Offset = "0x2F0680", VA = "0x102F1280")]
		public static void GACLDBNCOEE(NetworkWriter CJOBAGJEJOE, ObjectHideMessage JEHJNPJOLCO)
		{
		}

		// Token: 0x06003AFC RID: 15100 RVA: 0x0015B100 File Offset: 0x00159300
		[Token(Token = "0x6003AFC")]
		[Address(RVA = "0x2F0E40", Offset = "0x2F0240", VA = "0x102F0E40")]
		public static EntityStateMessage ANGLGDONCHG(NetworkReader AFFOKNMECNJ)
		{
			/*
An exception occurred when decompiling this method (06003AFC)

ICSharpCode.Decompiler.DecompilerException: Error decompiling Mirror.EntityStateMessage Mirror.GeneratedNetworkCode::ANGLGDONCHG(Mirror.NetworkReader)

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:int32(var_3_08, ldfld:int32(ArraySegment`1::_count, ldloc:valuetype [mscorlib]System.ArraySegment`1<uint8>[exp:valuetype [mscorlib]System.ArraySegment`1&](var_2))); 	stfld:int32(ArraySegment`1::_offset, ldfld:valuetype [mscorlib]System.ArraySegment`1<uint8>[exp:valuetype [mscorlib]System.ArraySegment`1&](NetworkReader::buffer, ldloc:NetworkReader(AFFOKNMECNJ)), ldloc:int32(var_3_08)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
		}

		// Token: 0x06003AFD RID: 15101 RVA: 0x0015B124 File Offset: 0x00159324
		[Token(Token = "0x6003AFD")]
		[Address(RVA = "0x2F11E0", Offset = "0x2F05E0", VA = "0x102F11E0")]
		public static void EBKGHOGOGLA(NetworkWriter CJOBAGJEJOE, EntityStateMessage JEHJNPJOLCO)
		{
		}

		// Token: 0x06003AFE RID: 15102 RVA: 0x0015B134 File Offset: 0x00159334
		[Token(Token = "0x6003AFE")]
		[Address(RVA = "0x2F0E90", Offset = "0x2F0290", VA = "0x102F0E90")]
		public static NetworkPingMessage NFOAGKDNEDI(NetworkReader AFFOKNMECNJ)
		{
			/*
An exception occurred when decompiling this method (06003AFE)

ICSharpCode.Decompiler.DecompilerException: Error decompiling Mirror.NetworkPingMessage Mirror.GeneratedNetworkCode::NFOAGKDNEDI(Mirror.NetworkReader)

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float64(var_0_06, call:float64(NetworkReaderExtensions::ReadDouble, ldloc:NetworkReader(AFFOKNMECNJ))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
		}

		// Token: 0x06003AFF RID: 15103 RVA: 0x0015B148 File Offset: 0x00159348
		[Token(Token = "0x6003AFF")]
		[Address(RVA = "0x2F1220", Offset = "0x2F0620", VA = "0x102F1220")]
		public static void GEOOGLIABIP(NetworkWriter CJOBAGJEJOE, NetworkPingMessage JEHJNPJOLCO)
		{
			CJOBAGJEJOE.WriteDouble(0.0);
		}

		// Token: 0x06003B00 RID: 15104 RVA: 0x0015B164 File Offset: 0x00159364
		[Token(Token = "0x6003B00")]
		[Address(RVA = "0x2F0EB0", Offset = "0x2F02B0", VA = "0x102F0EB0")]
		public static NetworkPongMessage KPLLLFDFDMH(NetworkReader AFFOKNMECNJ)
		{
		}

		// Token: 0x06003B01 RID: 15105 RVA: 0x0015B174 File Offset: 0x00159374
		[Token(Token = "0x6003B01")]
		[Address(RVA = "0x2F1240", Offset = "0x2F0640", VA = "0x102F1240")]
		public static void GPIDBLFLEPN(NetworkWriter CJOBAGJEJOE, NetworkPongMessage JEHJNPJOLCO)
		{
			CJOBAGJEJOE.WriteDouble(0.0);
			CJOBAGJEJOE.WriteDouble(0.0);
		}

		// Token: 0x06003B02 RID: 15106 RVA: 0x0015B1A0 File Offset: 0x001593A0
		[Token(Token = "0x6003B02")]
		[Address(RVA = "0x3EB800", Offset = "0x3EAC00", VA = "0x103EB800")]
		public static void NNLLJDBJICB(NetworkWriter CJOBAGJEJOE, Actor.LCPDNDEHFJK JEHJNPJOLCO)
		{
		}

		// Token: 0x06003B03 RID: 15107 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6003B03")]
		[Address(RVA = "0x3EB810", Offset = "0x3EAC10", VA = "0x103EB810")]
		public static Actor.LCPDNDEHFJK GKDIOOECJBH(NetworkReader AFFOKNMECNJ)
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06003B04 RID: 15108 RVA: 0x0015B1B0 File Offset: 0x001593B0
		[Token(Token = "0x6003B04")]
		[Address(RVA = "0x3EB800", Offset = "0x3EAC00", VA = "0x103EB800")]
		public static void MDNHJBMNPDP(NetworkWriter CJOBAGJEJOE, MainMechanics.HBGPFEJHCLO JEHJNPJOLCO)
		{
		}

		// Token: 0x06003B05 RID: 15109 RVA: 0x0015B1C0 File Offset: 0x001593C0
		[Token(Token = "0x6003B05")]
		[Address(RVA = "0x3EB800", Offset = "0x3EAC00", VA = "0x103EB800")]
		public static void BFPKNJCBELK(NetworkWriter CJOBAGJEJOE, SceneMechanics.BPJJMDOODMP JEHJNPJOLCO)
		{
		}

		// Token: 0x06003B06 RID: 15110 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6003B06")]
		[Address(RVA = "0x3EB810", Offset = "0x3EAC10", VA = "0x103EB810")]
		public static MainMechanics.HBGPFEJHCLO GCMFCMEOJLF(NetworkReader AFFOKNMECNJ)
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06003B07 RID: 15111 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6003B07")]
		[Address(RVA = "0x3EB810", Offset = "0x3EAC10", VA = "0x103EB810")]
		public static SceneMechanics.BPJJMDOODMP BIADMKAPFGN(NetworkReader AFFOKNMECNJ)
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06003B08 RID: 15112 RVA: 0x0015B1D0 File Offset: 0x001593D0
		[Token(Token = "0x6003B08")]
		[Address(RVA = "0x3EB820", Offset = "0x3EAC20", VA = "0x103EB820")]
		[RuntimeInitializeOnLoadMethod]
		public static void InitReadWriters()
		{
			/*
An exception occurred when decompiling this method (06003B08)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Void Mirror.GeneratedNetworkCode::InitReadWriters()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, uint8>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_0)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, valuetype [mscorlib]System.Nullable`1<uint8>>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_1)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, int8>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_2)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, valuetype [mscorlib]System.Nullable`1<int8>>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_3)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, char>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_4)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, valuetype [mscorlib]System.Nullable`1<char>>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_5)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, bool>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_6)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, valuetype [mscorlib]System.Nullable`1<bool>>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_7)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, int16>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_8)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, valuetype [mscorlib]System.Nullable`1<int16>>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_9)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, uint16>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_10)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, valuetype [mscorlib]System.Nullable`1<uint16>>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_11)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, int32>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_12)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, valuetype [mscorlib]System.Nullable`1<int32>>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_13)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, uint32>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_14)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, valuetype [mscorlib]System.Nullable`1<uint32>>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_15)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, int64>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_16)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, valuetype [mscorlib]System.Nullable`1<int64>>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_17)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, uint64>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_18)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, valuetype [mscorlib]System.Nullable`1<uint64>>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_19)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, float32>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_20)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, valuetype [mscorlib]System.Nullable`1<float32>>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_21)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, float64>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_22)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, valuetype [mscorlib]System.Nullable`1<float64>>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_23)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, valuetype [mscorlib]System.Decimal>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_24)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, valuetype [mscorlib]System.Nullable`1<valuetype [mscorlib]System.Decimal>>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_25)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, string>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_26)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, valuetype [mscorlib]System.ArraySegment`1<uint8>>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_27)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, uint8[]>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_28)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, valuetype [UnityEngine.CoreModule]UnityEngine.Vector2>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_29)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, valuetype [mscorlib]System.Nullable`1<valuetype [UnityEngine.CoreModule]UnityEngine.Vector2>>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_30)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, valuetype [UnityEngine.CoreModule]UnityEngine.Vector3>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_31)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, valuetype [mscorlib]System.Nullable`1<valuetype [UnityEngine.CoreModule]UnityEngine.Vector3>>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_32)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, valuetype [UnityEngine.CoreModule]UnityEngine.Vector4>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_33)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, valuetype [mscorlib]System.Nullable`1<valuetype [UnityEngine.CoreModule]UnityEngine.Vector4>>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_34)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, valuetype [UnityEngine.CoreModule]UnityEngine.Vector2Int>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_35)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, valuetype [mscorlib]System.Nullable`1<valuetype [UnityEngine.CoreModule]UnityEngine.Vector2Int>>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_36)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, valuetype [UnityEngine.CoreModule]UnityEngine.Vector3Int>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_37)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, valuetype [mscorlib]System.Nullable`1<valuetype [UnityEngine.CoreModule]UnityEngine.Vector3Int>>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_38)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, valuetype [UnityEngine.CoreModule]UnityEngine.Color>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_39)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, valuetype [mscorlib]System.Nullable`1<valuetype [UnityEngine.CoreModule]UnityEngine.Color>>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_40)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, valuetype [UnityEngine.CoreModule]UnityEngine.Color32>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_41)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, valuetype [mscorlib]System.Nullable`1<valuetype [UnityEngine.CoreModule]UnityEngine.Color32>>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_42)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, valuetype [UnityEngine.CoreModule]UnityEngine.Quaternion>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_43)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, valuetype [mscorlib]System.Nullable`1<valuetype [UnityEngine.CoreModule]UnityEngine.Quaternion>>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_44)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, valuetype [UnityEngine.CoreModule]UnityEngine.Rect>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_45)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, valuetype [mscorlib]System.Nullable`1<valuetype [UnityEngine.CoreModule]UnityEngine.Rect>>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_46)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, valuetype [UnityEngine.CoreModule]UnityEngine.Plane>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_47)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, valuetype [mscorlib]System.Nullable`1<valuetype [UnityEngine.CoreModule]UnityEngine.Plane>>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_48)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, valuetype [UnityEngine.CoreModule]UnityEngine.Ray>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_49)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, valuetype [mscorlib]System.Nullable`1<valuetype [UnityEngine.CoreModule]UnityEngine.Ray>>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_50)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, valuetype [UnityEngine.CoreModule]UnityEngine.Matrix4x4>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_51)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, valuetype [mscorlib]System.Nullable`1<valuetype [UnityEngine.CoreModule]UnityEngine.Matrix4x4>>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_52)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, valuetype [mscorlib]System.Guid>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_53)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, valuetype [mscorlib]System.Nullable`1<valuetype [mscorlib]System.Guid>>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_54)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, class [Mirror]Mirror.NetworkIdentity>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_55)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, class [Mirror]Mirror.NetworkBehaviour>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_56)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, class [UnityEngine.CoreModule]UnityEngine.Transform>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_57)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, class [UnityEngine.CoreModule]UnityEngine.GameObject>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_58)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, class [System]System.Uri>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_59)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, class [UnityEngine.CoreModule]UnityEngine.Texture2D>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_60)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, class [UnityEngine.CoreModule]UnityEngine.Sprite>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_61)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, valuetype [Mirror]Mirror.TimeSnapshotMessage>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_62)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, valuetype [Mirror]Mirror.ReadyMessage>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_63)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, valuetype [Mirror]Mirror.NotReadyMessage>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_64)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, valuetype [Mirror]Mirror.AddPlayerMessage>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_65)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, valuetype [Mirror]Mirror.SceneMessage>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_66)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, valuetype [Mirror]Mirror.SceneOperation>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_67)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, valuetype [Mirror]Mirror.CommandMessage>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_68)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, valuetype [Mirror]Mirror.RpcMessage>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_69)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, valuetype [Mirror]Mirror.RpcBufferMessage>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_70)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, valuetype [Mirror]Mirror.SpawnMessage>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_71)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, valuetype [Mirror]Mirror.ChangeOwnerMessage>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_72)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, valuetype [Mirror]Mirror.ObjectSpawnStartedMessage>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_73)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, valuetype [Mirror]Mirror.ObjectSpawnFinishedMessage>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_74)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, valuetype [Mirror]Mirror.ObjectDestroyMessage>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_75)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, valuetype [Mirror]Mirror.ObjectHideMessage>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_76)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, valuetype [Mirror]Mirror.EntityStateMessage>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_77)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, valuetype [Mirror]Mirror.NetworkPingMessage>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_78)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, valuetype [Mirror]Mirror.NetworkPongMessage>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_79)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, valuetype Actor/LCPDNDEHFJK>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_80)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, valuetype MainMechanics/HBGPFEJHCLO>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_81)); 	stsfld:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>(Writer`1::write, ldloc:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, valuetype SceneMechanics/BPJJMDOODMP>[exp:class [mscorlib]System.Action`2<class [Mirror]Mirror.NetworkWriter, !0>](var_82)); 	stsfld:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, !0>(Reader`1::read, ldloc:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, uint8>[exp:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, !0>](var_83)); 	stsfld:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, !0>(Reader`1::read, ldloc:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, valuetype [mscorlib]System.Nullable`1<uint8>>[exp:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, !0>](var_84)); 	stsfld:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, !0>(Reader`1::read, ldloc:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, int8>[exp:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, !0>](var_85)); 	stsfld:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, !0>(Reader`1::read, ldloc:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, valuetype [mscorlib]System.Nullable`1<int8>>[exp:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, !0>](var_86)); 	stsfld:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, !0>(Reader`1::read, ldloc:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, char>[exp:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, !0>](var_87)); 	stsfld:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, !0>(Reader`1::read, ldloc:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, valuetype [mscorlib]System.Nullable`1<char>>[exp:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, !0>](var_88)); 	stsfld:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, !0>(Reader`1::read, ldloc:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, bool>[exp:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, !0>](var_89)); 	stsfld:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, !0>(Reader`1::read, ldloc:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, valuetype [mscorlib]System.Nullable`1<bool>>[exp:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, !0>](var_90)); 	stsfld:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, !0>(Reader`1::read, ldloc:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, int16>[exp:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, !0>](var_91)); 	stsfld:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, !0>(Reader`1::read, ldloc:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, valuetype [mscorlib]System.Nullable`1<int16>>[exp:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, !0>](var_92)); 	stsfld:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, !0>(Reader`1::read, ldloc:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, uint16>[exp:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, !0>](var_93)); 	stsfld:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, !0>(Reader`1::read, ldloc:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, valuetype [mscorlib]System.Nullable`1<uint16>>[exp:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, !0>](var_94)); 	stsfld:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, !0>(Reader`1::read, ldloc:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, int32>[exp:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, !0>](var_95)); 	stsfld:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, !0>(Reader`1::read, ldloc:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, valuetype [mscorlib]System.Nullable`1<int32>>[exp:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, !0>](var_96)); 	stsfld:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, !0>(Reader`1::read, ldloc:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, uint32>[exp:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, !0>](var_97)); 	stsfld:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, !0>(Reader`1::read, ldloc:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, valuetype [mscorlib]System.Nullable`1<uint32>>[exp:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, !0>](var_98)); 	stsfld:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, !0>(Reader`1::read, ldloc:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, int64>[exp:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, !0>](var_99)); 	stsfld:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, !0>(Reader`1::read, ldloc:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, valuetype [mscorlib]System.Nullable`1<int64>>[exp:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, !0>](var_100)); 	stsfld:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, !0>(Reader`1::read, ldloc:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, uint64>[exp:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, !0>](var_101)); 	stsfld:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, !0>(Reader`1::read, ldloc:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, valuetype [mscorlib]System.Nullable`1<uint64>>[exp:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, !0>](var_102)); 	stsfld:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, !0>(Reader`1::read, ldloc:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, float32>[exp:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, !0>](var_103)); 	stsfld:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, !0>(Reader`1::read, ldloc:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, valuetype [mscorlib]System.Nullable`1<float32>>[exp:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, !0>](var_104)); 	stsfld:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, !0>(Reader`1::read, ldloc:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, float64>[exp:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, !0>](var_105)); 	stsfld:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, !0>(Reader`1::read, ldloc:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, valuetype [mscorlib]System.Nullable`1<float64>>[exp:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, !0>](var_106)); 	stsfld:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, !0>(Reader`1::read, ldloc:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, valuetype [mscorlib]System.Decimal>[exp:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, !0>](var_107)); 	stsfld:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, !0>(Reader`1::read, ldloc:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, valuetype [mscorlib]System.Nullable`1<valuetype [mscorlib]System.Decimal>>[exp:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, !0>](var_108)); 	stsfld:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, !0>(Reader`1::read, ldloc:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, string>[exp:class [mscorlib]System.Func`2<class [Mirror]Mirror.NetworkReader, !0>](var_109)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
		}
	}
}
