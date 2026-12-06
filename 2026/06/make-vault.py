for source, targets in [line.split("-") for line in open("input.txt").read().split("\n")]:
    file = open("vault/" + source + ".md", "w+")
    file.write("\n".join(["[[" + n + "]]" for n in targets.split(",")]))
    file.close()
