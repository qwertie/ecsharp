// Generated from BlesParserGrammar.les by LeMP custom tool. LeMP version: 30.4.0.0
// Note: you can give command-line arguments to the tool via 'Custom Tool Namespace':
// --no-out-header       Suppress this message
// --verbose             Allow verbose messages (shown by VS as 'warnings')
// --timeout=X           Abort processing thread after X seconds (default: 10)
// --macros=FileName.dll Load macros from FileName.dll, path relative to this file 
// Use #importMacros to use macros in a given namespace, e.g. #importMacros(Loyc.LLPG);
using System;
using System.Collections.Generic;
using Loyc;
using Loyc.Collections;
using Loyc.Syntax;
using Loyc.Syntax.Lexing;

namespace Loyc.Syntax.Les
{
	using S = CodeSymbols;
	using P = LesPrecedence;

	// 0162=Unreachable code detected; 0642=Possibly mistaken empty statement;
	// 86xx=nullability (the generated code is not annotated)
	#pragma warning disable 162, 642, 8600, 8602, 8603, 8604, 8625

	// Parser for BLES (Basic LES). There is no lexer: the parser reads characters and
	// produces Loyc trees directly. Each rule that matches a lexical element (identifier,
	// literal, operator, bracket or separator) also skips whitespace after it. BLES has
	// the same operator precedence rules as LESv3, but its only infix operators are `.`,
	// `::`, `:` and `?`.
	public partial class BlesParser
	{

		// As in LESv3, `\\` ends a single-line comment early
		public void WS()
		{
			int la0, la1;
			var start = InputPosition;
			// Line 38: greedy( [\t ] | Newline | [/] [/] greedy([^\$\n\r\\] | [\\] &!{LA($LI) == '\\'})* ([\\] [\\])? )*
			for (;;) {
				switch (LA0) {
				case '\t': case ' ':
					Skip();
					break;
				case '\n': case '\r':
					Newline();
					break;
				case '/':
					{
						la1 = LA(1);
						if (la1 == '/') {
							Skip();
							Skip();
							// Line 39: greedy([^\$\n\r\\] | [\\] &!{LA($LI) == '\\'})*
							for (;;) {
								la0 = LA0;
								if (!(la0 == -1 || la0 == '\n' || la0 == '\r' || la0 == '\\'))
									Skip();
								else if (la0 == '\\') {
									la1 = LA(1);
									if (!(la1 == -1 || la1 == '\n' || la1 == '\r' || la1 == '\\'))
										goto match2;
									else if (la1 == '\\') {
										if (!(LA(1) == '\\'))
											goto match2;
										else
											break;
									} else
										goto match2;
								} else
									break;
								continue;
							match2:
								{
									Skip();
									Check(!(LA(0) == '\\'), "Did not expect LA($LI) == '\\\\'");
								}
							}
							// Line 39: ([\\] [\\])?
							la0 = LA0;
							if (la0 == '\\') {
								Skip();
								Match('\\');
							}
						} else
							goto stop;
					}
					break;
				default:
					goto stop;
				}
			}
		stop:;
			// line 41
			if ((InputPosition != start)) {
				_whitespaceEnd = InputPosition;
			}
		}
		
		// Expression lists ------------------------------------------------------
		static readonly HashSet<int> ExprList_set0 = NewSetOfRanges('!', '(', '*', '+', '-', ':', '<', '[', '^', '|', '~', '~');

