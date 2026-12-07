open System.IO

let lines = File.ReadAllLines("input.txt") |> Array.except([""])

type Location =
    | Known of x: int * y: int
    | Relative of x: int * y: int * to_location: string
    | Between of a: string * b: string

let mutable locations : Map<string, Location> = Map.empty

let rec where(id: string) : int * int =
    match locations.[id] with
    | Known(x, y) -> x, y
    | Relative(x, y, to_location) ->
        let loc_x, loc_y = where(to_location)
        let known_location = (loc_x + x, loc_y + y)
        locations <- locations.Add(id, Known known_location)
        known_location
    | Between(a, b) ->
        let a_x, a_y = where(a)
        let b_x, b_y = where(b)
        let known_location = (a_x + b_x) / 2, (a_y + b_y) / 2
        locations <-locations.Add(id, Known known_location)
        known_location

for line in lines do
    let split = line.Split()
    let loc =
        match split.[2] with
        | "at" ->
            let coords = split.[3].Split(',')
            Known(int coords.[0], int coords.[1])
        | "between" ->
            Between(split.[3], split.[5])
        | _ ->
            let rel_coords = split.[2].Replace("+","").Split(',')
            Relative(int rel_coords.[0], int rel_coords.[1], split.[4])
    locations <- locations.Add(split.[0], loc)

printfn "%A" (where("SHOVEL"))

