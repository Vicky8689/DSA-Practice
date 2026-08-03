## L_35: Insertion Sort

### Problem Name
Insertion Sort

### Problem Statement
Sort an unsorted array of integers in ascending order using the Insertion Sort algorithm.
- **Input:** An unsorted array of integers `arr`.
- **Output:** Prints the sorted array.

### Intuition
Insertion sort works similarly to how we sort playing cards in our hands. We divide the array into a sorted part and an unsorted part. We take one card from the unsorted part and insert it into its correct position in the sorted part by shifting elements that are greater than it.

### Approach
1. Iterate from index $i = 1$ to $N-1$ (treating `arr[0]` as sorted).
2. Store the current element `currValue = arr[i]` and initialize `prv = i - 1`.
3. Shift elements of the sorted segment `arr[0...i-1]` that are greater than `currValue` one position to the right.
4. Place `currValue` at its correct index, `arr[prv + 1]`.

### Step-by-Step Algorithm
1. Let $n$ be the length of `arr`.
2. Loop $i$ from 1 to $n-1$:
   - Set `prv = i - 1` and `currValue = arr[i]`.
   - While `prv >= 0` and `currValue < arr[prv]`:
     - Shift element: `arr[prv + 1] = arr[prv]`.
     - Decrement `prv` by 1.
   - Insert the element: `arr[prv + 1] = currValue`.
3. Print `arr`.

### Dry Run
Input: `arr = [5, 3, 4, 2]`
- **i = 1:** `currValue = 3`, `prv = 0`.
  - `3 < arr[0]` (3 < 5) $\rightarrow$ Shift: `arr[1] = 5`, `prv = -1`.
  - Loop ends. Insert: `arr[0] = 3`. Array: `[3, 5, 4, 2]`.
- **i = 2:** `currValue = 4`, `prv = 1`.
  - `4 < arr[1]` (4 < 5) $\rightarrow$ Shift: `arr[2] = 5`, `prv = 0`.
  - `4 < arr[0]` (4 < 3 is false) $\rightarrow$ Loop ends.
  - Insert: `arr[1] = 4`. Array: `[3, 4, 5, 2]`.
- **i = 3:** `currValue = 2`, `prv = 2`.
  - `2 < arr[2]` (2 < 5) $\rightarrow$ Shift: `arr[3] = 5`, `prv = 1`.
  - `2 < arr[1]` (2 < 4) $\rightarrow$ Shift: `arr[2] = 4`, `prv = 0`.
  - `2 < arr[0]` (2 < 3) $\rightarrow$ Shift: `arr[1] = 3`, `prv = -1`.
  - Loop ends. Insert: `arr[0] = 2`. Array: `[2, 3, 4, 5]`.
- **Output:** `[2, 3, 4, 5]`

### Time Complexity
- **Worst & Average Case:** $O(N^2)$ if the array is reverse sorted.
- **Best Case:** $O(N)$ when the array is already sorted (the inner loop condition is never met).

### Space Complexity
$O(1)$ auxiliary space.

### Edge Cases
- Empty array or single element array.
- Array containing duplicates.

### Pattern
Sorting

### Difficulty
Easy

### Interview Tips
- Insertion sort is stable (does not change relative order of equal elements) and adaptive (runs fast for nearly sorted data). It is often used as the base case in hybrid sorting algorithms like Timsort when subarray sizes become small.

---

## L_36: Binary Search in Sorted Array

### Problem Name
Standard Binary Search

### Problem Statement
Find the index of a target element in a sorted integer array using Binary Search. If the element is not found, return -1.
- **Input:** A sorted array `arr`, a target element `target`, and optional indices `s` (start) and `e` (end).
- **Output:** Index of the target element if found; otherwise, -1.

### Intuition
Since the array is sorted, we can divide the search range in half in each step. By comparing the target with the middle element:
- If target is equal to the middle element, we have found it.
- If target is smaller than the middle element, it must lie in the left half.
- If target is larger than the middle element, it must lie in the right half.

### Approach
1. Initialize `s = 0` and `e = n - 1`.
2. Compute `mid = s + (e - s) / 2` to prevent potential integer overflow.
3. If `arr[mid] == target`, return `mid`.
4. If `arr[mid] > target`, narrow the range to the left half by setting `e = mid - 1`.
5. If `arr[mid] < target`, narrow the range to the right half by setting `s = mid + 1`.
6. Repeat until `s > e`. If not found, return -1.

