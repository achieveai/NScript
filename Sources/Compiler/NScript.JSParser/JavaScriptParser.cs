// $ANTLR 3.3.0.7239 JavaScript.g3 2026-12-26 00:05:36

// The variable 'variable' is assigned but its value is never used.
#pragma warning disable 219
// Unreachable code detected.
#pragma warning disable 162


using System.Collections.Generic;
using Antlr.Runtime;
using Stack = System.Collections.Generic.Stack<object>;
using List = System.Collections.IList;
using ArrayList = System.Collections.Generic.List<object>;
using Map = System.Collections.IDictionary;
using HashMap = System.Collections.Generic.Dictionary<object, object>;

using Antlr.Runtime.Tree;
using RewriteRuleITokenStream = Antlr.Runtime.Tree.RewriteRuleTokenStream;

namespace NScript.JSParser
{
[System.CodeDom.Compiler.GeneratedCode("ANTLR", "3.3.0.7239")]
[System.CLSCompliant(false)]
public partial class JavaScriptParser : Antlr.Runtime.Parser
{
	internal static readonly string[] tokenNames = new string[] {
		"<invalid>", "<EOR>", "<DOWN>", "<UP>", "ACCESSOR_EXPR", "AND", "ARGS", "ARGUMENTS", "ASN", "BINARY_EXPR", "BIT_AND", "BIT_AND_ASN", "BIT_NOT", "BIT_OR", "BIT_OR_ASN", "BIT_XOR", "BIT_XOR_ASN", "BOOL_LIT", "BREAK", "BoolLiteral", "CATCH", "COMMA", "CONDITIONAL_EXPR", "CONTINUE", "CharacterEscapeSequence", "Comment", "DELETE", "DIV", "DIV_ASN", "DOT_ACCESSOR_EXPR", "DOUBLE_NOT", "DO_BLOCK", "DecimalDigit", "DecimalLiteral", "DoubleStringCharacter", "EMPTY_STATEMENT", "EQ", "EXPR", "EscapeCharacter", "EscapeSequence", "ExponentPart", "FALSE", "FINALLY", "FOR_BLOCK", "FOR_IN_BLOCK", "FUNCTION", "FUNCTION_BODY", "GT", "GTE", "GenericSignature", "HexDigit", "HexEscapeSequence", "HexIntegerLiteral", "IDENTIFIER", "IF_BLOCK", "IMPORT_START", "IN", "INDEX_ARG", "INDEX_EXPR", "INLINE_ARRAY_INIT", "INLINE_OBJ_INIT", "INSTANCE_JSNI", "INST_OF", "Identifier", "IdentifierPart", "IdentifierStart", "LT", "LTE", "LineComment", "MEMBER_NAME", "METHOD_CALL", "MINUS", "MINUS_ASN", "MINUS_INC", "MOD", "MOD_ASN", "MUL", "MUL_ASN", "NEQ", "NEW", "NEWLINE", "NEW_OBJ_EXPR", "NOT", "NULL", "NUM_LIT", "NonEscapeCharacter", "NumericLiteral", "OR", "PLUS", "PLUS_ASN", "PLUS_INC", "POSTFIX", "PREFIX", "PROP_NAME_VALUE", "REQ", "RETURN", "RETURN_STATEMENT", "RNQ", "RegexBackslash", "RegexChar", "RegexClass", "RegexFirstChar", "RegexFlag", "RegularExpressionLiteral", "SEMI", "SHL", "SHL_ASN", "SHR", "SHR_ASN", "STATEMENTS", "STATEMENT_BLOCK", "STR_LIT", "SingleEscapeCharacter", "SingleStringCharacter", "SkipSpace", "StringLiteral", "THIS", "THROW", "TRUE", "TRY", "TYPENAME", "TYPEPART", "TYPE_OF", "TYPE_SEPERATOR", "TypeNameIdentifier", "USHR", "USHR_ASN", "UnicodeCombiningMark", "UnicodeConnectorPunctuation", "UnicodeDigit", "UnicodeEscapeSequence", "UnicodeLetter", "VAR", "VOID", "WHILE_BLOCK", "WhiteSpace", "'('", "')'", "'.'", "':'", "'?'", "'['", "']'", "'case'", "'default'", "'do'", "'else'", "'for'", "'function'", "'if'", "'switch'", "'while'", "'with'", "'{'", "'}'"
	};
	public const int EOF=-1;
	public const int ACCESSOR_EXPR=4;
	public const int AND=5;
	public const int ARGS=6;
	public const int ARGUMENTS=7;
	public const int ASN=8;
	public const int BINARY_EXPR=9;
	public const int BIT_AND=10;
	public const int BIT_AND_ASN=11;
	public const int BIT_NOT=12;
	public const int BIT_OR=13;
	public const int BIT_OR_ASN=14;
	public const int BIT_XOR=15;
	public const int BIT_XOR_ASN=16;
	public const int BOOL_LIT=17;
	public const int BREAK=18;
	public const int BoolLiteral=19;
	public const int CATCH=20;
	public const int COMMA=21;
	public const int CONDITIONAL_EXPR=22;
	public const int CONTINUE=23;
	public const int CharacterEscapeSequence=24;
	public const int Comment=25;
	public const int DELETE=26;
	public const int DIV=27;
	public const int DIV_ASN=28;
	public const int DOT_ACCESSOR_EXPR=29;
	public const int DOUBLE_NOT=30;
	public const int DO_BLOCK=31;
	public const int DecimalDigit=32;
	public const int DecimalLiteral=33;
	public const int DoubleStringCharacter=34;
	public const int EMPTY_STATEMENT=35;
	public const int EQ=36;
	public const int EXPR=37;
	public const int EscapeCharacter=38;
	public const int EscapeSequence=39;
	public const int ExponentPart=40;
	public const int FALSE=41;
	public const int FINALLY=42;
	public const int FOR_BLOCK=43;
	public const int FOR_IN_BLOCK=44;
	public const int FUNCTION=45;
	public const int FUNCTION_BODY=46;
	public const int GT=47;
	public const int GTE=48;
	public const int GenericSignature=49;
	public const int HexDigit=50;
	public const int HexEscapeSequence=51;
	public const int HexIntegerLiteral=52;
	public const int IDENTIFIER=53;
	public const int IF_BLOCK=54;
	public const int IMPORT_START=55;
	public const int IN=56;
	public const int INDEX_ARG=57;
	public const int INDEX_EXPR=58;
	public const int INLINE_ARRAY_INIT=59;
	public const int INLINE_OBJ_INIT=60;
	public const int INSTANCE_JSNI=61;
	public const int INST_OF=62;
	public const int Identifier=63;
	public const int IdentifierPart=64;
	public const int IdentifierStart=65;
	public const int LT=66;
	public const int LTE=67;
	public const int LineComment=68;
	public const int MEMBER_NAME=69;
	public const int METHOD_CALL=70;
	public const int MINUS=71;
	public const int MINUS_ASN=72;
	public const int MINUS_INC=73;
	public const int MOD=74;
	public const int MOD_ASN=75;
	public const int MUL=76;
	public const int MUL_ASN=77;
	public const int NEQ=78;
	public const int NEW=79;
	public const int NEWLINE=80;
	public const int NEW_OBJ_EXPR=81;
	public const int NOT=82;
	public const int NULL=83;
	public const int NUM_LIT=84;
	public const int NonEscapeCharacter=85;
	public const int NumericLiteral=86;
	public const int OR=87;
	public const int PLUS=88;
	public const int PLUS_ASN=89;
	public const int PLUS_INC=90;
	public const int POSTFIX=91;
	public const int PREFIX=92;
	public const int PROP_NAME_VALUE=93;
	public const int REQ=94;
	public const int RETURN=95;
	public const int RETURN_STATEMENT=96;
	public const int RNQ=97;
	public const int RegexBackslash=98;
	public const int RegexChar=99;
	public const int RegexClass=100;
	public const int RegexFirstChar=101;
	public const int RegexFlag=102;
	public const int RegularExpressionLiteral=103;
	public const int SEMI=104;
	public const int SHL=105;
	public const int SHL_ASN=106;
	public const int SHR=107;
	public const int SHR_ASN=108;
	public const int STATEMENTS=109;
	public const int STATEMENT_BLOCK=110;
	public const int STR_LIT=111;
	public const int SingleEscapeCharacter=112;
	public const int SingleStringCharacter=113;
	public const int SkipSpace=114;
	public const int StringLiteral=115;
	public const int THIS=116;
	public const int THROW=117;
	public const int TRUE=118;
	public const int TRY=119;
	public const int TYPENAME=120;
	public const int TYPEPART=121;
	public const int TYPE_OF=122;
	public const int TYPE_SEPERATOR=123;
	public const int TypeNameIdentifier=124;
	public const int USHR=125;
	public const int USHR_ASN=126;
	public const int UnicodeCombiningMark=127;
	public const int UnicodeConnectorPunctuation=128;
	public const int UnicodeDigit=129;
	public const int UnicodeEscapeSequence=130;
	public const int UnicodeLetter=131;
	public const int VAR=132;
	public const int VOID=133;
	public const int WHILE_BLOCK=134;
	public const int WhiteSpace=135;
	public const int T__136=136;
	public const int T__137=137;
	public const int T__138=138;
	public const int T__139=139;
	public const int T__140=140;
	public const int T__141=141;
	public const int T__142=142;
	public const int T__143=143;
	public const int T__144=144;
	public const int T__145=145;
	public const int T__146=146;
	public const int T__147=147;
	public const int T__148=148;
	public const int T__149=149;
	public const int T__150=150;
	public const int T__151=151;
	public const int T__152=152;
	public const int T__153=153;
	public const int T__154=154;

	// delegates
	// delegators

	#if ANTLR_DEBUG
		private static readonly bool[] decisionCanBacktrack =
			new bool[]
			{
				false, // invalid decision
				false, false, false, false, true, false, false, false, true, false, 
				false, false, false, false, false, false, false, false, false, false, 
				false, true, true, false, false, false, false, false, false, false, 
				false, false, false, false, false, false, false, false, false, false, 
				false, false, false, false, false, false, false, false, true, true, 
				false, false, false, false, false, false, false, false, false, true, 
				false, false, true, false, false, true, false, false, false, false, 
				false, false, false, false, false, false, false, false, false, false, 
				false, false, false, false, false, false, false, false, false, false, 
				false, false, false, false, false, false, false, false, false, false, 
				false, false, false, false, false, false, true, false, false, true, 
				false, false, false, false, false, false, false, false, false, false, 
				false, false, false, false, false, false, false, false, false, false, 
				false, true, false, false, true, true, false, true, false, false, false, 
				false, false, false, false, false, false, false, false, false, false, 
				false, false, false, false, false, false, false, false, false, false, 
				false, false, true, false, false, false, false, true, false, false, 
				false, false, false, false, false, false, false, false, false, false, 
				false, false, false, false, false, false, false, false, false, false, 
				false, false, false, false, false, false, false, false, false, false, 
				false, false, false, false, false, false, false, false, false, false, 
				false, false, false, false, false, false, false, false, false, false, 
				false, false, true, false, false, false, true, false, false, false, 
				false, false, false, false, false, false, false, false, false, false, 
				false, false, false, false, false, false, false, false, false, false, 
				false, false, false, false, false, false, false, false, false, false, 
				false, false, false, false, false, false, false, false, false, false, 
				false, false, false, false, false, false, false, false, false, false, 
				false, false, false, false, false, false, false, false, false, false, 
				false, false, false, false, false, false, false, false, false, false, 
				false, false, false, false, false, false, false, false, false, false, 
				false, false, false, false, false, false, false, false, false, false, 
				false, false, false, false, false, false, false, false, false, false, 
				false, false, false, false, false, false, false, false, false, false, 
				false, false, false, false, false, false, false, false, false, false
			};
	#else
		private static readonly bool[] decisionCanBacktrack = new bool[0];
	#endif
	public JavaScriptParser( ITokenStream input )
		: this( input, new RecognizerSharedState() )
	{
	}
	public JavaScriptParser(ITokenStream input, RecognizerSharedState state)
		: base(input, state)
	{
		this.state.ruleMemo = new System.Collections.Generic.Dictionary<int, int>[418+1];

		ITreeAdaptor treeAdaptor = null;
		CreateTreeAdaptor(ref treeAdaptor);
		TreeAdaptor = treeAdaptor ?? new CommonTreeAdaptor();

		OnCreated();
	}
		
	// Implement this function in your helper file to use a custom tree adaptor
	partial void CreateTreeAdaptor(ref ITreeAdaptor adaptor);

	private ITreeAdaptor adaptor;

	public ITreeAdaptor TreeAdaptor
	{
		get
		{
			return adaptor;
		}
		set
		{
			this.adaptor = value;
		}
	}

	public override string[] TokenNames { get { return JavaScriptParser.tokenNames; } }
	public override string GrammarFileName { get { return "JavaScript.g3"; } }


	partial void OnCreated();
	partial void EnterRule(string ruleName, int ruleIndex);
	partial void LeaveRule(string ruleName, int ruleIndex);

	#region Rules
	public class program_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_program();
	partial void Leave_program();

	// $ANTLR start "program"
	// JavaScript.g3:64:1: public program : ( SkipSpace )* sourceElements ( SkipSpace )* EOF ;
	[GrammarRule("program")]
	public JavaScriptParser.program_return program()
	{
		Enter_program();
		EnterRule("program", 1);
		TraceIn("program", 1);
		JavaScriptParser.program_return retval = new JavaScriptParser.program_return();
		retval.Start = (CommonToken)input.LT(1);
		int program_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken SkipSpace1=null;
		CommonToken SkipSpace3=null;
		CommonToken EOF4=null;
		JavaScriptParser.sourceElements_return sourceElements2 = default(JavaScriptParser.sourceElements_return);

		CommonTree SkipSpace1_tree=null;
		CommonTree SkipSpace3_tree=null;
		CommonTree EOF4_tree=null;

		try { DebugEnterRule(GrammarFileName, "program");
		DebugLocation(64, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 1)) { return retval; }
			// JavaScript.g3:65:5: ( ( SkipSpace )* sourceElements ( SkipSpace )* EOF )
			DebugEnterAlt(1);
			// JavaScript.g3:65:7: ( SkipSpace )* sourceElements ( SkipSpace )* EOF
			{
			root_0 = (CommonTree)adaptor.Nil();

			DebugLocation(65, 16);
			// JavaScript.g3:65:16: ( SkipSpace )*
			try { DebugEnterSubRule(1);
			while (true)
			{
				int alt1=2;
				try { DebugEnterDecision(1, decisionCanBacktrack[1]);
				int LA1_0 = input.LA(1);

				if ((LA1_0==SkipSpace))
				{
					alt1=1;
				}


				} finally { DebugExitDecision(1); }
				switch ( alt1 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:65:16: SkipSpace
					{
					DebugLocation(65, 16);
					SkipSpace1=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_program351); if (state.failed) return retval;

					}
					break;

				default:
					goto loop1;
				}
			}

			loop1:
				;

			} finally { DebugExitSubRule(1); }

			DebugLocation(65, 19);
			PushFollow(Follow._sourceElements_in_program355);
			sourceElements2=sourceElements();
			PopFollow();
			if (state.failed) return retval;
			if ( state.backtracking == 0 ) adaptor.AddChild(root_0, sourceElements2.Tree);
			DebugLocation(65, 43);
			// JavaScript.g3:65:43: ( SkipSpace )*
			try { DebugEnterSubRule(2);
			while (true)
			{
				int alt2=2;
				try { DebugEnterDecision(2, decisionCanBacktrack[2]);
				int LA2_0 = input.LA(1);

				if ((LA2_0==SkipSpace))
				{
					alt2=1;
				}


				} finally { DebugExitDecision(2); }
				switch ( alt2 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:65:43: SkipSpace
					{
					DebugLocation(65, 43);
					SkipSpace3=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_program357); if (state.failed) return retval;

					}
					break;

				default:
					goto loop2;
				}
			}

			loop2:
				;

			} finally { DebugExitSubRule(2); }

			DebugLocation(65, 49);
			EOF4=(CommonToken)Match(input,EOF,Follow._EOF_in_program361); if (state.failed) return retval;

			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("program", 1);
			LeaveRule("program", 1);
			Leave_program();
			if (state.backtracking > 0) { Memoize(input, 1, program_StartIndex); }
		}
		DebugLocation(66, 4);
		} finally { DebugExitRule(GrammarFileName, "program"); }
		return retval;

	}
	// $ANTLR end "program"

	public class sourceElements_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_sourceElements();
	partial void Leave_sourceElements();

	// $ANTLR start "sourceElements"
	// JavaScript.g3:68:1: sourceElements : sourceElement ( ( SkipSpace )* sourceElement )* -> ^( STATEMENT_BLOCK ( sourceElement )+ ) ;
	[GrammarRule("sourceElements")]
	private JavaScriptParser.sourceElements_return sourceElements()
	{
		Enter_sourceElements();
		EnterRule("sourceElements", 2);
		TraceIn("sourceElements", 2);
		JavaScriptParser.sourceElements_return retval = new JavaScriptParser.sourceElements_return();
		retval.Start = (CommonToken)input.LT(1);
		int sourceElements_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken SkipSpace6=null;
		JavaScriptParser.sourceElement_return sourceElement5 = default(JavaScriptParser.sourceElement_return);
		JavaScriptParser.sourceElement_return sourceElement7 = default(JavaScriptParser.sourceElement_return);

		CommonTree SkipSpace6_tree=null;
		RewriteRuleITokenStream stream_SkipSpace=new RewriteRuleITokenStream(adaptor,"token SkipSpace");
		RewriteRuleSubtreeStream stream_sourceElement=new RewriteRuleSubtreeStream(adaptor,"rule sourceElement");
		try { DebugEnterRule(GrammarFileName, "sourceElements");
		DebugLocation(68, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 2)) { return retval; }
			// JavaScript.g3:69:5: ( sourceElement ( ( SkipSpace )* sourceElement )* -> ^( STATEMENT_BLOCK ( sourceElement )+ ) )
			DebugEnterAlt(1);
			// JavaScript.g3:69:7: sourceElement ( ( SkipSpace )* sourceElement )*
			{
			DebugLocation(69, 7);
			PushFollow(Follow._sourceElement_in_sourceElements379);
			sourceElement5=sourceElement();
			PopFollow();
			if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_sourceElement.Add(sourceElement5.Tree);
			DebugLocation(69, 21);
			// JavaScript.g3:69:21: ( ( SkipSpace )* sourceElement )*
			try { DebugEnterSubRule(4);
			while (true)
			{
				int alt4=2;
				try { DebugEnterDecision(4, decisionCanBacktrack[4]);
				try
				{
					alt4 = dfa4.Predict(input);
				}
				catch (NoViableAltException nvae)
				{
					DebugRecognitionException(nvae);
					throw;
				}
				} finally { DebugExitDecision(4); }
				switch ( alt4 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:69:22: ( SkipSpace )* sourceElement
					{
					DebugLocation(69, 22);
					// JavaScript.g3:69:22: ( SkipSpace )*
					try { DebugEnterSubRule(3);
					while (true)
					{
						int alt3=2;
						try { DebugEnterDecision(3, decisionCanBacktrack[3]);
						int LA3_0 = input.LA(1);

						if ((LA3_0==SkipSpace))
						{
							alt3=1;
						}


						} finally { DebugExitDecision(3); }
						switch ( alt3 )
						{
						case 1:
							DebugEnterAlt(1);
							// JavaScript.g3:69:22: SkipSpace
							{
							DebugLocation(69, 22);
							SkipSpace6=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_sourceElements382); if (state.failed) return retval; 
							if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace6);


							}
							break;

						default:
							goto loop3;
						}
					}

					loop3:
						;

					} finally { DebugExitSubRule(3); }

					DebugLocation(69, 33);
					PushFollow(Follow._sourceElement_in_sourceElements385);
					sourceElement7=sourceElement();
					PopFollow();
					if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_sourceElement.Add(sourceElement7.Tree);

					}
					break;

				default:
					goto loop4;
				}
			}

			loop4:
				;

			} finally { DebugExitSubRule(4); }



			{
			// AST REWRITE
			// elements: sourceElement
			// token labels: 
			// rule labels: retval
			// token list labels: 
			// rule list labels: 
			// wildcard labels: 
			if ( state.backtracking == 0 ) {
			retval.Tree = root_0;
			RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

			root_0 = (CommonTree)adaptor.Nil();
			// 70:9: -> ^( STATEMENT_BLOCK ( sourceElement )+ )
			{
				DebugLocation(70, 12);
				// JavaScript.g3:70:12: ^( STATEMENT_BLOCK ( sourceElement )+ )
				{
				CommonTree root_1 = (CommonTree)adaptor.Nil();
				DebugLocation(70, 14);
				root_1 = (CommonTree)adaptor.BecomeRoot((CommonTree)adaptor.Create(STATEMENT_BLOCK, "STATEMENT_BLOCK"), root_1);

				DebugLocation(70, 30);
				if ( !(stream_sourceElement.HasNext) )
				{
					throw new RewriteEarlyExitException();
				}
				while ( stream_sourceElement.HasNext )
				{
					DebugLocation(70, 30);
					adaptor.AddChild(root_1, stream_sourceElement.NextTree());

				}
				stream_sourceElement.Reset();

				adaptor.AddChild(root_0, root_1);
				}

			}

			retval.Tree = root_0;
			}
			}

			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("sourceElements", 2);
			LeaveRule("sourceElements", 2);
			Leave_sourceElements();
			if (state.backtracking > 0) { Memoize(input, 2, sourceElements_StartIndex); }
		}
		DebugLocation(71, 4);
		} finally { DebugExitRule(GrammarFileName, "sourceElements"); }
		return retval;

	}
	// $ANTLR end "sourceElements"

	public class sourceElement_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_sourceElement();
	partial void Leave_sourceElement();

	// $ANTLR start "sourceElement"
	// JavaScript.g3:73:1: sourceElement : ( functionDeclaration | statement );
	[GrammarRule("sourceElement")]
	private JavaScriptParser.sourceElement_return sourceElement()
	{
		Enter_sourceElement();
		EnterRule("sourceElement", 3);
		TraceIn("sourceElement", 3);
		JavaScriptParser.sourceElement_return retval = new JavaScriptParser.sourceElement_return();
		retval.Start = (CommonToken)input.LT(1);
		int sourceElement_StartIndex = input.Index;
		CommonTree root_0 = null;

		JavaScriptParser.functionDeclaration_return functionDeclaration8 = default(JavaScriptParser.functionDeclaration_return);
		JavaScriptParser.statement_return statement9 = default(JavaScriptParser.statement_return);


		try { DebugEnterRule(GrammarFileName, "sourceElement");
		DebugLocation(73, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 3)) { return retval; }
			// JavaScript.g3:74:5: ( functionDeclaration | statement )
			int alt5=2;
			try { DebugEnterDecision(5, decisionCanBacktrack[5]);
			try
			{
				alt5 = dfa5.Predict(input);
			}
			catch (NoViableAltException nvae)
			{
				DebugRecognitionException(nvae);
				throw;
			}
			} finally { DebugExitDecision(5); }
			switch (alt5)
			{
			case 1:
				DebugEnterAlt(1);
				// JavaScript.g3:74:7: functionDeclaration
				{
				root_0 = (CommonTree)adaptor.Nil();

				DebugLocation(74, 7);
				PushFollow(Follow._functionDeclaration_in_sourceElement421);
				functionDeclaration8=functionDeclaration();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) adaptor.AddChild(root_0, functionDeclaration8.Tree);

				}
				break;
			case 2:
				DebugEnterAlt(2);
				// JavaScript.g3:75:7: statement
				{
				root_0 = (CommonTree)adaptor.Nil();

				DebugLocation(75, 7);
				PushFollow(Follow._statement_in_sourceElement429);
				statement9=statement();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) adaptor.AddChild(root_0, statement9.Tree);

				}
				break;

			}
			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("sourceElement", 3);
			LeaveRule("sourceElement", 3);
			Leave_sourceElement();
			if (state.backtracking > 0) { Memoize(input, 3, sourceElement_StartIndex); }
		}
		DebugLocation(76, 4);
		} finally { DebugExitRule(GrammarFileName, "sourceElement"); }
		return retval;

	}
	// $ANTLR end "sourceElement"

	public class functionDeclaration_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_functionDeclaration();
	partial void Leave_functionDeclaration();

	// $ANTLR start "functionDeclaration"
	// JavaScript.g3:79:1: functionDeclaration : 'function' ( SkipSpace )* name= Identifier ( SkipSpace )* args= formalParameterList ( SkipSpace )* body= functionBody -> ^( FUNCTION $name $args $body) ;
	[GrammarRule("functionDeclaration")]
	private JavaScriptParser.functionDeclaration_return functionDeclaration()
	{
		Enter_functionDeclaration();
		EnterRule("functionDeclaration", 4);
		TraceIn("functionDeclaration", 4);
		JavaScriptParser.functionDeclaration_return retval = new JavaScriptParser.functionDeclaration_return();
		retval.Start = (CommonToken)input.LT(1);
		int functionDeclaration_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken name=null;
		CommonToken string_literal10=null;
		CommonToken SkipSpace11=null;
		CommonToken SkipSpace12=null;
		CommonToken SkipSpace13=null;
		JavaScriptParser.formalParameterList_return args = default(JavaScriptParser.formalParameterList_return);
		JavaScriptParser.functionBody_return body = default(JavaScriptParser.functionBody_return);

		CommonTree name_tree=null;
		CommonTree string_literal10_tree=null;
		CommonTree SkipSpace11_tree=null;
		CommonTree SkipSpace12_tree=null;
		CommonTree SkipSpace13_tree=null;
		RewriteRuleITokenStream stream_148=new RewriteRuleITokenStream(adaptor,"token 148");
		RewriteRuleITokenStream stream_SkipSpace=new RewriteRuleITokenStream(adaptor,"token SkipSpace");
		RewriteRuleITokenStream stream_Identifier=new RewriteRuleITokenStream(adaptor,"token Identifier");
		RewriteRuleSubtreeStream stream_formalParameterList=new RewriteRuleSubtreeStream(adaptor,"rule formalParameterList");
		RewriteRuleSubtreeStream stream_functionBody=new RewriteRuleSubtreeStream(adaptor,"rule functionBody");
		try { DebugEnterRule(GrammarFileName, "functionDeclaration");
		DebugLocation(79, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 4)) { return retval; }
			// JavaScript.g3:80:5: ( 'function' ( SkipSpace )* name= Identifier ( SkipSpace )* args= formalParameterList ( SkipSpace )* body= functionBody -> ^( FUNCTION $name $args $body) )
			DebugEnterAlt(1);
			// JavaScript.g3:80:7: 'function' ( SkipSpace )* name= Identifier ( SkipSpace )* args= formalParameterList ( SkipSpace )* body= functionBody
			{
			DebugLocation(80, 7);
			string_literal10=(CommonToken)Match(input,148,Follow._148_in_functionDeclaration447); if (state.failed) return retval; 
			if ( state.backtracking == 0 ) stream_148.Add(string_literal10);

			DebugLocation(80, 18);
			// JavaScript.g3:80:18: ( SkipSpace )*
			try { DebugEnterSubRule(6);
			while (true)
			{
				int alt6=2;
				try { DebugEnterDecision(6, decisionCanBacktrack[6]);
				int LA6_0 = input.LA(1);

				if ((LA6_0==SkipSpace))
				{
					alt6=1;
				}


				} finally { DebugExitDecision(6); }
				switch ( alt6 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:80:18: SkipSpace
					{
					DebugLocation(80, 18);
					SkipSpace11=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_functionDeclaration449); if (state.failed) return retval; 
					if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace11);


					}
					break;

				default:
					goto loop6;
				}
			}

			loop6:
				;

			} finally { DebugExitSubRule(6); }

			DebugLocation(80, 33);
			name=(CommonToken)Match(input,Identifier,Follow._Identifier_in_functionDeclaration454); if (state.failed) return retval; 
			if ( state.backtracking == 0 ) stream_Identifier.Add(name);

			DebugLocation(80, 45);
			// JavaScript.g3:80:45: ( SkipSpace )*
			try { DebugEnterSubRule(7);
			while (true)
			{
				int alt7=2;
				try { DebugEnterDecision(7, decisionCanBacktrack[7]);
				int LA7_0 = input.LA(1);

				if ((LA7_0==SkipSpace))
				{
					alt7=1;
				}


				} finally { DebugExitDecision(7); }
				switch ( alt7 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:80:45: SkipSpace
					{
					DebugLocation(80, 45);
					SkipSpace12=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_functionDeclaration456); if (state.failed) return retval; 
					if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace12);


					}
					break;

				default:
					goto loop7;
				}
			}

			loop7:
				;

			} finally { DebugExitSubRule(7); }

			DebugLocation(80, 60);
			PushFollow(Follow._formalParameterList_in_functionDeclaration461);
			args=formalParameterList();
			PopFollow();
			if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_formalParameterList.Add(args.Tree);
			DebugLocation(80, 81);
			// JavaScript.g3:80:81: ( SkipSpace )*
			try { DebugEnterSubRule(8);
			while (true)
			{
				int alt8=2;
				try { DebugEnterDecision(8, decisionCanBacktrack[8]);
				int LA8_0 = input.LA(1);

				if ((LA8_0==SkipSpace))
				{
					alt8=1;
				}


				} finally { DebugExitDecision(8); }
				switch ( alt8 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:80:81: SkipSpace
					{
					DebugLocation(80, 81);
					SkipSpace13=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_functionDeclaration463); if (state.failed) return retval; 
					if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace13);


					}
					break;

				default:
					goto loop8;
				}
			}

			loop8:
				;

			} finally { DebugExitSubRule(8); }

			DebugLocation(80, 96);
			PushFollow(Follow._functionBody_in_functionDeclaration468);
			body=functionBody();
			PopFollow();
			if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_functionBody.Add(body.Tree);


			{
			// AST REWRITE
			// elements: name, args, body
			// token labels: name
			// rule labels: args, body, retval
			// token list labels: 
			// rule list labels: 
			// wildcard labels: 
			if ( state.backtracking == 0 ) {
			retval.Tree = root_0;
			RewriteRuleITokenStream stream_name=new RewriteRuleITokenStream(adaptor,"token name",name);
			RewriteRuleSubtreeStream stream_args=new RewriteRuleSubtreeStream(adaptor,"rule args",args!=null?args.Tree:null);
			RewriteRuleSubtreeStream stream_body=new RewriteRuleSubtreeStream(adaptor,"rule body",body!=null?body.Tree:null);
			RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

			root_0 = (CommonTree)adaptor.Nil();
			// 81:9: -> ^( FUNCTION $name $args $body)
			{
				DebugLocation(81, 12);
				// JavaScript.g3:81:12: ^( FUNCTION $name $args $body)
				{
				CommonTree root_1 = (CommonTree)adaptor.Nil();
				DebugLocation(81, 14);
				root_1 = (CommonTree)adaptor.BecomeRoot((CommonTree)adaptor.Create(FUNCTION, "FUNCTION"), root_1);

				DebugLocation(81, 24);
				adaptor.AddChild(root_1, stream_name.NextNode());
				DebugLocation(81, 30);
				adaptor.AddChild(root_1, stream_args.NextTree());
				DebugLocation(81, 36);
				adaptor.AddChild(root_1, stream_body.NextTree());

				adaptor.AddChild(root_0, root_1);
				}

			}

			retval.Tree = root_0;
			}
			}

			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("functionDeclaration", 4);
			LeaveRule("functionDeclaration", 4);
			Leave_functionDeclaration();
			if (state.backtracking > 0) { Memoize(input, 4, functionDeclaration_StartIndex); }
		}
		DebugLocation(82, 4);
		} finally { DebugExitRule(GrammarFileName, "functionDeclaration"); }
		return retval;

	}
	// $ANTLR end "functionDeclaration"

	public class functionExpression_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_functionExpression();
	partial void Leave_functionExpression();

	// $ANTLR start "functionExpression"
	// JavaScript.g3:84:1: functionExpression : 'function' ( SkipSpace )* (name= Identifier )? ( SkipSpace )* args= formalParameterList ( SkipSpace )* body= functionBody -> ^( FUNCTION ( $name)? $args $body) ;
	[GrammarRule("functionExpression")]
	private JavaScriptParser.functionExpression_return functionExpression()
	{
		Enter_functionExpression();
		EnterRule("functionExpression", 5);
		TraceIn("functionExpression", 5);
		JavaScriptParser.functionExpression_return retval = new JavaScriptParser.functionExpression_return();
		retval.Start = (CommonToken)input.LT(1);
		int functionExpression_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken name=null;
		CommonToken string_literal14=null;
		CommonToken SkipSpace15=null;
		CommonToken SkipSpace16=null;
		CommonToken SkipSpace17=null;
		JavaScriptParser.formalParameterList_return args = default(JavaScriptParser.formalParameterList_return);
		JavaScriptParser.functionBody_return body = default(JavaScriptParser.functionBody_return);

		CommonTree name_tree=null;
		CommonTree string_literal14_tree=null;
		CommonTree SkipSpace15_tree=null;
		CommonTree SkipSpace16_tree=null;
		CommonTree SkipSpace17_tree=null;
		RewriteRuleITokenStream stream_148=new RewriteRuleITokenStream(adaptor,"token 148");
		RewriteRuleITokenStream stream_SkipSpace=new RewriteRuleITokenStream(adaptor,"token SkipSpace");
		RewriteRuleITokenStream stream_Identifier=new RewriteRuleITokenStream(adaptor,"token Identifier");
		RewriteRuleSubtreeStream stream_formalParameterList=new RewriteRuleSubtreeStream(adaptor,"rule formalParameterList");
		RewriteRuleSubtreeStream stream_functionBody=new RewriteRuleSubtreeStream(adaptor,"rule functionBody");
		try { DebugEnterRule(GrammarFileName, "functionExpression");
		DebugLocation(84, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 5)) { return retval; }
			// JavaScript.g3:85:5: ( 'function' ( SkipSpace )* (name= Identifier )? ( SkipSpace )* args= formalParameterList ( SkipSpace )* body= functionBody -> ^( FUNCTION ( $name)? $args $body) )
			DebugEnterAlt(1);
			// JavaScript.g3:85:7: 'function' ( SkipSpace )* (name= Identifier )? ( SkipSpace )* args= formalParameterList ( SkipSpace )* body= functionBody
			{
			DebugLocation(85, 7);
			string_literal14=(CommonToken)Match(input,148,Follow._148_in_functionExpression508); if (state.failed) return retval; 
			if ( state.backtracking == 0 ) stream_148.Add(string_literal14);

			DebugLocation(85, 18);
			// JavaScript.g3:85:18: ( SkipSpace )*
			try { DebugEnterSubRule(9);
			while (true)
			{
				int alt9=2;
				try { DebugEnterDecision(9, decisionCanBacktrack[9]);
				int LA9_0 = input.LA(1);

				if ((LA9_0==SkipSpace))
				{
					int LA9_2 = input.LA(2);

					if ((EvaluatePredicate(synpred9_JavaScript_fragment)))
					{
						alt9=1;
					}


				}


				} finally { DebugExitDecision(9); }
				switch ( alt9 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:85:18: SkipSpace
					{
					DebugLocation(85, 18);
					SkipSpace15=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_functionExpression510); if (state.failed) return retval; 
					if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace15);


					}
					break;

				default:
					goto loop9;
				}
			}

			loop9:
				;

			} finally { DebugExitSubRule(9); }

			DebugLocation(85, 33);
			// JavaScript.g3:85:33: (name= Identifier )?
			int alt10=2;
			try { DebugEnterSubRule(10);
			try { DebugEnterDecision(10, decisionCanBacktrack[10]);
			int LA10_0 = input.LA(1);

			if ((LA10_0==Identifier))
			{
				alt10=1;
			}
			} finally { DebugExitDecision(10); }
			switch (alt10)
			{
			case 1:
				DebugEnterAlt(1);
				// JavaScript.g3:85:33: name= Identifier
				{
				DebugLocation(85, 33);
				name=(CommonToken)Match(input,Identifier,Follow._Identifier_in_functionExpression515); if (state.failed) return retval; 
				if ( state.backtracking == 0 ) stream_Identifier.Add(name);


				}
				break;

			}
			} finally { DebugExitSubRule(10); }

			DebugLocation(85, 46);
			// JavaScript.g3:85:46: ( SkipSpace )*
			try { DebugEnterSubRule(11);
			while (true)
			{
				int alt11=2;
				try { DebugEnterDecision(11, decisionCanBacktrack[11]);
				int LA11_0 = input.LA(1);

				if ((LA11_0==SkipSpace))
				{
					alt11=1;
				}


				} finally { DebugExitDecision(11); }
				switch ( alt11 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:85:46: SkipSpace
					{
					DebugLocation(85, 46);
					SkipSpace16=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_functionExpression518); if (state.failed) return retval; 
					if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace16);


					}
					break;

				default:
					goto loop11;
				}
			}

			loop11:
				;

			} finally { DebugExitSubRule(11); }

			DebugLocation(85, 61);
			PushFollow(Follow._formalParameterList_in_functionExpression523);
			args=formalParameterList();
			PopFollow();
			if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_formalParameterList.Add(args.Tree);
			DebugLocation(85, 82);
			// JavaScript.g3:85:82: ( SkipSpace )*
			try { DebugEnterSubRule(12);
			while (true)
			{
				int alt12=2;
				try { DebugEnterDecision(12, decisionCanBacktrack[12]);
				int LA12_0 = input.LA(1);

				if ((LA12_0==SkipSpace))
				{
					alt12=1;
				}


				} finally { DebugExitDecision(12); }
				switch ( alt12 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:85:82: SkipSpace
					{
					DebugLocation(85, 82);
					SkipSpace17=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_functionExpression525); if (state.failed) return retval; 
					if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace17);


					}
					break;

				default:
					goto loop12;
				}
			}

			loop12:
				;

			} finally { DebugExitSubRule(12); }

			DebugLocation(85, 97);
			PushFollow(Follow._functionBody_in_functionExpression530);
			body=functionBody();
			PopFollow();
			if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_functionBody.Add(body.Tree);


			{
			// AST REWRITE
			// elements: name, args, body
			// token labels: name
			// rule labels: args, body, retval
			// token list labels: 
			// rule list labels: 
			// wildcard labels: 
			if ( state.backtracking == 0 ) {
			retval.Tree = root_0;
			RewriteRuleITokenStream stream_name=new RewriteRuleITokenStream(adaptor,"token name",name);
			RewriteRuleSubtreeStream stream_args=new RewriteRuleSubtreeStream(adaptor,"rule args",args!=null?args.Tree:null);
			RewriteRuleSubtreeStream stream_body=new RewriteRuleSubtreeStream(adaptor,"rule body",body!=null?body.Tree:null);
			RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

			root_0 = (CommonTree)adaptor.Nil();
			// 86:9: -> ^( FUNCTION ( $name)? $args $body)
			{
				DebugLocation(86, 12);
				// JavaScript.g3:86:12: ^( FUNCTION ( $name)? $args $body)
				{
				CommonTree root_1 = (CommonTree)adaptor.Nil();
				DebugLocation(86, 14);
				root_1 = (CommonTree)adaptor.BecomeRoot((CommonTree)adaptor.Create(FUNCTION, "FUNCTION"), root_1);

				DebugLocation(86, 24);
				// JavaScript.g3:86:24: ( $name)?
				if ( stream_name.HasNext )
				{
					DebugLocation(86, 24);
					adaptor.AddChild(root_1, stream_name.NextNode());

				}
				stream_name.Reset();
				DebugLocation(86, 31);
				adaptor.AddChild(root_1, stream_args.NextTree());
				DebugLocation(86, 37);
				adaptor.AddChild(root_1, stream_body.NextTree());

				adaptor.AddChild(root_0, root_1);
				}

			}

			retval.Tree = root_0;
			}
			}

			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("functionExpression", 5);
			LeaveRule("functionExpression", 5);
			Leave_functionExpression();
			if (state.backtracking > 0) { Memoize(input, 5, functionExpression_StartIndex); }
		}
		DebugLocation(87, 4);
		} finally { DebugExitRule(GrammarFileName, "functionExpression"); }
		return retval;

	}
	// $ANTLR end "functionExpression"

	public class formalParameterList_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_formalParameterList();
	partial void Leave_formalParameterList();

	// $ANTLR start "formalParameterList"
	// JavaScript.g3:89:1: formalParameterList : '(' ( ( SkipSpace )* Identifier ( ( SkipSpace )* ',' ( SkipSpace )* Identifier )* )? ( SkipSpace )* ')' -> ^( ARGS ( Identifier )* ) ;
	[GrammarRule("formalParameterList")]
	private JavaScriptParser.formalParameterList_return formalParameterList()
	{
		Enter_formalParameterList();
		EnterRule("formalParameterList", 6);
		TraceIn("formalParameterList", 6);
		JavaScriptParser.formalParameterList_return retval = new JavaScriptParser.formalParameterList_return();
		retval.Start = (CommonToken)input.LT(1);
		int formalParameterList_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken char_literal18=null;
		CommonToken SkipSpace19=null;
		CommonToken Identifier20=null;
		CommonToken SkipSpace21=null;
		CommonToken char_literal22=null;
		CommonToken SkipSpace23=null;
		CommonToken Identifier24=null;
		CommonToken SkipSpace25=null;
		CommonToken char_literal26=null;

		CommonTree char_literal18_tree=null;
		CommonTree SkipSpace19_tree=null;
		CommonTree Identifier20_tree=null;
		CommonTree SkipSpace21_tree=null;
		CommonTree char_literal22_tree=null;
		CommonTree SkipSpace23_tree=null;
		CommonTree Identifier24_tree=null;
		CommonTree SkipSpace25_tree=null;
		CommonTree char_literal26_tree=null;
		RewriteRuleITokenStream stream_136=new RewriteRuleITokenStream(adaptor,"token 136");
		RewriteRuleITokenStream stream_SkipSpace=new RewriteRuleITokenStream(adaptor,"token SkipSpace");
		RewriteRuleITokenStream stream_Identifier=new RewriteRuleITokenStream(adaptor,"token Identifier");
		RewriteRuleITokenStream stream_COMMA=new RewriteRuleITokenStream(adaptor,"token COMMA");
		RewriteRuleITokenStream stream_137=new RewriteRuleITokenStream(adaptor,"token 137");

		try { DebugEnterRule(GrammarFileName, "formalParameterList");
		DebugLocation(89, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 6)) { return retval; }
			// JavaScript.g3:90:5: ( '(' ( ( SkipSpace )* Identifier ( ( SkipSpace )* ',' ( SkipSpace )* Identifier )* )? ( SkipSpace )* ')' -> ^( ARGS ( Identifier )* ) )
			DebugEnterAlt(1);
			// JavaScript.g3:90:7: '(' ( ( SkipSpace )* Identifier ( ( SkipSpace )* ',' ( SkipSpace )* Identifier )* )? ( SkipSpace )* ')'
			{
			DebugLocation(90, 7);
			char_literal18=(CommonToken)Match(input,136,Follow._136_in_formalParameterList571); if (state.failed) return retval; 
			if ( state.backtracking == 0 ) stream_136.Add(char_literal18);

			DebugLocation(90, 11);
			// JavaScript.g3:90:11: ( ( SkipSpace )* Identifier ( ( SkipSpace )* ',' ( SkipSpace )* Identifier )* )?
			int alt17=2;
			try { DebugEnterSubRule(17);
			try { DebugEnterDecision(17, decisionCanBacktrack[17]);
			try
			{
				alt17 = dfa17.Predict(input);
			}
			catch (NoViableAltException nvae)
			{
				DebugRecognitionException(nvae);
				throw;
			}
			} finally { DebugExitDecision(17); }
			switch (alt17)
			{
			case 1:
				DebugEnterAlt(1);
				// JavaScript.g3:90:12: ( SkipSpace )* Identifier ( ( SkipSpace )* ',' ( SkipSpace )* Identifier )*
				{
				DebugLocation(90, 12);
				// JavaScript.g3:90:12: ( SkipSpace )*
				try { DebugEnterSubRule(13);
				while (true)
				{
					int alt13=2;
					try { DebugEnterDecision(13, decisionCanBacktrack[13]);
					int LA13_0 = input.LA(1);

					if ((LA13_0==SkipSpace))
					{
						alt13=1;
					}


					} finally { DebugExitDecision(13); }
					switch ( alt13 )
					{
					case 1:
						DebugEnterAlt(1);
						// JavaScript.g3:90:12: SkipSpace
						{
						DebugLocation(90, 12);
						SkipSpace19=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_formalParameterList574); if (state.failed) return retval; 
						if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace19);


						}
						break;

					default:
						goto loop13;
					}
				}

				loop13:
					;

				} finally { DebugExitSubRule(13); }

				DebugLocation(90, 23);
				Identifier20=(CommonToken)Match(input,Identifier,Follow._Identifier_in_formalParameterList577); if (state.failed) return retval; 
				if ( state.backtracking == 0 ) stream_Identifier.Add(Identifier20);

				DebugLocation(90, 34);
				// JavaScript.g3:90:34: ( ( SkipSpace )* ',' ( SkipSpace )* Identifier )*
				try { DebugEnterSubRule(16);
				while (true)
				{
					int alt16=2;
					try { DebugEnterDecision(16, decisionCanBacktrack[16]);
					try
					{
						alt16 = dfa16.Predict(input);
					}
					catch (NoViableAltException nvae)
					{
						DebugRecognitionException(nvae);
						throw;
					}
					} finally { DebugExitDecision(16); }
					switch ( alt16 )
					{
					case 1:
						DebugEnterAlt(1);
						// JavaScript.g3:90:35: ( SkipSpace )* ',' ( SkipSpace )* Identifier
						{
						DebugLocation(90, 35);
						// JavaScript.g3:90:35: ( SkipSpace )*
						try { DebugEnterSubRule(14);
						while (true)
						{
							int alt14=2;
							try { DebugEnterDecision(14, decisionCanBacktrack[14]);
							int LA14_0 = input.LA(1);

							if ((LA14_0==SkipSpace))
							{
								alt14=1;
							}


							} finally { DebugExitDecision(14); }
							switch ( alt14 )
							{
							case 1:
								DebugEnterAlt(1);
								// JavaScript.g3:90:35: SkipSpace
								{
								DebugLocation(90, 35);
								SkipSpace21=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_formalParameterList580); if (state.failed) return retval; 
								if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace21);


								}
								break;

							default:
								goto loop14;
							}
						}

						loop14:
							;

						} finally { DebugExitSubRule(14); }

						DebugLocation(90, 46);
						char_literal22=(CommonToken)Match(input,COMMA,Follow._COMMA_in_formalParameterList583); if (state.failed) return retval; 
						if ( state.backtracking == 0 ) stream_COMMA.Add(char_literal22);

						DebugLocation(90, 50);
						// JavaScript.g3:90:50: ( SkipSpace )*
						try { DebugEnterSubRule(15);
						while (true)
						{
							int alt15=2;
							try { DebugEnterDecision(15, decisionCanBacktrack[15]);
							int LA15_0 = input.LA(1);

							if ((LA15_0==SkipSpace))
							{
								alt15=1;
							}


							} finally { DebugExitDecision(15); }
							switch ( alt15 )
							{
							case 1:
								DebugEnterAlt(1);
								// JavaScript.g3:90:50: SkipSpace
								{
								DebugLocation(90, 50);
								SkipSpace23=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_formalParameterList585); if (state.failed) return retval; 
								if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace23);


								}
								break;

							default:
								goto loop15;
							}
						}

						loop15:
							;

						} finally { DebugExitSubRule(15); }

						DebugLocation(90, 61);
						Identifier24=(CommonToken)Match(input,Identifier,Follow._Identifier_in_formalParameterList588); if (state.failed) return retval; 
						if ( state.backtracking == 0 ) stream_Identifier.Add(Identifier24);


						}
						break;

					default:
						goto loop16;
					}
				}

				loop16:
					;

				} finally { DebugExitSubRule(16); }


				}
				break;

			}
			} finally { DebugExitSubRule(17); }

			DebugLocation(90, 76);
			// JavaScript.g3:90:76: ( SkipSpace )*
			try { DebugEnterSubRule(18);
			while (true)
			{
				int alt18=2;
				try { DebugEnterDecision(18, decisionCanBacktrack[18]);
				int LA18_0 = input.LA(1);

				if ((LA18_0==SkipSpace))
				{
					alt18=1;
				}


				} finally { DebugExitDecision(18); }
				switch ( alt18 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:90:76: SkipSpace
					{
					DebugLocation(90, 76);
					SkipSpace25=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_formalParameterList594); if (state.failed) return retval; 
					if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace25);


					}
					break;

				default:
					goto loop18;
				}
			}

			loop18:
				;

			} finally { DebugExitSubRule(18); }

			DebugLocation(90, 87);
			char_literal26=(CommonToken)Match(input,137,Follow._137_in_formalParameterList597); if (state.failed) return retval; 
			if ( state.backtracking == 0 ) stream_137.Add(char_literal26);



			{
			// AST REWRITE
			// elements: Identifier
			// token labels: 
			// rule labels: retval
			// token list labels: 
			// rule list labels: 
			// wildcard labels: 
			if ( state.backtracking == 0 ) {
			retval.Tree = root_0;
			RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

			root_0 = (CommonTree)adaptor.Nil();
			// 91:9: -> ^( ARGS ( Identifier )* )
			{
				DebugLocation(91, 12);
				// JavaScript.g3:91:12: ^( ARGS ( Identifier )* )
				{
				CommonTree root_1 = (CommonTree)adaptor.Nil();
				DebugLocation(91, 14);
				root_1 = (CommonTree)adaptor.BecomeRoot((CommonTree)adaptor.Create(ARGS, "ARGS"), root_1);

				DebugLocation(91, 19);
				// JavaScript.g3:91:19: ( Identifier )*
				while ( stream_Identifier.HasNext )
				{
					DebugLocation(91, 19);
					adaptor.AddChild(root_1, stream_Identifier.NextNode());

				}
				stream_Identifier.Reset();

				adaptor.AddChild(root_0, root_1);
				}

			}

			retval.Tree = root_0;
			}
			}

			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("formalParameterList", 6);
			LeaveRule("formalParameterList", 6);
			Leave_formalParameterList();
			if (state.backtracking > 0) { Memoize(input, 6, formalParameterList_StartIndex); }
		}
		DebugLocation(92, 4);
		} finally { DebugExitRule(GrammarFileName, "formalParameterList"); }
		return retval;

	}
	// $ANTLR end "formalParameterList"

	public class functionBody_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_functionBody();
	partial void Leave_functionBody();

	// $ANTLR start "functionBody"
	// JavaScript.g3:94:1: functionBody : '{' ( SkipSpace )* (body= sourceElements ( SkipSpace )* )? '}' -> ^( FUNCTION_BODY ( $body)? ) ;
	[GrammarRule("functionBody")]
	private JavaScriptParser.functionBody_return functionBody()
	{
		Enter_functionBody();
		EnterRule("functionBody", 7);
		TraceIn("functionBody", 7);
		JavaScriptParser.functionBody_return retval = new JavaScriptParser.functionBody_return();
		retval.Start = (CommonToken)input.LT(1);
		int functionBody_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken char_literal27=null;
		CommonToken SkipSpace28=null;
		CommonToken SkipSpace29=null;
		CommonToken char_literal30=null;
		JavaScriptParser.sourceElements_return body = default(JavaScriptParser.sourceElements_return);

		CommonTree char_literal27_tree=null;
		CommonTree SkipSpace28_tree=null;
		CommonTree SkipSpace29_tree=null;
		CommonTree char_literal30_tree=null;
		RewriteRuleITokenStream stream_153=new RewriteRuleITokenStream(adaptor,"token 153");
		RewriteRuleITokenStream stream_SkipSpace=new RewriteRuleITokenStream(adaptor,"token SkipSpace");
		RewriteRuleITokenStream stream_154=new RewriteRuleITokenStream(adaptor,"token 154");
		RewriteRuleSubtreeStream stream_sourceElements=new RewriteRuleSubtreeStream(adaptor,"rule sourceElements");
		try { DebugEnterRule(GrammarFileName, "functionBody");
		DebugLocation(94, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 7)) { return retval; }
			// JavaScript.g3:95:5: ( '{' ( SkipSpace )* (body= sourceElements ( SkipSpace )* )? '}' -> ^( FUNCTION_BODY ( $body)? ) )
			DebugEnterAlt(1);
			// JavaScript.g3:95:7: '{' ( SkipSpace )* (body= sourceElements ( SkipSpace )* )? '}'
			{
			DebugLocation(95, 7);
			char_literal27=(CommonToken)Match(input,153,Follow._153_in_functionBody631); if (state.failed) return retval; 
			if ( state.backtracking == 0 ) stream_153.Add(char_literal27);

			DebugLocation(95, 11);
			// JavaScript.g3:95:11: ( SkipSpace )*
			try { DebugEnterSubRule(19);
			while (true)
			{
				int alt19=2;
				try { DebugEnterDecision(19, decisionCanBacktrack[19]);
				int LA19_0 = input.LA(1);

				if ((LA19_0==SkipSpace))
				{
					alt19=1;
				}


				} finally { DebugExitDecision(19); }
				switch ( alt19 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:95:11: SkipSpace
					{
					DebugLocation(95, 11);
					SkipSpace28=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_functionBody633); if (state.failed) return retval; 
					if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace28);


					}
					break;

				default:
					goto loop19;
				}
			}

			loop19:
				;

			} finally { DebugExitSubRule(19); }

			DebugLocation(95, 22);
			// JavaScript.g3:95:22: (body= sourceElements ( SkipSpace )* )?
			int alt21=2;
			try { DebugEnterSubRule(21);
			try { DebugEnterDecision(21, decisionCanBacktrack[21]);
			int LA21_0 = input.LA(1);

			if ((LA21_0==BIT_NOT||(LA21_0>=BREAK && LA21_0<=BoolLiteral)||LA21_0==CONTINUE||LA21_0==DELETE||LA21_0==DOUBLE_NOT||LA21_0==FALSE||LA21_0==IMPORT_START||LA21_0==Identifier||LA21_0==MINUS||LA21_0==MINUS_INC||LA21_0==NEW||(LA21_0>=NOT && LA21_0<=NULL)||LA21_0==NumericLiteral||LA21_0==PLUS||LA21_0==PLUS_INC||LA21_0==RETURN||(LA21_0>=RegularExpressionLiteral && LA21_0<=SEMI)||(LA21_0>=StringLiteral && LA21_0<=THROW)||LA21_0==TRY||LA21_0==TYPE_OF||(LA21_0>=VAR && LA21_0<=VOID)||LA21_0==136||LA21_0==141||LA21_0==145||(LA21_0>=147 && LA21_0<=153)))
			{
				alt21=1;
			}
			} finally { DebugExitDecision(21); }
			switch (alt21)
			{
			case 1:
				DebugEnterAlt(1);
				// JavaScript.g3:95:23: body= sourceElements ( SkipSpace )*
				{
				DebugLocation(95, 27);
				PushFollow(Follow._sourceElements_in_functionBody639);
				body=sourceElements();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_sourceElements.Add(body.Tree);
				DebugLocation(95, 43);
				// JavaScript.g3:95:43: ( SkipSpace )*
				try { DebugEnterSubRule(20);
				while (true)
				{
					int alt20=2;
					try { DebugEnterDecision(20, decisionCanBacktrack[20]);
					int LA20_0 = input.LA(1);

					if ((LA20_0==SkipSpace))
					{
						alt20=1;
					}


					} finally { DebugExitDecision(20); }
					switch ( alt20 )
					{
					case 1:
						DebugEnterAlt(1);
						// JavaScript.g3:95:43: SkipSpace
						{
						DebugLocation(95, 43);
						SkipSpace29=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_functionBody641); if (state.failed) return retval; 
						if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace29);


						}
						break;

					default:
						goto loop20;
					}
				}

				loop20:
					;

				} finally { DebugExitSubRule(20); }


				}
				break;

			}
			} finally { DebugExitSubRule(21); }

			DebugLocation(95, 56);
			char_literal30=(CommonToken)Match(input,154,Follow._154_in_functionBody646); if (state.failed) return retval; 
			if ( state.backtracking == 0 ) stream_154.Add(char_literal30);



			{
			// AST REWRITE
			// elements: body
			// token labels: 
			// rule labels: body, retval
			// token list labels: 
			// rule list labels: 
			// wildcard labels: 
			if ( state.backtracking == 0 ) {
			retval.Tree = root_0;
			RewriteRuleSubtreeStream stream_body=new RewriteRuleSubtreeStream(adaptor,"rule body",body!=null?body.Tree:null);
			RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

			root_0 = (CommonTree)adaptor.Nil();
			// 96:9: -> ^( FUNCTION_BODY ( $body)? )
			{
				DebugLocation(96, 12);
				// JavaScript.g3:96:12: ^( FUNCTION_BODY ( $body)? )
				{
				CommonTree root_1 = (CommonTree)adaptor.Nil();
				DebugLocation(96, 14);
				root_1 = (CommonTree)adaptor.BecomeRoot((CommonTree)adaptor.Create(FUNCTION_BODY, "FUNCTION_BODY"), root_1);

				DebugLocation(96, 29);
				// JavaScript.g3:96:29: ( $body)?
				if ( stream_body.HasNext )
				{
					DebugLocation(96, 29);
					adaptor.AddChild(root_1, stream_body.NextTree());

				}
				stream_body.Reset();

				adaptor.AddChild(root_0, root_1);
				}

			}

			retval.Tree = root_0;
			}
			}

			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("functionBody", 7);
			LeaveRule("functionBody", 7);
			Leave_functionBody();
			if (state.backtracking > 0) { Memoize(input, 7, functionBody_StartIndex); }
		}
		DebugLocation(97, 4);
		} finally { DebugExitRule(GrammarFileName, "functionBody"); }
		return retval;

	}
	// $ANTLR end "functionBody"

	public class statement_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_statement();
	partial void Leave_statement();

	// $ANTLR start "statement"
	// JavaScript.g3:100:1: statement : ( statementBlock | variableStatement | emptyStatement | expressionStatement | ifStatement | iterationStatement | continueStatement | breakStatement | returnStatement | withStatement | labelledStatement | switchStatement | throwStatement | tryStatement );
	[GrammarRule("statement")]
	private JavaScriptParser.statement_return statement()
	{
		Enter_statement();
		EnterRule("statement", 8);
		TraceIn("statement", 8);
		JavaScriptParser.statement_return retval = new JavaScriptParser.statement_return();
		retval.Start = (CommonToken)input.LT(1);
		int statement_StartIndex = input.Index;
		CommonTree root_0 = null;

		JavaScriptParser.statementBlock_return statementBlock31 = default(JavaScriptParser.statementBlock_return);
		JavaScriptParser.variableStatement_return variableStatement32 = default(JavaScriptParser.variableStatement_return);
		JavaScriptParser.emptyStatement_return emptyStatement33 = default(JavaScriptParser.emptyStatement_return);
		JavaScriptParser.expressionStatement_return expressionStatement34 = default(JavaScriptParser.expressionStatement_return);
		JavaScriptParser.ifStatement_return ifStatement35 = default(JavaScriptParser.ifStatement_return);
		JavaScriptParser.iterationStatement_return iterationStatement36 = default(JavaScriptParser.iterationStatement_return);
		JavaScriptParser.continueStatement_return continueStatement37 = default(JavaScriptParser.continueStatement_return);
		JavaScriptParser.breakStatement_return breakStatement38 = default(JavaScriptParser.breakStatement_return);
		JavaScriptParser.returnStatement_return returnStatement39 = default(JavaScriptParser.returnStatement_return);
		JavaScriptParser.withStatement_return withStatement40 = default(JavaScriptParser.withStatement_return);
		JavaScriptParser.labelledStatement_return labelledStatement41 = default(JavaScriptParser.labelledStatement_return);
		JavaScriptParser.switchStatement_return switchStatement42 = default(JavaScriptParser.switchStatement_return);
		JavaScriptParser.throwStatement_return throwStatement43 = default(JavaScriptParser.throwStatement_return);
		JavaScriptParser.tryStatement_return tryStatement44 = default(JavaScriptParser.tryStatement_return);


		try { DebugEnterRule(GrammarFileName, "statement");
		DebugLocation(100, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 8)) { return retval; }
			// JavaScript.g3:101:5: ( statementBlock | variableStatement | emptyStatement | expressionStatement | ifStatement | iterationStatement | continueStatement | breakStatement | returnStatement | withStatement | labelledStatement | switchStatement | throwStatement | tryStatement )
			int alt22=14;
			try { DebugEnterDecision(22, decisionCanBacktrack[22]);
			try
			{
				alt22 = dfa22.Predict(input);
			}
			catch (NoViableAltException nvae)
			{
				DebugRecognitionException(nvae);
				throw;
			}
			} finally { DebugExitDecision(22); }
			switch (alt22)
			{
			case 1:
				DebugEnterAlt(1);
				// JavaScript.g3:101:7: statementBlock
				{
				root_0 = (CommonTree)adaptor.Nil();

				DebugLocation(101, 7);
				PushFollow(Follow._statementBlock_in_statement682);
				statementBlock31=statementBlock();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) adaptor.AddChild(root_0, statementBlock31.Tree);

				}
				break;
			case 2:
				DebugEnterAlt(2);
				// JavaScript.g3:102:7: variableStatement
				{
				root_0 = (CommonTree)adaptor.Nil();

				DebugLocation(102, 7);
				PushFollow(Follow._variableStatement_in_statement690);
				variableStatement32=variableStatement();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) adaptor.AddChild(root_0, variableStatement32.Tree);

				}
				break;
			case 3:
				DebugEnterAlt(3);
				// JavaScript.g3:103:7: emptyStatement
				{
				root_0 = (CommonTree)adaptor.Nil();

				DebugLocation(103, 7);
				PushFollow(Follow._emptyStatement_in_statement698);
				emptyStatement33=emptyStatement();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) adaptor.AddChild(root_0, emptyStatement33.Tree);

				}
				break;
			case 4:
				DebugEnterAlt(4);
				// JavaScript.g3:104:7: expressionStatement
				{
				root_0 = (CommonTree)adaptor.Nil();

				DebugLocation(104, 7);
				PushFollow(Follow._expressionStatement_in_statement706);
				expressionStatement34=expressionStatement();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) adaptor.AddChild(root_0, expressionStatement34.Tree);

				}
				break;
			case 5:
				DebugEnterAlt(5);
				// JavaScript.g3:105:7: ifStatement
				{
				root_0 = (CommonTree)adaptor.Nil();

				DebugLocation(105, 7);
				PushFollow(Follow._ifStatement_in_statement714);
				ifStatement35=ifStatement();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) adaptor.AddChild(root_0, ifStatement35.Tree);

				}
				break;
			case 6:
				DebugEnterAlt(6);
				// JavaScript.g3:106:7: iterationStatement
				{
				root_0 = (CommonTree)adaptor.Nil();

				DebugLocation(106, 7);
				PushFollow(Follow._iterationStatement_in_statement722);
				iterationStatement36=iterationStatement();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) adaptor.AddChild(root_0, iterationStatement36.Tree);

				}
				break;
			case 7:
				DebugEnterAlt(7);
				// JavaScript.g3:107:7: continueStatement
				{
				root_0 = (CommonTree)adaptor.Nil();

				DebugLocation(107, 7);
				PushFollow(Follow._continueStatement_in_statement730);
				continueStatement37=continueStatement();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) adaptor.AddChild(root_0, continueStatement37.Tree);

				}
				break;
			case 8:
				DebugEnterAlt(8);
				// JavaScript.g3:108:7: breakStatement
				{
				root_0 = (CommonTree)adaptor.Nil();

				DebugLocation(108, 7);
				PushFollow(Follow._breakStatement_in_statement738);
				breakStatement38=breakStatement();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) adaptor.AddChild(root_0, breakStatement38.Tree);

				}
				break;
			case 9:
				DebugEnterAlt(9);
				// JavaScript.g3:109:7: returnStatement
				{
				root_0 = (CommonTree)adaptor.Nil();

				DebugLocation(109, 7);
				PushFollow(Follow._returnStatement_in_statement746);
				returnStatement39=returnStatement();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) adaptor.AddChild(root_0, returnStatement39.Tree);

				}
				break;
			case 10:
				DebugEnterAlt(10);
				// JavaScript.g3:110:7: withStatement
				{
				root_0 = (CommonTree)adaptor.Nil();

				DebugLocation(110, 7);
				PushFollow(Follow._withStatement_in_statement754);
				withStatement40=withStatement();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) adaptor.AddChild(root_0, withStatement40.Tree);

				}
				break;
			case 11:
				DebugEnterAlt(11);
				// JavaScript.g3:111:7: labelledStatement
				{
				root_0 = (CommonTree)adaptor.Nil();

				DebugLocation(111, 7);
				PushFollow(Follow._labelledStatement_in_statement762);
				labelledStatement41=labelledStatement();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) adaptor.AddChild(root_0, labelledStatement41.Tree);

				}
				break;
			case 12:
				DebugEnterAlt(12);
				// JavaScript.g3:112:7: switchStatement
				{
				root_0 = (CommonTree)adaptor.Nil();

				DebugLocation(112, 7);
				PushFollow(Follow._switchStatement_in_statement770);
				switchStatement42=switchStatement();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) adaptor.AddChild(root_0, switchStatement42.Tree);

				}
				break;
			case 13:
				DebugEnterAlt(13);
				// JavaScript.g3:113:7: throwStatement
				{
				root_0 = (CommonTree)adaptor.Nil();

				DebugLocation(113, 7);
				PushFollow(Follow._throwStatement_in_statement778);
				throwStatement43=throwStatement();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) adaptor.AddChild(root_0, throwStatement43.Tree);

				}
				break;
			case 14:
				DebugEnterAlt(14);
				// JavaScript.g3:114:7: tryStatement
				{
				root_0 = (CommonTree)adaptor.Nil();

				DebugLocation(114, 7);
				PushFollow(Follow._tryStatement_in_statement786);
				tryStatement44=tryStatement();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) adaptor.AddChild(root_0, tryStatement44.Tree);

				}
				break;

			}
			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("statement", 8);
			LeaveRule("statement", 8);
			Leave_statement();
			if (state.backtracking > 0) { Memoize(input, 8, statement_StartIndex); }
		}
		DebugLocation(115, 4);
		} finally { DebugExitRule(GrammarFileName, "statement"); }
		return retval;

	}
	// $ANTLR end "statement"

	public class statementBlock_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_statementBlock();
	partial void Leave_statementBlock();

	// $ANTLR start "statementBlock"
	// JavaScript.g3:117:1: statementBlock : '{' ( SkipSpace )* ( statementList )? ( SkipSpace )* '}' -> ^( STATEMENT_BLOCK ( statementList )? ) ;
	[GrammarRule("statementBlock")]
	private JavaScriptParser.statementBlock_return statementBlock()
	{
		Enter_statementBlock();
		EnterRule("statementBlock", 9);
		TraceIn("statementBlock", 9);
		JavaScriptParser.statementBlock_return retval = new JavaScriptParser.statementBlock_return();
		retval.Start = (CommonToken)input.LT(1);
		int statementBlock_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken char_literal45=null;
		CommonToken SkipSpace46=null;
		CommonToken SkipSpace48=null;
		CommonToken char_literal49=null;
		JavaScriptParser.statementList_return statementList47 = default(JavaScriptParser.statementList_return);

		CommonTree char_literal45_tree=null;
		CommonTree SkipSpace46_tree=null;
		CommonTree SkipSpace48_tree=null;
		CommonTree char_literal49_tree=null;
		RewriteRuleITokenStream stream_153=new RewriteRuleITokenStream(adaptor,"token 153");
		RewriteRuleITokenStream stream_SkipSpace=new RewriteRuleITokenStream(adaptor,"token SkipSpace");
		RewriteRuleITokenStream stream_154=new RewriteRuleITokenStream(adaptor,"token 154");
		RewriteRuleSubtreeStream stream_statementList=new RewriteRuleSubtreeStream(adaptor,"rule statementList");
		try { DebugEnterRule(GrammarFileName, "statementBlock");
		DebugLocation(117, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 9)) { return retval; }
			// JavaScript.g3:118:5: ( '{' ( SkipSpace )* ( statementList )? ( SkipSpace )* '}' -> ^( STATEMENT_BLOCK ( statementList )? ) )
			DebugEnterAlt(1);
			// JavaScript.g3:118:7: '{' ( SkipSpace )* ( statementList )? ( SkipSpace )* '}'
			{
			DebugLocation(118, 7);
			char_literal45=(CommonToken)Match(input,153,Follow._153_in_statementBlock803); if (state.failed) return retval; 
			if ( state.backtracking == 0 ) stream_153.Add(char_literal45);

			DebugLocation(118, 11);
			// JavaScript.g3:118:11: ( SkipSpace )*
			try { DebugEnterSubRule(23);
			while (true)
			{
				int alt23=2;
				try { DebugEnterDecision(23, decisionCanBacktrack[23]);
				int LA23_0 = input.LA(1);

				if ((LA23_0==SkipSpace))
				{
					int LA23_2 = input.LA(2);

					if ((EvaluatePredicate(synpred35_JavaScript_fragment)))
					{
						alt23=1;
					}


				}


				} finally { DebugExitDecision(23); }
				switch ( alt23 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:118:11: SkipSpace
					{
					DebugLocation(118, 11);
					SkipSpace46=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_statementBlock805); if (state.failed) return retval; 
					if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace46);


					}
					break;

				default:
					goto loop23;
				}
			}

			loop23:
				;

			} finally { DebugExitSubRule(23); }

			DebugLocation(118, 22);
			// JavaScript.g3:118:22: ( statementList )?
			int alt24=2;
			try { DebugEnterSubRule(24);
			try { DebugEnterDecision(24, decisionCanBacktrack[24]);
			int LA24_0 = input.LA(1);

			if ((LA24_0==BIT_NOT||(LA24_0>=BREAK && LA24_0<=BoolLiteral)||LA24_0==CONTINUE||LA24_0==DELETE||LA24_0==DOUBLE_NOT||LA24_0==FALSE||LA24_0==IMPORT_START||LA24_0==Identifier||LA24_0==MINUS||LA24_0==MINUS_INC||LA24_0==NEW||(LA24_0>=NOT && LA24_0<=NULL)||LA24_0==NumericLiteral||LA24_0==PLUS||LA24_0==PLUS_INC||LA24_0==RETURN||(LA24_0>=RegularExpressionLiteral && LA24_0<=SEMI)||(LA24_0>=StringLiteral && LA24_0<=THROW)||LA24_0==TRY||LA24_0==TYPE_OF||(LA24_0>=VAR && LA24_0<=VOID)||LA24_0==136||LA24_0==141||LA24_0==145||(LA24_0>=147 && LA24_0<=153)))
			{
				alt24=1;
			}
			} finally { DebugExitDecision(24); }
			switch (alt24)
			{
			case 1:
				DebugEnterAlt(1);
				// JavaScript.g3:118:22: statementList
				{
				DebugLocation(118, 22);
				PushFollow(Follow._statementList_in_statementBlock808);
				statementList47=statementList();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_statementList.Add(statementList47.Tree);

				}
				break;

			}
			} finally { DebugExitSubRule(24); }

			DebugLocation(118, 37);
			// JavaScript.g3:118:37: ( SkipSpace )*
			try { DebugEnterSubRule(25);
			while (true)
			{
				int alt25=2;
				try { DebugEnterDecision(25, decisionCanBacktrack[25]);
				int LA25_0 = input.LA(1);

				if ((LA25_0==SkipSpace))
				{
					alt25=1;
				}


				} finally { DebugExitDecision(25); }
				switch ( alt25 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:118:37: SkipSpace
					{
					DebugLocation(118, 37);
					SkipSpace48=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_statementBlock811); if (state.failed) return retval; 
					if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace48);


					}
					break;

				default:
					goto loop25;
				}
			}

			loop25:
				;

			} finally { DebugExitSubRule(25); }

			DebugLocation(118, 48);
			char_literal49=(CommonToken)Match(input,154,Follow._154_in_statementBlock814); if (state.failed) return retval; 
			if ( state.backtracking == 0 ) stream_154.Add(char_literal49);



			{
			// AST REWRITE
			// elements: statementList
			// token labels: 
			// rule labels: retval
			// token list labels: 
			// rule list labels: 
			// wildcard labels: 
			if ( state.backtracking == 0 ) {
			retval.Tree = root_0;
			RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

			root_0 = (CommonTree)adaptor.Nil();
			// 119:9: -> ^( STATEMENT_BLOCK ( statementList )? )
			{
				DebugLocation(119, 12);
				// JavaScript.g3:119:12: ^( STATEMENT_BLOCK ( statementList )? )
				{
				CommonTree root_1 = (CommonTree)adaptor.Nil();
				DebugLocation(119, 14);
				root_1 = (CommonTree)adaptor.BecomeRoot((CommonTree)adaptor.Create(STATEMENT_BLOCK, "STATEMENT_BLOCK"), root_1);

				DebugLocation(119, 30);
				// JavaScript.g3:119:30: ( statementList )?
				if ( stream_statementList.HasNext )
				{
					DebugLocation(119, 30);
					adaptor.AddChild(root_1, stream_statementList.NextTree());

				}
				stream_statementList.Reset();

				adaptor.AddChild(root_0, root_1);
				}

			}

			retval.Tree = root_0;
			}
			}

			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("statementBlock", 9);
			LeaveRule("statementBlock", 9);
			Leave_statementBlock();
			if (state.backtracking > 0) { Memoize(input, 9, statementBlock_StartIndex); }
		}
		DebugLocation(120, 4);
		} finally { DebugExitRule(GrammarFileName, "statementBlock"); }
		return retval;

	}
	// $ANTLR end "statementBlock"

	public class statementList_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_statementList();
	partial void Leave_statementList();

	// $ANTLR start "statementList"
	// JavaScript.g3:122:1: statementList : statement ( ( SkipSpace )* statement )* ;
	[GrammarRule("statementList")]
	private JavaScriptParser.statementList_return statementList()
	{
		Enter_statementList();
		EnterRule("statementList", 10);
		TraceIn("statementList", 10);
		JavaScriptParser.statementList_return retval = new JavaScriptParser.statementList_return();
		retval.Start = (CommonToken)input.LT(1);
		int statementList_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken SkipSpace51=null;
		JavaScriptParser.statement_return statement50 = default(JavaScriptParser.statement_return);
		JavaScriptParser.statement_return statement52 = default(JavaScriptParser.statement_return);

		CommonTree SkipSpace51_tree=null;

		try { DebugEnterRule(GrammarFileName, "statementList");
		DebugLocation(122, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 10)) { return retval; }
			// JavaScript.g3:123:5: ( statement ( ( SkipSpace )* statement )* )
			DebugEnterAlt(1);
			// JavaScript.g3:123:7: statement ( ( SkipSpace )* statement )*
			{
			root_0 = (CommonTree)adaptor.Nil();

			DebugLocation(123, 7);
			PushFollow(Follow._statement_in_statementList848);
			statement50=statement();
			PopFollow();
			if (state.failed) return retval;
			if ( state.backtracking == 0 ) adaptor.AddChild(root_0, statement50.Tree);
			DebugLocation(123, 17);
			// JavaScript.g3:123:17: ( ( SkipSpace )* statement )*
			try { DebugEnterSubRule(27);
			while (true)
			{
				int alt27=2;
				try { DebugEnterDecision(27, decisionCanBacktrack[27]);
				try
				{
					alt27 = dfa27.Predict(input);
				}
				catch (NoViableAltException nvae)
				{
					DebugRecognitionException(nvae);
					throw;
				}
				} finally { DebugExitDecision(27); }
				switch ( alt27 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:123:18: ( SkipSpace )* statement
					{
					DebugLocation(123, 27);
					// JavaScript.g3:123:27: ( SkipSpace )*
					try { DebugEnterSubRule(26);
					while (true)
					{
						int alt26=2;
						try { DebugEnterDecision(26, decisionCanBacktrack[26]);
						int LA26_0 = input.LA(1);

						if ((LA26_0==SkipSpace))
						{
							alt26=1;
						}


						} finally { DebugExitDecision(26); }
						switch ( alt26 )
						{
						case 1:
							DebugEnterAlt(1);
							// JavaScript.g3:123:27: SkipSpace
							{
							DebugLocation(123, 27);
							SkipSpace51=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_statementList851); if (state.failed) return retval;

							}
							break;

						default:
							goto loop26;
						}
					}

					loop26:
						;

					} finally { DebugExitSubRule(26); }

					DebugLocation(123, 30);
					PushFollow(Follow._statement_in_statementList855);
					statement52=statement();
					PopFollow();
					if (state.failed) return retval;
					if ( state.backtracking == 0 ) adaptor.AddChild(root_0, statement52.Tree);

					}
					break;

				default:
					goto loop27;
				}
			}

			loop27:
				;

			} finally { DebugExitSubRule(27); }


			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("statementList", 10);
			LeaveRule("statementList", 10);
			Leave_statementList();
			if (state.backtracking > 0) { Memoize(input, 10, statementList_StartIndex); }
		}
		DebugLocation(124, 4);
		} finally { DebugExitRule(GrammarFileName, "statementList"); }
		return retval;

	}
	// $ANTLR end "statementList"

	public class variableStatement_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_variableStatement();
	partial void Leave_variableStatement();

	// $ANTLR start "variableStatement"
	// JavaScript.g3:126:1: variableStatement : VAR ( SkipSpace )* variableDeclarationList ( SkipSpace )* SEMI ;
	[GrammarRule("variableStatement")]
	private JavaScriptParser.variableStatement_return variableStatement()
	{
		Enter_variableStatement();
		EnterRule("variableStatement", 11);
		TraceIn("variableStatement", 11);
		JavaScriptParser.variableStatement_return retval = new JavaScriptParser.variableStatement_return();
		retval.Start = (CommonToken)input.LT(1);
		int variableStatement_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken VAR53=null;
		CommonToken SkipSpace54=null;
		CommonToken SkipSpace56=null;
		CommonToken SEMI57=null;
		JavaScriptParser.variableDeclarationList_return variableDeclarationList55 = default(JavaScriptParser.variableDeclarationList_return);

		CommonTree VAR53_tree=null;
		CommonTree SkipSpace54_tree=null;
		CommonTree SkipSpace56_tree=null;
		CommonTree SEMI57_tree=null;

		try { DebugEnterRule(GrammarFileName, "variableStatement");
		DebugLocation(126, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 11)) { return retval; }
			// JavaScript.g3:127:5: ( VAR ( SkipSpace )* variableDeclarationList ( SkipSpace )* SEMI )
			DebugEnterAlt(1);
			// JavaScript.g3:127:7: VAR ( SkipSpace )* variableDeclarationList ( SkipSpace )* SEMI
			{
			root_0 = (CommonTree)adaptor.Nil();

			DebugLocation(127, 10);
			VAR53=(CommonToken)Match(input,VAR,Follow._VAR_in_variableStatement874); if (state.failed) return retval;
			if ( state.backtracking == 0 ) {
			VAR53_tree = (CommonTree)adaptor.Create(VAR53);
			root_0 = (CommonTree)adaptor.BecomeRoot(VAR53_tree, root_0);
			}
			DebugLocation(127, 21);
			// JavaScript.g3:127:21: ( SkipSpace )*
			try { DebugEnterSubRule(28);
			while (true)
			{
				int alt28=2;
				try { DebugEnterDecision(28, decisionCanBacktrack[28]);
				int LA28_0 = input.LA(1);

				if ((LA28_0==SkipSpace))
				{
					alt28=1;
				}


				} finally { DebugExitDecision(28); }
				switch ( alt28 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:127:21: SkipSpace
					{
					DebugLocation(127, 21);
					SkipSpace54=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_variableStatement877); if (state.failed) return retval;

					}
					break;

				default:
					goto loop28;
				}
			}

			loop28:
				;

			} finally { DebugExitSubRule(28); }

			DebugLocation(127, 24);
			PushFollow(Follow._variableDeclarationList_in_variableStatement881);
			variableDeclarationList55=variableDeclarationList();
			PopFollow();
			if (state.failed) return retval;
			if ( state.backtracking == 0 ) adaptor.AddChild(root_0, variableDeclarationList55.Tree);
			DebugLocation(127, 57);
			// JavaScript.g3:127:57: ( SkipSpace )*
			try { DebugEnterSubRule(29);
			while (true)
			{
				int alt29=2;
				try { DebugEnterDecision(29, decisionCanBacktrack[29]);
				int LA29_0 = input.LA(1);

				if ((LA29_0==SkipSpace))
				{
					alt29=1;
				}


				} finally { DebugExitDecision(29); }
				switch ( alt29 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:127:57: SkipSpace
					{
					DebugLocation(127, 57);
					SkipSpace56=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_variableStatement883); if (state.failed) return retval;

					}
					break;

				default:
					goto loop29;
				}
			}

			loop29:
				;

			} finally { DebugExitSubRule(29); }

			DebugLocation(127, 64);
			SEMI57=(CommonToken)Match(input,SEMI,Follow._SEMI_in_variableStatement887); if (state.failed) return retval;

			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("variableStatement", 11);
			LeaveRule("variableStatement", 11);
			Leave_variableStatement();
			if (state.backtracking > 0) { Memoize(input, 11, variableStatement_StartIndex); }
		}
		DebugLocation(128, 4);
		} finally { DebugExitRule(GrammarFileName, "variableStatement"); }
		return retval;

	}
	// $ANTLR end "variableStatement"

	public class variableDeclarationList_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_variableDeclarationList();
	partial void Leave_variableDeclarationList();

	// $ANTLR start "variableDeclarationList"
	// JavaScript.g3:130:1: variableDeclarationList : variableDeclaration ( ( SkipSpace )* ',' ( SkipSpace )* variableDeclaration )* -> ( variableDeclaration )+ ;
	[GrammarRule("variableDeclarationList")]
	private JavaScriptParser.variableDeclarationList_return variableDeclarationList()
	{
		Enter_variableDeclarationList();
		EnterRule("variableDeclarationList", 12);
		TraceIn("variableDeclarationList", 12);
		JavaScriptParser.variableDeclarationList_return retval = new JavaScriptParser.variableDeclarationList_return();
		retval.Start = (CommonToken)input.LT(1);
		int variableDeclarationList_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken SkipSpace59=null;
		CommonToken char_literal60=null;
		CommonToken SkipSpace61=null;
		JavaScriptParser.variableDeclaration_return variableDeclaration58 = default(JavaScriptParser.variableDeclaration_return);
		JavaScriptParser.variableDeclaration_return variableDeclaration62 = default(JavaScriptParser.variableDeclaration_return);

		CommonTree SkipSpace59_tree=null;
		CommonTree char_literal60_tree=null;
		CommonTree SkipSpace61_tree=null;
		RewriteRuleITokenStream stream_SkipSpace=new RewriteRuleITokenStream(adaptor,"token SkipSpace");
		RewriteRuleITokenStream stream_COMMA=new RewriteRuleITokenStream(adaptor,"token COMMA");
		RewriteRuleSubtreeStream stream_variableDeclaration=new RewriteRuleSubtreeStream(adaptor,"rule variableDeclaration");
		try { DebugEnterRule(GrammarFileName, "variableDeclarationList");
		DebugLocation(130, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 12)) { return retval; }
			// JavaScript.g3:131:5: ( variableDeclaration ( ( SkipSpace )* ',' ( SkipSpace )* variableDeclaration )* -> ( variableDeclaration )+ )
			DebugEnterAlt(1);
			// JavaScript.g3:131:7: variableDeclaration ( ( SkipSpace )* ',' ( SkipSpace )* variableDeclaration )*
			{
			DebugLocation(131, 7);
			PushFollow(Follow._variableDeclaration_in_variableDeclarationList905);
			variableDeclaration58=variableDeclaration();
			PopFollow();
			if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_variableDeclaration.Add(variableDeclaration58.Tree);
			DebugLocation(131, 27);
			// JavaScript.g3:131:27: ( ( SkipSpace )* ',' ( SkipSpace )* variableDeclaration )*
			try { DebugEnterSubRule(32);
			while (true)
			{
				int alt32=2;
				try { DebugEnterDecision(32, decisionCanBacktrack[32]);
				try
				{
					alt32 = dfa32.Predict(input);
				}
				catch (NoViableAltException nvae)
				{
					DebugRecognitionException(nvae);
					throw;
				}
				} finally { DebugExitDecision(32); }
				switch ( alt32 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:131:28: ( SkipSpace )* ',' ( SkipSpace )* variableDeclaration
					{
					DebugLocation(131, 28);
					// JavaScript.g3:131:28: ( SkipSpace )*
					try { DebugEnterSubRule(30);
					while (true)
					{
						int alt30=2;
						try { DebugEnterDecision(30, decisionCanBacktrack[30]);
						int LA30_0 = input.LA(1);

						if ((LA30_0==SkipSpace))
						{
							alt30=1;
						}


						} finally { DebugExitDecision(30); }
						switch ( alt30 )
						{
						case 1:
							DebugEnterAlt(1);
							// JavaScript.g3:131:28: SkipSpace
							{
							DebugLocation(131, 28);
							SkipSpace59=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_variableDeclarationList908); if (state.failed) return retval; 
							if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace59);


							}
							break;

						default:
							goto loop30;
						}
					}

					loop30:
						;

					} finally { DebugExitSubRule(30); }

					DebugLocation(131, 39);
					char_literal60=(CommonToken)Match(input,COMMA,Follow._COMMA_in_variableDeclarationList911); if (state.failed) return retval; 
					if ( state.backtracking == 0 ) stream_COMMA.Add(char_literal60);

					DebugLocation(131, 43);
					// JavaScript.g3:131:43: ( SkipSpace )*
					try { DebugEnterSubRule(31);
					while (true)
					{
						int alt31=2;
						try { DebugEnterDecision(31, decisionCanBacktrack[31]);
						int LA31_0 = input.LA(1);

						if ((LA31_0==SkipSpace))
						{
							alt31=1;
						}


						} finally { DebugExitDecision(31); }
						switch ( alt31 )
						{
						case 1:
							DebugEnterAlt(1);
							// JavaScript.g3:131:43: SkipSpace
							{
							DebugLocation(131, 43);
							SkipSpace61=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_variableDeclarationList913); if (state.failed) return retval; 
							if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace61);


							}
							break;

						default:
							goto loop31;
						}
					}

					loop31:
						;

					} finally { DebugExitSubRule(31); }

					DebugLocation(131, 54);
					PushFollow(Follow._variableDeclaration_in_variableDeclarationList916);
					variableDeclaration62=variableDeclaration();
					PopFollow();
					if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_variableDeclaration.Add(variableDeclaration62.Tree);

					}
					break;

				default:
					goto loop32;
				}
			}

			loop32:
				;

			} finally { DebugExitSubRule(32); }



			{
			// AST REWRITE
			// elements: variableDeclaration
			// token labels: 
			// rule labels: retval
			// token list labels: 
			// rule list labels: 
			// wildcard labels: 
			if ( state.backtracking == 0 ) {
			retval.Tree = root_0;
			RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

			root_0 = (CommonTree)adaptor.Nil();
			// 131:76: -> ( variableDeclaration )+
			{
				DebugLocation(131, 79);
				if ( !(stream_variableDeclaration.HasNext) )
				{
					throw new RewriteEarlyExitException();
				}
				while ( stream_variableDeclaration.HasNext )
				{
					DebugLocation(131, 79);
					adaptor.AddChild(root_0, stream_variableDeclaration.NextTree());

				}
				stream_variableDeclaration.Reset();

			}

			retval.Tree = root_0;
			}
			}

			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("variableDeclarationList", 12);
			LeaveRule("variableDeclarationList", 12);
			Leave_variableDeclarationList();
			if (state.backtracking > 0) { Memoize(input, 12, variableDeclarationList_StartIndex); }
		}
		DebugLocation(132, 4);
		} finally { DebugExitRule(GrammarFileName, "variableDeclarationList"); }
		return retval;

	}
	// $ANTLR end "variableDeclarationList"

	public class variableDeclarationListNoIn_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_variableDeclarationListNoIn();
	partial void Leave_variableDeclarationListNoIn();

	// $ANTLR start "variableDeclarationListNoIn"
	// JavaScript.g3:134:1: variableDeclarationListNoIn : variableDeclarationNoIn ( ( SkipSpace )* ',' ( SkipSpace )* variableDeclarationNoIn )* -> ( variableDeclarationNoIn )+ ;
	[GrammarRule("variableDeclarationListNoIn")]
	private JavaScriptParser.variableDeclarationListNoIn_return variableDeclarationListNoIn()
	{
		Enter_variableDeclarationListNoIn();
		EnterRule("variableDeclarationListNoIn", 13);
		TraceIn("variableDeclarationListNoIn", 13);
		JavaScriptParser.variableDeclarationListNoIn_return retval = new JavaScriptParser.variableDeclarationListNoIn_return();
		retval.Start = (CommonToken)input.LT(1);
		int variableDeclarationListNoIn_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken SkipSpace64=null;
		CommonToken char_literal65=null;
		CommonToken SkipSpace66=null;
		JavaScriptParser.variableDeclarationNoIn_return variableDeclarationNoIn63 = default(JavaScriptParser.variableDeclarationNoIn_return);
		JavaScriptParser.variableDeclarationNoIn_return variableDeclarationNoIn67 = default(JavaScriptParser.variableDeclarationNoIn_return);

		CommonTree SkipSpace64_tree=null;
		CommonTree char_literal65_tree=null;
		CommonTree SkipSpace66_tree=null;
		RewriteRuleITokenStream stream_SkipSpace=new RewriteRuleITokenStream(adaptor,"token SkipSpace");
		RewriteRuleITokenStream stream_COMMA=new RewriteRuleITokenStream(adaptor,"token COMMA");
		RewriteRuleSubtreeStream stream_variableDeclarationNoIn=new RewriteRuleSubtreeStream(adaptor,"rule variableDeclarationNoIn");
		try { DebugEnterRule(GrammarFileName, "variableDeclarationListNoIn");
		DebugLocation(134, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 13)) { return retval; }
			// JavaScript.g3:135:5: ( variableDeclarationNoIn ( ( SkipSpace )* ',' ( SkipSpace )* variableDeclarationNoIn )* -> ( variableDeclarationNoIn )+ )
			DebugEnterAlt(1);
			// JavaScript.g3:135:7: variableDeclarationNoIn ( ( SkipSpace )* ',' ( SkipSpace )* variableDeclarationNoIn )*
			{
			DebugLocation(135, 7);
			PushFollow(Follow._variableDeclarationNoIn_in_variableDeclarationListNoIn940);
			variableDeclarationNoIn63=variableDeclarationNoIn();
			PopFollow();
			if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_variableDeclarationNoIn.Add(variableDeclarationNoIn63.Tree);
			DebugLocation(135, 31);
			// JavaScript.g3:135:31: ( ( SkipSpace )* ',' ( SkipSpace )* variableDeclarationNoIn )*
			try { DebugEnterSubRule(35);
			while (true)
			{
				int alt35=2;
				try { DebugEnterDecision(35, decisionCanBacktrack[35]);
				try
				{
					alt35 = dfa35.Predict(input);
				}
				catch (NoViableAltException nvae)
				{
					DebugRecognitionException(nvae);
					throw;
				}
				} finally { DebugExitDecision(35); }
				switch ( alt35 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:135:32: ( SkipSpace )* ',' ( SkipSpace )* variableDeclarationNoIn
					{
					DebugLocation(135, 32);
					// JavaScript.g3:135:32: ( SkipSpace )*
					try { DebugEnterSubRule(33);
					while (true)
					{
						int alt33=2;
						try { DebugEnterDecision(33, decisionCanBacktrack[33]);
						int LA33_0 = input.LA(1);

						if ((LA33_0==SkipSpace))
						{
							alt33=1;
						}


						} finally { DebugExitDecision(33); }
						switch ( alt33 )
						{
						case 1:
							DebugEnterAlt(1);
							// JavaScript.g3:135:32: SkipSpace
							{
							DebugLocation(135, 32);
							SkipSpace64=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_variableDeclarationListNoIn943); if (state.failed) return retval; 
							if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace64);


							}
							break;

						default:
							goto loop33;
						}
					}

					loop33:
						;

					} finally { DebugExitSubRule(33); }

					DebugLocation(135, 43);
					char_literal65=(CommonToken)Match(input,COMMA,Follow._COMMA_in_variableDeclarationListNoIn946); if (state.failed) return retval; 
					if ( state.backtracking == 0 ) stream_COMMA.Add(char_literal65);

					DebugLocation(135, 47);
					// JavaScript.g3:135:47: ( SkipSpace )*
					try { DebugEnterSubRule(34);
					while (true)
					{
						int alt34=2;
						try { DebugEnterDecision(34, decisionCanBacktrack[34]);
						int LA34_0 = input.LA(1);

						if ((LA34_0==SkipSpace))
						{
							alt34=1;
						}


						} finally { DebugExitDecision(34); }
						switch ( alt34 )
						{
						case 1:
							DebugEnterAlt(1);
							// JavaScript.g3:135:47: SkipSpace
							{
							DebugLocation(135, 47);
							SkipSpace66=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_variableDeclarationListNoIn948); if (state.failed) return retval; 
							if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace66);


							}
							break;

						default:
							goto loop34;
						}
					}

					loop34:
						;

					} finally { DebugExitSubRule(34); }

					DebugLocation(135, 58);
					PushFollow(Follow._variableDeclarationNoIn_in_variableDeclarationListNoIn951);
					variableDeclarationNoIn67=variableDeclarationNoIn();
					PopFollow();
					if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_variableDeclarationNoIn.Add(variableDeclarationNoIn67.Tree);

					}
					break;

				default:
					goto loop35;
				}
			}

			loop35:
				;

			} finally { DebugExitSubRule(35); }



			{
			// AST REWRITE
			// elements: variableDeclarationNoIn
			// token labels: 
			// rule labels: retval
			// token list labels: 
			// rule list labels: 
			// wildcard labels: 
			if ( state.backtracking == 0 ) {
			retval.Tree = root_0;
			RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

			root_0 = (CommonTree)adaptor.Nil();
			// 135:84: -> ( variableDeclarationNoIn )+
			{
				DebugLocation(135, 87);
				if ( !(stream_variableDeclarationNoIn.HasNext) )
				{
					throw new RewriteEarlyExitException();
				}
				while ( stream_variableDeclarationNoIn.HasNext )
				{
					DebugLocation(135, 87);
					adaptor.AddChild(root_0, stream_variableDeclarationNoIn.NextTree());

				}
				stream_variableDeclarationNoIn.Reset();

			}

			retval.Tree = root_0;
			}
			}

			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("variableDeclarationListNoIn", 13);
			LeaveRule("variableDeclarationListNoIn", 13);
			Leave_variableDeclarationListNoIn();
			if (state.backtracking > 0) { Memoize(input, 13, variableDeclarationListNoIn_StartIndex); }
		}
		DebugLocation(136, 4);
		} finally { DebugExitRule(GrammarFileName, "variableDeclarationListNoIn"); }
		return retval;

	}
	// $ANTLR end "variableDeclarationListNoIn"

	public class variableDeclaration_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_variableDeclaration();
	partial void Leave_variableDeclaration();

	// $ANTLR start "variableDeclaration"
	// JavaScript.g3:138:1: variableDeclaration : ( Identifier |lhs= Identifier ( SkipSpace )* op= assignmentOnlyOperator ( SkipSpace )* rhs= assignmentExpression -> ^( BINARY_EXPR $lhs $op $rhs) );
	[GrammarRule("variableDeclaration")]
	private JavaScriptParser.variableDeclaration_return variableDeclaration()
	{
		Enter_variableDeclaration();
		EnterRule("variableDeclaration", 14);
		TraceIn("variableDeclaration", 14);
		JavaScriptParser.variableDeclaration_return retval = new JavaScriptParser.variableDeclaration_return();
		retval.Start = (CommonToken)input.LT(1);
		int variableDeclaration_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken lhs=null;
		CommonToken Identifier68=null;
		CommonToken SkipSpace69=null;
		CommonToken SkipSpace70=null;
		JavaScriptParser.assignmentOnlyOperator_return op = default(JavaScriptParser.assignmentOnlyOperator_return);
		JavaScriptParser.assignmentExpression_return rhs = default(JavaScriptParser.assignmentExpression_return);

		CommonTree lhs_tree=null;
		CommonTree Identifier68_tree=null;
		CommonTree SkipSpace69_tree=null;
		CommonTree SkipSpace70_tree=null;
		RewriteRuleITokenStream stream_Identifier=new RewriteRuleITokenStream(adaptor,"token Identifier");
		RewriteRuleITokenStream stream_SkipSpace=new RewriteRuleITokenStream(adaptor,"token SkipSpace");
		RewriteRuleSubtreeStream stream_assignmentOnlyOperator=new RewriteRuleSubtreeStream(adaptor,"rule assignmentOnlyOperator");
		RewriteRuleSubtreeStream stream_assignmentExpression=new RewriteRuleSubtreeStream(adaptor,"rule assignmentExpression");
		try { DebugEnterRule(GrammarFileName, "variableDeclaration");
		DebugLocation(138, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 14)) { return retval; }
			// JavaScript.g3:139:5: ( Identifier |lhs= Identifier ( SkipSpace )* op= assignmentOnlyOperator ( SkipSpace )* rhs= assignmentExpression -> ^( BINARY_EXPR $lhs $op $rhs) )
			int alt38=2;
			try { DebugEnterDecision(38, decisionCanBacktrack[38]);
			try
			{
				alt38 = dfa38.Predict(input);
			}
			catch (NoViableAltException nvae)
			{
				DebugRecognitionException(nvae);
				throw;
			}
			} finally { DebugExitDecision(38); }
			switch (alt38)
			{
			case 1:
				DebugEnterAlt(1);
				// JavaScript.g3:139:7: Identifier
				{
				root_0 = (CommonTree)adaptor.Nil();

				DebugLocation(139, 7);
				Identifier68=(CommonToken)Match(input,Identifier,Follow._Identifier_in_variableDeclaration975); if (state.failed) return retval;
				if ( state.backtracking==0 ) {
				Identifier68_tree = (CommonTree)adaptor.Create(Identifier68);
				adaptor.AddChild(root_0, Identifier68_tree);
				}

				}
				break;
			case 2:
				DebugEnterAlt(2);
				// JavaScript.g3:140:7: lhs= Identifier ( SkipSpace )* op= assignmentOnlyOperator ( SkipSpace )* rhs= assignmentExpression
				{
				DebugLocation(140, 10);
				lhs=(CommonToken)Match(input,Identifier,Follow._Identifier_in_variableDeclaration985); if (state.failed) return retval; 
				if ( state.backtracking == 0 ) stream_Identifier.Add(lhs);

				DebugLocation(140, 22);
				// JavaScript.g3:140:22: ( SkipSpace )*
				try { DebugEnterSubRule(36);
				while (true)
				{
					int alt36=2;
					try { DebugEnterDecision(36, decisionCanBacktrack[36]);
					int LA36_0 = input.LA(1);

					if ((LA36_0==SkipSpace))
					{
						alt36=1;
					}


					} finally { DebugExitDecision(36); }
					switch ( alt36 )
					{
					case 1:
						DebugEnterAlt(1);
						// JavaScript.g3:140:22: SkipSpace
						{
						DebugLocation(140, 22);
						SkipSpace69=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_variableDeclaration987); if (state.failed) return retval; 
						if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace69);


						}
						break;

					default:
						goto loop36;
					}
				}

				loop36:
					;

				} finally { DebugExitSubRule(36); }

				DebugLocation(140, 35);
				PushFollow(Follow._assignmentOnlyOperator_in_variableDeclaration992);
				op=assignmentOnlyOperator();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_assignmentOnlyOperator.Add(op.Tree);
				DebugLocation(140, 59);
				// JavaScript.g3:140:59: ( SkipSpace )*
				try { DebugEnterSubRule(37);
				while (true)
				{
					int alt37=2;
					try { DebugEnterDecision(37, decisionCanBacktrack[37]);
					int LA37_0 = input.LA(1);

					if ((LA37_0==SkipSpace))
					{
						alt37=1;
					}


					} finally { DebugExitDecision(37); }
					switch ( alt37 )
					{
					case 1:
						DebugEnterAlt(1);
						// JavaScript.g3:140:59: SkipSpace
						{
						DebugLocation(140, 59);
						SkipSpace70=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_variableDeclaration994); if (state.failed) return retval; 
						if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace70);


						}
						break;

					default:
						goto loop37;
					}
				}

				loop37:
					;

				} finally { DebugExitSubRule(37); }

				DebugLocation(140, 73);
				PushFollow(Follow._assignmentExpression_in_variableDeclaration999);
				rhs=assignmentExpression();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_assignmentExpression.Add(rhs.Tree);


				{
				// AST REWRITE
				// elements: lhs, op, rhs
				// token labels: lhs
				// rule labels: op, rhs, retval
				// token list labels: 
				// rule list labels: 
				// wildcard labels: 
				if ( state.backtracking == 0 ) {
				retval.Tree = root_0;
				RewriteRuleITokenStream stream_lhs=new RewriteRuleITokenStream(adaptor,"token lhs",lhs);
				RewriteRuleSubtreeStream stream_op=new RewriteRuleSubtreeStream(adaptor,"rule op",op!=null?op.Tree:null);
				RewriteRuleSubtreeStream stream_rhs=new RewriteRuleSubtreeStream(adaptor,"rule rhs",rhs!=null?rhs.Tree:null);
				RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

				root_0 = (CommonTree)adaptor.Nil();
				// 141:9: -> ^( BINARY_EXPR $lhs $op $rhs)
				{
					DebugLocation(141, 12);
					// JavaScript.g3:141:12: ^( BINARY_EXPR $lhs $op $rhs)
					{
					CommonTree root_1 = (CommonTree)adaptor.Nil();
					DebugLocation(141, 14);
					root_1 = (CommonTree)adaptor.BecomeRoot((CommonTree)adaptor.Create(BINARY_EXPR, "BINARY_EXPR"), root_1);

					DebugLocation(141, 27);
					adaptor.AddChild(root_1, stream_lhs.NextNode());
					DebugLocation(141, 32);
					adaptor.AddChild(root_1, stream_op.NextTree());
					DebugLocation(141, 36);
					adaptor.AddChild(root_1, stream_rhs.NextTree());

					adaptor.AddChild(root_0, root_1);
					}

				}

				retval.Tree = root_0;
				}
				}

				}
				break;

			}
			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("variableDeclaration", 14);
			LeaveRule("variableDeclaration", 14);
			Leave_variableDeclaration();
			if (state.backtracking > 0) { Memoize(input, 14, variableDeclaration_StartIndex); }
		}
		DebugLocation(142, 4);
		} finally { DebugExitRule(GrammarFileName, "variableDeclaration"); }
		return retval;

	}
	// $ANTLR end "variableDeclaration"

	public class variableDeclarationNoIn_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_variableDeclarationNoIn();
	partial void Leave_variableDeclarationNoIn();

	// $ANTLR start "variableDeclarationNoIn"
	// JavaScript.g3:144:1: variableDeclarationNoIn : ( Identifier |lhs= Identifier ( SkipSpace )* op= assignmentOnlyOperator ( SkipSpace )* rhs= assignmentExpressionNoIn -> ^( BINARY_EXPR $lhs $op $rhs) );
	[GrammarRule("variableDeclarationNoIn")]
	private JavaScriptParser.variableDeclarationNoIn_return variableDeclarationNoIn()
	{
		Enter_variableDeclarationNoIn();
		EnterRule("variableDeclarationNoIn", 15);
		TraceIn("variableDeclarationNoIn", 15);
		JavaScriptParser.variableDeclarationNoIn_return retval = new JavaScriptParser.variableDeclarationNoIn_return();
		retval.Start = (CommonToken)input.LT(1);
		int variableDeclarationNoIn_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken lhs=null;
		CommonToken Identifier71=null;
		CommonToken SkipSpace72=null;
		CommonToken SkipSpace73=null;
		JavaScriptParser.assignmentOnlyOperator_return op = default(JavaScriptParser.assignmentOnlyOperator_return);
		JavaScriptParser.assignmentExpressionNoIn_return rhs = default(JavaScriptParser.assignmentExpressionNoIn_return);

		CommonTree lhs_tree=null;
		CommonTree Identifier71_tree=null;
		CommonTree SkipSpace72_tree=null;
		CommonTree SkipSpace73_tree=null;
		RewriteRuleITokenStream stream_Identifier=new RewriteRuleITokenStream(adaptor,"token Identifier");
		RewriteRuleITokenStream stream_SkipSpace=new RewriteRuleITokenStream(adaptor,"token SkipSpace");
		RewriteRuleSubtreeStream stream_assignmentOnlyOperator=new RewriteRuleSubtreeStream(adaptor,"rule assignmentOnlyOperator");
		RewriteRuleSubtreeStream stream_assignmentExpressionNoIn=new RewriteRuleSubtreeStream(adaptor,"rule assignmentExpressionNoIn");
		try { DebugEnterRule(GrammarFileName, "variableDeclarationNoIn");
		DebugLocation(144, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 15)) { return retval; }
			// JavaScript.g3:145:5: ( Identifier |lhs= Identifier ( SkipSpace )* op= assignmentOnlyOperator ( SkipSpace )* rhs= assignmentExpressionNoIn -> ^( BINARY_EXPR $lhs $op $rhs) )
			int alt41=2;
			try { DebugEnterDecision(41, decisionCanBacktrack[41]);
			try
			{
				alt41 = dfa41.Predict(input);
			}
			catch (NoViableAltException nvae)
			{
				DebugRecognitionException(nvae);
				throw;
			}
			} finally { DebugExitDecision(41); }
			switch (alt41)
			{
			case 1:
				DebugEnterAlt(1);
				// JavaScript.g3:145:7: Identifier
				{
				root_0 = (CommonTree)adaptor.Nil();

				DebugLocation(145, 7);
				Identifier71=(CommonToken)Match(input,Identifier,Follow._Identifier_in_variableDeclarationNoIn1039); if (state.failed) return retval;
				if ( state.backtracking==0 ) {
				Identifier71_tree = (CommonTree)adaptor.Create(Identifier71);
				adaptor.AddChild(root_0, Identifier71_tree);
				}

				}
				break;
			case 2:
				DebugEnterAlt(2);
				// JavaScript.g3:146:7: lhs= Identifier ( SkipSpace )* op= assignmentOnlyOperator ( SkipSpace )* rhs= assignmentExpressionNoIn
				{
				DebugLocation(146, 10);
				lhs=(CommonToken)Match(input,Identifier,Follow._Identifier_in_variableDeclarationNoIn1049); if (state.failed) return retval; 
				if ( state.backtracking == 0 ) stream_Identifier.Add(lhs);

				DebugLocation(146, 22);
				// JavaScript.g3:146:22: ( SkipSpace )*
				try { DebugEnterSubRule(39);
				while (true)
				{
					int alt39=2;
					try { DebugEnterDecision(39, decisionCanBacktrack[39]);
					int LA39_0 = input.LA(1);

					if ((LA39_0==SkipSpace))
					{
						alt39=1;
					}


					} finally { DebugExitDecision(39); }
					switch ( alt39 )
					{
					case 1:
						DebugEnterAlt(1);
						// JavaScript.g3:146:22: SkipSpace
						{
						DebugLocation(146, 22);
						SkipSpace72=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_variableDeclarationNoIn1051); if (state.failed) return retval; 
						if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace72);


						}
						break;

					default:
						goto loop39;
					}
				}

				loop39:
					;

				} finally { DebugExitSubRule(39); }

				DebugLocation(146, 35);
				PushFollow(Follow._assignmentOnlyOperator_in_variableDeclarationNoIn1056);
				op=assignmentOnlyOperator();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_assignmentOnlyOperator.Add(op.Tree);
				DebugLocation(146, 59);
				// JavaScript.g3:146:59: ( SkipSpace )*
				try { DebugEnterSubRule(40);
				while (true)
				{
					int alt40=2;
					try { DebugEnterDecision(40, decisionCanBacktrack[40]);
					int LA40_0 = input.LA(1);

					if ((LA40_0==SkipSpace))
					{
						alt40=1;
					}


					} finally { DebugExitDecision(40); }
					switch ( alt40 )
					{
					case 1:
						DebugEnterAlt(1);
						// JavaScript.g3:146:59: SkipSpace
						{
						DebugLocation(146, 59);
						SkipSpace73=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_variableDeclarationNoIn1058); if (state.failed) return retval; 
						if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace73);


						}
						break;

					default:
						goto loop40;
					}
				}

				loop40:
					;

				} finally { DebugExitSubRule(40); }

				DebugLocation(146, 73);
				PushFollow(Follow._assignmentExpressionNoIn_in_variableDeclarationNoIn1063);
				rhs=assignmentExpressionNoIn();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_assignmentExpressionNoIn.Add(rhs.Tree);


				{
				// AST REWRITE
				// elements: lhs, op, rhs
				// token labels: lhs
				// rule labels: op, rhs, retval
				// token list labels: 
				// rule list labels: 
				// wildcard labels: 
				if ( state.backtracking == 0 ) {
				retval.Tree = root_0;
				RewriteRuleITokenStream stream_lhs=new RewriteRuleITokenStream(adaptor,"token lhs",lhs);
				RewriteRuleSubtreeStream stream_op=new RewriteRuleSubtreeStream(adaptor,"rule op",op!=null?op.Tree:null);
				RewriteRuleSubtreeStream stream_rhs=new RewriteRuleSubtreeStream(adaptor,"rule rhs",rhs!=null?rhs.Tree:null);
				RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

				root_0 = (CommonTree)adaptor.Nil();
				// 147:9: -> ^( BINARY_EXPR $lhs $op $rhs)
				{
					DebugLocation(147, 12);
					// JavaScript.g3:147:12: ^( BINARY_EXPR $lhs $op $rhs)
					{
					CommonTree root_1 = (CommonTree)adaptor.Nil();
					DebugLocation(147, 14);
					root_1 = (CommonTree)adaptor.BecomeRoot((CommonTree)adaptor.Create(BINARY_EXPR, "BINARY_EXPR"), root_1);

					DebugLocation(147, 27);
					adaptor.AddChild(root_1, stream_lhs.NextNode());
					DebugLocation(147, 32);
					adaptor.AddChild(root_1, stream_op.NextTree());
					DebugLocation(147, 36);
					adaptor.AddChild(root_1, stream_rhs.NextTree());

					adaptor.AddChild(root_0, root_1);
					}

				}

				retval.Tree = root_0;
				}
				}

				}
				break;

			}
			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("variableDeclarationNoIn", 15);
			LeaveRule("variableDeclarationNoIn", 15);
			Leave_variableDeclarationNoIn();
			if (state.backtracking > 0) { Memoize(input, 15, variableDeclarationNoIn_StartIndex); }
		}
		DebugLocation(148, 4);
		} finally { DebugExitRule(GrammarFileName, "variableDeclarationNoIn"); }
		return retval;

	}
	// $ANTLR end "variableDeclarationNoIn"

	public class assignmentOnlyOperator_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_assignmentOnlyOperator();
	partial void Leave_assignmentOnlyOperator();

	// $ANTLR start "assignmentOnlyOperator"
	// JavaScript.g3:150:1: assignmentOnlyOperator : ASN ;
	[GrammarRule("assignmentOnlyOperator")]
	private JavaScriptParser.assignmentOnlyOperator_return assignmentOnlyOperator()
	{
		Enter_assignmentOnlyOperator();
		EnterRule("assignmentOnlyOperator", 16);
		TraceIn("assignmentOnlyOperator", 16);
		JavaScriptParser.assignmentOnlyOperator_return retval = new JavaScriptParser.assignmentOnlyOperator_return();
		retval.Start = (CommonToken)input.LT(1);
		int assignmentOnlyOperator_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken ASN74=null;

		CommonTree ASN74_tree=null;

		try { DebugEnterRule(GrammarFileName, "assignmentOnlyOperator");
		DebugLocation(150, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 16)) { return retval; }
			// JavaScript.g3:151:5: ( ASN )
			DebugEnterAlt(1);
			// JavaScript.g3:151:7: ASN
			{
			root_0 = (CommonTree)adaptor.Nil();

			DebugLocation(151, 7);
			ASN74=(CommonToken)Match(input,ASN,Follow._ASN_in_assignmentOnlyOperator1103); if (state.failed) return retval;
			if ( state.backtracking==0 ) {
			ASN74_tree = (CommonTree)adaptor.Create(ASN74);
			adaptor.AddChild(root_0, ASN74_tree);
			}

			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("assignmentOnlyOperator", 16);
			LeaveRule("assignmentOnlyOperator", 16);
			Leave_assignmentOnlyOperator();
			if (state.backtracking > 0) { Memoize(input, 16, assignmentOnlyOperator_StartIndex); }
		}
		DebugLocation(152, 4);
		} finally { DebugExitRule(GrammarFileName, "assignmentOnlyOperator"); }
		return retval;

	}
	// $ANTLR end "assignmentOnlyOperator"

	public class emptyStatement_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_emptyStatement();
	partial void Leave_emptyStatement();

	// $ANTLR start "emptyStatement"
	// JavaScript.g3:154:1: emptyStatement : SEMI -> ^( EMPTY_STATEMENT SEMI ) ;
	[GrammarRule("emptyStatement")]
	private JavaScriptParser.emptyStatement_return emptyStatement()
	{
		Enter_emptyStatement();
		EnterRule("emptyStatement", 17);
		TraceIn("emptyStatement", 17);
		JavaScriptParser.emptyStatement_return retval = new JavaScriptParser.emptyStatement_return();
		retval.Start = (CommonToken)input.LT(1);
		int emptyStatement_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken SEMI75=null;

		CommonTree SEMI75_tree=null;
		RewriteRuleITokenStream stream_SEMI=new RewriteRuleITokenStream(adaptor,"token SEMI");

		try { DebugEnterRule(GrammarFileName, "emptyStatement");
		DebugLocation(154, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 17)) { return retval; }
			// JavaScript.g3:155:5: ( SEMI -> ^( EMPTY_STATEMENT SEMI ) )
			DebugEnterAlt(1);
			// JavaScript.g3:155:7: SEMI
			{
			DebugLocation(155, 7);
			SEMI75=(CommonToken)Match(input,SEMI,Follow._SEMI_in_emptyStatement1120); if (state.failed) return retval; 
			if ( state.backtracking == 0 ) stream_SEMI.Add(SEMI75);



			{
			// AST REWRITE
			// elements: SEMI
			// token labels: 
			// rule labels: retval
			// token list labels: 
			// rule list labels: 
			// wildcard labels: 
			if ( state.backtracking == 0 ) {
			retval.Tree = root_0;
			RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

			root_0 = (CommonTree)adaptor.Nil();
			// 156:9: -> ^( EMPTY_STATEMENT SEMI )
			{
				DebugLocation(156, 12);
				// JavaScript.g3:156:12: ^( EMPTY_STATEMENT SEMI )
				{
				CommonTree root_1 = (CommonTree)adaptor.Nil();
				DebugLocation(156, 14);
				root_1 = (CommonTree)adaptor.BecomeRoot((CommonTree)adaptor.Create(EMPTY_STATEMENT, "EMPTY_STATEMENT"), root_1);

				DebugLocation(156, 30);
				adaptor.AddChild(root_1, stream_SEMI.NextNode());

				adaptor.AddChild(root_0, root_1);
				}

			}

			retval.Tree = root_0;
			}
			}

			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("emptyStatement", 17);
			LeaveRule("emptyStatement", 17);
			Leave_emptyStatement();
			if (state.backtracking > 0) { Memoize(input, 17, emptyStatement_StartIndex); }
		}
		DebugLocation(157, 4);
		} finally { DebugExitRule(GrammarFileName, "emptyStatement"); }
		return retval;

	}
	// $ANTLR end "emptyStatement"

	public class expressionStatement_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_expressionStatement();
	partial void Leave_expressionStatement();

	// $ANTLR start "expressionStatement"
	// JavaScript.g3:159:1: expressionStatement : expression ( SkipSpace )* SEMI -> ^( EXPR expression ) ;
	[GrammarRule("expressionStatement")]
	private JavaScriptParser.expressionStatement_return expressionStatement()
	{
		Enter_expressionStatement();
		EnterRule("expressionStatement", 18);
		TraceIn("expressionStatement", 18);
		JavaScriptParser.expressionStatement_return retval = new JavaScriptParser.expressionStatement_return();
		retval.Start = (CommonToken)input.LT(1);
		int expressionStatement_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken SkipSpace77=null;
		CommonToken SEMI78=null;
		JavaScriptParser.expression_return expression76 = default(JavaScriptParser.expression_return);

		CommonTree SkipSpace77_tree=null;
		CommonTree SEMI78_tree=null;
		RewriteRuleITokenStream stream_SkipSpace=new RewriteRuleITokenStream(adaptor,"token SkipSpace");
		RewriteRuleITokenStream stream_SEMI=new RewriteRuleITokenStream(adaptor,"token SEMI");
		RewriteRuleSubtreeStream stream_expression=new RewriteRuleSubtreeStream(adaptor,"rule expression");
		try { DebugEnterRule(GrammarFileName, "expressionStatement");
		DebugLocation(159, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 18)) { return retval; }
			// JavaScript.g3:160:5: ( expression ( SkipSpace )* SEMI -> ^( EXPR expression ) )
			DebugEnterAlt(1);
			// JavaScript.g3:160:7: expression ( SkipSpace )* SEMI
			{
			DebugLocation(160, 7);
			PushFollow(Follow._expression_in_expressionStatement1153);
			expression76=expression();
			PopFollow();
			if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_expression.Add(expression76.Tree);
			DebugLocation(160, 18);
			// JavaScript.g3:160:18: ( SkipSpace )*
			try { DebugEnterSubRule(42);
			while (true)
			{
				int alt42=2;
				try { DebugEnterDecision(42, decisionCanBacktrack[42]);
				int LA42_0 = input.LA(1);

				if ((LA42_0==SkipSpace))
				{
					alt42=1;
				}


				} finally { DebugExitDecision(42); }
				switch ( alt42 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:160:18: SkipSpace
					{
					DebugLocation(160, 18);
					SkipSpace77=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_expressionStatement1155); if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace77);


					}
					break;

				default:
					goto loop42;
				}
			}

			loop42:
				;

			} finally { DebugExitSubRule(42); }

			DebugLocation(160, 29);
			SEMI78=(CommonToken)Match(input,SEMI,Follow._SEMI_in_expressionStatement1158); if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_SEMI.Add(SEMI78);



			{
			// AST REWRITE
			// elements: expression
			// token labels:
			// rule labels: retval
			// token list labels:
			// rule list labels:
			// wildcard labels:
			if ( state.backtracking == 0 ) {
			retval.Tree = root_0;
			RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

			root_0 = (CommonTree)adaptor.Nil();
			// 160:34: -> ^( EXPR expression )
			{
				DebugLocation(160, 37);
				// JavaScript.g3:160:37: ^( EXPR expression )
				{
				CommonTree root_1 = (CommonTree)adaptor.Nil();
				DebugLocation(160, 39);
				root_1 = (CommonTree)adaptor.BecomeRoot((CommonTree)adaptor.Create(EXPR, "EXPR"), root_1);

				DebugLocation(160, 44);
				adaptor.AddChild(root_1, stream_expression.NextTree());

				adaptor.AddChild(root_0, root_1);
				}

			}

			retval.Tree = root_0;
			}
			}

			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("expressionStatement", 18);
			LeaveRule("expressionStatement", 18);
			Leave_expressionStatement();
			if (state.backtracking > 0) { Memoize(input, 18, expressionStatement_StartIndex); }
		}
		DebugLocation(161, 4);
		} finally { DebugExitRule(GrammarFileName, "expressionStatement"); }
		return retval;

	}
	// $ANTLR end "expressionStatement"

	public class ifStatement_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_ifStatement();
	partial void Leave_ifStatement();

	// $ANTLR start "ifStatement"
	// JavaScript.g3:163:1: ifStatement : 'if' ( SkipSpace )* '(' ( SkipSpace )* cond= expression ( SkipSpace )* ')' ( SkipSpace )* ifs= statement ( ( SkipSpace )* 'else' ( SkipSpace )* els= statement )? -> ^( IF_BLOCK $cond $ifs ( $els)? ) ;
	[GrammarRule("ifStatement")]
	private JavaScriptParser.ifStatement_return ifStatement()
	{
		Enter_ifStatement();
		EnterRule("ifStatement", 19);
		TraceIn("ifStatement", 19);
		JavaScriptParser.ifStatement_return retval = new JavaScriptParser.ifStatement_return();
		retval.Start = (CommonToken)input.LT(1);
		int ifStatement_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken string_literal79=null;
		CommonToken SkipSpace80=null;
		CommonToken char_literal81=null;
		CommonToken SkipSpace82=null;
		CommonToken SkipSpace83=null;
		CommonToken char_literal84=null;
		CommonToken SkipSpace85=null;
		CommonToken SkipSpace86=null;
		CommonToken string_literal87=null;
		CommonToken SkipSpace88=null;
		JavaScriptParser.expression_return cond = default(JavaScriptParser.expression_return);
		JavaScriptParser.statement_return ifs = default(JavaScriptParser.statement_return);
		JavaScriptParser.statement_return els = default(JavaScriptParser.statement_return);

		CommonTree string_literal79_tree=null;
		CommonTree SkipSpace80_tree=null;
		CommonTree char_literal81_tree=null;
		CommonTree SkipSpace82_tree=null;
		CommonTree SkipSpace83_tree=null;
		CommonTree char_literal84_tree=null;
		CommonTree SkipSpace85_tree=null;
		CommonTree SkipSpace86_tree=null;
		CommonTree string_literal87_tree=null;
		CommonTree SkipSpace88_tree=null;
		RewriteRuleITokenStream stream_149=new RewriteRuleITokenStream(adaptor,"token 149");
		RewriteRuleITokenStream stream_SkipSpace=new RewriteRuleITokenStream(adaptor,"token SkipSpace");
		RewriteRuleITokenStream stream_136=new RewriteRuleITokenStream(adaptor,"token 136");
		RewriteRuleITokenStream stream_137=new RewriteRuleITokenStream(adaptor,"token 137");
		RewriteRuleITokenStream stream_146=new RewriteRuleITokenStream(adaptor,"token 146");
		RewriteRuleSubtreeStream stream_expression=new RewriteRuleSubtreeStream(adaptor,"rule expression");
		RewriteRuleSubtreeStream stream_statement=new RewriteRuleSubtreeStream(adaptor,"rule statement");
		try { DebugEnterRule(GrammarFileName, "ifStatement");
		DebugLocation(163, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 19)) { return retval; }
			// JavaScript.g3:164:5: ( 'if' ( SkipSpace )* '(' ( SkipSpace )* cond= expression ( SkipSpace )* ')' ( SkipSpace )* ifs= statement ( ( SkipSpace )* 'else' ( SkipSpace )* els= statement )? -> ^( IF_BLOCK $cond $ifs ( $els)? ) )
			DebugEnterAlt(1);
			// JavaScript.g3:164:7: 'if' ( SkipSpace )* '(' ( SkipSpace )* cond= expression ( SkipSpace )* ')' ( SkipSpace )* ifs= statement ( ( SkipSpace )* 'else' ( SkipSpace )* els= statement )?
			{
			DebugLocation(164, 7);
			string_literal79=(CommonToken)Match(input,149,Follow._149_in_ifStatement1183); if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_149.Add(string_literal79);

			DebugLocation(164, 12);
			// JavaScript.g3:164:12: ( SkipSpace )*
			try { DebugEnterSubRule(43);
			while (true)
			{
				int alt43=2;
				try { DebugEnterDecision(43, decisionCanBacktrack[43]);
				int LA43_0 = input.LA(1);

				if ((LA43_0==SkipSpace))
				{
					alt43=1;
				}


				} finally { DebugExitDecision(43); }
				switch ( alt43 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:164:12: SkipSpace
					{
					DebugLocation(164, 12);
					SkipSpace80=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_ifStatement1185); if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace80);


					}
					break;

				default:
					goto loop43;
				}
			}

			loop43:
				;

			} finally { DebugExitSubRule(43); }

			DebugLocation(164, 23);
			char_literal81=(CommonToken)Match(input,136,Follow._136_in_ifStatement1188); if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_136.Add(char_literal81);

			DebugLocation(164, 27);
			// JavaScript.g3:164:27: ( SkipSpace )*
			try { DebugEnterSubRule(44);
			while (true)
			{
				int alt44=2;
				try { DebugEnterDecision(44, decisionCanBacktrack[44]);
				int LA44_0 = input.LA(1);

				if ((LA44_0==SkipSpace))
				{
					alt44=1;
				}


				} finally { DebugExitDecision(44); }
				switch ( alt44 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:164:27: SkipSpace
					{
					DebugLocation(164, 27);
					SkipSpace82=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_ifStatement1190); if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace82);


					}
					break;

				default:
					goto loop44;
				}
			}

			loop44:
				;

			} finally { DebugExitSubRule(44); }

			DebugLocation(164, 42);
			PushFollow(Follow._expression_in_ifStatement1195);
			cond=expression();
			PopFollow();
			if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_expression.Add(cond.Tree);
			DebugLocation(164, 54);
			// JavaScript.g3:164:54: ( SkipSpace )*
			try { DebugEnterSubRule(45);
			while (true)
			{
				int alt45=2;
				try { DebugEnterDecision(45, decisionCanBacktrack[45]);
				int LA45_0 = input.LA(1);

				if ((LA45_0==SkipSpace))
				{
					alt45=1;
				}


				} finally { DebugExitDecision(45); }
				switch ( alt45 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:164:54: SkipSpace
					{
					DebugLocation(164, 54);
					SkipSpace83=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_ifStatement1197); if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace83);


					}
					break;

				default:
					goto loop45;
				}
			}

			loop45:
				;

			} finally { DebugExitSubRule(45); }

			DebugLocation(164, 65);
			char_literal84=(CommonToken)Match(input,137,Follow._137_in_ifStatement1200); if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_137.Add(char_literal84);

			DebugLocation(164, 69);
			// JavaScript.g3:164:69: ( SkipSpace )*
			try { DebugEnterSubRule(46);
			while (true)
			{
				int alt46=2;
				try { DebugEnterDecision(46, decisionCanBacktrack[46]);
				int LA46_0 = input.LA(1);

				if ((LA46_0==SkipSpace))
				{
					alt46=1;
				}


				} finally { DebugExitDecision(46); }
				switch ( alt46 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:164:69: SkipSpace
					{
					DebugLocation(164, 69);
					SkipSpace85=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_ifStatement1202); if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace85);


					}
					break;

				default:
					goto loop46;
				}
			}

			loop46:
				;

			} finally { DebugExitSubRule(46); }

			DebugLocation(164, 83);
			PushFollow(Follow._statement_in_ifStatement1207);
			ifs=statement();
			PopFollow();
			if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_statement.Add(ifs.Tree);
			DebugLocation(164, 94);
			// JavaScript.g3:164:94: ( ( SkipSpace )* 'else' ( SkipSpace )* els= statement )?
			int alt49=2;
			try { DebugEnterSubRule(49);
			try { DebugEnterDecision(49, decisionCanBacktrack[49]);
			int LA49_0 = input.LA(1);

			if ((LA49_0==SkipSpace))
			{
				int LA49_1 = input.LA(2);

				if ((EvaluatePredicate(synpred61_JavaScript_fragment)))
				{
					alt49=1;
				}
			}
			else if ((LA49_0==146))
			{
				int LA49_2 = input.LA(2);

				if ((EvaluatePredicate(synpred61_JavaScript_fragment)))
				{
					alt49=1;
				}
			}
			} finally { DebugExitDecision(49); }
			switch (alt49)
			{
			case 1:
				DebugEnterAlt(1);
				// JavaScript.g3:164:95: ( SkipSpace )* 'else' ( SkipSpace )* els= statement
				{
				DebugLocation(164, 95);
				// JavaScript.g3:164:95: ( SkipSpace )*
				try { DebugEnterSubRule(47);
				while (true)
				{
					int alt47=2;
					try { DebugEnterDecision(47, decisionCanBacktrack[47]);
					int LA47_0 = input.LA(1);

					if ((LA47_0==SkipSpace))
					{
						alt47=1;
					}


					} finally { DebugExitDecision(47); }
					switch ( alt47 )
					{
					case 1:
						DebugEnterAlt(1);
						// JavaScript.g3:164:95: SkipSpace
						{
						DebugLocation(164, 95);
						SkipSpace86=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_ifStatement1210); if (state.failed) return retval;
						if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace86);


						}
						break;

					default:
						goto loop47;
					}
				}

				loop47:
					;

				} finally { DebugExitSubRule(47); }

				DebugLocation(164, 106);
				string_literal87=(CommonToken)Match(input,146,Follow._146_in_ifStatement1213); if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_146.Add(string_literal87);

				DebugLocation(164, 113);
				// JavaScript.g3:164:113: ( SkipSpace )*
				try { DebugEnterSubRule(48);
				while (true)
				{
					int alt48=2;
					try { DebugEnterDecision(48, decisionCanBacktrack[48]);
					int LA48_0 = input.LA(1);

					if ((LA48_0==SkipSpace))
					{
						alt48=1;
					}


					} finally { DebugExitDecision(48); }
					switch ( alt48 )
					{
					case 1:
						DebugEnterAlt(1);
						// JavaScript.g3:164:113: SkipSpace
						{
						DebugLocation(164, 113);
						SkipSpace88=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_ifStatement1215); if (state.failed) return retval;
						if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace88);


						}
						break;

					default:
						goto loop48;
					}
				}

				loop48:
					;

				} finally { DebugExitSubRule(48); }

				DebugLocation(164, 127);
				PushFollow(Follow._statement_in_ifStatement1220);
				els=statement();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_statement.Add(els.Tree);

				}
				break;

			}
			} finally { DebugExitSubRule(49); }



			{
			// AST REWRITE
			// elements: cond, ifs, els
			// token labels: 
			// rule labels: cond, ifs, els, retval
			// token list labels: 
			// rule list labels: 
			// wildcard labels: 
			if ( state.backtracking == 0 ) {
			retval.Tree = root_0;
			RewriteRuleSubtreeStream stream_cond=new RewriteRuleSubtreeStream(adaptor,"rule cond",cond!=null?cond.Tree:null);
			RewriteRuleSubtreeStream stream_ifs=new RewriteRuleSubtreeStream(adaptor,"rule ifs",ifs!=null?ifs.Tree:null);
			RewriteRuleSubtreeStream stream_els=new RewriteRuleSubtreeStream(adaptor,"rule els",els!=null?els.Tree:null);
			RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

			root_0 = (CommonTree)adaptor.Nil();
			// 165:9: -> ^( IF_BLOCK $cond $ifs ( $els)? )
			{
				DebugLocation(165, 12);
				// JavaScript.g3:165:12: ^( IF_BLOCK $cond $ifs ( $els)? )
				{
				CommonTree root_1 = (CommonTree)adaptor.Nil();
				DebugLocation(165, 14);
				root_1 = (CommonTree)adaptor.BecomeRoot((CommonTree)adaptor.Create(IF_BLOCK, "IF_BLOCK"), root_1);

				DebugLocation(165, 24);
				adaptor.AddChild(root_1, stream_cond.NextTree());
				DebugLocation(165, 30);
				adaptor.AddChild(root_1, stream_ifs.NextTree());
				DebugLocation(165, 35);
				// JavaScript.g3:165:35: ( $els)?
				if ( stream_els.HasNext )
				{
					DebugLocation(165, 35);
					adaptor.AddChild(root_1, stream_els.NextTree());

				}
				stream_els.Reset();

				adaptor.AddChild(root_0, root_1);
				}

			}

			retval.Tree = root_0;
			}
			}

			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("ifStatement", 19);
			LeaveRule("ifStatement", 19);
			Leave_ifStatement();
			if (state.backtracking > 0) { Memoize(input, 19, ifStatement_StartIndex); }
		}
		DebugLocation(166, 4);
		} finally { DebugExitRule(GrammarFileName, "ifStatement"); }
		return retval;

	}
	// $ANTLR end "ifStatement"

	public class iterationStatement_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_iterationStatement();
	partial void Leave_iterationStatement();

	// $ANTLR start "iterationStatement"
	// JavaScript.g3:168:1: iterationStatement : ( doWhileStatement | whileStatement | forStatement | forInStatement );
	[GrammarRule("iterationStatement")]
	private JavaScriptParser.iterationStatement_return iterationStatement()
	{
		Enter_iterationStatement();
		EnterRule("iterationStatement", 20);
		TraceIn("iterationStatement", 20);
		JavaScriptParser.iterationStatement_return retval = new JavaScriptParser.iterationStatement_return();
		retval.Start = (CommonToken)input.LT(1);
		int iterationStatement_StartIndex = input.Index;
		CommonTree root_0 = null;

		JavaScriptParser.doWhileStatement_return doWhileStatement89 = default(JavaScriptParser.doWhileStatement_return);
		JavaScriptParser.whileStatement_return whileStatement90 = default(JavaScriptParser.whileStatement_return);
		JavaScriptParser.forStatement_return forStatement91 = default(JavaScriptParser.forStatement_return);
		JavaScriptParser.forInStatement_return forInStatement92 = default(JavaScriptParser.forInStatement_return);


		try { DebugEnterRule(GrammarFileName, "iterationStatement");
		DebugLocation(168, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 20)) { return retval; }
			// JavaScript.g3:169:5: ( doWhileStatement | whileStatement | forStatement | forInStatement )
			int alt50=4;
			try { DebugEnterDecision(50, decisionCanBacktrack[50]);
			switch (input.LA(1))
			{
			case 145:
				{
				alt50=1;
				}
				break;
			case 151:
				{
				alt50=2;
				}
				break;
			case 147:
				{
				int LA50_3 = input.LA(2);

				if ((EvaluatePredicate(synpred64_JavaScript_fragment)))
				{
					alt50=3;
				}
				else if ((true))
				{
					alt50=4;
				}
				else
				{
					if (state.backtracking>0) {state.failed=true; return retval;}
					NoViableAltException nvae = new NoViableAltException("", 50, 3, input);

					DebugRecognitionException(nvae);
					throw nvae;
				}
				}
				break;
			default:
				{
					if (state.backtracking>0) {state.failed=true; return retval;}
					NoViableAltException nvae = new NoViableAltException("", 50, 0, input);

					DebugRecognitionException(nvae);
					throw nvae;
				}
			}

			} finally { DebugExitDecision(50); }
			switch (alt50)
			{
			case 1:
				DebugEnterAlt(1);
				// JavaScript.g3:169:7: doWhileStatement
				{
				root_0 = (CommonTree)adaptor.Nil();

				DebugLocation(169, 7);
				PushFollow(Follow._doWhileStatement_in_iterationStatement1263);
				doWhileStatement89=doWhileStatement();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) adaptor.AddChild(root_0, doWhileStatement89.Tree);

				}
				break;
			case 2:
				DebugEnterAlt(2);
				// JavaScript.g3:170:7: whileStatement
				{
				root_0 = (CommonTree)adaptor.Nil();

				DebugLocation(170, 7);
				PushFollow(Follow._whileStatement_in_iterationStatement1271);
				whileStatement90=whileStatement();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) adaptor.AddChild(root_0, whileStatement90.Tree);

				}
				break;
			case 3:
				DebugEnterAlt(3);
				// JavaScript.g3:171:7: forStatement
				{
				root_0 = (CommonTree)adaptor.Nil();

				DebugLocation(171, 7);
				PushFollow(Follow._forStatement_in_iterationStatement1279);
				forStatement91=forStatement();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) adaptor.AddChild(root_0, forStatement91.Tree);

				}
				break;
			case 4:
				DebugEnterAlt(4);
				// JavaScript.g3:172:7: forInStatement
				{
				root_0 = (CommonTree)adaptor.Nil();

				DebugLocation(172, 7);
				PushFollow(Follow._forInStatement_in_iterationStatement1287);
				forInStatement92=forInStatement();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) adaptor.AddChild(root_0, forInStatement92.Tree);

				}
				break;

			}
			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("iterationStatement", 20);
			LeaveRule("iterationStatement", 20);
			Leave_iterationStatement();
			if (state.backtracking > 0) { Memoize(input, 20, iterationStatement_StartIndex); }
		}
		DebugLocation(173, 4);
		} finally { DebugExitRule(GrammarFileName, "iterationStatement"); }
		return retval;

	}
	// $ANTLR end "iterationStatement"

	public class doWhileStatement_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_doWhileStatement();
	partial void Leave_doWhileStatement();

	// $ANTLR start "doWhileStatement"
	// JavaScript.g3:175:1: doWhileStatement : 'do' ( SkipSpace )* blk= statement ( SkipSpace )* 'while' ( SkipSpace )* '(' cond= expression ')' ( SkipSpace )* SEMI -> ^( DO_BLOCK $cond $blk) ;
	[GrammarRule("doWhileStatement")]
	private JavaScriptParser.doWhileStatement_return doWhileStatement()
	{
		Enter_doWhileStatement();
		EnterRule("doWhileStatement", 21);
		TraceIn("doWhileStatement", 21);
		JavaScriptParser.doWhileStatement_return retval = new JavaScriptParser.doWhileStatement_return();
		retval.Start = (CommonToken)input.LT(1);
		int doWhileStatement_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken string_literal93=null;
		CommonToken SkipSpace94=null;
		CommonToken SkipSpace95=null;
		CommonToken string_literal96=null;
		CommonToken SkipSpace97=null;
		CommonToken char_literal98=null;
		CommonToken char_literal99=null;
		CommonToken SkipSpace100=null;
		CommonToken SEMI101=null;
		JavaScriptParser.statement_return blk = default(JavaScriptParser.statement_return);
		JavaScriptParser.expression_return cond = default(JavaScriptParser.expression_return);

		CommonTree string_literal93_tree=null;
		CommonTree SkipSpace94_tree=null;
		CommonTree SkipSpace95_tree=null;
		CommonTree string_literal96_tree=null;
		CommonTree SkipSpace97_tree=null;
		CommonTree char_literal98_tree=null;
		CommonTree char_literal99_tree=null;
		CommonTree SkipSpace100_tree=null;
		CommonTree SEMI101_tree=null;
		RewriteRuleITokenStream stream_145=new RewriteRuleITokenStream(adaptor,"token 145");
		RewriteRuleITokenStream stream_SkipSpace=new RewriteRuleITokenStream(adaptor,"token SkipSpace");
		RewriteRuleITokenStream stream_151=new RewriteRuleITokenStream(adaptor,"token 151");
		RewriteRuleITokenStream stream_136=new RewriteRuleITokenStream(adaptor,"token 136");
		RewriteRuleITokenStream stream_137=new RewriteRuleITokenStream(adaptor,"token 137");
		RewriteRuleITokenStream stream_SEMI=new RewriteRuleITokenStream(adaptor,"token SEMI");
		RewriteRuleSubtreeStream stream_statement=new RewriteRuleSubtreeStream(adaptor,"rule statement");
		RewriteRuleSubtreeStream stream_expression=new RewriteRuleSubtreeStream(adaptor,"rule expression");
		try { DebugEnterRule(GrammarFileName, "doWhileStatement");
		DebugLocation(175, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 21)) { return retval; }
			// JavaScript.g3:176:5: ( 'do' ( SkipSpace )* blk= statement ( SkipSpace )* 'while' ( SkipSpace )* '(' cond= expression ')' ( SkipSpace )* SEMI -> ^( DO_BLOCK $cond $blk) )
			DebugEnterAlt(1);
			// JavaScript.g3:176:7: 'do' ( SkipSpace )* blk= statement ( SkipSpace )* 'while' ( SkipSpace )* '(' cond= expression ')' ( SkipSpace )* SEMI
			{
			DebugLocation(176, 7);
			string_literal93=(CommonToken)Match(input,145,Follow._145_in_doWhileStatement1304); if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_145.Add(string_literal93);

			DebugLocation(176, 12);
			// JavaScript.g3:176:12: ( SkipSpace )*
			try { DebugEnterSubRule(51);
			while (true)
			{
				int alt51=2;
				try { DebugEnterDecision(51, decisionCanBacktrack[51]);
				int LA51_0 = input.LA(1);

				if ((LA51_0==SkipSpace))
				{
					alt51=1;
				}


				} finally { DebugExitDecision(51); }
				switch ( alt51 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:176:12: SkipSpace
					{
					DebugLocation(176, 12);
					SkipSpace94=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_doWhileStatement1306); if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace94);


					}
					break;

				default:
					goto loop51;
				}
			}

			loop51:
				;

			} finally { DebugExitSubRule(51); }

			DebugLocation(176, 26);
			PushFollow(Follow._statement_in_doWhileStatement1311);
			blk=statement();
			PopFollow();
			if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_statement.Add(blk.Tree);
			DebugLocation(176, 37);
			// JavaScript.g3:176:37: ( SkipSpace )*
			try { DebugEnterSubRule(52);
			while (true)
			{
				int alt52=2;
				try { DebugEnterDecision(52, decisionCanBacktrack[52]);
				int LA52_0 = input.LA(1);

				if ((LA52_0==SkipSpace))
				{
					alt52=1;
				}


				} finally { DebugExitDecision(52); }
				switch ( alt52 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:176:37: SkipSpace
					{
					DebugLocation(176, 37);
					SkipSpace95=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_doWhileStatement1313); if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace95);


					}
					break;

				default:
					goto loop52;
				}
			}

			loop52:
				;

			} finally { DebugExitSubRule(52); }

			DebugLocation(176, 48);
			string_literal96=(CommonToken)Match(input,151,Follow._151_in_doWhileStatement1316); if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_151.Add(string_literal96);

			DebugLocation(176, 56);
			// JavaScript.g3:176:56: ( SkipSpace )*
			try { DebugEnterSubRule(53);
			while (true)
			{
				int alt53=2;
				try { DebugEnterDecision(53, decisionCanBacktrack[53]);
				int LA53_0 = input.LA(1);

				if ((LA53_0==SkipSpace))
				{
					alt53=1;
				}


				} finally { DebugExitDecision(53); }
				switch ( alt53 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:176:56: SkipSpace
					{
					DebugLocation(176, 56);
					SkipSpace97=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_doWhileStatement1318); if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace97);


					}
					break;

				default:
					goto loop53;
				}
			}

			loop53:
				;

			} finally { DebugExitSubRule(53); }

			DebugLocation(176, 67);
			char_literal98=(CommonToken)Match(input,136,Follow._136_in_doWhileStatement1321); if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_136.Add(char_literal98);

			DebugLocation(176, 75);
			PushFollow(Follow._expression_in_doWhileStatement1325);
			cond=expression();
			PopFollow();
			if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_expression.Add(cond.Tree);
			DebugLocation(176, 87);
			char_literal99=(CommonToken)Match(input,137,Follow._137_in_doWhileStatement1327); if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_137.Add(char_literal99);

			DebugLocation(176, 91);
			// JavaScript.g3:176:91: ( SkipSpace )*
			try { DebugEnterSubRule(54);
			while (true)
			{
				int alt54=2;
				try { DebugEnterDecision(54, decisionCanBacktrack[54]);
				int LA54_0 = input.LA(1);

				if ((LA54_0==SkipSpace))
				{
					alt54=1;
				}


				} finally { DebugExitDecision(54); }
				switch ( alt54 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:176:91: SkipSpace
					{
					DebugLocation(176, 91);
					SkipSpace100=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_doWhileStatement1329); if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace100);


					}
					break;

				default:
					goto loop54;
				}
			}

			loop54:
				;

			} finally { DebugExitSubRule(54); }

			DebugLocation(176, 102);
			SEMI101=(CommonToken)Match(input,SEMI,Follow._SEMI_in_doWhileStatement1332); if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_SEMI.Add(SEMI101);



			{
			// AST REWRITE
			// elements: cond, blk
			// token labels: 
			// rule labels: cond, blk, retval
			// token list labels: 
			// rule list labels: 
			// wildcard labels: 
			if ( state.backtracking == 0 ) {
			retval.Tree = root_0;
			RewriteRuleSubtreeStream stream_cond=new RewriteRuleSubtreeStream(adaptor,"rule cond",cond!=null?cond.Tree:null);
			RewriteRuleSubtreeStream stream_blk=new RewriteRuleSubtreeStream(adaptor,"rule blk",blk!=null?blk.Tree:null);
			RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

			root_0 = (CommonTree)adaptor.Nil();
			// 177:9: -> ^( DO_BLOCK $cond $blk)
			{
				DebugLocation(177, 12);
				// JavaScript.g3:177:12: ^( DO_BLOCK $cond $blk)
				{
				CommonTree root_1 = (CommonTree)adaptor.Nil();
				DebugLocation(177, 14);
				root_1 = (CommonTree)adaptor.BecomeRoot((CommonTree)adaptor.Create(DO_BLOCK, "DO_BLOCK"), root_1);

				DebugLocation(177, 24);
				adaptor.AddChild(root_1, stream_cond.NextTree());
				DebugLocation(177, 30);
				adaptor.AddChild(root_1, stream_blk.NextTree());

				adaptor.AddChild(root_0, root_1);
				}

			}

			retval.Tree = root_0;
			}
			}

			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("doWhileStatement", 21);
			LeaveRule("doWhileStatement", 21);
			Leave_doWhileStatement();
			if (state.backtracking > 0) { Memoize(input, 21, doWhileStatement_StartIndex); }
		}
		DebugLocation(178, 4);
		} finally { DebugExitRule(GrammarFileName, "doWhileStatement"); }
		return retval;

	}
	// $ANTLR end "doWhileStatement"

	public class whileStatement_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_whileStatement();
	partial void Leave_whileStatement();

	// $ANTLR start "whileStatement"
	// JavaScript.g3:180:1: whileStatement : 'while' ( SkipSpace )* '(' ( SkipSpace )* cond= expression ( SkipSpace )* ')' ( SkipSpace )* blk= statement -> ^( WHILE_BLOCK $cond $blk) ;
	[GrammarRule("whileStatement")]
	private JavaScriptParser.whileStatement_return whileStatement()
	{
		Enter_whileStatement();
		EnterRule("whileStatement", 22);
		TraceIn("whileStatement", 22);
		JavaScriptParser.whileStatement_return retval = new JavaScriptParser.whileStatement_return();
		retval.Start = (CommonToken)input.LT(1);
		int whileStatement_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken string_literal102=null;
		CommonToken SkipSpace103=null;
		CommonToken char_literal104=null;
		CommonToken SkipSpace105=null;
		CommonToken SkipSpace106=null;
		CommonToken char_literal107=null;
		CommonToken SkipSpace108=null;
		JavaScriptParser.expression_return cond = default(JavaScriptParser.expression_return);
		JavaScriptParser.statement_return blk = default(JavaScriptParser.statement_return);

		CommonTree string_literal102_tree=null;
		CommonTree SkipSpace103_tree=null;
		CommonTree char_literal104_tree=null;
		CommonTree SkipSpace105_tree=null;
		CommonTree SkipSpace106_tree=null;
		CommonTree char_literal107_tree=null;
		CommonTree SkipSpace108_tree=null;
		RewriteRuleITokenStream stream_151=new RewriteRuleITokenStream(adaptor,"token 151");
		RewriteRuleITokenStream stream_SkipSpace=new RewriteRuleITokenStream(adaptor,"token SkipSpace");
		RewriteRuleITokenStream stream_136=new RewriteRuleITokenStream(adaptor,"token 136");
		RewriteRuleITokenStream stream_137=new RewriteRuleITokenStream(adaptor,"token 137");
		RewriteRuleSubtreeStream stream_expression=new RewriteRuleSubtreeStream(adaptor,"rule expression");
		RewriteRuleSubtreeStream stream_statement=new RewriteRuleSubtreeStream(adaptor,"rule statement");
		try { DebugEnterRule(GrammarFileName, "whileStatement");
		DebugLocation(180, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 22)) { return retval; }
			// JavaScript.g3:181:5: ( 'while' ( SkipSpace )* '(' ( SkipSpace )* cond= expression ( SkipSpace )* ')' ( SkipSpace )* blk= statement -> ^( WHILE_BLOCK $cond $blk) )
			DebugEnterAlt(1);
			// JavaScript.g3:181:7: 'while' ( SkipSpace )* '(' ( SkipSpace )* cond= expression ( SkipSpace )* ')' ( SkipSpace )* blk= statement
			{
			DebugLocation(181, 7);
			string_literal102=(CommonToken)Match(input,151,Follow._151_in_whileStatement1369); if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_151.Add(string_literal102);

			DebugLocation(181, 15);
			// JavaScript.g3:181:15: ( SkipSpace )*
			try { DebugEnterSubRule(55);
			while (true)
			{
				int alt55=2;
				try { DebugEnterDecision(55, decisionCanBacktrack[55]);
				int LA55_0 = input.LA(1);

				if ((LA55_0==SkipSpace))
				{
					alt55=1;
				}


				} finally { DebugExitDecision(55); }
				switch ( alt55 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:181:15: SkipSpace
					{
					DebugLocation(181, 15);
					SkipSpace103=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_whileStatement1371); if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace103);


					}
					break;

				default:
					goto loop55;
				}
			}

			loop55:
				;

			} finally { DebugExitSubRule(55); }

			DebugLocation(181, 26);
			char_literal104=(CommonToken)Match(input,136,Follow._136_in_whileStatement1374); if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_136.Add(char_literal104);

			DebugLocation(181, 30);
			// JavaScript.g3:181:30: ( SkipSpace )*
			try { DebugEnterSubRule(56);
			while (true)
			{
				int alt56=2;
				try { DebugEnterDecision(56, decisionCanBacktrack[56]);
				int LA56_0 = input.LA(1);

				if ((LA56_0==SkipSpace))
				{
					alt56=1;
				}


				} finally { DebugExitDecision(56); }
				switch ( alt56 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:181:30: SkipSpace
					{
					DebugLocation(181, 30);
					SkipSpace105=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_whileStatement1376); if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace105);


					}
					break;

				default:
					goto loop56;
				}
			}

			loop56:
				;

			} finally { DebugExitSubRule(56); }

			DebugLocation(181, 45);
			PushFollow(Follow._expression_in_whileStatement1381);
			cond=expression();
			PopFollow();
			if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_expression.Add(cond.Tree);
			DebugLocation(181, 57);
			// JavaScript.g3:181:57: ( SkipSpace )*
			try { DebugEnterSubRule(57);
			while (true)
			{
				int alt57=2;
				try { DebugEnterDecision(57, decisionCanBacktrack[57]);
				int LA57_0 = input.LA(1);

				if ((LA57_0==SkipSpace))
				{
					alt57=1;
				}


				} finally { DebugExitDecision(57); }
				switch ( alt57 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:181:57: SkipSpace
					{
					DebugLocation(181, 57);
					SkipSpace106=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_whileStatement1383); if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace106);


					}
					break;

				default:
					goto loop57;
				}
			}

			loop57:
				;

			} finally { DebugExitSubRule(57); }

			DebugLocation(181, 68);
			char_literal107=(CommonToken)Match(input,137,Follow._137_in_whileStatement1386); if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_137.Add(char_literal107);

			DebugLocation(181, 72);
			// JavaScript.g3:181:72: ( SkipSpace )*
			try { DebugEnterSubRule(58);
			while (true)
			{
				int alt58=2;
				try { DebugEnterDecision(58, decisionCanBacktrack[58]);
				int LA58_0 = input.LA(1);

				if ((LA58_0==SkipSpace))
				{
					alt58=1;
				}


				} finally { DebugExitDecision(58); }
				switch ( alt58 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:181:72: SkipSpace
					{
					DebugLocation(181, 72);
					SkipSpace108=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_whileStatement1388); if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace108);


					}
					break;

				default:
					goto loop58;
				}
			}

			loop58:
				;

			} finally { DebugExitSubRule(58); }

			DebugLocation(181, 86);
			PushFollow(Follow._statement_in_whileStatement1393);
			blk=statement();
			PopFollow();
			if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_statement.Add(blk.Tree);


			{
			// AST REWRITE
			// elements: cond, blk
			// token labels: 
			// rule labels: cond, blk, retval
			// token list labels: 
			// rule list labels: 
			// wildcard labels: 
			if ( state.backtracking == 0 ) {
			retval.Tree = root_0;
			RewriteRuleSubtreeStream stream_cond=new RewriteRuleSubtreeStream(adaptor,"rule cond",cond!=null?cond.Tree:null);
			RewriteRuleSubtreeStream stream_blk=new RewriteRuleSubtreeStream(adaptor,"rule blk",blk!=null?blk.Tree:null);
			RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

			root_0 = (CommonTree)adaptor.Nil();
			// 182:9: -> ^( WHILE_BLOCK $cond $blk)
			{
				DebugLocation(182, 12);
				// JavaScript.g3:182:12: ^( WHILE_BLOCK $cond $blk)
				{
				CommonTree root_1 = (CommonTree)adaptor.Nil();
				DebugLocation(182, 14);
				root_1 = (CommonTree)adaptor.BecomeRoot((CommonTree)adaptor.Create(WHILE_BLOCK, "WHILE_BLOCK"), root_1);

				DebugLocation(182, 27);
				adaptor.AddChild(root_1, stream_cond.NextTree());
				DebugLocation(182, 33);
				adaptor.AddChild(root_1, stream_blk.NextTree());

				adaptor.AddChild(root_0, root_1);
				}

			}

			retval.Tree = root_0;
			}
			}

			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("whileStatement", 22);
			LeaveRule("whileStatement", 22);
			Leave_whileStatement();
			if (state.backtracking > 0) { Memoize(input, 22, whileStatement_StartIndex); }
		}
		DebugLocation(183, 4);
		} finally { DebugExitRule(GrammarFileName, "whileStatement"); }
		return retval;

	}
	// $ANTLR end "whileStatement"

	public class forStatement_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_forStatement();
	partial void Leave_forStatement();

	// $ANTLR start "forStatement"
	// JavaScript.g3:185:1: forStatement : 'for' ( SkipSpace )* '(' ( SkipSpace )* (ini= forStatementInitialiserPart )? ( SkipSpace )* s1= SEMI ( SkipSpace )* (compareExp= expression )? ( SkipSpace )* s2= SEMI ( SkipSpace )* (incrementExp= expression )? ( SkipSpace )* ')' ( SkipSpace )* blk= statement -> ^( FOR_BLOCK ( $ini)? $s1 ( $compareExp)? $s2 ( $incrementExp)? $blk) ;
	[GrammarRule("forStatement")]
	private JavaScriptParser.forStatement_return forStatement()
	{
		Enter_forStatement();
		EnterRule("forStatement", 23);
		TraceIn("forStatement", 23);
		JavaScriptParser.forStatement_return retval = new JavaScriptParser.forStatement_return();
		retval.Start = (CommonToken)input.LT(1);
		int forStatement_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken s1=null;
		CommonToken s2=null;
		CommonToken string_literal109=null;
		CommonToken SkipSpace110=null;
		CommonToken char_literal111=null;
		CommonToken SkipSpace112=null;
		CommonToken SkipSpace113=null;
		CommonToken SkipSpace114=null;
		CommonToken SkipSpace115=null;
		CommonToken SkipSpace116=null;
		CommonToken SkipSpace117=null;
		CommonToken char_literal118=null;
		CommonToken SkipSpace119=null;
		JavaScriptParser.forStatementInitialiserPart_return ini = default(JavaScriptParser.forStatementInitialiserPart_return);
		JavaScriptParser.expression_return compareExp = default(JavaScriptParser.expression_return);
		JavaScriptParser.expression_return incrementExp = default(JavaScriptParser.expression_return);
		JavaScriptParser.statement_return blk = default(JavaScriptParser.statement_return);

		CommonTree s1_tree=null;
		CommonTree s2_tree=null;
		CommonTree string_literal109_tree=null;
		CommonTree SkipSpace110_tree=null;
		CommonTree char_literal111_tree=null;
		CommonTree SkipSpace112_tree=null;
		CommonTree SkipSpace113_tree=null;
		CommonTree SkipSpace114_tree=null;
		CommonTree SkipSpace115_tree=null;
		CommonTree SkipSpace116_tree=null;
		CommonTree SkipSpace117_tree=null;
		CommonTree char_literal118_tree=null;
		CommonTree SkipSpace119_tree=null;
		RewriteRuleITokenStream stream_147=new RewriteRuleITokenStream(adaptor,"token 147");
		RewriteRuleITokenStream stream_SkipSpace=new RewriteRuleITokenStream(adaptor,"token SkipSpace");
		RewriteRuleITokenStream stream_136=new RewriteRuleITokenStream(adaptor,"token 136");
		RewriteRuleITokenStream stream_SEMI=new RewriteRuleITokenStream(adaptor,"token SEMI");
		RewriteRuleITokenStream stream_137=new RewriteRuleITokenStream(adaptor,"token 137");
		RewriteRuleSubtreeStream stream_forStatementInitialiserPart=new RewriteRuleSubtreeStream(adaptor,"rule forStatementInitialiserPart");
		RewriteRuleSubtreeStream stream_expression=new RewriteRuleSubtreeStream(adaptor,"rule expression");
		RewriteRuleSubtreeStream stream_statement=new RewriteRuleSubtreeStream(adaptor,"rule statement");
		try { DebugEnterRule(GrammarFileName, "forStatement");
		DebugLocation(185, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 23)) { return retval; }
			// JavaScript.g3:186:5: ( 'for' ( SkipSpace )* '(' ( SkipSpace )* (ini= forStatementInitialiserPart )? ( SkipSpace )* s1= SEMI ( SkipSpace )* (compareExp= expression )? ( SkipSpace )* s2= SEMI ( SkipSpace )* (incrementExp= expression )? ( SkipSpace )* ')' ( SkipSpace )* blk= statement -> ^( FOR_BLOCK ( $ini)? $s1 ( $compareExp)? $s2 ( $incrementExp)? $blk) )
			DebugEnterAlt(1);
			// JavaScript.g3:186:7: 'for' ( SkipSpace )* '(' ( SkipSpace )* (ini= forStatementInitialiserPart )? ( SkipSpace )* s1= SEMI ( SkipSpace )* (compareExp= expression )? ( SkipSpace )* s2= SEMI ( SkipSpace )* (incrementExp= expression )? ( SkipSpace )* ')' ( SkipSpace )* blk= statement
			{
			DebugLocation(186, 7);
			string_literal109=(CommonToken)Match(input,147,Follow._147_in_forStatement1430); if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_147.Add(string_literal109);

			DebugLocation(186, 13);
			// JavaScript.g3:186:13: ( SkipSpace )*
			try { DebugEnterSubRule(59);
			while (true)
			{
				int alt59=2;
				try { DebugEnterDecision(59, decisionCanBacktrack[59]);
				int LA59_0 = input.LA(1);

				if ((LA59_0==SkipSpace))
				{
					alt59=1;
				}


				} finally { DebugExitDecision(59); }
				switch ( alt59 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:186:13: SkipSpace
					{
					DebugLocation(186, 13);
					SkipSpace110=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_forStatement1432); if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace110);


					}
					break;

				default:
					goto loop59;
				}
			}

			loop59:
				;

			} finally { DebugExitSubRule(59); }

			DebugLocation(186, 24);
			char_literal111=(CommonToken)Match(input,136,Follow._136_in_forStatement1435); if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_136.Add(char_literal111);

			DebugLocation(186, 28);
			// JavaScript.g3:186:28: ( SkipSpace )*
			try { DebugEnterSubRule(60);
			while (true)
			{
				int alt60=2;
				try { DebugEnterDecision(60, decisionCanBacktrack[60]);
				int LA60_0 = input.LA(1);

				if ((LA60_0==SkipSpace))
				{
					int LA60_2 = input.LA(2);

					if ((EvaluatePredicate(synpred74_JavaScript_fragment)))
					{
						alt60=1;
					}


				}


				} finally { DebugExitDecision(60); }
				switch ( alt60 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:186:28: SkipSpace
					{
					DebugLocation(186, 28);
					SkipSpace112=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_forStatement1437); if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace112);


					}
					break;

				default:
					goto loop60;
				}
			}

			loop60:
				;

			} finally { DebugExitSubRule(60); }

			DebugLocation(186, 39);
			// JavaScript.g3:186:39: (ini= forStatementInitialiserPart )?
			int alt61=2;
			try { DebugEnterSubRule(61);
			try { DebugEnterDecision(61, decisionCanBacktrack[61]);
			int LA61_0 = input.LA(1);

			if ((LA61_0==BIT_NOT||LA61_0==BoolLiteral||LA61_0==DELETE||LA61_0==DOUBLE_NOT||LA61_0==FALSE||LA61_0==IMPORT_START||LA61_0==Identifier||LA61_0==MINUS||LA61_0==MINUS_INC||LA61_0==NEW||(LA61_0>=NOT && LA61_0<=NULL)||LA61_0==NumericLiteral||LA61_0==PLUS||LA61_0==PLUS_INC||LA61_0==RegularExpressionLiteral||(LA61_0>=StringLiteral && LA61_0<=THIS)||LA61_0==TYPE_OF||(LA61_0>=VAR && LA61_0<=VOID)||LA61_0==136||LA61_0==141||LA61_0==148||LA61_0==153))
			{
				alt61=1;
			}
			} finally { DebugExitDecision(61); }
			switch (alt61)
			{
			case 1:
				DebugEnterAlt(1);
				// JavaScript.g3:186:40: ini= forStatementInitialiserPart
				{
				DebugLocation(186, 43);
				PushFollow(Follow._forStatementInitialiserPart_in_forStatement1443);
				ini=forStatementInitialiserPart();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_forStatementInitialiserPart.Add(ini.Tree);

				}
				break;

			}
			} finally { DebugExitSubRule(61); }

			DebugLocation(186, 74);
			// JavaScript.g3:186:74: ( SkipSpace )*
			try { DebugEnterSubRule(62);
			while (true)
			{
				int alt62=2;
				try { DebugEnterDecision(62, decisionCanBacktrack[62]);
				int LA62_0 = input.LA(1);

				if ((LA62_0==SkipSpace))
				{
					alt62=1;
				}


				} finally { DebugExitDecision(62); }
				switch ( alt62 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:186:74: SkipSpace
					{
					DebugLocation(186, 74);
					SkipSpace113=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_forStatement1447); if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace113);


					}
					break;

				default:
					goto loop62;
				}
			}

			loop62:
				;

			} finally { DebugExitSubRule(62); }

			DebugLocation(186, 87);
			s1=(CommonToken)Match(input,SEMI,Follow._SEMI_in_forStatement1452); if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_SEMI.Add(s1);

			DebugLocation(186, 93);
			// JavaScript.g3:186:93: ( SkipSpace )*
			try { DebugEnterSubRule(63);
			while (true)
			{
				int alt63=2;
				try { DebugEnterDecision(63, decisionCanBacktrack[63]);
				int LA63_0 = input.LA(1);

				if ((LA63_0==SkipSpace))
				{
					int LA63_2 = input.LA(2);

					if ((EvaluatePredicate(synpred77_JavaScript_fragment)))
					{
						alt63=1;
					}


				}


				} finally { DebugExitDecision(63); }
				switch ( alt63 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:186:93: SkipSpace
					{
					DebugLocation(186, 93);
					SkipSpace114=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_forStatement1454); if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace114);


					}
					break;

				default:
					goto loop63;
				}
			}

			loop63:
				;

			} finally { DebugExitSubRule(63); }

			DebugLocation(186, 104);
			// JavaScript.g3:186:104: (compareExp= expression )?
			int alt64=2;
			try { DebugEnterSubRule(64);
			try { DebugEnterDecision(64, decisionCanBacktrack[64]);
			int LA64_0 = input.LA(1);

			if ((LA64_0==BIT_NOT||LA64_0==BoolLiteral||LA64_0==DELETE||LA64_0==DOUBLE_NOT||LA64_0==FALSE||LA64_0==IMPORT_START||LA64_0==Identifier||LA64_0==MINUS||LA64_0==MINUS_INC||LA64_0==NEW||(LA64_0>=NOT && LA64_0<=NULL)||LA64_0==NumericLiteral||LA64_0==PLUS||LA64_0==PLUS_INC||LA64_0==RegularExpressionLiteral||(LA64_0>=StringLiteral && LA64_0<=THIS)||LA64_0==TYPE_OF||LA64_0==VOID||LA64_0==136||LA64_0==141||LA64_0==148||LA64_0==153))
			{
				alt64=1;
			}
			} finally { DebugExitDecision(64); }
			switch (alt64)
			{
			case 1:
				DebugEnterAlt(1);
				// JavaScript.g3:186:105: compareExp= expression
				{
				DebugLocation(186, 115);
				PushFollow(Follow._expression_in_forStatement1460);
				compareExp=expression();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_expression.Add(compareExp.Tree);

				}
				break;

			}
			} finally { DebugExitSubRule(64); }

			DebugLocation(186, 129);
			// JavaScript.g3:186:129: ( SkipSpace )*
			try { DebugEnterSubRule(65);
			while (true)
			{
				int alt65=2;
				try { DebugEnterDecision(65, decisionCanBacktrack[65]);
				int LA65_0 = input.LA(1);

				if ((LA65_0==SkipSpace))
				{
					alt65=1;
				}


				} finally { DebugExitDecision(65); }
				switch ( alt65 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:186:129: SkipSpace
					{
					DebugLocation(186, 129);
					SkipSpace115=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_forStatement1464); if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace115);


					}
					break;

				default:
					goto loop65;
				}
			}

			loop65:
				;

			} finally { DebugExitSubRule(65); }

			DebugLocation(186, 142);
			s2=(CommonToken)Match(input,SEMI,Follow._SEMI_in_forStatement1469); if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_SEMI.Add(s2);

			DebugLocation(186, 148);
			// JavaScript.g3:186:148: ( SkipSpace )*
			try { DebugEnterSubRule(66);
			while (true)
			{
				int alt66=2;
				try { DebugEnterDecision(66, decisionCanBacktrack[66]);
				int LA66_0 = input.LA(1);

				if ((LA66_0==SkipSpace))
				{
					int LA66_2 = input.LA(2);

					if ((EvaluatePredicate(synpred80_JavaScript_fragment)))
					{
						alt66=1;
					}


				}


				} finally { DebugExitDecision(66); }
				switch ( alt66 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:186:148: SkipSpace
					{
					DebugLocation(186, 148);
					SkipSpace116=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_forStatement1471); if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace116);


					}
					break;

				default:
					goto loop66;
				}
			}

			loop66:
				;

			} finally { DebugExitSubRule(66); }

			DebugLocation(186, 159);
			// JavaScript.g3:186:159: (incrementExp= expression )?
			int alt67=2;
			try { DebugEnterSubRule(67);
			try { DebugEnterDecision(67, decisionCanBacktrack[67]);
			int LA67_0 = input.LA(1);

			if ((LA67_0==BIT_NOT||LA67_0==BoolLiteral||LA67_0==DELETE||LA67_0==DOUBLE_NOT||LA67_0==FALSE||LA67_0==IMPORT_START||LA67_0==Identifier||LA67_0==MINUS||LA67_0==MINUS_INC||LA67_0==NEW||(LA67_0>=NOT && LA67_0<=NULL)||LA67_0==NumericLiteral||LA67_0==PLUS||LA67_0==PLUS_INC||LA67_0==RegularExpressionLiteral||(LA67_0>=StringLiteral && LA67_0<=THIS)||LA67_0==TYPE_OF||LA67_0==VOID||LA67_0==136||LA67_0==141||LA67_0==148||LA67_0==153))
			{
				alt67=1;
			}
			} finally { DebugExitDecision(67); }
			switch (alt67)
			{
			case 1:
				DebugEnterAlt(1);
				// JavaScript.g3:186:160: incrementExp= expression
				{
				DebugLocation(186, 172);
				PushFollow(Follow._expression_in_forStatement1477);
				incrementExp=expression();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_expression.Add(incrementExp.Tree);

				}
				break;

			}
			} finally { DebugExitSubRule(67); }

			DebugLocation(186, 186);
			// JavaScript.g3:186:186: ( SkipSpace )*
			try { DebugEnterSubRule(68);
			while (true)
			{
				int alt68=2;
				try { DebugEnterDecision(68, decisionCanBacktrack[68]);
				int LA68_0 = input.LA(1);

				if ((LA68_0==SkipSpace))
				{
					alt68=1;
				}


				} finally { DebugExitDecision(68); }
				switch ( alt68 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:186:186: SkipSpace
					{
					DebugLocation(186, 186);
					SkipSpace117=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_forStatement1481); if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace117);


					}
					break;

				default:
					goto loop68;
				}
			}

			loop68:
				;

			} finally { DebugExitSubRule(68); }

			DebugLocation(186, 197);
			char_literal118=(CommonToken)Match(input,137,Follow._137_in_forStatement1484); if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_137.Add(char_literal118);

			DebugLocation(186, 201);
			// JavaScript.g3:186:201: ( SkipSpace )*
			try { DebugEnterSubRule(69);
			while (true)
			{
				int alt69=2;
				try { DebugEnterDecision(69, decisionCanBacktrack[69]);
				int LA69_0 = input.LA(1);

				if ((LA69_0==SkipSpace))
				{
					alt69=1;
				}


				} finally { DebugExitDecision(69); }
				switch ( alt69 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:186:201: SkipSpace
					{
					DebugLocation(186, 201);
					SkipSpace119=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_forStatement1486); if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace119);


					}
					break;

				default:
					goto loop69;
				}
			}

			loop69:
				;

			} finally { DebugExitSubRule(69); }

			DebugLocation(186, 215);
			PushFollow(Follow._statement_in_forStatement1491);
			blk=statement();
			PopFollow();
			if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_statement.Add(blk.Tree);


			{
			// AST REWRITE
			// elements: ini, s1, compareExp, s2, incrementExp, blk
			// token labels: s1, s2
			// rule labels: ini, compareExp, incrementExp, blk, retval
			// token list labels: 
			// rule list labels: 
			// wildcard labels: 
			if ( state.backtracking == 0 ) {
			retval.Tree = root_0;
			RewriteRuleITokenStream stream_s1=new RewriteRuleITokenStream(adaptor,"token s1",s1);
			RewriteRuleITokenStream stream_s2=new RewriteRuleITokenStream(adaptor,"token s2",s2);
			RewriteRuleSubtreeStream stream_ini=new RewriteRuleSubtreeStream(adaptor,"rule ini",ini!=null?ini.Tree:null);
			RewriteRuleSubtreeStream stream_compareExp=new RewriteRuleSubtreeStream(adaptor,"rule compareExp",compareExp!=null?compareExp.Tree:null);
			RewriteRuleSubtreeStream stream_incrementExp=new RewriteRuleSubtreeStream(adaptor,"rule incrementExp",incrementExp!=null?incrementExp.Tree:null);
			RewriteRuleSubtreeStream stream_blk=new RewriteRuleSubtreeStream(adaptor,"rule blk",blk!=null?blk.Tree:null);
			RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

			root_0 = (CommonTree)adaptor.Nil();
			// 187:9: -> ^( FOR_BLOCK ( $ini)? $s1 ( $compareExp)? $s2 ( $incrementExp)? $blk)
			{
				DebugLocation(187, 12);
				// JavaScript.g3:187:12: ^( FOR_BLOCK ( $ini)? $s1 ( $compareExp)? $s2 ( $incrementExp)? $blk)
				{
				CommonTree root_1 = (CommonTree)adaptor.Nil();
				DebugLocation(187, 14);
				root_1 = (CommonTree)adaptor.BecomeRoot((CommonTree)adaptor.Create(FOR_BLOCK, "FOR_BLOCK"), root_1);

				DebugLocation(187, 25);
				// JavaScript.g3:187:25: ( $ini)?
				if ( stream_ini.HasNext )
				{
					DebugLocation(187, 25);
					adaptor.AddChild(root_1, stream_ini.NextTree());

				}
				stream_ini.Reset();
				DebugLocation(187, 31);
				adaptor.AddChild(root_1, stream_s1.NextNode());
				DebugLocation(187, 35);
				// JavaScript.g3:187:35: ( $compareExp)?
				if ( stream_compareExp.HasNext )
				{
					DebugLocation(187, 35);
					adaptor.AddChild(root_1, stream_compareExp.NextTree());

				}
				stream_compareExp.Reset();
				DebugLocation(187, 48);
				adaptor.AddChild(root_1, stream_s2.NextNode());
				DebugLocation(187, 52);
				// JavaScript.g3:187:52: ( $incrementExp)?
				if ( stream_incrementExp.HasNext )
				{
					DebugLocation(187, 52);
					adaptor.AddChild(root_1, stream_incrementExp.NextTree());

				}
				stream_incrementExp.Reset();
				DebugLocation(187, 67);
				adaptor.AddChild(root_1, stream_blk.NextTree());

				adaptor.AddChild(root_0, root_1);
				}

			}

			retval.Tree = root_0;
			}
			}

			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("forStatement", 23);
			LeaveRule("forStatement", 23);
			Leave_forStatement();
			if (state.backtracking > 0) { Memoize(input, 23, forStatement_StartIndex); }
		}
		DebugLocation(188, 4);
		} finally { DebugExitRule(GrammarFileName, "forStatement"); }
		return retval;

	}
	// $ANTLR end "forStatement"

	public class forStatementInitialiserPart_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_forStatementInitialiserPart();
	partial void Leave_forStatementInitialiserPart();

	// $ANTLR start "forStatementInitialiserPart"
	// JavaScript.g3:190:1: forStatementInitialiserPart : ( expressionNoIn | VAR ( SkipSpace )* variableDeclarationListNoIn );
	[GrammarRule("forStatementInitialiserPart")]
	private JavaScriptParser.forStatementInitialiserPart_return forStatementInitialiserPart()
	{
		Enter_forStatementInitialiserPart();
		EnterRule("forStatementInitialiserPart", 24);
		TraceIn("forStatementInitialiserPart", 24);
		JavaScriptParser.forStatementInitialiserPart_return retval = new JavaScriptParser.forStatementInitialiserPart_return();
		retval.Start = (CommonToken)input.LT(1);
		int forStatementInitialiserPart_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken VAR121=null;
		CommonToken SkipSpace122=null;
		JavaScriptParser.expressionNoIn_return expressionNoIn120 = default(JavaScriptParser.expressionNoIn_return);
		JavaScriptParser.variableDeclarationListNoIn_return variableDeclarationListNoIn123 = default(JavaScriptParser.variableDeclarationListNoIn_return);

		CommonTree VAR121_tree=null;
		CommonTree SkipSpace122_tree=null;

		try { DebugEnterRule(GrammarFileName, "forStatementInitialiserPart");
		DebugLocation(190, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 24)) { return retval; }
			// JavaScript.g3:191:5: ( expressionNoIn | VAR ( SkipSpace )* variableDeclarationListNoIn )
			int alt71=2;
			try { DebugEnterDecision(71, decisionCanBacktrack[71]);
			int LA71_0 = input.LA(1);

			if ((LA71_0==BIT_NOT||LA71_0==BoolLiteral||LA71_0==DELETE||LA71_0==DOUBLE_NOT||LA71_0==FALSE||LA71_0==IMPORT_START||LA71_0==Identifier||LA71_0==MINUS||LA71_0==MINUS_INC||LA71_0==NEW||(LA71_0>=NOT && LA71_0<=NULL)||LA71_0==NumericLiteral||LA71_0==PLUS||LA71_0==PLUS_INC||LA71_0==RegularExpressionLiteral||(LA71_0>=StringLiteral && LA71_0<=THIS)||LA71_0==TYPE_OF||LA71_0==VOID||LA71_0==136||LA71_0==141||LA71_0==148||LA71_0==153))
			{
				alt71=1;
			}
			else if ((LA71_0==VAR))
			{
				alt71=2;
			}
			else
			{
				if (state.backtracking>0) {state.failed=true; return retval;}
				NoViableAltException nvae = new NoViableAltException("", 71, 0, input);

				DebugRecognitionException(nvae);
				throw nvae;
			}
			} finally { DebugExitDecision(71); }
			switch (alt71)
			{
			case 1:
				DebugEnterAlt(1);
				// JavaScript.g3:191:7: expressionNoIn
				{
				root_0 = (CommonTree)adaptor.Nil();

				DebugLocation(191, 7);
				PushFollow(Follow._expressionNoIn_in_forStatementInitialiserPart1544);
				expressionNoIn120=expressionNoIn();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) adaptor.AddChild(root_0, expressionNoIn120.Tree);

				}
				break;
			case 2:
				DebugEnterAlt(2);
				// JavaScript.g3:192:7: VAR ( SkipSpace )* variableDeclarationListNoIn
				{
				root_0 = (CommonTree)adaptor.Nil();

				DebugLocation(192, 10);
				VAR121=(CommonToken)Match(input,VAR,Follow._VAR_in_forStatementInitialiserPart1552); if (state.failed) return retval;
				if ( state.backtracking == 0 ) {
				VAR121_tree = (CommonTree)adaptor.Create(VAR121);
				root_0 = (CommonTree)adaptor.BecomeRoot(VAR121_tree, root_0);
				}
				DebugLocation(192, 21);
				// JavaScript.g3:192:21: ( SkipSpace )*
				try { DebugEnterSubRule(70);
				while (true)
				{
					int alt70=2;
					try { DebugEnterDecision(70, decisionCanBacktrack[70]);
					int LA70_0 = input.LA(1);

					if ((LA70_0==SkipSpace))
					{
						alt70=1;
					}


					} finally { DebugExitDecision(70); }
					switch ( alt70 )
					{
					case 1:
						DebugEnterAlt(1);
						// JavaScript.g3:192:21: SkipSpace
						{
						DebugLocation(192, 21);
						SkipSpace122=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_forStatementInitialiserPart1555); if (state.failed) return retval;

						}
						break;

					default:
						goto loop70;
					}
				}

				loop70:
					;

				} finally { DebugExitSubRule(70); }

				DebugLocation(192, 24);
				PushFollow(Follow._variableDeclarationListNoIn_in_forStatementInitialiserPart1559);
				variableDeclarationListNoIn123=variableDeclarationListNoIn();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) adaptor.AddChild(root_0, variableDeclarationListNoIn123.Tree);

				}
				break;

			}
			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("forStatementInitialiserPart", 24);
			LeaveRule("forStatementInitialiserPart", 24);
			Leave_forStatementInitialiserPart();
			if (state.backtracking > 0) { Memoize(input, 24, forStatementInitialiserPart_StartIndex); }
		}
		DebugLocation(193, 4);
		} finally { DebugExitRule(GrammarFileName, "forStatementInitialiserPart"); }
		return retval;

	}
	// $ANTLR end "forStatementInitialiserPart"

	public class forInStatement_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_forInStatement();
	partial void Leave_forInStatement();

	// $ANTLR start "forInStatement"
	// JavaScript.g3:195:1: forInStatement : 'for' ( SkipSpace )* '(' ( SkipSpace )* forInStatementInitialiserPart ( SkipSpace )* 'in' ( SkipSpace )* expression ( SkipSpace )* ')' ( SkipSpace )* statement -> ^( FOR_IN_BLOCK forInStatementInitialiserPart expression statement ) ;
	[GrammarRule("forInStatement")]
	private JavaScriptParser.forInStatement_return forInStatement()
	{
		Enter_forInStatement();
		EnterRule("forInStatement", 25);
		TraceIn("forInStatement", 25);
		JavaScriptParser.forInStatement_return retval = new JavaScriptParser.forInStatement_return();
		retval.Start = (CommonToken)input.LT(1);
		int forInStatement_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken string_literal124=null;
		CommonToken SkipSpace125=null;
		CommonToken char_literal126=null;
		CommonToken SkipSpace127=null;
		CommonToken SkipSpace129=null;
		CommonToken string_literal130=null;
		CommonToken SkipSpace131=null;
		CommonToken SkipSpace133=null;
		CommonToken char_literal134=null;
		CommonToken SkipSpace135=null;
		JavaScriptParser.forInStatementInitialiserPart_return forInStatementInitialiserPart128 = default(JavaScriptParser.forInStatementInitialiserPart_return);
		JavaScriptParser.expression_return expression132 = default(JavaScriptParser.expression_return);
		JavaScriptParser.statement_return statement136 = default(JavaScriptParser.statement_return);

		CommonTree string_literal124_tree=null;
		CommonTree SkipSpace125_tree=null;
		CommonTree char_literal126_tree=null;
		CommonTree SkipSpace127_tree=null;
		CommonTree SkipSpace129_tree=null;
		CommonTree string_literal130_tree=null;
		CommonTree SkipSpace131_tree=null;
		CommonTree SkipSpace133_tree=null;
		CommonTree char_literal134_tree=null;
		CommonTree SkipSpace135_tree=null;
		RewriteRuleITokenStream stream_147=new RewriteRuleITokenStream(adaptor,"token 147");
		RewriteRuleITokenStream stream_SkipSpace=new RewriteRuleITokenStream(adaptor,"token SkipSpace");
		RewriteRuleITokenStream stream_136=new RewriteRuleITokenStream(adaptor,"token 136");
		RewriteRuleITokenStream stream_IN=new RewriteRuleITokenStream(adaptor,"token IN");
		RewriteRuleITokenStream stream_137=new RewriteRuleITokenStream(adaptor,"token 137");
		RewriteRuleSubtreeStream stream_forInStatementInitialiserPart=new RewriteRuleSubtreeStream(adaptor,"rule forInStatementInitialiserPart");
		RewriteRuleSubtreeStream stream_expression=new RewriteRuleSubtreeStream(adaptor,"rule expression");
		RewriteRuleSubtreeStream stream_statement=new RewriteRuleSubtreeStream(adaptor,"rule statement");
		try { DebugEnterRule(GrammarFileName, "forInStatement");
		DebugLocation(195, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 25)) { return retval; }
			// JavaScript.g3:196:5: ( 'for' ( SkipSpace )* '(' ( SkipSpace )* forInStatementInitialiserPart ( SkipSpace )* 'in' ( SkipSpace )* expression ( SkipSpace )* ')' ( SkipSpace )* statement -> ^( FOR_IN_BLOCK forInStatementInitialiserPart expression statement ) )
			DebugEnterAlt(1);
			// JavaScript.g3:196:7: 'for' ( SkipSpace )* '(' ( SkipSpace )* forInStatementInitialiserPart ( SkipSpace )* 'in' ( SkipSpace )* expression ( SkipSpace )* ')' ( SkipSpace )* statement
			{
			DebugLocation(196, 7);
			string_literal124=(CommonToken)Match(input,147,Follow._147_in_forInStatement1576); if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_147.Add(string_literal124);

			DebugLocation(196, 13);
			// JavaScript.g3:196:13: ( SkipSpace )*
			try { DebugEnterSubRule(72);
			while (true)
			{
				int alt72=2;
				try { DebugEnterDecision(72, decisionCanBacktrack[72]);
				int LA72_0 = input.LA(1);

				if ((LA72_0==SkipSpace))
				{
					alt72=1;
				}


				} finally { DebugExitDecision(72); }
				switch ( alt72 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:196:13: SkipSpace
					{
					DebugLocation(196, 13);
					SkipSpace125=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_forInStatement1578); if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace125);


					}
					break;

				default:
					goto loop72;
				}
			}

			loop72:
				;

			} finally { DebugExitSubRule(72); }

			DebugLocation(196, 24);
			char_literal126=(CommonToken)Match(input,136,Follow._136_in_forInStatement1581); if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_136.Add(char_literal126);

			DebugLocation(196, 28);
			// JavaScript.g3:196:28: ( SkipSpace )*
			try { DebugEnterSubRule(73);
			while (true)
			{
				int alt73=2;
				try { DebugEnterDecision(73, decisionCanBacktrack[73]);
				int LA73_0 = input.LA(1);

				if ((LA73_0==SkipSpace))
				{
					alt73=1;
				}


				} finally { DebugExitDecision(73); }
				switch ( alt73 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:196:28: SkipSpace
					{
					DebugLocation(196, 28);
					SkipSpace127=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_forInStatement1583); if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace127);


					}
					break;

				default:
					goto loop73;
				}
			}

			loop73:
				;

			} finally { DebugExitSubRule(73); }

			DebugLocation(196, 39);
			PushFollow(Follow._forInStatementInitialiserPart_in_forInStatement1586);
			forInStatementInitialiserPart128=forInStatementInitialiserPart();
			PopFollow();
			if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_forInStatementInitialiserPart.Add(forInStatementInitialiserPart128.Tree);
			DebugLocation(196, 69);
			// JavaScript.g3:196:69: ( SkipSpace )*
			try { DebugEnterSubRule(74);
			while (true)
			{
				int alt74=2;
				try { DebugEnterDecision(74, decisionCanBacktrack[74]);
				int LA74_0 = input.LA(1);

				if ((LA74_0==SkipSpace))
				{
					alt74=1;
				}


				} finally { DebugExitDecision(74); }
				switch ( alt74 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:196:69: SkipSpace
					{
					DebugLocation(196, 69);
					SkipSpace129=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_forInStatement1588); if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace129);


					}
					break;

				default:
					goto loop74;
				}
			}

			loop74:
				;

			} finally { DebugExitSubRule(74); }

			DebugLocation(196, 80);
			string_literal130=(CommonToken)Match(input,IN,Follow._IN_in_forInStatement1591); if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_IN.Add(string_literal130);

			DebugLocation(196, 85);
			// JavaScript.g3:196:85: ( SkipSpace )*
			try { DebugEnterSubRule(75);
			while (true)
			{
				int alt75=2;
				try { DebugEnterDecision(75, decisionCanBacktrack[75]);
				int LA75_0 = input.LA(1);

				if ((LA75_0==SkipSpace))
				{
					alt75=1;
				}


				} finally { DebugExitDecision(75); }
				switch ( alt75 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:196:85: SkipSpace
					{
					DebugLocation(196, 85);
					SkipSpace131=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_forInStatement1593); if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace131);


					}
					break;

				default:
					goto loop75;
				}
			}

			loop75:
				;

			} finally { DebugExitSubRule(75); }

			DebugLocation(196, 96);
			PushFollow(Follow._expression_in_forInStatement1596);
			expression132=expression();
			PopFollow();
			if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_expression.Add(expression132.Tree);
			DebugLocation(196, 107);
			// JavaScript.g3:196:107: ( SkipSpace )*
			try { DebugEnterSubRule(76);
			while (true)
			{
				int alt76=2;
				try { DebugEnterDecision(76, decisionCanBacktrack[76]);
				int LA76_0 = input.LA(1);

				if ((LA76_0==SkipSpace))
				{
					alt76=1;
				}


				} finally { DebugExitDecision(76); }
				switch ( alt76 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:196:107: SkipSpace
					{
					DebugLocation(196, 107);
					SkipSpace133=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_forInStatement1598); if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace133);


					}
					break;

				default:
					goto loop76;
				}
			}

			loop76:
				;

			} finally { DebugExitSubRule(76); }

			DebugLocation(196, 118);
			char_literal134=(CommonToken)Match(input,137,Follow._137_in_forInStatement1601); if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_137.Add(char_literal134);

			DebugLocation(196, 122);
			// JavaScript.g3:196:122: ( SkipSpace )*
			try { DebugEnterSubRule(77);
			while (true)
			{
				int alt77=2;
				try { DebugEnterDecision(77, decisionCanBacktrack[77]);
				int LA77_0 = input.LA(1);

				if ((LA77_0==SkipSpace))
				{
					alt77=1;
				}


				} finally { DebugExitDecision(77); }
				switch ( alt77 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:196:122: SkipSpace
					{
					DebugLocation(196, 122);
					SkipSpace135=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_forInStatement1603); if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace135);


					}
					break;

				default:
					goto loop77;
				}
			}

			loop77:
				;

			} finally { DebugExitSubRule(77); }

			DebugLocation(196, 133);
			PushFollow(Follow._statement_in_forInStatement1606);
			statement136=statement();
			PopFollow();
			if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_statement.Add(statement136.Tree);


			{
			// AST REWRITE
			// elements: forInStatementInitialiserPart, expression, statement
			// token labels: 
			// rule labels: retval
			// token list labels: 
			// rule list labels: 
			// wildcard labels: 
			if ( state.backtracking == 0 ) {
			retval.Tree = root_0;
			RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

			root_0 = (CommonTree)adaptor.Nil();
			// 197:9: -> ^( FOR_IN_BLOCK forInStatementInitialiserPart expression statement )
			{
				DebugLocation(197, 12);
				// JavaScript.g3:197:12: ^( FOR_IN_BLOCK forInStatementInitialiserPart expression statement )
				{
				CommonTree root_1 = (CommonTree)adaptor.Nil();
				DebugLocation(197, 14);
				root_1 = (CommonTree)adaptor.BecomeRoot((CommonTree)adaptor.Create(FOR_IN_BLOCK, "FOR_IN_BLOCK"), root_1);

				DebugLocation(197, 27);
				adaptor.AddChild(root_1, stream_forInStatementInitialiserPart.NextTree());
				DebugLocation(197, 57);
				adaptor.AddChild(root_1, stream_expression.NextTree());
				DebugLocation(197, 68);
				adaptor.AddChild(root_1, stream_statement.NextTree());

				adaptor.AddChild(root_0, root_1);
				}

			}

			retval.Tree = root_0;
			}
			}

			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("forInStatement", 25);
			LeaveRule("forInStatement", 25);
			Leave_forInStatement();
			if (state.backtracking > 0) { Memoize(input, 25, forInStatement_StartIndex); }
		}
		DebugLocation(198, 4);
		} finally { DebugExitRule(GrammarFileName, "forInStatement"); }
		return retval;

	}
	// $ANTLR end "forInStatement"

	public class forInStatementInitialiserPart_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_forInStatementInitialiserPart();
	partial void Leave_forInStatementInitialiserPart();

	// $ANTLR start "forInStatementInitialiserPart"
	// JavaScript.g3:200:1: forInStatementInitialiserPart : ( leftHandSideExpression | VAR ( SkipSpace )* variableDeclarationNoIn );
	[GrammarRule("forInStatementInitialiserPart")]
	private JavaScriptParser.forInStatementInitialiserPart_return forInStatementInitialiserPart()
	{
		Enter_forInStatementInitialiserPart();
		EnterRule("forInStatementInitialiserPart", 26);
		TraceIn("forInStatementInitialiserPart", 26);
		JavaScriptParser.forInStatementInitialiserPart_return retval = new JavaScriptParser.forInStatementInitialiserPart_return();
		retval.Start = (CommonToken)input.LT(1);
		int forInStatementInitialiserPart_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken VAR138=null;
		CommonToken SkipSpace139=null;
		JavaScriptParser.leftHandSideExpression_return leftHandSideExpression137 = default(JavaScriptParser.leftHandSideExpression_return);
		JavaScriptParser.variableDeclarationNoIn_return variableDeclarationNoIn140 = default(JavaScriptParser.variableDeclarationNoIn_return);

		CommonTree VAR138_tree=null;
		CommonTree SkipSpace139_tree=null;

		try { DebugEnterRule(GrammarFileName, "forInStatementInitialiserPart");
		DebugLocation(200, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 26)) { return retval; }
			// JavaScript.g3:201:5: ( leftHandSideExpression | VAR ( SkipSpace )* variableDeclarationNoIn )
			int alt79=2;
			try { DebugEnterDecision(79, decisionCanBacktrack[79]);
			int LA79_0 = input.LA(1);

			if ((LA79_0==BoolLiteral||LA79_0==FALSE||LA79_0==IMPORT_START||LA79_0==Identifier||LA79_0==NEW||LA79_0==NULL||LA79_0==NumericLiteral||LA79_0==RegularExpressionLiteral||(LA79_0>=StringLiteral && LA79_0<=THIS)||LA79_0==136||LA79_0==141||LA79_0==148||LA79_0==153))
			{
				alt79=1;
			}
			else if ((LA79_0==VAR))
			{
				alt79=2;
			}
			else
			{
				if (state.backtracking>0) {state.failed=true; return retval;}
				NoViableAltException nvae = new NoViableAltException("", 79, 0, input);

				DebugRecognitionException(nvae);
				throw nvae;
			}
			} finally { DebugExitDecision(79); }
			switch (alt79)
			{
			case 1:
				DebugEnterAlt(1);
				// JavaScript.g3:201:7: leftHandSideExpression
				{
				root_0 = (CommonTree)adaptor.Nil();

				DebugLocation(201, 7);
				PushFollow(Follow._leftHandSideExpression_in_forInStatementInitialiserPart1643);
				leftHandSideExpression137=leftHandSideExpression();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) adaptor.AddChild(root_0, leftHandSideExpression137.Tree);

				}
				break;
			case 2:
				DebugEnterAlt(2);
				// JavaScript.g3:202:7: VAR ( SkipSpace )* variableDeclarationNoIn
				{
				root_0 = (CommonTree)adaptor.Nil();

				DebugLocation(202, 7);
				VAR138=(CommonToken)Match(input,VAR,Follow._VAR_in_forInStatementInitialiserPart1651); if (state.failed) return retval;
				if ( state.backtracking==0 ) {
				VAR138_tree = (CommonTree)adaptor.Create(VAR138);
				adaptor.AddChild(root_0, VAR138_tree);
				}
				DebugLocation(202, 20);
				// JavaScript.g3:202:20: ( SkipSpace )*
				try { DebugEnterSubRule(78);
				while (true)
				{
					int alt78=2;
					try { DebugEnterDecision(78, decisionCanBacktrack[78]);
					int LA78_0 = input.LA(1);

					if ((LA78_0==SkipSpace))
					{
						alt78=1;
					}


					} finally { DebugExitDecision(78); }
					switch ( alt78 )
					{
					case 1:
						DebugEnterAlt(1);
						// JavaScript.g3:202:20: SkipSpace
						{
						DebugLocation(202, 20);
						SkipSpace139=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_forInStatementInitialiserPart1653); if (state.failed) return retval;

						}
						break;

					default:
						goto loop78;
					}
				}

				loop78:
					;

				} finally { DebugExitSubRule(78); }

				DebugLocation(202, 23);
				PushFollow(Follow._variableDeclarationNoIn_in_forInStatementInitialiserPart1657);
				variableDeclarationNoIn140=variableDeclarationNoIn();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) adaptor.AddChild(root_0, variableDeclarationNoIn140.Tree);

				}
				break;

			}
			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("forInStatementInitialiserPart", 26);
			LeaveRule("forInStatementInitialiserPart", 26);
			Leave_forInStatementInitialiserPart();
			if (state.backtracking > 0) { Memoize(input, 26, forInStatementInitialiserPart_StartIndex); }
		}
		DebugLocation(203, 4);
		} finally { DebugExitRule(GrammarFileName, "forInStatementInitialiserPart"); }
		return retval;

	}
	// $ANTLR end "forInStatementInitialiserPart"

	public class continueStatement_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_continueStatement();
	partial void Leave_continueStatement();

	// $ANTLR start "continueStatement"
	// JavaScript.g3:205:1: continueStatement : CONTINUE ( Identifier )? ( SkipSpace )* SEMI ;
	[GrammarRule("continueStatement")]
	private JavaScriptParser.continueStatement_return continueStatement()
	{
		Enter_continueStatement();
		EnterRule("continueStatement", 27);
		TraceIn("continueStatement", 27);
		JavaScriptParser.continueStatement_return retval = new JavaScriptParser.continueStatement_return();
		retval.Start = (CommonToken)input.LT(1);
		int continueStatement_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken CONTINUE141=null;
		CommonToken Identifier142=null;
		CommonToken SkipSpace143=null;
		CommonToken SEMI144=null;

		CommonTree CONTINUE141_tree=null;
		CommonTree Identifier142_tree=null;
		CommonTree SkipSpace143_tree=null;
		CommonTree SEMI144_tree=null;

		try { DebugEnterRule(GrammarFileName, "continueStatement");
		DebugLocation(205, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 27)) { return retval; }
			// JavaScript.g3:206:5: ( CONTINUE ( Identifier )? ( SkipSpace )* SEMI )
			DebugEnterAlt(1);
			// JavaScript.g3:206:7: CONTINUE ( Identifier )? ( SkipSpace )* SEMI
			{
			root_0 = (CommonTree)adaptor.Nil();

			DebugLocation(206, 15);
			CONTINUE141=(CommonToken)Match(input,CONTINUE,Follow._CONTINUE_in_continueStatement1674); if (state.failed) return retval;
			if ( state.backtracking == 0 ) {
			CONTINUE141_tree = (CommonTree)adaptor.Create(CONTINUE141);
			root_0 = (CommonTree)adaptor.BecomeRoot(CONTINUE141_tree, root_0);
			}
			DebugLocation(206, 17);
			// JavaScript.g3:206:17: ( Identifier )?
			int alt80=2;
			try { DebugEnterSubRule(80);
			try { DebugEnterDecision(80, decisionCanBacktrack[80]);
			int LA80_0 = input.LA(1);

			if ((LA80_0==Identifier))
			{
				alt80=1;
			}
			} finally { DebugExitDecision(80); }
			switch (alt80)
			{
			case 1:
				DebugEnterAlt(1);
				// JavaScript.g3:206:17: Identifier
				{
				DebugLocation(206, 17);
				Identifier142=(CommonToken)Match(input,Identifier,Follow._Identifier_in_continueStatement1677); if (state.failed) return retval;
				if ( state.backtracking==0 ) {
				Identifier142_tree = (CommonTree)adaptor.Create(Identifier142);
				adaptor.AddChild(root_0, Identifier142_tree);
				}

				}
				break;

			}
			} finally { DebugExitSubRule(80); }

			DebugLocation(206, 38);
			// JavaScript.g3:206:38: ( SkipSpace )*
			try { DebugEnterSubRule(81);
			while (true)
			{
				int alt81=2;
				try { DebugEnterDecision(81, decisionCanBacktrack[81]);
				int LA81_0 = input.LA(1);

				if ((LA81_0==SkipSpace))
				{
					alt81=1;
				}


				} finally { DebugExitDecision(81); }
				switch ( alt81 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:206:38: SkipSpace
					{
					DebugLocation(206, 38);
					SkipSpace143=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_continueStatement1680); if (state.failed) return retval;

					}
					break;

				default:
					goto loop81;
				}
			}

			loop81:
				;

			} finally { DebugExitSubRule(81); }

			DebugLocation(206, 45);
			SEMI144=(CommonToken)Match(input,SEMI,Follow._SEMI_in_continueStatement1684); if (state.failed) return retval;

			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("continueStatement", 27);
			LeaveRule("continueStatement", 27);
			Leave_continueStatement();
			if (state.backtracking > 0) { Memoize(input, 27, continueStatement_StartIndex); }
		}
		DebugLocation(207, 4);
		} finally { DebugExitRule(GrammarFileName, "continueStatement"); }
		return retval;

	}
	// $ANTLR end "continueStatement"

	public class breakStatement_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_breakStatement();
	partial void Leave_breakStatement();

	// $ANTLR start "breakStatement"
	// JavaScript.g3:209:1: breakStatement : BREAK ( Identifier )? ( SkipSpace )* SEMI ;
	[GrammarRule("breakStatement")]
	private JavaScriptParser.breakStatement_return breakStatement()
	{
		Enter_breakStatement();
		EnterRule("breakStatement", 28);
		TraceIn("breakStatement", 28);
		JavaScriptParser.breakStatement_return retval = new JavaScriptParser.breakStatement_return();
		retval.Start = (CommonToken)input.LT(1);
		int breakStatement_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken BREAK145=null;
		CommonToken Identifier146=null;
		CommonToken SkipSpace147=null;
		CommonToken SEMI148=null;

		CommonTree BREAK145_tree=null;
		CommonTree Identifier146_tree=null;
		CommonTree SkipSpace147_tree=null;
		CommonTree SEMI148_tree=null;

		try { DebugEnterRule(GrammarFileName, "breakStatement");
		DebugLocation(209, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 28)) { return retval; }
			// JavaScript.g3:210:5: ( BREAK ( Identifier )? ( SkipSpace )* SEMI )
			DebugEnterAlt(1);
			// JavaScript.g3:210:7: BREAK ( Identifier )? ( SkipSpace )* SEMI
			{
			root_0 = (CommonTree)adaptor.Nil();

			DebugLocation(210, 12);
			BREAK145=(CommonToken)Match(input,BREAK,Follow._BREAK_in_breakStatement1702); if (state.failed) return retval;
			if ( state.backtracking == 0 ) {
			BREAK145_tree = (CommonTree)adaptor.Create(BREAK145);
			root_0 = (CommonTree)adaptor.BecomeRoot(BREAK145_tree, root_0);
			}
			DebugLocation(210, 14);
			// JavaScript.g3:210:14: ( Identifier )?
			int alt82=2;
			try { DebugEnterSubRule(82);
			try { DebugEnterDecision(82, decisionCanBacktrack[82]);
			int LA82_0 = input.LA(1);

			if ((LA82_0==Identifier))
			{
				alt82=1;
			}
			} finally { DebugExitDecision(82); }
			switch (alt82)
			{
			case 1:
				DebugEnterAlt(1);
				// JavaScript.g3:210:14: Identifier
				{
				DebugLocation(210, 14);
				Identifier146=(CommonToken)Match(input,Identifier,Follow._Identifier_in_breakStatement1705); if (state.failed) return retval;
				if ( state.backtracking==0 ) {
				Identifier146_tree = (CommonTree)adaptor.Create(Identifier146);
				adaptor.AddChild(root_0, Identifier146_tree);
				}

				}
				break;

			}
			} finally { DebugExitSubRule(82); }

			DebugLocation(210, 35);
			// JavaScript.g3:210:35: ( SkipSpace )*
			try { DebugEnterSubRule(83);
			while (true)
			{
				int alt83=2;
				try { DebugEnterDecision(83, decisionCanBacktrack[83]);
				int LA83_0 = input.LA(1);

				if ((LA83_0==SkipSpace))
				{
					alt83=1;
				}


				} finally { DebugExitDecision(83); }
				switch ( alt83 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:210:35: SkipSpace
					{
					DebugLocation(210, 35);
					SkipSpace147=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_breakStatement1708); if (state.failed) return retval;

					}
					break;

				default:
					goto loop83;
				}
			}

			loop83:
				;

			} finally { DebugExitSubRule(83); }

			DebugLocation(210, 42);
			SEMI148=(CommonToken)Match(input,SEMI,Follow._SEMI_in_breakStatement1712); if (state.failed) return retval;

			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("breakStatement", 28);
			LeaveRule("breakStatement", 28);
			Leave_breakStatement();
			if (state.backtracking > 0) { Memoize(input, 28, breakStatement_StartIndex); }
		}
		DebugLocation(211, 4);
		} finally { DebugExitRule(GrammarFileName, "breakStatement"); }
		return retval;

	}
	// $ANTLR end "breakStatement"

	public class returnStatement_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_returnStatement();
	partial void Leave_returnStatement();

	// $ANTLR start "returnStatement"
	// JavaScript.g3:213:1: returnStatement : ( RETURN ( SkipSpace )* exp= expression ( SkipSpace )* SEMI -> ^( RETURN_STATEMENT $exp) | RETURN ( SkipSpace )* SEMI -> ^( RETURN_STATEMENT ) );
	[GrammarRule("returnStatement")]
	private JavaScriptParser.returnStatement_return returnStatement()
	{
		Enter_returnStatement();
		EnterRule("returnStatement", 29);
		TraceIn("returnStatement", 29);
		JavaScriptParser.returnStatement_return retval = new JavaScriptParser.returnStatement_return();
		retval.Start = (CommonToken)input.LT(1);
		int returnStatement_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken RETURN149=null;
		CommonToken SkipSpace150=null;
		CommonToken SkipSpace151=null;
		CommonToken SEMI152=null;
		CommonToken RETURN153=null;
		CommonToken SkipSpace154=null;
		CommonToken SEMI155=null;
		JavaScriptParser.expression_return exp = default(JavaScriptParser.expression_return);

		CommonTree RETURN149_tree=null;
		CommonTree SkipSpace150_tree=null;
		CommonTree SkipSpace151_tree=null;
		CommonTree SEMI152_tree=null;
		CommonTree RETURN153_tree=null;
		CommonTree SkipSpace154_tree=null;
		CommonTree SEMI155_tree=null;
		RewriteRuleITokenStream stream_RETURN=new RewriteRuleITokenStream(adaptor,"token RETURN");
		RewriteRuleITokenStream stream_SkipSpace=new RewriteRuleITokenStream(adaptor,"token SkipSpace");
		RewriteRuleITokenStream stream_SEMI=new RewriteRuleITokenStream(adaptor,"token SEMI");
		RewriteRuleSubtreeStream stream_expression=new RewriteRuleSubtreeStream(adaptor,"rule expression");
		try { DebugEnterRule(GrammarFileName, "returnStatement");
		DebugLocation(213, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 29)) { return retval; }
			// JavaScript.g3:214:5: ( RETURN ( SkipSpace )* exp= expression ( SkipSpace )* SEMI -> ^( RETURN_STATEMENT $exp) | RETURN ( SkipSpace )* SEMI -> ^( RETURN_STATEMENT ) )
			int alt87=2;
			try { DebugEnterDecision(87, decisionCanBacktrack[87]);
			try
			{
				alt87 = dfa87.Predict(input);
			}
			catch (NoViableAltException nvae)
			{
				DebugRecognitionException(nvae);
				throw;
			}
			} finally { DebugExitDecision(87); }
			switch (alt87)
			{
			case 1:
				DebugEnterAlt(1);
				// JavaScript.g3:214:7: RETURN ( SkipSpace )* exp= expression ( SkipSpace )* SEMI
				{
				DebugLocation(214, 7);
				RETURN149=(CommonToken)Match(input,RETURN,Follow._RETURN_in_returnStatement1730); if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_RETURN.Add(RETURN149);

				DebugLocation(214, 14);
				// JavaScript.g3:214:14: ( SkipSpace )*
				try { DebugEnterSubRule(84);
				while (true)
				{
					int alt84=2;
					try { DebugEnterDecision(84, decisionCanBacktrack[84]);
					int LA84_0 = input.LA(1);

					if ((LA84_0==SkipSpace))
					{
						alt84=1;
					}


					} finally { DebugExitDecision(84); }
					switch ( alt84 )
					{
					case 1:
						DebugEnterAlt(1);
						// JavaScript.g3:214:14: SkipSpace
						{
						DebugLocation(214, 14);
						SkipSpace150=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_returnStatement1732); if (state.failed) return retval;
						if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace150);


						}
						break;

					default:
						goto loop84;
					}
				}

				loop84:
					;

				} finally { DebugExitSubRule(84); }

				DebugLocation(214, 28);
				PushFollow(Follow._expression_in_returnStatement1737);
				exp=expression();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_expression.Add(exp.Tree);
				DebugLocation(214, 40);
				// JavaScript.g3:214:40: ( SkipSpace )*
				try { DebugEnterSubRule(85);
				while (true)
				{
					int alt85=2;
					try { DebugEnterDecision(85, decisionCanBacktrack[85]);
					int LA85_0 = input.LA(1);

					if ((LA85_0==SkipSpace))
					{
						alt85=1;
					}


					} finally { DebugExitDecision(85); }
					switch ( alt85 )
					{
					case 1:
						DebugEnterAlt(1);
						// JavaScript.g3:214:40: SkipSpace
						{
						DebugLocation(214, 40);
						SkipSpace151=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_returnStatement1739); if (state.failed) return retval;
						if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace151);


						}
						break;

					default:
						goto loop85;
					}
				}

				loop85:
					;

				} finally { DebugExitSubRule(85); }

				DebugLocation(214, 51);
				SEMI152=(CommonToken)Match(input,SEMI,Follow._SEMI_in_returnStatement1742); if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_SEMI.Add(SEMI152);



				{
				// AST REWRITE
				// elements: exp
				// token labels: 
				// rule labels: exp, retval
				// token list labels: 
				// rule list labels: 
				// wildcard labels: 
				if ( state.backtracking == 0 ) {
				retval.Tree = root_0;
				RewriteRuleSubtreeStream stream_exp=new RewriteRuleSubtreeStream(adaptor,"rule exp",exp!=null?exp.Tree:null);
				RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

				root_0 = (CommonTree)adaptor.Nil();
				// 215:9: -> ^( RETURN_STATEMENT $exp)
				{
					DebugLocation(215, 12);
					// JavaScript.g3:215:12: ^( RETURN_STATEMENT $exp)
					{
					CommonTree root_1 = (CommonTree)adaptor.Nil();
					DebugLocation(215, 14);
					root_1 = (CommonTree)adaptor.BecomeRoot((CommonTree)adaptor.Create(RETURN_STATEMENT, "RETURN_STATEMENT"), root_1);

					DebugLocation(215, 32);
					adaptor.AddChild(root_1, stream_exp.NextTree());

					adaptor.AddChild(root_0, root_1);
					}

				}

				retval.Tree = root_0;
				}
				}

				}
				break;
			case 2:
				DebugEnterAlt(2);
				// JavaScript.g3:216:7: RETURN ( SkipSpace )* SEMI
				{
				DebugLocation(216, 7);
				RETURN153=(CommonToken)Match(input,RETURN,Follow._RETURN_in_returnStatement1767); if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_RETURN.Add(RETURN153);

				DebugLocation(216, 14);
				// JavaScript.g3:216:14: ( SkipSpace )*
				try { DebugEnterSubRule(86);
				while (true)
				{
					int alt86=2;
					try { DebugEnterDecision(86, decisionCanBacktrack[86]);
					int LA86_0 = input.LA(1);

					if ((LA86_0==SkipSpace))
					{
						alt86=1;
					}


					} finally { DebugExitDecision(86); }
					switch ( alt86 )
					{
					case 1:
						DebugEnterAlt(1);
						// JavaScript.g3:216:14: SkipSpace
						{
						DebugLocation(216, 14);
						SkipSpace154=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_returnStatement1769); if (state.failed) return retval;
						if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace154);


						}
						break;

					default:
						goto loop86;
					}
				}

				loop86:
					;

				} finally { DebugExitSubRule(86); }

				DebugLocation(216, 25);
				SEMI155=(CommonToken)Match(input,SEMI,Follow._SEMI_in_returnStatement1772); if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_SEMI.Add(SEMI155);



				{
				// AST REWRITE
				// elements: 
				// token labels: 
				// rule labels: retval
				// token list labels: 
				// rule list labels: 
				// wildcard labels: 
				if ( state.backtracking == 0 ) {
				retval.Tree = root_0;
				RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

				root_0 = (CommonTree)adaptor.Nil();
				// 217:9: -> ^( RETURN_STATEMENT )
				{
					DebugLocation(217, 12);
					// JavaScript.g3:217:12: ^( RETURN_STATEMENT )
					{
					CommonTree root_1 = (CommonTree)adaptor.Nil();
					DebugLocation(217, 14);
					root_1 = (CommonTree)adaptor.BecomeRoot((CommonTree)adaptor.Create(RETURN_STATEMENT, "RETURN_STATEMENT"), root_1);

					adaptor.AddChild(root_0, root_1);
					}

				}

				retval.Tree = root_0;
				}
				}

				}
				break;

			}
			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("returnStatement", 29);
			LeaveRule("returnStatement", 29);
			Leave_returnStatement();
			if (state.backtracking > 0) { Memoize(input, 29, returnStatement_StartIndex); }
		}
		DebugLocation(218, 4);
		} finally { DebugExitRule(GrammarFileName, "returnStatement"); }
		return retval;

	}
	// $ANTLR end "returnStatement"

	public class withStatement_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_withStatement();
	partial void Leave_withStatement();

	// $ANTLR start "withStatement"
	// JavaScript.g3:220:1: withStatement : 'with' ( SkipSpace )* '(' ( SkipSpace )* expression ( SkipSpace )* ')' ( SkipSpace )* statement ;
	[GrammarRule("withStatement")]
	private JavaScriptParser.withStatement_return withStatement()
	{
		Enter_withStatement();
		EnterRule("withStatement", 30);
		TraceIn("withStatement", 30);
		JavaScriptParser.withStatement_return retval = new JavaScriptParser.withStatement_return();
		retval.Start = (CommonToken)input.LT(1);
		int withStatement_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken string_literal156=null;
		CommonToken SkipSpace157=null;
		CommonToken char_literal158=null;
		CommonToken SkipSpace159=null;
		CommonToken SkipSpace161=null;
		CommonToken char_literal162=null;
		CommonToken SkipSpace163=null;
		JavaScriptParser.expression_return expression160 = default(JavaScriptParser.expression_return);
		JavaScriptParser.statement_return statement164 = default(JavaScriptParser.statement_return);

		CommonTree string_literal156_tree=null;
		CommonTree SkipSpace157_tree=null;
		CommonTree char_literal158_tree=null;
		CommonTree SkipSpace159_tree=null;
		CommonTree SkipSpace161_tree=null;
		CommonTree char_literal162_tree=null;
		CommonTree SkipSpace163_tree=null;

		try { DebugEnterRule(GrammarFileName, "withStatement");
		DebugLocation(220, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 30)) { return retval; }
			// JavaScript.g3:221:5: ( 'with' ( SkipSpace )* '(' ( SkipSpace )* expression ( SkipSpace )* ')' ( SkipSpace )* statement )
			DebugEnterAlt(1);
			// JavaScript.g3:221:7: 'with' ( SkipSpace )* '(' ( SkipSpace )* expression ( SkipSpace )* ')' ( SkipSpace )* statement
			{
			root_0 = (CommonTree)adaptor.Nil();

			DebugLocation(221, 7);
			string_literal156=(CommonToken)Match(input,152,Follow._152_in_withStatement1803); if (state.failed) return retval;
			if ( state.backtracking==0 ) {
			string_literal156_tree = (CommonTree)adaptor.Create(string_literal156);
			adaptor.AddChild(root_0, string_literal156_tree);
			}
			DebugLocation(221, 23);
			// JavaScript.g3:221:23: ( SkipSpace )*
			try { DebugEnterSubRule(88);
			while (true)
			{
				int alt88=2;
				try { DebugEnterDecision(88, decisionCanBacktrack[88]);
				int LA88_0 = input.LA(1);

				if ((LA88_0==SkipSpace))
				{
					alt88=1;
				}


				} finally { DebugExitDecision(88); }
				switch ( alt88 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:221:23: SkipSpace
					{
					DebugLocation(221, 23);
					SkipSpace157=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_withStatement1805); if (state.failed) return retval;

					}
					break;

				default:
					goto loop88;
				}
			}

			loop88:
				;

			} finally { DebugExitSubRule(88); }

			DebugLocation(221, 26);
			char_literal158=(CommonToken)Match(input,136,Follow._136_in_withStatement1809); if (state.failed) return retval;
			if ( state.backtracking==0 ) {
			char_literal158_tree = (CommonTree)adaptor.Create(char_literal158);
			adaptor.AddChild(root_0, char_literal158_tree);
			}
			DebugLocation(221, 39);
			// JavaScript.g3:221:39: ( SkipSpace )*
			try { DebugEnterSubRule(89);
			while (true)
			{
				int alt89=2;
				try { DebugEnterDecision(89, decisionCanBacktrack[89]);
				int LA89_0 = input.LA(1);

				if ((LA89_0==SkipSpace))
				{
					alt89=1;
				}


				} finally { DebugExitDecision(89); }
				switch ( alt89 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:221:39: SkipSpace
					{
					DebugLocation(221, 39);
					SkipSpace159=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_withStatement1811); if (state.failed) return retval;

					}
					break;

				default:
					goto loop89;
				}
			}

			loop89:
				;

			} finally { DebugExitSubRule(89); }

			DebugLocation(221, 42);
			PushFollow(Follow._expression_in_withStatement1815);
			expression160=expression();
			PopFollow();
			if (state.failed) return retval;
			if ( state.backtracking == 0 ) adaptor.AddChild(root_0, expression160.Tree);
			DebugLocation(221, 62);
			// JavaScript.g3:221:62: ( SkipSpace )*
			try { DebugEnterSubRule(90);
			while (true)
			{
				int alt90=2;
				try { DebugEnterDecision(90, decisionCanBacktrack[90]);
				int LA90_0 = input.LA(1);

				if ((LA90_0==SkipSpace))
				{
					alt90=1;
				}


				} finally { DebugExitDecision(90); }
				switch ( alt90 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:221:62: SkipSpace
					{
					DebugLocation(221, 62);
					SkipSpace161=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_withStatement1817); if (state.failed) return retval;

					}
					break;

				default:
					goto loop90;
				}
			}

			loop90:
				;

			} finally { DebugExitSubRule(90); }

			DebugLocation(221, 65);
			char_literal162=(CommonToken)Match(input,137,Follow._137_in_withStatement1821); if (state.failed) return retval;
			if ( state.backtracking==0 ) {
			char_literal162_tree = (CommonTree)adaptor.Create(char_literal162);
			adaptor.AddChild(root_0, char_literal162_tree);
			}
			DebugLocation(221, 78);
			// JavaScript.g3:221:78: ( SkipSpace )*
			try { DebugEnterSubRule(91);
			while (true)
			{
				int alt91=2;
				try { DebugEnterDecision(91, decisionCanBacktrack[91]);
				int LA91_0 = input.LA(1);

				if ((LA91_0==SkipSpace))
				{
					alt91=1;
				}


				} finally { DebugExitDecision(91); }
				switch ( alt91 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:221:78: SkipSpace
					{
					DebugLocation(221, 78);
					SkipSpace163=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_withStatement1823); if (state.failed) return retval;

					}
					break;

				default:
					goto loop91;
				}
			}

			loop91:
				;

			} finally { DebugExitSubRule(91); }

			DebugLocation(221, 81);
			PushFollow(Follow._statement_in_withStatement1827);
			statement164=statement();
			PopFollow();
			if (state.failed) return retval;
			if ( state.backtracking == 0 ) adaptor.AddChild(root_0, statement164.Tree);

			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("withStatement", 30);
			LeaveRule("withStatement", 30);
			Leave_withStatement();
			if (state.backtracking > 0) { Memoize(input, 30, withStatement_StartIndex); }
		}
		DebugLocation(222, 4);
		} finally { DebugExitRule(GrammarFileName, "withStatement"); }
		return retval;

	}
	// $ANTLR end "withStatement"

	public class labelledStatement_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_labelledStatement();
	partial void Leave_labelledStatement();

	// $ANTLR start "labelledStatement"
	// JavaScript.g3:224:1: labelledStatement : Identifier ( SkipSpace )* ':' ( SkipSpace )* statement ;
	[GrammarRule("labelledStatement")]
	private JavaScriptParser.labelledStatement_return labelledStatement()
	{
		Enter_labelledStatement();
		EnterRule("labelledStatement", 31);
		TraceIn("labelledStatement", 31);
		JavaScriptParser.labelledStatement_return retval = new JavaScriptParser.labelledStatement_return();
		retval.Start = (CommonToken)input.LT(1);
		int labelledStatement_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken Identifier165=null;
		CommonToken SkipSpace166=null;
		CommonToken char_literal167=null;
		CommonToken SkipSpace168=null;
		JavaScriptParser.statement_return statement169 = default(JavaScriptParser.statement_return);

		CommonTree Identifier165_tree=null;
		CommonTree SkipSpace166_tree=null;
		CommonTree char_literal167_tree=null;
		CommonTree SkipSpace168_tree=null;

		try { DebugEnterRule(GrammarFileName, "labelledStatement");
		DebugLocation(224, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 31)) { return retval; }
			// JavaScript.g3:225:5: ( Identifier ( SkipSpace )* ':' ( SkipSpace )* statement )
			DebugEnterAlt(1);
			// JavaScript.g3:225:7: Identifier ( SkipSpace )* ':' ( SkipSpace )* statement
			{
			root_0 = (CommonTree)adaptor.Nil();

			DebugLocation(225, 7);
			Identifier165=(CommonToken)Match(input,Identifier,Follow._Identifier_in_labelledStatement1844); if (state.failed) return retval;
			if ( state.backtracking==0 ) {
			Identifier165_tree = (CommonTree)adaptor.Create(Identifier165);
			adaptor.AddChild(root_0, Identifier165_tree);
			}
			DebugLocation(225, 27);
			// JavaScript.g3:225:27: ( SkipSpace )*
			try { DebugEnterSubRule(92);
			while (true)
			{
				int alt92=2;
				try { DebugEnterDecision(92, decisionCanBacktrack[92]);
				int LA92_0 = input.LA(1);

				if ((LA92_0==SkipSpace))
				{
					alt92=1;
				}


				} finally { DebugExitDecision(92); }
				switch ( alt92 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:225:27: SkipSpace
					{
					DebugLocation(225, 27);
					SkipSpace166=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_labelledStatement1846); if (state.failed) return retval;

					}
					break;

				default:
					goto loop92;
				}
			}

			loop92:
				;

			} finally { DebugExitSubRule(92); }

			DebugLocation(225, 30);
			char_literal167=(CommonToken)Match(input,139,Follow._139_in_labelledStatement1850); if (state.failed) return retval;
			if ( state.backtracking==0 ) {
			char_literal167_tree = (CommonTree)adaptor.Create(char_literal167);
			adaptor.AddChild(root_0, char_literal167_tree);
			}
			DebugLocation(225, 43);
			// JavaScript.g3:225:43: ( SkipSpace )*
			try { DebugEnterSubRule(93);
			while (true)
			{
				int alt93=2;
				try { DebugEnterDecision(93, decisionCanBacktrack[93]);
				int LA93_0 = input.LA(1);

				if ((LA93_0==SkipSpace))
				{
					alt93=1;
				}


				} finally { DebugExitDecision(93); }
				switch ( alt93 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:225:43: SkipSpace
					{
					DebugLocation(225, 43);
					SkipSpace168=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_labelledStatement1852); if (state.failed) return retval;

					}
					break;

				default:
					goto loop93;
				}
			}

			loop93:
				;

			} finally { DebugExitSubRule(93); }

			DebugLocation(225, 46);
			PushFollow(Follow._statement_in_labelledStatement1856);
			statement169=statement();
			PopFollow();
			if (state.failed) return retval;
			if ( state.backtracking == 0 ) adaptor.AddChild(root_0, statement169.Tree);

			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("labelledStatement", 31);
			LeaveRule("labelledStatement", 31);
			Leave_labelledStatement();
			if (state.backtracking > 0) { Memoize(input, 31, labelledStatement_StartIndex); }
		}
		DebugLocation(226, 4);
		} finally { DebugExitRule(GrammarFileName, "labelledStatement"); }
		return retval;

	}
	// $ANTLR end "labelledStatement"

	public class switchStatement_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_switchStatement();
	partial void Leave_switchStatement();

	// $ANTLR start "switchStatement"
	// JavaScript.g3:228:1: switchStatement : 'switch' ( SkipSpace )* '(' ( SkipSpace )* expression ( SkipSpace )* ')' ( SkipSpace )* caseBlock ;
	[GrammarRule("switchStatement")]
	private JavaScriptParser.switchStatement_return switchStatement()
	{
		Enter_switchStatement();
		EnterRule("switchStatement", 32);
		TraceIn("switchStatement", 32);
		JavaScriptParser.switchStatement_return retval = new JavaScriptParser.switchStatement_return();
		retval.Start = (CommonToken)input.LT(1);
		int switchStatement_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken string_literal170=null;
		CommonToken SkipSpace171=null;
		CommonToken char_literal172=null;
		CommonToken SkipSpace173=null;
		CommonToken SkipSpace175=null;
		CommonToken char_literal176=null;
		CommonToken SkipSpace177=null;
		JavaScriptParser.expression_return expression174 = default(JavaScriptParser.expression_return);
		JavaScriptParser.caseBlock_return caseBlock178 = default(JavaScriptParser.caseBlock_return);

		CommonTree string_literal170_tree=null;
		CommonTree SkipSpace171_tree=null;
		CommonTree char_literal172_tree=null;
		CommonTree SkipSpace173_tree=null;
		CommonTree SkipSpace175_tree=null;
		CommonTree char_literal176_tree=null;
		CommonTree SkipSpace177_tree=null;

		try { DebugEnterRule(GrammarFileName, "switchStatement");
		DebugLocation(228, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 32)) { return retval; }
			// JavaScript.g3:229:5: ( 'switch' ( SkipSpace )* '(' ( SkipSpace )* expression ( SkipSpace )* ')' ( SkipSpace )* caseBlock )
			DebugEnterAlt(1);
			// JavaScript.g3:229:7: 'switch' ( SkipSpace )* '(' ( SkipSpace )* expression ( SkipSpace )* ')' ( SkipSpace )* caseBlock
			{
			root_0 = (CommonTree)adaptor.Nil();

			DebugLocation(229, 7);
			string_literal170=(CommonToken)Match(input,150,Follow._150_in_switchStatement1873); if (state.failed) return retval;
			if ( state.backtracking==0 ) {
			string_literal170_tree = (CommonTree)adaptor.Create(string_literal170);
			adaptor.AddChild(root_0, string_literal170_tree);
			}
			DebugLocation(229, 25);
			// JavaScript.g3:229:25: ( SkipSpace )*
			try { DebugEnterSubRule(94);
			while (true)
			{
				int alt94=2;
				try { DebugEnterDecision(94, decisionCanBacktrack[94]);
				int LA94_0 = input.LA(1);

				if ((LA94_0==SkipSpace))
				{
					alt94=1;
				}


				} finally { DebugExitDecision(94); }
				switch ( alt94 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:229:25: SkipSpace
					{
					DebugLocation(229, 25);
					SkipSpace171=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_switchStatement1875); if (state.failed) return retval;

					}
					break;

				default:
					goto loop94;
				}
			}

			loop94:
				;

			} finally { DebugExitSubRule(94); }

			DebugLocation(229, 28);
			char_literal172=(CommonToken)Match(input,136,Follow._136_in_switchStatement1879); if (state.failed) return retval;
			if ( state.backtracking==0 ) {
			char_literal172_tree = (CommonTree)adaptor.Create(char_literal172);
			adaptor.AddChild(root_0, char_literal172_tree);
			}
			DebugLocation(229, 41);
			// JavaScript.g3:229:41: ( SkipSpace )*
			try { DebugEnterSubRule(95);
			while (true)
			{
				int alt95=2;
				try { DebugEnterDecision(95, decisionCanBacktrack[95]);
				int LA95_0 = input.LA(1);

				if ((LA95_0==SkipSpace))
				{
					alt95=1;
				}


				} finally { DebugExitDecision(95); }
				switch ( alt95 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:229:41: SkipSpace
					{
					DebugLocation(229, 41);
					SkipSpace173=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_switchStatement1881); if (state.failed) return retval;

					}
					break;

				default:
					goto loop95;
				}
			}

			loop95:
				;

			} finally { DebugExitSubRule(95); }

			DebugLocation(229, 44);
			PushFollow(Follow._expression_in_switchStatement1885);
			expression174=expression();
			PopFollow();
			if (state.failed) return retval;
			if ( state.backtracking == 0 ) adaptor.AddChild(root_0, expression174.Tree);
			DebugLocation(229, 64);
			// JavaScript.g3:229:64: ( SkipSpace )*
			try { DebugEnterSubRule(96);
			while (true)
			{
				int alt96=2;
				try { DebugEnterDecision(96, decisionCanBacktrack[96]);
				int LA96_0 = input.LA(1);

				if ((LA96_0==SkipSpace))
				{
					alt96=1;
				}


				} finally { DebugExitDecision(96); }
				switch ( alt96 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:229:64: SkipSpace
					{
					DebugLocation(229, 64);
					SkipSpace175=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_switchStatement1887); if (state.failed) return retval;

					}
					break;

				default:
					goto loop96;
				}
			}

			loop96:
				;

			} finally { DebugExitSubRule(96); }

			DebugLocation(229, 67);
			char_literal176=(CommonToken)Match(input,137,Follow._137_in_switchStatement1891); if (state.failed) return retval;
			if ( state.backtracking==0 ) {
			char_literal176_tree = (CommonTree)adaptor.Create(char_literal176);
			adaptor.AddChild(root_0, char_literal176_tree);
			}
			DebugLocation(229, 80);
			// JavaScript.g3:229:80: ( SkipSpace )*
			try { DebugEnterSubRule(97);
			while (true)
			{
				int alt97=2;
				try { DebugEnterDecision(97, decisionCanBacktrack[97]);
				int LA97_0 = input.LA(1);

				if ((LA97_0==SkipSpace))
				{
					alt97=1;
				}


				} finally { DebugExitDecision(97); }
				switch ( alt97 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:229:80: SkipSpace
					{
					DebugLocation(229, 80);
					SkipSpace177=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_switchStatement1893); if (state.failed) return retval;

					}
					break;

				default:
					goto loop97;
				}
			}

			loop97:
				;

			} finally { DebugExitSubRule(97); }

			DebugLocation(229, 83);
			PushFollow(Follow._caseBlock_in_switchStatement1897);
			caseBlock178=caseBlock();
			PopFollow();
			if (state.failed) return retval;
			if ( state.backtracking == 0 ) adaptor.AddChild(root_0, caseBlock178.Tree);

			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("switchStatement", 32);
			LeaveRule("switchStatement", 32);
			Leave_switchStatement();
			if (state.backtracking > 0) { Memoize(input, 32, switchStatement_StartIndex); }
		}
		DebugLocation(230, 4);
		} finally { DebugExitRule(GrammarFileName, "switchStatement"); }
		return retval;

	}
	// $ANTLR end "switchStatement"

	public class caseBlock_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_caseBlock();
	partial void Leave_caseBlock();

	// $ANTLR start "caseBlock"
	// JavaScript.g3:232:1: caseBlock : '{' ( ( SkipSpace )* caseClause )* ( ( SkipSpace )* defaultClause ( ( SkipSpace )* caseClause )* )? ( SkipSpace )* '}' ;
	[GrammarRule("caseBlock")]
	private JavaScriptParser.caseBlock_return caseBlock()
	{
		Enter_caseBlock();
		EnterRule("caseBlock", 33);
		TraceIn("caseBlock", 33);
		JavaScriptParser.caseBlock_return retval = new JavaScriptParser.caseBlock_return();
		retval.Start = (CommonToken)input.LT(1);
		int caseBlock_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken char_literal179=null;
		CommonToken SkipSpace180=null;
		CommonToken SkipSpace182=null;
		CommonToken SkipSpace184=null;
		CommonToken SkipSpace186=null;
		CommonToken char_literal187=null;
		JavaScriptParser.caseClause_return caseClause181 = default(JavaScriptParser.caseClause_return);
		JavaScriptParser.defaultClause_return defaultClause183 = default(JavaScriptParser.defaultClause_return);
		JavaScriptParser.caseClause_return caseClause185 = default(JavaScriptParser.caseClause_return);

		CommonTree char_literal179_tree=null;
		CommonTree SkipSpace180_tree=null;
		CommonTree SkipSpace182_tree=null;
		CommonTree SkipSpace184_tree=null;
		CommonTree SkipSpace186_tree=null;
		CommonTree char_literal187_tree=null;

		try { DebugEnterRule(GrammarFileName, "caseBlock");
		DebugLocation(232, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 33)) { return retval; }
			// JavaScript.g3:233:5: ( '{' ( ( SkipSpace )* caseClause )* ( ( SkipSpace )* defaultClause ( ( SkipSpace )* caseClause )* )? ( SkipSpace )* '}' )
			DebugEnterAlt(1);
			// JavaScript.g3:233:7: '{' ( ( SkipSpace )* caseClause )* ( ( SkipSpace )* defaultClause ( ( SkipSpace )* caseClause )* )? ( SkipSpace )* '}'
			{
			root_0 = (CommonTree)adaptor.Nil();

			DebugLocation(233, 7);
			char_literal179=(CommonToken)Match(input,153,Follow._153_in_caseBlock1914); if (state.failed) return retval;
			if ( state.backtracking==0 ) {
			char_literal179_tree = (CommonTree)adaptor.Create(char_literal179);
			adaptor.AddChild(root_0, char_literal179_tree);
			}
			DebugLocation(233, 11);
			// JavaScript.g3:233:11: ( ( SkipSpace )* caseClause )*
			try { DebugEnterSubRule(99);
			while (true)
			{
				int alt99=2;
				try { DebugEnterDecision(99, decisionCanBacktrack[99]);
				try
				{
					alt99 = dfa99.Predict(input);
				}
				catch (NoViableAltException nvae)
				{
					DebugRecognitionException(nvae);
					throw;
				}
				} finally { DebugExitDecision(99); }
				switch ( alt99 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:233:12: ( SkipSpace )* caseClause
					{
					DebugLocation(233, 21);
					// JavaScript.g3:233:21: ( SkipSpace )*
					try { DebugEnterSubRule(98);
					while (true)
					{
						int alt98=2;
						try { DebugEnterDecision(98, decisionCanBacktrack[98]);
						int LA98_0 = input.LA(1);

						if ((LA98_0==SkipSpace))
						{
							alt98=1;
						}


						} finally { DebugExitDecision(98); }
						switch ( alt98 )
						{
						case 1:
							DebugEnterAlt(1);
							// JavaScript.g3:233:21: SkipSpace
							{
							DebugLocation(233, 21);
							SkipSpace180=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_caseBlock1917); if (state.failed) return retval;

							}
							break;

						default:
							goto loop98;
						}
					}

					loop98:
						;

					} finally { DebugExitSubRule(98); }

					DebugLocation(233, 24);
					PushFollow(Follow._caseClause_in_caseBlock1921);
					caseClause181=caseClause();
					PopFollow();
					if (state.failed) return retval;
					if ( state.backtracking == 0 ) adaptor.AddChild(root_0, caseClause181.Tree);

					}
					break;

				default:
					goto loop99;
				}
			}

			loop99:
				;

			} finally { DebugExitSubRule(99); }

			DebugLocation(233, 37);
			// JavaScript.g3:233:37: ( ( SkipSpace )* defaultClause ( ( SkipSpace )* caseClause )* )?
			int alt103=2;
			try { DebugEnterSubRule(103);
			try { DebugEnterDecision(103, decisionCanBacktrack[103]);
			try
			{
				alt103 = dfa103.Predict(input);
			}
			catch (NoViableAltException nvae)
			{
				DebugRecognitionException(nvae);
				throw;
			}
			} finally { DebugExitDecision(103); }
			switch (alt103)
			{
			case 1:
				DebugEnterAlt(1);
				// JavaScript.g3:233:38: ( SkipSpace )* defaultClause ( ( SkipSpace )* caseClause )*
				{
				DebugLocation(233, 47);
				// JavaScript.g3:233:47: ( SkipSpace )*
				try { DebugEnterSubRule(100);
				while (true)
				{
					int alt100=2;
					try { DebugEnterDecision(100, decisionCanBacktrack[100]);
					int LA100_0 = input.LA(1);

					if ((LA100_0==SkipSpace))
					{
						alt100=1;
					}


					} finally { DebugExitDecision(100); }
					switch ( alt100 )
					{
					case 1:
						DebugEnterAlt(1);
						// JavaScript.g3:233:47: SkipSpace
						{
						DebugLocation(233, 47);
						SkipSpace182=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_caseBlock1926); if (state.failed) return retval;

						}
						break;

					default:
						goto loop100;
					}
				}

				loop100:
					;

				} finally { DebugExitSubRule(100); }

				DebugLocation(233, 50);
				PushFollow(Follow._defaultClause_in_caseBlock1930);
				defaultClause183=defaultClause();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) adaptor.AddChild(root_0, defaultClause183.Tree);
				DebugLocation(233, 64);
				// JavaScript.g3:233:64: ( ( SkipSpace )* caseClause )*
				try { DebugEnterSubRule(102);
				while (true)
				{
					int alt102=2;
					try { DebugEnterDecision(102, decisionCanBacktrack[102]);
					try
					{
						alt102 = dfa102.Predict(input);
					}
					catch (NoViableAltException nvae)
					{
						DebugRecognitionException(nvae);
						throw;
					}
					} finally { DebugExitDecision(102); }
					switch ( alt102 )
					{
					case 1:
						DebugEnterAlt(1);
						// JavaScript.g3:233:65: ( SkipSpace )* caseClause
						{
						DebugLocation(233, 74);
						// JavaScript.g3:233:74: ( SkipSpace )*
						try { DebugEnterSubRule(101);
						while (true)
						{
							int alt101=2;
							try { DebugEnterDecision(101, decisionCanBacktrack[101]);
							int LA101_0 = input.LA(1);

							if ((LA101_0==SkipSpace))
							{
								alt101=1;
							}


							} finally { DebugExitDecision(101); }
							switch ( alt101 )
							{
							case 1:
								DebugEnterAlt(1);
								// JavaScript.g3:233:74: SkipSpace
								{
								DebugLocation(233, 74);
								SkipSpace184=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_caseBlock1933); if (state.failed) return retval;

								}
								break;

							default:
								goto loop101;
							}
						}

						loop101:
							;

						} finally { DebugExitSubRule(101); }

						DebugLocation(233, 77);
						PushFollow(Follow._caseClause_in_caseBlock1937);
						caseClause185=caseClause();
						PopFollow();
						if (state.failed) return retval;
						if ( state.backtracking == 0 ) adaptor.AddChild(root_0, caseClause185.Tree);

						}
						break;

					default:
						goto loop102;
					}
				}

				loop102:
					;

				} finally { DebugExitSubRule(102); }


				}
				break;

			}
			} finally { DebugExitSubRule(103); }

			DebugLocation(233, 101);
			// JavaScript.g3:233:101: ( SkipSpace )*
			try { DebugEnterSubRule(104);
			while (true)
			{
				int alt104=2;
				try { DebugEnterDecision(104, decisionCanBacktrack[104]);
				int LA104_0 = input.LA(1);

				if ((LA104_0==SkipSpace))
				{
					alt104=1;
				}


				} finally { DebugExitDecision(104); }
				switch ( alt104 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:233:101: SkipSpace
					{
					DebugLocation(233, 101);
					SkipSpace186=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_caseBlock1943); if (state.failed) return retval;

					}
					break;

				default:
					goto loop104;
				}
			}

			loop104:
				;

			} finally { DebugExitSubRule(104); }

			DebugLocation(233, 104);
			char_literal187=(CommonToken)Match(input,154,Follow._154_in_caseBlock1947); if (state.failed) return retval;
			if ( state.backtracking==0 ) {
			char_literal187_tree = (CommonTree)adaptor.Create(char_literal187);
			adaptor.AddChild(root_0, char_literal187_tree);
			}

			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("caseBlock", 33);
			LeaveRule("caseBlock", 33);
			Leave_caseBlock();
			if (state.backtracking > 0) { Memoize(input, 33, caseBlock_StartIndex); }
		}
		DebugLocation(234, 4);
		} finally { DebugExitRule(GrammarFileName, "caseBlock"); }
		return retval;

	}
	// $ANTLR end "caseBlock"

	public class caseClause_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_caseClause();
	partial void Leave_caseClause();

	// $ANTLR start "caseClause"
	// JavaScript.g3:236:1: caseClause : 'case' ( SkipSpace )* expression ( SkipSpace )* ':' ( SkipSpace )* ( statementList )? ;
	[GrammarRule("caseClause")]
	private JavaScriptParser.caseClause_return caseClause()
	{
		Enter_caseClause();
		EnterRule("caseClause", 34);
		TraceIn("caseClause", 34);
		JavaScriptParser.caseClause_return retval = new JavaScriptParser.caseClause_return();
		retval.Start = (CommonToken)input.LT(1);
		int caseClause_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken string_literal188=null;
		CommonToken SkipSpace189=null;
		CommonToken SkipSpace191=null;
		CommonToken char_literal192=null;
		CommonToken SkipSpace193=null;
		JavaScriptParser.expression_return expression190 = default(JavaScriptParser.expression_return);
		JavaScriptParser.statementList_return statementList194 = default(JavaScriptParser.statementList_return);

		CommonTree string_literal188_tree=null;
		CommonTree SkipSpace189_tree=null;
		CommonTree SkipSpace191_tree=null;
		CommonTree char_literal192_tree=null;
		CommonTree SkipSpace193_tree=null;

		try { DebugEnterRule(GrammarFileName, "caseClause");
		DebugLocation(236, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 34)) { return retval; }
			// JavaScript.g3:237:5: ( 'case' ( SkipSpace )* expression ( SkipSpace )* ':' ( SkipSpace )* ( statementList )? )
			DebugEnterAlt(1);
			// JavaScript.g3:237:7: 'case' ( SkipSpace )* expression ( SkipSpace )* ':' ( SkipSpace )* ( statementList )?
			{
			root_0 = (CommonTree)adaptor.Nil();

			DebugLocation(237, 7);
			string_literal188=(CommonToken)Match(input,143,Follow._143_in_caseClause1964); if (state.failed) return retval;
			if ( state.backtracking==0 ) {
			string_literal188_tree = (CommonTree)adaptor.Create(string_literal188);
			adaptor.AddChild(root_0, string_literal188_tree);
			}
			DebugLocation(237, 23);
			// JavaScript.g3:237:23: ( SkipSpace )*
			try { DebugEnterSubRule(105);
			while (true)
			{
				int alt105=2;
				try { DebugEnterDecision(105, decisionCanBacktrack[105]);
				int LA105_0 = input.LA(1);

				if ((LA105_0==SkipSpace))
				{
					alt105=1;
				}


				} finally { DebugExitDecision(105); }
				switch ( alt105 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:237:23: SkipSpace
					{
					DebugLocation(237, 23);
					SkipSpace189=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_caseClause1966); if (state.failed) return retval;

					}
					break;

				default:
					goto loop105;
				}
			}

			loop105:
				;

			} finally { DebugExitSubRule(105); }

			DebugLocation(237, 26);
			PushFollow(Follow._expression_in_caseClause1970);
			expression190=expression();
			PopFollow();
			if (state.failed) return retval;
			if ( state.backtracking == 0 ) adaptor.AddChild(root_0, expression190.Tree);
			DebugLocation(237, 46);
			// JavaScript.g3:237:46: ( SkipSpace )*
			try { DebugEnterSubRule(106);
			while (true)
			{
				int alt106=2;
				try { DebugEnterDecision(106, decisionCanBacktrack[106]);
				int LA106_0 = input.LA(1);

				if ((LA106_0==SkipSpace))
				{
					alt106=1;
				}


				} finally { DebugExitDecision(106); }
				switch ( alt106 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:237:46: SkipSpace
					{
					DebugLocation(237, 46);
					SkipSpace191=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_caseClause1972); if (state.failed) return retval;

					}
					break;

				default:
					goto loop106;
				}
			}

			loop106:
				;

			} finally { DebugExitSubRule(106); }

			DebugLocation(237, 49);
			char_literal192=(CommonToken)Match(input,139,Follow._139_in_caseClause1976); if (state.failed) return retval;
			if ( state.backtracking==0 ) {
			char_literal192_tree = (CommonTree)adaptor.Create(char_literal192);
			adaptor.AddChild(root_0, char_literal192_tree);
			}
			DebugLocation(237, 62);
			// JavaScript.g3:237:62: ( SkipSpace )*
			try { DebugEnterSubRule(107);
			while (true)
			{
				int alt107=2;
				try { DebugEnterDecision(107, decisionCanBacktrack[107]);
				int LA107_0 = input.LA(1);

				if ((LA107_0==SkipSpace))
				{
					int LA107_2 = input.LA(2);

					if ((EvaluatePredicate(synpred121_JavaScript_fragment)))
					{
						alt107=1;
					}


				}


				} finally { DebugExitDecision(107); }
				switch ( alt107 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:237:62: SkipSpace
					{
					DebugLocation(237, 62);
					SkipSpace193=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_caseClause1978); if (state.failed) return retval;

					}
					break;

				default:
					goto loop107;
				}
			}

			loop107:
				;

			} finally { DebugExitSubRule(107); }

			DebugLocation(237, 65);
			// JavaScript.g3:237:65: ( statementList )?
			int alt108=2;
			try { DebugEnterSubRule(108);
			try { DebugEnterDecision(108, decisionCanBacktrack[108]);
			int LA108_0 = input.LA(1);

			if ((LA108_0==BIT_NOT||(LA108_0>=BREAK && LA108_0<=BoolLiteral)||LA108_0==CONTINUE||LA108_0==DELETE||LA108_0==DOUBLE_NOT||LA108_0==FALSE||LA108_0==IMPORT_START||LA108_0==Identifier||LA108_0==MINUS||LA108_0==MINUS_INC||LA108_0==NEW||(LA108_0>=NOT && LA108_0<=NULL)||LA108_0==NumericLiteral||LA108_0==PLUS||LA108_0==PLUS_INC||LA108_0==RETURN||(LA108_0>=RegularExpressionLiteral && LA108_0<=SEMI)||(LA108_0>=StringLiteral && LA108_0<=THROW)||LA108_0==TRY||LA108_0==TYPE_OF||(LA108_0>=VAR && LA108_0<=VOID)||LA108_0==136||LA108_0==141||LA108_0==145||(LA108_0>=147 && LA108_0<=153)))
			{
				alt108=1;
			}
			} finally { DebugExitDecision(108); }
			switch (alt108)
			{
			case 1:
				DebugEnterAlt(1);
				// JavaScript.g3:237:65: statementList
				{
				DebugLocation(237, 65);
				PushFollow(Follow._statementList_in_caseClause1982);
				statementList194=statementList();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) adaptor.AddChild(root_0, statementList194.Tree);

				}
				break;

			}
			} finally { DebugExitSubRule(108); }


			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("caseClause", 34);
			LeaveRule("caseClause", 34);
			Leave_caseClause();
			if (state.backtracking > 0) { Memoize(input, 34, caseClause_StartIndex); }
		}
		DebugLocation(238, 4);
		} finally { DebugExitRule(GrammarFileName, "caseClause"); }
		return retval;

	}
	// $ANTLR end "caseClause"

	public class defaultClause_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_defaultClause();
	partial void Leave_defaultClause();

	// $ANTLR start "defaultClause"
	// JavaScript.g3:240:1: defaultClause : 'default' ( SkipSpace )* ':' ( SkipSpace )* ( statementList )? ;
	[GrammarRule("defaultClause")]
	private JavaScriptParser.defaultClause_return defaultClause()
	{
		Enter_defaultClause();
		EnterRule("defaultClause", 35);
		TraceIn("defaultClause", 35);
		JavaScriptParser.defaultClause_return retval = new JavaScriptParser.defaultClause_return();
		retval.Start = (CommonToken)input.LT(1);
		int defaultClause_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken string_literal195=null;
		CommonToken SkipSpace196=null;
		CommonToken char_literal197=null;
		CommonToken SkipSpace198=null;
		JavaScriptParser.statementList_return statementList199 = default(JavaScriptParser.statementList_return);

		CommonTree string_literal195_tree=null;
		CommonTree SkipSpace196_tree=null;
		CommonTree char_literal197_tree=null;
		CommonTree SkipSpace198_tree=null;

		try { DebugEnterRule(GrammarFileName, "defaultClause");
		DebugLocation(240, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 35)) { return retval; }
			// JavaScript.g3:241:5: ( 'default' ( SkipSpace )* ':' ( SkipSpace )* ( statementList )? )
			DebugEnterAlt(1);
			// JavaScript.g3:241:7: 'default' ( SkipSpace )* ':' ( SkipSpace )* ( statementList )?
			{
			root_0 = (CommonTree)adaptor.Nil();

			DebugLocation(241, 7);
			string_literal195=(CommonToken)Match(input,144,Follow._144_in_defaultClause2000); if (state.failed) return retval;
			if ( state.backtracking==0 ) {
			string_literal195_tree = (CommonTree)adaptor.Create(string_literal195);
			adaptor.AddChild(root_0, string_literal195_tree);
			}
			DebugLocation(241, 26);
			// JavaScript.g3:241:26: ( SkipSpace )*
			try { DebugEnterSubRule(109);
			while (true)
			{
				int alt109=2;
				try { DebugEnterDecision(109, decisionCanBacktrack[109]);
				int LA109_0 = input.LA(1);

				if ((LA109_0==SkipSpace))
				{
					alt109=1;
				}


				} finally { DebugExitDecision(109); }
				switch ( alt109 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:241:26: SkipSpace
					{
					DebugLocation(241, 26);
					SkipSpace196=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_defaultClause2002); if (state.failed) return retval;

					}
					break;

				default:
					goto loop109;
				}
			}

			loop109:
				;

			} finally { DebugExitSubRule(109); }

			DebugLocation(241, 29);
			char_literal197=(CommonToken)Match(input,139,Follow._139_in_defaultClause2006); if (state.failed) return retval;
			if ( state.backtracking==0 ) {
			char_literal197_tree = (CommonTree)adaptor.Create(char_literal197);
			adaptor.AddChild(root_0, char_literal197_tree);
			}
			DebugLocation(241, 42);
			// JavaScript.g3:241:42: ( SkipSpace )*
			try { DebugEnterSubRule(110);
			while (true)
			{
				int alt110=2;
				try { DebugEnterDecision(110, decisionCanBacktrack[110]);
				int LA110_0 = input.LA(1);

				if ((LA110_0==SkipSpace))
				{
					int LA110_2 = input.LA(2);

					if ((EvaluatePredicate(synpred124_JavaScript_fragment)))
					{
						alt110=1;
					}


				}


				} finally { DebugExitDecision(110); }
				switch ( alt110 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:241:42: SkipSpace
					{
					DebugLocation(241, 42);
					SkipSpace198=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_defaultClause2008); if (state.failed) return retval;

					}
					break;

				default:
					goto loop110;
				}
			}

			loop110:
				;

			} finally { DebugExitSubRule(110); }

			DebugLocation(241, 45);
			// JavaScript.g3:241:45: ( statementList )?
			int alt111=2;
			try { DebugEnterSubRule(111);
			try { DebugEnterDecision(111, decisionCanBacktrack[111]);
			int LA111_0 = input.LA(1);

			if ((LA111_0==BIT_NOT||(LA111_0>=BREAK && LA111_0<=BoolLiteral)||LA111_0==CONTINUE||LA111_0==DELETE||LA111_0==DOUBLE_NOT||LA111_0==FALSE||LA111_0==IMPORT_START||LA111_0==Identifier||LA111_0==MINUS||LA111_0==MINUS_INC||LA111_0==NEW||(LA111_0>=NOT && LA111_0<=NULL)||LA111_0==NumericLiteral||LA111_0==PLUS||LA111_0==PLUS_INC||LA111_0==RETURN||(LA111_0>=RegularExpressionLiteral && LA111_0<=SEMI)||(LA111_0>=StringLiteral && LA111_0<=THROW)||LA111_0==TRY||LA111_0==TYPE_OF||(LA111_0>=VAR && LA111_0<=VOID)||LA111_0==136||LA111_0==141||LA111_0==145||(LA111_0>=147 && LA111_0<=153)))
			{
				alt111=1;
			}
			} finally { DebugExitDecision(111); }
			switch (alt111)
			{
			case 1:
				DebugEnterAlt(1);
				// JavaScript.g3:241:45: statementList
				{
				DebugLocation(241, 45);
				PushFollow(Follow._statementList_in_defaultClause2012);
				statementList199=statementList();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) adaptor.AddChild(root_0, statementList199.Tree);

				}
				break;

			}
			} finally { DebugExitSubRule(111); }


			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("defaultClause", 35);
			LeaveRule("defaultClause", 35);
			Leave_defaultClause();
			if (state.backtracking > 0) { Memoize(input, 35, defaultClause_StartIndex); }
		}
		DebugLocation(242, 4);
		} finally { DebugExitRule(GrammarFileName, "defaultClause"); }
		return retval;

	}
	// $ANTLR end "defaultClause"

	public class throwStatement_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_throwStatement();
	partial void Leave_throwStatement();

	// $ANTLR start "throwStatement"
	// JavaScript.g3:244:1: throwStatement : THROW ( SkipSpace )* expression ( SkipSpace )* SEMI -> ^( THROW expression ) ;
	[GrammarRule("throwStatement")]
	private JavaScriptParser.throwStatement_return throwStatement()
	{
		Enter_throwStatement();
		EnterRule("throwStatement", 36);
		TraceIn("throwStatement", 36);
		JavaScriptParser.throwStatement_return retval = new JavaScriptParser.throwStatement_return();
		retval.Start = (CommonToken)input.LT(1);
		int throwStatement_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken THROW200=null;
		CommonToken SkipSpace201=null;
		CommonToken SkipSpace203=null;
		CommonToken SEMI204=null;
		JavaScriptParser.expression_return expression202 = default(JavaScriptParser.expression_return);

		CommonTree THROW200_tree=null;
		CommonTree SkipSpace201_tree=null;
		CommonTree SkipSpace203_tree=null;
		CommonTree SEMI204_tree=null;
		RewriteRuleITokenStream stream_THROW=new RewriteRuleITokenStream(adaptor,"token THROW");
		RewriteRuleITokenStream stream_SkipSpace=new RewriteRuleITokenStream(adaptor,"token SkipSpace");
		RewriteRuleITokenStream stream_SEMI=new RewriteRuleITokenStream(adaptor,"token SEMI");
		RewriteRuleSubtreeStream stream_expression=new RewriteRuleSubtreeStream(adaptor,"rule expression");
		try { DebugEnterRule(GrammarFileName, "throwStatement");
		DebugLocation(244, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 36)) { return retval; }
			// JavaScript.g3:245:5: ( THROW ( SkipSpace )* expression ( SkipSpace )* SEMI -> ^( THROW expression ) )
			DebugEnterAlt(1);
			// JavaScript.g3:245:7: THROW ( SkipSpace )* expression ( SkipSpace )* SEMI
			{
			DebugLocation(245, 7);
			THROW200=(CommonToken)Match(input,THROW,Follow._THROW_in_throwStatement2030); if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_THROW.Add(THROW200);

			DebugLocation(245, 13);
			// JavaScript.g3:245:13: ( SkipSpace )*
			try { DebugEnterSubRule(112);
			while (true)
			{
				int alt112=2;
				try { DebugEnterDecision(112, decisionCanBacktrack[112]);
				int LA112_0 = input.LA(1);

				if ((LA112_0==SkipSpace))
				{
					alt112=1;
				}


				} finally { DebugExitDecision(112); }
				switch ( alt112 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:245:13: SkipSpace
					{
					DebugLocation(245, 13);
					SkipSpace201=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_throwStatement2032); if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace201);


					}
					break;

				default:
					goto loop112;
				}
			}

			loop112:
				;

			} finally { DebugExitSubRule(112); }

			DebugLocation(245, 24);
			PushFollow(Follow._expression_in_throwStatement2035);
			expression202=expression();
			PopFollow();
			if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_expression.Add(expression202.Tree);
			DebugLocation(245, 35);
			// JavaScript.g3:245:35: ( SkipSpace )*
			try { DebugEnterSubRule(113);
			while (true)
			{
				int alt113=2;
				try { DebugEnterDecision(113, decisionCanBacktrack[113]);
				int LA113_0 = input.LA(1);

				if ((LA113_0==SkipSpace))
				{
					alt113=1;
				}


				} finally { DebugExitDecision(113); }
				switch ( alt113 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:245:35: SkipSpace
					{
					DebugLocation(245, 35);
					SkipSpace203=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_throwStatement2037); if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace203);


					}
					break;

				default:
					goto loop113;
				}
			}

			loop113:
				;

			} finally { DebugExitSubRule(113); }

			DebugLocation(245, 46);
			SEMI204=(CommonToken)Match(input,SEMI,Follow._SEMI_in_throwStatement2040); if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_SEMI.Add(SEMI204);



			{
			// AST REWRITE
			// elements: THROW, expression
			// token labels: 
			// rule labels: retval
			// token list labels: 
			// rule list labels: 
			// wildcard labels: 
			if ( state.backtracking == 0 ) {
			retval.Tree = root_0;
			RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

			root_0 = (CommonTree)adaptor.Nil();
			// 246:9: -> ^( THROW expression )
			{
				DebugLocation(246, 12);
				// JavaScript.g3:246:12: ^( THROW expression )
				{
				CommonTree root_1 = (CommonTree)adaptor.Nil();
				DebugLocation(246, 14);
				root_1 = (CommonTree)adaptor.BecomeRoot(stream_THROW.NextNode(), root_1);

				DebugLocation(246, 20);
				adaptor.AddChild(root_1, stream_expression.NextTree());

				adaptor.AddChild(root_0, root_1);
				}

			}

			retval.Tree = root_0;
			}
			}

			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("throwStatement", 36);
			LeaveRule("throwStatement", 36);
			Leave_throwStatement();
			if (state.backtracking > 0) { Memoize(input, 36, throwStatement_StartIndex); }
		}
		DebugLocation(247, 4);
		} finally { DebugExitRule(GrammarFileName, "throwStatement"); }
		return retval;

	}
	// $ANTLR end "throwStatement"

	public class tryStatement_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_tryStatement();
	partial void Leave_tryStatement();

	// $ANTLR start "tryStatement"
	// JavaScript.g3:249:1: tryStatement : TRY ( SkipSpace )* blk= statementBlock ( SkipSpace )* (fin= finallyClause |ctch= catchClause ( ( SkipSpace )* fin= finallyClause )? ) -> ^( TRY $blk ( $ctch)? ( $fin)? ) ;
	[GrammarRule("tryStatement")]
	private JavaScriptParser.tryStatement_return tryStatement()
	{
		Enter_tryStatement();
		EnterRule("tryStatement", 37);
		TraceIn("tryStatement", 37);
		JavaScriptParser.tryStatement_return retval = new JavaScriptParser.tryStatement_return();
		retval.Start = (CommonToken)input.LT(1);
		int tryStatement_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken TRY205=null;
		CommonToken SkipSpace206=null;
		CommonToken SkipSpace207=null;
		CommonToken SkipSpace208=null;
		JavaScriptParser.statementBlock_return blk = default(JavaScriptParser.statementBlock_return);
		JavaScriptParser.finallyClause_return fin = default(JavaScriptParser.finallyClause_return);
		JavaScriptParser.catchClause_return ctch = default(JavaScriptParser.catchClause_return);

		CommonTree TRY205_tree=null;
		CommonTree SkipSpace206_tree=null;
		CommonTree SkipSpace207_tree=null;
		CommonTree SkipSpace208_tree=null;
		RewriteRuleITokenStream stream_TRY=new RewriteRuleITokenStream(adaptor,"token TRY");
		RewriteRuleITokenStream stream_SkipSpace=new RewriteRuleITokenStream(adaptor,"token SkipSpace");
		RewriteRuleSubtreeStream stream_statementBlock=new RewriteRuleSubtreeStream(adaptor,"rule statementBlock");
		RewriteRuleSubtreeStream stream_finallyClause=new RewriteRuleSubtreeStream(adaptor,"rule finallyClause");
		RewriteRuleSubtreeStream stream_catchClause=new RewriteRuleSubtreeStream(adaptor,"rule catchClause");
		try { DebugEnterRule(GrammarFileName, "tryStatement");
		DebugLocation(249, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 37)) { return retval; }
			// JavaScript.g3:250:5: ( TRY ( SkipSpace )* blk= statementBlock ( SkipSpace )* (fin= finallyClause |ctch= catchClause ( ( SkipSpace )* fin= finallyClause )? ) -> ^( TRY $blk ( $ctch)? ( $fin)? ) )
			DebugEnterAlt(1);
			// JavaScript.g3:250:7: TRY ( SkipSpace )* blk= statementBlock ( SkipSpace )* (fin= finallyClause |ctch= catchClause ( ( SkipSpace )* fin= finallyClause )? )
			{
			DebugLocation(250, 7);
			TRY205=(CommonToken)Match(input,TRY,Follow._TRY_in_tryStatement2073); if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_TRY.Add(TRY205);

			DebugLocation(250, 11);
			// JavaScript.g3:250:11: ( SkipSpace )*
			try { DebugEnterSubRule(114);
			while (true)
			{
				int alt114=2;
				try { DebugEnterDecision(114, decisionCanBacktrack[114]);
				int LA114_0 = input.LA(1);

				if ((LA114_0==SkipSpace))
				{
					alt114=1;
				}


				} finally { DebugExitDecision(114); }
				switch ( alt114 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:250:11: SkipSpace
					{
					DebugLocation(250, 11);
					SkipSpace206=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_tryStatement2075); if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace206);


					}
					break;

				default:
					goto loop114;
				}
			}

			loop114:
				;

			} finally { DebugExitSubRule(114); }

			DebugLocation(250, 25);
			PushFollow(Follow._statementBlock_in_tryStatement2080);
			blk=statementBlock();
			PopFollow();
			if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_statementBlock.Add(blk.Tree);
			DebugLocation(250, 41);
			// JavaScript.g3:250:41: ( SkipSpace )*
			try { DebugEnterSubRule(115);
			while (true)
			{
				int alt115=2;
				try { DebugEnterDecision(115, decisionCanBacktrack[115]);
				int LA115_0 = input.LA(1);

				if ((LA115_0==SkipSpace))
				{
					alt115=1;
				}


				} finally { DebugExitDecision(115); }
				switch ( alt115 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:250:41: SkipSpace
					{
					DebugLocation(250, 41);
					SkipSpace207=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_tryStatement2082); if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace207);


					}
					break;

				default:
					goto loop115;
				}
			}

			loop115:
				;

			} finally { DebugExitSubRule(115); }

			DebugLocation(250, 52);
			// JavaScript.g3:250:52: (fin= finallyClause |ctch= catchClause ( ( SkipSpace )* fin= finallyClause )? )
			int alt118=2;
			try { DebugEnterSubRule(118);
			try { DebugEnterDecision(118, decisionCanBacktrack[118]);
			int LA118_0 = input.LA(1);

			if ((LA118_0==FINALLY))
			{
				alt118=1;
			}
			else if ((LA118_0==CATCH))
			{
				alt118=2;
			}
			else
			{
				if (state.backtracking>0) {state.failed=true; return retval;}
				NoViableAltException nvae = new NoViableAltException("", 118, 0, input);

				DebugRecognitionException(nvae);
				throw nvae;
			}
			} finally { DebugExitDecision(118); }
			switch (alt118)
			{
			case 1:
				DebugEnterAlt(1);
				// JavaScript.g3:250:53: fin= finallyClause
				{
				DebugLocation(250, 56);
				PushFollow(Follow._finallyClause_in_tryStatement2088);
				fin=finallyClause();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_finallyClause.Add(fin.Tree);

				}
				break;
			case 2:
				DebugEnterAlt(2);
				// JavaScript.g3:250:73: ctch= catchClause ( ( SkipSpace )* fin= finallyClause )?
				{
				DebugLocation(250, 77);
				PushFollow(Follow._catchClause_in_tryStatement2094);
				ctch=catchClause();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_catchClause.Add(ctch.Tree);
				DebugLocation(250, 90);
				// JavaScript.g3:250:90: ( ( SkipSpace )* fin= finallyClause )?
				int alt117=2;
				try { DebugEnterSubRule(117);
				try { DebugEnterDecision(117, decisionCanBacktrack[117]);
				try
				{
					alt117 = dfa117.Predict(input);
				}
				catch (NoViableAltException nvae)
				{
					DebugRecognitionException(nvae);
					throw;
				}
				} finally { DebugExitDecision(117); }
				switch (alt117)
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:250:91: ( SkipSpace )* fin= finallyClause
					{
					DebugLocation(250, 91);
					// JavaScript.g3:250:91: ( SkipSpace )*
					try { DebugEnterSubRule(116);
					while (true)
					{
						int alt116=2;
						try { DebugEnterDecision(116, decisionCanBacktrack[116]);
						int LA116_0 = input.LA(1);

						if ((LA116_0==SkipSpace))
						{
							alt116=1;
						}


						} finally { DebugExitDecision(116); }
						switch ( alt116 )
						{
						case 1:
							DebugEnterAlt(1);
							// JavaScript.g3:250:91: SkipSpace
							{
							DebugLocation(250, 91);
							SkipSpace208=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_tryStatement2097); if (state.failed) return retval;
							if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace208);


							}
							break;

						default:
							goto loop116;
						}
					}

					loop116:
						;

					} finally { DebugExitSubRule(116); }

					DebugLocation(250, 105);
					PushFollow(Follow._finallyClause_in_tryStatement2102);
					fin=finallyClause();
					PopFollow();
					if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_finallyClause.Add(fin.Tree);

					}
					break;

				}
				} finally { DebugExitSubRule(117); }


				}
				break;

			}
			} finally { DebugExitSubRule(118); }



			{
			// AST REWRITE
			// elements: TRY, blk, ctch, fin
			// token labels: 
			// rule labels: blk, ctch, fin, retval
			// token list labels: 
			// rule list labels: 
			// wildcard labels: 
			if ( state.backtracking == 0 ) {
			retval.Tree = root_0;
			RewriteRuleSubtreeStream stream_blk=new RewriteRuleSubtreeStream(adaptor,"rule blk",blk!=null?blk.Tree:null);
			RewriteRuleSubtreeStream stream_ctch=new RewriteRuleSubtreeStream(adaptor,"rule ctch",ctch!=null?ctch.Tree:null);
			RewriteRuleSubtreeStream stream_fin=new RewriteRuleSubtreeStream(adaptor,"rule fin",fin!=null?fin.Tree:null);
			RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

			root_0 = (CommonTree)adaptor.Nil();
			// 251:9: -> ^( TRY $blk ( $ctch)? ( $fin)? )
			{
				DebugLocation(251, 12);
				// JavaScript.g3:251:12: ^( TRY $blk ( $ctch)? ( $fin)? )
				{
				CommonTree root_1 = (CommonTree)adaptor.Nil();
				DebugLocation(251, 14);
				root_1 = (CommonTree)adaptor.BecomeRoot(stream_TRY.NextNode(), root_1);

				DebugLocation(251, 19);
				adaptor.AddChild(root_1, stream_blk.NextTree());
				DebugLocation(251, 24);
				// JavaScript.g3:251:24: ( $ctch)?
				if ( stream_ctch.HasNext )
				{
					DebugLocation(251, 24);
					adaptor.AddChild(root_1, stream_ctch.NextTree());

				}
				stream_ctch.Reset();
				DebugLocation(251, 31);
				// JavaScript.g3:251:31: ( $fin)?
				if ( stream_fin.HasNext )
				{
					DebugLocation(251, 31);
					adaptor.AddChild(root_1, stream_fin.NextTree());

				}
				stream_fin.Reset();

				adaptor.AddChild(root_0, root_1);
				}

			}

			retval.Tree = root_0;
			}
			}

			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("tryStatement", 37);
			LeaveRule("tryStatement", 37);
			Leave_tryStatement();
			if (state.backtracking > 0) { Memoize(input, 37, tryStatement_StartIndex); }
		}
		DebugLocation(252, 4);
		} finally { DebugExitRule(GrammarFileName, "tryStatement"); }
		return retval;

	}
	// $ANTLR end "tryStatement"

	public class catchClause_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_catchClause();
	partial void Leave_catchClause();

	// $ANTLR start "catchClause"
	// JavaScript.g3:254:1: catchClause : CATCH ( SkipSpace )* '(' ( SkipSpace )* id= Identifier ( SkipSpace )* ')' ( SkipSpace )* blk= statementBlock -> ^( CATCH $id $blk) ;
	[GrammarRule("catchClause")]
	private JavaScriptParser.catchClause_return catchClause()
	{
		Enter_catchClause();
		EnterRule("catchClause", 38);
		TraceIn("catchClause", 38);
		JavaScriptParser.catchClause_return retval = new JavaScriptParser.catchClause_return();
		retval.Start = (CommonToken)input.LT(1);
		int catchClause_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken id=null;
		CommonToken CATCH209=null;
		CommonToken SkipSpace210=null;
		CommonToken char_literal211=null;
		CommonToken SkipSpace212=null;
		CommonToken SkipSpace213=null;
		CommonToken char_literal214=null;
		CommonToken SkipSpace215=null;
		JavaScriptParser.statementBlock_return blk = default(JavaScriptParser.statementBlock_return);

		CommonTree id_tree=null;
		CommonTree CATCH209_tree=null;
		CommonTree SkipSpace210_tree=null;
		CommonTree char_literal211_tree=null;
		CommonTree SkipSpace212_tree=null;
		CommonTree SkipSpace213_tree=null;
		CommonTree char_literal214_tree=null;
		CommonTree SkipSpace215_tree=null;
		RewriteRuleITokenStream stream_CATCH=new RewriteRuleITokenStream(adaptor,"token CATCH");
		RewriteRuleITokenStream stream_SkipSpace=new RewriteRuleITokenStream(adaptor,"token SkipSpace");
		RewriteRuleITokenStream stream_136=new RewriteRuleITokenStream(adaptor,"token 136");
		RewriteRuleITokenStream stream_Identifier=new RewriteRuleITokenStream(adaptor,"token Identifier");
		RewriteRuleITokenStream stream_137=new RewriteRuleITokenStream(adaptor,"token 137");
		RewriteRuleSubtreeStream stream_statementBlock=new RewriteRuleSubtreeStream(adaptor,"rule statementBlock");
		try { DebugEnterRule(GrammarFileName, "catchClause");
		DebugLocation(254, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 38)) { return retval; }
			// JavaScript.g3:255:5: ( CATCH ( SkipSpace )* '(' ( SkipSpace )* id= Identifier ( SkipSpace )* ')' ( SkipSpace )* blk= statementBlock -> ^( CATCH $id $blk) )
			DebugEnterAlt(1);
			// JavaScript.g3:255:7: CATCH ( SkipSpace )* '(' ( SkipSpace )* id= Identifier ( SkipSpace )* ')' ( SkipSpace )* blk= statementBlock
			{
			DebugLocation(255, 7);
			CATCH209=(CommonToken)Match(input,CATCH,Follow._CATCH_in_catchClause2147); if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_CATCH.Add(CATCH209);

			DebugLocation(255, 13);
			// JavaScript.g3:255:13: ( SkipSpace )*
			try { DebugEnterSubRule(119);
			while (true)
			{
				int alt119=2;
				try { DebugEnterDecision(119, decisionCanBacktrack[119]);
				int LA119_0 = input.LA(1);

				if ((LA119_0==SkipSpace))
				{
					alt119=1;
				}


				} finally { DebugExitDecision(119); }
				switch ( alt119 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:255:13: SkipSpace
					{
					DebugLocation(255, 13);
					SkipSpace210=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_catchClause2149); if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace210);


					}
					break;

				default:
					goto loop119;
				}
			}

			loop119:
				;

			} finally { DebugExitSubRule(119); }

			DebugLocation(255, 24);
			char_literal211=(CommonToken)Match(input,136,Follow._136_in_catchClause2152); if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_136.Add(char_literal211);

			DebugLocation(255, 28);
			// JavaScript.g3:255:28: ( SkipSpace )*
			try { DebugEnterSubRule(120);
			while (true)
			{
				int alt120=2;
				try { DebugEnterDecision(120, decisionCanBacktrack[120]);
				int LA120_0 = input.LA(1);

				if ((LA120_0==SkipSpace))
				{
					alt120=1;
				}


				} finally { DebugExitDecision(120); }
				switch ( alt120 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:255:28: SkipSpace
					{
					DebugLocation(255, 28);
					SkipSpace212=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_catchClause2154); if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace212);


					}
					break;

				default:
					goto loop120;
				}
			}

			loop120:
				;

			} finally { DebugExitSubRule(120); }

			DebugLocation(255, 41);
			id=(CommonToken)Match(input,Identifier,Follow._Identifier_in_catchClause2159); if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_Identifier.Add(id);

			DebugLocation(255, 53);
			// JavaScript.g3:255:53: ( SkipSpace )*
			try { DebugEnterSubRule(121);
			while (true)
			{
				int alt121=2;
				try { DebugEnterDecision(121, decisionCanBacktrack[121]);
				int LA121_0 = input.LA(1);

				if ((LA121_0==SkipSpace))
				{
					alt121=1;
				}


				} finally { DebugExitDecision(121); }
				switch ( alt121 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:255:53: SkipSpace
					{
					DebugLocation(255, 53);
					SkipSpace213=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_catchClause2161); if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace213);


					}
					break;

				default:
					goto loop121;
				}
			}

			loop121:
				;

			} finally { DebugExitSubRule(121); }

			DebugLocation(255, 64);
			char_literal214=(CommonToken)Match(input,137,Follow._137_in_catchClause2164); if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_137.Add(char_literal214);

			DebugLocation(255, 68);
			// JavaScript.g3:255:68: ( SkipSpace )*
			try { DebugEnterSubRule(122);
			while (true)
			{
				int alt122=2;
				try { DebugEnterDecision(122, decisionCanBacktrack[122]);
				int LA122_0 = input.LA(1);

				if ((LA122_0==SkipSpace))
				{
					alt122=1;
				}


				} finally { DebugExitDecision(122); }
				switch ( alt122 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:255:68: SkipSpace
					{
					DebugLocation(255, 68);
					SkipSpace215=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_catchClause2166); if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace215);


					}
					break;

				default:
					goto loop122;
				}
			}

			loop122:
				;

			} finally { DebugExitSubRule(122); }

			DebugLocation(255, 82);
			PushFollow(Follow._statementBlock_in_catchClause2171);
			blk=statementBlock();
			PopFollow();
			if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_statementBlock.Add(blk.Tree);


			{
			// AST REWRITE
			// elements: CATCH, id, blk
			// token labels: id
			// rule labels: blk, retval
			// token list labels: 
			// rule list labels: 
			// wildcard labels: 
			if ( state.backtracking == 0 ) {
			retval.Tree = root_0;
			RewriteRuleITokenStream stream_id=new RewriteRuleITokenStream(adaptor,"token id",id);
			RewriteRuleSubtreeStream stream_blk=new RewriteRuleSubtreeStream(adaptor,"rule blk",blk!=null?blk.Tree:null);
			RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

			root_0 = (CommonTree)adaptor.Nil();
			// 256:9: -> ^( CATCH $id $blk)
			{
				DebugLocation(256, 12);
				// JavaScript.g3:256:12: ^( CATCH $id $blk)
				{
				CommonTree root_1 = (CommonTree)adaptor.Nil();
				DebugLocation(256, 14);
				root_1 = (CommonTree)adaptor.BecomeRoot(stream_CATCH.NextNode(), root_1);

				DebugLocation(256, 21);
				adaptor.AddChild(root_1, stream_id.NextNode());
				DebugLocation(256, 25);
				adaptor.AddChild(root_1, stream_blk.NextTree());

				adaptor.AddChild(root_0, root_1);
				}

			}

			retval.Tree = root_0;
			}
			}

			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("catchClause", 38);
			LeaveRule("catchClause", 38);
			Leave_catchClause();
			if (state.backtracking > 0) { Memoize(input, 38, catchClause_StartIndex); }
		}
		DebugLocation(257, 4);
		} finally { DebugExitRule(GrammarFileName, "catchClause"); }
		return retval;

	}
	// $ANTLR end "catchClause"

	public class finallyClause_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_finallyClause();
	partial void Leave_finallyClause();

	// $ANTLR start "finallyClause"
	// JavaScript.g3:259:1: finallyClause : FINALLY ( SkipSpace )* blk= statementBlock -> ^( FINALLY $blk) ;
	[GrammarRule("finallyClause")]
	private JavaScriptParser.finallyClause_return finallyClause()
	{
		Enter_finallyClause();
		EnterRule("finallyClause", 39);
		TraceIn("finallyClause", 39);
		JavaScriptParser.finallyClause_return retval = new JavaScriptParser.finallyClause_return();
		retval.Start = (CommonToken)input.LT(1);
		int finallyClause_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken FINALLY216=null;
		CommonToken SkipSpace217=null;
		JavaScriptParser.statementBlock_return blk = default(JavaScriptParser.statementBlock_return);

		CommonTree FINALLY216_tree=null;
		CommonTree SkipSpace217_tree=null;
		RewriteRuleITokenStream stream_FINALLY=new RewriteRuleITokenStream(adaptor,"token FINALLY");
		RewriteRuleITokenStream stream_SkipSpace=new RewriteRuleITokenStream(adaptor,"token SkipSpace");
		RewriteRuleSubtreeStream stream_statementBlock=new RewriteRuleSubtreeStream(adaptor,"rule statementBlock");
		try { DebugEnterRule(GrammarFileName, "finallyClause");
		DebugLocation(259, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 39)) { return retval; }
			// JavaScript.g3:260:5: ( FINALLY ( SkipSpace )* blk= statementBlock -> ^( FINALLY $blk) )
			DebugEnterAlt(1);
			// JavaScript.g3:260:7: FINALLY ( SkipSpace )* blk= statementBlock
			{
			DebugLocation(260, 7);
			FINALLY216=(CommonToken)Match(input,FINALLY,Follow._FINALLY_in_finallyClause2208); if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_FINALLY.Add(FINALLY216);

			DebugLocation(260, 15);
			// JavaScript.g3:260:15: ( SkipSpace )*
			try { DebugEnterSubRule(123);
			while (true)
			{
				int alt123=2;
				try { DebugEnterDecision(123, decisionCanBacktrack[123]);
				int LA123_0 = input.LA(1);

				if ((LA123_0==SkipSpace))
				{
					alt123=1;
				}


				} finally { DebugExitDecision(123); }
				switch ( alt123 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:260:15: SkipSpace
					{
					DebugLocation(260, 15);
					SkipSpace217=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_finallyClause2210); if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace217);


					}
					break;

				default:
					goto loop123;
				}
			}

			loop123:
				;

			} finally { DebugExitSubRule(123); }

			DebugLocation(260, 29);
			PushFollow(Follow._statementBlock_in_finallyClause2215);
			blk=statementBlock();
			PopFollow();
			if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_statementBlock.Add(blk.Tree);


			{
			// AST REWRITE
			// elements: FINALLY, blk
			// token labels: 
			// rule labels: blk, retval
			// token list labels: 
			// rule list labels: 
			// wildcard labels: 
			if ( state.backtracking == 0 ) {
			retval.Tree = root_0;
			RewriteRuleSubtreeStream stream_blk=new RewriteRuleSubtreeStream(adaptor,"rule blk",blk!=null?blk.Tree:null);
			RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

			root_0 = (CommonTree)adaptor.Nil();
			// 261:9: -> ^( FINALLY $blk)
			{
				DebugLocation(261, 12);
				// JavaScript.g3:261:12: ^( FINALLY $blk)
				{
				CommonTree root_1 = (CommonTree)adaptor.Nil();
				DebugLocation(261, 14);
				root_1 = (CommonTree)adaptor.BecomeRoot(stream_FINALLY.NextNode(), root_1);

				DebugLocation(261, 23);
				adaptor.AddChild(root_1, stream_blk.NextTree());

				adaptor.AddChild(root_0, root_1);
				}

			}

			retval.Tree = root_0;
			}
			}

			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("finallyClause", 39);
			LeaveRule("finallyClause", 39);
			Leave_finallyClause();
			if (state.backtracking > 0) { Memoize(input, 39, finallyClause_StartIndex); }
		}
		DebugLocation(262, 4);
		} finally { DebugExitRule(GrammarFileName, "finallyClause"); }
		return retval;

	}
	// $ANTLR end "finallyClause"

	public class expression_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_expression();
	partial void Leave_expression();

	// $ANTLR start "expression"
	// JavaScript.g3:265:1: expression : assignmentExpression ( ( SkipSpace )* ',' ( SkipSpace )* assignmentExpression )* -> ( assignmentExpression )+ ;
	[GrammarRule("expression")]
	private JavaScriptParser.expression_return expression()
	{
		Enter_expression();
		EnterRule("expression", 40);
		TraceIn("expression", 40);
		JavaScriptParser.expression_return retval = new JavaScriptParser.expression_return();
		retval.Start = (CommonToken)input.LT(1);
		int expression_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken SkipSpace219=null;
		CommonToken char_literal220=null;
		CommonToken SkipSpace221=null;
		JavaScriptParser.assignmentExpression_return assignmentExpression218 = default(JavaScriptParser.assignmentExpression_return);
		JavaScriptParser.assignmentExpression_return assignmentExpression222 = default(JavaScriptParser.assignmentExpression_return);

		CommonTree SkipSpace219_tree=null;
		CommonTree char_literal220_tree=null;
		CommonTree SkipSpace221_tree=null;
		RewriteRuleITokenStream stream_SkipSpace=new RewriteRuleITokenStream(adaptor,"token SkipSpace");
		RewriteRuleITokenStream stream_COMMA=new RewriteRuleITokenStream(adaptor,"token COMMA");
		RewriteRuleSubtreeStream stream_assignmentExpression=new RewriteRuleSubtreeStream(adaptor,"rule assignmentExpression");
		try { DebugEnterRule(GrammarFileName, "expression");
		DebugLocation(265, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 40)) { return retval; }
			// JavaScript.g3:266:5: ( assignmentExpression ( ( SkipSpace )* ',' ( SkipSpace )* assignmentExpression )* -> ( assignmentExpression )+ )
			DebugEnterAlt(1);
			// JavaScript.g3:266:7: assignmentExpression ( ( SkipSpace )* ',' ( SkipSpace )* assignmentExpression )*
			{
			DebugLocation(266, 7);
			PushFollow(Follow._assignmentExpression_in_expression2250);
			assignmentExpression218=assignmentExpression();
			PopFollow();
			if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_assignmentExpression.Add(assignmentExpression218.Tree);
			DebugLocation(266, 28);
			// JavaScript.g3:266:28: ( ( SkipSpace )* ',' ( SkipSpace )* assignmentExpression )*
			try { DebugEnterSubRule(126);
			while (true)
			{
				int alt126=2;
				try { DebugEnterDecision(126, decisionCanBacktrack[126]);
				try
				{
					alt126 = dfa126.Predict(input);
				}
				catch (NoViableAltException nvae)
				{
					DebugRecognitionException(nvae);
					throw;
				}
				} finally { DebugExitDecision(126); }
				switch ( alt126 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:266:29: ( SkipSpace )* ',' ( SkipSpace )* assignmentExpression
					{
					DebugLocation(266, 29);
					// JavaScript.g3:266:29: ( SkipSpace )*
					try { DebugEnterSubRule(124);
					while (true)
					{
						int alt124=2;
						try { DebugEnterDecision(124, decisionCanBacktrack[124]);
						int LA124_0 = input.LA(1);

						if ((LA124_0==SkipSpace))
						{
							alt124=1;
						}


						} finally { DebugExitDecision(124); }
						switch ( alt124 )
						{
						case 1:
							DebugEnterAlt(1);
							// JavaScript.g3:266:29: SkipSpace
							{
							DebugLocation(266, 29);
							SkipSpace219=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_expression2253); if (state.failed) return retval;
							if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace219);


							}
							break;

						default:
							goto loop124;
						}
					}

					loop124:
						;

					} finally { DebugExitSubRule(124); }

					DebugLocation(266, 40);
					char_literal220=(CommonToken)Match(input,COMMA,Follow._COMMA_in_expression2256); if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_COMMA.Add(char_literal220);

					DebugLocation(266, 44);
					// JavaScript.g3:266:44: ( SkipSpace )*
					try { DebugEnterSubRule(125);
					while (true)
					{
						int alt125=2;
						try { DebugEnterDecision(125, decisionCanBacktrack[125]);
						int LA125_0 = input.LA(1);

						if ((LA125_0==SkipSpace))
						{
							alt125=1;
						}


						} finally { DebugExitDecision(125); }
						switch ( alt125 )
						{
						case 1:
							DebugEnterAlt(1);
							// JavaScript.g3:266:44: SkipSpace
							{
							DebugLocation(266, 44);
							SkipSpace221=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_expression2258); if (state.failed) return retval;
							if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace221);


							}
							break;

						default:
							goto loop125;
						}
					}

					loop125:
						;

					} finally { DebugExitSubRule(125); }

					DebugLocation(266, 55);
					PushFollow(Follow._assignmentExpression_in_expression2261);
					assignmentExpression222=assignmentExpression();
					PopFollow();
					if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_assignmentExpression.Add(assignmentExpression222.Tree);

					}
					break;

				default:
					goto loop126;
				}
			}

			loop126:
				;

			} finally { DebugExitSubRule(126); }



			{
			// AST REWRITE
			// elements: assignmentExpression
			// token labels: 
			// rule labels: retval
			// token list labels: 
			// rule list labels: 
			// wildcard labels: 
			if ( state.backtracking == 0 ) {
			retval.Tree = root_0;
			RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

			root_0 = (CommonTree)adaptor.Nil();
			// 267:9: -> ( assignmentExpression )+
			{
				DebugLocation(267, 12);
				if ( !(stream_assignmentExpression.HasNext) )
				{
					throw new RewriteEarlyExitException();
				}
				while ( stream_assignmentExpression.HasNext )
				{
					DebugLocation(267, 12);
					adaptor.AddChild(root_0, stream_assignmentExpression.NextTree());

				}
				stream_assignmentExpression.Reset();

			}

			retval.Tree = root_0;
			}
			}

			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("expression", 40);
			LeaveRule("expression", 40);
			Leave_expression();
			if (state.backtracking > 0) { Memoize(input, 40, expression_StartIndex); }
		}
		DebugLocation(268, 4);
		} finally { DebugExitRule(GrammarFileName, "expression"); }
		return retval;

	}
	// $ANTLR end "expression"

	public class expressionNoIn_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_expressionNoIn();
	partial void Leave_expressionNoIn();

	// $ANTLR start "expressionNoIn"
	// JavaScript.g3:270:1: expressionNoIn : assignmentExpressionNoIn ( ( SkipSpace )* ',' ( SkipSpace )* assignmentExpressionNoIn )* -> ( assignmentExpressionNoIn )+ ;
	[GrammarRule("expressionNoIn")]
	private JavaScriptParser.expressionNoIn_return expressionNoIn()
	{
		Enter_expressionNoIn();
		EnterRule("expressionNoIn", 41);
		TraceIn("expressionNoIn", 41);
		JavaScriptParser.expressionNoIn_return retval = new JavaScriptParser.expressionNoIn_return();
		retval.Start = (CommonToken)input.LT(1);
		int expressionNoIn_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken SkipSpace224=null;
		CommonToken char_literal225=null;
		CommonToken SkipSpace226=null;
		JavaScriptParser.assignmentExpressionNoIn_return assignmentExpressionNoIn223 = default(JavaScriptParser.assignmentExpressionNoIn_return);
		JavaScriptParser.assignmentExpressionNoIn_return assignmentExpressionNoIn227 = default(JavaScriptParser.assignmentExpressionNoIn_return);

		CommonTree SkipSpace224_tree=null;
		CommonTree char_literal225_tree=null;
		CommonTree SkipSpace226_tree=null;
		RewriteRuleITokenStream stream_SkipSpace=new RewriteRuleITokenStream(adaptor,"token SkipSpace");
		RewriteRuleITokenStream stream_COMMA=new RewriteRuleITokenStream(adaptor,"token COMMA");
		RewriteRuleSubtreeStream stream_assignmentExpressionNoIn=new RewriteRuleSubtreeStream(adaptor,"rule assignmentExpressionNoIn");
		try { DebugEnterRule(GrammarFileName, "expressionNoIn");
		DebugLocation(270, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 41)) { return retval; }
			// JavaScript.g3:271:5: ( assignmentExpressionNoIn ( ( SkipSpace )* ',' ( SkipSpace )* assignmentExpressionNoIn )* -> ( assignmentExpressionNoIn )+ )
			DebugEnterAlt(1);
			// JavaScript.g3:271:7: assignmentExpressionNoIn ( ( SkipSpace )* ',' ( SkipSpace )* assignmentExpressionNoIn )*
			{
			DebugLocation(271, 7);
			PushFollow(Follow._assignmentExpressionNoIn_in_expressionNoIn2293);
			assignmentExpressionNoIn223=assignmentExpressionNoIn();
			PopFollow();
			if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_assignmentExpressionNoIn.Add(assignmentExpressionNoIn223.Tree);
			DebugLocation(271, 32);
			// JavaScript.g3:271:32: ( ( SkipSpace )* ',' ( SkipSpace )* assignmentExpressionNoIn )*
			try { DebugEnterSubRule(129);
			while (true)
			{
				int alt129=2;
				try { DebugEnterDecision(129, decisionCanBacktrack[129]);
				try
				{
					alt129 = dfa129.Predict(input);
				}
				catch (NoViableAltException nvae)
				{
					DebugRecognitionException(nvae);
					throw;
				}
				} finally { DebugExitDecision(129); }
				switch ( alt129 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:271:33: ( SkipSpace )* ',' ( SkipSpace )* assignmentExpressionNoIn
					{
					DebugLocation(271, 33);
					// JavaScript.g3:271:33: ( SkipSpace )*
					try { DebugEnterSubRule(127);
					while (true)
					{
						int alt127=2;
						try { DebugEnterDecision(127, decisionCanBacktrack[127]);
						int LA127_0 = input.LA(1);

						if ((LA127_0==SkipSpace))
						{
							alt127=1;
						}


						} finally { DebugExitDecision(127); }
						switch ( alt127 )
						{
						case 1:
							DebugEnterAlt(1);
							// JavaScript.g3:271:33: SkipSpace
							{
							DebugLocation(271, 33);
							SkipSpace224=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_expressionNoIn2296); if (state.failed) return retval;
							if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace224);


							}
							break;

						default:
							goto loop127;
						}
					}

					loop127:
						;

					} finally { DebugExitSubRule(127); }

					DebugLocation(271, 44);
					char_literal225=(CommonToken)Match(input,COMMA,Follow._COMMA_in_expressionNoIn2299); if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_COMMA.Add(char_literal225);

					DebugLocation(271, 48);
					// JavaScript.g3:271:48: ( SkipSpace )*
					try { DebugEnterSubRule(128);
					while (true)
					{
						int alt128=2;
						try { DebugEnterDecision(128, decisionCanBacktrack[128]);
						int LA128_0 = input.LA(1);

						if ((LA128_0==SkipSpace))
						{
							alt128=1;
						}


						} finally { DebugExitDecision(128); }
						switch ( alt128 )
						{
						case 1:
							DebugEnterAlt(1);
							// JavaScript.g3:271:48: SkipSpace
							{
							DebugLocation(271, 48);
							SkipSpace226=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_expressionNoIn2301); if (state.failed) return retval;
							if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace226);


							}
							break;

						default:
							goto loop128;
						}
					}

					loop128:
						;

					} finally { DebugExitSubRule(128); }

					DebugLocation(271, 59);
					PushFollow(Follow._assignmentExpressionNoIn_in_expressionNoIn2304);
					assignmentExpressionNoIn227=assignmentExpressionNoIn();
					PopFollow();
					if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_assignmentExpressionNoIn.Add(assignmentExpressionNoIn227.Tree);

					}
					break;

				default:
					goto loop129;
				}
			}

			loop129:
				;

			} finally { DebugExitSubRule(129); }



			{
			// AST REWRITE
			// elements: assignmentExpressionNoIn
			// token labels: 
			// rule labels: retval
			// token list labels: 
			// rule list labels: 
			// wildcard labels: 
			if ( state.backtracking == 0 ) {
			retval.Tree = root_0;
			RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

			root_0 = (CommonTree)adaptor.Nil();
			// 272:9: -> ( assignmentExpressionNoIn )+
			{
				DebugLocation(272, 12);
				if ( !(stream_assignmentExpressionNoIn.HasNext) )
				{
					throw new RewriteEarlyExitException();
				}
				while ( stream_assignmentExpressionNoIn.HasNext )
				{
					DebugLocation(272, 12);
					adaptor.AddChild(root_0, stream_assignmentExpressionNoIn.NextTree());

				}
				stream_assignmentExpressionNoIn.Reset();

			}

			retval.Tree = root_0;
			}
			}

			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("expressionNoIn", 41);
			LeaveRule("expressionNoIn", 41);
			Leave_expressionNoIn();
			if (state.backtracking > 0) { Memoize(input, 41, expressionNoIn_StartIndex); }
		}
		DebugLocation(273, 4);
		} finally { DebugExitRule(GrammarFileName, "expressionNoIn"); }
		return retval;

	}
	// $ANTLR end "expressionNoIn"

	public class assignmentExpression_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_assignmentExpression();
	partial void Leave_assignmentExpression();

	// $ANTLR start "assignmentExpression"
	// JavaScript.g3:275:1: assignmentExpression : ( conditionalExpression |lhs= leftHandSideExpression ( SkipSpace )* op= assignmentOperator ( SkipSpace )* rhs= assignmentExpression -> ^( BINARY_EXPR $op $lhs $rhs) );
	[GrammarRule("assignmentExpression")]
	private JavaScriptParser.assignmentExpression_return assignmentExpression()
	{
		Enter_assignmentExpression();
		EnterRule("assignmentExpression", 42);
		TraceIn("assignmentExpression", 42);
		JavaScriptParser.assignmentExpression_return retval = new JavaScriptParser.assignmentExpression_return();
		retval.Start = (CommonToken)input.LT(1);
		int assignmentExpression_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken SkipSpace229=null;
		CommonToken SkipSpace230=null;
		JavaScriptParser.leftHandSideExpression_return lhs = default(JavaScriptParser.leftHandSideExpression_return);
		JavaScriptParser.assignmentOperator_return op = default(JavaScriptParser.assignmentOperator_return);
		JavaScriptParser.assignmentExpression_return rhs = default(JavaScriptParser.assignmentExpression_return);
		JavaScriptParser.conditionalExpression_return conditionalExpression228 = default(JavaScriptParser.conditionalExpression_return);

		CommonTree SkipSpace229_tree=null;
		CommonTree SkipSpace230_tree=null;
		RewriteRuleITokenStream stream_SkipSpace=new RewriteRuleITokenStream(adaptor,"token SkipSpace");
		RewriteRuleSubtreeStream stream_leftHandSideExpression=new RewriteRuleSubtreeStream(adaptor,"rule leftHandSideExpression");
		RewriteRuleSubtreeStream stream_assignmentOperator=new RewriteRuleSubtreeStream(adaptor,"rule assignmentOperator");
		RewriteRuleSubtreeStream stream_assignmentExpression=new RewriteRuleSubtreeStream(adaptor,"rule assignmentExpression");
		try { DebugEnterRule(GrammarFileName, "assignmentExpression");
		DebugLocation(275, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 42)) { return retval; }
			// JavaScript.g3:276:5: ( conditionalExpression |lhs= leftHandSideExpression ( SkipSpace )* op= assignmentOperator ( SkipSpace )* rhs= assignmentExpression -> ^( BINARY_EXPR $op $lhs $rhs) )
			int alt132=2;
			try { DebugEnterDecision(132, decisionCanBacktrack[132]);
			try
			{
				alt132 = dfa132.Predict(input);
			}
			catch (NoViableAltException nvae)
			{
				DebugRecognitionException(nvae);
				throw;
			}
			} finally { DebugExitDecision(132); }
			switch (alt132)
			{
			case 1:
				DebugEnterAlt(1);
				// JavaScript.g3:276:7: conditionalExpression
				{
				root_0 = (CommonTree)adaptor.Nil();

				DebugLocation(276, 7);
				PushFollow(Follow._conditionalExpression_in_assignmentExpression2336);
				conditionalExpression228=conditionalExpression();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) adaptor.AddChild(root_0, conditionalExpression228.Tree);

				}
				break;
			case 2:
				DebugEnterAlt(2);
				// JavaScript.g3:277:7: lhs= leftHandSideExpression ( SkipSpace )* op= assignmentOperator ( SkipSpace )* rhs= assignmentExpression
				{
				DebugLocation(277, 10);
				PushFollow(Follow._leftHandSideExpression_in_assignmentExpression2346);
				lhs=leftHandSideExpression();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_leftHandSideExpression.Add(lhs.Tree);
				DebugLocation(277, 34);
				// JavaScript.g3:277:34: ( SkipSpace )*
				try { DebugEnterSubRule(130);
				while (true)
				{
					int alt130=2;
					try { DebugEnterDecision(130, decisionCanBacktrack[130]);
					int LA130_0 = input.LA(1);

					if ((LA130_0==SkipSpace))
					{
						alt130=1;
					}


					} finally { DebugExitDecision(130); }
					switch ( alt130 )
					{
					case 1:
						DebugEnterAlt(1);
						// JavaScript.g3:277:34: SkipSpace
						{
						DebugLocation(277, 34);
						SkipSpace229=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_assignmentExpression2348); if (state.failed) return retval;
						if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace229);


						}
						break;

					default:
						goto loop130;
					}
				}

				loop130:
					;

				} finally { DebugExitSubRule(130); }

				DebugLocation(277, 47);
				PushFollow(Follow._assignmentOperator_in_assignmentExpression2353);
				op=assignmentOperator();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_assignmentOperator.Add(op.Tree);
				DebugLocation(277, 67);
				// JavaScript.g3:277:67: ( SkipSpace )*
				try { DebugEnterSubRule(131);
				while (true)
				{
					int alt131=2;
					try { DebugEnterDecision(131, decisionCanBacktrack[131]);
					int LA131_0 = input.LA(1);

					if ((LA131_0==SkipSpace))
					{
						alt131=1;
					}


					} finally { DebugExitDecision(131); }
					switch ( alt131 )
					{
					case 1:
						DebugEnterAlt(1);
						// JavaScript.g3:277:67: SkipSpace
						{
						DebugLocation(277, 67);
						SkipSpace230=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_assignmentExpression2355); if (state.failed) return retval;
						if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace230);


						}
						break;

					default:
						goto loop131;
					}
				}

				loop131:
					;

				} finally { DebugExitSubRule(131); }

				DebugLocation(277, 81);
				PushFollow(Follow._assignmentExpression_in_assignmentExpression2360);
				rhs=assignmentExpression();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_assignmentExpression.Add(rhs.Tree);


				{
				// AST REWRITE
				// elements: op, lhs, rhs
				// token labels: 
				// rule labels: op, lhs, rhs, retval
				// token list labels: 
				// rule list labels: 
				// wildcard labels: 
				if ( state.backtracking == 0 ) {
				retval.Tree = root_0;
				RewriteRuleSubtreeStream stream_op=new RewriteRuleSubtreeStream(adaptor,"rule op",op!=null?op.Tree:null);
				RewriteRuleSubtreeStream stream_lhs=new RewriteRuleSubtreeStream(adaptor,"rule lhs",lhs!=null?lhs.Tree:null);
				RewriteRuleSubtreeStream stream_rhs=new RewriteRuleSubtreeStream(adaptor,"rule rhs",rhs!=null?rhs.Tree:null);
				RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

				root_0 = (CommonTree)adaptor.Nil();
				// 278:9: -> ^( BINARY_EXPR $op $lhs $rhs)
				{
					DebugLocation(278, 12);
					// JavaScript.g3:278:12: ^( BINARY_EXPR $op $lhs $rhs)
					{
					CommonTree root_1 = (CommonTree)adaptor.Nil();
					DebugLocation(278, 14);
					root_1 = (CommonTree)adaptor.BecomeRoot((CommonTree)adaptor.Create(BINARY_EXPR, "BINARY_EXPR"), root_1);

					DebugLocation(278, 27);
					adaptor.AddChild(root_1, stream_op.NextTree());
					DebugLocation(278, 31);
					adaptor.AddChild(root_1, stream_lhs.NextTree());
					DebugLocation(278, 36);
					adaptor.AddChild(root_1, stream_rhs.NextTree());

					adaptor.AddChild(root_0, root_1);
					}

				}

				retval.Tree = root_0;
				}
				}

				}
				break;

			}
			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("assignmentExpression", 42);
			LeaveRule("assignmentExpression", 42);
			Leave_assignmentExpression();
			if (state.backtracking > 0) { Memoize(input, 42, assignmentExpression_StartIndex); }
		}
		DebugLocation(279, 4);
		} finally { DebugExitRule(GrammarFileName, "assignmentExpression"); }
		return retval;

	}
	// $ANTLR end "assignmentExpression"

	public class assignmentExpressionNoIn_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_assignmentExpressionNoIn();
	partial void Leave_assignmentExpressionNoIn();

	// $ANTLR start "assignmentExpressionNoIn"
	// JavaScript.g3:281:1: assignmentExpressionNoIn : ( conditionalExpressionNoIn |lhs= leftHandSideExpression ( SkipSpace )* op= assignmentOperator ( SkipSpace )* rhs= assignmentExpressionNoIn -> ^( BINARY_EXPR $op $lhs $rhs) );
	[GrammarRule("assignmentExpressionNoIn")]
	private JavaScriptParser.assignmentExpressionNoIn_return assignmentExpressionNoIn()
	{
		Enter_assignmentExpressionNoIn();
		EnterRule("assignmentExpressionNoIn", 43);
		TraceIn("assignmentExpressionNoIn", 43);
		JavaScriptParser.assignmentExpressionNoIn_return retval = new JavaScriptParser.assignmentExpressionNoIn_return();
		retval.Start = (CommonToken)input.LT(1);
		int assignmentExpressionNoIn_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken SkipSpace232=null;
		CommonToken SkipSpace233=null;
		JavaScriptParser.leftHandSideExpression_return lhs = default(JavaScriptParser.leftHandSideExpression_return);
		JavaScriptParser.assignmentOperator_return op = default(JavaScriptParser.assignmentOperator_return);
		JavaScriptParser.assignmentExpressionNoIn_return rhs = default(JavaScriptParser.assignmentExpressionNoIn_return);
		JavaScriptParser.conditionalExpressionNoIn_return conditionalExpressionNoIn231 = default(JavaScriptParser.conditionalExpressionNoIn_return);

		CommonTree SkipSpace232_tree=null;
		CommonTree SkipSpace233_tree=null;
		RewriteRuleITokenStream stream_SkipSpace=new RewriteRuleITokenStream(adaptor,"token SkipSpace");
		RewriteRuleSubtreeStream stream_leftHandSideExpression=new RewriteRuleSubtreeStream(adaptor,"rule leftHandSideExpression");
		RewriteRuleSubtreeStream stream_assignmentOperator=new RewriteRuleSubtreeStream(adaptor,"rule assignmentOperator");
		RewriteRuleSubtreeStream stream_assignmentExpressionNoIn=new RewriteRuleSubtreeStream(adaptor,"rule assignmentExpressionNoIn");
		try { DebugEnterRule(GrammarFileName, "assignmentExpressionNoIn");
		DebugLocation(281, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 43)) { return retval; }
			// JavaScript.g3:282:5: ( conditionalExpressionNoIn |lhs= leftHandSideExpression ( SkipSpace )* op= assignmentOperator ( SkipSpace )* rhs= assignmentExpressionNoIn -> ^( BINARY_EXPR $op $lhs $rhs) )
			int alt135=2;
			try { DebugEnterDecision(135, decisionCanBacktrack[135]);
			try
			{
				alt135 = dfa135.Predict(input);
			}
			catch (NoViableAltException nvae)
			{
				DebugRecognitionException(nvae);
				throw;
			}
			} finally { DebugExitDecision(135); }
			switch (alt135)
			{
			case 1:
				DebugEnterAlt(1);
				// JavaScript.g3:282:7: conditionalExpressionNoIn
				{
				root_0 = (CommonTree)adaptor.Nil();

				DebugLocation(282, 7);
				PushFollow(Follow._conditionalExpressionNoIn_in_assignmentExpressionNoIn2400);
				conditionalExpressionNoIn231=conditionalExpressionNoIn();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) adaptor.AddChild(root_0, conditionalExpressionNoIn231.Tree);

				}
				break;
			case 2:
				DebugEnterAlt(2);
				// JavaScript.g3:283:7: lhs= leftHandSideExpression ( SkipSpace )* op= assignmentOperator ( SkipSpace )* rhs= assignmentExpressionNoIn
				{
				DebugLocation(283, 10);
				PushFollow(Follow._leftHandSideExpression_in_assignmentExpressionNoIn2410);
				lhs=leftHandSideExpression();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_leftHandSideExpression.Add(lhs.Tree);
				DebugLocation(283, 34);
				// JavaScript.g3:283:34: ( SkipSpace )*
				try { DebugEnterSubRule(133);
				while (true)
				{
					int alt133=2;
					try { DebugEnterDecision(133, decisionCanBacktrack[133]);
					int LA133_0 = input.LA(1);

					if ((LA133_0==SkipSpace))
					{
						alt133=1;
					}


					} finally { DebugExitDecision(133); }
					switch ( alt133 )
					{
					case 1:
						DebugEnterAlt(1);
						// JavaScript.g3:283:34: SkipSpace
						{
						DebugLocation(283, 34);
						SkipSpace232=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_assignmentExpressionNoIn2412); if (state.failed) return retval;
						if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace232);


						}
						break;

					default:
						goto loop133;
					}
				}

				loop133:
					;

				} finally { DebugExitSubRule(133); }

				DebugLocation(283, 47);
				PushFollow(Follow._assignmentOperator_in_assignmentExpressionNoIn2417);
				op=assignmentOperator();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_assignmentOperator.Add(op.Tree);
				DebugLocation(283, 67);
				// JavaScript.g3:283:67: ( SkipSpace )*
				try { DebugEnterSubRule(134);
				while (true)
				{
					int alt134=2;
					try { DebugEnterDecision(134, decisionCanBacktrack[134]);
					int LA134_0 = input.LA(1);

					if ((LA134_0==SkipSpace))
					{
						alt134=1;
					}


					} finally { DebugExitDecision(134); }
					switch ( alt134 )
					{
					case 1:
						DebugEnterAlt(1);
						// JavaScript.g3:283:67: SkipSpace
						{
						DebugLocation(283, 67);
						SkipSpace233=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_assignmentExpressionNoIn2419); if (state.failed) return retval;
						if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace233);


						}
						break;

					default:
						goto loop134;
					}
				}

				loop134:
					;

				} finally { DebugExitSubRule(134); }

				DebugLocation(283, 81);
				PushFollow(Follow._assignmentExpressionNoIn_in_assignmentExpressionNoIn2424);
				rhs=assignmentExpressionNoIn();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_assignmentExpressionNoIn.Add(rhs.Tree);


				{
				// AST REWRITE
				// elements: op, lhs, rhs
				// token labels: 
				// rule labels: op, lhs, rhs, retval
				// token list labels: 
				// rule list labels: 
				// wildcard labels: 
				if ( state.backtracking == 0 ) {
				retval.Tree = root_0;
				RewriteRuleSubtreeStream stream_op=new RewriteRuleSubtreeStream(adaptor,"rule op",op!=null?op.Tree:null);
				RewriteRuleSubtreeStream stream_lhs=new RewriteRuleSubtreeStream(adaptor,"rule lhs",lhs!=null?lhs.Tree:null);
				RewriteRuleSubtreeStream stream_rhs=new RewriteRuleSubtreeStream(adaptor,"rule rhs",rhs!=null?rhs.Tree:null);
				RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

				root_0 = (CommonTree)adaptor.Nil();
				// 284:9: -> ^( BINARY_EXPR $op $lhs $rhs)
				{
					DebugLocation(284, 12);
					// JavaScript.g3:284:12: ^( BINARY_EXPR $op $lhs $rhs)
					{
					CommonTree root_1 = (CommonTree)adaptor.Nil();
					DebugLocation(284, 14);
					root_1 = (CommonTree)adaptor.BecomeRoot((CommonTree)adaptor.Create(BINARY_EXPR, "BINARY_EXPR"), root_1);

					DebugLocation(284, 27);
					adaptor.AddChild(root_1, stream_op.NextTree());
					DebugLocation(284, 31);
					adaptor.AddChild(root_1, stream_lhs.NextTree());
					DebugLocation(284, 36);
					adaptor.AddChild(root_1, stream_rhs.NextTree());

					adaptor.AddChild(root_0, root_1);
					}

				}

				retval.Tree = root_0;
				}
				}

				}
				break;

			}
			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("assignmentExpressionNoIn", 43);
			LeaveRule("assignmentExpressionNoIn", 43);
			Leave_assignmentExpressionNoIn();
			if (state.backtracking > 0) { Memoize(input, 43, assignmentExpressionNoIn_StartIndex); }
		}
		DebugLocation(285, 4);
		} finally { DebugExitRule(GrammarFileName, "assignmentExpressionNoIn"); }
		return retval;

	}
	// $ANTLR end "assignmentExpressionNoIn"

	public class assignmentOperator_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_assignmentOperator();
	partial void Leave_assignmentOperator();

	// $ANTLR start "assignmentOperator"
	// JavaScript.g3:287:1: assignmentOperator : ( ASN | MUL_ASN | DIV_ASN | MOD_ASN | PLUS_ASN | MINUS_ASN | SHL_ASN | SHR_ASN | USHR_ASN | BIT_AND_ASN | BIT_XOR_ASN | BIT_OR_ASN );
	[GrammarRule("assignmentOperator")]
	private JavaScriptParser.assignmentOperator_return assignmentOperator()
	{
		Enter_assignmentOperator();
		EnterRule("assignmentOperator", 44);
		TraceIn("assignmentOperator", 44);
		JavaScriptParser.assignmentOperator_return retval = new JavaScriptParser.assignmentOperator_return();
		retval.Start = (CommonToken)input.LT(1);
		int assignmentOperator_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken set234=null;

		CommonTree set234_tree=null;

		try { DebugEnterRule(GrammarFileName, "assignmentOperator");
		DebugLocation(287, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 44)) { return retval; }
			// JavaScript.g3:288:5: ( ASN | MUL_ASN | DIV_ASN | MOD_ASN | PLUS_ASN | MINUS_ASN | SHL_ASN | SHR_ASN | USHR_ASN | BIT_AND_ASN | BIT_XOR_ASN | BIT_OR_ASN )
			DebugEnterAlt(1);
			// JavaScript.g3:
			{
			root_0 = (CommonTree)adaptor.Nil();

			DebugLocation(288, 5);
			set234=(CommonToken)input.LT(1);
			if (input.LA(1)==ASN||input.LA(1)==BIT_AND_ASN||input.LA(1)==BIT_OR_ASN||input.LA(1)==BIT_XOR_ASN||input.LA(1)==DIV_ASN||input.LA(1)==MINUS_ASN||input.LA(1)==MOD_ASN||input.LA(1)==MUL_ASN||input.LA(1)==PLUS_ASN||input.LA(1)==SHL_ASN||input.LA(1)==SHR_ASN||input.LA(1)==USHR_ASN)
			{
				input.Consume();
				if ( state.backtracking == 0 ) adaptor.AddChild(root_0, (CommonTree)adaptor.Create(set234));
				state.errorRecovery=false;state.failed=false;
			}
			else
			{
				if (state.backtracking>0) {state.failed=true; return retval;}
				MismatchedSetException mse = new MismatchedSetException(null,input);
				DebugRecognitionException(mse);
				throw mse;
			}


			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("assignmentOperator", 44);
			LeaveRule("assignmentOperator", 44);
			Leave_assignmentOperator();
			if (state.backtracking > 0) { Memoize(input, 44, assignmentOperator_StartIndex); }
		}
		DebugLocation(300, 4);
		} finally { DebugExitRule(GrammarFileName, "assignmentOperator"); }
		return retval;

	}
	// $ANTLR end "assignmentOperator"

	public class leftHandSideExpression_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_leftHandSideExpression();
	partial void Leave_leftHandSideExpression();

	// $ANTLR start "leftHandSideExpression"
	// JavaScript.g3:302:1: leftHandSideExpression : ( callExpression | newExpression );
	[GrammarRule("leftHandSideExpression")]
	private JavaScriptParser.leftHandSideExpression_return leftHandSideExpression()
	{
		Enter_leftHandSideExpression();
		EnterRule("leftHandSideExpression", 45);
		TraceIn("leftHandSideExpression", 45);
		JavaScriptParser.leftHandSideExpression_return retval = new JavaScriptParser.leftHandSideExpression_return();
		retval.Start = (CommonToken)input.LT(1);
		int leftHandSideExpression_StartIndex = input.Index;
		CommonTree root_0 = null;

		JavaScriptParser.callExpression_return callExpression235 = default(JavaScriptParser.callExpression_return);
		JavaScriptParser.newExpression_return newExpression236 = default(JavaScriptParser.newExpression_return);


		try { DebugEnterRule(GrammarFileName, "leftHandSideExpression");
		DebugLocation(302, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 45)) { return retval; }
			// JavaScript.g3:303:5: ( callExpression | newExpression )
			int alt136=2;
			try { DebugEnterDecision(136, decisionCanBacktrack[136]);
			try
			{
				alt136 = dfa136.Predict(input);
			}
			catch (NoViableAltException nvae)
			{
				DebugRecognitionException(nvae);
				throw;
			}
			} finally { DebugExitDecision(136); }
			switch (alt136)
			{
			case 1:
				DebugEnterAlt(1);
				// JavaScript.g3:303:7: callExpression
				{
				root_0 = (CommonTree)adaptor.Nil();

				DebugLocation(303, 7);
				PushFollow(Follow._callExpression_in_leftHandSideExpression2569);
				callExpression235=callExpression();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) adaptor.AddChild(root_0, callExpression235.Tree);

				}
				break;
			case 2:
				DebugEnterAlt(2);
				// JavaScript.g3:304:7: newExpression
				{
				root_0 = (CommonTree)adaptor.Nil();

				DebugLocation(304, 7);
				PushFollow(Follow._newExpression_in_leftHandSideExpression2577);
				newExpression236=newExpression();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) adaptor.AddChild(root_0, newExpression236.Tree);

				}
				break;

			}
			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("leftHandSideExpression", 45);
			LeaveRule("leftHandSideExpression", 45);
			Leave_leftHandSideExpression();
			if (state.backtracking > 0) { Memoize(input, 45, leftHandSideExpression_StartIndex); }
		}
		DebugLocation(305, 4);
		} finally { DebugExitRule(GrammarFileName, "leftHandSideExpression"); }
		return retval;

	}
	// $ANTLR end "leftHandSideExpression"

	public class newExpression_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_newExpression();
	partial void Leave_newExpression();

	// $ANTLR start "newExpression"
	// JavaScript.g3:307:1: newExpression : ( memberExpression | 'new' ( SkipSpace )* newExpression );
	[GrammarRule("newExpression")]
	private JavaScriptParser.newExpression_return newExpression()
	{
		Enter_newExpression();
		EnterRule("newExpression", 46);
		TraceIn("newExpression", 46);
		JavaScriptParser.newExpression_return retval = new JavaScriptParser.newExpression_return();
		retval.Start = (CommonToken)input.LT(1);
		int newExpression_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken string_literal238=null;
		CommonToken SkipSpace239=null;
		JavaScriptParser.memberExpression_return memberExpression237 = default(JavaScriptParser.memberExpression_return);
		JavaScriptParser.newExpression_return newExpression240 = default(JavaScriptParser.newExpression_return);

		CommonTree string_literal238_tree=null;
		CommonTree SkipSpace239_tree=null;

		try { DebugEnterRule(GrammarFileName, "newExpression");
		DebugLocation(307, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 46)) { return retval; }
			// JavaScript.g3:308:5: ( memberExpression | 'new' ( SkipSpace )* newExpression )
			int alt138=2;
			try { DebugEnterDecision(138, decisionCanBacktrack[138]);
			try
			{
				alt138 = dfa138.Predict(input);
			}
			catch (NoViableAltException nvae)
			{
				DebugRecognitionException(nvae);
				throw;
			}
			} finally { DebugExitDecision(138); }
			switch (alt138)
			{
			case 1:
				DebugEnterAlt(1);
				// JavaScript.g3:308:7: memberExpression
				{
				root_0 = (CommonTree)adaptor.Nil();

				DebugLocation(308, 7);
				PushFollow(Follow._memberExpression_in_newExpression2594);
				memberExpression237=memberExpression();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) adaptor.AddChild(root_0, memberExpression237.Tree);

				}
				break;
			case 2:
				DebugEnterAlt(2);
				// JavaScript.g3:309:7: 'new' ( SkipSpace )* newExpression
				{
				root_0 = (CommonTree)adaptor.Nil();

				DebugLocation(309, 7);
				string_literal238=(CommonToken)Match(input,NEW,Follow._NEW_in_newExpression2602); if (state.failed) return retval;
				if ( state.backtracking==0 ) {
				string_literal238_tree = (CommonTree)adaptor.Create(string_literal238);
				adaptor.AddChild(root_0, string_literal238_tree);
				}
				DebugLocation(309, 22);
				// JavaScript.g3:309:22: ( SkipSpace )*
				try { DebugEnterSubRule(137);
				while (true)
				{
					int alt137=2;
					try { DebugEnterDecision(137, decisionCanBacktrack[137]);
					int LA137_0 = input.LA(1);

					if ((LA137_0==SkipSpace))
					{
						alt137=1;
					}


					} finally { DebugExitDecision(137); }
					switch ( alt137 )
					{
					case 1:
						DebugEnterAlt(1);
						// JavaScript.g3:309:22: SkipSpace
						{
						DebugLocation(309, 22);
						SkipSpace239=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_newExpression2604); if (state.failed) return retval;

						}
						break;

					default:
						goto loop137;
					}
				}

				loop137:
					;

				} finally { DebugExitSubRule(137); }

				DebugLocation(309, 25);
				PushFollow(Follow._newExpression_in_newExpression2608);
				newExpression240=newExpression();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) adaptor.AddChild(root_0, newExpression240.Tree);

				}
				break;

			}
			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("newExpression", 46);
			LeaveRule("newExpression", 46);
			Leave_newExpression();
			if (state.backtracking > 0) { Memoize(input, 46, newExpression_StartIndex); }
		}
		DebugLocation(310, 4);
		} finally { DebugExitRule(GrammarFileName, "newExpression"); }
		return retval;

	}
	// $ANTLR end "newExpression"

	public class memberExpression_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_memberExpression();
	partial void Leave_memberExpression();

	// $ANTLR start "memberExpression"
	// JavaScript.g3:312:1: memberExpression : (lhs= memberExpressionLHS -> $lhs) ( ( SkipSpace )* rhs= memberExpressionSuffix -> ^( ACCESSOR_EXPR $memberExpression $rhs) )* ;
	[GrammarRule("memberExpression")]
	private JavaScriptParser.memberExpression_return memberExpression()
	{
		Enter_memberExpression();
		EnterRule("memberExpression", 47);
		TraceIn("memberExpression", 47);
		JavaScriptParser.memberExpression_return retval = new JavaScriptParser.memberExpression_return();
		retval.Start = (CommonToken)input.LT(1);
		int memberExpression_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken SkipSpace241=null;
		JavaScriptParser.memberExpressionLHS_return lhs = default(JavaScriptParser.memberExpressionLHS_return);
		JavaScriptParser.memberExpressionSuffix_return rhs = default(JavaScriptParser.memberExpressionSuffix_return);

		CommonTree SkipSpace241_tree=null;
		RewriteRuleITokenStream stream_SkipSpace=new RewriteRuleITokenStream(adaptor,"token SkipSpace");
		RewriteRuleSubtreeStream stream_memberExpressionLHS=new RewriteRuleSubtreeStream(adaptor,"rule memberExpressionLHS");
		RewriteRuleSubtreeStream stream_memberExpressionSuffix=new RewriteRuleSubtreeStream(adaptor,"rule memberExpressionSuffix");
		try { DebugEnterRule(GrammarFileName, "memberExpression");
		DebugLocation(312, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 47)) { return retval; }
			// JavaScript.g3:313:5: ( (lhs= memberExpressionLHS -> $lhs) ( ( SkipSpace )* rhs= memberExpressionSuffix -> ^( ACCESSOR_EXPR $memberExpression $rhs) )* )
			DebugEnterAlt(1);
			// JavaScript.g3:313:7: (lhs= memberExpressionLHS -> $lhs) ( ( SkipSpace )* rhs= memberExpressionSuffix -> ^( ACCESSOR_EXPR $memberExpression $rhs) )*
			{
			DebugLocation(313, 7);
			// JavaScript.g3:313:7: (lhs= memberExpressionLHS -> $lhs)
			DebugEnterAlt(1);
			// JavaScript.g3:313:8: lhs= memberExpressionLHS
			{
			DebugLocation(313, 11);
			PushFollow(Follow._memberExpressionLHS_in_memberExpression2628);
			lhs=memberExpressionLHS();
			PopFollow();
			if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_memberExpressionLHS.Add(lhs.Tree);


			{
			// AST REWRITE
			// elements: lhs
			// token labels: 
			// rule labels: lhs, retval
			// token list labels: 
			// rule list labels: 
			// wildcard labels: 
			if ( state.backtracking == 0 ) {
			retval.Tree = root_0;
			RewriteRuleSubtreeStream stream_lhs=new RewriteRuleSubtreeStream(adaptor,"rule lhs",lhs!=null?lhs.Tree:null);
			RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

			root_0 = (CommonTree)adaptor.Nil();
			// 313:32: -> $lhs
			{
				DebugLocation(313, 36);
				adaptor.AddChild(root_0, stream_lhs.NextTree());

			}

			retval.Tree = root_0;
			}
			}

			}

			DebugLocation(314, 9);
			// JavaScript.g3:314:9: ( ( SkipSpace )* rhs= memberExpressionSuffix -> ^( ACCESSOR_EXPR $memberExpression $rhs) )*
			try { DebugEnterSubRule(140);
			while (true)
			{
				int alt140=2;
				try { DebugEnterDecision(140, decisionCanBacktrack[140]);
				try
				{
					alt140 = dfa140.Predict(input);
				}
				catch (NoViableAltException nvae)
				{
					DebugRecognitionException(nvae);
					throw;
				}
				} finally { DebugExitDecision(140); }
				switch ( alt140 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:314:10: ( SkipSpace )* rhs= memberExpressionSuffix
					{
					DebugLocation(314, 10);
					// JavaScript.g3:314:10: ( SkipSpace )*
					try { DebugEnterSubRule(139);
					while (true)
					{
						int alt139=2;
						try { DebugEnterDecision(139, decisionCanBacktrack[139]);
						int LA139_0 = input.LA(1);

						if ((LA139_0==SkipSpace))
						{
							alt139=1;
						}


						} finally { DebugExitDecision(139); }
						switch ( alt139 )
						{
						case 1:
							DebugEnterAlt(1);
							// JavaScript.g3:314:10: SkipSpace
							{
							DebugLocation(314, 10);
							SkipSpace241=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_memberExpression2645); if (state.failed) return retval;
							if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace241);


							}
							break;

						default:
							goto loop139;
						}
					}

					loop139:
						;

					} finally { DebugExitSubRule(139); }

					DebugLocation(314, 24);
					PushFollow(Follow._memberExpressionSuffix_in_memberExpression2650);
					rhs=memberExpressionSuffix();
					PopFollow();
					if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_memberExpressionSuffix.Add(rhs.Tree);


					{
					// AST REWRITE
					// elements: memberExpression, rhs
					// token labels: 
					// rule labels: rhs, retval
					// token list labels: 
					// rule list labels: 
					// wildcard labels: 
					if ( state.backtracking == 0 ) {
					retval.Tree = root_0;
					RewriteRuleSubtreeStream stream_rhs=new RewriteRuleSubtreeStream(adaptor,"rule rhs",rhs!=null?rhs.Tree:null);
					RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

					root_0 = (CommonTree)adaptor.Nil();
					// 314:48: -> ^( ACCESSOR_EXPR $memberExpression $rhs)
					{
						DebugLocation(314, 51);
						// JavaScript.g3:314:51: ^( ACCESSOR_EXPR $memberExpression $rhs)
						{
						CommonTree root_1 = (CommonTree)adaptor.Nil();
						DebugLocation(314, 53);
						root_1 = (CommonTree)adaptor.BecomeRoot((CommonTree)adaptor.Create(ACCESSOR_EXPR, "ACCESSOR_EXPR"), root_1);

						DebugLocation(314, 68);
						adaptor.AddChild(root_1, stream_retval.NextTree());
						DebugLocation(314, 86);
						adaptor.AddChild(root_1, stream_rhs.NextTree());

						adaptor.AddChild(root_0, root_1);
						}

					}

					retval.Tree = root_0;
					}
					}

					}
					break;

				default:
					goto loop140;
				}
			}

			loop140:
				;

			} finally { DebugExitSubRule(140); }


			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("memberExpression", 47);
			LeaveRule("memberExpression", 47);
			Leave_memberExpression();
			if (state.backtracking > 0) { Memoize(input, 47, memberExpression_StartIndex); }
		}
		DebugLocation(315, 4);
		} finally { DebugExitRule(GrammarFileName, "memberExpression"); }
		return retval;

	}
	// $ANTLR end "memberExpression"

	public class memberExpressionLHS_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_memberExpressionLHS();
	partial void Leave_memberExpressionLHS();

	// $ANTLR start "memberExpressionLHS"
	// JavaScript.g3:317:1: memberExpressionLHS : ( primaryExpression | functionExpression | newObjectExpression );
	[GrammarRule("memberExpressionLHS")]
	private JavaScriptParser.memberExpressionLHS_return memberExpressionLHS()
	{
		Enter_memberExpressionLHS();
		EnterRule("memberExpressionLHS", 48);
		TraceIn("memberExpressionLHS", 48);
		JavaScriptParser.memberExpressionLHS_return retval = new JavaScriptParser.memberExpressionLHS_return();
		retval.Start = (CommonToken)input.LT(1);
		int memberExpressionLHS_StartIndex = input.Index;
		CommonTree root_0 = null;

		JavaScriptParser.primaryExpression_return primaryExpression242 = default(JavaScriptParser.primaryExpression_return);
		JavaScriptParser.functionExpression_return functionExpression243 = default(JavaScriptParser.functionExpression_return);
		JavaScriptParser.newObjectExpression_return newObjectExpression244 = default(JavaScriptParser.newObjectExpression_return);


		try { DebugEnterRule(GrammarFileName, "memberExpressionLHS");
		DebugLocation(317, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 48)) { return retval; }
			// JavaScript.g3:318:5: ( primaryExpression | functionExpression | newObjectExpression )
			int alt141=3;
			try { DebugEnterDecision(141, decisionCanBacktrack[141]);
			switch (input.LA(1))
			{
			case BoolLiteral:
			case FALSE:
			case IMPORT_START:
			case Identifier:
			case NULL:
			case NumericLiteral:
			case RegularExpressionLiteral:
			case StringLiteral:
			case THIS:
			case 136:
			case 141:
			case 153:
				{
				alt141=1;
				}
				break;
			case 148:
				{
				alt141=2;
				}
				break;
			case NEW:
				{
				alt141=3;
				}
				break;
			default:
				{
					if (state.backtracking>0) {state.failed=true; return retval;}
					NoViableAltException nvae = new NoViableAltException("", 141, 0, input);

					DebugRecognitionException(nvae);
					throw nvae;
				}
			}

			} finally { DebugExitDecision(141); }
			switch (alt141)
			{
			case 1:
				DebugEnterAlt(1);
				// JavaScript.g3:318:7: primaryExpression
				{
				root_0 = (CommonTree)adaptor.Nil();

				DebugLocation(318, 7);
				PushFollow(Follow._primaryExpression_in_memberExpressionLHS2682);
				primaryExpression242=primaryExpression();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) adaptor.AddChild(root_0, primaryExpression242.Tree);

				}
				break;
			case 2:
				DebugEnterAlt(2);
				// JavaScript.g3:319:7: functionExpression
				{
				root_0 = (CommonTree)adaptor.Nil();

				DebugLocation(319, 7);
				PushFollow(Follow._functionExpression_in_memberExpressionLHS2690);
				functionExpression243=functionExpression();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) adaptor.AddChild(root_0, functionExpression243.Tree);

				}
				break;
			case 3:
				DebugEnterAlt(3);
				// JavaScript.g3:320:7: newObjectExpression
				{
				root_0 = (CommonTree)adaptor.Nil();

				DebugLocation(320, 7);
				PushFollow(Follow._newObjectExpression_in_memberExpressionLHS2698);
				newObjectExpression244=newObjectExpression();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) adaptor.AddChild(root_0, newObjectExpression244.Tree);

				}
				break;

			}
			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("memberExpressionLHS", 48);
			LeaveRule("memberExpressionLHS", 48);
			Leave_memberExpressionLHS();
			if (state.backtracking > 0) { Memoize(input, 48, memberExpressionLHS_StartIndex); }
		}
		DebugLocation(321, 4);
		} finally { DebugExitRule(GrammarFileName, "memberExpressionLHS"); }
		return retval;

	}
	// $ANTLR end "memberExpressionLHS"

	public class newObjectExpression_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_newObjectExpression();
	partial void Leave_newObjectExpression();

	// $ANTLR start "newObjectExpression"
	// JavaScript.g3:323:1: newObjectExpression : NEW ( SkipSpace )* memb= memberExpression ( SkipSpace )* args= arguments -> ^( NEW_OBJ_EXPR $memb $args) ;
	[GrammarRule("newObjectExpression")]
	private JavaScriptParser.newObjectExpression_return newObjectExpression()
	{
		Enter_newObjectExpression();
		EnterRule("newObjectExpression", 49);
		TraceIn("newObjectExpression", 49);
		JavaScriptParser.newObjectExpression_return retval = new JavaScriptParser.newObjectExpression_return();
		retval.Start = (CommonToken)input.LT(1);
		int newObjectExpression_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken NEW245=null;
		CommonToken SkipSpace246=null;
		CommonToken SkipSpace247=null;
		JavaScriptParser.memberExpression_return memb = default(JavaScriptParser.memberExpression_return);
		JavaScriptParser.arguments_return args = default(JavaScriptParser.arguments_return);

		CommonTree NEW245_tree=null;
		CommonTree SkipSpace246_tree=null;
		CommonTree SkipSpace247_tree=null;
		RewriteRuleITokenStream stream_NEW=new RewriteRuleITokenStream(adaptor,"token NEW");
		RewriteRuleITokenStream stream_SkipSpace=new RewriteRuleITokenStream(adaptor,"token SkipSpace");
		RewriteRuleSubtreeStream stream_memberExpression=new RewriteRuleSubtreeStream(adaptor,"rule memberExpression");
		RewriteRuleSubtreeStream stream_arguments=new RewriteRuleSubtreeStream(adaptor,"rule arguments");
		try { DebugEnterRule(GrammarFileName, "newObjectExpression");
		DebugLocation(323, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 49)) { return retval; }
			// JavaScript.g3:324:5: ( NEW ( SkipSpace )* memb= memberExpression ( SkipSpace )* args= arguments -> ^( NEW_OBJ_EXPR $memb $args) )
			DebugEnterAlt(1);
			// JavaScript.g3:324:7: NEW ( SkipSpace )* memb= memberExpression ( SkipSpace )* args= arguments
			{
			DebugLocation(324, 7);
			NEW245=(CommonToken)Match(input,NEW,Follow._NEW_in_newObjectExpression2715); if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_NEW.Add(NEW245);

			DebugLocation(324, 11);
			// JavaScript.g3:324:11: ( SkipSpace )*
			try { DebugEnterSubRule(142);
			while (true)
			{
				int alt142=2;
				try { DebugEnterDecision(142, decisionCanBacktrack[142]);
				int LA142_0 = input.LA(1);

				if ((LA142_0==SkipSpace))
				{
					alt142=1;
				}


				} finally { DebugExitDecision(142); }
				switch ( alt142 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:324:11: SkipSpace
					{
					DebugLocation(324, 11);
					SkipSpace246=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_newObjectExpression2717); if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace246);


					}
					break;

				default:
					goto loop142;
				}
			}

			loop142:
				;

			} finally { DebugExitSubRule(142); }

			DebugLocation(324, 26);
			PushFollow(Follow._memberExpression_in_newObjectExpression2722);
			memb=memberExpression();
			PopFollow();
			if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_memberExpression.Add(memb.Tree);
			DebugLocation(324, 44);
			// JavaScript.g3:324:44: ( SkipSpace )*
			try { DebugEnterSubRule(143);
			while (true)
			{
				int alt143=2;
				try { DebugEnterDecision(143, decisionCanBacktrack[143]);
				int LA143_0 = input.LA(1);

				if ((LA143_0==SkipSpace))
				{
					alt143=1;
				}


				} finally { DebugExitDecision(143); }
				switch ( alt143 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:324:44: SkipSpace
					{
					DebugLocation(324, 44);
					SkipSpace247=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_newObjectExpression2724); if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace247);


					}
					break;

				default:
					goto loop143;
				}
			}

			loop143:
				;

			} finally { DebugExitSubRule(143); }

			DebugLocation(324, 59);
			PushFollow(Follow._arguments_in_newObjectExpression2729);
			args=arguments();
			PopFollow();
			if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_arguments.Add(args.Tree);


			{
			// AST REWRITE
			// elements: memb, args
			// token labels: 
			// rule labels: memb, args, retval
			// token list labels: 
			// rule list labels: 
			// wildcard labels: 
			if ( state.backtracking == 0 ) {
			retval.Tree = root_0;
			RewriteRuleSubtreeStream stream_memb=new RewriteRuleSubtreeStream(adaptor,"rule memb",memb!=null?memb.Tree:null);
			RewriteRuleSubtreeStream stream_args=new RewriteRuleSubtreeStream(adaptor,"rule args",args!=null?args.Tree:null);
			RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

			root_0 = (CommonTree)adaptor.Nil();
			// 325:9: -> ^( NEW_OBJ_EXPR $memb $args)
			{
				DebugLocation(325, 12);
				// JavaScript.g3:325:12: ^( NEW_OBJ_EXPR $memb $args)
				{
				CommonTree root_1 = (CommonTree)adaptor.Nil();
				DebugLocation(325, 14);
				root_1 = (CommonTree)adaptor.BecomeRoot((CommonTree)adaptor.Create(NEW_OBJ_EXPR, "NEW_OBJ_EXPR"), root_1);

				DebugLocation(325, 28);
				adaptor.AddChild(root_1, stream_memb.NextTree());
				DebugLocation(325, 34);
				adaptor.AddChild(root_1, stream_args.NextTree());

				adaptor.AddChild(root_0, root_1);
				}

			}

			retval.Tree = root_0;
			}
			}

			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("newObjectExpression", 49);
			LeaveRule("newObjectExpression", 49);
			Leave_newObjectExpression();
			if (state.backtracking > 0) { Memoize(input, 49, newObjectExpression_StartIndex); }
		}
		DebugLocation(326, 4);
		} finally { DebugExitRule(GrammarFileName, "newObjectExpression"); }
		return retval;

	}
	// $ANTLR end "newObjectExpression"

	public class memberExpressionSuffix_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_memberExpressionSuffix();
	partial void Leave_memberExpressionSuffix();

	// $ANTLR start "memberExpressionSuffix"
	// JavaScript.g3:328:1: memberExpressionSuffix : ( indexSuffix | propertyReferenceSuffix );
	[GrammarRule("memberExpressionSuffix")]
	private JavaScriptParser.memberExpressionSuffix_return memberExpressionSuffix()
	{
		Enter_memberExpressionSuffix();
		EnterRule("memberExpressionSuffix", 50);
		TraceIn("memberExpressionSuffix", 50);
		JavaScriptParser.memberExpressionSuffix_return retval = new JavaScriptParser.memberExpressionSuffix_return();
		retval.Start = (CommonToken)input.LT(1);
		int memberExpressionSuffix_StartIndex = input.Index;
		CommonTree root_0 = null;

		JavaScriptParser.indexSuffix_return indexSuffix248 = default(JavaScriptParser.indexSuffix_return);
		JavaScriptParser.propertyReferenceSuffix_return propertyReferenceSuffix249 = default(JavaScriptParser.propertyReferenceSuffix_return);


		try { DebugEnterRule(GrammarFileName, "memberExpressionSuffix");
		DebugLocation(328, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 50)) { return retval; }
			// JavaScript.g3:329:5: ( indexSuffix | propertyReferenceSuffix )
			int alt144=2;
			try { DebugEnterDecision(144, decisionCanBacktrack[144]);
			int LA144_0 = input.LA(1);

			if ((LA144_0==141))
			{
				alt144=1;
			}
			else if ((LA144_0==138))
			{
				alt144=2;
			}
			else
			{
				if (state.backtracking>0) {state.failed=true; return retval;}
				NoViableAltException nvae = new NoViableAltException("", 144, 0, input);

				DebugRecognitionException(nvae);
				throw nvae;
			}
			} finally { DebugExitDecision(144); }
			switch (alt144)
			{
			case 1:
				DebugEnterAlt(1);
				// JavaScript.g3:329:7: indexSuffix
				{
				root_0 = (CommonTree)adaptor.Nil();

				DebugLocation(329, 7);
				PushFollow(Follow._indexSuffix_in_memberExpressionSuffix2766);
				indexSuffix248=indexSuffix();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) adaptor.AddChild(root_0, indexSuffix248.Tree);

				}
				break;
			case 2:
				DebugEnterAlt(2);
				// JavaScript.g3:330:7: propertyReferenceSuffix
				{
				root_0 = (CommonTree)adaptor.Nil();

				DebugLocation(330, 7);
				PushFollow(Follow._propertyReferenceSuffix_in_memberExpressionSuffix2774);
				propertyReferenceSuffix249=propertyReferenceSuffix();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) adaptor.AddChild(root_0, propertyReferenceSuffix249.Tree);

				}
				break;

			}
			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("memberExpressionSuffix", 50);
			LeaveRule("memberExpressionSuffix", 50);
			Leave_memberExpressionSuffix();
			if (state.backtracking > 0) { Memoize(input, 50, memberExpressionSuffix_StartIndex); }
		}
		DebugLocation(331, 4);
		} finally { DebugExitRule(GrammarFileName, "memberExpressionSuffix"); }
		return retval;

	}
	// $ANTLR end "memberExpressionSuffix"

	public class callExpression_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_callExpression();
	partial void Leave_callExpression();

	// $ANTLR start "callExpression"
	// JavaScript.g3:333:1: callExpression : (lhs= methodCallExpression -> $lhs) ( ( SkipSpace )* rhs= callExpressionSuffix -> ^( ACCESSOR_EXPR $callExpression $rhs) )* ;
	[GrammarRule("callExpression")]
	private JavaScriptParser.callExpression_return callExpression()
	{
		Enter_callExpression();
		EnterRule("callExpression", 51);
		TraceIn("callExpression", 51);
		JavaScriptParser.callExpression_return retval = new JavaScriptParser.callExpression_return();
		retval.Start = (CommonToken)input.LT(1);
		int callExpression_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken SkipSpace250=null;
		JavaScriptParser.methodCallExpression_return lhs = default(JavaScriptParser.methodCallExpression_return);
		JavaScriptParser.callExpressionSuffix_return rhs = default(JavaScriptParser.callExpressionSuffix_return);

		CommonTree SkipSpace250_tree=null;
		RewriteRuleITokenStream stream_SkipSpace=new RewriteRuleITokenStream(adaptor,"token SkipSpace");
		RewriteRuleSubtreeStream stream_methodCallExpression=new RewriteRuleSubtreeStream(adaptor,"rule methodCallExpression");
		RewriteRuleSubtreeStream stream_callExpressionSuffix=new RewriteRuleSubtreeStream(adaptor,"rule callExpressionSuffix");
		try { DebugEnterRule(GrammarFileName, "callExpression");
		DebugLocation(333, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 51)) { return retval; }
			// JavaScript.g3:334:5: ( (lhs= methodCallExpression -> $lhs) ( ( SkipSpace )* rhs= callExpressionSuffix -> ^( ACCESSOR_EXPR $callExpression $rhs) )* )
			DebugEnterAlt(1);
			// JavaScript.g3:334:7: (lhs= methodCallExpression -> $lhs) ( ( SkipSpace )* rhs= callExpressionSuffix -> ^( ACCESSOR_EXPR $callExpression $rhs) )*
			{
			DebugLocation(334, 7);
			// JavaScript.g3:334:7: (lhs= methodCallExpression -> $lhs)
			DebugEnterAlt(1);
			// JavaScript.g3:334:8: lhs= methodCallExpression
			{
			DebugLocation(334, 11);
			PushFollow(Follow._methodCallExpression_in_callExpression2794);
			lhs=methodCallExpression();
			PopFollow();
			if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_methodCallExpression.Add(lhs.Tree);


			{
			// AST REWRITE
			// elements: lhs
			// token labels: 
			// rule labels: lhs, retval
			// token list labels: 
			// rule list labels: 
			// wildcard labels: 
			if ( state.backtracking == 0 ) {
			retval.Tree = root_0;
			RewriteRuleSubtreeStream stream_lhs=new RewriteRuleSubtreeStream(adaptor,"rule lhs",lhs!=null?lhs.Tree:null);
			RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

			root_0 = (CommonTree)adaptor.Nil();
			// 334:33: -> $lhs
			{
				DebugLocation(334, 37);
				adaptor.AddChild(root_0, stream_lhs.NextTree());

			}

			retval.Tree = root_0;
			}
			}

			}

			DebugLocation(335, 9);
			// JavaScript.g3:335:9: ( ( SkipSpace )* rhs= callExpressionSuffix -> ^( ACCESSOR_EXPR $callExpression $rhs) )*
			try { DebugEnterSubRule(146);
			while (true)
			{
				int alt146=2;
				try { DebugEnterDecision(146, decisionCanBacktrack[146]);
				try
				{
					alt146 = dfa146.Predict(input);
				}
				catch (NoViableAltException nvae)
				{
					DebugRecognitionException(nvae);
					throw;
				}
				} finally { DebugExitDecision(146); }
				switch ( alt146 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:335:10: ( SkipSpace )* rhs= callExpressionSuffix
					{
					DebugLocation(335, 10);
					// JavaScript.g3:335:10: ( SkipSpace )*
					try { DebugEnterSubRule(145);
					while (true)
					{
						int alt145=2;
						try { DebugEnterDecision(145, decisionCanBacktrack[145]);
						int LA145_0 = input.LA(1);

						if ((LA145_0==SkipSpace))
						{
							alt145=1;
						}


						} finally { DebugExitDecision(145); }
						switch ( alt145 )
						{
						case 1:
							DebugEnterAlt(1);
							// JavaScript.g3:335:10: SkipSpace
							{
							DebugLocation(335, 10);
							SkipSpace250=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_callExpression2811); if (state.failed) return retval;
							if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace250);


							}
							break;

						default:
							goto loop145;
						}
					}

					loop145:
						;

					} finally { DebugExitSubRule(145); }

					DebugLocation(335, 24);
					PushFollow(Follow._callExpressionSuffix_in_callExpression2816);
					rhs=callExpressionSuffix();
					PopFollow();
					if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_callExpressionSuffix.Add(rhs.Tree);


					{
					// AST REWRITE
					// elements: callExpression, rhs
					// token labels: 
					// rule labels: rhs, retval
					// token list labels: 
					// rule list labels: 
					// wildcard labels: 
					if ( state.backtracking == 0 ) {
					retval.Tree = root_0;
					RewriteRuleSubtreeStream stream_rhs=new RewriteRuleSubtreeStream(adaptor,"rule rhs",rhs!=null?rhs.Tree:null);
					RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

					root_0 = (CommonTree)adaptor.Nil();
					// 335:46: -> ^( ACCESSOR_EXPR $callExpression $rhs)
					{
						DebugLocation(335, 49);
						// JavaScript.g3:335:49: ^( ACCESSOR_EXPR $callExpression $rhs)
						{
						CommonTree root_1 = (CommonTree)adaptor.Nil();
						DebugLocation(335, 51);
						root_1 = (CommonTree)adaptor.BecomeRoot((CommonTree)adaptor.Create(ACCESSOR_EXPR, "ACCESSOR_EXPR"), root_1);

						DebugLocation(335, 66);
						adaptor.AddChild(root_1, stream_retval.NextTree());
						DebugLocation(335, 82);
						adaptor.AddChild(root_1, stream_rhs.NextTree());

						adaptor.AddChild(root_0, root_1);
						}

					}

					retval.Tree = root_0;
					}
					}

					}
					break;

				default:
					goto loop146;
				}
			}

			loop146:
				;

			} finally { DebugExitSubRule(146); }


			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("callExpression", 51);
			LeaveRule("callExpression", 51);
			Leave_callExpression();
			if (state.backtracking > 0) { Memoize(input, 51, callExpression_StartIndex); }
		}
		DebugLocation(336, 4);
		} finally { DebugExitRule(GrammarFileName, "callExpression"); }
		return retval;

	}
	// $ANTLR end "callExpression"

	public class methodCallExpression_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_methodCallExpression();
	partial void Leave_methodCallExpression();

	// $ANTLR start "methodCallExpression"
	// JavaScript.g3:338:1: methodCallExpression : method= memberExpression ( SkipSpace )* args= arguments -> ^( METHOD_CALL $method $args) ;
	[GrammarRule("methodCallExpression")]
	private JavaScriptParser.methodCallExpression_return methodCallExpression()
	{
		Enter_methodCallExpression();
		EnterRule("methodCallExpression", 52);
		TraceIn("methodCallExpression", 52);
		JavaScriptParser.methodCallExpression_return retval = new JavaScriptParser.methodCallExpression_return();
		retval.Start = (CommonToken)input.LT(1);
		int methodCallExpression_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken SkipSpace251=null;
		JavaScriptParser.memberExpression_return method = default(JavaScriptParser.memberExpression_return);
		JavaScriptParser.arguments_return args = default(JavaScriptParser.arguments_return);

		CommonTree SkipSpace251_tree=null;
		RewriteRuleITokenStream stream_SkipSpace=new RewriteRuleITokenStream(adaptor,"token SkipSpace");
		RewriteRuleSubtreeStream stream_memberExpression=new RewriteRuleSubtreeStream(adaptor,"rule memberExpression");
		RewriteRuleSubtreeStream stream_arguments=new RewriteRuleSubtreeStream(adaptor,"rule arguments");
		try { DebugEnterRule(GrammarFileName, "methodCallExpression");
		DebugLocation(338, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 52)) { return retval; }
			// JavaScript.g3:339:5: (method= memberExpression ( SkipSpace )* args= arguments -> ^( METHOD_CALL $method $args) )
			DebugEnterAlt(1);
			// JavaScript.g3:339:9: method= memberExpression ( SkipSpace )* args= arguments
			{
			DebugLocation(339, 15);
			PushFollow(Follow._memberExpression_in_methodCallExpression2852);
			method=memberExpression();
			PopFollow();
			if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_memberExpression.Add(method.Tree);
			DebugLocation(339, 33);
			// JavaScript.g3:339:33: ( SkipSpace )*
			try { DebugEnterSubRule(147);
			while (true)
			{
				int alt147=2;
				try { DebugEnterDecision(147, decisionCanBacktrack[147]);
				int LA147_0 = input.LA(1);

				if ((LA147_0==SkipSpace))
				{
					alt147=1;
				}


				} finally { DebugExitDecision(147); }
				switch ( alt147 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:339:33: SkipSpace
					{
					DebugLocation(339, 33);
					SkipSpace251=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_methodCallExpression2854); if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace251);


					}
					break;

				default:
					goto loop147;
				}
			}

			loop147:
				;

			} finally { DebugExitSubRule(147); }

			DebugLocation(339, 48);
			PushFollow(Follow._arguments_in_methodCallExpression2859);
			args=arguments();
			PopFollow();
			if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_arguments.Add(args.Tree);


			{
			// AST REWRITE
			// elements: method, args
			// token labels: 
			// rule labels: method, args, retval
			// token list labels: 
			// rule list labels: 
			// wildcard labels: 
			if ( state.backtracking == 0 ) {
			retval.Tree = root_0;
			RewriteRuleSubtreeStream stream_method=new RewriteRuleSubtreeStream(adaptor,"rule method",method!=null?method.Tree:null);
			RewriteRuleSubtreeStream stream_args=new RewriteRuleSubtreeStream(adaptor,"rule args",args!=null?args.Tree:null);
			RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

			root_0 = (CommonTree)adaptor.Nil();
			// 340:9: -> ^( METHOD_CALL $method $args)
			{
				DebugLocation(340, 12);
				// JavaScript.g3:340:12: ^( METHOD_CALL $method $args)
				{
				CommonTree root_1 = (CommonTree)adaptor.Nil();
				DebugLocation(340, 14);
				root_1 = (CommonTree)adaptor.BecomeRoot((CommonTree)adaptor.Create(METHOD_CALL, "METHOD_CALL"), root_1);

				DebugLocation(340, 27);
				adaptor.AddChild(root_1, stream_method.NextTree());
				DebugLocation(340, 35);
				adaptor.AddChild(root_1, stream_args.NextTree());

				adaptor.AddChild(root_0, root_1);
				}

			}

			retval.Tree = root_0;
			}
			}

			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("methodCallExpression", 52);
			LeaveRule("methodCallExpression", 52);
			Leave_methodCallExpression();
			if (state.backtracking > 0) { Memoize(input, 52, methodCallExpression_StartIndex); }
		}
		DebugLocation(341, 4);
		} finally { DebugExitRule(GrammarFileName, "methodCallExpression"); }
		return retval;

	}
	// $ANTLR end "methodCallExpression"

	public class callExpressionSuffix_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_callExpressionSuffix();
	partial void Leave_callExpressionSuffix();

	// $ANTLR start "callExpressionSuffix"
	// JavaScript.g3:343:1: callExpressionSuffix : ( arguments | indexSuffix | propertyReferenceSuffix );
	[GrammarRule("callExpressionSuffix")]
	private JavaScriptParser.callExpressionSuffix_return callExpressionSuffix()
	{
		Enter_callExpressionSuffix();
		EnterRule("callExpressionSuffix", 53);
		TraceIn("callExpressionSuffix", 53);
		JavaScriptParser.callExpressionSuffix_return retval = new JavaScriptParser.callExpressionSuffix_return();
		retval.Start = (CommonToken)input.LT(1);
		int callExpressionSuffix_StartIndex = input.Index;
		CommonTree root_0 = null;

		JavaScriptParser.arguments_return arguments252 = default(JavaScriptParser.arguments_return);
		JavaScriptParser.indexSuffix_return indexSuffix253 = default(JavaScriptParser.indexSuffix_return);
		JavaScriptParser.propertyReferenceSuffix_return propertyReferenceSuffix254 = default(JavaScriptParser.propertyReferenceSuffix_return);


		try { DebugEnterRule(GrammarFileName, "callExpressionSuffix");
		DebugLocation(343, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 53)) { return retval; }
			// JavaScript.g3:344:5: ( arguments | indexSuffix | propertyReferenceSuffix )
			int alt148=3;
			try { DebugEnterDecision(148, decisionCanBacktrack[148]);
			switch (input.LA(1))
			{
			case 136:
				{
				alt148=1;
				}
				break;
			case 141:
				{
				alt148=2;
				}
				break;
			case 138:
				{
				alt148=3;
				}
				break;
			default:
				{
					if (state.backtracking>0) {state.failed=true; return retval;}
					NoViableAltException nvae = new NoViableAltException("", 148, 0, input);

					DebugRecognitionException(nvae);
					throw nvae;
				}
			}

			} finally { DebugExitDecision(148); }
			switch (alt148)
			{
			case 1:
				DebugEnterAlt(1);
				// JavaScript.g3:344:7: arguments
				{
				root_0 = (CommonTree)adaptor.Nil();

				DebugLocation(344, 7);
				PushFollow(Follow._arguments_in_callExpressionSuffix2896);
				arguments252=arguments();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) adaptor.AddChild(root_0, arguments252.Tree);

				}
				break;
			case 2:
				DebugEnterAlt(2);
				// JavaScript.g3:345:7: indexSuffix
				{
				root_0 = (CommonTree)adaptor.Nil();

				DebugLocation(345, 7);
				PushFollow(Follow._indexSuffix_in_callExpressionSuffix2904);
				indexSuffix253=indexSuffix();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) adaptor.AddChild(root_0, indexSuffix253.Tree);

				}
				break;
			case 3:
				DebugEnterAlt(3);
				// JavaScript.g3:346:7: propertyReferenceSuffix
				{
				root_0 = (CommonTree)adaptor.Nil();

				DebugLocation(346, 7);
				PushFollow(Follow._propertyReferenceSuffix_in_callExpressionSuffix2912);
				propertyReferenceSuffix254=propertyReferenceSuffix();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) adaptor.AddChild(root_0, propertyReferenceSuffix254.Tree);

				}
				break;

			}
			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("callExpressionSuffix", 53);
			LeaveRule("callExpressionSuffix", 53);
			Leave_callExpressionSuffix();
			if (state.backtracking > 0) { Memoize(input, 53, callExpressionSuffix_StartIndex); }
		}
		DebugLocation(347, 4);
		} finally { DebugExitRule(GrammarFileName, "callExpressionSuffix"); }
		return retval;

	}
	// $ANTLR end "callExpressionSuffix"

	public class arguments_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_arguments();
	partial void Leave_arguments();

	// $ANTLR start "arguments"
	// JavaScript.g3:349:1: arguments : '(' ( ( SkipSpace )* assignmentExpression ( ( SkipSpace )* ',' ( SkipSpace )* assignmentExpression )* )? ( SkipSpace )* ')' -> ^( ARGS ( assignmentExpression )* ) ;
	[GrammarRule("arguments")]
	private JavaScriptParser.arguments_return arguments()
	{
		Enter_arguments();
		EnterRule("arguments", 54);
		TraceIn("arguments", 54);
		JavaScriptParser.arguments_return retval = new JavaScriptParser.arguments_return();
		retval.Start = (CommonToken)input.LT(1);
		int arguments_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken char_literal255=null;
		CommonToken SkipSpace256=null;
		CommonToken SkipSpace258=null;
		CommonToken char_literal259=null;
		CommonToken SkipSpace260=null;
		CommonToken SkipSpace262=null;
		CommonToken char_literal263=null;
		JavaScriptParser.assignmentExpression_return assignmentExpression257 = default(JavaScriptParser.assignmentExpression_return);
		JavaScriptParser.assignmentExpression_return assignmentExpression261 = default(JavaScriptParser.assignmentExpression_return);

		CommonTree char_literal255_tree=null;
		CommonTree SkipSpace256_tree=null;
		CommonTree SkipSpace258_tree=null;
		CommonTree char_literal259_tree=null;
		CommonTree SkipSpace260_tree=null;
		CommonTree SkipSpace262_tree=null;
		CommonTree char_literal263_tree=null;
		RewriteRuleITokenStream stream_136=new RewriteRuleITokenStream(adaptor,"token 136");
		RewriteRuleITokenStream stream_SkipSpace=new RewriteRuleITokenStream(adaptor,"token SkipSpace");
		RewriteRuleITokenStream stream_COMMA=new RewriteRuleITokenStream(adaptor,"token COMMA");
		RewriteRuleITokenStream stream_137=new RewriteRuleITokenStream(adaptor,"token 137");
		RewriteRuleSubtreeStream stream_assignmentExpression=new RewriteRuleSubtreeStream(adaptor,"rule assignmentExpression");
		try { DebugEnterRule(GrammarFileName, "arguments");
		DebugLocation(349, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 54)) { return retval; }
			// JavaScript.g3:350:5: ( '(' ( ( SkipSpace )* assignmentExpression ( ( SkipSpace )* ',' ( SkipSpace )* assignmentExpression )* )? ( SkipSpace )* ')' -> ^( ARGS ( assignmentExpression )* ) )
			DebugEnterAlt(1);
			// JavaScript.g3:350:7: '(' ( ( SkipSpace )* assignmentExpression ( ( SkipSpace )* ',' ( SkipSpace )* assignmentExpression )* )? ( SkipSpace )* ')'
			{
			DebugLocation(350, 7);
			char_literal255=(CommonToken)Match(input,136,Follow._136_in_arguments2929); if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_136.Add(char_literal255);

			DebugLocation(350, 11);
			// JavaScript.g3:350:11: ( ( SkipSpace )* assignmentExpression ( ( SkipSpace )* ',' ( SkipSpace )* assignmentExpression )* )?
			int alt153=2;
			try { DebugEnterSubRule(153);
			try { DebugEnterDecision(153, decisionCanBacktrack[153]);
			try
			{
				alt153 = dfa153.Predict(input);
			}
			catch (NoViableAltException nvae)
			{
				DebugRecognitionException(nvae);
				throw;
			}
			} finally { DebugExitDecision(153); }
			switch (alt153)
			{
			case 1:
				DebugEnterAlt(1);
				// JavaScript.g3:350:12: ( SkipSpace )* assignmentExpression ( ( SkipSpace )* ',' ( SkipSpace )* assignmentExpression )*
				{
				DebugLocation(350, 12);
				// JavaScript.g3:350:12: ( SkipSpace )*
				try { DebugEnterSubRule(149);
				while (true)
				{
					int alt149=2;
					try { DebugEnterDecision(149, decisionCanBacktrack[149]);
					int LA149_0 = input.LA(1);

					if ((LA149_0==SkipSpace))
					{
						alt149=1;
					}


					} finally { DebugExitDecision(149); }
					switch ( alt149 )
					{
					case 1:
						DebugEnterAlt(1);
						// JavaScript.g3:350:12: SkipSpace
						{
						DebugLocation(350, 12);
						SkipSpace256=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_arguments2932); if (state.failed) return retval;
						if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace256);


						}
						break;

					default:
						goto loop149;
					}
				}

				loop149:
					;

				} finally { DebugExitSubRule(149); }

				DebugLocation(350, 23);
				PushFollow(Follow._assignmentExpression_in_arguments2935);
				assignmentExpression257=assignmentExpression();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_assignmentExpression.Add(assignmentExpression257.Tree);
				DebugLocation(350, 44);
				// JavaScript.g3:350:44: ( ( SkipSpace )* ',' ( SkipSpace )* assignmentExpression )*
				try { DebugEnterSubRule(152);
				while (true)
				{
					int alt152=2;
					try { DebugEnterDecision(152, decisionCanBacktrack[152]);
					try
					{
						alt152 = dfa152.Predict(input);
					}
					catch (NoViableAltException nvae)
					{
						DebugRecognitionException(nvae);
						throw;
					}
					} finally { DebugExitDecision(152); }
					switch ( alt152 )
					{
					case 1:
						DebugEnterAlt(1);
						// JavaScript.g3:350:45: ( SkipSpace )* ',' ( SkipSpace )* assignmentExpression
						{
						DebugLocation(350, 45);
						// JavaScript.g3:350:45: ( SkipSpace )*
						try { DebugEnterSubRule(150);
						while (true)
						{
							int alt150=2;
							try { DebugEnterDecision(150, decisionCanBacktrack[150]);
							int LA150_0 = input.LA(1);

							if ((LA150_0==SkipSpace))
							{
								alt150=1;
							}


							} finally { DebugExitDecision(150); }
							switch ( alt150 )
							{
							case 1:
								DebugEnterAlt(1);
								// JavaScript.g3:350:45: SkipSpace
								{
								DebugLocation(350, 45);
								SkipSpace258=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_arguments2938); if (state.failed) return retval;
								if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace258);


								}
								break;

							default:
								goto loop150;
							}
						}

						loop150:
							;

						} finally { DebugExitSubRule(150); }

						DebugLocation(350, 56);
						char_literal259=(CommonToken)Match(input,COMMA,Follow._COMMA_in_arguments2941); if (state.failed) return retval;
						if ( state.backtracking == 0 ) stream_COMMA.Add(char_literal259);

						DebugLocation(350, 60);
						// JavaScript.g3:350:60: ( SkipSpace )*
						try { DebugEnterSubRule(151);
						while (true)
						{
							int alt151=2;
							try { DebugEnterDecision(151, decisionCanBacktrack[151]);
							int LA151_0 = input.LA(1);

							if ((LA151_0==SkipSpace))
							{
								alt151=1;
							}


							} finally { DebugExitDecision(151); }
							switch ( alt151 )
							{
							case 1:
								DebugEnterAlt(1);
								// JavaScript.g3:350:60: SkipSpace
								{
								DebugLocation(350, 60);
								SkipSpace260=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_arguments2943); if (state.failed) return retval;
								if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace260);


								}
								break;

							default:
								goto loop151;
							}
						}

						loop151:
							;

						} finally { DebugExitSubRule(151); }

						DebugLocation(350, 71);
						PushFollow(Follow._assignmentExpression_in_arguments2946);
						assignmentExpression261=assignmentExpression();
						PopFollow();
						if (state.failed) return retval;
						if ( state.backtracking == 0 ) stream_assignmentExpression.Add(assignmentExpression261.Tree);

						}
						break;

					default:
						goto loop152;
					}
				}

				loop152:
					;

				} finally { DebugExitSubRule(152); }


				}
				break;

			}
			} finally { DebugExitSubRule(153); }

			DebugLocation(350, 96);
			// JavaScript.g3:350:96: ( SkipSpace )*
			try { DebugEnterSubRule(154);
			while (true)
			{
				int alt154=2;
				try { DebugEnterDecision(154, decisionCanBacktrack[154]);
				int LA154_0 = input.LA(1);

				if ((LA154_0==SkipSpace))
				{
					alt154=1;
				}


				} finally { DebugExitDecision(154); }
				switch ( alt154 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:350:96: SkipSpace
					{
					DebugLocation(350, 96);
					SkipSpace262=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_arguments2952); if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace262);


					}
					break;

				default:
					goto loop154;
				}
			}

			loop154:
				;

			} finally { DebugExitSubRule(154); }

			DebugLocation(350, 107);
			char_literal263=(CommonToken)Match(input,137,Follow._137_in_arguments2955); if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_137.Add(char_literal263);



			{
			// AST REWRITE
			// elements: assignmentExpression
			// token labels: 
			// rule labels: retval
			// token list labels: 
			// rule list labels: 
			// wildcard labels: 
			if ( state.backtracking == 0 ) {
			retval.Tree = root_0;
			RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

			root_0 = (CommonTree)adaptor.Nil();
			// 351:9: -> ^( ARGS ( assignmentExpression )* )
			{
				DebugLocation(351, 12);
				// JavaScript.g3:351:12: ^( ARGS ( assignmentExpression )* )
				{
				CommonTree root_1 = (CommonTree)adaptor.Nil();
				DebugLocation(351, 14);
				root_1 = (CommonTree)adaptor.BecomeRoot((CommonTree)adaptor.Create(ARGS, "ARGS"), root_1);

				DebugLocation(351, 19);
				// JavaScript.g3:351:19: ( assignmentExpression )*
				while ( stream_assignmentExpression.HasNext )
				{
					DebugLocation(351, 19);
					adaptor.AddChild(root_1, stream_assignmentExpression.NextTree());

				}
				stream_assignmentExpression.Reset();

				adaptor.AddChild(root_0, root_1);
				}

			}

			retval.Tree = root_0;
			}
			}

			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("arguments", 54);
			LeaveRule("arguments", 54);
			Leave_arguments();
			if (state.backtracking > 0) { Memoize(input, 54, arguments_StartIndex); }
		}
		DebugLocation(352, 4);
		} finally { DebugExitRule(GrammarFileName, "arguments"); }
		return retval;

	}
	// $ANTLR end "arguments"

	public class indexSuffix_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_indexSuffix();
	partial void Leave_indexSuffix();

	// $ANTLR start "indexSuffix"
	// JavaScript.g3:354:1: indexSuffix : '[' ( SkipSpace )* expr= expression ( SkipSpace )* ']' -> ^( INDEX_EXPR $expr) ;
	[GrammarRule("indexSuffix")]
	private JavaScriptParser.indexSuffix_return indexSuffix()
	{
		Enter_indexSuffix();
		EnterRule("indexSuffix", 55);
		TraceIn("indexSuffix", 55);
		JavaScriptParser.indexSuffix_return retval = new JavaScriptParser.indexSuffix_return();
		retval.Start = (CommonToken)input.LT(1);
		int indexSuffix_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken char_literal264=null;
		CommonToken SkipSpace265=null;
		CommonToken SkipSpace266=null;
		CommonToken char_literal267=null;
		JavaScriptParser.expression_return expr = default(JavaScriptParser.expression_return);

		CommonTree char_literal264_tree=null;
		CommonTree SkipSpace265_tree=null;
		CommonTree SkipSpace266_tree=null;
		CommonTree char_literal267_tree=null;
		RewriteRuleITokenStream stream_141=new RewriteRuleITokenStream(adaptor,"token 141");
		RewriteRuleITokenStream stream_SkipSpace=new RewriteRuleITokenStream(adaptor,"token SkipSpace");
		RewriteRuleITokenStream stream_142=new RewriteRuleITokenStream(adaptor,"token 142");
		RewriteRuleSubtreeStream stream_expression=new RewriteRuleSubtreeStream(adaptor,"rule expression");
		try { DebugEnterRule(GrammarFileName, "indexSuffix");
		DebugLocation(354, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 55)) { return retval; }
			// JavaScript.g3:355:5: ( '[' ( SkipSpace )* expr= expression ( SkipSpace )* ']' -> ^( INDEX_EXPR $expr) )
			DebugEnterAlt(1);
			// JavaScript.g3:355:7: '[' ( SkipSpace )* expr= expression ( SkipSpace )* ']'
			{
			DebugLocation(355, 7);
			char_literal264=(CommonToken)Match(input,141,Follow._141_in_indexSuffix2989); if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_141.Add(char_literal264);

			DebugLocation(355, 11);
			// JavaScript.g3:355:11: ( SkipSpace )*
			try { DebugEnterSubRule(155);
			while (true)
			{
				int alt155=2;
				try { DebugEnterDecision(155, decisionCanBacktrack[155]);
				int LA155_0 = input.LA(1);

				if ((LA155_0==SkipSpace))
				{
					alt155=1;
				}


				} finally { DebugExitDecision(155); }
				switch ( alt155 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:355:11: SkipSpace
					{
					DebugLocation(355, 11);
					SkipSpace265=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_indexSuffix2991); if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace265);


					}
					break;

				default:
					goto loop155;
				}
			}

			loop155:
				;

			} finally { DebugExitSubRule(155); }

			DebugLocation(355, 26);
			PushFollow(Follow._expression_in_indexSuffix2996);
			expr=expression();
			PopFollow();
			if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_expression.Add(expr.Tree);
			DebugLocation(355, 38);
			// JavaScript.g3:355:38: ( SkipSpace )*
			try { DebugEnterSubRule(156);
			while (true)
			{
				int alt156=2;
				try { DebugEnterDecision(156, decisionCanBacktrack[156]);
				int LA156_0 = input.LA(1);

				if ((LA156_0==SkipSpace))
				{
					alt156=1;
				}


				} finally { DebugExitDecision(156); }
				switch ( alt156 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:355:38: SkipSpace
					{
					DebugLocation(355, 38);
					SkipSpace266=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_indexSuffix2998); if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace266);


					}
					break;

				default:
					goto loop156;
				}
			}

			loop156:
				;

			} finally { DebugExitSubRule(156); }

			DebugLocation(355, 49);
			char_literal267=(CommonToken)Match(input,142,Follow._142_in_indexSuffix3001); if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_142.Add(char_literal267);



			{
			// AST REWRITE
			// elements: expr
			// token labels: 
			// rule labels: expr, retval
			// token list labels: 
			// rule list labels: 
			// wildcard labels: 
			if ( state.backtracking == 0 ) {
			retval.Tree = root_0;
			RewriteRuleSubtreeStream stream_expr=new RewriteRuleSubtreeStream(adaptor,"rule expr",expr!=null?expr.Tree:null);
			RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

			root_0 = (CommonTree)adaptor.Nil();
			// 356:9: -> ^( INDEX_EXPR $expr)
			{
				DebugLocation(356, 12);
				// JavaScript.g3:356:12: ^( INDEX_EXPR $expr)
				{
				CommonTree root_1 = (CommonTree)adaptor.Nil();
				DebugLocation(356, 14);
				root_1 = (CommonTree)adaptor.BecomeRoot((CommonTree)adaptor.Create(INDEX_EXPR, "INDEX_EXPR"), root_1);

				DebugLocation(356, 26);
				adaptor.AddChild(root_1, stream_expr.NextTree());

				adaptor.AddChild(root_0, root_1);
				}

			}

			retval.Tree = root_0;
			}
			}

			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("indexSuffix", 55);
			LeaveRule("indexSuffix", 55);
			Leave_indexSuffix();
			if (state.backtracking > 0) { Memoize(input, 55, indexSuffix_StartIndex); }
		}
		DebugLocation(357, 4);
		} finally { DebugExitRule(GrammarFileName, "indexSuffix"); }
		return retval;

	}
	// $ANTLR end "indexSuffix"

	public class propertyReferenceSuffix_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_propertyReferenceSuffix();
	partial void Leave_propertyReferenceSuffix();

	// $ANTLR start "propertyReferenceSuffix"
	// JavaScript.g3:359:1: propertyReferenceSuffix : ( '.' ( SkipSpace )* id= Identifier -> ^( DOT_ACCESSOR_EXPR $id) | '.' ( SkipSpace )* importId= importedNotation -> ^( INSTANCE_JSNI $importId) );
	[GrammarRule("propertyReferenceSuffix")]
	private JavaScriptParser.propertyReferenceSuffix_return propertyReferenceSuffix()
	{
		Enter_propertyReferenceSuffix();
		EnterRule("propertyReferenceSuffix", 56);
		TraceIn("propertyReferenceSuffix", 56);
		JavaScriptParser.propertyReferenceSuffix_return retval = new JavaScriptParser.propertyReferenceSuffix_return();
		retval.Start = (CommonToken)input.LT(1);
		int propertyReferenceSuffix_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken id=null;
		CommonToken char_literal268=null;
		CommonToken SkipSpace269=null;
		CommonToken char_literal270=null;
		CommonToken SkipSpace271=null;
		JavaScriptParser.importedNotation_return importId = default(JavaScriptParser.importedNotation_return);

		CommonTree id_tree=null;
		CommonTree char_literal268_tree=null;
		CommonTree SkipSpace269_tree=null;
		CommonTree char_literal270_tree=null;
		CommonTree SkipSpace271_tree=null;
		RewriteRuleITokenStream stream_138=new RewriteRuleITokenStream(adaptor,"token 138");
		RewriteRuleITokenStream stream_SkipSpace=new RewriteRuleITokenStream(adaptor,"token SkipSpace");
		RewriteRuleITokenStream stream_Identifier=new RewriteRuleITokenStream(adaptor,"token Identifier");
		RewriteRuleSubtreeStream stream_importedNotation=new RewriteRuleSubtreeStream(adaptor,"rule importedNotation");
		try { DebugEnterRule(GrammarFileName, "propertyReferenceSuffix");
		DebugLocation(359, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 56)) { return retval; }
			// JavaScript.g3:360:5: ( '.' ( SkipSpace )* id= Identifier -> ^( DOT_ACCESSOR_EXPR $id) | '.' ( SkipSpace )* importId= importedNotation -> ^( INSTANCE_JSNI $importId) )
			int alt159=2;
			try { DebugEnterDecision(159, decisionCanBacktrack[159]);
			try
			{
				alt159 = dfa159.Predict(input);
			}
			catch (NoViableAltException nvae)
			{
				DebugRecognitionException(nvae);
				throw;
			}
			} finally { DebugExitDecision(159); }
			switch (alt159)
			{
			case 1:
				DebugEnterAlt(1);
				// JavaScript.g3:360:7: '.' ( SkipSpace )* id= Identifier
				{
				DebugLocation(360, 7);
				char_literal268=(CommonToken)Match(input,138,Follow._138_in_propertyReferenceSuffix3039); if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_138.Add(char_literal268);

				DebugLocation(360, 11);
				// JavaScript.g3:360:11: ( SkipSpace )*
				try { DebugEnterSubRule(157);
				while (true)
				{
					int alt157=2;
					try { DebugEnterDecision(157, decisionCanBacktrack[157]);
					int LA157_0 = input.LA(1);

					if ((LA157_0==SkipSpace))
					{
						alt157=1;
					}


					} finally { DebugExitDecision(157); }
					switch ( alt157 )
					{
					case 1:
						DebugEnterAlt(1);
						// JavaScript.g3:360:11: SkipSpace
						{
						DebugLocation(360, 11);
						SkipSpace269=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_propertyReferenceSuffix3041); if (state.failed) return retval;
						if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace269);


						}
						break;

					default:
						goto loop157;
					}
				}

				loop157:
					;

				} finally { DebugExitSubRule(157); }

				DebugLocation(360, 24);
				id=(CommonToken)Match(input,Identifier,Follow._Identifier_in_propertyReferenceSuffix3046); if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_Identifier.Add(id);



				{
				// AST REWRITE
				// elements: id
				// token labels: id
				// rule labels: retval
				// token list labels: 
				// rule list labels: 
				// wildcard labels: 
				if ( state.backtracking == 0 ) {
				retval.Tree = root_0;
				RewriteRuleITokenStream stream_id=new RewriteRuleITokenStream(adaptor,"token id",id);
				RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

				root_0 = (CommonTree)adaptor.Nil();
				// 361:9: -> ^( DOT_ACCESSOR_EXPR $id)
				{
					DebugLocation(361, 12);
					// JavaScript.g3:361:12: ^( DOT_ACCESSOR_EXPR $id)
					{
					CommonTree root_1 = (CommonTree)adaptor.Nil();
					DebugLocation(361, 14);
					root_1 = (CommonTree)adaptor.BecomeRoot((CommonTree)adaptor.Create(DOT_ACCESSOR_EXPR, "DOT_ACCESSOR_EXPR"), root_1);

					DebugLocation(361, 33);
					adaptor.AddChild(root_1, stream_id.NextNode());

					adaptor.AddChild(root_0, root_1);
					}

				}

				retval.Tree = root_0;
				}
				}

				}
				break;
			case 2:
				DebugEnterAlt(2);
				// JavaScript.g3:362:7: '.' ( SkipSpace )* importId= importedNotation
				{
				DebugLocation(362, 7);
				char_literal270=(CommonToken)Match(input,138,Follow._138_in_propertyReferenceSuffix3071); if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_138.Add(char_literal270);

				DebugLocation(362, 11);
				// JavaScript.g3:362:11: ( SkipSpace )*
				try { DebugEnterSubRule(158);
				while (true)
				{
					int alt158=2;
					try { DebugEnterDecision(158, decisionCanBacktrack[158]);
					int LA158_0 = input.LA(1);

					if ((LA158_0==SkipSpace))
					{
						alt158=1;
					}


					} finally { DebugExitDecision(158); }
					switch ( alt158 )
					{
					case 1:
						DebugEnterAlt(1);
						// JavaScript.g3:362:11: SkipSpace
						{
						DebugLocation(362, 11);
						SkipSpace271=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_propertyReferenceSuffix3073); if (state.failed) return retval;
						if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace271);


						}
						break;

					default:
						goto loop158;
					}
				}

				loop158:
					;

				} finally { DebugExitSubRule(158); }

				DebugLocation(362, 30);
				PushFollow(Follow._importedNotation_in_propertyReferenceSuffix3078);
				importId=importedNotation();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_importedNotation.Add(importId.Tree);


				{
				// AST REWRITE
				// elements: importId
				// token labels: 
				// rule labels: importId, retval
				// token list labels: 
				// rule list labels: 
				// wildcard labels: 
				if ( state.backtracking == 0 ) {
				retval.Tree = root_0;
				RewriteRuleSubtreeStream stream_importId=new RewriteRuleSubtreeStream(adaptor,"rule importId",importId!=null?importId.Tree:null);
				RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

				root_0 = (CommonTree)adaptor.Nil();
				// 363:9: -> ^( INSTANCE_JSNI $importId)
				{
					DebugLocation(363, 12);
					// JavaScript.g3:363:12: ^( INSTANCE_JSNI $importId)
					{
					CommonTree root_1 = (CommonTree)adaptor.Nil();
					DebugLocation(363, 14);
					root_1 = (CommonTree)adaptor.BecomeRoot((CommonTree)adaptor.Create(INSTANCE_JSNI, "INSTANCE_JSNI"), root_1);

					DebugLocation(363, 29);
					adaptor.AddChild(root_1, stream_importId.NextTree());

					adaptor.AddChild(root_0, root_1);
					}

				}

				retval.Tree = root_0;
				}
				}

				}
				break;

			}
			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("propertyReferenceSuffix", 56);
			LeaveRule("propertyReferenceSuffix", 56);
			Leave_propertyReferenceSuffix();
			if (state.backtracking > 0) { Memoize(input, 56, propertyReferenceSuffix_StartIndex); }
		}
		DebugLocation(364, 4);
		} finally { DebugExitRule(GrammarFileName, "propertyReferenceSuffix"); }
		return retval;

	}
	// $ANTLR end "propertyReferenceSuffix"

	public class conditionalExpression_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_conditionalExpression();
	partial void Leave_conditionalExpression();

	// $ANTLR start "conditionalExpression"
	// JavaScript.g3:366:1: conditionalExpression : (cond= logicalORExpression ( SkipSpace )* '?' ( SkipSpace )* tV= assignmentExpression ( SkipSpace )* ':' ( SkipSpace )* fV= assignmentExpression -> ^( CONDITIONAL_EXPR $cond $tV $fV) | logicalORExpression );
	[GrammarRule("conditionalExpression")]
	private JavaScriptParser.conditionalExpression_return conditionalExpression()
	{
		Enter_conditionalExpression();
		EnterRule("conditionalExpression", 57);
		TraceIn("conditionalExpression", 57);
		JavaScriptParser.conditionalExpression_return retval = new JavaScriptParser.conditionalExpression_return();
		retval.Start = (CommonToken)input.LT(1);
		int conditionalExpression_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken SkipSpace272=null;
		CommonToken char_literal273=null;
		CommonToken SkipSpace274=null;
		CommonToken SkipSpace275=null;
		CommonToken char_literal276=null;
		CommonToken SkipSpace277=null;
		JavaScriptParser.logicalORExpression_return cond = default(JavaScriptParser.logicalORExpression_return);
		JavaScriptParser.assignmentExpression_return tV = default(JavaScriptParser.assignmentExpression_return);
		JavaScriptParser.assignmentExpression_return fV = default(JavaScriptParser.assignmentExpression_return);
		JavaScriptParser.logicalORExpression_return logicalORExpression278 = default(JavaScriptParser.logicalORExpression_return);

		CommonTree SkipSpace272_tree=null;
		CommonTree char_literal273_tree=null;
		CommonTree SkipSpace274_tree=null;
		CommonTree SkipSpace275_tree=null;
		CommonTree char_literal276_tree=null;
		CommonTree SkipSpace277_tree=null;
		RewriteRuleITokenStream stream_SkipSpace=new RewriteRuleITokenStream(adaptor,"token SkipSpace");
		RewriteRuleITokenStream stream_140=new RewriteRuleITokenStream(adaptor,"token 140");
		RewriteRuleITokenStream stream_139=new RewriteRuleITokenStream(adaptor,"token 139");
		RewriteRuleSubtreeStream stream_logicalORExpression=new RewriteRuleSubtreeStream(adaptor,"rule logicalORExpression");
		RewriteRuleSubtreeStream stream_assignmentExpression=new RewriteRuleSubtreeStream(adaptor,"rule assignmentExpression");
		try { DebugEnterRule(GrammarFileName, "conditionalExpression");
		DebugLocation(366, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 57)) { return retval; }
			// JavaScript.g3:367:5: (cond= logicalORExpression ( SkipSpace )* '?' ( SkipSpace )* tV= assignmentExpression ( SkipSpace )* ':' ( SkipSpace )* fV= assignmentExpression -> ^( CONDITIONAL_EXPR $cond $tV $fV) | logicalORExpression )
			int alt164=2;
			try { DebugEnterDecision(164, decisionCanBacktrack[164]);
			try
			{
				alt164 = dfa164.Predict(input);
			}
			catch (NoViableAltException nvae)
			{
				DebugRecognitionException(nvae);
				throw;
			}
			} finally { DebugExitDecision(164); }
			switch (alt164)
			{
			case 1:
				DebugEnterAlt(1);
				// JavaScript.g3:367:7: cond= logicalORExpression ( SkipSpace )* '?' ( SkipSpace )* tV= assignmentExpression ( SkipSpace )* ':' ( SkipSpace )* fV= assignmentExpression
				{
				DebugLocation(367, 11);
				PushFollow(Follow._logicalORExpression_in_conditionalExpression3114);
				cond=logicalORExpression();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_logicalORExpression.Add(cond.Tree);
				DebugLocation(367, 32);
				// JavaScript.g3:367:32: ( SkipSpace )*
				try { DebugEnterSubRule(160);
				while (true)
				{
					int alt160=2;
					try { DebugEnterDecision(160, decisionCanBacktrack[160]);
					int LA160_0 = input.LA(1);

					if ((LA160_0==SkipSpace))
					{
						alt160=1;
					}


					} finally { DebugExitDecision(160); }
					switch ( alt160 )
					{
					case 1:
						DebugEnterAlt(1);
						// JavaScript.g3:367:32: SkipSpace
						{
						DebugLocation(367, 32);
						SkipSpace272=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_conditionalExpression3116); if (state.failed) return retval;
						if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace272);


						}
						break;

					default:
						goto loop160;
					}
				}

				loop160:
					;

				} finally { DebugExitSubRule(160); }

				DebugLocation(367, 43);
				char_literal273=(CommonToken)Match(input,140,Follow._140_in_conditionalExpression3119); if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_140.Add(char_literal273);

				DebugLocation(367, 47);
				// JavaScript.g3:367:47: ( SkipSpace )*
				try { DebugEnterSubRule(161);
				while (true)
				{
					int alt161=2;
					try { DebugEnterDecision(161, decisionCanBacktrack[161]);
					int LA161_0 = input.LA(1);

					if ((LA161_0==SkipSpace))
					{
						alt161=1;
					}


					} finally { DebugExitDecision(161); }
					switch ( alt161 )
					{
					case 1:
						DebugEnterAlt(1);
						// JavaScript.g3:367:47: SkipSpace
						{
						DebugLocation(367, 47);
						SkipSpace274=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_conditionalExpression3121); if (state.failed) return retval;
						if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace274);


						}
						break;

					default:
						goto loop161;
					}
				}

				loop161:
					;

				} finally { DebugExitSubRule(161); }

				DebugLocation(367, 60);
				PushFollow(Follow._assignmentExpression_in_conditionalExpression3126);
				tV=assignmentExpression();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_assignmentExpression.Add(tV.Tree);
				DebugLocation(367, 82);
				// JavaScript.g3:367:82: ( SkipSpace )*
				try { DebugEnterSubRule(162);
				while (true)
				{
					int alt162=2;
					try { DebugEnterDecision(162, decisionCanBacktrack[162]);
					int LA162_0 = input.LA(1);

					if ((LA162_0==SkipSpace))
					{
						alt162=1;
					}


					} finally { DebugExitDecision(162); }
					switch ( alt162 )
					{
					case 1:
						DebugEnterAlt(1);
						// JavaScript.g3:367:82: SkipSpace
						{
						DebugLocation(367, 82);
						SkipSpace275=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_conditionalExpression3128); if (state.failed) return retval;
						if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace275);


						}
						break;

					default:
						goto loop162;
					}
				}

				loop162:
					;

				} finally { DebugExitSubRule(162); }

				DebugLocation(367, 93);
				char_literal276=(CommonToken)Match(input,139,Follow._139_in_conditionalExpression3131); if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_139.Add(char_literal276);

				DebugLocation(367, 97);
				// JavaScript.g3:367:97: ( SkipSpace )*
				try { DebugEnterSubRule(163);
				while (true)
				{
					int alt163=2;
					try { DebugEnterDecision(163, decisionCanBacktrack[163]);
					int LA163_0 = input.LA(1);

					if ((LA163_0==SkipSpace))
					{
						alt163=1;
					}


					} finally { DebugExitDecision(163); }
					switch ( alt163 )
					{
					case 1:
						DebugEnterAlt(1);
						// JavaScript.g3:367:97: SkipSpace
						{
						DebugLocation(367, 97);
						SkipSpace277=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_conditionalExpression3133); if (state.failed) return retval;
						if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace277);


						}
						break;

					default:
						goto loop163;
					}
				}

				loop163:
					;

				} finally { DebugExitSubRule(163); }

				DebugLocation(367, 110);
				PushFollow(Follow._assignmentExpression_in_conditionalExpression3138);
				fV=assignmentExpression();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_assignmentExpression.Add(fV.Tree);


				{
				// AST REWRITE
				// elements: cond, tV, fV
				// token labels: 
				// rule labels: cond, tV, fV, retval
				// token list labels: 
				// rule list labels: 
				// wildcard labels: 
				if ( state.backtracking == 0 ) {
				retval.Tree = root_0;
				RewriteRuleSubtreeStream stream_cond=new RewriteRuleSubtreeStream(adaptor,"rule cond",cond!=null?cond.Tree:null);
				RewriteRuleSubtreeStream stream_tV=new RewriteRuleSubtreeStream(adaptor,"rule tV",tV!=null?tV.Tree:null);
				RewriteRuleSubtreeStream stream_fV=new RewriteRuleSubtreeStream(adaptor,"rule fV",fV!=null?fV.Tree:null);
				RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

				root_0 = (CommonTree)adaptor.Nil();
				// 368:9: -> ^( CONDITIONAL_EXPR $cond $tV $fV)
				{
					DebugLocation(368, 12);
					// JavaScript.g3:368:12: ^( CONDITIONAL_EXPR $cond $tV $fV)
					{
					CommonTree root_1 = (CommonTree)adaptor.Nil();
					DebugLocation(368, 14);
					root_1 = (CommonTree)adaptor.BecomeRoot((CommonTree)adaptor.Create(CONDITIONAL_EXPR, "CONDITIONAL_EXPR"), root_1);

					DebugLocation(368, 32);
					adaptor.AddChild(root_1, stream_cond.NextTree());
					DebugLocation(368, 38);
					adaptor.AddChild(root_1, stream_tV.NextTree());
					DebugLocation(368, 42);
					adaptor.AddChild(root_1, stream_fV.NextTree());

					adaptor.AddChild(root_0, root_1);
					}

				}

				retval.Tree = root_0;
				}
				}

				}
				break;
			case 2:
				DebugEnterAlt(2);
				// JavaScript.g3:369:7: logicalORExpression
				{
				root_0 = (CommonTree)adaptor.Nil();

				DebugLocation(369, 7);
				PushFollow(Follow._logicalORExpression_in_conditionalExpression3169);
				logicalORExpression278=logicalORExpression();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) adaptor.AddChild(root_0, logicalORExpression278.Tree);

				}
				break;

			}
			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("conditionalExpression", 57);
			LeaveRule("conditionalExpression", 57);
			Leave_conditionalExpression();
			if (state.backtracking > 0) { Memoize(input, 57, conditionalExpression_StartIndex); }
		}
		DebugLocation(370, 4);
		} finally { DebugExitRule(GrammarFileName, "conditionalExpression"); }
		return retval;

	}
	// $ANTLR end "conditionalExpression"

	public class conditionalExpressionNoIn_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_conditionalExpressionNoIn();
	partial void Leave_conditionalExpressionNoIn();

	// $ANTLR start "conditionalExpressionNoIn"
	// JavaScript.g3:372:1: conditionalExpressionNoIn : (cond= logicalORExpressionNoIn ( SkipSpace )* '?' ( SkipSpace )* tV= assignmentExpressionNoIn ( SkipSpace )* ':' ( SkipSpace )* fV= assignmentExpressionNoIn -> ^( CONDITIONAL_EXPR $cond $tV $fV) | logicalORExpressionNoIn );
	[GrammarRule("conditionalExpressionNoIn")]
	private JavaScriptParser.conditionalExpressionNoIn_return conditionalExpressionNoIn()
	{
		Enter_conditionalExpressionNoIn();
		EnterRule("conditionalExpressionNoIn", 58);
		TraceIn("conditionalExpressionNoIn", 58);
		JavaScriptParser.conditionalExpressionNoIn_return retval = new JavaScriptParser.conditionalExpressionNoIn_return();
		retval.Start = (CommonToken)input.LT(1);
		int conditionalExpressionNoIn_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken SkipSpace279=null;
		CommonToken char_literal280=null;
		CommonToken SkipSpace281=null;
		CommonToken SkipSpace282=null;
		CommonToken char_literal283=null;
		CommonToken SkipSpace284=null;
		JavaScriptParser.logicalORExpressionNoIn_return cond = default(JavaScriptParser.logicalORExpressionNoIn_return);
		JavaScriptParser.assignmentExpressionNoIn_return tV = default(JavaScriptParser.assignmentExpressionNoIn_return);
		JavaScriptParser.assignmentExpressionNoIn_return fV = default(JavaScriptParser.assignmentExpressionNoIn_return);
		JavaScriptParser.logicalORExpressionNoIn_return logicalORExpressionNoIn285 = default(JavaScriptParser.logicalORExpressionNoIn_return);

		CommonTree SkipSpace279_tree=null;
		CommonTree char_literal280_tree=null;
		CommonTree SkipSpace281_tree=null;
		CommonTree SkipSpace282_tree=null;
		CommonTree char_literal283_tree=null;
		CommonTree SkipSpace284_tree=null;
		RewriteRuleITokenStream stream_SkipSpace=new RewriteRuleITokenStream(adaptor,"token SkipSpace");
		RewriteRuleITokenStream stream_140=new RewriteRuleITokenStream(adaptor,"token 140");
		RewriteRuleITokenStream stream_139=new RewriteRuleITokenStream(adaptor,"token 139");
		RewriteRuleSubtreeStream stream_logicalORExpressionNoIn=new RewriteRuleSubtreeStream(adaptor,"rule logicalORExpressionNoIn");
		RewriteRuleSubtreeStream stream_assignmentExpressionNoIn=new RewriteRuleSubtreeStream(adaptor,"rule assignmentExpressionNoIn");
		try { DebugEnterRule(GrammarFileName, "conditionalExpressionNoIn");
		DebugLocation(372, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 58)) { return retval; }
			// JavaScript.g3:373:5: (cond= logicalORExpressionNoIn ( SkipSpace )* '?' ( SkipSpace )* tV= assignmentExpressionNoIn ( SkipSpace )* ':' ( SkipSpace )* fV= assignmentExpressionNoIn -> ^( CONDITIONAL_EXPR $cond $tV $fV) | logicalORExpressionNoIn )
			int alt169=2;
			try { DebugEnterDecision(169, decisionCanBacktrack[169]);
			try
			{
				alt169 = dfa169.Predict(input);
			}
			catch (NoViableAltException nvae)
			{
				DebugRecognitionException(nvae);
				throw;
			}
			} finally { DebugExitDecision(169); }
			switch (alt169)
			{
			case 1:
				DebugEnterAlt(1);
				// JavaScript.g3:373:7: cond= logicalORExpressionNoIn ( SkipSpace )* '?' ( SkipSpace )* tV= assignmentExpressionNoIn ( SkipSpace )* ':' ( SkipSpace )* fV= assignmentExpressionNoIn
				{
				DebugLocation(373, 11);
				PushFollow(Follow._logicalORExpressionNoIn_in_conditionalExpressionNoIn3188);
				cond=logicalORExpressionNoIn();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_logicalORExpressionNoIn.Add(cond.Tree);
				DebugLocation(373, 36);
				// JavaScript.g3:373:36: ( SkipSpace )*
				try { DebugEnterSubRule(165);
				while (true)
				{
					int alt165=2;
					try { DebugEnterDecision(165, decisionCanBacktrack[165]);
					int LA165_0 = input.LA(1);

					if ((LA165_0==SkipSpace))
					{
						alt165=1;
					}


					} finally { DebugExitDecision(165); }
					switch ( alt165 )
					{
					case 1:
						DebugEnterAlt(1);
						// JavaScript.g3:373:36: SkipSpace
						{
						DebugLocation(373, 36);
						SkipSpace279=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_conditionalExpressionNoIn3190); if (state.failed) return retval;
						if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace279);


						}
						break;

					default:
						goto loop165;
					}
				}

				loop165:
					;

				} finally { DebugExitSubRule(165); }

				DebugLocation(373, 47);
				char_literal280=(CommonToken)Match(input,140,Follow._140_in_conditionalExpressionNoIn3193); if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_140.Add(char_literal280);

				DebugLocation(373, 51);
				// JavaScript.g3:373:51: ( SkipSpace )*
				try { DebugEnterSubRule(166);
				while (true)
				{
					int alt166=2;
					try { DebugEnterDecision(166, decisionCanBacktrack[166]);
					int LA166_0 = input.LA(1);

					if ((LA166_0==SkipSpace))
					{
						alt166=1;
					}


					} finally { DebugExitDecision(166); }
					switch ( alt166 )
					{
					case 1:
						DebugEnterAlt(1);
						// JavaScript.g3:373:51: SkipSpace
						{
						DebugLocation(373, 51);
						SkipSpace281=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_conditionalExpressionNoIn3195); if (state.failed) return retval;
						if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace281);


						}
						break;

					default:
						goto loop166;
					}
				}

				loop166:
					;

				} finally { DebugExitSubRule(166); }

				DebugLocation(373, 64);
				PushFollow(Follow._assignmentExpressionNoIn_in_conditionalExpressionNoIn3200);
				tV=assignmentExpressionNoIn();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_assignmentExpressionNoIn.Add(tV.Tree);
				DebugLocation(373, 90);
				// JavaScript.g3:373:90: ( SkipSpace )*
				try { DebugEnterSubRule(167);
				while (true)
				{
					int alt167=2;
					try { DebugEnterDecision(167, decisionCanBacktrack[167]);
					int LA167_0 = input.LA(1);

					if ((LA167_0==SkipSpace))
					{
						alt167=1;
					}


					} finally { DebugExitDecision(167); }
					switch ( alt167 )
					{
					case 1:
						DebugEnterAlt(1);
						// JavaScript.g3:373:90: SkipSpace
						{
						DebugLocation(373, 90);
						SkipSpace282=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_conditionalExpressionNoIn3202); if (state.failed) return retval;
						if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace282);


						}
						break;

					default:
						goto loop167;
					}
				}

				loop167:
					;

				} finally { DebugExitSubRule(167); }

				DebugLocation(373, 101);
				char_literal283=(CommonToken)Match(input,139,Follow._139_in_conditionalExpressionNoIn3205); if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_139.Add(char_literal283);

				DebugLocation(373, 105);
				// JavaScript.g3:373:105: ( SkipSpace )*
				try { DebugEnterSubRule(168);
				while (true)
				{
					int alt168=2;
					try { DebugEnterDecision(168, decisionCanBacktrack[168]);
					int LA168_0 = input.LA(1);

					if ((LA168_0==SkipSpace))
					{
						alt168=1;
					}


					} finally { DebugExitDecision(168); }
					switch ( alt168 )
					{
					case 1:
						DebugEnterAlt(1);
						// JavaScript.g3:373:105: SkipSpace
						{
						DebugLocation(373, 105);
						SkipSpace284=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_conditionalExpressionNoIn3207); if (state.failed) return retval;
						if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace284);


						}
						break;

					default:
						goto loop168;
					}
				}

				loop168:
					;

				} finally { DebugExitSubRule(168); }

				DebugLocation(373, 118);
				PushFollow(Follow._assignmentExpressionNoIn_in_conditionalExpressionNoIn3212);
				fV=assignmentExpressionNoIn();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_assignmentExpressionNoIn.Add(fV.Tree);


				{
				// AST REWRITE
				// elements: cond, tV, fV
				// token labels: 
				// rule labels: cond, tV, fV, retval
				// token list labels: 
				// rule list labels: 
				// wildcard labels: 
				if ( state.backtracking == 0 ) {
				retval.Tree = root_0;
				RewriteRuleSubtreeStream stream_cond=new RewriteRuleSubtreeStream(adaptor,"rule cond",cond!=null?cond.Tree:null);
				RewriteRuleSubtreeStream stream_tV=new RewriteRuleSubtreeStream(adaptor,"rule tV",tV!=null?tV.Tree:null);
				RewriteRuleSubtreeStream stream_fV=new RewriteRuleSubtreeStream(adaptor,"rule fV",fV!=null?fV.Tree:null);
				RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

				root_0 = (CommonTree)adaptor.Nil();
				// 374:9: -> ^( CONDITIONAL_EXPR $cond $tV $fV)
				{
					DebugLocation(374, 12);
					// JavaScript.g3:374:12: ^( CONDITIONAL_EXPR $cond $tV $fV)
					{
					CommonTree root_1 = (CommonTree)adaptor.Nil();
					DebugLocation(374, 14);
					root_1 = (CommonTree)adaptor.BecomeRoot((CommonTree)adaptor.Create(CONDITIONAL_EXPR, "CONDITIONAL_EXPR"), root_1);

					DebugLocation(374, 32);
					adaptor.AddChild(root_1, stream_cond.NextTree());
					DebugLocation(374, 38);
					adaptor.AddChild(root_1, stream_tV.NextTree());
					DebugLocation(374, 42);
					adaptor.AddChild(root_1, stream_fV.NextTree());

					adaptor.AddChild(root_0, root_1);
					}

				}

				retval.Tree = root_0;
				}
				}

				}
				break;
			case 2:
				DebugEnterAlt(2);
				// JavaScript.g3:375:7: logicalORExpressionNoIn
				{
				root_0 = (CommonTree)adaptor.Nil();

				DebugLocation(375, 7);
				PushFollow(Follow._logicalORExpressionNoIn_in_conditionalExpressionNoIn3243);
				logicalORExpressionNoIn285=logicalORExpressionNoIn();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) adaptor.AddChild(root_0, logicalORExpressionNoIn285.Tree);

				}
				break;

			}
			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("conditionalExpressionNoIn", 58);
			LeaveRule("conditionalExpressionNoIn", 58);
			Leave_conditionalExpressionNoIn();
			if (state.backtracking > 0) { Memoize(input, 58, conditionalExpressionNoIn_StartIndex); }
		}
		DebugLocation(376, 4);
		} finally { DebugExitRule(GrammarFileName, "conditionalExpressionNoIn"); }
		return retval;

	}
	// $ANTLR end "conditionalExpressionNoIn"

	public class logicalORExpression_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_logicalORExpression();
	partial void Leave_logicalORExpression();

	// $ANTLR start "logicalORExpression"
	// JavaScript.g3:378:1: logicalORExpression : (lhs= logicalANDExpression -> $lhs) ( ( SkipSpace )* op= OR ( SkipSpace )* rhs= logicalANDExpression -> ^( BINARY_EXPR $op $logicalORExpression $rhs) )* ;
	[GrammarRule("logicalORExpression")]
	private JavaScriptParser.logicalORExpression_return logicalORExpression()
	{
		Enter_logicalORExpression();
		EnterRule("logicalORExpression", 59);
		TraceIn("logicalORExpression", 59);
		JavaScriptParser.logicalORExpression_return retval = new JavaScriptParser.logicalORExpression_return();
		retval.Start = (CommonToken)input.LT(1);
		int logicalORExpression_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken op=null;
		CommonToken SkipSpace286=null;
		CommonToken SkipSpace287=null;
		JavaScriptParser.logicalANDExpression_return lhs = default(JavaScriptParser.logicalANDExpression_return);
		JavaScriptParser.logicalANDExpression_return rhs = default(JavaScriptParser.logicalANDExpression_return);

		CommonTree op_tree=null;
		CommonTree SkipSpace286_tree=null;
		CommonTree SkipSpace287_tree=null;
		RewriteRuleITokenStream stream_SkipSpace=new RewriteRuleITokenStream(adaptor,"token SkipSpace");
		RewriteRuleITokenStream stream_OR=new RewriteRuleITokenStream(adaptor,"token OR");
		RewriteRuleSubtreeStream stream_logicalANDExpression=new RewriteRuleSubtreeStream(adaptor,"rule logicalANDExpression");
		try { DebugEnterRule(GrammarFileName, "logicalORExpression");
		DebugLocation(378, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 59)) { return retval; }
			// JavaScript.g3:379:5: ( (lhs= logicalANDExpression -> $lhs) ( ( SkipSpace )* op= OR ( SkipSpace )* rhs= logicalANDExpression -> ^( BINARY_EXPR $op $logicalORExpression $rhs) )* )
			DebugEnterAlt(1);
			// JavaScript.g3:379:7: (lhs= logicalANDExpression -> $lhs) ( ( SkipSpace )* op= OR ( SkipSpace )* rhs= logicalANDExpression -> ^( BINARY_EXPR $op $logicalORExpression $rhs) )*
			{
			DebugLocation(379, 7);
			// JavaScript.g3:379:7: (lhs= logicalANDExpression -> $lhs)
			DebugEnterAlt(1);
			// JavaScript.g3:379:8: lhs= logicalANDExpression
			{
			DebugLocation(379, 11);
			PushFollow(Follow._logicalANDExpression_in_logicalORExpression3263);
			lhs=logicalANDExpression();
			PopFollow();
			if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_logicalANDExpression.Add(lhs.Tree);


			{
			// AST REWRITE
			// elements: lhs
			// token labels: 
			// rule labels: lhs, retval
			// token list labels: 
			// rule list labels: 
			// wildcard labels: 
			if ( state.backtracking == 0 ) {
			retval.Tree = root_0;
			RewriteRuleSubtreeStream stream_lhs=new RewriteRuleSubtreeStream(adaptor,"rule lhs",lhs!=null?lhs.Tree:null);
			RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

			root_0 = (CommonTree)adaptor.Nil();
			// 379:33: -> $lhs
			{
				DebugLocation(379, 37);
				adaptor.AddChild(root_0, stream_lhs.NextTree());

			}

			retval.Tree = root_0;
			}
			}

			}

			DebugLocation(380, 9);
			// JavaScript.g3:380:9: ( ( SkipSpace )* op= OR ( SkipSpace )* rhs= logicalANDExpression -> ^( BINARY_EXPR $op $logicalORExpression $rhs) )*
			try { DebugEnterSubRule(172);
			while (true)
			{
				int alt172=2;
				try { DebugEnterDecision(172, decisionCanBacktrack[172]);
				try
				{
					alt172 = dfa172.Predict(input);
				}
				catch (NoViableAltException nvae)
				{
					DebugRecognitionException(nvae);
					throw;
				}
				} finally { DebugExitDecision(172); }
				switch ( alt172 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:380:10: ( SkipSpace )* op= OR ( SkipSpace )* rhs= logicalANDExpression
					{
					DebugLocation(380, 10);
					// JavaScript.g3:380:10: ( SkipSpace )*
					try { DebugEnterSubRule(170);
					while (true)
					{
						int alt170=2;
						try { DebugEnterDecision(170, decisionCanBacktrack[170]);
						int LA170_0 = input.LA(1);

						if ((LA170_0==SkipSpace))
						{
							alt170=1;
						}


						} finally { DebugExitDecision(170); }
						switch ( alt170 )
						{
						case 1:
							DebugEnterAlt(1);
							// JavaScript.g3:380:10: SkipSpace
							{
							DebugLocation(380, 10);
							SkipSpace286=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_logicalORExpression3280); if (state.failed) return retval;
							if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace286);


							}
							break;

						default:
							goto loop170;
						}
					}

					loop170:
						;

					} finally { DebugExitSubRule(170); }

					DebugLocation(380, 23);
					op=(CommonToken)Match(input,OR,Follow._OR_in_logicalORExpression3285); if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_OR.Add(op);

					DebugLocation(380, 27);
					// JavaScript.g3:380:27: ( SkipSpace )*
					try { DebugEnterSubRule(171);
					while (true)
					{
						int alt171=2;
						try { DebugEnterDecision(171, decisionCanBacktrack[171]);
						int LA171_0 = input.LA(1);

						if ((LA171_0==SkipSpace))
						{
							alt171=1;
						}


						} finally { DebugExitDecision(171); }
						switch ( alt171 )
						{
						case 1:
							DebugEnterAlt(1);
							// JavaScript.g3:380:27: SkipSpace
							{
							DebugLocation(380, 27);
							SkipSpace287=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_logicalORExpression3287); if (state.failed) return retval;
							if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace287);


							}
							break;

						default:
							goto loop171;
						}
					}

					loop171:
						;

					} finally { DebugExitSubRule(171); }

					DebugLocation(380, 41);
					PushFollow(Follow._logicalANDExpression_in_logicalORExpression3292);
					rhs=logicalANDExpression();
					PopFollow();
					if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_logicalANDExpression.Add(rhs.Tree);


					{
					// AST REWRITE
					// elements: op, logicalORExpression, rhs
					// token labels: op
					// rule labels: rhs, retval
					// token list labels: 
					// rule list labels: 
					// wildcard labels: 
					if ( state.backtracking == 0 ) {
					retval.Tree = root_0;
					RewriteRuleITokenStream stream_op=new RewriteRuleITokenStream(adaptor,"token op",op);
					RewriteRuleSubtreeStream stream_rhs=new RewriteRuleSubtreeStream(adaptor,"rule rhs",rhs!=null?rhs.Tree:null);
					RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

					root_0 = (CommonTree)adaptor.Nil();
					// 380:63: -> ^( BINARY_EXPR $op $logicalORExpression $rhs)
					{
						DebugLocation(380, 66);
						// JavaScript.g3:380:66: ^( BINARY_EXPR $op $logicalORExpression $rhs)
						{
						CommonTree root_1 = (CommonTree)adaptor.Nil();
						DebugLocation(380, 68);
						root_1 = (CommonTree)adaptor.BecomeRoot((CommonTree)adaptor.Create(BINARY_EXPR, "BINARY_EXPR"), root_1);

						DebugLocation(380, 81);
						adaptor.AddChild(root_1, stream_op.NextNode());
						DebugLocation(380, 85);
						adaptor.AddChild(root_1, stream_retval.NextTree());
						DebugLocation(380, 106);
						adaptor.AddChild(root_1, stream_rhs.NextTree());

						adaptor.AddChild(root_0, root_1);
						}

					}

					retval.Tree = root_0;
					}
					}

					}
					break;

				default:
					goto loop172;
				}
			}

			loop172:
				;

			} finally { DebugExitSubRule(172); }


			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("logicalORExpression", 59);
			LeaveRule("logicalORExpression", 59);
			Leave_logicalORExpression();
			if (state.backtracking > 0) { Memoize(input, 59, logicalORExpression_StartIndex); }
		}
		DebugLocation(381, 4);
		} finally { DebugExitRule(GrammarFileName, "logicalORExpression"); }
		return retval;

	}
	// $ANTLR end "logicalORExpression"

	public class logicalORExpressionNoIn_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_logicalORExpressionNoIn();
	partial void Leave_logicalORExpressionNoIn();

	// $ANTLR start "logicalORExpressionNoIn"
	// JavaScript.g3:383:1: logicalORExpressionNoIn : (lhs= logicalANDExpressionNoIn -> $lhs) ( ( SkipSpace )* op= OR ( SkipSpace )* rhs= logicalANDExpressionNoIn -> ^( BINARY_EXPR $op $logicalORExpressionNoIn $rhs) )* ;
	[GrammarRule("logicalORExpressionNoIn")]
	private JavaScriptParser.logicalORExpressionNoIn_return logicalORExpressionNoIn()
	{
		Enter_logicalORExpressionNoIn();
		EnterRule("logicalORExpressionNoIn", 60);
		TraceIn("logicalORExpressionNoIn", 60);
		JavaScriptParser.logicalORExpressionNoIn_return retval = new JavaScriptParser.logicalORExpressionNoIn_return();
		retval.Start = (CommonToken)input.LT(1);
		int logicalORExpressionNoIn_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken op=null;
		CommonToken SkipSpace288=null;
		CommonToken SkipSpace289=null;
		JavaScriptParser.logicalANDExpressionNoIn_return lhs = default(JavaScriptParser.logicalANDExpressionNoIn_return);
		JavaScriptParser.logicalANDExpressionNoIn_return rhs = default(JavaScriptParser.logicalANDExpressionNoIn_return);

		CommonTree op_tree=null;
		CommonTree SkipSpace288_tree=null;
		CommonTree SkipSpace289_tree=null;
		RewriteRuleITokenStream stream_SkipSpace=new RewriteRuleITokenStream(adaptor,"token SkipSpace");
		RewriteRuleITokenStream stream_OR=new RewriteRuleITokenStream(adaptor,"token OR");
		RewriteRuleSubtreeStream stream_logicalANDExpressionNoIn=new RewriteRuleSubtreeStream(adaptor,"rule logicalANDExpressionNoIn");
		try { DebugEnterRule(GrammarFileName, "logicalORExpressionNoIn");
		DebugLocation(383, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 60)) { return retval; }
			// JavaScript.g3:384:5: ( (lhs= logicalANDExpressionNoIn -> $lhs) ( ( SkipSpace )* op= OR ( SkipSpace )* rhs= logicalANDExpressionNoIn -> ^( BINARY_EXPR $op $logicalORExpressionNoIn $rhs) )* )
			DebugEnterAlt(1);
			// JavaScript.g3:384:7: (lhs= logicalANDExpressionNoIn -> $lhs) ( ( SkipSpace )* op= OR ( SkipSpace )* rhs= logicalANDExpressionNoIn -> ^( BINARY_EXPR $op $logicalORExpressionNoIn $rhs) )*
			{
			DebugLocation(384, 7);
			// JavaScript.g3:384:7: (lhs= logicalANDExpressionNoIn -> $lhs)
			DebugEnterAlt(1);
			// JavaScript.g3:384:8: lhs= logicalANDExpressionNoIn
			{
			DebugLocation(384, 11);
			PushFollow(Follow._logicalANDExpressionNoIn_in_logicalORExpressionNoIn3330);
			lhs=logicalANDExpressionNoIn();
			PopFollow();
			if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_logicalANDExpressionNoIn.Add(lhs.Tree);


			{
			// AST REWRITE
			// elements: lhs
			// token labels: 
			// rule labels: lhs, retval
			// token list labels: 
			// rule list labels: 
			// wildcard labels: 
			if ( state.backtracking == 0 ) {
			retval.Tree = root_0;
			RewriteRuleSubtreeStream stream_lhs=new RewriteRuleSubtreeStream(adaptor,"rule lhs",lhs!=null?lhs.Tree:null);
			RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

			root_0 = (CommonTree)adaptor.Nil();
			// 384:37: -> $lhs
			{
				DebugLocation(384, 41);
				adaptor.AddChild(root_0, stream_lhs.NextTree());

			}

			retval.Tree = root_0;
			}
			}

			}

			DebugLocation(385, 9);
			// JavaScript.g3:385:9: ( ( SkipSpace )* op= OR ( SkipSpace )* rhs= logicalANDExpressionNoIn -> ^( BINARY_EXPR $op $logicalORExpressionNoIn $rhs) )*
			try { DebugEnterSubRule(175);
			while (true)
			{
				int alt175=2;
				try { DebugEnterDecision(175, decisionCanBacktrack[175]);
				try
				{
					alt175 = dfa175.Predict(input);
				}
				catch (NoViableAltException nvae)
				{
					DebugRecognitionException(nvae);
					throw;
				}
				} finally { DebugExitDecision(175); }
				switch ( alt175 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:385:10: ( SkipSpace )* op= OR ( SkipSpace )* rhs= logicalANDExpressionNoIn
					{
					DebugLocation(385, 10);
					// JavaScript.g3:385:10: ( SkipSpace )*
					try { DebugEnterSubRule(173);
					while (true)
					{
						int alt173=2;
						try { DebugEnterDecision(173, decisionCanBacktrack[173]);
						int LA173_0 = input.LA(1);

						if ((LA173_0==SkipSpace))
						{
							alt173=1;
						}


						} finally { DebugExitDecision(173); }
						switch ( alt173 )
						{
						case 1:
							DebugEnterAlt(1);
							// JavaScript.g3:385:10: SkipSpace
							{
							DebugLocation(385, 10);
							SkipSpace288=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_logicalORExpressionNoIn3347); if (state.failed) return retval;
							if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace288);


							}
							break;

						default:
							goto loop173;
						}
					}

					loop173:
						;

					} finally { DebugExitSubRule(173); }

					DebugLocation(385, 23);
					op=(CommonToken)Match(input,OR,Follow._OR_in_logicalORExpressionNoIn3352); if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_OR.Add(op);

					DebugLocation(385, 27);
					// JavaScript.g3:385:27: ( SkipSpace )*
					try { DebugEnterSubRule(174);
					while (true)
					{
						int alt174=2;
						try { DebugEnterDecision(174, decisionCanBacktrack[174]);
						int LA174_0 = input.LA(1);

						if ((LA174_0==SkipSpace))
						{
							alt174=1;
						}


						} finally { DebugExitDecision(174); }
						switch ( alt174 )
						{
						case 1:
							DebugEnterAlt(1);
							// JavaScript.g3:385:27: SkipSpace
							{
							DebugLocation(385, 27);
							SkipSpace289=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_logicalORExpressionNoIn3354); if (state.failed) return retval;
							if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace289);


							}
							break;

						default:
							goto loop174;
						}
					}

					loop174:
						;

					} finally { DebugExitSubRule(174); }

					DebugLocation(385, 41);
					PushFollow(Follow._logicalANDExpressionNoIn_in_logicalORExpressionNoIn3359);
					rhs=logicalANDExpressionNoIn();
					PopFollow();
					if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_logicalANDExpressionNoIn.Add(rhs.Tree);


					{
					// AST REWRITE
					// elements: op, logicalORExpressionNoIn, rhs
					// token labels: op
					// rule labels: rhs, retval
					// token list labels: 
					// rule list labels: 
					// wildcard labels: 
					if ( state.backtracking == 0 ) {
					retval.Tree = root_0;
					RewriteRuleITokenStream stream_op=new RewriteRuleITokenStream(adaptor,"token op",op);
					RewriteRuleSubtreeStream stream_rhs=new RewriteRuleSubtreeStream(adaptor,"rule rhs",rhs!=null?rhs.Tree:null);
					RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

					root_0 = (CommonTree)adaptor.Nil();
					// 385:67: -> ^( BINARY_EXPR $op $logicalORExpressionNoIn $rhs)
					{
						DebugLocation(385, 70);
						// JavaScript.g3:385:70: ^( BINARY_EXPR $op $logicalORExpressionNoIn $rhs)
						{
						CommonTree root_1 = (CommonTree)adaptor.Nil();
						DebugLocation(385, 72);
						root_1 = (CommonTree)adaptor.BecomeRoot((CommonTree)adaptor.Create(BINARY_EXPR, "BINARY_EXPR"), root_1);

						DebugLocation(385, 85);
						adaptor.AddChild(root_1, stream_op.NextNode());
						DebugLocation(385, 89);
						adaptor.AddChild(root_1, stream_retval.NextTree());
						DebugLocation(385, 114);
						adaptor.AddChild(root_1, stream_rhs.NextTree());

						adaptor.AddChild(root_0, root_1);
						}

					}

					retval.Tree = root_0;
					}
					}

					}
					break;

				default:
					goto loop175;
				}
			}

			loop175:
				;

			} finally { DebugExitSubRule(175); }


			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("logicalORExpressionNoIn", 60);
			LeaveRule("logicalORExpressionNoIn", 60);
			Leave_logicalORExpressionNoIn();
			if (state.backtracking > 0) { Memoize(input, 60, logicalORExpressionNoIn_StartIndex); }
		}
		DebugLocation(386, 4);
		} finally { DebugExitRule(GrammarFileName, "logicalORExpressionNoIn"); }
		return retval;

	}
	// $ANTLR end "logicalORExpressionNoIn"

	public class logicalANDExpression_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_logicalANDExpression();
	partial void Leave_logicalANDExpression();

	// $ANTLR start "logicalANDExpression"
	// JavaScript.g3:388:1: logicalANDExpression : (lhs= bitwiseORExpression -> $lhs) ( ( SkipSpace )* op= AND ( SkipSpace )* rhs= bitwiseORExpression -> ^( BINARY_EXPR $op $logicalANDExpression $rhs) )* ;
	[GrammarRule("logicalANDExpression")]
	private JavaScriptParser.logicalANDExpression_return logicalANDExpression()
	{
		Enter_logicalANDExpression();
		EnterRule("logicalANDExpression", 61);
		TraceIn("logicalANDExpression", 61);
		JavaScriptParser.logicalANDExpression_return retval = new JavaScriptParser.logicalANDExpression_return();
		retval.Start = (CommonToken)input.LT(1);
		int logicalANDExpression_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken op=null;
		CommonToken SkipSpace290=null;
		CommonToken SkipSpace291=null;
		JavaScriptParser.bitwiseORExpression_return lhs = default(JavaScriptParser.bitwiseORExpression_return);
		JavaScriptParser.bitwiseORExpression_return rhs = default(JavaScriptParser.bitwiseORExpression_return);

		CommonTree op_tree=null;
		CommonTree SkipSpace290_tree=null;
		CommonTree SkipSpace291_tree=null;
		RewriteRuleITokenStream stream_SkipSpace=new RewriteRuleITokenStream(adaptor,"token SkipSpace");
		RewriteRuleITokenStream stream_AND=new RewriteRuleITokenStream(adaptor,"token AND");
		RewriteRuleSubtreeStream stream_bitwiseORExpression=new RewriteRuleSubtreeStream(adaptor,"rule bitwiseORExpression");
		try { DebugEnterRule(GrammarFileName, "logicalANDExpression");
		DebugLocation(388, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 61)) { return retval; }
			// JavaScript.g3:389:5: ( (lhs= bitwiseORExpression -> $lhs) ( ( SkipSpace )* op= AND ( SkipSpace )* rhs= bitwiseORExpression -> ^( BINARY_EXPR $op $logicalANDExpression $rhs) )* )
			DebugEnterAlt(1);
			// JavaScript.g3:389:7: (lhs= bitwiseORExpression -> $lhs) ( ( SkipSpace )* op= AND ( SkipSpace )* rhs= bitwiseORExpression -> ^( BINARY_EXPR $op $logicalANDExpression $rhs) )*
			{
			DebugLocation(389, 7);
			// JavaScript.g3:389:7: (lhs= bitwiseORExpression -> $lhs)
			DebugEnterAlt(1);
			// JavaScript.g3:389:8: lhs= bitwiseORExpression
			{
			DebugLocation(389, 11);
			PushFollow(Follow._bitwiseORExpression_in_logicalANDExpression3397);
			lhs=bitwiseORExpression();
			PopFollow();
			if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_bitwiseORExpression.Add(lhs.Tree);


			{
			// AST REWRITE
			// elements: lhs
			// token labels: 
			// rule labels: lhs, retval
			// token list labels: 
			// rule list labels: 
			// wildcard labels: 
			if ( state.backtracking == 0 ) {
			retval.Tree = root_0;
			RewriteRuleSubtreeStream stream_lhs=new RewriteRuleSubtreeStream(adaptor,"rule lhs",lhs!=null?lhs.Tree:null);
			RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

			root_0 = (CommonTree)adaptor.Nil();
			// 389:32: -> $lhs
			{
				DebugLocation(389, 36);
				adaptor.AddChild(root_0, stream_lhs.NextTree());

			}

			retval.Tree = root_0;
			}
			}

			}

			DebugLocation(390, 9);
			// JavaScript.g3:390:9: ( ( SkipSpace )* op= AND ( SkipSpace )* rhs= bitwiseORExpression -> ^( BINARY_EXPR $op $logicalANDExpression $rhs) )*
			try { DebugEnterSubRule(178);
			while (true)
			{
				int alt178=2;
				try { DebugEnterDecision(178, decisionCanBacktrack[178]);
				try
				{
					alt178 = dfa178.Predict(input);
				}
				catch (NoViableAltException nvae)
				{
					DebugRecognitionException(nvae);
					throw;
				}
				} finally { DebugExitDecision(178); }
				switch ( alt178 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:390:10: ( SkipSpace )* op= AND ( SkipSpace )* rhs= bitwiseORExpression
					{
					DebugLocation(390, 10);
					// JavaScript.g3:390:10: ( SkipSpace )*
					try { DebugEnterSubRule(176);
					while (true)
					{
						int alt176=2;
						try { DebugEnterDecision(176, decisionCanBacktrack[176]);
						int LA176_0 = input.LA(1);

						if ((LA176_0==SkipSpace))
						{
							alt176=1;
						}


						} finally { DebugExitDecision(176); }
						switch ( alt176 )
						{
						case 1:
							DebugEnterAlt(1);
							// JavaScript.g3:390:10: SkipSpace
							{
							DebugLocation(390, 10);
							SkipSpace290=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_logicalANDExpression3414); if (state.failed) return retval;
							if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace290);


							}
							break;

						default:
							goto loop176;
						}
					}

					loop176:
						;

					} finally { DebugExitSubRule(176); }

					DebugLocation(390, 23);
					op=(CommonToken)Match(input,AND,Follow._AND_in_logicalANDExpression3419); if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_AND.Add(op);

					DebugLocation(390, 28);
					// JavaScript.g3:390:28: ( SkipSpace )*
					try { DebugEnterSubRule(177);
					while (true)
					{
						int alt177=2;
						try { DebugEnterDecision(177, decisionCanBacktrack[177]);
						int LA177_0 = input.LA(1);

						if ((LA177_0==SkipSpace))
						{
							alt177=1;
						}


						} finally { DebugExitDecision(177); }
						switch ( alt177 )
						{
						case 1:
							DebugEnterAlt(1);
							// JavaScript.g3:390:28: SkipSpace
							{
							DebugLocation(390, 28);
							SkipSpace291=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_logicalANDExpression3421); if (state.failed) return retval;
							if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace291);


							}
							break;

						default:
							goto loop177;
						}
					}

					loop177:
						;

					} finally { DebugExitSubRule(177); }

					DebugLocation(390, 42);
					PushFollow(Follow._bitwiseORExpression_in_logicalANDExpression3426);
					rhs=bitwiseORExpression();
					PopFollow();
					if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_bitwiseORExpression.Add(rhs.Tree);


					{
					// AST REWRITE
					// elements: op, logicalANDExpression, rhs
					// token labels: op
					// rule labels: rhs, retval
					// token list labels: 
					// rule list labels: 
					// wildcard labels: 
					if ( state.backtracking == 0 ) {
					retval.Tree = root_0;
					RewriteRuleITokenStream stream_op=new RewriteRuleITokenStream(adaptor,"token op",op);
					RewriteRuleSubtreeStream stream_rhs=new RewriteRuleSubtreeStream(adaptor,"rule rhs",rhs!=null?rhs.Tree:null);
					RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

					root_0 = (CommonTree)adaptor.Nil();
					// 390:63: -> ^( BINARY_EXPR $op $logicalANDExpression $rhs)
					{
						DebugLocation(390, 66);
						// JavaScript.g3:390:66: ^( BINARY_EXPR $op $logicalANDExpression $rhs)
						{
						CommonTree root_1 = (CommonTree)adaptor.Nil();
						DebugLocation(390, 68);
						root_1 = (CommonTree)adaptor.BecomeRoot((CommonTree)adaptor.Create(BINARY_EXPR, "BINARY_EXPR"), root_1);

						DebugLocation(390, 81);
						adaptor.AddChild(root_1, stream_op.NextNode());
						DebugLocation(390, 85);
						adaptor.AddChild(root_1, stream_retval.NextTree());
						DebugLocation(390, 107);
						adaptor.AddChild(root_1, stream_rhs.NextTree());

						adaptor.AddChild(root_0, root_1);
						}

					}

					retval.Tree = root_0;
					}
					}

					}
					break;

				default:
					goto loop178;
				}
			}

			loop178:
				;

			} finally { DebugExitSubRule(178); }


			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("logicalANDExpression", 61);
			LeaveRule("logicalANDExpression", 61);
			Leave_logicalANDExpression();
			if (state.backtracking > 0) { Memoize(input, 61, logicalANDExpression_StartIndex); }
		}
		DebugLocation(391, 4);
		} finally { DebugExitRule(GrammarFileName, "logicalANDExpression"); }
		return retval;

	}
	// $ANTLR end "logicalANDExpression"

	public class logicalANDExpressionNoIn_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_logicalANDExpressionNoIn();
	partial void Leave_logicalANDExpressionNoIn();

	// $ANTLR start "logicalANDExpressionNoIn"
	// JavaScript.g3:393:1: logicalANDExpressionNoIn : (lhs= bitwiseORExpressionNoIn -> $lhs) ( ( SkipSpace )* op= AND ( SkipSpace )* rhs= bitwiseORExpressionNoIn -> ^( BINARY_EXPR $op $logicalANDExpressionNoIn $rhs) )* ;
	[GrammarRule("logicalANDExpressionNoIn")]
	private JavaScriptParser.logicalANDExpressionNoIn_return logicalANDExpressionNoIn()
	{
		Enter_logicalANDExpressionNoIn();
		EnterRule("logicalANDExpressionNoIn", 62);
		TraceIn("logicalANDExpressionNoIn", 62);
		JavaScriptParser.logicalANDExpressionNoIn_return retval = new JavaScriptParser.logicalANDExpressionNoIn_return();
		retval.Start = (CommonToken)input.LT(1);
		int logicalANDExpressionNoIn_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken op=null;
		CommonToken SkipSpace292=null;
		CommonToken SkipSpace293=null;
		JavaScriptParser.bitwiseORExpressionNoIn_return lhs = default(JavaScriptParser.bitwiseORExpressionNoIn_return);
		JavaScriptParser.bitwiseORExpressionNoIn_return rhs = default(JavaScriptParser.bitwiseORExpressionNoIn_return);

		CommonTree op_tree=null;
		CommonTree SkipSpace292_tree=null;
		CommonTree SkipSpace293_tree=null;
		RewriteRuleITokenStream stream_SkipSpace=new RewriteRuleITokenStream(adaptor,"token SkipSpace");
		RewriteRuleITokenStream stream_AND=new RewriteRuleITokenStream(adaptor,"token AND");
		RewriteRuleSubtreeStream stream_bitwiseORExpressionNoIn=new RewriteRuleSubtreeStream(adaptor,"rule bitwiseORExpressionNoIn");
		try { DebugEnterRule(GrammarFileName, "logicalANDExpressionNoIn");
		DebugLocation(393, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 62)) { return retval; }
			// JavaScript.g3:394:5: ( (lhs= bitwiseORExpressionNoIn -> $lhs) ( ( SkipSpace )* op= AND ( SkipSpace )* rhs= bitwiseORExpressionNoIn -> ^( BINARY_EXPR $op $logicalANDExpressionNoIn $rhs) )* )
			DebugEnterAlt(1);
			// JavaScript.g3:394:7: (lhs= bitwiseORExpressionNoIn -> $lhs) ( ( SkipSpace )* op= AND ( SkipSpace )* rhs= bitwiseORExpressionNoIn -> ^( BINARY_EXPR $op $logicalANDExpressionNoIn $rhs) )*
			{
			DebugLocation(394, 7);
			// JavaScript.g3:394:7: (lhs= bitwiseORExpressionNoIn -> $lhs)
			DebugEnterAlt(1);
			// JavaScript.g3:394:8: lhs= bitwiseORExpressionNoIn
			{
			DebugLocation(394, 11);
			PushFollow(Follow._bitwiseORExpressionNoIn_in_logicalANDExpressionNoIn3464);
			lhs=bitwiseORExpressionNoIn();
			PopFollow();
			if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_bitwiseORExpressionNoIn.Add(lhs.Tree);


			{
			// AST REWRITE
			// elements: lhs
			// token labels: 
			// rule labels: lhs, retval
			// token list labels: 
			// rule list labels: 
			// wildcard labels: 
			if ( state.backtracking == 0 ) {
			retval.Tree = root_0;
			RewriteRuleSubtreeStream stream_lhs=new RewriteRuleSubtreeStream(adaptor,"rule lhs",lhs!=null?lhs.Tree:null);
			RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

			root_0 = (CommonTree)adaptor.Nil();
			// 394:36: -> $lhs
			{
				DebugLocation(394, 40);
				adaptor.AddChild(root_0, stream_lhs.NextTree());

			}

			retval.Tree = root_0;
			}
			}

			}

			DebugLocation(395, 9);
			// JavaScript.g3:395:9: ( ( SkipSpace )* op= AND ( SkipSpace )* rhs= bitwiseORExpressionNoIn -> ^( BINARY_EXPR $op $logicalANDExpressionNoIn $rhs) )*
			try { DebugEnterSubRule(181);
			while (true)
			{
				int alt181=2;
				try { DebugEnterDecision(181, decisionCanBacktrack[181]);
				try
				{
					alt181 = dfa181.Predict(input);
				}
				catch (NoViableAltException nvae)
				{
					DebugRecognitionException(nvae);
					throw;
				}
				} finally { DebugExitDecision(181); }
				switch ( alt181 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:395:10: ( SkipSpace )* op= AND ( SkipSpace )* rhs= bitwiseORExpressionNoIn
					{
					DebugLocation(395, 10);
					// JavaScript.g3:395:10: ( SkipSpace )*
					try { DebugEnterSubRule(179);
					while (true)
					{
						int alt179=2;
						try { DebugEnterDecision(179, decisionCanBacktrack[179]);
						int LA179_0 = input.LA(1);

						if ((LA179_0==SkipSpace))
						{
							alt179=1;
						}


						} finally { DebugExitDecision(179); }
						switch ( alt179 )
						{
						case 1:
							DebugEnterAlt(1);
							// JavaScript.g3:395:10: SkipSpace
							{
							DebugLocation(395, 10);
							SkipSpace292=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_logicalANDExpressionNoIn3481); if (state.failed) return retval;
							if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace292);


							}
							break;

						default:
							goto loop179;
						}
					}

					loop179:
						;

					} finally { DebugExitSubRule(179); }

					DebugLocation(395, 23);
					op=(CommonToken)Match(input,AND,Follow._AND_in_logicalANDExpressionNoIn3486); if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_AND.Add(op);

					DebugLocation(395, 28);
					// JavaScript.g3:395:28: ( SkipSpace )*
					try { DebugEnterSubRule(180);
					while (true)
					{
						int alt180=2;
						try { DebugEnterDecision(180, decisionCanBacktrack[180]);
						int LA180_0 = input.LA(1);

						if ((LA180_0==SkipSpace))
						{
							alt180=1;
						}


						} finally { DebugExitDecision(180); }
						switch ( alt180 )
						{
						case 1:
							DebugEnterAlt(1);
							// JavaScript.g3:395:28: SkipSpace
							{
							DebugLocation(395, 28);
							SkipSpace293=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_logicalANDExpressionNoIn3488); if (state.failed) return retval;
							if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace293);


							}
							break;

						default:
							goto loop180;
						}
					}

					loop180:
						;

					} finally { DebugExitSubRule(180); }

					DebugLocation(395, 42);
					PushFollow(Follow._bitwiseORExpressionNoIn_in_logicalANDExpressionNoIn3493);
					rhs=bitwiseORExpressionNoIn();
					PopFollow();
					if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_bitwiseORExpressionNoIn.Add(rhs.Tree);


					{
					// AST REWRITE
					// elements: op, logicalANDExpressionNoIn, rhs
					// token labels: op
					// rule labels: rhs, retval
					// token list labels: 
					// rule list labels: 
					// wildcard labels: 
					if ( state.backtracking == 0 ) {
					retval.Tree = root_0;
					RewriteRuleITokenStream stream_op=new RewriteRuleITokenStream(adaptor,"token op",op);
					RewriteRuleSubtreeStream stream_rhs=new RewriteRuleSubtreeStream(adaptor,"rule rhs",rhs!=null?rhs.Tree:null);
					RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

					root_0 = (CommonTree)adaptor.Nil();
					// 395:67: -> ^( BINARY_EXPR $op $logicalANDExpressionNoIn $rhs)
					{
						DebugLocation(395, 70);
						// JavaScript.g3:395:70: ^( BINARY_EXPR $op $logicalANDExpressionNoIn $rhs)
						{
						CommonTree root_1 = (CommonTree)adaptor.Nil();
						DebugLocation(395, 72);
						root_1 = (CommonTree)adaptor.BecomeRoot((CommonTree)adaptor.Create(BINARY_EXPR, "BINARY_EXPR"), root_1);

						DebugLocation(395, 85);
						adaptor.AddChild(root_1, stream_op.NextNode());
						DebugLocation(395, 89);
						adaptor.AddChild(root_1, stream_retval.NextTree());
						DebugLocation(395, 115);
						adaptor.AddChild(root_1, stream_rhs.NextTree());

						adaptor.AddChild(root_0, root_1);
						}

					}

					retval.Tree = root_0;
					}
					}

					}
					break;

				default:
					goto loop181;
				}
			}

			loop181:
				;

			} finally { DebugExitSubRule(181); }


			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("logicalANDExpressionNoIn", 62);
			LeaveRule("logicalANDExpressionNoIn", 62);
			Leave_logicalANDExpressionNoIn();
			if (state.backtracking > 0) { Memoize(input, 62, logicalANDExpressionNoIn_StartIndex); }
		}
		DebugLocation(396, 4);
		} finally { DebugExitRule(GrammarFileName, "logicalANDExpressionNoIn"); }
		return retval;

	}
	// $ANTLR end "logicalANDExpressionNoIn"

	public class bitwiseORExpression_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_bitwiseORExpression();
	partial void Leave_bitwiseORExpression();

	// $ANTLR start "bitwiseORExpression"
	// JavaScript.g3:398:1: bitwiseORExpression : (lhs= bitwiseXORExpression -> $lhs) ( ( SkipSpace )* op= BIT_OR ( SkipSpace )* rhs= bitwiseXORExpression -> ^( BINARY_EXPR $op $bitwiseORExpression $rhs) )* ;
	[GrammarRule("bitwiseORExpression")]
	private JavaScriptParser.bitwiseORExpression_return bitwiseORExpression()
	{
		Enter_bitwiseORExpression();
		EnterRule("bitwiseORExpression", 63);
		TraceIn("bitwiseORExpression", 63);
		JavaScriptParser.bitwiseORExpression_return retval = new JavaScriptParser.bitwiseORExpression_return();
		retval.Start = (CommonToken)input.LT(1);
		int bitwiseORExpression_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken op=null;
		CommonToken SkipSpace294=null;
		CommonToken SkipSpace295=null;
		JavaScriptParser.bitwiseXORExpression_return lhs = default(JavaScriptParser.bitwiseXORExpression_return);
		JavaScriptParser.bitwiseXORExpression_return rhs = default(JavaScriptParser.bitwiseXORExpression_return);

		CommonTree op_tree=null;
		CommonTree SkipSpace294_tree=null;
		CommonTree SkipSpace295_tree=null;
		RewriteRuleITokenStream stream_SkipSpace=new RewriteRuleITokenStream(adaptor,"token SkipSpace");
		RewriteRuleITokenStream stream_BIT_OR=new RewriteRuleITokenStream(adaptor,"token BIT_OR");
		RewriteRuleSubtreeStream stream_bitwiseXORExpression=new RewriteRuleSubtreeStream(adaptor,"rule bitwiseXORExpression");
		try { DebugEnterRule(GrammarFileName, "bitwiseORExpression");
		DebugLocation(398, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 63)) { return retval; }
			// JavaScript.g3:399:5: ( (lhs= bitwiseXORExpression -> $lhs) ( ( SkipSpace )* op= BIT_OR ( SkipSpace )* rhs= bitwiseXORExpression -> ^( BINARY_EXPR $op $bitwiseORExpression $rhs) )* )
			DebugEnterAlt(1);
			// JavaScript.g3:399:7: (lhs= bitwiseXORExpression -> $lhs) ( ( SkipSpace )* op= BIT_OR ( SkipSpace )* rhs= bitwiseXORExpression -> ^( BINARY_EXPR $op $bitwiseORExpression $rhs) )*
			{
			DebugLocation(399, 7);
			// JavaScript.g3:399:7: (lhs= bitwiseXORExpression -> $lhs)
			DebugEnterAlt(1);
			// JavaScript.g3:399:8: lhs= bitwiseXORExpression
			{
			DebugLocation(399, 11);
			PushFollow(Follow._bitwiseXORExpression_in_bitwiseORExpression3531);
			lhs=bitwiseXORExpression();
			PopFollow();
			if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_bitwiseXORExpression.Add(lhs.Tree);


			{
			// AST REWRITE
			// elements: lhs
			// token labels: 
			// rule labels: lhs, retval
			// token list labels: 
			// rule list labels: 
			// wildcard labels: 
			if ( state.backtracking == 0 ) {
			retval.Tree = root_0;
			RewriteRuleSubtreeStream stream_lhs=new RewriteRuleSubtreeStream(adaptor,"rule lhs",lhs!=null?lhs.Tree:null);
			RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

			root_0 = (CommonTree)adaptor.Nil();
			// 399:33: -> $lhs
			{
				DebugLocation(399, 37);
				adaptor.AddChild(root_0, stream_lhs.NextTree());

			}

			retval.Tree = root_0;
			}
			}

			}

			DebugLocation(400, 9);
			// JavaScript.g3:400:9: ( ( SkipSpace )* op= BIT_OR ( SkipSpace )* rhs= bitwiseXORExpression -> ^( BINARY_EXPR $op $bitwiseORExpression $rhs) )*
			try { DebugEnterSubRule(184);
			while (true)
			{
				int alt184=2;
				try { DebugEnterDecision(184, decisionCanBacktrack[184]);
				try
				{
					alt184 = dfa184.Predict(input);
				}
				catch (NoViableAltException nvae)
				{
					DebugRecognitionException(nvae);
					throw;
				}
				} finally { DebugExitDecision(184); }
				switch ( alt184 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:400:10: ( SkipSpace )* op= BIT_OR ( SkipSpace )* rhs= bitwiseXORExpression
					{
					DebugLocation(400, 10);
					// JavaScript.g3:400:10: ( SkipSpace )*
					try { DebugEnterSubRule(182);
					while (true)
					{
						int alt182=2;
						try { DebugEnterDecision(182, decisionCanBacktrack[182]);
						int LA182_0 = input.LA(1);

						if ((LA182_0==SkipSpace))
						{
							alt182=1;
						}


						} finally { DebugExitDecision(182); }
						switch ( alt182 )
						{
						case 1:
							DebugEnterAlt(1);
							// JavaScript.g3:400:10: SkipSpace
							{
							DebugLocation(400, 10);
							SkipSpace294=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_bitwiseORExpression3548); if (state.failed) return retval;
							if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace294);


							}
							break;

						default:
							goto loop182;
						}
					}

					loop182:
						;

					} finally { DebugExitSubRule(182); }

					DebugLocation(400, 23);
					op=(CommonToken)Match(input,BIT_OR,Follow._BIT_OR_in_bitwiseORExpression3553); if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_BIT_OR.Add(op);

					DebugLocation(400, 31);
					// JavaScript.g3:400:31: ( SkipSpace )*
					try { DebugEnterSubRule(183);
					while (true)
					{
						int alt183=2;
						try { DebugEnterDecision(183, decisionCanBacktrack[183]);
						int LA183_0 = input.LA(1);

						if ((LA183_0==SkipSpace))
						{
							alt183=1;
						}


						} finally { DebugExitDecision(183); }
						switch ( alt183 )
						{
						case 1:
							DebugEnterAlt(1);
							// JavaScript.g3:400:31: SkipSpace
							{
							DebugLocation(400, 31);
							SkipSpace295=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_bitwiseORExpression3555); if (state.failed) return retval;
							if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace295);


							}
							break;

						default:
							goto loop183;
						}
					}

					loop183:
						;

					} finally { DebugExitSubRule(183); }

					DebugLocation(400, 45);
					PushFollow(Follow._bitwiseXORExpression_in_bitwiseORExpression3560);
					rhs=bitwiseXORExpression();
					PopFollow();
					if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_bitwiseXORExpression.Add(rhs.Tree);


					{
					// AST REWRITE
					// elements: op, bitwiseORExpression, rhs
					// token labels: op
					// rule labels: rhs, retval
					// token list labels: 
					// rule list labels: 
					// wildcard labels: 
					if ( state.backtracking == 0 ) {
					retval.Tree = root_0;
					RewriteRuleITokenStream stream_op=new RewriteRuleITokenStream(adaptor,"token op",op);
					RewriteRuleSubtreeStream stream_rhs=new RewriteRuleSubtreeStream(adaptor,"rule rhs",rhs!=null?rhs.Tree:null);
					RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

					root_0 = (CommonTree)adaptor.Nil();
					// 400:67: -> ^( BINARY_EXPR $op $bitwiseORExpression $rhs)
					{
						DebugLocation(400, 70);
						// JavaScript.g3:400:70: ^( BINARY_EXPR $op $bitwiseORExpression $rhs)
						{
						CommonTree root_1 = (CommonTree)adaptor.Nil();
						DebugLocation(400, 72);
						root_1 = (CommonTree)adaptor.BecomeRoot((CommonTree)adaptor.Create(BINARY_EXPR, "BINARY_EXPR"), root_1);

						DebugLocation(400, 85);
						adaptor.AddChild(root_1, stream_op.NextNode());
						DebugLocation(400, 89);
						adaptor.AddChild(root_1, stream_retval.NextTree());
						DebugLocation(400, 110);
						adaptor.AddChild(root_1, stream_rhs.NextTree());

						adaptor.AddChild(root_0, root_1);
						}

					}

					retval.Tree = root_0;
					}
					}

					}
					break;

				default:
					goto loop184;
				}
			}

			loop184:
				;

			} finally { DebugExitSubRule(184); }


			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("bitwiseORExpression", 63);
			LeaveRule("bitwiseORExpression", 63);
			Leave_bitwiseORExpression();
			if (state.backtracking > 0) { Memoize(input, 63, bitwiseORExpression_StartIndex); }
		}
		DebugLocation(401, 4);
		} finally { DebugExitRule(GrammarFileName, "bitwiseORExpression"); }
		return retval;

	}
	// $ANTLR end "bitwiseORExpression"

	public class bitwiseORExpressionNoIn_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_bitwiseORExpressionNoIn();
	partial void Leave_bitwiseORExpressionNoIn();

	// $ANTLR start "bitwiseORExpressionNoIn"
	// JavaScript.g3:403:1: bitwiseORExpressionNoIn : (lhs= bitwiseXORExpressionNoIn -> $lhs) ( ( SkipSpace )* op= BIT_OR ( SkipSpace )* rhs= bitwiseXORExpressionNoIn -> ^( BINARY_EXPR $op $bitwiseORExpressionNoIn $rhs) )* ;
	[GrammarRule("bitwiseORExpressionNoIn")]
	private JavaScriptParser.bitwiseORExpressionNoIn_return bitwiseORExpressionNoIn()
	{
		Enter_bitwiseORExpressionNoIn();
		EnterRule("bitwiseORExpressionNoIn", 64);
		TraceIn("bitwiseORExpressionNoIn", 64);
		JavaScriptParser.bitwiseORExpressionNoIn_return retval = new JavaScriptParser.bitwiseORExpressionNoIn_return();
		retval.Start = (CommonToken)input.LT(1);
		int bitwiseORExpressionNoIn_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken op=null;
		CommonToken SkipSpace296=null;
		CommonToken SkipSpace297=null;
		JavaScriptParser.bitwiseXORExpressionNoIn_return lhs = default(JavaScriptParser.bitwiseXORExpressionNoIn_return);
		JavaScriptParser.bitwiseXORExpressionNoIn_return rhs = default(JavaScriptParser.bitwiseXORExpressionNoIn_return);

		CommonTree op_tree=null;
		CommonTree SkipSpace296_tree=null;
		CommonTree SkipSpace297_tree=null;
		RewriteRuleITokenStream stream_SkipSpace=new RewriteRuleITokenStream(adaptor,"token SkipSpace");
		RewriteRuleITokenStream stream_BIT_OR=new RewriteRuleITokenStream(adaptor,"token BIT_OR");
		RewriteRuleSubtreeStream stream_bitwiseXORExpressionNoIn=new RewriteRuleSubtreeStream(adaptor,"rule bitwiseXORExpressionNoIn");
		try { DebugEnterRule(GrammarFileName, "bitwiseORExpressionNoIn");
		DebugLocation(403, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 64)) { return retval; }
			// JavaScript.g3:404:5: ( (lhs= bitwiseXORExpressionNoIn -> $lhs) ( ( SkipSpace )* op= BIT_OR ( SkipSpace )* rhs= bitwiseXORExpressionNoIn -> ^( BINARY_EXPR $op $bitwiseORExpressionNoIn $rhs) )* )
			DebugEnterAlt(1);
			// JavaScript.g3:404:7: (lhs= bitwiseXORExpressionNoIn -> $lhs) ( ( SkipSpace )* op= BIT_OR ( SkipSpace )* rhs= bitwiseXORExpressionNoIn -> ^( BINARY_EXPR $op $bitwiseORExpressionNoIn $rhs) )*
			{
			DebugLocation(404, 7);
			// JavaScript.g3:404:7: (lhs= bitwiseXORExpressionNoIn -> $lhs)
			DebugEnterAlt(1);
			// JavaScript.g3:404:8: lhs= bitwiseXORExpressionNoIn
			{
			DebugLocation(404, 11);
			PushFollow(Follow._bitwiseXORExpressionNoIn_in_bitwiseORExpressionNoIn3598);
			lhs=bitwiseXORExpressionNoIn();
			PopFollow();
			if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_bitwiseXORExpressionNoIn.Add(lhs.Tree);


			{
			// AST REWRITE
			// elements: lhs
			// token labels: 
			// rule labels: lhs, retval
			// token list labels: 
			// rule list labels: 
			// wildcard labels: 
			if ( state.backtracking == 0 ) {
			retval.Tree = root_0;
			RewriteRuleSubtreeStream stream_lhs=new RewriteRuleSubtreeStream(adaptor,"rule lhs",lhs!=null?lhs.Tree:null);
			RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

			root_0 = (CommonTree)adaptor.Nil();
			// 404:37: -> $lhs
			{
				DebugLocation(404, 41);
				adaptor.AddChild(root_0, stream_lhs.NextTree());

			}

			retval.Tree = root_0;
			}
			}

			}

			DebugLocation(405, 9);
			// JavaScript.g3:405:9: ( ( SkipSpace )* op= BIT_OR ( SkipSpace )* rhs= bitwiseXORExpressionNoIn -> ^( BINARY_EXPR $op $bitwiseORExpressionNoIn $rhs) )*
			try { DebugEnterSubRule(187);
			while (true)
			{
				int alt187=2;
				try { DebugEnterDecision(187, decisionCanBacktrack[187]);
				try
				{
					alt187 = dfa187.Predict(input);
				}
				catch (NoViableAltException nvae)
				{
					DebugRecognitionException(nvae);
					throw;
				}
				} finally { DebugExitDecision(187); }
				switch ( alt187 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:405:10: ( SkipSpace )* op= BIT_OR ( SkipSpace )* rhs= bitwiseXORExpressionNoIn
					{
					DebugLocation(405, 10);
					// JavaScript.g3:405:10: ( SkipSpace )*
					try { DebugEnterSubRule(185);
					while (true)
					{
						int alt185=2;
						try { DebugEnterDecision(185, decisionCanBacktrack[185]);
						int LA185_0 = input.LA(1);

						if ((LA185_0==SkipSpace))
						{
							alt185=1;
						}


						} finally { DebugExitDecision(185); }
						switch ( alt185 )
						{
						case 1:
							DebugEnterAlt(1);
							// JavaScript.g3:405:10: SkipSpace
							{
							DebugLocation(405, 10);
							SkipSpace296=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_bitwiseORExpressionNoIn3615); if (state.failed) return retval;
							if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace296);


							}
							break;

						default:
							goto loop185;
						}
					}

					loop185:
						;

					} finally { DebugExitSubRule(185); }

					DebugLocation(405, 23);
					op=(CommonToken)Match(input,BIT_OR,Follow._BIT_OR_in_bitwiseORExpressionNoIn3620); if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_BIT_OR.Add(op);

					DebugLocation(405, 31);
					// JavaScript.g3:405:31: ( SkipSpace )*
					try { DebugEnterSubRule(186);
					while (true)
					{
						int alt186=2;
						try { DebugEnterDecision(186, decisionCanBacktrack[186]);
						int LA186_0 = input.LA(1);

						if ((LA186_0==SkipSpace))
						{
							alt186=1;
						}


						} finally { DebugExitDecision(186); }
						switch ( alt186 )
						{
						case 1:
							DebugEnterAlt(1);
							// JavaScript.g3:405:31: SkipSpace
							{
							DebugLocation(405, 31);
							SkipSpace297=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_bitwiseORExpressionNoIn3622); if (state.failed) return retval;
							if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace297);


							}
							break;

						default:
							goto loop186;
						}
					}

					loop186:
						;

					} finally { DebugExitSubRule(186); }

					DebugLocation(405, 45);
					PushFollow(Follow._bitwiseXORExpressionNoIn_in_bitwiseORExpressionNoIn3627);
					rhs=bitwiseXORExpressionNoIn();
					PopFollow();
					if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_bitwiseXORExpressionNoIn.Add(rhs.Tree);


					{
					// AST REWRITE
					// elements: op, bitwiseORExpressionNoIn, rhs
					// token labels: op
					// rule labels: rhs, retval
					// token list labels: 
					// rule list labels: 
					// wildcard labels: 
					if ( state.backtracking == 0 ) {
					retval.Tree = root_0;
					RewriteRuleITokenStream stream_op=new RewriteRuleITokenStream(adaptor,"token op",op);
					RewriteRuleSubtreeStream stream_rhs=new RewriteRuleSubtreeStream(adaptor,"rule rhs",rhs!=null?rhs.Tree:null);
					RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

					root_0 = (CommonTree)adaptor.Nil();
					// 405:71: -> ^( BINARY_EXPR $op $bitwiseORExpressionNoIn $rhs)
					{
						DebugLocation(405, 74);
						// JavaScript.g3:405:74: ^( BINARY_EXPR $op $bitwiseORExpressionNoIn $rhs)
						{
						CommonTree root_1 = (CommonTree)adaptor.Nil();
						DebugLocation(405, 76);
						root_1 = (CommonTree)adaptor.BecomeRoot((CommonTree)adaptor.Create(BINARY_EXPR, "BINARY_EXPR"), root_1);

						DebugLocation(405, 89);
						adaptor.AddChild(root_1, stream_op.NextNode());
						DebugLocation(405, 93);
						adaptor.AddChild(root_1, stream_retval.NextTree());
						DebugLocation(405, 118);
						adaptor.AddChild(root_1, stream_rhs.NextTree());

						adaptor.AddChild(root_0, root_1);
						}

					}

					retval.Tree = root_0;
					}
					}

					}
					break;

				default:
					goto loop187;
				}
			}

			loop187:
				;

			} finally { DebugExitSubRule(187); }


			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("bitwiseORExpressionNoIn", 64);
			LeaveRule("bitwiseORExpressionNoIn", 64);
			Leave_bitwiseORExpressionNoIn();
			if (state.backtracking > 0) { Memoize(input, 64, bitwiseORExpressionNoIn_StartIndex); }
		}
		DebugLocation(406, 4);
		} finally { DebugExitRule(GrammarFileName, "bitwiseORExpressionNoIn"); }
		return retval;

	}
	// $ANTLR end "bitwiseORExpressionNoIn"

	public class bitwiseXORExpression_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_bitwiseXORExpression();
	partial void Leave_bitwiseXORExpression();

	// $ANTLR start "bitwiseXORExpression"
	// JavaScript.g3:408:1: bitwiseXORExpression : (lhs= bitwiseANDExpression -> $lhs) ( ( SkipSpace )* op= BIT_XOR ( SkipSpace )* rhs= bitwiseANDExpression -> ^( BINARY_EXPR $op $bitwiseXORExpression $rhs) )* ;
	[GrammarRule("bitwiseXORExpression")]
	private JavaScriptParser.bitwiseXORExpression_return bitwiseXORExpression()
	{
		Enter_bitwiseXORExpression();
		EnterRule("bitwiseXORExpression", 65);
		TraceIn("bitwiseXORExpression", 65);
		JavaScriptParser.bitwiseXORExpression_return retval = new JavaScriptParser.bitwiseXORExpression_return();
		retval.Start = (CommonToken)input.LT(1);
		int bitwiseXORExpression_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken op=null;
		CommonToken SkipSpace298=null;
		CommonToken SkipSpace299=null;
		JavaScriptParser.bitwiseANDExpression_return lhs = default(JavaScriptParser.bitwiseANDExpression_return);
		JavaScriptParser.bitwiseANDExpression_return rhs = default(JavaScriptParser.bitwiseANDExpression_return);

		CommonTree op_tree=null;
		CommonTree SkipSpace298_tree=null;
		CommonTree SkipSpace299_tree=null;
		RewriteRuleITokenStream stream_SkipSpace=new RewriteRuleITokenStream(adaptor,"token SkipSpace");
		RewriteRuleITokenStream stream_BIT_XOR=new RewriteRuleITokenStream(adaptor,"token BIT_XOR");
		RewriteRuleSubtreeStream stream_bitwiseANDExpression=new RewriteRuleSubtreeStream(adaptor,"rule bitwiseANDExpression");
		try { DebugEnterRule(GrammarFileName, "bitwiseXORExpression");
		DebugLocation(408, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 65)) { return retval; }
			// JavaScript.g3:409:5: ( (lhs= bitwiseANDExpression -> $lhs) ( ( SkipSpace )* op= BIT_XOR ( SkipSpace )* rhs= bitwiseANDExpression -> ^( BINARY_EXPR $op $bitwiseXORExpression $rhs) )* )
			DebugEnterAlt(1);
			// JavaScript.g3:409:7: (lhs= bitwiseANDExpression -> $lhs) ( ( SkipSpace )* op= BIT_XOR ( SkipSpace )* rhs= bitwiseANDExpression -> ^( BINARY_EXPR $op $bitwiseXORExpression $rhs) )*
			{
			DebugLocation(409, 7);
			// JavaScript.g3:409:7: (lhs= bitwiseANDExpression -> $lhs)
			DebugEnterAlt(1);
			// JavaScript.g3:409:8: lhs= bitwiseANDExpression
			{
			DebugLocation(409, 11);
			PushFollow(Follow._bitwiseANDExpression_in_bitwiseXORExpression3665);
			lhs=bitwiseANDExpression();
			PopFollow();
			if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_bitwiseANDExpression.Add(lhs.Tree);


			{
			// AST REWRITE
			// elements: lhs
			// token labels: 
			// rule labels: lhs, retval
			// token list labels: 
			// rule list labels: 
			// wildcard labels: 
			if ( state.backtracking == 0 ) {
			retval.Tree = root_0;
			RewriteRuleSubtreeStream stream_lhs=new RewriteRuleSubtreeStream(adaptor,"rule lhs",lhs!=null?lhs.Tree:null);
			RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

			root_0 = (CommonTree)adaptor.Nil();
			// 409:33: -> $lhs
			{
				DebugLocation(409, 37);
				adaptor.AddChild(root_0, stream_lhs.NextTree());

			}

			retval.Tree = root_0;
			}
			}

			}

			DebugLocation(410, 9);
			// JavaScript.g3:410:9: ( ( SkipSpace )* op= BIT_XOR ( SkipSpace )* rhs= bitwiseANDExpression -> ^( BINARY_EXPR $op $bitwiseXORExpression $rhs) )*
			try { DebugEnterSubRule(190);
			while (true)
			{
				int alt190=2;
				try { DebugEnterDecision(190, decisionCanBacktrack[190]);
				try
				{
					alt190 = dfa190.Predict(input);
				}
				catch (NoViableAltException nvae)
				{
					DebugRecognitionException(nvae);
					throw;
				}
				} finally { DebugExitDecision(190); }
				switch ( alt190 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:410:10: ( SkipSpace )* op= BIT_XOR ( SkipSpace )* rhs= bitwiseANDExpression
					{
					DebugLocation(410, 10);
					// JavaScript.g3:410:10: ( SkipSpace )*
					try { DebugEnterSubRule(188);
					while (true)
					{
						int alt188=2;
						try { DebugEnterDecision(188, decisionCanBacktrack[188]);
						int LA188_0 = input.LA(1);

						if ((LA188_0==SkipSpace))
						{
							alt188=1;
						}


						} finally { DebugExitDecision(188); }
						switch ( alt188 )
						{
						case 1:
							DebugEnterAlt(1);
							// JavaScript.g3:410:10: SkipSpace
							{
							DebugLocation(410, 10);
							SkipSpace298=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_bitwiseXORExpression3682); if (state.failed) return retval;
							if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace298);


							}
							break;

						default:
							goto loop188;
						}
					}

					loop188:
						;

					} finally { DebugExitSubRule(188); }

					DebugLocation(410, 23);
					op=(CommonToken)Match(input,BIT_XOR,Follow._BIT_XOR_in_bitwiseXORExpression3687); if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_BIT_XOR.Add(op);

					DebugLocation(410, 32);
					// JavaScript.g3:410:32: ( SkipSpace )*
					try { DebugEnterSubRule(189);
					while (true)
					{
						int alt189=2;
						try { DebugEnterDecision(189, decisionCanBacktrack[189]);
						int LA189_0 = input.LA(1);

						if ((LA189_0==SkipSpace))
						{
							alt189=1;
						}


						} finally { DebugExitDecision(189); }
						switch ( alt189 )
						{
						case 1:
							DebugEnterAlt(1);
							// JavaScript.g3:410:32: SkipSpace
							{
							DebugLocation(410, 32);
							SkipSpace299=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_bitwiseXORExpression3689); if (state.failed) return retval;
							if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace299);


							}
							break;

						default:
							goto loop189;
						}
					}

					loop189:
						;

					} finally { DebugExitSubRule(189); }

					DebugLocation(410, 46);
					PushFollow(Follow._bitwiseANDExpression_in_bitwiseXORExpression3694);
					rhs=bitwiseANDExpression();
					PopFollow();
					if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_bitwiseANDExpression.Add(rhs.Tree);


					{
					// AST REWRITE
					// elements: op, bitwiseXORExpression, rhs
					// token labels: op
					// rule labels: rhs, retval
					// token list labels: 
					// rule list labels: 
					// wildcard labels: 
					if ( state.backtracking == 0 ) {
					retval.Tree = root_0;
					RewriteRuleITokenStream stream_op=new RewriteRuleITokenStream(adaptor,"token op",op);
					RewriteRuleSubtreeStream stream_rhs=new RewriteRuleSubtreeStream(adaptor,"rule rhs",rhs!=null?rhs.Tree:null);
					RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

					root_0 = (CommonTree)adaptor.Nil();
					// 410:68: -> ^( BINARY_EXPR $op $bitwiseXORExpression $rhs)
					{
						DebugLocation(410, 71);
						// JavaScript.g3:410:71: ^( BINARY_EXPR $op $bitwiseXORExpression $rhs)
						{
						CommonTree root_1 = (CommonTree)adaptor.Nil();
						DebugLocation(410, 73);
						root_1 = (CommonTree)adaptor.BecomeRoot((CommonTree)adaptor.Create(BINARY_EXPR, "BINARY_EXPR"), root_1);

						DebugLocation(410, 86);
						adaptor.AddChild(root_1, stream_op.NextNode());
						DebugLocation(410, 90);
						adaptor.AddChild(root_1, stream_retval.NextTree());
						DebugLocation(410, 112);
						adaptor.AddChild(root_1, stream_rhs.NextTree());

						adaptor.AddChild(root_0, root_1);
						}

					}

					retval.Tree = root_0;
					}
					}

					}
					break;

				default:
					goto loop190;
				}
			}

			loop190:
				;

			} finally { DebugExitSubRule(190); }


			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("bitwiseXORExpression", 65);
			LeaveRule("bitwiseXORExpression", 65);
			Leave_bitwiseXORExpression();
			if (state.backtracking > 0) { Memoize(input, 65, bitwiseXORExpression_StartIndex); }
		}
		DebugLocation(411, 4);
		} finally { DebugExitRule(GrammarFileName, "bitwiseXORExpression"); }
		return retval;

	}
	// $ANTLR end "bitwiseXORExpression"

	public class bitwiseXORExpressionNoIn_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_bitwiseXORExpressionNoIn();
	partial void Leave_bitwiseXORExpressionNoIn();

	// $ANTLR start "bitwiseXORExpressionNoIn"
	// JavaScript.g3:413:1: bitwiseXORExpressionNoIn : (lhs= bitwiseANDExpressionNoIn -> $lhs) ( ( SkipSpace )* op= BIT_XOR ( SkipSpace )* rhs= bitwiseANDExpressionNoIn -> ^( BINARY_EXPR $op $bitwiseXORExpressionNoIn $rhs) )* ;
	[GrammarRule("bitwiseXORExpressionNoIn")]
	private JavaScriptParser.bitwiseXORExpressionNoIn_return bitwiseXORExpressionNoIn()
	{
		Enter_bitwiseXORExpressionNoIn();
		EnterRule("bitwiseXORExpressionNoIn", 66);
		TraceIn("bitwiseXORExpressionNoIn", 66);
		JavaScriptParser.bitwiseXORExpressionNoIn_return retval = new JavaScriptParser.bitwiseXORExpressionNoIn_return();
		retval.Start = (CommonToken)input.LT(1);
		int bitwiseXORExpressionNoIn_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken op=null;
		CommonToken SkipSpace300=null;
		CommonToken SkipSpace301=null;
		JavaScriptParser.bitwiseANDExpressionNoIn_return lhs = default(JavaScriptParser.bitwiseANDExpressionNoIn_return);
		JavaScriptParser.bitwiseANDExpressionNoIn_return rhs = default(JavaScriptParser.bitwiseANDExpressionNoIn_return);

		CommonTree op_tree=null;
		CommonTree SkipSpace300_tree=null;
		CommonTree SkipSpace301_tree=null;
		RewriteRuleITokenStream stream_SkipSpace=new RewriteRuleITokenStream(adaptor,"token SkipSpace");
		RewriteRuleITokenStream stream_BIT_XOR=new RewriteRuleITokenStream(adaptor,"token BIT_XOR");
		RewriteRuleSubtreeStream stream_bitwiseANDExpressionNoIn=new RewriteRuleSubtreeStream(adaptor,"rule bitwiseANDExpressionNoIn");
		try { DebugEnterRule(GrammarFileName, "bitwiseXORExpressionNoIn");
		DebugLocation(413, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 66)) { return retval; }
			// JavaScript.g3:414:5: ( (lhs= bitwiseANDExpressionNoIn -> $lhs) ( ( SkipSpace )* op= BIT_XOR ( SkipSpace )* rhs= bitwiseANDExpressionNoIn -> ^( BINARY_EXPR $op $bitwiseXORExpressionNoIn $rhs) )* )
			DebugEnterAlt(1);
			// JavaScript.g3:414:7: (lhs= bitwiseANDExpressionNoIn -> $lhs) ( ( SkipSpace )* op= BIT_XOR ( SkipSpace )* rhs= bitwiseANDExpressionNoIn -> ^( BINARY_EXPR $op $bitwiseXORExpressionNoIn $rhs) )*
			{
			DebugLocation(414, 7);
			// JavaScript.g3:414:7: (lhs= bitwiseANDExpressionNoIn -> $lhs)
			DebugEnterAlt(1);
			// JavaScript.g3:414:8: lhs= bitwiseANDExpressionNoIn
			{
			DebugLocation(414, 11);
			PushFollow(Follow._bitwiseANDExpressionNoIn_in_bitwiseXORExpressionNoIn3732);
			lhs=bitwiseANDExpressionNoIn();
			PopFollow();
			if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_bitwiseANDExpressionNoIn.Add(lhs.Tree);


			{
			// AST REWRITE
			// elements: lhs
			// token labels: 
			// rule labels: lhs, retval
			// token list labels: 
			// rule list labels: 
			// wildcard labels: 
			if ( state.backtracking == 0 ) {
			retval.Tree = root_0;
			RewriteRuleSubtreeStream stream_lhs=new RewriteRuleSubtreeStream(adaptor,"rule lhs",lhs!=null?lhs.Tree:null);
			RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

			root_0 = (CommonTree)adaptor.Nil();
			// 414:37: -> $lhs
			{
				DebugLocation(414, 41);
				adaptor.AddChild(root_0, stream_lhs.NextTree());

			}

			retval.Tree = root_0;
			}
			}

			}

			DebugLocation(415, 9);
			// JavaScript.g3:415:9: ( ( SkipSpace )* op= BIT_XOR ( SkipSpace )* rhs= bitwiseANDExpressionNoIn -> ^( BINARY_EXPR $op $bitwiseXORExpressionNoIn $rhs) )*
			try { DebugEnterSubRule(193);
			while (true)
			{
				int alt193=2;
				try { DebugEnterDecision(193, decisionCanBacktrack[193]);
				try
				{
					alt193 = dfa193.Predict(input);
				}
				catch (NoViableAltException nvae)
				{
					DebugRecognitionException(nvae);
					throw;
				}
				} finally { DebugExitDecision(193); }
				switch ( alt193 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:415:10: ( SkipSpace )* op= BIT_XOR ( SkipSpace )* rhs= bitwiseANDExpressionNoIn
					{
					DebugLocation(415, 10);
					// JavaScript.g3:415:10: ( SkipSpace )*
					try { DebugEnterSubRule(191);
					while (true)
					{
						int alt191=2;
						try { DebugEnterDecision(191, decisionCanBacktrack[191]);
						int LA191_0 = input.LA(1);

						if ((LA191_0==SkipSpace))
						{
							alt191=1;
						}


						} finally { DebugExitDecision(191); }
						switch ( alt191 )
						{
						case 1:
							DebugEnterAlt(1);
							// JavaScript.g3:415:10: SkipSpace
							{
							DebugLocation(415, 10);
							SkipSpace300=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_bitwiseXORExpressionNoIn3749); if (state.failed) return retval;
							if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace300);


							}
							break;

						default:
							goto loop191;
						}
					}

					loop191:
						;

					} finally { DebugExitSubRule(191); }

					DebugLocation(415, 23);
					op=(CommonToken)Match(input,BIT_XOR,Follow._BIT_XOR_in_bitwiseXORExpressionNoIn3754); if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_BIT_XOR.Add(op);

					DebugLocation(415, 32);
					// JavaScript.g3:415:32: ( SkipSpace )*
					try { DebugEnterSubRule(192);
					while (true)
					{
						int alt192=2;
						try { DebugEnterDecision(192, decisionCanBacktrack[192]);
						int LA192_0 = input.LA(1);

						if ((LA192_0==SkipSpace))
						{
							alt192=1;
						}


						} finally { DebugExitDecision(192); }
						switch ( alt192 )
						{
						case 1:
							DebugEnterAlt(1);
							// JavaScript.g3:415:32: SkipSpace
							{
							DebugLocation(415, 32);
							SkipSpace301=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_bitwiseXORExpressionNoIn3756); if (state.failed) return retval;
							if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace301);


							}
							break;

						default:
							goto loop192;
						}
					}

					loop192:
						;

					} finally { DebugExitSubRule(192); }

					DebugLocation(415, 46);
					PushFollow(Follow._bitwiseANDExpressionNoIn_in_bitwiseXORExpressionNoIn3761);
					rhs=bitwiseANDExpressionNoIn();
					PopFollow();
					if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_bitwiseANDExpressionNoIn.Add(rhs.Tree);


					{
					// AST REWRITE
					// elements: op, bitwiseXORExpressionNoIn, rhs
					// token labels: op
					// rule labels: rhs, retval
					// token list labels: 
					// rule list labels: 
					// wildcard labels: 
					if ( state.backtracking == 0 ) {
					retval.Tree = root_0;
					RewriteRuleITokenStream stream_op=new RewriteRuleITokenStream(adaptor,"token op",op);
					RewriteRuleSubtreeStream stream_rhs=new RewriteRuleSubtreeStream(adaptor,"rule rhs",rhs!=null?rhs.Tree:null);
					RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

					root_0 = (CommonTree)adaptor.Nil();
					// 415:72: -> ^( BINARY_EXPR $op $bitwiseXORExpressionNoIn $rhs)
					{
						DebugLocation(415, 75);
						// JavaScript.g3:415:75: ^( BINARY_EXPR $op $bitwiseXORExpressionNoIn $rhs)
						{
						CommonTree root_1 = (CommonTree)adaptor.Nil();
						DebugLocation(415, 77);
						root_1 = (CommonTree)adaptor.BecomeRoot((CommonTree)adaptor.Create(BINARY_EXPR, "BINARY_EXPR"), root_1);

						DebugLocation(415, 90);
						adaptor.AddChild(root_1, stream_op.NextNode());
						DebugLocation(415, 94);
						adaptor.AddChild(root_1, stream_retval.NextTree());
						DebugLocation(415, 120);
						adaptor.AddChild(root_1, stream_rhs.NextTree());

						adaptor.AddChild(root_0, root_1);
						}

					}

					retval.Tree = root_0;
					}
					}

					}
					break;

				default:
					goto loop193;
				}
			}

			loop193:
				;

			} finally { DebugExitSubRule(193); }


			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("bitwiseXORExpressionNoIn", 66);
			LeaveRule("bitwiseXORExpressionNoIn", 66);
			Leave_bitwiseXORExpressionNoIn();
			if (state.backtracking > 0) { Memoize(input, 66, bitwiseXORExpressionNoIn_StartIndex); }
		}
		DebugLocation(416, 4);
		} finally { DebugExitRule(GrammarFileName, "bitwiseXORExpressionNoIn"); }
		return retval;

	}
	// $ANTLR end "bitwiseXORExpressionNoIn"

	public class bitwiseANDExpression_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_bitwiseANDExpression();
	partial void Leave_bitwiseANDExpression();

	// $ANTLR start "bitwiseANDExpression"
	// JavaScript.g3:418:1: bitwiseANDExpression : (lhs= equalityExpression -> $lhs) ( ( SkipSpace )* op= BIT_AND ( SkipSpace )* rhs= equalityExpression -> ^( BINARY_EXPR $op $bitwiseANDExpression $rhs) )* ;
	[GrammarRule("bitwiseANDExpression")]
	private JavaScriptParser.bitwiseANDExpression_return bitwiseANDExpression()
	{
		Enter_bitwiseANDExpression();
		EnterRule("bitwiseANDExpression", 67);
		TraceIn("bitwiseANDExpression", 67);
		JavaScriptParser.bitwiseANDExpression_return retval = new JavaScriptParser.bitwiseANDExpression_return();
		retval.Start = (CommonToken)input.LT(1);
		int bitwiseANDExpression_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken op=null;
		CommonToken SkipSpace302=null;
		CommonToken SkipSpace303=null;
		JavaScriptParser.equalityExpression_return lhs = default(JavaScriptParser.equalityExpression_return);
		JavaScriptParser.equalityExpression_return rhs = default(JavaScriptParser.equalityExpression_return);

		CommonTree op_tree=null;
		CommonTree SkipSpace302_tree=null;
		CommonTree SkipSpace303_tree=null;
		RewriteRuleITokenStream stream_SkipSpace=new RewriteRuleITokenStream(adaptor,"token SkipSpace");
		RewriteRuleITokenStream stream_BIT_AND=new RewriteRuleITokenStream(adaptor,"token BIT_AND");
		RewriteRuleSubtreeStream stream_equalityExpression=new RewriteRuleSubtreeStream(adaptor,"rule equalityExpression");
		try { DebugEnterRule(GrammarFileName, "bitwiseANDExpression");
		DebugLocation(418, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 67)) { return retval; }
			// JavaScript.g3:419:5: ( (lhs= equalityExpression -> $lhs) ( ( SkipSpace )* op= BIT_AND ( SkipSpace )* rhs= equalityExpression -> ^( BINARY_EXPR $op $bitwiseANDExpression $rhs) )* )
			DebugEnterAlt(1);
			// JavaScript.g3:419:7: (lhs= equalityExpression -> $lhs) ( ( SkipSpace )* op= BIT_AND ( SkipSpace )* rhs= equalityExpression -> ^( BINARY_EXPR $op $bitwiseANDExpression $rhs) )*
			{
			DebugLocation(419, 7);
			// JavaScript.g3:419:7: (lhs= equalityExpression -> $lhs)
			DebugEnterAlt(1);
			// JavaScript.g3:419:8: lhs= equalityExpression
			{
			DebugLocation(419, 11);
			PushFollow(Follow._equalityExpression_in_bitwiseANDExpression3799);
			lhs=equalityExpression();
			PopFollow();
			if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_equalityExpression.Add(lhs.Tree);


			{
			// AST REWRITE
			// elements: lhs
			// token labels: 
			// rule labels: lhs, retval
			// token list labels: 
			// rule list labels: 
			// wildcard labels: 
			if ( state.backtracking == 0 ) {
			retval.Tree = root_0;
			RewriteRuleSubtreeStream stream_lhs=new RewriteRuleSubtreeStream(adaptor,"rule lhs",lhs!=null?lhs.Tree:null);
			RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

			root_0 = (CommonTree)adaptor.Nil();
			// 419:31: -> $lhs
			{
				DebugLocation(419, 35);
				adaptor.AddChild(root_0, stream_lhs.NextTree());

			}

			retval.Tree = root_0;
			}
			}

			}

			DebugLocation(420, 9);
			// JavaScript.g3:420:9: ( ( SkipSpace )* op= BIT_AND ( SkipSpace )* rhs= equalityExpression -> ^( BINARY_EXPR $op $bitwiseANDExpression $rhs) )*
			try { DebugEnterSubRule(196);
			while (true)
			{
				int alt196=2;
				try { DebugEnterDecision(196, decisionCanBacktrack[196]);
				try
				{
					alt196 = dfa196.Predict(input);
				}
				catch (NoViableAltException nvae)
				{
					DebugRecognitionException(nvae);
					throw;
				}
				} finally { DebugExitDecision(196); }
				switch ( alt196 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:420:10: ( SkipSpace )* op= BIT_AND ( SkipSpace )* rhs= equalityExpression
					{
					DebugLocation(420, 10);
					// JavaScript.g3:420:10: ( SkipSpace )*
					try { DebugEnterSubRule(194);
					while (true)
					{
						int alt194=2;
						try { DebugEnterDecision(194, decisionCanBacktrack[194]);
						int LA194_0 = input.LA(1);

						if ((LA194_0==SkipSpace))
						{
							alt194=1;
						}


						} finally { DebugExitDecision(194); }
						switch ( alt194 )
						{
						case 1:
							DebugEnterAlt(1);
							// JavaScript.g3:420:10: SkipSpace
							{
							DebugLocation(420, 10);
							SkipSpace302=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_bitwiseANDExpression3816); if (state.failed) return retval;
							if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace302);


							}
							break;

						default:
							goto loop194;
						}
					}

					loop194:
						;

					} finally { DebugExitSubRule(194); }

					DebugLocation(420, 23);
					op=(CommonToken)Match(input,BIT_AND,Follow._BIT_AND_in_bitwiseANDExpression3821); if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_BIT_AND.Add(op);

					DebugLocation(420, 32);
					// JavaScript.g3:420:32: ( SkipSpace )*
					try { DebugEnterSubRule(195);
					while (true)
					{
						int alt195=2;
						try { DebugEnterDecision(195, decisionCanBacktrack[195]);
						int LA195_0 = input.LA(1);

						if ((LA195_0==SkipSpace))
						{
							alt195=1;
						}


						} finally { DebugExitDecision(195); }
						switch ( alt195 )
						{
						case 1:
							DebugEnterAlt(1);
							// JavaScript.g3:420:32: SkipSpace
							{
							DebugLocation(420, 32);
							SkipSpace303=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_bitwiseANDExpression3823); if (state.failed) return retval;
							if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace303);


							}
							break;

						default:
							goto loop195;
						}
					}

					loop195:
						;

					} finally { DebugExitSubRule(195); }

					DebugLocation(420, 46);
					PushFollow(Follow._equalityExpression_in_bitwiseANDExpression3828);
					rhs=equalityExpression();
					PopFollow();
					if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_equalityExpression.Add(rhs.Tree);


					{
					// AST REWRITE
					// elements: op, bitwiseANDExpression, rhs
					// token labels: op
					// rule labels: rhs, retval
					// token list labels: 
					// rule list labels: 
					// wildcard labels: 
					if ( state.backtracking == 0 ) {
					retval.Tree = root_0;
					RewriteRuleITokenStream stream_op=new RewriteRuleITokenStream(adaptor,"token op",op);
					RewriteRuleSubtreeStream stream_rhs=new RewriteRuleSubtreeStream(adaptor,"rule rhs",rhs!=null?rhs.Tree:null);
					RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

					root_0 = (CommonTree)adaptor.Nil();
					// 420:66: -> ^( BINARY_EXPR $op $bitwiseANDExpression $rhs)
					{
						DebugLocation(420, 69);
						// JavaScript.g3:420:69: ^( BINARY_EXPR $op $bitwiseANDExpression $rhs)
						{
						CommonTree root_1 = (CommonTree)adaptor.Nil();
						DebugLocation(420, 71);
						root_1 = (CommonTree)adaptor.BecomeRoot((CommonTree)adaptor.Create(BINARY_EXPR, "BINARY_EXPR"), root_1);

						DebugLocation(420, 84);
						adaptor.AddChild(root_1, stream_op.NextNode());
						DebugLocation(420, 88);
						adaptor.AddChild(root_1, stream_retval.NextTree());
						DebugLocation(420, 110);
						adaptor.AddChild(root_1, stream_rhs.NextTree());

						adaptor.AddChild(root_0, root_1);
						}

					}

					retval.Tree = root_0;
					}
					}

					}
					break;

				default:
					goto loop196;
				}
			}

			loop196:
				;

			} finally { DebugExitSubRule(196); }


			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("bitwiseANDExpression", 67);
			LeaveRule("bitwiseANDExpression", 67);
			Leave_bitwiseANDExpression();
			if (state.backtracking > 0) { Memoize(input, 67, bitwiseANDExpression_StartIndex); }
		}
		DebugLocation(421, 4);
		} finally { DebugExitRule(GrammarFileName, "bitwiseANDExpression"); }
		return retval;

	}
	// $ANTLR end "bitwiseANDExpression"

	public class bitwiseANDExpressionNoIn_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_bitwiseANDExpressionNoIn();
	partial void Leave_bitwiseANDExpressionNoIn();

	// $ANTLR start "bitwiseANDExpressionNoIn"
	// JavaScript.g3:423:1: bitwiseANDExpressionNoIn : (lhs= equalityExpressionNoIn -> $lhs) ( ( SkipSpace )* op= BIT_AND ( SkipSpace )* rhs= equalityExpressionNoIn -> ^( BINARY_EXPR $op $bitwiseANDExpressionNoIn $rhs) )* ;
	[GrammarRule("bitwiseANDExpressionNoIn")]
	private JavaScriptParser.bitwiseANDExpressionNoIn_return bitwiseANDExpressionNoIn()
	{
		Enter_bitwiseANDExpressionNoIn();
		EnterRule("bitwiseANDExpressionNoIn", 68);
		TraceIn("bitwiseANDExpressionNoIn", 68);
		JavaScriptParser.bitwiseANDExpressionNoIn_return retval = new JavaScriptParser.bitwiseANDExpressionNoIn_return();
		retval.Start = (CommonToken)input.LT(1);
		int bitwiseANDExpressionNoIn_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken op=null;
		CommonToken SkipSpace304=null;
		CommonToken SkipSpace305=null;
		JavaScriptParser.equalityExpressionNoIn_return lhs = default(JavaScriptParser.equalityExpressionNoIn_return);
		JavaScriptParser.equalityExpressionNoIn_return rhs = default(JavaScriptParser.equalityExpressionNoIn_return);

		CommonTree op_tree=null;
		CommonTree SkipSpace304_tree=null;
		CommonTree SkipSpace305_tree=null;
		RewriteRuleITokenStream stream_SkipSpace=new RewriteRuleITokenStream(adaptor,"token SkipSpace");
		RewriteRuleITokenStream stream_BIT_AND=new RewriteRuleITokenStream(adaptor,"token BIT_AND");
		RewriteRuleSubtreeStream stream_equalityExpressionNoIn=new RewriteRuleSubtreeStream(adaptor,"rule equalityExpressionNoIn");
		try { DebugEnterRule(GrammarFileName, "bitwiseANDExpressionNoIn");
		DebugLocation(423, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 68)) { return retval; }
			// JavaScript.g3:424:5: ( (lhs= equalityExpressionNoIn -> $lhs) ( ( SkipSpace )* op= BIT_AND ( SkipSpace )* rhs= equalityExpressionNoIn -> ^( BINARY_EXPR $op $bitwiseANDExpressionNoIn $rhs) )* )
			DebugEnterAlt(1);
			// JavaScript.g3:424:7: (lhs= equalityExpressionNoIn -> $lhs) ( ( SkipSpace )* op= BIT_AND ( SkipSpace )* rhs= equalityExpressionNoIn -> ^( BINARY_EXPR $op $bitwiseANDExpressionNoIn $rhs) )*
			{
			DebugLocation(424, 7);
			// JavaScript.g3:424:7: (lhs= equalityExpressionNoIn -> $lhs)
			DebugEnterAlt(1);
			// JavaScript.g3:424:8: lhs= equalityExpressionNoIn
			{
			DebugLocation(424, 11);
			PushFollow(Follow._equalityExpressionNoIn_in_bitwiseANDExpressionNoIn3866);
			lhs=equalityExpressionNoIn();
			PopFollow();
			if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_equalityExpressionNoIn.Add(lhs.Tree);


			{
			// AST REWRITE
			// elements: lhs
			// token labels: 
			// rule labels: lhs, retval
			// token list labels: 
			// rule list labels: 
			// wildcard labels: 
			if ( state.backtracking == 0 ) {
			retval.Tree = root_0;
			RewriteRuleSubtreeStream stream_lhs=new RewriteRuleSubtreeStream(adaptor,"rule lhs",lhs!=null?lhs.Tree:null);
			RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

			root_0 = (CommonTree)adaptor.Nil();
			// 424:35: -> $lhs
			{
				DebugLocation(424, 39);
				adaptor.AddChild(root_0, stream_lhs.NextTree());

			}

			retval.Tree = root_0;
			}
			}

			}

			DebugLocation(425, 9);
			// JavaScript.g3:425:9: ( ( SkipSpace )* op= BIT_AND ( SkipSpace )* rhs= equalityExpressionNoIn -> ^( BINARY_EXPR $op $bitwiseANDExpressionNoIn $rhs) )*
			try { DebugEnterSubRule(199);
			while (true)
			{
				int alt199=2;
				try { DebugEnterDecision(199, decisionCanBacktrack[199]);
				try
				{
					alt199 = dfa199.Predict(input);
				}
				catch (NoViableAltException nvae)
				{
					DebugRecognitionException(nvae);
					throw;
				}
				} finally { DebugExitDecision(199); }
				switch ( alt199 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:425:10: ( SkipSpace )* op= BIT_AND ( SkipSpace )* rhs= equalityExpressionNoIn
					{
					DebugLocation(425, 10);
					// JavaScript.g3:425:10: ( SkipSpace )*
					try { DebugEnterSubRule(197);
					while (true)
					{
						int alt197=2;
						try { DebugEnterDecision(197, decisionCanBacktrack[197]);
						int LA197_0 = input.LA(1);

						if ((LA197_0==SkipSpace))
						{
							alt197=1;
						}


						} finally { DebugExitDecision(197); }
						switch ( alt197 )
						{
						case 1:
							DebugEnterAlt(1);
							// JavaScript.g3:425:10: SkipSpace
							{
							DebugLocation(425, 10);
							SkipSpace304=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_bitwiseANDExpressionNoIn3883); if (state.failed) return retval;
							if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace304);


							}
							break;

						default:
							goto loop197;
						}
					}

					loop197:
						;

					} finally { DebugExitSubRule(197); }

					DebugLocation(425, 23);
					op=(CommonToken)Match(input,BIT_AND,Follow._BIT_AND_in_bitwiseANDExpressionNoIn3888); if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_BIT_AND.Add(op);

					DebugLocation(425, 32);
					// JavaScript.g3:425:32: ( SkipSpace )*
					try { DebugEnterSubRule(198);
					while (true)
					{
						int alt198=2;
						try { DebugEnterDecision(198, decisionCanBacktrack[198]);
						int LA198_0 = input.LA(1);

						if ((LA198_0==SkipSpace))
						{
							alt198=1;
						}


						} finally { DebugExitDecision(198); }
						switch ( alt198 )
						{
						case 1:
							DebugEnterAlt(1);
							// JavaScript.g3:425:32: SkipSpace
							{
							DebugLocation(425, 32);
							SkipSpace305=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_bitwiseANDExpressionNoIn3890); if (state.failed) return retval;
							if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace305);


							}
							break;

						default:
							goto loop198;
						}
					}

					loop198:
						;

					} finally { DebugExitSubRule(198); }

					DebugLocation(425, 46);
					PushFollow(Follow._equalityExpressionNoIn_in_bitwiseANDExpressionNoIn3895);
					rhs=equalityExpressionNoIn();
					PopFollow();
					if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_equalityExpressionNoIn.Add(rhs.Tree);


					{
					// AST REWRITE
					// elements: op, bitwiseANDExpressionNoIn, rhs
					// token labels: op
					// rule labels: rhs, retval
					// token list labels: 
					// rule list labels: 
					// wildcard labels: 
					if ( state.backtracking == 0 ) {
					retval.Tree = root_0;
					RewriteRuleITokenStream stream_op=new RewriteRuleITokenStream(adaptor,"token op",op);
					RewriteRuleSubtreeStream stream_rhs=new RewriteRuleSubtreeStream(adaptor,"rule rhs",rhs!=null?rhs.Tree:null);
					RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

					root_0 = (CommonTree)adaptor.Nil();
					// 425:70: -> ^( BINARY_EXPR $op $bitwiseANDExpressionNoIn $rhs)
					{
						DebugLocation(425, 73);
						// JavaScript.g3:425:73: ^( BINARY_EXPR $op $bitwiseANDExpressionNoIn $rhs)
						{
						CommonTree root_1 = (CommonTree)adaptor.Nil();
						DebugLocation(425, 75);
						root_1 = (CommonTree)adaptor.BecomeRoot((CommonTree)adaptor.Create(BINARY_EXPR, "BINARY_EXPR"), root_1);

						DebugLocation(425, 88);
						adaptor.AddChild(root_1, stream_op.NextNode());
						DebugLocation(425, 92);
						adaptor.AddChild(root_1, stream_retval.NextTree());
						DebugLocation(425, 118);
						adaptor.AddChild(root_1, stream_rhs.NextTree());

						adaptor.AddChild(root_0, root_1);
						}

					}

					retval.Tree = root_0;
					}
					}

					}
					break;

				default:
					goto loop199;
				}
			}

			loop199:
				;

			} finally { DebugExitSubRule(199); }


			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("bitwiseANDExpressionNoIn", 68);
			LeaveRule("bitwiseANDExpressionNoIn", 68);
			Leave_bitwiseANDExpressionNoIn();
			if (state.backtracking > 0) { Memoize(input, 68, bitwiseANDExpressionNoIn_StartIndex); }
		}
		DebugLocation(426, 4);
		} finally { DebugExitRule(GrammarFileName, "bitwiseANDExpressionNoIn"); }
		return retval;

	}
	// $ANTLR end "bitwiseANDExpressionNoIn"

	public class equalityExpression_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_equalityExpression();
	partial void Leave_equalityExpression();

	// $ANTLR start "equalityExpression"
	// JavaScript.g3:428:1: equalityExpression : (rhs= relationalExpression -> $rhs) ( ( SkipSpace )* op= equalityOperator ( SkipSpace )* rhs= relationalExpression -> ^( BINARY_EXPR $op $equalityExpression $rhs) )* ;
	[GrammarRule("equalityExpression")]
	private JavaScriptParser.equalityExpression_return equalityExpression()
	{
		Enter_equalityExpression();
		EnterRule("equalityExpression", 69);
		TraceIn("equalityExpression", 69);
		JavaScriptParser.equalityExpression_return retval = new JavaScriptParser.equalityExpression_return();
		retval.Start = (CommonToken)input.LT(1);
		int equalityExpression_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken SkipSpace306=null;
		CommonToken SkipSpace307=null;
		JavaScriptParser.relationalExpression_return rhs = default(JavaScriptParser.relationalExpression_return);
		JavaScriptParser.equalityOperator_return op = default(JavaScriptParser.equalityOperator_return);

		CommonTree SkipSpace306_tree=null;
		CommonTree SkipSpace307_tree=null;
		RewriteRuleITokenStream stream_SkipSpace=new RewriteRuleITokenStream(adaptor,"token SkipSpace");
		RewriteRuleSubtreeStream stream_relationalExpression=new RewriteRuleSubtreeStream(adaptor,"rule relationalExpression");
		RewriteRuleSubtreeStream stream_equalityOperator=new RewriteRuleSubtreeStream(adaptor,"rule equalityOperator");
		try { DebugEnterRule(GrammarFileName, "equalityExpression");
		DebugLocation(428, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 69)) { return retval; }
			// JavaScript.g3:429:5: ( (rhs= relationalExpression -> $rhs) ( ( SkipSpace )* op= equalityOperator ( SkipSpace )* rhs= relationalExpression -> ^( BINARY_EXPR $op $equalityExpression $rhs) )* )
			DebugEnterAlt(1);
			// JavaScript.g3:429:7: (rhs= relationalExpression -> $rhs) ( ( SkipSpace )* op= equalityOperator ( SkipSpace )* rhs= relationalExpression -> ^( BINARY_EXPR $op $equalityExpression $rhs) )*
			{
			DebugLocation(429, 7);
			// JavaScript.g3:429:7: (rhs= relationalExpression -> $rhs)
			DebugEnterAlt(1);
			// JavaScript.g3:429:8: rhs= relationalExpression
			{
			DebugLocation(429, 11);
			PushFollow(Follow._relationalExpression_in_equalityExpression3933);
			rhs=relationalExpression();
			PopFollow();
			if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_relationalExpression.Add(rhs.Tree);


			{
			// AST REWRITE
			// elements: rhs
			// token labels: 
			// rule labels: rhs, retval
			// token list labels: 
			// rule list labels: 
			// wildcard labels: 
			if ( state.backtracking == 0 ) {
			retval.Tree = root_0;
			RewriteRuleSubtreeStream stream_rhs=new RewriteRuleSubtreeStream(adaptor,"rule rhs",rhs!=null?rhs.Tree:null);
			RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

			root_0 = (CommonTree)adaptor.Nil();
			// 429:33: -> $rhs
			{
				DebugLocation(429, 37);
				adaptor.AddChild(root_0, stream_rhs.NextTree());

			}

			retval.Tree = root_0;
			}
			}

			}

			DebugLocation(430, 9);
			// JavaScript.g3:430:9: ( ( SkipSpace )* op= equalityOperator ( SkipSpace )* rhs= relationalExpression -> ^( BINARY_EXPR $op $equalityExpression $rhs) )*
			try { DebugEnterSubRule(202);
			while (true)
			{
				int alt202=2;
				try { DebugEnterDecision(202, decisionCanBacktrack[202]);
				try
				{
					alt202 = dfa202.Predict(input);
				}
				catch (NoViableAltException nvae)
				{
					DebugRecognitionException(nvae);
					throw;
				}
				} finally { DebugExitDecision(202); }
				switch ( alt202 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:430:10: ( SkipSpace )* op= equalityOperator ( SkipSpace )* rhs= relationalExpression
					{
					DebugLocation(430, 10);
					// JavaScript.g3:430:10: ( SkipSpace )*
					try { DebugEnterSubRule(200);
					while (true)
					{
						int alt200=2;
						try { DebugEnterDecision(200, decisionCanBacktrack[200]);
						int LA200_0 = input.LA(1);

						if ((LA200_0==SkipSpace))
						{
							alt200=1;
						}


						} finally { DebugExitDecision(200); }
						switch ( alt200 )
						{
						case 1:
							DebugEnterAlt(1);
							// JavaScript.g3:430:10: SkipSpace
							{
							DebugLocation(430, 10);
							SkipSpace306=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_equalityExpression3950); if (state.failed) return retval;
							if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace306);


							}
							break;

						default:
							goto loop200;
						}
					}

					loop200:
						;

					} finally { DebugExitSubRule(200); }

					DebugLocation(430, 23);
					PushFollow(Follow._equalityOperator_in_equalityExpression3955);
					op=equalityOperator();
					PopFollow();
					if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_equalityOperator.Add(op.Tree);
					DebugLocation(430, 41);
					// JavaScript.g3:430:41: ( SkipSpace )*
					try { DebugEnterSubRule(201);
					while (true)
					{
						int alt201=2;
						try { DebugEnterDecision(201, decisionCanBacktrack[201]);
						int LA201_0 = input.LA(1);

						if ((LA201_0==SkipSpace))
						{
							alt201=1;
						}


						} finally { DebugExitDecision(201); }
						switch ( alt201 )
						{
						case 1:
							DebugEnterAlt(1);
							// JavaScript.g3:430:41: SkipSpace
							{
							DebugLocation(430, 41);
							SkipSpace307=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_equalityExpression3957); if (state.failed) return retval;
							if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace307);


							}
							break;

						default:
							goto loop201;
						}
					}

					loop201:
						;

					} finally { DebugExitSubRule(201); }

					DebugLocation(430, 55);
					PushFollow(Follow._relationalExpression_in_equalityExpression3962);
					rhs=relationalExpression();
					PopFollow();
					if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_relationalExpression.Add(rhs.Tree);


					{
					// AST REWRITE
					// elements: op, equalityExpression, rhs
					// token labels: 
					// rule labels: op, rhs, retval
					// token list labels: 
					// rule list labels: 
					// wildcard labels: 
					if ( state.backtracking == 0 ) {
					retval.Tree = root_0;
					RewriteRuleSubtreeStream stream_op=new RewriteRuleSubtreeStream(adaptor,"rule op",op!=null?op.Tree:null);
					RewriteRuleSubtreeStream stream_rhs=new RewriteRuleSubtreeStream(adaptor,"rule rhs",rhs!=null?rhs.Tree:null);
					RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

					root_0 = (CommonTree)adaptor.Nil();
					// 430:77: -> ^( BINARY_EXPR $op $equalityExpression $rhs)
					{
						DebugLocation(430, 80);
						// JavaScript.g3:430:80: ^( BINARY_EXPR $op $equalityExpression $rhs)
						{
						CommonTree root_1 = (CommonTree)adaptor.Nil();
						DebugLocation(430, 82);
						root_1 = (CommonTree)adaptor.BecomeRoot((CommonTree)adaptor.Create(BINARY_EXPR, "BINARY_EXPR"), root_1);

						DebugLocation(430, 95);
						adaptor.AddChild(root_1, stream_op.NextTree());
						DebugLocation(430, 99);
						adaptor.AddChild(root_1, stream_retval.NextTree());
						DebugLocation(430, 119);
						adaptor.AddChild(root_1, stream_rhs.NextTree());

						adaptor.AddChild(root_0, root_1);
						}

					}

					retval.Tree = root_0;
					}
					}

					}
					break;

				default:
					goto loop202;
				}
			}

			loop202:
				;

			} finally { DebugExitSubRule(202); }


			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("equalityExpression", 69);
			LeaveRule("equalityExpression", 69);
			Leave_equalityExpression();
			if (state.backtracking > 0) { Memoize(input, 69, equalityExpression_StartIndex); }
		}
		DebugLocation(431, 4);
		} finally { DebugExitRule(GrammarFileName, "equalityExpression"); }
		return retval;

	}
	// $ANTLR end "equalityExpression"

	public class equalityExpressionNoIn_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_equalityExpressionNoIn();
	partial void Leave_equalityExpressionNoIn();

	// $ANTLR start "equalityExpressionNoIn"
	// JavaScript.g3:433:1: equalityExpressionNoIn : (rhs= relationalExpressionNoIn -> $rhs) ( ( SkipSpace )* op= equalityOperator ( SkipSpace )* rhs= relationalExpressionNoIn -> ^( BINARY_EXPR $op $equalityExpressionNoIn $rhs) )* ;
	[GrammarRule("equalityExpressionNoIn")]
	private JavaScriptParser.equalityExpressionNoIn_return equalityExpressionNoIn()
	{
		Enter_equalityExpressionNoIn();
		EnterRule("equalityExpressionNoIn", 70);
		TraceIn("equalityExpressionNoIn", 70);
		JavaScriptParser.equalityExpressionNoIn_return retval = new JavaScriptParser.equalityExpressionNoIn_return();
		retval.Start = (CommonToken)input.LT(1);
		int equalityExpressionNoIn_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken SkipSpace308=null;
		CommonToken SkipSpace309=null;
		JavaScriptParser.relationalExpressionNoIn_return rhs = default(JavaScriptParser.relationalExpressionNoIn_return);
		JavaScriptParser.equalityOperator_return op = default(JavaScriptParser.equalityOperator_return);

		CommonTree SkipSpace308_tree=null;
		CommonTree SkipSpace309_tree=null;
		RewriteRuleITokenStream stream_SkipSpace=new RewriteRuleITokenStream(adaptor,"token SkipSpace");
		RewriteRuleSubtreeStream stream_relationalExpressionNoIn=new RewriteRuleSubtreeStream(adaptor,"rule relationalExpressionNoIn");
		RewriteRuleSubtreeStream stream_equalityOperator=new RewriteRuleSubtreeStream(adaptor,"rule equalityOperator");
		try { DebugEnterRule(GrammarFileName, "equalityExpressionNoIn");
		DebugLocation(433, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 70)) { return retval; }
			// JavaScript.g3:434:5: ( (rhs= relationalExpressionNoIn -> $rhs) ( ( SkipSpace )* op= equalityOperator ( SkipSpace )* rhs= relationalExpressionNoIn -> ^( BINARY_EXPR $op $equalityExpressionNoIn $rhs) )* )
			DebugEnterAlt(1);
			// JavaScript.g3:434:7: (rhs= relationalExpressionNoIn -> $rhs) ( ( SkipSpace )* op= equalityOperator ( SkipSpace )* rhs= relationalExpressionNoIn -> ^( BINARY_EXPR $op $equalityExpressionNoIn $rhs) )*
			{
			DebugLocation(434, 7);
			// JavaScript.g3:434:7: (rhs= relationalExpressionNoIn -> $rhs)
			DebugEnterAlt(1);
			// JavaScript.g3:434:8: rhs= relationalExpressionNoIn
			{
			DebugLocation(434, 11);
			PushFollow(Follow._relationalExpressionNoIn_in_equalityExpressionNoIn4000);
			rhs=relationalExpressionNoIn();
			PopFollow();
			if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_relationalExpressionNoIn.Add(rhs.Tree);


			{
			// AST REWRITE
			// elements: rhs
			// token labels: 
			// rule labels: rhs, retval
			// token list labels: 
			// rule list labels: 
			// wildcard labels: 
			if ( state.backtracking == 0 ) {
			retval.Tree = root_0;
			RewriteRuleSubtreeStream stream_rhs=new RewriteRuleSubtreeStream(adaptor,"rule rhs",rhs!=null?rhs.Tree:null);
			RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

			root_0 = (CommonTree)adaptor.Nil();
			// 434:37: -> $rhs
			{
				DebugLocation(434, 41);
				adaptor.AddChild(root_0, stream_rhs.NextTree());

			}

			retval.Tree = root_0;
			}
			}

			}

			DebugLocation(435, 9);
			// JavaScript.g3:435:9: ( ( SkipSpace )* op= equalityOperator ( SkipSpace )* rhs= relationalExpressionNoIn -> ^( BINARY_EXPR $op $equalityExpressionNoIn $rhs) )*
			try { DebugEnterSubRule(205);
			while (true)
			{
				int alt205=2;
				try { DebugEnterDecision(205, decisionCanBacktrack[205]);
				try
				{
					alt205 = dfa205.Predict(input);
				}
				catch (NoViableAltException nvae)
				{
					DebugRecognitionException(nvae);
					throw;
				}
				} finally { DebugExitDecision(205); }
				switch ( alt205 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:435:10: ( SkipSpace )* op= equalityOperator ( SkipSpace )* rhs= relationalExpressionNoIn
					{
					DebugLocation(435, 10);
					// JavaScript.g3:435:10: ( SkipSpace )*
					try { DebugEnterSubRule(203);
					while (true)
					{
						int alt203=2;
						try { DebugEnterDecision(203, decisionCanBacktrack[203]);
						int LA203_0 = input.LA(1);

						if ((LA203_0==SkipSpace))
						{
							alt203=1;
						}


						} finally { DebugExitDecision(203); }
						switch ( alt203 )
						{
						case 1:
							DebugEnterAlt(1);
							// JavaScript.g3:435:10: SkipSpace
							{
							DebugLocation(435, 10);
							SkipSpace308=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_equalityExpressionNoIn4017); if (state.failed) return retval;
							if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace308);


							}
							break;

						default:
							goto loop203;
						}
					}

					loop203:
						;

					} finally { DebugExitSubRule(203); }

					DebugLocation(435, 23);
					PushFollow(Follow._equalityOperator_in_equalityExpressionNoIn4022);
					op=equalityOperator();
					PopFollow();
					if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_equalityOperator.Add(op.Tree);
					DebugLocation(435, 41);
					// JavaScript.g3:435:41: ( SkipSpace )*
					try { DebugEnterSubRule(204);
					while (true)
					{
						int alt204=2;
						try { DebugEnterDecision(204, decisionCanBacktrack[204]);
						int LA204_0 = input.LA(1);

						if ((LA204_0==SkipSpace))
						{
							alt204=1;
						}


						} finally { DebugExitDecision(204); }
						switch ( alt204 )
						{
						case 1:
							DebugEnterAlt(1);
							// JavaScript.g3:435:41: SkipSpace
							{
							DebugLocation(435, 41);
							SkipSpace309=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_equalityExpressionNoIn4024); if (state.failed) return retval;
							if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace309);


							}
							break;

						default:
							goto loop204;
						}
					}

					loop204:
						;

					} finally { DebugExitSubRule(204); }

					DebugLocation(435, 55);
					PushFollow(Follow._relationalExpressionNoIn_in_equalityExpressionNoIn4029);
					rhs=relationalExpressionNoIn();
					PopFollow();
					if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_relationalExpressionNoIn.Add(rhs.Tree);


					{
					// AST REWRITE
					// elements: op, equalityExpressionNoIn, rhs
					// token labels: 
					// rule labels: op, rhs, retval
					// token list labels: 
					// rule list labels: 
					// wildcard labels: 
					if ( state.backtracking == 0 ) {
					retval.Tree = root_0;
					RewriteRuleSubtreeStream stream_op=new RewriteRuleSubtreeStream(adaptor,"rule op",op!=null?op.Tree:null);
					RewriteRuleSubtreeStream stream_rhs=new RewriteRuleSubtreeStream(adaptor,"rule rhs",rhs!=null?rhs.Tree:null);
					RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

					root_0 = (CommonTree)adaptor.Nil();
					// 435:81: -> ^( BINARY_EXPR $op $equalityExpressionNoIn $rhs)
					{
						DebugLocation(435, 84);
						// JavaScript.g3:435:84: ^( BINARY_EXPR $op $equalityExpressionNoIn $rhs)
						{
						CommonTree root_1 = (CommonTree)adaptor.Nil();
						DebugLocation(435, 86);
						root_1 = (CommonTree)adaptor.BecomeRoot((CommonTree)adaptor.Create(BINARY_EXPR, "BINARY_EXPR"), root_1);

						DebugLocation(435, 99);
						adaptor.AddChild(root_1, stream_op.NextTree());
						DebugLocation(435, 103);
						adaptor.AddChild(root_1, stream_retval.NextTree());
						DebugLocation(435, 127);
						adaptor.AddChild(root_1, stream_rhs.NextTree());

						adaptor.AddChild(root_0, root_1);
						}

					}

					retval.Tree = root_0;
					}
					}

					}
					break;

				default:
					goto loop205;
				}
			}

			loop205:
				;

			} finally { DebugExitSubRule(205); }


			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("equalityExpressionNoIn", 70);
			LeaveRule("equalityExpressionNoIn", 70);
			Leave_equalityExpressionNoIn();
			if (state.backtracking > 0) { Memoize(input, 70, equalityExpressionNoIn_StartIndex); }
		}
		DebugLocation(436, 4);
		} finally { DebugExitRule(GrammarFileName, "equalityExpressionNoIn"); }
		return retval;

	}
	// $ANTLR end "equalityExpressionNoIn"

	public class equalityOperator_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_equalityOperator();
	partial void Leave_equalityOperator();

	// $ANTLR start "equalityOperator"
	// JavaScript.g3:438:1: equalityOperator : ( EQ | NEQ | REQ | RNQ );
	[GrammarRule("equalityOperator")]
	private JavaScriptParser.equalityOperator_return equalityOperator()
	{
		Enter_equalityOperator();
		EnterRule("equalityOperator", 71);
		TraceIn("equalityOperator", 71);
		JavaScriptParser.equalityOperator_return retval = new JavaScriptParser.equalityOperator_return();
		retval.Start = (CommonToken)input.LT(1);
		int equalityOperator_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken set310=null;

		CommonTree set310_tree=null;

		try { DebugEnterRule(GrammarFileName, "equalityOperator");
		DebugLocation(438, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 71)) { return retval; }
			// JavaScript.g3:439:5: ( EQ | NEQ | REQ | RNQ )
			DebugEnterAlt(1);
			// JavaScript.g3:
			{
			root_0 = (CommonTree)adaptor.Nil();

			DebugLocation(439, 5);
			set310=(CommonToken)input.LT(1);
			if (input.LA(1)==EQ||input.LA(1)==NEQ||input.LA(1)==REQ||input.LA(1)==RNQ)
			{
				input.Consume();
				if ( state.backtracking == 0 ) adaptor.AddChild(root_0, (CommonTree)adaptor.Create(set310));
				state.errorRecovery=false;state.failed=false;
			}
			else
			{
				if (state.backtracking>0) {state.failed=true; return retval;}
				MismatchedSetException mse = new MismatchedSetException(null,input);
				DebugRecognitionException(mse);
				throw mse;
			}


			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("equalityOperator", 71);
			LeaveRule("equalityOperator", 71);
			Leave_equalityOperator();
			if (state.backtracking > 0) { Memoize(input, 71, equalityOperator_StartIndex); }
		}
		DebugLocation(440, 4);
		} finally { DebugExitRule(GrammarFileName, "equalityOperator"); }
		return retval;

	}
	// $ANTLR end "equalityOperator"

	public class relationalExpression_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_relationalExpression();
	partial void Leave_relationalExpression();

	// $ANTLR start "relationalExpression"
	// JavaScript.g3:442:1: relationalExpression : (lhs= shiftExpression -> $lhs) ( ( SkipSpace )* op= relationalOperator ( SkipSpace )* rhs= shiftExpression -> ^( BINARY_EXPR $op $relationalExpression $rhs) )* ;
	[GrammarRule("relationalExpression")]
	private JavaScriptParser.relationalExpression_return relationalExpression()
	{
		Enter_relationalExpression();
		EnterRule("relationalExpression", 72);
		TraceIn("relationalExpression", 72);
		JavaScriptParser.relationalExpression_return retval = new JavaScriptParser.relationalExpression_return();
		retval.Start = (CommonToken)input.LT(1);
		int relationalExpression_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken SkipSpace311=null;
		CommonToken SkipSpace312=null;
		JavaScriptParser.shiftExpression_return lhs = default(JavaScriptParser.shiftExpression_return);
		JavaScriptParser.relationalOperator_return op = default(JavaScriptParser.relationalOperator_return);
		JavaScriptParser.shiftExpression_return rhs = default(JavaScriptParser.shiftExpression_return);

		CommonTree SkipSpace311_tree=null;
		CommonTree SkipSpace312_tree=null;
		RewriteRuleITokenStream stream_SkipSpace=new RewriteRuleITokenStream(adaptor,"token SkipSpace");
		RewriteRuleSubtreeStream stream_shiftExpression=new RewriteRuleSubtreeStream(adaptor,"rule shiftExpression");
		RewriteRuleSubtreeStream stream_relationalOperator=new RewriteRuleSubtreeStream(adaptor,"rule relationalOperator");
		try { DebugEnterRule(GrammarFileName, "relationalExpression");
		DebugLocation(442, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 72)) { return retval; }
			// JavaScript.g3:443:5: ( (lhs= shiftExpression -> $lhs) ( ( SkipSpace )* op= relationalOperator ( SkipSpace )* rhs= shiftExpression -> ^( BINARY_EXPR $op $relationalExpression $rhs) )* )
			DebugEnterAlt(1);
			// JavaScript.g3:443:7: (lhs= shiftExpression -> $lhs) ( ( SkipSpace )* op= relationalOperator ( SkipSpace )* rhs= shiftExpression -> ^( BINARY_EXPR $op $relationalExpression $rhs) )*
			{
			DebugLocation(443, 7);
			// JavaScript.g3:443:7: (lhs= shiftExpression -> $lhs)
			DebugEnterAlt(1);
			// JavaScript.g3:443:8: lhs= shiftExpression
			{
			DebugLocation(443, 11);
			PushFollow(Follow._shiftExpression_in_relationalExpression4096);
			lhs=shiftExpression();
			PopFollow();
			if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_shiftExpression.Add(lhs.Tree);


			{
			// AST REWRITE
			// elements: lhs
			// token labels: 
			// rule labels: lhs, retval
			// token list labels: 
			// rule list labels: 
			// wildcard labels: 
			if ( state.backtracking == 0 ) {
			retval.Tree = root_0;
			RewriteRuleSubtreeStream stream_lhs=new RewriteRuleSubtreeStream(adaptor,"rule lhs",lhs!=null?lhs.Tree:null);
			RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

			root_0 = (CommonTree)adaptor.Nil();
			// 443:28: -> $lhs
			{
				DebugLocation(443, 32);
				adaptor.AddChild(root_0, stream_lhs.NextTree());

			}

			retval.Tree = root_0;
			}
			}

			}

			DebugLocation(444, 9);
			// JavaScript.g3:444:9: ( ( SkipSpace )* op= relationalOperator ( SkipSpace )* rhs= shiftExpression -> ^( BINARY_EXPR $op $relationalExpression $rhs) )*
			try { DebugEnterSubRule(208);
			while (true)
			{
				int alt208=2;
				try { DebugEnterDecision(208, decisionCanBacktrack[208]);
				try
				{
					alt208 = dfa208.Predict(input);
				}
				catch (NoViableAltException nvae)
				{
					DebugRecognitionException(nvae);
					throw;
				}
				} finally { DebugExitDecision(208); }
				switch ( alt208 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:444:10: ( SkipSpace )* op= relationalOperator ( SkipSpace )* rhs= shiftExpression
					{
					DebugLocation(444, 10);
					// JavaScript.g3:444:10: ( SkipSpace )*
					try { DebugEnterSubRule(206);
					while (true)
					{
						int alt206=2;
						try { DebugEnterDecision(206, decisionCanBacktrack[206]);
						int LA206_0 = input.LA(1);

						if ((LA206_0==SkipSpace))
						{
							alt206=1;
						}


						} finally { DebugExitDecision(206); }
						switch ( alt206 )
						{
						case 1:
							DebugEnterAlt(1);
							// JavaScript.g3:444:10: SkipSpace
							{
							DebugLocation(444, 10);
							SkipSpace311=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_relationalExpression4113); if (state.failed) return retval;
							if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace311);


							}
							break;

						default:
							goto loop206;
						}
					}

					loop206:
						;

					} finally { DebugExitSubRule(206); }

					DebugLocation(444, 23);
					PushFollow(Follow._relationalOperator_in_relationalExpression4118);
					op=relationalOperator();
					PopFollow();
					if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_relationalOperator.Add(op.Tree);
					DebugLocation(444, 43);
					// JavaScript.g3:444:43: ( SkipSpace )*
					try { DebugEnterSubRule(207);
					while (true)
					{
						int alt207=2;
						try { DebugEnterDecision(207, decisionCanBacktrack[207]);
						int LA207_0 = input.LA(1);

						if ((LA207_0==SkipSpace))
						{
							alt207=1;
						}


						} finally { DebugExitDecision(207); }
						switch ( alt207 )
						{
						case 1:
							DebugEnterAlt(1);
							// JavaScript.g3:444:43: SkipSpace
							{
							DebugLocation(444, 43);
							SkipSpace312=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_relationalExpression4120); if (state.failed) return retval;
							if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace312);


							}
							break;

						default:
							goto loop207;
						}
					}

					loop207:
						;

					} finally { DebugExitSubRule(207); }

					DebugLocation(444, 57);
					PushFollow(Follow._shiftExpression_in_relationalExpression4125);
					rhs=shiftExpression();
					PopFollow();
					if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_shiftExpression.Add(rhs.Tree);


					{
					// AST REWRITE
					// elements: op, relationalExpression, rhs
					// token labels: 
					// rule labels: op, rhs, retval
					// token list labels: 
					// rule list labels: 
					// wildcard labels: 
					if ( state.backtracking == 0 ) {
					retval.Tree = root_0;
					RewriteRuleSubtreeStream stream_op=new RewriteRuleSubtreeStream(adaptor,"rule op",op!=null?op.Tree:null);
					RewriteRuleSubtreeStream stream_rhs=new RewriteRuleSubtreeStream(adaptor,"rule rhs",rhs!=null?rhs.Tree:null);
					RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

					root_0 = (CommonTree)adaptor.Nil();
					// 444:74: -> ^( BINARY_EXPR $op $relationalExpression $rhs)
					{
						DebugLocation(444, 77);
						// JavaScript.g3:444:77: ^( BINARY_EXPR $op $relationalExpression $rhs)
						{
						CommonTree root_1 = (CommonTree)adaptor.Nil();
						DebugLocation(444, 79);
						root_1 = (CommonTree)adaptor.BecomeRoot((CommonTree)adaptor.Create(BINARY_EXPR, "BINARY_EXPR"), root_1);

						DebugLocation(444, 92);
						adaptor.AddChild(root_1, stream_op.NextTree());
						DebugLocation(444, 96);
						adaptor.AddChild(root_1, stream_retval.NextTree());
						DebugLocation(444, 118);
						adaptor.AddChild(root_1, stream_rhs.NextTree());

						adaptor.AddChild(root_0, root_1);
						}

					}

					retval.Tree = root_0;
					}
					}

					}
					break;

				default:
					goto loop208;
				}
			}

			loop208:
				;

			} finally { DebugExitSubRule(208); }


			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("relationalExpression", 72);
			LeaveRule("relationalExpression", 72);
			Leave_relationalExpression();
			if (state.backtracking > 0) { Memoize(input, 72, relationalExpression_StartIndex); }
		}
		DebugLocation(445, 4);
		} finally { DebugExitRule(GrammarFileName, "relationalExpression"); }
		return retval;

	}
	// $ANTLR end "relationalExpression"

	public class relationalExpressionNoIn_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_relationalExpressionNoIn();
	partial void Leave_relationalExpressionNoIn();

	// $ANTLR start "relationalExpressionNoIn"
	// JavaScript.g3:447:1: relationalExpressionNoIn : (lhs= shiftExpression -> $lhs) ( ( SkipSpace )* op= relationalOperatorNoIn ( SkipSpace )* rhs= shiftExpression -> ^( BINARY_EXPR $op $relationalExpressionNoIn $rhs) )* ;
	[GrammarRule("relationalExpressionNoIn")]
	private JavaScriptParser.relationalExpressionNoIn_return relationalExpressionNoIn()
	{
		Enter_relationalExpressionNoIn();
		EnterRule("relationalExpressionNoIn", 73);
		TraceIn("relationalExpressionNoIn", 73);
		JavaScriptParser.relationalExpressionNoIn_return retval = new JavaScriptParser.relationalExpressionNoIn_return();
		retval.Start = (CommonToken)input.LT(1);
		int relationalExpressionNoIn_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken SkipSpace313=null;
		CommonToken SkipSpace314=null;
		JavaScriptParser.shiftExpression_return lhs = default(JavaScriptParser.shiftExpression_return);
		JavaScriptParser.relationalOperatorNoIn_return op = default(JavaScriptParser.relationalOperatorNoIn_return);
		JavaScriptParser.shiftExpression_return rhs = default(JavaScriptParser.shiftExpression_return);

		CommonTree SkipSpace313_tree=null;
		CommonTree SkipSpace314_tree=null;
		RewriteRuleITokenStream stream_SkipSpace=new RewriteRuleITokenStream(adaptor,"token SkipSpace");
		RewriteRuleSubtreeStream stream_shiftExpression=new RewriteRuleSubtreeStream(adaptor,"rule shiftExpression");
		RewriteRuleSubtreeStream stream_relationalOperatorNoIn=new RewriteRuleSubtreeStream(adaptor,"rule relationalOperatorNoIn");
		try { DebugEnterRule(GrammarFileName, "relationalExpressionNoIn");
		DebugLocation(447, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 73)) { return retval; }
			// JavaScript.g3:448:5: ( (lhs= shiftExpression -> $lhs) ( ( SkipSpace )* op= relationalOperatorNoIn ( SkipSpace )* rhs= shiftExpression -> ^( BINARY_EXPR $op $relationalExpressionNoIn $rhs) )* )
			DebugEnterAlt(1);
			// JavaScript.g3:448:7: (lhs= shiftExpression -> $lhs) ( ( SkipSpace )* op= relationalOperatorNoIn ( SkipSpace )* rhs= shiftExpression -> ^( BINARY_EXPR $op $relationalExpressionNoIn $rhs) )*
			{
			DebugLocation(448, 7);
			// JavaScript.g3:448:7: (lhs= shiftExpression -> $lhs)
			DebugEnterAlt(1);
			// JavaScript.g3:448:8: lhs= shiftExpression
			{
			DebugLocation(448, 11);
			PushFollow(Follow._shiftExpression_in_relationalExpressionNoIn4163);
			lhs=shiftExpression();
			PopFollow();
			if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_shiftExpression.Add(lhs.Tree);


			{
			// AST REWRITE
			// elements: lhs
			// token labels: 
			// rule labels: lhs, retval
			// token list labels: 
			// rule list labels: 
			// wildcard labels: 
			if ( state.backtracking == 0 ) {
			retval.Tree = root_0;
			RewriteRuleSubtreeStream stream_lhs=new RewriteRuleSubtreeStream(adaptor,"rule lhs",lhs!=null?lhs.Tree:null);
			RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

			root_0 = (CommonTree)adaptor.Nil();
			// 448:28: -> $lhs
			{
				DebugLocation(448, 32);
				adaptor.AddChild(root_0, stream_lhs.NextTree());

			}

			retval.Tree = root_0;
			}
			}

			}

			DebugLocation(449, 9);
			// JavaScript.g3:449:9: ( ( SkipSpace )* op= relationalOperatorNoIn ( SkipSpace )* rhs= shiftExpression -> ^( BINARY_EXPR $op $relationalExpressionNoIn $rhs) )*
			try { DebugEnterSubRule(211);
			while (true)
			{
				int alt211=2;
				try { DebugEnterDecision(211, decisionCanBacktrack[211]);
				try
				{
					alt211 = dfa211.Predict(input);
				}
				catch (NoViableAltException nvae)
				{
					DebugRecognitionException(nvae);
					throw;
				}
				} finally { DebugExitDecision(211); }
				switch ( alt211 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:449:10: ( SkipSpace )* op= relationalOperatorNoIn ( SkipSpace )* rhs= shiftExpression
					{
					DebugLocation(449, 10);
					// JavaScript.g3:449:10: ( SkipSpace )*
					try { DebugEnterSubRule(209);
					while (true)
					{
						int alt209=2;
						try { DebugEnterDecision(209, decisionCanBacktrack[209]);
						int LA209_0 = input.LA(1);

						if ((LA209_0==SkipSpace))
						{
							alt209=1;
						}


						} finally { DebugExitDecision(209); }
						switch ( alt209 )
						{
						case 1:
							DebugEnterAlt(1);
							// JavaScript.g3:449:10: SkipSpace
							{
							DebugLocation(449, 10);
							SkipSpace313=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_relationalExpressionNoIn4180); if (state.failed) return retval;
							if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace313);


							}
							break;

						default:
							goto loop209;
						}
					}

					loop209:
						;

					} finally { DebugExitSubRule(209); }

					DebugLocation(449, 23);
					PushFollow(Follow._relationalOperatorNoIn_in_relationalExpressionNoIn4185);
					op=relationalOperatorNoIn();
					PopFollow();
					if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_relationalOperatorNoIn.Add(op.Tree);
					DebugLocation(449, 47);
					// JavaScript.g3:449:47: ( SkipSpace )*
					try { DebugEnterSubRule(210);
					while (true)
					{
						int alt210=2;
						try { DebugEnterDecision(210, decisionCanBacktrack[210]);
						int LA210_0 = input.LA(1);

						if ((LA210_0==SkipSpace))
						{
							alt210=1;
						}


						} finally { DebugExitDecision(210); }
						switch ( alt210 )
						{
						case 1:
							DebugEnterAlt(1);
							// JavaScript.g3:449:47: SkipSpace
							{
							DebugLocation(449, 47);
							SkipSpace314=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_relationalExpressionNoIn4187); if (state.failed) return retval;
							if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace314);


							}
							break;

						default:
							goto loop210;
						}
					}

					loop210:
						;

					} finally { DebugExitSubRule(210); }

					DebugLocation(449, 61);
					PushFollow(Follow._shiftExpression_in_relationalExpressionNoIn4192);
					rhs=shiftExpression();
					PopFollow();
					if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_shiftExpression.Add(rhs.Tree);


					{
					// AST REWRITE
					// elements: op, relationalExpressionNoIn, rhs
					// token labels: 
					// rule labels: op, rhs, retval
					// token list labels: 
					// rule list labels: 
					// wildcard labels: 
					if ( state.backtracking == 0 ) {
					retval.Tree = root_0;
					RewriteRuleSubtreeStream stream_op=new RewriteRuleSubtreeStream(adaptor,"rule op",op!=null?op.Tree:null);
					RewriteRuleSubtreeStream stream_rhs=new RewriteRuleSubtreeStream(adaptor,"rule rhs",rhs!=null?rhs.Tree:null);
					RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

					root_0 = (CommonTree)adaptor.Nil();
					// 449:78: -> ^( BINARY_EXPR $op $relationalExpressionNoIn $rhs)
					{
						DebugLocation(449, 81);
						// JavaScript.g3:449:81: ^( BINARY_EXPR $op $relationalExpressionNoIn $rhs)
						{
						CommonTree root_1 = (CommonTree)adaptor.Nil();
						DebugLocation(449, 83);
						root_1 = (CommonTree)adaptor.BecomeRoot((CommonTree)adaptor.Create(BINARY_EXPR, "BINARY_EXPR"), root_1);

						DebugLocation(449, 96);
						adaptor.AddChild(root_1, stream_op.NextTree());
						DebugLocation(449, 100);
						adaptor.AddChild(root_1, stream_retval.NextTree());
						DebugLocation(449, 126);
						adaptor.AddChild(root_1, stream_rhs.NextTree());

						adaptor.AddChild(root_0, root_1);
						}

					}

					retval.Tree = root_0;
					}
					}

					}
					break;

				default:
					goto loop211;
				}
			}

			loop211:
				;

			} finally { DebugExitSubRule(211); }


			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("relationalExpressionNoIn", 73);
			LeaveRule("relationalExpressionNoIn", 73);
			Leave_relationalExpressionNoIn();
			if (state.backtracking > 0) { Memoize(input, 73, relationalExpressionNoIn_StartIndex); }
		}
		DebugLocation(450, 4);
		} finally { DebugExitRule(GrammarFileName, "relationalExpressionNoIn"); }
		return retval;

	}
	// $ANTLR end "relationalExpressionNoIn"

	public class relationalOperator_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_relationalOperator();
	partial void Leave_relationalOperator();

	// $ANTLR start "relationalOperator"
	// JavaScript.g3:452:1: relationalOperator : ( LT | GT | LTE | GTE | INST_OF | IN );
	[GrammarRule("relationalOperator")]
	private JavaScriptParser.relationalOperator_return relationalOperator()
	{
		Enter_relationalOperator();
		EnterRule("relationalOperator", 74);
		TraceIn("relationalOperator", 74);
		JavaScriptParser.relationalOperator_return retval = new JavaScriptParser.relationalOperator_return();
		retval.Start = (CommonToken)input.LT(1);
		int relationalOperator_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken set315=null;

		CommonTree set315_tree=null;

		try { DebugEnterRule(GrammarFileName, "relationalOperator");
		DebugLocation(452, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 74)) { return retval; }
			// JavaScript.g3:453:5: ( LT | GT | LTE | GTE | INST_OF | IN )
			DebugEnterAlt(1);
			// JavaScript.g3:
			{
			root_0 = (CommonTree)adaptor.Nil();

			DebugLocation(453, 5);
			set315=(CommonToken)input.LT(1);
			if ((input.LA(1)>=GT && input.LA(1)<=GTE)||input.LA(1)==IN||input.LA(1)==INST_OF||(input.LA(1)>=LT && input.LA(1)<=LTE))
			{
				input.Consume();
				if ( state.backtracking == 0 ) adaptor.AddChild(root_0, (CommonTree)adaptor.Create(set315));
				state.errorRecovery=false;state.failed=false;
			}
			else
			{
				if (state.backtracking>0) {state.failed=true; return retval;}
				MismatchedSetException mse = new MismatchedSetException(null,input);
				DebugRecognitionException(mse);
				throw mse;
			}


			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("relationalOperator", 74);
			LeaveRule("relationalOperator", 74);
			Leave_relationalOperator();
			if (state.backtracking > 0) { Memoize(input, 74, relationalOperator_StartIndex); }
		}
		DebugLocation(454, 4);
		} finally { DebugExitRule(GrammarFileName, "relationalOperator"); }
		return retval;

	}
	// $ANTLR end "relationalOperator"

	public class relationalOperatorNoIn_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_relationalOperatorNoIn();
	partial void Leave_relationalOperatorNoIn();

	// $ANTLR start "relationalOperatorNoIn"
	// JavaScript.g3:456:1: relationalOperatorNoIn : ( LT | GT | LTE | GTE | INST_OF );
	[GrammarRule("relationalOperatorNoIn")]
	private JavaScriptParser.relationalOperatorNoIn_return relationalOperatorNoIn()
	{
		Enter_relationalOperatorNoIn();
		EnterRule("relationalOperatorNoIn", 75);
		TraceIn("relationalOperatorNoIn", 75);
		JavaScriptParser.relationalOperatorNoIn_return retval = new JavaScriptParser.relationalOperatorNoIn_return();
		retval.Start = (CommonToken)input.LT(1);
		int relationalOperatorNoIn_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken set316=null;

		CommonTree set316_tree=null;

		try { DebugEnterRule(GrammarFileName, "relationalOperatorNoIn");
		DebugLocation(456, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 75)) { return retval; }
			// JavaScript.g3:457:5: ( LT | GT | LTE | GTE | INST_OF )
			DebugEnterAlt(1);
			// JavaScript.g3:
			{
			root_0 = (CommonTree)adaptor.Nil();

			DebugLocation(457, 5);
			set316=(CommonToken)input.LT(1);
			if ((input.LA(1)>=GT && input.LA(1)<=GTE)||input.LA(1)==INST_OF||(input.LA(1)>=LT && input.LA(1)<=LTE))
			{
				input.Consume();
				if ( state.backtracking == 0 ) adaptor.AddChild(root_0, (CommonTree)adaptor.Create(set316));
				state.errorRecovery=false;state.failed=false;
			}
			else
			{
				if (state.backtracking>0) {state.failed=true; return retval;}
				MismatchedSetException mse = new MismatchedSetException(null,input);
				DebugRecognitionException(mse);
				throw mse;
			}


			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("relationalOperatorNoIn", 75);
			LeaveRule("relationalOperatorNoIn", 75);
			Leave_relationalOperatorNoIn();
			if (state.backtracking > 0) { Memoize(input, 75, relationalOperatorNoIn_StartIndex); }
		}
		DebugLocation(458, 4);
		} finally { DebugExitRule(GrammarFileName, "relationalOperatorNoIn"); }
		return retval;

	}
	// $ANTLR end "relationalOperatorNoIn"

	public class shiftExpression_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_shiftExpression();
	partial void Leave_shiftExpression();

	// $ANTLR start "shiftExpression"
	// JavaScript.g3:460:1: shiftExpression : (lhs= additiveExpression -> $lhs) ( ( SkipSpace )* op= shiftOperator ( SkipSpace )* rhs= additiveExpression -> ^( BINARY_EXPR $op $shiftExpression $rhs) )* ;
	[GrammarRule("shiftExpression")]
	private JavaScriptParser.shiftExpression_return shiftExpression()
	{
		Enter_shiftExpression();
		EnterRule("shiftExpression", 76);
		TraceIn("shiftExpression", 76);
		JavaScriptParser.shiftExpression_return retval = new JavaScriptParser.shiftExpression_return();
		retval.Start = (CommonToken)input.LT(1);
		int shiftExpression_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken SkipSpace317=null;
		CommonToken SkipSpace318=null;
		JavaScriptParser.additiveExpression_return lhs = default(JavaScriptParser.additiveExpression_return);
		JavaScriptParser.shiftOperator_return op = default(JavaScriptParser.shiftOperator_return);
		JavaScriptParser.additiveExpression_return rhs = default(JavaScriptParser.additiveExpression_return);

		CommonTree SkipSpace317_tree=null;
		CommonTree SkipSpace318_tree=null;
		RewriteRuleITokenStream stream_SkipSpace=new RewriteRuleITokenStream(adaptor,"token SkipSpace");
		RewriteRuleSubtreeStream stream_additiveExpression=new RewriteRuleSubtreeStream(adaptor,"rule additiveExpression");
		RewriteRuleSubtreeStream stream_shiftOperator=new RewriteRuleSubtreeStream(adaptor,"rule shiftOperator");
		try { DebugEnterRule(GrammarFileName, "shiftExpression");
		DebugLocation(460, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 76)) { return retval; }
			// JavaScript.g3:461:5: ( (lhs= additiveExpression -> $lhs) ( ( SkipSpace )* op= shiftOperator ( SkipSpace )* rhs= additiveExpression -> ^( BINARY_EXPR $op $shiftExpression $rhs) )* )
			DebugEnterAlt(1);
			// JavaScript.g3:461:7: (lhs= additiveExpression -> $lhs) ( ( SkipSpace )* op= shiftOperator ( SkipSpace )* rhs= additiveExpression -> ^( BINARY_EXPR $op $shiftExpression $rhs) )*
			{
			DebugLocation(461, 7);
			// JavaScript.g3:461:7: (lhs= additiveExpression -> $lhs)
			DebugEnterAlt(1);
			// JavaScript.g3:461:8: lhs= additiveExpression
			{
			DebugLocation(461, 11);
			PushFollow(Follow._additiveExpression_in_shiftExpression4300);
			lhs=additiveExpression();
			PopFollow();
			if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_additiveExpression.Add(lhs.Tree);


			{
			// AST REWRITE
			// elements: lhs
			// token labels: 
			// rule labels: lhs, retval
			// token list labels: 
			// rule list labels: 
			// wildcard labels: 
			if ( state.backtracking == 0 ) {
			retval.Tree = root_0;
			RewriteRuleSubtreeStream stream_lhs=new RewriteRuleSubtreeStream(adaptor,"rule lhs",lhs!=null?lhs.Tree:null);
			RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

			root_0 = (CommonTree)adaptor.Nil();
			// 461:31: -> $lhs
			{
				DebugLocation(461, 35);
				adaptor.AddChild(root_0, stream_lhs.NextTree());

			}

			retval.Tree = root_0;
			}
			}

			}

			DebugLocation(462, 9);
			// JavaScript.g3:462:9: ( ( SkipSpace )* op= shiftOperator ( SkipSpace )* rhs= additiveExpression -> ^( BINARY_EXPR $op $shiftExpression $rhs) )*
			try { DebugEnterSubRule(214);
			while (true)
			{
				int alt214=2;
				try { DebugEnterDecision(214, decisionCanBacktrack[214]);
				try
				{
					alt214 = dfa214.Predict(input);
				}
				catch (NoViableAltException nvae)
				{
					DebugRecognitionException(nvae);
					throw;
				}
				} finally { DebugExitDecision(214); }
				switch ( alt214 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:462:10: ( SkipSpace )* op= shiftOperator ( SkipSpace )* rhs= additiveExpression
					{
					DebugLocation(462, 10);
					// JavaScript.g3:462:10: ( SkipSpace )*
					try { DebugEnterSubRule(212);
					while (true)
					{
						int alt212=2;
						try { DebugEnterDecision(212, decisionCanBacktrack[212]);
						int LA212_0 = input.LA(1);

						if ((LA212_0==SkipSpace))
						{
							alt212=1;
						}


						} finally { DebugExitDecision(212); }
						switch ( alt212 )
						{
						case 1:
							DebugEnterAlt(1);
							// JavaScript.g3:462:10: SkipSpace
							{
							DebugLocation(462, 10);
							SkipSpace317=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_shiftExpression4317); if (state.failed) return retval;
							if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace317);


							}
							break;

						default:
							goto loop212;
						}
					}

					loop212:
						;

					} finally { DebugExitSubRule(212); }

					DebugLocation(462, 23);
					PushFollow(Follow._shiftOperator_in_shiftExpression4322);
					op=shiftOperator();
					PopFollow();
					if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_shiftOperator.Add(op.Tree);
					DebugLocation(462, 38);
					// JavaScript.g3:462:38: ( SkipSpace )*
					try { DebugEnterSubRule(213);
					while (true)
					{
						int alt213=2;
						try { DebugEnterDecision(213, decisionCanBacktrack[213]);
						int LA213_0 = input.LA(1);

						if ((LA213_0==SkipSpace))
						{
							alt213=1;
						}


						} finally { DebugExitDecision(213); }
						switch ( alt213 )
						{
						case 1:
							DebugEnterAlt(1);
							// JavaScript.g3:462:38: SkipSpace
							{
							DebugLocation(462, 38);
							SkipSpace318=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_shiftExpression4324); if (state.failed) return retval;
							if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace318);


							}
							break;

						default:
							goto loop213;
						}
					}

					loop213:
						;

					} finally { DebugExitSubRule(213); }

					DebugLocation(462, 52);
					PushFollow(Follow._additiveExpression_in_shiftExpression4329);
					rhs=additiveExpression();
					PopFollow();
					if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_additiveExpression.Add(rhs.Tree);


					{
					// AST REWRITE
					// elements: op, shiftExpression, rhs
					// token labels: 
					// rule labels: op, rhs, retval
					// token list labels: 
					// rule list labels: 
					// wildcard labels: 
					if ( state.backtracking == 0 ) {
					retval.Tree = root_0;
					RewriteRuleSubtreeStream stream_op=new RewriteRuleSubtreeStream(adaptor,"rule op",op!=null?op.Tree:null);
					RewriteRuleSubtreeStream stream_rhs=new RewriteRuleSubtreeStream(adaptor,"rule rhs",rhs!=null?rhs.Tree:null);
					RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

					root_0 = (CommonTree)adaptor.Nil();
					// 462:72: -> ^( BINARY_EXPR $op $shiftExpression $rhs)
					{
						DebugLocation(462, 75);
						// JavaScript.g3:462:75: ^( BINARY_EXPR $op $shiftExpression $rhs)
						{
						CommonTree root_1 = (CommonTree)adaptor.Nil();
						DebugLocation(462, 77);
						root_1 = (CommonTree)adaptor.BecomeRoot((CommonTree)adaptor.Create(BINARY_EXPR, "BINARY_EXPR"), root_1);

						DebugLocation(462, 90);
						adaptor.AddChild(root_1, stream_op.NextTree());
						DebugLocation(462, 94);
						adaptor.AddChild(root_1, stream_retval.NextTree());
						DebugLocation(462, 111);
						adaptor.AddChild(root_1, stream_rhs.NextTree());

						adaptor.AddChild(root_0, root_1);
						}

					}

					retval.Tree = root_0;
					}
					}

					}
					break;

				default:
					goto loop214;
				}
			}

			loop214:
				;

			} finally { DebugExitSubRule(214); }


			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("shiftExpression", 76);
			LeaveRule("shiftExpression", 76);
			Leave_shiftExpression();
			if (state.backtracking > 0) { Memoize(input, 76, shiftExpression_StartIndex); }
		}
		DebugLocation(463, 4);
		} finally { DebugExitRule(GrammarFileName, "shiftExpression"); }
		return retval;

	}
	// $ANTLR end "shiftExpression"

	public class shiftOperator_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_shiftOperator();
	partial void Leave_shiftOperator();

	// $ANTLR start "shiftOperator"
	// JavaScript.g3:465:1: shiftOperator : ( SHL | SHR | USHR );
	[GrammarRule("shiftOperator")]
	private JavaScriptParser.shiftOperator_return shiftOperator()
	{
		Enter_shiftOperator();
		EnterRule("shiftOperator", 77);
		TraceIn("shiftOperator", 77);
		JavaScriptParser.shiftOperator_return retval = new JavaScriptParser.shiftOperator_return();
		retval.Start = (CommonToken)input.LT(1);
		int shiftOperator_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken set319=null;

		CommonTree set319_tree=null;

		try { DebugEnterRule(GrammarFileName, "shiftOperator");
		DebugLocation(465, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 77)) { return retval; }
			// JavaScript.g3:466:5: ( SHL | SHR | USHR )
			DebugEnterAlt(1);
			// JavaScript.g3:
			{
			root_0 = (CommonTree)adaptor.Nil();

			DebugLocation(466, 5);
			set319=(CommonToken)input.LT(1);
			if (input.LA(1)==SHL||input.LA(1)==SHR||input.LA(1)==USHR)
			{
				input.Consume();
				if ( state.backtracking == 0 ) adaptor.AddChild(root_0, (CommonTree)adaptor.Create(set319));
				state.errorRecovery=false;state.failed=false;
			}
			else
			{
				if (state.backtracking>0) {state.failed=true; return retval;}
				MismatchedSetException mse = new MismatchedSetException(null,input);
				DebugRecognitionException(mse);
				throw mse;
			}


			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("shiftOperator", 77);
			LeaveRule("shiftOperator", 77);
			Leave_shiftOperator();
			if (state.backtracking > 0) { Memoize(input, 77, shiftOperator_StartIndex); }
		}
		DebugLocation(467, 4);
		} finally { DebugExitRule(GrammarFileName, "shiftOperator"); }
		return retval;

	}
	// $ANTLR end "shiftOperator"

	public class additiveExpression_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_additiveExpression();
	partial void Leave_additiveExpression();

	// $ANTLR start "additiveExpression"
	// JavaScript.g3:469:1: additiveExpression : (lhs= multiplicativeExpression -> $lhs) ( ( SkipSpace )* op= additiveOperator ( SkipSpace )* rhs= multiplicativeExpression -> ^( BINARY_EXPR $op $additiveExpression $rhs) )* ;
	[GrammarRule("additiveExpression")]
	private JavaScriptParser.additiveExpression_return additiveExpression()
	{
		Enter_additiveExpression();
		EnterRule("additiveExpression", 78);
		TraceIn("additiveExpression", 78);
		JavaScriptParser.additiveExpression_return retval = new JavaScriptParser.additiveExpression_return();
		retval.Start = (CommonToken)input.LT(1);
		int additiveExpression_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken SkipSpace320=null;
		CommonToken SkipSpace321=null;
		JavaScriptParser.multiplicativeExpression_return lhs = default(JavaScriptParser.multiplicativeExpression_return);
		JavaScriptParser.additiveOperator_return op = default(JavaScriptParser.additiveOperator_return);
		JavaScriptParser.multiplicativeExpression_return rhs = default(JavaScriptParser.multiplicativeExpression_return);

		CommonTree SkipSpace320_tree=null;
		CommonTree SkipSpace321_tree=null;
		RewriteRuleITokenStream stream_SkipSpace=new RewriteRuleITokenStream(adaptor,"token SkipSpace");
		RewriteRuleSubtreeStream stream_multiplicativeExpression=new RewriteRuleSubtreeStream(adaptor,"rule multiplicativeExpression");
		RewriteRuleSubtreeStream stream_additiveOperator=new RewriteRuleSubtreeStream(adaptor,"rule additiveOperator");
		try { DebugEnterRule(GrammarFileName, "additiveExpression");
		DebugLocation(469, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 78)) { return retval; }
			// JavaScript.g3:470:5: ( (lhs= multiplicativeExpression -> $lhs) ( ( SkipSpace )* op= additiveOperator ( SkipSpace )* rhs= multiplicativeExpression -> ^( BINARY_EXPR $op $additiveExpression $rhs) )* )
			DebugEnterAlt(1);
			// JavaScript.g3:470:7: (lhs= multiplicativeExpression -> $lhs) ( ( SkipSpace )* op= additiveOperator ( SkipSpace )* rhs= multiplicativeExpression -> ^( BINARY_EXPR $op $additiveExpression $rhs) )*
			{
			DebugLocation(470, 7);
			// JavaScript.g3:470:7: (lhs= multiplicativeExpression -> $lhs)
			DebugEnterAlt(1);
			// JavaScript.g3:470:8: lhs= multiplicativeExpression
			{
			DebugLocation(470, 11);
			PushFollow(Follow._multiplicativeExpression_in_additiveExpression4392);
			lhs=multiplicativeExpression();
			PopFollow();
			if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_multiplicativeExpression.Add(lhs.Tree);


			{
			// AST REWRITE
			// elements: lhs
			// token labels: 
			// rule labels: lhs, retval
			// token list labels: 
			// rule list labels: 
			// wildcard labels: 
			if ( state.backtracking == 0 ) {
			retval.Tree = root_0;
			RewriteRuleSubtreeStream stream_lhs=new RewriteRuleSubtreeStream(adaptor,"rule lhs",lhs!=null?lhs.Tree:null);
			RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

			root_0 = (CommonTree)adaptor.Nil();
			// 470:37: -> $lhs
			{
				DebugLocation(470, 41);
				adaptor.AddChild(root_0, stream_lhs.NextTree());

			}

			retval.Tree = root_0;
			}
			}

			}

			DebugLocation(471, 9);
			// JavaScript.g3:471:9: ( ( SkipSpace )* op= additiveOperator ( SkipSpace )* rhs= multiplicativeExpression -> ^( BINARY_EXPR $op $additiveExpression $rhs) )*
			try { DebugEnterSubRule(217);
			while (true)
			{
				int alt217=2;
				try { DebugEnterDecision(217, decisionCanBacktrack[217]);
				try
				{
					alt217 = dfa217.Predict(input);
				}
				catch (NoViableAltException nvae)
				{
					DebugRecognitionException(nvae);
					throw;
				}
				} finally { DebugExitDecision(217); }
				switch ( alt217 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:471:10: ( SkipSpace )* op= additiveOperator ( SkipSpace )* rhs= multiplicativeExpression
					{
					DebugLocation(471, 10);
					// JavaScript.g3:471:10: ( SkipSpace )*
					try { DebugEnterSubRule(215);
					while (true)
					{
						int alt215=2;
						try { DebugEnterDecision(215, decisionCanBacktrack[215]);
						int LA215_0 = input.LA(1);

						if ((LA215_0==SkipSpace))
						{
							alt215=1;
						}


						} finally { DebugExitDecision(215); }
						switch ( alt215 )
						{
						case 1:
							DebugEnterAlt(1);
							// JavaScript.g3:471:10: SkipSpace
							{
							DebugLocation(471, 10);
							SkipSpace320=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_additiveExpression4409); if (state.failed) return retval;
							if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace320);


							}
							break;

						default:
							goto loop215;
						}
					}

					loop215:
						;

					} finally { DebugExitSubRule(215); }

					DebugLocation(471, 23);
					PushFollow(Follow._additiveOperator_in_additiveExpression4414);
					op=additiveOperator();
					PopFollow();
					if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_additiveOperator.Add(op.Tree);
					DebugLocation(471, 41);
					// JavaScript.g3:471:41: ( SkipSpace )*
					try { DebugEnterSubRule(216);
					while (true)
					{
						int alt216=2;
						try { DebugEnterDecision(216, decisionCanBacktrack[216]);
						int LA216_0 = input.LA(1);

						if ((LA216_0==SkipSpace))
						{
							alt216=1;
						}


						} finally { DebugExitDecision(216); }
						switch ( alt216 )
						{
						case 1:
							DebugEnterAlt(1);
							// JavaScript.g3:471:41: SkipSpace
							{
							DebugLocation(471, 41);
							SkipSpace321=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_additiveExpression4416); if (state.failed) return retval;
							if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace321);


							}
							break;

						default:
							goto loop216;
						}
					}

					loop216:
						;

					} finally { DebugExitSubRule(216); }

					DebugLocation(471, 55);
					PushFollow(Follow._multiplicativeExpression_in_additiveExpression4421);
					rhs=multiplicativeExpression();
					PopFollow();
					if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_multiplicativeExpression.Add(rhs.Tree);


					{
					// AST REWRITE
					// elements: op, additiveExpression, rhs
					// token labels: 
					// rule labels: op, rhs, retval
					// token list labels: 
					// rule list labels: 
					// wildcard labels: 
					if ( state.backtracking == 0 ) {
					retval.Tree = root_0;
					RewriteRuleSubtreeStream stream_op=new RewriteRuleSubtreeStream(adaptor,"rule op",op!=null?op.Tree:null);
					RewriteRuleSubtreeStream stream_rhs=new RewriteRuleSubtreeStream(adaptor,"rule rhs",rhs!=null?rhs.Tree:null);
					RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

					root_0 = (CommonTree)adaptor.Nil();
					// 471:81: -> ^( BINARY_EXPR $op $additiveExpression $rhs)
					{
						DebugLocation(471, 84);
						// JavaScript.g3:471:84: ^( BINARY_EXPR $op $additiveExpression $rhs)
						{
						CommonTree root_1 = (CommonTree)adaptor.Nil();
						DebugLocation(471, 86);
						root_1 = (CommonTree)adaptor.BecomeRoot((CommonTree)adaptor.Create(BINARY_EXPR, "BINARY_EXPR"), root_1);

						DebugLocation(471, 99);
						adaptor.AddChild(root_1, stream_op.NextTree());
						DebugLocation(471, 103);
						adaptor.AddChild(root_1, stream_retval.NextTree());
						DebugLocation(471, 123);
						adaptor.AddChild(root_1, stream_rhs.NextTree());

						adaptor.AddChild(root_0, root_1);
						}

					}

					retval.Tree = root_0;
					}
					}

					}
					break;

				default:
					goto loop217;
				}
			}

			loop217:
				;

			} finally { DebugExitSubRule(217); }


			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("additiveExpression", 78);
			LeaveRule("additiveExpression", 78);
			Leave_additiveExpression();
			if (state.backtracking > 0) { Memoize(input, 78, additiveExpression_StartIndex); }
		}
		DebugLocation(472, 4);
		} finally { DebugExitRule(GrammarFileName, "additiveExpression"); }
		return retval;

	}
	// $ANTLR end "additiveExpression"

	public class additiveOperator_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_additiveOperator();
	partial void Leave_additiveOperator();

	// $ANTLR start "additiveOperator"
	// JavaScript.g3:474:1: additiveOperator : ( PLUS | MINUS );
	[GrammarRule("additiveOperator")]
	private JavaScriptParser.additiveOperator_return additiveOperator()
	{
		Enter_additiveOperator();
		EnterRule("additiveOperator", 79);
		TraceIn("additiveOperator", 79);
		JavaScriptParser.additiveOperator_return retval = new JavaScriptParser.additiveOperator_return();
		retval.Start = (CommonToken)input.LT(1);
		int additiveOperator_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken set322=null;

		CommonTree set322_tree=null;

		try { DebugEnterRule(GrammarFileName, "additiveOperator");
		DebugLocation(474, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 79)) { return retval; }
			// JavaScript.g3:475:5: ( PLUS | MINUS )
			DebugEnterAlt(1);
			// JavaScript.g3:
			{
			root_0 = (CommonTree)adaptor.Nil();

			DebugLocation(475, 5);
			set322=(CommonToken)input.LT(1);
			if (input.LA(1)==MINUS||input.LA(1)==PLUS)
			{
				input.Consume();
				if ( state.backtracking == 0 ) adaptor.AddChild(root_0, (CommonTree)adaptor.Create(set322));
				state.errorRecovery=false;state.failed=false;
			}
			else
			{
				if (state.backtracking>0) {state.failed=true; return retval;}
				MismatchedSetException mse = new MismatchedSetException(null,input);
				DebugRecognitionException(mse);
				throw mse;
			}


			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("additiveOperator", 79);
			LeaveRule("additiveOperator", 79);
			Leave_additiveOperator();
			if (state.backtracking > 0) { Memoize(input, 79, additiveOperator_StartIndex); }
		}
		DebugLocation(476, 4);
		} finally { DebugExitRule(GrammarFileName, "additiveOperator"); }
		return retval;

	}
	// $ANTLR end "additiveOperator"

	public class multiplicativeExpression_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_multiplicativeExpression();
	partial void Leave_multiplicativeExpression();

	// $ANTLR start "multiplicativeExpression"
	// JavaScript.g3:478:1: multiplicativeExpression : (lhs= unaryExpression -> $lhs) ( ( SkipSpace )* op= multiplicativeOperator ( SkipSpace )* rhs= unaryExpression -> ^( BINARY_EXPR $op $multiplicativeExpression $rhs) )* ;
	[GrammarRule("multiplicativeExpression")]
	private JavaScriptParser.multiplicativeExpression_return multiplicativeExpression()
	{
		Enter_multiplicativeExpression();
		EnterRule("multiplicativeExpression", 80);
		TraceIn("multiplicativeExpression", 80);
		JavaScriptParser.multiplicativeExpression_return retval = new JavaScriptParser.multiplicativeExpression_return();
		retval.Start = (CommonToken)input.LT(1);
		int multiplicativeExpression_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken SkipSpace323=null;
		CommonToken SkipSpace324=null;
		JavaScriptParser.unaryExpression_return lhs = default(JavaScriptParser.unaryExpression_return);
		JavaScriptParser.multiplicativeOperator_return op = default(JavaScriptParser.multiplicativeOperator_return);
		JavaScriptParser.unaryExpression_return rhs = default(JavaScriptParser.unaryExpression_return);

		CommonTree SkipSpace323_tree=null;
		CommonTree SkipSpace324_tree=null;
		RewriteRuleITokenStream stream_SkipSpace=new RewriteRuleITokenStream(adaptor,"token SkipSpace");
		RewriteRuleSubtreeStream stream_unaryExpression=new RewriteRuleSubtreeStream(adaptor,"rule unaryExpression");
		RewriteRuleSubtreeStream stream_multiplicativeOperator=new RewriteRuleSubtreeStream(adaptor,"rule multiplicativeOperator");
		try { DebugEnterRule(GrammarFileName, "multiplicativeExpression");
		DebugLocation(478, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 80)) { return retval; }
			// JavaScript.g3:479:5: ( (lhs= unaryExpression -> $lhs) ( ( SkipSpace )* op= multiplicativeOperator ( SkipSpace )* rhs= unaryExpression -> ^( BINARY_EXPR $op $multiplicativeExpression $rhs) )* )
			DebugEnterAlt(1);
			// JavaScript.g3:479:7: (lhs= unaryExpression -> $lhs) ( ( SkipSpace )* op= multiplicativeOperator ( SkipSpace )* rhs= unaryExpression -> ^( BINARY_EXPR $op $multiplicativeExpression $rhs) )*
			{
			DebugLocation(479, 7);
			// JavaScript.g3:479:7: (lhs= unaryExpression -> $lhs)
			DebugEnterAlt(1);
			// JavaScript.g3:479:8: lhs= unaryExpression
			{
			DebugLocation(479, 11);
			PushFollow(Follow._unaryExpression_in_multiplicativeExpression4480);
			lhs=unaryExpression();
			PopFollow();
			if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_unaryExpression.Add(lhs.Tree);


			{
			// AST REWRITE
			// elements: lhs
			// token labels: 
			// rule labels: lhs, retval
			// token list labels: 
			// rule list labels: 
			// wildcard labels: 
			if ( state.backtracking == 0 ) {
			retval.Tree = root_0;
			RewriteRuleSubtreeStream stream_lhs=new RewriteRuleSubtreeStream(adaptor,"rule lhs",lhs!=null?lhs.Tree:null);
			RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

			root_0 = (CommonTree)adaptor.Nil();
			// 479:28: -> $lhs
			{
				DebugLocation(479, 32);
				adaptor.AddChild(root_0, stream_lhs.NextTree());

			}

			retval.Tree = root_0;
			}
			}

			}

			DebugLocation(480, 9);
			// JavaScript.g3:480:9: ( ( SkipSpace )* op= multiplicativeOperator ( SkipSpace )* rhs= unaryExpression -> ^( BINARY_EXPR $op $multiplicativeExpression $rhs) )*
			try { DebugEnterSubRule(220);
			while (true)
			{
				int alt220=2;
				try { DebugEnterDecision(220, decisionCanBacktrack[220]);
				try
				{
					alt220 = dfa220.Predict(input);
				}
				catch (NoViableAltException nvae)
				{
					DebugRecognitionException(nvae);
					throw;
				}
				} finally { DebugExitDecision(220); }
				switch ( alt220 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:480:10: ( SkipSpace )* op= multiplicativeOperator ( SkipSpace )* rhs= unaryExpression
					{
					DebugLocation(480, 10);
					// JavaScript.g3:480:10: ( SkipSpace )*
					try { DebugEnterSubRule(218);
					while (true)
					{
						int alt218=2;
						try { DebugEnterDecision(218, decisionCanBacktrack[218]);
						int LA218_0 = input.LA(1);

						if ((LA218_0==SkipSpace))
						{
							alt218=1;
						}


						} finally { DebugExitDecision(218); }
						switch ( alt218 )
						{
						case 1:
							DebugEnterAlt(1);
							// JavaScript.g3:480:10: SkipSpace
							{
							DebugLocation(480, 10);
							SkipSpace323=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_multiplicativeExpression4497); if (state.failed) return retval;
							if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace323);


							}
							break;

						default:
							goto loop218;
						}
					}

					loop218:
						;

					} finally { DebugExitSubRule(218); }

					DebugLocation(480, 23);
					PushFollow(Follow._multiplicativeOperator_in_multiplicativeExpression4502);
					op=multiplicativeOperator();
					PopFollow();
					if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_multiplicativeOperator.Add(op.Tree);
					DebugLocation(480, 47);
					// JavaScript.g3:480:47: ( SkipSpace )*
					try { DebugEnterSubRule(219);
					while (true)
					{
						int alt219=2;
						try { DebugEnterDecision(219, decisionCanBacktrack[219]);
						int LA219_0 = input.LA(1);

						if ((LA219_0==SkipSpace))
						{
							alt219=1;
						}


						} finally { DebugExitDecision(219); }
						switch ( alt219 )
						{
						case 1:
							DebugEnterAlt(1);
							// JavaScript.g3:480:47: SkipSpace
							{
							DebugLocation(480, 47);
							SkipSpace324=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_multiplicativeExpression4504); if (state.failed) return retval;
							if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace324);


							}
							break;

						default:
							goto loop219;
						}
					}

					loop219:
						;

					} finally { DebugExitSubRule(219); }

					DebugLocation(480, 61);
					PushFollow(Follow._unaryExpression_in_multiplicativeExpression4509);
					rhs=unaryExpression();
					PopFollow();
					if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_unaryExpression.Add(rhs.Tree);


					{
					// AST REWRITE
					// elements: op, multiplicativeExpression, rhs
					// token labels: 
					// rule labels: op, rhs, retval
					// token list labels: 
					// rule list labels: 
					// wildcard labels: 
					if ( state.backtracking == 0 ) {
					retval.Tree = root_0;
					RewriteRuleSubtreeStream stream_op=new RewriteRuleSubtreeStream(adaptor,"rule op",op!=null?op.Tree:null);
					RewriteRuleSubtreeStream stream_rhs=new RewriteRuleSubtreeStream(adaptor,"rule rhs",rhs!=null?rhs.Tree:null);
					RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

					root_0 = (CommonTree)adaptor.Nil();
					// 480:78: -> ^( BINARY_EXPR $op $multiplicativeExpression $rhs)
					{
						DebugLocation(480, 81);
						// JavaScript.g3:480:81: ^( BINARY_EXPR $op $multiplicativeExpression $rhs)
						{
						CommonTree root_1 = (CommonTree)adaptor.Nil();
						DebugLocation(480, 83);
						root_1 = (CommonTree)adaptor.BecomeRoot((CommonTree)adaptor.Create(BINARY_EXPR, "BINARY_EXPR"), root_1);

						DebugLocation(480, 96);
						adaptor.AddChild(root_1, stream_op.NextTree());
						DebugLocation(480, 100);
						adaptor.AddChild(root_1, stream_retval.NextTree());
						DebugLocation(480, 126);
						adaptor.AddChild(root_1, stream_rhs.NextTree());

						adaptor.AddChild(root_0, root_1);
						}

					}

					retval.Tree = root_0;
					}
					}

					}
					break;

				default:
					goto loop220;
				}
			}

			loop220:
				;

			} finally { DebugExitSubRule(220); }


			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("multiplicativeExpression", 80);
			LeaveRule("multiplicativeExpression", 80);
			Leave_multiplicativeExpression();
			if (state.backtracking > 0) { Memoize(input, 80, multiplicativeExpression_StartIndex); }
		}
		DebugLocation(481, 4);
		} finally { DebugExitRule(GrammarFileName, "multiplicativeExpression"); }
		return retval;

	}
	// $ANTLR end "multiplicativeExpression"

	public class multiplicativeOperator_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_multiplicativeOperator();
	partial void Leave_multiplicativeOperator();

	// $ANTLR start "multiplicativeOperator"
	// JavaScript.g3:483:1: multiplicativeOperator : ( MUL | DIV | MOD );
	[GrammarRule("multiplicativeOperator")]
	private JavaScriptParser.multiplicativeOperator_return multiplicativeOperator()
	{
		Enter_multiplicativeOperator();
		EnterRule("multiplicativeOperator", 81);
		TraceIn("multiplicativeOperator", 81);
		JavaScriptParser.multiplicativeOperator_return retval = new JavaScriptParser.multiplicativeOperator_return();
		retval.Start = (CommonToken)input.LT(1);
		int multiplicativeOperator_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken set325=null;

		CommonTree set325_tree=null;

		try { DebugEnterRule(GrammarFileName, "multiplicativeOperator");
		DebugLocation(483, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 81)) { return retval; }
			// JavaScript.g3:484:5: ( MUL | DIV | MOD )
			DebugEnterAlt(1);
			// JavaScript.g3:
			{
			root_0 = (CommonTree)adaptor.Nil();

			DebugLocation(484, 5);
			set325=(CommonToken)input.LT(1);
			if (input.LA(1)==DIV||input.LA(1)==MOD||input.LA(1)==MUL)
			{
				input.Consume();
				if ( state.backtracking == 0 ) adaptor.AddChild(root_0, (CommonTree)adaptor.Create(set325));
				state.errorRecovery=false;state.failed=false;
			}
			else
			{
				if (state.backtracking>0) {state.failed=true; return retval;}
				MismatchedSetException mse = new MismatchedSetException(null,input);
				DebugRecognitionException(mse);
				throw mse;
			}


			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("multiplicativeOperator", 81);
			LeaveRule("multiplicativeOperator", 81);
			Leave_multiplicativeOperator();
			if (state.backtracking > 0) { Memoize(input, 81, multiplicativeOperator_StartIndex); }
		}
		DebugLocation(485, 4);
		} finally { DebugExitRule(GrammarFileName, "multiplicativeOperator"); }
		return retval;

	}
	// $ANTLR end "multiplicativeOperator"

	public class unaryExpression_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_unaryExpression();
	partial void Leave_unaryExpression();

	// $ANTLR start "unaryExpression"
	// JavaScript.g3:487:1: unaryExpression : ( postfixExpression |op= prefixOperator ( SkipSpace )* unaryExpression -> ^( PREFIX $op unaryExpression ) );
	[GrammarRule("unaryExpression")]
	private JavaScriptParser.unaryExpression_return unaryExpression()
	{
		Enter_unaryExpression();
		EnterRule("unaryExpression", 82);
		TraceIn("unaryExpression", 82);
		JavaScriptParser.unaryExpression_return retval = new JavaScriptParser.unaryExpression_return();
		retval.Start = (CommonToken)input.LT(1);
		int unaryExpression_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken SkipSpace327=null;
		JavaScriptParser.prefixOperator_return op = default(JavaScriptParser.prefixOperator_return);
		JavaScriptParser.postfixExpression_return postfixExpression326 = default(JavaScriptParser.postfixExpression_return);
		JavaScriptParser.unaryExpression_return unaryExpression328 = default(JavaScriptParser.unaryExpression_return);

		CommonTree SkipSpace327_tree=null;
		RewriteRuleITokenStream stream_SkipSpace=new RewriteRuleITokenStream(adaptor,"token SkipSpace");
		RewriteRuleSubtreeStream stream_prefixOperator=new RewriteRuleSubtreeStream(adaptor,"rule prefixOperator");
		RewriteRuleSubtreeStream stream_unaryExpression=new RewriteRuleSubtreeStream(adaptor,"rule unaryExpression");
		try { DebugEnterRule(GrammarFileName, "unaryExpression");
		DebugLocation(487, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 82)) { return retval; }
			// JavaScript.g3:488:5: ( postfixExpression |op= prefixOperator ( SkipSpace )* unaryExpression -> ^( PREFIX $op unaryExpression ) )
			int alt222=2;
			try { DebugEnterDecision(222, decisionCanBacktrack[222]);
			int LA222_0 = input.LA(1);

			if ((LA222_0==BoolLiteral||LA222_0==FALSE||LA222_0==IMPORT_START||LA222_0==Identifier||LA222_0==NEW||LA222_0==NULL||LA222_0==NumericLiteral||LA222_0==RegularExpressionLiteral||(LA222_0>=StringLiteral && LA222_0<=THIS)||LA222_0==136||LA222_0==141||LA222_0==148||LA222_0==153))
			{
				alt222=1;
			}
			else if ((LA222_0==BIT_NOT||LA222_0==DELETE||LA222_0==DOUBLE_NOT||LA222_0==MINUS||LA222_0==MINUS_INC||LA222_0==NOT||LA222_0==PLUS||LA222_0==PLUS_INC||LA222_0==TYPE_OF||LA222_0==VOID))
			{
				alt222=2;
			}
			else
			{
				if (state.backtracking>0) {state.failed=true; return retval;}
				NoViableAltException nvae = new NoViableAltException("", 222, 0, input);

				DebugRecognitionException(nvae);
				throw nvae;
			}
			} finally { DebugExitDecision(222); }
			switch (alt222)
			{
			case 1:
				DebugEnterAlt(1);
				// JavaScript.g3:488:7: postfixExpression
				{
				root_0 = (CommonTree)adaptor.Nil();

				DebugLocation(488, 7);
				PushFollow(Follow._postfixExpression_in_unaryExpression4569);
				postfixExpression326=postfixExpression();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) adaptor.AddChild(root_0, postfixExpression326.Tree);

				}
				break;
			case 2:
				DebugEnterAlt(2);
				// JavaScript.g3:489:7: op= prefixOperator ( SkipSpace )* unaryExpression
				{
				DebugLocation(489, 9);
				PushFollow(Follow._prefixOperator_in_unaryExpression4579);
				op=prefixOperator();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_prefixOperator.Add(op.Tree);
				DebugLocation(489, 25);
				// JavaScript.g3:489:25: ( SkipSpace )*
				try { DebugEnterSubRule(221);
				while (true)
				{
					int alt221=2;
					try { DebugEnterDecision(221, decisionCanBacktrack[221]);
					int LA221_0 = input.LA(1);

					if ((LA221_0==SkipSpace))
					{
						alt221=1;
					}


					} finally { DebugExitDecision(221); }
					switch ( alt221 )
					{
					case 1:
						DebugEnterAlt(1);
						// JavaScript.g3:489:25: SkipSpace
						{
						DebugLocation(489, 25);
						SkipSpace327=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_unaryExpression4581); if (state.failed) return retval;
						if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace327);


						}
						break;

					default:
						goto loop221;
					}
				}

				loop221:
					;

				} finally { DebugExitSubRule(221); }

				DebugLocation(489, 36);
				PushFollow(Follow._unaryExpression_in_unaryExpression4584);
				unaryExpression328=unaryExpression();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_unaryExpression.Add(unaryExpression328.Tree);


				{
				// AST REWRITE
				// elements: op, unaryExpression
				// token labels: 
				// rule labels: op, retval
				// token list labels: 
				// rule list labels: 
				// wildcard labels: 
				if ( state.backtracking == 0 ) {
				retval.Tree = root_0;
				RewriteRuleSubtreeStream stream_op=new RewriteRuleSubtreeStream(adaptor,"rule op",op!=null?op.Tree:null);
				RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

				root_0 = (CommonTree)adaptor.Nil();
				// 490:9: -> ^( PREFIX $op unaryExpression )
				{
					DebugLocation(490, 12);
					// JavaScript.g3:490:12: ^( PREFIX $op unaryExpression )
					{
					CommonTree root_1 = (CommonTree)adaptor.Nil();
					DebugLocation(490, 14);
					root_1 = (CommonTree)adaptor.BecomeRoot((CommonTree)adaptor.Create(PREFIX, "PREFIX"), root_1);

					DebugLocation(490, 22);
					adaptor.AddChild(root_1, stream_op.NextTree());
					DebugLocation(490, 25);
					adaptor.AddChild(root_1, stream_unaryExpression.NextTree());

					adaptor.AddChild(root_0, root_1);
					}

				}

				retval.Tree = root_0;
				}
				}

				}
				break;

			}
			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("unaryExpression", 82);
			LeaveRule("unaryExpression", 82);
			Leave_unaryExpression();
			if (state.backtracking > 0) { Memoize(input, 82, unaryExpression_StartIndex); }
		}
		DebugLocation(491, 4);
		} finally { DebugExitRule(GrammarFileName, "unaryExpression"); }
		return retval;

	}
	// $ANTLR end "unaryExpression"

	public class prefixOperator_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_prefixOperator();
	partial void Leave_prefixOperator();

	// $ANTLR start "prefixOperator"
	// JavaScript.g3:493:1: prefixOperator : ( DELETE | VOID | TYPE_OF | PLUS_INC | MINUS_INC | PLUS | MINUS | BIT_NOT | NOT | DOUBLE_NOT );
	[GrammarRule("prefixOperator")]
	private JavaScriptParser.prefixOperator_return prefixOperator()
	{
		Enter_prefixOperator();
		EnterRule("prefixOperator", 83);
		TraceIn("prefixOperator", 83);
		JavaScriptParser.prefixOperator_return retval = new JavaScriptParser.prefixOperator_return();
		retval.Start = (CommonToken)input.LT(1);
		int prefixOperator_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken set329=null;

		CommonTree set329_tree=null;

		try { DebugEnterRule(GrammarFileName, "prefixOperator");
		DebugLocation(493, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 83)) { return retval; }
			// JavaScript.g3:494:5: ( DELETE | VOID | TYPE_OF | PLUS_INC | MINUS_INC | PLUS | MINUS | BIT_NOT | NOT | DOUBLE_NOT )
			DebugEnterAlt(1);
			// JavaScript.g3:
			{
			root_0 = (CommonTree)adaptor.Nil();

			DebugLocation(494, 5);
			set329=(CommonToken)input.LT(1);
			if (input.LA(1)==BIT_NOT||input.LA(1)==DELETE||input.LA(1)==DOUBLE_NOT||input.LA(1)==MINUS||input.LA(1)==MINUS_INC||input.LA(1)==NOT||input.LA(1)==PLUS||input.LA(1)==PLUS_INC||input.LA(1)==TYPE_OF||input.LA(1)==VOID)
			{
				input.Consume();
				if ( state.backtracking == 0 ) adaptor.AddChild(root_0, (CommonTree)adaptor.Create(set329));
				state.errorRecovery=false;state.failed=false;
			}
			else
			{
				if (state.backtracking>0) {state.failed=true; return retval;}
				MismatchedSetException mse = new MismatchedSetException(null,input);
				DebugRecognitionException(mse);
				throw mse;
			}


			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("prefixOperator", 83);
			LeaveRule("prefixOperator", 83);
			Leave_prefixOperator();
			if (state.backtracking > 0) { Memoize(input, 83, prefixOperator_StartIndex); }
		}
		DebugLocation(495, 4);
		} finally { DebugExitRule(GrammarFileName, "prefixOperator"); }
		return retval;

	}
	// $ANTLR end "prefixOperator"

	public class postfixExpression_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_postfixExpression();
	partial void Leave_postfixExpression();

	// $ANTLR start "postfixExpression"
	// JavaScript.g3:497:1: postfixExpression : ( leftHandSideExpression (op1= PLUS_INC |op2= MINUS_INC ) -> ^( POSTFIX ( $op1)? ( $op2)? leftHandSideExpression ) | leftHandSideExpression );
	[GrammarRule("postfixExpression")]
	private JavaScriptParser.postfixExpression_return postfixExpression()
	{
		Enter_postfixExpression();
		EnterRule("postfixExpression", 84);
		TraceIn("postfixExpression", 84);
		JavaScriptParser.postfixExpression_return retval = new JavaScriptParser.postfixExpression_return();
		retval.Start = (CommonToken)input.LT(1);
		int postfixExpression_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken op1=null;
		CommonToken op2=null;
		JavaScriptParser.leftHandSideExpression_return leftHandSideExpression330 = default(JavaScriptParser.leftHandSideExpression_return);
		JavaScriptParser.leftHandSideExpression_return leftHandSideExpression331 = default(JavaScriptParser.leftHandSideExpression_return);

		CommonTree op1_tree=null;
		CommonTree op2_tree=null;
		RewriteRuleITokenStream stream_PLUS_INC=new RewriteRuleITokenStream(adaptor,"token PLUS_INC");
		RewriteRuleITokenStream stream_MINUS_INC=new RewriteRuleITokenStream(adaptor,"token MINUS_INC");
		RewriteRuleSubtreeStream stream_leftHandSideExpression=new RewriteRuleSubtreeStream(adaptor,"rule leftHandSideExpression");
		try { DebugEnterRule(GrammarFileName, "postfixExpression");
		DebugLocation(497, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 84)) { return retval; }
			// JavaScript.g3:498:5: ( leftHandSideExpression (op1= PLUS_INC |op2= MINUS_INC ) -> ^( POSTFIX ( $op1)? ( $op2)? leftHandSideExpression ) | leftHandSideExpression )
			int alt224=2;
			try { DebugEnterDecision(224, decisionCanBacktrack[224]);
			try
			{
				alt224 = dfa224.Predict(input);
			}
			catch (NoViableAltException nvae)
			{
				DebugRecognitionException(nvae);
				throw;
			}
			} finally { DebugExitDecision(224); }
			switch (alt224)
			{
			case 1:
				DebugEnterAlt(1);
				// JavaScript.g3:498:7: leftHandSideExpression (op1= PLUS_INC |op2= MINUS_INC )
				{
				DebugLocation(498, 7);
				PushFollow(Follow._leftHandSideExpression_in_postfixExpression4673);
				leftHandSideExpression330=leftHandSideExpression();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_leftHandSideExpression.Add(leftHandSideExpression330.Tree);
				DebugLocation(498, 30);
				// JavaScript.g3:498:30: (op1= PLUS_INC |op2= MINUS_INC )
				int alt223=2;
				try { DebugEnterSubRule(223);
				try { DebugEnterDecision(223, decisionCanBacktrack[223]);
				int LA223_0 = input.LA(1);

				if ((LA223_0==PLUS_INC))
				{
					alt223=1;
				}
				else if ((LA223_0==MINUS_INC))
				{
					alt223=2;
				}
				else
				{
					if (state.backtracking>0) {state.failed=true; return retval;}
					NoViableAltException nvae = new NoViableAltException("", 223, 0, input);

					DebugRecognitionException(nvae);
					throw nvae;
				}
				} finally { DebugExitDecision(223); }
				switch (alt223)
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:498:31: op1= PLUS_INC
					{
					DebugLocation(498, 34);
					op1=(CommonToken)Match(input,PLUS_INC,Follow._PLUS_INC_in_postfixExpression4678); if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_PLUS_INC.Add(op1);


					}
					break;
				case 2:
					DebugEnterAlt(2);
					// JavaScript.g3:498:46: op2= MINUS_INC
					{
					DebugLocation(498, 49);
					op2=(CommonToken)Match(input,MINUS_INC,Follow._MINUS_INC_in_postfixExpression4684); if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_MINUS_INC.Add(op2);


					}
					break;

				}
				} finally { DebugExitSubRule(223); }



				{
				// AST REWRITE
				// elements: op1, op2, leftHandSideExpression
				// token labels: op1, op2
				// rule labels: retval
				// token list labels: 
				// rule list labels: 
				// wildcard labels: 
				if ( state.backtracking == 0 ) {
				retval.Tree = root_0;
				RewriteRuleITokenStream stream_op1=new RewriteRuleITokenStream(adaptor,"token op1",op1);
				RewriteRuleITokenStream stream_op2=new RewriteRuleITokenStream(adaptor,"token op2",op2);
				RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

				root_0 = (CommonTree)adaptor.Nil();
				// 499:9: -> ^( POSTFIX ( $op1)? ( $op2)? leftHandSideExpression )
				{
					DebugLocation(499, 12);
					// JavaScript.g3:499:12: ^( POSTFIX ( $op1)? ( $op2)? leftHandSideExpression )
					{
					CommonTree root_1 = (CommonTree)adaptor.Nil();
					DebugLocation(499, 14);
					root_1 = (CommonTree)adaptor.BecomeRoot((CommonTree)adaptor.Create(POSTFIX, "POSTFIX"), root_1);

					DebugLocation(499, 23);
					// JavaScript.g3:499:23: ( $op1)?
					if ( stream_op1.HasNext )
					{
						DebugLocation(499, 23);
						adaptor.AddChild(root_1, stream_op1.NextNode());

					}
					stream_op1.Reset();
					DebugLocation(499, 29);
					// JavaScript.g3:499:29: ( $op2)?
					if ( stream_op2.HasNext )
					{
						DebugLocation(499, 29);
						adaptor.AddChild(root_1, stream_op2.NextNode());

					}
					stream_op2.Reset();
					DebugLocation(499, 34);
					adaptor.AddChild(root_1, stream_leftHandSideExpression.NextTree());

					adaptor.AddChild(root_0, root_1);
					}

				}

				retval.Tree = root_0;
				}
				}

				}
				break;
			case 2:
				DebugEnterAlt(2);
				// JavaScript.g3:500:7: leftHandSideExpression
				{
				root_0 = (CommonTree)adaptor.Nil();

				DebugLocation(500, 7);
				PushFollow(Follow._leftHandSideExpression_in_postfixExpression4717);
				leftHandSideExpression331=leftHandSideExpression();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) adaptor.AddChild(root_0, leftHandSideExpression331.Tree);

				}
				break;

			}
			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("postfixExpression", 84);
			LeaveRule("postfixExpression", 84);
			Leave_postfixExpression();
			if (state.backtracking > 0) { Memoize(input, 84, postfixExpression_StartIndex); }
		}
		DebugLocation(501, 4);
		} finally { DebugExitRule(GrammarFileName, "postfixExpression"); }
		return retval;

	}
	// $ANTLR end "postfixExpression"

	public class primaryExpression_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_primaryExpression();
	partial void Leave_primaryExpression();

	// $ANTLR start "primaryExpression"
	// JavaScript.g3:503:1: primaryExpression : ( THIS | Identifier | importedNotation | literal | arrayLiteral | objectLiteral | '(' ( SkipSpace )* expression ( SkipSpace )* ')' -> expression );
	[GrammarRule("primaryExpression")]
	private JavaScriptParser.primaryExpression_return primaryExpression()
	{
		Enter_primaryExpression();
		EnterRule("primaryExpression", 85);
		TraceIn("primaryExpression", 85);
		JavaScriptParser.primaryExpression_return retval = new JavaScriptParser.primaryExpression_return();
		retval.Start = (CommonToken)input.LT(1);
		int primaryExpression_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken THIS332=null;
		CommonToken Identifier333=null;
		CommonToken char_literal338=null;
		CommonToken SkipSpace339=null;
		CommonToken SkipSpace341=null;
		CommonToken char_literal342=null;
		JavaScriptParser.importedNotation_return importedNotation334 = default(JavaScriptParser.importedNotation_return);
		JavaScriptParser.literal_return literal335 = default(JavaScriptParser.literal_return);
		JavaScriptParser.arrayLiteral_return arrayLiteral336 = default(JavaScriptParser.arrayLiteral_return);
		JavaScriptParser.objectLiteral_return objectLiteral337 = default(JavaScriptParser.objectLiteral_return);
		JavaScriptParser.expression_return expression340 = default(JavaScriptParser.expression_return);

		CommonTree THIS332_tree=null;
		CommonTree Identifier333_tree=null;
		CommonTree char_literal338_tree=null;
		CommonTree SkipSpace339_tree=null;
		CommonTree SkipSpace341_tree=null;
		CommonTree char_literal342_tree=null;
		RewriteRuleITokenStream stream_136=new RewriteRuleITokenStream(adaptor,"token 136");
		RewriteRuleITokenStream stream_SkipSpace=new RewriteRuleITokenStream(adaptor,"token SkipSpace");
		RewriteRuleITokenStream stream_137=new RewriteRuleITokenStream(adaptor,"token 137");
		RewriteRuleSubtreeStream stream_expression=new RewriteRuleSubtreeStream(adaptor,"rule expression");
		try { DebugEnterRule(GrammarFileName, "primaryExpression");
		DebugLocation(503, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 85)) { return retval; }
			// JavaScript.g3:504:5: ( THIS | Identifier | importedNotation | literal | arrayLiteral | objectLiteral | '(' ( SkipSpace )* expression ( SkipSpace )* ')' -> expression )
			int alt227=7;
			try { DebugEnterDecision(227, decisionCanBacktrack[227]);
			switch (input.LA(1))
			{
			case THIS:
				{
				alt227=1;
				}
				break;
			case Identifier:
				{
				alt227=2;
				}
				break;
			case IMPORT_START:
				{
				alt227=3;
				}
				break;
			case BoolLiteral:
			case FALSE:
			case NULL:
			case NumericLiteral:
			case RegularExpressionLiteral:
			case StringLiteral:
				{
				alt227=4;
				}
				break;
			case 141:
				{
				alt227=5;
				}
				break;
			case 153:
				{
				alt227=6;
				}
				break;
			case 136:
				{
				alt227=7;
				}
				break;
			default:
				{
					if (state.backtracking>0) {state.failed=true; return retval;}
					NoViableAltException nvae = new NoViableAltException("", 227, 0, input);

					DebugRecognitionException(nvae);
					throw nvae;
				}
			}

			} finally { DebugExitDecision(227); }
			switch (alt227)
			{
			case 1:
				DebugEnterAlt(1);
				// JavaScript.g3:504:7: THIS
				{
				root_0 = (CommonTree)adaptor.Nil();

				DebugLocation(504, 7);
				THIS332=(CommonToken)Match(input,THIS,Follow._THIS_in_primaryExpression4734); if (state.failed) return retval;
				if ( state.backtracking==0 ) {
				THIS332_tree = (CommonTree)adaptor.Create(THIS332);
				adaptor.AddChild(root_0, THIS332_tree);
				}

				}
				break;
			case 2:
				DebugEnterAlt(2);
				// JavaScript.g3:505:7: Identifier
				{
				root_0 = (CommonTree)adaptor.Nil();

				DebugLocation(505, 7);
				Identifier333=(CommonToken)Match(input,Identifier,Follow._Identifier_in_primaryExpression4742); if (state.failed) return retval;
				if ( state.backtracking==0 ) {
				Identifier333_tree = (CommonTree)adaptor.Create(Identifier333);
				adaptor.AddChild(root_0, Identifier333_tree);
				}

				}
				break;
			case 3:
				DebugEnterAlt(3);
				// JavaScript.g3:506:7: importedNotation
				{
				root_0 = (CommonTree)adaptor.Nil();

				DebugLocation(506, 7);
				PushFollow(Follow._importedNotation_in_primaryExpression4750);
				importedNotation334=importedNotation();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) adaptor.AddChild(root_0, importedNotation334.Tree);

				}
				break;
			case 4:
				DebugEnterAlt(4);
				// JavaScript.g3:507:7: literal
				{
				root_0 = (CommonTree)adaptor.Nil();

				DebugLocation(507, 7);
				PushFollow(Follow._literal_in_primaryExpression4758);
				literal335=literal();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) adaptor.AddChild(root_0, literal335.Tree);

				}
				break;
			case 5:
				DebugEnterAlt(5);
				// JavaScript.g3:508:7: arrayLiteral
				{
				root_0 = (CommonTree)adaptor.Nil();

				DebugLocation(508, 7);
				PushFollow(Follow._arrayLiteral_in_primaryExpression4766);
				arrayLiteral336=arrayLiteral();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) adaptor.AddChild(root_0, arrayLiteral336.Tree);

				}
				break;
			case 6:
				DebugEnterAlt(6);
				// JavaScript.g3:509:7: objectLiteral
				{
				root_0 = (CommonTree)adaptor.Nil();

				DebugLocation(509, 7);
				PushFollow(Follow._objectLiteral_in_primaryExpression4774);
				objectLiteral337=objectLiteral();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) adaptor.AddChild(root_0, objectLiteral337.Tree);

				}
				break;
			case 7:
				DebugEnterAlt(7);
				// JavaScript.g3:510:7: '(' ( SkipSpace )* expression ( SkipSpace )* ')'
				{
				DebugLocation(510, 7);
				char_literal338=(CommonToken)Match(input,136,Follow._136_in_primaryExpression4782); if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_136.Add(char_literal338);

				DebugLocation(510, 11);
				// JavaScript.g3:510:11: ( SkipSpace )*
				try { DebugEnterSubRule(225);
				while (true)
				{
					int alt225=2;
					try { DebugEnterDecision(225, decisionCanBacktrack[225]);
					int LA225_0 = input.LA(1);

					if ((LA225_0==SkipSpace))
					{
						alt225=1;
					}


					} finally { DebugExitDecision(225); }
					switch ( alt225 )
					{
					case 1:
						DebugEnterAlt(1);
						// JavaScript.g3:510:11: SkipSpace
						{
						DebugLocation(510, 11);
						SkipSpace339=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_primaryExpression4784); if (state.failed) return retval;
						if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace339);


						}
						break;

					default:
						goto loop225;
					}
				}

				loop225:
					;

				} finally { DebugExitSubRule(225); }

				DebugLocation(510, 22);
				PushFollow(Follow._expression_in_primaryExpression4787);
				expression340=expression();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_expression.Add(expression340.Tree);
				DebugLocation(510, 33);
				// JavaScript.g3:510:33: ( SkipSpace )*
				try { DebugEnterSubRule(226);
				while (true)
				{
					int alt226=2;
					try { DebugEnterDecision(226, decisionCanBacktrack[226]);
					int LA226_0 = input.LA(1);

					if ((LA226_0==SkipSpace))
					{
						alt226=1;
					}


					} finally { DebugExitDecision(226); }
					switch ( alt226 )
					{
					case 1:
						DebugEnterAlt(1);
						// JavaScript.g3:510:33: SkipSpace
						{
						DebugLocation(510, 33);
						SkipSpace341=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_primaryExpression4789); if (state.failed) return retval;
						if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace341);


						}
						break;

					default:
						goto loop226;
					}
				}

				loop226:
					;

				} finally { DebugExitSubRule(226); }

				DebugLocation(510, 44);
				char_literal342=(CommonToken)Match(input,137,Follow._137_in_primaryExpression4792); if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_137.Add(char_literal342);



				{
				// AST REWRITE
				// elements: expression
				// token labels: 
				// rule labels: retval
				// token list labels: 
				// rule list labels: 
				// wildcard labels: 
				if ( state.backtracking == 0 ) {
				retval.Tree = root_0;
				RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

				root_0 = (CommonTree)adaptor.Nil();
				// 511:9: -> expression
				{
					DebugLocation(511, 12);
					adaptor.AddChild(root_0, stream_expression.NextTree());

				}

				retval.Tree = root_0;
				}
				}

				}
				break;

			}
			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("primaryExpression", 85);
			LeaveRule("primaryExpression", 85);
			Leave_primaryExpression();
			if (state.backtracking > 0) { Memoize(input, 85, primaryExpression_StartIndex); }
		}
		DebugLocation(512, 4);
		} finally { DebugExitRule(GrammarFileName, "primaryExpression"); }
		return retval;

	}
	// $ANTLR end "primaryExpression"

	public class arrayLiteral_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_arrayLiteral();
	partial void Leave_arrayLiteral();

	// $ANTLR start "arrayLiteral"
	// JavaScript.g3:515:1: arrayLiteral : '[' ( SkipSpace )* ( assignmentExpression )? ( ( SkipSpace )* ',' ( ( SkipSpace )* assignmentExpression )? )* ( SkipSpace )* ']' -> ^( INLINE_ARRAY_INIT ( assignmentExpression )* ) ;
	[GrammarRule("arrayLiteral")]
	private JavaScriptParser.arrayLiteral_return arrayLiteral()
	{
		Enter_arrayLiteral();
		EnterRule("arrayLiteral", 86);
		TraceIn("arrayLiteral", 86);
		JavaScriptParser.arrayLiteral_return retval = new JavaScriptParser.arrayLiteral_return();
		retval.Start = (CommonToken)input.LT(1);
		int arrayLiteral_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken char_literal343=null;
		CommonToken SkipSpace344=null;
		CommonToken SkipSpace346=null;
		CommonToken char_literal347=null;
		CommonToken SkipSpace348=null;
		CommonToken SkipSpace350=null;
		CommonToken char_literal351=null;
		JavaScriptParser.assignmentExpression_return assignmentExpression345 = default(JavaScriptParser.assignmentExpression_return);
		JavaScriptParser.assignmentExpression_return assignmentExpression349 = default(JavaScriptParser.assignmentExpression_return);

		CommonTree char_literal343_tree=null;
		CommonTree SkipSpace344_tree=null;
		CommonTree SkipSpace346_tree=null;
		CommonTree char_literal347_tree=null;
		CommonTree SkipSpace348_tree=null;
		CommonTree SkipSpace350_tree=null;
		CommonTree char_literal351_tree=null;
		RewriteRuleITokenStream stream_141=new RewriteRuleITokenStream(adaptor,"token 141");
		RewriteRuleITokenStream stream_SkipSpace=new RewriteRuleITokenStream(adaptor,"token SkipSpace");
		RewriteRuleITokenStream stream_COMMA=new RewriteRuleITokenStream(adaptor,"token COMMA");
		RewriteRuleITokenStream stream_142=new RewriteRuleITokenStream(adaptor,"token 142");
		RewriteRuleSubtreeStream stream_assignmentExpression=new RewriteRuleSubtreeStream(adaptor,"rule assignmentExpression");
		try { DebugEnterRule(GrammarFileName, "arrayLiteral");
		DebugLocation(515, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 86)) { return retval; }
			// JavaScript.g3:516:5: ( '[' ( SkipSpace )* ( assignmentExpression )? ( ( SkipSpace )* ',' ( ( SkipSpace )* assignmentExpression )? )* ( SkipSpace )* ']' -> ^( INLINE_ARRAY_INIT ( assignmentExpression )* ) )
			DebugEnterAlt(1);
			// JavaScript.g3:516:7: '[' ( SkipSpace )* ( assignmentExpression )? ( ( SkipSpace )* ',' ( ( SkipSpace )* assignmentExpression )? )* ( SkipSpace )* ']'
			{
			DebugLocation(516, 7);
			char_literal343=(CommonToken)Match(input,141,Follow._141_in_arrayLiteral4822); if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_141.Add(char_literal343);

			DebugLocation(516, 11);
			// JavaScript.g3:516:11: ( SkipSpace )*
			try { DebugEnterSubRule(228);
			while (true)
			{
				int alt228=2;
				try { DebugEnterDecision(228, decisionCanBacktrack[228]);
				int LA228_0 = input.LA(1);

				if ((LA228_0==SkipSpace))
				{
					int LA228_2 = input.LA(2);

					if ((EvaluatePredicate(synpred286_JavaScript_fragment)))
					{
						alt228=1;
					}


				}


				} finally { DebugExitDecision(228); }
				switch ( alt228 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:516:11: SkipSpace
					{
					DebugLocation(516, 11);
					SkipSpace344=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_arrayLiteral4824); if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace344);


					}
					break;

				default:
					goto loop228;
				}
			}

			loop228:
				;

			} finally { DebugExitSubRule(228); }

			DebugLocation(516, 22);
			// JavaScript.g3:516:22: ( assignmentExpression )?
			int alt229=2;
			try { DebugEnterSubRule(229);
			try { DebugEnterDecision(229, decisionCanBacktrack[229]);
			int LA229_0 = input.LA(1);

			if ((LA229_0==BIT_NOT||LA229_0==BoolLiteral||LA229_0==DELETE||LA229_0==DOUBLE_NOT||LA229_0==FALSE||LA229_0==IMPORT_START||LA229_0==Identifier||LA229_0==MINUS||LA229_0==MINUS_INC||LA229_0==NEW||(LA229_0>=NOT && LA229_0<=NULL)||LA229_0==NumericLiteral||LA229_0==PLUS||LA229_0==PLUS_INC||LA229_0==RegularExpressionLiteral||(LA229_0>=StringLiteral && LA229_0<=THIS)||LA229_0==TYPE_OF||LA229_0==VOID||LA229_0==136||LA229_0==141||LA229_0==148||LA229_0==153))
			{
				alt229=1;
			}
			} finally { DebugExitDecision(229); }
			switch (alt229)
			{
			case 1:
				DebugEnterAlt(1);
				// JavaScript.g3:516:22: assignmentExpression
				{
				DebugLocation(516, 22);
				PushFollow(Follow._assignmentExpression_in_arrayLiteral4827);
				assignmentExpression345=assignmentExpression();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_assignmentExpression.Add(assignmentExpression345.Tree);

				}
				break;

			}
			} finally { DebugExitSubRule(229); }

			DebugLocation(516, 44);
			// JavaScript.g3:516:44: ( ( SkipSpace )* ',' ( ( SkipSpace )* assignmentExpression )? )*
			try { DebugEnterSubRule(233);
			while (true)
			{
				int alt233=2;
				try { DebugEnterDecision(233, decisionCanBacktrack[233]);
				try
				{
					alt233 = dfa233.Predict(input);
				}
				catch (NoViableAltException nvae)
				{
					DebugRecognitionException(nvae);
					throw;
				}
				} finally { DebugExitDecision(233); }
				switch ( alt233 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:516:45: ( SkipSpace )* ',' ( ( SkipSpace )* assignmentExpression )?
					{
					DebugLocation(516, 45);
					// JavaScript.g3:516:45: ( SkipSpace )*
					try { DebugEnterSubRule(230);
					while (true)
					{
						int alt230=2;
						try { DebugEnterDecision(230, decisionCanBacktrack[230]);
						int LA230_0 = input.LA(1);

						if ((LA230_0==SkipSpace))
						{
							alt230=1;
						}


						} finally { DebugExitDecision(230); }
						switch ( alt230 )
						{
						case 1:
							DebugEnterAlt(1);
							// JavaScript.g3:516:45: SkipSpace
							{
							DebugLocation(516, 45);
							SkipSpace346=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_arrayLiteral4831); if (state.failed) return retval;
							if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace346);


							}
							break;

						default:
							goto loop230;
						}
					}

					loop230:
						;

					} finally { DebugExitSubRule(230); }

					DebugLocation(516, 56);
					char_literal347=(CommonToken)Match(input,COMMA,Follow._COMMA_in_arrayLiteral4834); if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_COMMA.Add(char_literal347);

					DebugLocation(516, 60);
					// JavaScript.g3:516:60: ( ( SkipSpace )* assignmentExpression )?
					int alt232=2;
					try { DebugEnterSubRule(232);
					try { DebugEnterDecision(232, decisionCanBacktrack[232]);
					try
					{
						alt232 = dfa232.Predict(input);
					}
					catch (NoViableAltException nvae)
					{
						DebugRecognitionException(nvae);
						throw;
					}
					} finally { DebugExitDecision(232); }
					switch (alt232)
					{
					case 1:
						DebugEnterAlt(1);
						// JavaScript.g3:516:61: ( SkipSpace )* assignmentExpression
						{
						DebugLocation(516, 61);
						// JavaScript.g3:516:61: ( SkipSpace )*
						try { DebugEnterSubRule(231);
						while (true)
						{
							int alt231=2;
							try { DebugEnterDecision(231, decisionCanBacktrack[231]);
							int LA231_0 = input.LA(1);

							if ((LA231_0==SkipSpace))
							{
								alt231=1;
							}


							} finally { DebugExitDecision(231); }
							switch ( alt231 )
							{
							case 1:
								DebugEnterAlt(1);
								// JavaScript.g3:516:61: SkipSpace
								{
								DebugLocation(516, 61);
								SkipSpace348=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_arrayLiteral4837); if (state.failed) return retval;
								if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace348);


								}
								break;

							default:
								goto loop231;
							}
						}

						loop231:
							;

						} finally { DebugExitSubRule(231); }

						DebugLocation(516, 72);
						PushFollow(Follow._assignmentExpression_in_arrayLiteral4840);
						assignmentExpression349=assignmentExpression();
						PopFollow();
						if (state.failed) return retval;
						if ( state.backtracking == 0 ) stream_assignmentExpression.Add(assignmentExpression349.Tree);

						}
						break;

					}
					} finally { DebugExitSubRule(232); }


					}
					break;

				default:
					goto loop233;
				}
			}

			loop233:
				;

			} finally { DebugExitSubRule(233); }

			DebugLocation(516, 97);
			// JavaScript.g3:516:97: ( SkipSpace )*
			try { DebugEnterSubRule(234);
			while (true)
			{
				int alt234=2;
				try { DebugEnterDecision(234, decisionCanBacktrack[234]);
				int LA234_0 = input.LA(1);

				if ((LA234_0==SkipSpace))
				{
					alt234=1;
				}


				} finally { DebugExitDecision(234); }
				switch ( alt234 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:516:97: SkipSpace
					{
					DebugLocation(516, 97);
					SkipSpace350=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_arrayLiteral4846); if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace350);


					}
					break;

				default:
					goto loop234;
				}
			}

			loop234:
				;

			} finally { DebugExitSubRule(234); }

			DebugLocation(516, 108);
			char_literal351=(CommonToken)Match(input,142,Follow._142_in_arrayLiteral4849); if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_142.Add(char_literal351);



			{
			// AST REWRITE
			// elements: assignmentExpression
			// token labels: 
			// rule labels: retval
			// token list labels: 
			// rule list labels: 
			// wildcard labels: 
			if ( state.backtracking == 0 ) {
			retval.Tree = root_0;
			RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

			root_0 = (CommonTree)adaptor.Nil();
			// 517:9: -> ^( INLINE_ARRAY_INIT ( assignmentExpression )* )
			{
				DebugLocation(517, 12);
				// JavaScript.g3:517:12: ^( INLINE_ARRAY_INIT ( assignmentExpression )* )
				{
				CommonTree root_1 = (CommonTree)adaptor.Nil();
				DebugLocation(517, 14);
				root_1 = (CommonTree)adaptor.BecomeRoot((CommonTree)adaptor.Create(INLINE_ARRAY_INIT, "INLINE_ARRAY_INIT"), root_1);

				DebugLocation(517, 32);
				// JavaScript.g3:517:32: ( assignmentExpression )*
				while ( stream_assignmentExpression.HasNext )
				{
					DebugLocation(517, 32);
					adaptor.AddChild(root_1, stream_assignmentExpression.NextTree());

				}
				stream_assignmentExpression.Reset();

				adaptor.AddChild(root_0, root_1);
				}

			}

			retval.Tree = root_0;
			}
			}

			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("arrayLiteral", 86);
			LeaveRule("arrayLiteral", 86);
			Leave_arrayLiteral();
			if (state.backtracking > 0) { Memoize(input, 86, arrayLiteral_StartIndex); }
		}
		DebugLocation(518, 4);
		} finally { DebugExitRule(GrammarFileName, "arrayLiteral"); }
		return retval;

	}
	// $ANTLR end "arrayLiteral"

	public class objectLiteral_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_objectLiteral();
	partial void Leave_objectLiteral();

	// $ANTLR start "objectLiteral"
	// JavaScript.g3:521:1: objectLiteral : ( '{' ( SkipSpace )* propertyNameAndValue ( ( SkipSpace )* ',' ( SkipSpace )* propertyNameAndValue )* ( SkipSpace )* '}' -> ^( INLINE_OBJ_INIT ( propertyNameAndValue )+ ) | '{' ( SkipSpace )* '}' -> ^( INLINE_OBJ_INIT ) );
	[GrammarRule("objectLiteral")]
	private JavaScriptParser.objectLiteral_return objectLiteral()
	{
		Enter_objectLiteral();
		EnterRule("objectLiteral", 87);
		TraceIn("objectLiteral", 87);
		JavaScriptParser.objectLiteral_return retval = new JavaScriptParser.objectLiteral_return();
		retval.Start = (CommonToken)input.LT(1);
		int objectLiteral_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken char_literal352=null;
		CommonToken SkipSpace353=null;
		CommonToken SkipSpace355=null;
		CommonToken char_literal356=null;
		CommonToken SkipSpace357=null;
		CommonToken SkipSpace359=null;
		CommonToken char_literal360=null;
		CommonToken char_literal361=null;
		CommonToken SkipSpace362=null;
		CommonToken char_literal363=null;
		JavaScriptParser.propertyNameAndValue_return propertyNameAndValue354 = default(JavaScriptParser.propertyNameAndValue_return);
		JavaScriptParser.propertyNameAndValue_return propertyNameAndValue358 = default(JavaScriptParser.propertyNameAndValue_return);

		CommonTree char_literal352_tree=null;
		CommonTree SkipSpace353_tree=null;
		CommonTree SkipSpace355_tree=null;
		CommonTree char_literal356_tree=null;
		CommonTree SkipSpace357_tree=null;
		CommonTree SkipSpace359_tree=null;
		CommonTree char_literal360_tree=null;
		CommonTree char_literal361_tree=null;
		CommonTree SkipSpace362_tree=null;
		CommonTree char_literal363_tree=null;
		RewriteRuleITokenStream stream_153=new RewriteRuleITokenStream(adaptor,"token 153");
		RewriteRuleITokenStream stream_SkipSpace=new RewriteRuleITokenStream(adaptor,"token SkipSpace");
		RewriteRuleITokenStream stream_COMMA=new RewriteRuleITokenStream(adaptor,"token COMMA");
		RewriteRuleITokenStream stream_154=new RewriteRuleITokenStream(adaptor,"token 154");
		RewriteRuleSubtreeStream stream_propertyNameAndValue=new RewriteRuleSubtreeStream(adaptor,"rule propertyNameAndValue");
		try { DebugEnterRule(GrammarFileName, "objectLiteral");
		DebugLocation(521, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 87)) { return retval; }
			// JavaScript.g3:522:5: ( '{' ( SkipSpace )* propertyNameAndValue ( ( SkipSpace )* ',' ( SkipSpace )* propertyNameAndValue )* ( SkipSpace )* '}' -> ^( INLINE_OBJ_INIT ( propertyNameAndValue )+ ) | '{' ( SkipSpace )* '}' -> ^( INLINE_OBJ_INIT ) )
			int alt241=2;
			try { DebugEnterDecision(241, decisionCanBacktrack[241]);
			try
			{
				alt241 = dfa241.Predict(input);
			}
			catch (NoViableAltException nvae)
			{
				DebugRecognitionException(nvae);
				throw;
			}
			} finally { DebugExitDecision(241); }
			switch (alt241)
			{
			case 1:
				DebugEnterAlt(1);
				// JavaScript.g3:522:7: '{' ( SkipSpace )* propertyNameAndValue ( ( SkipSpace )* ',' ( SkipSpace )* propertyNameAndValue )* ( SkipSpace )* '}'
				{
				DebugLocation(522, 7);
				char_literal352=(CommonToken)Match(input,153,Follow._153_in_objectLiteral4884); if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_153.Add(char_literal352);

				DebugLocation(522, 11);
				// JavaScript.g3:522:11: ( SkipSpace )*
				try { DebugEnterSubRule(235);
				while (true)
				{
					int alt235=2;
					try { DebugEnterDecision(235, decisionCanBacktrack[235]);
					int LA235_0 = input.LA(1);

					if ((LA235_0==SkipSpace))
					{
						alt235=1;
					}


					} finally { DebugExitDecision(235); }
					switch ( alt235 )
					{
					case 1:
						DebugEnterAlt(1);
						// JavaScript.g3:522:11: SkipSpace
						{
						DebugLocation(522, 11);
						SkipSpace353=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_objectLiteral4886); if (state.failed) return retval;
						if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace353);


						}
						break;

					default:
						goto loop235;
					}
				}

				loop235:
					;

				} finally { DebugExitSubRule(235); }

				DebugLocation(522, 22);
				PushFollow(Follow._propertyNameAndValue_in_objectLiteral4889);
				propertyNameAndValue354=propertyNameAndValue();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_propertyNameAndValue.Add(propertyNameAndValue354.Tree);
				DebugLocation(522, 43);
				// JavaScript.g3:522:43: ( ( SkipSpace )* ',' ( SkipSpace )* propertyNameAndValue )*
				try { DebugEnterSubRule(238);
				while (true)
				{
					int alt238=2;
					try { DebugEnterDecision(238, decisionCanBacktrack[238]);
					try
					{
						alt238 = dfa238.Predict(input);
					}
					catch (NoViableAltException nvae)
					{
						DebugRecognitionException(nvae);
						throw;
					}
					} finally { DebugExitDecision(238); }
					switch ( alt238 )
					{
					case 1:
						DebugEnterAlt(1);
						// JavaScript.g3:522:44: ( SkipSpace )* ',' ( SkipSpace )* propertyNameAndValue
						{
						DebugLocation(522, 44);
						// JavaScript.g3:522:44: ( SkipSpace )*
						try { DebugEnterSubRule(236);
						while (true)
						{
							int alt236=2;
							try { DebugEnterDecision(236, decisionCanBacktrack[236]);
							int LA236_0 = input.LA(1);

							if ((LA236_0==SkipSpace))
							{
								alt236=1;
							}


							} finally { DebugExitDecision(236); }
							switch ( alt236 )
							{
							case 1:
								DebugEnterAlt(1);
								// JavaScript.g3:522:44: SkipSpace
								{
								DebugLocation(522, 44);
								SkipSpace355=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_objectLiteral4892); if (state.failed) return retval;
								if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace355);


								}
								break;

							default:
								goto loop236;
							}
						}

						loop236:
							;

						} finally { DebugExitSubRule(236); }

						DebugLocation(522, 55);
						char_literal356=(CommonToken)Match(input,COMMA,Follow._COMMA_in_objectLiteral4895); if (state.failed) return retval;
						if ( state.backtracking == 0 ) stream_COMMA.Add(char_literal356);

						DebugLocation(522, 59);
						// JavaScript.g3:522:59: ( SkipSpace )*
						try { DebugEnterSubRule(237);
						while (true)
						{
							int alt237=2;
							try { DebugEnterDecision(237, decisionCanBacktrack[237]);
							int LA237_0 = input.LA(1);

							if ((LA237_0==SkipSpace))
							{
								alt237=1;
							}


							} finally { DebugExitDecision(237); }
							switch ( alt237 )
							{
							case 1:
								DebugEnterAlt(1);
								// JavaScript.g3:522:59: SkipSpace
								{
								DebugLocation(522, 59);
								SkipSpace357=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_objectLiteral4897); if (state.failed) return retval;
								if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace357);


								}
								break;

							default:
								goto loop237;
							}
						}

						loop237:
							;

						} finally { DebugExitSubRule(237); }

						DebugLocation(522, 70);
						PushFollow(Follow._propertyNameAndValue_in_objectLiteral4900);
						propertyNameAndValue358=propertyNameAndValue();
						PopFollow();
						if (state.failed) return retval;
						if ( state.backtracking == 0 ) stream_propertyNameAndValue.Add(propertyNameAndValue358.Tree);

						}
						break;

					default:
						goto loop238;
					}
				}

				loop238:
					;

				} finally { DebugExitSubRule(238); }

				DebugLocation(522, 93);
				// JavaScript.g3:522:93: ( SkipSpace )*
				try { DebugEnterSubRule(239);
				while (true)
				{
					int alt239=2;
					try { DebugEnterDecision(239, decisionCanBacktrack[239]);
					int LA239_0 = input.LA(1);

					if ((LA239_0==SkipSpace))
					{
						alt239=1;
					}


					} finally { DebugExitDecision(239); }
					switch ( alt239 )
					{
					case 1:
						DebugEnterAlt(1);
						// JavaScript.g3:522:93: SkipSpace
						{
						DebugLocation(522, 93);
						SkipSpace359=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_objectLiteral4904); if (state.failed) return retval;
						if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace359);


						}
						break;

					default:
						goto loop239;
					}
				}

				loop239:
					;

				} finally { DebugExitSubRule(239); }

				DebugLocation(522, 104);
				char_literal360=(CommonToken)Match(input,154,Follow._154_in_objectLiteral4907); if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_154.Add(char_literal360);



				{
				// AST REWRITE
				// elements: propertyNameAndValue
				// token labels: 
				// rule labels: retval
				// token list labels: 
				// rule list labels: 
				// wildcard labels: 
				if ( state.backtracking == 0 ) {
				retval.Tree = root_0;
				RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

				root_0 = (CommonTree)adaptor.Nil();
				// 523:9: -> ^( INLINE_OBJ_INIT ( propertyNameAndValue )+ )
				{
					DebugLocation(523, 12);
					// JavaScript.g3:523:12: ^( INLINE_OBJ_INIT ( propertyNameAndValue )+ )
					{
					CommonTree root_1 = (CommonTree)adaptor.Nil();
					DebugLocation(523, 14);
					root_1 = (CommonTree)adaptor.BecomeRoot((CommonTree)adaptor.Create(INLINE_OBJ_INIT, "INLINE_OBJ_INIT"), root_1);

					DebugLocation(523, 30);
					if ( !(stream_propertyNameAndValue.HasNext) )
					{
						throw new RewriteEarlyExitException();
					}
					while ( stream_propertyNameAndValue.HasNext )
					{
						DebugLocation(523, 30);
						adaptor.AddChild(root_1, stream_propertyNameAndValue.NextTree());

					}
					stream_propertyNameAndValue.Reset();

					adaptor.AddChild(root_0, root_1);
					}

				}

				retval.Tree = root_0;
				}
				}

				}
				break;
			case 2:
				DebugEnterAlt(2);
				// JavaScript.g3:524:7: '{' ( SkipSpace )* '}'
				{
				DebugLocation(524, 7);
				char_literal361=(CommonToken)Match(input,153,Follow._153_in_objectLiteral4932); if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_153.Add(char_literal361);

				DebugLocation(524, 11);
				// JavaScript.g3:524:11: ( SkipSpace )*
				try { DebugEnterSubRule(240);
				while (true)
				{
					int alt240=2;
					try { DebugEnterDecision(240, decisionCanBacktrack[240]);
					int LA240_0 = input.LA(1);

					if ((LA240_0==SkipSpace))
					{
						alt240=1;
					}


					} finally { DebugExitDecision(240); }
					switch ( alt240 )
					{
					case 1:
						DebugEnterAlt(1);
						// JavaScript.g3:524:11: SkipSpace
						{
						DebugLocation(524, 11);
						SkipSpace362=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_objectLiteral4934); if (state.failed) return retval;
						if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace362);


						}
						break;

					default:
						goto loop240;
					}
				}

				loop240:
					;

				} finally { DebugExitSubRule(240); }

				DebugLocation(524, 22);
				char_literal363=(CommonToken)Match(input,154,Follow._154_in_objectLiteral4937); if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_154.Add(char_literal363);



				{
				// AST REWRITE
				// elements: 
				// token labels: 
				// rule labels: retval
				// token list labels: 
				// rule list labels: 
				// wildcard labels: 
				if ( state.backtracking == 0 ) {
				retval.Tree = root_0;
				RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

				root_0 = (CommonTree)adaptor.Nil();
				// 524:26: -> ^( INLINE_OBJ_INIT )
				{
					DebugLocation(524, 29);
					// JavaScript.g3:524:29: ^( INLINE_OBJ_INIT )
					{
					CommonTree root_1 = (CommonTree)adaptor.Nil();
					DebugLocation(524, 31);
					root_1 = (CommonTree)adaptor.BecomeRoot((CommonTree)adaptor.Create(INLINE_OBJ_INIT, "INLINE_OBJ_INIT"), root_1);

					adaptor.AddChild(root_0, root_1);
					}

				}

				retval.Tree = root_0;
				}
				}

				}
				break;

			}
			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("objectLiteral", 87);
			LeaveRule("objectLiteral", 87);
			Leave_objectLiteral();
			if (state.backtracking > 0) { Memoize(input, 87, objectLiteral_StartIndex); }
		}
		DebugLocation(525, 4);
		} finally { DebugExitRule(GrammarFileName, "objectLiteral"); }
		return retval;

	}
	// $ANTLR end "objectLiteral"

	public class propertyInitializers_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_propertyInitializers();
	partial void Leave_propertyInitializers();

	// $ANTLR start "propertyInitializers"
	// JavaScript.g3:527:1: propertyInitializers : propertyNameAndValue ( ( SkipSpace )* ',' propertyInitializers ) ;
	[GrammarRule("propertyInitializers")]
	private JavaScriptParser.propertyInitializers_return propertyInitializers()
	{
		Enter_propertyInitializers();
		EnterRule("propertyInitializers", 88);
		TraceIn("propertyInitializers", 88);
		JavaScriptParser.propertyInitializers_return retval = new JavaScriptParser.propertyInitializers_return();
		retval.Start = (CommonToken)input.LT(1);
		int propertyInitializers_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken SkipSpace365=null;
		CommonToken char_literal366=null;
		JavaScriptParser.propertyNameAndValue_return propertyNameAndValue364 = default(JavaScriptParser.propertyNameAndValue_return);
		JavaScriptParser.propertyInitializers_return propertyInitializers367 = default(JavaScriptParser.propertyInitializers_return);

		CommonTree SkipSpace365_tree=null;
		CommonTree char_literal366_tree=null;

		try { DebugEnterRule(GrammarFileName, "propertyInitializers");
		DebugLocation(527, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 88)) { return retval; }
			// JavaScript.g3:528:5: ( propertyNameAndValue ( ( SkipSpace )* ',' propertyInitializers ) )
			DebugEnterAlt(1);
			// JavaScript.g3:528:7: propertyNameAndValue ( ( SkipSpace )* ',' propertyInitializers )
			{
			root_0 = (CommonTree)adaptor.Nil();

			DebugLocation(528, 7);
			PushFollow(Follow._propertyNameAndValue_in_propertyInitializers4960);
			propertyNameAndValue364=propertyNameAndValue();
			PopFollow();
			if (state.failed) return retval;
			if ( state.backtracking == 0 ) adaptor.AddChild(root_0, propertyNameAndValue364.Tree);
			DebugLocation(528, 28);
			// JavaScript.g3:528:28: ( ( SkipSpace )* ',' propertyInitializers )
			DebugEnterAlt(1);
			// JavaScript.g3:528:29: ( SkipSpace )* ',' propertyInitializers
			{
			DebugLocation(528, 29);
			// JavaScript.g3:528:29: ( SkipSpace )*
			try { DebugEnterSubRule(242);
			while (true)
			{
				int alt242=2;
				try { DebugEnterDecision(242, decisionCanBacktrack[242]);
				int LA242_0 = input.LA(1);

				if ((LA242_0==SkipSpace))
				{
					alt242=1;
				}


				} finally { DebugExitDecision(242); }
				switch ( alt242 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:528:29: SkipSpace
					{
					DebugLocation(528, 29);
					SkipSpace365=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_propertyInitializers4963); if (state.failed) return retval;
					if ( state.backtracking==0 ) {
					SkipSpace365_tree = (CommonTree)adaptor.Create(SkipSpace365);
					adaptor.AddChild(root_0, SkipSpace365_tree);
					}

					}
					break;

				default:
					goto loop242;
				}
			}

			loop242:
				;

			} finally { DebugExitSubRule(242); }

			DebugLocation(528, 40);
			char_literal366=(CommonToken)Match(input,COMMA,Follow._COMMA_in_propertyInitializers4966); if (state.failed) return retval;
			if ( state.backtracking==0 ) {
			char_literal366_tree = (CommonTree)adaptor.Create(char_literal366);
			adaptor.AddChild(root_0, char_literal366_tree);
			}
			DebugLocation(528, 44);
			PushFollow(Follow._propertyInitializers_in_propertyInitializers4968);
			propertyInitializers367=propertyInitializers();
			PopFollow();
			if (state.failed) return retval;
			if ( state.backtracking == 0 ) adaptor.AddChild(root_0, propertyInitializers367.Tree);

			}


			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("propertyInitializers", 88);
			LeaveRule("propertyInitializers", 88);
			Leave_propertyInitializers();
			if (state.backtracking > 0) { Memoize(input, 88, propertyInitializers_StartIndex); }
		}
		DebugLocation(529, 4);
		} finally { DebugExitRule(GrammarFileName, "propertyInitializers"); }
		return retval;

	}
	// $ANTLR end "propertyInitializers"

	public class propertyNameAndValue_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_propertyNameAndValue();
	partial void Leave_propertyNameAndValue();

	// $ANTLR start "propertyNameAndValue"
	// JavaScript.g3:531:1: propertyNameAndValue : propName= propertyName ( SkipSpace )* ':' ( SkipSpace )* assignment= assignmentExpression -> ^( PROP_NAME_VALUE $propName $assignment) ;
	[GrammarRule("propertyNameAndValue")]
	private JavaScriptParser.propertyNameAndValue_return propertyNameAndValue()
	{
		Enter_propertyNameAndValue();
		EnterRule("propertyNameAndValue", 89);
		TraceIn("propertyNameAndValue", 89);
		JavaScriptParser.propertyNameAndValue_return retval = new JavaScriptParser.propertyNameAndValue_return();
		retval.Start = (CommonToken)input.LT(1);
		int propertyNameAndValue_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken SkipSpace368=null;
		CommonToken char_literal369=null;
		CommonToken SkipSpace370=null;
		JavaScriptParser.propertyName_return propName = default(JavaScriptParser.propertyName_return);
		JavaScriptParser.assignmentExpression_return assignment = default(JavaScriptParser.assignmentExpression_return);

		CommonTree SkipSpace368_tree=null;
		CommonTree char_literal369_tree=null;
		CommonTree SkipSpace370_tree=null;
		RewriteRuleITokenStream stream_SkipSpace=new RewriteRuleITokenStream(adaptor,"token SkipSpace");
		RewriteRuleITokenStream stream_139=new RewriteRuleITokenStream(adaptor,"token 139");
		RewriteRuleSubtreeStream stream_propertyName=new RewriteRuleSubtreeStream(adaptor,"rule propertyName");
		RewriteRuleSubtreeStream stream_assignmentExpression=new RewriteRuleSubtreeStream(adaptor,"rule assignmentExpression");
		try { DebugEnterRule(GrammarFileName, "propertyNameAndValue");
		DebugLocation(531, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 89)) { return retval; }
			// JavaScript.g3:532:5: (propName= propertyName ( SkipSpace )* ':' ( SkipSpace )* assignment= assignmentExpression -> ^( PROP_NAME_VALUE $propName $assignment) )
			DebugEnterAlt(1);
			// JavaScript.g3:532:7: propName= propertyName ( SkipSpace )* ':' ( SkipSpace )* assignment= assignmentExpression
			{
			DebugLocation(532, 15);
			PushFollow(Follow._propertyName_in_propertyNameAndValue4988);
			propName=propertyName();
			PopFollow();
			if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_propertyName.Add(propName.Tree);
			DebugLocation(532, 29);
			// JavaScript.g3:532:29: ( SkipSpace )*
			try { DebugEnterSubRule(243);
			while (true)
			{
				int alt243=2;
				try { DebugEnterDecision(243, decisionCanBacktrack[243]);
				int LA243_0 = input.LA(1);

				if ((LA243_0==SkipSpace))
				{
					alt243=1;
				}


				} finally { DebugExitDecision(243); }
				switch ( alt243 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:532:29: SkipSpace
					{
					DebugLocation(532, 29);
					SkipSpace368=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_propertyNameAndValue4990); if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace368);


					}
					break;

				default:
					goto loop243;
				}
			}

			loop243:
				;

			} finally { DebugExitSubRule(243); }

			DebugLocation(532, 40);
			char_literal369=(CommonToken)Match(input,139,Follow._139_in_propertyNameAndValue4993); if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_139.Add(char_literal369);

			DebugLocation(532, 44);
			// JavaScript.g3:532:44: ( SkipSpace )*
			try { DebugEnterSubRule(244);
			while (true)
			{
				int alt244=2;
				try { DebugEnterDecision(244, decisionCanBacktrack[244]);
				int LA244_0 = input.LA(1);

				if ((LA244_0==SkipSpace))
				{
					alt244=1;
				}


				} finally { DebugExitDecision(244); }
				switch ( alt244 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:532:44: SkipSpace
					{
					DebugLocation(532, 44);
					SkipSpace370=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_propertyNameAndValue4995); if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace370);


					}
					break;

				default:
					goto loop244;
				}
			}

			loop244:
				;

			} finally { DebugExitSubRule(244); }

			DebugLocation(532, 65);
			PushFollow(Follow._assignmentExpression_in_propertyNameAndValue5000);
			assignment=assignmentExpression();
			PopFollow();
			if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_assignmentExpression.Add(assignment.Tree);


			{
			// AST REWRITE
			// elements: propName, assignment
			// token labels: 
			// rule labels: propName, assignment, retval
			// token list labels: 
			// rule list labels: 
			// wildcard labels: 
			if ( state.backtracking == 0 ) {
			retval.Tree = root_0;
			RewriteRuleSubtreeStream stream_propName=new RewriteRuleSubtreeStream(adaptor,"rule propName",propName!=null?propName.Tree:null);
			RewriteRuleSubtreeStream stream_assignment=new RewriteRuleSubtreeStream(adaptor,"rule assignment",assignment!=null?assignment.Tree:null);
			RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

			root_0 = (CommonTree)adaptor.Nil();
			// 532:87: -> ^( PROP_NAME_VALUE $propName $assignment)
			{
				DebugLocation(532, 90);
				// JavaScript.g3:532:90: ^( PROP_NAME_VALUE $propName $assignment)
				{
				CommonTree root_1 = (CommonTree)adaptor.Nil();
				DebugLocation(532, 92);
				root_1 = (CommonTree)adaptor.BecomeRoot((CommonTree)adaptor.Create(PROP_NAME_VALUE, "PROP_NAME_VALUE"), root_1);

				DebugLocation(532, 109);
				adaptor.AddChild(root_1, stream_propName.NextTree());
				DebugLocation(532, 119);
				adaptor.AddChild(root_1, stream_assignment.NextTree());

				adaptor.AddChild(root_0, root_1);
				}

			}

			retval.Tree = root_0;
			}
			}

			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("propertyNameAndValue", 89);
			LeaveRule("propertyNameAndValue", 89);
			Leave_propertyNameAndValue();
			if (state.backtracking > 0) { Memoize(input, 89, propertyNameAndValue_StartIndex); }
		}
		DebugLocation(533, 4);
		} finally { DebugExitRule(GrammarFileName, "propertyNameAndValue"); }
		return retval;

	}
	// $ANTLR end "propertyNameAndValue"

	public class propertyName_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_propertyName();
	partial void Leave_propertyName();

	// $ANTLR start "propertyName"
	// JavaScript.g3:535:1: propertyName : ( Identifier | StringLiteral | NumericLiteral );
	[GrammarRule("propertyName")]
	private JavaScriptParser.propertyName_return propertyName()
	{
		Enter_propertyName();
		EnterRule("propertyName", 90);
		TraceIn("propertyName", 90);
		JavaScriptParser.propertyName_return retval = new JavaScriptParser.propertyName_return();
		retval.Start = (CommonToken)input.LT(1);
		int propertyName_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken set371=null;

		CommonTree set371_tree=null;

		try { DebugEnterRule(GrammarFileName, "propertyName");
		DebugLocation(535, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 90)) { return retval; }
			// JavaScript.g3:536:5: ( Identifier | StringLiteral | NumericLiteral )
			DebugEnterAlt(1);
			// JavaScript.g3:
			{
			root_0 = (CommonTree)adaptor.Nil();

			DebugLocation(536, 5);
			set371=(CommonToken)input.LT(1);
			if (input.LA(1)==Identifier||input.LA(1)==NumericLiteral||input.LA(1)==StringLiteral)
			{
				input.Consume();
				if ( state.backtracking == 0 ) adaptor.AddChild(root_0, (CommonTree)adaptor.Create(set371));
				state.errorRecovery=false;state.failed=false;
			}
			else
			{
				if (state.backtracking>0) {state.failed=true; return retval;}
				MismatchedSetException mse = new MismatchedSetException(null,input);
				DebugRecognitionException(mse);
				throw mse;
			}


			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("propertyName", 90);
			LeaveRule("propertyName", 90);
			Leave_propertyName();
			if (state.backtracking > 0) { Memoize(input, 90, propertyName_StartIndex); }
		}
		DebugLocation(539, 4);
		} finally { DebugExitRule(GrammarFileName, "propertyName"); }
		return retval;

	}
	// $ANTLR end "propertyName"

	public class literal_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_literal();
	partial void Leave_literal();

	// $ANTLR start "literal"
	// JavaScript.g3:542:1: literal : ( NULL | BoolLiteral | FALSE | StringLiteral | NumericLiteral | RegularExpressionLiteral );
	[GrammarRule("literal")]
	private JavaScriptParser.literal_return literal()
	{
		Enter_literal();
		EnterRule("literal", 91);
		TraceIn("literal", 91);
		JavaScriptParser.literal_return retval = new JavaScriptParser.literal_return();
		retval.Start = (CommonToken)input.LT(1);
		int literal_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken set372=null;

		CommonTree set372_tree=null;

		try { DebugEnterRule(GrammarFileName, "literal");
		DebugLocation(542, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 91)) { return retval; }
			// JavaScript.g3:543:5: ( NULL | BoolLiteral | FALSE | StringLiteral | NumericLiteral | RegularExpressionLiteral )
			DebugEnterAlt(1);
			// JavaScript.g3:
			{
			root_0 = (CommonTree)adaptor.Nil();

			DebugLocation(543, 5);
			set372=(CommonToken)input.LT(1);
			if (input.LA(1)==BoolLiteral||input.LA(1)==FALSE||input.LA(1)==NULL||input.LA(1)==NumericLiteral||input.LA(1)==RegularExpressionLiteral||input.LA(1)==StringLiteral)
			{
				input.Consume();
				if ( state.backtracking == 0 ) adaptor.AddChild(root_0, (CommonTree)adaptor.Create(set372));
				state.errorRecovery=false;state.failed=false;
			}
			else
			{
				if (state.backtracking>0) {state.failed=true; return retval;}
				MismatchedSetException mse = new MismatchedSetException(null,input);
				DebugRecognitionException(mse);
				throw mse;
			}


			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("literal", 91);
			LeaveRule("literal", 91);
			Leave_literal();
			if (state.backtracking > 0) { Memoize(input, 91, literal_StartIndex); }
		}
		DebugLocation(549, 4);
		} finally { DebugExitRule(GrammarFileName, "literal"); }
		return retval;

	}
	// $ANTLR end "literal"

	public class importedNotation_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_importedNotation();
	partial void Leave_importedNotation();

	// $ANTLR start "importedNotation"
	// JavaScript.g3:551:1: importedNotation : ( IMPORT_START importedTypeName '}' | IMPORT_START type= importedTypeName TYPE_SEPERATOR ident= Identifier '}' -> ^( TYPE_SEPERATOR $type $ident) | IMPORT_START type= importedTypeName TYPE_SEPERATOR ident= Identifier args= importedMethodArguments '}' -> ^( TYPE_SEPERATOR $type $ident $args) );
	[GrammarRule("importedNotation")]
	private JavaScriptParser.importedNotation_return importedNotation()
	{
		Enter_importedNotation();
		EnterRule("importedNotation", 92);
		TraceIn("importedNotation", 92);
		JavaScriptParser.importedNotation_return retval = new JavaScriptParser.importedNotation_return();
		retval.Start = (CommonToken)input.LT(1);
		int importedNotation_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken ident=null;
		CommonToken IMPORT_START373=null;
		CommonToken char_literal375=null;
		CommonToken IMPORT_START376=null;
		CommonToken TYPE_SEPERATOR377=null;
		CommonToken char_literal378=null;
		CommonToken IMPORT_START379=null;
		CommonToken TYPE_SEPERATOR380=null;
		CommonToken char_literal381=null;
		JavaScriptParser.importedTypeName_return type = default(JavaScriptParser.importedTypeName_return);
		JavaScriptParser.importedMethodArguments_return args = default(JavaScriptParser.importedMethodArguments_return);
		JavaScriptParser.importedTypeName_return importedTypeName374 = default(JavaScriptParser.importedTypeName_return);

		CommonTree ident_tree=null;
		CommonTree IMPORT_START373_tree=null;
		CommonTree char_literal375_tree=null;
		CommonTree IMPORT_START376_tree=null;
		CommonTree TYPE_SEPERATOR377_tree=null;
		CommonTree char_literal378_tree=null;
		CommonTree IMPORT_START379_tree=null;
		CommonTree TYPE_SEPERATOR380_tree=null;
		CommonTree char_literal381_tree=null;
		RewriteRuleITokenStream stream_IMPORT_START=new RewriteRuleITokenStream(adaptor,"token IMPORT_START");
		RewriteRuleITokenStream stream_TYPE_SEPERATOR=new RewriteRuleITokenStream(adaptor,"token TYPE_SEPERATOR");
		RewriteRuleITokenStream stream_Identifier=new RewriteRuleITokenStream(adaptor,"token Identifier");
		RewriteRuleITokenStream stream_154=new RewriteRuleITokenStream(adaptor,"token 154");
		RewriteRuleSubtreeStream stream_importedTypeName=new RewriteRuleSubtreeStream(adaptor,"rule importedTypeName");
		RewriteRuleSubtreeStream stream_importedMethodArguments=new RewriteRuleSubtreeStream(adaptor,"rule importedMethodArguments");
		try { DebugEnterRule(GrammarFileName, "importedNotation");
		DebugLocation(551, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 92)) { return retval; }
			// JavaScript.g3:552:5: ( IMPORT_START importedTypeName '}' | IMPORT_START type= importedTypeName TYPE_SEPERATOR ident= Identifier '}' -> ^( TYPE_SEPERATOR $type $ident) | IMPORT_START type= importedTypeName TYPE_SEPERATOR ident= Identifier args= importedMethodArguments '}' -> ^( TYPE_SEPERATOR $type $ident $args) )
			int alt245=3;
			try { DebugEnterDecision(245, decisionCanBacktrack[245]);
			try
			{
				alt245 = dfa245.Predict(input);
			}
			catch (NoViableAltException nvae)
			{
				DebugRecognitionException(nvae);
				throw;
			}
			} finally { DebugExitDecision(245); }
			switch (alt245)
			{
			case 1:
				DebugEnterAlt(1);
				// JavaScript.g3:552:7: IMPORT_START importedTypeName '}'
				{
				root_0 = (CommonTree)adaptor.Nil();

				DebugLocation(552, 19);
				IMPORT_START373=(CommonToken)Match(input,IMPORT_START,Follow._IMPORT_START_in_importedNotation5120); if (state.failed) return retval;
				DebugLocation(552, 21);
				PushFollow(Follow._importedTypeName_in_importedNotation5123);
				importedTypeName374=importedTypeName();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) adaptor.AddChild(root_0, importedTypeName374.Tree);
				DebugLocation(552, 41);
				char_literal375=(CommonToken)Match(input,154,Follow._154_in_importedNotation5125); if (state.failed) return retval;

				}
				break;
			case 2:
				DebugEnterAlt(2);
				// JavaScript.g3:553:7: IMPORT_START type= importedTypeName TYPE_SEPERATOR ident= Identifier '}'
				{
				DebugLocation(553, 7);
				IMPORT_START376=(CommonToken)Match(input,IMPORT_START,Follow._IMPORT_START_in_importedNotation5134); if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_IMPORT_START.Add(IMPORT_START376);

				DebugLocation(553, 24);
				PushFollow(Follow._importedTypeName_in_importedNotation5138);
				type=importedTypeName();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_importedTypeName.Add(type.Tree);
				DebugLocation(553, 42);
				TYPE_SEPERATOR377=(CommonToken)Match(input,TYPE_SEPERATOR,Follow._TYPE_SEPERATOR_in_importedNotation5140); if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_TYPE_SEPERATOR.Add(TYPE_SEPERATOR377);

				DebugLocation(553, 62);
				ident=(CommonToken)Match(input,Identifier,Follow._Identifier_in_importedNotation5144); if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_Identifier.Add(ident);

				DebugLocation(553, 74);
				char_literal378=(CommonToken)Match(input,154,Follow._154_in_importedNotation5146); if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_154.Add(char_literal378);



				{
				// AST REWRITE
				// elements: TYPE_SEPERATOR, type, ident
				// token labels: ident
				// rule labels: type, retval
				// token list labels: 
				// rule list labels: 
				// wildcard labels: 
				if ( state.backtracking == 0 ) {
				retval.Tree = root_0;
				RewriteRuleITokenStream stream_ident=new RewriteRuleITokenStream(adaptor,"token ident",ident);
				RewriteRuleSubtreeStream stream_type=new RewriteRuleSubtreeStream(adaptor,"rule type",type!=null?type.Tree:null);
				RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

				root_0 = (CommonTree)adaptor.Nil();
				// 554:9: -> ^( TYPE_SEPERATOR $type $ident)
				{
					DebugLocation(554, 12);
					// JavaScript.g3:554:12: ^( TYPE_SEPERATOR $type $ident)
					{
					CommonTree root_1 = (CommonTree)adaptor.Nil();
					DebugLocation(554, 14);
					root_1 = (CommonTree)adaptor.BecomeRoot(stream_TYPE_SEPERATOR.NextNode(), root_1);

					DebugLocation(554, 30);
					adaptor.AddChild(root_1, stream_type.NextTree());
					DebugLocation(554, 36);
					adaptor.AddChild(root_1, stream_ident.NextNode());

					adaptor.AddChild(root_0, root_1);
					}

				}

				retval.Tree = root_0;
				}
				}

				}
				break;
			case 3:
				DebugEnterAlt(3);
				// JavaScript.g3:555:7: IMPORT_START type= importedTypeName TYPE_SEPERATOR ident= Identifier args= importedMethodArguments '}'
				{
				DebugLocation(555, 7);
				IMPORT_START379=(CommonToken)Match(input,IMPORT_START,Follow._IMPORT_START_in_importedNotation5174); if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_IMPORT_START.Add(IMPORT_START379);

				DebugLocation(555, 24);
				PushFollow(Follow._importedTypeName_in_importedNotation5178);
				type=importedTypeName();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_importedTypeName.Add(type.Tree);
				DebugLocation(555, 42);
				TYPE_SEPERATOR380=(CommonToken)Match(input,TYPE_SEPERATOR,Follow._TYPE_SEPERATOR_in_importedNotation5180); if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_TYPE_SEPERATOR.Add(TYPE_SEPERATOR380);

				DebugLocation(555, 62);
				ident=(CommonToken)Match(input,Identifier,Follow._Identifier_in_importedNotation5184); if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_Identifier.Add(ident);

				DebugLocation(555, 78);
				PushFollow(Follow._importedMethodArguments_in_importedNotation5188);
				args=importedMethodArguments();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_importedMethodArguments.Add(args.Tree);
				DebugLocation(555, 103);
				char_literal381=(CommonToken)Match(input,154,Follow._154_in_importedNotation5190); if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_154.Add(char_literal381);



				{
				// AST REWRITE
				// elements: TYPE_SEPERATOR, type, ident, args
				// token labels: ident
				// rule labels: type, args, retval
				// token list labels: 
				// rule list labels: 
				// wildcard labels: 
				if ( state.backtracking == 0 ) {
				retval.Tree = root_0;
				RewriteRuleITokenStream stream_ident=new RewriteRuleITokenStream(adaptor,"token ident",ident);
				RewriteRuleSubtreeStream stream_type=new RewriteRuleSubtreeStream(adaptor,"rule type",type!=null?type.Tree:null);
				RewriteRuleSubtreeStream stream_args=new RewriteRuleSubtreeStream(adaptor,"rule args",args!=null?args.Tree:null);
				RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

				root_0 = (CommonTree)adaptor.Nil();
				// 556:9: -> ^( TYPE_SEPERATOR $type $ident $args)
				{
					DebugLocation(556, 12);
					// JavaScript.g3:556:12: ^( TYPE_SEPERATOR $type $ident $args)
					{
					CommonTree root_1 = (CommonTree)adaptor.Nil();
					DebugLocation(556, 14);
					root_1 = (CommonTree)adaptor.BecomeRoot(stream_TYPE_SEPERATOR.NextNode(), root_1);

					DebugLocation(556, 30);
					adaptor.AddChild(root_1, stream_type.NextTree());
					DebugLocation(556, 36);
					adaptor.AddChild(root_1, stream_ident.NextNode());
					DebugLocation(556, 43);
					adaptor.AddChild(root_1, stream_args.NextTree());

					adaptor.AddChild(root_0, root_1);
					}

				}

				retval.Tree = root_0;
				}
				}

				}
				break;

			}
			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("importedNotation", 92);
			LeaveRule("importedNotation", 92);
			Leave_importedNotation();
			if (state.backtracking > 0) { Memoize(input, 92, importedNotation_StartIndex); }
		}
		DebugLocation(557, 4);
		} finally { DebugExitRule(GrammarFileName, "importedNotation"); }
		return retval;

	}
	// $ANTLR end "importedNotation"

	public class importedMethodArguments_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_importedMethodArguments();
	partial void Leave_importedMethodArguments();

	// $ANTLR start "importedMethodArguments"
	// JavaScript.g3:559:1: importedMethodArguments : '(' ( ( SkipSpace )* importedTypeName ( ( SkipSpace )* ',' ( SkipSpace )* importedTypeName )* )? ( SkipSpace )* ')' -> ^( ARGS ( importedTypeName )* ) ;
	[GrammarRule("importedMethodArguments")]
	private JavaScriptParser.importedMethodArguments_return importedMethodArguments()
	{
		Enter_importedMethodArguments();
		EnterRule("importedMethodArguments", 93);
		TraceIn("importedMethodArguments", 93);
		JavaScriptParser.importedMethodArguments_return retval = new JavaScriptParser.importedMethodArguments_return();
		retval.Start = (CommonToken)input.LT(1);
		int importedMethodArguments_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken char_literal382=null;
		CommonToken SkipSpace383=null;
		CommonToken SkipSpace385=null;
		CommonToken char_literal386=null;
		CommonToken SkipSpace387=null;
		CommonToken SkipSpace389=null;
		CommonToken char_literal390=null;
		JavaScriptParser.importedTypeName_return importedTypeName384 = default(JavaScriptParser.importedTypeName_return);
		JavaScriptParser.importedTypeName_return importedTypeName388 = default(JavaScriptParser.importedTypeName_return);

		CommonTree char_literal382_tree=null;
		CommonTree SkipSpace383_tree=null;
		CommonTree SkipSpace385_tree=null;
		CommonTree char_literal386_tree=null;
		CommonTree SkipSpace387_tree=null;
		CommonTree SkipSpace389_tree=null;
		CommonTree char_literal390_tree=null;
		RewriteRuleITokenStream stream_136=new RewriteRuleITokenStream(adaptor,"token 136");
		RewriteRuleITokenStream stream_SkipSpace=new RewriteRuleITokenStream(adaptor,"token SkipSpace");
		RewriteRuleITokenStream stream_COMMA=new RewriteRuleITokenStream(adaptor,"token COMMA");
		RewriteRuleITokenStream stream_137=new RewriteRuleITokenStream(adaptor,"token 137");
		RewriteRuleSubtreeStream stream_importedTypeName=new RewriteRuleSubtreeStream(adaptor,"rule importedTypeName");
		try { DebugEnterRule(GrammarFileName, "importedMethodArguments");
		DebugLocation(559, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 93)) { return retval; }
			// JavaScript.g3:560:5: ( '(' ( ( SkipSpace )* importedTypeName ( ( SkipSpace )* ',' ( SkipSpace )* importedTypeName )* )? ( SkipSpace )* ')' -> ^( ARGS ( importedTypeName )* ) )
			DebugEnterAlt(1);
			// JavaScript.g3:560:7: '(' ( ( SkipSpace )* importedTypeName ( ( SkipSpace )* ',' ( SkipSpace )* importedTypeName )* )? ( SkipSpace )* ')'
			{
			DebugLocation(560, 7);
			char_literal382=(CommonToken)Match(input,136,Follow._136_in_importedMethodArguments5230); if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_136.Add(char_literal382);

			DebugLocation(560, 11);
			// JavaScript.g3:560:11: ( ( SkipSpace )* importedTypeName ( ( SkipSpace )* ',' ( SkipSpace )* importedTypeName )* )?
			int alt250=2;
			try { DebugEnterSubRule(250);
			try { DebugEnterDecision(250, decisionCanBacktrack[250]);
			try
			{
				alt250 = dfa250.Predict(input);
			}
			catch (NoViableAltException nvae)
			{
				DebugRecognitionException(nvae);
				throw;
			}
			} finally { DebugExitDecision(250); }
			switch (alt250)
			{
			case 1:
				DebugEnterAlt(1);
				// JavaScript.g3:560:12: ( SkipSpace )* importedTypeName ( ( SkipSpace )* ',' ( SkipSpace )* importedTypeName )*
				{
				DebugLocation(560, 12);
				// JavaScript.g3:560:12: ( SkipSpace )*
				try { DebugEnterSubRule(246);
				while (true)
				{
					int alt246=2;
					try { DebugEnterDecision(246, decisionCanBacktrack[246]);
					int LA246_0 = input.LA(1);

					if ((LA246_0==SkipSpace))
					{
						alt246=1;
					}


					} finally { DebugExitDecision(246); }
					switch ( alt246 )
					{
					case 1:
						DebugEnterAlt(1);
						// JavaScript.g3:560:12: SkipSpace
						{
						DebugLocation(560, 12);
						SkipSpace383=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_importedMethodArguments5233); if (state.failed) return retval;
						if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace383);


						}
						break;

					default:
						goto loop246;
					}
				}

				loop246:
					;

				} finally { DebugExitSubRule(246); }

				DebugLocation(560, 23);
				PushFollow(Follow._importedTypeName_in_importedMethodArguments5236);
				importedTypeName384=importedTypeName();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_importedTypeName.Add(importedTypeName384.Tree);
				DebugLocation(560, 40);
				// JavaScript.g3:560:40: ( ( SkipSpace )* ',' ( SkipSpace )* importedTypeName )*
				try { DebugEnterSubRule(249);
				while (true)
				{
					int alt249=2;
					try { DebugEnterDecision(249, decisionCanBacktrack[249]);
					try
					{
						alt249 = dfa249.Predict(input);
					}
					catch (NoViableAltException nvae)
					{
						DebugRecognitionException(nvae);
						throw;
					}
					} finally { DebugExitDecision(249); }
					switch ( alt249 )
					{
					case 1:
						DebugEnterAlt(1);
						// JavaScript.g3:560:41: ( SkipSpace )* ',' ( SkipSpace )* importedTypeName
						{
						DebugLocation(560, 41);
						// JavaScript.g3:560:41: ( SkipSpace )*
						try { DebugEnterSubRule(247);
						while (true)
						{
							int alt247=2;
							try { DebugEnterDecision(247, decisionCanBacktrack[247]);
							int LA247_0 = input.LA(1);

							if ((LA247_0==SkipSpace))
							{
								alt247=1;
							}


							} finally { DebugExitDecision(247); }
							switch ( alt247 )
							{
							case 1:
								DebugEnterAlt(1);
								// JavaScript.g3:560:41: SkipSpace
								{
								DebugLocation(560, 41);
								SkipSpace385=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_importedMethodArguments5239); if (state.failed) return retval;
								if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace385);


								}
								break;

							default:
								goto loop247;
							}
						}

						loop247:
							;

						} finally { DebugExitSubRule(247); }

						DebugLocation(560, 52);
						char_literal386=(CommonToken)Match(input,COMMA,Follow._COMMA_in_importedMethodArguments5242); if (state.failed) return retval;
						if ( state.backtracking == 0 ) stream_COMMA.Add(char_literal386);

						DebugLocation(560, 56);
						// JavaScript.g3:560:56: ( SkipSpace )*
						try { DebugEnterSubRule(248);
						while (true)
						{
							int alt248=2;
							try { DebugEnterDecision(248, decisionCanBacktrack[248]);
							int LA248_0 = input.LA(1);

							if ((LA248_0==SkipSpace))
							{
								alt248=1;
							}


							} finally { DebugExitDecision(248); }
							switch ( alt248 )
							{
							case 1:
								DebugEnterAlt(1);
								// JavaScript.g3:560:56: SkipSpace
								{
								DebugLocation(560, 56);
								SkipSpace387=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_importedMethodArguments5244); if (state.failed) return retval;
								if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace387);


								}
								break;

							default:
								goto loop248;
							}
						}

						loop248:
							;

						} finally { DebugExitSubRule(248); }

						DebugLocation(560, 67);
						PushFollow(Follow._importedTypeName_in_importedMethodArguments5247);
						importedTypeName388=importedTypeName();
						PopFollow();
						if (state.failed) return retval;
						if ( state.backtracking == 0 ) stream_importedTypeName.Add(importedTypeName388.Tree);

						}
						break;

					default:
						goto loop249;
					}
				}

				loop249:
					;

				} finally { DebugExitSubRule(249); }


				}
				break;

			}
			} finally { DebugExitSubRule(250); }

			DebugLocation(560, 88);
			// JavaScript.g3:560:88: ( SkipSpace )*
			try { DebugEnterSubRule(251);
			while (true)
			{
				int alt251=2;
				try { DebugEnterDecision(251, decisionCanBacktrack[251]);
				int LA251_0 = input.LA(1);

				if ((LA251_0==SkipSpace))
				{
					alt251=1;
				}


				} finally { DebugExitDecision(251); }
				switch ( alt251 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:560:88: SkipSpace
					{
					DebugLocation(560, 88);
					SkipSpace389=(CommonToken)Match(input,SkipSpace,Follow._SkipSpace_in_importedMethodArguments5253); if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_SkipSpace.Add(SkipSpace389);


					}
					break;

				default:
					goto loop251;
				}
			}

			loop251:
				;

			} finally { DebugExitSubRule(251); }

			DebugLocation(560, 99);
			char_literal390=(CommonToken)Match(input,137,Follow._137_in_importedMethodArguments5256); if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_137.Add(char_literal390);



			{
			// AST REWRITE
			// elements: importedTypeName
			// token labels: 
			// rule labels: retval
			// token list labels: 
			// rule list labels: 
			// wildcard labels: 
			if ( state.backtracking == 0 ) {
			retval.Tree = root_0;
			RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

			root_0 = (CommonTree)adaptor.Nil();
			// 561:9: -> ^( ARGS ( importedTypeName )* )
			{
				DebugLocation(561, 12);
				// JavaScript.g3:561:12: ^( ARGS ( importedTypeName )* )
				{
				CommonTree root_1 = (CommonTree)adaptor.Nil();
				DebugLocation(561, 14);
				root_1 = (CommonTree)adaptor.BecomeRoot((CommonTree)adaptor.Create(ARGS, "ARGS"), root_1);

				DebugLocation(561, 19);
				// JavaScript.g3:561:19: ( importedTypeName )*
				while ( stream_importedTypeName.HasNext )
				{
					DebugLocation(561, 19);
					adaptor.AddChild(root_1, stream_importedTypeName.NextTree());

				}
				stream_importedTypeName.Reset();

				adaptor.AddChild(root_0, root_1);
				}

			}

			retval.Tree = root_0;
			}
			}

			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("importedMethodArguments", 93);
			LeaveRule("importedMethodArguments", 93);
			Leave_importedMethodArguments();
			if (state.backtracking > 0) { Memoize(input, 93, importedMethodArguments_StartIndex); }
		}
		DebugLocation(562, 4);
		} finally { DebugExitRule(GrammarFileName, "importedMethodArguments"); }
		return retval;

	}
	// $ANTLR end "importedMethodArguments"

	public class importedTypeName_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_importedTypeName();
	partial void Leave_importedTypeName();

	// $ANTLR start "importedTypeName"
	// JavaScript.g3:564:1: importedTypeName : ( '[' assem= importedTypeNamePart ']' type= importedTypeNamePart -> ^( TYPENAME $assem $type) | Identifier -> ^( TYPENAME Identifier ) | GenericSignature -> ^( TYPENAME GenericSignature ) );
	[GrammarRule("importedTypeName")]
	private JavaScriptParser.importedTypeName_return importedTypeName()
	{
		Enter_importedTypeName();
		EnterRule("importedTypeName", 94);
		TraceIn("importedTypeName", 94);
		JavaScriptParser.importedTypeName_return retval = new JavaScriptParser.importedTypeName_return();
		retval.Start = (CommonToken)input.LT(1);
		int importedTypeName_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken char_literal391=null;
		CommonToken char_literal392=null;
		CommonToken Identifier393=null;
		CommonToken GenericSignature394=null;
		JavaScriptParser.importedTypeNamePart_return assem = default(JavaScriptParser.importedTypeNamePart_return);
		JavaScriptParser.importedTypeNamePart_return type = default(JavaScriptParser.importedTypeNamePart_return);

		CommonTree char_literal391_tree=null;
		CommonTree char_literal392_tree=null;
		CommonTree Identifier393_tree=null;
		CommonTree GenericSignature394_tree=null;
		RewriteRuleITokenStream stream_141=new RewriteRuleITokenStream(adaptor,"token 141");
		RewriteRuleITokenStream stream_142=new RewriteRuleITokenStream(adaptor,"token 142");
		RewriteRuleITokenStream stream_Identifier=new RewriteRuleITokenStream(adaptor,"token Identifier");
		RewriteRuleITokenStream stream_GenericSignature=new RewriteRuleITokenStream(adaptor,"token GenericSignature");
		RewriteRuleSubtreeStream stream_importedTypeNamePart=new RewriteRuleSubtreeStream(adaptor,"rule importedTypeNamePart");
		try { DebugEnterRule(GrammarFileName, "importedTypeName");
		DebugLocation(564, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 94)) { return retval; }
			// JavaScript.g3:565:5: ( '[' assem= importedTypeNamePart ']' type= importedTypeNamePart -> ^( TYPENAME $assem $type) | Identifier -> ^( TYPENAME Identifier ) | GenericSignature -> ^( TYPENAME GenericSignature ) )
			int alt252=3;
			try { DebugEnterDecision(252, decisionCanBacktrack[252]);
			switch (input.LA(1))
			{
			case 141:
				{
				alt252=1;
				}
				break;
			case Identifier:
				{
				alt252=2;
				}
				break;
			case GenericSignature:
				{
				alt252=3;
				}
				break;
			default:
				{
					if (state.backtracking>0) {state.failed=true; return retval;}
					NoViableAltException nvae = new NoViableAltException("", 252, 0, input);

					DebugRecognitionException(nvae);
					throw nvae;
				}
			}

			} finally { DebugExitDecision(252); }
			switch (alt252)
			{
			case 1:
				DebugEnterAlt(1);
				// JavaScript.g3:565:7: '[' assem= importedTypeNamePart ']' type= importedTypeNamePart
				{
				DebugLocation(565, 7);
				char_literal391=(CommonToken)Match(input,141,Follow._141_in_importedTypeName5290); if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_141.Add(char_literal391);

				DebugLocation(565, 16);
				PushFollow(Follow._importedTypeNamePart_in_importedTypeName5294);
				assem=importedTypeNamePart();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_importedTypeNamePart.Add(assem.Tree);
				DebugLocation(565, 38);
				char_literal392=(CommonToken)Match(input,142,Follow._142_in_importedTypeName5296); if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_142.Add(char_literal392);

				DebugLocation(565, 46);
				PushFollow(Follow._importedTypeNamePart_in_importedTypeName5300);
				type=importedTypeNamePart();
				PopFollow();
				if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_importedTypeNamePart.Add(type.Tree);


				{
				// AST REWRITE
				// elements: assem, type
				// token labels: 
				// rule labels: assem, type, retval
				// token list labels: 
				// rule list labels: 
				// wildcard labels: 
				if ( state.backtracking == 0 ) {
				retval.Tree = root_0;
				RewriteRuleSubtreeStream stream_assem=new RewriteRuleSubtreeStream(adaptor,"rule assem",assem!=null?assem.Tree:null);
				RewriteRuleSubtreeStream stream_type=new RewriteRuleSubtreeStream(adaptor,"rule type",type!=null?type.Tree:null);
				RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

				root_0 = (CommonTree)adaptor.Nil();
				// 565:68: -> ^( TYPENAME $assem $type)
				{
					DebugLocation(565, 71);
					// JavaScript.g3:565:71: ^( TYPENAME $assem $type)
					{
					CommonTree root_1 = (CommonTree)adaptor.Nil();
					DebugLocation(565, 73);
					root_1 = (CommonTree)adaptor.BecomeRoot((CommonTree)adaptor.Create(TYPENAME, "TYPENAME"), root_1);

					DebugLocation(565, 83);
					adaptor.AddChild(root_1, stream_assem.NextTree());
					DebugLocation(565, 90);
					adaptor.AddChild(root_1, stream_type.NextTree());

					adaptor.AddChild(root_0, root_1);
					}

				}

				retval.Tree = root_0;
				}
				}

				}
				break;
			case 2:
				DebugEnterAlt(2);
				// JavaScript.g3:566:7: Identifier
				{
				DebugLocation(566, 7);
				Identifier393=(CommonToken)Match(input,Identifier,Follow._Identifier_in_importedTypeName5320); if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_Identifier.Add(Identifier393);



				{
				// AST REWRITE
				// elements: Identifier
				// token labels: 
				// rule labels: retval
				// token list labels: 
				// rule list labels: 
				// wildcard labels: 
				if ( state.backtracking == 0 ) {
				retval.Tree = root_0;
				RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

				root_0 = (CommonTree)adaptor.Nil();
				// 566:18: -> ^( TYPENAME Identifier )
				{
					DebugLocation(566, 21);
					// JavaScript.g3:566:21: ^( TYPENAME Identifier )
					{
					CommonTree root_1 = (CommonTree)adaptor.Nil();
					DebugLocation(566, 23);
					root_1 = (CommonTree)adaptor.BecomeRoot((CommonTree)adaptor.Create(TYPENAME, "TYPENAME"), root_1);

					DebugLocation(566, 32);
					adaptor.AddChild(root_1, stream_Identifier.NextNode());

					adaptor.AddChild(root_0, root_1);
					}

				}

				retval.Tree = root_0;
				}
				}

				}
				break;
			case 3:
				DebugEnterAlt(3);
				// JavaScript.g3:567:7: GenericSignature
				{
				DebugLocation(567, 7);
				GenericSignature394=(CommonToken)Match(input,GenericSignature,Follow._GenericSignature_in_importedTypeName5336); if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_GenericSignature.Add(GenericSignature394);



				{
				// AST REWRITE
				// elements: GenericSignature
				// token labels: 
				// rule labels: retval
				// token list labels: 
				// rule list labels: 
				// wildcard labels: 
				if ( state.backtracking == 0 ) {
				retval.Tree = root_0;
				RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

				root_0 = (CommonTree)adaptor.Nil();
				// 567:24: -> ^( TYPENAME GenericSignature )
				{
					DebugLocation(567, 27);
					// JavaScript.g3:567:27: ^( TYPENAME GenericSignature )
					{
					CommonTree root_1 = (CommonTree)adaptor.Nil();
					DebugLocation(567, 29);
					root_1 = (CommonTree)adaptor.BecomeRoot((CommonTree)adaptor.Create(TYPENAME, "TYPENAME"), root_1);

					DebugLocation(567, 38);
					adaptor.AddChild(root_1, stream_GenericSignature.NextNode());

					adaptor.AddChild(root_0, root_1);
					}

				}

				retval.Tree = root_0;
				}
				}

				}
				break;

			}
			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("importedTypeName", 94);
			LeaveRule("importedTypeName", 94);
			Leave_importedTypeName();
			if (state.backtracking > 0) { Memoize(input, 94, importedTypeName_StartIndex); }
		}
		DebugLocation(568, 4);
		} finally { DebugExitRule(GrammarFileName, "importedTypeName"); }
		return retval;

	}
	// $ANTLR end "importedTypeName"

	public class importedAssemblyNamePart_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_importedAssemblyNamePart();
	partial void Leave_importedAssemblyNamePart();

	// $ANTLR start "importedAssemblyNamePart"
	// JavaScript.g3:570:1: importedAssemblyNamePart : Identifier ( '.' Identifier )* -> ^( TYPEPART ( Identifier )* ) ;
	[GrammarRule("importedAssemblyNamePart")]
	private JavaScriptParser.importedAssemblyNamePart_return importedAssemblyNamePart()
	{
		Enter_importedAssemblyNamePart();
		EnterRule("importedAssemblyNamePart", 95);
		TraceIn("importedAssemblyNamePart", 95);
		JavaScriptParser.importedAssemblyNamePart_return retval = new JavaScriptParser.importedAssemblyNamePart_return();
		retval.Start = (CommonToken)input.LT(1);
		int importedAssemblyNamePart_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken Identifier395=null;
		CommonToken char_literal396=null;
		CommonToken Identifier397=null;

		CommonTree Identifier395_tree=null;
		CommonTree char_literal396_tree=null;
		CommonTree Identifier397_tree=null;
		RewriteRuleITokenStream stream_Identifier=new RewriteRuleITokenStream(adaptor,"token Identifier");
		RewriteRuleITokenStream stream_138=new RewriteRuleITokenStream(adaptor,"token 138");

		try { DebugEnterRule(GrammarFileName, "importedAssemblyNamePart");
		DebugLocation(570, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 95)) { return retval; }
			// JavaScript.g3:571:5: ( Identifier ( '.' Identifier )* -> ^( TYPEPART ( Identifier )* ) )
			DebugEnterAlt(1);
			// JavaScript.g3:571:7: Identifier ( '.' Identifier )*
			{
			DebugLocation(571, 7);
			Identifier395=(CommonToken)Match(input,Identifier,Follow._Identifier_in_importedAssemblyNamePart5361); if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_Identifier.Add(Identifier395);

			DebugLocation(571, 18);
			// JavaScript.g3:571:18: ( '.' Identifier )*
			try { DebugEnterSubRule(253);
			while (true)
			{
				int alt253=2;
				try { DebugEnterDecision(253, decisionCanBacktrack[253]);
				int LA253_0 = input.LA(1);

				if ((LA253_0==138))
				{
					alt253=1;
				}


				} finally { DebugExitDecision(253); }
				switch ( alt253 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:571:19: '.' Identifier
					{
					DebugLocation(571, 19);
					char_literal396=(CommonToken)Match(input,138,Follow._138_in_importedAssemblyNamePart5364); if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_138.Add(char_literal396);

					DebugLocation(571, 23);
					Identifier397=(CommonToken)Match(input,Identifier,Follow._Identifier_in_importedAssemblyNamePart5366); if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_Identifier.Add(Identifier397);


					}
					break;

				default:
					goto loop253;
				}
			}

			loop253:
				;

			} finally { DebugExitSubRule(253); }



			{
			// AST REWRITE
			// elements: Identifier
			// token labels: 
			// rule labels: retval
			// token list labels: 
			// rule list labels: 
			// wildcard labels: 
			if ( state.backtracking == 0 ) {
			retval.Tree = root_0;
			RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

			root_0 = (CommonTree)adaptor.Nil();
			// 572:9: -> ^( TYPEPART ( Identifier )* )
			{
				DebugLocation(572, 12);
				// JavaScript.g3:572:12: ^( TYPEPART ( Identifier )* )
				{
				CommonTree root_1 = (CommonTree)adaptor.Nil();
				DebugLocation(572, 14);
				root_1 = (CommonTree)adaptor.BecomeRoot((CommonTree)adaptor.Create(TYPEPART, "TYPEPART"), root_1);

				DebugLocation(572, 23);
				// JavaScript.g3:572:23: ( Identifier )*
				while ( stream_Identifier.HasNext )
				{
					DebugLocation(572, 23);
					adaptor.AddChild(root_1, stream_Identifier.NextNode());

				}
				stream_Identifier.Reset();

				adaptor.AddChild(root_0, root_1);
				}

			}

			retval.Tree = root_0;
			}
			}

			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("importedAssemblyNamePart", 95);
			LeaveRule("importedAssemblyNamePart", 95);
			Leave_importedAssemblyNamePart();
			if (state.backtracking > 0) { Memoize(input, 95, importedAssemblyNamePart_StartIndex); }
		}
		DebugLocation(573, 4);
		} finally { DebugExitRule(GrammarFileName, "importedAssemblyNamePart"); }
		return retval;

	}
	// $ANTLR end "importedAssemblyNamePart"

	public class importedTypeNamePart_return : ParserRuleReturnScope<CommonToken>, IAstRuleReturnScope<CommonTree>
	{
		private CommonTree _tree;
		public CommonTree Tree { get { return _tree; } set { _tree = value; } }
	}

	partial void Enter_importedTypeNamePart();
	partial void Leave_importedTypeNamePart();

	// $ANTLR start "importedTypeNamePart"
	// JavaScript.g3:575:1: importedTypeNamePart : Identifier ( '.' Identifier )* ( '.' TypeNameIdentifier )? -> ^( TYPEPART ( Identifier )* ( TypeNameIdentifier )? ) ;
	[GrammarRule("importedTypeNamePart")]
	private JavaScriptParser.importedTypeNamePart_return importedTypeNamePart()
	{
		Enter_importedTypeNamePart();
		EnterRule("importedTypeNamePart", 96);
		TraceIn("importedTypeNamePart", 96);
		JavaScriptParser.importedTypeNamePart_return retval = new JavaScriptParser.importedTypeNamePart_return();
		retval.Start = (CommonToken)input.LT(1);
		int importedTypeNamePart_StartIndex = input.Index;
		CommonTree root_0 = null;

		CommonToken Identifier398=null;
		CommonToken char_literal399=null;
		CommonToken Identifier400=null;
		CommonToken char_literal401=null;
		CommonToken TypeNameIdentifier402=null;

		CommonTree Identifier398_tree=null;
		CommonTree char_literal399_tree=null;
		CommonTree Identifier400_tree=null;
		CommonTree char_literal401_tree=null;
		CommonTree TypeNameIdentifier402_tree=null;
		RewriteRuleITokenStream stream_Identifier=new RewriteRuleITokenStream(adaptor,"token Identifier");
		RewriteRuleITokenStream stream_138=new RewriteRuleITokenStream(adaptor,"token 138");
		RewriteRuleITokenStream stream_TypeNameIdentifier=new RewriteRuleITokenStream(adaptor,"token TypeNameIdentifier");

		try { DebugEnterRule(GrammarFileName, "importedTypeNamePart");
		DebugLocation(575, 4);
		try
		{
			if (state.backtracking > 0 && AlreadyParsedRule(input, 96)) { return retval; }
			// JavaScript.g3:576:5: ( Identifier ( '.' Identifier )* ( '.' TypeNameIdentifier )? -> ^( TYPEPART ( Identifier )* ( TypeNameIdentifier )? ) )
			DebugEnterAlt(1);
			// JavaScript.g3:576:7: Identifier ( '.' Identifier )* ( '.' TypeNameIdentifier )?
			{
			DebugLocation(576, 7);
			Identifier398=(CommonToken)Match(input,Identifier,Follow._Identifier_in_importedTypeNamePart5402); if (state.failed) return retval;
			if ( state.backtracking == 0 ) stream_Identifier.Add(Identifier398);

			DebugLocation(576, 18);
			// JavaScript.g3:576:18: ( '.' Identifier )*
			try { DebugEnterSubRule(254);
			while (true)
			{
				int alt254=2;
				try { DebugEnterDecision(254, decisionCanBacktrack[254]);
				int LA254_0 = input.LA(1);

				if ((LA254_0==138))
				{
					int LA254_1 = input.LA(2);

					if ((LA254_1==Identifier))
					{
						alt254=1;
					}


				}


				} finally { DebugExitDecision(254); }
				switch ( alt254 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:576:19: '.' Identifier
					{
					DebugLocation(576, 19);
					char_literal399=(CommonToken)Match(input,138,Follow._138_in_importedTypeNamePart5405); if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_138.Add(char_literal399);

					DebugLocation(576, 23);
					Identifier400=(CommonToken)Match(input,Identifier,Follow._Identifier_in_importedTypeNamePart5407); if (state.failed) return retval;
					if ( state.backtracking == 0 ) stream_Identifier.Add(Identifier400);


					}
					break;

				default:
					goto loop254;
				}
			}

			loop254:
				;

			} finally { DebugExitSubRule(254); }

			DebugLocation(576, 36);
			// JavaScript.g3:576:36: ( '.' TypeNameIdentifier )?
			int alt255=2;
			try { DebugEnterSubRule(255);
			try { DebugEnterDecision(255, decisionCanBacktrack[255]);
			int LA255_0 = input.LA(1);

			if ((LA255_0==138))
			{
				alt255=1;
			}
			} finally { DebugExitDecision(255); }
			switch (alt255)
			{
			case 1:
				DebugEnterAlt(1);
				// JavaScript.g3:576:37: '.' TypeNameIdentifier
				{
				DebugLocation(576, 37);
				char_literal401=(CommonToken)Match(input,138,Follow._138_in_importedTypeNamePart5412); if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_138.Add(char_literal401);

				DebugLocation(576, 41);
				TypeNameIdentifier402=(CommonToken)Match(input,TypeNameIdentifier,Follow._TypeNameIdentifier_in_importedTypeNamePart5414); if (state.failed) return retval;
				if ( state.backtracking == 0 ) stream_TypeNameIdentifier.Add(TypeNameIdentifier402);


				}
				break;

			}
			} finally { DebugExitSubRule(255); }



			{
			// AST REWRITE
			// elements: Identifier, TypeNameIdentifier
			// token labels: 
			// rule labels: retval
			// token list labels: 
			// rule list labels: 
			// wildcard labels: 
			if ( state.backtracking == 0 ) {
			retval.Tree = root_0;
			RewriteRuleSubtreeStream stream_retval=new RewriteRuleSubtreeStream(adaptor,"rule retval",retval!=null?retval.Tree:null);

			root_0 = (CommonTree)adaptor.Nil();
			// 577:9: -> ^( TYPEPART ( Identifier )* ( TypeNameIdentifier )? )
			{
				DebugLocation(577, 12);
				// JavaScript.g3:577:12: ^( TYPEPART ( Identifier )* ( TypeNameIdentifier )? )
				{
				CommonTree root_1 = (CommonTree)adaptor.Nil();
				DebugLocation(577, 14);
				root_1 = (CommonTree)adaptor.BecomeRoot((CommonTree)adaptor.Create(TYPEPART, "TYPEPART"), root_1);

				DebugLocation(577, 23);
				// JavaScript.g3:577:23: ( Identifier )*
				while ( stream_Identifier.HasNext )
				{
					DebugLocation(577, 23);
					adaptor.AddChild(root_1, stream_Identifier.NextNode());

				}
				stream_Identifier.Reset();
				DebugLocation(577, 35);
				// JavaScript.g3:577:35: ( TypeNameIdentifier )?
				if ( stream_TypeNameIdentifier.HasNext )
				{
					DebugLocation(577, 35);
					adaptor.AddChild(root_1, stream_TypeNameIdentifier.NextNode());

				}
				stream_TypeNameIdentifier.Reset();

				adaptor.AddChild(root_0, root_1);
				}

			}

			retval.Tree = root_0;
			}
			}

			}

			retval.Stop = (CommonToken)input.LT(-1);

			if ( state.backtracking == 0 ) {

			retval.Tree = (CommonTree)adaptor.RulePostProcessing(root_0);
			adaptor.SetTokenBoundaries(retval.Tree, retval.Start, retval.Stop);
			}
		}
		catch (RecognitionException re)
		{
			ReportError(re);
			Recover(input,re);
		retval.Tree = (CommonTree)adaptor.ErrorNode(input, retval.Start, input.LT(-1), re);

		}
		finally
		{
			TraceOut("importedTypeNamePart", 96);
			LeaveRule("importedTypeNamePart", 96);
			Leave_importedTypeNamePart();
			if (state.backtracking > 0) { Memoize(input, 96, importedTypeNamePart_StartIndex); }
		}
		DebugLocation(578, 4);
		} finally { DebugExitRule(GrammarFileName, "importedTypeNamePart"); }
		return retval;

	}
	// $ANTLR end "importedTypeNamePart"

	partial void Enter_synpred5_JavaScript_fragment();
	partial void Leave_synpred5_JavaScript_fragment();

	// $ANTLR start synpred5_JavaScript
	public void synpred5_JavaScript_fragment()
	{
		Enter_synpred5_JavaScript_fragment();
		EnterRule("synpred5_JavaScript_fragment", 101);
		TraceIn("synpred5_JavaScript_fragment", 101);
		try
		{
			// JavaScript.g3:74:7: ( functionDeclaration )
			DebugEnterAlt(1);
			// JavaScript.g3:74:7: functionDeclaration
			{
			DebugLocation(74, 7);
			PushFollow(Follow._functionDeclaration_in_synpred5_JavaScript421);
			functionDeclaration();
			PopFollow();
			if (state.failed) return;

			}

		}
		finally
		{
			TraceOut("synpred5_JavaScript_fragment", 101);
			LeaveRule("synpred5_JavaScript_fragment", 101);
			Leave_synpred5_JavaScript_fragment();
		}
	}
	// $ANTLR end synpred5_JavaScript

	partial void Enter_synpred9_JavaScript_fragment();
	partial void Leave_synpred9_JavaScript_fragment();

	// $ANTLR start synpred9_JavaScript
	public void synpred9_JavaScript_fragment()
	{
		Enter_synpred9_JavaScript_fragment();
		EnterRule("synpred9_JavaScript_fragment", 105);
		TraceIn("synpred9_JavaScript_fragment", 105);
		try
		{
			// JavaScript.g3:85:18: ( SkipSpace )
			DebugEnterAlt(1);
			// JavaScript.g3:85:18: SkipSpace
			{
			DebugLocation(85, 18);
			Match(input,SkipSpace,Follow._SkipSpace_in_synpred9_JavaScript510); if (state.failed) return;

			}

		}
		finally
		{
			TraceOut("synpred9_JavaScript_fragment", 105);
			LeaveRule("synpred9_JavaScript_fragment", 105);
			Leave_synpred9_JavaScript_fragment();
		}
	}
	// $ANTLR end synpred9_JavaScript

	partial void Enter_synpred22_JavaScript_fragment();
	partial void Leave_synpred22_JavaScript_fragment();

	// $ANTLR start synpred22_JavaScript
	public void synpred22_JavaScript_fragment()
	{
		Enter_synpred22_JavaScript_fragment();
		EnterRule("synpred22_JavaScript_fragment", 118);
		TraceIn("synpred22_JavaScript_fragment", 118);
		try
		{
			// JavaScript.g3:101:7: ( statementBlock )
			DebugEnterAlt(1);
			// JavaScript.g3:101:7: statementBlock
			{
			DebugLocation(101, 7);
			PushFollow(Follow._statementBlock_in_synpred22_JavaScript682);
			statementBlock();
			PopFollow();
			if (state.failed) return;

			}

		}
		finally
		{
			TraceOut("synpred22_JavaScript_fragment", 118);
			LeaveRule("synpred22_JavaScript_fragment", 118);
			Leave_synpred22_JavaScript_fragment();
		}
	}
	// $ANTLR end synpred22_JavaScript

	partial void Enter_synpred25_JavaScript_fragment();
	partial void Leave_synpred25_JavaScript_fragment();

	// $ANTLR start synpred25_JavaScript
	public void synpred25_JavaScript_fragment()
	{
		Enter_synpred25_JavaScript_fragment();
		EnterRule("synpred25_JavaScript_fragment", 121);
		TraceIn("synpred25_JavaScript_fragment", 121);
		try
		{
			// JavaScript.g3:104:7: ( expressionStatement )
			DebugEnterAlt(1);
			// JavaScript.g3:104:7: expressionStatement
			{
			DebugLocation(104, 7);
			PushFollow(Follow._expressionStatement_in_synpred25_JavaScript706);
			expressionStatement();
			PopFollow();
			if (state.failed) return;

			}

		}
		finally
		{
			TraceOut("synpred25_JavaScript_fragment", 121);
			LeaveRule("synpred25_JavaScript_fragment", 121);
			Leave_synpred25_JavaScript_fragment();
		}
	}
	// $ANTLR end synpred25_JavaScript

	partial void Enter_synpred32_JavaScript_fragment();
	partial void Leave_synpred32_JavaScript_fragment();

	// $ANTLR start synpred32_JavaScript
	public void synpred32_JavaScript_fragment()
	{
		Enter_synpred32_JavaScript_fragment();
		EnterRule("synpred32_JavaScript_fragment", 128);
		TraceIn("synpred32_JavaScript_fragment", 128);
		try
		{
			// JavaScript.g3:111:7: ( labelledStatement )
			DebugEnterAlt(1);
			// JavaScript.g3:111:7: labelledStatement
			{
			DebugLocation(111, 7);
			PushFollow(Follow._labelledStatement_in_synpred32_JavaScript762);
			labelledStatement();
			PopFollow();
			if (state.failed) return;

			}

		}
		finally
		{
			TraceOut("synpred32_JavaScript_fragment", 128);
			LeaveRule("synpred32_JavaScript_fragment", 128);
			Leave_synpred32_JavaScript_fragment();
		}
	}
	// $ANTLR end synpred32_JavaScript

	partial void Enter_synpred35_JavaScript_fragment();
	partial void Leave_synpred35_JavaScript_fragment();

	// $ANTLR start synpred35_JavaScript
	public void synpred35_JavaScript_fragment()
	{
		Enter_synpred35_JavaScript_fragment();
		EnterRule("synpred35_JavaScript_fragment", 131);
		TraceIn("synpred35_JavaScript_fragment", 131);
		try
		{
			// JavaScript.g3:118:11: ( SkipSpace )
			DebugEnterAlt(1);
			// JavaScript.g3:118:11: SkipSpace
			{
			DebugLocation(118, 11);
			Match(input,SkipSpace,Follow._SkipSpace_in_synpred35_JavaScript805); if (state.failed) return;

			}

		}
		finally
		{
			TraceOut("synpred35_JavaScript_fragment", 131);
			LeaveRule("synpred35_JavaScript_fragment", 131);
			Leave_synpred35_JavaScript_fragment();
		}
	}
	// $ANTLR end synpred35_JavaScript

	partial void Enter_synpred61_JavaScript_fragment();
	partial void Leave_synpred61_JavaScript_fragment();

	// $ANTLR start synpred61_JavaScript
	public void synpred61_JavaScript_fragment()
	{
		JavaScriptParser.statement_return els = default(JavaScriptParser.statement_return);

		Enter_synpred61_JavaScript_fragment();
		EnterRule("synpred61_JavaScript_fragment", 157);
		TraceIn("synpred61_JavaScript_fragment", 157);
		try
		{
			// JavaScript.g3:164:95: ( ( SkipSpace )* 'else' ( SkipSpace )* els= statement )
			DebugEnterAlt(1);
			// JavaScript.g3:164:95: ( SkipSpace )* 'else' ( SkipSpace )* els= statement
			{
			DebugLocation(164, 95);
			// JavaScript.g3:164:95: ( SkipSpace )*
			try { DebugEnterSubRule(269);
			while (true)
			{
				int alt269=2;
				try { DebugEnterDecision(269, decisionCanBacktrack[269]);
				int LA269_0 = input.LA(1);

				if ((LA269_0==SkipSpace))
				{
					alt269=1;
				}


				} finally { DebugExitDecision(269); }
				switch ( alt269 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:164:95: SkipSpace
					{
					DebugLocation(164, 95);
					Match(input,SkipSpace,Follow._SkipSpace_in_synpred61_JavaScript1210); if (state.failed) return;

					}
					break;

				default:
					goto loop269;
				}
			}

			loop269:
				;

			} finally { DebugExitSubRule(269); }

			DebugLocation(164, 106);
			Match(input,146,Follow._146_in_synpred61_JavaScript1213); if (state.failed) return;
			DebugLocation(164, 113);
			// JavaScript.g3:164:113: ( SkipSpace )*
			try { DebugEnterSubRule(270);
			while (true)
			{
				int alt270=2;
				try { DebugEnterDecision(270, decisionCanBacktrack[270]);
				int LA270_0 = input.LA(1);

				if ((LA270_0==SkipSpace))
				{
					alt270=1;
				}


				} finally { DebugExitDecision(270); }
				switch ( alt270 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:164:113: SkipSpace
					{
					DebugLocation(164, 113);
					Match(input,SkipSpace,Follow._SkipSpace_in_synpred61_JavaScript1215); if (state.failed) return;

					}
					break;

				default:
					goto loop270;
				}
			}

			loop270:
				;

			} finally { DebugExitSubRule(270); }

			DebugLocation(164, 127);
			PushFollow(Follow._statement_in_synpred61_JavaScript1220);
			els=statement();
			PopFollow();
			if (state.failed) return;

			}

		}
		finally
		{
			TraceOut("synpred61_JavaScript_fragment", 157);
			LeaveRule("synpred61_JavaScript_fragment", 157);
			Leave_synpred61_JavaScript_fragment();
		}
	}
	// $ANTLR end synpred61_JavaScript

	partial void Enter_synpred64_JavaScript_fragment();
	partial void Leave_synpred64_JavaScript_fragment();

	// $ANTLR start synpred64_JavaScript
	public void synpred64_JavaScript_fragment()
	{
		Enter_synpred64_JavaScript_fragment();
		EnterRule("synpred64_JavaScript_fragment", 160);
		TraceIn("synpred64_JavaScript_fragment", 160);
		try
		{
			// JavaScript.g3:171:7: ( forStatement )
			DebugEnterAlt(1);
			// JavaScript.g3:171:7: forStatement
			{
			DebugLocation(171, 7);
			PushFollow(Follow._forStatement_in_synpred64_JavaScript1279);
			forStatement();
			PopFollow();
			if (state.failed) return;

			}

		}
		finally
		{
			TraceOut("synpred64_JavaScript_fragment", 160);
			LeaveRule("synpred64_JavaScript_fragment", 160);
			Leave_synpred64_JavaScript_fragment();
		}
	}
	// $ANTLR end synpred64_JavaScript

	partial void Enter_synpred74_JavaScript_fragment();
	partial void Leave_synpred74_JavaScript_fragment();

	// $ANTLR start synpred74_JavaScript
	public void synpred74_JavaScript_fragment()
	{
		Enter_synpred74_JavaScript_fragment();
		EnterRule("synpred74_JavaScript_fragment", 170);
		TraceIn("synpred74_JavaScript_fragment", 170);
		try
		{
			// JavaScript.g3:186:28: ( SkipSpace )
			DebugEnterAlt(1);
			// JavaScript.g3:186:28: SkipSpace
			{
			DebugLocation(186, 28);
			Match(input,SkipSpace,Follow._SkipSpace_in_synpred74_JavaScript1437); if (state.failed) return;

			}

		}
		finally
		{
			TraceOut("synpred74_JavaScript_fragment", 170);
			LeaveRule("synpred74_JavaScript_fragment", 170);
			Leave_synpred74_JavaScript_fragment();
		}
	}
	// $ANTLR end synpred74_JavaScript

	partial void Enter_synpred77_JavaScript_fragment();
	partial void Leave_synpred77_JavaScript_fragment();

	// $ANTLR start synpred77_JavaScript
	public void synpred77_JavaScript_fragment()
	{
		Enter_synpred77_JavaScript_fragment();
		EnterRule("synpred77_JavaScript_fragment", 173);
		TraceIn("synpred77_JavaScript_fragment", 173);
		try
		{
			// JavaScript.g3:186:93: ( SkipSpace )
			DebugEnterAlt(1);
			// JavaScript.g3:186:93: SkipSpace
			{
			DebugLocation(186, 93);
			Match(input,SkipSpace,Follow._SkipSpace_in_synpred77_JavaScript1454); if (state.failed) return;

			}

		}
		finally
		{
			TraceOut("synpred77_JavaScript_fragment", 173);
			LeaveRule("synpred77_JavaScript_fragment", 173);
			Leave_synpred77_JavaScript_fragment();
		}
	}
	// $ANTLR end synpred77_JavaScript

	partial void Enter_synpred80_JavaScript_fragment();
	partial void Leave_synpred80_JavaScript_fragment();

	// $ANTLR start synpred80_JavaScript
	public void synpred80_JavaScript_fragment()
	{
		Enter_synpred80_JavaScript_fragment();
		EnterRule("synpred80_JavaScript_fragment", 176);
		TraceIn("synpred80_JavaScript_fragment", 176);
		try
		{
			// JavaScript.g3:186:148: ( SkipSpace )
			DebugEnterAlt(1);
			// JavaScript.g3:186:148: SkipSpace
			{
			DebugLocation(186, 148);
			Match(input,SkipSpace,Follow._SkipSpace_in_synpred80_JavaScript1471); if (state.failed) return;

			}

		}
		finally
		{
			TraceOut("synpred80_JavaScript_fragment", 176);
			LeaveRule("synpred80_JavaScript_fragment", 176);
			Leave_synpred80_JavaScript_fragment();
		}
	}
	// $ANTLR end synpred80_JavaScript

	partial void Enter_synpred121_JavaScript_fragment();
	partial void Leave_synpred121_JavaScript_fragment();

	// $ANTLR start synpred121_JavaScript
	public void synpred121_JavaScript_fragment()
	{
		Enter_synpred121_JavaScript_fragment();
		EnterRule("synpred121_JavaScript_fragment", 217);
		TraceIn("synpred121_JavaScript_fragment", 217);
		try
		{
			// JavaScript.g3:237:62: ( SkipSpace )
			DebugEnterAlt(1);
			// JavaScript.g3:237:62: SkipSpace
			{
			DebugLocation(237, 53);
			Match(input,SkipSpace,Follow._SkipSpace_in_synpred121_JavaScript1978); if (state.failed) return;

			}

		}
		finally
		{
			TraceOut("synpred121_JavaScript_fragment", 217);
			LeaveRule("synpred121_JavaScript_fragment", 217);
			Leave_synpred121_JavaScript_fragment();
		}
	}
	// $ANTLR end synpred121_JavaScript

	partial void Enter_synpred124_JavaScript_fragment();
	partial void Leave_synpred124_JavaScript_fragment();

	// $ANTLR start synpred124_JavaScript
	public void synpred124_JavaScript_fragment()
	{
		Enter_synpred124_JavaScript_fragment();
		EnterRule("synpred124_JavaScript_fragment", 220);
		TraceIn("synpred124_JavaScript_fragment", 220);
		try
		{
			// JavaScript.g3:241:42: ( SkipSpace )
			DebugEnterAlt(1);
			// JavaScript.g3:241:42: SkipSpace
			{
			DebugLocation(241, 33);
			Match(input,SkipSpace,Follow._SkipSpace_in_synpred124_JavaScript2008); if (state.failed) return;

			}

		}
		finally
		{
			TraceOut("synpred124_JavaScript_fragment", 220);
			LeaveRule("synpred124_JavaScript_fragment", 220);
			Leave_synpred124_JavaScript_fragment();
		}
	}
	// $ANTLR end synpred124_JavaScript

	partial void Enter_synpred144_JavaScript_fragment();
	partial void Leave_synpred144_JavaScript_fragment();

	// $ANTLR start synpred144_JavaScript
	public void synpred144_JavaScript_fragment()
	{
		Enter_synpred144_JavaScript_fragment();
		EnterRule("synpred144_JavaScript_fragment", 240);
		TraceIn("synpred144_JavaScript_fragment", 240);
		try
		{
			// JavaScript.g3:276:7: ( conditionalExpression )
			DebugEnterAlt(1);
			// JavaScript.g3:276:7: conditionalExpression
			{
			DebugLocation(276, 7);
			PushFollow(Follow._conditionalExpression_in_synpred144_JavaScript2336);
			conditionalExpression();
			PopFollow();
			if (state.failed) return;

			}

		}
		finally
		{
			TraceOut("synpred144_JavaScript_fragment", 240);
			LeaveRule("synpred144_JavaScript_fragment", 240);
			Leave_synpred144_JavaScript_fragment();
		}
	}
	// $ANTLR end synpred144_JavaScript

	partial void Enter_synpred147_JavaScript_fragment();
	partial void Leave_synpred147_JavaScript_fragment();

	// $ANTLR start synpred147_JavaScript
	public void synpred147_JavaScript_fragment()
	{
		Enter_synpred147_JavaScript_fragment();
		EnterRule("synpred147_JavaScript_fragment", 243);
		TraceIn("synpred147_JavaScript_fragment", 243);
		try
		{
			// JavaScript.g3:282:7: ( conditionalExpressionNoIn )
			DebugEnterAlt(1);
			// JavaScript.g3:282:7: conditionalExpressionNoIn
			{
			DebugLocation(282, 7);
			PushFollow(Follow._conditionalExpressionNoIn_in_synpred147_JavaScript2400);
			conditionalExpressionNoIn();
			PopFollow();
			if (state.failed) return;

			}

		}
		finally
		{
			TraceOut("synpred147_JavaScript_fragment", 243);
			LeaveRule("synpred147_JavaScript_fragment", 243);
			Leave_synpred147_JavaScript_fragment();
		}
	}
	// $ANTLR end synpred147_JavaScript

	partial void Enter_synpred161_JavaScript_fragment();
	partial void Leave_synpred161_JavaScript_fragment();

	// $ANTLR start synpred161_JavaScript
	public void synpred161_JavaScript_fragment()
	{
		Enter_synpred161_JavaScript_fragment();
		EnterRule("synpred161_JavaScript_fragment", 257);
		TraceIn("synpred161_JavaScript_fragment", 257);
		try
		{
			// JavaScript.g3:303:7: ( callExpression )
			DebugEnterAlt(1);
			// JavaScript.g3:303:7: callExpression
			{
			DebugLocation(303, 7);
			PushFollow(Follow._callExpression_in_synpred161_JavaScript2569);
			callExpression();
			PopFollow();
			if (state.failed) return;

			}

		}
		finally
		{
			TraceOut("synpred161_JavaScript_fragment", 257);
			LeaveRule("synpred161_JavaScript_fragment", 257);
			Leave_synpred161_JavaScript_fragment();
		}
	}
	// $ANTLR end synpred161_JavaScript

	partial void Enter_synpred162_JavaScript_fragment();
	partial void Leave_synpred162_JavaScript_fragment();

	// $ANTLR start synpred162_JavaScript
	public void synpred162_JavaScript_fragment()
	{
		Enter_synpred162_JavaScript_fragment();
		EnterRule("synpred162_JavaScript_fragment", 258);
		TraceIn("synpred162_JavaScript_fragment", 258);
		try
		{
			// JavaScript.g3:308:7: ( memberExpression )
			DebugEnterAlt(1);
			// JavaScript.g3:308:7: memberExpression
			{
			DebugLocation(308, 7);
			PushFollow(Follow._memberExpression_in_synpred162_JavaScript2594);
			memberExpression();
			PopFollow();
			if (state.failed) return;

			}

		}
		finally
		{
			TraceOut("synpred162_JavaScript_fragment", 258);
			LeaveRule("synpred162_JavaScript_fragment", 258);
			Leave_synpred162_JavaScript_fragment();
		}
	}
	// $ANTLR end synpred162_JavaScript

	partial void Enter_synpred191_JavaScript_fragment();
	partial void Leave_synpred191_JavaScript_fragment();

	// $ANTLR start synpred191_JavaScript
	public void synpred191_JavaScript_fragment()
	{
		JavaScriptParser.logicalORExpression_return cond = default(JavaScriptParser.logicalORExpression_return);
		JavaScriptParser.assignmentExpression_return tV = default(JavaScriptParser.assignmentExpression_return);
		JavaScriptParser.assignmentExpression_return fV = default(JavaScriptParser.assignmentExpression_return);

		Enter_synpred191_JavaScript_fragment();
		EnterRule("synpred191_JavaScript_fragment", 287);
		TraceIn("synpred191_JavaScript_fragment", 287);
		try
		{
			// JavaScript.g3:367:7: (cond= logicalORExpression ( SkipSpace )* '?' ( SkipSpace )* tV= assignmentExpression ( SkipSpace )* ':' ( SkipSpace )* fV= assignmentExpression )
			DebugEnterAlt(1);
			// JavaScript.g3:367:7: cond= logicalORExpression ( SkipSpace )* '?' ( SkipSpace )* tV= assignmentExpression ( SkipSpace )* ':' ( SkipSpace )* fV= assignmentExpression
			{
			DebugLocation(367, 11);
			PushFollow(Follow._logicalORExpression_in_synpred191_JavaScript3114);
			cond=logicalORExpression();
			PopFollow();
			if (state.failed) return;
			DebugLocation(367, 32);
			// JavaScript.g3:367:32: ( SkipSpace )*
			try { DebugEnterSubRule(292);
			while (true)
			{
				int alt292=2;
				try { DebugEnterDecision(292, decisionCanBacktrack[292]);
				int LA292_0 = input.LA(1);

				if ((LA292_0==SkipSpace))
				{
					alt292=1;
				}


				} finally { DebugExitDecision(292); }
				switch ( alt292 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:367:32: SkipSpace
					{
					DebugLocation(367, 32);
					Match(input,SkipSpace,Follow._SkipSpace_in_synpred191_JavaScript3116); if (state.failed) return;

					}
					break;

				default:
					goto loop292;
				}
			}

			loop292:
				;

			} finally { DebugExitSubRule(292); }

			DebugLocation(367, 43);
			Match(input,140,Follow._140_in_synpred191_JavaScript3119); if (state.failed) return;
			DebugLocation(367, 47);
			// JavaScript.g3:367:47: ( SkipSpace )*
			try { DebugEnterSubRule(293);
			while (true)
			{
				int alt293=2;
				try { DebugEnterDecision(293, decisionCanBacktrack[293]);
				int LA293_0 = input.LA(1);

				if ((LA293_0==SkipSpace))
				{
					alt293=1;
				}


				} finally { DebugExitDecision(293); }
				switch ( alt293 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:367:47: SkipSpace
					{
					DebugLocation(367, 47);
					Match(input,SkipSpace,Follow._SkipSpace_in_synpred191_JavaScript3121); if (state.failed) return;

					}
					break;

				default:
					goto loop293;
				}
			}

			loop293:
				;

			} finally { DebugExitSubRule(293); }

			DebugLocation(367, 60);
			PushFollow(Follow._assignmentExpression_in_synpred191_JavaScript3126);
			tV=assignmentExpression();
			PopFollow();
			if (state.failed) return;
			DebugLocation(367, 82);
			// JavaScript.g3:367:82: ( SkipSpace )*
			try { DebugEnterSubRule(294);
			while (true)
			{
				int alt294=2;
				try { DebugEnterDecision(294, decisionCanBacktrack[294]);
				int LA294_0 = input.LA(1);

				if ((LA294_0==SkipSpace))
				{
					alt294=1;
				}


				} finally { DebugExitDecision(294); }
				switch ( alt294 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:367:82: SkipSpace
					{
					DebugLocation(367, 82);
					Match(input,SkipSpace,Follow._SkipSpace_in_synpred191_JavaScript3128); if (state.failed) return;

					}
					break;

				default:
					goto loop294;
				}
			}

			loop294:
				;

			} finally { DebugExitSubRule(294); }

			DebugLocation(367, 93);
			Match(input,139,Follow._139_in_synpred191_JavaScript3131); if (state.failed) return;
			DebugLocation(367, 97);
			// JavaScript.g3:367:97: ( SkipSpace )*
			try { DebugEnterSubRule(295);
			while (true)
			{
				int alt295=2;
				try { DebugEnterDecision(295, decisionCanBacktrack[295]);
				int LA295_0 = input.LA(1);

				if ((LA295_0==SkipSpace))
				{
					alt295=1;
				}


				} finally { DebugExitDecision(295); }
				switch ( alt295 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:367:97: SkipSpace
					{
					DebugLocation(367, 97);
					Match(input,SkipSpace,Follow._SkipSpace_in_synpred191_JavaScript3133); if (state.failed) return;

					}
					break;

				default:
					goto loop295;
				}
			}

			loop295:
				;

			} finally { DebugExitSubRule(295); }

			DebugLocation(367, 110);
			PushFollow(Follow._assignmentExpression_in_synpred191_JavaScript3138);
			fV=assignmentExpression();
			PopFollow();
			if (state.failed) return;

			}

		}
		finally
		{
			TraceOut("synpred191_JavaScript_fragment", 287);
			LeaveRule("synpred191_JavaScript_fragment", 287);
			Leave_synpred191_JavaScript_fragment();
		}
	}
	// $ANTLR end synpred191_JavaScript

	partial void Enter_synpred196_JavaScript_fragment();
	partial void Leave_synpred196_JavaScript_fragment();

	// $ANTLR start synpred196_JavaScript
	public void synpred196_JavaScript_fragment()
	{
		JavaScriptParser.logicalORExpressionNoIn_return cond = default(JavaScriptParser.logicalORExpressionNoIn_return);
		JavaScriptParser.assignmentExpressionNoIn_return tV = default(JavaScriptParser.assignmentExpressionNoIn_return);
		JavaScriptParser.assignmentExpressionNoIn_return fV = default(JavaScriptParser.assignmentExpressionNoIn_return);

		Enter_synpred196_JavaScript_fragment();
		EnterRule("synpred196_JavaScript_fragment", 292);
		TraceIn("synpred196_JavaScript_fragment", 292);
		try
		{
			// JavaScript.g3:373:7: (cond= logicalORExpressionNoIn ( SkipSpace )* '?' ( SkipSpace )* tV= assignmentExpressionNoIn ( SkipSpace )* ':' ( SkipSpace )* fV= assignmentExpressionNoIn )
			DebugEnterAlt(1);
			// JavaScript.g3:373:7: cond= logicalORExpressionNoIn ( SkipSpace )* '?' ( SkipSpace )* tV= assignmentExpressionNoIn ( SkipSpace )* ':' ( SkipSpace )* fV= assignmentExpressionNoIn
			{
			DebugLocation(373, 11);
			PushFollow(Follow._logicalORExpressionNoIn_in_synpred196_JavaScript3188);
			cond=logicalORExpressionNoIn();
			PopFollow();
			if (state.failed) return;
			DebugLocation(373, 36);
			// JavaScript.g3:373:36: ( SkipSpace )*
			try { DebugEnterSubRule(296);
			while (true)
			{
				int alt296=2;
				try { DebugEnterDecision(296, decisionCanBacktrack[296]);
				int LA296_0 = input.LA(1);

				if ((LA296_0==SkipSpace))
				{
					alt296=1;
				}


				} finally { DebugExitDecision(296); }
				switch ( alt296 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:373:36: SkipSpace
					{
					DebugLocation(373, 36);
					Match(input,SkipSpace,Follow._SkipSpace_in_synpred196_JavaScript3190); if (state.failed) return;

					}
					break;

				default:
					goto loop296;
				}
			}

			loop296:
				;

			} finally { DebugExitSubRule(296); }

			DebugLocation(373, 47);
			Match(input,140,Follow._140_in_synpred196_JavaScript3193); if (state.failed) return;
			DebugLocation(373, 51);
			// JavaScript.g3:373:51: ( SkipSpace )*
			try { DebugEnterSubRule(297);
			while (true)
			{
				int alt297=2;
				try { DebugEnterDecision(297, decisionCanBacktrack[297]);
				int LA297_0 = input.LA(1);

				if ((LA297_0==SkipSpace))
				{
					alt297=1;
				}


				} finally { DebugExitDecision(297); }
				switch ( alt297 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:373:51: SkipSpace
					{
					DebugLocation(373, 51);
					Match(input,SkipSpace,Follow._SkipSpace_in_synpred196_JavaScript3195); if (state.failed) return;

					}
					break;

				default:
					goto loop297;
				}
			}

			loop297:
				;

			} finally { DebugExitSubRule(297); }

			DebugLocation(373, 64);
			PushFollow(Follow._assignmentExpressionNoIn_in_synpred196_JavaScript3200);
			tV=assignmentExpressionNoIn();
			PopFollow();
			if (state.failed) return;
			DebugLocation(373, 90);
			// JavaScript.g3:373:90: ( SkipSpace )*
			try { DebugEnterSubRule(298);
			while (true)
			{
				int alt298=2;
				try { DebugEnterDecision(298, decisionCanBacktrack[298]);
				int LA298_0 = input.LA(1);

				if ((LA298_0==SkipSpace))
				{
					alt298=1;
				}


				} finally { DebugExitDecision(298); }
				switch ( alt298 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:373:90: SkipSpace
					{
					DebugLocation(373, 90);
					Match(input,SkipSpace,Follow._SkipSpace_in_synpred196_JavaScript3202); if (state.failed) return;

					}
					break;

				default:
					goto loop298;
				}
			}

			loop298:
				;

			} finally { DebugExitSubRule(298); }

			DebugLocation(373, 101);
			Match(input,139,Follow._139_in_synpred196_JavaScript3205); if (state.failed) return;
			DebugLocation(373, 105);
			// JavaScript.g3:373:105: ( SkipSpace )*
			try { DebugEnterSubRule(299);
			while (true)
			{
				int alt299=2;
				try { DebugEnterDecision(299, decisionCanBacktrack[299]);
				int LA299_0 = input.LA(1);

				if ((LA299_0==SkipSpace))
				{
					alt299=1;
				}


				} finally { DebugExitDecision(299); }
				switch ( alt299 )
				{
				case 1:
					DebugEnterAlt(1);
					// JavaScript.g3:373:105: SkipSpace
					{
					DebugLocation(373, 105);
					Match(input,SkipSpace,Follow._SkipSpace_in_synpred196_JavaScript3207); if (state.failed) return;

					}
					break;

				default:
					goto loop299;
				}
			}

			loop299:
				;

			} finally { DebugExitSubRule(299); }

			DebugLocation(373, 118);
			PushFollow(Follow._assignmentExpressionNoIn_in_synpred196_JavaScript3212);
			fV=assignmentExpressionNoIn();
			PopFollow();
			if (state.failed) return;

			}

		}
		finally
		{
			TraceOut("synpred196_JavaScript_fragment", 292);
			LeaveRule("synpred196_JavaScript_fragment", 292);
			Leave_synpred196_JavaScript_fragment();
		}
	}
	// $ANTLR end synpred196_JavaScript

	partial void Enter_synpred277_JavaScript_fragment();
	partial void Leave_synpred277_JavaScript_fragment();

	// $ANTLR start synpred277_JavaScript
	public void synpred277_JavaScript_fragment()
	{
		CommonToken op1=null;
		CommonToken op2=null;

		Enter_synpred277_JavaScript_fragment();
		EnterRule("synpred277_JavaScript_fragment", 373);
		TraceIn("synpred277_JavaScript_fragment", 373);
		try
		{
			// JavaScript.g3:498:7: ( leftHandSideExpression (op1= PLUS_INC |op2= MINUS_INC ) )
			DebugEnterAlt(1);
			// JavaScript.g3:498:7: leftHandSideExpression (op1= PLUS_INC |op2= MINUS_INC )
			{
			DebugLocation(498, 7);
			PushFollow(Follow._leftHandSideExpression_in_synpred277_JavaScript4673);
			leftHandSideExpression();
			PopFollow();
			if (state.failed) return;
			DebugLocation(498, 30);
			// JavaScript.g3:498:30: (op1= PLUS_INC |op2= MINUS_INC )
			int alt334=2;
			try { DebugEnterSubRule(334);
			try { DebugEnterDecision(334, decisionCanBacktrack[334]);
			int LA334_0 = input.LA(1);

			if ((LA334_0==PLUS_INC))
			{
				alt334=1;
			}
			else if ((LA334_0==MINUS_INC))
			{
				alt334=2;
			}
			else
			{
				if (state.backtracking>0) {state.failed=true; return;}
				NoViableAltException nvae = new NoViableAltException("", 334, 0, input);

				DebugRecognitionException(nvae);
				throw nvae;
			}
			} finally { DebugExitDecision(334); }
			switch (alt334)
			{
			case 1:
				DebugEnterAlt(1);
				// JavaScript.g3:498:31: op1= PLUS_INC
				{
				DebugLocation(498, 34);
				op1=(CommonToken)Match(input,PLUS_INC,Follow._PLUS_INC_in_synpred277_JavaScript4678); if (state.failed) return;

				}
				break;
			case 2:
				DebugEnterAlt(2);
				// JavaScript.g3:498:46: op2= MINUS_INC
				{
				DebugLocation(498, 49);
				op2=(CommonToken)Match(input,MINUS_INC,Follow._MINUS_INC_in_synpred277_JavaScript4684); if (state.failed) return;

				}
				break;

			}
			} finally { DebugExitSubRule(334); }


			}

		}
		finally
		{
			TraceOut("synpred277_JavaScript_fragment", 373);
			LeaveRule("synpred277_JavaScript_fragment", 373);
			Leave_synpred277_JavaScript_fragment();
		}
	}
	// $ANTLR end synpred277_JavaScript

	partial void Enter_synpred286_JavaScript_fragment();
	partial void Leave_synpred286_JavaScript_fragment();

	// $ANTLR start synpred286_JavaScript
	public void synpred286_JavaScript_fragment()
	{
		Enter_synpred286_JavaScript_fragment();
		EnterRule("synpred286_JavaScript_fragment", 382);
		TraceIn("synpred286_JavaScript_fragment", 382);
		try
		{
			// JavaScript.g3:516:11: ( SkipSpace )
			DebugEnterAlt(1);
			// JavaScript.g3:516:11: SkipSpace
			{
			DebugLocation(516, 11);
			Match(input,SkipSpace,Follow._SkipSpace_in_synpred286_JavaScript4824); if (state.failed) return;

			}

		}
		finally
		{
			TraceOut("synpred286_JavaScript_fragment", 382);
			LeaveRule("synpred286_JavaScript_fragment", 382);
			Leave_synpred286_JavaScript_fragment();
		}
	}
	// $ANTLR end synpred286_JavaScript
	#endregion Rules

	#region Synpreds
	private bool EvaluatePredicate(System.Action fragment)
	{
		bool success = false;
		state.backtracking++;
		try { DebugBeginBacktrack(state.backtracking);
		int start = input.Mark();
		try
		{
			fragment();
		}
		catch ( RecognitionException re )
		{
			System.Console.Error.WriteLine("impossible: "+re);
		}
		success = !state.failed;
		input.Rewind(start);
		} finally { DebugEndBacktrack(state.backtracking, success); }
		state.backtracking--;
		state.failed=false;
		return success;
	}
	#endregion Synpreds


	#region DFA
	DFA4 dfa4;
	DFA5 dfa5;
	DFA17 dfa17;
	DFA16 dfa16;
	DFA22 dfa22;
	DFA27 dfa27;
	DFA32 dfa32;
	DFA35 dfa35;
	DFA38 dfa38;
	DFA41 dfa41;
	DFA87 dfa87;
	DFA99 dfa99;
	DFA103 dfa103;
	DFA102 dfa102;
	DFA117 dfa117;
	DFA126 dfa126;
	DFA129 dfa129;
	DFA132 dfa132;
	DFA135 dfa135;
	DFA136 dfa136;
	DFA138 dfa138;
	DFA140 dfa140;
	DFA146 dfa146;
	DFA153 dfa153;
	DFA152 dfa152;
	DFA159 dfa159;
	DFA164 dfa164;
	DFA169 dfa169;
	DFA172 dfa172;
	DFA175 dfa175;
	DFA178 dfa178;
	DFA181 dfa181;
	DFA184 dfa184;
	DFA187 dfa187;
	DFA190 dfa190;
	DFA193 dfa193;
	DFA196 dfa196;
	DFA199 dfa199;
	DFA202 dfa202;
	DFA205 dfa205;
	DFA208 dfa208;
	DFA211 dfa211;
	DFA214 dfa214;
	DFA217 dfa217;
	DFA220 dfa220;
	DFA224 dfa224;
	DFA233 dfa233;
	DFA232 dfa232;
	DFA241 dfa241;
	DFA238 dfa238;
	DFA245 dfa245;
	DFA250 dfa250;
	DFA249 dfa249;

	protected override void InitDFAs()
	{
		base.InitDFAs();
		dfa4 = new DFA4( this );
		dfa5 = new DFA5( this, SpecialStateTransition5 );
		dfa17 = new DFA17( this );
		dfa16 = new DFA16( this );
		dfa22 = new DFA22( this, SpecialStateTransition22 );
		dfa27 = new DFA27( this );
		dfa32 = new DFA32( this );
		dfa35 = new DFA35( this );
		dfa38 = new DFA38( this );
		dfa41 = new DFA41( this );
		dfa87 = new DFA87( this );
		dfa99 = new DFA99( this );
		dfa103 = new DFA103( this );
		dfa102 = new DFA102( this );
		dfa117 = new DFA117( this );
		dfa126 = new DFA126( this );
		dfa129 = new DFA129( this );
		dfa132 = new DFA132( this, SpecialStateTransition132 );
		dfa135 = new DFA135( this, SpecialStateTransition135 );
		dfa136 = new DFA136( this, SpecialStateTransition136 );
		dfa138 = new DFA138( this, SpecialStateTransition138 );
		dfa140 = new DFA140( this );
		dfa146 = new DFA146( this );
		dfa153 = new DFA153( this );
		dfa152 = new DFA152( this );
		dfa159 = new DFA159( this );
		dfa164 = new DFA164( this, SpecialStateTransition164 );
		dfa169 = new DFA169( this, SpecialStateTransition169 );
		dfa172 = new DFA172( this );
		dfa175 = new DFA175( this );
		dfa178 = new DFA178( this );
		dfa181 = new DFA181( this );
		dfa184 = new DFA184( this );
		dfa187 = new DFA187( this );
		dfa190 = new DFA190( this );
		dfa193 = new DFA193( this );
		dfa196 = new DFA196( this );
		dfa199 = new DFA199( this );
		dfa202 = new DFA202( this );
		dfa205 = new DFA205( this );
		dfa208 = new DFA208( this );
		dfa211 = new DFA211( this );
		dfa214 = new DFA214( this );
		dfa217 = new DFA217( this );
		dfa220 = new DFA220( this );
		dfa224 = new DFA224( this, SpecialStateTransition224 );
		dfa233 = new DFA233( this );
		dfa232 = new DFA232( this );
		dfa241 = new DFA241( this );
		dfa238 = new DFA238( this );
		dfa245 = new DFA245( this );
		dfa250 = new DFA250( this );
		dfa249 = new DFA249( this );
	}

	private class DFA4 : DFA
	{
		private const string DFA4_eotS =
			"\x4\xFFFF";
		private const string DFA4_eofS =
			"\x2\x2\x2\xFFFF";
		private const string DFA4_minS =
			"\x2\xC\x2\xFFFF";
		private const string DFA4_maxS =
			"\x2\x9A\x2\xFFFF";
		private const string DFA4_acceptS =
			"\x2\xFFFF\x1\x2\x1\x1";
		private const string DFA4_specialS =
			"\x4\xFFFF}>";
		private static readonly string[] DFA4_transitionS =
			{
				"\x1\x3\x5\xFFFF\x2\x3\x3\xFFFF\x1\x3\x2\xFFFF\x1\x3\x3\xFFFF\x1\x3\xA"+
				"\xFFFF\x1\x3\xD\xFFFF\x1\x3\x7\xFFFF\x1\x3\x7\xFFFF\x1\x3\x1\xFFFF\x1"+
				"\x3\x5\xFFFF\x1\x3\x2\xFFFF\x2\x3\x2\xFFFF\x1\x3\x1\xFFFF\x1\x3\x1\xFFFF"+
				"\x1\x3\x4\xFFFF\x1\x3\x7\xFFFF\x2\x3\x9\xFFFF\x1\x1\x3\x3\x1\xFFFF\x1"+
				"\x3\x2\xFFFF\x1\x3\x9\xFFFF\x2\x3\x2\xFFFF\x1\x3\x4\xFFFF\x1\x3\x3\xFFFF"+
				"\x1\x3\x1\xFFFF\x7\x3\x1\x2",
				"\x1\x3\x5\xFFFF\x2\x3\x3\xFFFF\x1\x3\x2\xFFFF\x1\x3\x3\xFFFF\x1\x3\xA"+
				"\xFFFF\x1\x3\xD\xFFFF\x1\x3\x7\xFFFF\x1\x3\x7\xFFFF\x1\x3\x1\xFFFF\x1"+
				"\x3\x5\xFFFF\x1\x3\x2\xFFFF\x2\x3\x2\xFFFF\x1\x3\x1\xFFFF\x1\x3\x1\xFFFF"+
				"\x1\x3\x4\xFFFF\x1\x3\x7\xFFFF\x2\x3\x9\xFFFF\x1\x1\x3\x3\x1\xFFFF\x1"+
				"\x3\x2\xFFFF\x1\x3\x9\xFFFF\x2\x3\x2\xFFFF\x1\x3\x4\xFFFF\x1\x3\x3\xFFFF"+
				"\x1\x3\x1\xFFFF\x7\x3\x1\x2",
				"",
				""
			};

		private static readonly short[] DFA4_eot = DFA.UnpackEncodedString(DFA4_eotS);
		private static readonly short[] DFA4_eof = DFA.UnpackEncodedString(DFA4_eofS);
		private static readonly char[] DFA4_min = DFA.UnpackEncodedStringToUnsignedChars(DFA4_minS);
		private static readonly char[] DFA4_max = DFA.UnpackEncodedStringToUnsignedChars(DFA4_maxS);
		private static readonly short[] DFA4_accept = DFA.UnpackEncodedString(DFA4_acceptS);
		private static readonly short[] DFA4_special = DFA.UnpackEncodedString(DFA4_specialS);
		private static readonly short[][] DFA4_transition;

		static DFA4()
		{
			int numStates = DFA4_transitionS.Length;
			DFA4_transition = new short[numStates][];
			for ( int i=0; i < numStates; i++ )
			{
				DFA4_transition[i] = DFA.UnpackEncodedString(DFA4_transitionS[i]);
			}
		}

		public DFA4( BaseRecognizer recognizer )
		{
			this.recognizer = recognizer;
			this.decisionNumber = 4;
			this.eot = DFA4_eot;
			this.eof = DFA4_eof;
			this.min = DFA4_min;
			this.max = DFA4_max;
			this.accept = DFA4_accept;
			this.special = DFA4_special;
			this.transition = DFA4_transition;
		}

		public override string Description { get { return "()* loopback of 69:21: ( ( SkipSpace )* sourceElement )*"; } }

		public override void Error(NoViableAltException nvae)
		{
			DebugRecognitionException(nvae);
		}
	}

	private class DFA5 : DFA
	{
		private const string DFA5_eotS =
			"\x19\xFFFF";
		private const string DFA5_eofS =
			"\x19\xFFFF";
		private const string DFA5_minS =
			"\x1\xC\x1\x0\x17\xFFFF";
		private const string DFA5_maxS =
			"\x1\x99\x1\x0\x17\xFFFF";
		private const string DFA5_acceptS =
			"\x2\xFFFF\x1\x2\x15\xFFFF\x1\x1";
		private const string DFA5_specialS =
			"\x1\xFFFF\x1\x0\x17\xFFFF}>";
		private static readonly string[] DFA5_transitionS =
			{
				"\x1\x2\x5\xFFFF\x2\x2\x3\xFFFF\x1\x2\x2\xFFFF\x1\x2\x3\xFFFF\x1\x2\xA"+
				"\xFFFF\x1\x2\xD\xFFFF\x1\x2\x7\xFFFF\x1\x2\x7\xFFFF\x1\x2\x1\xFFFF\x1"+
				"\x2\x5\xFFFF\x1\x2\x2\xFFFF\x2\x2\x2\xFFFF\x1\x2\x1\xFFFF\x1\x2\x1\xFFFF"+
				"\x1\x2\x4\xFFFF\x1\x2\x7\xFFFF\x2\x2\xA\xFFFF\x3\x2\x1\xFFFF\x1\x2\x2"+
				"\xFFFF\x1\x2\x9\xFFFF\x2\x2\x2\xFFFF\x1\x2\x4\xFFFF\x1\x2\x3\xFFFF\x1"+
				"\x2\x1\xFFFF\x1\x2\x1\x1\x5\x2",
				"\x1\xFFFF",
				"",
				"",
				"",
				"",
				"",
				"",
				"",
				"",
				"",
				"",
				"",
				"",
				"",
				"",
				"",
				"",
				"",
				"",
				"",
				"",
				"",
				"",
				""
			};

		private static readonly short[] DFA5_eot = DFA.UnpackEncodedString(DFA5_eotS);
		private static readonly short[] DFA5_eof = DFA.UnpackEncodedString(DFA5_eofS);
		private static readonly char[] DFA5_min = DFA.UnpackEncodedStringToUnsignedChars(DFA5_minS);
		private static readonly char[] DFA5_max = DFA.UnpackEncodedStringToUnsignedChars(DFA5_maxS);
		private static readonly short[] DFA5_accept = DFA.UnpackEncodedString(DFA5_acceptS);
		private static readonly short[] DFA5_special = DFA.UnpackEncodedString(DFA5_specialS);
		private static readonly short[][] DFA5_transition;

		static DFA5()
		{
			int numStates = DFA5_transitionS.Length;
			DFA5_transition = new short[numStates][];
			for ( int i=0; i < numStates; i++ )
			{
				DFA5_transition[i] = DFA.UnpackEncodedString(DFA5_transitionS[i]);
			}
		}

		public DFA5( BaseRecognizer recognizer, SpecialStateTransitionHandler specialStateTransition )
			: base(specialStateTransition)
		{
			this.recognizer = recognizer;
			this.decisionNumber = 5;
			this.eot = DFA5_eot;
			this.eof = DFA5_eof;
			this.min = DFA5_min;
			this.max = DFA5_max;
			this.accept = DFA5_accept;
			this.special = DFA5_special;
			this.transition = DFA5_transition;
		}

		public override string Description { get { return "73:1: sourceElement : ( functionDeclaration | statement );"; } }

		public override void Error(NoViableAltException nvae)
		{
			DebugRecognitionException(nvae);
		}
	}

	private int SpecialStateTransition5(DFA dfa, int s, IIntStream _input)
	{
		ITokenStream input = (ITokenStream)_input;
		int _s = s;
		switch (s)
		{
			case 0:
				int LA5_1 = input.LA(1);


				int index5_1 = input.Index;
				input.Rewind();
				s = -1;
				if ( (EvaluatePredicate(synpred5_JavaScript_fragment)) ) {s = 24;}

				else if ( (true) ) {s = 2;}


				input.Seek(index5_1);
				if ( s>=0 ) return s;
				break;
		}
		if (state.backtracking > 0) {state.failed=true; return -1;}
		NoViableAltException nvae = new NoViableAltException(dfa.Description, 5, _s, input);
		dfa.Error(nvae);
		throw nvae;
	}
	private class DFA17 : DFA
	{
		private const string DFA17_eotS =
			"\x4\xFFFF";
		private const string DFA17_eofS =
			"\x4\xFFFF";
		private const string DFA17_minS =
			"\x2\x3F\x2\xFFFF";
		private const string DFA17_maxS =
			"\x2\x89\x2\xFFFF";
		private const string DFA17_acceptS =
			"\x2\xFFFF\x1\x1\x1\x2";
		private const string DFA17_specialS =
			"\x4\xFFFF}>";
		private static readonly string[] DFA17_transitionS =
			{
				"\x1\x2\x32\xFFFF\x1\x1\x16\xFFFF\x1\x3",
				"\x1\x2\x32\xFFFF\x1\x1\x16\xFFFF\x1\x3",
				"",
				""
			};

		private static readonly short[] DFA17_eot = DFA.UnpackEncodedString(DFA17_eotS);
		private static readonly short[] DFA17_eof = DFA.UnpackEncodedString(DFA17_eofS);
		private static readonly char[] DFA17_min = DFA.UnpackEncodedStringToUnsignedChars(DFA17_minS);
		private static readonly char[] DFA17_max = DFA.UnpackEncodedStringToUnsignedChars(DFA17_maxS);
		private static readonly short[] DFA17_accept = DFA.UnpackEncodedString(DFA17_acceptS);
		private static readonly short[] DFA17_special = DFA.UnpackEncodedString(DFA17_specialS);
		private static readonly short[][] DFA17_transition;

		static DFA17()
		{
			int numStates = DFA17_transitionS.Length;
			DFA17_transition = new short[numStates][];
			for ( int i=0; i < numStates; i++ )
			{
				DFA17_transition[i] = DFA.UnpackEncodedString(DFA17_transitionS[i]);
			}
		}

		public DFA17( BaseRecognizer recognizer )
		{
			this.recognizer = recognizer;
			this.decisionNumber = 17;
			this.eot = DFA17_eot;
			this.eof = DFA17_eof;
			this.min = DFA17_min;
			this.max = DFA17_max;
			this.accept = DFA17_accept;
			this.special = DFA17_special;
			this.transition = DFA17_transition;
		}

		public override string Description { get { return "90:11: ( ( SkipSpace )* Identifier ( ( SkipSpace )* ',' ( SkipSpace )* Identifier )* )?"; } }

		public override void Error(NoViableAltException nvae)
		{
			DebugRecognitionException(nvae);
		}
	}

	private class DFA16 : DFA
	{
		private const string DFA16_eotS =
			"\x4\xFFFF";
		private const string DFA16_eofS =
			"\x4\xFFFF";
		private const string DFA16_minS =
			"\x2\x15\x2\xFFFF";
		private const string DFA16_maxS =
			"\x2\x89\x2\xFFFF";
		private const string DFA16_acceptS =
			"\x2\xFFFF\x1\x2\x1\x1";
		private const string DFA16_specialS =
			"\x4\xFFFF}>";
		private static readonly string[] DFA16_transitionS =
			{
				"\x1\x3\x5C\xFFFF\x1\x1\x16\xFFFF\x1\x2",
				"\x1\x3\x5C\xFFFF\x1\x1\x16\xFFFF\x1\x2",
				"",
				""
			};

		private static readonly short[] DFA16_eot = DFA.UnpackEncodedString(DFA16_eotS);
		private static readonly short[] DFA16_eof = DFA.UnpackEncodedString(DFA16_eofS);
		private static readonly char[] DFA16_min = DFA.UnpackEncodedStringToUnsignedChars(DFA16_minS);
		private static readonly char[] DFA16_max = DFA.UnpackEncodedStringToUnsignedChars(DFA16_maxS);
		private static readonly short[] DFA16_accept = DFA.UnpackEncodedString(DFA16_acceptS);
		private static readonly short[] DFA16_special = DFA.UnpackEncodedString(DFA16_specialS);
		private static readonly short[][] DFA16_transition;

		static DFA16()
		{
			int numStates = DFA16_transitionS.Length;
			DFA16_transition = new short[numStates][];
			for ( int i=0; i < numStates; i++ )
			{
				DFA16_transition[i] = DFA.UnpackEncodedString(DFA16_transitionS[i]);
			}
		}

		public DFA16( BaseRecognizer recognizer )
		{
			this.recognizer = recognizer;
			this.decisionNumber = 16;
			this.eot = DFA16_eot;
			this.eof = DFA16_eof;
			this.min = DFA16_min;
			this.max = DFA16_max;
			this.accept = DFA16_accept;
			this.special = DFA16_special;
			this.transition = DFA16_transition;
		}

		public override string Description { get { return "()* loopback of 90:34: ( ( SkipSpace )* ',' ( SkipSpace )* Identifier )*"; } }

		public override void Error(NoViableAltException nvae)
		{
			DebugRecognitionException(nvae);
		}
	}

	private class DFA22 : DFA
	{
		private const string DFA22_eotS =
			"\x1A\xFFFF";
		private const string DFA22_eofS =
			"\x1A\xFFFF";
		private const string DFA22_minS =
			"\x1\xC\x1\x0\x3\xFFFF\x1\x0\x14\xFFFF";
		private const string DFA22_maxS =
			"\x1\x99\x1\x0\x3\xFFFF\x1\x0\x14\xFFFF";
		private const string DFA22_acceptS =
			"\x2\xFFFF\x1\x2\x1\x3\x1\x4\x8\xFFFF\x1\x5\x1\x6\x2\xFFFF\x1\x7\x1\x8"+
			"\x1\x9\x1\xA\x1\xC\x1\xD\x1\xE\x1\x1\x1\xB";
		private const string DFA22_specialS =
			"\x1\xFFFF\x1\x0\x3\xFFFF\x1\x1\x14\xFFFF}>";
		private static readonly string[] DFA22_transitionS =
			{
				"\x1\x4\x5\xFFFF\x1\x12\x1\x4\x3\xFFFF\x1\x11\x2\xFFFF\x1\x4\x3\xFFFF"+
				"\x1\x4\xA\xFFFF\x1\x4\xD\xFFFF\x1\x4\x7\xFFFF\x1\x5\x7\xFFFF\x1\x4\x1"+
				"\xFFFF\x1\x4\x5\xFFFF\x1\x4\x2\xFFFF\x2\x4\x2\xFFFF\x1\x4\x1\xFFFF\x1"+
				"\x4\x1\xFFFF\x1\x4\x4\xFFFF\x1\x13\x7\xFFFF\x1\x4\x1\x3\xA\xFFFF\x2"+
				"\x4\x1\x16\x1\xFFFF\x1\x17\x2\xFFFF\x1\x4\x9\xFFFF\x1\x2\x1\x4\x2\xFFFF"+
				"\x1\x4\x4\xFFFF\x1\x4\x3\xFFFF\x1\xE\x1\xFFFF\x1\xE\x1\x4\x1\xD\x1\x15"+
				"\x1\xE\x1\x14\x1\x1",
				"\x1\xFFFF",
				"",
				"",
				"",
				"\x1\xFFFF",
				"",
				"",
				"",
				"",
				"",
				"",
				"",
				"",
				"",
				"",
				"",
				"",
				"",
				"",
				"",
				"",
				"",
				"",
				"",
				""
			};

		private static readonly short[] DFA22_eot = DFA.UnpackEncodedString(DFA22_eotS);
		private static readonly short[] DFA22_eof = DFA.UnpackEncodedString(DFA22_eofS);
		private static readonly char[] DFA22_min = DFA.UnpackEncodedStringToUnsignedChars(DFA22_minS);
		private static readonly char[] DFA22_max = DFA.UnpackEncodedStringToUnsignedChars(DFA22_maxS);
		private static readonly short[] DFA22_accept = DFA.UnpackEncodedString(DFA22_acceptS);
		private static readonly short[] DFA22_special = DFA.UnpackEncodedString(DFA22_specialS);
		private static readonly short[][] DFA22_transition;

		static DFA22()
		{
			int numStates = DFA22_transitionS.Length;
			DFA22_transition = new short[numStates][];
			for ( int i=0; i < numStates; i++ )
			{
				DFA22_transition[i] = DFA.UnpackEncodedString(DFA22_transitionS[i]);
			}
		}

		public DFA22( BaseRecognizer recognizer, SpecialStateTransitionHandler specialStateTransition )
			: base(specialStateTransition)
		{
			this.recognizer = recognizer;
			this.decisionNumber = 22;
			this.eot = DFA22_eot;
			this.eof = DFA22_eof;
			this.min = DFA22_min;
			this.max = DFA22_max;
			this.accept = DFA22_accept;
			this.special = DFA22_special;
			this.transition = DFA22_transition;
		}

		public override string Description { get { return "100:1: statement : ( statementBlock | variableStatement | emptyStatement | expressionStatement | ifStatement | iterationStatement | continueStatement | breakStatement | returnStatement | withStatement | labelledStatement | switchStatement | throwStatement | tryStatement );"; } }

		public override void Error(NoViableAltException nvae)
		{
			DebugRecognitionException(nvae);
		}
	}

	private int SpecialStateTransition22(DFA dfa, int s, IIntStream _input)
	{
		ITokenStream input = (ITokenStream)_input;
		int _s = s;
		switch (s)
		{
			case 0:
				int LA22_1 = input.LA(1);


				int index22_1 = input.Index;
				input.Rewind();
				s = -1;
				if ( (EvaluatePredicate(synpred22_JavaScript_fragment)) ) {s = 24;}

				else if ( (EvaluatePredicate(synpred25_JavaScript_fragment)) ) {s = 4;}


				input.Seek(index22_1);
				if ( s>=0 ) return s;
				break;
			case 1:
				int LA22_5 = input.LA(1);


				int index22_5 = input.Index;
				input.Rewind();
				s = -1;
				if ( (EvaluatePredicate(synpred25_JavaScript_fragment)) ) {s = 4;}

				else if ( (EvaluatePredicate(synpred32_JavaScript_fragment)) ) {s = 25;}


				input.Seek(index22_5);
				if ( s>=0 ) return s;
				break;
		}
		if (state.backtracking > 0) {state.failed=true; return -1;}
		NoViableAltException nvae = new NoViableAltException(dfa.Description, 22, _s, input);
		dfa.Error(nvae);
		throw nvae;
	}
	private class DFA27 : DFA
	{
		private const string DFA27_eotS =
			"\x4\xFFFF";
		private const string DFA27_eofS =
			"\x1\x2\x3\xFFFF";
		private const string DFA27_minS =
			"\x2\xC\x2\xFFFF";
		private const string DFA27_maxS =
			"\x2\x9A\x2\xFFFF";
		private const string DFA27_acceptS =
			"\x2\xFFFF\x1\x2\x1\x1";
		private const string DFA27_specialS =
			"\x4\xFFFF}>";
		private static readonly string[] DFA27_transitionS =
			{
				"\x1\x3\x5\xFFFF\x2\x3\x3\xFFFF\x1\x3\x2\xFFFF\x1\x3\x3\xFFFF\x1\x3\xA"+
				"\xFFFF\x1\x3\xD\xFFFF\x1\x3\x7\xFFFF\x1\x3\x7\xFFFF\x1\x3\x1\xFFFF\x1"+
				"\x3\x5\xFFFF\x1\x3\x2\xFFFF\x2\x3\x2\xFFFF\x1\x3\x1\xFFFF\x1\x3\x1\xFFFF"+
				"\x1\x3\x4\xFFFF\x1\x3\x7\xFFFF\x2\x3\x9\xFFFF\x1\x1\x3\x3\x1\xFFFF\x1"+
				"\x3\x2\xFFFF\x1\x3\x9\xFFFF\x2\x3\x2\xFFFF\x1\x3\x4\xFFFF\x1\x3\x1\xFFFF"+
				"\x2\x2\x1\x3\x1\xFFFF\x7\x3\x1\x2",
				"\x1\x3\x5\xFFFF\x2\x3\x3\xFFFF\x1\x3\x2\xFFFF\x1\x3\x3\xFFFF\x1\x3\xA"+
				"\xFFFF\x1\x3\xD\xFFFF\x1\x3\x7\xFFFF\x1\x3\x7\xFFFF\x1\x3\x1\xFFFF\x1"+
				"\x3\x5\xFFFF\x1\x3\x2\xFFFF\x2\x3\x2\xFFFF\x1\x3\x1\xFFFF\x1\x3\x1\xFFFF"+
				"\x1\x3\x4\xFFFF\x1\x3\x7\xFFFF\x2\x3\x9\xFFFF\x1\x1\x3\x3\x1\xFFFF\x1"+
				"\x3\x2\xFFFF\x1\x3\x9\xFFFF\x2\x3\x2\xFFFF\x1\x3\x4\xFFFF\x1\x3\x1\xFFFF"+
				"\x2\x2\x1\x3\x1\xFFFF\x7\x3\x1\x2",
				"",
				""
			};

		private static readonly short[] DFA27_eot = DFA.UnpackEncodedString(DFA27_eotS);
		private static readonly short[] DFA27_eof = DFA.UnpackEncodedString(DFA27_eofS);
		private static readonly char[] DFA27_min = DFA.UnpackEncodedStringToUnsignedChars(DFA27_minS);
		private static readonly char[] DFA27_max = DFA.UnpackEncodedStringToUnsignedChars(DFA27_maxS);
		private static readonly short[] DFA27_accept = DFA.UnpackEncodedString(DFA27_acceptS);
		private static readonly short[] DFA27_special = DFA.UnpackEncodedString(DFA27_specialS);
		private static readonly short[][] DFA27_transition;

		static DFA27()
		{
			int numStates = DFA27_transitionS.Length;
			DFA27_transition = new short[numStates][];
			for ( int i=0; i < numStates; i++ )
			{
				DFA27_transition[i] = DFA.UnpackEncodedString(DFA27_transitionS[i]);
			}
		}

		public DFA27( BaseRecognizer recognizer )
		{
			this.recognizer = recognizer;
			this.decisionNumber = 27;
			this.eot = DFA27_eot;
			this.eof = DFA27_eof;
			this.min = DFA27_min;
			this.max = DFA27_max;
			this.accept = DFA27_accept;
			this.special = DFA27_special;
			this.transition = DFA27_transition;
		}

		public override string Description { get { return "()* loopback of 123:17: ( ( SkipSpace )* statement )*"; } }

		public override void Error(NoViableAltException nvae)
		{
			DebugRecognitionException(nvae);
		}
	}

	private class DFA32 : DFA
	{
		private const string DFA32_eotS =
			"\x4\xFFFF";
		private const string DFA32_eofS =
			"\x4\xFFFF";
		private const string DFA32_minS =
			"\x2\x15\x2\xFFFF";
		private const string DFA32_maxS =
			"\x2\x72\x2\xFFFF";
		private const string DFA32_acceptS =
			"\x2\xFFFF\x1\x2\x1\x1";
		private const string DFA32_specialS =
			"\x4\xFFFF}>";
		private static readonly string[] DFA32_transitionS =
			{
				"\x1\x3\x52\xFFFF\x1\x2\x9\xFFFF\x1\x1",
				"\x1\x3\x52\xFFFF\x1\x2\x9\xFFFF\x1\x1",
				"",
				""
			};

		private static readonly short[] DFA32_eot = DFA.UnpackEncodedString(DFA32_eotS);
		private static readonly short[] DFA32_eof = DFA.UnpackEncodedString(DFA32_eofS);
		private static readonly char[] DFA32_min = DFA.UnpackEncodedStringToUnsignedChars(DFA32_minS);
		private static readonly char[] DFA32_max = DFA.UnpackEncodedStringToUnsignedChars(DFA32_maxS);
		private static readonly short[] DFA32_accept = DFA.UnpackEncodedString(DFA32_acceptS);
		private static readonly short[] DFA32_special = DFA.UnpackEncodedString(DFA32_specialS);
		private static readonly short[][] DFA32_transition;

		static DFA32()
		{
			int numStates = DFA32_transitionS.Length;
			DFA32_transition = new short[numStates][];
			for ( int i=0; i < numStates; i++ )
			{
				DFA32_transition[i] = DFA.UnpackEncodedString(DFA32_transitionS[i]);
			}
		}

		public DFA32( BaseRecognizer recognizer )
		{
			this.recognizer = recognizer;
			this.decisionNumber = 32;
			this.eot = DFA32_eot;
			this.eof = DFA32_eof;
			this.min = DFA32_min;
			this.max = DFA32_max;
			this.accept = DFA32_accept;
			this.special = DFA32_special;
			this.transition = DFA32_transition;
		}

		public override string Description { get { return "()* loopback of 131:27: ( ( SkipSpace )* ',' ( SkipSpace )* variableDeclaration )*"; } }

		public override void Error(NoViableAltException nvae)
		{
			DebugRecognitionException(nvae);
		}
	}

	private class DFA35 : DFA
	{
		private const string DFA35_eotS =
			"\x4\xFFFF";
		private const string DFA35_eofS =
			"\x1\x2\x3\xFFFF";
		private const string DFA35_minS =
			"\x2\x15\x2\xFFFF";
		private const string DFA35_maxS =
			"\x2\x72\x2\xFFFF";
		private const string DFA35_acceptS =
			"\x2\xFFFF\x1\x2\x1\x1";
		private const string DFA35_specialS =
			"\x4\xFFFF}>";
		private static readonly string[] DFA35_transitionS =
			{
				"\x1\x3\x52\xFFFF\x1\x2\x9\xFFFF\x1\x1",
				"\x1\x3\x52\xFFFF\x1\x2\x9\xFFFF\x1\x1",
				"",
				""
			};

		private static readonly short[] DFA35_eot = DFA.UnpackEncodedString(DFA35_eotS);
		private static readonly short[] DFA35_eof = DFA.UnpackEncodedString(DFA35_eofS);
		private static readonly char[] DFA35_min = DFA.UnpackEncodedStringToUnsignedChars(DFA35_minS);
		private static readonly char[] DFA35_max = DFA.UnpackEncodedStringToUnsignedChars(DFA35_maxS);
		private static readonly short[] DFA35_accept = DFA.UnpackEncodedString(DFA35_acceptS);
		private static readonly short[] DFA35_special = DFA.UnpackEncodedString(DFA35_specialS);
		private static readonly short[][] DFA35_transition;

		static DFA35()
		{
			int numStates = DFA35_transitionS.Length;
			DFA35_transition = new short[numStates][];
			for ( int i=0; i < numStates; i++ )
			{
				DFA35_transition[i] = DFA.UnpackEncodedString(DFA35_transitionS[i]);
			}
		}

		public DFA35( BaseRecognizer recognizer )
		{
			this.recognizer = recognizer;
			this.decisionNumber = 35;
			this.eot = DFA35_eot;
			this.eof = DFA35_eof;
			this.min = DFA35_min;
			this.max = DFA35_max;
			this.accept = DFA35_accept;
			this.special = DFA35_special;
			this.transition = DFA35_transition;
		}

		public override string Description { get { return "()* loopback of 135:31: ( ( SkipSpace )* ',' ( SkipSpace )* variableDeclarationNoIn )*"; } }

		public override void Error(NoViableAltException nvae)
		{
			DebugRecognitionException(nvae);
		}
	}

	private class DFA38 : DFA
	{
		private const string DFA38_eotS =
			"\x5\xFFFF";
		private const string DFA38_eofS =
			"\x1\xFFFF\x1\x3\x3\xFFFF";
		private const string DFA38_minS =
			"\x1\x3F\x2\x8\x2\xFFFF";
		private const string DFA38_maxS =
			"\x1\x3F\x2\x72\x2\xFFFF";
		private const string DFA38_acceptS =
			"\x3\xFFFF\x1\x1\x1\x2";
		private const string DFA38_specialS =
			"\x5\xFFFF}>";
		private static readonly string[] DFA38_transitionS =
			{
				"\x1\x1",
				"\x1\x4\xC\xFFFF\x1\x3\x52\xFFFF\x1\x3\x9\xFFFF\x1\x2",
				"\x1\x4\xC\xFFFF\x1\x3\x52\xFFFF\x1\x3\x9\xFFFF\x1\x2",
				"",
				""
			};

		private static readonly short[] DFA38_eot = DFA.UnpackEncodedString(DFA38_eotS);
		private static readonly short[] DFA38_eof = DFA.UnpackEncodedString(DFA38_eofS);
		private static readonly char[] DFA38_min = DFA.UnpackEncodedStringToUnsignedChars(DFA38_minS);
		private static readonly char[] DFA38_max = DFA.UnpackEncodedStringToUnsignedChars(DFA38_maxS);
		private static readonly short[] DFA38_accept = DFA.UnpackEncodedString(DFA38_acceptS);
		private static readonly short[] DFA38_special = DFA.UnpackEncodedString(DFA38_specialS);
		private static readonly short[][] DFA38_transition;

		static DFA38()
		{
			int numStates = DFA38_transitionS.Length;
			DFA38_transition = new short[numStates][];
			for ( int i=0; i < numStates; i++ )
			{
				DFA38_transition[i] = DFA.UnpackEncodedString(DFA38_transitionS[i]);
			}
		}

		public DFA38( BaseRecognizer recognizer )
		{
			this.recognizer = recognizer;
			this.decisionNumber = 38;
			this.eot = DFA38_eot;
			this.eof = DFA38_eof;
			this.min = DFA38_min;
			this.max = DFA38_max;
			this.accept = DFA38_accept;
			this.special = DFA38_special;
			this.transition = DFA38_transition;
		}

		public override string Description { get { return "138:1: variableDeclaration : ( Identifier |lhs= Identifier ( SkipSpace )* op= assignmentOnlyOperator ( SkipSpace )* rhs= assignmentExpression -> ^( BINARY_EXPR $lhs $op $rhs) );"; } }

		public override void Error(NoViableAltException nvae)
		{
			DebugRecognitionException(nvae);
		}
	}

	private class DFA41 : DFA
	{
		private const string DFA41_eotS =
			"\x5\xFFFF";
		private const string DFA41_eofS =
			"\x1\xFFFF\x1\x3\x3\xFFFF";
		private const string DFA41_minS =
			"\x1\x3F\x2\x8\x2\xFFFF";
		private const string DFA41_maxS =
			"\x1\x3F\x2\x72\x2\xFFFF";
		private const string DFA41_acceptS =
			"\x3\xFFFF\x1\x1\x1\x2";
		private const string DFA41_specialS =
			"\x5\xFFFF}>";
		private static readonly string[] DFA41_transitionS =
			{
				"\x1\x1",
				"\x1\x4\xC\xFFFF\x1\x3\x22\xFFFF\x1\x3\x2F\xFFFF\x1\x3\x9\xFFFF\x1\x2",
				"\x1\x4\xC\xFFFF\x1\x3\x22\xFFFF\x1\x3\x2F\xFFFF\x1\x3\x9\xFFFF\x1\x2",
				"",
				""
			};

		private static readonly short[] DFA41_eot = DFA.UnpackEncodedString(DFA41_eotS);
		private static readonly short[] DFA41_eof = DFA.UnpackEncodedString(DFA41_eofS);
		private static readonly char[] DFA41_min = DFA.UnpackEncodedStringToUnsignedChars(DFA41_minS);
		private static readonly char[] DFA41_max = DFA.UnpackEncodedStringToUnsignedChars(DFA41_maxS);
		private static readonly short[] DFA41_accept = DFA.UnpackEncodedString(DFA41_acceptS);
		private static readonly short[] DFA41_special = DFA.UnpackEncodedString(DFA41_specialS);
		private static readonly short[][] DFA41_transition;

		static DFA41()
		{
			int numStates = DFA41_transitionS.Length;
			DFA41_transition = new short[numStates][];
			for ( int i=0; i < numStates; i++ )
			{
				DFA41_transition[i] = DFA.UnpackEncodedString(DFA41_transitionS[i]);
			}
		}

		public DFA41( BaseRecognizer recognizer )
		{
			this.recognizer = recognizer;
			this.decisionNumber = 41;
			this.eot = DFA41_eot;
			this.eof = DFA41_eof;
			this.min = DFA41_min;
			this.max = DFA41_max;
			this.accept = DFA41_accept;
			this.special = DFA41_special;
			this.transition = DFA41_transition;
		}

		public override string Description { get { return "144:1: variableDeclarationNoIn : ( Identifier |lhs= Identifier ( SkipSpace )* op= assignmentOnlyOperator ( SkipSpace )* rhs= assignmentExpressionNoIn -> ^( BINARY_EXPR $lhs $op $rhs) );"; } }

		public override void Error(NoViableAltException nvae)
		{
			DebugRecognitionException(nvae);
		}
	}

	private class DFA87 : DFA
	{
		private const string DFA87_eotS =
			"\x5\xFFFF";
		private const string DFA87_eofS =
			"\x5\xFFFF";
		private const string DFA87_minS =
			"\x1\x5F\x2\xC\x2\xFFFF";
		private const string DFA87_maxS =
			"\x1\x5F\x2\x99\x2\xFFFF";
		private const string DFA87_acceptS =
			"\x3\xFFFF\x1\x1\x1\x2";
		private const string DFA87_specialS =
			"\x5\xFFFF}>";
		private static readonly string[] DFA87_transitionS =
			{
				"\x1\x1",
				"\x1\x3\x6\xFFFF\x1\x3\x6\xFFFF\x1\x3\x3\xFFFF\x1\x3\xA\xFFFF\x1\x3\xD"+
				"\xFFFF\x1\x3\x7\xFFFF\x1\x3\x7\xFFFF\x1\x3\x1\xFFFF\x1\x3\x5\xFFFF\x1"+
				"\x3\x2\xFFFF\x2\x3\x2\xFFFF\x1\x3\x1\xFFFF\x1\x3\x1\xFFFF\x1\x3\xC\xFFFF"+
				"\x1\x3\x1\x4\x9\xFFFF\x1\x2\x2\x3\x5\xFFFF\x1\x3\xA\xFFFF\x1\x3\x2\xFFFF"+
				"\x1\x3\x4\xFFFF\x1\x3\x6\xFFFF\x1\x3\x4\xFFFF\x1\x3",
				"\x1\x3\x6\xFFFF\x1\x3\x6\xFFFF\x1\x3\x3\xFFFF\x1\x3\xA\xFFFF\x1\x3\xD"+
				"\xFFFF\x1\x3\x7\xFFFF\x1\x3\x7\xFFFF\x1\x3\x1\xFFFF\x1\x3\x5\xFFFF\x1"+
				"\x3\x2\xFFFF\x2\x3\x2\xFFFF\x1\x3\x1\xFFFF\x1\x3\x1\xFFFF\x1\x3\xC\xFFFF"+
				"\x1\x3\x1\x4\x9\xFFFF\x1\x2\x2\x3\x5\xFFFF\x1\x3\xA\xFFFF\x1\x3\x2\xFFFF"+
				"\x1\x3\x4\xFFFF\x1\x3\x6\xFFFF\x1\x3\x4\xFFFF\x1\x3",
				"",
				""
			};

		private static readonly short[] DFA87_eot = DFA.UnpackEncodedString(DFA87_eotS);
		private static readonly short[] DFA87_eof = DFA.UnpackEncodedString(DFA87_eofS);
		private static readonly char[] DFA87_min = DFA.UnpackEncodedStringToUnsignedChars(DFA87_minS);
		private static readonly char[] DFA87_max = DFA.UnpackEncodedStringToUnsignedChars(DFA87_maxS);
		private static readonly short[] DFA87_accept = DFA.UnpackEncodedString(DFA87_acceptS);
		private static readonly short[] DFA87_special = DFA.UnpackEncodedString(DFA87_specialS);
		private static readonly short[][] DFA87_transition;

		static DFA87()
		{
			int numStates = DFA87_transitionS.Length;
			DFA87_transition = new short[numStates][];
			for ( int i=0; i < numStates; i++ )
			{
				DFA87_transition[i] = DFA.UnpackEncodedString(DFA87_transitionS[i]);
			}
		}

		public DFA87( BaseRecognizer recognizer )
		{
			this.recognizer = recognizer;
			this.decisionNumber = 87;
			this.eot = DFA87_eot;
			this.eof = DFA87_eof;
			this.min = DFA87_min;
			this.max = DFA87_max;
			this.accept = DFA87_accept;
			this.special = DFA87_special;
			this.transition = DFA87_transition;
		}

		public override string Description { get { return "213:1: returnStatement : ( RETURN ( SkipSpace )* exp= expression ( SkipSpace )* SEMI -> ^( RETURN_STATEMENT $exp) | RETURN ( SkipSpace )* SEMI -> ^( RETURN_STATEMENT ) );"; } }

		public override void Error(NoViableAltException nvae)
		{
			DebugRecognitionException(nvae);
		}
	}

	private class DFA99 : DFA
	{
		private const string DFA99_eotS =
			"\x4\xFFFF";
		private const string DFA99_eofS =
			"\x4\xFFFF";
		private const string DFA99_minS =
			"\x2\x72\x2\xFFFF";
		private const string DFA99_maxS =
			"\x2\x9A\x2\xFFFF";
		private const string DFA99_acceptS =
			"\x2\xFFFF\x1\x2\x1\x1";
		private const string DFA99_specialS =
			"\x4\xFFFF}>";
		private static readonly string[] DFA99_transitionS =
			{
				"\x1\x1\x1C\xFFFF\x1\x3\x1\x2\x9\xFFFF\x1\x2",
				"\x1\x1\x1C\xFFFF\x1\x3\x1\x2\x9\xFFFF\x1\x2",
				"",
				""
			};

		private static readonly short[] DFA99_eot = DFA.UnpackEncodedString(DFA99_eotS);
		private static readonly short[] DFA99_eof = DFA.UnpackEncodedString(DFA99_eofS);
		private static readonly char[] DFA99_min = DFA.UnpackEncodedStringToUnsignedChars(DFA99_minS);
		private static readonly char[] DFA99_max = DFA.UnpackEncodedStringToUnsignedChars(DFA99_maxS);
		private static readonly short[] DFA99_accept = DFA.UnpackEncodedString(DFA99_acceptS);
		private static readonly short[] DFA99_special = DFA.UnpackEncodedString(DFA99_specialS);
		private static readonly short[][] DFA99_transition;

		static DFA99()
		{
			int numStates = DFA99_transitionS.Length;
			DFA99_transition = new short[numStates][];
			for ( int i=0; i < numStates; i++ )
			{
				DFA99_transition[i] = DFA.UnpackEncodedString(DFA99_transitionS[i]);
			}
		}

		public DFA99( BaseRecognizer recognizer )
		{
			this.recognizer = recognizer;
			this.decisionNumber = 99;
			this.eot = DFA99_eot;
			this.eof = DFA99_eof;
			this.min = DFA99_min;
			this.max = DFA99_max;
			this.accept = DFA99_accept;
			this.special = DFA99_special;
			this.transition = DFA99_transition;
		}

		public override string Description { get { return "()* loopback of 233:11: ( ( SkipSpace )* caseClause )*"; } }

		public override void Error(NoViableAltException nvae)
		{
			DebugRecognitionException(nvae);
		}
	}

	private class DFA103 : DFA
	{
		private const string DFA103_eotS =
			"\x4\xFFFF";
		private const string DFA103_eofS =
			"\x4\xFFFF";
		private const string DFA103_minS =
			"\x2\x72\x2\xFFFF";
		private const string DFA103_maxS =
			"\x2\x9A\x2\xFFFF";
		private const string DFA103_acceptS =
			"\x2\xFFFF\x1\x1\x1\x2";
		private const string DFA103_specialS =
			"\x4\xFFFF}>";
		private static readonly string[] DFA103_transitionS =
			{
				"\x1\x1\x1D\xFFFF\x1\x2\x9\xFFFF\x1\x3",
				"\x1\x1\x1D\xFFFF\x1\x2\x9\xFFFF\x1\x3",
				"",
				""
			};

		private static readonly short[] DFA103_eot = DFA.UnpackEncodedString(DFA103_eotS);
		private static readonly short[] DFA103_eof = DFA.UnpackEncodedString(DFA103_eofS);
		private static readonly char[] DFA103_min = DFA.UnpackEncodedStringToUnsignedChars(DFA103_minS);
		private static readonly char[] DFA103_max = DFA.UnpackEncodedStringToUnsignedChars(DFA103_maxS);
		private static readonly short[] DFA103_accept = DFA.UnpackEncodedString(DFA103_acceptS);
		private static readonly short[] DFA103_special = DFA.UnpackEncodedString(DFA103_specialS);
		private static readonly short[][] DFA103_transition;

		static DFA103()
		{
			int numStates = DFA103_transitionS.Length;
			DFA103_transition = new short[numStates][];
			for ( int i=0; i < numStates; i++ )
			{
				DFA103_transition[i] = DFA.UnpackEncodedString(DFA103_transitionS[i]);
			}
		}

		public DFA103( BaseRecognizer recognizer )
		{
			this.recognizer = recognizer;
			this.decisionNumber = 103;
			this.eot = DFA103_eot;
			this.eof = DFA103_eof;
			this.min = DFA103_min;
			this.max = DFA103_max;
			this.accept = DFA103_accept;
			this.special = DFA103_special;
			this.transition = DFA103_transition;
		}

		public override string Description { get { return "233:37: ( ( SkipSpace )* defaultClause ( ( SkipSpace )* caseClause )* )?"; } }

		public override void Error(NoViableAltException nvae)
		{
			DebugRecognitionException(nvae);
		}
	}

	private class DFA102 : DFA
	{
		private const string DFA102_eotS =
			"\x4\xFFFF";
		private const string DFA102_eofS =
			"\x4\xFFFF";
		private const string DFA102_minS =
			"\x2\x72\x2\xFFFF";
		private const string DFA102_maxS =
			"\x2\x9A\x2\xFFFF";
		private const string DFA102_acceptS =
			"\x2\xFFFF\x1\x2\x1\x1";
		private const string DFA102_specialS =
			"\x4\xFFFF}>";
		private static readonly string[] DFA102_transitionS =
			{
				"\x1\x1\x1C\xFFFF\x1\x3\xA\xFFFF\x1\x2",
				"\x1\x1\x1C\xFFFF\x1\x3\xA\xFFFF\x1\x2",
				"",
				""
			};

		private static readonly short[] DFA102_eot = DFA.UnpackEncodedString(DFA102_eotS);
		private static readonly short[] DFA102_eof = DFA.UnpackEncodedString(DFA102_eofS);
		private static readonly char[] DFA102_min = DFA.UnpackEncodedStringToUnsignedChars(DFA102_minS);
		private static readonly char[] DFA102_max = DFA.UnpackEncodedStringToUnsignedChars(DFA102_maxS);
		private static readonly short[] DFA102_accept = DFA.UnpackEncodedString(DFA102_acceptS);
		private static readonly short[] DFA102_special = DFA.UnpackEncodedString(DFA102_specialS);
		private static readonly short[][] DFA102_transition;

		static DFA102()
		{
			int numStates = DFA102_transitionS.Length;
			DFA102_transition = new short[numStates][];
			for ( int i=0; i < numStates; i++ )
			{
				DFA102_transition[i] = DFA.UnpackEncodedString(DFA102_transitionS[i]);
			}
		}

		public DFA102( BaseRecognizer recognizer )
		{
			this.recognizer = recognizer;
			this.decisionNumber = 102;
			this.eot = DFA102_eot;
			this.eof = DFA102_eof;
			this.min = DFA102_min;
			this.max = DFA102_max;
			this.accept = DFA102_accept;
			this.special = DFA102_special;
			this.transition = DFA102_transition;
		}

		public override string Description { get { return "()* loopback of 233:64: ( ( SkipSpace )* caseClause )*"; } }

		public override void Error(NoViableAltException nvae)
		{
			DebugRecognitionException(nvae);
		}
	}

	private class DFA117 : DFA
	{
		private const string DFA117_eotS =
			"\x4\xFFFF";
		private const string DFA117_eofS =
			"\x2\x3\x2\xFFFF";
		private const string DFA117_minS =
			"\x2\xC\x2\xFFFF";
		private const string DFA117_maxS =
			"\x2\x9A\x2\xFFFF";
		private const string DFA117_acceptS =
			"\x2\xFFFF\x1\x1\x1\x2";
		private const string DFA117_specialS =
			"\x4\xFFFF}>";
		private static readonly string[] DFA117_transitionS =
			{
				"\x1\x3\x5\xFFFF\x2\x3\x3\xFFFF\x1\x3\x2\xFFFF\x1\x3\x3\xFFFF\x1\x3\xA"+
				"\xFFFF\x1\x3\x1\x2\xC\xFFFF\x1\x3\x7\xFFFF\x1\x3\x7\xFFFF\x1\x3\x1\xFFFF"+
				"\x1\x3\x5\xFFFF\x1\x3\x2\xFFFF\x2\x3\x2\xFFFF\x1\x3\x1\xFFFF\x1\x3\x1"+
				"\xFFFF\x1\x3\x4\xFFFF\x1\x3\x7\xFFFF\x2\x3\x9\xFFFF\x1\x1\x3\x3\x1\xFFFF"+
				"\x1\x3\x2\xFFFF\x1\x3\x9\xFFFF\x2\x3\x2\xFFFF\x1\x3\x4\xFFFF\x1\x3\x1"+
				"\xFFFF\xC\x3",
				"\x1\x3\x5\xFFFF\x2\x3\x3\xFFFF\x1\x3\x2\xFFFF\x1\x3\x3\xFFFF\x1\x3\xA"+
				"\xFFFF\x1\x3\x1\x2\xC\xFFFF\x1\x3\x7\xFFFF\x1\x3\x7\xFFFF\x1\x3\x1\xFFFF"+
				"\x1\x3\x5\xFFFF\x1\x3\x2\xFFFF\x2\x3\x2\xFFFF\x1\x3\x1\xFFFF\x1\x3\x1"+
				"\xFFFF\x1\x3\x4\xFFFF\x1\x3\x7\xFFFF\x2\x3\x9\xFFFF\x1\x1\x3\x3\x1\xFFFF"+
				"\x1\x3\x2\xFFFF\x1\x3\x9\xFFFF\x2\x3\x2\xFFFF\x1\x3\x4\xFFFF\x1\x3\x1"+
				"\xFFFF\xC\x3",
				"",
				""
			};

		private static readonly short[] DFA117_eot = DFA.UnpackEncodedString(DFA117_eotS);
		private static readonly short[] DFA117_eof = DFA.UnpackEncodedString(DFA117_eofS);
		private static readonly char[] DFA117_min = DFA.UnpackEncodedStringToUnsignedChars(DFA117_minS);
		private static readonly char[] DFA117_max = DFA.UnpackEncodedStringToUnsignedChars(DFA117_maxS);
		private static readonly short[] DFA117_accept = DFA.UnpackEncodedString(DFA117_acceptS);
		private static readonly short[] DFA117_special = DFA.UnpackEncodedString(DFA117_specialS);
		private static readonly short[][] DFA117_transition;

		static DFA117()
		{
			int numStates = DFA117_transitionS.Length;
			DFA117_transition = new short[numStates][];
			for ( int i=0; i < numStates; i++ )
			{
				DFA117_transition[i] = DFA.UnpackEncodedString(DFA117_transitionS[i]);
			}
		}

		public DFA117( BaseRecognizer recognizer )
		{
			this.recognizer = recognizer;
			this.decisionNumber = 117;
			this.eot = DFA117_eot;
			this.eof = DFA117_eof;
			this.min = DFA117_min;
			this.max = DFA117_max;
			this.accept = DFA117_accept;
			this.special = DFA117_special;
			this.transition = DFA117_transition;
		}

		public override string Description { get { return "250:90: ( ( SkipSpace )* fin= finallyClause )?"; } }

		public override void Error(NoViableAltException nvae)
		{
			DebugRecognitionException(nvae);
		}
	}

	private class DFA126 : DFA
	{
		private const string DFA126_eotS =
			"\x4\xFFFF";
		private const string DFA126_eofS =
			"\x1\x2\x3\xFFFF";
		private const string DFA126_minS =
			"\x2\x15\x2\xFFFF";
		private const string DFA126_maxS =
			"\x2\x8E\x2\xFFFF";
		private const string DFA126_acceptS =
			"\x2\xFFFF\x1\x2\x1\x1";
		private const string DFA126_specialS =
			"\x4\xFFFF}>";
		private static readonly string[] DFA126_transitionS =
			{
				"\x1\x3\x52\xFFFF\x1\x2\x9\xFFFF\x1\x1\x16\xFFFF\x1\x2\x1\xFFFF\x1\x2"+
				"\x2\xFFFF\x1\x2",
				"\x1\x3\x52\xFFFF\x1\x2\x9\xFFFF\x1\x1\x16\xFFFF\x1\x2\x1\xFFFF\x1\x2"+
				"\x2\xFFFF\x1\x2",
				"",
				""
			};

		private static readonly short[] DFA126_eot = DFA.UnpackEncodedString(DFA126_eotS);
		private static readonly short[] DFA126_eof = DFA.UnpackEncodedString(DFA126_eofS);
		private static readonly char[] DFA126_min = DFA.UnpackEncodedStringToUnsignedChars(DFA126_minS);
		private static readonly char[] DFA126_max = DFA.UnpackEncodedStringToUnsignedChars(DFA126_maxS);
		private static readonly short[] DFA126_accept = DFA.UnpackEncodedString(DFA126_acceptS);
		private static readonly short[] DFA126_special = DFA.UnpackEncodedString(DFA126_specialS);
		private static readonly short[][] DFA126_transition;

		static DFA126()
		{
			int numStates = DFA126_transitionS.Length;
			DFA126_transition = new short[numStates][];
			for ( int i=0; i < numStates; i++ )
			{
				DFA126_transition[i] = DFA.UnpackEncodedString(DFA126_transitionS[i]);
			}
		}

		public DFA126( BaseRecognizer recognizer )
		{
			this.recognizer = recognizer;
			this.decisionNumber = 126;
			this.eot = DFA126_eot;
			this.eof = DFA126_eof;
			this.min = DFA126_min;
			this.max = DFA126_max;
			this.accept = DFA126_accept;
			this.special = DFA126_special;
			this.transition = DFA126_transition;
		}

		public override string Description { get { return "()* loopback of 266:28: ( ( SkipSpace )* ',' ( SkipSpace )* assignmentExpression )*"; } }

		public override void Error(NoViableAltException nvae)
		{
			DebugRecognitionException(nvae);
		}
	}

	private class DFA129 : DFA
	{
		private const string DFA129_eotS =
			"\x4\xFFFF";
		private const string DFA129_eofS =
			"\x1\x2\x3\xFFFF";
		private const string DFA129_minS =
			"\x2\x15\x2\xFFFF";
		private const string DFA129_maxS =
			"\x2\x72\x2\xFFFF";
		private const string DFA129_acceptS =
			"\x2\xFFFF\x1\x2\x1\x1";
		private const string DFA129_specialS =
			"\x4\xFFFF}>";
		private static readonly string[] DFA129_transitionS =
			{
				"\x1\x3\x52\xFFFF\x1\x2\x9\xFFFF\x1\x1",
				"\x1\x3\x52\xFFFF\x1\x2\x9\xFFFF\x1\x1",
				"",
				""
			};

		private static readonly short[] DFA129_eot = DFA.UnpackEncodedString(DFA129_eotS);
		private static readonly short[] DFA129_eof = DFA.UnpackEncodedString(DFA129_eofS);
		private static readonly char[] DFA129_min = DFA.UnpackEncodedStringToUnsignedChars(DFA129_minS);
		private static readonly char[] DFA129_max = DFA.UnpackEncodedStringToUnsignedChars(DFA129_maxS);
		private static readonly short[] DFA129_accept = DFA.UnpackEncodedString(DFA129_acceptS);
		private static readonly short[] DFA129_special = DFA.UnpackEncodedString(DFA129_specialS);
		private static readonly short[][] DFA129_transition;

		static DFA129()
		{
			int numStates = DFA129_transitionS.Length;
			DFA129_transition = new short[numStates][];
			for ( int i=0; i < numStates; i++ )
			{
				DFA129_transition[i] = DFA.UnpackEncodedString(DFA129_transitionS[i]);
			}
		}

		public DFA129( BaseRecognizer recognizer )
		{
			this.recognizer = recognizer;
			this.decisionNumber = 129;
			this.eot = DFA129_eot;
			this.eof = DFA129_eof;
			this.min = DFA129_min;
			this.max = DFA129_max;
			this.accept = DFA129_accept;
			this.special = DFA129_special;
			this.transition = DFA129_transition;
		}

		public override string Description { get { return "()* loopback of 271:32: ( ( SkipSpace )* ',' ( SkipSpace )* assignmentExpressionNoIn )*"; } }

		public override void Error(NoViableAltException nvae)
		{
			DebugRecognitionException(nvae);
		}
	}

	private class DFA132 : DFA
	{
		private const string DFA132_eotS =
			"\xC\xFFFF";
		private const string DFA132_eofS =
			"\xC\xFFFF";
		private const string DFA132_minS =
			"\x1\xC\x9\x0\x2\xFFFF";
		private const string DFA132_maxS =
			"\x1\x99\x9\x0\x2\xFFFF";
		private const string DFA132_acceptS =
			"\xA\xFFFF\x1\x1\x1\x2";
		private const string DFA132_specialS =
			"\x1\xFFFF\x1\x0\x1\x1\x1\x2\x1\x3\x1\x4\x1\x5\x1\x6\x1\x7\x1\x8\x2\xFFFF}>";
		private static readonly string[] DFA132_transitionS =
			{
				"\x1\xA\x6\xFFFF\x1\x4\x6\xFFFF\x1\xA\x3\xFFFF\x1\xA\xA\xFFFF\x1\x4\xD"+
				"\xFFFF\x1\x3\x7\xFFFF\x1\x2\x7\xFFFF\x1\xA\x1\xFFFF\x1\xA\x5\xFFFF\x1"+
				"\x9\x2\xFFFF\x1\xA\x1\x4\x2\xFFFF\x1\x4\x1\xFFFF\x1\xA\x1\xFFFF\x1\xA"+
				"\xC\xFFFF\x1\x4\xB\xFFFF\x1\x4\x1\x1\x5\xFFFF\x1\xA\xA\xFFFF\x1\xA\x2"+
				"\xFFFF\x1\x7\x4\xFFFF\x1\x5\x6\xFFFF\x1\x8\x4\xFFFF\x1\x6",
				"\x1\xFFFF",
				"\x1\xFFFF",
				"\x1\xFFFF",
				"\x1\xFFFF",
				"\x1\xFFFF",
				"\x1\xFFFF",
				"\x1\xFFFF",
				"\x1\xFFFF",
				"\x1\xFFFF",
				"",
				""
			};

		private static readonly short[] DFA132_eot = DFA.UnpackEncodedString(DFA132_eotS);
		private static readonly short[] DFA132_eof = DFA.UnpackEncodedString(DFA132_eofS);
		private static readonly char[] DFA132_min = DFA.UnpackEncodedStringToUnsignedChars(DFA132_minS);
		private static readonly char[] DFA132_max = DFA.UnpackEncodedStringToUnsignedChars(DFA132_maxS);
		private static readonly short[] DFA132_accept = DFA.UnpackEncodedString(DFA132_acceptS);
		private static readonly short[] DFA132_special = DFA.UnpackEncodedString(DFA132_specialS);
		private static readonly short[][] DFA132_transition;

		static DFA132()
		{
			int numStates = DFA132_transitionS.Length;
			DFA132_transition = new short[numStates][];
			for ( int i=0; i < numStates; i++ )
			{
				DFA132_transition[i] = DFA.UnpackEncodedString(DFA132_transitionS[i]);
			}
		}

		public DFA132( BaseRecognizer recognizer, SpecialStateTransitionHandler specialStateTransition )
			: base(specialStateTransition)
		{
			this.recognizer = recognizer;
			this.decisionNumber = 132;
			this.eot = DFA132_eot;
			this.eof = DFA132_eof;
			this.min = DFA132_min;
			this.max = DFA132_max;
			this.accept = DFA132_accept;
			this.special = DFA132_special;
			this.transition = DFA132_transition;
		}

		public override string Description { get { return "275:1: assignmentExpression : ( conditionalExpression |lhs= leftHandSideExpression ( SkipSpace )* op= assignmentOperator ( SkipSpace )* rhs= assignmentExpression -> ^( BINARY_EXPR $op $lhs $rhs) );"; } }

		public override void Error(NoViableAltException nvae)
		{
			DebugRecognitionException(nvae);
		}
	}

	private int SpecialStateTransition132(DFA dfa, int s, IIntStream _input)
	{
		ITokenStream input = (ITokenStream)_input;
		int _s = s;
		switch (s)
		{
			case 0:
				int LA132_1 = input.LA(1);


				int index132_1 = input.Index;
				input.Rewind();
				s = -1;
				if ( (EvaluatePredicate(synpred144_JavaScript_fragment)) ) {s = 10;}

				else if ( (true) ) {s = 11;}


				input.Seek(index132_1);
				if ( s>=0 ) return s;
				break;
			case 1:
				int LA132_2 = input.LA(1);


				int index132_2 = input.Index;
				input.Rewind();
				s = -1;
				if ( (EvaluatePredicate(synpred144_JavaScript_fragment)) ) {s = 10;}

				else if ( (true) ) {s = 11;}


				input.Seek(index132_2);
				if ( s>=0 ) return s;
				break;
			case 2:
				int LA132_3 = input.LA(1);


				int index132_3 = input.Index;
				input.Rewind();
				s = -1;
				if ( (EvaluatePredicate(synpred144_JavaScript_fragment)) ) {s = 10;}

				else if ( (true) ) {s = 11;}


				input.Seek(index132_3);
				if ( s>=0 ) return s;
				break;
			case 3:
				int LA132_4 = input.LA(1);


				int index132_4 = input.Index;
				input.Rewind();
				s = -1;
				if ( (EvaluatePredicate(synpred144_JavaScript_fragment)) ) {s = 10;}

				else if ( (true) ) {s = 11;}


				input.Seek(index132_4);
				if ( s>=0 ) return s;
				break;
			case 4:
				int LA132_5 = input.LA(1);


				int index132_5 = input.Index;
				input.Rewind();
				s = -1;
				if ( (EvaluatePredicate(synpred144_JavaScript_fragment)) ) {s = 10;}

				else if ( (true) ) {s = 11;}


				input.Seek(index132_5);
				if ( s>=0 ) return s;
				break;
			case 5:
				int LA132_6 = input.LA(1);


				int index132_6 = input.Index;
				input.Rewind();
				s = -1;
				if ( (EvaluatePredicate(synpred144_JavaScript_fragment)) ) {s = 10;}

				else if ( (true) ) {s = 11;}


				input.Seek(index132_6);
				if ( s>=0 ) return s;
				break;
			case 6:
				int LA132_7 = input.LA(1);


				int index132_7 = input.Index;
				input.Rewind();
				s = -1;
				if ( (EvaluatePredicate(synpred144_JavaScript_fragment)) ) {s = 10;}

				else if ( (true) ) {s = 11;}


				input.Seek(index132_7);
				if ( s>=0 ) return s;
				break;
			case 7:
				int LA132_8 = input.LA(1);


				int index132_8 = input.Index;
				input.Rewind();
				s = -1;
				if ( (EvaluatePredicate(synpred144_JavaScript_fragment)) ) {s = 10;}

				else if ( (true) ) {s = 11;}


				input.Seek(index132_8);
				if ( s>=0 ) return s;
				break;
			case 8:
				int LA132_9 = input.LA(1);


				int index132_9 = input.Index;
				input.Rewind();
				s = -1;
				if ( (EvaluatePredicate(synpred144_JavaScript_fragment)) ) {s = 10;}

				else if ( (true) ) {s = 11;}


				input.Seek(index132_9);
				if ( s>=0 ) return s;
				break;
		}
		if (state.backtracking > 0) {state.failed=true; return -1;}
		NoViableAltException nvae = new NoViableAltException(dfa.Description, 132, _s, input);
		dfa.Error(nvae);
		throw nvae;
	}
	private class DFA135 : DFA
	{
		private const string DFA135_eotS =
			"\xC\xFFFF";
		private const string DFA135_eofS =
			"\xC\xFFFF";
		private const string DFA135_minS =
			"\x1\xC\x9\x0\x2\xFFFF";
		private const string DFA135_maxS =
			"\x1\x99\x9\x0\x2\xFFFF";
		private const string DFA135_acceptS =
			"\xA\xFFFF\x1\x1\x1\x2";
		private const string DFA135_specialS =
			"\x1\xFFFF\x1\x0\x1\x1\x1\x2\x1\x3\x1\x4\x1\x5\x1\x6\x1\x7\x1\x8\x2\xFFFF}>";
		private static readonly string[] DFA135_transitionS =
			{
				"\x1\xA\x6\xFFFF\x1\x4\x6\xFFFF\x1\xA\x3\xFFFF\x1\xA\xA\xFFFF\x1\x4\xD"+
				"\xFFFF\x1\x3\x7\xFFFF\x1\x2\x7\xFFFF\x1\xA\x1\xFFFF\x1\xA\x5\xFFFF\x1"+
				"\x9\x2\xFFFF\x1\xA\x1\x4\x2\xFFFF\x1\x4\x1\xFFFF\x1\xA\x1\xFFFF\x1\xA"+
				"\xC\xFFFF\x1\x4\xB\xFFFF\x1\x4\x1\x1\x5\xFFFF\x1\xA\xA\xFFFF\x1\xA\x2"+
				"\xFFFF\x1\x7\x4\xFFFF\x1\x5\x6\xFFFF\x1\x8\x4\xFFFF\x1\x6",
				"\x1\xFFFF",
				"\x1\xFFFF",
				"\x1\xFFFF",
				"\x1\xFFFF",
				"\x1\xFFFF",
				"\x1\xFFFF",
				"\x1\xFFFF",
				"\x1\xFFFF",
				"\x1\xFFFF",
				"",
				""
			};

		private static readonly short[] DFA135_eot = DFA.UnpackEncodedString(DFA135_eotS);
		private static readonly short[] DFA135_eof = DFA.UnpackEncodedString(DFA135_eofS);
		private static readonly char[] DFA135_min = DFA.UnpackEncodedStringToUnsignedChars(DFA135_minS);
		private static readonly char[] DFA135_max = DFA.UnpackEncodedStringToUnsignedChars(DFA135_maxS);
		private static readonly short[] DFA135_accept = DFA.UnpackEncodedString(DFA135_acceptS);
		private static readonly short[] DFA135_special = DFA.UnpackEncodedString(DFA135_specialS);
		private static readonly short[][] DFA135_transition;

		static DFA135()
		{
			int numStates = DFA135_transitionS.Length;
			DFA135_transition = new short[numStates][];
			for ( int i=0; i < numStates; i++ )
			{
				DFA135_transition[i] = DFA.UnpackEncodedString(DFA135_transitionS[i]);
			}
		}

		public DFA135( BaseRecognizer recognizer, SpecialStateTransitionHandler specialStateTransition )
			: base(specialStateTransition)
		{
			this.recognizer = recognizer;
			this.decisionNumber = 135;
			this.eot = DFA135_eot;
			this.eof = DFA135_eof;
			this.min = DFA135_min;
			this.max = DFA135_max;
			this.accept = DFA135_accept;
			this.special = DFA135_special;
			this.transition = DFA135_transition;
		}

		public override string Description { get { return "281:1: assignmentExpressionNoIn : ( conditionalExpressionNoIn |lhs= leftHandSideExpression ( SkipSpace )* op= assignmentOperator ( SkipSpace )* rhs= assignmentExpressionNoIn -> ^( BINARY_EXPR $op $lhs $rhs) );"; } }

		public override void Error(NoViableAltException nvae)
		{
			DebugRecognitionException(nvae);
		}
	}

	private int SpecialStateTransition135(DFA dfa, int s, IIntStream _input)
	{
		ITokenStream input = (ITokenStream)_input;
		int _s = s;
		switch (s)
		{
			case 0:
				int LA135_1 = input.LA(1);


				int index135_1 = input.Index;
				input.Rewind();
				s = -1;
				if ( (EvaluatePredicate(synpred147_JavaScript_fragment)) ) {s = 10;}

				else if ( (true) ) {s = 11;}


				input.Seek(index135_1);
				if ( s>=0 ) return s;
				break;
			case 1:
				int LA135_2 = input.LA(1);


				int index135_2 = input.Index;
				input.Rewind();
				s = -1;
				if ( (EvaluatePredicate(synpred147_JavaScript_fragment)) ) {s = 10;}

				else if ( (true) ) {s = 11;}


				input.Seek(index135_2);
				if ( s>=0 ) return s;
				break;
			case 2:
				int LA135_3 = input.LA(1);


				int index135_3 = input.Index;
				input.Rewind();
				s = -1;
				if ( (EvaluatePredicate(synpred147_JavaScript_fragment)) ) {s = 10;}

				else if ( (true) ) {s = 11;}


				input.Seek(index135_3);
				if ( s>=0 ) return s;
				break;
			case 3:
				int LA135_4 = input.LA(1);


				int index135_4 = input.Index;
				input.Rewind();
				s = -1;
				if ( (EvaluatePredicate(synpred147_JavaScript_fragment)) ) {s = 10;}

				else if ( (true) ) {s = 11;}


				input.Seek(index135_4);
				if ( s>=0 ) return s;
				break;
			case 4:
				int LA135_5 = input.LA(1);


				int index135_5 = input.Index;
				input.Rewind();
				s = -1;
				if ( (EvaluatePredicate(synpred147_JavaScript_fragment)) ) {s = 10;}

				else if ( (true) ) {s = 11;}


				input.Seek(index135_5);
				if ( s>=0 ) return s;
				break;
			case 5:
				int LA135_6 = input.LA(1);


				int index135_6 = input.Index;
				input.Rewind();
				s = -1;
				if ( (EvaluatePredicate(synpred147_JavaScript_fragment)) ) {s = 10;}

				else if ( (true) ) {s = 11;}


				input.Seek(index135_6);
				if ( s>=0 ) return s;
				break;
			case 6:
				int LA135_7 = input.LA(1);


				int index135_7 = input.Index;
				input.Rewind();
				s = -1;
				if ( (EvaluatePredicate(synpred147_JavaScript_fragment)) ) {s = 10;}

				else if ( (true) ) {s = 11;}


				input.Seek(index135_7);
				if ( s>=0 ) return s;
				break;
			case 7:
				int LA135_8 = input.LA(1);


				int index135_8 = input.Index;
				input.Rewind();
				s = -1;
				if ( (EvaluatePredicate(synpred147_JavaScript_fragment)) ) {s = 10;}

				else if ( (true) ) {s = 11;}


				input.Seek(index135_8);
				if ( s>=0 ) return s;
				break;
			case 8:
				int LA135_9 = input.LA(1);


				int index135_9 = input.Index;
				input.Rewind();
				s = -1;
				if ( (EvaluatePredicate(synpred147_JavaScript_fragment)) ) {s = 10;}

				else if ( (true) ) {s = 11;}


				input.Seek(index135_9);
				if ( s>=0 ) return s;
				break;
		}
		if (state.backtracking > 0) {state.failed=true; return -1;}
		NoViableAltException nvae = new NoViableAltException(dfa.Description, 135, _s, input);
		dfa.Error(nvae);
		throw nvae;
	}
	private class DFA136 : DFA
	{
		private const string DFA136_eotS =
			"\xC\xFFFF";
		private const string DFA136_eofS =
			"\xC\xFFFF";
		private const string DFA136_minS =
			"\x1\x13\x9\x0\x2\xFFFF";
		private const string DFA136_maxS =
			"\x1\x99\x9\x0\x2\xFFFF";
		private const string DFA136_acceptS =
			"\xA\xFFFF\x1\x1\x1\x2";
		private const string DFA136_specialS =
			"\x1\xFFFF\x1\x0\x1\x1\x1\x2\x1\x3\x1\x4\x1\x5\x1\x6\x1\x7\x1\x8\x2\xFFFF}>";
		private static readonly string[] DFA136_transitionS =
			{
				"\x1\x4\x15\xFFFF\x1\x4\xD\xFFFF\x1\x3\x7\xFFFF\x1\x2\xF\xFFFF\x1\x9"+
				"\x3\xFFFF\x1\x4\x2\xFFFF\x1\x4\x10\xFFFF\x1\x4\xB\xFFFF\x1\x4\x1\x1"+
				"\x13\xFFFF\x1\x7\x4\xFFFF\x1\x5\x6\xFFFF\x1\x8\x4\xFFFF\x1\x6",
				"\x1\xFFFF",
				"\x1\xFFFF",
				"\x1\xFFFF",
				"\x1\xFFFF",
				"\x1\xFFFF",
				"\x1\xFFFF",
				"\x1\xFFFF",
				"\x1\xFFFF",
				"\x1\xFFFF",
				"",
				""
			};

		private static readonly short[] DFA136_eot = DFA.UnpackEncodedString(DFA136_eotS);
		private static readonly short[] DFA136_eof = DFA.UnpackEncodedString(DFA136_eofS);
		private static readonly char[] DFA136_min = DFA.UnpackEncodedStringToUnsignedChars(DFA136_minS);
		private static readonly char[] DFA136_max = DFA.UnpackEncodedStringToUnsignedChars(DFA136_maxS);
		private static readonly short[] DFA136_accept = DFA.UnpackEncodedString(DFA136_acceptS);
		private static readonly short[] DFA136_special = DFA.UnpackEncodedString(DFA136_specialS);
		private static readonly short[][] DFA136_transition;

		static DFA136()
		{
			int numStates = DFA136_transitionS.Length;
			DFA136_transition = new short[numStates][];
			for ( int i=0; i < numStates; i++ )
			{
				DFA136_transition[i] = DFA.UnpackEncodedString(DFA136_transitionS[i]);
			}
		}

		public DFA136( BaseRecognizer recognizer, SpecialStateTransitionHandler specialStateTransition )
			: base(specialStateTransition)
		{
			this.recognizer = recognizer;
			this.decisionNumber = 136;
			this.eot = DFA136_eot;
			this.eof = DFA136_eof;
			this.min = DFA136_min;
			this.max = DFA136_max;
			this.accept = DFA136_accept;
			this.special = DFA136_special;
			this.transition = DFA136_transition;
		}

		public override string Description { get { return "302:1: leftHandSideExpression : ( callExpression | newExpression );"; } }

		public override void Error(NoViableAltException nvae)
		{
			DebugRecognitionException(nvae);
		}
	}

	private int SpecialStateTransition136(DFA dfa, int s, IIntStream _input)
	{
		ITokenStream input = (ITokenStream)_input;
		int _s = s;
		switch (s)
		{
			case 0:
				int LA136_1 = input.LA(1);


				int index136_1 = input.Index;
				input.Rewind();
				s = -1;
				if ( (EvaluatePredicate(synpred161_JavaScript_fragment)) ) {s = 10;}

				else if ( (true) ) {s = 11;}


				input.Seek(index136_1);
				if ( s>=0 ) return s;
				break;
			case 1:
				int LA136_2 = input.LA(1);


				int index136_2 = input.Index;
				input.Rewind();
				s = -1;
				if ( (EvaluatePredicate(synpred161_JavaScript_fragment)) ) {s = 10;}

				else if ( (true) ) {s = 11;}


				input.Seek(index136_2);
				if ( s>=0 ) return s;
				break;
			case 2:
				int LA136_3 = input.LA(1);


				int index136_3 = input.Index;
				input.Rewind();
				s = -1;
				if ( (EvaluatePredicate(synpred161_JavaScript_fragment)) ) {s = 10;}

				else if ( (true) ) {s = 11;}


				input.Seek(index136_3);
				if ( s>=0 ) return s;
				break;
			case 3:
				int LA136_4 = input.LA(1);


				int index136_4 = input.Index;
				input.Rewind();
				s = -1;
				if ( (EvaluatePredicate(synpred161_JavaScript_fragment)) ) {s = 10;}

				else if ( (true) ) {s = 11;}


				input.Seek(index136_4);
				if ( s>=0 ) return s;
				break;
			case 4:
				int LA136_5 = input.LA(1);


				int index136_5 = input.Index;
				input.Rewind();
				s = -1;
				if ( (EvaluatePredicate(synpred161_JavaScript_fragment)) ) {s = 10;}

				else if ( (true) ) {s = 11;}


				input.Seek(index136_5);
				if ( s>=0 ) return s;
				break;
			case 5:
				int LA136_6 = input.LA(1);


				int index136_6 = input.Index;
				input.Rewind();
				s = -1;
				if ( (EvaluatePredicate(synpred161_JavaScript_fragment)) ) {s = 10;}

				else if ( (true) ) {s = 11;}


				input.Seek(index136_6);
				if ( s>=0 ) return s;
				break;
			case 6:
				int LA136_7 = input.LA(1);


				int index136_7 = input.Index;
				input.Rewind();
				s = -1;
				if ( (EvaluatePredicate(synpred161_JavaScript_fragment)) ) {s = 10;}

				else if ( (true) ) {s = 11;}


				input.Seek(index136_7);
				if ( s>=0 ) return s;
				break;
			case 7:
				int LA136_8 = input.LA(1);


				int index136_8 = input.Index;
				input.Rewind();
				s = -1;
				if ( (EvaluatePredicate(synpred161_JavaScript_fragment)) ) {s = 10;}

				else if ( (true) ) {s = 11;}


				input.Seek(index136_8);
				if ( s>=0 ) return s;
				break;
			case 8:
				int LA136_9 = input.LA(1);


				int index136_9 = input.Index;
				input.Rewind();
				s = -1;
				if ( (EvaluatePredicate(synpred161_JavaScript_fragment)) ) {s = 10;}

				else if ( (true) ) {s = 11;}


				input.Seek(index136_9);
				if ( s>=0 ) return s;
				break;
		}
		if (state.backtracking > 0) {state.failed=true; return -1;}
		NoViableAltException nvae = new NoViableAltException(dfa.Description, 136, _s, input);
		dfa.Error(nvae);
		throw nvae;
	}
	private class DFA138 : DFA
	{
		private const string DFA138_eotS =
			"\xB\xFFFF";
		private const string DFA138_eofS =
			"\xB\xFFFF";
		private const string DFA138_minS =
			"\x1\x13\x8\xFFFF\x1\x0\x1\xFFFF";
		private const string DFA138_maxS =
			"\x1\x99\x8\xFFFF\x1\x0\x1\xFFFF";
		private const string DFA138_acceptS =
			"\x1\xFFFF\x1\x1\x8\xFFFF\x1\x2";
		private const string DFA138_specialS =
			"\x9\xFFFF\x1\x0\x1\xFFFF}>";
		private static readonly string[] DFA138_transitionS =
			{
				"\x1\x1\x15\xFFFF\x1\x1\xD\xFFFF\x1\x1\x7\xFFFF\x1\x1\xF\xFFFF\x1\x9"+
				"\x3\xFFFF\x1\x1\x2\xFFFF\x1\x1\x10\xFFFF\x1\x1\xB\xFFFF\x2\x1\x13\xFFFF"+
				"\x1\x1\x4\xFFFF\x1\x1\x6\xFFFF\x1\x1\x4\xFFFF\x1\x1",
				"",
				"",
				"",
				"",
				"",
				"",
				"",
				"",
				"\x1\xFFFF",
				""
			};

		private static readonly short[] DFA138_eot = DFA.UnpackEncodedString(DFA138_eotS);
		private static readonly short[] DFA138_eof = DFA.UnpackEncodedString(DFA138_eofS);
		private static readonly char[] DFA138_min = DFA.UnpackEncodedStringToUnsignedChars(DFA138_minS);
		private static readonly char[] DFA138_max = DFA.UnpackEncodedStringToUnsignedChars(DFA138_maxS);
		private static readonly short[] DFA138_accept = DFA.UnpackEncodedString(DFA138_acceptS);
		private static readonly short[] DFA138_special = DFA.UnpackEncodedString(DFA138_specialS);
		private static readonly short[][] DFA138_transition;

		static DFA138()
		{
			int numStates = DFA138_transitionS.Length;
			DFA138_transition = new short[numStates][];
			for ( int i=0; i < numStates; i++ )
			{
				DFA138_transition[i] = DFA.UnpackEncodedString(DFA138_transitionS[i]);
			}
		}

		public DFA138( BaseRecognizer recognizer, SpecialStateTransitionHandler specialStateTransition )
			: base(specialStateTransition)
		{
			this.recognizer = recognizer;
			this.decisionNumber = 138;
			this.eot = DFA138_eot;
			this.eof = DFA138_eof;
			this.min = DFA138_min;
			this.max = DFA138_max;
			this.accept = DFA138_accept;
			this.special = DFA138_special;
			this.transition = DFA138_transition;
		}

		public override string Description { get { return "307:1: newExpression : ( memberExpression | 'new' ( SkipSpace )* newExpression );"; } }

		public override void Error(NoViableAltException nvae)
		{
			DebugRecognitionException(nvae);
		}
	}

	private int SpecialStateTransition138(DFA dfa, int s, IIntStream _input)
	{
		ITokenStream input = (ITokenStream)_input;
		int _s = s;
		switch (s)
		{
			case 0:
				int LA138_9 = input.LA(1);


				int index138_9 = input.Index;
				input.Rewind();
				s = -1;
				if ( (EvaluatePredicate(synpred162_JavaScript_fragment)) ) {s = 1;}

				else if ( (true) ) {s = 10;}


				input.Seek(index138_9);
				if ( s>=0 ) return s;
				break;
		}
		if (state.backtracking > 0) {state.failed=true; return -1;}
		NoViableAltException nvae = new NoViableAltException(dfa.Description, 138, _s, input);
		dfa.Error(nvae);
		throw nvae;
	}
	private class DFA140 : DFA
	{
		private const string DFA140_eotS =
			"\x4\xFFFF";
		private const string DFA140_eofS =
			"\x1\x2\x3\xFFFF";
		private const string DFA140_minS =
			"\x2\x5\x2\xFFFF";
		private const string DFA140_maxS =
			"\x2\x9A\x2\xFFFF";
		private const string DFA140_acceptS =
			"\x2\xFFFF\x1\x2\x1\x1";
		private const string DFA140_specialS =
			"\x4\xFFFF}>";
		private static readonly string[] DFA140_transitionS =
			{
				"\x1\x2\x2\xFFFF\x1\x2\x1\xFFFF\x2\x2\x1\xFFFF\x4\x2\x4\xFFFF\x1\x2\x5"+
				"\xFFFF\x2\x2\x7\xFFFF\x1\x2\xA\xFFFF\x2\x2\x7\xFFFF\x1\x2\x5\xFFFF\x1"+
				"\x2\x3\xFFFF\x2\x2\x3\xFFFF\x8\x2\x8\xFFFF\x4\x2\x3\xFFFF\x1\x2\x2\xFFFF"+
				"\x1\x2\x6\xFFFF\x5\x2\x5\xFFFF\x1\x1\xA\xFFFF\x2\x2\x9\xFFFF\x2\x2\x1"+
				"\x3\x2\x2\x1\x3\x1\x2\xB\xFFFF\x1\x2",
				"\x1\x2\x2\xFFFF\x1\x2\x1\xFFFF\x2\x2\x1\xFFFF\x4\x2\x4\xFFFF\x1\x2\x5"+
				"\xFFFF\x2\x2\x7\xFFFF\x1\x2\xA\xFFFF\x2\x2\x7\xFFFF\x1\x2\x5\xFFFF\x1"+
				"\x2\x3\xFFFF\x2\x2\x3\xFFFF\x2\x2\x1\xFFFF\x5\x2\x8\xFFFF\x3\x2\x4\xFFFF"+
				"\x1\x2\x2\xFFFF\x1\x2\x6\xFFFF\x5\x2\x5\xFFFF\x1\x1\xA\xFFFF\x2\x2\x9"+
				"\xFFFF\x2\x2\x1\x3\x2\x2\x1\x3\x1\x2\xB\xFFFF\x1\x2",
				"",
				""
			};

		private static readonly short[] DFA140_eot = DFA.UnpackEncodedString(DFA140_eotS);
		private static readonly short[] DFA140_eof = DFA.UnpackEncodedString(DFA140_eofS);
		private static readonly char[] DFA140_min = DFA.UnpackEncodedStringToUnsignedChars(DFA140_minS);
		private static readonly char[] DFA140_max = DFA.UnpackEncodedStringToUnsignedChars(DFA140_maxS);
		private static readonly short[] DFA140_accept = DFA.UnpackEncodedString(DFA140_acceptS);
		private static readonly short[] DFA140_special = DFA.UnpackEncodedString(DFA140_specialS);
		private static readonly short[][] DFA140_transition;

		static DFA140()
		{
			int numStates = DFA140_transitionS.Length;
			DFA140_transition = new short[numStates][];
			for ( int i=0; i < numStates; i++ )
			{
				DFA140_transition[i] = DFA.UnpackEncodedString(DFA140_transitionS[i]);
			}
		}

		public DFA140( BaseRecognizer recognizer )
		{
			this.recognizer = recognizer;
			this.decisionNumber = 140;
			this.eot = DFA140_eot;
			this.eof = DFA140_eof;
			this.min = DFA140_min;
			this.max = DFA140_max;
			this.accept = DFA140_accept;
			this.special = DFA140_special;
			this.transition = DFA140_transition;
		}

		public override string Description { get { return "()* loopback of 314:9: ( ( SkipSpace )* rhs= memberExpressionSuffix -> ^( ACCESSOR_EXPR $memberExpression $rhs) )*"; } }

		public override void Error(NoViableAltException nvae)
		{
			DebugRecognitionException(nvae);
		}
	}

	private class DFA146 : DFA
	{
		private const string DFA146_eotS =
			"\x4\xFFFF";
		private const string DFA146_eofS =
			"\x1\x2\x3\xFFFF";
		private const string DFA146_minS =
			"\x2\x5\x2\xFFFF";
		private const string DFA146_maxS =
			"\x2\x9A\x2\xFFFF";
		private const string DFA146_acceptS =
			"\x2\xFFFF\x1\x2\x1\x1";
		private const string DFA146_specialS =
			"\x4\xFFFF}>";
		private static readonly string[] DFA146_transitionS =
			{
				"\x1\x2\x2\xFFFF\x1\x2\x1\xFFFF\x2\x2\x1\xFFFF\x4\x2\x4\xFFFF\x1\x2\x5"+
				"\xFFFF\x2\x2\x7\xFFFF\x1\x2\xA\xFFFF\x2\x2\x7\xFFFF\x1\x2\x5\xFFFF\x1"+
				"\x2\x3\xFFFF\x2\x2\x3\xFFFF\x8\x2\x8\xFFFF\x4\x2\x3\xFFFF\x1\x2\x2\xFFFF"+
				"\x1\x2\x6\xFFFF\x5\x2\x5\xFFFF\x1\x1\xA\xFFFF\x2\x2\x9\xFFFF\x1\x3\x1"+
				"\x2\x1\x3\x2\x2\x1\x3\x1\x2\xB\xFFFF\x1\x2",
				"\x1\x2\x2\xFFFF\x1\x2\x1\xFFFF\x2\x2\x1\xFFFF\x4\x2\x4\xFFFF\x1\x2\x5"+
				"\xFFFF\x2\x2\x7\xFFFF\x1\x2\xA\xFFFF\x2\x2\x7\xFFFF\x1\x2\x5\xFFFF\x1"+
				"\x2\x3\xFFFF\x2\x2\x3\xFFFF\x2\x2\x1\xFFFF\x5\x2\x8\xFFFF\x3\x2\x4\xFFFF"+
				"\x1\x2\x2\xFFFF\x1\x2\x6\xFFFF\x5\x2\x5\xFFFF\x1\x1\xA\xFFFF\x2\x2\x9"+
				"\xFFFF\x1\x3\x1\x2\x1\x3\x2\x2\x1\x3\x1\x2\xB\xFFFF\x1\x2",
				"",
				""
			};

		private static readonly short[] DFA146_eot = DFA.UnpackEncodedString(DFA146_eotS);
		private static readonly short[] DFA146_eof = DFA.UnpackEncodedString(DFA146_eofS);
		private static readonly char[] DFA146_min = DFA.UnpackEncodedStringToUnsignedChars(DFA146_minS);
		private static readonly char[] DFA146_max = DFA.UnpackEncodedStringToUnsignedChars(DFA146_maxS);
		private static readonly short[] DFA146_accept = DFA.UnpackEncodedString(DFA146_acceptS);
		private static readonly short[] DFA146_special = DFA.UnpackEncodedString(DFA146_specialS);
		private static readonly short[][] DFA146_transition;

		static DFA146()
		{
			int numStates = DFA146_transitionS.Length;
			DFA146_transition = new short[numStates][];
			for ( int i=0; i < numStates; i++ )
			{
				DFA146_transition[i] = DFA.UnpackEncodedString(DFA146_transitionS[i]);
			}
		}

		public DFA146( BaseRecognizer recognizer )
		{
			this.recognizer = recognizer;
			this.decisionNumber = 146;
			this.eot = DFA146_eot;
			this.eof = DFA146_eof;
			this.min = DFA146_min;
			this.max = DFA146_max;
			this.accept = DFA146_accept;
			this.special = DFA146_special;
			this.transition = DFA146_transition;
		}

		public override string Description { get { return "()* loopback of 335:9: ( ( SkipSpace )* rhs= callExpressionSuffix -> ^( ACCESSOR_EXPR $callExpression $rhs) )*"; } }

		public override void Error(NoViableAltException nvae)
		{
			DebugRecognitionException(nvae);
		}
	}

	private class DFA153 : DFA
	{
		private const string DFA153_eotS =
			"\x4\xFFFF";
		private const string DFA153_eofS =
			"\x4\xFFFF";
		private const string DFA153_minS =
			"\x2\xC\x2\xFFFF";
		private const string DFA153_maxS =
			"\x2\x99\x2\xFFFF";
		private const string DFA153_acceptS =
			"\x2\xFFFF\x1\x1\x1\x2";
		private const string DFA153_specialS =
			"\x4\xFFFF}>";
		private static readonly string[] DFA153_transitionS =
			{
				"\x1\x2\x6\xFFFF\x1\x2\x6\xFFFF\x1\x2\x3\xFFFF\x1\x2\xA\xFFFF\x1\x2\xD"+
				"\xFFFF\x1\x2\x7\xFFFF\x1\x2\x7\xFFFF\x1\x2\x1\xFFFF\x1\x2\x5\xFFFF\x1"+
				"\x2\x2\xFFFF\x2\x2\x2\xFFFF\x1\x2\x1\xFFFF\x1\x2\x1\xFFFF\x1\x2\xC\xFFFF"+
				"\x1\x2\xA\xFFFF\x1\x1\x2\x2\x5\xFFFF\x1\x2\xA\xFFFF\x1\x2\x2\xFFFF\x1"+
				"\x2\x1\x3\x3\xFFFF\x1\x2\x6\xFFFF\x1\x2\x4\xFFFF\x1\x2",
				"\x1\x2\x6\xFFFF\x1\x2\x6\xFFFF\x1\x2\x3\xFFFF\x1\x2\xA\xFFFF\x1\x2\xD"+
				"\xFFFF\x1\x2\x7\xFFFF\x1\x2\x7\xFFFF\x1\x2\x1\xFFFF\x1\x2\x5\xFFFF\x1"+
				"\x2\x2\xFFFF\x2\x2\x2\xFFFF\x1\x2\x1\xFFFF\x1\x2\x1\xFFFF\x1\x2\xC\xFFFF"+
				"\x1\x2\xA\xFFFF\x1\x1\x2\x2\x5\xFFFF\x1\x2\xA\xFFFF\x1\x2\x2\xFFFF\x1"+
				"\x2\x1\x3\x3\xFFFF\x1\x2\x6\xFFFF\x1\x2\x4\xFFFF\x1\x2",
				"",
				""
			};

		private static readonly short[] DFA153_eot = DFA.UnpackEncodedString(DFA153_eotS);
		private static readonly short[] DFA153_eof = DFA.UnpackEncodedString(DFA153_eofS);
		private static readonly char[] DFA153_min = DFA.UnpackEncodedStringToUnsignedChars(DFA153_minS);
		private static readonly char[] DFA153_max = DFA.UnpackEncodedStringToUnsignedChars(DFA153_maxS);
		private static readonly short[] DFA153_accept = DFA.UnpackEncodedString(DFA153_acceptS);
		private static readonly short[] DFA153_special = DFA.UnpackEncodedString(DFA153_specialS);
		private static readonly short[][] DFA153_transition;

		static DFA153()
		{
			int numStates = DFA153_transitionS.Length;
			DFA153_transition = new short[numStates][];
			for ( int i=0; i < numStates; i++ )
			{
				DFA153_transition[i] = DFA.UnpackEncodedString(DFA153_transitionS[i]);
			}
		}

		public DFA153( BaseRecognizer recognizer )
		{
			this.recognizer = recognizer;
			this.decisionNumber = 153;
			this.eot = DFA153_eot;
			this.eof = DFA153_eof;
			this.min = DFA153_min;
			this.max = DFA153_max;
			this.accept = DFA153_accept;
			this.special = DFA153_special;
			this.transition = DFA153_transition;
		}

		public override string Description { get { return "350:11: ( ( SkipSpace )* assignmentExpression ( ( SkipSpace )* ',' ( SkipSpace )* assignmentExpression )* )?"; } }

		public override void Error(NoViableAltException nvae)
		{
			DebugRecognitionException(nvae);
		}
	}

	private class DFA152 : DFA
	{
		private const string DFA152_eotS =
			"\x4\xFFFF";
		private const string DFA152_eofS =
			"\x4\xFFFF";
		private const string DFA152_minS =
			"\x2\x15\x2\xFFFF";
		private const string DFA152_maxS =
			"\x2\x89\x2\xFFFF";
		private const string DFA152_acceptS =
			"\x2\xFFFF\x1\x2\x1\x1";
		private const string DFA152_specialS =
			"\x4\xFFFF}>";
		private static readonly string[] DFA152_transitionS =
			{
				"\x1\x3\x5C\xFFFF\x1\x1\x16\xFFFF\x1\x2",
				"\x1\x3\x5C\xFFFF\x1\x1\x16\xFFFF\x1\x2",
				"",
				""
			};

		private static readonly short[] DFA152_eot = DFA.UnpackEncodedString(DFA152_eotS);
		private static readonly short[] DFA152_eof = DFA.UnpackEncodedString(DFA152_eofS);
		private static readonly char[] DFA152_min = DFA.UnpackEncodedStringToUnsignedChars(DFA152_minS);
		private static readonly char[] DFA152_max = DFA.UnpackEncodedStringToUnsignedChars(DFA152_maxS);
		private static readonly short[] DFA152_accept = DFA.UnpackEncodedString(DFA152_acceptS);
		private static readonly short[] DFA152_special = DFA.UnpackEncodedString(DFA152_specialS);
		private static readonly short[][] DFA152_transition;

		static DFA152()
		{
			int numStates = DFA152_transitionS.Length;
			DFA152_transition = new short[numStates][];
			for ( int i=0; i < numStates; i++ )
			{
				DFA152_transition[i] = DFA.UnpackEncodedString(DFA152_transitionS[i]);
			}
		}

		public DFA152( BaseRecognizer recognizer )
		{
			this.recognizer = recognizer;
			this.decisionNumber = 152;
			this.eot = DFA152_eot;
			this.eof = DFA152_eof;
			this.min = DFA152_min;
			this.max = DFA152_max;
			this.accept = DFA152_accept;
			this.special = DFA152_special;
			this.transition = DFA152_transition;
		}

		public override string Description { get { return "()* loopback of 350:44: ( ( SkipSpace )* ',' ( SkipSpace )* assignmentExpression )*"; } }

		public override void Error(NoViableAltException nvae)
		{
			DebugRecognitionException(nvae);
		}
	}

	private class DFA159 : DFA
	{
		private const string DFA159_eotS =
			"\x5\xFFFF";
		private const string DFA159_eofS =
			"\x5\xFFFF";
		private const string DFA159_minS =
			"\x1\x8A\x2\x37\x2\xFFFF";
		private const string DFA159_maxS =
			"\x1\x8A\x2\x72\x2\xFFFF";
		private const string DFA159_acceptS =
			"\x3\xFFFF\x1\x1\x1\x2";
		private const string DFA159_specialS =
			"\x5\xFFFF}>";
		private static readonly string[] DFA159_transitionS =
			{
				"\x1\x1",
				"\x1\x4\x7\xFFFF\x1\x3\x32\xFFFF\x1\x2",
				"\x1\x4\x7\xFFFF\x1\x3\x32\xFFFF\x1\x2",
				"",
				""
			};

		private static readonly short[] DFA159_eot = DFA.UnpackEncodedString(DFA159_eotS);
		private static readonly short[] DFA159_eof = DFA.UnpackEncodedString(DFA159_eofS);
		private static readonly char[] DFA159_min = DFA.UnpackEncodedStringToUnsignedChars(DFA159_minS);
		private static readonly char[] DFA159_max = DFA.UnpackEncodedStringToUnsignedChars(DFA159_maxS);
		private static readonly short[] DFA159_accept = DFA.UnpackEncodedString(DFA159_acceptS);
		private static readonly short[] DFA159_special = DFA.UnpackEncodedString(DFA159_specialS);
		private static readonly short[][] DFA159_transition;

		static DFA159()
		{
			int numStates = DFA159_transitionS.Length;
			DFA159_transition = new short[numStates][];
			for ( int i=0; i < numStates; i++ )
			{
				DFA159_transition[i] = DFA.UnpackEncodedString(DFA159_transitionS[i]);
			}
		}

		public DFA159( BaseRecognizer recognizer )
		{
			this.recognizer = recognizer;
			this.decisionNumber = 159;
			this.eot = DFA159_eot;
			this.eof = DFA159_eof;
			this.min = DFA159_min;
			this.max = DFA159_max;
			this.accept = DFA159_accept;
			this.special = DFA159_special;
			this.transition = DFA159_transition;
		}

		public override string Description { get { return "359:1: propertyReferenceSuffix : ( '.' ( SkipSpace )* id= Identifier -> ^( DOT_ACCESSOR_EXPR $id) | '.' ( SkipSpace )* importId= importedNotation -> ^( INSTANCE_JSNI $importId) );"; } }

		public override void Error(NoViableAltException nvae)
		{
			DebugRecognitionException(nvae);
		}
	}

	private class DFA164 : DFA
	{
		private const string DFA164_eotS =
			"\xD\xFFFF";
		private const string DFA164_eofS =
			"\xD\xFFFF";
		private const string DFA164_minS =
			"\x1\xC\xA\x0\x2\xFFFF";
		private const string DFA164_maxS =
			"\x1\x99\xA\x0\x2\xFFFF";
		private const string DFA164_acceptS =
			"\xB\xFFFF\x1\x1\x1\x2";
		private const string DFA164_specialS =
			"\x1\xFFFF\x1\x0\x1\x1\x1\x2\x1\x3\x1\x4\x1\x5\x1\x6\x1\x7\x1\x8\x1\x9"+
			"\x2\xFFFF}>";
		private static readonly string[] DFA164_transitionS =
			{
				"\x1\xA\x6\xFFFF\x1\x4\x6\xFFFF\x1\xA\x3\xFFFF\x1\xA\xA\xFFFF\x1\x4\xD"+
				"\xFFFF\x1\x3\x7\xFFFF\x1\x2\x7\xFFFF\x1\xA\x1\xFFFF\x1\xA\x5\xFFFF\x1"+
				"\x9\x2\xFFFF\x1\xA\x1\x4\x2\xFFFF\x1\x4\x1\xFFFF\x1\xA\x1\xFFFF\x1\xA"+
				"\xC\xFFFF\x1\x4\xB\xFFFF\x1\x4\x1\x1\x5\xFFFF\x1\xA\xA\xFFFF\x1\xA\x2"+
				"\xFFFF\x1\x7\x4\xFFFF\x1\x5\x6\xFFFF\x1\x8\x4\xFFFF\x1\x6",
				"\x1\xFFFF",
				"\x1\xFFFF",
				"\x1\xFFFF",
				"\x1\xFFFF",
				"\x1\xFFFF",
				"\x1\xFFFF",
				"\x1\xFFFF",
				"\x1\xFFFF",
				"\x1\xFFFF",
				"\x1\xFFFF",
				"",
				""
			};

		private static readonly short[] DFA164_eot = DFA.UnpackEncodedString(DFA164_eotS);
		private static readonly short[] DFA164_eof = DFA.UnpackEncodedString(DFA164_eofS);
		private static readonly char[] DFA164_min = DFA.UnpackEncodedStringToUnsignedChars(DFA164_minS);
		private static readonly char[] DFA164_max = DFA.UnpackEncodedStringToUnsignedChars(DFA164_maxS);
		private static readonly short[] DFA164_accept = DFA.UnpackEncodedString(DFA164_acceptS);
		private static readonly short[] DFA164_special = DFA.UnpackEncodedString(DFA164_specialS);
		private static readonly short[][] DFA164_transition;

		static DFA164()
		{
			int numStates = DFA164_transitionS.Length;
			DFA164_transition = new short[numStates][];
			for ( int i=0; i < numStates; i++ )
			{
				DFA164_transition[i] = DFA.UnpackEncodedString(DFA164_transitionS[i]);
			}
		}

		public DFA164( BaseRecognizer recognizer, SpecialStateTransitionHandler specialStateTransition )
			: base(specialStateTransition)
		{
			this.recognizer = recognizer;
			this.decisionNumber = 164;
			this.eot = DFA164_eot;
			this.eof = DFA164_eof;
			this.min = DFA164_min;
			this.max = DFA164_max;
			this.accept = DFA164_accept;
			this.special = DFA164_special;
			this.transition = DFA164_transition;
		}

		public override string Description { get { return "366:1: conditionalExpression : (cond= logicalORExpression ( SkipSpace )* '?' ( SkipSpace )* tV= assignmentExpression ( SkipSpace )* ':' ( SkipSpace )* fV= assignmentExpression -> ^( CONDITIONAL_EXPR $cond $tV $fV) | logicalORExpression );"; } }

		public override void Error(NoViableAltException nvae)
		{
			DebugRecognitionException(nvae);
		}
	}

	private int SpecialStateTransition164(DFA dfa, int s, IIntStream _input)
	{
		ITokenStream input = (ITokenStream)_input;
		int _s = s;
		switch (s)
		{
			case 0:
				int LA164_1 = input.LA(1);


				int index164_1 = input.Index;
				input.Rewind();
				s = -1;
				if ( (EvaluatePredicate(synpred191_JavaScript_fragment)) ) {s = 11;}

				else if ( (true) ) {s = 12;}


				input.Seek(index164_1);
				if ( s>=0 ) return s;
				break;
			case 1:
				int LA164_2 = input.LA(1);


				int index164_2 = input.Index;
				input.Rewind();
				s = -1;
				if ( (EvaluatePredicate(synpred191_JavaScript_fragment)) ) {s = 11;}

				else if ( (true) ) {s = 12;}


				input.Seek(index164_2);
				if ( s>=0 ) return s;
				break;
			case 2:
				int LA164_3 = input.LA(1);


				int index164_3 = input.Index;
				input.Rewind();
				s = -1;
				if ( (EvaluatePredicate(synpred191_JavaScript_fragment)) ) {s = 11;}

				else if ( (true) ) {s = 12;}


				input.Seek(index164_3);
				if ( s>=0 ) return s;
				break;
			case 3:
				int LA164_4 = input.LA(1);


				int index164_4 = input.Index;
				input.Rewind();
				s = -1;
				if ( (EvaluatePredicate(synpred191_JavaScript_fragment)) ) {s = 11;}

				else if ( (true) ) {s = 12;}


				input.Seek(index164_4);
				if ( s>=0 ) return s;
				break;
			case 4:
				int LA164_5 = input.LA(1);


				int index164_5 = input.Index;
				input.Rewind();
				s = -1;
				if ( (EvaluatePredicate(synpred191_JavaScript_fragment)) ) {s = 11;}

				else if ( (true) ) {s = 12;}


				input.Seek(index164_5);
				if ( s>=0 ) return s;
				break;
			case 5:
				int LA164_6 = input.LA(1);


				int index164_6 = input.Index;
				input.Rewind();
				s = -1;
				if ( (EvaluatePredicate(synpred191_JavaScript_fragment)) ) {s = 11;}

				else if ( (true) ) {s = 12;}


				input.Seek(index164_6);
				if ( s>=0 ) return s;
				break;
			case 6:
				int LA164_7 = input.LA(1);


				int index164_7 = input.Index;
				input.Rewind();
				s = -1;
				if ( (EvaluatePredicate(synpred191_JavaScript_fragment)) ) {s = 11;}

				else if ( (true) ) {s = 12;}


				input.Seek(index164_7);
				if ( s>=0 ) return s;
				break;
			case 7:
				int LA164_8 = input.LA(1);


				int index164_8 = input.Index;
				input.Rewind();
				s = -1;
				if ( (EvaluatePredicate(synpred191_JavaScript_fragment)) ) {s = 11;}

				else if ( (true) ) {s = 12;}


				input.Seek(index164_8);
				if ( s>=0 ) return s;
				break;
			case 8:
				int LA164_9 = input.LA(1);


				int index164_9 = input.Index;
				input.Rewind();
				s = -1;
				if ( (EvaluatePredicate(synpred191_JavaScript_fragment)) ) {s = 11;}

				else if ( (true) ) {s = 12;}


				input.Seek(index164_9);
				if ( s>=0 ) return s;
				break;
			case 9:
				int LA164_10 = input.LA(1);


				int index164_10 = input.Index;
				input.Rewind();
				s = -1;
				if ( (EvaluatePredicate(synpred191_JavaScript_fragment)) ) {s = 11;}

				else if ( (true) ) {s = 12;}


				input.Seek(index164_10);
				if ( s>=0 ) return s;
				break;
		}
		if (state.backtracking > 0) {state.failed=true; return -1;}
		NoViableAltException nvae = new NoViableAltException(dfa.Description, 164, _s, input);
		dfa.Error(nvae);
		throw nvae;
	}
	private class DFA169 : DFA
	{
		private const string DFA169_eotS =
			"\xD\xFFFF";
		private const string DFA169_eofS =
			"\xD\xFFFF";
		private const string DFA169_minS =
			"\x1\xC\xA\x0\x2\xFFFF";
		private const string DFA169_maxS =
			"\x1\x99\xA\x0\x2\xFFFF";
		private const string DFA169_acceptS =
			"\xB\xFFFF\x1\x1\x1\x2";
		private const string DFA169_specialS =
			"\x1\xFFFF\x1\x0\x1\x1\x1\x2\x1\x3\x1\x4\x1\x5\x1\x6\x1\x7\x1\x8\x1\x9"+
			"\x2\xFFFF}>";
		private static readonly string[] DFA169_transitionS =
			{
				"\x1\xA\x6\xFFFF\x1\x4\x6\xFFFF\x1\xA\x3\xFFFF\x1\xA\xA\xFFFF\x1\x4\xD"+
				"\xFFFF\x1\x3\x7\xFFFF\x1\x2\x7\xFFFF\x1\xA\x1\xFFFF\x1\xA\x5\xFFFF\x1"+
				"\x9\x2\xFFFF\x1\xA\x1\x4\x2\xFFFF\x1\x4\x1\xFFFF\x1\xA\x1\xFFFF\x1\xA"+
				"\xC\xFFFF\x1\x4\xB\xFFFF\x1\x4\x1\x1\x5\xFFFF\x1\xA\xA\xFFFF\x1\xA\x2"+
				"\xFFFF\x1\x7\x4\xFFFF\x1\x5\x6\xFFFF\x1\x8\x4\xFFFF\x1\x6",
				"\x1\xFFFF",
				"\x1\xFFFF",
				"\x1\xFFFF",
				"\x1\xFFFF",
				"\x1\xFFFF",
				"\x1\xFFFF",
				"\x1\xFFFF",
				"\x1\xFFFF",
				"\x1\xFFFF",
				"\x1\xFFFF",
				"",
				""
			};

		private static readonly short[] DFA169_eot = DFA.UnpackEncodedString(DFA169_eotS);
		private static readonly short[] DFA169_eof = DFA.UnpackEncodedString(DFA169_eofS);
		private static readonly char[] DFA169_min = DFA.UnpackEncodedStringToUnsignedChars(DFA169_minS);
		private static readonly char[] DFA169_max = DFA.UnpackEncodedStringToUnsignedChars(DFA169_maxS);
		private static readonly short[] DFA169_accept = DFA.UnpackEncodedString(DFA169_acceptS);
		private static readonly short[] DFA169_special = DFA.UnpackEncodedString(DFA169_specialS);
		private static readonly short[][] DFA169_transition;

		static DFA169()
		{
			int numStates = DFA169_transitionS.Length;
			DFA169_transition = new short[numStates][];
			for ( int i=0; i < numStates; i++ )
			{
				DFA169_transition[i] = DFA.UnpackEncodedString(DFA169_transitionS[i]);
			}
		}

		public DFA169( BaseRecognizer recognizer, SpecialStateTransitionHandler specialStateTransition )
			: base(specialStateTransition)
		{
			this.recognizer = recognizer;
			this.decisionNumber = 169;
			this.eot = DFA169_eot;
			this.eof = DFA169_eof;
			this.min = DFA169_min;
			this.max = DFA169_max;
			this.accept = DFA169_accept;
			this.special = DFA169_special;
			this.transition = DFA169_transition;
		}

		public override string Description { get { return "372:1: conditionalExpressionNoIn : (cond= logicalORExpressionNoIn ( SkipSpace )* '?' ( SkipSpace )* tV= assignmentExpressionNoIn ( SkipSpace )* ':' ( SkipSpace )* fV= assignmentExpressionNoIn -> ^( CONDITIONAL_EXPR $cond $tV $fV) | logicalORExpressionNoIn );"; } }

		public override void Error(NoViableAltException nvae)
		{
			DebugRecognitionException(nvae);
		}
	}

	private int SpecialStateTransition169(DFA dfa, int s, IIntStream _input)
	{
		ITokenStream input = (ITokenStream)_input;
		int _s = s;
		switch (s)
		{
			case 0:
				int LA169_1 = input.LA(1);


				int index169_1 = input.Index;
				input.Rewind();
				s = -1;
				if ( (EvaluatePredicate(synpred196_JavaScript_fragment)) ) {s = 11;}

				else if ( (true) ) {s = 12;}


				input.Seek(index169_1);
				if ( s>=0 ) return s;
				break;
			case 1:
				int LA169_2 = input.LA(1);


				int index169_2 = input.Index;
				input.Rewind();
				s = -1;
				if ( (EvaluatePredicate(synpred196_JavaScript_fragment)) ) {s = 11;}

				else if ( (true) ) {s = 12;}


				input.Seek(index169_2);
				if ( s>=0 ) return s;
				break;
			case 2:
				int LA169_3 = input.LA(1);


				int index169_3 = input.Index;
				input.Rewind();
				s = -1;
				if ( (EvaluatePredicate(synpred196_JavaScript_fragment)) ) {s = 11;}

				else if ( (true) ) {s = 12;}


				input.Seek(index169_3);
				if ( s>=0 ) return s;
				break;
			case 3:
				int LA169_4 = input.LA(1);


				int index169_4 = input.Index;
				input.Rewind();
				s = -1;
				if ( (EvaluatePredicate(synpred196_JavaScript_fragment)) ) {s = 11;}

				else if ( (true) ) {s = 12;}


				input.Seek(index169_4);
				if ( s>=0 ) return s;
				break;
			case 4:
				int LA169_5 = input.LA(1);


				int index169_5 = input.Index;
				input.Rewind();
				s = -1;
				if ( (EvaluatePredicate(synpred196_JavaScript_fragment)) ) {s = 11;}

				else if ( (true) ) {s = 12;}


				input.Seek(index169_5);
				if ( s>=0 ) return s;
				break;
			case 5:
				int LA169_6 = input.LA(1);


				int index169_6 = input.Index;
				input.Rewind();
				s = -1;
				if ( (EvaluatePredicate(synpred196_JavaScript_fragment)) ) {s = 11;}

				else if ( (true) ) {s = 12;}


				input.Seek(index169_6);
				if ( s>=0 ) return s;
				break;
			case 6:
				int LA169_7 = input.LA(1);


				int index169_7 = input.Index;
				input.Rewind();
				s = -1;
				if ( (EvaluatePredicate(synpred196_JavaScript_fragment)) ) {s = 11;}

				else if ( (true) ) {s = 12;}


				input.Seek(index169_7);
				if ( s>=0 ) return s;
				break;
			case 7:
				int LA169_8 = input.LA(1);


				int index169_8 = input.Index;
				input.Rewind();
				s = -1;
				if ( (EvaluatePredicate(synpred196_JavaScript_fragment)) ) {s = 11;}

				else if ( (true) ) {s = 12;}


				input.Seek(index169_8);
				if ( s>=0 ) return s;
				break;
			case 8:
				int LA169_9 = input.LA(1);


				int index169_9 = input.Index;
				input.Rewind();
				s = -1;
				if ( (EvaluatePredicate(synpred196_JavaScript_fragment)) ) {s = 11;}

				else if ( (true) ) {s = 12;}


				input.Seek(index169_9);
				if ( s>=0 ) return s;
				break;
			case 9:
				int LA169_10 = input.LA(1);


				int index169_10 = input.Index;
				input.Rewind();
				s = -1;
				if ( (EvaluatePredicate(synpred196_JavaScript_fragment)) ) {s = 11;}

				else if ( (true) ) {s = 12;}


				input.Seek(index169_10);
				if ( s>=0 ) return s;
				break;
		}
		if (state.backtracking > 0) {state.failed=true; return -1;}
		NoViableAltException nvae = new NoViableAltException(dfa.Description, 169, _s, input);
		dfa.Error(nvae);
		throw nvae;
	}
	private class DFA172 : DFA
	{
		private const string DFA172_eotS =
			"\x4\xFFFF";
		private const string DFA172_eofS =
			"\x1\x2\x3\xFFFF";
		private const string DFA172_minS =
			"\x2\x15\x2\xFFFF";
		private const string DFA172_maxS =
			"\x2\x9A\x2\xFFFF";
		private const string DFA172_acceptS =
			"\x2\xFFFF\x1\x2\x1\x1";
		private const string DFA172_specialS =
			"\x4\xFFFF}>";
		private static readonly string[] DFA172_transitionS =
			{
				"\x1\x2\x41\xFFFF\x1\x3\x10\xFFFF\x1\x2\x9\xFFFF\x1\x1\x16\xFFFF\x1\x2"+
				"\x1\xFFFF\x2\x2\x1\xFFFF\x1\x2\xB\xFFFF\x1\x2",
				"\x1\x2\x41\xFFFF\x1\x3\x10\xFFFF\x1\x2\x9\xFFFF\x1\x1\x16\xFFFF\x1\x2"+
				"\x1\xFFFF\x2\x2\x1\xFFFF\x1\x2\xB\xFFFF\x1\x2",
				"",
				""
			};

		private static readonly short[] DFA172_eot = DFA.UnpackEncodedString(DFA172_eotS);
		private static readonly short[] DFA172_eof = DFA.UnpackEncodedString(DFA172_eofS);
		private static readonly char[] DFA172_min = DFA.UnpackEncodedStringToUnsignedChars(DFA172_minS);
		private static readonly char[] DFA172_max = DFA.UnpackEncodedStringToUnsignedChars(DFA172_maxS);
		private static readonly short[] DFA172_accept = DFA.UnpackEncodedString(DFA172_acceptS);
		private static readonly short[] DFA172_special = DFA.UnpackEncodedString(DFA172_specialS);
		private static readonly short[][] DFA172_transition;

		static DFA172()
		{
			int numStates = DFA172_transitionS.Length;
			DFA172_transition = new short[numStates][];
			for ( int i=0; i < numStates; i++ )
			{
				DFA172_transition[i] = DFA.UnpackEncodedString(DFA172_transitionS[i]);
			}
		}

		public DFA172( BaseRecognizer recognizer )
		{
			this.recognizer = recognizer;
			this.decisionNumber = 172;
			this.eot = DFA172_eot;
			this.eof = DFA172_eof;
			this.min = DFA172_min;
			this.max = DFA172_max;
			this.accept = DFA172_accept;
			this.special = DFA172_special;
			this.transition = DFA172_transition;
		}

		public override string Description { get { return "()* loopback of 380:9: ( ( SkipSpace )* op= OR ( SkipSpace )* rhs= logicalANDExpression -> ^( BINARY_EXPR $op $logicalORExpression $rhs) )*"; } }

		public override void Error(NoViableAltException nvae)
		{
			DebugRecognitionException(nvae);
		}
	}

	private class DFA175 : DFA
	{
		private const string DFA175_eotS =
			"\x4\xFFFF";
		private const string DFA175_eofS =
			"\x1\x2\x3\xFFFF";
		private const string DFA175_minS =
			"\x2\x15\x2\xFFFF";
		private const string DFA175_maxS =
			"\x2\x8C\x2\xFFFF";
		private const string DFA175_acceptS =
			"\x2\xFFFF\x1\x2\x1\x1";
		private const string DFA175_specialS =
			"\x4\xFFFF}>";
		private static readonly string[] DFA175_transitionS =
			{
				"\x1\x2\x22\xFFFF\x1\x2\x1E\xFFFF\x1\x3\x10\xFFFF\x1\x2\x9\xFFFF\x1\x1"+
				"\x18\xFFFF\x2\x2",
				"\x1\x2\x22\xFFFF\x1\x2\x1E\xFFFF\x1\x3\x10\xFFFF\x1\x2\x9\xFFFF\x1\x1"+
				"\x18\xFFFF\x2\x2",
				"",
				""
			};

		private static readonly short[] DFA175_eot = DFA.UnpackEncodedString(DFA175_eotS);
		private static readonly short[] DFA175_eof = DFA.UnpackEncodedString(DFA175_eofS);
		private static readonly char[] DFA175_min = DFA.UnpackEncodedStringToUnsignedChars(DFA175_minS);
		private static readonly char[] DFA175_max = DFA.UnpackEncodedStringToUnsignedChars(DFA175_maxS);
		private static readonly short[] DFA175_accept = DFA.UnpackEncodedString(DFA175_acceptS);
		private static readonly short[] DFA175_special = DFA.UnpackEncodedString(DFA175_specialS);
		private static readonly short[][] DFA175_transition;

		static DFA175()
		{
			int numStates = DFA175_transitionS.Length;
			DFA175_transition = new short[numStates][];
			for ( int i=0; i < numStates; i++ )
			{
				DFA175_transition[i] = DFA.UnpackEncodedString(DFA175_transitionS[i]);
			}
		}

		public DFA175( BaseRecognizer recognizer )
		{
			this.recognizer = recognizer;
			this.decisionNumber = 175;
			this.eot = DFA175_eot;
			this.eof = DFA175_eof;
			this.min = DFA175_min;
			this.max = DFA175_max;
			this.accept = DFA175_accept;
			this.special = DFA175_special;
			this.transition = DFA175_transition;
		}

		public override string Description { get { return "()* loopback of 385:9: ( ( SkipSpace )* op= OR ( SkipSpace )* rhs= logicalANDExpressionNoIn -> ^( BINARY_EXPR $op $logicalORExpressionNoIn $rhs) )*"; } }

		public override void Error(NoViableAltException nvae)
		{
			DebugRecognitionException(nvae);
		}
	}

	private class DFA178 : DFA
	{
		private const string DFA178_eotS =
			"\x4\xFFFF";
		private const string DFA178_eofS =
			"\x1\x2\x3\xFFFF";
		private const string DFA178_minS =
			"\x2\x5\x2\xFFFF";
		private const string DFA178_maxS =
			"\x2\x9A\x2\xFFFF";
		private const string DFA178_acceptS =
			"\x2\xFFFF\x1\x2\x1\x1";
		private const string DFA178_specialS =
			"\x4\xFFFF}>";
		private static readonly string[] DFA178_transitionS =
			{
				"\x1\x3\xF\xFFFF\x1\x2\x41\xFFFF\x1\x2\x10\xFFFF\x1\x2\x9\xFFFF\x1\x1"+
				"\x16\xFFFF\x1\x2\x1\xFFFF\x2\x2\x1\xFFFF\x1\x2\xB\xFFFF\x1\x2",
				"\x1\x3\xF\xFFFF\x1\x2\x41\xFFFF\x1\x2\x10\xFFFF\x1\x2\x9\xFFFF\x1\x1"+
				"\x16\xFFFF\x1\x2\x1\xFFFF\x2\x2\x1\xFFFF\x1\x2\xB\xFFFF\x1\x2",
				"",
				""
			};

		private static readonly short[] DFA178_eot = DFA.UnpackEncodedString(DFA178_eotS);
		private static readonly short[] DFA178_eof = DFA.UnpackEncodedString(DFA178_eofS);
		private static readonly char[] DFA178_min = DFA.UnpackEncodedStringToUnsignedChars(DFA178_minS);
		private static readonly char[] DFA178_max = DFA.UnpackEncodedStringToUnsignedChars(DFA178_maxS);
		private static readonly short[] DFA178_accept = DFA.UnpackEncodedString(DFA178_acceptS);
		private static readonly short[] DFA178_special = DFA.UnpackEncodedString(DFA178_specialS);
		private static readonly short[][] DFA178_transition;

		static DFA178()
		{
			int numStates = DFA178_transitionS.Length;
			DFA178_transition = new short[numStates][];
			for ( int i=0; i < numStates; i++ )
			{
				DFA178_transition[i] = DFA.UnpackEncodedString(DFA178_transitionS[i]);
			}
		}

		public DFA178( BaseRecognizer recognizer )
		{
			this.recognizer = recognizer;
			this.decisionNumber = 178;
			this.eot = DFA178_eot;
			this.eof = DFA178_eof;
			this.min = DFA178_min;
			this.max = DFA178_max;
			this.accept = DFA178_accept;
			this.special = DFA178_special;
			this.transition = DFA178_transition;
		}

		public override string Description { get { return "()* loopback of 390:9: ( ( SkipSpace )* op= AND ( SkipSpace )* rhs= bitwiseORExpression -> ^( BINARY_EXPR $op $logicalANDExpression $rhs) )*"; } }

		public override void Error(NoViableAltException nvae)
		{
			DebugRecognitionException(nvae);
		}
	}

	private class DFA181 : DFA
	{
		private const string DFA181_eotS =
			"\x4\xFFFF";
		private const string DFA181_eofS =
			"\x1\x2\x3\xFFFF";
		private const string DFA181_minS =
			"\x2\x5\x2\xFFFF";
		private const string DFA181_maxS =
			"\x2\x8C\x2\xFFFF";
		private const string DFA181_acceptS =
			"\x2\xFFFF\x1\x2\x1\x1";
		private const string DFA181_specialS =
			"\x4\xFFFF}>";
		private static readonly string[] DFA181_transitionS =
			{
				"\x1\x3\xF\xFFFF\x1\x2\x22\xFFFF\x1\x2\x1E\xFFFF\x1\x2\x10\xFFFF\x1\x2"+
				"\x9\xFFFF\x1\x1\x18\xFFFF\x2\x2",
				"\x1\x3\xF\xFFFF\x1\x2\x22\xFFFF\x1\x2\x1E\xFFFF\x1\x2\x10\xFFFF\x1\x2"+
				"\x9\xFFFF\x1\x1\x18\xFFFF\x2\x2",
				"",
				""
			};

		private static readonly short[] DFA181_eot = DFA.UnpackEncodedString(DFA181_eotS);
		private static readonly short[] DFA181_eof = DFA.UnpackEncodedString(DFA181_eofS);
		private static readonly char[] DFA181_min = DFA.UnpackEncodedStringToUnsignedChars(DFA181_minS);
		private static readonly char[] DFA181_max = DFA.UnpackEncodedStringToUnsignedChars(DFA181_maxS);
		private static readonly short[] DFA181_accept = DFA.UnpackEncodedString(DFA181_acceptS);
		private static readonly short[] DFA181_special = DFA.UnpackEncodedString(DFA181_specialS);
		private static readonly short[][] DFA181_transition;

		static DFA181()
		{
			int numStates = DFA181_transitionS.Length;
			DFA181_transition = new short[numStates][];
			for ( int i=0; i < numStates; i++ )
			{
				DFA181_transition[i] = DFA.UnpackEncodedString(DFA181_transitionS[i]);
			}
		}

		public DFA181( BaseRecognizer recognizer )
		{
			this.recognizer = recognizer;
			this.decisionNumber = 181;
			this.eot = DFA181_eot;
			this.eof = DFA181_eof;
			this.min = DFA181_min;
			this.max = DFA181_max;
			this.accept = DFA181_accept;
			this.special = DFA181_special;
			this.transition = DFA181_transition;
		}

		public override string Description { get { return "()* loopback of 395:9: ( ( SkipSpace )* op= AND ( SkipSpace )* rhs= bitwiseORExpressionNoIn -> ^( BINARY_EXPR $op $logicalANDExpressionNoIn $rhs) )*"; } }

		public override void Error(NoViableAltException nvae)
		{
			DebugRecognitionException(nvae);
		}
	}

	private class DFA184 : DFA
	{
		private const string DFA184_eotS =
			"\x4\xFFFF";
		private const string DFA184_eofS =
			"\x1\x2\x3\xFFFF";
		private const string DFA184_minS =
			"\x2\x5\x2\xFFFF";
		private const string DFA184_maxS =
			"\x2\x9A\x2\xFFFF";
		private const string DFA184_acceptS =
			"\x2\xFFFF\x1\x2\x1\x1";
		private const string DFA184_specialS =
			"\x4\xFFFF}>";
		private static readonly string[] DFA184_transitionS =
			{
				"\x1\x2\x7\xFFFF\x1\x3\x7\xFFFF\x1\x2\x41\xFFFF\x1\x2\x10\xFFFF\x1\x2"+
				"\x9\xFFFF\x1\x1\x16\xFFFF\x1\x2\x1\xFFFF\x2\x2\x1\xFFFF\x1\x2\xB\xFFFF"+
				"\x1\x2",
				"\x1\x2\x7\xFFFF\x1\x3\x7\xFFFF\x1\x2\x41\xFFFF\x1\x2\x10\xFFFF\x1\x2"+
				"\x9\xFFFF\x1\x1\x16\xFFFF\x1\x2\x1\xFFFF\x2\x2\x1\xFFFF\x1\x2\xB\xFFFF"+
				"\x1\x2",
				"",
				""
			};

		private static readonly short[] DFA184_eot = DFA.UnpackEncodedString(DFA184_eotS);
		private static readonly short[] DFA184_eof = DFA.UnpackEncodedString(DFA184_eofS);
		private static readonly char[] DFA184_min = DFA.UnpackEncodedStringToUnsignedChars(DFA184_minS);
		private static readonly char[] DFA184_max = DFA.UnpackEncodedStringToUnsignedChars(DFA184_maxS);
		private static readonly short[] DFA184_accept = DFA.UnpackEncodedString(DFA184_acceptS);
		private static readonly short[] DFA184_special = DFA.UnpackEncodedString(DFA184_specialS);
		private static readonly short[][] DFA184_transition;

		static DFA184()
		{
			int numStates = DFA184_transitionS.Length;
			DFA184_transition = new short[numStates][];
			for ( int i=0; i < numStates; i++ )
			{
				DFA184_transition[i] = DFA.UnpackEncodedString(DFA184_transitionS[i]);
			}
		}

		public DFA184( BaseRecognizer recognizer )
		{
			this.recognizer = recognizer;
			this.decisionNumber = 184;
			this.eot = DFA184_eot;
			this.eof = DFA184_eof;
			this.min = DFA184_min;
			this.max = DFA184_max;
			this.accept = DFA184_accept;
			this.special = DFA184_special;
			this.transition = DFA184_transition;
		}

		public override string Description { get { return "()* loopback of 400:9: ( ( SkipSpace )* op= BIT_OR ( SkipSpace )* rhs= bitwiseXORExpression -> ^( BINARY_EXPR $op $bitwiseORExpression $rhs) )*"; } }

		public override void Error(NoViableAltException nvae)
		{
			DebugRecognitionException(nvae);
		}
	}

	private class DFA187 : DFA
	{
		private const string DFA187_eotS =
			"\x4\xFFFF";
		private const string DFA187_eofS =
			"\x1\x2\x3\xFFFF";
		private const string DFA187_minS =
			"\x2\x5\x2\xFFFF";
		private const string DFA187_maxS =
			"\x2\x8C\x2\xFFFF";
		private const string DFA187_acceptS =
			"\x2\xFFFF\x1\x2\x1\x1";
		private const string DFA187_specialS =
			"\x4\xFFFF}>";
		private static readonly string[] DFA187_transitionS =
			{
				"\x1\x2\x7\xFFFF\x1\x3\x7\xFFFF\x1\x2\x22\xFFFF\x1\x2\x1E\xFFFF\x1\x2"+
				"\x10\xFFFF\x1\x2\x9\xFFFF\x1\x1\x18\xFFFF\x2\x2",
				"\x1\x2\x7\xFFFF\x1\x3\x7\xFFFF\x1\x2\x22\xFFFF\x1\x2\x1E\xFFFF\x1\x2"+
				"\x10\xFFFF\x1\x2\x9\xFFFF\x1\x1\x18\xFFFF\x2\x2",
				"",
				""
			};

		private static readonly short[] DFA187_eot = DFA.UnpackEncodedString(DFA187_eotS);
		private static readonly short[] DFA187_eof = DFA.UnpackEncodedString(DFA187_eofS);
		private static readonly char[] DFA187_min = DFA.UnpackEncodedStringToUnsignedChars(DFA187_minS);
		private static readonly char[] DFA187_max = DFA.UnpackEncodedStringToUnsignedChars(DFA187_maxS);
		private static readonly short[] DFA187_accept = DFA.UnpackEncodedString(DFA187_acceptS);
		private static readonly short[] DFA187_special = DFA.UnpackEncodedString(DFA187_specialS);
		private static readonly short[][] DFA187_transition;

		static DFA187()
		{
			int numStates = DFA187_transitionS.Length;
			DFA187_transition = new short[numStates][];
			for ( int i=0; i < numStates; i++ )
			{
				DFA187_transition[i] = DFA.UnpackEncodedString(DFA187_transitionS[i]);
			}
		}

		public DFA187( BaseRecognizer recognizer )
		{
			this.recognizer = recognizer;
			this.decisionNumber = 187;
			this.eot = DFA187_eot;
			this.eof = DFA187_eof;
			this.min = DFA187_min;
			this.max = DFA187_max;
			this.accept = DFA187_accept;
			this.special = DFA187_special;
			this.transition = DFA187_transition;
		}

		public override string Description { get { return "()* loopback of 405:9: ( ( SkipSpace )* op= BIT_OR ( SkipSpace )* rhs= bitwiseXORExpressionNoIn -> ^( BINARY_EXPR $op $bitwiseORExpressionNoIn $rhs) )*"; } }

		public override void Error(NoViableAltException nvae)
		{
			DebugRecognitionException(nvae);
		}
	}

	private class DFA190 : DFA
	{
		private const string DFA190_eotS =
			"\x4\xFFFF";
		private const string DFA190_eofS =
			"\x1\x2\x3\xFFFF";
		private const string DFA190_minS =
			"\x2\x5\x2\xFFFF";
		private const string DFA190_maxS =
			"\x2\x9A\x2\xFFFF";
		private const string DFA190_acceptS =
			"\x2\xFFFF\x1\x2\x1\x1";
		private const string DFA190_specialS =
			"\x4\xFFFF}>";
		private static readonly string[] DFA190_transitionS =
			{
				"\x1\x2\x7\xFFFF\x1\x2\x1\xFFFF\x1\x3\x5\xFFFF\x1\x2\x41\xFFFF\x1\x2"+
				"\x10\xFFFF\x1\x2\x9\xFFFF\x1\x1\x16\xFFFF\x1\x2\x1\xFFFF\x2\x2\x1\xFFFF"+
				"\x1\x2\xB\xFFFF\x1\x2",
				"\x1\x2\x7\xFFFF\x1\x2\x1\xFFFF\x1\x3\x5\xFFFF\x1\x2\x41\xFFFF\x1\x2"+
				"\x10\xFFFF\x1\x2\x9\xFFFF\x1\x1\x16\xFFFF\x1\x2\x1\xFFFF\x2\x2\x1\xFFFF"+
				"\x1\x2\xB\xFFFF\x1\x2",
				"",
				""
			};

		private static readonly short[] DFA190_eot = DFA.UnpackEncodedString(DFA190_eotS);
		private static readonly short[] DFA190_eof = DFA.UnpackEncodedString(DFA190_eofS);
		private static readonly char[] DFA190_min = DFA.UnpackEncodedStringToUnsignedChars(DFA190_minS);
		private static readonly char[] DFA190_max = DFA.UnpackEncodedStringToUnsignedChars(DFA190_maxS);
		private static readonly short[] DFA190_accept = DFA.UnpackEncodedString(DFA190_acceptS);
		private static readonly short[] DFA190_special = DFA.UnpackEncodedString(DFA190_specialS);
		private static readonly short[][] DFA190_transition;

		static DFA190()
		{
			int numStates = DFA190_transitionS.Length;
			DFA190_transition = new short[numStates][];
			for ( int i=0; i < numStates; i++ )
			{
				DFA190_transition[i] = DFA.UnpackEncodedString(DFA190_transitionS[i]);
			}
		}

		public DFA190( BaseRecognizer recognizer )
		{
			this.recognizer = recognizer;
			this.decisionNumber = 190;
			this.eot = DFA190_eot;
			this.eof = DFA190_eof;
			this.min = DFA190_min;
			this.max = DFA190_max;
			this.accept = DFA190_accept;
			this.special = DFA190_special;
			this.transition = DFA190_transition;
		}

		public override string Description { get { return "()* loopback of 410:9: ( ( SkipSpace )* op= BIT_XOR ( SkipSpace )* rhs= bitwiseANDExpression -> ^( BINARY_EXPR $op $bitwiseXORExpression $rhs) )*"; } }

		public override void Error(NoViableAltException nvae)
		{
			DebugRecognitionException(nvae);
		}
	}

	private class DFA193 : DFA
	{
		private const string DFA193_eotS =
			"\x4\xFFFF";
		private const string DFA193_eofS =
			"\x1\x2\x3\xFFFF";
		private const string DFA193_minS =
			"\x2\x5\x2\xFFFF";
		private const string DFA193_maxS =
			"\x2\x8C\x2\xFFFF";
		private const string DFA193_acceptS =
			"\x2\xFFFF\x1\x2\x1\x1";
		private const string DFA193_specialS =
			"\x4\xFFFF}>";
		private static readonly string[] DFA193_transitionS =
			{
				"\x1\x2\x7\xFFFF\x1\x2\x1\xFFFF\x1\x3\x5\xFFFF\x1\x2\x22\xFFFF\x1\x2"+
				"\x1E\xFFFF\x1\x2\x10\xFFFF\x1\x2\x9\xFFFF\x1\x1\x18\xFFFF\x2\x2",
				"\x1\x2\x7\xFFFF\x1\x2\x1\xFFFF\x1\x3\x5\xFFFF\x1\x2\x22\xFFFF\x1\x2"+
				"\x1E\xFFFF\x1\x2\x10\xFFFF\x1\x2\x9\xFFFF\x1\x1\x18\xFFFF\x2\x2",
				"",
				""
			};

		private static readonly short[] DFA193_eot = DFA.UnpackEncodedString(DFA193_eotS);
		private static readonly short[] DFA193_eof = DFA.UnpackEncodedString(DFA193_eofS);
		private static readonly char[] DFA193_min = DFA.UnpackEncodedStringToUnsignedChars(DFA193_minS);
		private static readonly char[] DFA193_max = DFA.UnpackEncodedStringToUnsignedChars(DFA193_maxS);
		private static readonly short[] DFA193_accept = DFA.UnpackEncodedString(DFA193_acceptS);
		private static readonly short[] DFA193_special = DFA.UnpackEncodedString(DFA193_specialS);
		private static readonly short[][] DFA193_transition;

		static DFA193()
		{
			int numStates = DFA193_transitionS.Length;
			DFA193_transition = new short[numStates][];
			for ( int i=0; i < numStates; i++ )
			{
				DFA193_transition[i] = DFA.UnpackEncodedString(DFA193_transitionS[i]);
			}
		}

		public DFA193( BaseRecognizer recognizer )
		{
			this.recognizer = recognizer;
			this.decisionNumber = 193;
			this.eot = DFA193_eot;
			this.eof = DFA193_eof;
			this.min = DFA193_min;
			this.max = DFA193_max;
			this.accept = DFA193_accept;
			this.special = DFA193_special;
			this.transition = DFA193_transition;
		}

		public override string Description { get { return "()* loopback of 415:9: ( ( SkipSpace )* op= BIT_XOR ( SkipSpace )* rhs= bitwiseANDExpressionNoIn -> ^( BINARY_EXPR $op $bitwiseXORExpressionNoIn $rhs) )*"; } }

		public override void Error(NoViableAltException nvae)
		{
			DebugRecognitionException(nvae);
		}
	}

	private class DFA196 : DFA
	{
		private const string DFA196_eotS =
			"\x4\xFFFF";
		private const string DFA196_eofS =
			"\x1\x2\x3\xFFFF";
		private const string DFA196_minS =
			"\x2\x5\x2\xFFFF";
		private const string DFA196_maxS =
			"\x2\x9A\x2\xFFFF";
		private const string DFA196_acceptS =
			"\x2\xFFFF\x1\x2\x1\x1";
		private const string DFA196_specialS =
			"\x4\xFFFF}>";
		private static readonly string[] DFA196_transitionS =
			{
				"\x1\x2\x4\xFFFF\x1\x3\x2\xFFFF\x1\x2\x1\xFFFF\x1\x2\x5\xFFFF\x1\x2\x41"+
				"\xFFFF\x1\x2\x10\xFFFF\x1\x2\x9\xFFFF\x1\x1\x16\xFFFF\x1\x2\x1\xFFFF"+
				"\x2\x2\x1\xFFFF\x1\x2\xB\xFFFF\x1\x2",
				"\x1\x2\x4\xFFFF\x1\x3\x2\xFFFF\x1\x2\x1\xFFFF\x1\x2\x5\xFFFF\x1\x2\x41"+
				"\xFFFF\x1\x2\x10\xFFFF\x1\x2\x9\xFFFF\x1\x1\x16\xFFFF\x1\x2\x1\xFFFF"+
				"\x2\x2\x1\xFFFF\x1\x2\xB\xFFFF\x1\x2",
				"",
				""
			};

		private static readonly short[] DFA196_eot = DFA.UnpackEncodedString(DFA196_eotS);
		private static readonly short[] DFA196_eof = DFA.UnpackEncodedString(DFA196_eofS);
		private static readonly char[] DFA196_min = DFA.UnpackEncodedStringToUnsignedChars(DFA196_minS);
		private static readonly char[] DFA196_max = DFA.UnpackEncodedStringToUnsignedChars(DFA196_maxS);
		private static readonly short[] DFA196_accept = DFA.UnpackEncodedString(DFA196_acceptS);
		private static readonly short[] DFA196_special = DFA.UnpackEncodedString(DFA196_specialS);
		private static readonly short[][] DFA196_transition;

		static DFA196()
		{
			int numStates = DFA196_transitionS.Length;
			DFA196_transition = new short[numStates][];
			for ( int i=0; i < numStates; i++ )
			{
				DFA196_transition[i] = DFA.UnpackEncodedString(DFA196_transitionS[i]);
			}
		}

		public DFA196( BaseRecognizer recognizer )
		{
			this.recognizer = recognizer;
			this.decisionNumber = 196;
			this.eot = DFA196_eot;
			this.eof = DFA196_eof;
			this.min = DFA196_min;
			this.max = DFA196_max;
			this.accept = DFA196_accept;
			this.special = DFA196_special;
			this.transition = DFA196_transition;
		}

		public override string Description { get { return "()* loopback of 420:9: ( ( SkipSpace )* op= BIT_AND ( SkipSpace )* rhs= equalityExpression -> ^( BINARY_EXPR $op $bitwiseANDExpression $rhs) )*"; } }

		public override void Error(NoViableAltException nvae)
		{
			DebugRecognitionException(nvae);
		}
	}

	private class DFA199 : DFA
	{
		private const string DFA199_eotS =
			"\x4\xFFFF";
		private const string DFA199_eofS =
			"\x1\x2\x3\xFFFF";
		private const string DFA199_minS =
			"\x2\x5\x2\xFFFF";
		private const string DFA199_maxS =
			"\x2\x8C\x2\xFFFF";
		private const string DFA199_acceptS =
			"\x2\xFFFF\x1\x2\x1\x1";
		private const string DFA199_specialS =
			"\x4\xFFFF}>";
		private static readonly string[] DFA199_transitionS =
			{
				"\x1\x2\x4\xFFFF\x1\x3\x2\xFFFF\x1\x2\x1\xFFFF\x1\x2\x5\xFFFF\x1\x2\x22"+
				"\xFFFF\x1\x2\x1E\xFFFF\x1\x2\x10\xFFFF\x1\x2\x9\xFFFF\x1\x1\x18\xFFFF"+
				"\x2\x2",
				"\x1\x2\x4\xFFFF\x1\x3\x2\xFFFF\x1\x2\x1\xFFFF\x1\x2\x5\xFFFF\x1\x2\x22"+
				"\xFFFF\x1\x2\x1E\xFFFF\x1\x2\x10\xFFFF\x1\x2\x9\xFFFF\x1\x1\x18\xFFFF"+
				"\x2\x2",
				"",
				""
			};

		private static readonly short[] DFA199_eot = DFA.UnpackEncodedString(DFA199_eotS);
		private static readonly short[] DFA199_eof = DFA.UnpackEncodedString(DFA199_eofS);
		private static readonly char[] DFA199_min = DFA.UnpackEncodedStringToUnsignedChars(DFA199_minS);
		private static readonly char[] DFA199_max = DFA.UnpackEncodedStringToUnsignedChars(DFA199_maxS);
		private static readonly short[] DFA199_accept = DFA.UnpackEncodedString(DFA199_acceptS);
		private static readonly short[] DFA199_special = DFA.UnpackEncodedString(DFA199_specialS);
		private static readonly short[][] DFA199_transition;

		static DFA199()
		{
			int numStates = DFA199_transitionS.Length;
			DFA199_transition = new short[numStates][];
			for ( int i=0; i < numStates; i++ )
			{
				DFA199_transition[i] = DFA.UnpackEncodedString(DFA199_transitionS[i]);
			}
		}

		public DFA199( BaseRecognizer recognizer )
		{
			this.recognizer = recognizer;
			this.decisionNumber = 199;
			this.eot = DFA199_eot;
			this.eof = DFA199_eof;
			this.min = DFA199_min;
			this.max = DFA199_max;
			this.accept = DFA199_accept;
			this.special = DFA199_special;
			this.transition = DFA199_transition;
		}

		public override string Description { get { return "()* loopback of 425:9: ( ( SkipSpace )* op= BIT_AND ( SkipSpace )* rhs= equalityExpressionNoIn -> ^( BINARY_EXPR $op $bitwiseANDExpressionNoIn $rhs) )*"; } }

		public override void Error(NoViableAltException nvae)
		{
			DebugRecognitionException(nvae);
		}
	}

	private class DFA202 : DFA
	{
		private const string DFA202_eotS =
			"\x4\xFFFF";
		private const string DFA202_eofS =
			"\x1\x2\x3\xFFFF";
		private const string DFA202_minS =
			"\x2\x5\x2\xFFFF";
		private const string DFA202_maxS =
			"\x2\x9A\x2\xFFFF";
		private const string DFA202_acceptS =
			"\x2\xFFFF\x1\x2\x1\x1";
		private const string DFA202_specialS =
			"\x4\xFFFF}>";
		private static readonly string[] DFA202_transitionS =
			{
				"\x1\x2\x4\xFFFF\x1\x2\x2\xFFFF\x1\x2\x1\xFFFF\x1\x2\x5\xFFFF\x1\x2\xE"+
				"\xFFFF\x1\x3\x29\xFFFF\x1\x3\x8\xFFFF\x1\x2\x6\xFFFF\x1\x3\x2\xFFFF"+
				"\x1\x3\x6\xFFFF\x1\x2\x9\xFFFF\x1\x1\x16\xFFFF\x1\x2\x1\xFFFF\x2\x2"+
				"\x1\xFFFF\x1\x2\xB\xFFFF\x1\x2",
				"\x1\x2\x4\xFFFF\x1\x2\x2\xFFFF\x1\x2\x1\xFFFF\x1\x2\x5\xFFFF\x1\x2\xE"+
				"\xFFFF\x1\x3\x29\xFFFF\x1\x3\x8\xFFFF\x1\x2\x6\xFFFF\x1\x3\x2\xFFFF"+
				"\x1\x3\x6\xFFFF\x1\x2\x9\xFFFF\x1\x1\x16\xFFFF\x1\x2\x1\xFFFF\x2\x2"+
				"\x1\xFFFF\x1\x2\xB\xFFFF\x1\x2",
				"",
				""
			};

		private static readonly short[] DFA202_eot = DFA.UnpackEncodedString(DFA202_eotS);
		private static readonly short[] DFA202_eof = DFA.UnpackEncodedString(DFA202_eofS);
		private static readonly char[] DFA202_min = DFA.UnpackEncodedStringToUnsignedChars(DFA202_minS);
		private static readonly char[] DFA202_max = DFA.UnpackEncodedStringToUnsignedChars(DFA202_maxS);
		private static readonly short[] DFA202_accept = DFA.UnpackEncodedString(DFA202_acceptS);
		private static readonly short[] DFA202_special = DFA.UnpackEncodedString(DFA202_specialS);
		private static readonly short[][] DFA202_transition;

		static DFA202()
		{
			int numStates = DFA202_transitionS.Length;
			DFA202_transition = new short[numStates][];
			for ( int i=0; i < numStates; i++ )
			{
				DFA202_transition[i] = DFA.UnpackEncodedString(DFA202_transitionS[i]);
			}
		}

		public DFA202( BaseRecognizer recognizer )
		{
			this.recognizer = recognizer;
			this.decisionNumber = 202;
			this.eot = DFA202_eot;
			this.eof = DFA202_eof;
			this.min = DFA202_min;
			this.max = DFA202_max;
			this.accept = DFA202_accept;
			this.special = DFA202_special;
			this.transition = DFA202_transition;
		}

		public override string Description { get { return "()* loopback of 430:9: ( ( SkipSpace )* op= equalityOperator ( SkipSpace )* rhs= relationalExpression -> ^( BINARY_EXPR $op $equalityExpression $rhs) )*"; } }

		public override void Error(NoViableAltException nvae)
		{
			DebugRecognitionException(nvae);
		}
	}

	private class DFA205 : DFA
	{
		private const string DFA205_eotS =
			"\x4\xFFFF";
		private const string DFA205_eofS =
			"\x1\x2\x3\xFFFF";
		private const string DFA205_minS =
			"\x2\x5\x2\xFFFF";
		private const string DFA205_maxS =
			"\x2\x8C\x2\xFFFF";
		private const string DFA205_acceptS =
			"\x2\xFFFF\x1\x2\x1\x1";
		private const string DFA205_specialS =
			"\x4\xFFFF}>";
		private static readonly string[] DFA205_transitionS =
			{
				"\x1\x2\x4\xFFFF\x1\x2\x2\xFFFF\x1\x2\x1\xFFFF\x1\x2\x5\xFFFF\x1\x2\xE"+
				"\xFFFF\x1\x3\x13\xFFFF\x1\x2\x15\xFFFF\x1\x3\x8\xFFFF\x1\x2\x6\xFFFF"+
				"\x1\x3\x2\xFFFF\x1\x3\x6\xFFFF\x1\x2\x9\xFFFF\x1\x1\x18\xFFFF\x2\x2",
				"\x1\x2\x4\xFFFF\x1\x2\x2\xFFFF\x1\x2\x1\xFFFF\x1\x2\x5\xFFFF\x1\x2\xE"+
				"\xFFFF\x1\x3\x13\xFFFF\x1\x2\x15\xFFFF\x1\x3\x8\xFFFF\x1\x2\x6\xFFFF"+
				"\x1\x3\x2\xFFFF\x1\x3\x6\xFFFF\x1\x2\x9\xFFFF\x1\x1\x18\xFFFF\x2\x2",
				"",
				""
			};

		private static readonly short[] DFA205_eot = DFA.UnpackEncodedString(DFA205_eotS);
		private static readonly short[] DFA205_eof = DFA.UnpackEncodedString(DFA205_eofS);
		private static readonly char[] DFA205_min = DFA.UnpackEncodedStringToUnsignedChars(DFA205_minS);
		private static readonly char[] DFA205_max = DFA.UnpackEncodedStringToUnsignedChars(DFA205_maxS);
		private static readonly short[] DFA205_accept = DFA.UnpackEncodedString(DFA205_acceptS);
		private static readonly short[] DFA205_special = DFA.UnpackEncodedString(DFA205_specialS);
		private static readonly short[][] DFA205_transition;

		static DFA205()
		{
			int numStates = DFA205_transitionS.Length;
			DFA205_transition = new short[numStates][];
			for ( int i=0; i < numStates; i++ )
			{
				DFA205_transition[i] = DFA.UnpackEncodedString(DFA205_transitionS[i]);
			}
		}

		public DFA205( BaseRecognizer recognizer )
		{
			this.recognizer = recognizer;
			this.decisionNumber = 205;
			this.eot = DFA205_eot;
			this.eof = DFA205_eof;
			this.min = DFA205_min;
			this.max = DFA205_max;
			this.accept = DFA205_accept;
			this.special = DFA205_special;
			this.transition = DFA205_transition;
		}

		public override string Description { get { return "()* loopback of 435:9: ( ( SkipSpace )* op= equalityOperator ( SkipSpace )* rhs= relationalExpressionNoIn -> ^( BINARY_EXPR $op $equalityExpressionNoIn $rhs) )*"; } }

		public override void Error(NoViableAltException nvae)
		{
			DebugRecognitionException(nvae);
		}
	}

	private class DFA208 : DFA
	{
		private const string DFA208_eotS =
			"\x4\xFFFF";
		private const string DFA208_eofS =
			"\x1\x2\x3\xFFFF";
		private const string DFA208_minS =
			"\x2\x5\x2\xFFFF";
		private const string DFA208_maxS =
			"\x2\x9A\x2\xFFFF";
		private const string DFA208_acceptS =
			"\x2\xFFFF\x1\x2\x1\x1";
		private const string DFA208_specialS =
			"\x4\xFFFF}>";
		private static readonly string[] DFA208_transitionS =
			{
				"\x1\x2\x4\xFFFF\x1\x2\x2\xFFFF\x1\x2\x1\xFFFF\x1\x2\x5\xFFFF\x1\x2\xE"+
				"\xFFFF\x1\x2\xA\xFFFF\x2\x3\x7\xFFFF\x1\x3\x5\xFFFF\x1\x3\x3\xFFFF\x2"+
				"\x3\xA\xFFFF\x1\x2\x8\xFFFF\x1\x2\x6\xFFFF\x1\x2\x2\xFFFF\x1\x2\x6\xFFFF"+
				"\x1\x2\x9\xFFFF\x1\x1\x16\xFFFF\x1\x2\x1\xFFFF\x2\x2\x1\xFFFF\x1\x2"+
				"\xB\xFFFF\x1\x2",
				"\x1\x2\x4\xFFFF\x1\x2\x2\xFFFF\x1\x2\x1\xFFFF\x1\x2\x5\xFFFF\x1\x2\xE"+
				"\xFFFF\x1\x2\xA\xFFFF\x2\x3\x7\xFFFF\x1\x3\x5\xFFFF\x1\x3\x3\xFFFF\x2"+
				"\x3\xA\xFFFF\x1\x2\x8\xFFFF\x1\x2\x6\xFFFF\x1\x2\x2\xFFFF\x1\x2\x6\xFFFF"+
				"\x1\x2\x9\xFFFF\x1\x1\x16\xFFFF\x1\x2\x1\xFFFF\x2\x2\x1\xFFFF\x1\x2"+
				"\xB\xFFFF\x1\x2",
				"",
				""
			};

		private static readonly short[] DFA208_eot = DFA.UnpackEncodedString(DFA208_eotS);
		private static readonly short[] DFA208_eof = DFA.UnpackEncodedString(DFA208_eofS);
		private static readonly char[] DFA208_min = DFA.UnpackEncodedStringToUnsignedChars(DFA208_minS);
		private static readonly char[] DFA208_max = DFA.UnpackEncodedStringToUnsignedChars(DFA208_maxS);
		private static readonly short[] DFA208_accept = DFA.UnpackEncodedString(DFA208_acceptS);
		private static readonly short[] DFA208_special = DFA.UnpackEncodedString(DFA208_specialS);
		private static readonly short[][] DFA208_transition;

		static DFA208()
		{
			int numStates = DFA208_transitionS.Length;
			DFA208_transition = new short[numStates][];
			for ( int i=0; i < numStates; i++ )
			{
				DFA208_transition[i] = DFA.UnpackEncodedString(DFA208_transitionS[i]);
			}
		}

		public DFA208( BaseRecognizer recognizer )
		{
			this.recognizer = recognizer;
			this.decisionNumber = 208;
			this.eot = DFA208_eot;
			this.eof = DFA208_eof;
			this.min = DFA208_min;
			this.max = DFA208_max;
			this.accept = DFA208_accept;
			this.special = DFA208_special;
			this.transition = DFA208_transition;
		}

		public override string Description { get { return "()* loopback of 444:9: ( ( SkipSpace )* op= relationalOperator ( SkipSpace )* rhs= shiftExpression -> ^( BINARY_EXPR $op $relationalExpression $rhs) )*"; } }

		public override void Error(NoViableAltException nvae)
		{
			DebugRecognitionException(nvae);
		}
	}

	private class DFA211 : DFA
	{
		private const string DFA211_eotS =
			"\x4\xFFFF";
		private const string DFA211_eofS =
			"\x1\x2\x3\xFFFF";
		private const string DFA211_minS =
			"\x2\x5\x2\xFFFF";
		private const string DFA211_maxS =
			"\x2\x8C\x2\xFFFF";
		private const string DFA211_acceptS =
			"\x2\xFFFF\x1\x2\x1\x1";
		private const string DFA211_specialS =
			"\x4\xFFFF}>";
		private static readonly string[] DFA211_transitionS =
			{
				"\x1\x2\x4\xFFFF\x1\x2\x2\xFFFF\x1\x2\x1\xFFFF\x1\x2\x5\xFFFF\x1\x2\xE"+
				"\xFFFF\x1\x2\xA\xFFFF\x2\x3\x7\xFFFF\x1\x2\x5\xFFFF\x1\x3\x3\xFFFF\x2"+
				"\x3\xA\xFFFF\x1\x2\x8\xFFFF\x1\x2\x6\xFFFF\x1\x2\x2\xFFFF\x1\x2\x6\xFFFF"+
				"\x1\x2\x9\xFFFF\x1\x1\x18\xFFFF\x2\x2",
				"\x1\x2\x4\xFFFF\x1\x2\x2\xFFFF\x1\x2\x1\xFFFF\x1\x2\x5\xFFFF\x1\x2\xE"+
				"\xFFFF\x1\x2\xA\xFFFF\x2\x3\x7\xFFFF\x1\x2\x5\xFFFF\x1\x3\x3\xFFFF\x2"+
				"\x3\xA\xFFFF\x1\x2\x8\xFFFF\x1\x2\x6\xFFFF\x1\x2\x2\xFFFF\x1\x2\x6\xFFFF"+
				"\x1\x2\x9\xFFFF\x1\x1\x18\xFFFF\x2\x2",
				"",
				""
			};

		private static readonly short[] DFA211_eot = DFA.UnpackEncodedString(DFA211_eotS);
		private static readonly short[] DFA211_eof = DFA.UnpackEncodedString(DFA211_eofS);
		private static readonly char[] DFA211_min = DFA.UnpackEncodedStringToUnsignedChars(DFA211_minS);
		private static readonly char[] DFA211_max = DFA.UnpackEncodedStringToUnsignedChars(DFA211_maxS);
		private static readonly short[] DFA211_accept = DFA.UnpackEncodedString(DFA211_acceptS);
		private static readonly short[] DFA211_special = DFA.UnpackEncodedString(DFA211_specialS);
		private static readonly short[][] DFA211_transition;

		static DFA211()
		{
			int numStates = DFA211_transitionS.Length;
			DFA211_transition = new short[numStates][];
			for ( int i=0; i < numStates; i++ )
			{
				DFA211_transition[i] = DFA.UnpackEncodedString(DFA211_transitionS[i]);
			}
		}

		public DFA211( BaseRecognizer recognizer )
		{
			this.recognizer = recognizer;
			this.decisionNumber = 211;
			this.eot = DFA211_eot;
			this.eof = DFA211_eof;
			this.min = DFA211_min;
			this.max = DFA211_max;
			this.accept = DFA211_accept;
			this.special = DFA211_special;
			this.transition = DFA211_transition;
		}

		public override string Description { get { return "()* loopback of 449:9: ( ( SkipSpace )* op= relationalOperatorNoIn ( SkipSpace )* rhs= shiftExpression -> ^( BINARY_EXPR $op $relationalExpressionNoIn $rhs) )*"; } }

		public override void Error(NoViableAltException nvae)
		{
			DebugRecognitionException(nvae);
		}
	}

	private class DFA214 : DFA
	{
		private const string DFA214_eotS =
			"\x4\xFFFF";
		private const string DFA214_eofS =
			"\x1\x2\x3\xFFFF";
		private const string DFA214_minS =
			"\x2\x5\x2\xFFFF";
		private const string DFA214_maxS =
			"\x2\x9A\x2\xFFFF";
		private const string DFA214_acceptS =
			"\x2\xFFFF\x1\x2\x1\x1";
		private const string DFA214_specialS =
			"\x4\xFFFF}>";
		private static readonly string[] DFA214_transitionS =
			{
				"\x1\x2\x4\xFFFF\x1\x2\x2\xFFFF\x1\x2\x1\xFFFF\x1\x2\x5\xFFFF\x1\x2\xE"+
				"\xFFFF\x1\x2\xA\xFFFF\x2\x2\x7\xFFFF\x1\x2\x5\xFFFF\x1\x2\x3\xFFFF\x2"+
				"\x2\xA\xFFFF\x1\x2\x8\xFFFF\x1\x2\x6\xFFFF\x1\x2\x2\xFFFF\x1\x2\x6\xFFFF"+
				"\x1\x2\x1\x3\x1\xFFFF\x1\x3\x6\xFFFF\x1\x1\xA\xFFFF\x1\x3\xB\xFFFF\x1"+
				"\x2\x1\xFFFF\x2\x2\x1\xFFFF\x1\x2\xB\xFFFF\x1\x2",
				"\x1\x2\x4\xFFFF\x1\x2\x2\xFFFF\x1\x2\x1\xFFFF\x1\x2\x5\xFFFF\x1\x2\xE"+
				"\xFFFF\x1\x2\xA\xFFFF\x2\x2\x7\xFFFF\x1\x2\x5\xFFFF\x1\x2\x3\xFFFF\x2"+
				"\x2\xA\xFFFF\x1\x2\x8\xFFFF\x1\x2\x6\xFFFF\x1\x2\x2\xFFFF\x1\x2\x6\xFFFF"+
				"\x1\x2\x1\x3\x1\xFFFF\x1\x3\x6\xFFFF\x1\x1\xA\xFFFF\x1\x3\xB\xFFFF\x1"+
				"\x2\x1\xFFFF\x2\x2\x1\xFFFF\x1\x2\xB\xFFFF\x1\x2",
				"",
				""
			};

		private static readonly short[] DFA214_eot = DFA.UnpackEncodedString(DFA214_eotS);
		private static readonly short[] DFA214_eof = DFA.UnpackEncodedString(DFA214_eofS);
		private static readonly char[] DFA214_min = DFA.UnpackEncodedStringToUnsignedChars(DFA214_minS);
		private static readonly char[] DFA214_max = DFA.UnpackEncodedStringToUnsignedChars(DFA214_maxS);
		private static readonly short[] DFA214_accept = DFA.UnpackEncodedString(DFA214_acceptS);
		private static readonly short[] DFA214_special = DFA.UnpackEncodedString(DFA214_specialS);
		private static readonly short[][] DFA214_transition;

		static DFA214()
		{
			int numStates = DFA214_transitionS.Length;
			DFA214_transition = new short[numStates][];
			for ( int i=0; i < numStates; i++ )
			{
				DFA214_transition[i] = DFA.UnpackEncodedString(DFA214_transitionS[i]);
			}
		}

		public DFA214( BaseRecognizer recognizer )
		{
			this.recognizer = recognizer;
			this.decisionNumber = 214;
			this.eot = DFA214_eot;
			this.eof = DFA214_eof;
			this.min = DFA214_min;
			this.max = DFA214_max;
			this.accept = DFA214_accept;
			this.special = DFA214_special;
			this.transition = DFA214_transition;
		}

		public override string Description { get { return "()* loopback of 462:9: ( ( SkipSpace )* op= shiftOperator ( SkipSpace )* rhs= additiveExpression -> ^( BINARY_EXPR $op $shiftExpression $rhs) )*"; } }

		public override void Error(NoViableAltException nvae)
		{
			DebugRecognitionException(nvae);
		}
	}

	private class DFA217 : DFA
	{
		private const string DFA217_eotS =
			"\x4\xFFFF";
		private const string DFA217_eofS =
			"\x1\x2\x3\xFFFF";
		private const string DFA217_minS =
			"\x2\x5\x2\xFFFF";
		private const string DFA217_maxS =
			"\x2\x9A\x2\xFFFF";
		private const string DFA217_acceptS =
			"\x2\xFFFF\x1\x2\x1\x1";
		private const string DFA217_specialS =
			"\x4\xFFFF}>";
		private static readonly string[] DFA217_transitionS =
			{
				"\x1\x2\x4\xFFFF\x1\x2\x2\xFFFF\x1\x2\x1\xFFFF\x1\x2\x5\xFFFF\x1\x2\xE"+
				"\xFFFF\x1\x2\xA\xFFFF\x2\x2\x7\xFFFF\x1\x2\x5\xFFFF\x1\x2\x3\xFFFF\x2"+
				"\x2\x3\xFFFF\x1\x3\x6\xFFFF\x1\x2\x8\xFFFF\x1\x2\x1\x3\x5\xFFFF\x1\x2"+
				"\x2\xFFFF\x1\x2\x6\xFFFF\x2\x2\x1\xFFFF\x1\x2\x6\xFFFF\x1\x1\xA\xFFFF"+
				"\x1\x2\xB\xFFFF\x1\x2\x1\xFFFF\x2\x2\x1\xFFFF\x1\x2\xB\xFFFF\x1\x2",
				"\x1\x2\x4\xFFFF\x1\x2\x2\xFFFF\x1\x2\x1\xFFFF\x1\x2\x5\xFFFF\x1\x2\xE"+
				"\xFFFF\x1\x2\xA\xFFFF\x2\x2\x7\xFFFF\x1\x2\x5\xFFFF\x1\x2\x3\xFFFF\x2"+
				"\x2\x3\xFFFF\x1\x3\x6\xFFFF\x1\x2\x8\xFFFF\x1\x2\x1\x3\x5\xFFFF\x1\x2"+
				"\x2\xFFFF\x1\x2\x6\xFFFF\x2\x2\x1\xFFFF\x1\x2\x6\xFFFF\x1\x1\xA\xFFFF"+
				"\x1\x2\xB\xFFFF\x1\x2\x1\xFFFF\x2\x2\x1\xFFFF\x1\x2\xB\xFFFF\x1\x2",
				"",
				""
			};

		private static readonly short[] DFA217_eot = DFA.UnpackEncodedString(DFA217_eotS);
		private static readonly short[] DFA217_eof = DFA.UnpackEncodedString(DFA217_eofS);
		private static readonly char[] DFA217_min = DFA.UnpackEncodedStringToUnsignedChars(DFA217_minS);
		private static readonly char[] DFA217_max = DFA.UnpackEncodedStringToUnsignedChars(DFA217_maxS);
		private static readonly short[] DFA217_accept = DFA.UnpackEncodedString(DFA217_acceptS);
		private static readonly short[] DFA217_special = DFA.UnpackEncodedString(DFA217_specialS);
		private static readonly short[][] DFA217_transition;

		static DFA217()
		{
			int numStates = DFA217_transitionS.Length;
			DFA217_transition = new short[numStates][];
			for ( int i=0; i < numStates; i++ )
			{
				DFA217_transition[i] = DFA.UnpackEncodedString(DFA217_transitionS[i]);
			}
		}

		public DFA217( BaseRecognizer recognizer )
		{
			this.recognizer = recognizer;
			this.decisionNumber = 217;
			this.eot = DFA217_eot;
			this.eof = DFA217_eof;
			this.min = DFA217_min;
			this.max = DFA217_max;
			this.accept = DFA217_accept;
			this.special = DFA217_special;
			this.transition = DFA217_transition;
		}

		public override string Description { get { return "()* loopback of 471:9: ( ( SkipSpace )* op= additiveOperator ( SkipSpace )* rhs= multiplicativeExpression -> ^( BINARY_EXPR $op $additiveExpression $rhs) )*"; } }

		public override void Error(NoViableAltException nvae)
		{
			DebugRecognitionException(nvae);
		}
	}

	private class DFA220 : DFA
	{
		private const string DFA220_eotS =
			"\x4\xFFFF";
		private const string DFA220_eofS =
			"\x1\x2\x3\xFFFF";
		private const string DFA220_minS =
			"\x2\x5\x2\xFFFF";
		private const string DFA220_maxS =
			"\x2\x9A\x2\xFFFF";
		private const string DFA220_acceptS =
			"\x2\xFFFF\x1\x2\x1\x1";
		private const string DFA220_specialS =
			"\x4\xFFFF}>";
		private static readonly string[] DFA220_transitionS =
			{
				"\x1\x2\x4\xFFFF\x1\x2\x2\xFFFF\x1\x2\x1\xFFFF\x1\x2\x5\xFFFF\x1\x2\x5"+
				"\xFFFF\x1\x3\x8\xFFFF\x1\x2\xA\xFFFF\x2\x2\x7\xFFFF\x1\x2\x5\xFFFF\x1"+
				"\x2\x3\xFFFF\x2\x2\x3\xFFFF\x1\x2\x2\xFFFF\x1\x3\x1\xFFFF\x1\x3\x1\xFFFF"+
				"\x1\x2\x8\xFFFF\x2\x2\x5\xFFFF\x1\x2\x2\xFFFF\x1\x2\x6\xFFFF\x2\x2\x1"+
				"\xFFFF\x1\x2\x6\xFFFF\x1\x1\xA\xFFFF\x1\x2\xB\xFFFF\x1\x2\x1\xFFFF\x2"+
				"\x2\x1\xFFFF\x1\x2\xB\xFFFF\x1\x2",
				"\x1\x2\x4\xFFFF\x1\x2\x2\xFFFF\x1\x2\x1\xFFFF\x1\x2\x5\xFFFF\x1\x2\x5"+
				"\xFFFF\x1\x3\x8\xFFFF\x1\x2\xA\xFFFF\x2\x2\x7\xFFFF\x1\x2\x5\xFFFF\x1"+
				"\x2\x3\xFFFF\x2\x2\x3\xFFFF\x1\x2\x2\xFFFF\x1\x3\x1\xFFFF\x1\x3\x1\xFFFF"+
				"\x1\x2\x8\xFFFF\x2\x2\x5\xFFFF\x1\x2\x2\xFFFF\x1\x2\x6\xFFFF\x2\x2\x1"+
				"\xFFFF\x1\x2\x6\xFFFF\x1\x1\xA\xFFFF\x1\x2\xB\xFFFF\x1\x2\x1\xFFFF\x2"+
				"\x2\x1\xFFFF\x1\x2\xB\xFFFF\x1\x2",
				"",
				""
			};

		private static readonly short[] DFA220_eot = DFA.UnpackEncodedString(DFA220_eotS);
		private static readonly short[] DFA220_eof = DFA.UnpackEncodedString(DFA220_eofS);
		private static readonly char[] DFA220_min = DFA.UnpackEncodedStringToUnsignedChars(DFA220_minS);
		private static readonly char[] DFA220_max = DFA.UnpackEncodedStringToUnsignedChars(DFA220_maxS);
		private static readonly short[] DFA220_accept = DFA.UnpackEncodedString(DFA220_acceptS);
		private static readonly short[] DFA220_special = DFA.UnpackEncodedString(DFA220_specialS);
		private static readonly short[][] DFA220_transition;

		static DFA220()
		{
			int numStates = DFA220_transitionS.Length;
			DFA220_transition = new short[numStates][];
			for ( int i=0; i < numStates; i++ )
			{
				DFA220_transition[i] = DFA.UnpackEncodedString(DFA220_transitionS[i]);
			}
		}

		public DFA220( BaseRecognizer recognizer )
		{
			this.recognizer = recognizer;
			this.decisionNumber = 220;
			this.eot = DFA220_eot;
			this.eof = DFA220_eof;
			this.min = DFA220_min;
			this.max = DFA220_max;
			this.accept = DFA220_accept;
			this.special = DFA220_special;
			this.transition = DFA220_transition;
		}

		public override string Description { get { return "()* loopback of 480:9: ( ( SkipSpace )* op= multiplicativeOperator ( SkipSpace )* rhs= unaryExpression -> ^( BINARY_EXPR $op $multiplicativeExpression $rhs) )*"; } }

		public override void Error(NoViableAltException nvae)
		{
			DebugRecognitionException(nvae);
		}
	}

	private class DFA224 : DFA
	{
		private const string DFA224_eotS =
			"\xC\xFFFF";
		private const string DFA224_eofS =
			"\xC\xFFFF";
		private const string DFA224_minS =
			"\x1\x13\x9\x0\x2\xFFFF";
		private const string DFA224_maxS =
			"\x1\x99\x9\x0\x2\xFFFF";
		private const string DFA224_acceptS =
			"\xA\xFFFF\x1\x1\x1\x2";
		private const string DFA224_specialS =
			"\x1\xFFFF\x1\x0\x1\x1\x1\x2\x1\x3\x1\x4\x1\x5\x1\x6\x1\x7\x1\x8\x2\xFFFF}>";
		private static readonly string[] DFA224_transitionS =
			{
				"\x1\x4\x15\xFFFF\x1\x4\xD\xFFFF\x1\x3\x7\xFFFF\x1\x2\xF\xFFFF\x1\x9"+
				"\x3\xFFFF\x1\x4\x2\xFFFF\x1\x4\x10\xFFFF\x1\x4\xB\xFFFF\x1\x4\x1\x1"+
				"\x13\xFFFF\x1\x7\x4\xFFFF\x1\x5\x6\xFFFF\x1\x8\x4\xFFFF\x1\x6",
				"\x1\xFFFF",
				"\x1\xFFFF",
				"\x1\xFFFF",
				"\x1\xFFFF",
				"\x1\xFFFF",
				"\x1\xFFFF",
				"\x1\xFFFF",
				"\x1\xFFFF",
				"\x1\xFFFF",
				"",
				""
			};

		private static readonly short[] DFA224_eot = DFA.UnpackEncodedString(DFA224_eotS);
		private static readonly short[] DFA224_eof = DFA.UnpackEncodedString(DFA224_eofS);
		private static readonly char[] DFA224_min = DFA.UnpackEncodedStringToUnsignedChars(DFA224_minS);
		private static readonly char[] DFA224_max = DFA.UnpackEncodedStringToUnsignedChars(DFA224_maxS);
		private static readonly short[] DFA224_accept = DFA.UnpackEncodedString(DFA224_acceptS);
		private static readonly short[] DFA224_special = DFA.UnpackEncodedString(DFA224_specialS);
		private static readonly short[][] DFA224_transition;

		static DFA224()
		{
			int numStates = DFA224_transitionS.Length;
			DFA224_transition = new short[numStates][];
			for ( int i=0; i < numStates; i++ )
			{
				DFA224_transition[i] = DFA.UnpackEncodedString(DFA224_transitionS[i]);
			}
		}

		public DFA224( BaseRecognizer recognizer, SpecialStateTransitionHandler specialStateTransition )
			: base(specialStateTransition)
		{
			this.recognizer = recognizer;
			this.decisionNumber = 224;
			this.eot = DFA224_eot;
			this.eof = DFA224_eof;
			this.min = DFA224_min;
			this.max = DFA224_max;
			this.accept = DFA224_accept;
			this.special = DFA224_special;
			this.transition = DFA224_transition;
		}

		public override string Description { get { return "497:1: postfixExpression : ( leftHandSideExpression (op1= PLUS_INC |op2= MINUS_INC ) -> ^( POSTFIX ( $op1)? ( $op2)? leftHandSideExpression ) | leftHandSideExpression );"; } }

		public override void Error(NoViableAltException nvae)
		{
			DebugRecognitionException(nvae);
		}
	}

	private int SpecialStateTransition224(DFA dfa, int s, IIntStream _input)
	{
		ITokenStream input = (ITokenStream)_input;
		int _s = s;
		switch (s)
		{
			case 0:
				int LA224_1 = input.LA(1);


				int index224_1 = input.Index;
				input.Rewind();
				s = -1;
				if ( (EvaluatePredicate(synpred277_JavaScript_fragment)) ) {s = 10;}

				else if ( (true) ) {s = 11;}


				input.Seek(index224_1);
				if ( s>=0 ) return s;
				break;
			case 1:
				int LA224_2 = input.LA(1);


				int index224_2 = input.Index;
				input.Rewind();
				s = -1;
				if ( (EvaluatePredicate(synpred277_JavaScript_fragment)) ) {s = 10;}

				else if ( (true) ) {s = 11;}


				input.Seek(index224_2);
				if ( s>=0 ) return s;
				break;
			case 2:
				int LA224_3 = input.LA(1);


				int index224_3 = input.Index;
				input.Rewind();
				s = -1;
				if ( (EvaluatePredicate(synpred277_JavaScript_fragment)) ) {s = 10;}

				else if ( (true) ) {s = 11;}


				input.Seek(index224_3);
				if ( s>=0 ) return s;
				break;
			case 3:
				int LA224_4 = input.LA(1);


				int index224_4 = input.Index;
				input.Rewind();
				s = -1;
				if ( (EvaluatePredicate(synpred277_JavaScript_fragment)) ) {s = 10;}

				else if ( (true) ) {s = 11;}


				input.Seek(index224_4);
				if ( s>=0 ) return s;
				break;
			case 4:
				int LA224_5 = input.LA(1);


				int index224_5 = input.Index;
				input.Rewind();
				s = -1;
				if ( (EvaluatePredicate(synpred277_JavaScript_fragment)) ) {s = 10;}

				else if ( (true) ) {s = 11;}


				input.Seek(index224_5);
				if ( s>=0 ) return s;
				break;
			case 5:
				int LA224_6 = input.LA(1);


				int index224_6 = input.Index;
				input.Rewind();
				s = -1;
				if ( (EvaluatePredicate(synpred277_JavaScript_fragment)) ) {s = 10;}

				else if ( (true) ) {s = 11;}


				input.Seek(index224_6);
				if ( s>=0 ) return s;
				break;
			case 6:
				int LA224_7 = input.LA(1);


				int index224_7 = input.Index;
				input.Rewind();
				s = -1;
				if ( (EvaluatePredicate(synpred277_JavaScript_fragment)) ) {s = 10;}

				else if ( (true) ) {s = 11;}


				input.Seek(index224_7);
				if ( s>=0 ) return s;
				break;
			case 7:
				int LA224_8 = input.LA(1);


				int index224_8 = input.Index;
				input.Rewind();
				s = -1;
				if ( (EvaluatePredicate(synpred277_JavaScript_fragment)) ) {s = 10;}

				else if ( (true) ) {s = 11;}


				input.Seek(index224_8);
				if ( s>=0 ) return s;
				break;
			case 8:
				int LA224_9 = input.LA(1);


				int index224_9 = input.Index;
				input.Rewind();
				s = -1;
				if ( (EvaluatePredicate(synpred277_JavaScript_fragment)) ) {s = 10;}

				else if ( (true) ) {s = 11;}


				input.Seek(index224_9);
				if ( s>=0 ) return s;
				break;
		}
		if (state.backtracking > 0) {state.failed=true; return -1;}
		NoViableAltException nvae = new NoViableAltException(dfa.Description, 224, _s, input);
		dfa.Error(nvae);
		throw nvae;
	}
	private class DFA233 : DFA
	{
		private const string DFA233_eotS =
			"\x4\xFFFF";
		private const string DFA233_eofS =
			"\x4\xFFFF";
		private const string DFA233_minS =
			"\x2\x15\x2\xFFFF";
		private const string DFA233_maxS =
			"\x2\x8E\x2\xFFFF";
		private const string DFA233_acceptS =
			"\x2\xFFFF\x1\x2\x1\x1";
		private const string DFA233_specialS =
			"\x4\xFFFF}>";
		private static readonly string[] DFA233_transitionS =
			{
				"\x1\x3\x5C\xFFFF\x1\x1\x1B\xFFFF\x1\x2",
				"\x1\x3\x5C\xFFFF\x1\x1\x1B\xFFFF\x1\x2",
				"",
				""
			};

		private static readonly short[] DFA233_eot = DFA.UnpackEncodedString(DFA233_eotS);
		private static readonly short[] DFA233_eof = DFA.UnpackEncodedString(DFA233_eofS);
		private static readonly char[] DFA233_min = DFA.UnpackEncodedStringToUnsignedChars(DFA233_minS);
		private static readonly char[] DFA233_max = DFA.UnpackEncodedStringToUnsignedChars(DFA233_maxS);
		private static readonly short[] DFA233_accept = DFA.UnpackEncodedString(DFA233_acceptS);
		private static readonly short[] DFA233_special = DFA.UnpackEncodedString(DFA233_specialS);
		private static readonly short[][] DFA233_transition;

		static DFA233()
		{
			int numStates = DFA233_transitionS.Length;
			DFA233_transition = new short[numStates][];
			for ( int i=0; i < numStates; i++ )
			{
				DFA233_transition[i] = DFA.UnpackEncodedString(DFA233_transitionS[i]);
			}
		}

		public DFA233( BaseRecognizer recognizer )
		{
			this.recognizer = recognizer;
			this.decisionNumber = 233;
			this.eot = DFA233_eot;
			this.eof = DFA233_eof;
			this.min = DFA233_min;
			this.max = DFA233_max;
			this.accept = DFA233_accept;
			this.special = DFA233_special;
			this.transition = DFA233_transition;
		}

		public override string Description { get { return "()* loopback of 516:44: ( ( SkipSpace )* ',' ( ( SkipSpace )* assignmentExpression )? )*"; } }

		public override void Error(NoViableAltException nvae)
		{
			DebugRecognitionException(nvae);
		}
	}

	private class DFA232 : DFA
	{
		private const string DFA232_eotS =
			"\x4\xFFFF";
		private const string DFA232_eofS =
			"\x4\xFFFF";
		private const string DFA232_minS =
			"\x2\xC\x2\xFFFF";
		private const string DFA232_maxS =
			"\x2\x99\x2\xFFFF";
		private const string DFA232_acceptS =
			"\x2\xFFFF\x1\x1\x1\x2";
		private const string DFA232_specialS =
			"\x4\xFFFF}>";
		private static readonly string[] DFA232_transitionS =
			{
				"\x1\x2\x6\xFFFF\x1\x2\x1\xFFFF\x1\x3\x4\xFFFF\x1\x2\x3\xFFFF\x1\x2\xA"+
				"\xFFFF\x1\x2\xD\xFFFF\x1\x2\x7\xFFFF\x1\x2\x7\xFFFF\x1\x2\x1\xFFFF\x1"+
				"\x2\x5\xFFFF\x1\x2\x2\xFFFF\x2\x2\x2\xFFFF\x1\x2\x1\xFFFF\x1\x2\x1\xFFFF"+
				"\x1\x2\xC\xFFFF\x1\x2\xA\xFFFF\x1\x1\x2\x2\x5\xFFFF\x1\x2\xA\xFFFF\x1"+
				"\x2\x2\xFFFF\x1\x2\x4\xFFFF\x1\x2\x1\x3\x5\xFFFF\x1\x2\x4\xFFFF\x1\x2",
				"\x1\x2\x6\xFFFF\x1\x2\x1\xFFFF\x1\x3\x4\xFFFF\x1\x2\x3\xFFFF\x1\x2\xA"+
				"\xFFFF\x1\x2\xD\xFFFF\x1\x2\x7\xFFFF\x1\x2\x7\xFFFF\x1\x2\x1\xFFFF\x1"+
				"\x2\x5\xFFFF\x1\x2\x2\xFFFF\x2\x2\x2\xFFFF\x1\x2\x1\xFFFF\x1\x2\x1\xFFFF"+
				"\x1\x2\xC\xFFFF\x1\x2\xA\xFFFF\x1\x1\x2\x2\x5\xFFFF\x1\x2\xA\xFFFF\x1"+
				"\x2\x2\xFFFF\x1\x2\x4\xFFFF\x1\x2\x1\x3\x5\xFFFF\x1\x2\x4\xFFFF\x1\x2",
				"",
				""
			};

		private static readonly short[] DFA232_eot = DFA.UnpackEncodedString(DFA232_eotS);
		private static readonly short[] DFA232_eof = DFA.UnpackEncodedString(DFA232_eofS);
		private static readonly char[] DFA232_min = DFA.UnpackEncodedStringToUnsignedChars(DFA232_minS);
		private static readonly char[] DFA232_max = DFA.UnpackEncodedStringToUnsignedChars(DFA232_maxS);
		private static readonly short[] DFA232_accept = DFA.UnpackEncodedString(DFA232_acceptS);
		private static readonly short[] DFA232_special = DFA.UnpackEncodedString(DFA232_specialS);
		private static readonly short[][] DFA232_transition;

		static DFA232()
		{
			int numStates = DFA232_transitionS.Length;
			DFA232_transition = new short[numStates][];
			for ( int i=0; i < numStates; i++ )
			{
				DFA232_transition[i] = DFA.UnpackEncodedString(DFA232_transitionS[i]);
			}
		}

		public DFA232( BaseRecognizer recognizer )
		{
			this.recognizer = recognizer;
			this.decisionNumber = 232;
			this.eot = DFA232_eot;
			this.eof = DFA232_eof;
			this.min = DFA232_min;
			this.max = DFA232_max;
			this.accept = DFA232_accept;
			this.special = DFA232_special;
			this.transition = DFA232_transition;
		}

		public override string Description { get { return "516:60: ( ( SkipSpace )* assignmentExpression )?"; } }

		public override void Error(NoViableAltException nvae)
		{
			DebugRecognitionException(nvae);
		}
	}

	private class DFA241 : DFA
	{
		private const string DFA241_eotS =
			"\x5\xFFFF";
		private const string DFA241_eofS =
			"\x5\xFFFF";
		private const string DFA241_minS =
			"\x1\x99\x2\x3F\x2\xFFFF";
		private const string DFA241_maxS =
			"\x1\x99\x2\x9A\x2\xFFFF";
		private const string DFA241_acceptS =
			"\x3\xFFFF\x1\x1\x1\x2";
		private const string DFA241_specialS =
			"\x5\xFFFF}>";
		private static readonly string[] DFA241_transitionS =
			{
				"\x1\x1",
				"\x1\x3\x16\xFFFF\x1\x3\x1B\xFFFF\x1\x2\x1\x3\x26\xFFFF\x1\x4",
				"\x1\x3\x16\xFFFF\x1\x3\x1B\xFFFF\x1\x2\x1\x3\x26\xFFFF\x1\x4",
				"",
				""
			};

		private static readonly short[] DFA241_eot = DFA.UnpackEncodedString(DFA241_eotS);
		private static readonly short[] DFA241_eof = DFA.UnpackEncodedString(DFA241_eofS);
		private static readonly char[] DFA241_min = DFA.UnpackEncodedStringToUnsignedChars(DFA241_minS);
		private static readonly char[] DFA241_max = DFA.UnpackEncodedStringToUnsignedChars(DFA241_maxS);
		private static readonly short[] DFA241_accept = DFA.UnpackEncodedString(DFA241_acceptS);
		private static readonly short[] DFA241_special = DFA.UnpackEncodedString(DFA241_specialS);
		private static readonly short[][] DFA241_transition;

		static DFA241()
		{
			int numStates = DFA241_transitionS.Length;
			DFA241_transition = new short[numStates][];
			for ( int i=0; i < numStates; i++ )
			{
				DFA241_transition[i] = DFA.UnpackEncodedString(DFA241_transitionS[i]);
			}
		}

		public DFA241( BaseRecognizer recognizer )
		{
			this.recognizer = recognizer;
			this.decisionNumber = 241;
			this.eot = DFA241_eot;
			this.eof = DFA241_eof;
			this.min = DFA241_min;
			this.max = DFA241_max;
			this.accept = DFA241_accept;
			this.special = DFA241_special;
			this.transition = DFA241_transition;
		}

		public override string Description { get { return "521:1: objectLiteral : ( '{' ( SkipSpace )* propertyNameAndValue ( ( SkipSpace )* ',' ( SkipSpace )* propertyNameAndValue )* ( SkipSpace )* '}' -> ^( INLINE_OBJ_INIT ( propertyNameAndValue )+ ) | '{' ( SkipSpace )* '}' -> ^( INLINE_OBJ_INIT ) );"; } }

		public override void Error(NoViableAltException nvae)
		{
			DebugRecognitionException(nvae);
		}
	}

	private class DFA238 : DFA
	{
		private const string DFA238_eotS =
			"\x4\xFFFF";
		private const string DFA238_eofS =
			"\x4\xFFFF";
		private const string DFA238_minS =
			"\x2\x15\x2\xFFFF";
		private const string DFA238_maxS =
			"\x2\x9A\x2\xFFFF";
		private const string DFA238_acceptS =
			"\x2\xFFFF\x1\x2\x1\x1";
		private const string DFA238_specialS =
			"\x4\xFFFF}>";
		private static readonly string[] DFA238_transitionS =
			{
				"\x1\x3\x5C\xFFFF\x1\x1\x27\xFFFF\x1\x2",
				"\x1\x3\x5C\xFFFF\x1\x1\x27\xFFFF\x1\x2",
				"",
				""
			};

		private static readonly short[] DFA238_eot = DFA.UnpackEncodedString(DFA238_eotS);
		private static readonly short[] DFA238_eof = DFA.UnpackEncodedString(DFA238_eofS);
		private static readonly char[] DFA238_min = DFA.UnpackEncodedStringToUnsignedChars(DFA238_minS);
		private static readonly char[] DFA238_max = DFA.UnpackEncodedStringToUnsignedChars(DFA238_maxS);
		private static readonly short[] DFA238_accept = DFA.UnpackEncodedString(DFA238_acceptS);
		private static readonly short[] DFA238_special = DFA.UnpackEncodedString(DFA238_specialS);
		private static readonly short[][] DFA238_transition;

		static DFA238()
		{
			int numStates = DFA238_transitionS.Length;
			DFA238_transition = new short[numStates][];
			for ( int i=0; i < numStates; i++ )
			{
				DFA238_transition[i] = DFA.UnpackEncodedString(DFA238_transitionS[i]);
			}
		}

		public DFA238( BaseRecognizer recognizer )
		{
			this.recognizer = recognizer;
			this.decisionNumber = 238;
			this.eot = DFA238_eot;
			this.eof = DFA238_eof;
			this.min = DFA238_min;
			this.max = DFA238_max;
			this.accept = DFA238_accept;
			this.special = DFA238_special;
			this.transition = DFA238_transition;
		}

		public override string Description { get { return "()* loopback of 522:43: ( ( SkipSpace )* ',' ( SkipSpace )* propertyNameAndValue )*"; } }

		public override void Error(NoViableAltException nvae)
		{
			DebugRecognitionException(nvae);
		}
	}

	private class DFA245 : DFA
	{
		private const string DFA245_eotS =
			"\x15\xFFFF";
		private const string DFA245_eofS =
			"\x15\xFFFF";
		private const string DFA245_minS =
			"\x1\x37\x1\x31\x1\x3F\x2\x7B\x1\x8A\x1\xFFFF\x3\x3F\x1\x88\x1\x8A\x1"+
			"\x8E\x1\x7B\x2\xFFFF\x2\x3F\x2\x7B\x1\x3F";
		private const string DFA245_maxS =
			"\x1\x37\x1\x8D\x1\x3F\x2\x9A\x1\x8E\x1\xFFFF\x1\x3F\x1\x7C\x1\x3F\x1"+
			"\x9A\x2\x8E\x1\x9A\x2\xFFFF\x2\x7C\x2\x9A\x1\x7C";
		private const string DFA245_acceptS =
			"\x6\xFFFF\x1\x1\x7\xFFFF\x1\x2\x1\x3\x5\xFFFF";
		private const string DFA245_specialS =
			"\x15\xFFFF}>";
		private static readonly string[] DFA245_transitionS =
			{
				"\x1\x1",
				"\x1\x4\xD\xFFFF\x1\x3\x4D\xFFFF\x1\x2",
				"\x1\x5",
				"\x1\x7\x1E\xFFFF\x1\x6",
				"\x1\x7\x1E\xFFFF\x1\x6",
				"\x1\x8\x3\xFFFF\x1\x9",
				"",
				"\x1\xA",
				"\x1\xB\x3C\xFFFF\x1\xC",
				"\x1\xD",
				"\x1\xF\x11\xFFFF\x1\xE",
				"\x1\x10\x3\xFFFF\x1\x9",
				"\x1\x9",
				"\x1\x7\xE\xFFFF\x1\x11\xF\xFFFF\x1\x6",
				"",
				"",
				"\x1\xB\x3C\xFFFF\x1\xC",
				"\x1\x12\x3C\xFFFF\x1\x13",
				"\x1\x7\xE\xFFFF\x1\x14\xF\xFFFF\x1\x6",
				"\x1\x7\x1E\xFFFF\x1\x6",
				"\x1\x12\x3C\xFFFF\x1\x13"
			};

		private static readonly short[] DFA245_eot = DFA.UnpackEncodedString(DFA245_eotS);
		private static readonly short[] DFA245_eof = DFA.UnpackEncodedString(DFA245_eofS);
		private static readonly char[] DFA245_min = DFA.UnpackEncodedStringToUnsignedChars(DFA245_minS);
		private static readonly char[] DFA245_max = DFA.UnpackEncodedStringToUnsignedChars(DFA245_maxS);
		private static readonly short[] DFA245_accept = DFA.UnpackEncodedString(DFA245_acceptS);
		private static readonly short[] DFA245_special = DFA.UnpackEncodedString(DFA245_specialS);
		private static readonly short[][] DFA245_transition;

		static DFA245()
		{
			int numStates = DFA245_transitionS.Length;
			DFA245_transition = new short[numStates][];
			for ( int i=0; i < numStates; i++ )
			{
				DFA245_transition[i] = DFA.UnpackEncodedString(DFA245_transitionS[i]);
			}
		}

		public DFA245( BaseRecognizer recognizer )
		{
			this.recognizer = recognizer;
			this.decisionNumber = 245;
			this.eot = DFA245_eot;
			this.eof = DFA245_eof;
			this.min = DFA245_min;
			this.max = DFA245_max;
			this.accept = DFA245_accept;
			this.special = DFA245_special;
			this.transition = DFA245_transition;
		}

		public override string Description { get { return "551:1: importedNotation : ( IMPORT_START importedTypeName '}' | IMPORT_START type= importedTypeName TYPE_SEPERATOR ident= Identifier '}' -> ^( TYPE_SEPERATOR $type $ident) | IMPORT_START type= importedTypeName TYPE_SEPERATOR ident= Identifier args= importedMethodArguments '}' -> ^( TYPE_SEPERATOR $type $ident $args) );"; } }

		public override void Error(NoViableAltException nvae)
		{
			DebugRecognitionException(nvae);
		}
	}

	private class DFA250 : DFA
	{
		private const string DFA250_eotS =
			"\x4\xFFFF";
		private const string DFA250_eofS =
			"\x4\xFFFF";
		private const string DFA250_minS =
			"\x2\x31\x2\xFFFF";
		private const string DFA250_maxS =
			"\x2\x8D\x2\xFFFF";
		private const string DFA250_acceptS =
			"\x2\xFFFF\x1\x1\x1\x2";
		private const string DFA250_specialS =
			"\x4\xFFFF}>";
		private static readonly string[] DFA250_transitionS =
			{
				"\x1\x2\xD\xFFFF\x1\x2\x32\xFFFF\x1\x1\x16\xFFFF\x1\x3\x3\xFFFF\x1\x2",
				"\x1\x2\xD\xFFFF\x1\x2\x32\xFFFF\x1\x1\x16\xFFFF\x1\x3\x3\xFFFF\x1\x2",
				"",
				""
			};

		private static readonly short[] DFA250_eot = DFA.UnpackEncodedString(DFA250_eotS);
		private static readonly short[] DFA250_eof = DFA.UnpackEncodedString(DFA250_eofS);
		private static readonly char[] DFA250_min = DFA.UnpackEncodedStringToUnsignedChars(DFA250_minS);
		private static readonly char[] DFA250_max = DFA.UnpackEncodedStringToUnsignedChars(DFA250_maxS);
		private static readonly short[] DFA250_accept = DFA.UnpackEncodedString(DFA250_acceptS);
		private static readonly short[] DFA250_special = DFA.UnpackEncodedString(DFA250_specialS);
		private static readonly short[][] DFA250_transition;

		static DFA250()
		{
			int numStates = DFA250_transitionS.Length;
			DFA250_transition = new short[numStates][];
			for ( int i=0; i < numStates; i++ )
			{
				DFA250_transition[i] = DFA.UnpackEncodedString(DFA250_transitionS[i]);
			}
		}

		public DFA250( BaseRecognizer recognizer )
		{
			this.recognizer = recognizer;
			this.decisionNumber = 250;
			this.eot = DFA250_eot;
			this.eof = DFA250_eof;
			this.min = DFA250_min;
			this.max = DFA250_max;
			this.accept = DFA250_accept;
			this.special = DFA250_special;
			this.transition = DFA250_transition;
		}

		public override string Description { get { return "560:11: ( ( SkipSpace )* importedTypeName ( ( SkipSpace )* ',' ( SkipSpace )* importedTypeName )* )?"; } }

		public override void Error(NoViableAltException nvae)
		{
			DebugRecognitionException(nvae);
		}
	}

	private class DFA249 : DFA
	{
		private const string DFA249_eotS =
			"\x4\xFFFF";
		private const string DFA249_eofS =
			"\x4\xFFFF";
		private const string DFA249_minS =
			"\x2\x15\x2\xFFFF";
		private const string DFA249_maxS =
			"\x2\x89\x2\xFFFF";
		private const string DFA249_acceptS =
			"\x2\xFFFF\x1\x2\x1\x1";
		private const string DFA249_specialS =
			"\x4\xFFFF}>";
		private static readonly string[] DFA249_transitionS =
			{
				"\x1\x3\x5C\xFFFF\x1\x1\x16\xFFFF\x1\x2",
				"\x1\x3\x5C\xFFFF\x1\x1\x16\xFFFF\x1\x2",
				"",
				""
			};

		private static readonly short[] DFA249_eot = DFA.UnpackEncodedString(DFA249_eotS);
		private static readonly short[] DFA249_eof = DFA.UnpackEncodedString(DFA249_eofS);
		private static readonly char[] DFA249_min = DFA.UnpackEncodedStringToUnsignedChars(DFA249_minS);
		private static readonly char[] DFA249_max = DFA.UnpackEncodedStringToUnsignedChars(DFA249_maxS);
		private static readonly short[] DFA249_accept = DFA.UnpackEncodedString(DFA249_acceptS);
		private static readonly short[] DFA249_special = DFA.UnpackEncodedString(DFA249_specialS);
		private static readonly short[][] DFA249_transition;

		static DFA249()
		{
			int numStates = DFA249_transitionS.Length;
			DFA249_transition = new short[numStates][];
			for ( int i=0; i < numStates; i++ )
			{
				DFA249_transition[i] = DFA.UnpackEncodedString(DFA249_transitionS[i]);
			}
		}

		public DFA249( BaseRecognizer recognizer )
		{
			this.recognizer = recognizer;
			this.decisionNumber = 249;
			this.eot = DFA249_eot;
			this.eof = DFA249_eof;
			this.min = DFA249_min;
			this.max = DFA249_max;
			this.accept = DFA249_accept;
			this.special = DFA249_special;
			this.transition = DFA249_transition;
		}

		public override string Description { get { return "()* loopback of 560:40: ( ( SkipSpace )* ',' ( SkipSpace )* importedTypeName )*"; } }

		public override void Error(NoViableAltException nvae)
		{
			DebugRecognitionException(nvae);
		}
	}


	#endregion DFA

	#region Follow sets
	private static class Follow
	{
		public static readonly BitSet _SkipSpace_in_program351 = new BitSet(new ulong[]{0x80800200448C1000UL,0x4BC0180854C8280UL,0x3FA2130UL});
		public static readonly BitSet _sourceElements_in_program355 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL});
		public static readonly BitSet _SkipSpace_in_program357 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL});
		public static readonly BitSet _EOF_in_program361 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _sourceElement_in_sourceElements379 = new BitSet(new ulong[]{0x80800200448C1002UL,0x4BC0180854C8280UL,0x3FA2130UL});
		public static readonly BitSet _SkipSpace_in_sourceElements382 = new BitSet(new ulong[]{0x80800200448C1000UL,0x4BC0180854C8280UL,0x3FA2130UL});
		public static readonly BitSet _sourceElement_in_sourceElements385 = new BitSet(new ulong[]{0x80800200448C1002UL,0x4BC0180854C8280UL,0x3FA2130UL});
		public static readonly BitSet _functionDeclaration_in_sourceElement421 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _statement_in_sourceElement429 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _148_in_functionDeclaration447 = new BitSet(new ulong[]{0x8000000000000000UL,0x4000000000000UL});
		public static readonly BitSet _SkipSpace_in_functionDeclaration449 = new BitSet(new ulong[]{0x8000000000000000UL,0x4000000000000UL});
		public static readonly BitSet _Identifier_in_functionDeclaration454 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x100UL});
		public static readonly BitSet _SkipSpace_in_functionDeclaration456 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x100UL});
		public static readonly BitSet _formalParameterList_in_functionDeclaration461 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x2000000UL});
		public static readonly BitSet _SkipSpace_in_functionDeclaration463 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x2000000UL});
		public static readonly BitSet _functionBody_in_functionDeclaration468 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _148_in_functionExpression508 = new BitSet(new ulong[]{0x8000000000000000UL,0x4000000000000UL,0x100UL});
		public static readonly BitSet _SkipSpace_in_functionExpression510 = new BitSet(new ulong[]{0x8000000000000000UL,0x4000000000000UL,0x100UL});
		public static readonly BitSet _Identifier_in_functionExpression515 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x100UL});
		public static readonly BitSet _SkipSpace_in_functionExpression518 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x100UL});
		public static readonly BitSet _formalParameterList_in_functionExpression523 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x2000000UL});
		public static readonly BitSet _SkipSpace_in_functionExpression525 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x2000000UL});
		public static readonly BitSet _functionBody_in_functionExpression530 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _136_in_formalParameterList571 = new BitSet(new ulong[]{0x8000000000000000UL,0x4000000000000UL,0x200UL});
		public static readonly BitSet _SkipSpace_in_formalParameterList574 = new BitSet(new ulong[]{0x8000000000000000UL,0x4000000000000UL});
		public static readonly BitSet _Identifier_in_formalParameterList577 = new BitSet(new ulong[]{0x200000UL,0x4000000000000UL,0x200UL});
		public static readonly BitSet _SkipSpace_in_formalParameterList580 = new BitSet(new ulong[]{0x200000UL,0x4000000000000UL});
		public static readonly BitSet _COMMA_in_formalParameterList583 = new BitSet(new ulong[]{0x8000000000000000UL,0x4000000000000UL});
		public static readonly BitSet _SkipSpace_in_formalParameterList585 = new BitSet(new ulong[]{0x8000000000000000UL,0x4000000000000UL});
		public static readonly BitSet _Identifier_in_formalParameterList588 = new BitSet(new ulong[]{0x200000UL,0x4000000000000UL,0x200UL});
		public static readonly BitSet _SkipSpace_in_formalParameterList594 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x200UL});
		public static readonly BitSet _137_in_formalParameterList597 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _153_in_functionBody631 = new BitSet(new ulong[]{0x80800200448C1000UL,0x4BC0180854C8280UL,0x7FA2130UL});
		public static readonly BitSet _SkipSpace_in_functionBody633 = new BitSet(new ulong[]{0x80800200448C1000UL,0x4BC0180854C8280UL,0x7FA2130UL});
		public static readonly BitSet _sourceElements_in_functionBody639 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x4000000UL});
		public static readonly BitSet _SkipSpace_in_functionBody641 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x4000000UL});
		public static readonly BitSet _154_in_functionBody646 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _statementBlock_in_statement682 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _variableStatement_in_statement690 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _emptyStatement_in_statement698 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _expressionStatement_in_statement706 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _ifStatement_in_statement714 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _iterationStatement_in_statement722 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _continueStatement_in_statement730 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _breakStatement_in_statement738 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _returnStatement_in_statement746 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _withStatement_in_statement754 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _labelledStatement_in_statement762 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _switchStatement_in_statement770 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _throwStatement_in_statement778 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _tryStatement_in_statement786 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _153_in_statementBlock803 = new BitSet(new ulong[]{0x80800200448C1000UL,0x4BC0180854C8280UL,0x7FA2130UL});
		public static readonly BitSet _SkipSpace_in_statementBlock805 = new BitSet(new ulong[]{0x80800200448C1000UL,0x4BC0180854C8280UL,0x7FA2130UL});
		public static readonly BitSet _statementList_in_statementBlock808 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x4000000UL});
		public static readonly BitSet _SkipSpace_in_statementBlock811 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x4000000UL});
		public static readonly BitSet _154_in_statementBlock814 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _statement_in_statementList848 = new BitSet(new ulong[]{0x80800200448C1002UL,0x4BC0180854C8280UL,0x3FA2130UL});
		public static readonly BitSet _SkipSpace_in_statementList851 = new BitSet(new ulong[]{0x80800200448C1000UL,0x4BC0180854C8280UL,0x3FA2130UL});
		public static readonly BitSet _statement_in_statementList855 = new BitSet(new ulong[]{0x80800200448C1002UL,0x4BC0180854C8280UL,0x3FA2130UL});
		public static readonly BitSet _VAR_in_variableStatement874 = new BitSet(new ulong[]{0x8000000000000000UL,0x4000000000000UL});
		public static readonly BitSet _SkipSpace_in_variableStatement877 = new BitSet(new ulong[]{0x8000000000000000UL,0x4000000000000UL});
		public static readonly BitSet _variableDeclarationList_in_variableStatement881 = new BitSet(new ulong[]{0x0UL,0x4010000000000UL});
		public static readonly BitSet _SkipSpace_in_variableStatement883 = new BitSet(new ulong[]{0x0UL,0x4010000000000UL});
		public static readonly BitSet _SEMI_in_variableStatement887 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _variableDeclaration_in_variableDeclarationList905 = new BitSet(new ulong[]{0x200002UL,0x4000000000000UL});
		public static readonly BitSet _SkipSpace_in_variableDeclarationList908 = new BitSet(new ulong[]{0x200000UL,0x4000000000000UL});
		public static readonly BitSet _COMMA_in_variableDeclarationList911 = new BitSet(new ulong[]{0x8000000000000000UL,0x4000000000000UL});
		public static readonly BitSet _SkipSpace_in_variableDeclarationList913 = new BitSet(new ulong[]{0x8000000000000000UL,0x4000000000000UL});
		public static readonly BitSet _variableDeclaration_in_variableDeclarationList916 = new BitSet(new ulong[]{0x200002UL,0x4000000000000UL});
		public static readonly BitSet _variableDeclarationNoIn_in_variableDeclarationListNoIn940 = new BitSet(new ulong[]{0x200002UL,0x4000000000000UL});
		public static readonly BitSet _SkipSpace_in_variableDeclarationListNoIn943 = new BitSet(new ulong[]{0x200000UL,0x4000000000000UL});
		public static readonly BitSet _COMMA_in_variableDeclarationListNoIn946 = new BitSet(new ulong[]{0x8000000000000000UL,0x4000000000000UL});
		public static readonly BitSet _SkipSpace_in_variableDeclarationListNoIn948 = new BitSet(new ulong[]{0x8000000000000000UL,0x4000000000000UL});
		public static readonly BitSet _variableDeclarationNoIn_in_variableDeclarationListNoIn951 = new BitSet(new ulong[]{0x200002UL,0x4000000000000UL});
		public static readonly BitSet _Identifier_in_variableDeclaration975 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _Identifier_in_variableDeclaration985 = new BitSet(new ulong[]{0x100UL,0x4000000000000UL});
		public static readonly BitSet _SkipSpace_in_variableDeclaration987 = new BitSet(new ulong[]{0x100UL,0x4000000000000UL});
		public static readonly BitSet _assignmentOnlyOperator_in_variableDeclaration992 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _SkipSpace_in_variableDeclaration994 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _assignmentExpression_in_variableDeclaration999 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _Identifier_in_variableDeclarationNoIn1039 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _Identifier_in_variableDeclarationNoIn1049 = new BitSet(new ulong[]{0x100UL,0x4000000000000UL});
		public static readonly BitSet _SkipSpace_in_variableDeclarationNoIn1051 = new BitSet(new ulong[]{0x100UL,0x4000000000000UL});
		public static readonly BitSet _assignmentOnlyOperator_in_variableDeclarationNoIn1056 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _SkipSpace_in_variableDeclarationNoIn1058 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _assignmentExpressionNoIn_in_variableDeclarationNoIn1063 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _ASN_in_assignmentOnlyOperator1103 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _SEMI_in_emptyStatement1120 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _expression_in_expressionStatement1153 = new BitSet(new ulong[]{0x0UL,0x4010000000000UL});
		public static readonly BitSet _SkipSpace_in_expressionStatement1155 = new BitSet(new ulong[]{0x0UL,0x4010000000000UL});
		public static readonly BitSet _SEMI_in_expressionStatement1158 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _149_in_ifStatement1183 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x100UL});
		public static readonly BitSet _SkipSpace_in_ifStatement1185 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x100UL});
		public static readonly BitSet _136_in_ifStatement1188 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _SkipSpace_in_ifStatement1190 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _expression_in_ifStatement1195 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x200UL});
		public static readonly BitSet _SkipSpace_in_ifStatement1197 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x200UL});
		public static readonly BitSet _137_in_ifStatement1200 = new BitSet(new ulong[]{0x80800200448C1000UL,0x4BC0180854C8280UL,0x3FA2130UL});
		public static readonly BitSet _SkipSpace_in_ifStatement1202 = new BitSet(new ulong[]{0x80800200448C1000UL,0x4BC0180854C8280UL,0x3FA2130UL});
		public static readonly BitSet _statement_in_ifStatement1207 = new BitSet(new ulong[]{0x2UL,0x4000000000000UL,0x40000UL});
		public static readonly BitSet _SkipSpace_in_ifStatement1210 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x40000UL});
		public static readonly BitSet _146_in_ifStatement1213 = new BitSet(new ulong[]{0x80800200448C1000UL,0x4BC0180854C8280UL,0x3FA2130UL});
		public static readonly BitSet _SkipSpace_in_ifStatement1215 = new BitSet(new ulong[]{0x80800200448C1000UL,0x4BC0180854C8280UL,0x3FA2130UL});
		public static readonly BitSet _statement_in_ifStatement1220 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _doWhileStatement_in_iterationStatement1263 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _whileStatement_in_iterationStatement1271 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _forStatement_in_iterationStatement1279 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _forInStatement_in_iterationStatement1287 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _145_in_doWhileStatement1304 = new BitSet(new ulong[]{0x80800200448C1000UL,0x4BC0180854C8280UL,0x3FA2130UL});
		public static readonly BitSet _SkipSpace_in_doWhileStatement1306 = new BitSet(new ulong[]{0x80800200448C1000UL,0x4BC0180854C8280UL,0x3FA2130UL});
		public static readonly BitSet _statement_in_doWhileStatement1311 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x800000UL});
		public static readonly BitSet _SkipSpace_in_doWhileStatement1313 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x800000UL});
		public static readonly BitSet _151_in_doWhileStatement1316 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x100UL});
		public static readonly BitSet _SkipSpace_in_doWhileStatement1318 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x100UL});
		public static readonly BitSet _136_in_doWhileStatement1321 = new BitSet(new ulong[]{0x8080020044081000UL,0x4180080054C8280UL,0x2102120UL});
		public static readonly BitSet _expression_in_doWhileStatement1325 = new BitSet(new ulong[]{0x0UL,0x0UL,0x200UL});
		public static readonly BitSet _137_in_doWhileStatement1327 = new BitSet(new ulong[]{0x0UL,0x4010000000000UL});
		public static readonly BitSet _SkipSpace_in_doWhileStatement1329 = new BitSet(new ulong[]{0x0UL,0x4010000000000UL});
		public static readonly BitSet _SEMI_in_doWhileStatement1332 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _151_in_whileStatement1369 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x100UL});
		public static readonly BitSet _SkipSpace_in_whileStatement1371 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x100UL});
		public static readonly BitSet _136_in_whileStatement1374 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _SkipSpace_in_whileStatement1376 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _expression_in_whileStatement1381 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x200UL});
		public static readonly BitSet _SkipSpace_in_whileStatement1383 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x200UL});
		public static readonly BitSet _137_in_whileStatement1386 = new BitSet(new ulong[]{0x80800200448C1000UL,0x4BC0180854C8280UL,0x3FA2130UL});
		public static readonly BitSet _SkipSpace_in_whileStatement1388 = new BitSet(new ulong[]{0x80800200448C1000UL,0x4BC0180854C8280UL,0x3FA2130UL});
		public static readonly BitSet _statement_in_whileStatement1393 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _147_in_forStatement1430 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x100UL});
		public static readonly BitSet _SkipSpace_in_forStatement1432 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x100UL});
		public static readonly BitSet _136_in_forStatement1435 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0180054C8280UL,0x2102130UL});
		public static readonly BitSet _SkipSpace_in_forStatement1437 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0180054C8280UL,0x2102130UL});
		public static readonly BitSet _forStatementInitialiserPart_in_forStatement1443 = new BitSet(new ulong[]{0x0UL,0x4010000000000UL});
		public static readonly BitSet _SkipSpace_in_forStatement1447 = new BitSet(new ulong[]{0x0UL,0x4010000000000UL});
		public static readonly BitSet _SEMI_in_forStatement1452 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0180054C8280UL,0x2102120UL});
		public static readonly BitSet _SkipSpace_in_forStatement1454 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0180054C8280UL,0x2102120UL});
		public static readonly BitSet _expression_in_forStatement1460 = new BitSet(new ulong[]{0x0UL,0x4010000000000UL});
		public static readonly BitSet _SkipSpace_in_forStatement1464 = new BitSet(new ulong[]{0x0UL,0x4010000000000UL});
		public static readonly BitSet _SEMI_in_forStatement1469 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102320UL});
		public static readonly BitSet _SkipSpace_in_forStatement1471 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102320UL});
		public static readonly BitSet _expression_in_forStatement1477 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x200UL});
		public static readonly BitSet _SkipSpace_in_forStatement1481 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x200UL});
		public static readonly BitSet _137_in_forStatement1484 = new BitSet(new ulong[]{0x80800200448C1000UL,0x4BC0180854C8280UL,0x3FA2130UL});
		public static readonly BitSet _SkipSpace_in_forStatement1486 = new BitSet(new ulong[]{0x80800200448C1000UL,0x4BC0180854C8280UL,0x3FA2130UL});
		public static readonly BitSet _statement_in_forStatement1491 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _expressionNoIn_in_forStatementInitialiserPart1544 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _VAR_in_forStatementInitialiserPart1552 = new BitSet(new ulong[]{0x8000000000000000UL,0x4000000000000UL});
		public static readonly BitSet _SkipSpace_in_forStatementInitialiserPart1555 = new BitSet(new ulong[]{0x8000000000000000UL,0x4000000000000UL});
		public static readonly BitSet _variableDeclarationListNoIn_in_forStatementInitialiserPart1559 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _147_in_forInStatement1576 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x100UL});
		public static readonly BitSet _SkipSpace_in_forInStatement1578 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x100UL});
		public static readonly BitSet _136_in_forInStatement1581 = new BitSet(new ulong[]{0x8080020000080000UL,0x1C008000488000UL,0x2102110UL});
		public static readonly BitSet _SkipSpace_in_forInStatement1583 = new BitSet(new ulong[]{0x8080020000080000UL,0x1C008000488000UL,0x2102110UL});
		public static readonly BitSet _forInStatementInitialiserPart_in_forInStatement1586 = new BitSet(new ulong[]{0x100000000000000UL,0x4000000000000UL});
		public static readonly BitSet _SkipSpace_in_forInStatement1588 = new BitSet(new ulong[]{0x100000000000000UL,0x4000000000000UL});
		public static readonly BitSet _IN_in_forInStatement1591 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _SkipSpace_in_forInStatement1593 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _expression_in_forInStatement1596 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x200UL});
		public static readonly BitSet _SkipSpace_in_forInStatement1598 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x200UL});
		public static readonly BitSet _137_in_forInStatement1601 = new BitSet(new ulong[]{0x80800200448C1000UL,0x4BC0180854C8280UL,0x3FA2130UL});
		public static readonly BitSet _SkipSpace_in_forInStatement1603 = new BitSet(new ulong[]{0x80800200448C1000UL,0x4BC0180854C8280UL,0x3FA2130UL});
		public static readonly BitSet _statement_in_forInStatement1606 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _leftHandSideExpression_in_forInStatementInitialiserPart1643 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _VAR_in_forInStatementInitialiserPart1651 = new BitSet(new ulong[]{0x8000000000000000UL,0x4000000000000UL});
		public static readonly BitSet _SkipSpace_in_forInStatementInitialiserPart1653 = new BitSet(new ulong[]{0x8000000000000000UL,0x4000000000000UL});
		public static readonly BitSet _variableDeclarationNoIn_in_forInStatementInitialiserPart1657 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _CONTINUE_in_continueStatement1674 = new BitSet(new ulong[]{0x8000000000000000UL,0x4010000000000UL});
		public static readonly BitSet _Identifier_in_continueStatement1677 = new BitSet(new ulong[]{0x0UL,0x4010000000000UL});
		public static readonly BitSet _SkipSpace_in_continueStatement1680 = new BitSet(new ulong[]{0x0UL,0x4010000000000UL});
		public static readonly BitSet _SEMI_in_continueStatement1684 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _BREAK_in_breakStatement1702 = new BitSet(new ulong[]{0x8000000000000000UL,0x4010000000000UL});
		public static readonly BitSet _Identifier_in_breakStatement1705 = new BitSet(new ulong[]{0x0UL,0x4010000000000UL});
		public static readonly BitSet _SkipSpace_in_breakStatement1708 = new BitSet(new ulong[]{0x0UL,0x4010000000000UL});
		public static readonly BitSet _SEMI_in_breakStatement1712 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _RETURN_in_returnStatement1730 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _SkipSpace_in_returnStatement1732 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _expression_in_returnStatement1737 = new BitSet(new ulong[]{0x0UL,0x4010000000000UL});
		public static readonly BitSet _SkipSpace_in_returnStatement1739 = new BitSet(new ulong[]{0x0UL,0x4010000000000UL});
		public static readonly BitSet _SEMI_in_returnStatement1742 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _RETURN_in_returnStatement1767 = new BitSet(new ulong[]{0x0UL,0x4010000000000UL});
		public static readonly BitSet _SkipSpace_in_returnStatement1769 = new BitSet(new ulong[]{0x0UL,0x4010000000000UL});
		public static readonly BitSet _SEMI_in_returnStatement1772 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _152_in_withStatement1803 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x100UL});
		public static readonly BitSet _SkipSpace_in_withStatement1805 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x100UL});
		public static readonly BitSet _136_in_withStatement1809 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _SkipSpace_in_withStatement1811 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _expression_in_withStatement1815 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x200UL});
		public static readonly BitSet _SkipSpace_in_withStatement1817 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x200UL});
		public static readonly BitSet _137_in_withStatement1821 = new BitSet(new ulong[]{0x80800200448C1000UL,0x4BC0180854C8280UL,0x3FA2130UL});
		public static readonly BitSet _SkipSpace_in_withStatement1823 = new BitSet(new ulong[]{0x80800200448C1000UL,0x4BC0180854C8280UL,0x3FA2130UL});
		public static readonly BitSet _statement_in_withStatement1827 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _Identifier_in_labelledStatement1844 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x800UL});
		public static readonly BitSet _SkipSpace_in_labelledStatement1846 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x800UL});
		public static readonly BitSet _139_in_labelledStatement1850 = new BitSet(new ulong[]{0x80800200448C1000UL,0x4BC0180854C8280UL,0x3FA2130UL});
		public static readonly BitSet _SkipSpace_in_labelledStatement1852 = new BitSet(new ulong[]{0x80800200448C1000UL,0x4BC0180854C8280UL,0x3FA2130UL});
		public static readonly BitSet _statement_in_labelledStatement1856 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _150_in_switchStatement1873 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x100UL});
		public static readonly BitSet _SkipSpace_in_switchStatement1875 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x100UL});
		public static readonly BitSet _136_in_switchStatement1879 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _SkipSpace_in_switchStatement1881 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _expression_in_switchStatement1885 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x200UL});
		public static readonly BitSet _SkipSpace_in_switchStatement1887 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x200UL});
		public static readonly BitSet _137_in_switchStatement1891 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x2000000UL});
		public static readonly BitSet _SkipSpace_in_switchStatement1893 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x2000000UL});
		public static readonly BitSet _caseBlock_in_switchStatement1897 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _153_in_caseBlock1914 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x4018000UL});
		public static readonly BitSet _SkipSpace_in_caseBlock1917 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x8000UL});
		public static readonly BitSet _caseClause_in_caseBlock1921 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x4018000UL});
		public static readonly BitSet _SkipSpace_in_caseBlock1926 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x10000UL});
		public static readonly BitSet _defaultClause_in_caseBlock1930 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x4008000UL});
		public static readonly BitSet _SkipSpace_in_caseBlock1933 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x8000UL});
		public static readonly BitSet _caseClause_in_caseBlock1937 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x4008000UL});
		public static readonly BitSet _SkipSpace_in_caseBlock1943 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x4000000UL});
		public static readonly BitSet _154_in_caseBlock1947 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _143_in_caseClause1964 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _SkipSpace_in_caseClause1966 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _expression_in_caseClause1970 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x800UL});
		public static readonly BitSet _SkipSpace_in_caseClause1972 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x800UL});
		public static readonly BitSet _139_in_caseClause1976 = new BitSet(new ulong[]{0x80800200448C1002UL,0x4BC0180854C8280UL,0x3FA2130UL});
		public static readonly BitSet _SkipSpace_in_caseClause1978 = new BitSet(new ulong[]{0x80800200448C1002UL,0x4BC0180854C8280UL,0x3FA2130UL});
		public static readonly BitSet _statementList_in_caseClause1982 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _144_in_defaultClause2000 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x800UL});
		public static readonly BitSet _SkipSpace_in_defaultClause2002 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x800UL});
		public static readonly BitSet _139_in_defaultClause2006 = new BitSet(new ulong[]{0x80800200448C1002UL,0x4BC0180854C8280UL,0x3FA2130UL});
		public static readonly BitSet _SkipSpace_in_defaultClause2008 = new BitSet(new ulong[]{0x80800200448C1002UL,0x4BC0180854C8280UL,0x3FA2130UL});
		public static readonly BitSet _statementList_in_defaultClause2012 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _THROW_in_throwStatement2030 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _SkipSpace_in_throwStatement2032 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _expression_in_throwStatement2035 = new BitSet(new ulong[]{0x0UL,0x4010000000000UL});
		public static readonly BitSet _SkipSpace_in_throwStatement2037 = new BitSet(new ulong[]{0x0UL,0x4010000000000UL});
		public static readonly BitSet _SEMI_in_throwStatement2040 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _TRY_in_tryStatement2073 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x2000000UL});
		public static readonly BitSet _SkipSpace_in_tryStatement2075 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x2000000UL});
		public static readonly BitSet _statementBlock_in_tryStatement2080 = new BitSet(new ulong[]{0x40000100000UL,0x4000000000000UL});
		public static readonly BitSet _SkipSpace_in_tryStatement2082 = new BitSet(new ulong[]{0x40000100000UL,0x4000000000000UL});
		public static readonly BitSet _finallyClause_in_tryStatement2088 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _catchClause_in_tryStatement2094 = new BitSet(new ulong[]{0x40000000002UL,0x4000000000000UL});
		public static readonly BitSet _SkipSpace_in_tryStatement2097 = new BitSet(new ulong[]{0x40000000000UL,0x4000000000000UL});
		public static readonly BitSet _finallyClause_in_tryStatement2102 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _CATCH_in_catchClause2147 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x100UL});
		public static readonly BitSet _SkipSpace_in_catchClause2149 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x100UL});
		public static readonly BitSet _136_in_catchClause2152 = new BitSet(new ulong[]{0x8000000000000000UL,0x4000000000000UL});
		public static readonly BitSet _SkipSpace_in_catchClause2154 = new BitSet(new ulong[]{0x8000000000000000UL,0x4000000000000UL});
		public static readonly BitSet _Identifier_in_catchClause2159 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x200UL});
		public static readonly BitSet _SkipSpace_in_catchClause2161 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x200UL});
		public static readonly BitSet _137_in_catchClause2164 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x2000000UL});
		public static readonly BitSet _SkipSpace_in_catchClause2166 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x2000000UL});
		public static readonly BitSet _statementBlock_in_catchClause2171 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _FINALLY_in_finallyClause2208 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x2000000UL});
		public static readonly BitSet _SkipSpace_in_finallyClause2210 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x2000000UL});
		public static readonly BitSet _statementBlock_in_finallyClause2215 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _assignmentExpression_in_expression2250 = new BitSet(new ulong[]{0x200002UL,0x4000000000000UL});
		public static readonly BitSet _SkipSpace_in_expression2253 = new BitSet(new ulong[]{0x200000UL,0x4000000000000UL});
		public static readonly BitSet _COMMA_in_expression2256 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _SkipSpace_in_expression2258 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _assignmentExpression_in_expression2261 = new BitSet(new ulong[]{0x200002UL,0x4000000000000UL});
		public static readonly BitSet _assignmentExpressionNoIn_in_expressionNoIn2293 = new BitSet(new ulong[]{0x200002UL,0x4000000000000UL});
		public static readonly BitSet _SkipSpace_in_expressionNoIn2296 = new BitSet(new ulong[]{0x200000UL,0x4000000000000UL});
		public static readonly BitSet _COMMA_in_expressionNoIn2299 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _SkipSpace_in_expressionNoIn2301 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _assignmentExpressionNoIn_in_expressionNoIn2304 = new BitSet(new ulong[]{0x200002UL,0x4000000000000UL});
		public static readonly BitSet _conditionalExpression_in_assignmentExpression2336 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _leftHandSideExpression_in_assignmentExpression2346 = new BitSet(new ulong[]{0x10014900UL,0x4004140002002900UL});
		public static readonly BitSet _SkipSpace_in_assignmentExpression2348 = new BitSet(new ulong[]{0x10014900UL,0x4004140002002900UL});
		public static readonly BitSet _assignmentOperator_in_assignmentExpression2353 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _SkipSpace_in_assignmentExpression2355 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _assignmentExpression_in_assignmentExpression2360 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _conditionalExpressionNoIn_in_assignmentExpressionNoIn2400 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _leftHandSideExpression_in_assignmentExpressionNoIn2410 = new BitSet(new ulong[]{0x10014900UL,0x4004140002002900UL});
		public static readonly BitSet _SkipSpace_in_assignmentExpressionNoIn2412 = new BitSet(new ulong[]{0x10014900UL,0x4004140002002900UL});
		public static readonly BitSet _assignmentOperator_in_assignmentExpressionNoIn2417 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _SkipSpace_in_assignmentExpressionNoIn2419 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _assignmentExpressionNoIn_in_assignmentExpressionNoIn2424 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _set_in_assignmentOperator2462 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _callExpression_in_leftHandSideExpression2569 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _newExpression_in_leftHandSideExpression2577 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _memberExpression_in_newExpression2594 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _NEW_in_newExpression2602 = new BitSet(new ulong[]{0x8080020000080000UL,0x1C008000488000UL,0x2102100UL});
		public static readonly BitSet _SkipSpace_in_newExpression2604 = new BitSet(new ulong[]{0x8080020000080000UL,0x1C008000488000UL,0x2102100UL});
		public static readonly BitSet _newExpression_in_newExpression2608 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _memberExpressionLHS_in_memberExpression2628 = new BitSet(new ulong[]{0x2UL,0x4000000000000UL,0x2400UL});
		public static readonly BitSet _SkipSpace_in_memberExpression2645 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x2400UL});
		public static readonly BitSet _memberExpressionSuffix_in_memberExpression2650 = new BitSet(new ulong[]{0x2UL,0x4000000000000UL,0x2400UL});
		public static readonly BitSet _primaryExpression_in_memberExpressionLHS2682 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _functionExpression_in_memberExpressionLHS2690 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _newObjectExpression_in_memberExpressionLHS2698 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _NEW_in_newObjectExpression2715 = new BitSet(new ulong[]{0x8080020000080000UL,0x1C008000488000UL,0x2102100UL});
		public static readonly BitSet _SkipSpace_in_newObjectExpression2717 = new BitSet(new ulong[]{0x8080020000080000UL,0x1C008000488000UL,0x2102100UL});
		public static readonly BitSet _memberExpression_in_newObjectExpression2722 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x100UL});
		public static readonly BitSet _SkipSpace_in_newObjectExpression2724 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x100UL});
		public static readonly BitSet _arguments_in_newObjectExpression2729 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _indexSuffix_in_memberExpressionSuffix2766 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _propertyReferenceSuffix_in_memberExpressionSuffix2774 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _methodCallExpression_in_callExpression2794 = new BitSet(new ulong[]{0x2UL,0x4000000000000UL,0x2500UL});
		public static readonly BitSet _SkipSpace_in_callExpression2811 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x2500UL});
		public static readonly BitSet _callExpressionSuffix_in_callExpression2816 = new BitSet(new ulong[]{0x2UL,0x4000000000000UL,0x2500UL});
		public static readonly BitSet _memberExpression_in_methodCallExpression2852 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x100UL});
		public static readonly BitSet _SkipSpace_in_methodCallExpression2854 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x100UL});
		public static readonly BitSet _arguments_in_methodCallExpression2859 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _arguments_in_callExpressionSuffix2896 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _indexSuffix_in_callExpressionSuffix2904 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _propertyReferenceSuffix_in_callExpressionSuffix2912 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _136_in_arguments2929 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102320UL});
		public static readonly BitSet _SkipSpace_in_arguments2932 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _assignmentExpression_in_arguments2935 = new BitSet(new ulong[]{0x200000UL,0x4000000000000UL,0x200UL});
		public static readonly BitSet _SkipSpace_in_arguments2938 = new BitSet(new ulong[]{0x200000UL,0x4000000000000UL});
		public static readonly BitSet _COMMA_in_arguments2941 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _SkipSpace_in_arguments2943 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _assignmentExpression_in_arguments2946 = new BitSet(new ulong[]{0x200000UL,0x4000000000000UL,0x200UL});
		public static readonly BitSet _SkipSpace_in_arguments2952 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x200UL});
		public static readonly BitSet _137_in_arguments2955 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _141_in_indexSuffix2989 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _SkipSpace_in_indexSuffix2991 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _expression_in_indexSuffix2996 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x4000UL});
		public static readonly BitSet _SkipSpace_in_indexSuffix2998 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x4000UL});
		public static readonly BitSet _142_in_indexSuffix3001 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _138_in_propertyReferenceSuffix3039 = new BitSet(new ulong[]{0x8000000000000000UL,0x4000000000000UL});
		public static readonly BitSet _SkipSpace_in_propertyReferenceSuffix3041 = new BitSet(new ulong[]{0x8000000000000000UL,0x4000000000000UL});
		public static readonly BitSet _Identifier_in_propertyReferenceSuffix3046 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _138_in_propertyReferenceSuffix3071 = new BitSet(new ulong[]{0x80000000000000UL,0x4000000000000UL});
		public static readonly BitSet _SkipSpace_in_propertyReferenceSuffix3073 = new BitSet(new ulong[]{0x80000000000000UL,0x4000000000000UL});
		public static readonly BitSet _importedNotation_in_propertyReferenceSuffix3078 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _logicalORExpression_in_conditionalExpression3114 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x1000UL});
		public static readonly BitSet _SkipSpace_in_conditionalExpression3116 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x1000UL});
		public static readonly BitSet _140_in_conditionalExpression3119 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _SkipSpace_in_conditionalExpression3121 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _assignmentExpression_in_conditionalExpression3126 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x800UL});
		public static readonly BitSet _SkipSpace_in_conditionalExpression3128 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x800UL});
		public static readonly BitSet _139_in_conditionalExpression3131 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _SkipSpace_in_conditionalExpression3133 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _assignmentExpression_in_conditionalExpression3138 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _logicalORExpression_in_conditionalExpression3169 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _logicalORExpressionNoIn_in_conditionalExpressionNoIn3188 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x1000UL});
		public static readonly BitSet _SkipSpace_in_conditionalExpressionNoIn3190 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x1000UL});
		public static readonly BitSet _140_in_conditionalExpressionNoIn3193 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _SkipSpace_in_conditionalExpressionNoIn3195 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _assignmentExpressionNoIn_in_conditionalExpressionNoIn3200 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x800UL});
		public static readonly BitSet _SkipSpace_in_conditionalExpressionNoIn3202 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x800UL});
		public static readonly BitSet _139_in_conditionalExpressionNoIn3205 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _SkipSpace_in_conditionalExpressionNoIn3207 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _assignmentExpressionNoIn_in_conditionalExpressionNoIn3212 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _logicalORExpressionNoIn_in_conditionalExpressionNoIn3243 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _logicalANDExpression_in_logicalORExpression3263 = new BitSet(new ulong[]{0x2UL,0x4000000800000UL});
		public static readonly BitSet _SkipSpace_in_logicalORExpression3280 = new BitSet(new ulong[]{0x0UL,0x4000000800000UL});
		public static readonly BitSet _OR_in_logicalORExpression3285 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _SkipSpace_in_logicalORExpression3287 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _logicalANDExpression_in_logicalORExpression3292 = new BitSet(new ulong[]{0x2UL,0x4000000800000UL});
		public static readonly BitSet _logicalANDExpressionNoIn_in_logicalORExpressionNoIn3330 = new BitSet(new ulong[]{0x2UL,0x4000000800000UL});
		public static readonly BitSet _SkipSpace_in_logicalORExpressionNoIn3347 = new BitSet(new ulong[]{0x0UL,0x4000000800000UL});
		public static readonly BitSet _OR_in_logicalORExpressionNoIn3352 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _SkipSpace_in_logicalORExpressionNoIn3354 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _logicalANDExpressionNoIn_in_logicalORExpressionNoIn3359 = new BitSet(new ulong[]{0x2UL,0x4000000800000UL});
		public static readonly BitSet _bitwiseORExpression_in_logicalANDExpression3397 = new BitSet(new ulong[]{0x22UL,0x4000000000000UL});
		public static readonly BitSet _SkipSpace_in_logicalANDExpression3414 = new BitSet(new ulong[]{0x20UL,0x4000000000000UL});
		public static readonly BitSet _AND_in_logicalANDExpression3419 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _SkipSpace_in_logicalANDExpression3421 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _bitwiseORExpression_in_logicalANDExpression3426 = new BitSet(new ulong[]{0x22UL,0x4000000000000UL});
		public static readonly BitSet _bitwiseORExpressionNoIn_in_logicalANDExpressionNoIn3464 = new BitSet(new ulong[]{0x22UL,0x4000000000000UL});
		public static readonly BitSet _SkipSpace_in_logicalANDExpressionNoIn3481 = new BitSet(new ulong[]{0x20UL,0x4000000000000UL});
		public static readonly BitSet _AND_in_logicalANDExpressionNoIn3486 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _SkipSpace_in_logicalANDExpressionNoIn3488 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _bitwiseORExpressionNoIn_in_logicalANDExpressionNoIn3493 = new BitSet(new ulong[]{0x22UL,0x4000000000000UL});
		public static readonly BitSet _bitwiseXORExpression_in_bitwiseORExpression3531 = new BitSet(new ulong[]{0x2002UL,0x4000000000000UL});
		public static readonly BitSet _SkipSpace_in_bitwiseORExpression3548 = new BitSet(new ulong[]{0x2000UL,0x4000000000000UL});
		public static readonly BitSet _BIT_OR_in_bitwiseORExpression3553 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _SkipSpace_in_bitwiseORExpression3555 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _bitwiseXORExpression_in_bitwiseORExpression3560 = new BitSet(new ulong[]{0x2002UL,0x4000000000000UL});
		public static readonly BitSet _bitwiseXORExpressionNoIn_in_bitwiseORExpressionNoIn3598 = new BitSet(new ulong[]{0x2002UL,0x4000000000000UL});
		public static readonly BitSet _SkipSpace_in_bitwiseORExpressionNoIn3615 = new BitSet(new ulong[]{0x2000UL,0x4000000000000UL});
		public static readonly BitSet _BIT_OR_in_bitwiseORExpressionNoIn3620 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _SkipSpace_in_bitwiseORExpressionNoIn3622 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _bitwiseXORExpressionNoIn_in_bitwiseORExpressionNoIn3627 = new BitSet(new ulong[]{0x2002UL,0x4000000000000UL});
		public static readonly BitSet _bitwiseANDExpression_in_bitwiseXORExpression3665 = new BitSet(new ulong[]{0x8002UL,0x4000000000000UL});
		public static readonly BitSet _SkipSpace_in_bitwiseXORExpression3682 = new BitSet(new ulong[]{0x8000UL,0x4000000000000UL});
		public static readonly BitSet _BIT_XOR_in_bitwiseXORExpression3687 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _SkipSpace_in_bitwiseXORExpression3689 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _bitwiseANDExpression_in_bitwiseXORExpression3694 = new BitSet(new ulong[]{0x8002UL,0x4000000000000UL});
		public static readonly BitSet _bitwiseANDExpressionNoIn_in_bitwiseXORExpressionNoIn3732 = new BitSet(new ulong[]{0x8002UL,0x4000000000000UL});
		public static readonly BitSet _SkipSpace_in_bitwiseXORExpressionNoIn3749 = new BitSet(new ulong[]{0x8000UL,0x4000000000000UL});
		public static readonly BitSet _BIT_XOR_in_bitwiseXORExpressionNoIn3754 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _SkipSpace_in_bitwiseXORExpressionNoIn3756 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _bitwiseANDExpressionNoIn_in_bitwiseXORExpressionNoIn3761 = new BitSet(new ulong[]{0x8002UL,0x4000000000000UL});
		public static readonly BitSet _equalityExpression_in_bitwiseANDExpression3799 = new BitSet(new ulong[]{0x402UL,0x4000000000000UL});
		public static readonly BitSet _SkipSpace_in_bitwiseANDExpression3816 = new BitSet(new ulong[]{0x400UL,0x4000000000000UL});
		public static readonly BitSet _BIT_AND_in_bitwiseANDExpression3821 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _SkipSpace_in_bitwiseANDExpression3823 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _equalityExpression_in_bitwiseANDExpression3828 = new BitSet(new ulong[]{0x402UL,0x4000000000000UL});
		public static readonly BitSet _equalityExpressionNoIn_in_bitwiseANDExpressionNoIn3866 = new BitSet(new ulong[]{0x402UL,0x4000000000000UL});
		public static readonly BitSet _SkipSpace_in_bitwiseANDExpressionNoIn3883 = new BitSet(new ulong[]{0x400UL,0x4000000000000UL});
		public static readonly BitSet _BIT_AND_in_bitwiseANDExpressionNoIn3888 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _SkipSpace_in_bitwiseANDExpressionNoIn3890 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _equalityExpressionNoIn_in_bitwiseANDExpressionNoIn3895 = new BitSet(new ulong[]{0x402UL,0x4000000000000UL});
		public static readonly BitSet _relationalExpression_in_equalityExpression3933 = new BitSet(new ulong[]{0x1000000002UL,0x4000240004000UL});
		public static readonly BitSet _SkipSpace_in_equalityExpression3950 = new BitSet(new ulong[]{0x1000000000UL,0x4000240004000UL});
		public static readonly BitSet _equalityOperator_in_equalityExpression3955 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _SkipSpace_in_equalityExpression3957 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _relationalExpression_in_equalityExpression3962 = new BitSet(new ulong[]{0x1000000002UL,0x4000240004000UL});
		public static readonly BitSet _relationalExpressionNoIn_in_equalityExpressionNoIn4000 = new BitSet(new ulong[]{0x1000000002UL,0x4000240004000UL});
		public static readonly BitSet _SkipSpace_in_equalityExpressionNoIn4017 = new BitSet(new ulong[]{0x1000000000UL,0x4000240004000UL});
		public static readonly BitSet _equalityOperator_in_equalityExpressionNoIn4022 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _SkipSpace_in_equalityExpressionNoIn4024 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _relationalExpressionNoIn_in_equalityExpressionNoIn4029 = new BitSet(new ulong[]{0x1000000002UL,0x4000240004000UL});
		public static readonly BitSet _set_in_equalityOperator4062 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _shiftExpression_in_relationalExpression4096 = new BitSet(new ulong[]{0x4101800000000002UL,0x400000000000CUL});
		public static readonly BitSet _SkipSpace_in_relationalExpression4113 = new BitSet(new ulong[]{0x4101800000000000UL,0x400000000000CUL});
		public static readonly BitSet _relationalOperator_in_relationalExpression4118 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _SkipSpace_in_relationalExpression4120 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _shiftExpression_in_relationalExpression4125 = new BitSet(new ulong[]{0x4101800000000002UL,0x400000000000CUL});
		public static readonly BitSet _shiftExpression_in_relationalExpressionNoIn4163 = new BitSet(new ulong[]{0x4001800000000002UL,0x400000000000CUL});
		public static readonly BitSet _SkipSpace_in_relationalExpressionNoIn4180 = new BitSet(new ulong[]{0x4001800000000000UL,0x400000000000CUL});
		public static readonly BitSet _relationalOperatorNoIn_in_relationalExpressionNoIn4185 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _SkipSpace_in_relationalExpressionNoIn4187 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _shiftExpression_in_relationalExpressionNoIn4192 = new BitSet(new ulong[]{0x4001800000000002UL,0x400000000000CUL});
		public static readonly BitSet _set_in_relationalOperator4225 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _set_in_relationalOperatorNoIn4262 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _additiveExpression_in_shiftExpression4300 = new BitSet(new ulong[]{0x2UL,0x20040A0000000000UL});
		public static readonly BitSet _SkipSpace_in_shiftExpression4317 = new BitSet(new ulong[]{0x0UL,0x20040A0000000000UL});
		public static readonly BitSet _shiftOperator_in_shiftExpression4322 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _SkipSpace_in_shiftExpression4324 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _additiveExpression_in_shiftExpression4329 = new BitSet(new ulong[]{0x2UL,0x20040A0000000000UL});
		public static readonly BitSet _set_in_shiftOperator4362 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _multiplicativeExpression_in_additiveExpression4392 = new BitSet(new ulong[]{0x2UL,0x4000001000080UL});
		public static readonly BitSet _SkipSpace_in_additiveExpression4409 = new BitSet(new ulong[]{0x0UL,0x4000001000080UL});
		public static readonly BitSet _additiveOperator_in_additiveExpression4414 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _SkipSpace_in_additiveExpression4416 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _multiplicativeExpression_in_additiveExpression4421 = new BitSet(new ulong[]{0x2UL,0x4000001000080UL});
		public static readonly BitSet _set_in_additiveOperator4454 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _unaryExpression_in_multiplicativeExpression4480 = new BitSet(new ulong[]{0x8000002UL,0x4000000001400UL});
		public static readonly BitSet _SkipSpace_in_multiplicativeExpression4497 = new BitSet(new ulong[]{0x8000000UL,0x4000000001400UL});
		public static readonly BitSet _multiplicativeOperator_in_multiplicativeExpression4502 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _SkipSpace_in_multiplicativeExpression4504 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _unaryExpression_in_multiplicativeExpression4509 = new BitSet(new ulong[]{0x8000002UL,0x4000000001400UL});
		public static readonly BitSet _set_in_multiplicativeOperator4542 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _postfixExpression_in_unaryExpression4569 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _prefixOperator_in_unaryExpression4579 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _SkipSpace_in_unaryExpression4581 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _unaryExpression_in_unaryExpression4584 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _set_in_prefixOperator4618 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _leftHandSideExpression_in_postfixExpression4673 = new BitSet(new ulong[]{0x0UL,0x4000200UL});
		public static readonly BitSet _PLUS_INC_in_postfixExpression4678 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _MINUS_INC_in_postfixExpression4684 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _leftHandSideExpression_in_postfixExpression4717 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _THIS_in_primaryExpression4734 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _Identifier_in_primaryExpression4742 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _importedNotation_in_primaryExpression4750 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _literal_in_primaryExpression4758 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _arrayLiteral_in_primaryExpression4766 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _objectLiteral_in_primaryExpression4774 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _136_in_primaryExpression4782 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _SkipSpace_in_primaryExpression4784 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _expression_in_primaryExpression4787 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x200UL});
		public static readonly BitSet _SkipSpace_in_primaryExpression4789 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x200UL});
		public static readonly BitSet _137_in_primaryExpression4792 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _141_in_arrayLiteral4822 = new BitSet(new ulong[]{0x8080020044281000UL,0x41C0080054C8280UL,0x2106120UL});
		public static readonly BitSet _SkipSpace_in_arrayLiteral4824 = new BitSet(new ulong[]{0x8080020044281000UL,0x41C0080054C8280UL,0x2106120UL});
		public static readonly BitSet _assignmentExpression_in_arrayLiteral4827 = new BitSet(new ulong[]{0x200000UL,0x4000000000000UL,0x4000UL});
		public static readonly BitSet _SkipSpace_in_arrayLiteral4831 = new BitSet(new ulong[]{0x200000UL,0x4000000000000UL});
		public static readonly BitSet _COMMA_in_arrayLiteral4834 = new BitSet(new ulong[]{0x8080020044281000UL,0x41C0080054C8280UL,0x2106120UL});
		public static readonly BitSet _SkipSpace_in_arrayLiteral4837 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _assignmentExpression_in_arrayLiteral4840 = new BitSet(new ulong[]{0x200000UL,0x4000000000000UL,0x4000UL});
		public static readonly BitSet _SkipSpace_in_arrayLiteral4846 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x4000UL});
		public static readonly BitSet _142_in_arrayLiteral4849 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _153_in_objectLiteral4884 = new BitSet(new ulong[]{0x8000000000000000UL,0xC000000400000UL});
		public static readonly BitSet _SkipSpace_in_objectLiteral4886 = new BitSet(new ulong[]{0x8000000000000000UL,0xC000000400000UL});
		public static readonly BitSet _propertyNameAndValue_in_objectLiteral4889 = new BitSet(new ulong[]{0x200000UL,0x4000000000000UL,0x4000000UL});
		public static readonly BitSet _SkipSpace_in_objectLiteral4892 = new BitSet(new ulong[]{0x200000UL,0x4000000000000UL});
		public static readonly BitSet _COMMA_in_objectLiteral4895 = new BitSet(new ulong[]{0x8000000000000000UL,0xC000000400000UL});
		public static readonly BitSet _SkipSpace_in_objectLiteral4897 = new BitSet(new ulong[]{0x8000000000000000UL,0xC000000400000UL});
		public static readonly BitSet _propertyNameAndValue_in_objectLiteral4900 = new BitSet(new ulong[]{0x200000UL,0x4000000000000UL,0x4000000UL});
		public static readonly BitSet _SkipSpace_in_objectLiteral4904 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x4000000UL});
		public static readonly BitSet _154_in_objectLiteral4907 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _153_in_objectLiteral4932 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x4000000UL});
		public static readonly BitSet _SkipSpace_in_objectLiteral4934 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x4000000UL});
		public static readonly BitSet _154_in_objectLiteral4937 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _propertyNameAndValue_in_propertyInitializers4960 = new BitSet(new ulong[]{0x200000UL,0x4000000000000UL});
		public static readonly BitSet _SkipSpace_in_propertyInitializers4963 = new BitSet(new ulong[]{0x200000UL,0x4000000000000UL});
		public static readonly BitSet _COMMA_in_propertyInitializers4966 = new BitSet(new ulong[]{0x8000000000000000UL,0xC000000400000UL});
		public static readonly BitSet _propertyInitializers_in_propertyInitializers4968 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _propertyName_in_propertyNameAndValue4988 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x800UL});
		public static readonly BitSet _SkipSpace_in_propertyNameAndValue4990 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x800UL});
		public static readonly BitSet _139_in_propertyNameAndValue4993 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _SkipSpace_in_propertyNameAndValue4995 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _assignmentExpression_in_propertyNameAndValue5000 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _set_in_propertyName5027 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _set_in_literal5061 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _IMPORT_START_in_importedNotation5120 = new BitSet(new ulong[]{0x8002000000000000UL,0x0UL,0x2000UL});
		public static readonly BitSet _importedTypeName_in_importedNotation5123 = new BitSet(new ulong[]{0x0UL,0x0UL,0x4000000UL});
		public static readonly BitSet _154_in_importedNotation5125 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _IMPORT_START_in_importedNotation5134 = new BitSet(new ulong[]{0x8002000000000000UL,0x0UL,0x2000UL});
		public static readonly BitSet _importedTypeName_in_importedNotation5138 = new BitSet(new ulong[]{0x0UL,0x800000000000000UL});
		public static readonly BitSet _TYPE_SEPERATOR_in_importedNotation5140 = new BitSet(new ulong[]{0x8000000000000000UL});
		public static readonly BitSet _Identifier_in_importedNotation5144 = new BitSet(new ulong[]{0x0UL,0x0UL,0x4000000UL});
		public static readonly BitSet _154_in_importedNotation5146 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _IMPORT_START_in_importedNotation5174 = new BitSet(new ulong[]{0x8002000000000000UL,0x0UL,0x2000UL});
		public static readonly BitSet _importedTypeName_in_importedNotation5178 = new BitSet(new ulong[]{0x0UL,0x800000000000000UL});
		public static readonly BitSet _TYPE_SEPERATOR_in_importedNotation5180 = new BitSet(new ulong[]{0x8000000000000000UL});
		public static readonly BitSet _Identifier_in_importedNotation5184 = new BitSet(new ulong[]{0x0UL,0x0UL,0x100UL});
		public static readonly BitSet _importedMethodArguments_in_importedNotation5188 = new BitSet(new ulong[]{0x0UL,0x0UL,0x4000000UL});
		public static readonly BitSet _154_in_importedNotation5190 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _136_in_importedMethodArguments5230 = new BitSet(new ulong[]{0x8002000000000000UL,0x4000000000000UL,0x2200UL});
		public static readonly BitSet _SkipSpace_in_importedMethodArguments5233 = new BitSet(new ulong[]{0x8002000000000000UL,0x4000000000000UL,0x2000UL});
		public static readonly BitSet _importedTypeName_in_importedMethodArguments5236 = new BitSet(new ulong[]{0x200000UL,0x4000000000000UL,0x200UL});
		public static readonly BitSet _SkipSpace_in_importedMethodArguments5239 = new BitSet(new ulong[]{0x200000UL,0x4000000000000UL});
		public static readonly BitSet _COMMA_in_importedMethodArguments5242 = new BitSet(new ulong[]{0x8002000000000000UL,0x4000000000000UL,0x2000UL});
		public static readonly BitSet _SkipSpace_in_importedMethodArguments5244 = new BitSet(new ulong[]{0x8002000000000000UL,0x4000000000000UL,0x2000UL});
		public static readonly BitSet _importedTypeName_in_importedMethodArguments5247 = new BitSet(new ulong[]{0x200000UL,0x4000000000000UL,0x200UL});
		public static readonly BitSet _SkipSpace_in_importedMethodArguments5253 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x200UL});
		public static readonly BitSet _137_in_importedMethodArguments5256 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _141_in_importedTypeName5290 = new BitSet(new ulong[]{0x8000000000000000UL});
		public static readonly BitSet _importedTypeNamePart_in_importedTypeName5294 = new BitSet(new ulong[]{0x0UL,0x0UL,0x4000UL});
		public static readonly BitSet _142_in_importedTypeName5296 = new BitSet(new ulong[]{0x8000000000000000UL});
		public static readonly BitSet _importedTypeNamePart_in_importedTypeName5300 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _Identifier_in_importedTypeName5320 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _GenericSignature_in_importedTypeName5336 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _Identifier_in_importedAssemblyNamePart5361 = new BitSet(new ulong[]{0x2UL,0x0UL,0x400UL});
		public static readonly BitSet _138_in_importedAssemblyNamePart5364 = new BitSet(new ulong[]{0x8000000000000000UL});
		public static readonly BitSet _Identifier_in_importedAssemblyNamePart5366 = new BitSet(new ulong[]{0x2UL,0x0UL,0x400UL});
		public static readonly BitSet _Identifier_in_importedTypeNamePart5402 = new BitSet(new ulong[]{0x2UL,0x0UL,0x400UL});
		public static readonly BitSet _138_in_importedTypeNamePart5405 = new BitSet(new ulong[]{0x8000000000000000UL});
		public static readonly BitSet _Identifier_in_importedTypeNamePart5407 = new BitSet(new ulong[]{0x2UL,0x0UL,0x400UL});
		public static readonly BitSet _138_in_importedTypeNamePart5412 = new BitSet(new ulong[]{0x0UL,0x1000000000000000UL});
		public static readonly BitSet _TypeNameIdentifier_in_importedTypeNamePart5414 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _functionDeclaration_in_synpred5_JavaScript421 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _SkipSpace_in_synpred9_JavaScript510 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _statementBlock_in_synpred22_JavaScript682 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _expressionStatement_in_synpred25_JavaScript706 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _labelledStatement_in_synpred32_JavaScript762 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _SkipSpace_in_synpred35_JavaScript805 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _SkipSpace_in_synpred61_JavaScript1210 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x40000UL});
		public static readonly BitSet _146_in_synpred61_JavaScript1213 = new BitSet(new ulong[]{0x80800200448C1000UL,0x4BC0180854C8280UL,0x3FA2130UL});
		public static readonly BitSet _SkipSpace_in_synpred61_JavaScript1215 = new BitSet(new ulong[]{0x80800200448C1000UL,0x4BC0180854C8280UL,0x3FA2130UL});
		public static readonly BitSet _statement_in_synpred61_JavaScript1220 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _forStatement_in_synpred64_JavaScript1279 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _SkipSpace_in_synpred74_JavaScript1437 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _SkipSpace_in_synpred77_JavaScript1454 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _SkipSpace_in_synpred80_JavaScript1471 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _SkipSpace_in_synpred121_JavaScript1978 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _SkipSpace_in_synpred124_JavaScript2008 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _conditionalExpression_in_synpred144_JavaScript2336 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _conditionalExpressionNoIn_in_synpred147_JavaScript2400 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _callExpression_in_synpred161_JavaScript2569 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _memberExpression_in_synpred162_JavaScript2594 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _logicalORExpression_in_synpred191_JavaScript3114 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x1000UL});
		public static readonly BitSet _SkipSpace_in_synpred191_JavaScript3116 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x1000UL});
		public static readonly BitSet _140_in_synpred191_JavaScript3119 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _SkipSpace_in_synpred191_JavaScript3121 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _assignmentExpression_in_synpred191_JavaScript3126 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x800UL});
		public static readonly BitSet _SkipSpace_in_synpred191_JavaScript3128 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x800UL});
		public static readonly BitSet _139_in_synpred191_JavaScript3131 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _SkipSpace_in_synpred191_JavaScript3133 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _assignmentExpression_in_synpred191_JavaScript3138 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _logicalORExpressionNoIn_in_synpred196_JavaScript3188 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x1000UL});
		public static readonly BitSet _SkipSpace_in_synpred196_JavaScript3190 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x1000UL});
		public static readonly BitSet _140_in_synpred196_JavaScript3193 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _SkipSpace_in_synpred196_JavaScript3195 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _assignmentExpressionNoIn_in_synpred196_JavaScript3200 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x800UL});
		public static readonly BitSet _SkipSpace_in_synpred196_JavaScript3202 = new BitSet(new ulong[]{0x0UL,0x4000000000000UL,0x800UL});
		public static readonly BitSet _139_in_synpred196_JavaScript3205 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _SkipSpace_in_synpred196_JavaScript3207 = new BitSet(new ulong[]{0x8080020044081000UL,0x41C0080054C8280UL,0x2102120UL});
		public static readonly BitSet _assignmentExpressionNoIn_in_synpred196_JavaScript3212 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _leftHandSideExpression_in_synpred277_JavaScript4673 = new BitSet(new ulong[]{0x0UL,0x4000200UL});
		public static readonly BitSet _PLUS_INC_in_synpred277_JavaScript4678 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _MINUS_INC_in_synpred277_JavaScript4684 = new BitSet(new ulong[]{0x2UL});
		public static readonly BitSet _SkipSpace_in_synpred286_JavaScript4824 = new BitSet(new ulong[]{0x2UL});

	}
	#endregion Follow sets
}

} // namespace NScript.JSParser
