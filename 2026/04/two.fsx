open System.IO

let input = File.ReadAllText("input.txt")

let does_stride_work(line: string, stride: int) : bool =
    let mutable start = 0
    let mutable failed = false
    while start < stride do
        let mutable must_match = '?'
        let mutable current = start
        while current < line.Length do
            let char = line.[current]
            if char <> '?' then
                if must_match = '?' then
                    must_match <- char
                elif must_match <> char then
                    failed <- true
                    // break both loops
                    current <- line.Length
                    start <- stride
            current <- current + stride
        start <- start + 1
    not failed

let find_stride(line: string) : int =
    let mutable found = false
    let mutable stride = 1
    while stride < line.Length && not found do
        if does_stride_work(line, stride) then
            found <- true
        else
            stride <- stride + 1
    stride

input.Replace("\r","").Replace("\n","")
|> find_stride
|> printfn "%i"
