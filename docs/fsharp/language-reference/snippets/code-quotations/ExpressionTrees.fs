module ExpressionTrees

// <ExpressionTrees>
open FSharp.Linq.RuntimeHelpers

type Kind = Handle | Other of int

let show q =
    let e = LeafExpressionConverter.QuotationToExpression q
    printfn "%A: %O" e.NodeType e

show <@ Handle @>           // MemberAccess: Kind.Handle (earlier: Call: get_Handle())
show <@ None: int option @> // Call: get_None()
// </ExpressionTrees>
