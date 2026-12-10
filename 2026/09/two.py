network = -1
network_alias = {}
def cell(): 
    global network
    return { "possible": "dlru", "required": "", "symbol": ".", "network": (network := network + 1) }
    
data = open("input.txt").read().replace("\r","").split("\n")
grid = [[ cell() for _ in range(len(data[0]) + 2) ] for _ in range(len(data) + 2)]
queue = []

def rev(direction):
    match direction:
        case "d": return "u"
        case "u": return "d"
        case "l": return "r"
        case "r": return "l"
        
def move(direction, x, y):
    match direction:
        case "d": return (x, y+1)
        case "u": return (x, y-1)
        case "l": return (x-1, y)
        case "r": return (x+1, y)
    
def require(direction, x, y):
    x2, y2 = move(direction, x, y)
    net_a = grid[y][x]["network"]
    while net_a in network_alias: net_a = network_alias[net_a]
    net_b = grid[y2][x2]["network"]
    while net_b in network_alias: net_b = network_alias[net_b]
    if net_a != net_b:
        joined_network = min(net_a, net_b)
        network_alias[max(net_a, net_b)] = joined_network
        grid[y][x]["network"] = grid[y2][x2]["network"] = joined_network
    
    if direction in grid[y][x]["required"]: return
    grid[y][x]["required"] += direction
    if len(grid[y][x]["required"]) == 2 and grid[y][x]["symbol"] == ".":
        queue.append((grid[y][x]["required"], x, y))
        
def block(direction, x, y):
    if y < 0 or y >= len(grid) or x < 0 or x >= len(grid[y]): return
    v = grid[y][x]["possible"].replace(direction, "")
    grid[y][x]["possible"] = v
    if len(v) == 2 and grid[y][x]["symbol"] == ".":
        queue.append((v, x, y))
        
def deduce(v, x, y):
    if y < 0 or y >= len(grid) or x < 0 or x >= len(grid[y]): return
    if v != grid[y][x]["required"] and v != grid[y][x]["possible"]: return
    
    match v:
        case "ud" | "du": place_symbol("|", x, y)
        case "ul" | "lu": place_symbol("J", x, y)
        case "ur" | "ru": place_symbol("L", x, y)
        case "ld" | "dl": place_symbol("7", x, y)
        case "rd" | "dr": place_symbol("F", x, y)
        case "rl" | "lr": place_symbol("-", x, y)
    
def place_symbol(s, x, y):
    cell = grid[y][x]
    cell["symbol"] = s
    
    match s:
        case "#": cell["possible"] = cell["required"] = ""
        case "|": cell["possible"] = cell["required"] = "du"
        case "J": cell["possible"] = cell["required"] = "lu"
        case "L": cell["possible"] = cell["required"] = "ru"
        case "7": cell["possible"] = cell["required"] = "dl"
        case "F": cell["possible"] = cell["required"] = "dr"
        case "-": cell["possible"] = cell["required"] = "lr"
        
    for direction in "dlru":
        x2, y2 = move(direction, x, y)
        if direction in cell["required"]:
            require(rev(direction), x2, y2)
        else:
            block(rev(direction), x2, y2)
    
def display(f = lambda cell: cell["symbol"]):
    for line in grid:
        print("".join([f(cell) for cell in line]))
    
def display_window(cx, cy, f = lambda cell: cell["symbol"]):
    for y in range(len(grid)):
        if abs(cy - y) < 10:
            for x in range(len(grid[0])):
                if abs(x - cx) < 10:
                    print(f(grid[y][x]), end="")
            print()
        
def score():
    sum = 0
    for y in range(len(grid) - 2):
        for x in range(len(grid[0]) - 2):
            base = 0
            match grid[y+1][x+1]["symbol"]:
                case "|": base = 2
                case "-": base = 3
                case "F": base = 5
                case "7": base = 7
                case "L": base = 11
                case "J": base = 13
            mult = 1 + y + x * 1000
            sum += mult * base
    return sum
    
def color_network(n):
    rgb = (n * 3 * 3172653) & 0xFFFFFF
    parts = [127 + (rgb & 0xFF0000) >> 17, 255, rgb & 0xFF]
    match n % 3:
        case 0: return parts
        case 1: return [parts[1], parts[2], parts[0]]
        case 2: return [parts[2], parts[0], parts[1]]
        
def format_cell(cell):
    while cell["network"] in network_alias: cell["network"] = network_alias[cell["network"]]
    if cell["symbol"] in ".#": return cell["symbol"]
    r,g,b = color_network(cell["network"])
    return "\u001b[38;2;%i;%i;%im" % (r,g,b) + cell["symbol"] + "\u001b[39m"
    
def first_empty():
    for y in range(len(grid)):
        for x in range(len(grid[0])):
            if grid[y][x]["symbol"] == ".":
                return x, y, grid[y][x]
        
for x in range(len(grid[0])):
    place_symbol("#", x, 0)
    place_symbol("#", x, len(grid) - 1)
for y in range(len(data)):
    place_symbol("#", 0, y+1)
    place_symbol("#", len(grid)-1, y+1)
    
for y in range(len(data)):
    for x in range(len(data[y])):
        s = data[y][x]
        if s != ".": place_symbol(s, x+1, y+1)
    
loop = True
while loop:
    while queue:
        v, x, y = queue.pop(0)
        deduce(v, x, y)
    display(format_cell)
    
    loop = False
    for y in range(len(grid)):
        for x in range(len(grid[0])):
            if grid[y][x]["symbol"] == ".":
                
                for direction in "dlru":
                    x2, y2 = move(direction, x, y)
                    if grid[y2][x2]["symbol"] == "." and grid[y2][x2]["network"] == grid[y][x]["network"]:
                        block(direction, x, y)
                        loop = True
    
print(score())