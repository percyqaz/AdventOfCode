readFile(Lines) :-
    open('input.txt', read, File),
    read_lines(File, Lines),
    close(File).

read_lines(File, Lines) :-
    (   at_end_of_stream(File)
    ->  Lines = []
    ;   read_line(File, Chars),
        Lines = [Chars|Rest],
        read_lines(File, Rest)
    ).

read_line(File, Chars) :-
    get_char(File, Char),
    read_line_chars(Char, File, Chars).

read_line_chars('\n', _, []) :-
    !.
read_line_chars(end_of_file, _, []) :-
    !.
read_line_chars(Char, File, [Char|Rest]) :-
    get_char(File, Next),
    read_line_chars(Next, File, Rest).
	
:-dynamic(tree/2).

load_trees :-
    readFile(Lines),
    retractall(tree(_, _)),
    index_rows(Lines, 0).

index_rows([], _).
index_rows([Row|Rows], Y) :-
    index_columns(Row, 0, Y),
    Y1 is Y + 1,
    index_rows(Rows, Y1).

index_columns([], _, _).
index_columns([Char|Chars], X, Y) :-
    (   Char == '#'
    ->  assertz(tree(X, Y))
    ;   true
    ),
    X1 is X + 1,
    index_columns(Chars, X1, Y).
	
square_corners(X, Y, X2, Y2, X3, Y3, X4, Y4) :-
    tree(X, Y),
	tree(X2, Y2),
	
	A is X2 - X,
	B is Y2 - Y,
	(A =\= 0 ; B =\= 0),
	
	X3 is X + A - B,
	Y3 is Y + A + B,
	X4 is X - B,
	Y4 is Y + A,
	
    tree(X3, Y3),
    tree(X4, Y4).
	
main :-
    load_trees,
    findall((X, Y, X2, Y2, X3, Y3, X4, Y4), square_corners(X, Y, X2, Y2, X3, Y3, X4, Y4), All),
    sort(All, Unique),
    length(Unique, Count),
	Fixed is Count / 4,
    print(Fixed).