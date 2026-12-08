# AI generated slop solver
def solve_for(equations, variable, eps=1e-10) -> str | complex :
    """
    equations: list of (coefficient_dict, rhs)
    Example: [({"x": 2, "y": 1}, 5)]

    Returns (status, value):
      ("unique", value)      if the requested variable has one determined value
      ("underdetermined", None) if it can vary across solutions
      ("inconsistent", None) if the equations have no solution
    """
    variables = sorted({
        name
        for coefficients, _ in equations
        for name in coefficients
    })

    if variable not in variables:
        return "underdetermined"

    # Build an augmented matrix: one column per variable, plus the RHS.
    matrix = []
    for coefficients, rhs in equations:
        row = [coefficients.get(name, 0) for name in variables]
        row.append(rhs)
        matrix.append(row)

    rows = len(matrix)
    cols = len(variables)
    pivot_row = 0
    pivot_columns = []

    # Convert the matrix to reduced row-echelon form.
    for col in range(cols):
        # Find a usable pivot at or below pivot_row.
        best = max(range(pivot_row, rows), key=lambda r: abs(matrix[r][col]),
                   default=pivot_row)

        if pivot_row >= rows or abs(matrix[best][col]) < eps:
            continue

        matrix[pivot_row], matrix[best] = matrix[best], matrix[pivot_row]

        pivot = matrix[pivot_row][col]
        matrix[pivot_row] = [value / pivot for value in matrix[pivot_row]]

        for r in range(rows):
            if r != pivot_row:
                factor = matrix[r][col]
                if abs(factor) >= eps:
                    matrix[r] = [
                        matrix[r][j] - factor * matrix[pivot_row][j]
                        for j in range(cols + 1)
                    ]

        pivot_columns.append(col)
        pivot_row += 1

        if pivot_row == rows:
            break

    # A zero-coefficient row with a nonzero RHS means no solution.
    for row in matrix:
        if all(abs(row[col]) < eps for col in range(cols)) and abs(row[cols]) >= eps:
            return "inconsistent"

    target_col = variables.index(variable)

    # If the target isn't a pivot variable, it is free to vary.
    if target_col not in pivot_columns:
        return "underdetermined"

    target_row = pivot_columns.index(target_col)

    # In RREF, the target is unique only if its row doesn't depend on
    # any free variable.
    free_columns = [col for col in range(cols) if col not in pivot_columns]
    if any(abs(matrix[target_row][col]) >= eps for col in free_columns):
        return "inconsistent"

    return matrix[target_row][cols]

equations = []

for line in open("input.txt"):
    match line.split():
        case a,_,"at",coords:
            equations.append(({a: 1}, complex(*eval(coords))))
        case m,_,"between",a,_,b:
            equations.append(({m: 1, a: -0.5, b: -0.5}, complex(0)))
        case a,_,relative,_,b:
            equations.append(({a: 1, b: -1}, complex(*eval(relative))))

soln = solve_for(equations, "X")
print(int(soln.real), int(soln.imag))