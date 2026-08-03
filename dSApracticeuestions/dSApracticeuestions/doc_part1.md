# Data Structures & Algorithms (DSA) C# Solutions Documentation

Welcome to the comprehensive, beginner-friendly, and interview-ready documentation for the C# Data Structures and Algorithms (DSA) project. This documentation explains each problem, its intuition, approach, dry run, and complexities without showing the source code, adhering to strict styling and pedagogical standards.

## Table of Contents
1. [L_31: Missing Element of an Array](#l_31-missing-element-of-an-array)
2. [L_32: Maximum Subarray Sum (Kadane's Algorithm)](#l_32-maximum-subarray-sum-kadanes-algorithm)
3. [L_32: Maximum Subarray Sum (Brute Force)](#l_32-maximum-subarray-sum-brute-force)
4. [L_33: Sum of Each Row in 2D Array](#l_33-sum-of-each-row-in-2d-array)
5. [L_33: Print 2D Array in Wave Form](#l_33-print-2d-array-in-wave-form)
6. [L_33: Transpose of a Matrix](#l_33-transpose-of-a-matrix)
7. [L_34: Rotate Matrix by 90 Degrees Clockwise](#l_34-rotate-matrix-by-90-degrees-clockwise)
8. [L_34: Spiral Print of a Matrix](#l_34-spiral-print-of-a-matrix)
9. [L_35: Selection Sort](#l_35-selection-sort)
10. [L_35: Bubble Sort](#l_35-bubble-sort)

---

## L_31: Missing Element of an Array

### Problem Name
Missing Element of Array with Duplicates (1 to N)

### Problem Statement
Given an array of size $N$ containing elements from range $1$ to $N$ (inclusive), where some numbers are duplicated and others are missing. Find all the missing elements in the range $1$ to $N$.
- **Input:** An integer array of size $N$, and an optimization flag `isOptimize`.
- **Output:** A list of integers representing all the missing elements.

### Intuition
Since all the elements are in the range $[1, N]$, we can treat each element's value as an index in the array itself (after shifting by -1 for 0-based indexing). By visiting the index corresponding to each element and marking the value at that index as negative, we can keep track of which numbers have been seen. Any index that remains positive at the end corresponds to a number that was never encountered (missing number).

### Approach
- **Optimized Approach (In-place negation):**
  1. Traverse the array from index $0$ to $N-1$.
  2. For each element, find its absolute value and subtract 1 to get the target index: `index = abs(arr[i]) - 1`.
  3. If the value at `arr[index]` is positive, negate it by multiplying by -1.
  4. Traverse the array a second time. If `arr[i]` is positive, it means the number `i + 1` was never visited. Add `i + 1` to the missing list.
- **Brute Force Approach:**
  1. Iterate $i$ from 1 to $N$.
  2. For each $i$, search the entire array. If $i$ is not found, add it to the missing list.

### Step-by-Step Algorithm (Optimized)
1. Initialize an empty list `anslist`.
2. Loop $i$ from 0 to $N-1$:
   - Set `index = Math.Abs(arr[i]) - 1`.
   - If `arr[index] >= 0`, set `arr[index] = -arr[index]`.
3. Loop $i$ from 0 to $N-1$:
   - If `arr[i] >= 0`, append `i + 1` to `anslist`.
4. Return `anslist`.

### Dry Run
Input: `arr = [4, 5, 3, 2, 4]`, $N = 5$.
- **Step 1:** $i = 0$. Value = 4. `index = 4 - 1 = 3`. `arr[3] = 2` (positive). Negate: `arr[3] = -2`. Array becomes `[4, 5, 3, -2, 4]`.
- **Step 2:** $i = 1$. Value = 5. `index = 5 - 1 = 4`. `arr[4] = 4` (positive). Negate: `arr[4] = -4`. Array becomes `[4, 5, 3, -2, -4]`.
- **Step 3:** $i = 2$. Value = 3. `index = 3 - 1 = 2`. `arr[2] = 3` (positive). Negate: `arr[2] = -3`. Array becomes `[4, 5, -3, -2, -4]`.
- **Step 4:** $i = 3$. Value = $|-2| = 2$. `index = 2 - 1 = 1`. `arr[1] = 5` (positive). Negate: `arr[1] = -5`. Array becomes `[4, -5, -3, -2, -4]`.
- **Step 5:** $i = 4$. Value = $|-4| = 4$. `index = 4 - 1 = 3`. `arr[3] = -2` (negative). Do nothing.
- **Second Pass:**
  - $i = 0$: `arr[0] = 4` (positive) $\rightarrow$ Add `1` to `anslist`.
  - $i = 1$: `arr[1] = -5` (negative) $\rightarrow$ Skip.
  - $i = 2$: `arr[2] = -3` (negative) $\rightarrow$ Skip.
  - $i = 3$: `arr[3] = -2` (negative) $\rightarrow$ Skip.
  - $i = 4$: `arr[4] = -4` (negative) $\rightarrow$ Skip.
- **Output:** `[1]`

### Time Complexity
- **Optimized:** $O(N)$ because we traverse the array of size $N$ twice.
- **Brute Force:** $O(N^2)$ due to nested search loops.

### Space Complexity
- **Optimized:** $O(1)$ auxiliary space as we modify the array in-place.
- **Brute Force:** $O(1)$ auxiliary space.

### Edge Cases
- All elements are unique and present (no missing numbers).
- Elements are all identical (e.g., all 1s).
- Array size $N = 1$.

### Pattern
Arrays

### Difficulty
Easy

### Interview Tips
- Mention that this in-place tagging technique modifies the input. If modifying input is not allowed, ask if a boolean array/HashSet is acceptable (which takes $O(N)$ space).
- Follow up: Can we find the duplicates using the same logic? Yes, duplicate values will map to indices that are already negative.

---

## L_32: Maximum Subarray Sum (Kadane's Algorithm)

### Problem Name
Maximum Subarray Sum (Kadane's Algorithm)

### Problem Statement
Given an integer array `arr`, find the contiguous subarray (containing at least one number) which has the largest sum and print the sum.
- **Input:** An array of integers `arr`.
- **Output:** Prints the maximum sum of a contiguous subarray.

### Intuition
If we are traversing the array and adding elements to a running sum, any negative running sum will only decrease the sum of any subsequent subarray. Therefore, if the running sum drops below zero, it is always optimal to reset it to zero and start a new subarray from the next element.

### Approach
1. Keep two variables: `max_Sum` to store the overall maximum sum found so far, and `sum` to store the running sum of the current subarray.
2. Initialize `max_Sum` to a very small integer (`int.MinValue`) and `sum` to 0.
3. Traverse the array:
   - Add the current element to `sum`.
   - Update `max_Sum` if `sum > max_Sum`.
   - If `sum` becomes negative, reset it to 0.

### Step-by-Step Algorithm
1. Set `max_Sum = int.MinValue` and `sum = 0`.
2. For each element $x$ in `arr`:
   - `sum = sum + x`
   - If `sum > max_Sum`, then `max_Sum = sum`.
   - If `sum < 0`, then `sum = 0`.
3. Print `max_Sum`.

### Dry Run
Input: `arr = [-2, 1, -3, 4, -1, 2, 1, -5, 4]`
- **i = 0:** `sum = -2`. `max_Sum = -2`. Since `sum < 0`, reset `sum = 0`.
- **i = 1:** `sum = 1`. `max_Sum = max(-2, 1) = 1`.
- **i = 2:** `sum = 1 + (-3) = -2`. `max_Sum = 1`. Since `sum < 0`, reset `sum = 0`.
- **i = 3:** `sum = 4`. `max_Sum = max(1, 4) = 4`.
- **i = 4:** `sum = 4 + (-1) = 3`. `max_Sum = 4`.
- **i = 5:** `sum = 3 + 2 = 5`. `max_Sum = max(4, 5) = 5`.
- **i = 6:** `sum = 5 + 1 = 6`. `max_Sum = max(5, 6) = 6`.
- **i = 7:** `sum = 6 + (-5) = 1`. `max_Sum = 6`.
- **i = 8:** `sum = 1 + 4 = 5`. `max_Sum = 6`.
- **Output:** `6` (Subarray is `[4, -1, 2, 1]`)

### Time Complexity
$O(N)$ where $N$ is the number of elements in the array. We make a single pass through the array.

### Space Complexity
$O(1)$ as we only use a few state variables.

### Edge Cases
- All negative numbers in the array. The algorithm correctly returns the largest single negative element because `max_Sum` is updated before the negative reset.
- Array with a single element.

### Pattern
Greedy / Arrays

### Difficulty
Medium

### Interview Tips
- Follow-up: How do you return the actual subarray elements, not just the sum?
  - Keep track of the starting and ending indices of the subarray by updating a temporary start index whenever `sum` resets, and recording the start/end indices whenever `max_Sum` is updated.

---

## L_32: Maximum Subarray Sum (Brute Force)

### Problem Name
Maximum Subarray Sum ($O(N^2)$ Approach)

### Problem Statement
Given an integer array `arr`, find the maximum sum of a contiguous subarray by evaluating all possible subarrays.
- **Input:** An array of integers `arr`.
- **Output:** Prints the maximum subarray sum.

### Intuition
To find the maximum subarray sum, we can check the sum of every possible subarray. A subarray is defined by its starting index $i$ and ending index $j$. By computing the sum for all pairs $(i, j)$ where $i \le j$, we can find the maximum.

### Approach
1. Initialize `max` to the first element `arr[0]`.
2. Use an outer loop running from $i = 0$ to $N-1$ to represent the start of the subarray.
3. For each start position $i$, initialize `currentSum = arr[i]`.
4. Use an inner loop running from $j = i+1$ to $N-1$ to represent the end of the subarray.
5. In each iteration of the inner loop, add `arr[j]` to `currentSum` and update `max` if `currentSum > max`.

### Step-by-Step Algorithm
1. Initialize `max = arr[0]`.
2. Loop $i$ from 0 to $N-1$:
   - Set `currentSum = arr[i]`.
   - Loop $j$ from $i+1$ to $N-1$:
     - `currentSum = currentSum + arr[j]`.
     - If `currentSum > max`, set `max = currentSum`.
3. Print `max`.

### Dry Run
Input: `arr = [-2, 1, -3]`
- **i = 0:** `currentSum = -2`.
  - $j = 1$: `currentSum = -2 + 1 = -1`. `max = max(-2, -1) = -1`.
  - $j = 2$: `currentSum = -1 + (-3) = -4`. `max = -1`.
- **i = 1:** `currentSum = 1`.
  - $j = 2$: `currentSum = 1 + (-3) = -2`. `max = max(-1, 1) = 1`.
- **i = 2:** Outer loop finishes.
- **Output:** `1`

### Time Complexity
$O(N^2)$ because of the nested loops checking all subarrays.

### Space Complexity
$O(1)$ as we only use primitive integer variables for the sums and loops.

### Edge Cases
- Single element array.
- All positive elements (entire array sum will be the maximum).

### Pattern
Arrays

### Difficulty
Easy

### Interview Tips
- This brute force solution is a great starting point in an interview to demonstrate understanding before optimizing to Kadane's $O(N)$ algorithm.

---

## L_33: Sum of Each Row in 2D Array

### Problem Name
Row-wise Sum of a 2D Matrix

### Problem Statement
Given a 2D matrix (represented as a jagged array `int[][]`), compute the sum of elements for each row and print or return the results.
- **Input:** A 2D integer array `arr`.
- **Output:** Prints/returns an array containing the sum of each row.

### Intuition
To find the sum of each row, we must traverse the matrix row by row. For each row, we sum up all its columns and store the result.

### Approach
1. Find the number of rows $R$ and columns $C$.
2. Loop through each row from $0$ to $R-1$.
3. For each row, initialize a running `sum = 0`.
4. Traverse all columns in that row, adding each cell's value to `sum`.
5. Store the `sum` in a list and proceed to the next row.

### Step-by-Step Algorithm
1. Initialize an empty list `ans`.
2. Get `rL = arr.Length` and `cL = arr[0].Length`.
3. For each `row` from 0 to `rL - 1`:
   - Initialize `sum = 0`.
   - For each `col` from 0 to `cL - 1`:
     - `sum = sum + arr[row][col]`.
   - Append `sum` to `ans`.
4. Print the array format of `ans`.

### Dry Run
Input: `arr = [[1, 2, 3], [4, 5, 6], [7, 8, 9]]`
- **row = 0:** `sum = 1 + 2 + 3 = 6`. `ans = [6]`.
- **row = 1:** `sum = 4 + 5 + 6 = 15`. `ans = [6, 15]`.
- **row = 2:** `sum = 7 + 8 + 9 = 24`. `ans = [6, 15, 24]`.
- **Output:** `[6, 15, 24]`

### Time Complexity
$O(R \times C)$ where $R$ is the number of rows and $C$ is the number of columns, because we visit every cell in the matrix exactly once.

### Space Complexity
$O(R)$ to store the sums of the $R$ rows.

### Edge Cases
- Jagged matrix (rows with different column lengths).
- Empty matrix or single row matrix.

### Pattern
Matrix / 2D Arrays

### Difficulty
Easy

### Interview Tips
- Always check if the input matrix can be jagged in C# (i.e., different row lengths). If so, use `arr[row].Length` instead of assuming a constant column size.

---

## L_33: Print 2D Array in Wave Form

### Problem Name
Wave Print of a 2D Matrix

### Problem Statement
Given a 2D matrix, print its elements in a wave-like manner: column by column. The first column is printed from top to bottom, the second column from bottom to top, the third column from top to bottom, and so on.
- **Input:** A 2D integer array `arr`.
- **Output:** An array of integers representing the wave print sequence.

### Intuition
Instead of the standard row-major traversal, we need to iterate column-major. For even-indexed columns, we go down (row $0 \rightarrow R-1$). For odd-indexed columns, we go up (row $R-1 \rightarrow 0$).

### Approach
1. Get rows count $R$ and columns count $C$.
2. Loop through each column `col` from $0$ to $C-1$:
   - If `col` is even, loop `row` from $0$ to $R-1$ and append `arr[row][col]` to the answer.
   - If `col` is odd, loop `row` from $R-1$ down to $0$ and append `arr[row][col]` to the answer.

### Step-by-Step Algorithm
1. Initialize an empty list `ans`.
2. Get `rL = arr.Length`, `cL = arr[0].Length`.
3. Loop `col` from 0 to `cL - 1`:
   - If `col % 2 == 0`:
     - Loop `row` from 0 to `rL - 1`:
       - Append `arr[row][col]` to `ans`.
   - Else:
     - Loop `row` from `rL - 1` down to 0:
       - Append `arr[row][col]` to `ans`.
4. Print/Return `ans`.

### Dry Run
Input: `arr = [[1, 2, 3], [4, 5, 6], [7, 8, 9]]`
- **col = 0 (even):** Traverse top-to-bottom. Add `arr[0][0]=1`, `arr[1][0]=4`, `arr[2][0]=7`. `ans = [1, 4, 7]`.
- **col = 1 (odd):** Traverse bottom-to-top. Add `arr[2][1]=8`, `arr[1][1]=5`, `arr[0][1]=2`. `ans = [1, 4, 7, 8, 5, 2]`.
- **col = 2 (even):** Traverse top-to-bottom. Add `arr[0][2]=3`, `arr[1][2]=6`, `arr[2][2]=9`. `ans = [1, 4, 7, 8, 5, 2, 3, 6, 9]`.
- **Output:** `[1, 4, 7, 8, 5, 2, 3, 6, 9]`

### Time Complexity
$O(R \times C)$ where $R$ is the number of rows and $C$ is the number of columns, since every element is visited exactly once.

### Space Complexity
$O(R \times C)$ if we count the space used to store the output list, or $O(1)$ auxiliary space.

### Edge Cases
- $1 \times N$ matrix (single row) or $N \times 1$ matrix (single column).
- Empty matrix.

### Pattern
Matrix / 2D Arrays

### Difficulty
Medium

### Interview Tips
- Pay close attention to index boundaries. Make sure to use column index as the outer loop and row index as the inner loop.

---

## L_33: Transpose of a Matrix

### Problem Name
Transpose of a 2D Matrix

### Problem Statement
Given an $R \times C$ matrix, find its transpose. The transpose of a matrix is obtained by swapping its rows and columns (i.e., element at $(i, j)$ becomes element at $(j, i)$).
- **Input:** A 2D integer array `arr`.
- **Output:** A new transposed 2D integer array of size $C \times R$.

### Intuition
Transposing a matrix means converting its rows into columns and columns into rows. A cell at row $r$ and column $c$ in the original matrix will move to row $c$ and column $r$ in the new matrix.

### Approach
1. Identify original row count $R$ and column count $C$.
2. Create a new 2D array `newArr` of dimensions $C \times R$.
3. Traverse the original matrix cell-by-cell using nested loops.
4. Assign `newArr[col][row] = arr[row][col]`.
5. Return the new matrix.

### Step-by-Step Algorithm
1. Get `rL = arr.Length` and `cL = arr[0].Length`.
2. Create `newArr` with `cL` rows and `rL` columns.
3. Loop `row` from 0 to `rL - 1`:
   - Loop `col` from 0 to `cL - 1`:
     - Set `newArr[col][row] = arr[row][col]`.
4. Print/Return `newArr`.

### Dry Run
Input: `arr = [[1, 2, 3], [4, 5, 6]]` (Dimensions: $2 \times 3$)
- Create `newArr` of size $3 \times 2$.
- **row = 0:**
  - `col = 0`: `newArr[0][0] = arr[0][0] = 1`.
  - `col = 1`: `newArr[1][0] = arr[0][1] = 2`.
  - `col = 2`: `newArr[2][0] = arr[0][2] = 3`.
- **row = 1:**
  - `col = 0`: `newArr[0][1] = arr[1][0] = 4`.
  - `col = 1`: `newArr[1][1] = arr[1][1] = 5`.
  - `col = 2`: `newArr[2][1] = arr[1][2] = 6`.
- **Output:** `[[1, 4], [2, 5], [3, 6]]`

### Time Complexity
$O(R \times C)$ where $R$ is rows and $C$ is columns. We must copy each of the $R \times C$ elements once.

### Space Complexity
$O(R \times C)$ to allocate the new transposed matrix.

### Edge Cases
- Square matrix ($R = C$).
- Rectangular matrix ($R \neq C$).
- Single element matrix.

### Pattern
Matrix / 2D Arrays

### Difficulty
Easy

### Interview Tips
- Follow-up: Can we transpose a matrix in-place?
  - Yes, but only if the matrix is a **square matrix** ($R = C$). We can do it in-place by swapping `arr[i][j]` with `arr[j][i]` for all $i < j$. For rectangular matrices, in-place transposition is much more complex and usually requires out-of-place allocation.

---

## L_34: Rotate Matrix by 90 Degrees Clockwise

### Problem Name
Rotate Image / Rotate Matrix by 90 Degrees

### Problem Statement
Given an $N \times N$ 2D matrix representing an image, rotate the image by 90 degrees clockwise.
- **Input:** A square 2D integer array `arr` of size $N \times N$.
- **Output:** Prints the rotated matrix.

### Intuition
Rotating a matrix by 90 degrees clockwise is equivalent to:
1. Finding the transpose of the matrix.
2. Reversing each row of the transposed matrix.

### Approach
1. **Transpose step:** Create a new transposed matrix where `newArr[col][row] = arr[row][col]`.
2. **Reverse step:** For each row in `newArr`, reverse the elements in-place using two pointers (start and end).
3. Print the resulting matrix.

### Step-by-Step Algorithm
1. Get dimensions `rL = arr.Length`, `cL = arr[0].Length`.
2. Transpose the matrix:
   - Create `newArr` of size `cL` by `rL`.
   - Loop `row` from 0 to `rL-1`:
     - Loop `col` from 0 to `cL-1`:
       - `newArr[col][row] = arr[row][col]`.
3. Reverse each row:
   - For each row from 0 to `cL-1` in `newArr`:
     - Initialize `s = 0`, `e = rL - 1`.
     - While `s <= e`:
       - Swap `newArr[row][s]` and `newArr[row][e]`.
       - Increment `s`, decrement `e`.
4. Print the final `newArr`.

### Dry Run
Input: `arr = [[1, 2, 3], [4, 5, 6], [7, 8, 9]]`
- **Step 1: Transpose**
  `newArr` becomes:
  `[[1, 4, 7],`
  ` [2, 5, 8],`
  ` [3, 6, 9]]`
- **Step 2: Reverse each row**
  - Row 0: `[1, 4, 7]` reversed $\rightarrow$ `[7, 4, 1]`
  - Row 1: `[2, 5, 8]` reversed $\rightarrow$ `[8, 5, 2]`
  - Row 2: `[3, 6, 9]` reversed $\rightarrow$ `[9, 6, 3]`
- **Output:**
  `[[7, 8, 9],`
  ` [4, 5, 6],`
  ` [1, 2, 3]]` (Wait, let's check: Row 0 reversed is [7, 4, 1], Row 1 is [8, 5, 2], Row 2 is [9, 6, 3]! So final is `[[7, 4, 1], [8, 5, 2], [9, 6, 3]]`. Yes!)

### Time Complexity
$O(N^2)$ because transposing and reversing each row of an $N \times N$ matrix both take $O(N^2)$ operations.

### Space Complexity
$O(N^2)$ since we allocated a new matrix.

### Edge Cases
- $1 \times 1$ matrix.
- Empty matrix.

### Pattern
Matrix / 2D Arrays

### Difficulty
Medium

### Interview Tips
- Follow-up: Can you do this rotation **in-place** with $O(1)$ auxiliary space?
  - Yes! You can transpose the matrix in-place by swapping `arr[i][j]` with `arr[j][i]` for $i < j$, and then reverse each row in-place. This achieves $O(1)$ auxiliary space complexity.

---

## L_34: Spiral Print of a Matrix

### Problem Name
Spiral Matrix Traversal

### Problem Statement
Given an $R \times C$ matrix, return all elements of the matrix in spiral order (clockwise starting from the top-left corner).
- **Input:** A 2D integer array `arr`.
- **Output:** Prints the elements of the matrix in spiral order.

### Intuition
To traverse the matrix spirally, we need to move boundaries inwards. We define four boundaries: `sR` (start row), `eR` (end row), `sC` (start col), and `eC` (end col). We traverse from left to right along the top boundary, top to bottom along the right boundary, right to left along the bottom boundary, and bottom to top along the left boundary, incrementing or decrementing boundaries as they are consumed.

### Approach
1. Initialize boundaries: `sR = 0`, `eR = rows - 1`, `sC = 0`, `eC = cols - 1`.
2. Keep a `count` of printed elements and a `total` equal to `rows * cols`.
3. Loop while `total > count`:
   - Traverse from `sC` to `eC` at row `sR`. Increment `sR`.
   - Traverse from `sR` to `eR` at column `eC`. Decrement `eC`.
   - Traverse from `eC` down to `sC` at row `eR`. Decrement `eR`.
   - Traverse from `eR` down to `sR` at column `sC`. Increment `sC`.
4. In each traversal step, ensure we only print if `total > count` to prevent duplicate boundary traversals.

### Step-by-Step Algorithm
1. Let `rl = arr.Length` and `cl = arr[0].Length`.
2. Initialize `count = 0`, `sC = 0`, `sR = 0`, `eC = cl - 1`, `eR = rl - 1`, `total = rl * cl`.
3. While `total > count`:
   - Loop `col` from `sC` to `eC`: (if `total > count`, increment `count`, print `arr[sR][col]`). Increment `sR`.
   - Loop `row` from `sR` to `eR`: (if `total > count`, increment `count`, print `arr[row][eC]`). Decrement `eC`.
   - Loop `col` from `eC` down to `sC`: (if `total > count`, increment `count`, print `arr[eR][col]`). Decrement `eR`.
   - Loop `row` from `eR` down to `sR`: (if `total > count`, increment `count`, print `arr[row][sC]`). Increment `sC`.

### Dry Run
Input: `arr = [[1, 2, 3], [4, 5, 6], [7, 8, 9]]` (size $3 \times 3$, `total = 9`)
- **First Cycle:**
  - Top row (`sR = 0`): Traverse `col` 0 to 2 $\rightarrow$ prints `1, 2, 3`. `sR` becomes 1. `count = 3`.
  - Right col (`eC = 2`): Traverse `row` 1 to 2 $\rightarrow$ prints `6, 9`. `eC` becomes 1. `count = 5`.
  - Bottom row (`eR = 2`): Traverse `col` 1 down to 0 $\rightarrow$ prints `8, 7`. `eR` becomes 1. `count = 7`.
  - Left col (`sC = 0`): Traverse `row` 1 down to 1 $\rightarrow$ prints `4`. `sC` becomes 1. `count = 8`.
- **Second Cycle:**
  - Top row (`sR = 1`): Traverse `col` 1 to 1 $\rightarrow$ prints `5`. `sR` becomes 2. `count = 9`.
- Loop terminates since `total == count`.
- **Output:** `1, 2, 3, 6, 9, 8, 7, 4, 5`

### Time Complexity
$O(R \times C)$ since we visit every cell in the matrix exactly once.

### Space Complexity
$O(1)$ auxiliary space.

### Edge Cases
- Single row matrix (`[[1, 2, 3]]`).
- Single column matrix (`[[1], [2], [3]]`).

### Pattern
Matrix / 2D Arrays

### Difficulty
Medium

### Interview Tips
- The check `total > count` inside each sub-traversal loop is critical for preventing print operations on already traversed boundaries in non-square matrices.

---

## L_35: Selection Sort

### Problem Name
Selection Sort

### Problem Statement
Sort an unsorted array of integers in ascending order using the Selection Sort algorithm.
- **Input:** An unsorted array of integers `arr`.
- **Output:** Prints the sorted array.

### Intuition
Selection sort works by repeatedly selecting the minimum element from the unsorted portion of the array and swapping it with the first element of that unsorted portion. This expands the sorted subarray size by one in each iteration.

### Approach
1. Run a loop from $i = 0$ to $N-2$ to place the correct element at index $i$.
2. Inside this loop, assume index $i$ holds the minimum value. Set `minindex = i`.
3. Run an inner loop from $j = i+1$ to $N-1$ to search for any value smaller than `arr[minindex]`.
4. If a smaller value is found at index $j$, update `minindex = j`.
5. After the inner loop, swap the element at `minindex` with the element at index $i$.

### Step-by-Step Algorithm
1. Let $n$ be the length of `arr`.
2. Loop $i$ from 0 to $n-2$:
   - Set `minindex = i`.
   - Loop $j$ from $i+1$ to $n-1$:
     - If `arr[j] < arr[minindex]`, set `minindex = j`.
   - Swap `arr[i]` and `arr[minindex]`.
3. Print `arr`.

### Dry Run
Input: `arr = [5, 3, 4, 2]`
- **i = 0:** `minindex = 0`.
  - $j = 1$: `arr[1] = 3 < 5` $\rightarrow$ `minindex = 1`.
  - $j = 2$: `arr[2] = 4 > 3` $\rightarrow$ no change.
  - $j = 3$: `arr[3] = 2 < 3` $\rightarrow$ `minindex = 3`.
  - Swap `arr[0]` and `arr[3]`. Array becomes `[2, 3, 4, 5]`.
- **i = 1:** `minindex = 1`.
  - $j = 2$: `arr[2] = 4 > 3` $\rightarrow$ no change.
  - $j = 3$: `arr[3] = 5 > 3` $\rightarrow$ no change.
  - Swap `arr[1]` and `arr[1]`. Array remains `[2, 3, 4, 5]`.
- **i = 2:** `minindex = 2`.
  - $j = 3$: `arr[3] = 5 > 4` $\rightarrow$ no change.
  - Swap `arr[2]` and `arr[2]`. Array remains `[2, 3, 4, 5]`.
- **Output:** `[2, 3, 4, 5]`

### Time Complexity
$O(N^2)$ in all cases (best, worst, average) because we always search the remaining unsorted part completely.

### Space Complexity
$O(1)$ auxiliary space as it is an in-place sorting algorithm.

### Edge Cases
- Already sorted array.
- Reverse sorted array.
- Array with duplicates.

### Pattern
Sorting

### Difficulty
Easy

### Interview Tips
- Selection sort is best used when memory writes are costly, as it performs at most $O(N)$ swaps (writes) during execution, which is fewer than Bubble Sort or Insertion Sort.

---

## L_35: Bubble Sort

### Problem Name
Bubble Sort

### Problem Statement
Sort an unsorted array of integers in ascending order using the Bubble Sort algorithm.
- **Input:** An unsorted array of integers `arr`.
- **Output:** Prints the sorted array.

### Intuition
Bubble sort works by repeatedly swapping adjacent elements if they are in the wrong order. With each complete pass, the largest unsorted element "bubbles up" to its correct position at the end of the array.

### Approach
1. Run an outer loop $i$ from $0$ to $N-2$. Each pass places the $(i+1)$-th largest element at the correct end index.
2. Run an inner loop $j$ from $0$ to $N-i-2$.
3. If `arr[j] > arr[j+1]`, swap them.
4. Keep repeating until the array is fully sorted.

### Step-by-Step Algorithm
1. Let $n$ be the length of `arr`.
2. Loop $i$ from 0 to $n-2$:
   - Loop $j$ from 0 to $n-i-2$:
     - If `arr[j] > arr[j+1]`:
       - Swap `arr[j]` and `arr[j+1]`.
3. Print `arr`.

### Dry Run
Input: `arr = [5, 4, 2, 3]`
- **i = 0:**
  - $j = 0$: `5 > 4` $\rightarrow$ Swap $\rightarrow$ `[4, 5, 2, 3]`
  - $j = 1$: `5 > 2` $\rightarrow$ Swap $\rightarrow$ `[4, 2, 5, 3]`
  - $j = 2$: `5 > 3` $\rightarrow$ Swap $\rightarrow$ `[4, 2, 3, 5]` (5 is in its correct place)
- **i = 1:**
  - $j = 0$: `4 > 2` $\rightarrow$ Swap $\rightarrow$ `[2, 4, 3, 5]`
  - $j = 1$: `4 > 3` $\rightarrow$ Swap $\rightarrow$ `[2, 3, 4, 5]` (4 is in its correct place)
- **i = 2:**
  - $j = 0$: `2 < 3` $\rightarrow$ No swap.
- **Output:** `[2, 3, 4, 5]`

### Time Complexity
- **Worst & Average Case:** $O(N^2)$ due to nested loops.
- **Best Case:** $O(N)$ (if optimized with a swap flag to stop early if no swaps occurred during a pass).

### Space Complexity
$O(1)$ auxiliary space as it is an in-place sorting algorithm.

### Edge Cases
- Array already sorted.
- Array sorted in reverse order.

### Pattern
Sorting

### Difficulty
Easy

### Interview Tips
- Explain how to optimize Bubble Sort: Use a boolean flag `isSwapped`. If no elements are swapped during an entire inner loop pass, the array is already sorted, and we can terminate early. This gives a best-case time complexity of $O(N)$.
