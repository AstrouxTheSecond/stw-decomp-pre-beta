using System;
using Cpp2IlInjected;
using UnityEngine;

namespace CMF
{
	// Token: 0x02000122 RID: 290
	[Token(Token = "0x2000122")]
	public class AdvancedWalkerController : Controller
	{
		// Token: 0x060032B9 RID: 12985 RVA: 0x001248F0 File Offset: 0x00122AF0
		[Token(Token = "0x60032B9")]
		[Address(RVA = "0xCE06E0", Offset = "0xCDFAE0", VA = "0x10CE06E0")]
		private void Awake()
		{
			Mover component = base.GetComponent<Mover>();
			this.NEMDOPNGLAK = component;
			Transform transform = base.transform;
			this.MELMJJADPFG = transform;
			CharacterInput component2 = base.GetComponent<CharacterInput>();
			this.BLABLJFOBAB = component2;
			CeilingDetector component3 = base.GetComponent<CeilingDetector>();
			CharacterInput blabljfobab = this.BLABLJFOBAB;
			this.IAJKMPJGCNE = component3;
			bool flag;
			if (flag)
			{
				GameObject gameObject = base.gameObject;
				Debug.LogWarning("No character input script has been attached to this gameobject", gameObject);
			}
		}

		// Token: 0x060032BA RID: 12986 RVA: 0x00124958 File Offset: 0x00122B58
		[Token(Token = "0x60032BA")]
		[Address(RVA = "0xCE2430", Offset = "0xCE1830", VA = "0x10CE2430")]
		private void DLNGHEHMCHN()
		{
			Mover component = base.GetComponent<Mover>();
			this.NEMDOPNGLAK = component;
			Transform transform = base.transform;
			this.MELMJJADPFG = transform;
			CharacterInput component2 = base.GetComponent<CharacterInput>();
			this.BLABLJFOBAB = component2;
			CeilingDetector component3 = base.GetComponent<CeilingDetector>();
			CharacterInput blabljfobab = this.BLABLJFOBAB;
			this.IAJKMPJGCNE = component3;
			bool flag;
			if (flag)
			{
				GameObject gameObject = base.gameObject;
				Debug.LogWarning("", gameObject);
			}
		}

		// Token: 0x060032BB RID: 12987 RVA: 0x001249C0 File Offset: 0x00122BC0
		[Token(Token = "0x60032BB")]
		[Address(RVA = "0xCE4540", Offset = "0xCE3940", VA = "0x10CE4540")]
		public Vector3 GetMomentum()
		{
			if ("{il2cpp array field local1->}" != (ulong)0L)
			{
				Matrix4x4 matrix4x;
				float m = matrix4x.m01;
				float m2 = matrix4x.m02;
				float m3 = matrix4x.m03;
				Vector4 v;
				float z = v.z;
				this.m_CachedPtr = (IntPtr)z;
			}
			throw new NullReferenceException();
		}

		// Token: 0x060032BC RID: 12988 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60032BC")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "7")]
		protected virtual void FEKLDAMLADH()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060032BD RID: 12989 RVA: 0x00124A08 File Offset: 0x00122C08
		[Token(Token = "0x60032BD")]
		[Address(RVA = "0xCE7130", Offset = "0xCE6530", VA = "0x10CE7130")]
		private void Update()
		{
		}

		// Token: 0x060032BE RID: 12990 RVA: 0x00124A18 File Offset: 0x00122C18
		[Token(Token = "0x60032BE")]
		[Address(RVA = "0xCE0080", Offset = "0xCDF480", VA = "0x10CE0080")]
		private void ANJOMCKIGIM()
		{
		}

		// Token: 0x060032BF RID: 12991 RVA: 0x00124A28 File Offset: 0x00122C28
		[Token(Token = "0x60032BF")]
		[Address(RVA = "0xCE6AD0", Offset = "0xCE5ED0", VA = "0x10CE6AD0")]
		public void LEHIHBFJCMK(Vector3 ALDDMPIHIGO)
		{
			if (!this.useLocalMomentum)
			{
				return;
			}
			Matrix4x4 worldToLocalMatrix = this.MELMJJADPFG.worldToLocalMatrix;
			float m = worldToLocalMatrix.m01;
			float m2 = worldToLocalMatrix.m02;
			float m3 = worldToLocalMatrix.m03;
			Vector4 v;
			float z = v.z;
			this.DDGBFOPBLLE.z = z;
		}

		// Token: 0x060032C0 RID: 12992 RVA: 0x00124A84 File Offset: 0x00122C84
		[Token(Token = "0x60032C0")]
		[Address(RVA = "0xCE0080", Offset = "0xCDF480", VA = "0x10CE0080")]
		private void GFJMDEKKDNO()
		{
		}

