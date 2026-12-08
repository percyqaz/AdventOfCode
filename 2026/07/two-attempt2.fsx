open System.IO
open System.Collections.Generic
open System.Linq

// Yes this is basically a manual version of a KRR engine that would "classify" a database of facts by deriving all derivable facts
// I tried to do this day in prolog at first
// Prolog promptly crashed and I don't know enough prolog to waste time debugging its search strategy when the actual problem is already hard
// You are better off reading the comments that indicate what logical rule I am following to derive facts
// End goal: Derive a fact that tells us where X is!

// I gave up, a bit pissed off that at every turn I cracked what the edge case I needed to account for all on my own but it doesn't ultimately work
// Not sure if it's because I need to be using floats to handle halfway-points between integer coordinates
// Or if there is an edge case in my input that noone on reddit has mentioned because I have independently come up with every single deduction method I saw in the thread

type Knowledge =
    {
        Locations: Dictionary<string, int * int>
        Distances: Dictionary<string, Dictionary<string, int * int>>
        Midpoints: Dictionary<string, Set<string * string>>
    }

    member this.DistancesFrom(id: string) : Dictionary<_,_> =
        if not (this.Distances.ContainsKey(id)) then
            this.Distances.[id] <- Dictionary<string, int * int>()
        this.Distances.[id]

    member this.AssertLocation(id: string, x: int, y: int) =
        this.Locations.[id] <- (x, y)

    member this.AssertDistance(a: string, b: string, dx: int, dy: int) =
        if not (this.Distances.ContainsKey(a)) then
            this.Distances.[a] <- Dictionary<string, int * int>()
        this.Distances.[a].[b] <- (dx, dy)

    member this.AssertMidpoint(mid: string, a: string, b: string) : bool =
        if not (this.Midpoints.ContainsKey(mid)) then
            this.Midpoints.[mid] <- Set.empty
        let a, b = if a < b then a, b else b, a
        if this.Midpoints.[mid].Contains((a, b)) then 
            false
        elif mid = a then
            false
        else
            this.Midpoints.[mid] <- this.Midpoints.[mid].Add((a, b))
            true

    member this.Status() =

        printf "  %i Locations known | %i Distances known | %i Midpoints known | " 
            this.Locations.Count
            (this.Distances.Sum(fun kv -> kv.Value.Count))
            (this.Midpoints.Sum(fun kv -> kv.Value.Count))

        if this.Locations.ContainsKey("SHOVEL") then
            printf "SHOVEL: %A | " this.Locations.["SHOVEL"]
        else
            printf "SHOVEL: unknown | "
        
        if this.Locations.ContainsKey("X") then
            printfn "X: %A" this.Locations.["X"]
        else
            printfn "X: unknown"

    member this.CompactionTarget() : (string * string) option =
        this.Distances
        |> Seq.tryPick(fun a ->
            a.Value |> Seq.tryPick(fun b ->
                if b.Value = (0, 0) && b.Key <> a.Key then Some(a.Key, b.Key) else None
            )
        )

    member this.Compact(a: string, b: string) : Knowledge =
        let combined = a + ":" + b
        let replace(n: string) = if n = a || n = b then combined else n

        let new_locations = Dictionary<string, int * int>()
        for l in this.Locations do
            new_locations.[replace(l.Key)] <- l.Value

        let new_distances = Dictionary<string, Dictionary<string, int * int>>()
        for d in this.Distances do
            let new_inner = Dictionary<string, int * int>()
            for inner in d.Value do
                new_inner.[replace(inner.Key)] <- inner.Value
            new_distances.[replace(d.Key)] <- new_inner

        let new_midpoints = Dictionary<string, Set<string * string>>()
        for m in this.Midpoints do
            let new_set = Set.map (fun (a, b) -> let a, b = replace(a), replace(b) in if a < b then a, b else b, a) m.Value
            new_midpoints.[replace(m.Key)] <- new_set

        {
            Locations = new_locations
            Distances = new_distances
            Midpoints = new_midpoints
        }

    member this.MentionedNodes() : Set<string> =
        let mutable nodes = Set.empty
        let add(x) = nodes <- nodes.Add(x)
        let add_range(xs) = Seq.iter add xs

        add_range this.Locations.Keys
        add_range this.Distances.Keys
        for m in this.Midpoints do
            add m.Key
            for a,b in m.Value do
                add a; add b

        nodes

let mutable k = 
    {
        Locations = Dictionary<string, int * int>()
        Distances = Dictionary<string, Dictionary<string, int * int>>()
        Midpoints = Dictionary<string, Set<string * string>>()
    }

let MAGIC_NUMBER = 1024

