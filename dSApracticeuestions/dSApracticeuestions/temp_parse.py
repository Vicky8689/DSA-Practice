import os

base_dir = r"e:\Vky\DSA\dSApracticeuestions\dSApracticeuestions"
subdirs = [
    "NewSeries(Java)",
    "L_38PhoneKeyPad(Recursion)",
    "L_39PermutationofString",
    "L_44LinkedList",
    "L34_Recursion",
    "L37_SubsetAndSubSequence",
    "L_54stack"
]
out_file = os.path.join(base_dir, "all_problems_code.txt")

with open(out_file, "w", encoding="utf-8") as outfile:
    for sdir in subdirs:
        dir_path = os.path.join(base_dir, sdir)
        if not os.path.exists(dir_path):
            continue
        files = sorted(os.listdir(dir_path))
        for filename in files:
            if filename.endswith(".cs"):
                filepath = os.path.join(dir_path, filename)
                outfile.write(f"\n=========================================\n")
                outfile.write(f"DIR: {sdir} | FILE: {filename}\n")
                outfile.write(f"=========================================\n")
                with open(filepath, "r", encoding="utf-8") as infile:
                    outfile.write(infile.read())
                outfile.write("\n")

print(f"Concatenated directories into {out_file}")