### Step-by-Step Algorithm
1. Initialize `s = 0`, `e = arr.Length - 1`, and `mid = s + (e - s) / 2`.
2. While `s <= e`:
   - If `arr[mid] == target`, print index and return `mid`.
   - If `arr[mid] > target`, set `e = mid - 1`.
   - If `arr[mid] < target`, set `s = mid + 1`.
   - Recalculate `mid = s + (e - s) / 2`.
3. Print "Target is not found" and return -1.

### Dry Run
Input: `arr = [1, 2, 3, 4, 5, 6, 7, 8, 9]`, `target = 9`.
- **Pass 1:** `s = 0`, `e = 8`. `mid = 0 + (8 - 0)/2 = 4`. `arr[4] = 5 < 9` $\rightarrow$ `s = mid + 1 = 5`.
- **Pass 2:** `s = 5`, `e = 8`. `mid = 5 + (8 - 5)/2 = 6`. `arr[6] = 7 < 9` $\rightarrow$ `s = mid + 1 = 7`.
- **Pass 3:** `s = 7`, `e = 8`. `mid = 7 + (8 - 7)/2 = 7`. `arr[7] = 8 < 9` $\rightarrow$ `s = mid + 1 = 8`.
- **Pass 4:** `s = 8`, `e = 8`. `mid = 8 + (8 - 8)/2 = 8`. `arr[8] = 9 == 9` $\rightarrow$ Match!
- **Output:** Returns `8`

### Time Complexity
$O(\log N)$ because the search space is divided by 2 in each step.

### Space Complexity
$O(1)$ auxiliary space as it is implemented iteratively.

### Edge Cases
- Target is at the beginning or end of the array.
- Array containing only one element.
- Target not present in the array.

### Pattern
Binary Search

### Difficulty
Easy

### Interview Tips
- Always write `mid = s + (e - s) / 2` instead of `mid = (s + e) / 2` to avoid integer overflow issues in languages where variables have fixed bit sizes.

---

## L_37: Find Lower Bound of Target

### Problem Name
Lower Bound of Target

### Problem Statement
Given a sorted array `arr` and a target value `target`, find the index of the first element in the array which is greater than or equal to `target`. If no such element is found, return the array length.
- **Input:** A sorted array `arr` and a target value `target`.
- **Output:** Index of the lower bound of the target.

### Intuition
Lower bound is the first index where `arr[index] >= target`. In binary search, when `arr[mid] >= target`, it means `mid` could potentially be the lower bound, but there could be an even smaller index to the left. Thus, we record `mid` as a candidate solution and continue searching in the left half. If `arr[mid] < target`, the lower bound must lie strictly to the right, so we search the right half.

### Approach
1. Set `s = 0` and `e = arr.Length`.
2. Compute `mid = s + (e - s) / 2`.
3. If `arr[mid] >= target`, record `ans = mid` and move left: `e = mid - 1`.
4. If `arr[mid] < target`, move right: `s = mid + 1`.
5. Repeat until `s > e` and return `ans`.

### Step-by-Step Algorithm
1. Initialize `s = 0`, `e = arr.Length - 1`, `ans = -1`, and `mid = s + (e - s) / 2`.
2. While `s <= e`:
   - If `arr[mid] >= target`:
     - Set `ans = mid`.
     - Set `e = mid - 1`.
   - Else:
     - Set `s = mid + 1`.
   - Recalculate `mid = s + (e - s) / 2`.
3. Print and return `ans`.

### Dry Run
Input: `arr = [10, 20, 30, 30, 30, 30, 40, 55, 60]`, `target = 32`.
- **Pass 1:** `s = 0`, `e = 8`. `mid = 4`. `arr[4] = 30 < 32` $\rightarrow$ Move right: `s = 5`.
- **Pass 2:** `s = 5`, `e = 8`. `mid = 6`. `arr[6] = 40 >= 32` $\rightarrow$ `ans = 6`, move left: `e = 5`.
- **Pass 3:** `s = 5`, `e = 5`. `mid = 5`. `arr[5] = 30 < 32` $\rightarrow$ Move right: `s = 6`.
- Loop ends since `s (6) > e (5)`.
- **Output:** Returns `6` (value is 40).