		// A sequence of expressions separated by commas OR semicolons. `separator` is set
		// to the separator that was used, if any. A trailing ';' is allowed, but not ','.
		public LNodeList ExprList(ref char separator, LNodeList list = default(LNodeList))
		{
			int la0;
			// Line 49: greedy(TopExpr greedy([,;] WS (TopExpr / {..}))*)?
			la0 = LA0;
			if (ExprList_set0.Contains(la0)) {
				list.Add(TopExpr());
				// Line 50: greedy([,;] WS (TopExpr / {..}))*
				for (;;) {
					la0 = LA0;
					if (la0 == ',' || la0 == ';') {
						var sepIndex = InputPosition;
						var sep = (char) LA0;
						Skip();
						WS();
						// line 52
						CheckSeparator(ref separator, sep, sepIndex);
						// Line 53: (TopExpr / {..})
						la0 = LA0;
						if (ExprList_set0.Contains(la0))
							list.Add(TopExpr());
						else
							// line 54
							CheckForMissingItem(sep, sepIndex);
					} else
						break;
				}
			}
			// line 58
			return list;
		}
		static readonly HashSet<int> TopExpr_set0 = NewSetOfRanges(9, 10, 13, 13, ' ', '(', '*', '+', '-', ':', '<', '[', '^', '|', '~', '~');
		static readonly HashSet<int> TopExpr_set1 = NewSetOfRanges('#', '#', '\'', '\'', '0', '9', 'A', 'Z', '_', '_', 'a', 'z');
		static readonly HashSet<int> TopExpr_set2 = NewSetOfRanges('#', '#', '0', '9', 'A', 'Z', '_', '_', 'a', 'z');
		static readonly HashSet<int> TopExpr_set3 = NewSetOfRanges(9, 10, 13, 13, ' ', '\'', '*', '+', '-', ':', '<', '?', 'A', 'Z', '^', 'z', '|', '|', '~', '~');

		// An expression with optional `@.treeDef` and `@attributes`
		LNode TopExpr()
		{
			int la0, la1;
			LNode e = default(LNode);
			// line 63
			var attrs = LNodeList.Empty;
			// line 64
			var treeId = default(UString);
			// Line 65: greedy([@] [.] IdContChar greedy(IdContChar)* WS)?
			la0 = LA0;
			if (la0 == '@') {
				la1 = LA(1);
				if (la1 == '.') {
					Skip();
					Skip();
					var treeStart = InputPosition;
					IdContChar();
					// Line 65: greedy(IdContChar)*
					for (;;) {
						la0 = LA0;
						if (TopExpr_set2.Contains(la0)) {
							la1 = LA(1);
							if (TopExpr_set0.Contains(la1))
								IdContChar();
							else
								break;
						} else if (la0 == '\'') {
							la1 = LA(1);
							switch (la1) {
							case '\r':
								IdContChar();
								break;
							case '\t': case ' ':
								{
									if (!(LA(1) == '\'' && LA(1 + 1) == '\''))
										IdContChar();
									else
										goto stop;
								}
								break;
							case '\n':
								IdContChar();
								break;
							case '!': case '"': case '$': case '%':
							case '&': case '(': case '*': case '+':
							case '-': case '.': case '/': case ':':
							case '<': case '=': case '>': case '?':
							case '@': case '[': case '^': case '`':
							case '{': case '|': case '~':
								{
									if (!(LA(1) == '\'' && LA(1 + 1) == '\''))
										IdContChar();
									else
										goto stop;
								}
								break;
							default:
								if (TopExpr_set1.Contains(la1)) {
									if (!(LA(1) == '\'' && LA(1 + 1) == '\''))
										IdContChar();
									else
										goto stop;
								} else
									goto stop;
								break;
							}
						} else
							goto stop;
					}
				stop:;
					// line 65
					treeId = Text(treeStart);
					WS();
				}
			}
			// line 66
			var startIndex = InputPosition;
			// Line 67: greedy([@] &!{LA($LI) == '@'} Attribute)*
			for (;;) {
				la0 = LA0;
				if (la0 == '@') {
					la1 = LA(1);
					if (TopExpr_set3.Contains(la1))
						goto match1;
					else if (la1 == '@') {
						if (!(LA(1) == '@'))
							goto match1;
						else
							break;
					} else
						goto match1;
				} else
					break;
			match1:
				{
					Skip();
					Check(!(LA(0) == '@'), "Did not expect LA($LI) == '@'");
					attrs.Add(Attribute());
				}
			}
			e = Expr(Precedence.MinValue);
			// line 70
			if ((!attrs.IsEmpty)) {
				e = e.PlusAttrsBefore(attrs).WithRange(startIndex, e.Range.EndIndex);
			}
			if ((!treeId.IsNull)) {
				AddSharedTree(treeId, e);
			}
			return e;
		}

