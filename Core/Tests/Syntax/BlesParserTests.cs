using System;
using System.Collections.Generic;
using System.Linq;
using Loyc.MiniTest;
using Loyc.Collections;
using S = Loyc.Syntax.CodeSymbols;

namespace Loyc.Syntax.Les
{
	[TestFixture]
	public class BlesParserTests : Assert
	{
		static LNodeFactory F = new LNodeFactory(EmptySourceFile.Unknown);
		static readonly Symbol sy_c = (Symbol)"c", sy__ = (Symbol)"_";
		static LNode Number(object num) => F.Literal(num, sy__);
		static LNode String(string s) => F.Literal(s, GSymbol.Empty);

		LNode a = F.Id("a"), b = F.Id("b"), c = F.Id("c"), x = F.Id("x"), y = F.Id("y"), Foo = F.Id("Foo");
		LNode zero = Number(0), one = Number(1), two = Number(2);
		LNode Colon(LNode key, LNode value) => F.Call(S.Colon, key, value);
		LNode Array(params LNode[] items) => F.Call(S.Array, items);

		[Test]
		public void JsonValues()
		{
			Test("null", F.Null);
			Test("true", F.Literal(true));
			Test("false", F.Literal(false));
			Test("0", zero);
			Test("123", Number(123));
			Test("1.25", Number(1.25));
			Test("1e3", Number(1e3));
			Test("1.5E+3", Number(1.5e3));
			Test("2.5e-3", Number(2.5e-3));
			Test(@"""""", String(""));
			Test(@"""Hello, world!""", String("Hello, world!"));
			// In BLES, as in LES2 and LES3, `-` is a prefix operator
			Test("-1", F.Call(S._Negate, one));
			Test("-1.5e3", F.Call(S._Negate, Number(1.5e3)));
		}

		[Test]
		public void JsonStrings()
		{
			Test(@"""\"" \\ \/ \b \f \n \r \t""", String("\" \\ / \b \f \n \r \t"));
			Test(@"""\u0041\u00e9\u20AC""", String("Aé€"));
			Test(@"""\uD83D\uDCA9""", String("💩"));
			Test("\"tab\there\"", String("tab\there")); // JSON disallows raw tabs, but BLES allows them
			Test(1, "\"\\q\"", String("\\q"));
			Test(1, "\"unterminated", String("unterminated"));
		}

		[Test]
		public void JsonObjectsAndArrays()
		{
			Test("[]", Array());
			Test("{}", F.Braces());
			Test("[1, 2]", Array(one, two));
			Test(@"{""a"": 1, ""b"": [true, false, null]}",
				F.Braces(Colon(String("a"), one), Colon(String("b"), Array(F.Literal(true), F.Literal(false), F.Null))));
			// Unlike in LESv3, newlines are whitespace, even after ':' and before ','
			Test("{\n  \"a\":\n    1\n  , \"b\"\n  : 2\n}",
				F.Braces(Colon(String("a"), one), Colon(String("b"), two)));
			Test("\r\n[\r\n\t{\"x\": [[0]]},\r\n\t{}\r\n]\r\n",
				Array(F.Braces(Colon(String("x"), Array(Array(zero)))), F.Braces()));
			// Unlike in LESv3, `:-` is not an operator if followed by a digit
			Test("{\"a\":-1,\"b\":[-2,-0.5e-1]}", F.Braces(Colon(String("a"), F.Call(S._Negate, one)),
				Colon(String("b"), Array(F.Call(S._Negate, two), F.Call(S._Negate, Number(0.5e-1))))));
			Test(1, "a :- b", F.Call("':-", a, b));
		}

		[Test]
		public void Numbers()
		{
			Test("007", Number(7)); // leading zeros are allowed
			Test("5L", F.Literal(5L, "_L"));
			Test("1.5f", F.Literal(1.5f, "_f"));
			Test("123px", F.Literal((UString)"123", (Symbol)"_px"));
			// `1e` is 1 with type marker `_e`, since there are no exponent digits
			Test("1e", F.Literal((UString)"1", (Symbol)"_e"));
			Test("1.x", F.Dot(one, x));
			Test("1bytes", F.Literal((UString)"1", (Symbol)"_bytes"));
			// LESv3 supports hex, binary and digit separators; BLES rejects them
			Test(1, "0x1F");
			Test(1, "0B101");
			Test(1, "0xa");
			// `0x` or `0b` that is not followed by a hex/binary digit is a type marker
			Test("0bytes", F.Literal((UString)"0", (Symbol)"_bytes"));
			Test("0b2", F.Literal((UString)"0", (Symbol)"_b2"));
			Test("0xgood", F.Literal((UString)"0", (Symbol)"_xgood"));
			Test(1, "1_000");
			Test(1, "1.5e1_0");
			Test(1, "1.", F.Dot(one, F.Missing));
		}