### Time Complexity
$O(\log N)$ as the range is halved each time.

### Space Complexity
$O(1)$ auxiliary space.

### Edge Cases
- All elements are smaller than the target (returns -1 or index $N$).
- Target is smaller than the smallest element (returns index 0).
- Multiple duplicate elements of target present in array (should return the first occurrence index).

### Pattern
Binary Search

### Difficulty
Medium

### Interview Tips
- Lower bound is the underlying logic for functions like `std::lower_bound` in C++ or `Array.BinarySearch` in C#. It is very useful for counting occurrences or inserting values in sorted order.

---

## L_37: Find Upper Bound of Target

### Problem Name
Upper Bound of Target

### Problem Statement
Given a sorted array `arr` and a target value `target`, find the index of the first element in the array which is strictly greater than `target`.
- **Input:** A sorted array `arr` and a target value `target`.
- **Output:** Index of the upper bound of the target.

### Intuition
Upper bound is the first index where `arr[index] > target`. When `arr[mid] <= target`, it means all elements up to `mid` are less than or equal to target, so the upper bound must lie to the right. When `arr[mid] > target`, `mid` is a potential upper bound candidate, but there could be smaller indices to the left that also satisfy the condition. Thus, we record `ans = mid` and search the left half.

### Approach
1. Set `s = 0` and `e = arr.Length`.
2. Compute `mid = s + (e - s) / 2`.
3. If `arr[mid] <= target`, move right: `s = mid + 1`.
4. If `arr[mid] > target`, record `ans = mid` and move left: `e = mid - 1`.
5. Repeat until `s > e`.

### Step-by-Step Algorithm
1. Initialize `s = 0`, `e = arr.Length - 1`, `ans = -1`, and `mid = s + (e - s) / 2`.
2. While `s <= e`:
   - If `arr[mid] <= target`:
     - Set `s = mid + 1`.
   - Else:
     - Set `ans = mid`.
     - Set `e = mid - 1`.
   - Recalculate `mid = s + (e - s) / 2`.
3. Print and return `ans`.

### Dry Run
Input: `arr = [10, 20, 30, 30, 30, 30, 40, 55, 60]`, `target = 30`.
- **Pass 1:** `s = 0`, `e = 8`. `mid = 4`. `arr[4] = 30 <= 30` $\rightarrow$ Move right: `s = 5`.
- **Pass 2:** `s = 5`, `e = 8`. `mid = 6`. `arr[6] = 40 > 30` $\rightarrow$ `ans = 6`, move left: `e = 5`.
- **Pass 3:** `s = 5`, `e = 5`. `mid = 5`. `arr[5] = 30 <= 30` $\rightarrow$ Move right: `s = 6`.
- Loop ends since `s (6) > e (5)`.
- **Output:** Returns `6` (value is 40).

### Time Complexity
$O(\log N)$ due to search space halving.

### Space Complexity
$O(1)$ auxiliary space.

### Edge Cases
- All elements are smaller than or equal to the target.
- Target is smaller than the first element (returns index 0).

### Pattern
Binary Search

### Difficulty
Medium

### Interview Tips
- The difference between lower bound and upper bound is the condition: lower bound uses `arr[mid] >= target`, whereas upper bound uses `arr[mid] > target`.
- The number of occurrences of target in a sorted array is calculated as `UpperBound(target) - LowerBound(target)`.

---

## L_38: Find Peak Index in Mountain Array

### Problem Name
Peak Index in a Mountain Array

### Problem Statement
A mountain array contains elements that strictly increase up to a peak element, and then strictly decrease. Find the index of this peak element.
- **Input:** An array `arr` that forms a "mountain" (i.e. strictly increases then strictly decreases).
- **Output:** The peak element itself (or its index).

### Intuition
Since the array is sorted in two phases (increasing then decreasing), we can apply binary search. By comparing `arr[mid]` with `arr[mid + 1]`:
- If `arr[mid] < arr[mid + 1]`, we are on the increasing slope, meaning the peak is to the right. So we move the start pointer to `mid + 1`.
- If `arr[mid] >= arr[mid + 1]`, we are on the decreasing slope or at the peak itself. So the peak is at or to the left of `mid`. We set the end pointer to `mid`.
- The loop terminates when `start == end`, which points to the peak element.