		// As in LESv3, an attribute is an expression without spaces (except inside brackets)
		LNode Attribute()
		{
			LNode result = default(LNode);
			var start = InputPosition;
			WS();
			// line 83
			if ((InputPosition != start)) {
				Error(start - InputPosition, "Expected an attribute immediately after '@'");
			}
			result = Expr(Precedence.MinValue, true);
			// line 85
			if ((IsConjoined() && LA0 == '`')) {
				Error(0, "BLES does not support a suffix unit (backquoted identifier) after an attribute");
			}
			return result;
		}
		
		// Normal expressions ----------------------------------------------------

		// An expression with prefix operators, calls, indexers and/or infix operators. In
		// compact mode (used for attributes), the expression ends at the first space.
		LNode Expr(Precedence context, bool compact = false)
		{
			LNode e = default(LNode);
			// line 95
			Precedence prec;
			e = PrefixExpr(compact);
			// Line 99: greedy(&{!compact || IsConjoined()} &{context.CanParse(P.Primary)} FinishPrimaryExpr | &{!compact || IsConjoined()} &{context.CanParse(prec = InfixPrecedenceOf(PeekOperator()))} Operator WS Expr)*
			for (;;) {
				switch (LA0) {
				case '(': case '[':
					{
						if (context.CanParse(P.Primary)) {
							if (!compact || IsConjoined())
								e = FinishPrimaryExpr(e);
							else
								goto stop;
						} else
							goto stop;
					}
					break;
				case '!': case '$': case '%': case '&':
				case '*': case '+': case '-': case '.':
				case '/': case ':': case '<': case '=':
				case '>': case '?': case '^': case '|':
				case '~':
					{
						if (context.CanParse(prec = InfixPrecedenceOf(PeekOperator()))) {
							if (!compact || IsConjoined()) {
								var opStart = InputPosition;
								Operator();
								var op = OperatorName(opStart);
								var opRange = new IndexRange(opStart, InputPosition - opStart);
								// line 109
								CheckInfixOperator(op, opRange);
								WS();
								var rhs = Expr(prec, compact);
								// line 112
								e = F.CallInfixOp(e, op, opRange, rhs);
							} else
								goto stop;
						} else
							goto stop;
					}
					break;
				default:
					goto stop;
				}
			}
		stop:;
			// line 114
			return e;
		}

		LNode FinishPrimaryExpr(LNode e)
		{
			int la0;
			LNode result = default(LNode);
			// line 118
			var separator = '\0';
			// Line 120: ([(] WS ExprList | [[] WS ExprList)
			la0 = LA0;
			if (la0 == '(') {
				Skip();
				WS();
				var args = ExprList(ref separator);
				var end = MatchCloser(')');
				// line 122
				result = MarkCall(F.CallPrefix(e, args, new IndexRange(end - 1, 1)));
				if ((separator == ';')) {
					result.Style |= NodeStyle.Alternate;
				}
			} else {
				var lb = InputPosition;
				Match('[');
				WS();
				var args = ExprList(ref separator, new LNodeList(e));
				var end = MatchCloser(']');
				// line 128
				result = F.Call(S.IndexBracks, args, e.Range.StartIndex, end, lb, lb + 1, NodeStyle.Operator);
			}
			return result;
		}

		LNode PrefixExpr(bool compact)
		{
			LNode e = default(LNode);
			LNode result = default(LNode);
			// Line 133: (Operator WS Expr | Particle)
			switch (LA0) {
			case '!': case '$': case '%': case '&':
			case '*': case '+': case '-': case '.':
			case '/': case ':': case '<': case '=':
			case '>': case '?': case '^': case '|':
			case '~':
				{
					var opStart = InputPosition;
					Operator();
					var op = OperatorName(opStart);
					var opRange = new IndexRange(opStart, InputPosition - opStart);
					WS();
					// line 139
					if ((IsListEnd(LA0))) {
						return BareOperator(op, opRange);
					}
					// line 140
					if ((compact && !IsConjoined())) {
						Error(0, "In an attribute, a prefix operator must be attached to its operand");
					}
					e = Expr(PrefixPrecedenceOf(op, opRange), compact);
					// line 142
					result = F.CallPrefixOp(op, opRange, e);
				}
				break;
			default:
				result = Particle(compact);
				break;
			}
			return result;
		}