let initial_facts() =
    let lines = File.ReadAllLines("input.txt") |> Array.except([""])

    for line in lines do
        let split = line.Trim().Split()
        match split.[2] with
        | "at" ->
            let coords = split.[3].Split(',')
            k.AssertLocation(split.[0], MAGIC_NUMBER * int coords.[0], MAGIC_NUMBER * int coords.[1])
        | "between" ->
            k.AssertMidpoint(split.[0], split.[3], split.[5]) |> ignore
        | _ ->
            let rel_coords = split.[2].Replace("+","").Split(',')
            k.AssertDistance(split.[4], split.[0], MAGIC_NUMBER * int rel_coords.[0], MAGIC_NUMBER * int rel_coords.[1])


let deduce_all_distances() = 
    let mutable discovered = 0

    // if A -> B is known and B -> C is known, store A -> C
    for a in k.Distances.Keys.ToArray() do
        for b in k.DistancesFrom(a).Keys.ToArray() do
            for c in k.DistancesFrom(b).Keys.ToArray() do
                if not(k.DistancesFrom(a).ContainsKey(c)) then
                    let x1, y1 = k.Distances.[a].[b]
                    let x2, y2 = k.Distances.[b].[c]
                    k.AssertDistance(a, c, x1 + x2, y1 + y2)
                    discovered <- discovered + 1

    // if A -> B is known, store B -> A
    for a in k.Distances.Keys.ToArray() do
        for b in k.DistancesFrom(a).Keys.ToArray() do
            if not(k.DistancesFrom(b).ContainsKey(a)) then
                let dx, dy = k.Distances.[a].[b]
                k.AssertDistance(b, a, -dx, -dy)
                discovered <- discovered + 1

    // if A and B are known positionally, store A -> B
    let nodes = k.Locations.Keys.ToArray()
    for i = 0 to nodes.Length - 1 do
        for j = i + 1 to nodes.Length - 1 do
            let a = nodes.[i]
            let b = nodes.[j]
            if not(k.DistancesFrom(a).ContainsKey(b)) then
                let ax, ay = k.Locations.[a]
                let bx, by = k.Locations.[b]
                k.AssertDistance(a, b, bx - ax, by - ay)
                discovered <- discovered + 1

    // if M is midpoint(A, B) and we know A -> M, M -> B is the same
    for m in k.Midpoints.Keys.ToArray() do
        for a, b in k.Midpoints.[m] do
            if k.DistancesFrom(a).ContainsKey(m) && not(k.DistancesFrom(m).ContainsKey(b)) then
                let dx, dy = k.Distances.[a].[m]
                k.AssertDistance(m, b, dx, dy)
                discovered <- discovered + 1

    printfn "discovered %i new distances" discovered
    discovered <> 0

let deduce_all_locations() =
    let mutable discovered = 0

    // if A is known positionally and A -> B is known, store position of B
    for a in k.Distances.Keys.ToArray() do
        if k.Locations.ContainsKey(a) then
            for b in k.DistancesFrom(a).Keys.ToArray() do
                if not(k.Locations.ContainsKey(b)) then
                    let x, y = k.Locations.[a]
                    let dx, dy = k.Distances.[a].[b]
                    k.AssertLocation(b, x + dx, y + dy)
                    discovered <- discovered + 1

    for m in k.Midpoints.Keys.ToArray() do
        for a, b in k.Midpoints.[m] do
            // If M is midpoint(A, B) and A and B are known positionally, store position of M
            if not(k.Locations.ContainsKey(m)) && k.Locations.ContainsKey(a) && k.Locations.ContainsKey(b) then
                let ax, ay = k.Locations.[a]
                let bx, by = k.Locations.[b]
                k.AssertLocation(m, (ax + bx) / 2, (ay + by) / 2)
                discovered <- discovered + 1

            // ... ^^ ... but **A and M** are known positionally, store position of **B**
            elif not(k.Locations.ContainsKey(b)) && k.Locations.ContainsKey(a) && k.Locations.ContainsKey(m) then
                let ax, ay = k.Locations.[a]
                let mx, my = k.Locations.[m]
                let dx, dy = mx - ax, my - ay
                k.AssertLocation(b, ax + dx + dx, ay + dy + dy)
                discovered <- discovered + 1

            // ... ^^ ... but **B and M** are known positionally, store position of **A**
            elif not(k.Locations.ContainsKey(a)) && k.Locations.ContainsKey(b) && k.Locations.ContainsKey(m) then
                let bx, by = k.Locations.[b]
                let mx, my = k.Locations.[m]
                let dx, dy = mx - bx, my - by
                k.AssertLocation(a, bx + dx + dx, by + dy + dy)
                discovered <- discovered + 1

    printfn "discovered %i new locations" discovered
    discovered <> 0

// Compaction does not help with fact deduction, but it makes the database of facts smaller and faster to run the other steps on
// When A -> B = 0 (when A =/= B), compact the database by relabelling all instances of A and B with a combined A:B node
let compact() =
    match k.CompactionTarget() with
    | Some(a, b) -> 
        printfn "compacting %s = %s into one node" a b
        k <- k.Compact(a, b)
        true
    | None -> false

