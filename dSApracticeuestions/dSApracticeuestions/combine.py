import os

base_dir = r"e:\Vky\DSA\dSApracticeuestions\dSApracticeuestions"
parts = ["doc_part1.md", "doc_part2.md", "doc_part3.md", "doc_part4.md", "doc_part5.md", "doc_part6.md"]
out_file = os.path.join(base_dir, "dsa_documentation.md")

with open(out_file, "w", encoding="utf-8") as outfile:
    for idx, part in enumerate(parts):
        filepath = os.path.join(base_dir, part)
        with open(filepath, "r", encoding="utf-8") as infile:
            content = infile.read()
            outfile.write(content)
            if not content.endswith("\n"):
                outfile.write("\n")
            if idx < len(parts) - 1:
                outfile.write("\n---\n\n")

# Delete the parts and temporary parser files
files_to_delete = parts + ["temp_parse.py", "all_problems_code.txt"]
for filename in files_to_delete:
    filepath = os.path.join(base_dir, filename)
    if os.path.exists(filepath):
        try:
            os.remove(filepath)
        except Exception as e:
            print(f"Error removing {filename}: {e}")

print("Successfully combined files and cleaned up workspace.")