		// A Particle is an identifier, literal, back-reference, or bracketed expression
		// list. It is followed by optional whitespace. As in LESv3, parentheses are not
		// recorded (with %inParens) in compact mode.
		LNode Particle(bool compact)
		{
			int la0, la1;
			LNode result = default(LNode);
			var start = InputPosition;
			// line 152
			var separator = '\0';
			// Line 153: ( IdOrCustomLiteral | Number | DQString | TQString | SQChar | [@] [@] IdContChar greedy(IdContChar)* | [{] WS ExprList | [[] WS ExprList | [(] WS ExprList )
			la0 = LA0;
			switch (la0) {
			case '0': case '1': case '2': case '3':
			case '4': case '5': case '6': case '7':
			case '8': case '9':
				result = Number();
				break;
			case '"':
				{
					var value = DQString();
					// line 155
					result = Literal(start, GSymbol.Empty, value);
				}
				break;
			case '\'':
				{
					la1 = LA(1);
					if (la1 == '\'')
						result = TQString();
					else if (!(la1 == -1 || la1 == '\n' || la1 == '\r'))
						result = SQChar();
					else {
						// line 178
						result = MissingExpr(start, "Expected an identifier, literal or bracketed expression");
					}
				}
				break;
			case '@':
				{
					Skip();
					Match('@');
					var idStart = InputPosition;
					IdContChar();
					// Line 158: greedy(IdContChar)*
					for (;;) {
						la0 = LA0;
						if (TopExpr_set2.Contains(la0))
							IdContChar();
						else if (la0 == '\'') {
							la1 = LA(1);
							switch (la1) {
							case '\r':
								IdContChar();
								break;
							case '\t': case ' ':
								{
									if (!(LA(1) == '\'' && LA(1 + 1) == '\''))
										IdContChar();
									else
										goto stop;
								}
								break;
							case '\n':
								IdContChar();
								break;
							case '/':
								{
									if (!(LA(1) == '\'' && LA(1 + 1) == '\''))
										IdContChar();
									else
										goto stop;
								}
								break;
							case -1:
								IdContChar();
								break;
							case '!': case '"': case '$': case '%':
							case '&': case '(': case '*': case '+':
							case ',': case '-': case '.': case ':':
							case ';': case '<': case '=': case '>':
							case '?': case '@': case '[': case '^':
							case '`': case '{': case '|': case '~':
								{
									if (!(LA(1) == '\'' && LA(1 + 1) == '\''))
										IdContChar();
									else
										goto stop;
								}
								break;
							default:
								if (TopExpr_set1.Contains(la1)) {
									if (!(LA(1) == '\'' && LA(1 + 1) == '\''))
										IdContChar();
									else
										goto stop;
								} else
									goto stop;
								break;
							}
						} else
							goto stop;
					}
				stop:;
					// line 159
					result = GetSharedTree(Text(idStart), start);
				}
				break;
			case '{':
				{
					Skip();
					WS();
					var list = ExprList(ref separator);
					var end = MatchCloser('}');
					// line 161
					result = F.Call(S.Braces, list, start, end, start, start + 1, NodeStyle.StatementBlock);
				}
				break;
			case '[':
				{
					Skip();
					WS();
					var list = ExprList(ref separator);
					var end = MatchCloser(']');
					// line 163
					result = F.Call(S.Array, list, start, end, start, start + 1, NodeStyle.Expression);
				}
				break;
			case '(':
				{
					Skip();
					WS();
					// line 166
					var saveParens = !compact && LA0 != '@';
					var list = ExprList(ref separator);
					var end = MatchCloser(')');
					// line 170
					if ((separator != '\0' || list.Count != 1)) {
						result = F.Call(S.Tuple, list, start, end, start, start + 1);
					} else {
						result = saveParens && !IsBareOperator(list[0]) ? F.InParens(list[0], start, end) : list[0];
					}
				}
				break;
			default:
				if (la0 == '#' || la0 >= 'A' && la0 <= 'Z' || la0 >= '_' && la0 <= 'z')
					result = IdOrCustomLiteral();
				else {
					// line 178
					result = MissingExpr(start, "Expected an identifier, literal or bracketed expression");
				}
				break;
			}
			WS();
			return result;
		}
		
