open System.IO

let lines = File.ReadAllLines("input.txt") |> Array.except([""])

type Fact =
    | DistanceBetween of a: string * b: string * dx: int * dy: int
    | Midpoint of mid: string * a: string * b: string

let mutable known_locations : Map<string, (int * int)> = Map.empty
let facts = ResizeArray<Fact>()

for line in lines do
    let split = line.Trim().Split()
    match split.[2] with
    | "at" ->
        let coords = split.[3].Split(',')
        known_locations <- known_locations.Add(split.[0], (int coords.[0], int coords.[1]))
    | "between" ->
        facts.Add(Midpoint(split.[0], split.[3], split.[5]))
    | _ ->
        let rel_coords = split.[2].Replace("+","").Split(',')
        facts.Add(DistanceBetween(split.[4], split.[0], int rel_coords.[0], int rel_coords.[1]))

// Basic deduction from part 1
let level_1_pass() = 
    let mutable useful_pass = false
    let mutable i = 0
    while i < facts.Count do

        let fact_fully_used() =
            useful_pass <- true
            facts.RemoveAt(i)
            i <- i - 1

        match facts.[i] with
        | DistanceBetween(a, b, dx, dy) ->
            match known_locations.TryFind(a), known_locations.TryFind(b) with
            | Some(xa, ya), Some(xb, yb) -> fact_fully_used()
            | Some(xa, ya), None ->
                known_locations <- known_locations.Add(b, (xa + dx, ya + dy))
                fact_fully_used()
            | None, Some(xb, yb) ->
                known_locations <- known_locations.Add(a, (xb - dx, yb - dy))
                fact_fully_used()
            | None, None -> ()
        | Midpoint(mid, a, b) ->
            match known_locations.TryFind(mid), known_locations.TryFind(a), known_locations.TryFind(b) with
            | Some _, Some _, Some _ -> fact_fully_used()
            | None, Some(xa, ya), Some(xb, yb) ->
                known_locations <- known_locations.Add(mid, ((xb + xa) / 2, (yb + ya) / 2))
                fact_fully_used()
            | Some(xm, ym), None, Some(xb, yb) ->
                let dx = xm - xb
                let dy = ym - yb
                known_locations <- known_locations.Add(a, (xb + 2 * dx, yb + 2 * dy))
                fact_fully_used()
            | Some(xm, ym), Some(xa, ya), None ->
                let dx = xm - xa
                let dy = ym - ya
                known_locations <- known_locations.Add(b, (xa + 2 * dx, ya + 2 * dy))
                fact_fully_used()
            | _ -> ()

        i <- i + 1

    useful_pass


// Deductive reasoning:
// If A is the MP of X, Y and also of X, Z, then Y = Z
// If A is the MP of X, Y and B is the MP of X, Y, then A = B
// If A->B is known and A->C is known then B->C is known
let level_2_pass() =
    let mutable useful_pass = false

    let mutable distance_to: Map<string, Map<string, int * int>> = Map.empty
    let add_rel (a: string, b: string, dx: int, dy: int) : unit =
        if distance_to.ContainsKey(a) then
            distance_to <- distance_to.Add(a, distance_to.[a].Add(b, (dx, dy)))
        else
            distance_to <- distance_to.Add(a, Map.empty.Add(b, (dx, dy)))

    let mutable midpoints: Map<string, Set<string * string>> = Map.empty
    let add_mid (x: string, a: string, b: string) : unit =
        if midpoints.ContainsKey(x) then
            midpoints <- midpoints.Add(x, midpoints.[x].Add((a, b)))
        else
            midpoints <- midpoints.Add(x, Set.singleton((a, b)))

    let mutable midpoints_rev : Map<string * string, Set<string>> = Map.empty
    let add_mid_rev (x: string, a: string, b: string) : unit =
        if midpoints_rev.ContainsKey((a, b)) then
            midpoints_rev <- midpoints_rev.Add((a, b), midpoints_rev.[(a, b)].Add(x))
        else
            midpoints_rev <- midpoints_rev.Add((a, b), Set.singleton(x))

    for fact in facts do

        match fact with
        | DistanceBetween(a, b, dx, dy) ->
            add_rel(a, b, dx, dy)
            add_rel(b, a, -dx, -dy)
        | Midpoint(x, a, b) -> 
            add_mid(x, a, b)
            add_mid_rev(x, a, b)

    for x in distance_to.Keys do
        if distance_to.[x].Count > 1 then
            let distances = distance_to.[x] |> Map.toArray
            for i in 0 .. distances.Length - 1 do
                for j in i + 1 .. distances.Length - 1 do
                    let (a, (dx1, dy1)) = distances.[i]
                    let (b, (dx2, dy2)) = distances.[j]
                    if not (distance_to.[a].ContainsKey(b)) then
                        let new_fact = DistanceBetween(a, b, dx2 - dx1, dy2 - dy1)
                        facts.Add(new_fact)
                        useful_pass <- true

    for x in midpoints do
        if x.Value.Count > 1 then
            let pairs = midpoints.[x.Key] |> Set.toArray
            for i in 0 .. pairs.Length - 1 do
                for j in i + 1 .. pairs.Length - 1 do
                    let (a, b) = pairs.[i]
                    let (c, d) = pairs.[j]

                    let they_are_equal(x, y) =
                        if not(distance_to.ContainsKey(x)) ||not (distance_to.[x].ContainsKey(y)) then
                            let new_fact = DistanceBetween(x, y, 0, 0)
                            facts.Add(new_fact)
                            useful_pass <- true

                    if a = c && b <> d then they_are_equal(b, d)
                    if a = d && b <> c then they_are_equal(b, c)
                    if b = c && a <> d then they_are_equal(a, d)
                    if b = d && a <> c then they_are_equal(a, c)

    for x in midpoints_rev do
        if x.Value.Count > 1 then
            let mids = midpoints_rev.[x.Key] |> Set.toArray
            for i in 0 .. mids.Length - 1 do
                for j in i + 1 .. mids.Length - 1 do
                    let (x, y) = (mids.[i], mids.[j])
                    if not(distance_to.ContainsKey(x)) || not(distance_to.[x].ContainsKey(y)) then
                        let new_fact = DistanceBetween(x, y, 0, 0)
                        facts.Add(new_fact)
                        useful_pass <- true

    useful_pass