		// Token: 0x060032C1 RID: 12993 RVA: 0x00124A94 File Offset: 0x00122C94
		[Token(Token = "0x60032C1")]
		[Address(RVA = "0xCE22B0", Offset = "0xCE16B0", VA = "0x10CE22B0", Slot = "8")]
		protected virtual Vector3 DGNPPIOHJGK()
		{
			/*
An exception occurred when decompiling this method (060032C1)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.Vector3 CMF.AdvancedWalkerController::DGNPPIOHJGK()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_5_2C, ldfld:float32(Vector3::z, ldloc:Vector3[exp:valuetype [UnityEngine.CoreModule]UnityEngine.Vector3&](var_4))); 	stloc:float32(var_7_35, ldfld:float32(Vector3::z, ldloc:Vector3[exp:valuetype [UnityEngine.CoreModule]UnityEngine.Vector3&](var_6))); 	stfld:native int(Object::m_CachedPtr, ldloc:AdvancedWalkerController[exp:Object](this), ldloc:float32[exp:native int](var_7_35)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
		}

		// Token: 0x060032C2 RID: 12994 RVA: 0x00124AE0 File Offset: 0x00122CE0
		[Token(Token = "0x60032C2")]
		[Address(RVA = "0xCE07D0", Offset = "0xCDFBD0", VA = "0x10CE07D0")]
		public bool BBFCEHBGCOM()
		{
			return this.PIAEBMEEEPC == AdvancedWalkerController.HGDEHFIFFPN.Grounded;
		}

		// Token: 0x060032C3 RID: 12995 RVA: 0x00124AF8 File Offset: 0x00122CF8
		[Token(Token = "0x60032C3")]
		[Address(RVA = "0xCE46D0", Offset = "0xCE3AD0", VA = "0x10CE46D0")]
		private bool HGLHEMICNKA()
		{
			Vector3 vector;
			float z = vector.z;
			float z2 = this.MELMJJADPFG.up.z;
			Vector3 vector2;
			float z3 = vector2.z;
			throw new NullReferenceException();
		}

		// Token: 0x060032C4 RID: 12996 RVA: 0x00124B2C File Offset: 0x00122D2C
		[Token(Token = "0x60032C4")]
		[Address(RVA = "0xCE8F20", Offset = "0xCE8320", VA = "0x10CE8F20", Slot = "9")]
		protected virtual Vector3 ONCKJJEDCFP()
		{
			bool flag;
			if (!flag)
			{
				float z = Vector3.zero.z;
				bool flag2;
				if (!flag2)
				{
					Vector3 vector;
					float z2 = vector.z;
					Vector3 vector2;
					float z3 = vector2.z;
					vector2.z = z3;
					float z4 = (vector2 * 0f).z;
					Vector3 vector3;
					vector3.x = z4;
					Vector3 vector4;
					float z5 = vector4.z;
					Vector3 vector5;
					float z6 = vector5.z;
					Vector3 vector6;
					float z7 = vector6.z;
				}
				Vector3 vector7;
				float z8 = vector7.z;
				Vector3 vector8;
				float z9 = vector8.z;
				Vector3 vector9;
				float z10 = vector9.z;
				vector9.z = z10;
				float z11 = (vector9 * 0f).z;
				Vector3 vector10;
				vector10.x = z11;
				float z12 = (vector10 + vector8).z;
			}
			float z13 = Vector3.zero.z;
			throw new NullReferenceException();
		}

		// Token: 0x060032C5 RID: 12997 RVA: 0x00124C0C File Offset: 0x00122E0C
		[Token(Token = "0x60032C5")]
		[Address(RVA = "0xCE7260", Offset = "0xCE6660", VA = "0x10CE7260")]
		private void MJBDIBPDGKG()
		{
			if (this.useLocalMomentum)
			{
				Matrix4x4 localToWorldMatrix = this.MELMJJADPFG.localToWorldMatrix;
				float m = localToWorldMatrix.m01;
				float m2 = localToWorldMatrix.m02;
				float m3 = localToWorldMatrix.m03;
				Vector4 v;
				float z = v.z;
				this.DDGBFOPBLLE.z = z;
			}
			Transform melmjjadpfg = this.MELMJJADPFG;
			float z2 = this.DDGBFOPBLLE.z;
			float z3 = melmjjadpfg.up.z;
			Vector3 vector;
			float z4 = vector.z;
			this.DDGBFOPBLLE.z = z4;
			if (this.useLocalMomentum)
			{
				Matrix4x4 worldToLocalMatrix = this.MELMJJADPFG.worldToLocalMatrix;
				float m4 = worldToLocalMatrix.m01;
				float m5 = worldToLocalMatrix.m02;
				float m6 = worldToLocalMatrix.m03;
				Vector4 v2;
				float z5 = v2.z;
				this.DDGBFOPBLLE.z = z5;
			}
		}

		// Token: 0x060032C6 RID: 12998 RVA: 0x00124CEC File Offset: 0x00122EEC
		[Token(Token = "0x60032C6")]
		[Address(RVA = "0xCE6650", Offset = "0xCE5A50", VA = "0x10CE6650")]
		private bool KLNIPNNOPLM()
		{
			Vector3 vector;
			float z = vector.z;
			float z2 = this.MELMJJADPFG.up.z;
			Vector3 vector2;
			float z3 = vector2.z;
			throw new NullReferenceException();
		}

		// Token: 0x060032C7 RID: 12999 RVA: 0x00124D20 File Offset: 0x00122F20
		[Token(Token = "0x60032C7")]
		[Address(RVA = "0xCE6A20", Offset = "0xCE5E20", VA = "0x10CE6A20")]
		private bool LCNABFHLCBO()
		{
			Vector3 vector;
			float z = vector.z;
			float z2 = this.MELMJJADPFG.up.z;
			Vector3 vector2;
			float z3 = vector2.z;
			throw new NullReferenceException();
		}

		// Token: 0x060032C8 RID: 13000 RVA: 0x00124D54 File Offset: 0x00122F54
		[Token(Token = "0x60032C8")]
		[Address(RVA = "0xCE6CE0", Offset = "0xCE60E0", VA = "0x10CE6CE0")]
		public void LFADDJLPKAO(Vector3 NEOBIAMIEKF)
		{
			if (this.useLocalMomentum)
			{
				Matrix4x4 localToWorldMatrix = this.MELMJJADPFG.localToWorldMatrix;
				float m = localToWorldMatrix.m01;
				float m2 = localToWorldMatrix.m02;
				float m3 = localToWorldMatrix.m03;
				Vector4 v;
				float z = v.z;
				this.DDGBFOPBLLE.z = z;
			}
			Vector3 vector;
			float z2 = vector.z;
			this.DDGBFOPBLLE.z = z2;
			if (this.useLocalMomentum)
			{
				Matrix4x4 worldToLocalMatrix = this.MELMJJADPFG.worldToLocalMatrix;
				float m4 = worldToLocalMatrix.m01;
				float m5 = worldToLocalMatrix.m02;
				float m6 = worldToLocalMatrix.m03;
				Vector4 v2;
				float z3 = v2.z;
				this.DDGBFOPBLLE.z = z3;
			}
		}

		// Token: 0x060032C9 RID: 13001 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60032C9")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "10")]
		protected virtual void AFGFPJLGMNJ()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060032CA RID: 13002 RVA: 0x00124E10 File Offset: 0x00123010
		[Token(Token = "0x60032CA")]
		[Address(RVA = "0xCE31F0", Offset = "0xCE25F0", VA = "0x10CE31F0")]
		private void EBAKCLKDODA()
		{
			Mover component = base.GetComponent<Mover>();
			this.NEMDOPNGLAK = component;
			Transform transform = base.transform;
			this.MELMJJADPFG = transform;
			CharacterInput component2 = base.GetComponent<CharacterInput>();
			this.BLABLJFOBAB = component2;
			CeilingDetector component3 = base.GetComponent<CeilingDetector>();
			CharacterInput blabljfobab = this.BLABLJFOBAB;
			this.IAJKMPJGCNE = component3;
			bool flag;
			if (flag)
			{
				GameObject gameObject = base.gameObject;
				Debug.LogWarning("CameraFilterPack/Edge_Edge_filter", gameObject);
			}
		}

		// Token: 0x060032CB RID: 13003 RVA: 0x00124E78 File Offset: 0x00123078
		[Token(Token = "0x60032CB")]
		[Address(RVA = "0xCE7D80", Offset = "0xCE7180", VA = "0x10CE7D80")]
		private void OJFAIFBJFJI()
		{
		}

		// Token: 0x060032CC RID: 13004 RVA: 0x00124E88 File Offset: 0x00123088
		[Token(Token = "0x60032CC")]
		[Address(RVA = "0xCE0400", Offset = "0xCDF800", VA = "0x10CE0400")]
		public void AddMomentum(Vector3 NEOBIAMIEKF)
		{
			if (this.useLocalMomentum)
			{
				Matrix4x4 localToWorldMatrix = this.MELMJJADPFG.localToWorldMatrix;
				float m = localToWorldMatrix.m01;
				float m2 = localToWorldMatrix.m02;
				float m3 = localToWorldMatrix.m03;
				Vector4 v;
				float z = v.z;
				this.DDGBFOPBLLE.z = z;
			}
			Vector3 vector;
			float z2 = vector.z;
			this.DDGBFOPBLLE.z = z2;
			if (this.useLocalMomentum)
			{
				Matrix4x4 worldToLocalMatrix = this.MELMJJADPFG.worldToLocalMatrix;
				float m4 = worldToLocalMatrix.m01;
				float m5 = worldToLocalMatrix.m02;
				float m6 = worldToLocalMatrix.m03;
				Vector4 v2;
				float z3 = v2.z;
				this.DDGBFOPBLLE.z = z3;
			}
		}

		// Token: 0x060032CD RID: 13005 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60032CD")]
		[Address(RVA = "0xCE2080", Offset = "0xCE1480", VA = "0x10CE2080", Slot = "11")]
		public virtual Vector3 CNJOMDFHGMA()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060032CE RID: 13006 RVA: 0x00124F44 File Offset: 0x00123144
		[Token(Token = "0x60032CE")]
		[Address(RVA = "0xCE0080", Offset = "0xCDF480", VA = "0x10CE0080")]
		private void OKDFBGINFBN()
		{
		}

		// Token: 0x060032CF RID: 13007 RVA: 0x00124F54 File Offset: 0x00123154
		[Token(Token = "0x60032CF")]
		[Address(RVA = "0xCE2D00", Offset = "0xCE2100", VA = "0x10CE2D00", Slot = "12")]
		protected virtual Vector3 EAAJAHEMDLE()
		{
			bool flag;
			if (!flag)
			{
				float z = Vector3.zero.z;
				bool flag2;
				if (!flag2)
				{
					Vector3 vector;
					float z2 = vector.z;
					Vector3 vector2;
					float z3 = vector2.z;
					vector2.z = z3;
					float z4 = (vector2 * 0f).z;
					Vector3 vector3;
					vector3.x = z4;
					Vector3 vector4;
					float z5 = vector4.z;
					Vector3 vector5;
					float z6 = vector5.z;
					Vector3 vector6;
					float z7 = vector6.z;
				}
				Vector3 vector7;
				float z8 = vector7.z;
				Vector3 vector8;
				float z9 = vector8.z;
				Vector3 vector9;
				float z10 = vector9.z;
				vector9.z = z10;
				float z11 = (vector9 * 0f).z;
				Vector3 vector10;
				vector10.x = z11;
				float z12 = (vector10 + vector8).z;
			}
			float z13 = Vector3.zero.z;
			throw new NullReferenceException();
		}

		// Token: 0x060032D0 RID: 13008 RVA: 0x00125034 File Offset: 0x00123234
		[Token(Token = "0x60032D0")]
		[Address(RVA = "0xCE6C30", Offset = "0xCE6030", VA = "0x10CE6C30")]
		private bool LEMEAFBMDLJ()
		{
			Vector3 vector;
			float z = vector.z;
			float z2 = this.MELMJJADPFG.up.z;
			Vector3 vector2;
			float z3 = vector2.z;
			throw new NullReferenceException();
		}

		// Token: 0x060032D1 RID: 13009 RVA: 0x00125068 File Offset: 0x00123268
		[Token(Token = "0x60032D1")]
		[Address(RVA = "0xCE7130", Offset = "0xCE6530", VA = "0x10CE7130")]
		private void LNELGMMGGKB()
		{
		}

		// Token: 0x060032D2 RID: 13010 RVA: 0x00125078 File Offset: 0x00123278
		[Token(Token = "0x60032D2")]
		[Address(RVA = "0xCE8920", Offset = "0xCE7D20", VA = "0x10CE8920")]
		private void OKCMHIPJDAC()
		{
			if (this.useLocalMomentum)
			{
				Matrix4x4 localToWorldMatrix = this.MELMJJADPFG.localToWorldMatrix;
				float m = localToWorldMatrix.m01;
				float m2 = localToWorldMatrix.m02;
				float m3 = localToWorldMatrix.m03;
				Vector4 v;
				float z = v.z;
				this.DDGBFOPBLLE.z = z;
			}
			Transform melmjjadpfg = this.MELMJJADPFG;
			float z2 = this.DDGBFOPBLLE.z;
			float z3 = melmjjadpfg.up.z;
			Vector3 vector;
			float z4 = vector.z;
			this.DDGBFOPBLLE.z = z4;
			if (this.useLocalMomentum)
			{
				Matrix4x4 worldToLocalMatrix = this.MELMJJADPFG.worldToLocalMatrix;
				float m4 = worldToLocalMatrix.m01;
				float m5 = worldToLocalMatrix.m02;
				float m6 = worldToLocalMatrix.m03;
				Vector4 v2;
				float z5 = v2.z;
				this.DDGBFOPBLLE.z = z5;
			}
		}

		// Token: 0x060032D3 RID: 13011 RVA: 0x00125158 File Offset: 0x00123358
		[Token(Token = "0x60032D3")]
		[Address(RVA = "0xCE6040", Offset = "0xCE5440", VA = "0x10CE6040")]
		public bool IsSliding()
		{
			return this.PIAEBMEEEPC == AdvancedWalkerController.HGDEHFIFFPN.Sliding;
		}

		// Token: 0x060032D4 RID: 13012 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60032D4")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "13")]
		protected virtual void FJCFBDBDPLC()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060032D5 RID: 13013 RVA: 0x00125170 File Offset: 0x00123370
		[Token(Token = "0x60032D5")]
		[Address(RVA = "0xCE9500", Offset = "0xCE8900", VA = "0x10CE9500")]
		private void POKLFIIOFNN()
		{
			if (this.useLocalMomentum)
			{
				Matrix4x4 localToWorldMatrix = this.MELMJJADPFG.localToWorldMatrix;
				float m = localToWorldMatrix.m01;
				float m2 = localToWorldMatrix.m02;
				float m3 = localToWorldMatrix.m03;
				Vector4 v;
				float z = v.z;
				this.DDGBFOPBLLE.z = z;
			}
			Transform melmjjadpfg = this.MELMJJADPFG;
			float z2 = this.DDGBFOPBLLE.z;
			float z3 = melmjjadpfg.up.z;
			Vector3 vector;
			float z4 = vector.z;
			this.DDGBFOPBLLE.z = z4;
			if (this.useLocalMomentum)
			{
				Matrix4x4 worldToLocalMatrix = this.MELMJJADPFG.worldToLocalMatrix;
				float m4 = worldToLocalMatrix.m01;
				float m5 = worldToLocalMatrix.m02;
				float m6 = worldToLocalMatrix.m03;
				Vector4 v2;
				float z5 = v2.z;
				this.DDGBFOPBLLE.z = z5;
			}
		}

		// Token: 0x060032D6 RID: 13014 RVA: 0x00125250 File Offset: 0x00123450
		[Token(Token = "0x60032D6")]
		[Address(RVA = "0xCE7DC0", Offset = "0xCE71C0", VA = "0x10CE7DC0")]
		public void NMFGFCDLHKN(Vector3 NEOBIAMIEKF)
		{
			if (this.useLocalMomentum)
			{
				Matrix4x4 localToWorldMatrix = this.MELMJJADPFG.localToWorldMatrix;
				float m = localToWorldMatrix.m01;
				float m2 = localToWorldMatrix.m02;
				float m3 = localToWorldMatrix.m03;
				Vector4 v;
				float z = v.z;
				this.DDGBFOPBLLE.z = z;
			}
			Vector3 vector;
			float z2 = vector.z;
			this.DDGBFOPBLLE.z = z2;
			if (this.useLocalMomentum)
			{
				Matrix4x4 worldToLocalMatrix = this.MELMJJADPFG.worldToLocalMatrix;
				float m4 = worldToLocalMatrix.m01;
				float m5 = worldToLocalMatrix.m02;
				float m6 = worldToLocalMatrix.m03;
				Vector4 v2;
				float z3 = v2.z;
				this.DDGBFOPBLLE.z = z3;
			}
		}

		// Token: 0x060032D7 RID: 13015 RVA: 0x0012530C File Offset: 0x0012350C
		[Token(Token = "0x60032D7")]
		[Address(RVA = "0xCE4D60", Offset = "0xCE4160", VA = "0x10CE4D60", Slot = "14")]
		protected virtual Vector3 ICKPJMBGGGO()
		{
			bool flag;
			if (!flag)
			{
				float z = Vector3.zero.z;
				bool flag2;
				if (!flag2)
				{
					Vector3 vector;
					float z2 = vector.z;
					Vector3 vector2;
					float z3 = vector2.z;
					vector2.z = z3;
					float z4 = (vector2 * 0f).z;
					Vector3 vector3;
					vector3.x = z4;
					Vector3 vector4;
					float z5 = vector4.z;
					Vector3 vector5;
					float z6 = vector5.z;
					Vector3 vector6;
					float z7 = vector6.z;
				}
				Vector3 vector7;
				float z8 = vector7.z;
				Vector3 vector8;
				float z9 = vector8.z;
				Vector3 vector9;
				float z10 = vector9.z;
				vector9.z = z10;
				float z11 = (vector9 * 0f).z;
				Vector3 vector10;
				vector10.x = z11;
				float z12 = (vector10 + vector8).z;
			}
			float z13 = Vector3.zero.z;
			throw new NullReferenceException();
		}

		// Token: 0x060032D8 RID: 13016 RVA: 0x001253EC File Offset: 0x001235EC
		[Token(Token = "0x60032D8")]
		[Address(RVA = "0xCE11E0", Offset = "0xCE05E0", VA = "0x10CE11E0")]
		private void BDNKGOEGILL()
		{
			if (this.useLocalMomentum)
			{
				Matrix4x4 localToWorldMatrix = this.MELMJJADPFG.localToWorldMatrix;
				float m = localToWorldMatrix.m01;
				float m2 = localToWorldMatrix.m02;
				float m3 = localToWorldMatrix.m03;
				Vector4 v;
				float z = v.z;
				this.DDGBFOPBLLE.z = z;
			}
			Transform melmjjadpfg = this.MELMJJADPFG;
			float z2 = this.DDGBFOPBLLE.z;
			Vector3 up = melmjjadpfg.up;
			float num = this.jumpSpeed;
			Vector3 vector;
			float z3 = vector.z;
			Vector3 vector2;
			float z4 = vector2.z;
			this.DDGBFOPBLLE.z = z4;
			float time = Time.time;
			Controller.OJKGBPPDEGI onJump = this.OnJump;
			this.NLOBJPHCDPH = true;
			if (onJump != 0)
			{
				Vector3 vector3;
				vector3.z = z3;
				onJump(vector3);
			}
			if (this.useLocalMomentum)
			{
				Matrix4x4 worldToLocalMatrix = this.MELMJJADPFG.worldToLocalMatrix;
				float m4 = worldToLocalMatrix.m01;
				float m5 = worldToLocalMatrix.m02;
				float m6 = worldToLocalMatrix.m03;
				Vector4 v2;
				float z5 = v2.z;
				this.DDGBFOPBLLE.z = z5;
			}
		}

		// Token: 0x060032D9 RID: 13017 RVA: 0x00125504 File Offset: 0x00123704
		[Token(Token = "0x60032D9")]
		[Address(RVA = "0xCE7540", Offset = "0xCE6940", VA = "0x10CE7540")]
		public void MMDIONEHFCH(Vector3 ALDDMPIHIGO)
		{
			if (!this.useLocalMomentum)
			{
				return;
			}
			Matrix4x4 worldToLocalMatrix = this.MELMJJADPFG.worldToLocalMatrix;
			float m = worldToLocalMatrix.m01;
			float m2 = worldToLocalMatrix.m02;
			float m3 = worldToLocalMatrix.m03;
			Vector4 v;
			float z = v.z;
			this.DDGBFOPBLLE.z = z;
		}

		// Token: 0x060032DA RID: 13018 RVA: 0x00125560 File Offset: 0x00123760
		[Token(Token = "0x60032DA")]
		[Address(RVA = "0xCE3E80", Offset = "0xCE3280", VA = "0x10CE3E80", Slot = "15")]
		protected virtual Vector3 GBMCHKEEACM()
		{
			bool flag;
			if (!flag)
			{
				float z = Vector3.zero.z;
				bool flag2;
				if (!flag2)
				{
					Vector3 vector;
					float z2 = vector.z;
					Vector3 vector2;
					float z3 = vector2.z;
					vector2.z = z3;
					float z4 = (vector2 * 0f).z;
					Vector3 vector3;
					vector3.x = z4;
					Vector3 vector4;
					float z5 = vector4.z;
					Vector3 vector5;
					float z6 = vector5.z;
					Vector3 vector6;
					float z7 = vector6.z;
				}
				Vector3 vector7;
				float z8 = vector7.z;
				Vector3 vector8;
				float z9 = vector8.z;
				Vector3 vector9;
				float z10 = vector9.z;
				vector9.z = z10;
				float z11 = (vector9 * 0f).z;
				Vector3 vector10;
				vector10.x = z11;
				float z12 = (vector10 + vector8).z;
			}
			float z13 = Vector3.zero.z;
			throw new NullReferenceException();
		}

		// Token: 0x060032DB RID: 13019 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60032DB")]
		[Address(RVA = "0xCE2080", Offset = "0xCE1480", VA = "0x10CE2080", Slot = "16")]
		public virtual Vector3 HJIBABBALJN()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060032DC RID: 13020 RVA: 0x00125640 File Offset: 0x00123840
		[Token(Token = "0x60032DC")]
		[Address(RVA = "0xCE1B50", Offset = "0xCE0F50", VA = "0x10CE1B50")]
		private void CDMFPPHLNDN()
		{
			if (this.PIAEBMEEEPC == AdvancedWalkerController.HGDEHFIFFPN.Grounded && !this.NLOBJPHCDPH)
			{
				this.OAHCDEPENGI();
				this.BDNKGOEGILL();
				this.PIAEBMEEEPC = (AdvancedWalkerController.HGDEHFIFFPN)((ulong)4L);
			}
		}

		// Token: 0x060032DD RID: 13021 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60032DD")]
		[Address(RVA = "0xCE2080", Offset = "0xCE1480", VA = "0x10CE2080", Slot = "17")]
		public virtual Vector3 GPGCMBDCFIB()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060032DE RID: 13022 RVA: 0x00125674 File Offset: 0x00123874
		[Token(Token = "0x60032DE")]
		[Address(RVA = "0xCE9410", Offset = "0xCE8810", VA = "0x10CE9410")]
		private bool PHAIFIFCOED()
		{
			Mover nemdopnglak = this.NEMDOPNGLAK;
			if (nemdopnglak.AOOIFMIKMDE)
			{
				Vector3 vector = nemdopnglak.IOIDHNDOFAB();
				Vector3 up = this.MELMJJADPFG.up;
				return typeof(Vector3).TypeHandle != null;
			}
			return true;
		}

		// Token: 0x060032DF RID: 13023 RVA: 0x001256B4 File Offset: 0x001238B4
		[Token(Token = "0x60032DF")]
		[Address(RVA = "0xCE6560", Offset = "0xCE5960", VA = "0x10CE6560")]
		private void KFKDIFCAKLK()
		{
			Mover component = base.GetComponent<Mover>();
			this.NEMDOPNGLAK = component;
			Transform transform = base.transform;
			this.MELMJJADPFG = transform;
			CharacterInput component2 = base.GetComponent<CharacterInput>();
			this.BLABLJFOBAB = component2;
			CeilingDetector component3 = base.GetComponent<CeilingDetector>();
			CharacterInput blabljfobab = this.BLABLJFOBAB;
			this.IAJKMPJGCNE = component3;
			bool flag;
			if (flag)
			{
				GameObject gameObject = base.gameObject;
				Debug.LogWarning("Prefab Name: ", gameObject);
			}
		}

		// Token: 0x060032E0 RID: 13024 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60032E0")]
		[Address(RVA = "0xCE2080", Offset = "0xCE1480", VA = "0x10CE2080", Slot = "18")]
		public virtual Vector3 GGCDHACLNKC()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060032E1 RID: 13025 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60032E1")]
		[Address(RVA = "0xCE2080", Offset = "0xCE1480", VA = "0x10CE2080", Slot = "19")]
		public virtual Vector3 FOBBDOOIPIG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060032E2 RID: 13026 RVA: 0x0012571C File Offset: 0x0012391C
		[Token(Token = "0x60032E2")]
		[Address(RVA = "0xCE5250", Offset = "0xCE4650", VA = "0x10CE5250")]
		private bool IDCNEOPFKAB()
		{
			Mover nemdopnglak = this.NEMDOPNGLAK;
			if (nemdopnglak.AOOIFMIKMDE)
			{
				Vector3 vector = nemdopnglak.IOIDHNDOFAB();
				Vector3 up = this.MELMJJADPFG.up;
				return typeof(Vector3).TypeHandle != null;
			}
			throw new NullReferenceException();
		}

		// Token: 0x060032E3 RID: 13027 RVA: 0x0012575C File Offset: 0x0012395C
		[Token(Token = "0x60032E3")]
		[Address(RVA = "0xCE80A0", Offset = "0xCE74A0", VA = "0x10CE80A0")]
		private void OAHCDEPENGI()
		{
			Vector3 vector;
			float z = vector.z;
			float z2 = this.MELMJJADPFG.up.z;
			Vector3 vector2;
			float z3 = vector2.z;
			Vector3 vector3;
			float z4 = vector3.z;
			Vector3 vector4;
			float z5 = vector4.z;
			Vector3 vector5;
			float z6 = vector5.z;
			Vector3 zero = Vector3.zero;
			float num = this.airControl;
			if (this.useLocalMomentum)
			{
				Matrix4x4 localToWorldMatrix = this.MELMJJADPFG.localToWorldMatrix;
				float m = localToWorldMatrix.m01;
				float m2 = localToWorldMatrix.m02;
				float m3 = localToWorldMatrix.m03;
				Vector4 v;
				float z7 = v.z;
				this.DDGBFOPBLLE.z = z7;
			}
			Vector3 vector6;
			float z8 = vector6.z;
			this.DDGBFOPBLLE.z = z8;
			if (this.useLocalMomentum)
			{
				Matrix4x4 worldToLocalMatrix = this.MELMJJADPFG.worldToLocalMatrix;
				float m4 = worldToLocalMatrix.m01;
				float m5 = worldToLocalMatrix.m02;
				float m6 = worldToLocalMatrix.m03;
				Vector4 v2;
				float z9 = v2.z;
				this.DDGBFOPBLLE.z = z9;
			}
		}

		// Token: 0x060032E4 RID: 13028 RVA: 0x00125868 File Offset: 0x00123A68
		[Token(Token = "0x60032E4")]
		[Address(RVA = "0xCE97E0", Offset = "0xCE8BE0", VA = "0x10CE97E0")]
		public void SetMomentum(Vector3 ALDDMPIHIGO)
		{
			if (!this.useLocalMomentum)
			{
				return;
			}
			Matrix4x4 worldToLocalMatrix = this.MELMJJADPFG.worldToLocalMatrix;
			float m = worldToLocalMatrix.m01;
			float m2 = worldToLocalMatrix.m02;
			float m3 = worldToLocalMatrix.m03;
			Vector4 v;
			float z = v.z;
			this.DDGBFOPBLLE.z = z;
		}

		// Token: 0x060032E5 RID: 13029 RVA: 0x001258C4 File Offset: 0x00123AC4
		[Token(Token = "0x60032E5")]
		[Address(RVA = "0x706700", Offset = "0x705B00", VA = "0x10706700")]
		private void AFBHPIKHCJB(Vector3 AGAPGBDHOBP)
		{
			if (this.OnLand != 0)
			{
			}
		}

		// Token: 0x060032E6 RID: 13030 RVA: 0x001258DC File Offset: 0x00123ADC
		[Token(Token = "0x60032E6")]
		[Address(RVA = "0xCE7170", Offset = "0xCE6570", VA = "0x10CE7170")]
		private void MCAELKNEMJF()
		{
			Mover component = base.GetComponent<Mover>();
			this.NEMDOPNGLAK = component;
			Transform transform = base.transform;
			this.MELMJJADPFG = transform;
			CharacterInput component2 = base.GetComponent<CharacterInput>();
			this.BLABLJFOBAB = component2;
			CeilingDetector component3 = base.GetComponent<CeilingDetector>();
			CharacterInput blabljfobab = this.BLABLJFOBAB;
			this.IAJKMPJGCNE = component3;
			bool flag;
			if (flag)
			{
				GameObject gameObject = base.gameObject;
				Debug.LogWarning("NetworkManager", gameObject);
			}
		}

		// Token: 0x060032E7 RID: 13031 RVA: 0x00125944 File Offset: 0x00123B44
		[Token(Token = "0x60032E7")]
		[Address(RVA = "0xCE2520", Offset = "0xCE1920", VA = "0x10CE2520")]
		public Vector3 DMGGNJDKBAA()
		{
			if ("{il2cpp array field local1->}" != (ulong)0L)
			{
				Matrix4x4 matrix4x;
				float m = matrix4x.m01;
				float m2 = matrix4x.m02;
				float m3 = matrix4x.m03;
				Vector4 v;
				float z = v.z;
				this.m_CachedPtr = (IntPtr)z;
			}
			throw new NullReferenceException();
		}

		// Token: 0x060032E8 RID: 13032 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60032E8")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "20")]
		protected virtual void CGIOCMHBJKL()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060032E9 RID: 13033 RVA: 0x0012598C File Offset: 0x00123B8C
		[Token(Token = "0x60032E9")]
		[Address(RVA = "0xCE5620", Offset = "0xCE4A20", VA = "0x10CE5620")]
		private void ILKEEBGAHPI()
		{
			for (;;)
			{
				if (this.useLocalMomentum)
				{
					Matrix4x4 localToWorldMatrix = this.MELMJJADPFG.localToWorldMatrix;
					float m = localToWorldMatrix.m01;
					float m2 = localToWorldMatrix.m02;
					float m3 = localToWorldMatrix.m03;
					Vector4 v;
					float z = v.z;
					this.DDGBFOPBLLE.z = z;
				}
				float z2 = Vector3.zero.z;
				Vector3 zero = Vector3.zero;
				float z3 = this.DDGBFOPBLLE.z;
				float z4 = Vector3.zero.z;
				bool flag;
				if (flag)
				{
					Transform melmjjadpfg = this.MELMJJADPFG;
					float z5 = this.DDGBFOPBLLE.z;
					float z6 = melmjjadpfg.up.z;
					Vector3 vector;
					float z7 = vector.z;
					Vector3 vector2;
					float z8 = vector2.z;
				}
				Vector3 up = this.MELMJJADPFG.up;
				float num = this.gravity;
				Vector3 vector3;
				float z9 = vector3.z;
				float deltaTime = Time.deltaTime;
				vector3.z = z9;
				float z10 = (vector3 * 0f).z;
				Vector3 vector4;
				vector4.x = z10;
				if (this.PIAEBMEEEPC != AdvancedWalkerController.HGDEHFIFFPN.Grounded)
				{
					goto IL_11F;
				}
				float z11 = Vector3.zero.z;
				if (this.PIAEBMEEEPC != AdvancedWalkerController.HGDEHFIFFPN.Grounded)
				{
					goto IL_11F;
				}
				IL_13E:
				float num2 = this.groundFriction;
				float deltaTime2 = Time.deltaTime;
				float z12 = Vector3.zero.z;
				Vector3 vector5;
				float z13 = vector5.z;
				AdvancedWalkerController.HGDEHFIFFPN piaebmeeepc = this.PIAEBMEEEPC;
				this.DDGBFOPBLLE.z = z13;
				if (piaebmeeepc != AdvancedWalkerController.HGDEHFIFFPN.Sliding)
				{
					continue;
				}
				Vector3 vector6 = this.NEMDOPNGLAK.IOIDHNDOFAB();
				Vector3 vector7;
				float z14 = vector7.z;
				this.DDGBFOPBLLE.z = z14;
				if (this.PIAEBMEEEPC == AdvancedWalkerController.HGDEHFIFFPN.Sliding)
				{
					break;
				}
				continue;
				IL_11F:
				float num3 = this.airFriction;
				float deltaTime3 = Time.deltaTime;
				float z15 = Vector3.zero.z;
				goto IL_13E;
			}
			Vector3 up2 = this.MELMJJADPFG.up;
			Vector3 vector8;
			float z16 = vector8.z;
			float z17 = this.NEMDOPNGLAK.IOIDHNDOFAB().z;
			Vector3 vector9;
			float z18 = vector9.z;
			float z19 = this.DDGBFOPBLLE.z;
			float num4 = this.slideGravity;
			Vector3 vector10;
			float z20 = vector10.z;
			Vector3 vector11;
			vector11.x = z20;
			vector11.z = z18;
			Vector3 vector12 = vector11 * 0f;
			float z21 = vector12.z;
			float deltaTime4 = Time.deltaTime;
			vector12.z = z21;
			float z22 = (vector12 * 0f).z;
			Vector3 vector13;
			vector13.x = z22;
			Vector3 vector14;
			float z23 = vector14.z;
			this.DDGBFOPBLLE.z = z23;
			if (this.PIAEBMEEEPC == AdvancedWalkerController.HGDEHFIFFPN.Jumping)
			{
				Transform melmjjadpfg2 = this.MELMJJADPFG;
				float z24 = this.DDGBFOPBLLE.z;
				float z25 = melmjjadpfg2.up.z;
				Vector3 vector15;
				float z26 = vector15.z;
				Transform melmjjadpfg3 = this.MELMJJADPFG;
				this.DDGBFOPBLLE.z = z26;
				Vector3 up3 = melmjjadpfg3.up;
				float num5 = this.jumpSpeed;
				Vector3 vector16;
				float z27 = vector16.z;
				Vector3 vector17;
				float z28 = vector17.z;
				this.DDGBFOPBLLE.z = z28;
			}
			if (this.useLocalMomentum)
			{
				Matrix4x4 worldToLocalMatrix = this.MELMJJADPFG.worldToLocalMatrix;
				float m4 = worldToLocalMatrix.m01;
				float m5 = worldToLocalMatrix.m02;
				float m6 = worldToLocalMatrix.m03;
				Vector4 v2;
				float z29 = v2.z;
				this.DDGBFOPBLLE.z = z29;
			}
		}

		// Token: 0x060032EA RID: 13034 RVA: 0x00125CE0 File Offset: 0x00123EE0
		[Token(Token = "0x60032EA")]
		[Address(RVA = "0xCE3600", Offset = "0xCE2A00", VA = "0x10CE3600")]
		private void FFKKMEHBBLI()
		{
			Vector3 vector;
			float z = vector.z;
			float z2 = this.MELMJJADPFG.up.z;
			Vector3 vector2;
			float z3 = vector2.z;
			Vector3 vector3;
			float z4 = vector3.z;
			Vector3 vector4;
			float z5 = vector4.z;
			Vector3 vector5;
			float z6 = vector5.z;
			Vector3 zero = Vector3.zero;
			float num = this.airControl;
			if (this.useLocalMomentum)
			{
				Matrix4x4 localToWorldMatrix = this.MELMJJADPFG.localToWorldMatrix;
				float m = localToWorldMatrix.m01;
				float m2 = localToWorldMatrix.m02;
				float m3 = localToWorldMatrix.m03;
				Vector4 v;
				float z7 = v.z;
				this.DDGBFOPBLLE.z = z7;
			}
			Vector3 vector6;
			float z8 = vector6.z;
			this.DDGBFOPBLLE.z = z8;
			if (this.useLocalMomentum)
			{
				Matrix4x4 worldToLocalMatrix = this.MELMJJADPFG.worldToLocalMatrix;
				float m4 = worldToLocalMatrix.m01;
				float m5 = worldToLocalMatrix.m02;
				float m6 = worldToLocalMatrix.m03;
				Vector4 v2;
				float z9 = v2.z;
				this.DDGBFOPBLLE.z = z9;
			}
		}

		// Token: 0x060032EB RID: 13035 RVA: 0x00125DEC File Offset: 0x00123FEC
		[Token(Token = "0x60032EB")]
		[Address(RVA = "0xCE33D0", Offset = "0xCE27D0", VA = "0x10CE33D0")]
		private bool ENKIJGNMOKG()
		{
			Vector3 vector;
			float z = vector.z;
			float z2 = this.MELMJJADPFG.up.z;
			Vector3 vector2;
			float z3 = vector2.z;
			throw new NullReferenceException();
		}

		// Token: 0x060032EC RID: 13036 RVA: 0x00125E20 File Offset: 0x00124020
		[Token(Token = "0x60032EC")]
		[Address(RVA = "0xCE4780", Offset = "0xCE3B80", VA = "0x10CE4780", Slot = "21")]
		protected virtual Vector3 HHKLBPICNBG()
		{
			bool flag;
			if (!flag)
			{
				float z = Vector3.zero.z;
				bool flag2;
				if (!flag2)
				{
					Vector3 vector;
					float z2 = vector.z;
					Vector3 vector2;
					float z3 = vector2.z;
					vector2.z = z3;
					float z4 = (vector2 * 0f).z;
					Vector3 vector3;
					vector3.x = z4;
					Vector3 vector4;
					float z5 = vector4.z;
					Vector3 vector5;
					float z6 = vector5.z;
					Vector3 vector6;
					float z7 = vector6.z;
				}
				Vector3 vector7;
				float z8 = vector7.z;
				Vector3 vector8;
				float z9 = vector8.z;
				Vector3 vector9;
				float z10 = vector9.z;
				vector9.z = z10;
				float z11 = (vector9 * 0f).z;
				Vector3 vector10;
				vector10.x = z11;
				float z12 = (vector10 + vector8).z;
			}
			float z13 = Vector3.zero.z;
			throw new NullReferenceException();
		}

		// Token: 0x060032ED RID: 13037 RVA: 0x00125F00 File Offset: 0x00124100
		[Token(Token = "0x60032ED")]
		[Address(RVA = "0xCDFA30", Offset = "0xCDEE30", VA = "0x10CDFA30")]
		private void AIIDJIFINDE()
		{
			if (this.useLocalMomentum)
			{
				Matrix4x4 localToWorldMatrix = this.MELMJJADPFG.localToWorldMatrix;
				float m = localToWorldMatrix.m01;
				float m2 = localToWorldMatrix.m02;
				float m3 = localToWorldMatrix.m03;
				Vector4 v;
				float z = v.z;
				this.DDGBFOPBLLE.z = z;
			}
			Transform melmjjadpfg = this.MELMJJADPFG;
			float z2 = this.DDGBFOPBLLE.z;
			Vector3 up = melmjjadpfg.up;
			float num = this.jumpSpeed;
			Vector3 vector;
			float z3 = vector.z;
			Vector3 vector2;
			float z4 = vector2.z;
			this.DDGBFOPBLLE.z = z4;
			float time = Time.time;
			Controller.OJKGBPPDEGI onJump = this.OnJump;
			this.NLOBJPHCDPH = false;
			if (onJump != 0)
			{
				Vector3 vector3;
				vector3.z = z3;
				onJump(vector3);
			}
			if (this.useLocalMomentum)
			{
				Matrix4x4 worldToLocalMatrix = this.MELMJJADPFG.worldToLocalMatrix;
				float m4 = worldToLocalMatrix.m01;
				float m5 = worldToLocalMatrix.m02;
				float m6 = worldToLocalMatrix.m03;
				Vector4 v2;
				float z5 = v2.z;
				this.DDGBFOPBLLE.z = z5;
			}
		}

		// Token: 0x060032EE RID: 13038 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60032EE")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "22")]
		protected virtual void FKFPJFGCBAN()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060032EF RID: 13039 RVA: 0x00126018 File Offset: 0x00124218
		[Token(Token = "0x60032EF")]
		[Address(RVA = "0xCE3480", Offset = "0xCE2880", VA = "0x10CE3480", Slot = "23")]
		protected virtual Vector3 EOOLEDEPENG()
		{
			/*
An exception occurred when decompiling this method (060032EF)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.Vector3 CMF.AdvancedWalkerController::EOOLEDEPENG()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_5_2C, ldfld:float32(Vector3::z, ldloc:Vector3[exp:valuetype [UnityEngine.CoreModule]UnityEngine.Vector3&](var_4))); 	stloc:float32(var_7_35, ldfld:float32(Vector3::z, ldloc:Vector3[exp:valuetype [UnityEngine.CoreModule]UnityEngine.Vector3&](var_6))); 	stfld:native int(Object::m_CachedPtr, ldloc:AdvancedWalkerController[exp:Object](this), ldloc:float32[exp:native int](var_7_35)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
		}

		// Token: 0x060032F0 RID: 13040 RVA: 0x00126064 File Offset: 0x00124264
		[Token(Token = "0x60032F0")]
		[Address(RVA = "0xCE32E0", Offset = "0xCE26E0", VA = "0x10CE32E0")]
		private void EIIAKLFLEPN()
		{
			Mover component = base.GetComponent<Mover>();
			this.NEMDOPNGLAK = component;
			Transform transform = base.transform;
			this.MELMJJADPFG = transform;
			CharacterInput component2 = base.GetComponent<CharacterInput>();
			this.BLABLJFOBAB = component2;
			CeilingDetector component3 = base.GetComponent<CeilingDetector>();
			CharacterInput blabljfobab = this.BLABLJFOBAB;
			this.IAJKMPJGCNE = component3;
			bool flag;
			if (flag)
			{
				GameObject gameObject = base.gameObject;
				Debug.LogWarning("System.Void Actor::SetPlayerName(System.Int32)", gameObject);
			}
		}

		// Token: 0x060032F1 RID: 13041 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60032F1")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "24")]
		protected virtual void MOBAKEGCMMG()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060032F2 RID: 13042 RVA: 0x001260CC File Offset: 0x001242CC
		[Token(Token = "0x60032F2")]
		[Address(RVA = "0x706700", Offset = "0x705B00", VA = "0x10706700")]
		private void JAHCLJKDFAG(Vector3 AGAPGBDHOBP)
		{
			if (this.OnLand != 0)
			{
			}
		}

		// Token: 0x060032F3 RID: 13043 RVA: 0x001260E4 File Offset: 0x001242E4
		[Token(Token = "0x60032F3")]
		[Address(RVA = "0xCE16C0", Offset = "0xCE0AC0", VA = "0x10CE16C0")]
		private AdvancedWalkerController.HGDEHFIFFPN CAHKKHBMAPO()
		{
			int num;
			AdvancedWalkerController.HGDEHFIFFPN piaebmeeepc;
			Mover nemdopnglak;
			for (;;)
			{
				if (!this.LCNABFHLCBO())
				{
				}
				Vector3 vector;
				float z = vector.z;
				float z2 = this.MELMJJADPFG.up.z;
				num = 0;
				if (!this.NEMDOPNGLAK.AOOIFMIKMDE)
				{
				}
				bool flag = this.PHAIFIFCOED();
				piaebmeeepc = this.PIAEBMEEEPC;
				if (piaebmeeepc == AdvancedWalkerController.HGDEHFIFFPN.Grounded)
				{
					goto IL_15D;
				}
				if (piaebmeeepc != AdvancedWalkerController.HGDEHFIFFPN.Falling)
				{
					if (piaebmeeepc != AdvancedWalkerController.HGDEHFIFFPN.Sliding)
					{
						break;
					}
					if (num != 0)
					{
						goto IL_180;
					}
					if ((this.NEMDOPNGLAK.AOOIFMIKMDE ? 1 : 0) == num)
					{
						continue;
					}
					if (2 != 0)
					{
						return AdvancedWalkerController.HGDEHFIFFPN.Sliding;
					}
				}
				else
				{
					if (num != 0)
					{
						return AdvancedWalkerController.HGDEHFIFFPN.Rising;
					}
					nemdopnglak = this.NEMDOPNGLAK;
					if ((nemdopnglak.AOOIFMIKMDE ? 1 : 0) == num)
					{
						continue;
					}
					if (1 != 0)
					{
						goto IL_13D;
					}
				}
				float z3 = this.DDGBFOPBLLE.z;
				nemdopnglak.m_CachedPtr = (IntPtr)z3;
				if (0 != 0)
				{
					goto IL_13D;
				}
			}
			if (piaebmeeepc != AdvancedWalkerController.HGDEHFIFFPN.Rising)
			{
				if (piaebmeeepc == AdvancedWalkerController.HGDEHFIFFPN.Jumping)
				{
					if (Time.time > this.jumpDuration)
					{
						return AdvancedWalkerController.HGDEHFIFFPN.Rising;
					}
					CeilingDetector iajkmpjgcne = this.IAJKMPJGCNE;
					bool flag2;
					if (!flag2 || !this.IAJKMPJGCNE.GEPOMNPPCME)
					{
						return AdvancedWalkerController.HGDEHFIFFPN.Jumping;
					}
					goto IL_D6;
				}
			}
			else if (num == 0)
			{
				if (((this.NEMDOPNGLAK.AOOIFMIKMDE ? 1 : 0) != num && 4 != 0) || 4 != 0)
				{
					return AdvancedWalkerController.HGDEHFIFFPN.Sliding;
				}
			}
			else
			{
				CeilingDetector iajkmpjgcne2 = this.IAJKMPJGCNE;
				bool flag3;
				if (flag3 && this.IAJKMPJGCNE.GEPOMNPPCME)
				{
					goto IL_D6;
				}
				return AdvancedWalkerController.HGDEHFIFFPN.Rising;
			}
			return AdvancedWalkerController.HGDEHFIFFPN.Falling;
			IL_D6:
			this.IHEMANOMHBJ();
			return AdvancedWalkerController.HGDEHFIFFPN.Falling;
			IL_13D:
			float z4 = this.DDGBFOPBLLE.z;
			nemdopnglak.m_CachedPtr = (IntPtr)z4;
			Vector3 agapgbdhobp;
			this.AFBHPIKHCJB(agapgbdhobp);
			return AdvancedWalkerController.HGDEHFIFFPN.Sliding;
			IL_15D:
			if (num == 0)
			{
				if ((this.NEMDOPNGLAK.AOOIFMIKMDE ? 1 : 0) != num)
				{
					while (1 != 0)
					{
					}
				}
				this.OAHCDEPENGI();
				return AdvancedWalkerController.HGDEHFIFFPN.Falling;
			}
			IL_180:
			this.OAHCDEPENGI();
			return AdvancedWalkerController.HGDEHFIFFPN.Rising;
		}

		// Token: 0x060032F4 RID: 13044 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60032F4")]
		[Address(RVA = "0xCE46B0", Offset = "0xCE3AB0", VA = "0x10CE46B0", Slot = "4")]
		public override Vector3 GetVelocity()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060032F5 RID: 13045 RVA: 0x00126280 File Offset: 0x00124480
		[Token(Token = "0x60032F5")]
		[Address(RVA = "0xCE8C00", Offset = "0xCE8000", VA = "0x10CE8C00")]
		private void OMGCDCLHCLM()
		{
			this.NEMDOPNGLAK.CIKCKHIPEGP();
			AdvancedWalkerController.HGDEHFIFFPN piaebmeeepc = this.DOBHPMPIJPI();
			this.PIAEBMEEEPC = piaebmeeepc;
			this.BBPIDMLJONG();
			if (this.PIAEBMEEEPC == AdvancedWalkerController.HGDEHFIFFPN.Grounded)
			{
				this.OAHCDEPENGI();
				this.BDNKGOEGILL();
				this.PIAEBMEEEPC = (AdvancedWalkerController.HGDEHFIFFPN)((ulong)4L);
			}
			if (this.useLocalMomentum)
			{
				Matrix4x4 localToWorldMatrix = this.MELMJJADPFG.localToWorldMatrix;
				float m = localToWorldMatrix.m01;
				float m2 = localToWorldMatrix.m02;
				float m3 = localToWorldMatrix.m03;
				Vector4 v;
				Vector3 vector = v;
			}
			Mover nemdopnglak = this.NEMDOPNGLAK;
			Vector3 vector2;
			float z = vector2.z;
			Mover nemdopnglak2 = this.NEMDOPNGLAK;
			float z2;
			this.BPDGLGBCPFC.z = z2;
			CeilingDetector iajkmpjgcne = this.IAJKMPJGCNE;
			Vector3 vector3;
			float z3 = vector3.z;
			this.HIEBFFJEKDH.z = z3;
			bool flag;
			if (flag)
			{
				this.IAJKMPJGCNE.NOBPABNEEMK();
			}
		}

		// Token: 0x060032F6 RID: 13046 RVA: 0x00126358 File Offset: 0x00124558
		[Token(Token = "0x60032F6")]
		[Address(RVA = "0xCE7D80", Offset = "0xCE7180", VA = "0x10CE7D80")]
		private void NJBLDKFGIEA()
		{
		}

		// Token: 0x060032F7 RID: 13047 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60032F7")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "25")]
		protected virtual void DICPBMAAEGC()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x060032F8 RID: 13048 RVA: 0x00126368 File Offset: 0x00124568
		[Token(Token = "0x60032F8")]
		[Address(RVA = "0xCE7960", Offset = "0xCE6D60", VA = "0x10CE7960")]
		private AdvancedWalkerController.HGDEHFIFFPN NEHNGGJIINB()
		{
			int num;
			AdvancedWalkerController.HGDEHFIFFPN piaebmeeepc;
			Mover nemdopnglak;
			for (;;)
			{
				float z = this.DDGBFOPBLLE.z;
				if (this.useLocalMomentum)
				{
					Matrix4x4 localToWorldMatrix = this.MELMJJADPFG.localToWorldMatrix;
					float m = localToWorldMatrix.m01;
					float m2 = localToWorldMatrix.m02;
					float m3 = localToWorldMatrix.m03;
					Vector4 v;
					Vector3 vector = v;
				}
				float z2 = this.MELMJJADPFG.up.z;
				Vector3 vector2;
				float z3 = vector2.z;
				Vector3 vector3;
				float z4 = vector3.z;
				float z5 = this.MELMJJADPFG.up.z;
				num = 0;
				if (!this.NEMDOPNGLAK.AOOIFMIKMDE)
				{
				}
				bool flag = this.PHAIFIFCOED();
				piaebmeeepc = this.PIAEBMEEEPC;
				if (piaebmeeepc != AdvancedWalkerController.HGDEHFIFFPN.Grounded)
				{
					if (piaebmeeepc != AdvancedWalkerController.HGDEHFIFFPN.Falling)
					{
						break;
					}
					if (num != 0)
					{
						return AdvancedWalkerController.HGDEHFIFFPN.Sliding;
					}
					nemdopnglak = this.NEMDOPNGLAK;
					if ((nemdopnglak.AOOIFMIKMDE ? 1 : 0) != num)
					{
						if (6 == 0)
						{
							goto Block_12;
						}
						goto IL_150;
					}
					else if (1 != 0)
					{
						goto IL_150;
					}
					goto IL_171;
					IL_150:
					float z6 = this.DDGBFOPBLLE.z;
					nemdopnglak.m_CachedPtr = (IntPtr)z6;
					Vector3 agapgbdhobp;
					this.AFBHPIKHCJB(agapgbdhobp);
				}
				IL_171:
				if (num != 0)
				{
					goto IL_190;
				}
				if ((this.NEMDOPNGLAK.AOOIFMIKMDE ? 1 : 0) == num)
				{
					goto Block_14;
				}
			}
			if (piaebmeeepc != (AdvancedWalkerController.HGDEHFIFFPN)5)
			{
				return (AdvancedWalkerController.HGDEHFIFFPN)7;
			}
			if (num == 0)
			{
				Mover nemdopnglak2 = this.NEMDOPNGLAK;
				if ((nemdopnglak2.AOOIFMIKMDE ? 1 : 0) != num)
				{
					if (7 == 0)
					{
						float z7 = this.DDGBFOPBLLE.z;
						nemdopnglak2.m_CachedPtr = (IntPtr)z7;
						Vector3 agapgbdhobp2;
						this.AFBHPIKHCJB(agapgbdhobp2);
						return AdvancedWalkerController.HGDEHFIFFPN.Sliding;
					}
					return AdvancedWalkerController.HGDEHFIFFPN.Sliding;
				}
				else
				{
					if (1 == 0)
					{
						return AdvancedWalkerController.HGDEHFIFFPN.Jumping;
					}
					return AdvancedWalkerController.HGDEHFIFFPN.Sliding;
				}
			}
			else
			{
				CeilingDetector iajkmpjgcne = this.IAJKMPJGCNE;
				bool flag2;
				if (flag2 && this.IAJKMPJGCNE.GEPOMNPPCME)
				{
					this.POKLFIIOFNN();
					return AdvancedWalkerController.HGDEHFIFFPN.Rising;
				}
				return (AdvancedWalkerController.HGDEHFIFFPN)6;
			}
			Block_12:
			float z8 = this.DDGBFOPBLLE.z;
			nemdopnglak.m_CachedPtr = (IntPtr)z8;
			return AdvancedWalkerController.HGDEHFIFFPN.Sliding;
			Block_14:
			this.OAHCDEPENGI();
			return (AdvancedWalkerController.HGDEHFIFFPN)5;
			IL_190:
			this.OAHCDEPENGI();
			return AdvancedWalkerController.HGDEHFIFFPN.Rising;
		}

		// Token: 0x060032F9 RID: 13049 RVA: 0x00126514 File Offset: 0x00124714
		[Token(Token = "0x60032F9")]
		[Address(RVA = "0xCE07D0", Offset = "0xCDFBD0", VA = "0x10CE07D0")]
		public bool FEFCMNBBAIF()
		{
			return this.PIAEBMEEEPC == AdvancedWalkerController.HGDEHFIFFPN.Grounded;
		}

		// Token: 0x060032FA RID: 13050 RVA: 0x0012652C File Offset: 0x0012472C
		[Token(Token = "0x60032FA")]
		[Address(RVA = "0xCE1B90", Offset = "0xCE0F90", VA = "0x10CE1B90", Slot = "26")]
		protected virtual Vector3 CGJFMNOGMLN()
		{
			bool flag;
			if (!flag)
			{
				float z = Vector3.zero.z;
				bool flag2;
				if (!flag2)
				{
					Vector3 vector;
					float z2 = vector.z;
					Vector3 vector2;
					float z3 = vector2.z;
					vector2.z = z3;
					float z4 = (vector2 * 0f).z;
					Vector3 vector3;
					vector3.x = z4;
					Vector3 vector4;
					float z5 = vector4.z;
					Vector3 vector5;
					float z6 = vector5.z;
					Vector3 vector6;
					float z7 = vector6.z;
				}
				Vector3 vector7;
				float z8 = vector7.z;
				Vector3 vector8;
				float z9 = vector8.z;
				Vector3 vector9;
				float z10 = vector9.z;
				vector9.z = z10;
				float z11 = (vector9 * 0f).z;
				Vector3 vector10;
				vector10.x = z11;
				float z12 = (vector10 + vector8).z;
			}
			float z13 = Vector3.zero.z;
			throw new NullReferenceException();
		}

		// Token: 0x060032FB RID: 13051 RVA: 0x0012660C File Offset: 0x0012480C
		[Token(Token = "0x60032FB")]
		[Address(RVA = "0xCE07E0", Offset = "0xCDFBE0", VA = "0x10CE07E0")]
		private void BBPIDMLJONG()
		{
			for (;;)
			{
				if (this.useLocalMomentum)
				{
					Matrix4x4 localToWorldMatrix = this.MELMJJADPFG.localToWorldMatrix;
					float m = localToWorldMatrix.m01;
					float m2 = localToWorldMatrix.m02;
					float m3 = localToWorldMatrix.m03;
					Vector4 v;
					float z = v.z;
					this.DDGBFOPBLLE.z = z;
				}
				float z2 = Vector3.zero.z;
				Vector3 zero = Vector3.zero;
				float z3 = this.DDGBFOPBLLE.z;
				float z4 = Vector3.zero.z;
				bool flag;
				if (flag)
				{
					Transform melmjjadpfg = this.MELMJJADPFG;
					float z5 = this.DDGBFOPBLLE.z;
					float z6 = melmjjadpfg.up.z;
					Vector3 vector;
					float z7 = vector.z;
					Vector3 vector2;
					float z8 = vector2.z;
				}
				Vector3 up = this.MELMJJADPFG.up;
				float num = this.gravity;
				Vector3 vector3;
				float z9 = vector3.z;
				float deltaTime = Time.deltaTime;
				vector3.z = z9;
				float z10 = (vector3 * 0f).z;
				Vector3 vector4;
				vector4.x = z10;
				if (this.PIAEBMEEEPC != AdvancedWalkerController.HGDEHFIFFPN.Grounded)
				{
					goto IL_11F;
				}
				float z11 = Vector3.zero.z;
				if (this.PIAEBMEEEPC != AdvancedWalkerController.HGDEHFIFFPN.Grounded)
				{
					goto IL_11F;
				}
				IL_13E:
				float num2 = this.groundFriction;
				float deltaTime2 = Time.deltaTime;
				float z12 = Vector3.zero.z;
				Vector3 vector5;
				float z13 = vector5.z;
				AdvancedWalkerController.HGDEHFIFFPN piaebmeeepc = this.PIAEBMEEEPC;
				this.DDGBFOPBLLE.z = z13;
				if (piaebmeeepc != AdvancedWalkerController.HGDEHFIFFPN.Sliding)
				{
					continue;
				}
				Vector3 vector6 = this.NEMDOPNGLAK.IOIDHNDOFAB();
				Vector3 vector7;
				float z14 = vector7.z;
				this.DDGBFOPBLLE.z = z14;
				if (this.PIAEBMEEEPC == AdvancedWalkerController.HGDEHFIFFPN.Grounded)
				{
					break;
				}
				continue;
				IL_11F:
				float num3 = this.airFriction;
				float deltaTime3 = Time.deltaTime;
				float z15 = Vector3.zero.z;
				goto IL_13E;
			}
			Vector3 up2 = this.MELMJJADPFG.up;
			Vector3 vector8;
			float z16 = vector8.z;
			float z17 = this.NEMDOPNGLAK.IOIDHNDOFAB().z;
			Vector3 vector9;
			float z18 = vector9.z;
			float z19 = this.DDGBFOPBLLE.z;
			float num4 = this.slideGravity;
			Vector3 vector10;
			float z20 = vector10.z;
			Vector3 vector11;
			vector11.x = z20;
			vector11.z = z18;
			Vector3 vector12 = vector11 * 0f;
			float z21 = vector12.z;
			float deltaTime4 = Time.deltaTime;
			vector12.z = z21;
			float z22 = (vector12 * 0f).z;
			Vector3 vector13;
			vector13.x = z22;
			Vector3 vector14;
			float z23 = vector14.z;
			this.DDGBFOPBLLE.z = z23;
			if (this.PIAEBMEEEPC == AdvancedWalkerController.HGDEHFIFFPN.Jumping)
			{
				Transform melmjjadpfg2 = this.MELMJJADPFG;
				float z24 = this.DDGBFOPBLLE.z;
				float z25 = melmjjadpfg2.up.z;
				Vector3 vector15;
				float z26 = vector15.z;
				Transform melmjjadpfg3 = this.MELMJJADPFG;
				this.DDGBFOPBLLE.z = z26;
				Vector3 up3 = melmjjadpfg3.up;
				float num5 = this.jumpSpeed;
				Vector3 vector16;
				float z27 = vector16.z;
				Vector3 vector17;
				float z28 = vector17.z;
				this.DDGBFOPBLLE.z = z28;
			}
			if (this.useLocalMomentum)
			{
				Matrix4x4 worldToLocalMatrix = this.MELMJJADPFG.worldToLocalMatrix;
				float m4 = worldToLocalMatrix.m01;
				float m5 = worldToLocalMatrix.m02;
				float m6 = worldToLocalMatrix.m03;
				Vector4 v2;
				float z29 = v2.z;
				this.DDGBFOPBLLE.z = z29;
			}
		}

		// Token: 0x060032FC RID: 13052 RVA: 0x00126960 File Offset: 0x00124B60
		[Token(Token = "0x60032FC")]
		[Address(RVA = "0xCE6020", Offset = "0xCE5420", VA = "0x10CE6020", Slot = "6")]
		public override bool IsGrounded()
		{
			AdvancedWalkerController.HGDEHFIFFPN piaebmeeepc = this.PIAEBMEEEPC;
			return piaebmeeepc == AdvancedWalkerController.HGDEHFIFFPN.Grounded || piaebmeeepc == AdvancedWalkerController.HGDEHFIFFPN.Sliding;
		}

		// Token: 0x060032FD RID: 13053 RVA: 0x00126980 File Offset: 0x00124B80
		[Token(Token = "0x60032FD")]
		[Address(RVA = "0x706700", Offset = "0x705B00", VA = "0x10706700")]
		private void AABGMNLCIEE(Vector3 AGAPGBDHOBP)
		{
			if (this.OnLand != 0)
			{
			}
		}

		// Token: 0x060032FE RID: 13054 RVA: 0x00126998 File Offset: 0x00124B98
		[Token(Token = "0x60032FE")]
		[Address(RVA = "0xCE0080", Offset = "0xCDF480", VA = "0x10CE0080")]
		private void FixedUpdate()
		{
		}

		// Token: 0x060032FF RID: 13055 RVA: 0x001269A8 File Offset: 0x00124BA8
		[Token(Token = "0x60032FF")]
		[Address(RVA = "0xCE29E0", Offset = "0xCE1DE0", VA = "0x10CE29E0")]
		private void DOOFPCMGGDD()
		{
			this.NEMDOPNGLAK.KPIIMEKFPBM();
			AdvancedWalkerController.HGDEHFIFFPN piaebmeeepc = this.CAHKKHBMAPO();
			this.PIAEBMEEEPC = piaebmeeepc;
			this.BBPIDMLJONG();
			if (this.PIAEBMEEEPC == AdvancedWalkerController.HGDEHFIFFPN.Grounded)
			{
				this.OAHCDEPENGI();
				this.BDNKGOEGILL();
				this.PIAEBMEEEPC = (AdvancedWalkerController.HGDEHFIFFPN)((ulong)4L);
			}
			if (this.useLocalMomentum)
			{
				Matrix4x4 localToWorldMatrix = this.MELMJJADPFG.localToWorldMatrix;
				float m = localToWorldMatrix.m01;
				float m2 = localToWorldMatrix.m02;
				float m3 = localToWorldMatrix.m03;
				Vector4 v;
				Vector3 vector = v;
			}
			Mover nemdopnglak = this.NEMDOPNGLAK;
			Vector3 vector2;
			float z = vector2.z;
			Mover nemdopnglak2 = this.NEMDOPNGLAK;
			float z2;
			this.BPDGLGBCPFC.z = z2;
			CeilingDetector iajkmpjgcne = this.IAJKMPJGCNE;
			Vector3 vector3;
			float z3 = vector3.z;
			this.HIEBFFJEKDH.z = z3;
			bool flag;
			if (flag)
			{
				this.IAJKMPJGCNE.FMCLHMJKNHK();
			}
		}

		// Token: 0x06003300 RID: 13056 RVA: 0x00126A80 File Offset: 0x00124C80
		[Token(Token = "0x6003300")]
		[Address(RVA = "0xCE2150", Offset = "0xCE1550", VA = "0x10CE2150")]
		public void DFFHAOHOCEK(Vector3 ALDDMPIHIGO)
		{
			if (!this.useLocalMomentum)
			{
				return;
			}
			Matrix4x4 worldToLocalMatrix = this.MELMJJADPFG.worldToLocalMatrix;
			float m = worldToLocalMatrix.m01;
			float m2 = worldToLocalMatrix.m02;
			float m3 = worldToLocalMatrix.m03;
			Vector4 v;
			float z = v.z;
			this.DDGBFOPBLLE.z = z;
		}

		// Token: 0x06003301 RID: 13057 RVA: 0x00126ADC File Offset: 0x00124CDC
		[Token(Token = "0x6003301")]
		[Address(RVA = "0xCE7130", Offset = "0xCE6530", VA = "0x10CE7130")]
		private void PLBNKEDGLEE()
		{
		}

		// Token: 0x06003302 RID: 13058 RVA: 0x00126AEC File Offset: 0x00124CEC
		[Token(Token = "0x6003302")]
		[Address(RVA = "0xCE4C70", Offset = "0xCE4070", VA = "0x10CE4C70")]
		private void HMNKDDNGLOH()
		{
			Mover component = base.GetComponent<Mover>();
			this.NEMDOPNGLAK = component;
			Transform transform = base.transform;
			this.MELMJJADPFG = transform;
			CharacterInput component2 = base.GetComponent<CharacterInput>();
			this.BLABLJFOBAB = component2;
			CeilingDetector component3 = base.GetComponent<CeilingDetector>();
			CharacterInput blabljfobab = this.BLABLJFOBAB;
			this.IAJKMPJGCNE = component3;
			bool flag;
			if (flag)
			{
				GameObject gameObject = base.gameObject;
				Debug.LogWarning("_ColorBoost", gameObject);
			}
		}

		// Token: 0x06003303 RID: 13059 RVA: 0x00126B54 File Offset: 0x00124D54
		[Token(Token = "0x6003303")]
		[Address(RVA = "0xCE0080", Offset = "0xCDF480", VA = "0x10CE0080")]
		private void ALBLNOBEBEO()
		{
		}

		// Token: 0x06003304 RID: 13060 RVA: 0x00126B64 File Offset: 0x00124D64
		[Token(Token = "0x6003304")]
		[Address(RVA = "0xCE6050", Offset = "0xCE5450", VA = "0x10CE6050")]
		private void KEMAPOBFBIK()
		{
			Vector3 vector;
			float z = vector.z;
			float z2 = this.MELMJJADPFG.up.z;
			Vector3 vector2;
			float z3 = vector2.z;
			Vector3 vector3;
			float z4 = vector3.z;
			Vector3 vector4;
			float z5 = vector4.z;
			Vector3 vector5;
			float z6 = vector5.z;
			Vector3 zero = Vector3.zero;
			float num = this.airControl;
			if (this.useLocalMomentum)
			{
				Matrix4x4 localToWorldMatrix = this.MELMJJADPFG.localToWorldMatrix;
				float m = localToWorldMatrix.m01;
				float m2 = localToWorldMatrix.m02;
				float m3 = localToWorldMatrix.m03;
				Vector4 v;
				float z7 = v.z;
				this.DDGBFOPBLLE.z = z7;
			}
			Vector3 vector6;
			float z8 = vector6.z;
			this.DDGBFOPBLLE.z = z8;
			if (this.useLocalMomentum)
			{
				Matrix4x4 worldToLocalMatrix = this.MELMJJADPFG.worldToLocalMatrix;
				float m4 = worldToLocalMatrix.m01;
				float m5 = worldToLocalMatrix.m02;
				float m6 = worldToLocalMatrix.m03;
				Vector4 v2;
				float z9 = v2.z;
				this.DDGBFOPBLLE.z = z9;
			}
		}

		// Token: 0x06003305 RID: 13061 RVA: 0x00126C70 File Offset: 0x00124E70
		[Token(Token = "0x6003305")]
		[Address(RVA = "0xCE2690", Offset = "0xCE1A90", VA = "0x10CE2690")]
		private AdvancedWalkerController.HGDEHFIFFPN DOBHPMPIJPI()
		{
			float z3;
			AdvancedWalkerController.HGDEHFIFFPN piaebmeeepc;
			Mover nemdopnglak2;
			for (;;)
			{
				if (!this.LCNABFHLCBO())
				{
				}
				Vector3 vector;
				float z = vector.z;
				float z2 = this.MELMJJADPFG.up.z;
				int num = 0;
				if (this.NEMDOPNGLAK.AOOIFMIKMDE)
				{
					Mover nemdopnglak = this.NEMDOPNGLAK;
					if (nemdopnglak.AOOIFMIKMDE)
					{
						Vector3 vector2 = nemdopnglak.IOIDHNDOFAB();
						z3 = this.MELMJJADPFG.up.z;
					}
				}
				piaebmeeepc = this.PIAEBMEEEPC;
				if (piaebmeeepc != AdvancedWalkerController.HGDEHFIFFPN.Grounded)
				{
					if (piaebmeeepc != (AdvancedWalkerController.HGDEHFIFFPN)6)
					{
						if (piaebmeeepc != AdvancedWalkerController.HGDEHFIFFPN.Sliding)
						{
							break;
						}
						if (num != 0)
						{
							goto IL_F4;
						}
						nemdopnglak2 = this.NEMDOPNGLAK;
						if ((nemdopnglak2.AOOIFMIKMDE ? 1 : 0) == num)
						{
							return (AdvancedWalkerController.HGDEHFIFFPN)8;
						}
						if (1 == 0)
						{
							goto Block_11;
						}
					}
					else
					{
						while (num != 0)
						{
						}
						Mover nemdopnglak3 = this.NEMDOPNGLAK;
						if ((nemdopnglak3.AOOIFMIKMDE ? 1 : 0) == num)
						{
							continue;
						}
						float z4 = this.DDGBFOPBLLE.z;
						nemdopnglak3.m_CachedPtr = (IntPtr)z4;
						Vector3 agapgbdhobp;
						this.AFBHPIKHCJB(agapgbdhobp);
					}
					if (0 == 0)
					{
						return (AdvancedWalkerController.HGDEHFIFFPN)8;
					}
				}
				else
				{
					if (num != 0)
					{
						goto IL_15D;
					}
					if ((this.NEMDOPNGLAK.AOOIFMIKMDE ? 1 : 0) == num)
					{
						goto Block_15;
					}
				}
			}
			if (piaebmeeepc != AdvancedWalkerController.HGDEHFIFFPN.Jumping)
			{
				return AdvancedWalkerController.HGDEHFIFFPN.Falling;
			}
			float time = Time.time;
			if (z3 > this.jumpDuration)
			{
				return AdvancedWalkerController.HGDEHFIFFPN.Sliding;
			}
			CeilingDetector iajkmpjgcne = this.IAJKMPJGCNE;
			bool flag;
			if (flag && this.IAJKMPJGCNE.GEPOMNPPCME)
			{
				this.OKCMHIPJDAC();
				return AdvancedWalkerController.HGDEHFIFFPN.Rising;
			}
			return (AdvancedWalkerController.HGDEHFIFFPN)5;
			Block_11:
			float z5 = this.DDGBFOPBLLE.z;
			nemdopnglak2.m_CachedPtr = (IntPtr)z5;
			IL_F4:
			this.FFKKMEHBBLI();
			return AdvancedWalkerController.HGDEHFIFFPN.Jumping;
			Block_15:
			this.FFKKMEHBBLI();
			return AdvancedWalkerController.HGDEHFIFFPN.Rising;
			IL_15D:
			this.KEMAPOBFBIK();
			return (AdvancedWalkerController.HGDEHFIFFPN)6;
		}

		// Token: 0x06003306 RID: 13062 RVA: 0x00126DE8 File Offset: 0x00124FE8
		[Token(Token = "0x6003306")]
		[Address(RVA = "0xCE76A0", Offset = "0xCE6AA0", VA = "0x10CE76A0")]
		public void MMNFHGDKMII(Vector3 ALDDMPIHIGO)
		{
			if (!this.useLocalMomentum)
			{
				return;
			}
			Matrix4x4 worldToLocalMatrix = this.MELMJJADPFG.worldToLocalMatrix;
			float m = worldToLocalMatrix.m01;
			float m2 = worldToLocalMatrix.m02;
			float m3 = worldToLocalMatrix.m03;
			Vector4 v;
			float z = v.z;
			this.DDGBFOPBLLE.z = z;
		}

		// Token: 0x06003307 RID: 13063 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6003307")]
		[Address(RVA = "0xCE2080", Offset = "0xCE1480", VA = "0x10CE2080", Slot = "5")]
		public override Vector3 GetMovementVelocity()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06003308 RID: 13064 RVA: 0x00126E44 File Offset: 0x00125044
		[Token(Token = "0x6003308")]
		[Address(RVA = "0xCE19D0", Offset = "0xCE0DD0", VA = "0x10CE19D0", Slot = "27")]
		protected virtual Vector3 CBBGEMDBJGO()
		{
			/*
An exception occurred when decompiling this method (06003308)

ICSharpCode.Decompiler.DecompilerException: Error decompiling UnityEngine.Vector3 CMF.AdvancedWalkerController::CBBGEMDBJGO()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:float32(var_5_2C, ldfld:float32(Vector3::z, ldloc:Vector3[exp:valuetype [UnityEngine.CoreModule]UnityEngine.Vector3&](var_4))); 	stloc:float32(var_7_35, ldfld:float32(Vector3::z, ldloc:Vector3[exp:valuetype [UnityEngine.CoreModule]UnityEngine.Vector3&](var_6))); 	stfld:native int(Object::m_CachedPtr, ldloc:AdvancedWalkerController[exp:Object](this), ldloc:float32[exp:native int](var_7_35)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
		}

		// Token: 0x06003309 RID: 13065 RVA: 0x00126E90 File Offset: 0x00125090
		[Token(Token = "0x6003309")]
		[Address(RVA = "0xCE9940", Offset = "0xCE8D40", VA = "0x10CE9940")]
		public AdvancedWalkerController()
		{
			float z = Vector3.zero.z;
			this.DDGBFOPBLLE.z = z;
			float z2 = Vector3.zero.z;
			this.BPDGLGBCPFC.z = z2;
			float z3 = Vector3.zero.z;
			this.HIEBFFJEKDH.z = z3;
			this.gravity = 30f;
			this.slideGravity = 5f;
			this.slopeLimit = 80f;
			this.PIAEBMEEEPC = (AdvancedWalkerController.HGDEHFIFFPN)((ulong)2L);
		}

		// Token: 0x0600330A RID: 13066 RVA: 0x00126F44 File Offset: 0x00125144
		[Token(Token = "0x600330A")]
		[Address(RVA = "0xCE4370", Offset = "0xCE3770", VA = "0x10CE4370")]
		private bool GDILHNHPIML()
		{
			float z = this.DDGBFOPBLLE.z;
			if (this.useLocalMomentum)
			{
				Matrix4x4 localToWorldMatrix = this.MELMJJADPFG.localToWorldMatrix;
				float m = localToWorldMatrix.m01;
				float m2 = localToWorldMatrix.m02;
				float m3 = localToWorldMatrix.m03;
				Vector4 v;
				Vector3 vector = v;
			}
			float z2 = this.MELMJJADPFG.up.z;
			Vector3 vector2;
			float z3 = vector2.z;
			throw new NullReferenceException();
		}

		// Token: 0x0600330B RID: 13067 RVA: 0x00126FB4 File Offset: 0x001251B4
		[Token(Token = "0x600330B")]
		[Address(RVA = "0xCE6FC0", Offset = "0xCE63C0", VA = "0x10CE6FC0")]
		public Vector3 LIHDEHAPKPO()
		{
			if ("{il2cpp array field local1->}" != (ulong)0L)
			{
				Matrix4x4 matrix4x;
				float m = matrix4x.m01;
				float m2 = matrix4x.m02;
				float m3 = matrix4x.m03;
				Vector4 v;
				float z = v.z;
				this.m_CachedPtr = (IntPtr)z;
			}
			throw new NullReferenceException();
		}

		// Token: 0x0600330C RID: 13068 RVA: 0x00126FFC File Offset: 0x001251FC
		[Token(Token = "0x600330C")]
		[Address(RVA = "0xCDF9A0", Offset = "0xCDEDA0", VA = "0x10CDF9A0", Slot = "28")]
		protected virtual bool AAFKEAGFABP()
		{
			CharacterInput blabljfobab = this.BLABLJFOBAB;
			CharacterInput blabljfobab2 = this.BLABLJFOBAB;
			throw new NullReferenceException();
		}

		// Token: 0x0600330D RID: 13069 RVA: 0x00127020 File Offset: 0x00125220
		[Token(Token = "0x600330D")]
		[Address(RVA = "0xCE0090", Offset = "0xCDF490", VA = "0x10CE0090")]
		private void ALJMMBMEHME()
		{
			if (this.useLocalMomentum)
			{
				Matrix4x4 localToWorldMatrix = this.MELMJJADPFG.localToWorldMatrix;
				float m = localToWorldMatrix.m01;
				float m2 = localToWorldMatrix.m02;
				float m3 = localToWorldMatrix.m03;
				Vector4 v;
				float z = v.z;
				this.DDGBFOPBLLE.z = z;
			}
			Transform melmjjadpfg = this.MELMJJADPFG;
			float z2 = this.DDGBFOPBLLE.z;
			Vector3 up = melmjjadpfg.up;
			float num = this.jumpSpeed;
			Vector3 vector;
			float z3 = vector.z;
			Vector3 vector2;
			float z4 = vector2.z;
			this.DDGBFOPBLLE.z = z4;
			float time = Time.time;
			Controller.OJKGBPPDEGI onJump = this.OnJump;
			this.NLOBJPHCDPH = false;
			if (onJump != 0)
			{
				Vector3 vector3;
				vector3.z = z3;
				onJump(vector3);
			}
			if (this.useLocalMomentum)
			{
				Matrix4x4 worldToLocalMatrix = this.MELMJJADPFG.worldToLocalMatrix;
				float m4 = worldToLocalMatrix.m01;
				float m5 = worldToLocalMatrix.m02;
				float m6 = worldToLocalMatrix.m03;
				Vector4 v2;
				float z5 = v2.z;
				this.DDGBFOPBLLE.z = z5;
			}
		}

		// Token: 0x0600330E RID: 13070 RVA: 0x00127138 File Offset: 0x00125338
		[Token(Token = "0x600330E")]
		[Address(RVA = "0xCE85B0", Offset = "0xCE79B0", VA = "0x10CE85B0")]
		private AdvancedWalkerController.HGDEHFIFFPN OBPMACLJOBC()
		{
			int num;
			AdvancedWalkerController.HGDEHFIFFPN piaebmeeepc;
			Mover nemdopnglak;
			for (;;)
			{
				Vector3 vector;
				float z = vector.z;
				float z2 = this.MELMJJADPFG.up.z;
				Vector3 vector2;
				float z3 = vector2.z;
				Vector3 vector3;
				float z4 = vector3.z;
				float z5 = this.MELMJJADPFG.up.z;
				num = 0;
				if (!this.NEMDOPNGLAK.AOOIFMIKMDE)
				{
				}
				bool flag = this.PHAIFIFCOED();
				piaebmeeepc = this.PIAEBMEEEPC;
				if (piaebmeeepc == AdvancedWalkerController.HGDEHFIFFPN.Grounded)
				{
					goto IL_14B;
				}
				if (piaebmeeepc != (AdvancedWalkerController.HGDEHFIFFPN)6)
				{
					if (piaebmeeepc != AdvancedWalkerController.HGDEHFIFFPN.Sliding)
					{
						break;
					}
					if (num == 0)
					{
						nemdopnglak = this.NEMDOPNGLAK;
						if ((nemdopnglak.AOOIFMIKMDE ? 1 : 0) != num)
						{
							goto Block_7;
						}
					}
					else
					{
						CeilingDetector iajkmpjgcne = this.IAJKMPJGCNE;
						bool flag2;
						while (!flag2)
						{
						}
						if (this.IAJKMPJGCNE.GEPOMNPPCME)
						{
							goto Block_11;
						}
					}
				}
				else
				{
					if (num != 0)
					{
						return AdvancedWalkerController.HGDEHFIFFPN.Falling;
					}
					Mover nemdopnglak2 = this.NEMDOPNGLAK;
					if ((nemdopnglak2.AOOIFMIKMDE ? 1 : 0) != num)
					{
						float z6 = this.DDGBFOPBLLE.z;
						nemdopnglak2.m_CachedPtr = (IntPtr)z6;
						if (0 == 0)
						{
							return (AdvancedWalkerController.HGDEHFIFFPN)5;
						}
					}
				}
			}
			if (piaebmeeepc != (AdvancedWalkerController.HGDEHFIFFPN)8)
			{
				goto IL_E0;
			}
			float time = Time.time;
			CeilingDetector iajkmpjgcne2 = this.IAJKMPJGCNE;
			bool flag3;
			if (flag3 && this.IAJKMPJGCNE.GEPOMNPPCME)
			{
				this.POKLFIIOFNN();
				return AdvancedWalkerController.HGDEHFIFFPN.Jumping;
			}
			return AdvancedWalkerController.HGDEHFIFFPN.Falling;
			Block_7:
			if (3 != 0)
			{
				return AdvancedWalkerController.HGDEHFIFFPN.Sliding;
			}
			float z7 = this.DDGBFOPBLLE.z;
			nemdopnglak.m_CachedPtr = (IntPtr)z7;
			IL_E0:
			if (0 == 0)
			{
				return (AdvancedWalkerController.HGDEHFIFFPN)6;
			}
			return AdvancedWalkerController.HGDEHFIFFPN.Sliding;
			Block_11:
			this.IHEMANOMHBJ();
			return AdvancedWalkerController.HGDEHFIFFPN.Jumping;
			IL_14B:
			if (num == 0)
			{
				if ((this.NEMDOPNGLAK.AOOIFMIKMDE ? 1 : 0) != num)
				{
					while (2 == 0)
					{
					}
					return AdvancedWalkerController.HGDEHFIFFPN.Sliding;
				}
				this.KEMAPOBFBIK();
			}
			this.OAHCDEPENGI();
			throw new NullReferenceException();
		}

		// Token: 0x0600330F RID: 13071 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600330F")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "29")]
		protected virtual void EJOHOHGNKNI()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06003310 RID: 13072 RVA: 0x001272C4 File Offset: 0x001254C4
		[Token(Token = "0x6003310")]
		[Address(RVA = "0xCE7800", Offset = "0xCE6C00", VA = "0x10CE7800")]
		public void NCFPGHPKEDI(Vector3 ALDDMPIHIGO)
		{
			if (!this.useLocalMomentum)
			{
				return;
			}
			Matrix4x4 worldToLocalMatrix = this.MELMJJADPFG.worldToLocalMatrix;
			float m = worldToLocalMatrix.m01;
			float m2 = worldToLocalMatrix.m02;
			float m3 = worldToLocalMatrix.m03;
			Vector4 v;
			float z = v.z;
			this.DDGBFOPBLLE.z = z;
		}

		// Token: 0x06003311 RID: 13073 RVA: 0x00127320 File Offset: 0x00125520
		[Token(Token = "0x6003311")]
		[Address(RVA = "0xCE07D0", Offset = "0xCDFBD0", VA = "0x10CE07D0")]
		public bool GFGKEFNJEKH()
		{
			return this.PIAEBMEEEPC == AdvancedWalkerController.HGDEHFIFFPN.Grounded;
		}

		// Token: 0x06003312 RID: 13074 RVA: 0x00127338 File Offset: 0x00125538
		[Token(Token = "0x6003312")]
		[Address(RVA = "0x706700", Offset = "0x705B00", VA = "0x10706700")]
		private void PBKAMGNPEFF(Vector3 AGAPGBDHOBP)
		{
			if (this.OnLand != 0)
			{
			}
		}

		// Token: 0x06003313 RID: 13075 RVA: 0x00127350 File Offset: 0x00125550
		[Token(Token = "0x6003313")]
		[Address(RVA = "0xCE20A0", Offset = "0xCE14A0", VA = "0x10CE20A0")]
		private bool COJMBKCAGBD()
		{
			Vector3 vector;
			float z = vector.z;
			float z2 = this.MELMJJADPFG.up.z;
			Vector3 vector2;
			float z3 = vector2.z;
			throw new NullReferenceException();
		}

		// Token: 0x06003314 RID: 13076 RVA: 0x00127384 File Offset: 0x00125584
		[Token(Token = "0x6003314")]
		[Address(RVA = "0xCE3B10", Offset = "0xCE2F10", VA = "0x10CE3B10")]
		private void GAONAGKBFBH()
		{
			if (this.useLocalMomentum)
			{
				Matrix4x4 localToWorldMatrix = this.MELMJJADPFG.localToWorldMatrix;
				float m = localToWorldMatrix.m01;
				float m2 = localToWorldMatrix.m02;
				float m3 = localToWorldMatrix.m03;
				Vector4 v;
				float z = v.z;
				this.DDGBFOPBLLE.z = z;
			}
			Transform melmjjadpfg = this.MELMJJADPFG;
			float z2 = this.DDGBFOPBLLE.z;
			Vector3 up = melmjjadpfg.up;
			float num = this.jumpSpeed;
			Vector3 vector;
			float z3 = vector.z;
			Vector3 vector2;
			float z4 = vector2.z;
			this.DDGBFOPBLLE.z = z4;
			float time = Time.time;
			Controller.OJKGBPPDEGI onJump = this.OnJump;
			this.NLOBJPHCDPH = true;
			if (onJump != 0)
			{
				Vector3 vector3;
				vector3.z = z3;
				onJump(vector3);
			}
			if (this.useLocalMomentum)
			{
				Matrix4x4 worldToLocalMatrix = this.MELMJJADPFG.worldToLocalMatrix;
				float m4 = worldToLocalMatrix.m01;
				float m5 = worldToLocalMatrix.m02;
				float m6 = worldToLocalMatrix.m03;
				Vector4 v2;
				float z5 = v2.z;
				this.DDGBFOPBLLE.z = z5;
			}
		}

		// Token: 0x06003315 RID: 13077 RVA: 0x0012749C File Offset: 0x0012569C
		[Token(Token = "0x6003315")]
		[Address(RVA = "0xCE6700", Offset = "0xCE5B00", VA = "0x10CE6700")]
		private void LBCCMFNPNPC()
		{
			this.NEMDOPNGLAK.CheckForGround();
			AdvancedWalkerController.HGDEHFIFFPN piaebmeeepc = this.CAHKKHBMAPO();
			this.PIAEBMEEEPC = piaebmeeepc;
			this.ILKEEBGAHPI();
			if (this.PIAEBMEEEPC == AdvancedWalkerController.HGDEHFIFFPN.Grounded)
			{
				this.OAHCDEPENGI();
				this.BDNKGOEGILL();
				this.PIAEBMEEEPC = (AdvancedWalkerController.HGDEHFIFFPN)((ulong)4L);
			}
			if (this.useLocalMomentum)
			{
				Matrix4x4 localToWorldMatrix = this.MELMJJADPFG.localToWorldMatrix;
				float m = localToWorldMatrix.m01;
				float m2 = localToWorldMatrix.m02;
				float m3 = localToWorldMatrix.m03;
				Vector4 v;
				Vector3 vector = v;
			}
			Mover nemdopnglak = this.NEMDOPNGLAK;
			Vector3 vector2;
			float z = vector2.z;
			Mover nemdopnglak2 = this.NEMDOPNGLAK;
			float z2;
			this.BPDGLGBCPFC.z = z2;
			CeilingDetector iajkmpjgcne = this.IAJKMPJGCNE;
			Vector3 vector3;
			float z3 = vector3.z;
			this.HIEBFFJEKDH.z = z3;
			bool flag;
			if (flag)
			{
				this.IAJKMPJGCNE.NOBPABNEEMK();
			}
		}

		// Token: 0x06003316 RID: 13078 RVA: 0x00127574 File Offset: 0x00125774
		[Token(Token = "0x6003316")]
		[Address(RVA = "0xCE1550", Offset = "0xCE0950", VA = "0x10CE1550")]
		public Vector3 BMKNDEMOMNG()
		{
			if ("{il2cpp array field local1->}" != (ulong)0L)
			{
				Matrix4x4 matrix4x;
				float m = matrix4x.m01;
				float m2 = matrix4x.m02;
				float m3 = matrix4x.m03;
				Vector4 v;
				float z = v.z;
				this.m_CachedPtr = (IntPtr)z;
			}
			throw new NullReferenceException();
		}

		// Token: 0x06003317 RID: 13079 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6003317")]
		[Address(RVA = "0xCE46B0", Offset = "0xCE3AB0", VA = "0x10CE46B0", Slot = "30")]
		public virtual Vector3 HLAHGMFOBPK()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06003318 RID: 13080 RVA: 0x001275BC File Offset: 0x001257BC
		[Token(Token = "0x6003318")]
		[Address(RVA = "0xCDFDA0", Offset = "0xCDF1A0", VA = "0x10CDFDA0")]
		public void AINCGDIPGBA(Vector3 NEOBIAMIEKF)
		{
			if (this.useLocalMomentum)
			{
				Matrix4x4 localToWorldMatrix = this.MELMJJADPFG.localToWorldMatrix;
				float m = localToWorldMatrix.m01;
				float m2 = localToWorldMatrix.m02;
				float m3 = localToWorldMatrix.m03;
				Vector4 v;
				float z = v.z;
				this.DDGBFOPBLLE.z = z;
			}
			Vector3 vector;
			float z2 = vector.z;
			this.DDGBFOPBLLE.z = z2;
			if (this.useLocalMomentum)
			{
				Matrix4x4 worldToLocalMatrix = this.MELMJJADPFG.worldToLocalMatrix;
				float m4 = worldToLocalMatrix.m01;
				float m5 = worldToLocalMatrix.m02;
				float m6 = worldToLocalMatrix.m03;
				Vector4 v2;
				float z3 = v2.z;
				this.DDGBFOPBLLE.z = z3;
			}
		}

		// Token: 0x06003319 RID: 13081 RVA: 0x00127678 File Offset: 0x00125878
		[Token(Token = "0x6003319")]
		[Address(RVA = "0xCE5340", Offset = "0xCE4740", VA = "0x10CE5340")]
		private void IHEMANOMHBJ()
		{
			if (this.useLocalMomentum)
			{
				Matrix4x4 localToWorldMatrix = this.MELMJJADPFG.localToWorldMatrix;
				float m = localToWorldMatrix.m01;
				float m2 = localToWorldMatrix.m02;
				float m3 = localToWorldMatrix.m03;
				Vector4 v;
				float z = v.z;
				this.DDGBFOPBLLE.z = z;
			}
			Transform melmjjadpfg = this.MELMJJADPFG;
			float z2 = this.DDGBFOPBLLE.z;
			float z3 = melmjjadpfg.up.z;
			Vector3 vector;
			float z4 = vector.z;
			this.DDGBFOPBLLE.z = z4;
			if (this.useLocalMomentum)
			{
				Matrix4x4 worldToLocalMatrix = this.MELMJJADPFG.worldToLocalMatrix;
				float m4 = worldToLocalMatrix.m01;
				float m5 = worldToLocalMatrix.m02;
				float m6 = worldToLocalMatrix.m03;
				Vector4 v2;
				float z5 = v2.z;
				this.DDGBFOPBLLE.z = z5;
			}
		}

		// Token: 0x04000845 RID: 2117
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000845")]
		protected Transform MELMJJADPFG;

		// Token: 0x04000846 RID: 2118
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000846")]
		protected Mover NEMDOPNGLAK;

		// Token: 0x04000847 RID: 2119
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000847")]
		protected CharacterInput BLABLJFOBAB;

		// Token: 0x04000848 RID: 2120
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000848")]
		protected CeilingDetector IAJKMPJGCNE;

		// Token: 0x04000849 RID: 2121
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000849")]
		private bool NLOBJPHCDPH;

		// Token: 0x0400084A RID: 2122
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400084A")]
		private bool CDFHLJELFMB;

		// Token: 0x0400084B RID: 2123
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400084B")]
		private bool HODDOKINAEG;

		// Token: 0x0400084C RID: 2124
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400084C")]
		private bool ELONMEIODCM;

		// Token: 0x0400084D RID: 2125
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400084D")]
		public float movementSpeed;

		// Token: 0x0400084E RID: 2126
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x400084E")]
		[Attribute(Name = "RangeAttribute", RVA = "0x25E60", Offset = "0x25260")]
		public float airControl = 0.4f;

		// Token: 0x0400084F RID: 2127
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400084F")]
		public float jumpSpeed = 10f;

		// Token: 0x04000850 RID: 2128
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000850")]
		public float jumpDuration = 0.2f;

		// Token: 0x04000851 RID: 2129
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000851")]
		private float GDAIAABOCKG;

		// Token: 0x04000852 RID: 2130
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000852")]
		public float airFriction = 0.5f;

		// Token: 0x04000853 RID: 2131
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000853")]
		public float groundFriction = 100f;

		// Token: 0x04000854 RID: 2132
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000854")]
		protected Vector3 DDGBFOPBLLE;

		// Token: 0x04000855 RID: 2133
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000855")]
		private Vector3 BPDGLGBCPFC;

		// Token: 0x04000856 RID: 2134
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x4000856")]
		private Vector3 HIEBFFJEKDH;

		// Token: 0x04000857 RID: 2135
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x4000857")]
		public float gravity;

		// Token: 0x04000858 RID: 2136
		[FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x4000858")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x4A050", Offset = "0x49450")]
		public float slideGravity;

		// Token: 0x04000859 RID: 2137
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x4000859")]
		public float slopeLimit;

		// Token: 0x0400085A RID: 2138
		[FieldOffset(Offset = "0x74")]
		[Token(Token = "0x400085A")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x4A140", Offset = "0x49540")]
		public bool useLocalMomentum;

		// Token: 0x0400085B RID: 2139
		[FieldOffset(Offset = "0x78")]
		[Token(Token = "0x400085B")]
		protected AdvancedWalkerController.HGDEHFIFFPN PIAEBMEEEPC;

		// Token: 0x0400085C RID: 2140
		[FieldOffset(Offset = "0x7C")]
		[Token(Token = "0x400085C")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x4A1A0", Offset = "0x495A0")]
		public Transform cameraTransform;

		// Token: 0x02000123 RID: 291
		[Token(Token = "0x2000123")]
		public enum HGDEHFIFFPN
		{
			// Token: 0x0400085E RID: 2142
			[Token(Token = "0x400085E")]
			Grounded,
			// Token: 0x0400085F RID: 2143
			[Token(Token = "0x400085F")]
			Sliding,
			// Token: 0x04000860 RID: 2144
			[Token(Token = "0x4000860")]
			Falling,
			// Token: 0x04000861 RID: 2145
			[Token(Token = "0x4000861")]
			Rising,
			// Token: 0x04000862 RID: 2146
			[Token(Token = "0x4000862")]
			Jumping
		}
	}
}