		// Identifiers & literals ------------------------------------------------
		static readonly HashSet<int> IdStartChar_set0 = NewSetOfRanges('#', '#', 'A', 'Z', '_', '_', 'a', 'z');

		private void IdStartChar()
		{
			Match(IdStartChar_set0);
		}

		private void IdContChar()
		{
			int la0;
			// Line 188: ( IdStartChar | [0-9] | ['] &!{LA($LI) == '\'' && LA($LI + 1) == '\''} )
			la0 = LA0;
			if (IdStartChar_set0.Contains(la0))
				IdStartChar();
			else if (la0 >= '0' && la0 <= '9')
				Skip();
			else {
				Match('\'');
				Check(!(LA(0) == '\'' && LA(0 + 1) == '\''), "Did not expect LA($LI) == '\\'' && LA($LI + 1) == '\\''");
			}
		}

		private void NormalId()
		{
			int la0;
			IdStartChar();
			// Line 190: (IdContChar)*
			for (;;) {
				la0 = LA0;
				if (TopExpr_set2.Contains(la0))
					IdContChar();
				else if (la0 == '\'') {
					if (!(LA(1) == '\'' && LA(1 + 1) == '\''))
						IdContChar();
					else
						break;
				} else
					break;
			}
		}

		// An identifier, or a custom literal like re"[0-9]+"
		LNode IdOrCustomLiteral()
		{
			int la0;
			var start = InputPosition;
			// line 195
			UString idText;
			var isBackquoted = LA0 == '`';
			// Line 197: (BQString | NormalId)
			la0 = LA0;
			if (la0 == '`')
				idText = BQString();
			else {
				NormalId();
				// line 198
				idText = Text(start);
			}
			// Line 200: (DQString / {..})
			la0 = LA0;
			if (la0 == '"') {
				var value = DQString();
				// line 201
				return Literal(start, GetTypeMarkerSymbol(idText, false), value);
			} else
				// line 202
				return IdOrNamedLiteral(idText, start, isBackquoted);
		}

		private void DecDigits()
		{
			int la0;
			MatchRange('0', '9');
			// Line 206: ([0-9])*
			for (;;) {
				la0 = LA0;
				if (la0 >= '0' && la0 <= '9')
					Skip();
				else
					break;
			}
		}

		LNode Number()
		{
			int la0, la1, la2;
			var start = InputPosition;
			DecDigits();
			// Line 210: greedy([.] DecDigits)?
			la0 = LA0;
			if (la0 == '.') {
				la1 = LA(1);
				if (la1 >= '0' && la1 <= '9') {
					Skip();
					DecDigits();
				}
			}
			// Line 211: greedy([Ee] ([+\-])? DecDigits)?
			do {
				la0 = LA0;
				if (la0 == 'E' || la0 == 'e') {
					la1 = LA(1);
					if (la1 == '+' || la1 == '-') {
						la2 = LA(2);
						if (la2 >= '0' && la2 <= '9')
							goto match1;
					} else if (la1 >= '0' && la1 <= '9')
						goto match1;
				}
				break;
			match1:
				{
					Skip();
					// Line 211: ([+\-])?
					la0 = LA0;
					if (la0 == '+' || la0 == '-')
						Skip();
					DecDigits();
				}
			} while (false);
			var number = Text(start);
			// line 213
			var typeMarker = GetTypeMarkerSymbol(UString.Empty, true);
			// Line 214: greedy(NormalId)?
			la0 = LA0;
			if (IdStartChar_set0.Contains(la0)) {
				var suffixStart = InputPosition;
				NormalId();
				// line 216
				CheckNumberSuffix(start, suffixStart);
				// line 217
				typeMarker = GetTypeMarkerSymbol(Text(suffixStart), true);
			}
			// line 219
			return Literal(start, typeMarker, number);
		}