### Approach
1. Set `s = 0` and `e = arr.Length - 1`.
2. While `s < e`:
   - Compute `mid = s + (e - s) / 2`.
   - If `arr[mid] < arr[mid + 1]`, set `s = mid + 1` (moving to the right slope).
   - Else, set `e = mid` (retaining `mid` as a candidate).
3. The peak value is `arr[s]`.

### Step-by-Step Algorithm
1. Initialize `s = 0`, `e = arr.Length - 1`, and `mid = s + (e - s) / 2`.
2. While `s < e`:
   - If `arr[mid] < arr[mid + 1]`:
     - Set `s = mid + 1`.
   - Else:
     - Set `e = mid`.
   - Recalculate `mid = s + (e - s) / 2`.
3. Print and return `arr[s]`.

### Dry Run
Input: `arr = [1, 1, 3, 5, 8, 9, 4, 2]`.
- **Pass 1:** `s = 0`, `e = 7`. `mid = 3`. `arr[3] = 5 < arr[4] = 8` $\rightarrow$ `s = mid + 1 = 4`.
- **Pass 2:** `s = 4`, `e = 7`. `mid = 5`. `arr[5] = 9 > arr[6] = 4` $\rightarrow$ `e = mid = 5`.
- **Pass 3:** `s = 4`, `e = 5`. `mid = 4`. `arr[4] = 8 < arr[5] = 9` $\rightarrow$ `s = mid + 1 = 5`.
- Loop ends since `s (5) == e (5)`.
- **Output:** Prints `9`.

### Time Complexity
$O(\log N)$ as we halve the search space each step.

### Space Complexity
$O(1)$ auxiliary space.

### Edge Cases
- Minimum length of mountain array is 3.
- Peak is near the edges (but definition guarantees peak is not the absolute edge).

### Pattern
Binary Search

### Difficulty
Medium