		[Test]
		public void StringLineContinuation()
		{
			// A newline, spaces/tabs and '"' continue a string without adding a newline
			Test("\"Hello, \n   \"world!\"", String("Hello, world!"));
			Test("\"one\r\n\t\"two\r\"three\"", String("onetwothree"));
			Test("[\"a\n  \"b\", \"c\"]", Array(String("ab"), String("c")));
			Test("re\"[a-z]+\n  \"[0-9]+\"", F.Literal((UString)"[a-z]+[0-9]+", (Symbol)"re"));
			// The next line must start with '"', or the string is unterminated
			Test(2, "\"Hello,\n   world", String("Hello,"));
		}

		[Test]
		public void CharLiterals()
		{
			Test("'a'", F.Literal('a', sy_c));
			Test("'\"'", F.Literal('"', sy_c));
			Test(@"'\''", F.Literal('\'', sy_c));
			Test(@"'\u0041'", F.Literal('A', sy_c));
			Test("'💩'", F.Literal("💩", sy_c));
			Test(1, "'''abc'''", String("abc"));
			Test(1, "'''a'b''\nc", String("a'b''\nc"));
		}

		[Test]
		public void Identifiers()
		{
			Test("Foo", Foo);
			Test("_x'2", F.Id("_x'2"));
			Test("#if", F.Id("#if"));
			Test("`hello world`", F.Id("hello world"));
			Test("`true`", F.Id("true"));
			Test(@"`a\`b\/c`", F.Id("a`b/c"));
			Test("``", F.Id(""));
			Test("[`'+`, `'.`]", Array(F.Id(S.Add), F.Id(S.Dot)));
		}

		[Test]
		public void CustomLiterals()
		{
			Test(@"re""[0-9]+""", F.Literal((UString)"[0-9]+", (Symbol)"re"));
			Test(@"`my marker`""x""", F.Literal((UString)"x", (Symbol)"my marker"));
			Test(@"_px""5""", F.Literal((UString)"5", (Symbol)"_px"));
		}

		[Test]
		public void PrefixAndBareOperators()
		{
			Test("-x", F.Call(S._Negate, x));
			Test("!-x", F.Call("'!-", x));
			Test("- -x", F.Call(S._Negate, F.Call(S._Negate, x)));
			Test("$x", F.Call(S.Substitute, x));
			// Prefix operators bind more tightly than ':' and '?'
			Test("-a: b", Colon(F.Call(S._Negate, a), b));
			Test("-a.b(c)", F.Call(S._Negate, F.Call(F.Dot(a, b), c)));
			// $ binds more tightly than '.'
			Test("$a.b", F.Dot(F.Call(S.Substitute, a), b));
			Test("a.$b", F.Dot(a, F.Call(S.Substitute, b)));
			// An operator by itself is an identifier
			Test("[+, -, ::, :]", Array(F.Id(S.Add), F.Id(S.Sub), F.Id(S.ColonColon), F.Id(S.Colon)));
			Test("f(+)", F.Call(F.Id("f"), F.Id(S.Add)));
			Test("+", F.Id(S.Add));
			// '.' is reserved: in LESv3, `.x` is a keyword expression
			Test(1, "[.]", Array(F.Id(S.Dot)));
			Test(1, ".x", F.Call(S.Dot, x));
		}

		[Test]
		public void InfixOperators()
		{
			Test("a: b: c", Colon(a, Colon(b, c)));
			Test("a ? b : c", F.Call(S.QuestionMark, a, Colon(b, c)));
			Test("a.b.c", F.Dot(F.Dot(a, b), c));
			Test("a::b.c", F.Dot(F.Call(S.ColonColon, a, b), c));
			Test("a.b::c", F.Call(S.ColonColon, F.Dot(a, b), c));
			Test("a . b", F.Dot(a, b));
			Test(1, "a + b", F.Call(S.Add, a, b));
			Test(1, "a = b", F.Call(S.Assign, a, b));
			Test(1, "a ?. b", F.Call(S.NullDot, a, b));
		}