		// Returns the string's value
		UString DQString()
		{
			int la0, la1;
			var start = InputPosition;
			var hasEscapes = false;
			Match('"');
			// Line 227: ( [\\] [^\$\n\r] | &(([\r] ([\n])? | [\n]) ([\t ])* ["]) Newline ([\t ])* ["] | [^\$\n\r"\\] )*
			for (;;) {
				la0 = LA0;
				if (la0 == '\\') {
					la1 = LA(1);
					if (!(la1 == -1 || la1 == '\n' || la1 == '\r')) {
						Skip();
						Skip();
						// line 227
						hasEscapes = true;
					} else
						break;
				} else if (la0 == '\r') {
					if (Try_DQString_Test0(0)) {
						switch (LA(1)) {
						case '\t': case '\n': case '\r': case ' ':
						case '"':
							goto match2;
						default:
							goto stop;
						}
					} else
						goto stop;
				} else if (la0 == '\n') {
					if (Try_DQString_Test0(0)) {
						la1 = LA(1);
						if (la1 == '\t' || la1 == ' ' || la1 == '"')
							goto match2;
						else
							goto stop;
					} else
						goto stop;
				} else if (!(la0 == -1 || la0 == '"'))
					Skip();
				else
					goto stop;
				continue;
			match2:
				{
					Newline();
					// Line 230: ([\t ])*
					for (;;) {
						la0 = LA0;
						if (la0 == '\t' || la0 == ' ')
							Skip();
						else
							break;
					}
					Match('"');
					// line 230
					hasEscapes = true;
				}
			}
		stop:;
			// Line 233: (["] / {..})
			la0 = LA0;
			if (la0 == '"')
				Skip();
			else
				// line 233
				hasEscapes = true;
			// line 234
			return GetUnescapedString(start, hasEscapes);
		}

		// Not supported, but recognized in order to report one error instead of several
		LNode TQString()
		{
			int la0, la1, la2;
			var start = InputPosition;
			Match('\'');
			Match('\'');
			Match('\'');
			// Line 240: greedy( Newline / ['] &!{LA($LI) == '\'' && LA($LI + 1) == '\''} / [^\$\n\r'] )*
			for (;;) {
				la0 = LA0;
				if (la0 == '\n' || la0 == '\r')
					Newline();
				else if (la0 == '\'') {
					if (!(LA(1) == '\'' && LA(1 + 1) == '\''))
						Skip();
					else
						break;
				} else if (la0 != -1)
					Skip();
				else
					break;
			}
			var value = Text(start + 3);
			// Line 244: greedy(['] ['] ['])?
			la0 = LA0;
			if (la0 == '\'') {
				la1 = LA(1);
				if (la1 == '\'') {
					la2 = LA(2);
					if (la2 == '\'') {
						Skip();
						Skip();
						Skip();
					}
				}
			}
			// line 245
			Error(start - InputPosition, "Triple-quoted strings are not supported in BLES");
			// line 246
			return Literal(start, GSymbol.Empty, value);
		}

		LNode SQChar()
		{
			int la0;
			var start = InputPosition;
			var hasEscapes = false;
			Match('\'');
			// Line 252: ( [\\] [^\$\n\r] ([^\$\n\r'])* / (55296..56319) greedy((56320..57343))? / [^\$\n\r'\\] )
			la0 = LA0;
			if (la0 == '\\') {
				Skip();
				MatchExcept('\n', '\r');
				// Line 252: ([^\$\n\r'])*
				for (;;) {
					la0 = LA0;
					if (!(la0 == -1 || la0 == '\n' || la0 == '\r' || la0 == '\''))
						Skip();
					else
						break;
				}
				// line 252
				hasEscapes = true;
			} else if (la0 >= 55296 && la0 <= 56319) {
				Skip();
				// Line 253: greedy((56320..57343))?
				la0 = LA0;
				if (la0 >= 56320 && la0 <= 57343)
					Skip();
			} else
				MatchExcept('\n', '\r', '\'', '\\');
			Match('\'');
			// line 257
			return Literal(start, _c, GetUnescapedString(start, hasEscapes));
		}

