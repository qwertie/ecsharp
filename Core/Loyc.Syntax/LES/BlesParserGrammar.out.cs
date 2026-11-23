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
	using TT = TokenType;
	using S = CodeSymbols;
	using P = LesPrecedence;

	// 0162=Unreachable code detected; 0642=Possibly mistaken empty statement;
	// 86xx=nullability (the generated code is not annotated)
	#pragma warning disable 162, 642, 8600, 8602, 8603, 8604, 8625

	// Parser for BLES (Basic LES). BLES has the same operator precedence rules as LESv3,
	// but its only infix operators are `.`, `::`, `:` and `?`.
	public partial class BlesParser
	{

		// A sequence of expressions separated by commas OR semicolons. `separator` is set
		// to the separator that was used, if any. A trailing ';' is allowed, but not ','.
		public LNodeList ExprList(ref TokenType separator, LNodeList list = default(LNodeList))
		{
			TT la0;
			Token sep = default(Token);
			// Line 40: (TopExpr ((TT.Comma|TT.Semicolon) (TopExpr / {..}))*)?
			switch ((TT) LA0) {
			case TT.Assignment: case TT.At: case TT.BackRef: case TT.BQId:
			case TT.Colon: case TT.Dot: case TT.Id: case TT.LBrace:
			case TT.LBrack: case TT.Literal: case TT.LParen: case TT.NormalOp:
			case TT.Not: case TT.PrefixOp: case TT.PreOrSufOp: case TT.TreeDef:
				{
					list.Add(TopExpr());
					// Line 41: ((TT.Comma|TT.Semicolon) (TopExpr / {..}))*
					for (;;) {
						la0 = (TT) LA0;
						if (la0 == TT.Comma || la0 == TT.Semicolon) {
							sep = MatchAny();
							// line 42
							CheckSeparator(ref separator, sep);
							// Line 43: (TopExpr / {..})
							switch ((TT) LA0) {
							case TT.Assignment: case TT.At: case TT.BackRef: case TT.BQId:
							case TT.Colon: case TT.Dot: case TT.Id: case TT.LBrace:
							case TT.LBrack: case TT.Literal: case TT.LParen: case TT.NormalOp:
							case TT.Not: case TT.PrefixOp: case TT.PreOrSufOp: case TT.TreeDef:
								list.Add(TopExpr());
								break;
							default:
								// line 44
								CheckForMissingItem(sep);
								break;
							}
						} else
							break;
					}
				}
				break;
			}
			// line 48
			return list;
		}

		// An expression with optional `@.treeDef` and `@attributes`
		LNode TopExpr()
		{
			TT la0;
			LNode e = default(LNode);
			Token treeDef = default(Token);
			// line 53
			var attrs = LNodeList.Empty;
			// Line 54: (TT.TreeDef)?
			la0 = (TT) LA0;
			if (la0 == TT.TreeDef)
				treeDef = MatchAny();
			// line 55
			var startIndex = LT0.StartIndex;
			// Line 56: (TT.At Attribute)*
			for (;;) {
				la0 = (TT) LA0;
				if (la0 == TT.At) {
					Skip();
					attrs.Add(Attribute());
				} else
					break;
			}
			e = Expr(Precedence.MinValue);
			// line 59
			if ((!attrs.IsEmpty)) {
				e = e.PlusAttrsBefore(attrs).WithRange(startIndex, e.Range.EndIndex);
			}
			if ((treeDef.Type() == TT.TreeDef)) {
				AddSharedTree(treeDef, e);
			}
			return e;
		}

		LNode Attribute()
		{
			LNode result = default(LNode);
			// line 70
			if ((!IsConjoinedToken(0))) {
				Error(0, "Expected an attribute immediately after '@'");
			}
			result = Particle(true);
			// line 72
			if ((IsConjoinedToken(0) && ContinuesAttributeInLes3((TT) LA0))) {
				Error(0, "An attribute must be an identifier, literal or bracketed expression. If the attribute has arguments, put parentheses around it, as in @(Foo(x))");
			}
			return result;
		}

		// An expression with prefix operators, calls, indexers and/or infix operators
		LNode Expr(Precedence context)
		{
			LNode e = default(LNode);
			Token op = default(Token);
			// line 79
			Precedence prec;
			e = PrefixExpr();
			// Line 83: greedy(&{context.CanParse(P.Primary)} FinishPrimaryExpr | &{context.CanParse(prec = InfixPrecedenceOf(LT($LI)))} (TT.Assignment|TT.Colon|TT.Dot|TT.NormalOp) Expr)*
			for (;;) {
				switch ((TT) LA0) {
				case TT.LBrack: case TT.LParen:
					{
						if (context.CanParse(P.Primary))
							e = FinishPrimaryExpr(e);
						else
							goto stop;
					}
					break;
				case TT.Assignment: case TT.Colon: case TT.Dot: case TT.NormalOp:
					{
						if (context.CanParse(prec = InfixPrecedenceOf(LT(0)))) {
							op = MatchAny();
							// line 88
							CheckInfixOperator(op);
							var rhs = Expr(prec);
							// line 90
							e = F.CallInfixOp(e, op, rhs);
						} else
							goto stop;
					}
					break;
				default:
					goto stop;
				}
			}
		stop:;
			// line 92
			return e;
		}

		LNode FinishPrimaryExpr(LNode e)
		{
			TT la0;
			LNode result = default(LNode);
			// line 96
			var separator = default(TT);
			// Line 98: (TT.LParen ExprList TT.RParen | TT.LBrack ExprList TT.RBrack)
			la0 = (TT) LA0;
			if (la0 == TT.LParen) {
				Skip();
				var args = ExprList(ref separator);
				var c = Match((int) TT.RParen);
				// line 100
				result = MarkCall(F.CallPrefix(e, args, c));
				if ((separator == TT.Semicolon)) {
					result.Style |= NodeStyle.Alternate;
				}
			} else {
				var lb = Match((int) TT.LBrack);
				var args = ExprList(ref separator, new LNodeList(e));
				var rb = Match((int) TT.RBrack);
				// line 105
				result = F.Call(S.IndexBracks, args, e.Range.StartIndex, rb.EndIndex, lb.StartIndex, rb.EndIndex, NodeStyle.Operator);
			}
			return result;
		}

		LNode PrefixExpr()
		{
			LNode e = default(LNode);
			Token op = default(Token);
			LNode result = default(LNode);
			// Line 110: ((TT.Assignment|TT.Colon|TT.Dot|TT.NormalOp|TT.Not|TT.PrefixOp|TT.PreOrSufOp) Expr | Particle)
			switch ((TT) LA0) {
			case TT.Assignment: case TT.Colon: case TT.Dot: case TT.NormalOp:
			case TT.Not: case TT.PrefixOp: case TT.PreOrSufOp:
				{
					op = MatchAny();
					// line 112
					if ((IsListEnd((TT) LA0))) {
						return BareOperator(op);
					}
					e = Expr(PrefixPrecedenceOf(op));
					// line 114
					result = F.CallPrefixOp(op, e);
				}
				break;
			default:
				result = Particle();
				break;
			}
			return result;
		}

		// A Particle is an identifier, literal, back-reference, or bracketed expression list
		LNode Particle(bool isAttribute = false)
		{
			Token backRef = default(Token);
			Token c = default(Token);
			Token id = default(Token);
			Token lit = default(Token);
			Token o = default(Token);
			LNode result = default(LNode);
			// line 121
			var separator = default(TT);
			// Line 122: ( (TT.BQId|TT.Id) | TT.Literal | TT.BackRef | TT.LBrace ExprList TT.RBrace | TT.LBrack ExprList TT.RBrack | TT.LParen ExprList TT.RParen )
			switch ((TT) LA0) {
			case TT.BQId: case TT.Id:
				{
					id = MatchAny();
					// line 123
					result = F.Id(id);
				}
				break;
			case TT.Literal:
				{
					lit = MatchAny();
					// line 125
					result = F.Literal(lit, _literalParser);
				}
				break;
			case TT.BackRef:
				{
					backRef = MatchAny();
					// line 127
					result = GetSharedTree(backRef);
				}
				break;
			case TT.LBrace:
				{
					o = MatchAny();
					var list = ExprList(ref separator);
					c = Match((int) TT.RBrace);
					// line 129
					result = F.CallBrackets(S.Braces, o, list, c, NodeStyle.StatementBlock);
				}
				break;
			case TT.LBrack:
				{
					o = MatchAny();
					var list = ExprList(ref separator);
					c = Match((int) TT.RBrack);
					// line 131
					result = F.CallBrackets(S.Array, o, list, c, NodeStyle.Expression);
				}
				break;
			case TT.LParen:
				{
					o = MatchAny();
					// line 133
					var saveParens = !isAttribute && ((TT) LA0) != TT.At;
					var list = ExprList(ref separator);
					c = Match((int) TT.RParen);
					// line 136
					if ((separator != default(TT) || list.Count != 1)) {
						result = F.CallBrackets(S.Tuple, o, list, c);
					} else {
						result = saveParens ? F.InParens(list[0], o.StartIndex, c.EndIndex) : list[0];
					}
				}
				break;
			default:
				{
					// line 143
					result = MissingExpr(LT0, "Expected an identifier, literal or bracketed expression");
				}
				break;
			}
			return result;
		}
	}
}