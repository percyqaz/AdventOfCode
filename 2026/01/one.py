import sqlite3

# Creates an in-memory database with no on-disk file, when the connection is closed the database is gone
db = sqlite3.connect(":memory:")
cur = db.cursor()

# Insert our input data as a table named `data`
cur.execute("CREATE TABLE data(n NUMBER);")

for line in open("input.txt").read().replace("\r","").split("\n"):
    cur.execute("INSERT INTO data VALUES(" + line + ");")
    
# Ask the SQLITE engine to solve the puzzle
# SQLITE does not have a PRODUCT() function, so check out this EXP SUM LN hack that is included in python's standard build of it
res = cur.execute("""
    SELECT EXP(SUM(LN(n))) AS product
        FROM (
            SELECT n, COUNT(*) AS COUNT
            FROM data
            GROUP BY n
            ORDER BY count DESC
            LIMIT 3
        );
""")
print(int(round(res.fetchone()[0], 0)))