		[Test]
		public void CallsAndIndexers()
		{
			Test("f()", F.Call("f"));
			Test("f(x)", F.Call("f", x));
			Test("f (x)", F.Call("f", x));
			Test("f(x, y)", F.Call("f", x, y));
			Test("f(x; y)", F.Call("f", x, y));
			Test("f(x)(y)", F.Call(F.Call("f", x), y));
			Test("a[0][1]", F.Call(S.IndexBracks, F.Call(S.IndexBracks, a, zero), one));
			Test("a.b(c)", F.Call(F.Dot(a, b), c));
			Test("a.b[c]", F.Call(S.IndexBracks, F.Dot(a, b), c));
			Test("a(b).c", F.Dot(F.Call(a, b), c));
			Test("123(x)", F.Call(Number(123), x));
			Test("`'+`(a, b)", F.Call(S.Add, a, b));
		}

		[Test]
		public void ParensAndTuples()
		{
			Test("(x)", F.InParens(x));
			// An operator in parentheses is not marked %inParens, so it can be called
			Test("(+)", F.Id(S.Add));
			Test("(+)(y.z, 1)", F.Call(S.Add, F.Dot(y, F.Id("z")), one));
			Test("(`'+`)", F.InParens(F.Id(S.Add)));
			Test("((x))", F.InParens(F.InParens(x)));
			Test("()", F.Tuple());
			Test("(x;)", F.Tuple(x));
			Test("(a, b)", F.Tuple(a, b));
			Test("(a; b)", F.Tuple(a, b));
			Test("(@a x)", x.PlusAttr(a));
			Test("(a: b)", F.InParens(Colon(a, b)));
		}

		[Test]
		public void Attributes()
		{
			Test("@a x", x.PlusAttr(a));
			Test("@a @b x", x.PlusAttrs(a, b));
			Test("@a@b x", x.PlusAttrs(a, b));
			Test("@[a, b] x", x.PlusAttr(Array(a, b)));
			Test("@(Foo(x)) y", y.PlusAttr(F.Call(Foo, x)));
			Test("@(a; b) x", x.PlusAttr(F.Tuple(a, b)));
			Test("@123 x", x.PlusAttr(Number(123)));
			Test("@\"doc\" x", x.PlusAttr(String("doc")));
			Test("@`%trivia` x", x.PlusAttr(F.Id("%trivia")));
			Test("@a (x)", F.InParens(x).PlusAttrBefore(a));
			Test("@[a]x", x.PlusAttr(Array(a)));
			Test("@(a)x", x.PlusAttr(a));
			Test("@a x: y", Colon(x, y).PlusAttr(a));
			Test("[@a x, @b y]", Array(x.PlusAttr(a), y.PlusAttr(b)));
			Test("f(@a x)", F.Call("f", x.PlusAttr(a)));
			// Attributes on a subexpression need parentheses
			Test("x: (@a y)", Colon(x, y.PlusAttr(a)));
			Test(1, "@ a x", x.PlusAttr(a));
			// As in LESv3, an attribute is an expression without spaces (except inside brackets)
			Test("@Foo(x) y", y.PlusAttr(F.Call(Foo, x)));
			Test("@Foo[x] y", y.PlusAttr(F.Call(S.IndexBracks, Foo, x)));
			Test("@Foo.x(1, (2))(y) a", a.PlusAttr(F.Call(F.Call(F.Dot(Foo, x), one, F.InParens(two)), y)));
			Test("@a.b x", x.PlusAttr(F.Dot(a, b)));
			Test("@a:b x", x.PlusAttr(Colon(a, b)));
			Test("@-a x", x.PlusAttr(F.Call(S._Negate, a)));
			Test("@(a).b x", x.PlusAttr(F.Dot(a, b))); // no %inParens in an attribute
			Test("@Foo (x)", F.InParens(x).PlusAttrBefore(Foo));
			Test(1, "@- a x", x.PlusAttr(F.Call(S._Negate, a)));
			Test(1, "@a`b`", F.Id("b").PlusAttr(a));
		}

		[Test]
		public void TreeDefsAndBackRefs()
		{
			var list = Array(one, two);
			Test("[@.x [1, 2], @@x]", Array(list, list));
			Test("@.x @a f(b); @@x", F.Call("f", b).PlusAttr(a), F.Call("f", b).PlusAttr(a));
			Test(1, "@@nope", F.Missing);
			Test(1, "[@.x 1, @.x 2]", Array(one, two));
		}