let compact_duplicates() =

    let compact_duplicate(a: string, b: string) =
        let new_facts = ResizeArray<Fact>()
        let merged = a + "-" + b
        let c(s: string) = if s = a then merged elif s = b then merged else s

        for fact in facts do
            match fact with
            | DistanceBetween(x, y, dx, dy) ->
                new_facts.Add(DistanceBetween(c(x), c(y), dx, dy))
            | Midpoint(mid, x, y) ->
                new_facts.Add(Midpoint(c(mid), c(x), c(y)))

        if known_locations.ContainsKey(a) then
            known_locations <- known_locations.Add(merged, known_locations.[a])
        elif known_locations.ContainsKey(b) then
            known_locations <- known_locations.Add(merged, known_locations.[b])

        facts.Clear()
        facts.AddRange(new_facts |> Seq.distinct |> Seq.sort)

    let find() =
        facts 
        |> Seq.tryPick(
            function
            | DistanceBetween(a, b, 0, 0) ->
                facts.Remove(DistanceBetween(a, b, 0, 0)) |> ignore
                Some(a, b)
            | _ -> None
        )

    let mutable found = find()
    while found.IsSome do
        let (a, b) = found.Value
        compact_duplicate(a, b)
        found <- find()

while level_2_pass() do ()
printfn "We know %d points for sure, %i facts remaining to use" known_locations.Count facts.Count

while level_1_pass() do ()
printfn "We know %d points for sure, %i facts remaining to use" known_locations.Count facts.Count

compact_duplicates()

let unknowns(facts: Fact seq) = 
    let mutable mentioned_by_remaining_facts = Set.empty
    for fact in facts do
        match fact with
        | DistanceBetween(a, b, dx, dy) ->
            mentioned_by_remaining_facts <- mentioned_by_remaining_facts.Add(a).Add(b)
        | Midpoint(mid, a, b) ->
            mentioned_by_remaining_facts <- mentioned_by_remaining_facts.Add(mid).Add(a).Add(b)

    mentioned_by_remaining_facts

let mentions(id: string) =
    let mutable mentions = Set.empty
    for fact in facts do
        match fact with
        | DistanceBetween(a, b, dx, dy) ->
            if a = id || b = id then
                mentions <- mentions.Add(fact)
        | Midpoint(mid, a, b) ->
            if mid = id || a = id || b = id then
                mentions <- mentions.Add(fact)
    mentions
        
let mutable ids_seen : Set<string> = Set.empty
let mutable mentions_followed : Set<Fact> = Set.empty
let look_at(id: string) : string array =
    if ids_seen.Contains(id) then
        [||]
    else

    ids_seen <- ids_seen.Add(id)
    if known_locations.ContainsKey(id) then
        printfn "%s is @(%d, %d)" id (fst known_locations.[id]) (snd known_locations.[id])
        [||]
    else
        let mentioned = mentions(id)
        for fact in (Seq.except mentions_followed mentioned) do
            match fact with
            | DistanceBetween(a, b, dx, dy) ->
                printfn "%s is (%d, %d)+%s" a dx dy b
            | Midpoint(mid, a, b) ->
                printfn "%s -> %s <- %s" a mid b
        mentions_followed <- mentions_followed |> Set.fold (fun x v -> Set.add v x) mentioned
        unknowns(mentioned) |> Seq.except ids_seen |> Array.ofSeq

let mutable state = [|"X"|]
while state.Length > 0 do
    printfn "---------"
    state <- Array.collect look_at state