### Interview Tips
- Make sure to write the loop termination condition as `s < e` rather than `s <= e` to prevent infinite looping when `s == e` (as `e = mid` doesn't change when range size is 1).

---

## L_39: Find Pivot Element in Rotated Sorted Array

### Problem Name
Find Pivot in Rotated Sorted Array (Maximum Element)

### Problem Statement
An array sorted in ascending order is rotated at some pivot index. Find the pivot index, which in this implementation corresponds to the index of the **maximum** element.
- **Input:** A rotated sorted array `arr`.
- **Output:** The pivot index and pivot value.

### Intuition
In a rotated sorted array, there are two sorted subarrays. The maximum element (pivot) is the boundary of the first sorted subarray. The second sorted subarray starts with the minimum element, and all its elements are less than or equal to the last element of the array.
We can compare `arr[mid]` with `arr[n-1]`. If `arr[n-1] >= arr[mid]`, it means the right side is sorted and we are in the second portion, so the peak pivot must lie to the left. If `arr[n-1] < arr[mid]`, we are in the first portion, meaning the peak pivot lies to the right (or is `mid` itself).

### Approach
1. Set `s = 0`, `e = n - 1`, and `ans = -1`.
2. Compute `mid = s + (e - s) / 2`.
3. If `arr[n-1] >= arr[mid]`, it means `mid` lies in the second sorted half (values are small). The pivot (max element) is in the left half, so `e = mid - 1`.
4. Otherwise, `mid` lies in the first sorted half (values are large). The pivot (max element) could be `mid` or to its right. Set `ans = mid` and move right: `s = mid + 1`.
5. Repeat until `s > e`.

### Step-by-Step Algorithm
1. Let `n = arr.Length`. Set `s = 0`, `e = n - 1`, `ans = -1`, and `mid = s + (e - s) / 2`.
2. While `s <= e`:
   - If `arr[n - 1] >= arr[mid]`:
     - Set `e = mid - 1`.
   - Else:
     - Set `ans = mid`.
     - Set `s = mid + 1`.
   - Recalculate `mid = s + (e - s) / 2`.
3. Print and return `ans`.

### Dry Run
Input: `arr = [50, 60, 70, 90, 5, 10, 20, 30, 40]`, $N = 9$. `arr[8] = 40`.
- **Pass 1:** `s = 0`, `e = 8`. `mid = 4`. `arr[4] = 5 <= 40` $\rightarrow$ Move left: `e = 3`.
- **Pass 2:** `s = 0`, `e = 3`. `mid = 1`. `arr[1] = 60 > 40` $\rightarrow$ `ans = 1`, move right: `s = 2`.
- **Pass 3:** `s = 2`, `e = 3`. `mid = 2`. `arr[2] = 70 > 40` $\rightarrow$ `ans = 2`, move right: `s = 3`.
- **Pass 4:** `s = 3`, `e = 3`. `mid = 3`. `arr[3] = 90 > 40` $\rightarrow$ `ans = 3`, move right: `s = 4`.
- Loop ends since `s (4) > e (3)`.
- **Output:** Returns `3` (value is 90).

### Time Complexity
$O(\log N)$ as search space is halved.

### Space Complexity
$O(1)$ auxiliary space.

### Edge Cases
- Array is not rotated (returns -1 or end index depending on initialization).
- Array with duplicates.

### Pattern
Binary Search

### Difficulty
Medium

### Interview Tips
- Pivot can be defined as the minimum element or the maximum element. Be clear with the interviewer about which definition is being used. Here, it is the maximum element.

---

## L_39: Search in Rotated Sorted Array

### Problem Name
Search in Rotated Sorted Array

### Problem Statement
Given a rotated sorted array `arr` and a target value `target`, search for target in the array. If it is present, return its index; otherwise, return -1.
- **Input:** A rotated sorted array `arr` and a target value `target`.
- **Output:** Index of target if found; else -1.

### Intuition
A rotated sorted array consists of two sorted subarrays separated by a pivot (maximum element). Once we find the pivot:
- If target lies in the range `arr[0]` to `arr[pivot]`, we search in the left half `[0, pivot]`.
- Otherwise, we search in the right half `[pivot + 1, n-1]`.
Both searches can be performed using standard binary search.

### Approach
1. Find the pivot index `pivot` (maximum element) using `PivotElementInArray`.
2. If `pivot == -1` (array is not rotated), perform a standard binary search on the entire array.
3. Check if target lies between `arr[0]` and `arr[pivot]`. If yes, perform binary search on range `[0, pivot]`.
4. Otherwise, perform binary search on range `[pivot + 1, n - 1]`.

### Step-by-Step Algorithm
1. Let `n = arr.Length`.
2. Find `pivot` = `PivotElementInArray(arr)`.
3. If `pivot == -1`:
   - Return standard binary search on `arr` from index 0 to `n-1`.
4. If `arr[0] <= target` and `target <= arr[pivot]`:
   - Return binary search on `arr` from index 0 to `pivot`.
5. Else:
   - Return binary search on `arr` from index `pivot + 1` to `n - 1`.

### Dry Run
Input: `arr = [50, 60, 70, 90, 5, 10, 20, 30, 40]`, `target = 5`.
- Find pivot index: `pivot = 3` (element is 90).
- Check conditions: `arr[0] = 50`. Is `50 <= 5 <= 90`? False.
- Therefore, we search the right half: range `[4, 8]`.
- Binary search on `[5, 10, 20, 30, 40]` for target `5`:
  - `s = 4`, `e = 8`. `mid = 6` (val = 20). `20 > 5` $\rightarrow$ `e = 5`.
  - `s = 4`, `e = 5`. `mid = 4` (val = 5). Match!
- **Output:** Returns `4`

### Time Complexity
$O(\log N)$ because finding the pivot takes $O(\log N)$ and search takes $O(\log N)$.

### Space Complexity
$O(1)$ auxiliary space.

### Edge Cases
- Target is the pivot itself.
- Target not in the array.
- Array is not rotated.

### Pattern
Binary Search

### Difficulty
Medium

### Interview Tips
- Follow-up: What if the array contains duplicates?
  - If duplicates are present, we cannot guarantee $O(\log N)$ complexity. In the worst case (e.g. `[1, 1, 1, 0, 1]`), we must perform linear search, making the complexity $O(N)$.

---

## L_40: Square Root of a Number

### Problem Name
Square Root with Precision using Binary Search

### Problem Statement
Compute the square root of a positive integer `num` with a decimal precision of up to three decimal places.
- **Input:** An integer `num`.
- **Output:** A double value representing the square root of `num`.

### Intuition
The square root of a number $X$ lies in the range $[0, X/2 + 1]$. Since this search space is sorted, we can use binary search on this interval. If `mid * mid <= num`, then `mid` is a potential square root, so we save it and try to find a larger value by searching the right half. Otherwise, we search the left half. By adjusting the search space by a precision step of `0.001`, we achieve the desired precision.

### Approach
1. Set start `s = 0` and end `e = (num / 2) + 1`.
2. Compute `mid = s + (e - s) / 2`.
3. If `mid * mid <= num`, store `ans = mid` and move right by setting `s = mid + 0.001`.
4. If `mid * mid > num`, move left by setting `e = mid - 0.001`.
5. Repeat until `s > e`.

### Step-by-Step Algorithm
1. Initialize `s = 0`, `e = (num / 2) + 1`, `ans = -1`, and `mid = s + (e - s) / 2`.
2. While `s <= e`:
   - If `mid * mid <= num`:
     - Set `ans = mid`.
     - Set `s = mid + 0.001`.
   - Else:
     - Set `e = mid - 0.001`.
   - Recalculate `mid = s + (e - s) / 2`.
3. Print and return `ans`.

### Dry Run
Input: `num = 56`. Initial boundaries: `s = 0`, `e = 29`.
- **Pass 1:** `mid = 14.5`. `14.5 * 14.5 = 210.25 > 56` $\rightarrow$ `e = 14.499`.
- ... (many iterations halving the interval) ...
- Eventually `mid` approaches `7.483`.
- `7.483 * 7.483 = 55.995 <= 56` $\rightarrow$ `ans = 7.483`, `s = 7.484`.
- **Output:** Prints `7.483...`

### Time Complexity
$O(\log(\text{num} / \text{precision}))$ which is roughly logarithmic with respect to `num`.

### Space Complexity
$O(1)$ auxiliary space.

### Edge Cases
- `num = 0` or `num = 1`.
- Large numbers.

### Pattern
Binary Search on Answer

### Difficulty
Medium

### Interview Tips
- Normally, square root is asked in two steps: first find the integer part using binary search, and then compute the fractional part iteratively for each decimal place (tenths, hundredths, thousandths). This binary search with a fixed step of `0.001` is an alternative direct approach.

---

## L_41: Book Allocation Problem

### Problem Name
Allocate Books (Minimax Pattern)

### Problem Statement
Given an array `arr` representing the number of pages in $N$ books, and $k$ students. Allocate books to students such that:
1. Each book is allocated to exactly one student.
2. Contiguous books are allocated to each student.
3. The maximum number of pages allocated to a student is minimized.
- **Input:** An array `arr` of pages, and number of students `k`.
- **Output:** The minimum possible value of the maximum pages allocated.

### Intuition
The search space for the answer lies between $0$ (or the minimum pages) and the sum of all pages in the array. Since this range is sorted, we can binary search for the minimum valid page limit.
For any test limit `mid`:
- If we can allocate books to $k$ or fewer students such that no student gets more than `mid` pages, then `mid` is a valid answer. We store it and try to find a smaller maximum by searching the left half.
- If we need more than $k$ students, the limit `mid` is too small, so we must increase the limit by searching the right half.

### Approach
1. Set `s = 0` and `e = Sum of all pages`.
2. Compute `mid = s + (e - s) / 2`.
3. Check validity using `isMidisValid`:
   - Loop through books, adding pages to a running sum.
   - If sum exceeds `mid`, allocate the book to the next student and reset running sum.
   - If a single book's pages exceed `mid`, or the student count exceeds `k`, return false.
4. If valid, set `ans = mid` and search left (`e = mid - 1`).
5. Else, search right (`s = mid + 1`).

### Step-by-Step Algorithm
1. Compute `sum = total pages in arr`. Set `s = 0`, `e = sum`, `ans = -1`.
2. While `s <= e`:
   - Compute `mid = s + (e - s) / 2`.
   - If `isMidisValid(arr, k, mid)` is true:
     - Set `ans = mid`, `e = mid - 1`.
   - Else:
     - Set `s = mid + 1`.
3. Return `ans`.

### Dry Run
Input: `arr = [10, 20, 30, 40]`, `k = 2`. Sum = 100.
- **s = 0, e = 100, mid = 50:**
  - `isMidisValid(arr, 2, 50)`:
    - Student 1 gets: 10 + 20 = 30 (Next is 30, total 60 > 50, so Student 2 starts).
    - Student 2 gets: 30 (Next is 40, total 70 > 50, so Student 3 starts).
    - Student 3 gets: 40.
    - Total students required = 3 > 2. Invalid!
  - `s = 51, e = 100`.
- **Next: mid = 75:**
  - `isMidisValid(arr, 2, 75)`:
    - Student 1 gets: 10 + 20 + 30 = 60.
    - Student 2 gets: 40.
    - Total students = 2 $\le$ 2. Valid!
  - `ans = 75`, `e = 74`.
- After final iterations, the boundary converges to 60.
- **Output:** Returns `60` (Student 1 gets 10+20+30=60, Student 2 gets 40).

### Time Complexity
$O(N \log(\text{Sum of Pages}))$ where $N$ is the number of books. The binary search takes $\log(\text{Sum})$ steps, and each validity check takes $O(N)$ time.

### Space Complexity
$O(1)$ auxiliary space.

### Edge Cases
- $k > N$ (impossible to allocate, returns -1).
- $k = 1$ (entire array sum is allocated to one student).

### Pattern
Binary Search on Answer

### Difficulty
Hard

### Interview Tips
- This problem is the cornerstone of the "Minimax" or "Binary Search on Answer" pattern. Master this, as many other hard problems (like Painter's Partition, Split Array Largest Sum) are identical.

---

## L_42: Painter's Partition Problem

### Problem Name
Painter's Partition

### Problem Statement
Given an array `arr` representing the lengths of boards, and $k$ painters. Partition the boards among the painters such that the maximum time taken by a painter is minimized, assuming 1 unit of board length takes 1 unit of time to paint. Contiguous boards must be painted by the same painter.
- **Input:** An array `arr` of board lengths, and number of painters `k`.
- **Output:** The minimum possible maximum length of boards painted by any painter.

### Intuition
This problem is structurally identical to the Book Allocation Problem. The board lengths represent pages, and the painters represent students. We need to minimize the maximum contiguous subarray sum allocated to $k$ painters.

### Approach
1. Set search space: `s = 0` to `e = Sum of all board lengths`.
2. Binary search for a valid limit `mid`.
3. Use a helper function `isMidisValid` to check if the boards can be painted by at most `k` painters without any painter painting more than `mid` length.
4. If valid, update `ans = mid` and search left (`e = mid - 1`).
5. Else, search right (`s = mid + 1`).

### Step-by-Step Algorithm
1. Let `sum` be the sum of all elements in `arr`.
2. Set `s = 0`, `e = sum`, `ans = -1`.
3. While `s <= e`:
   - Compute `mid = s + (e - s) / 2`.
   - If `isMidisValid(arr, k, mid)`:
     - Set `ans = mid`.
     - Set `e = mid - 1`.
   - Else:
     - Set `s = mid + 1`.
4. Print and return `ans`.

### Dry Run
Input: `arr = [5, 10, 30, 20, 15]`, `k = 3`. Sum = 80.
- Binary search converges to a maximum limit of `35`.
- Painter 1 gets: 5 + 10 = 15.
- Painter 2 gets: 30.
- Painter 3 gets: 20 + 15 = 35.
- Max time is `35`.
- **Output:** Returns `35`

### Time Complexity
$O(N \log(\text{Sum of boards}))$ where $N$ is the number of boards.

### Space Complexity
$O(1)$ auxiliary space.

### Edge Cases
- $k \ge N$ (each painter paints at most one board, maximum is the maximum single board length).
- $k = 1$ (one painter paints everything).

### Pattern
Binary Search on Answer

### Difficulty
Hard

### Interview Tips
- When asked in an interview, clearly draw the parallel between this and the Book Allocation problem. Explain that the constraints (contiguity and partitioning) are exactly the same.