		// Returns the identifier's name
		UString BQString()
		{
			int la0, la1;
			var start = InputPosition;
			var hasEscapes = false;
			Match('`');
			// Line 263: ([\\] [^\$\n\r] | [^\$\n\r\\`])*
			for (;;) {
				la0 = LA0;
				if (la0 == '\\') {
					la1 = LA(1);
					if (!(la1 == -1 || la1 == '\n' || la1 == '\r')) {
						Skip();
						Skip();
						// line 263
						hasEscapes = true;
					} else
						break;
				} else if (!(la0 == -1 || la0 == '\n' || la0 == '\r' || la0 == '`'))
					Skip();
				else
					break;
			}
			// Line 264: ([`] / {..})
			la0 = LA0;
			if (la0 == '`')
				Skip();
			else
				// line 264
				hasEscapes = true;
			// line 265
			return GetUnescapedString(start, hasEscapes);
		}
		
		// Operators -------------------------------------------------------------
		static readonly HashSet<int> OpChar_set0 = NewSet('!', '%', '&', '*', '+', '-', '.', '/', ':', '<', '=', '>', '?', '^', '|', '~');

		private void OpChar()
		{
			Match(OpChar_set0);
		}

		// In JSON, "a":-1 means "a": -1 (unlike LESv3, which sees a `:-` operator)
		void Operator()
		{
			int la0;
			// Line 274: (([$])? ([:] &([\-] [0-9]) / OpChar (OpChar)*) / [$])
			do {
				la0 = LA0;
				if (la0 == '$') {
					switch (LA(1)) {
					case '!': case '%': case '&': case '*':
					case '+': case '-': case '.': case '/':
					case ':': case '<': case '=': case '>':
					case '?': case '^': case '|': case '~':
						goto match1;
					default:
						Skip();
						break;
					}
				} else
					goto match1;
				break;
			match1:
				{
					// Line 274: ([$])?
					la0 = LA0;
					if (la0 == '$')
						Skip();
					// Line 274: ([:] &([\-] [0-9]) / OpChar (OpChar)*)
					do {
						la0 = LA0;
						if (la0 == ':') {
							if (Try_Operator_Test0(1))
								Skip();
							else
								goto matchOpChar;
						} else
							goto matchOpChar;
						break;
					matchOpChar:
						{
							OpChar();
							// Line 274: (OpChar)*
							for (;;) {
								switch (LA0) {
								case '!': case '%': case '&': case '*':
								case '+': case '-': case '.': case '/':
								case ':': case '<': case '=': case '>':
								case '?': case '^': case '|': case '~':
									OpChar();
									break;
								default:
									goto stop;
								}
							}
						stop:;
						}
					} while (false);
				}
			} while (false);
		}

		private bool Try_DQString_Test0(int lookaheadAmt) {
			using (new SavePosition(this, lookaheadAmt))
				return DQString_Test0();
		}
		private bool DQString_Test0()
		{
			int la0;
			// Line 229: ([\r] ([\n])? | [\n])
			la0 = LA0;
			if (la0 == '\r') {
				Skip();
				// Line 229: ([\n])?
				la0 = LA0;
				if (la0 == '\n')
					Skip();
			} else if (!TryMatch('\n'))
				return false;
			// Line 229: ([\t ])*
			for (;;) {
				la0 = LA0;
				if (la0 == '\t' || la0 == ' ')
					Skip();
				else
					break;
			}
			if (!TryMatch('"'))
				return false;
			return true;
		}

		private bool Try_Operator_Test0(int lookaheadAmt) {
			using (new SavePosition(this, lookaheadAmt))
				return Operator_Test0();
		}
		private bool Operator_Test0()
		{
			if (!TryMatch('-'))
				return false;
			if (!TryMatchRange('0', '9'))
				return false;
			return true;
		}
	}
}