let advanced_deduction() =
    let reverse_lookup = Dictionary<string * string, Set<string>>()

    for m in k.Midpoints.Keys.ToArray() do
        let mps = k.Midpoints.[m].ToArray()

        for (a, b) in mps do
            if not(reverse_lookup.ContainsKey((a,b))) then
                reverse_lookup.[(a,b)] <- Set.empty
            reverse_lookup.[(a,b)] <- reverse_lookup.[(a,b)].Add(m)

        for i = 0 to mps.Length - 1 do
            for j = i + 1 to mps.Length - 1 do
                let (a1, b1) = mps.[i]
                let (a2, b2) = mps.[j]
                // if A is midpoint(X, Y) ^ A is midpoint(X, Z) then store Y -> Z = 0
                if a1 = a2 && b1 <> b2 then k.AssertDistance(b1, b2, 0, 0)
                elif a1 = b2 && b1 <> a2 then k.AssertDistance(b1, a2, 0, 0)
                elif b1 = b2 && a1 <> a2 then k.AssertDistance(a1, a2, 0, 0)
                elif b1 = a2 && a1 <> b2 then k.AssertDistance(a1, b2, 0, 0)
                // if M is midpoint(A, B) ^ M is midpoint(C, D) then A -> C = D -> B
                else
                    let a, b, c, d = a1, b1, a2, b2
                    printfn "%s is midpoint(%s,%s)" m a b
                    printfn "%s is midpoint(%s,%s)" m c d

                    let vec_equals(start1, end1, start2, end2) =
                        if not(k.DistancesFrom(start1).ContainsKey(end1)) && k.DistancesFrom(start2).ContainsKey(end2) then
                            let dx, dy = k.Distances[start2].[end2]
                            printfn "%s -> %s known, filling %s -> %s" start2 end2 start1 end1
                            k.AssertDistance(start1, end1, dx, dy)
                        elif k.DistancesFrom(start1).ContainsKey(end1) && not(k.DistancesFrom(start2).ContainsKey(end2)) then
                            let dx, dy = k.Distances[start1].[end1]
                            printfn "%s -> %s known, filling %s -> %s" start1 end1 start2 end2
                            k.AssertDistance(start2, end2, dx, dy)

                    vec_equals(a,d, c,b)
                    vec_equals(d,a, b,c)
                    vec_equals(a,c, d,b)
                    vec_equals(c,a, b,d)


    // if A is midpoint(X, Y) ^ B is midpoint(X, Y) then store A -> B = 0
    for r in reverse_lookup do
        let duplicates = r.Value.ToArray()
        for i = 0 to duplicates.Length - 1 do
            for j = 0 to duplicates.Length - 1 do
                let m1 = duplicates.[i]
                let m2 = duplicates.[j]
                k.AssertDistance(m1, m2, 0, 0)

    let mutable success = false
    while compact() do
        success <- true
    success

let social_deduction() = 
    let mutable discovered = 0

    let position_lookup = Dictionary<int * int, string>()
    for k in k.Locations do
        position_lookup.Add(k.Value, k.Key) // .Add will crash if there are uncompacted duplicates

    // for all A -> B, if exists a node C twice as far from A, declare that B is midpoint(A, C)
    for a in k.Distances.Keys do
        for b in k.DistancesFrom(a).Keys do
            if k.Locations.ContainsKey(a) && k.Locations.ContainsKey(b) then
                let ax, ay = k.Locations.[a]
                let bx, by = k.Locations.[b]
                let dx, dy = bx - ax, by - ay
                let cx, cy = ax + dx + dx, ay + dy + dy

                if position_lookup.ContainsKey((cx, cy)) then
                    let c = position_lookup.[(cx, cy)]
                    if k.AssertMidpoint(b, a, c) then
                        discovered <- discovered + 1

    // for all A -> B, look for an A -> C twice as far (even in relative space), declare that B is midpoint(A, C)
    for a in k.Distances.Keys do
        let dists = k.DistancesFrom(a).ToArray()
        for i = 0 to dists.Length - 1 do
            for j = 0 to dists.Length - 1 do
                let dx1, dy1 = dists.[i].Value
                let dx2, dy2 = dists.[j].Value
                if dx1 * 2 = dx2 && dy1 * 2 = dy2 then
                    let b = dists.[i].Key
                    let c = dists.[j].Key
                    if k.AssertMidpoint(b, a, c) then
                        discovered <- discovered + 1

    printfn "discovered %i midpoint rules" discovered
    discovered <> 0

let zeroes() =
    for a in k.MentionedNodes() do
        if not(k.DistancesFrom(a).ContainsKey(a)) then
            k.Distances.[a].[a] <- 0, 0

let try_stuff(processes: (unit -> bool) array) =
    let mutable something_did_something = true
    while something_did_something do
        something_did_something <- false
        for p in processes do
            while p() do
                something_did_something <- true
                k.Status()

initial_facts()
zeroes()
k.Status()
try_stuff([|deduce_all_distances; deduce_all_locations; compact; advanced_deduction; social_deduction|])

let mentioned = k.MentionedNodes().Count
printfn "%i unknown after compaction" (mentioned - k.Locations.Count)