		[Test]
		public void Separators()
		{
			Test("a, b", a, b);
			Test("a; b;", a, b);
			Test("[a; b;]", Array(a, b));
			Test("{a; b}", F.Braces(a, b));
			Test(1, "[a, b; c]", Array(a, b, c));
			Test(1, "[a, b,]", Array(a, b));
			Test(1, "[a,, b]", Array(a, b));
			Test(1, "f(a b)", F.Call("f", a));
		}

		[Test]
		public void Comments()
		{
			Test("// comment\n[1, // one\n 2]", Array(one, two));
			// As in LESv3, `\\` ends a single-line comment
			Test(@"[1, // comment \\ 2]", Array(one, two));
			Test("[1, // a\\b\n 2]", Array(one, two));
			// BlesParser doesn't preserve comments (BlesLanguageService.CanPreserveComments is false)
			var results = Parse("// comment\nx", 0, preserveComments: true);
			AreEqual(1, results.Count);
			AreEqual(x, results[0]);
		}

		[Test]
		public void SameTreesAsLes3()
		{
			// BLES is a near-subset of LESv3. On a single line, these give the same tree in both.
			string[] inputs = {
				@"{""a"": 1, ""b"": [1.5e3, true, false, null, ""\u0041"", 'c']}",
				"-5", "-x", "!x", "- -x", "-a: b", "$a.b", "a.$b", "-a.b(c)",
				"a: b: c", "a ? b : c", "x: y ? z", "a.b(c)", "a::b.c", "a.b::c",
				"f (x)", "f(x)(y)", "a[0][1]", "f(a; b)", "f()", "f(x)[y].z",
				"(x)", "()", "(x;)", "(a, b)", "(a; b)", "(@a x)", "((x))",
				"@a x", "@a @b x", "@[a, b] x", "@(Foo(x)) y", "@a (x)", "@a x: y",
				"[@.x [1, 2], @@x]", "`foo bar`", "`true`", "re\"x\"", "`m`\"x\"",
				"5L", "123px", "1.5f", "'x'", "`'+`(a, b)", "x'", "#if", "{a; b}", "1bytes", "1_x", "0bytes", "0b2", "0xgood",
				@"""\x80""", @"""\uD83D\uDCA9""", @"""\uDCA9""", "@[a]x", "@(a)x",
				"@Foo(x) y", "@Foo[x] y", "@Foo.x(1, (2))(y) a", "@a.b x", "@a:b x", "@-a x", "@(a).b x", "@a@b x",
			};
			foreach (string input in inputs) {
				var msgs = new MessageHolder();
				var les3 = Les3LanguageService.Value.Parse(input, msgs, ParsingMode.Statements, false).ToList();
				AreEqual(0, msgs.List.Count(m => m.Severity >= Severity.Error), "LES3 error in «{0}»", input);
				Test(input, les3.ToArray());
			}
		}

		LNodeList Parse(string text, int errorsExpected, bool preserveComments = false)
		{
			var messages = new MessageHolder();
			var results = BlesLanguageService.Value.Parse(text, messages, ParsingMode.Statements, preserveComments);
			int errorCount = messages.List.Count(msg => msg.Severity >= Severity.Error);
			if (errorCount != errorsExpected) {
				messages.WriteListTo(ConsoleMessageSink.Value);
				AreEqual(errorsExpected, errorCount, "Error count was {0} for «{1}»", errorCount, text);
			}
			return LNode.List(results);
		}

		void Test(string text, params LNode[] expected) => Test(0, text, expected);
		// If `expected` is empty, only the error count is checked
		void Test(int errorsExpected, string text, params LNode[] expected)
		{
			var results = Parse(text, errorsExpected);
			if (expected.Length == 0)
				return;
			for (int i = 0; i < expected.Length; i++) {
				LNode expect = expected[i], actual = results.TryGet(i, null);
				if (!expect.Equals(actual, LNode.CompareMode.TypeMarkers)) {
					var options = new Les3PrinterOptions { PrintTriviaExplicitly = true };
					AreEqual(Les3LanguageService.Value.Print(expect, null, null, options),
					         actual == null ? "(null)" : Les3LanguageService.Value.Print(actual, null, null, options),
					         "Unexpected result from «{0}»", text);
					Fail("For «{0}», {1} has a different type marker than {2}", text, expect, actual);
				}
			}
			AreEqual(expected.Length, results.Count, "Wrong number of results for «{0}»", text);
		}
	}
}
