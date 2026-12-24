# Expression Evaluation feature contract

## Scope

The category compares .NET libraries that parse and evaluate arithmetic and
boolean expressions in process. Nothing touches the network, file system or a
database; every library receives the same expression text and the same
parameter values and must produce the same observable result.

Dynamic code generation, template rendering, LINQ expression trees, symbolic
mathematics, units of measure and user-defined syntax are outside scope.

## Participants

| Library | Package | Version |
| --- | --- | --- |
| NCalc | `NCalc` | 7.7.0 |
| DynamicExpresso | `DynamicExpresso.Core` | 2.19.6 |
| Jace | `Jace` | 1.0.0 |
| Flee | `Flee` | 2.0.0 |

`NCalc` is the NCalc project's redirect package for `NCalc.Core`; the project
also references its official `NCalc.LambdaCompilation` package 7.7.0, which
provides the `ToLambda` delegate compilation used by the Compile and
Re-evaluate scenarios. The integration package is an ordinary unannotated
reference, not a compared library.

Jace evaluates only floating-point expressions. A boolean expression therefore
produces `1` for true and `0` for false; the adapter converts that numeric result
to `bool`. This is Jace's documented behavior, not a workaround.

Flee's parser uses the current culture decimal separator by default. Its shared
context sets `ParseCulture` to the invariant culture so the same expression text
is parsed identically on every machine and in every culture.

## Shared expressions and parameters

All numeric scenarios use the same expression and parameters unless a scenario
names another:

```text
formula:  (a + b) * 2 - a / 4
a = 8, b = 4
result:   22
```

The parameter values are `double` for every library. Numeric assertions compare
with a tolerance of `0.0001`.

| Expression | Text | Expected |
| --- | --- | --- |
| compile | `(2 + 3) * 4` | `20` |
| parameters | `(a + b) * 2 - a / 4` | `22` |
| condition | `(a + b) > 10` | `true` |
| function | `Twice(a)` | `16` |
| invalid | `1 + * 2` | a reported parse error |

`Twice` is the shared custom function `Twice(value) = value * 2`.

The expression text is a constant for every scenario. Parsing or compiling the
expression inside the measured method is part of the scenario; a delegate
compiled in the constructor is part of the setup and is excluded from
measurement, exactly as the scenario says.

## Scenarios

1. **Compile Expression** (`CompileExpression`): compiles the constant expression
   `(2 + 3) * 4` into a reusable delegate and invokes it once. Returns the value
   `20`. The library engine or context is created once in the constructor and
   excluded; parsing and compiling the expression into a delegate is inside the
   measured call, including invocation of the fresh delegate. A library that
   compiles through an extension or a `Build`/`Parse` method exposes the
   compiled delegate; the measured call performs that compile and one invoke.
   Assertion: the returned value is 20.
2. **Evaluate With Parameters** (`EvaluateWithParameters`): parses and evaluates
   `(a + b) * 2 - a / 4` with `a = 8`, `b = 4` in one call, without a delegate
   prepared in advance. Returns `22`. Every library is used with its default
   configuration as shipped; a library that caches parsed expressions internally
   is not forced to disable that cache, because the caller in this scenario has
   not prepared a delegate. Assertion: the result is 22.
3. **Re-evaluate Cached Delegate** (`ReEvaluateCachedDelegate`): invokes the
   delegate compiled once in the constructor with `a = 8`, `b = 4`, returning
   `22`. Compilation and parameter containers are outside the measured call;
   the measured call is one delegate invocation. Assertion: the result is 22.
4. **Boolean Condition** (`BooleanCondition`): parses and evaluates
   `(a + b) > 10` with `a = 8`, `b = 4` and returns the boolean result `true`.
   Jace returns `1` and the adapter maps non-zero to `true`. Assertion: the
   result is true.
5. **Custom Function** (`CustomFunction`): evaluates `Twice(a)` with `a = 8`
   where `Twice(v) = v * 2` and returns `16`. Function registration is prepared
   in the constructor where the library has an engine registry; NCalc binds
   functions on the expression object, so that binding is inside the measured
   call together with parsing and evaluation. Assertion: the result is 16.
6. **Syntax Error Handling** (`SyntaxErrorHandling`): evaluates the invalid
   expression `1 + * 2` and reports that the library rejected it with a
   non-empty diagnostic. Returns `true` when the library's parse or compile
   exception was caught with a non-empty message. A library that returns a value
   for the invalid text or throws an unrelated exception does not support the
   scenario. Assertion: the error is reported with a non-empty message.

## Rating

All six scenarios are rated. Every scenario is deterministic, compares the same
observable result and does not depend on external infrastructure.

## Result meanings

- `Supported`: the implementation passes the semantic assertion above.
- `Unsupported`: the library cannot provide the required behavior; the reason is
  recorded on the feature declaration.
- `NotApplicable`: no scenario uses it.
- `Failed`: the adapter claims support but validation fails.
